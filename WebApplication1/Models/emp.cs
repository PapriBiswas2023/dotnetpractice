using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class emp
    {
        public int f_id { get; set; }
        public string fname { get; set; }

        public string lname { get; set; }

        public int salary { get; set; }
        [DataType(DataType.Date)]
         public  DateTime hire_date { get; set; }= DateTime.Now;
    }
}
