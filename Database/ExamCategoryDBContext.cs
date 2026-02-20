using Microsoft.EntityFrameworkCore;
using MockInterviewQA.Model;
using MockInterviewQA.Model.Database;

namespace MockInterviewQ_A.Model.Database
{
    public class ExamCategoryDBContext : DbContext
    {
        public ExamCategoryDBContext(DbContextOptions<ExamCategoryDBContext> options) : base(options)
        {
        }
        public DbSet<ExamCategory> TblExamCategory { get; set; }
    }
}
