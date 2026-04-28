using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SyncfusionGantt.Areas.SyncfusionGantt.Models;

namespace SyncfusionGantt.Areas.SyncfusionGantt.Interfaces
{
    public interface ISyncfusionGanttService
    {
        Task<ProjectDataResponse> GetProjectDataAsync(string projectUid, string? versionUid, CancellationToken ct);
        Task<bool> SaveTaskAsync(SyncfusionGanttTaskDto taskDto, List<int> resourceIds, CancellationToken ct);
        Task<bool> DeleteTasksAsync(List<string> uids, CancellationToken ct);
        Task<SyncfusionGanttTaskDto> GetTaskByIdAsync(string uid, CancellationToken ct);
    }
}
