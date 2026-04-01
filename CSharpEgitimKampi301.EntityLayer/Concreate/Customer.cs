using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.EntityLayer.Concreate
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerDistrict { get; set; }
        public string CustomerCity { get; set; }

        public List<Order> Orders { get; set; }
        //CustomerStatus update-databse dedikten sonra yaptık yani unuttuk bunun için package manager console açtık ve add-migration mig1 ile veritabanına eklemek için ben hazır olduğumuzu söyledik 2026...._mig1.cs ile sonra update-database dedikten sonra güncellecektir.
        public bool CustomerStatus { get; set; }
    }
}
