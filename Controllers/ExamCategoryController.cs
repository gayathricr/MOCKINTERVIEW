using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MockInterviewQ_A.Migrations.ExamCategoryDB;
using MockInterviewQ_A.Model;
using MockInterviewQ_A.Model.Database;
using MockInterviewQA.Model.Database;
using MockInterviewQA.Model;


namespace MockInterviewQ_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamCategoryController : ControllerBase
    {
        private readonly ExamCategoryDBContext examctrydbContext;

        public ExamCategoryController(ExamCategoryDBContext examcategorydbContext)
        {
            this.examctrydbContext = examcategorydbContext;
        }

        [HttpGet]  //view Data
        public async Task<IActionResult> GetExamCategory()
        {
            var TblExamCategory = await examctrydbContext.TblExamCategory.ToListAsync();
            return Ok(TblExamCategory);
        }

        
        //[HttpPost]   //Insert Data
        [HttpPost("CreateExamCategory")] //Insert Data
        public async Task<IActionResult> CreateExamCategory([FromBody] ExamCategory examcategory)
        {
             examcategory.examcategoryid = Guid.NewGuid();                     
            examctrydbContext.TblExamCategory.Add(examcategory);
            await examctrydbContext.SaveChangesAsync();
            return Ok(examcategory);                     
        }

        [HttpPut]   //Update Data
        [Route("{examcategoryid:guid}")]
        public async Task<IActionResult> UpdateExamCategory([FromRoute] Guid examcategoryid, [FromBody] ExamCategory examcategory)
        {
            var examctgry = await examctrydbContext.TblExamCategory.FirstOrDefaultAsync(ec => ec.examcategoryid == examcategoryid);
            if (examctgry != null)
            {
                examctgry.examcategoryname = examcategory.examcategoryname;
               
                await examctrydbContext.SaveChangesAsync();

                return Ok(examctgry);
            }
            else
            {
                return NotFound("Data Mismatched");
            }
        }

        [HttpDelete]  //Delete Data
        [Route("{examcategoryid:guid}")]

        public async Task<IActionResult> DeleteExamCategory([FromRoute] Guid examcategoryid)
        {
            var examctgry = await examctrydbContext.TblExamCategory.FirstOrDefaultAsync(b => b.examcategoryid == examcategoryid);
            if (examctgry != null)
            {
                examctrydbContext.TblExamCategory.Remove(examctgry);
                await examctrydbContext.SaveChangesAsync();

                return Ok(examctgry);

            }
            else
            {
                return NotFound("Data Mismatched");
            }
        }
    }
}
