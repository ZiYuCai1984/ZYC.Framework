using System.Reflection;
using Autofac;
using ZYC.CoreToolkit;
using ZYC.CoreToolkit.Abstractions.Settings;
using ZYC.Framework.Abstractions.Config.Attributes;
using ZYC.Framework.Modules.Secrets.Abstractions;

namespace ZYC.Framework.Modules.Settings;

public partial class SettingsManager
{
    public async Task ResetStatesAsync()
    {
        await Task.CompletedTask;
        ResetObjects(LifetimeScope.Resolve<IState[]>());
    }

    public async Task ResetConfigsAsync()
    {
        await Task.CompletedTask;
        ResetObjects(Configs);
    }

    public async Task ResetSecretsAsync()
    {
        await Task.CompletedTask;
        ResetObjects(LifetimeScope.Resolve<ISecretsManager>().GetSecretsConfigs());
    }

    private static void ResetObjects(object[] targets)
    {
        foreach (var target in targets)
        {
            var type = target.GetType();
            if (type.ExistAttribute<SkipResetAttribute>())
            {
                continue;
            }

            var defaults = Activator.CreateInstance(type);
            if (defaults == null)
            {
                continue;
            }

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!property.CanRead || !property.CanWrite || property.GetIndexParameters().Length != 0 ||
                    property.ExistAttribute<SkipResetAttribute>())
                {
                    continue;
                }

                property.SetValue(target, property.GetValue(defaults));
            }
        }
    }
}
