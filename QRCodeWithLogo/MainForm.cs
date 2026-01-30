using System;
using System.IO;
using System.Drawing;
//using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
//using System.Security.Cryptography;
using ZXing;
using ZXing.Common;
using ZXing.QrCode.Internal;

namespace QRCodeWithLogo
{
	public partial class MainForm : Form
	{
		private Bitmap importedLogo = null;
		public MainForm()
        {
            InitializeComponent();
            LoadLanguageSetting();
            LoadThemeSetting();
            
            cbPattern.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPattern.Items.Add("Default");
            cbPattern.Items.Add("Ocean Gradient");
            cbPattern.Items.Add("Maroon");
            cbPattern.SelectedIndex = 0;
		}
		void SaveLanguageSetting(string languageCode)
		{
			string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Andi Arsal", "QRCode Generator","Settings");
		    string settingsFilePath = Path.Combine(folderPath, "language.cfg");
			// Buat folder jika belum ada
		    if (!Directory.Exists(folderPath))
		    {
		        Directory.CreateDirectory(folderPath);
		    }
		
		    // Tulis pengaturan ke file settings.cfg
		    using (StreamWriter writer = new StreamWriter(settingsFilePath))
		    {
		        writer.WriteLine("Language="+languageCode);
		    }
		}
		void LoadLanguageSetting()
		{
		    string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Andi Arsal", "QRCode Generator","Settings");
		    string settingsFilePath = Path.Combine(folderPath, "language.cfg");
		
		    // Cek apakah file settings.cfg ada
		    if (File.Exists(settingsFilePath))
		    {
		        using (StreamReader reader = new StreamReader(settingsFilePath))
		        {
		            string line;
		            while ((line = reader.ReadLine()) != null)
		            {
		                // Baca pengaturan bahasa
		                if (line.StartsWith("Language="))
		                {
		                    string languageCode = line.Split('=')[1];
		                    if (languageCode == "ID")
		                    {
		                        SetBahasaIndonesia();
		                    }
		                    else if (languageCode == "EN")
		                    {
		                        SetEnglish();
		                    }
		                }
		            }
		        }
		    }
		    else
		    {
		        // Jika file tidak ada, set ke Bahasa Inggris sebagai default
		        SetEnglish();
		    }
		}
		void SetBahasaIndonesia()
		{
		    btnImportPic.Text = "Impor Gambar";
			label1.Text = "Masukkan Teks Disini !!!";
			label2.Text = "Pola";
			settingsToolStripMenuItem.Text = "Opsi";
			aboutToolStripMenuItem.Text = "Tentang";
			helpToolStripMenuItem.Text = "Bantuan";
			exitToolStripMenuItem.Text = "Keluar";
			btnGenerateQR.Text = "Buatkan QR";
		    btnSave.Text = "Simpan Kode QR";
		    DanaLink.Text = "Klik disini";
		    languageToolStripMenuItem.Text = "Bahasa";
		    themeToolStripMenuItem.Text = "Tema";
		    darkToolStripMenuItem.Text = "Gelap";
		    lightToolStripMenuItem.Text = "Terang";
		    bahasaIndonesiaToolStripMenuItem.Enabled = false;
		    englishToolStripMenuItem.Enabled = true;
		}
		
