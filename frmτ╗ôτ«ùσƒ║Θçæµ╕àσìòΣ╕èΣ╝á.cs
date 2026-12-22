using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm结算基金清单上传 : Form
{
	private string ErrorMsg = "";

	private AuxAccesser dbHelper = null;

	public Dictionary<string, decimal> AcctList = new Dictionary<string, decimal>();

	private IDBAccesser objAccesser = null;

	private ISystemProfile objSystemProfile = null;

	private ILogInfo objLogInfo = null;

	private InsureClient ClientYB = null;

	private DataSet DicData = new DataSet();

	private DataSet dsJS = new DataSet();

	private DataSet dsSFXM = new DataSet();

	private DataSet dsFund = new DataSet();

	private DataSet dsZD = new DataSet();

	private DataSet dsUpLoad = new DataSet();

	private DataTable Upload_Type = new DataTable();

	private IContainer components = null;

	private Button btnQuery;

	private Button btnCancel;

	private Button btn清单上传;

	private GroupBox groupBox1;

	private StatusStrip statusStrip1;

	private DateTimePicker txtBeginDate;

	private Label label10;

	private DateTimePicker txtEndDate;

	private Label label1;

	private BrowGrid GridJS;

	private TabControl tabList;

	private TabPage tabJS;

	private TabPage tabFund;

	private BrowGrid GridFund;

	private TabPage tabSFXM;

	private BrowGrid GridSFXM;

	private TabPage tabZD;

	private BrowGrid GridZD;

	private Button btn_jsdcx;

	private ComboBox Cmb_First_Type;

	private Label label7;

	private Button btn_90036;

	public bool FormLoad()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		bool RetValue = false;
		DicData = DBUtils.GetDataItem("YBRomens广东省医保-数据字典", "YBKGDSSZ", objAccesser, objLogInfo, objSystemProfile, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(DBUtils.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	public frm结算基金清单上传(string FYearPeriod, AuxAccesser dbAccesser, IAppCommon objAppCommon, InsureClient ClientYB, string JSOrgCode)
	{
		InitializeComponent();
		dbHelper = dbAccesser;
		((Control)btnQuery).Click += btnQuery_Click;
		((Form)this).Load += frm结算基金清单上传_Load;
		((Control)btn_90036).Click += Btn_90036_Click;
		objAccesser = objAppCommon.Accesser;
		objSystemProfile = objAppCommon.SystemProfile;
		objLogInfo = objAppCommon.LogInfo;
		this.ClientYB = ClientYB;
		Upload_Type = DataTableUtils.CreateDT("上传类型", "DisplayMember,ValueMember");
		DataTableUtils.AddRow(Upload_Type, "未上传", "0");
		DataTableUtils.AddRow(Upload_Type, "已上传", "1");
		((ListControl)Cmb_First_Type).DisplayMember = "DisplayMember";
		((ListControl)Cmb_First_Type).ValueMember = "ValueMember";
		Cmb_First_Type.DataSource = Upload_Type.Copy();
		((ListControl)Cmb_First_Type).SelectedValue = "0";
	}

	private void Btn_90036_Click(object sender, EventArgs e)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (!GridUtils.CheckSelectedRows("清单上传", GridJS.advGridView))
		{
			return;
		}
		DataTable dataTable = GridUtils.ImportSelectedRows(GridJS.advGridView);
		foreach (DataRow row in dataTable.Rows)
		{
			string text = "结算信息撤销_90306";
			string text2 = "";
			if (!ClientYB.结算信息撤销_90306(row["人员编号"].ToString(), row["结算ID"].ToString()))
			{
				text = text + "返回值：" + ClientYB.DB_returnValue;
				DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "-失败");
				MessageBox.Show(text + "失败：" + ClientYB.ErrorMsg, "系统提示");
				break;
			}
		}
	}

	private void frm结算基金清单上传_Load(object sender, EventArgs e)
	{
		txtBeginDate.Value = DateTime.Now;
		txtEndDate.Value = DateTime.Now;
		FormLoad();
	}

	private bool BindJS()
	{
		((CollectionBase)(object)((ColumnView)GridJS.advGridView).Columns).Clear();
		GridJS.BoundToDataSet(dsJS, dsJS.Tables[0].TableName);
		GridUtils.HiddenCols(GridJS.advGridView, dsJS.Tables[0], "SUBBH,BILLNO,BILLTYPE");
		if (dsSFXM.Tables.Count <= 0)
		{
			dsSFXM.Tables.Add(dsJS.Tables["收费项目"].Copy());
			dsSFXM.Tables[0].Rows.Clear();
		}
		if (dsZD.Tables.Count <= 0)
		{
			dsZD.Tables.Add(dsJS.Tables["诊断信息"].Copy());
			dsZD.Tables[0].Rows.Clear();
		}
		if (dsFund.Tables.Count <= 0)
		{
			dsFund.Tables.Add(dsJS.Tables["基金分项"].Copy());
			dsFund.Tables[0].Rows.Clear();
		}
		return true;
	}

	private void BindJSMX()
	{
		GridSFXM.BoundToDataSet(dsSFXM, dsSFXM.Tables[0].TableName);
		GridUtils.HiddenCols(GridSFXM.advGridView, dsSFXM.Tables[0], "SUBBH,BILLNO,BILLTYPE");
		GridFund.BoundToDataSet(dsFund, dsFund.Tables[0].TableName);
		GridUtils.HiddenCols(GridFund.advGridView, dsFund.Tables[0], "SUBBH,BILLNO,BILLTYPE");
		GridZD.BoundToDataSet(dsZD, dsZD.Tables[0].TableName);
		GridUtils.HiddenCols(GridZD.advGridView, dsZD.Tables[0], "SUBBH,BILLNO,BILLTYPE");
	}

	private bool CreateMXData(DataRow JSRow)
	{
		string text;
		string text2;
		string text3;
		if (JSRow == null)
		{
			text = "";
			text2 = "";
			text3 = "";
		}
		else
		{
			text = JSRow["SubBH"].ToString();
			text2 = JSRow["BillNo"].ToString();
			text3 = JSRow["BillType"].ToString();
		}
		DataRow[] array = null;
		array = dsJS.Tables["收费项目"].Select("SubBH='" + text + "' and BillNo='" + text2 + "' and BillType='" + text3 + "'", "");
		dsSFXM.Tables[0].Rows.Clear();
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			dsSFXM.Tables[0].ImportRow(row);
		}
		array = dsJS.Tables["基金分项"].Select("SubBH='" + text + "' and BillNo='" + text2 + "' and BillType='" + text3 + "'", "");
		dsFund.Tables[0].Rows.Clear();
		DataRow[] array3 = array;
		foreach (DataRow row2 in array3)
		{
			dsFund.Tables[0].ImportRow(row2);
		}
		array = dsJS.Tables["诊断信息"].Select("SubBH='" + text + "' and BillNo='" + text2 + "' and BillType='" + text3 + "'", "");
		dsZD.Tables[0].Rows.Clear();
		DataRow[] array4 = array;
		foreach (DataRow row3 in array4)
		{
			dsZD.Tables[0].ImportRow(row3);
		}
		return true;
	}

	private bool 结算基金清单4101查询()
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected Obj, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		string text = ((ListControl)Cmb_First_Type).SelectedValue.ToString();
		if (text == "0")
		{
			((ColumnView)GridJS.advGridView).FocusedRowChanged -= AdvGridView_FocusedRowChanged;
			if (!dbHelper.结算清单4101计算(objLogInfo.OrgCode, txtBeginDate.Value.ToString("yyyy-MM-dd"), txtEndDate.Value.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyyMMddHHmmss"), ClientYB.sign_no, objLogInfo.UserName))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			if (!dbHelper.结算清单4101计算数据(objLogInfo.OrgCode, txtBeginDate.Value.ToString("yyyy-MM-dd"), txtEndDate.Value.ToString("yyyy-MM-dd"), text))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dsJS = dbHelper.dsReturn.Copy();
			BindJS();
			DataRow dataRow = ((ColumnView)GridJS.advGridView).GetDataRow(((ColumnView)GridJS.advGridView).FocusedRowHandle);
			CreateMXData(dataRow);
			BindJSMX();
			((ColumnView)GridJS.advGridView).FocusedRowChanged += AdvGridView_FocusedRowChanged;
			((Control)btn清单上传).Enabled = true;
			((Control)btn_jsdcx).Enabled = false;
		}
		else
		{
			((ColumnView)GridJS.advGridView).FocusedRowChanged -= AdvGridView_FocusedRowChanged;
			if (!dbHelper.结算清单4101计算(objLogInfo.OrgCode, txtBeginDate.Value.ToString("yyyy-MM-dd"), txtEndDate.Value.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyyMMddHHmmss"), ClientYB.sign_no, objLogInfo.UserName))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			if (!dbHelper.结算清单4101计算数据(objLogInfo.OrgCode, txtBeginDate.Value.ToString("yyyy-MM-dd"), txtEndDate.Value.ToString("yyyy-MM-dd"), text))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dsJS = dbHelper.dsReturn.Copy();
			BindJS();
			DataRow dataRow2 = ((ColumnView)GridJS.advGridView).GetDataRow(((ColumnView)GridJS.advGridView).FocusedRowHandle);
			CreateMXData(dataRow2);
			BindJSMX();
			((ColumnView)GridJS.advGridView).FocusedRowChanged += AdvGridView_FocusedRowChanged;
			((Control)btn清单上传).Enabled = false;
			((Control)btn_jsdcx).Enabled = true;
		}
		return true;
	}

	private void AdvGridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
	{
		DataRow dataRow = ((ColumnView)GridJS.advGridView).GetDataRow(e.FocusedRowHandle);
		CreateMXData(dataRow);
		BindJSMX();
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		((Control)btn清单上传).Enabled = false;
		if (结算基金清单4101查询())
		{
			((Control)btn清单上传).Enabled = true;
			((Control)btn_jsdcx).Enabled = true;
			((Control)GridJS).Visible = true;
			((Control)GridSFXM).Visible = true;
			((Control)GridFund).Visible = true;
			((Control)GridZD).Visible = true;
		}
	}

	private bool 结算基金清单4101(DataRow MainRow)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		string text = "医疗保障基金结算清单信息上传4101【" + MainRow["BillNo"].ToString() + "】";
		string JSBillNo = "";
		if (!ClientYB.医疗保障基金结算清单信息上传_4101(MainRow, dsUpLoad, ref JSBillNo))
		{
			text = text + "返回值：" + ClientYB.DB_returnValue;
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "-失败");
			MessageBox.Show(text + "失败：" + ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		DataTable dataTable = MainRow.Table.Clone();
		dataTable.ImportRow(MainRow);
		if (!ClientYB.医疗保障基金结算清单信息状态修改_4102(dataTable))
		{
			text = text + "返回值：" + ClientYB.DB_returnValue;
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "-失败");
			MessageBox.Show(text + "失败：" + ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbHelper.结算清单4101更新(MainRow["SubBH"].ToString(), MainRow["BillNo"].ToString(), MainRow["BillType"].ToString(), JSBillNo, objLogInfo.UserName))
		{
			MessageBox.Show("结算清单4101更新失败：" + dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	private void btn清单上传_Click(object sender, EventArgs e)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Invalid comparison between Unknown and I4
		if (!GridUtils.CheckSelectedRows("清单上传", GridJS.advGridView))
		{
			return;
		}
		DataTable dataTable = GridUtils.ImportSelectedRows(GridJS.advGridView);
		foreach (DataRow row in dataTable.Rows)
		{
			CreateMXData(row);
			dsUpLoad.Tables.Clear();
			dsUpLoad.Tables.Add(dsSFXM.Tables[0].Copy());
			dsUpLoad.Tables.Add(dsZD.Tables[0].Copy());
			dsUpLoad.Tables.Add(dsFund.Tables[0].Copy());
			if (!结算基金清单4101(row) && (int)MessageBox.Show("是否上传剩余记录", "系统提示", (MessageBoxButtons)4, (MessageBoxIcon)32) == 7)
			{
				btnQuery_Click(null, null);
				return;
			}
		}
		btnQuery_Click(null, null);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
	}

	private void btn_jsdcx_Click(object sender, EventArgs e)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!GridUtils.CheckSelectedRows("清单上传", GridJS.advGridView))
		{
			return;
		}
		DataTable dataTable = GridUtils.ImportSelectedRows(GridJS.advGridView);
		frm结算基金清单查询 frm结算基金清单查询2 = new frm结算基金清单查询(dataTable.Rows[0]["人员编号"].ToString(), dataTable.Rows[0]["结算ID"].ToString(), ClientYB);
		try
		{
			((Form)frm结算基金清单查询2).ShowDialog();
		}
		finally
		{
			((IDisposable)frm结算基金清单查询2)?.Dispose();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Expected Obj, but got Unknown
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Expected Obj, but got Unknown
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		btnQuery = new Button();
		btnCancel = new Button();
		btn清单上传 = new Button();
		groupBox1 = new GroupBox();
		Cmb_First_Type = new ComboBox();
		label7 = new Label();
		btn_jsdcx = new Button();
		txtEndDate = new DateTimePicker();
		label1 = new Label();
		txtBeginDate = new DateTimePicker();
		label10 = new Label();
		statusStrip1 = new StatusStrip();
		GridJS = new BrowGrid();
		tabList = new TabControl();
		tabJS = new TabPage();
		tabFund = new TabPage();
		GridFund = new BrowGrid();
		tabSFXM = new TabPage();
		GridSFXM = new BrowGrid();
		tabZD = new TabPage();
		GridZD = new BrowGrid();
		btn_90036 = new Button();
		((Control)groupBox1).SuspendLayout();
		((Control)tabList).SuspendLayout();
		((Control)tabJS).SuspendLayout();
		((Control)tabFund).SuspendLayout();
		((Control)tabSFXM).SuspendLayout();
		((Control)tabZD).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)btnQuery).Location = new Point(574, 26);
		((Control)btnQuery).Name = "btnQuery";
		((Control)btnQuery).Size = new Size(89, 23);
		((Control)btnQuery).TabIndex = 25;
		((Control)btnQuery).Text = "1-数据加载";
		((ButtonBase)btnQuery).UseVisualStyleBackColor = true;
		((Control)btnCancel).Location = new Point(954, 27);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(89, 23);
		((Control)btnCancel).TabIndex = 49;
		((Control)btnCancel).Text = "退出";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		((Control)btn清单上传).Enabled = false;
		((Control)btn清单上传).Location = new Point(669, 27);
		((Control)btn清单上传).Name = "btn清单上传";
		((Control)btn清单上传).Size = new Size(89, 23);
		((Control)btn清单上传).TabIndex = 48;
		((Control)btn清单上传).Text = "2-清单上传";
		((ButtonBase)btn清单上传).UseVisualStyleBackColor = true;
		((Control)btn清单上传).Click += btn清单上传_Click;
		((Control)groupBox1).Controls.Add((Control)(object)btn_90036);
		((Control)groupBox1).Controls.Add((Control)(object)Cmb_First_Type);
		((Control)groupBox1).Controls.Add((Control)(object)label7);
		((Control)groupBox1).Controls.Add((Control)(object)btn_jsdcx);
		((Control)groupBox1).Controls.Add((Control)(object)txtEndDate);
		((Control)groupBox1).Controls.Add((Control)(object)label1);
		((Control)groupBox1).Controls.Add((Control)(object)txtBeginDate);
		((Control)groupBox1).Controls.Add((Control)(object)label10);
		((Control)groupBox1).Controls.Add((Control)(object)btnCancel);
		((Control)groupBox1).Controls.Add((Control)(object)btnQuery);
		((Control)groupBox1).Controls.Add((Control)(object)btn清单上传);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1087, 64);
		((Control)groupBox1).TabIndex = 50;
		groupBox1.TabStop = false;
		((ListControl)Cmb_First_Type).FormattingEnabled = true;
		((Control)Cmb_First_Type).Location = new Point(476, 27);
		((Control)Cmb_First_Type).Name = "Cmb_First_Type";
		((Control)Cmb_First_Type).Size = new Size(84, 20);
		((Control)Cmb_First_Type).TabIndex = 93;
		((Control)label7).Location = new Point(411, 25);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(59, 23);
		((Control)label7).TabIndex = 92;
		((Control)label7).Text = "上传类型";
		label7.TextAlign = (ContentAlignment)16;
		((Control)btn_jsdcx).Enabled = false;
		((Control)btn_jsdcx).Location = new Point(764, 27);
		((Control)btn_jsdcx).Name = "btn_jsdcx";
		((Control)btn_jsdcx).Size = new Size(89, 23);
		((Control)btn_jsdcx).TabIndex = 58;
		((Control)btn_jsdcx).Text = "3-结算单查询";
		((ButtonBase)btn_jsdcx).UseVisualStyleBackColor = true;
		((Control)btn_jsdcx).Click += btn_jsdcx_Click;
		((Control)txtEndDate).Location = new Point(281, 27);
		((Control)txtEndDate).Name = "txtEndDate";
		((Control)txtEndDate).Size = new Size(124, 21);
		((Control)txtEndDate).TabIndex = 57;
		((Control)label1).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(209, 26);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(66, 23);
		((Control)label1).TabIndex = 56;
		((Control)label1).Text = "结束日期";
		label1.TextAlign = (ContentAlignment)16;
		((Control)txtBeginDate).Location = new Point(85, 26);
		((Control)txtBeginDate).Name = "txtBeginDate";
		((Control)txtBeginDate).Size = new Size(113, 21);
		((Control)txtBeginDate).TabIndex = 55;
		((Control)label10).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label10).Location = new Point(11, 25);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(68, 23);
		((Control)label10).TabIndex = 54;
		((Control)label10).Text = "起始日期";
		label10.TextAlign = (ContentAlignment)16;
		((ToolStrip)statusStrip1).ImageScalingSize = new Size(20, 20);
		((Control)statusStrip1).Location = new Point(0, 568);
		((Control)statusStrip1).Name = "statusStrip1";
		((Control)statusStrip1).Size = new Size(1087, 22);
		((Control)statusStrip1).TabIndex = 51;
		((Control)statusStrip1).Text = "statusStrip1";
		((ControlBase)GridJS).CtrlObject = null;
		((Control)GridJS).Dock = (DockStyle)5;
		((ControlBase)GridJS).FacadeURL = "";
		GridJS.IsAllowSelected = false;
		GridJS.IsUseColumnColor = false;
		GridJS.KeyField = "";
		((ControlBase)GridJS).LinkType = (emLinkType)0;
		((Control)GridJS).Location = new Point(3, 3);
		((Control)GridJS).Margin = new Padding(2);
		((Control)GridJS).Name = "GridJS";
		((ControlBase)GridJS).NetInfo = "";
		((ControlBase)GridJS).RemoteDataType = "";
		((ControlBase)GridJS).RemoteUserGuid = "";
		GridJS.ShowCaption = false;
		((Control)GridJS).Size = new Size(1073, 472);
		((ControlBase)GridJS).SysDate = new DateTime(0L);
		((Control)GridJS).TabIndex = 86;
		GridJS.TipCaption = "";
		((Control)GridJS).Visible = false;
		((Control)tabList).Controls.Add((Control)(object)tabJS);
		((Control)tabList).Controls.Add((Control)(object)tabFund);
		((Control)tabList).Controls.Add((Control)(object)tabSFXM);
		((Control)tabList).Controls.Add((Control)(object)tabZD);
		((Control)tabList).Dock = (DockStyle)5;
		((Control)tabList).Location = new Point(0, 64);
		((Control)tabList).Name = "tabList";
		tabList.SelectedIndex = 0;
		((Control)tabList).Size = new Size(1087, 504);
		((Control)tabList).TabIndex = 53;
		((Control)tabJS).Controls.Add((Control)(object)GridJS);
		tabJS.Location = new Point(4, 22);
		((Control)tabJS).Name = "tabJS";
		((Control)tabJS).Padding = new Padding(3);
		((Control)tabJS).Size = new Size(1079, 478);
		tabJS.TabIndex = 0;
		((Control)tabJS).Text = "结算信息";
		tabJS.UseVisualStyleBackColor = true;
		((Control)tabFund).Controls.Add((Control)(object)GridFund);
		tabFund.Location = new Point(4, 22);
		((Control)tabFund).Name = "tabFund";
		((Control)tabFund).Padding = new Padding(3);
		((Control)tabFund).Size = new Size(1079, 478);
		tabFund.TabIndex = 1;
		((Control)tabFund).Text = "基金信息";
		tabFund.UseVisualStyleBackColor = true;
		((ControlBase)GridFund).CtrlObject = null;
		((Control)GridFund).Dock = (DockStyle)5;
		((ControlBase)GridFund).FacadeURL = "";
		GridFund.IsAllowSelected = false;
		GridFund.IsUseColumnColor = false;
		GridFund.KeyField = "";
		((ControlBase)GridFund).LinkType = (emLinkType)0;
		((Control)GridFund).Location = new Point(3, 3);
		((Control)GridFund).Margin = new Padding(2);
		((Control)GridFund).Name = "GridFund";
		((ControlBase)GridFund).NetInfo = "";
		((ControlBase)GridFund).RemoteDataType = "";
		((ControlBase)GridFund).RemoteUserGuid = "";
		GridFund.ShowCaption = false;
		((Control)GridFund).Size = new Size(1073, 472);
		((ControlBase)GridFund).SysDate = new DateTime(0L);
		((Control)GridFund).TabIndex = 88;
		GridFund.TipCaption = "";
		((Control)GridFund).Visible = false;
		((Control)tabSFXM).Controls.Add((Control)(object)GridSFXM);
		tabSFXM.Location = new Point(4, 22);
		((Control)tabSFXM).Name = "tabSFXM";
		((Control)tabSFXM).Padding = new Padding(3);
		((Control)tabSFXM).Size = new Size(1079, 478);
		tabSFXM.TabIndex = 2;
		((Control)tabSFXM).Text = "收费项目";
		tabSFXM.UseVisualStyleBackColor = true;
		((ControlBase)GridSFXM).CtrlObject = null;
		((Control)GridSFXM).Dock = (DockStyle)5;
		((ControlBase)GridSFXM).FacadeURL = "";
		GridSFXM.IsAllowSelected = false;
		GridSFXM.IsUseColumnColor = false;
		GridSFXM.KeyField = "";
		((ControlBase)GridSFXM).LinkType = (emLinkType)0;
		((Control)GridSFXM).Location = new Point(3, 3);
		((Control)GridSFXM).Margin = new Padding(2);
		((Control)GridSFXM).Name = "GridSFXM";
		((ControlBase)GridSFXM).NetInfo = "";
		((ControlBase)GridSFXM).RemoteDataType = "";
		((ControlBase)GridSFXM).RemoteUserGuid = "";
		GridSFXM.ShowCaption = false;
		((Control)GridSFXM).Size = new Size(1073, 472);
		((ControlBase)GridSFXM).SysDate = new DateTime(0L);
		((Control)GridSFXM).TabIndex = 90;
		GridSFXM.TipCaption = "";
		((Control)GridSFXM).Visible = false;
		((Control)tabZD).Controls.Add((Control)(object)GridZD);
		tabZD.Location = new Point(4, 22);
		((Control)tabZD).Name = "tabZD";
		((Control)tabZD).Padding = new Padding(3);
		((Control)tabZD).Size = new Size(1079, 478);
		tabZD.TabIndex = 3;
		((Control)tabZD).Text = "诊断信息";
		tabZD.UseVisualStyleBackColor = true;
		((ControlBase)GridZD).CtrlObject = null;
		((Control)GridZD).Dock = (DockStyle)5;
		((ControlBase)GridZD).FacadeURL = "";
		GridZD.IsAllowSelected = false;
		GridZD.IsUseColumnColor = false;
		GridZD.KeyField = "";
		((ControlBase)GridZD).LinkType = (emLinkType)0;
		((Control)GridZD).Location = new Point(3, 3);
		((Control)GridZD).Margin = new Padding(2);
		((Control)GridZD).Name = "GridZD";
		((ControlBase)GridZD).NetInfo = "";
		((ControlBase)GridZD).RemoteDataType = "";
		((ControlBase)GridZD).RemoteUserGuid = "";
		GridZD.ShowCaption = false;
		((Control)GridZD).Size = new Size(1073, 472);
		((ControlBase)GridZD).SysDate = new DateTime(0L);
		((Control)GridZD).TabIndex = 89;
		GridZD.TipCaption = "";
		((Control)GridZD).Visible = false;
		((Control)btn_90036).Location = new Point(859, 27);
		((Control)btn_90036).Name = "btn_90036";
		((Control)btn_90036).Size = new Size(89, 23);
		((Control)btn_90036).TabIndex = 94;
		((Control)btn_90036).Text = "4-结算单撤销";
		((ButtonBase)btn_90036).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1087, 590);
		((Control)this).Controls.Add((Control)(object)tabList);
		((Control)this).Controls.Add((Control)(object)statusStrip1);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm结算基金清单上传";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "结算基金清单上传";
		((Control)groupBox1).ResumeLayout(false);
		((Control)tabList).ResumeLayout(false);
		((Control)tabJS).ResumeLayout(false);
		((Control)tabFund).ResumeLayout(false);
		((Control)tabSFXM).ResumeLayout(false);
		((Control)tabZD).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
