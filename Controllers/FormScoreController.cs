using Microsoft.AspNetCore.Mvc;

namespace MockInterviewQ_A.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FormScoreController : ControllerBase
    {
        private readonly GoogleSheetService _sheetService;

        public FormScoreController(GoogleSheetService sheetService)
        {
            _sheetService = sheetService;
        }

        [HttpGet("scores")]
        public async Task<IActionResult> GetScores()
        {
            var scores = await _sheetService.GetFormScoresAsync();
            return Ok(scores);
        }
    }
}
