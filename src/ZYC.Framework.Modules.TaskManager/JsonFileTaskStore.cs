using System.IO;
using ZYC.CoreToolkit.Extensions.Autofac.Attributes;
using ZYC.CoreToolkit.Extensions.Persistence;
using ZYC.Framework.Core;
using ZYC.Framework.Modules.TaskManager.Abstractions;

namespace ZYC.Framework.Modules.TaskManager;

[RegisterSingleInstanceAs(typeof(ITaskStore))]
internal sealed class JsonFileTaskStore : ITaskStore
{
    public JsonFileTaskStore(IDataFileManager dataFileManager)
    {
        TasksFile = dataFileManager.OpenJsonFile(new JsonFileOptions<List<TaskRecord>>
        {
            Path = Path.Combine(dataFileManager.GetDirectory(typeof(JsonFileTaskStore)), "tasks.json"),
            TypeInfo = TaskManagerJsonContext.Default.ListTaskRecord
        });
    }

    private JsonFile<List<TaskRecord>> TasksFile { get; }

    public Task<IReadOnlyList<TaskRecord>> LoadAllAsync(CancellationToken ct)
    {
        return TasksFile.ReadAsync<IReadOnlyList<TaskRecord>>(records => records.ToArray(), ct);
    }

    public Task SaveAllAsync(IReadOnlyList<TaskRecord> records, CancellationToken ct)
    {
        return TasksFile.SetAsync(records.ToList(), ct);
    }
}
