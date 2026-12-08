using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LINQModule.Library
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string Reader { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
