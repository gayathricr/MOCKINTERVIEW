using Microsoft.EntityFrameworkCore;
using MockInterviewQA.Model;
using MockInterviewQA.Model.Database;

namespace MockInterviewQ_A.Model.Database
{
    public class UserRegistrationDBContext : DbContext
    {

        public UserRegistrationDBContext(DbContextOptions<UserRegistrationDBContext> options) : base(options)
            
        {
        }
        public DbSet<UserRegistration> TblUserRegistration { get; set; }



    }
}
