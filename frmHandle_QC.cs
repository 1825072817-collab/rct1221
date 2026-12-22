using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppFactory;
using Drug.AppInterface;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frmHandle_QC : FormBase
{
	private string MedCode = "";

	private string MedName = "";

	private string ErrorMsg = "";

	private MainAppFactory MainApp = null;

	private ObjectFactory MainFactory = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private IContainer components = null;

	private TabControl TabList;

	private Panel panel5;

	private Button btnExit;

	private Button btnExport;

	private Panel panel2;

	private PictureBox pictureBox1;

	private TabPage Tab期初数据;

	private BrowGrid GridExcel;

	private Panel panel11;

	private Button btnExcel文件导入;

	private ComboBox cmbImportType;

	private Label label6;

	public frmHandle_QC()
	{
		InitializeComponent();
		((Form)this).Load += frmHandle_Load;
	}

	private bool CreateObject()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		MedCode = "YBKGDSSZ";
		MedName = "基线版医保";
		MainFactory = ObjectFactory.GetInstance();
		MainApp = MainFactory.CreateMainAppFactory(MedCode, MedName, base.facadeURL, base.linkType);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (!MainFactory.InitPara(MedCode, MedName, (IAppCommon)(object)MainApp, ParaItemCheck: false))
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper = MainFactory.CreatePOSAccesser(MedCode, MedName, (IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper.LoadOpenSQL();
		dbLocalHelper = MainFactory.CreateLocalAccesser((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		DataTable dataSource = Insure_QC_Import.ReaderType();
		cmbImportType.DataSource = dataSource;
		((ListControl)cmbImportType).DisplayMember = "DisplayMember";
		((ListControl)cmbImportType).ValueMember = "ValueMember";
		((ListControl)cmbImportType).SelectedIndex = 0;
		((Control)btnExcel文件导入).Click += btnExcel文件导入_Click;
		return true;
	}

	private void frmHandle_Load(object sender, EventArgs e)
	{
		if (!CreateObject())
		{
			((Form)this).Close();
		}
	}

	private void btnExcel文件导入_Click(object sender, EventArgs e)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (Insure_QC_Import.Read_ExcelFile(MainApp.SystemProfile.ListKey["GDSSZ-ZBCode"], ((ListControl)cmbImportType).SelectedValue.ToString(), ((Control)cmbImportType).Text, MainApp.Accesser, MainApp.SystemProfile, MainApp.LogInfo, GridExcel))
		{
			MessageBox.Show(((Control)cmbImportType).Text + "导入成功！");
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((FormBase)this).Dispose(disposing);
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
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Expected Obj, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmHandle_QC));
		TabList = new TabControl();
		Tab期初数据 = new TabPage();
		GridExcel = new BrowGrid();
		panel11 = new Panel();
		cmbImportType = new ComboBox();
		label6 = new Label();
		btnExcel文件导入 = new Button();
		panel5 = new Panel();
		btnExit = new Button();
		btnExport = new Button();
		panel2 = new Panel();
		pictureBox1 = new PictureBox();
		((Control)TabList).SuspendLayout();
		((Control)Tab期初数据).SuspendLayout();
		((Control)panel11).SuspendLayout();
		((Control)panel5).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((ISupportInitialize)pictureBox1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)TabList).Controls.Add((Control)(object)Tab期初数据);
		((Control)TabList).Dock = (DockStyle)5;
		((Control)TabList).Location = new Point(0, 61);
		TabList.Multiline = true;
		((Control)TabList).Name = "TabList";
		TabList.SelectedIndex = 0;
		((Control)TabList).Size = new Size(1036, 565);
		((Control)TabList).TabIndex = 11;
		((Control)Tab期初数据).Controls.Add((Control)(object)GridExcel);
		((Control)Tab期初数据).Controls.Add((Control)(object)panel11);
		Tab期初数据.Location = new Point(4, 22);
		((Control)Tab期初数据).Name = "Tab期初数据";
		((Control)Tab期初数据).Padding = new Padding(3);
		((Control)Tab期初数据).Size = new Size(1028, 539);
		Tab期初数据.TabIndex = 14;
		((Control)Tab期初数据).Text = "期初数据导入";
		Tab期初数据.UseVisualStyleBackColor = true;
		((Control)GridExcel).Dock = (DockStyle)5;
		((ControlBase)GridExcel).FacadeURL = "";
		GridExcel.IsAllowSelected = false;
		GridExcel.KeyField = "";
		((ControlBase)GridExcel).LinkType = (emLinkType)0;
		((Control)GridExcel).Location = new Point(3, 47);
		((Control)GridExcel).Margin = new Padding(2);
		((Control)GridExcel).Name = "GridExcel";
		((ControlBase)GridExcel).NetInfo = "";
		((ControlBase)GridExcel).RemoteDataType = "";
		((ControlBase)GridExcel).RemoteUserGuid = "";
		GridExcel.ShowCaption = false;
		((Control)GridExcel).Size = new Size(1022, 489);
		((ControlBase)GridExcel).SysDate = new DateTime(0L);
		((Control)GridExcel).TabIndex = 89;
		GridExcel.TipCaption = "";
		((Control)GridExcel).Visible = false;
		((Control)panel11).Controls.Add((Control)(object)cmbImportType);
		((Control)panel11).Controls.Add((Control)(object)label6);
		((Control)panel11).Controls.Add((Control)(object)btnExcel文件导入);
		((Control)panel11).Dock = (DockStyle)1;
		((Control)panel11).Location = new Point(3, 3);
		((Control)panel11).Name = "panel11";
		((Control)panel11).Size = new Size(1022, 44);
		((Control)panel11).TabIndex = 88;
		((ListControl)cmbImportType).FormattingEnabled = true;
		((Control)cmbImportType).Location = new Point(87, 13);
		((Control)cmbImportType).Name = "cmbImportType";
		((Control)cmbImportType).Size = new Size(151, 20);
		((Control)cmbImportType).TabIndex = 88;
		((Control)label6).Location = new Point(6, 10);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(77, 23);
		((Control)label6).TabIndex = 87;
		((Control)label6).Text = "期初导入类型";
		label6.TextAlign = (ContentAlignment)16;
		((Control)btnExcel文件导入).Location = new Point(253, 10);
		((Control)btnExcel文件导入).Name = "btnExcel文件导入";
		((Control)btnExcel文件导入).Size = new Size(99, 23);
		((Control)btnExcel文件导入).TabIndex = 69;
		((Control)btnExcel文件导入).Text = "Excel文件导入";
		((ButtonBase)btnExcel文件导入).UseVisualStyleBackColor = true;
		((Control)panel5).Controls.Add((Control)(object)btnExit);
		((Control)panel5).Controls.Add((Control)(object)btnExport);
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 626);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(1036, 38);
		((Control)panel5).TabIndex = 12;
		((Control)btnExit).Anchor = (AnchorStyles)9;
		((Control)btnExit).Location = new Point(943, 7);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExport).Anchor = (AnchorStyles)9;
		((Control)btnExport).Location = new Point(859, 7);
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
		((Control)panel2).Size = new Size(1036, 61);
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
		((Form)this).ClientSize = new Size(1036, 664);
		((Control)this).Controls.Add((Control)(object)TabList);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Control)this).Controls.Add((Control)(object)panel2);
		((Control)this).Name = "frmHandle_QC";
		((Control)this).Text = "基线版医保管理中心【期初数据导入】";
		((Control)TabList).ResumeLayout(false);
		((Control)Tab期初数据).ResumeLayout(false);
		((Control)panel11).ResumeLayout(false);
		((Control)panel5).ResumeLayout(false);
		((Control)panel2).ResumeLayout(false);
		((Control)panel2).PerformLayout();
		((ISupportInitialize)pictureBox1).EndInit();
		((Control)this).ResumeLayout(false);
	}
}
