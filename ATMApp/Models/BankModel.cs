namespace ATMApp.Models
{
    public class Bank : BaseModel
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }

        public List<User> Users { get; set; } = new List<User>();

        public Bank(string name, string address, string contact)
        {
            Name = name;
            Address = address;
            Contact = contact;
        }
    }
}
