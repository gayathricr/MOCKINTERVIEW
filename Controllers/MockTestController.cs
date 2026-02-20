using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MockInterviewQ_A.Database;
using MockInterviewQ_A.Model;
using MockInterviewQ_A.Model.Database;
using Google.Apis.Sheets.v4.Data;
using System.Text.Json;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MockInterviewQ_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MockTestController : ControllerBase

    {
        private readonly IConfiguration _configuration;

        public MockTestController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private readonly GoogleSheetService _sheetService;
        private readonly MockTestDBContext mcktstdbcontext;
        
        [HttpGet("GetScores")]
        public async Task<IActionResult> GetScores()
        {
            var scores = await _sheetService.GetFormScoresAsync();
            Console.WriteLine("Fetched Scores: " + JsonConvert.SerializeObject(scores));
            return Ok(new { message = "Scores:", scores });
            /*  var sheetService = new GoogleSheetService();
              var data = await sheetService.GetFormScoresAsync();
             // var scores = await _sheetService.GetFormScoresAsync();
              var scores = new List<object>();
              foreach (var row in data)
              {
                  if (row.Count >= 5)
                  {
                      scores.Add(new { Name = row[0], Email = row[1], Score = row[4] });
                  }
              }
              return Ok(scores);  */
        }
        public MockTestController(MockTestDBContext mocktestdbcontext, GoogleSheetService sheetService)
        {
            this.mcktstdbcontext = mocktestdbcontext;
            _sheetService = sheetService;
        }

        [HttpGet]  //view Data
        public async Task<IActionResult> GetMockTest()
        {
            var TblMockTest = await mcktstdbcontext.TblMockTest.ToListAsync();
            return Ok(TblMockTest);
        }
        [HttpGet("download-question/{filename}")]
        public IActionResult GetMockTest(string filename)
        {
            var filePath = Path.Combine("Uploads", filename);
            Console.WriteLine($"Looking for file at: {filePath}");

            if (!System.IO.File.Exists(filePath))
            {
                Console.WriteLine("File not found!");
                return NotFound(new { message = $"File '{filename}' not found." });
            }

            var contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType, filename);
        }
        [HttpPost("PostScore")]
        public IActionResult PostScore([FromBody] MockTest score)
        {
            var scores =  _sheetService.GetFormScoresAsync();
            // logic to save score
            return Ok(new
            {
                message = "Test Completed Successfully.",scores
            });
        }

        [HttpPost("SubmitAnswers")]
        public async Task<IActionResult> SubmitAnswers([FromBody] MockTest mcktst)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = "INSERT INTO TblFormResults" +
                " (mocktestid, mocktestno, questionnumber, questionname, questionlink, username,userregno,  usermailid, userexamdate,  usermark)" +
                " VALUES (@mocktestid, @mocktestno, @questionnumber, @questionname, @questionlink, @username, @userregno, @usermailid," +
                " @userexamdate, @usermark)";
                SqlCommand cmd = new SqlCommand(query, conn);
                mcktst.mocktestid = Guid.NewGuid();
                cmd.Parameters.AddWithValue("@Email", mcktst.usermailid);
                cmd.Parameters.AddWithValue("@TotalPoints", mcktst.usermark);                
                conn.Open();
                await cmd.ExecuteNonQueryAsync();                
                conn.Close();
                return Ok(new
                {
                    message = "Test  Successfully.",
                    testId = mcktst.mocktestid,
                    testno = mcktst.mocktestno
                });
            }

           /*  mcktst.mocktestid = Guid.NewGuid();                
            mcktst.userexamdate = DateOnly.FromDateTime(DateTime.Now);
            mcktstdbcontext.TblMockTest.Add(mcktst);
            await mcktstdbcontext.SaveChangesAsync();
            return Ok(new
            {
                message = "Test Completed Successfully.",
                testId = mcktst.mocktestid
            }); */
        }
          
        [HttpPost("autosave")]
        public async Task<IActionResult> AutoSave([FromBody] MockTest mcktst)
        {
            mcktst.mocktestid = Guid.NewGuid();  // Assuming ID is generated on submission
            mcktstdbcontext.TblMockTest.Add(mcktst);
            await mcktstdbcontext.SaveChangesAsync();
            return Ok(mcktst);
           // return Ok(new { message = "Draft saved successfully." });
        }
        [HttpPost("CreateMockTest")]   //Insert Data
        //[Route("api/CreateMockTest")]

        public async Task<IActionResult> CreateMockTest([FromBody] MockTest mcktst)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = "INSERT INTO TblFormResults" +
                " (mocktestid, mocktestno, questionnumber, questionname, questionlink, username,userregno,  usermailid, userexamdate,  usermark)" +
                " VALUES (@mocktestid, @mocktestno, @questionnumber, @questionname, @questionlink, @username, @userregno, @usermailid," +
                " @userexamdate, @usermark)";
                SqlCommand cmd = new SqlCommand(query, conn);
                mcktst.mocktestid = Guid.NewGuid();

                cmd.Parameters.AddWithValue("mocktestid", mcktst.mocktestno);
                cmd.Parameters.AddWithValue("mocktestno", mcktst.mocktestno);
                cmd.Parameters.AddWithValue("questionnumber", mcktst.questionnumber);
                cmd.Parameters.AddWithValue("questionname", mcktst.questionname);
                cmd.Parameters.AddWithValue("questionlink", mcktst.questionlink);
                cmd.Parameters.AddWithValue("username", mcktst.username);
                cmd.Parameters.AddWithValue("userregno", mcktst.userregno);
                cmd.Parameters.AddWithValue("userexamdate", mcktst.userexamdate);
                cmd.Parameters.AddWithValue("@Email", mcktst.usermailid);
                cmd.Parameters.AddWithValue("@TotalPoints", mcktst.usermark);
                conn.Open();
                await cmd.ExecuteNonQueryAsync();
                conn.Close();
                return Ok(new
                {
                    message = "Test  Successfully.",
                    testId = mcktst.mocktestid,
                    testno = mcktst.mocktestno
                });
            }
            /*  var scores = await _sheetService.GetFormScoresAsync();           
             mcktst.mocktestid = Guid.NewGuid();
             mcktst.userexamdate = DateOnly.FromDateTime(DateTime.Now);
             mcktstdbcontext.TblMockTest.Add(mcktst);
             await mcktstdbcontext.SaveChangesAsync();
             return Ok(new
             {
                 message = "Test Completed Successfully.",
                 scores,
                 testId = mcktst.mocktestid
             });    */
        }

        [HttpPut]   //Update Data
        [Route("{mocktestid:guid}")]
        public async Task<IActionResult> UpdateMockTest([FromRoute] Guid mocktestid, [FromBody] MockTest mcktst)
        {
            var mktest = await mcktstdbcontext.TblMockTest.FirstOrDefaultAsync(mt => mt.mocktestid == mocktestid);
            if (mktest != null)
            {
                mktest.mocktestno = mcktst.mocktestno;
                mktest.username = mcktst.username;
                mktest.userregno = mcktst.userregno;
                mktest.questionlink = mcktst.questionlink;
                mktest.questionname = mcktst.questionname;
                mktest.questionnumber = mcktst.questionnumber;
                mktest.usermailid = mcktst.usermailid;
                mktest.usermark = mcktst.usermark;
                mktest.userexamdate = mcktst.userexamdate;
                await mcktstdbcontext.SaveChangesAsync();

                return Ok(mktest);
            }
            else
            {
                return NotFound("Data Mismatched");
            }
        }

        [HttpDelete]  //Delete Data
        [Route("{mocktestid:guid}")]

        public async Task<IActionResult> DeleteMockTest([FromRoute] Guid mocktestid)
        {
            var mktest = await mcktstdbcontext.TblMockTest.FirstOrDefaultAsync(mt => mt.mocktestid == mocktestid);
            if (mktest != null)
            {
                mcktstdbcontext.TblMockTest.Remove(mktest);
                await mcktstdbcontext.SaveChangesAsync();

                return Ok(mktest);

            }
            else
            {
                return NotFound("Data Mismatched");
            }
        }              
    }
}
