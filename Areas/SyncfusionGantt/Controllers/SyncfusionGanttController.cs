using SyncfusionGantt.Areas.SyncfusionGantt.Interfaces;
using SyncfusionGantt.Areas.SyncfusionGantt.Models;
using Microsoft.AspNetCore.Mvc;

namespace SyncfusionGantt.Areas.SyncfusionGantt.Controllers
{
    [Area("SyncfusionGantt")]
    [Route("[area]/[controller]/[action]")]
    public class SyncfusionGanttController : Controller
    {
        private readonly ISyncfusionGanttService _projectService;
        private readonly ILogger<SyncfusionGanttController> _logger;
        private readonly IConfiguration _configuration;

        public SyncfusionGanttController(ISyncfusionGanttService projectService, ILogger<SyncfusionGanttController> logger, IConfiguration configuration)

        {
            _projectService = projectService ?? throw new ArgumentNullException(nameof(projectService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        [HttpGet]

        public IActionResult Index(string? versionUid = null)
        {
            ViewBag.SyncfusionLicense = _configuration["SyncfusionLicense"];
            return View();
        }

        [HttpPost]

        [ProducesResponseType(typeof(ProjectDataResponse), 200)]
        public async Task<IActionResult> GetProjectTasks([FromForm] string projectUid, [FromForm] string version, CancellationToken ct)
        {
            try
            {
                var data = await _projectService.GetProjectDataAsync(projectUid, version, ct);
                return Json(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching project tasks for Project: {ProjectUid}", projectUid);
                return StatusCode(500, "Internal server error while fetching project data.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveTask([FromBody] SyncfusionGanttTaskDto task, CancellationToken ct)
        {
            try
            {
                if (task == null) return BadRequest("Task data is null.");

                var success = await _projectService.SaveTaskAsync(task, task.ResourceIDs, ct);
                return success ? Ok(new { Guid = Guid.NewGuid().ToString() }) : StatusCode(500, "Failed to save task.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving task: {TaskId}", task?.TaskID);
                return StatusCode(500, "Internal server error while saving task.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTasks([FromBody] List<string> uids, CancellationToken ct)
        {
            try
            {
                if (uids == null || uids.Count == 0) return BadRequest("No task UIDs provided.");

                var success = await _projectService.DeleteTasksAsync(uids, ct);
                return success ? Ok() : StatusCode(500, "Failed to delete tasks.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tasks count: {Count}", uids?.Count);
                return StatusCode(500, "Internal server error while deleting tasks.");
            }
        }
    }
}
