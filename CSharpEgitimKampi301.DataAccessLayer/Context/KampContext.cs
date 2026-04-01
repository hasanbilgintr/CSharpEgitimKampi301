using CSharpEgitimKampi301.EntityLayer.Concreate;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.DataAccessLayer.Context
{
    //iki nokta DbContext yazıp ctrl + . yaptık ardından install package "EntityFramework" seçip tıkladık ve yüklenmiş oldu
    public class KampContext: DbContext
    {
        //Category sınıf adıdır c#ta , Categories ise sql tablo adı diye geçicektir.
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }
    }
}
