namespace manažer_hesel
{
    internal class DataStore
    {
        public List<Account> Accounts { get; set; } = new List<Account>();
        public List<Cards> Karty { get; set; } = new List<Cards>();
    }
}