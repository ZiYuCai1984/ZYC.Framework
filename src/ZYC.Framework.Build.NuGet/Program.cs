// ReSharper disable RedundantUsingDirective
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Nuspec;
using ZYC.CoreToolkit.Dotnet;
using ZYC.Framework.Abstractions;
using ZYC.Framework.Build.Utilities;

namespace ZYC.Framework.Build.NuGet;

public class Program
{
    public static async Task Main()
    {
        var tempSlnFileName = "_temp.sln";

        try
        {
            await BuildSolutionAsync(tempSlnFileName);

#if GENERATE_DOC
            await GenerateDocAsync();
#endif

            await PackProductAsync();

            await PackCliToolAsync();

            await PackCoreProjectAsync();

            //await DotnetNuGetTools.PushLocalAsync(BuildEnvironment.SrcFolder);
#if PUBLISH_NUGET_ORG
            var apiKey = await NuGetTrustedPublishingTools.GetApiKeyAsync("ZhuJianYun");
            await DotnetNuGetTools.PushNuGetAsync(
                BuildEnvironment.SrcFolder,
                BuildEnvironment.NuGetPushSource,
                apiKey,
                null,
                false);
#endif
        }
        finally
        {
            IOTools.DeleteFileIfExists(tempSlnFileName);
        }
    }

    private static async Task PackCoreProjectAsync()
    {
        IOTools.SetCurrentDirectory(BuildEnvironment.RootFolder);
        var projectPaths = new[]
        {
            Path.Combine(
                BuildEnvironment.SrcFolder,
                "ZYC.Framework.Core",
                "ZYC.Framework.Core.csproj"),
            Path.Combine(
                BuildEnvironment.SrcFolder,
                "ZYC.Framework.Abstractions",
                "ZYC.Framework.Abstractions.csproj")
        };

        var packageOutputPath = Path.Combine(
            BuildEnvironment.SrcFolder,
            "_bin_core");

        foreach (var projectPath in projectPaths)
        {
            await DotnetNuGetTools.PackProjectAsync(
                projectPath,
                packageOutputPath,
                ProductInfo.Version,
                false);
        }

        foreach (var packagePath in Directory.GetFiles(packageOutputPath, "*.nupkg"))
        {
            IOTools.CopyFile(
                packagePath,
                Path.Combine(BuildEnvironment.SrcFolder, Path.GetFileName(packagePath)));
        }
    }

    private static async Task PackCliToolAsync()
    {
        IOTools.SetCurrentDirectory(BuildEnvironment.SrcFolder);

        await DotnetNuGetTools.PackProjectAsync(
            BuildEnvironment.CliToolCsprojPath, 
            BuildEnvironment.CliToolOutputPath,
            ProductInfo.Version,
            false);

        IOTools.CopyFile(
            BuildEnvironment.CliToolPackageOutputPath,
            BuildEnvironment.CliToolPackageTargetPath);
    }

    private static async Task GenerateDocAsync()
    {
        IOTools.SetCurrentDirectory(BuildEnvironment.RootFolder);

        await DotnetToolTools.InstallGlobalAsync("docfx");

        var docGenerateResult = await CommandTools.ExecuteCommandAsync("docfx docfx.json");
        if (docGenerateResult != 0)
        {
            throw new InvalidOperationException("Doc generate failed !!");
        }

        var packageOutputPath = Path.Combine(
            BuildEnvironment.SrcFolder,
            "_bin_api_reference");

        await IOTools.ClearPathAsync(packageOutputPath);

        var projectPaths = new[]
        {
            Path.Combine(
                BuildEnvironment.SrcFolder,
                "ZYC.Framework.Modules.ApiReference.Abstractions",
                "ZYC.Framework.Modules.ApiReference.Abstractions.csproj"),
            Path.Combine(
                BuildEnvironment.SrcFolder,
                "ZYC.Framework.Modules.ApiReference",
                "ZYC.Framework.Modules.ApiReference.csproj")
        };

        foreach (var projectPath in projectPaths)
        {
            await DotnetNuGetTools.PackProjectAsync(
                projectPath,
                packageOutputPath,
                ProductInfo.Version,
                false);
        }

        foreach (var packagePath in Directory.GetFiles(packageOutputPath, "*.nupkg"))
        {
            IOTools.CopyFile(
                packagePath,
                Path.Combine(BuildEnvironment.SrcFolder, Path.GetFileName(packagePath)));
        }
    }

