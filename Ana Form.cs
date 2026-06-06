using System.Windows.Forms;

namespace ybs_deneme
{
    public partial class MRP : Form
    {
        private string secilenButon;
        private bool izinVer = false; // Buton týklanmadan geçiþe izin yok

        public MRP()
        {
            InitializeComponent();
            tabControl1.Selecting += TabControl1_Selecting; // Selecting olayýna abone ol
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnManuelGiris_Click(object sender, EventArgs e)
        {
            secilenButon = "ManuelGiris";
            izinVer = true; // Geçiþ izni ver
            tabControl1.SelectedTab = tpgManuelGiris;
            izinVer = false; // Tekrar izni kapat
        }

        private void btnUretimCizelgesindenSec_Click(object sender, EventArgs e)
        {
            secilenButon = "UretimCizelgesindenSec";
            izinVer = true; // Geçiþ izni ver
            tabControl1.SelectedTab = tpgUretimCizelge;
            izinVer = false; // Tekrar izni kapat
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            izinVer = true; // Geçiþ izni ver
            tabControl1.SelectedTab = tpgUrunTalepSecimi;
            izinVer = false; // Tekrar izni kapat
        }

        private void btnIhtiyacýGor_Click(object sender, EventArgs e)
        {
            izinVer = true; // Geçiþ izni ver
            tabControl1.SelectedTab = tpgIhtiyacGoruntule;
            izinVer = false; // Tekrar izni kapat

            TemizleDataGridView();
        }

        private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!izinVer)
            {
                e.Cancel = true; // Geçiþi engelle
                MessageBox.Show("Sadece butonlar ile sekme geçiþi yapabilirsiniz!");
            }
        }

        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
           
            {
                MessageBox.Show("Kaydedildi.");

                // Miktar kaydedildiðinde butonlarý aktif hale getir
                this.btnGeriDon.Enabled = true;
                this.btnIhtiyacýGor.Enabled = true;
            }


        }

        private void tpgUretimCizelge_Click(object sender, EventArgs e)
        {

        }

        private void btnGeriDon2_Click(object sender, EventArgs e)
        {
            izinVer = true; // Geçiþ izni ver
            tabControl1.SelectedTab = tpgUrunTalepSecimi;
            izinVer = false; // Tekrar izni kapat
        }

        private void btnIhtiyacGor2_Click(object sender, EventArgs e)
        {
            izinVer = true; // Geçiþ izni ver
            tabControl1.SelectedTab = tpgIhtiyacGoruntule;
            izinVer = false; // Tekrar izni kapat
            TemizleDataGridView();
        }

        private void btnKaydet2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kaydedildi.");
        }

        private void TemizleDataGridView()
        {
            // DataGridView'in tüm satýrlarýný temizler
            dataGridView1.Rows.Clear();
            dataGridView1.Refresh(); // DataGridView'i yeniler
        }

        private void btnYeniIslem_Click(object sender, EventArgs e)
        {
            
            {
                izinVer = true; // Geçiþ izni ver

                // MessageBox gösteriliyor
                DialogResult result = MessageBox.Show(
                    "Yeni iþlem için baþlangýç sayfasýna geri dönmek istiyor musunuz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // Kullanýcýnýn verdiði yanýt kontrol ediliyor
                if (result == DialogResult.Yes)
                {
                    // Eðer kullanýcý "Yes" dediyse baþlangýç sayfasýna dön
                    tabControl1.SelectedTab = tpgUrunTalepSecimi;

                    // Yeni iþlem yapýldýðýnda butonlarý pasif hale getir
                    this.btnGeriDon.Enabled = false;
                    this.btnIhtiyacýGor.Enabled = false;
                }
                else if (result == DialogResult.No || result == DialogResult.None)
                {
                    // Eðer kullanýcý "No" dediyse ya da çarpýya bastýysa ayný sayfada kal
                    MessageBox.Show("Ayný ekranda kalýndý.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                izinVer = false; // Tekrar izni kapat
            }

        }

        private void btnGeriDon3_Click(object sender, EventArgs e)
        {
            izinVer = true; // Geçiþ izni ver

            if (secilenButon == "ManuelGiris")
            {
                // Manuel Giriþ için iþlemler
                DialogResult result = MessageBox.Show(
                    "Manuel Giriþ sayfasýna geri dönmek istiyor musunuz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    tabControl1.SelectedTab = tpgUrunTalepSecimi; // Ana sayfaya dön
                }
                // Eðer kullanýcý "No" veya çarpý iþaretine basarsa, sayfa deðiþmez
            }
            else if (secilenButon == "UretimCizelgesindenSec")
            {
                // Üretim Çizelgesinden Seç için iþlemler
                DialogResult result = MessageBox.Show(
                    "Üretim Çizelgesinden Seçim sayfasýna geri dönmek istiyor musunuz?",
                    "Onay",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    tabControl1.SelectedTab = tpgUrunTalepSecimi; // Ana sayfaya dön
                }


            }
        }

        private void txtMiktar_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sadece sayý giriþine izin ver
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Karakterin giriþini engelle
                MessageBox.Show("Bu alana sadece sayý girebilirsiniz!", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnYeniIslem_Click_1(object sender, EventArgs e)
        {

        }

        private void btnKaydet2_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("kaydedildi");
        }

        private void cmbUrunSec_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

    }
}