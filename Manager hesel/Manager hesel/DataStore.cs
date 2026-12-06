namespace manažer_hesel
{
    internal class DataStore
    {
        public List<Account> Accounts { get; set; } = new List<Account>();
        public List<Card> Cards { get; set; } = new List<Card>();
    }
}