		void SetEnglish()
		{
			btnImportPic.Text = "Import Picture";
			label1.Text = "Enter Text Here !!!";
			label2.Text = "Pattern";
			settingsToolStripMenuItem.Text = "Settings";
			aboutToolStripMenuItem.Text = "About";
			helpToolStripMenuItem.Text = "Help";
			exitToolStripMenuItem.Text = "Exit";
			btnGenerateQR.Text = "Generate QR";
		    btnSave.Text = "Save QR Code";
		    DanaLink.Text = "Click here";
		    languageToolStripMenuItem.Text = "Language";
		    themeToolStripMenuItem.Text = "Themes";
		    darkToolStripMenuItem.Text = "Dark";
		    lightToolStripMenuItem.Text = "Light";
		    bahasaIndonesiaToolStripMenuItem.Enabled = true;
		    englishToolStripMenuItem.Enabled = false;
		    
		}
		void SaveThemeSetting(string themeCode)
		{
			string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Andi Arsal", "QRCode Generator","Settings");
		    string settingsFilePath = Path.Combine(folderPath, "themes.cfg");
			// Buat folder jika belum ada
		    if (!Directory.Exists(folderPath))
		    {
		        Directory.CreateDirectory(folderPath);
		    }
		
		    // Tulis pengaturan ke file settings.cfg
		    using (StreamWriter writer = new StreamWriter(settingsFilePath))
		    {
		        writer.WriteLine("Theme=" + themeCode);
		    }
		}
		void LoadThemeSetting()
		{
		    string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Andi Arsal", "QRCode Generator","Settings");
		    string settingsFilePath = Path.Combine(folderPath, "themes.cfg");
		
		    // Cek apakah file settings.cfg ada
		    if (File.Exists(settingsFilePath))
		    {
		        using (StreamReader reader = new StreamReader(settingsFilePath))
		        {
		            string line;
		            while ((line = reader.ReadLine()) != null)
		            {
		                // Baca pengaturan bahasa
		                if (line.StartsWith("Theme="))
		                {
		                    string themeCode = line.Split('=')[1];
		                    if (themeCode == "Dark")
		                    {
		                    	setDarkTheme();
		                    }
		                    else if (themeCode == "Light")
		                    {
		                        setLightTheme();
		                    }
		                }
		            }
		        }
		    }
		    else
		    {
		        // Jika file tidak ada, set ke Tema Gelap sebagai default
		        setDarkTheme();
		    }
		}
		void setDarkTheme(){
			// Mengatur warna teks menjadi putih
		    label1.ForeColor = Color.White;
		    label2.ForeColor = Color.White;
		    label5.ForeColor = Color.White;
		    txtAddressPath.ForeColor = Color.White;
		    // Mengatur background MainForm menjadi hitam
		    prevPic.BackColor = Color.Black;
		    txtInput.ForeColor = Color.White;
		    txtInput.BackColor = Color.Black;
		    cbPattern.ForeColor = Color.White;
		    cbPattern.BackColor = Color.Black;
		    menuToolStripMenuItem.ForeColor = Color.White;
		    settingsToolStripMenuItem.ForeColor = Color.White;
		    helpToolStripMenuItem.ForeColor = Color.White;
		    this.BackColor = Color.Black;
		    darkToolStripMenuItem.Enabled = false;
		    lightToolStripMenuItem.Enabled = true;
		}
		
		void setLightTheme(){
			// Mengatur warna teks menjadi hitam
		    label1.ForeColor = Color.Black;
		    label2.ForeColor = Color.Black;
		    label5.ForeColor = Color.Black;
		    txtAddressPath.ForeColor = Color.Black;
		    // Mengatur background MainForm menjadi putih
		    prevPic.BackColor = Color.White;
		    txtInput.ForeColor = Color.Black;
		    txtInput.BackColor = Color.White;
		    cbPattern.ForeColor = Color.Black;
		    cbPattern.BackColor = Color.White;
		    menuToolStripMenuItem.ForeColor = Color.Black;
		    settingsToolStripMenuItem.ForeColor = Color.Black;
		    helpToolStripMenuItem.ForeColor = Color.Black;
		    this.BackColor = Color.White;
		    lightToolStripMenuItem.Enabled = false;
		    darkToolStripMenuItem.Enabled = true;
		    
		}
		
