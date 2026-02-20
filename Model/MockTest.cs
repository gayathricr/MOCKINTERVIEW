using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MockInterviewQ_A.Model
{
    public class MockTest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid mocktestid {  get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int mocktestno { get; set; }
        public Int32 questionnumber { get; set; }
        public string questionname { get; set; }

        public string questionlink { get; set; }
        public string username { get; set; }
        public string userregno { get; set; }
         public string usermailid { get; set; }
        public DateOnly userexamdate { get; set; }
        public Int32 usermark {  get; set; }    



    }
}



/*  mocktestid: string,
mocktestno : Int32Array,
questionnumber : Int32Array
questionname : string,
questionlink : string,
username : string,
userregno : string  */