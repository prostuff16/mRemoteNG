using mRemoteNG.UI.Controls;
using mRemoteNG.Resources.Language;

namespace mRemoteNG.UI.Forms.OptionsPages
{
	
    public sealed partial class TabsPanelsPage : OptionsPage
	{
			
		//UserControl overrides dispose to clean up the component list.
		[System.Diagnostics.DebuggerNonUserCode()]protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components != null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}
			
		//Required by the Windows Form Designer
		private System.ComponentModel.Container components = null;
			
		//NOTE: The following procedure is required by the Windows Form Designer
		//It can be modified using the Windows Form Designer.
		//Do not modify it using the code editor.
		[System.Diagnostics.DebuggerStepThrough()]
        private void InitializeComponent()
		{
            this.chkAlwaysShowPanelTabs = new MrngCheckBox();
            this.chkAlwaysShowConnectionTabs = new MrngCheckBox();
            this.chkIdentifyQuickConnectTabs = new MrngCheckBox();
            this.chkOpenNewTabRightOfSelected = new MrngCheckBox();
            this.chkAlwaysShowPanelSelectionDlg = new MrngCheckBox();
            this.chkShowLogonInfoOnTabs = new MrngCheckBox();
            this.chkDoubleClickClosesTab = new MrngCheckBox();
            this.chkShowProtocolOnTabs = new MrngCheckBox();
            this.chkCreateEmptyPanelOnStart = new MrngCheckBox();
            this.txtBoxPanelName = new mRemoteNG.UI.Controls.MrngTextBox();
            this.lblPanelName = new mRemoteNG.UI.Controls.MrngLabel();
            this.chkSendToScreenRdpFullscreen = new MrngCheckBox();
            this.chkMoveOffscreenPanelsIntoView = new MrngCheckBox();
            this.SuspendLayout();
            // 
            // chkAlwaysShowPanelTabs
            // 
            this.chkAlwaysShowPanelTabs._mice = MrngCheckBox.MouseState.OUT;
            this.chkAlwaysShowPanelTabs.AutoSize = true;
            this.chkAlwaysShowPanelTabs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAlwaysShowPanelTabs.Location = new System.Drawing.Point(3, 3);
            this.chkAlwaysShowPanelTabs.Name = "chkAlwaysShowPanelTabs";
            this.chkAlwaysShowPanelTabs.Size = new System.Drawing.Size(149, 17);
            this.chkAlwaysShowPanelTabs.TabIndex = 0;
            this.chkAlwaysShowPanelTabs.Text = "Always show panel tabs";
            this.chkAlwaysShowPanelTabs.UseVisualStyleBackColor = true;
            // 
            // chkAlwaysShowConnectionTabs
            // 
            this.chkAlwaysShowConnectionTabs._mice = MrngCheckBox.MouseState.OUT;
            this.chkAlwaysShowConnectionTabs.AutoSize = true;
            this.chkAlwaysShowConnectionTabs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAlwaysShowConnectionTabs.Location = new System.Drawing.Point(3, 26);
            this.chkAlwaysShowConnectionTabs.Name = "chkAlwaysShowConnectionTabs";
            this.chkAlwaysShowConnectionTabs.Size = new System.Drawing.Size(178, 17);
            this.chkAlwaysShowConnectionTabs.TabIndex = 0;
            this.chkAlwaysShowConnectionTabs.Text = "Always show connection tabs";
            this.chkAlwaysShowConnectionTabs.UseVisualStyleBackColor = true;
            this.chkAlwaysShowConnectionTabs.Visible = false;
            // 
            // chkIdentifyQuickConnectTabs
            // 
            this.chkIdentifyQuickConnectTabs._mice = MrngCheckBox.MouseState.OUT;
            this.chkIdentifyQuickConnectTabs.AutoSize = true;
            this.chkIdentifyQuickConnectTabs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIdentifyQuickConnectTabs.Location = new System.Drawing.Point(3, 118);
            this.chkIdentifyQuickConnectTabs.Name = "chkIdentifyQuickConnectTabs";
            this.chkIdentifyQuickConnectTabs.Size = new System.Drawing.Size(315, 17);
            this.chkIdentifyQuickConnectTabs.TabIndex = 4;
            this.chkIdentifyQuickConnectTabs.Text = Language.IdentifyQuickConnectTabs;
            this.chkIdentifyQuickConnectTabs.UseVisualStyleBackColor = true;
            // 
            // chkOpenNewTabRightOfSelected
            // 
            this.chkOpenNewTabRightOfSelected._mice = MrngCheckBox.MouseState.OUT;
            this.chkOpenNewTabRightOfSelected.AutoSize = true;
            this.chkOpenNewTabRightOfSelected.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOpenNewTabRightOfSelected.Location = new System.Drawing.Point(3, 49);
            this.chkOpenNewTabRightOfSelected.Name = "chkOpenNewTabRightOfSelected";
            this.chkOpenNewTabRightOfSelected.Size = new System.Drawing.Size(309, 17);
            this.chkOpenNewTabRightOfSelected.TabIndex = 1;
            this.chkOpenNewTabRightOfSelected.Text = "Open new tab to the right of the currently selected tab";
            this.chkOpenNewTabRightOfSelected.UseVisualStyleBackColor = true;
            // 
            // chkAlwaysShowPanelSelectionDlg
            // 
            this.chkAlwaysShowPanelSelectionDlg._mice = MrngCheckBox.MouseState.OUT;
            this.chkAlwaysShowPanelSelectionDlg.AutoSize = true;
            this.chkAlwaysShowPanelSelectionDlg.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAlwaysShowPanelSelectionDlg.Location = new System.Drawing.Point(3, 164);
            this.chkAlwaysShowPanelSelectionDlg.Name = "chkAlwaysShowPanelSelectionDlg";
            this.chkAlwaysShowPanelSelectionDlg.Size = new System.Drawing.Size(347, 17);
            this.chkAlwaysShowPanelSelectionDlg.TabIndex = 6;
            this.chkAlwaysShowPanelSelectionDlg.Text = "Always show panel selection dialog when opening connectins";
            this.chkAlwaysShowPanelSelectionDlg.UseVisualStyleBackColor = true;
            // 
            // chkShowLogonInfoOnTabs
            // 
            this.chkShowLogonInfoOnTabs._mice = MrngCheckBox.MouseState.OUT;
            this.chkShowLogonInfoOnTabs.AutoSize = true;
            this.chkShowLogonInfoOnTabs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowLogonInfoOnTabs.Location = new System.Drawing.Point(3, 72);
            this.chkShowLogonInfoOnTabs.Name = "chkShowLogonInfoOnTabs";
            this.chkShowLogonInfoOnTabs.Size = new System.Drawing.Size(226, 17);
            this.chkShowLogonInfoOnTabs.TabIndex = 2;
            this.chkShowLogonInfoOnTabs.Text = "Show logon information on tab names";
            this.chkShowLogonInfoOnTabs.UseVisualStyleBackColor = true;
            // 
            // chkDoubleClickClosesTab
            // 
            this.chkDoubleClickClosesTab._mice = MrngCheckBox.MouseState.OUT;
            this.chkDoubleClickClosesTab.AutoSize = true;
            this.chkDoubleClickClosesTab.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDoubleClickClosesTab.Location = new System.Drawing.Point(3, 141);
            this.chkDoubleClickClosesTab.Name = "chkDoubleClickClosesTab";
            this.chkDoubleClickClosesTab.Size = new System.Drawing.Size(170, 17);
            this.chkDoubleClickClosesTab.TabIndex = 5;
            this.chkDoubleClickClosesTab.Text = "Double click on tab closes it";
            this.chkDoubleClickClosesTab.UseVisualStyleBackColor = true;
            // 
            // chkShowProtocolOnTabs
            // 
            this.chkShowProtocolOnTabs._mice = MrngCheckBox.MouseState.OUT;
            this.chkShowProtocolOnTabs.AutoSize = true;
            this.chkShowProtocolOnTabs.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowProtocolOnTabs.Location = new System.Drawing.Point(3, 95);
            this.chkShowProtocolOnTabs.Name = "chkShowProtocolOnTabs";
            this.chkShowProtocolOnTabs.Size = new System.Drawing.Size(180, 17);
            this.chkShowProtocolOnTabs.TabIndex = 3;
            this.chkShowProtocolOnTabs.Text = "Show protocols on tab names";
            this.chkShowProtocolOnTabs.UseVisualStyleBackColor = true;
            // 
            // chkCreateEmptyPanelOnStart
            // 
            this.chkCreateEmptyPanelOnStart._mice = MrngCheckBox.MouseState.OUT;
            this.chkCreateEmptyPanelOnStart.AutoSize = true;
            this.chkCreateEmptyPanelOnStart.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCreateEmptyPanelOnStart.Location = new System.Drawing.Point(3, 187);
            this.chkCreateEmptyPanelOnStart.Name = "chkCreateEmptyPanelOnStart";
            this.chkCreateEmptyPanelOnStart.Size = new System.Drawing.Size(271, 17);
            this.chkCreateEmptyPanelOnStart.TabIndex = 7;
            this.chkCreateEmptyPanelOnStart.Text = "Create an empty panel when mRemoteNG starts";
            this.chkCreateEmptyPanelOnStart.UseVisualStyleBackColor = true;
            this.chkCreateEmptyPanelOnStart.CheckedChanged += new System.EventHandler(this.chkCreateEmptyPanelOnStart_CheckedChanged);
            // 
            // txtBoxPanelName
            // 
            this.txtBoxPanelName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBoxPanelName.Location = new System.Drawing.Point(35, 223);
            this.txtBoxPanelName.Name = "txtBoxPanelName";
            this.txtBoxPanelName.Size = new System.Drawing.Size(213, 22);
            this.txtBoxPanelName.TabIndex = 8;
            // 
            // lblPanelName
            // 
            this.lblPanelName.AutoSize = true;
            this.lblPanelName.Location = new System.Drawing.Point(32, 207);
            this.lblPanelName.Name = "lblPanelName";
            this.lblPanelName.Size = new System.Drawing.Size(69, 13);
            this.lblPanelName.TabIndex = 9;
            this.lblPanelName.Text = "Panel name:";
            // 
            // chkSendToScreenRdpFullscreen
            // 
            this.chkSendToScreenRdpFullscreen._mice = MrngCheckBox.MouseState.OUT;
            this.chkSendToScreenRdpFullscreen.AutoSize = true;
            this.chkSendToScreenRdpFullscreen.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSendToScreenRdpFullscreen.Location = new System.Drawing.Point(3, 255);
            this.chkSendToScreenRdpFullscreen.Name = "chkSendToScreenRdpFullscreen";
            this.chkSendToScreenRdpFullscreen.Size = new System.Drawing.Size(320, 17);
            this.chkSendToScreenRdpFullscreen.TabIndex = 10;
            this.chkSendToScreenRdpFullscreen.Text = "\"Send To\" a screen switches RDP connections to fullscreen";
            this.chkSendToScreenRdpFullscreen.UseVisualStyleBackColor = true;
            // chkMoveOffscreenPanelsIntoView
            // 
            this.chkMoveOffscreenPanelsIntoView._mice = MrngCheckBox.MouseState.OUT;
            this.chkMoveOffscreenPanelsIntoView.AutoSize = true;
            this.chkMoveOffscreenPanelsIntoView.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMoveOffscreenPanelsIntoView.Location = new System.Drawing.Point(3, 278);
            this.chkMoveOffscreenPanelsIntoView.Name = "chkMoveOffscreenPanelsIntoView";
            this.chkMoveOffscreenPanelsIntoView.Size = new System.Drawing.Size(346, 17);
            this.chkMoveOffscreenPanelsIntoView.TabIndex = 11;
            this.chkMoveOffscreenPanelsIntoView.Text = "Automatically move off-screen floating panels back into view";
            this.chkMoveOffscreenPanelsIntoView.UseVisualStyleBackColor = true;
            // 
            // TabsPanelsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.chkSendToScreenRdpFullscreen);
            this.Controls.Add(this.chkMoveOffscreenPanelsIntoView);
            this.Controls.Add(this.lblPanelName);
            this.Controls.Add(this.txtBoxPanelName);
            this.Controls.Add(this.chkCreateEmptyPanelOnStart);
            this.Controls.Add(this.chkAlwaysShowPanelTabs);
            this.Controls.Add(this.chkAlwaysShowConnectionTabs);
            this.Controls.Add(this.chkIdentifyQuickConnectTabs);
            this.Controls.Add(this.chkOpenNewTabRightOfSelected);
            this.Controls.Add(this.chkAlwaysShowPanelSelectionDlg);
            this.Controls.Add(this.chkShowLogonInfoOnTabs);
            this.Controls.Add(this.chkDoubleClickClosesTab);
            this.Controls.Add(this.chkShowProtocolOnTabs);
            this.Name = "TabsPanelsPage";
            this.Size = new System.Drawing.Size(610, 490);
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		internal MrngCheckBox chkAlwaysShowPanelTabs;
		internal MrngCheckBox chkAlwaysShowConnectionTabs;
		internal MrngCheckBox chkIdentifyQuickConnectTabs;
		internal MrngCheckBox chkOpenNewTabRightOfSelected;
		internal MrngCheckBox chkAlwaysShowPanelSelectionDlg;
		internal MrngCheckBox chkShowLogonInfoOnTabs;
		internal MrngCheckBox chkDoubleClickClosesTab;
		internal MrngCheckBox chkShowProtocolOnTabs;
        private MrngCheckBox chkCreateEmptyPanelOnStart;
        private Controls.MrngTextBox txtBoxPanelName;
        private Controls.MrngLabel lblPanelName;
        internal MrngCheckBox chkSendToScreenRdpFullscreen;
        private MrngCheckBox chkMoveOffscreenPanelsIntoView;
    }
}
