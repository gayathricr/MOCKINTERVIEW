using Microsoft.EntityFrameworkCore;

namespace MockInterviewQA.Model.Database
{
    public class LoginDBContext : DbContext
    {
        public LoginDBContext(DbContextOptions<LoginDBContext> options) : base(options)
        { 
        }
        public DbSet<Login> TblLogin { get; set; }

        

    }
}
