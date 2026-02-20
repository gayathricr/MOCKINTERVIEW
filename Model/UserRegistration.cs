using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MockInterviewQ_A.Model
{
    public class UserRegistration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid userid { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int32 userregno { get; set; }

        public string userregname { get; set; }
        public string usermailid { get; set; }
        public Int32 usermobileno { get; set; }
        public string usercategory { get; set; }
    }
}