		void BtnImportPicClick(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.png;*.jpg;*.jpeg;";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                importedLogo = new Bitmap(openFileDialog.FileName);
                txtAddressPath.Text = openFileDialog.FileName;
                prevPic.Image = importedLogo;
                btnHapusPic.Visible = true;
            }
		}
		void BtnHapusPicClick(object sender, EventArgs e)
		{
			importedLogo = null;
            btnHapusPic.Visible = false;
            prevPic.Image = null;
            txtAddressPath.Text = null;
            if(languageToolStripMenuItem.Text == "Bahasa"){
            	MessageBox.Show("Logo dihapus!");
            }
            else if(languageToolStripMenuItem.Text == "Language"){
            	MessageBox.Show("Logo removed!");
            }
		}
		void BtnGenerateQRClick(object sender, EventArgs e)
		{
			string teks = txtInput.Text;

            if (string.IsNullOrEmpty(teks))
            {
            	if (languageToolStripMenuItem.Text == "Bahasa"){
            		MessageBox.Show("Masukkan teks untuk Kode QR!");
            	}
            	else if (languageToolStripMenuItem.Text == "Language"){
            		MessageBox.Show("Enter your text for QR Code");
            	}
                return;
            }
			var options = new EncodingOptions
			{
			    Height = 300,
			    Width = 300,
			    Margin = 1
			};
			// Tambahkan Hints ke dalam options, bukan langsung ke BarcodeWriter
			options.Hints.Add(EncodeHintType.ERROR_CORRECTION, ErrorCorrectionLevel.H);
        
			// Generate QR Code
		    var qrCodeWriter = new BarcodeWriter
			{
			    Format = BarcodeFormat.QR_CODE,
    			Options = options // gunakan options yang sudah dibuat
			};
		    	
		    Bitmap qrCodeImage = qrCodeWriter.Write(teks);
		    
		    // Terapkan pola sesuai pilihan ComboBox
            ApplyPattern(qrCodeImage);

            // Jika ada logo, letakkan di tengah QR code
            if (importedLogo != null)
            {
                int logoSize = qrCodeImage.Width / 4; // Ukuran logo kira-kira 1/4 dari QR code
                Bitmap resizedLogo = new Bitmap(importedLogo, new Size(logoSize, logoSize));

                using (Graphics g = Graphics.FromImage(qrCodeImage))
                {
                    int centerX = (qrCodeImage.Width - resizedLogo.Width) / 2;
                    int centerY = (qrCodeImage.Height - resizedLogo.Height) / 2;

                    // Membuat kotak putih di bawah logo
                    g.FillRectangle(Brushes.White, new Rectangle(centerX - 5, centerY - 5, resizedLogo.Width + 10, resizedLogo.Height + 10));

                    // Menempelkan logo di atas kotak putih
                    g.DrawImage(resizedLogo, new Point(centerX, centerY));
                }
            }

            // Menampilkan QR code di PictureBox
            picBoxPrev.Image = qrCodeImage;
		}
		void ApplyPattern(Bitmap qrCodeImage)
		{
		    string selectedPattern = cbPattern.SelectedItem.ToString();
		
		    if (selectedPattern == "Default")
		    {
		        // Tidak ada perubahan, warna hitam dan putih default
		    }
		    else if (selectedPattern == "Ocean Gradient")
		    {
		        using (Graphics g = Graphics.FromImage(qrCodeImage))
		        {
		            // Membuat gradasi hijau dan biru hanya pada bagian hitam (QR Code)
		            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
		                new Rectangle(0, 0, qrCodeImage.Width, qrCodeImage.Height),
		                Color.DarkTurquoise, Color.LimeGreen, LinearGradientMode.Horizontal))
		            {
		                for (int x = 0; x < qrCodeImage.Width; x++)
		                {
		                    for (int y = 0; y < qrCodeImage.Height; y++)
		                    {
		                        Color pixelColor = qrCodeImage.GetPixel(x, y);
		                        if (pixelColor.ToArgb() == Color.Black.ToArgb())
		                        {
		                            // Menggunakan warna gradasi untuk menggantikan bagian hitam
		                            g.FillRectangle(gradientBrush, new Rectangle(x, y, 1, 1));
		                        }
		                    }
		                }
		            }
		        }
		    }
		    else if (selectedPattern == "Maroon")
		    {
		        using (Graphics g = Graphics.FromImage(qrCodeImage))
		        {
		            using (Brush maroonBrush = new SolidBrush(Color.Maroon))
		            {
		                for (int x = 0; x < qrCodeImage.Width; x++)
		                {
		                    for (int y = 0; y < qrCodeImage.Height; y++)
		                    {
		                        if (qrCodeImage.GetPixel(x, y).R == 0) // Mengganti warna hitam
		                        {
		                            g.FillRectangle(maroonBrush, new Rectangle(x, y, 1, 1));
		                        }
		                    }
		                }
		            }
		        }
		    }
		}
		void BtnSaveClick(object sender, EventArgs e)
		{
			if (picBoxPrev.Image == null)
            {
				if (languageToolStripMenuItem.Text == "Bahasa"){
					MessageBox.Show("QR Code belum di-generate!","Pesan Kesalahan!!!");
				}
				else if (languageToolStripMenuItem.Text == "Language"){
					MessageBox.Show("QR wasn't generated yet!","Error Message!!!");
				}
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
            	string fileExtension = Path.GetExtension(saveFileDialog.FileName).ToLower();
                var format = (fileExtension == ".jpg") ? System.Drawing.Imaging.ImageFormat.Jpeg : System.Drawing.Imaging.ImageFormat.Png;
                picBoxPrev.Image.Save(saveFileDialog.FileName, format);
                
                if (languageToolStripMenuItem.Text == "Bahasa"){
					MessageBox.Show("Kode QR berhasil disimpan: " + saveFileDialog.FileName);
				}
                else if (languageToolStripMenuItem.Text == "Bahasa"){
					MessageBox.Show("QR code has been saved: " + saveFileDialog.FileName);
				}
            }
		}
		void ExitToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}

		void DanaLinkLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			qris QR = new qris();
			QR.ShowDialog();
		}
		void BahasaIndonesiaToolStripMenuItemClick(object sender, EventArgs e)
		{
			SetBahasaIndonesia();
			SaveLanguageSetting("ID");
		}
		void EnglishToolStripMenuItemClick(object sender, EventArgs e)
		{
			SetEnglish();
			SaveLanguageSetting("EN");
		}
		void DarkToolStripMenuItemClick(object sender, EventArgs e)
		{
			setDarkTheme();
			SaveThemeSetting("Dark");
		}
		void LightToolStripMenuItemClick(object sender, EventArgs e)
		{
			setLightTheme();
			SaveThemeSetting("Light");
		}
		void AboutToolStripMenuItemClick(object sender, EventArgs e)
		{
			FormAbout about = new FormAbout();
			
			//Jika membuka form About ketika interface berbahasa indonesia
			if (languageToolStripMenuItem.Text == "Bahasa"){
				about.Text = "Tentang";
				about.label3.Text = "oleh:";
				about.label4.Text = "Junior Programmer, Software Developer, IT Network \nKota Makassar, Sulawesi Selatan, INDONESIA \nKode Pos : 90234 \nSurel :";
			}
			//if you used About form in english interface
			else if (languageToolStripMenuItem.Text == "Language"){
				about.Text = "About";
				about.label3.Text = "by:";
				about.label4.Text = "Junior Programmer, Software Developer, IT Network \nMakassar City, South Sulawesi, INDONESIA \nZip Code : 90234 \nEmail :";
			}
			
			//jika tema gelap
			if (this.BackColor == Color.Black){
			    about.BackColor = Color.Black;
			    about.label1.ForeColor = Color.White;
			    about.label2.ForeColor = Color.White;
			    about.label3.ForeColor = Color.White;
			    about.label4.ForeColor = Color.White;
            }
			
			//jika tema terang
            else if(this.BackColor == Color.White){
			    about.BackColor = Color.White;
			    about.label1.ForeColor = Color.Black;
			    about.label2.ForeColor = Color.Black;
			    about.label3.ForeColor = Color.Black;
			    about.label4.ForeColor = Color.Black;
            }
			about.ShowDialog();
		}
	}
}