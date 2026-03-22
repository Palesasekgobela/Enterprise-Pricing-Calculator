using System.ComponentModel.DataAnnotations;

namespace Calculator.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal VAT { get; set; }
        public decimal FinalTotal { get; set; }

        public DateTime Date { get; set; }= DateTime.Now;


    }
}
