namespace TicketsAndFans.Model
{
    public class Ticket
    {
        private Guid Id { get; set; }
        private decimal Price { get; set; }
        private Guid CodeStar { get; set; }
        private DateTime Created { get; set; }
        private string Description { get; set; }

        public Ticket(Guid id, decimal price, Guid codeStar, DateTime created, string description)
        {
            Id = id;
            Price = price;
            CodeStar = codeStar;
            Created = created;
            Description = description;
        }

        public bool UpdatePrice(decimal newPrice)
        {
            if (newPrice < Price)
                return false;

            Price = newPrice;
            return true;
        }

        public Guid GetCodeStar()
        {
            return CodeStar;
        }

        public bool IsValid()
        {
            return Id != Guid.Empty && Created <= DateTime.Today;
        }

        public override string ToString()
        {
            return $"Ticket ID: {Id}, Price: {Price}, CodeStar: {CodeStar}, Created: {Created}, Description: {Description}";
        }
    }
}
