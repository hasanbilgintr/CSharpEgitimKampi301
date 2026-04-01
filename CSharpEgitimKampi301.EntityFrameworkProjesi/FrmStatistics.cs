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
    public partial class FrmStatistics : Form
    {
        public FrmStatistics()
        {
            InitializeComponent();
        }

        EgitimKampiEFTravelDbEntities2 db = new EgitimKampiEFTravelDbEntities2();
        private void FrmStatistics_Load(object sender, EventArgs e)
        {

            lblLocationCount.Text = db.Location.Count().ToString();
            //tüm kayıtların capasity toplamını verdi.
            LblSumCapacity.Text = db.Location.Sum(x => x.Capacity).ToString();
            lblGuideCount.Text = db.Guide.Count().ToString();
            lblAvgCapacity.Text = db.Location.Average(x => x.Capacity).ToString();

            double avgLocationPrice = 0.00;
            avgLocationPrice = double.Parse(db.Location.Average(x => x.Price).ToString());
            avgLocationPrice = Math.Round(avgLocationPrice, 2);
            //0,00 olarak değer getirildi.
            lblAvgLocationPrice.Text = avgLocationPrice.ToString() + " TL";

            //en son kayıt girilen ülke alcaz önce idsini aldık
            int lastCountry = db.Location.Max(x => x.LocationId);
            //sonra o id ile ilk veriyi (FirstOrDefault) aldık.
            lblLastCountry.Text = db.Location.Where(x => x.LocationId == lastCountry).Select(y => y.Country).FirstOrDefault().ToString();

            //location tablosunda Atina olan ilin kapasitesini getircez
            lblYunanistan.Text = db.Location.Where(x => x.City == "Atina").Select(y => y.Capacity).FirstOrDefault().ToString();

            //türkiye olanların kapasite ortalamaaıs
            lblTurkeyCapacityAvg.Text = db.Location.Where(x => x.Country == "Türkiye").Average(x => x.Capacity).ToString();

            //istanbul ilindeki rehberin tam ismi
            //int yada vardanda gidilebilir
            var IstGuideId = db.Location.Where(a => a.City == "İstanbul").Select(b => b.GuideId).FirstOrDefault();
            lblIstGuideFullname.Text = db.Guide.Where(c => c.GuideId == IstGuideId).Select(d => d.GuideName + " " + d.GuideSurname).FirstOrDefault().ToString();

            //max kapasiteli tur
            var maxCapacity = db.Location.Max(x => x.Capacity);
            //filtreleme yapıldıktan sınra illa select kullanılcaksa kesinlikle FirstOrDefault gelmesi zorunlu
            lblMaxCapacityLocation.Text = db.Location.Where(a => a.Capacity == maxCapacity).Select(b => b.City).FirstOrDefault().ToString();

            //en pahalı tur
            var expensiveCity = db.Location.Max(x => x.Price);
            lblBestExpensiveCity.Text = db.Location.Where(x => x.Price == expensiveCity).Select(x => x.City).FirstOrDefault().ToString();

            //hasan bilgin rehberi olanın tur sayısı
            //&& ve anlamındadır
            var hasanBilginGuideId = db.Guide.Where(x => x.GuideName == "Hasan" && x.GuideSurname == "Bilgin").Select(x => x.GuideId).FirstOrDefault();
           lblHasanGuideLocationCount.Text = db.Location.Where(x => x.GuideId == hasanBilginGuideId).Count().ToString();
            //yada üstteki daha mantıklı
         //   lblHasanGuideLocationCount.Text = db.Location.Count(x => x.GuideId == hasanBilginGuideId).ToString();

        }
    }
}
