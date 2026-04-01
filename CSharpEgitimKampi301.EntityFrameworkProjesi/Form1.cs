using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EntityFrameworkProjesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        EgitimKampiEFTravelDbEntities2 db = new EgitimKampiEFTravelDbEntities2();
        private void btnList_Click(object sender, EventArgs e)
        {
            
            var values = db.Guide.ToList();
            dataGridView1.DataSource = values;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Guide guide = new Guide();
            guide.GuideName = txtName.Text;
            guide.GuideSurname = txtSurname.Text;
            db.Guide.Add(guide);
            int result = db.SaveChanges();
            if (result==1)
            {
                MessageBox.Show("Rehber Ekleme Başarılı");
            }
            else
            {
                MessageBox.Show("Rehber Ekleme Başarısız");
                
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            var removeValue = db.Guide.Find(id);
            db.Guide.Remove(removeValue);
            int result = db.SaveChanges();
            if (result == 1)
            {
                MessageBox.Show("Rehber Silme Başarılı");
            }
            else
            {
                MessageBox.Show("Rehber Silme Başarısız");

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            var updateValue = db.Guide.Find(id);
            updateValue.GuideName = txtName.Text;
            updateValue.GuideSurname = txtSurname.Text;
            int result = db.SaveChanges();
            if (result == 1)
            {
                MessageBox.Show("Rehber Güncelleme Başarılı","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Rehber Güncelleme Başarısız");

            }
        }

        private void btnGetByID_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            var values = db.Guide.Where(x => x.GuideId == id).ToList();
            dataGridView1.DataSource = values;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}


/*
 - sqlqlint ile çekmek ado.nettir / entityframework ise orm aracı / dapper en hızlı ado.net yükseltilmişidir.
-entityframework ile çekilcekse veri sysdiyagram çıkarmak zorunludur.
 - Projeye entity framewrok modeli ile çekmek için eklememiz gerek oda proje ana klasörüne add-> new item -> Ado.Net Entity Data Model seçilir ok tıklanır sonra EF designer from database seçilir next denir. açılan pencerede veritabanı seçilir oda new connection ile (change microsoft sql server seçili) servername yerine . yada ssms de serveradı ne ise yazılır trans server cerficitaion seç(güvenilir demek istiyoruz) ardından veritabanları gelir seçilir ok denir ileri tıklanır sürüm sorar 6x seçilir next denir. ardından hangi tablo ve diyagram ise seçilir ve finiş denir
-veritabanında tasarımında yada diyagramda güncelleme yapıldıysa kesinlikle Model1.edmx te update model from database denmesi gerekir.Eğer yeni tablo ise add alanında işaretlenmesi yada view yada store prosedür varsa eklenmesi lazımdır.tabiki ihtiyaç varsa.
-entityframework te sqlde primary key tabloların olması zorunlu

 
 */