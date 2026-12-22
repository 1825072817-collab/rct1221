using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.Insurance.Common;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

internal class frmHandle_MLGL : frmMLMatch
{
	private MainAppFactory MainApp = null;

	private ObjectFactory MainFactory = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient ClientYB = null;

	private IContainer components = null;

	private TabControl TabList;

	private Panel panel5;

	private Button btnExit;

	private Button btnExport;

	private Panel panel2;

	private PictureBox pictureBox1;

	private TabPage Tab目录管理;

	private SplitContainer SP_ML;

	private BrowGrid Grid_SP;

	private BrowGrid Grid_ZXML;

	private Panel panel1;

	private Button btn_ML_UnMatch;

	private Panel panel12;

	private RadioButton rdbUnMatch;

	private RadioButton rdbMatch;

	private RadioButton rdbAll;

	private CheckBox chk_PZWH;

	private CheckBox chk_ZCMC;

	private Button btn_ML_UnUpLoad;

	private Button btn_ML_UpLoad;

	private Button btn_ML_Match;

	private Button btn_签到;

	private Label lbl_SPCount;

	private Label lbl_SPMatchCount;

	public frmHandle_MLGL()
	{
		((Form)this).Load += frmHandle_MLGL_Load;
	}

	private void frmHandle_MLGL_Load(object sender, EventArgs e)
	{
		if (!CreateObject())
		{
			((Form)this).Close();
			return;
		}
		base.SqlArray = (DataSql_ConfigBase)(object)DataSql_Config2.GetInstance();
		bool flag = false;
		flag = MainApp.SystemProfile.ListKey["YBMedG3ERPVersion"] == "1";
		base.SqlArray.All_MLSql_Load(MainApp.SystemProfile.ClientDBType, flag);
		if (!((frmMLMatch)this).FormLoad((IAppCommon)(object)MainApp, MainApp.SystemProfile.ListKey["GDSSZ-ZBCode"], (Client_Base)(object)ClientYB, base.SqlArray))
		{
			((Form)this).Close();
		}
	}

