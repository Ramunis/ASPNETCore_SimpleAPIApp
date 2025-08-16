namespace ASPNetApp.Models
{
    public class Debtor
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public int Debt { get; set; }
        public DateOnly Date { get; set; }
    }
}
