namespace EBankORM.Models
{
    public class Credit
    {
        public int Id { get; set; }
        public double Duration { get; set; }
        public double Percentage { get; set; }
        public double Amount { get; set; }
        public int CreditTypeId { get; set; }
        public CreditType CreditType { get; set; }//Data Annotation
    }
}
