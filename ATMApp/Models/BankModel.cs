using System.Collections.Generic;

namespace ATMApp.Models
{
    public class Bank : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
    }
}
