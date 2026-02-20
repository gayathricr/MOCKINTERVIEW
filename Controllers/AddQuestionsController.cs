using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MockInterviewQ_A.Database;
using MockInterviewQ_A.Model;
using MockInterviewQ_A.Model.Database;
using MockInterviewQA.Model.Database;
using MockInterviewQA.Model;

namespace MockInterviewQ_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddQuestionsController : ControllerBase
    {
        private readonly AddQuestionsDBContext addqustndbcontext;
        public AddQuestionsController(AddQuestionsDBContext addquestiondbcontext)
        {
            this.addqustndbcontext = addquestiondbcontext;
        }

        [HttpPost("CreateAddQuestions")]   //Insert Data
        public async Task<IActionResult> CreateAddQuestions([FromBody] AddQuestions addques)
        {
            addques.questionid = Guid.NewGuid();
            await addqustndbcontext.TblAddQuestions.AddAsync(addques);
            await addqustndbcontext.SaveChangesAsync();
            return Ok(addques);
        }


        [HttpGet]  //view Data
        public async Task<IActionResult> GetAddQuestions()
        {
            var TblAddQuestions = await addqustndbcontext.TblAddQuestions.ToListAsync();
            return Ok(TblAddQuestions);
        }

       
        [HttpPut]   //Update Data
        [Route("{questionid:guid}")]
        public async Task<IActionResult> UpdateAddQuestions([FromRoute] Guid questionid, [FromBody] AddQuestions addques)
        {
            var addquestion = await addqustndbcontext.TblAddQuestions.FirstOrDefaultAsync(aq => aq.questionid == questionid);
            if (addquestion != null)
            {
                addquestion.questionnumber = addques.questionnumber;
                addquestion.questionlink = addques.questionlink;
                addquestion.questionname = addques.questionname;
                addquestion.questionlevel = addques.questionlevel;
                await addqustndbcontext.SaveChangesAsync();
                return Ok(addquestion);
            }
            else
            {
                return NotFound("Incorrect Data");
            }
        }

        [HttpDelete]  //Delete Data
        [Route("{questionid:guid}")]
        public async Task<IActionResult> DeleteAddQuestions([FromRoute] Guid questionid)
        {
            var addquestion = await addqustndbcontext.TblAddQuestions.FirstOrDefaultAsync(a => a.questionid == questionid);
            if (addquestion != null)
            {
                addqustndbcontext.TblAddQuestions.Remove(addquestion);
                await addqustndbcontext.SaveChangesAsync();
                return Ok(addquestion);
            }
            else
            {
                return NotFound("incorrect Data");
            }
        }
    }
}

/*  
    
        [HttpPut("update-file/{questionId}")]
        public async Task<IActionResult> UpdateFile(Guid questionId, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded.");
                }

                // Allowed file types
                var allowedTypes = new[]
                {
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

                if (!allowedTypes.Contains(file.ContentType))
                {
                    return BadRequest("Only Word documents are allowed.");
                }

                // Define upload path
                // var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                //var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "questions");
                //if (!Directory.Exists(uploadPath))
                //{   Directory.CreateDirectory(uploadPath);  }

                // Use question ID to determine filename (ensures uniqueness)
var originalFileName = Path.GetFileName(file.FileName); // 👈 this strips out fakepath
var fileName = $"{questionId}_{originalFileName}";
var filePath = fileName;

                // Overwrite existing file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Optionally, update file path in the database if needed
                var question = await addqustndbcontext.TblAddQuestions.FindAsync(questionId);
                if (question != null)
                {
                    question.questionlink = filePath; // Assuming you have a FilePath column
                    await addqustndbcontext.SaveChangesAsync();
                }

                return Ok(new { message = "File updated successfully", fileName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        } */

/*  // Upload File
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            var filePath = Path.Combine("Uploads", file.FileName);

            // Ensure the folder exists
            Directory.CreateDirectory("Uploads");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { message = "File uploaded successfully!" });
        }  */
