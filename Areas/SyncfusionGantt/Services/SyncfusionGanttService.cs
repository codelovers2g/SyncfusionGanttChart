using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SyncfusionGantt.Areas.SyncfusionGantt.Interfaces;
using SyncfusionGantt.Areas.SyncfusionGantt.Models;
using Microsoft.Extensions.Logging;

namespace SyncfusionGantt.Areas.SyncfusionGantt.Services
{
    public class SyncfusionGanttService : ISyncfusionGanttService
    {
        private readonly ILogger<SyncfusionGanttService> _logger;
        // Placeholder for data persistence layer to support future DB integration

        public SyncfusionGanttService(ILogger<SyncfusionGanttService> logger)
        {
            _logger = logger;
        }

        public async Task<ProjectDataResponse> GetProjectDataAsync(string projectUid, string? versionUid, CancellationToken ct)
        {
            _logger.LogInformation("Fetching project data for {ProjectUid}, Version: {VersionUid}", projectUid, versionUid);

            // Static data serves as a baseline for UI development until API is finalized
            var tasks = new List<SyncfusionGanttTaskDto>
            {
                new SyncfusionGanttTaskDto { 
                    TaskID = 1, 
                    DisplayName = "Project Initiation", 
                    StartDateTime = DateTime.Now.AddDays(-5), 
                    EndDateTime = DateTime.Now.AddDays(-3), 
                    Progress = 1.0m,
                    Health = "positive"
                },
                new SyncfusionGanttTaskDto { 
                    TaskID = 2, 
                    DisplayName = "Market Research", 
                    ParentTaskID = "1",
                    StartDateTime = DateTime.Now.AddDays(-3), 
                    EndDateTime = DateTime.Now.AddDays(2), 
                    Progress = 0.6m,
                    Health = "neutral"
                },
                new SyncfusionGanttTaskDto { 
                    TaskID = 3, 
                    DisplayName = "Competitor Analysis", 
                    ParentTaskID = "2",
                    StartDateTime = DateTime.Now.AddDays(-2), 
                    EndDateTime = DateTime.Now.AddDays(1), 
                    Progress = 0.4m,
                    Health = "negative",
                    HealthMessage = "Delayed due to resource availability"
                },
                new SyncfusionGanttTaskDto { 
                    TaskID = 4, 
                    DisplayName = "Design Phase", 
                    StartDateTime = DateTime.Now.AddDays(2), 
                    EndDateTime = DateTime.Now.AddDays(15), 
                    Progress = 0.1m,
                    Health = "positive"
                }
            }; 
            
            return await Task.FromResult(new ProjectDataResponse
            {
                Tasks = tasks,
                Resources = new List<object> { new { ID = 1, DisplayName = "John Doe" }, new { ID = 2, DisplayName = "Jane Smith" } },
                VersionData = new { UID = versionUid ?? Guid.NewGuid().ToString(), DisplayName = "Enterprise Demo Version" },
                Baselines = new List<object>()
            });
        }

        public async Task<bool> SaveTaskAsync(SyncfusionGanttTaskDto taskDto, List<int> resourceIds, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Saving task: {DisplayName} (UID: {UID})", taskDto.DisplayName, taskDto.UID);
                
                // Ensures data integrity before attempting persistence
                if (string.IsNullOrEmpty(taskDto.DisplayName)) return false;

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save task {UID}", taskDto.UID);
                return false;
            }
        }

        public async Task<bool> DeleteTasksAsync(List<string> uids, CancellationToken ct)
        {
            _logger.LogInformation("Deleting {Count} tasks", uids.Count);
            return await Task.FromResult(true);
        }

        public async Task<SyncfusionGanttTaskDto> GetTaskByIdAsync(string uid, CancellationToken ct)
        {
            return await Task.FromResult(new SyncfusionGanttTaskDto());
        }
    }
}
