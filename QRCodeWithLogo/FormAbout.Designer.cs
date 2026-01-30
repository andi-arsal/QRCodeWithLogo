/*
 * Created by SharpDevelop.
 * User: Advan
 * Date: 02/10/2024
 * Time: 13.45
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace QRCodeWithLogo
{
	partial class FormAbout
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.PictureBox pictureBox1;
		public System.Windows.Forms.Label label1;
		private System.Windows.Forms.PictureBox pictureBox2;
		public System.Windows.Forms.Label label2;
		public System.Windows.Forms.Label label3;
		public System.Windows.Forms.Label label4;
		public System.Windows.Forms.LinkLabel link_Email;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.label1 = new System.Windows.Forms.Label();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.link_Email = new System.Windows.Forms.LinkLabel();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(12, 83);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(110, 162);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(80, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(371, 43);
			this.label1.TabIndex = 1;
			this.label1.Text = "QR CODE Generator v1.0";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
			// 
			// pictureBox2
			// 
			this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
			this.pictureBox2.Location = new System.Drawing.Point(12, 12);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(62, 65);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 2;
			this.pictureBox2.TabStop = false;
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(128, 98);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(327, 32);
			this.label2.TabIndex = 3;
			this.label2.Text = "ANDI ARSAL NUR AL AMIN N, S.KOM";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(128, 65);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(57, 33);
			this.label3.TabIndex = 4;
			this.label3.Text = "by\r\n";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(128, 143);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(362, 113);
			this.label4.TabIndex = 5;
			this.label4.Text = "Junior Programmer, Software Developer, IT Network\r\nMakassar City, South Sulawesi," +
	" INDONESIA\r\nZip Code : 90234\r\nEmail :";
			// 
			// link_Email
			// 
			this.link_Email.Location = new System.Drawing.Point(182, 222);
			this.link_Email.Name = "link_Email";
			this.link_Email.Size = new System.Drawing.Size(273, 23);
			this.link_Email.TabIndex = 6;
			this.link_Email.TabStop = true;
			this.link_Email.Text = "andi.arsal@outlook.co.id";
			this.link_Email.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Link_EmailLinkClicked);
			// 
			// FormAbout
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(510, 262);
			this.Controls.Add(this.link_Email);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.pictureBox2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.pictureBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "FormAbout";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "About";
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			this.ResumeLayout(false);

		}
	}
}