    private static async Task BuildSolutionAsync(string tempSlnFileName)
    {
        IOTools.SetCurrentDirectory(BuildEnvironment.SrcFolder);

        BuildEnvironment.UpdateVersionProps();

        var globalJsonExists = File.Exists(BuildEnvironment.GlobalJsonPath);
        var originalGlobalJsonBytes = globalJsonExists
            ? await File.ReadAllBytesAsync(BuildEnvironment.GlobalJsonPath)
            : null;

        try
        {
            WriteAspireSdkGlobalJson();

            var csprojFiles = GetCsprojFilePaths(BuildEnvironment.SrcFolder);


            await IOTools.ClearPathAsync(BuildEnvironment.AppRootDirectoryPath);


            IOTools.DeleteFileIfExists(tempSlnFileName);
            ProjectTools.GenerateSln(csprojFiles, tempSlnFileName);


            var buildResult = await CommandTools.ExecuteCommandAsync($"dotnet build {tempSlnFileName} -c release");
            if (buildResult != 0)
            {
                throw new InvalidOperationException("Build failed !!");
            }


            IOTools.DeleteDirectoryIfExists(BuildEnvironment.LogPath);
            IOTools.DeleteDirectoryIfExists(BuildEnvironment.ProductPackagePath);
            IOTools.DeleteDirectoryIfExists(BuildEnvironment.NuGetCachePath);

            IOTools.DeleteDirectoryIfExists(BuildEnvironment.RuntimesPath_win_arm64);
            IOTools.DeleteDirectoryIfExists(BuildEnvironment.RuntimesPath_win10_arm64);
            IOTools.DeleteDirectoryIfExists(BuildEnvironment.RuntimesPath_win_x86);
            IOTools.DeleteDirectoryIfExists(BuildEnvironment.RuntimesPath_win10_x86);

            var pendingRemoveFiles = Directory.GetFiles(
                BuildEnvironment.OutputPath, "*.*", SearchOption.AllDirectories).Where(f => f.EndsWith(".pdb") ||
                f.EndsWith(".xml") || f.EndsWith(".txt") || f.EndsWith(".endpoints.json")
                || f.EndsWith(".runtime.json")).ToArray();

            foreach (var file in pendingRemoveFiles)
            {
                File.Delete(file);
            }
        }
        finally
        {
            DeleteGlobalJson(originalGlobalJsonBytes, globalJsonExists);
        }
    }


