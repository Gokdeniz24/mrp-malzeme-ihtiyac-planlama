using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ybs_deneme
{
    partial class MRP
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MRP));
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ımageList2 = new System.Windows.Forms.ImageList(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.tpgIhtiyacGoruntule = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btnKaydet2 = new System.Windows.Forms.Button();
            this.btnGeriDon3 = new System.Windows.Forms.Button();
            this.btnYeniIslem = new System.Windows.Forms.Button();
            this.tpgUretimCizelge = new System.Windows.Forms.TabPage();
            this.lblSecilenUrun = new System.Windows.Forms.Label();
            this.cmbPeriyot = new System.Windows.Forms.ComboBox();
            this.txtSecilenUrun = new System.Windows.Forms.TextBox();
            this.lblSecilenMiktar = new System.Windows.Forms.Label();
            this.txtSecilenMiktar = new System.Windows.Forms.TextBox();
            this.lblPeriyot = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnGeriDon2 = new System.Windows.Forms.Button();
            this.btnIhtiyacGor2 = new System.Windows.Forms.Button();
            this.tpgManuelGiris = new System.Windows.Forms.TabPage();
            this.lblMiktarGiris = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.txtBirim = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.btnIhtiyacıGor = new System.Windows.Forms.Button();
            this.lblBirim = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.tpgUrunTalepSecimi = new System.Windows.Forms.TabPage();
            this.lblUrunSecimi = new System.Windows.Forms.Label();
            this.cmbUrunSec = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnUretimCizelgesindenSec = new System.Windows.Forms.Button();
            this.btnManuelGiris = new System.Windows.Forms.Button();
            this.lblTalepTercih = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpgIhtiyacGoruntule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            this.tpgUretimCizelge.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tpgManuelGiris.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tpgUrunTalepSecimi.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ımageList1
            // 
            this.ımageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "WhatsApp Görsel 2024-12-25 saat 13.25.19_7c473de8.jpg");
            this.ımageList1.Images.SetKeyName(1, "WhatsApp Görsel 2024-12-25 saat 13.25.20_05cb1a0b.jpg");
            this.ımageList1.Images.SetKeyName(2, "WhatsApp Görsel 2024-12-25 saat 13.25.20_740e6919.jpg");
            // 
            // ımageList2
            // 
            this.ımageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ımageList2.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList2.ImageStream")));
            this.ımageList2.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList2.Images.SetKeyName(0, "WhatsApp Görsel 2024-12-25 saat 15.14.19_dad96c1d.jpg");
            this.ımageList2.Images.SetKeyName(1, "WhatsApp Görsel 2024-12-25 saat 15.14.19_30df6aa5.jpg");
            this.ımageList2.Images.SetKeyName(2, "WhatsApp Görsel 2024-12-25 saat 15.14.49_8cb88358.jpg");
            this.ımageList2.Images.SetKeyName(3, "WhatsApp Görsel 2024-12-25 saat 15.22.20_18690e2e.jpg");
            // 
            // tpgIhtiyacGoruntule
            // 
            this.tpgIhtiyacGoruntule.BackColor = System.Drawing.Color.Gainsboro;
            this.tpgIhtiyacGoruntule.Controls.Add(this.tableLayoutPanel4);
            this.tpgIhtiyacGoruntule.Controls.Add(this.dataGridView1);
            this.tpgIhtiyacGoruntule.ImageKey = "WhatsApp Görsel 2024-12-25 saat 15.22.20_18690e2e.jpg";
            this.tpgIhtiyacGoruntule.Location = new System.Drawing.Point(4, 32);
            this.tpgIhtiyacGoruntule.Name = "tpgIhtiyacGoruntule";
            this.tpgIhtiyacGoruntule.Padding = new System.Windows.Forms.Padding(3);
            this.tpgIhtiyacGoruntule.Size = new System.Drawing.Size(792, 414);
            this.tpgIhtiyacGoruntule.TabIndex = 3;
            this.tpgIhtiyacGoruntule.Text = "İhtiyaç Görüntüleme";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(781, 253);
            this.dataGridView1.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.57747F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.42253F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 151F));
            this.tableLayoutPanel4.Controls.Add(this.btnYeniIslem, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnGeriDon3, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnKaydet2, 2, 0);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(239, 292);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(501, 69);
            this.tableLayoutPanel4.TabIndex = 4;
            // 
            // btnKaydet2
            // 
            this.btnKaydet2.ImageKey = "WhatsApp Görsel 2024-12-25 saat 13.25.20_740e6919.jpg";
            this.btnKaydet2.ImageList = this.ımageList1;
            this.btnKaydet2.Location = new System.Drawing.Point(352, 3);
            this.btnKaydet2.Name = "btnKaydet2";
            this.btnKaydet2.Size = new System.Drawing.Size(146, 63);
            this.btnKaydet2.TabIndex = 3;
            this.btnKaydet2.Text = "Kaydet";
            this.btnKaydet2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnKaydet2.UseVisualStyleBackColor = true;
            this.btnKaydet2.Click += new System.EventHandler(this.btnKaydet2_Click_1);
            // 
            // btnGeriDon3
            // 
            this.btnGeriDon3.ImageKey = "WhatsApp Görsel 2024-12-25 saat 13.25.20_05cb1a0b.jpg";
            this.btnGeriDon3.ImageList = this.ımageList1;
            this.btnGeriDon3.Location = new System.Drawing.Point(176, 3);
            this.btnGeriDon3.Name = "btnGeriDon3";
            this.btnGeriDon3.Size = new System.Drawing.Size(170, 63);
            this.btnGeriDon3.TabIndex = 2;
            this.btnGeriDon3.Text = "Geri Dön";
            this.btnGeriDon3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGeriDon3.UseVisualStyleBackColor = true;
            this.btnGeriDon3.Click += new System.EventHandler(this.btnGeriDon3_Click);
            this.btnYeniIslem.Click += new System.EventHandler(this.btnYeniIslem_Click);
            // 
            // btnYeniIslem
            // 
            this.btnYeniIslem.ImageKey = "WhatsApp Görsel 2024-12-25 saat 13.25.19_7c473de8.jpg";
            this.btnYeniIslem.ImageList = this.ımageList1;
            this.btnYeniIslem.Location = new System.Drawing.Point(3, 3);
            this.btnYeniIslem.Name = "btnYeniIslem";
            this.btnYeniIslem.Size = new System.Drawing.Size(167, 63);
            this.btnYeniIslem.TabIndex = 1;
            this.btnYeniIslem.Text = "Yeni İşlem";
            this.btnYeniIslem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnYeniIslem.UseVisualStyleBackColor = true;
            this.btnYeniIslem.Click += new System.EventHandler(this.btnYeniIslem_Click_1);
            // 
            // tpgUretimCizelge
            // 
            this.tpgUretimCizelge.BackColor = System.Drawing.Color.Gainsboro;
            this.tpgUretimCizelge.Controls.Add(this.tableLayoutPanel3);
            this.tpgUretimCizelge.Controls.Add(this.lblPeriyot);
            this.tpgUretimCizelge.Controls.Add(this.txtSecilenMiktar);
            this.tpgUretimCizelge.Controls.Add(this.txtSecilenUrun);
            this.tpgUretimCizelge.Controls.Add(this.lblSecilenMiktar);
            this.tpgUretimCizelge.Controls.Add(this.cmbPeriyot);
            this.tpgUretimCizelge.Controls.Add(this.lblSecilenUrun);
            this.tpgUretimCizelge.ImageKey = "WhatsApp Görsel 2024-12-25 saat 15.14.49_8cb88358.jpg";
            this.tpgUretimCizelge.Location = new System.Drawing.Point(4, 32);
            this.tpgUretimCizelge.Name = "tpgUretimCizelge";
            this.tpgUretimCizelge.Padding = new System.Windows.Forms.Padding(3);
            this.tpgUretimCizelge.Size = new System.Drawing.Size(792, 414);
            this.tpgUretimCizelge.TabIndex = 2;
            this.tpgUretimCizelge.Text = "Üretim Çizelgesinden Seçim";
            // 
            // lblSecilenUrun
            // 
            this.lblSecilenUrun.AutoSize = true;
            this.lblSecilenUrun.Location = new System.Drawing.Point(120, 69);
            this.lblSecilenUrun.Name = "lblSecilenUrun";
            this.lblSecilenUrun.Size = new System.Drawing.Size(43, 20);
            this.lblSecilenUrun.TabIndex = 0;
            this.lblSecilenUrun.Text = "Ürün:";
            // 
            // cmbPeriyot
            // 
            this.cmbPeriyot.FormattingEnabled = true;
            this.cmbPeriyot.Location = new System.Drawing.Point(217, 121);
            this.cmbPeriyot.Name = "cmbPeriyot";
            this.cmbPeriyot.Size = new System.Drawing.Size(190, 28);
            this.cmbPeriyot.TabIndex = 1;
            // 
            // txtSecilenUrun
            // 
            this.txtSecilenUrun.Location = new System.Drawing.Point(217, 66);
            this.txtSecilenUrun.Name = "txtSecilenUrun";
            this.txtSecilenUrun.Size = new System.Drawing.Size(190, 27);
            this.txtSecilenUrun.TabIndex = 4;
            // 
            // lblSecilenMiktar
            // 
            this.lblSecilenMiktar.AutoSize = true;
            this.lblSecilenMiktar.Location = new System.Drawing.Point(109, 174);
            this.lblSecilenMiktar.Name = "lblSecilenMiktar";
            this.lblSecilenMiktar.Size = new System.Drawing.Size(54, 20);
            this.lblSecilenMiktar.TabIndex = 5;
            this.lblSecilenMiktar.Text = "Miktar:";
            // 
            // txtSecilenMiktar
            // 
            this.txtSecilenMiktar.Location = new System.Drawing.Point(217, 171);
            this.txtSecilenMiktar.Name = "txtSecilenMiktar";
            this.txtSecilenMiktar.Size = new System.Drawing.Size(190, 27);
            this.txtSecilenMiktar.TabIndex = 6;
            // 
            // lblPeriyot
            // 
            this.lblPeriyot.AutoSize = true;
            this.lblPeriyot.Location = new System.Drawing.Point(106, 124);
            this.lblPeriyot.Name = "lblPeriyot";
            this.lblPeriyot.Size = new System.Drawing.Size(57, 20);
            this.lblPeriyot.TabIndex = 7;
            this.lblPeriyot.Text = "Periyot:";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.btnIhtiyacGor2, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnGeriDon2, 0, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(217, 242);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(395, 62);
            this.tableLayoutPanel3.TabIndex = 8;
            // 
            // btnGeriDon2
            // 
            this.btnGeriDon2.Location = new System.Drawing.Point(3, 3);
            this.btnGeriDon2.Name = "btnGeriDon2";
            this.btnGeriDon2.Size = new System.Drawing.Size(191, 56);
            this.btnGeriDon2.TabIndex = 2;
            this.btnGeriDon2.Text = "Geri Dön";
            this.btnGeriDon2.UseVisualStyleBackColor = true;
            this.btnGeriDon2.Click += new System.EventHandler(this.btnGeriDon2_Click);
            // 
            // btnIhtiyacGor2
            // 
            this.btnIhtiyacGor2.Location = new System.Drawing.Point(200, 3);
            this.btnIhtiyacGor2.Name = "btnIhtiyacGor2";
            this.btnIhtiyacGor2.Size = new System.Drawing.Size(192, 56);
            this.btnIhtiyacGor2.TabIndex = 3;
            this.btnIhtiyacGor2.Text = "İhtiyacı Görüntüle";
            this.btnIhtiyacGor2.UseVisualStyleBackColor = true;
            this.btnIhtiyacGor2.Click += new System.EventHandler(this.btnIhtiyacGor2_Click);
            // 
            // tpgManuelGiris
            // 
            this.tpgManuelGiris.BackColor = System.Drawing.Color.Gainsboro;
            this.tpgManuelGiris.Controls.Add(this.btnKaydet);
            this.tpgManuelGiris.Controls.Add(this.lblBirim);
            this.tpgManuelGiris.Controls.Add(this.tableLayoutPanel2);
            this.tpgManuelGiris.Controls.Add(this.txtBirim);
            this.tpgManuelGiris.Controls.Add(this.txtMiktar);
            this.tpgManuelGiris.Controls.Add(this.lblMiktarGiris);
            this.tpgManuelGiris.ImageKey = "WhatsApp Görsel 2024-12-25 saat 15.14.19_30df6aa5.jpg";
            this.tpgManuelGiris.Location = new System.Drawing.Point(4, 32);
            this.tpgManuelGiris.Name = "tpgManuelGiris";
            this.tpgManuelGiris.Padding = new System.Windows.Forms.Padding(3);
            this.tpgManuelGiris.Size = new System.Drawing.Size(792, 414);
            this.tpgManuelGiris.TabIndex = 1;
            this.tpgManuelGiris.Text = "Manuel Giriş";
            // 
            // lblMiktarGiris
            // 
            this.lblMiktarGiris.AutoSize = true;
            this.lblMiktarGiris.Location = new System.Drawing.Point(68, 121);
            this.lblMiktarGiris.Name = "lblMiktarGiris";
            this.lblMiktarGiris.Size = new System.Drawing.Size(91, 20);
            this.lblMiktarGiris.TabIndex = 0;
            this.lblMiktarGiris.Text = "Miktar Girişi:";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Location = new System.Drawing.Point(173, 118);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(190, 27);
            this.txtMiktar.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtMiktar, "Miktar Giriniz\r\n\r\n");
            // 
            // txtBirim
            // 
            this.txtBirim.Location = new System.Drawing.Point(173, 185);
            this.txtBirim.Name = "txtBirim";
            this.txtBirim.Size = new System.Drawing.Size(190, 27);
            this.txtBirim.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnIhtiyacıGor, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnGeriDon, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(164, 250);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(424, 59);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.Location = new System.Drawing.Point(3, 3);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(206, 53);
            this.btnGeriDon.TabIndex = 4;
            this.btnGeriDon.Text = "Geri Dön";
            this.btnGeriDon.UseVisualStyleBackColor = true;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // btnIhtiyacıGor
            // 
            this.btnIhtiyacıGor.Enabled = false;
            this.btnIhtiyacıGor.Location = new System.Drawing.Point(215, 3);
            this.btnIhtiyacıGor.Name = "btnIhtiyacıGor";
            this.btnIhtiyacıGor.Size = new System.Drawing.Size(206, 53);
            this.btnIhtiyacıGor.TabIndex = 5;
            this.btnIhtiyacıGor.Text = "İhtiyacı Görüntüle";
            this.btnIhtiyacıGor.UseVisualStyleBackColor = true;
            this.btnIhtiyacıGor.Click += new System.EventHandler(this.btnIhtiyacıGor_Click);
            // 
            // lblBirim
            // 
            this.lblBirim.AutoSize = true;
            this.lblBirim.Location = new System.Drawing.Point(68, 195);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new System.Drawing.Size(47, 20);
            this.lblBirim.TabIndex = 4;
            this.lblBirim.Text = "Birim:";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(379, 185);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(207, 27);
            this.btnKaydet.TabIndex = 5;
            this.btnKaydet.Text = "Miktarı Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // tpgUrunTalepSecimi
            // 
            this.tpgUrunTalepSecimi.BackColor = System.Drawing.Color.Gainsboro;
            this.tpgUrunTalepSecimi.Controls.Add(this.lblTalepTercih);
            this.tpgUrunTalepSecimi.Controls.Add(this.tableLayoutPanel1);
            this.tpgUrunTalepSecimi.Controls.Add(this.cmbUrunSec);
            this.tpgUrunTalepSecimi.Controls.Add(this.lblUrunSecimi);
            this.tpgUrunTalepSecimi.ImageKey = "WhatsApp Görsel 2024-12-25 saat 15.14.19_dad96c1d.jpg";
            this.tpgUrunTalepSecimi.Location = new System.Drawing.Point(4, 32);
            this.tpgUrunTalepSecimi.Name = "tpgUrunTalepSecimi";
            this.tpgUrunTalepSecimi.Padding = new System.Windows.Forms.Padding(3);
            this.tpgUrunTalepSecimi.Size = new System.Drawing.Size(792, 414);
            this.tpgUrunTalepSecimi.TabIndex = 0;
            this.tpgUrunTalepSecimi.Text = "Ürün ve Talep Seçimi";
            // 
            // lblUrunSecimi
            // 
            this.lblUrunSecimi.AutoSize = true;
            this.lblUrunSecimi.Location = new System.Drawing.Point(24, 93);
            this.lblUrunSecimi.Name = "lblUrunSecimi";
            this.lblUrunSecimi.Size = new System.Drawing.Size(91, 20);
            this.lblUrunSecimi.TabIndex = 0;
            this.lblUrunSecimi.Text = "Ürün Seçimi:";
            // 
            // cmbUrunSec
            // 
            this.cmbUrunSec.FormattingEnabled = true;
            this.cmbUrunSec.Location = new System.Drawing.Point(197, 90);
            this.cmbUrunSec.Name = "cmbUrunSec";
            this.cmbUrunSec.Size = new System.Drawing.Size(439, 28);
            this.cmbUrunSec.TabIndex = 1;
            this.toolTip1.SetToolTip(this.cmbUrunSec, "Ürün Seçiniz");
            this.cmbUrunSec.SelectedIndexChanged += new System.EventHandler(this.cmbUrunSec_SelectedIndexChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnManuelGiris, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnUretimCizelgesindenSec, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(194, 211);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(445, 82);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // btnUretimCizelgesindenSec
            // 
            this.btnUretimCizelgesindenSec.Location = new System.Drawing.Point(225, 3);
            this.btnUretimCizelgesindenSec.Name = "btnUretimCizelgesindenSec";
            this.btnUretimCizelgesindenSec.Size = new System.Drawing.Size(217, 76);
            this.btnUretimCizelgesindenSec.TabIndex = 1;
            this.btnUretimCizelgesindenSec.Text = "Üretim Çizelgesinden Seç";
            this.btnUretimCizelgesindenSec.UseVisualStyleBackColor = true;
            this.btnUretimCizelgesindenSec.Click += new System.EventHandler(this.btnUretimCizelgesindenSec_Click);
            // 
            // btnManuelGiris
            // 
            this.btnManuelGiris.Location = new System.Drawing.Point(3, 3);
            this.btnManuelGiris.Name = "btnManuelGiris";
            this.btnManuelGiris.Size = new System.Drawing.Size(216, 76);
            this.btnManuelGiris.TabIndex = 0;
            this.btnManuelGiris.Text = "Manuel Giriş";
            this.btnManuelGiris.UseVisualStyleBackColor = true;
            this.btnManuelGiris.Click += new System.EventHandler(this.btnManuelGiris_Click);
            // 
            // lblTalepTercih
            // 
            this.lblTalepTercih.AutoSize = true;
            this.lblTalepTercih.Location = new System.Drawing.Point(24, 217);
            this.lblTalepTercih.Name = "lblTalepTercih";
            this.lblTalepTercih.Size = new System.Drawing.Size(127, 20);
            this.lblTalepTercih.TabIndex = 3;
            this.lblTalepTercih.Text = "Talep Giriş Tercihi:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpgUrunTalepSecimi);
            this.tabControl1.Controls.Add(this.tpgManuelGiris);
            this.tabControl1.Controls.Add(this.tpgUretimCizelge);
            this.tabControl1.Controls.Add(this.tpgIhtiyacGoruntule);
            this.tabControl1.ImageList = this.ımageList2;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // MRP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(818, 497);
            this.MinimumSize = new System.Drawing.Size(818, 497);
            this.Name = "MRP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MALZEME İHTİYAÇ PLANLAMA";
            this.tpgIhtiyacGoruntule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tpgUretimCizelge.ResumeLayout(false);
            this.tpgUretimCizelge.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tpgManuelGiris.ResumeLayout(false);
            this.tpgManuelGiris.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tpgUrunTalepSecimi.ResumeLayout(false);
            this.tpgUrunTalepSecimi.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void txtBirim_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private ImageList ımageList1;
        private ToolTip toolTip1;
        private ImageList ımageList2;
        private TabPage tpgIhtiyacGoruntule;
        private TableLayoutPanel tableLayoutPanel4;
        private Button btnYeniIslem;
        private Button btnGeriDon3;
        private Button btnKaydet2;
        private DataGridView dataGridView1;
        private TabPage tpgUretimCizelge;
        private TableLayoutPanel tableLayoutPanel3;
        private Button btnIhtiyacGor2;
        private Button btnGeriDon2;
        private Label lblPeriyot;
        private TextBox txtSecilenMiktar;
        private TextBox txtSecilenUrun;
        private Label lblSecilenMiktar;
        private ComboBox cmbPeriyot;
        private Label lblSecilenUrun;
        private TabPage tpgManuelGiris;
        private Button btnKaydet;
        private Label lblBirim;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnIhtiyacıGor;
        private Button btnGeriDon;
        private TextBox txtBirim;
        private TextBox txtMiktar;
        private Label lblMiktarGiris;
        private TabPage tpgUrunTalepSecimi;
        private Label lblTalepTercih;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnManuelGiris;
        private Button btnUretimCizelgesindenSec;
        private ComboBox cmbUrunSec;
        private Label lblUrunSecimi;
        private TabControl tabControl1;
    }
}