	private bool CreateObject()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		base.MedCode = "YBKGDSSZ";
		base.MedName = "基线版医保";
		MainFactory = ObjectFactory.GetInstance();
		MainApp = MainFactory.CreateMainAppFactory(base.MedCode, base.MedName, ((FormBase)this).facadeURL, ((FormBase)this).linkType);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (!MainFactory.InitPara(base.MedCode, base.MedName, (IAppCommon)(object)MainApp, ParaItemCheck: true))
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper = MainFactory.CreatePOSAccesser(base.MedCode, base.MedName, (IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbLocalHelper = MainFactory.CreateLocalAccesser((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		ClientYB = MainFactory.CreateInsureClient((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((frmMLMatch)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Expected Obj, but got Unknown
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Expected Obj, but got Unknown
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8e: Expected Obj, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmHandle_MLGL));
		TabList = new TabControl();
		Tab目录管理 = new TabPage();
		SP_ML = new SplitContainer();
		Grid_SP = new BrowGrid();
		Grid_ZXML = new BrowGrid();
		panel1 = new Panel();
		lbl_SPMatchCount = new Label();
		lbl_SPCount = new Label();
		btn_签到 = new Button();
		btn_ML_UnMatch = new Button();
		panel12 = new Panel();
		rdbUnMatch = new RadioButton();
		rdbMatch = new RadioButton();
		rdbAll = new RadioButton();
		chk_PZWH = new CheckBox();
		chk_ZCMC = new CheckBox();
		btn_ML_UnUpLoad = new Button();
		btn_ML_UpLoad = new Button();
		btn_ML_Match = new Button();
		panel5 = new Panel();
		btnExit = new Button();
		btnExport = new Button();
		panel2 = new Panel();
		pictureBox1 = new PictureBox();
		((Control)TabList).SuspendLayout();
		((Control)Tab目录管理).SuspendLayout();
		((ISupportInitialize)SP_ML).BeginInit();
		((Control)SP_ML.Panel1).SuspendLayout();
		((Control)SP_ML.Panel2).SuspendLayout();
		((Control)SP_ML).SuspendLayout();
		((Control)panel1).SuspendLayout();
		((Control)panel12).SuspendLayout();
		((Control)panel5).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((ISupportInitialize)pictureBox1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)TabList).Controls.Add((Control)(object)Tab目录管理);
		((Control)TabList).Dock = (DockStyle)5;
		((Control)TabList).Location = new Point(0, 61);
		TabList.Multiline = true;
		((Control)TabList).Name = "TabList";
		TabList.SelectedIndex = 0;
		((Control)TabList).Size = new Size(875, 565);
		((Control)TabList).TabIndex = 11;
		((Control)Tab目录管理).Controls.Add((Control)(object)SP_ML);
		((Control)Tab目录管理).Controls.Add((Control)(object)panel1);
		Tab目录管理.Location = new Point(4, 22);
		((Control)Tab目录管理).Name = "Tab目录管理";
		((Control)Tab目录管理).Padding = new Padding(3);
		((Control)Tab目录管理).Size = new Size(867, 539);
		Tab目录管理.TabIndex = 15;
		((Control)Tab目录管理).Text = "目录管理";
		Tab目录管理.UseVisualStyleBackColor = true;
		SP_ML.Dock = (DockStyle)5;
		((Control)SP_ML).Location = new Point(3, 56);
		((Control)SP_ML).Name = "SP_ML";
		SP_ML.Orientation = (Orientation)0;
		((Control)SP_ML.Panel1).Controls.Add((Control)(object)Grid_SP);
		((Control)SP_ML.Panel2).Controls.Add((Control)(object)Grid_ZXML);
		((Control)SP_ML).Size = new Size(861, 480);
		SP_ML.SplitterDistance = 267;
		((Control)SP_ML).TabIndex = 4;
		((ControlBase)Grid_SP).CtrlObject = null;
		((Control)Grid_SP).Dock = (DockStyle)5;
		((ControlBase)Grid_SP).FacadeURL = "";
		Grid_SP.IsAllowSelected = false;
		Grid_SP.IsUseColumnColor = false;
		Grid_SP.KeyField = "";
		((ControlBase)Grid_SP).LinkType = (emLinkType)0;
		((Control)Grid_SP).Location = new Point(0, 0);
		((Control)Grid_SP).Margin = new Padding(2);
		((Control)Grid_SP).Name = "Grid_SP";
		((ControlBase)Grid_SP).NetInfo = "";
		((ControlBase)Grid_SP).RemoteDataType = "";
		((ControlBase)Grid_SP).RemoteUserGuid = "";
		Grid_SP.ShowCaption = false;
		((Control)Grid_SP).Size = new Size(861, 267);
		((ControlBase)Grid_SP).SysDate = new DateTime(0L);
		((Control)Grid_SP).TabIndex = 88;
		Grid_SP.TipCaption = "";
		((Control)Grid_SP).Visible = false;
		((ControlBase)Grid_ZXML).CtrlObject = null;
		((Control)Grid_ZXML).Dock = (DockStyle)5;
		((ControlBase)Grid_ZXML).FacadeURL = "";
		Grid_ZXML.IsAllowSelected = false;
		Grid_ZXML.IsUseColumnColor = false;
		Grid_ZXML.KeyField = "";
		((ControlBase)Grid_ZXML).LinkType = (emLinkType)0;
		((Control)Grid_ZXML).Location = new Point(0, 0);
		((Control)Grid_ZXML).Margin = new Padding(2);
		((Control)Grid_ZXML).Name = "Grid_ZXML";
		((ControlBase)Grid_ZXML).NetInfo = "";
		((ControlBase)Grid_ZXML).RemoteDataType = "";
		((ControlBase)Grid_ZXML).RemoteUserGuid = "";
		Grid_ZXML.ShowCaption = false;
		((Control)Grid_ZXML).Size = new Size(861, 209);
		((ControlBase)Grid_ZXML).SysDate = new DateTime(0L);
		((Control)Grid_ZXML).TabIndex = 88;
		Grid_ZXML.TipCaption = "";
		((Control)Grid_ZXML).Visible = false;
		((Control)panel1).Controls.Add((Control)(object)lbl_SPMatchCount);
		((Control)panel1).Controls.Add((Control)(object)lbl_SPCount);
		((Control)panel1).Controls.Add((Control)(object)btn_签到);
		((Control)panel1).Controls.Add((Control)(object)btn_ML_UnMatch);
		((Control)panel1).Controls.Add((Control)(object)panel12);
		((Control)panel1).Controls.Add((Control)(object)btn_ML_UnUpLoad);
		((Control)panel1).Controls.Add((Control)(object)btn_ML_UpLoad);
		((Control)panel1).Controls.Add((Control)(object)btn_ML_Match);
		((Control)panel1).Dock = (DockStyle)1;
		((Control)panel1).Location = new Point(3, 3);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(861, 53);
		((Control)panel1).TabIndex = 3;
		((Control)lbl_SPMatchCount).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)lbl_SPMatchCount).ForeColor = Color.Red;
		((Control)lbl_SPMatchCount).Location = new Point(210, 31);
		((Control)lbl_SPMatchCount).Name = "lbl_SPMatchCount";
		((Control)lbl_SPMatchCount).Size = new Size(195, 19);
		((Control)lbl_SPMatchCount).TabIndex = 16;
		((Control)lbl_SPMatchCount).Text = "商品匹配记录数：100";
		((Control)lbl_SPCount).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)lbl_SPCount).ForeColor = Color.Red;
		((Control)lbl_SPCount).Location = new Point(3, 32);
		((Control)lbl_SPCount).Name = "lbl_SPCount";
		((Control)lbl_SPCount).Size = new Size(201, 19);
		((Control)lbl_SPCount).TabIndex = 15;
		((Control)lbl_SPCount).Text = "商品记录数：100";
		((Control)btn_签到).Location = new Point(599, 5);
		((Control)btn_签到).Name = "btn_签到";
		((Control)btn_签到).Size = new Size(64, 23);
		((Control)btn_签到).TabIndex = 14;
		((Control)btn_签到).Text = "签到";
		((ButtonBase)btn_签到).UseVisualStyleBackColor = true;
		((Control)btn_ML_UnMatch).Location = new Point(505, 5);
		((Control)btn_ML_UnMatch).Name = "btn_ML_UnMatch";
		((Control)btn_ML_UnMatch).Size = new Size(88, 23);
		((Control)btn_ML_UnMatch).TabIndex = 13;
		((Control)btn_ML_UnMatch).Text = "取消目录匹配";
		((ButtonBase)btn_ML_UnMatch).UseVisualStyleBackColor = true;
		((Control)panel12).Controls.Add((Control)(object)rdbUnMatch);
		((Control)panel12).Controls.Add((Control)(object)rdbMatch);
		((Control)panel12).Controls.Add((Control)(object)rdbAll);
		((Control)panel12).Controls.Add((Control)(object)chk_PZWH);
		((Control)panel12).Controls.Add((Control)(object)chk_ZCMC);
		((Control)panel12).Location = new Point(0, 0);
		((Control)panel12).Name = "panel12";
		((Control)panel12).Size = new Size(405, 29);
		((Control)panel12).TabIndex = 12;
		((Control)rdbUnMatch).AutoSize = true;
		rdbUnMatch.Checked = true;
		((Control)rdbUnMatch).Location = new Point(77, 9);
		((Control)rdbUnMatch).Name = "rdbUnMatch";
		((Control)rdbUnMatch).Size = new Size(59, 16);
		((Control)rdbUnMatch).TabIndex = 0;
		rdbUnMatch.TabStop = true;
		((Control)rdbUnMatch).Text = "未匹配";
		((ButtonBase)rdbUnMatch).UseVisualStyleBackColor = true;
		((Control)rdbMatch).AutoSize = true;
		((Control)rdbMatch).Location = new Point(142, 9);
		((Control)rdbMatch).Name = "rdbMatch";
		((Control)rdbMatch).Size = new Size(59, 16);
		((Control)rdbMatch).TabIndex = 1;
		((Control)rdbMatch).Text = "已匹配";
		((ButtonBase)rdbMatch).UseVisualStyleBackColor = true;
		((Control)rdbAll).AutoSize = true;
		((Control)rdbAll).Location = new Point(12, 9);
		((Control)rdbAll).Name = "rdbAll";
		((Control)rdbAll).Size = new Size(47, 16);
		((Control)rdbAll).TabIndex = 2;
		((Control)rdbAll).Text = "全部";
		((ButtonBase)rdbAll).UseVisualStyleBackColor = true;
		((Control)chk_PZWH).AutoSize = true;
		chk_PZWH.Checked = true;
		chk_PZWH.CheckState = (CheckState)1;
		((Control)chk_PZWH).Location = new Point(286, 10);
		((Control)chk_PZWH).Name = "chk_PZWH";
		((Control)chk_PZWH).Size = new Size(72, 16);
		((Control)chk_PZWH).TabIndex = 3;
		((Control)chk_PZWH).Text = "批准文号";
		((ButtonBase)chk_PZWH).UseVisualStyleBackColor = true;
		((Control)chk_ZCMC).AutoSize = true;
		((Control)chk_ZCMC).Location = new Point(210, 10);
		((Control)chk_ZCMC).Name = "chk_ZCMC";
		((Control)chk_ZCMC).Size = new Size(72, 16);
		((Control)chk_ZCMC).TabIndex = 4;
		((Control)chk_ZCMC).Text = "注册名称";
		((ButtonBase)chk_ZCMC).UseVisualStyleBackColor = true;
		((Control)btn_ML_UnUpLoad).Location = new Point(743, 6);
		((Control)btn_ML_UnUpLoad).Name = "btn_ML_UnUpLoad";
		((Control)btn_ML_UnUpLoad).Size = new Size(68, 23);
		((Control)btn_ML_UnUpLoad).TabIndex = 9;
		((Control)btn_ML_UnUpLoad).Text = "目录撤销";
		((ButtonBase)btn_ML_UnUpLoad).UseVisualStyleBackColor = true;
		((Control)btn_ML_UpLoad).Location = new Point(669, 6);
		((Control)btn_ML_UpLoad).Name = "btn_ML_UpLoad";
		((Control)btn_ML_UpLoad).Size = new Size(68, 23);
		((Control)btn_ML_UpLoad).TabIndex = 8;
		((Control)btn_ML_UpLoad).Text = "目录上传";
		((ButtonBase)btn_ML_UpLoad).UseVisualStyleBackColor = true;
		((Control)btn_ML_Match).Location = new Point(411, 5);
		((Control)btn_ML_Match).Name = "btn_ML_Match";
		((Control)btn_ML_Match).Size = new Size(88, 23);
		((Control)btn_ML_Match).TabIndex = 7;
		((Control)btn_ML_Match).Text = "目录匹配";
		((ButtonBase)btn_ML_Match).UseVisualStyleBackColor = true;
		((Control)panel5).Controls.Add((Control)(object)btnExit);
		((Control)panel5).Controls.Add((Control)(object)btnExport);
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 626);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(875, 38);
		((Control)panel5).TabIndex = 12;
		((Control)btnExit).Anchor = (AnchorStyles)9;
		((Control)btnExit).Location = new Point(782, 7);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExport).Anchor = (AnchorStyles)9;
		((Control)btnExport).Location = new Point(698, 7);
		((Control)btnExport).Name = "btnExport";
		((Control)btnExport).Size = new Size(71, 23);
		((Control)btnExport).TabIndex = 83;
		((Control)btnExport).Text = "导出Excel";
		((ButtonBase)btnExport).UseVisualStyleBackColor = true;
		((Control)btnExport).Visible = false;
		((Control)panel2).BackColor = Color.White;
		((Control)panel2).Controls.Add((Control)(object)pictureBox1);
		((Control)panel2).Dock = (DockStyle)1;
		((Control)panel2).Location = new Point(0, 0);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(875, 61);
		((Control)panel2).TabIndex = 15;
		pictureBox1.Image = (Image)componentResourceManager.GetObject("pictureBox1.Image");
		((Control)pictureBox1).Location = new Point(84, 6);
		((Control)pictureBox1).Name = "pictureBox1";
		((Control)pictureBox1).Size = new Size(367, 53);
		pictureBox1.SizeMode = (PictureBoxSizeMode)2;
		pictureBox1.TabIndex = 0;
		pictureBox1.TabStop = false;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(875, 664);
		((Control)this).Controls.Add((Control)(object)TabList);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Control)this).Controls.Add((Control)(object)panel2);
		((Control)this).Name = "frmHandle_MLGL";
		((Control)this).Text = "基线版医保管理中心【目录管理】";
		((Control)TabList).ResumeLayout(false);
		((Control)Tab目录管理).ResumeLayout(false);
		((Control)SP_ML.Panel1).ResumeLayout(false);
		((Control)SP_ML.Panel2).ResumeLayout(false);
		((ISupportInitialize)SP_ML).EndInit();
		((Control)SP_ML).ResumeLayout(false);
		((Control)panel1).ResumeLayout(false);
		((Control)panel12).ResumeLayout(false);
		((Control)panel12).PerformLayout();
		((Control)panel5).ResumeLayout(false);
		((Control)panel2).ResumeLayout(false);
		((Control)panel2).PerformLayout();
		((ISupportInitialize)pictureBox1).EndInit();
		((Control)this).ResumeLayout(false);
	}
}
