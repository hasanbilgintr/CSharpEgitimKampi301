using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.EntityLayer.Concreate
{
    public  class Category
    {
        //id başında olması şart yoksa migration hata verir.class ismi Category , ilk prob CategoryId olmak zorunda
        //properler prob diye hemen açılır
        public int  CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool CategoryStatus { get; set; }

        public List<Product> Products { get; set; }

    }
}

/*
-Blank Solution olarak proje açıldı ,
-EntityLayer ise Solition sağ ile add, new project Class Library (.NET Framework) ile CSharpEgitimKampi301.EntityLayer ismi açılmıştır.  (Class1 silindi)
-EntityLayerde add ile New folder ile klasör açıldı.
-Access Modifiers (Erişim Blirleyiciler) a)Public (heryerden ulaşılabilen), b)Private (sadece kendi sayfanda erişilebilen), c)Internal (bulunduğu katmandan erişim izni veriyor,yani bulunduğu proje içinden), d)Protected (bir sınıf o sınıfı miras alınan yerlerden erişim izni alır)
-Field-Variable-Property
-Field bir değişken direk sınıf içinde tanımlanmışsa.
-Variable bir değişken metot içinde tanımlanmışsa.
-Property class içinde property olarak tanımlanırsa demektir.
-DataAccessLayer Class olarak açıldı
-BusinessLayer Class olarak açıldı
-PresentationLayer ise Widows Form App (.net framework) olarak açıldı.
-codeFirst ile çekilcektir.
-entitilayer ,üstüne gelip manage nuget packages ile entityframework ü yükledik
-EntityLayer -> DataAccess Layer -> Business Layer -> Presentation Layer (entity layer katmanı sadece dataaccess layer katmanına referans  (izin) verilcek , diğerleride sıra ile izin verilcek.)
-Referans (kullanım izni) vermek için DataAccessLayer dosyayına sağ tık ile add->Referance -> Project alanından  EntityLayer işaretleyim ok dedik ve DataAccessLayer dosyasında Referances alanında entitylayer olucaktır
-BusinesLayere referance olarak dataaccessLayer verildi.
-PresentationLayerede Business referans olarak eklendi.
-PresentationLayerede  ,üstüne gelip manage nuget packages ile entityframework ü yükledik
-Migration (göç) çalıştırmak için View-> Other Windows-> Package Manager Console tıklanır alan açılır. başlangıç katmanı presentationdadır. clear ile açılan ekran temilenebilir. defaut proje olarak dataacceslayer seçilir çünkü context sınıfımız burda. .net firework projelermiz içerisinde migration aktfi etmek için enable-migrations ile yapılır.(Checking if the context targets an existing database...) çıkıcaktır sonra PM> çıkarsa olmuştur.
oluşan configuration.cs de kodu true yapılır. ardından package manager console da update-database girilir.Ardından 
Running Seed method.
PM>  çıkarsa olmuşur.

 
 
 
 */