    private static string[] GetCsprojFilePaths(string projectRootFolder)
    {
        var allCsprojFiles = IOTools.GetAllCsprojFiles(projectRootFolder);

        var result = new List<string>();

        foreach (var file in allCsprojFiles)
        {
            if (file.EndsWith("_wpftmp.csproj", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var content = File.ReadAllText(file);
            //!WARNING Temp code(Shit design)
            if (content.Contains("<IgnoreFromPublish>true</IgnoreFromPublish>"))
            {
                continue;
            }

            if (file.Contains("ZYC.Framework.Build.InnoSetup"))
            {
                continue;
            }

            if (file.Contains("__PROJECT_NAME__"))
            {
                continue;
            }

            result.Add(file);
        }

        return result.ToArray();
    }

    private static void WriteAspireSdkGlobalJson()
    {
        JsonObject rootObject;
        if (File.Exists(BuildEnvironment.GlobalJsonPath))
        {
            var existingContent = File.ReadAllText(BuildEnvironment.GlobalJsonPath);
            rootObject = string.IsNullOrWhiteSpace(existingContent)
                ? new JsonObject()
                : JsonNode.Parse(existingContent) as JsonObject ?? new JsonObject();
        }
        else
        {
            rootObject = new JsonObject();
        }

        var msbuildSdks = rootObject["msbuild-sdks"] as JsonObject ?? new JsonObject();
        msbuildSdks["Aspire.AppHost.Sdk"] = BuildEnvironment.AspireVersion;
        rootObject["msbuild-sdks"] = msbuildSdks;

        // Force NuGetSdkResolver to resolve Aspire.AppHost.Sdk for CI-only temporary WPF projects.
        var globalJsonContent = rootObject.ToJsonString(new JsonSerializerOptions
        {
            WriteIndented = true
        }) + Environment.NewLine;

        File.WriteAllText(BuildEnvironment.GlobalJsonPath, globalJsonContent);
    }

    private static void DeleteGlobalJson(byte[]? originalGlobalJsonBytes, bool globalJsonExists)
    {
        if (globalJsonExists)
        {
            File.WriteAllBytes(BuildEnvironment.GlobalJsonPath, originalGlobalJsonBytes ?? Array.Empty<byte>());
            return;
        }

        IOTools.DeleteFileIfExists(BuildEnvironment.GlobalJsonPath);
    }


    private static async Task PackProductAsync()
    {
        IOTools.SetCurrentDirectory(BuildEnvironment.SrcFolder);

        var package = GetProductPackage();

        var packageContent = XmlTools.Serialize(package);
        packageContent = StringTools.ReplaceOnce(packageContent, "<license />", "");
        packageContent = StringTools.ReplaceOnce(packageContent, "<licenseUrl />", "");

        await DotnetNuGetTools.PackNuGetByZipAsync(package, () =>
        {
            IOTools.CopyDirectory(
                $"{BuildEnvironment.BuildProjectPath}\\build",
                $"{BuildEnvironment.OutputPath}\\build");

            IOTools.CopyFile(
                BuildEnvironment.NuGetPropsPath,
                $"{BuildEnvironment.OutputPath}\\build\\nuget.props");

            IOTools.CopyFile(
                BuildEnvironment.NuGetTargetsPath,
                $"{BuildEnvironment.OutputPath}\\build\\nuget.targets");

            IOTools.CopyFile(
                BuildEnvironment.BuildShaderTargetsPath,
                $"{BuildEnvironment.OutputPath}\\build\\BuildShader.targets");

            IOTools.CopyDirectory(
                $"{BuildEnvironment.BuildProjectPath}\\SharedSources",
                $"{BuildEnvironment.OutputPath}\\SharedSources");

            IOTools.CopyFile(
                BuildEnvironment.AppPngPath,
                $"{BuildEnvironment.OutputPath}\\app.png");
            IOTools.CopyFile(
                BuildEnvironment.NuGetREADMEPath,
                $"{BuildEnvironment.OutputPath}\\README.md");

            IOTools.CopyFiles(
                BuildEnvironment.OutputPath,
                BuildEnvironment.ProductPackagePath, false);

            File.WriteAllText(
                BuildEnvironment.ProductPackageNuspecPath,
                packageContent);
        });
    }

    private static Package GetProductPackage()
    {
        var group = new Group
        {
            TargetFramework = ProductInfoExtended.TargetFramework,
            Dependency =
            [
                // !WARNING When restoring packages from a local source, this section may cause some dependencies to be missing during restore.
                // Workarounds:
                // 1. Temporarily disable/recompile this step (comment out the regeneration).
                // 2. First restore all dependencies from nuget.org, then copy the restored
                //    packages into the local source before performing the local restore.
                new Dependency
                {
                    Id = "ZYC.CoreToolkit",
                    Version = BuildEnvironment.CoreToolkitVersion,
                    Exclude = "Build,Analyzers"
                },
                new Dependency
                {
                    Id = "ZYC.CoreToolkit.Extensions.Autofac",
                    Version = BuildEnvironment.CoreToolkitVersion,
                    Exclude = "Build,Analyzers"
                }
            ]
        };

        var dependencies = new Dependencies
        {
            Group = group
        };

        var metadata = new Metadata
        {
            Id = BuildEnvironment.ProductPackageId,
            Version = BuildEnvironment.BuildVersion,
            Authors = ProductInfo.Author,
            Copyright = ProductInfo.Copyright,
            Icon = "app.png",
            ProjectUrl = ProductInfoExtended.Repository,
            ReleaseNotes = GetPatchNote(),
            Description = ProductInfo.Description,
            Dependencies = dependencies
        };

        var package = new Package
        {
            XmlnsReplaceFlag = "http://schemas.microsoft.com/packaging/2012/06/nuspec.xsd",
            Metadata = metadata
        };

        return package;
    }

    private static string GetPatchNote()
    {
        return PatchNoteTools.GetPatchNote();
    }
}
