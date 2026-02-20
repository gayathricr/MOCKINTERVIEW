using Microsoft.EntityFrameworkCore;
using MockInterviewQ_A.Model.Database;
using MockInterviewQ_A.Model;

namespace MockInterviewQ_A.Database
{
    public class MockTestDBContext : DbContext
    {
        public MockTestDBContext(DbContextOptions<MockTestDBContext> options) : base(options)

        {
        }
        public DbSet<MockTest> TblMockTest { get; set; }



    }
}
