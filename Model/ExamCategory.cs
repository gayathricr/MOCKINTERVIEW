using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MockInterviewQ_A.Model
{
    public class ExamCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid examcategoryid {get; set;}
        public string examcategoryname {get; set;}
        
       
    }
}


