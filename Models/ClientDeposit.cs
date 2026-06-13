namespace made_api.Models {
    public class ClientDeposit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CustomerData { get; set; }
        public decimal Balance { get; set; }
        public string LastNote { get; set; }
    }
}