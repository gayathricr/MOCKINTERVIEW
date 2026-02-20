using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MockInterviewQA.Model
{
    public class Login
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid id { get; set; }
       // public Int64 loginnumber { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string category { get; set; }
        public int usernumber { get; set; }
     
             
    }
}
