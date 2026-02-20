using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MockInterviewQ_A.Model
{
    public class AddQuestions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid questionid { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int32 questionnumber { get; set; }
        public string questionlink  { get; set; }
        public string questionname { get; set; }
        public string questionlevel { get; set; }
        
    }
}
