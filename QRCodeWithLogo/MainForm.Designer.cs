/*
 * Created by SharpDevelop.
 * User: Advan
 * Date: 28/09/2024
 * Time: 13.08
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace QRCodeWithLogo
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button btnGenerateQR;
		private System.Windows.Forms.TextBox txtInput;
		private System.Windows.Forms.PictureBox picBoxPrev;
		private System.Windows.Forms.Button btnImportPic;
		private System.Windows.Forms.Button btnSave;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnHapusPic;
		private System.Windows.Forms.Label txtAddressPath;
		private System.Windows.Forms.PictureBox prevPic;
		private System.Windows.Forms.ComboBox cbPattern;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem bahasaIndonesiaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
		private System.Windows.Forms.LinkLabel DanaLink;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.ToolStripMenuItem themeToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem darkToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem lightToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem contentsToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem indexToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem searchToolStripMenuItem;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
		private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
		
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.btnGenerateQR = new System.Windows.Forms.Button();
			this.txtInput = new System.Windows.Forms.TextBox();
			this.picBoxPrev = new System.Windows.Forms.PictureBox();
			this.btnImportPic = new System.Windows.Forms.Button();
			this.btnSave = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.btnHapusPic = new System.Windows.Forms.Button();
			this.txtAddressPath = new System.Windows.Forms.Label();
			this.prevPic = new System.Windows.Forms.PictureBox();
			this.cbPattern = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.bahasaIndonesiaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.themeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.darkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.lightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.DanaLink = new System.Windows.Forms.LinkLabel();
			this.label5 = new System.Windows.Forms.Label();
			this.contentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.indexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.searchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
			((System.ComponentModel.ISupportInitialize)(this.picBoxPrev)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.prevPic)).BeginInit();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnGenerateQR
			// 
			this.btnGenerateQR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.btnGenerateQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnGenerateQR.Location = new System.Drawing.Point(17, 499);
			this.btnGenerateQR.Name = "btnGenerateQR";
			this.btnGenerateQR.Size = new System.Drawing.Size(211, 42);
			this.btnGenerateQR.TabIndex = 0;
			this.btnGenerateQR.Text = "Generate QR";
			this.btnGenerateQR.UseVisualStyleBackColor = false;
			this.btnGenerateQR.Click += new System.EventHandler(this.BtnGenerateQRClick);
			// 
			// txtInput
			// 
			this.txtInput.BackColor = System.Drawing.Color.Black;
			this.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtInput.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtInput.ForeColor = System.Drawing.Color.White;
			this.txtInput.Location = new System.Drawing.Point(17, 104);
			this.txtInput.Multiline = true;
			this.txtInput.Name = "txtInput";
			this.txtInput.Size = new System.Drawing.Size(418, 43);
			this.txtInput.TabIndex = 1;
			// 
			// picBoxPrev
			// 
			this.picBoxPrev.BackColor = System.Drawing.Color.Transparent;
			this.picBoxPrev.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.picBoxPrev.Location = new System.Drawing.Point(170, 212);
			this.picBoxPrev.Name = "picBoxPrev";
			this.picBoxPrev.Size = new System.Drawing.Size(265, 274);
			this.picBoxPrev.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.picBoxPrev.TabIndex = 2;
			this.picBoxPrev.TabStop = false;
			// 
			// btnImportPic
			// 
			this.btnImportPic.BackColor = System.Drawing.SystemColors.Menu;
			this.btnImportPic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnImportPic.Location = new System.Drawing.Point(17, 156);
			this.btnImportPic.Name = "btnImportPic";
			this.btnImportPic.Size = new System.Drawing.Size(141, 42);
			this.btnImportPic.TabIndex = 3;
			this.btnImportPic.Text = "Import Picture";
			this.btnImportPic.UseVisualStyleBackColor = false;
			this.btnImportPic.Click += new System.EventHandler(this.BtnImportPicClick);
			// 
			// btnSave
			// 
			this.btnSave.BackColor = System.Drawing.SystemColors.InactiveCaption;
			this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSave.Location = new System.Drawing.Point(234, 499);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(201, 42);
			this.btnSave.TabIndex = 4;
			this.btnSave.Text = "Save QR Code";
			this.btnSave.UseVisualStyleBackColor = false;
			this.btnSave.Click += new System.EventHandler(this.BtnSaveClick);
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label1.Location = new System.Drawing.Point(17, 52);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(418, 49);
			this.label1.TabIndex = 5;
			this.label1.Text = "Enter Text Here !!!";
			// 
			// btnHapusPic
			// 
			this.btnHapusPic.BackColor = System.Drawing.Color.RosyBrown;
			this.btnHapusPic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHapusPic.BackgroundImage")));
			this.btnHapusPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnHapusPic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnHapusPic.ForeColor = System.Drawing.Color.Transparent;
			this.btnHapusPic.Location = new System.Drawing.Point(123, 317);
			this.btnHapusPic.Name = "btnHapusPic";
			this.btnHapusPic.Size = new System.Drawing.Size(35, 37);
			this.btnHapusPic.TabIndex = 6;
			this.btnHapusPic.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnHapusPic.UseVisualStyleBackColor = false;
			this.btnHapusPic.Visible = false;
			this.btnHapusPic.Click += new System.EventHandler(this.BtnHapusPicClick);
			// 
			// txtAddressPath
			// 
			this.txtAddressPath.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.txtAddressPath.Location = new System.Drawing.Point(170, 156);
			this.txtAddressPath.Name = "txtAddressPath";
			this.txtAddressPath.Size = new System.Drawing.Size(265, 42);
			this.txtAddressPath.TabIndex = 7;
			this.txtAddressPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// prevPic
			// 
			this.prevPic.BackColor = System.Drawing.SystemColors.MenuText;
			this.prevPic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.prevPic.Location = new System.Drawing.Point(17, 212);
			this.prevPic.Name = "prevPic";
			this.prevPic.Size = new System.Drawing.Size(147, 148);
			this.prevPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.prevPic.TabIndex = 8;
			this.prevPic.TabStop = false;
			// 
			// cbPattern
			// 
			this.cbPattern.BackColor = System.Drawing.Color.Black;
			this.cbPattern.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cbPattern.ForeColor = System.Drawing.Color.White;
			this.cbPattern.FormattingEnabled = true;
			this.cbPattern.Location = new System.Drawing.Point(17, 389);
			this.cbPattern.Name = "cbPattern";
			this.cbPattern.Size = new System.Drawing.Size(147, 28);
			this.cbPattern.TabIndex = 9;
			// 
			// label2
			// 
			this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label2.Location = new System.Drawing.Point(17, 363);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(147, 23);
			this.label2.TabIndex = 10;
			this.label2.Text = "Pattern : ";
			// 
			// menuStrip1
			// 
			this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
			this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuToolStripMenuItem,
			this.settingsToolStripMenuItem,
			this.helpToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			this.menuStrip1.Size = new System.Drawing.Size(447, 40);
			this.menuStrip1.TabIndex = 11;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// menuToolStripMenuItem
			// 
			this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.exitToolStripMenuItem});
			this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
			this.menuToolStripMenuItem.ShowShortcutKeys = false;
			this.menuToolStripMenuItem.Size = new System.Drawing.Size(90, 36);
			this.menuToolStripMenuItem.Text = "Menu";
			// 
			// exitToolStripMenuItem
			// 
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
			this.exitToolStripMenuItem.ShowShortcutKeys = false;
			this.exitToolStripMenuItem.Size = new System.Drawing.Size(210, 36);
			this.exitToolStripMenuItem.Text = "Exit";
			this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItemClick);
			// 
			// settingsToolStripMenuItem
			// 
			this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.languageToolStripMenuItem,
			this.themeToolStripMenuItem});
			this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
			this.settingsToolStripMenuItem.Size = new System.Drawing.Size(113, 36);
			this.settingsToolStripMenuItem.Text = "Settings";
			// 
			// languageToolStripMenuItem
			// 
			this.languageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.bahasaIndonesiaToolStripMenuItem,
			this.englishToolStripMenuItem});
			this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
			this.languageToolStripMenuItem.Size = new System.Drawing.Size(206, 36);
			this.languageToolStripMenuItem.Text = "Language";
			// 
			// bahasaIndonesiaToolStripMenuItem
			// 
			this.bahasaIndonesiaToolStripMenuItem.Name = "bahasaIndonesiaToolStripMenuItem";
			this.bahasaIndonesiaToolStripMenuItem.Size = new System.Drawing.Size(286, 36);
			this.bahasaIndonesiaToolStripMenuItem.Text = "Bahasa Indonesia";
			this.bahasaIndonesiaToolStripMenuItem.Click += new System.EventHandler(this.BahasaIndonesiaToolStripMenuItemClick);
			// 
			// englishToolStripMenuItem
			// 
			this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
			this.englishToolStripMenuItem.Size = new System.Drawing.Size(286, 36);
			this.englishToolStripMenuItem.Text = "English";
			this.englishToolStripMenuItem.Click += new System.EventHandler(this.EnglishToolStripMenuItemClick);
			// 
			// themeToolStripMenuItem
			// 
			this.themeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.darkToolStripMenuItem,
			this.lightToolStripMenuItem});
			this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
			this.themeToolStripMenuItem.Size = new System.Drawing.Size(206, 36);
			this.themeToolStripMenuItem.Text = "Theme";
			// 
			// darkToolStripMenuItem
			// 
			this.darkToolStripMenuItem.Name = "darkToolStripMenuItem";
			this.darkToolStripMenuItem.Size = new System.Drawing.Size(155, 36);
			this.darkToolStripMenuItem.Text = "Dark";
			this.darkToolStripMenuItem.Click += new System.EventHandler(this.DarkToolStripMenuItemClick);
			// 
			// lightToolStripMenuItem
			// 
			this.lightToolStripMenuItem.Name = "lightToolStripMenuItem";
			this.lightToolStripMenuItem.Size = new System.Drawing.Size(155, 36);
			this.lightToolStripMenuItem.Text = "Light";
			this.lightToolStripMenuItem.Click += new System.EventHandler(this.LightToolStripMenuItemClick);
			// 
			// helpToolStripMenuItem
			// 
			this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.aboutToolStripMenuItem});
			this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
			this.helpToolStripMenuItem.Size = new System.Drawing.Size(77, 36);
			this.helpToolStripMenuItem.Text = "Help";
			// 
			// aboutToolStripMenuItem
			// 
			this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
			this.aboutToolStripMenuItem.Size = new System.Drawing.Size(167, 36);
			this.aboutToolStripMenuItem.Text = "About";
			this.aboutToolStripMenuItem.Click += new System.EventHandler(this.AboutToolStripMenuItemClick);
			// 
			// DanaLink
			// 
			this.DanaLink.Location = new System.Drawing.Point(17, 577);
			this.DanaLink.Name = "DanaLink";
			this.DanaLink.Size = new System.Drawing.Size(161, 23);
			this.DanaLink.TabIndex = 13;
			this.DanaLink.TabStop = true;
			this.DanaLink.Text = "Click here";
			this.DanaLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.DanaLinkLinkClicked);
			// 
			// label5
			// 
			this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label5.Location = new System.Drawing.Point(17, 553);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(418, 24);
			this.label5.TabIndex = 12;
			this.label5.Text = "Donate via Dana Bussiness Account for support me";
			// 
			// contentsToolStripMenuItem
			// 
			this.contentsToolStripMenuItem.Name = "contentsToolStripMenuItem";
			this.contentsToolStripMenuItem.Size = new System.Drawing.Size(167, 30);
			this.contentsToolStripMenuItem.Text = "&Contents";
			// 
			// indexToolStripMenuItem
			// 
			this.indexToolStripMenuItem.Name = "indexToolStripMenuItem";
			this.indexToolStripMenuItem.Size = new System.Drawing.Size(167, 30);
			this.indexToolStripMenuItem.Text = "&Index";
			// 
			// searchToolStripMenuItem
			// 
			this.searchToolStripMenuItem.Name = "searchToolStripMenuItem";
			this.searchToolStripMenuItem.Size = new System.Drawing.Size(167, 30);
			this.searchToolStripMenuItem.Text = "&Search";
			// 
			// toolStripSeparator5
			// 
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new System.Drawing.Size(164, 6);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.MenuText;
			this.ClientSize = new System.Drawing.Size(447, 634);
			this.Controls.Add(this.DanaLink);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnHapusPic);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.cbPattern);
			this.Controls.Add(this.prevPic);
			this.Controls.Add(this.txtAddressPath);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.btnImportPic);
			this.Controls.Add(this.picBoxPrev);
			this.Controls.Add(this.txtInput);
			this.Controls.Add(this.btnGenerateQR);
			this.Controls.Add(this.menuStrip1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "QRCodeWithLogo";
			((System.ComponentModel.ISupportInitialize)(this.picBoxPrev)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.prevPic)).EndInit();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
