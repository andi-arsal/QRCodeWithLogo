using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace QRCodeWithLogo
{

	public partial class FormAbout : Form
	{
		public FormAbout()
		{
			InitializeComponent();
		}
		void Link_EmailLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			string email = "andi.arsal@outlook.co.id";
    		string mailto = "mailto:" + email;
		    try
		    {
		        Process.Start(mailto);
		    }
		    catch (Exception ex)
		    {
		        MessageBox.Show("Gagal membuka email client: " + ex.Message);
		    }
		}
	}
}
