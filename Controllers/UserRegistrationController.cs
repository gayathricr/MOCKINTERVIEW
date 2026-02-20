using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MockInterviewQ_A.Model.Database;
using Microsoft.EntityFrameworkCore;
using MockInterviewQA.Model;
using MockInterviewQA.Model.Database;
using MockInterviewQ_A.Model;


namespace MockInterviewQ_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRegistrationController : ControllerBase
    {
        private readonly UserRegistrationDBContext userregdbcontext;
        public UserRegistrationController(UserRegistrationDBContext userregistrationdbcontext)
        {
            this.userregdbcontext = userregistrationdbcontext;
        }

        [HttpGet]  //view Data
        public async Task<IActionResult> GetUserRegistration()
        {
            var TblUserRegistration = await userregdbcontext.TblUserRegistration.ToListAsync();
            return Ok(TblUserRegistration);
        }

        
        [HttpPost("CreateUserRegistration")]   //Insert Data.
        public async Task<IActionResult> CreateUserRegistration([FromBody] UserRegistration userreg)
        {

            userreg.userid = Guid.NewGuid();
            userregdbcontext.TblUserRegistration.Add(userreg);
            await userregdbcontext.SaveChangesAsync();
            return Ok(userreg);
        }

        [HttpPut]   //Update Data
        [Route("{userid:guid}")]
        public async Task<IActionResult> UpdateUserRegistration([FromRoute] Guid userid, [FromBody] UserRegistration userreg)
        {
            var uregistration = await userregdbcontext.TblUserRegistration.FirstOrDefaultAsync(b => b.userid == userid);
            if (uregistration != null)
            {
                uregistration.userregno = userreg.userregno;
                uregistration.userregname = userreg.userregname;
                uregistration.usermailid = userreg.usermailid;
                uregistration.usermobileno = userreg.usermobileno;
                uregistration.usercategory = userreg.usercategory;
                await userregdbcontext.SaveChangesAsync();

                return Ok(uregistration);
            }
            else
            {
                return NotFound("Data Mismatched");
            }
        }

        [HttpDelete]  //Delete Data
        [Route("{userid:guid}")]

        public async Task<IActionResult> DeleteUserRegistration([FromRoute] Guid userid)
        {
            var uregistration = await userregdbcontext.TblUserRegistration.FirstOrDefaultAsync(b => b.userid == userid);
            if (uregistration != null)
            {
                userregdbcontext.TblUserRegistration.Remove(uregistration);
                await userregdbcontext.SaveChangesAsync();

                return Ok(uregistration);

            }
            else
            {
                return NotFound("Data Mismatched");
            }
        }
    }
}