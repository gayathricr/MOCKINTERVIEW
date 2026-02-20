using Microsoft.EntityFrameworkCore;
using MockInterviewQ_A.Model;

namespace MockInterviewQ_A.Database
{
    public class AddQuestionsDBContext : DbContext
    {
        public AddQuestionsDBContext(DbContextOptions<AddQuestionsDBContext>options) : base(options) 
        {
        }
        public DbSet<AddQuestions> TblAddQuestions { get; set; }
    }
}
