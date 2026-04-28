using System;
using System.Collections.Generic;

namespace SyncfusionGantt.Areas.SyncfusionGantt.Models
{
    public class SyncfusionGanttTaskDto
    {
        public int TaskID { get; set; }
        public string? UID { get; set; }
        public string? DisplayName { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string? Duration { get; set; }
        public decimal? Progress { get; set; }
        public string? Predecessor { get; set; }
        public string? ParentTaskID { get; set; }
        public string? LevelNo { get; set; }
        public string? Health { get; set; } // Drives conditional formatting in the Gantt UI
        public string? HealthMessage { get; set; }
        public List<int> ResourceIDs { get; set; } = new List<int>();
        public string? ComponentName { get; set; }
        public string? ComponentUID { get; set; }
        
        // Data points for integrated cost and resource analytics
        public string? RICSCostCode { get; set; }
        public decimal? EstimatedQty { get; set; }
        public decimal? PlannedQty { get; set; }
        public decimal? ActualQty { get; set; }
        public decimal? EstimatedCost { get; set; }
        public decimal? PlannedCost { get; set; }
        public decimal? ActualCost { get; set; }
        public string? TaskType { get; set; }
        public string? TaskFunction { get; set; }
        public bool IsManual { get; set; }
        public DateTime? RecordModified { get; set; }
    }

    public class ProjectDataResponse
    {
        public List<SyncfusionGanttTaskDto> Tasks { get; set; } = new List<SyncfusionGanttTaskDto>();
        public object? Resources { get; set; }
        public object? VersionData { get; set; }
        public object? Baselines { get; set; }
    }
}
