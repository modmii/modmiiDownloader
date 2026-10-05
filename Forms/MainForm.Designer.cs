// SPDX-FileCopyrightText: 2026 ModMii
// SPDX-License-Identifier: GPL-3.0-or-later

#nullable disable

namespace ModMiiDownloader.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabNus;
        private System.Windows.Forms.TabPage tabApps;
        private System.Windows.Forms.TabPage tabThemes;
        private System.Windows.Forms.TabPage tabCios;
        private System.Windows.Forms.TabPage tabMisc;

        private ModMiiDownloader.Controls.DownloadListSection secSysMenus;
        private ModMiiDownloader.Controls.DownloadListSection secRealSigned;
        private ModMiiDownloader.Controls.DownloadListSection secFakeSigned;
        private ModMiiDownloader.Controls.DownloadListSection secContent;
        private ModMiiDownloader.Controls.DownloadListSection secChannels;
        private ModMiiDownloader.Controls.DownloadListSection secOtherWads;
        private ModMiiDownloader.Controls.DownloadListSection secExploits;
        private ModMiiDownloader.Controls.DownloadListSection secWiiHomebrew;
        private ModMiiDownloader.Controls.DownloadListSection secBothHomebrew;
        private ModMiiDownloader.Controls.DownloadListSection secHbc;
        private ModMiiDownloader.Controls.DownloadListSection secVWiiHomebrew;
        private ModMiiDownloader.Controls.DownloadListSection secHermes;
        private ModMiiDownloader.Controls.DownloadListSection secCmios;
        private ModMiiDownloader.Controls.DownloadListSection secPc;
        private ModMiiDownloader.Controls.DownloadListSection secWiiUHomebrew;

        private ModMiiDownloader.Controls.ThemeGrid themeGrid;
        private System.Windows.Forms.Label lblThemeRegion;
        private System.Windows.Forms.Label lblThemeProtection;
        private System.Windows.Forms.Label lblChannelEffect;
        private System.Windows.Forms.ComboBox cboChannelEffect;

        private ModMiiDownloader.Controls.D2xCheckGrid d2xGrid;
        private ModMiiDownloader.Controls.WaninCheckGrid waninGrid;
        private System.Windows.Forms.Button btnD2xSettings;
        private System.Windows.Forms.Label lblBaseNote;
        private System.Windows.Forms.Button btnWiiRecommended;
        private System.Windows.Forms.Button btnVWiiRecommended;
        private System.Windows.Forms.Label lblUnrecommendedNote;
        private System.Windows.Forms.Label lblSlotNote;

        private System.Windows.Forms.Panel bottomBar;
        private System.Windows.Forms.Label lblBrickWarning;
        private System.Windows.Forms.Panel legend;
        private System.Windows.Forms.PictureBox picRecommended;
        private System.Windows.Forms.Label lblRecommended;
        private System.Windows.Forms.PictureBox picAutoUpdate;
        private System.Windows.Forms.Label lblAutoUpdate;
        private System.Windows.Forms.PictureBox picSemiRecommended;
        private System.Windows.Forms.Label lblSemiRecommended;
        private System.Windows.Forms.PictureBox picSemiAutoUpdate;
        private System.Windows.Forms.Label lblSemiAutoUpdate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDownload;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabNus = new System.Windows.Forms.TabPage();
            this.tabApps = new System.Windows.Forms.TabPage();
            this.tabThemes = new System.Windows.Forms.TabPage();
            this.tabCios = new System.Windows.Forms.TabPage();
            this.tabMisc = new System.Windows.Forms.TabPage();
            this.secSysMenus = new ModMiiDownloader.Controls.DownloadListSection();
            this.secRealSigned = new ModMiiDownloader.Controls.DownloadListSection();
            this.secFakeSigned = new ModMiiDownloader.Controls.DownloadListSection();
            this.secContent = new ModMiiDownloader.Controls.DownloadListSection();
            this.secChannels = new ModMiiDownloader.Controls.DownloadListSection();
            this.secOtherWads = new ModMiiDownloader.Controls.DownloadListSection();
            this.secExploits = new ModMiiDownloader.Controls.DownloadListSection();
            this.secWiiHomebrew = new ModMiiDownloader.Controls.DownloadListSection();
            this.secBothHomebrew = new ModMiiDownloader.Controls.DownloadListSection();
            this.secHbc = new ModMiiDownloader.Controls.DownloadListSection();
            this.secVWiiHomebrew = new ModMiiDownloader.Controls.DownloadListSection();
            this.secHermes = new ModMiiDownloader.Controls.DownloadListSection();
            this.secCmios = new ModMiiDownloader.Controls.DownloadListSection();
            this.secPc = new ModMiiDownloader.Controls.DownloadListSection();
            this.secWiiUHomebrew = new ModMiiDownloader.Controls.DownloadListSection();
            this.themeGrid = new ModMiiDownloader.Controls.ThemeGrid();
            this.lblThemeRegion = new System.Windows.Forms.Label();
            this.lblThemeProtection = new System.Windows.Forms.Label();
            this.lblChannelEffect = new System.Windows.Forms.Label();
            this.cboChannelEffect = new System.Windows.Forms.ComboBox();
            this.d2xGrid = new ModMiiDownloader.Controls.D2xCheckGrid();
            this.waninGrid = new ModMiiDownloader.Controls.WaninCheckGrid();
            this.btnD2xSettings = new System.Windows.Forms.Button();
            this.lblBaseNote = new System.Windows.Forms.Label();
            this.btnWiiRecommended = new System.Windows.Forms.Button();
            this.btnVWiiRecommended = new System.Windows.Forms.Button();
            this.lblUnrecommendedNote = new System.Windows.Forms.Label();
            this.lblSlotNote = new System.Windows.Forms.Label();
            this.bottomBar = new System.Windows.Forms.Panel();
            this.lblBrickWarning = new System.Windows.Forms.Label();
            this.legend = new System.Windows.Forms.Panel();
            this.picRecommended = new System.Windows.Forms.PictureBox();
            this.lblRecommended = new System.Windows.Forms.Label();
            this.picAutoUpdate = new System.Windows.Forms.PictureBox();
            this.lblAutoUpdate = new System.Windows.Forms.Label();
            this.picSemiRecommended = new System.Windows.Forms.PictureBox();
            this.lblSemiRecommended = new System.Windows.Forms.Label();
            this.picSemiAutoUpdate = new System.Windows.Forms.PictureBox();
            this.lblSemiAutoUpdate = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabs.SuspendLayout();
            this.tabNus.SuspendLayout();
            this.tabApps.SuspendLayout();
            this.tabThemes.SuspendLayout();
            this.tabCios.SuspendLayout();
            this.tabMisc.SuspendLayout();
            this.bottomBar.SuspendLayout();
            this.legend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picRecommended)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAutoUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSemiRecommended)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSemiAutoUpdate)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // tabs
            //
            this.tabs.Controls.Add(this.tabNus);
            this.tabs.Controls.Add(this.tabApps);
            this.tabs.Controls.Add(this.tabThemes);
            this.tabs.Controls.Add(this.tabCios);
            this.tabs.Controls.Add(this.tabMisc);
            this.tabs.ItemSize = new System.Drawing.Size(156, 34);
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(792, 474);
            this.tabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabs.TabIndex = 0;
            //
            // tabNus
            //
            this.tabNus.Controls.Add(this.secSysMenus);
            this.tabNus.Controls.Add(this.secRealSigned);
            this.tabNus.Controls.Add(this.secFakeSigned);
            this.tabNus.Controls.Add(this.secContent);
            this.tabNus.Controls.Add(this.secChannels);
            this.tabNus.Controls.Add(this.secOtherWads);
            this.tabNus.Location = new System.Drawing.Point(4, 38);
            this.tabNus.Name = "tabNus";
            this.tabNus.Size = new System.Drawing.Size(784, 432);
            this.tabNus.TabIndex = 0;
            this.tabNus.Text = "NUS";
            this.tabNus.UseVisualStyleBackColor = true;
            //
            // tabApps
            //
            this.tabApps.Controls.Add(this.secExploits);
            this.tabApps.Controls.Add(this.secWiiHomebrew);
            this.tabApps.Controls.Add(this.secBothHomebrew);
            this.tabApps.Controls.Add(this.secHbc);
            this.tabApps.Controls.Add(this.secVWiiHomebrew);
            this.tabApps.Location = new System.Drawing.Point(4, 38);
            this.tabApps.Name = "tabApps";
            this.tabApps.Size = new System.Drawing.Size(784, 432);
            this.tabApps.TabIndex = 1;
            this.tabApps.Text = "(v)Wii Apps";
            this.tabApps.UseVisualStyleBackColor = true;
            //
            // tabThemes
            //
            this.tabThemes.Controls.Add(this.themeGrid);
            this.tabThemes.Controls.Add(this.lblThemeRegion);
            this.tabThemes.Controls.Add(this.lblThemeProtection);
            this.tabThemes.Controls.Add(this.lblChannelEffect);
            this.tabThemes.Controls.Add(this.cboChannelEffect);
            this.tabThemes.Location = new System.Drawing.Point(4, 38);
            this.tabThemes.Name = "tabThemes";
            this.tabThemes.Size = new System.Drawing.Size(784, 432);
            this.tabThemes.TabIndex = 2;
            this.tabThemes.Text = "System Menu Themes";
            this.tabThemes.UseVisualStyleBackColor = true;
            //
            // tabCios
            //
            this.tabCios.Controls.Add(this.d2xGrid);
            this.tabCios.Controls.Add(this.waninGrid);
            this.tabCios.Controls.Add(this.secHermes);
            this.tabCios.Controls.Add(this.secCmios);
            this.tabCios.Controls.Add(this.btnD2xSettings);
            this.tabCios.Controls.Add(this.lblBaseNote);
            this.tabCios.Controls.Add(this.btnWiiRecommended);
            this.tabCios.Controls.Add(this.btnVWiiRecommended);
            this.tabCios.Controls.Add(this.lblUnrecommendedNote);
            this.tabCios.Controls.Add(this.lblSlotNote);
            this.tabCios.Location = new System.Drawing.Point(4, 38);
            this.tabCios.Name = "tabCios";
            this.tabCios.Size = new System.Drawing.Size(784, 432);
            this.tabCios.TabIndex = 3;
            this.tabCios.Text = "cIOSs && cMIOSs";
            this.tabCios.UseVisualStyleBackColor = true;
            //
            // tabMisc
            //
            this.tabMisc.Controls.Add(this.secWiiUHomebrew);
            this.tabMisc.Controls.Add(this.secPc);
            this.tabMisc.Location = new System.Drawing.Point(4, 38);
            this.tabMisc.Name = "tabMisc";
            this.tabMisc.Size = new System.Drawing.Size(784, 432);
            this.tabMisc.TabIndex = 4;
            this.tabMisc.Text = "Wii U && PC Apps";
            this.tabMisc.UseVisualStyleBackColor = true;
            //
            // secSysMenus
            //
            this.secSysMenus.Category = "sysmenus";
            this.secSysMenus.Location = new System.Drawing.Point(5, 5);
            this.secSysMenus.Name = "secSysMenus";
            this.secSysMenus.Page = "nus";
            this.secSysMenus.Size = new System.Drawing.Size(254, 207);
            this.secSysMenus.TabIndex = 0;
            this.secSysMenus.TabStop = false;
            this.secSysMenus.Text = "System Menus";
            //
            // secRealSigned
            //
            this.secRealSigned.Category = "realsigned";
            this.secRealSigned.Location = new System.Drawing.Point(265, 5);
            this.secRealSigned.Name = "secRealSigned";
            this.secRealSigned.Page = "nus";
            this.secRealSigned.Size = new System.Drawing.Size(254, 207);
            this.secRealSigned.TabIndex = 1;
            this.secRealSigned.TabStop = false;
            this.secRealSigned.Text = "Non-Fakesigned IOSs/MIOS";
            //
            // secFakeSigned
            //
            this.secFakeSigned.Category = "fakesigned";
            this.secFakeSigned.Location = new System.Drawing.Point(525, 5);
            this.secFakeSigned.Name = "secFakeSigned";
            this.secFakeSigned.Page = "nus";
            this.secFakeSigned.Size = new System.Drawing.Size(254, 207);
            this.secFakeSigned.TabIndex = 2;
            this.secFakeSigned.TabStop = false;
            this.secFakeSigned.Text = "Fakesigned IOSs";
            //
            // secContent
            //
            this.secContent.Category = "content";
            this.secContent.Location = new System.Drawing.Point(5, 218);
            this.secContent.Name = "secContent";
            this.secContent.Page = "nus";
            this.secContent.Size = new System.Drawing.Size(254, 207);
            this.secContent.TabIndex = 3;
            this.secContent.TabStop = false;
            this.secContent.Text = "Content Files";
            //
            // secChannels
            //
            this.secChannels.Category = "channels";
            this.secChannels.Location = new System.Drawing.Point(265, 218);
            this.secChannels.Name = "secChannels";
            this.secChannels.Page = "nus";
            this.secChannels.Size = new System.Drawing.Size(254, 207);
            this.secChannels.TabIndex = 4;
            this.secChannels.TabStop = false;
            this.secChannels.Text = "Channels";
            //
            // secOtherWads
            //
            this.secOtherWads.Category = "other";
            this.secOtherWads.Location = new System.Drawing.Point(525, 218);
            this.secOtherWads.Name = "secOtherWads";
            this.secOtherWads.Page = "nus";
            this.secOtherWads.Size = new System.Drawing.Size(254, 207);
            this.secOtherWads.TabIndex = 5;
            this.secOtherWads.TabStop = false;
            this.secOtherWads.Text = "Other WADs";
            //
            // secExploits
            //
            this.secExploits.Category = "exploits";
            this.secExploits.Location = new System.Drawing.Point(5, 5);
            this.secExploits.Name = "secExploits";
            this.secExploits.Page = "wiiHaxx";
            this.secExploits.Size = new System.Drawing.Size(254, 207);
            this.secExploits.TabIndex = 0;
            this.secExploits.TabStop = false;
            this.secExploits.Text = "Exploits";
            //
            // secWiiHomebrew
            //
            this.secWiiHomebrew.Category = "wiiHomebrew";
            this.secWiiHomebrew.Location = new System.Drawing.Point(265, 5);
            this.secWiiHomebrew.Name = "secWiiHomebrew";
            this.secWiiHomebrew.Page = "wiiHaxx";
            this.secWiiHomebrew.Size = new System.Drawing.Size(254, 207);
            this.secWiiHomebrew.TabIndex = 1;
            this.secWiiHomebrew.TabStop = false;
            this.secWiiHomebrew.Text = "Wii-Only Homebrew";
            //
            // secBothHomebrew
            //
            this.secBothHomebrew.Category = "bothHomebrew";
            this.secBothHomebrew.Location = new System.Drawing.Point(525, 5);
            this.secBothHomebrew.Name = "secBothHomebrew";
            this.secBothHomebrew.Page = "wiiHaxx";
            this.secBothHomebrew.Size = new System.Drawing.Size(254, 420);
            this.secBothHomebrew.TabIndex = 2;
            this.secBothHomebrew.TabStop = false;
            this.secBothHomebrew.Text = "(v)Wii Homebrew";
            //
            // secHbc
            //
            this.secHbc.Category = "hbc";
            this.secHbc.Location = new System.Drawing.Point(5, 218);
            this.secHbc.Name = "secHbc";
            this.secHbc.Page = "wiiHaxx";
            this.secHbc.Size = new System.Drawing.Size(254, 207);
            this.secHbc.TabIndex = 3;
            this.secHbc.TabStop = false;
            this.secHbc.Text = "Homebrew Channels";
            //
            // secVWiiHomebrew
            //
            this.secVWiiHomebrew.Category = "vWiiHomebrew";
            this.secVWiiHomebrew.Location = new System.Drawing.Point(265, 218);
            this.secVWiiHomebrew.Name = "secVWiiHomebrew";
            this.secVWiiHomebrew.Page = "wiiHaxx";
            this.secVWiiHomebrew.Size = new System.Drawing.Size(254, 207);
            this.secVWiiHomebrew.TabIndex = 4;
            this.secVWiiHomebrew.TabStop = false;
            this.secVWiiHomebrew.Text = "vWii Only Homebrew";
            //
            // secHermes
            //
            this.secHermes.Category = "hermes";
            this.secHermes.Location = new System.Drawing.Point(501, 5);
            this.secHermes.Name = "secHermes";
            this.secHermes.Page = "cios";
            this.secHermes.Size = new System.Drawing.Size(278, 151);
            this.secHermes.TabIndex = 2;
            this.secHermes.TabStop = false;
            this.secHermes.Text = "Hermes cIOSs";
            //
            // secCmios
            //
            this.secCmios.Category = "cmios";
            this.secCmios.Location = new System.Drawing.Point(501, 162);
            this.secCmios.Name = "secCmios";
            this.secCmios.Page = "cios";
            this.secCmios.Size = new System.Drawing.Size(278, 151);
            this.secCmios.TabIndex = 3;
            this.secCmios.TabStop = false;
            this.secCmios.Text = "cMIOSs";
            //
            // secPc
            //
            this.secPc.Category = "pc";
            this.secPc.Location = new System.Drawing.Point(395, 5);
            this.secPc.Name = "secPc";
            this.secPc.Page = "misc";
            this.secPc.Size = new System.Drawing.Size(384, 420);
            this.secPc.TabIndex = 1;
            this.secPc.TabStop = false;
            this.secPc.Text = "PC Programs";
            //
            // secWiiUHomebrew
            //
            this.secWiiUHomebrew.Category = "wiiuHomebrew";
            this.secWiiUHomebrew.Location = new System.Drawing.Point(5, 5);
            this.secWiiUHomebrew.Name = "secWiiUHomebrew";
            this.secWiiUHomebrew.Page = "misc";
            this.secWiiUHomebrew.Size = new System.Drawing.Size(384, 420);
            this.secWiiUHomebrew.TabIndex = 0;
            this.secWiiUHomebrew.TabStop = false;
            this.secWiiUHomebrew.Text = "Wii U Homebrew";
            //
            // themeGrid
            //
            this.themeGrid.Location = new System.Drawing.Point(5, 5);
            this.themeGrid.Name = "themeGrid";
            this.themeGrid.Size = new System.Drawing.Size(774, 368);
            this.themeGrid.TabIndex = 0;
            //
            // lblThemeRegion
            //
            this.lblThemeRegion.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThemeRegion.Location = new System.Drawing.Point(5, 379);
            this.lblThemeRegion.Name = "lblThemeRegion";
            this.lblThemeRegion.Size = new System.Drawing.Size(282, 46);
            this.lblThemeRegion.TabIndex = 1;
            this.lblThemeRegion.Text = "ONLY INSTALL THEMES FOR YOUR SPECIFIC SYSTEM MENU VERSION AND REGION!";
            this.lblThemeRegion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblThemeProtection
            //
            this.lblThemeProtection.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThemeProtection.Location = new System.Drawing.Point(291, 379);
            this.lblThemeProtection.Name = "lblThemeProtection";
            this.lblThemeProtection.Size = new System.Drawing.Size(282, 46);
            this.lblThemeProtection.TabIndex = 2;
            this.lblThemeProtection.Text = "DON\'T INSTALL THEMES WITHOUT PROTECTION: BOOTMII, PRIILOADER AND NAND BACKUP";
            this.lblThemeProtection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblChannelEffect
            //
            this.lblChannelEffect.Location = new System.Drawing.Point(579, 392);
            this.lblChannelEffect.Name = "lblChannelEffect";
            this.lblChannelEffect.Size = new System.Drawing.Size(94, 20);
            this.lblChannelEffect.TabIndex = 3;
            this.lblChannelEffect.Text = "Channel Effect:";
            this.lblChannelEffect.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cboChannelEffect
            //
            this.cboChannelEffect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChannelEffect.FormattingEnabled = true;
            this.cboChannelEffect.Items.AddRange(new object[] {
            "No-Spin",
            "Spin",
            "Fast-Spin"});
            this.cboChannelEffect.Location = new System.Drawing.Point(675, 389);
            this.cboChannelEffect.Name = "cboChannelEffect";
            this.cboChannelEffect.Size = new System.Drawing.Size(104, 23);
            this.cboChannelEffect.TabIndex = 4;
            //
            // d2xGrid
            //
            this.d2xGrid.Location = new System.Drawing.Point(5, 5);
            this.d2xGrid.Name = "d2xGrid";
            this.d2xGrid.Size = new System.Drawing.Size(260, 308);
            this.d2xGrid.TabIndex = 0;
            this.d2xGrid.TabStop = false;
            this.d2xGrid.Text = "d2x cIOSs";
            //
            // waninGrid
            //
            this.waninGrid.Location = new System.Drawing.Point(271, 5);
            this.waninGrid.Name = "waninGrid";
            this.waninGrid.Size = new System.Drawing.Size(224, 308);
            this.waninGrid.TabIndex = 1;
            this.waninGrid.TabStop = false;
            this.waninGrid.Text = "Waninkoko cIOSs";
            //
            // btnD2xSettings
            //
            this.btnD2xSettings.Location = new System.Drawing.Point(5, 319);
            this.btnD2xSettings.Name = "btnD2xSettings";
            this.btnD2xSettings.Size = new System.Drawing.Size(110, 66);
            this.btnD2xSettings.TabIndex = 4;
            this.btnD2xSettings.Text = "d2x Version\r\nSettings";
            this.btnD2xSettings.UseVisualStyleBackColor = true;
            //
            // lblBaseNote
            //
            this.lblBaseNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaseNote.Location = new System.Drawing.Point(121, 319);
            this.lblBaseNote.Name = "lblBaseNote";
            this.lblBaseNote.Size = new System.Drawing.Size(212, 66);
            this.lblBaseNote.TabIndex = 5;
            this.lblBaseNote.Text = "Note: The number in brackets indicates the base IOS; e.g., cIOS249 [56] = cIOS in " +
    "slot 249 based on IOS56";
            this.lblBaseNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnWiiRecommended
            //
            this.btnWiiRecommended.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnWiiRecommended.Location = new System.Drawing.Point(339, 319);
            this.btnWiiRecommended.Name = "btnWiiRecommended";
            this.btnWiiRecommended.Size = new System.Drawing.Size(142, 66);
            this.btnWiiRecommended.TabIndex = 6;
            this.btnWiiRecommended.Text = "Select Recommended\r\n(Wii)";
            this.btnWiiRecommended.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnWiiRecommended.UseVisualStyleBackColor = true;
            //
            // btnVWiiRecommended
            //
            this.btnVWiiRecommended.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVWiiRecommended.Location = new System.Drawing.Point(487, 319);
            this.btnVWiiRecommended.Name = "btnVWiiRecommended";
            this.btnVWiiRecommended.Size = new System.Drawing.Size(142, 66);
            this.btnVWiiRecommended.TabIndex = 7;
            this.btnVWiiRecommended.Text = "Select Recommended\r\n(vWii)";
            this.btnVWiiRecommended.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVWiiRecommended.UseVisualStyleBackColor = true;
            //
            // lblUnrecommendedNote
            //
            this.lblUnrecommendedNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUnrecommendedNote.Location = new System.Drawing.Point(635, 319);
            this.lblUnrecommendedNote.Name = "lblUnrecommendedNote";
            this.lblUnrecommendedNote.Size = new System.Drawing.Size(144, 66);
            this.lblUnrecommendedNote.TabIndex = 8;
            this.lblUnrecommendedNote.Text = "Unrecommended cIOSs are intended for compatibility testing or unique situations";
            this.lblUnrecommendedNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSlotNote
            //
            this.lblSlotNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotNote.Location = new System.Drawing.Point(5, 391);
            this.lblSlotNote.Name = "lblSlotNote";
            this.lblSlotNote.Size = new System.Drawing.Size(774, 34);
            this.lblSlotNote.TabIndex = 9;
            this.lblSlotNote.Text = "Note: Only one cIOS can be installed to a slot (e.g. 249); To change a cIOS\'s slot" +
    " either use ModMii\'s Advanced Downloads Menu or open downloaded WADs using ModMii" +
    " or ShowMiiWads to edit them";
            this.lblSlotNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // bottomBar
            //
            this.bottomBar.Controls.Add(this.lblBrickWarning);
            this.bottomBar.Controls.Add(this.legend);
            this.bottomBar.Controls.Add(this.btnSearch);
            this.bottomBar.Controls.Add(this.btnDownload);
            this.bottomBar.Location = new System.Drawing.Point(0, 474);
            this.bottomBar.Name = "bottomBar";
            this.bottomBar.Size = new System.Drawing.Size(792, 66);
            this.bottomBar.TabIndex = 1;
            //
            // lblBrickWarning
            //
            this.lblBrickWarning.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrickWarning.Location = new System.Drawing.Point(5, 6);
            this.lblBrickWarning.Name = "lblBrickWarning";
            this.lblBrickWarning.Size = new System.Drawing.Size(204, 54);
            this.lblBrickWarning.TabIndex = 0;
            this.lblBrickWarning.Text = "Some of these files MAY CAUSE BRICK if you do not know what you are doing!";
            this.lblBrickWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // legend
            //
            this.legend.Controls.Add(this.picRecommended);
            this.legend.Controls.Add(this.lblRecommended);
            this.legend.Controls.Add(this.picAutoUpdate);
            this.legend.Controls.Add(this.lblAutoUpdate);
            this.legend.Controls.Add(this.picSemiRecommended);
            this.legend.Controls.Add(this.lblSemiRecommended);
            this.legend.Controls.Add(this.picSemiAutoUpdate);
            this.legend.Controls.Add(this.lblSemiAutoUpdate);
            this.legend.Location = new System.Drawing.Point(215, 6);
            this.legend.Name = "legend";
            this.legend.Size = new System.Drawing.Size(372, 54);
            this.legend.TabIndex = 1;
            //
            // picRecommended
            //
            this.picRecommended.Location = new System.Drawing.Point(2, 5);
            this.picRecommended.Name = "picRecommended";
            this.picRecommended.Size = new System.Drawing.Size(16, 16);
            this.picRecommended.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRecommended.TabIndex = 0;
            this.picRecommended.TabStop = false;
            //
            // lblRecommended
            //
            this.lblRecommended.Location = new System.Drawing.Point(22, 6);
            this.lblRecommended.Name = "lblRecommended";
            this.lblRecommended.Size = new System.Drawing.Size(126, 17);
            this.lblRecommended.TabIndex = 1;
            this.lblRecommended.Text = "Recommended";
            //
            // picAutoUpdate
            //
            this.picAutoUpdate.Location = new System.Drawing.Point(152, 5);
            this.picAutoUpdate.Name = "picAutoUpdate";
            this.picAutoUpdate.Size = new System.Drawing.Size(16, 16);
            this.picAutoUpdate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAutoUpdate.TabIndex = 2;
            this.picAutoUpdate.TabStop = false;
            //
            // lblAutoUpdate
            //
            this.lblAutoUpdate.Location = new System.Drawing.Point(172, 6);
            this.lblAutoUpdate.Name = "lblAutoUpdate";
            this.lblAutoUpdate.Size = new System.Drawing.Size(200, 17);
            this.lblAutoUpdate.TabIndex = 3;
            this.lblAutoUpdate.Text = "Auto-Updating";
            //
            // picSemiRecommended
            //
            this.picSemiRecommended.Location = new System.Drawing.Point(2, 32);
            this.picSemiRecommended.Name = "picSemiRecommended";
            this.picSemiRecommended.Size = new System.Drawing.Size(16, 16);
            this.picSemiRecommended.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSemiRecommended.TabIndex = 4;
            this.picSemiRecommended.TabStop = false;
            //
            // lblSemiRecommended
            //
            this.lblSemiRecommended.Location = new System.Drawing.Point(22, 33);
            this.lblSemiRecommended.Name = "lblSemiRecommended";
            this.lblSemiRecommended.Size = new System.Drawing.Size(126, 17);
            this.lblSemiRecommended.TabIndex = 5;
            this.lblSemiRecommended.Text = "Semi-Recommended";
            //
            // picSemiAutoUpdate
            //
            this.picSemiAutoUpdate.Location = new System.Drawing.Point(152, 32);
            this.picSemiAutoUpdate.Name = "picSemiAutoUpdate";
            this.picSemiAutoUpdate.Size = new System.Drawing.Size(16, 16);
            this.picSemiAutoUpdate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSemiAutoUpdate.TabIndex = 6;
            this.picSemiAutoUpdate.TabStop = false;
            //
            // lblSemiAutoUpdate
            //
            this.lblSemiAutoUpdate.Location = new System.Drawing.Point(172, 33);
            this.lblSemiAutoUpdate.Name = "lblSemiAutoUpdate";
            this.lblSemiAutoUpdate.Size = new System.Drawing.Size(200, 17);
            this.lblSemiAutoUpdate.TabIndex = 7;
            this.lblSemiAutoUpdate.Text = "Updated when XFlak Remembers";
            //
            // btnSearch
            //
            this.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearch.Location = new System.Drawing.Point(593, 13);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(88, 40);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.UseVisualStyleBackColor = true;
            //
            // btnDownload
            //
            this.btnDownload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDownload.Location = new System.Drawing.Point(687, 13);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(98, 40);
            this.btnDownload.TabIndex = 3;
            this.btnDownload.Text = "Download";
            this.btnDownload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDownload.UseVisualStyleBackColor = true;
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 540);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(792, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 2;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(777, 17);
            this.statusLabel.Spring = true;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 562);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.bottomBar);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ModMii";
            this.tabs.ResumeLayout(false);
            this.tabNus.ResumeLayout(false);
            this.tabApps.ResumeLayout(false);
            this.tabThemes.ResumeLayout(false);
            this.tabCios.ResumeLayout(false);
            this.tabMisc.ResumeLayout(false);
            this.bottomBar.ResumeLayout(false);
            this.legend.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picRecommended)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAutoUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSemiRecommended)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSemiAutoUpdate)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
