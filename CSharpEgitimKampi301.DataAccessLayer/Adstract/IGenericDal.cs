using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.DataAccessLayer.Adstract
{
    public interface IGenericDal<T> where T : class
    {
        //eklemek istendiğinde
        void Insert(T entity);

        //güncellemek istediğimizde
        void Update(T entity);

        //silmek istediğimzde
        void Delete(T entity);

        //tüm liste çekmek istedimizde
        List<T> GetAll();

        //id  verip veri almak istediğimizde
        T GetById(int id);

    }
}

/*
 interface olarak açıldı public erişimi yapıldı add->new item isim yazok yada  add-> class... interfacede seçilip ad verilip olabilir.
 */
