using kargo_Uygulaması.sınıflar;

namespace kargo_Uygulaması
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            string alıcı = txtAlıcı.Text;
            double ağirlik = Convert.ToDouble(txtAğırlık.Text);
            Kargo kargo = new Kargo(alıcı,ağirlik);
            

            if (rbStandart.Checked)
            {
                kargo = new StandartKargo(alıcı, ağirlik);
                double ucret = kargo.UcretHesapla();
                lblSonuç.Text = $"Alıcı : {alıcı}\nAğırlık : {ağirlik}\nÜcret = {ucret}";
            }
            else if (rbHızlıKargo.Checked) 
            {
                kargo = new HizliKargo(alıcı, ağirlik);
                double ucret = kargo.UcretHesapla();
                lblSonuç.Text = $"Alıcı : {alıcı}\nAğırlık : {ağirlik}\nÜcret = {ucret}";

            }

            
        }

        private void txtAğırlık_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
