namespace manažer_hesel
{   /// <summary>
    /// clasa data store, stará se o vytváření 2 listů 
    /// <summary/>
    internal class DataStore
    {
        public List<Account> Accounts { get; set; } = new List<Account>();
        public List<Cards> Karty { get; set; } = new List<Cards>();
    }
}