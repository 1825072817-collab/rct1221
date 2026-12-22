using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm总额明细对账 : Form
{
	private string ErrorMsg = "";

	private AuxAccesser dbHelper = null;

	public Dictionary<string, decimal> AcctList = new Dictionary<string, decimal>();

	private IAppCommon objAppCommon = null;

	private IDBAccesser objAccesser = null;

	private ISystemProfile objSystemProfile = null;

	private ILogInfo objLogInfo = null;

	private InsureClient ClientYB = null;

	private DataSet DicData = new DataSet();

	private DataSet DZMain = new DataSet();

	private DataSet DZDetail = new DataSet();

	private DataSet ZEDZMain = new DataSet();

	private DataSet ZEDZDetail = new DataSet();

	private emAcctCheckType AcctCheckType = emAcctCheckType.总额对账;

	private DataSet ClearRecord = new DataSet();

	private string 险种类型 = "";

	private string 清算经办机构 = "";

	private string 清算方式 = "";

	private string 清算类别 = "";

	private IContainer components = null;

	private TextBox txtJZAmt;

	private Label label5;

	private Button btnQuery;

	private TextBox txtJK_InsAccAmt;

	private Label label1;

	private TextBox txtYBKAmt;

	private Label label2;

	private TextBox txtJS_PoolAmt;

	private Label label3;

	private TextBox txtJS_Amt;

	private Label label4;

	private TextBox txtJK_FeeAmt;

	private Label label6;

	private TextBox txtJS_XJ;

	private Label label9;

	private Label label7;

	private TextBox txt业务周期号;

	private Button btnCancel;

	private Button btn总额对账;

	private GroupBox groupBox1;

	private StatusStrip statusStrip1;

	private GroupBox groupBox2;

	private Label lblTipInfo;

	private BrowGrid GridJSMX;

	private Button btnQZChalk;

	private Label label8;

	private TextBox txtPOSAmt;

	private RichTextBox txtAcctInfo;

	private DateTimePicker txtBillDate;

	private Label label10;

	private TextBox txtJS_GRZH;

	private Label label11;

	private Panel panel1;

	private BrowGrid Grid_Clear;

	private Button btn费用明细查询5204;

	private Button btn结算信息查询5203;

	public string DZFYearPeriod => ((Control)txt业务周期号).Text;

	public string 医疗费总额 => decimal.Parse(((Control)txtJS_Amt).Text).ToString("0.00");

	public string 基金支付总额 => decimal.Parse(((Control)txtJS_PoolAmt).Text).ToString("0.00");

	public string 个人账户支付总额 => decimal.Parse(((Control)txtJS_GRZH).Text).ToString("0.00");

	public string 现金支付总额 => decimal.Parse(((Control)txtJS_XJ).Text).ToString("0.00");

	public bool FormLoad()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		bool RetValue = false;
		DicData = DBUtils.GetDataItem("YBRomens广东省医保-数据字典", "YBKGDSSZ", objAccesser, objLogInfo, objSystemProfile, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(DBUtils.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbHelper.总额明细对账_Data入参(objLogInfo.OrgCode))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		ClearRecord = dbHelper.dsReturn.Copy();
		Grid_Clear.BoundToDataSet(ClearRecord, ClearRecord.Tables[0].TableName);
		Grid_Clear.advGridView.BestFitColumns();
		Grid_Clear_FocusedRowChanged();
		if (AcctCheckType == emAcctCheckType.总额对账)
		{
			((Control)btn总额对账).Text = "总额对账";
		}
		else
		{
			((Control)btn总额对账).Text = "明细对账";
		}
		return true;
	}

	private void Grid_Clear_FocusedRowChanged()
	{
		DataRow dataRow = ((ColumnView)Grid_Clear.advGridView).GetDataRow(((ColumnView)Grid_Clear.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			险种类型 = "";
			清算经办机构 = "";
			清算方式 = "";
			清算类别 = "";
		}
		else
		{
			险种类型 = dataRow["险种类型"].ToString();
			清算经办机构 = dataRow["清算经办机构"].ToString();
			清算方式 = dataRow["清算方式"].ToString();
			清算类别 = dataRow["清算类别"].ToString();
		}
	}

	public frm总额明细对账(string FYearPeriod, AuxAccesser dbAccesser, IAppCommon objAppCommon, InsureClient ClientYB, emAcctCheckType AcctCheckType, string JSOrgCode)
	{
		InitializeComponent();
		((Control)txt业务周期号).Text = FYearPeriod;
		dbHelper = dbAccesser;
		((Control)btnQuery).Click += btnQuery_Click;
		((Form)this).Load += frm总额对账_Load;
		objAccesser = objAppCommon.Accesser;
		objSystemProfile = objAppCommon.SystemProfile;
		objLogInfo = objAppCommon.LogInfo;
		this.objAppCommon = objAppCommon;
		this.ClientYB = ClientYB;
		this.AcctCheckType = AcctCheckType;
		((Control)btnQZChalk).Click += btnQZChalk_Click;
		((Control)btn结算信息查询5203).Click += btn结算信息查询5203_Click;
		((Control)btn费用明细查询5204).Click += btn费用明细查询5204_Click;
	}

	private void InitList()
	{
		AcctList.Clear();
		AcctList.Add("记账总额", 0m);
		AcctList.Add("POS总额", 0m);
		AcctList.Add("接口总额", 0m);
		AcctList.Add("结算总额", 0m);
		AcctList.Add("接口YBK", 0m);
		AcctList.Add("ERPYBK", 0m);
		AcctList.Add("JSYBK", 0m);
		AcctList.Add("结算基金总额", 0m);
		AcctList.Add("结算个人账户总额", 0m);
		AcctList.Add("结算现金", 0m);
		AcctList.Add("ERP现金", 0m);
		AcctList.Add("接口现金", 0m);
	}

	private void ConfigList(DataRow JSRow)
	{
		AcctList["记账总额"] = decimal.Parse(JSRow["记账总额"].ToString());
		AcctList["POS总额"] = decimal.Parse(JSRow["POS总额"].ToString());
		AcctList["接口总额"] = decimal.Parse(JSRow["接口总额"].ToString());
		AcctList["结算总额"] = decimal.Parse(JSRow["结算总额"].ToString());
		AcctList["接口YBK"] = decimal.Parse(JSRow["接口YBK"].ToString());
		AcctList["ERPYBK"] = decimal.Parse(JSRow["ERPYBK"].ToString());
		AcctList["JSYBK"] = decimal.Parse(JSRow["JSYBK"].ToString());
		AcctList["结算基金总额"] = decimal.Parse(JSRow["结算基金总额"].ToString());
		AcctList["结算个人账户总额"] = decimal.Parse(JSRow["结算个人账户总额"].ToString());
		AcctList["结算现金"] = decimal.Parse(JSRow["结算现金"].ToString());
		AcctList["ERP现金"] = decimal.Parse(JSRow["ERP现金"].ToString());
		AcctList["接口现金"] = decimal.Parse(JSRow["接口现金"].ToString());
	}

	private void LoadControl()
	{
		((Control)txtJZAmt).Text = AcctList["记账总额"].ToString("0.00");
		((Control)txtPOSAmt).Text = AcctList["POS总额"].ToString("0.00");
		((Control)txtJK_FeeAmt).Text = AcctList["接口总额"].ToString("0.00");
		((Control)txtJS_Amt).Text = AcctList["结算总额"].ToString("0.00");
		((Control)txtJK_InsAccAmt).Text = AcctList["接口YBK"].ToString("0.00");
		((Control)txtYBKAmt).Text = AcctList["ERPYBK"].ToString("0.00");
		((Control)txtJS_PoolAmt).Text = AcctList["结算基金总额"].ToString("0.00");
		((Control)txtJS_GRZH).Text = AcctList["结算个人账户总额"].ToString("0.00");
		((Control)txtJS_XJ).Text = AcctList["结算现金"].ToString("0.00");
	}

	private void frm总额对账_Load(object sender, EventArgs e)
	{
		txtBillDate.Value = DateTime.Now;
		InitList();
		LoadControl();
		if (AcctCheckType == emAcctCheckType.总额对账)
		{
			((Control)this).Text = "总额对账";
		}
		else
		{
			((Control)this).Text = "明细对账";
		}
		FormLoad();
		BindJSMX("2000-01-01");
	}

	private bool BindJSMX(string AcctDate)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (AcctCheckType == emAcctCheckType.总额对账 && !dbHelper.总额对账3201表体明细(objLogInfo.OrgCode, AcctDate, 险种类型, 清算类别, 清算方式, 清算经办机构))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		if (AcctCheckType == emAcctCheckType.明细对账 && !dbHelper.明细对账3202表体明细(objLogInfo.OrgCode, AcctDate, 险种类型, 清算类别, 清算方式, 清算经办机构))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		DZDetail = new DataSet();
		DZDetail = dbHelper.dsReturn.Copy();
		((CollectionBase)(object)((ColumnView)GridJSMX.advGridView).Columns).Clear();
		GridJSMX.BoundToDataSet(DZDetail, DZDetail.Tables[0].TableName);
		GridJSMX.advGridView.BestFitColumns();
		GridUtils.HiddenCols(GridJSMX.advGridView, DZDetail.Tables[0], "SUBBH,BILLNO,BILLTYPE");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("记账总额,POS总额,ERP总额差异,接口总额,结算总额,接口总额与结算总额差异,接口YBK,ERPYBK,");
		stringBuilder.Append("JSYBK,接口与ERP收款YBK差异,接口与中心YBK差异,结算基金总额,结算个人账户总额,结算现金,ERP现金,接口现金");
		GridUtils.SetGridSummary(GridJSMX.advGridView, DZDetail.Tables[0], stringBuilder.ToString());
		return true;
	}

	private bool 总额对账3201查询()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		if (!dbHelper.总额对账3201表头(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		DZMain = new DataSet();
		DZMain = dbHelper.dsReturn.Copy();
		if (DZMain == null || DZMain.Tables.Count <= 0 || DZMain.Tables[0].Rows.Count <= 0)
		{
			MessageBox.Show("对账表头数据为空，对账设定医疗费总额、基金支付总额、现金支付总额=0！", "系统提示");
			InitList();
			LoadControl();
		}
		else
		{
			DataRow jSRow = DZMain.Tables[0].Rows[0];
			InitList();
			ConfigList(jSRow);
			LoadControl();
		}
		BindJSMX(txtBillDate.Value.ToString("yyyy-MM-dd"));
		if (!dbHelper.总额对账3201计算(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构, DateTime.Now.ToString("yyyyMMddHHmmss"), ClientYB.sign_no, objLogInfo.UserName))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbHelper.总额对账3201计算数据(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		ZEDZMain = dbHelper.dsReturn.Copy();
		if (ZEDZMain == null || ZEDZMain.Tables.Count <= 0 || ZEDZMain.Tables[0].Rows.Count <= 0)
		{
			MessageBox.Show("总额对账信息数据为空，不允许进行总额对账！", "系统提示");
			return false;
		}
		DataRow dataRow = ZEDZMain.Tables[0].Rows[0];
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("险种:" + dataRow["险种"].ToString());
		stringBuilder.AppendLine("清算类别:" + dataRow["清算类别"].ToString());
		stringBuilder.AppendLine("结算经办机构:" + dataRow["结算经办机构"].ToString());
		stringBuilder.AppendLine("对账开始日期:" + dataRow["对账开始日期"].ToString());
		stringBuilder.AppendLine("对账结束日期:" + dataRow["对账结束日期"].ToString());
		stringBuilder.AppendLine("医疗费总额:" + dataRow["医疗费总额"].ToString());
		stringBuilder.AppendLine("基金支付总额:" + dataRow["基金支付总额"].ToString());
		stringBuilder.AppendLine("个人账户支付金额:" + dataRow["个人账户支付金额"].ToString());
		stringBuilder.AppendLine("定点医药机构结算笔数:" + dataRow["定点医药机构结算笔数"].ToString());
		((Control)txtAcctInfo).Text = stringBuilder.ToString();
		return true;
	}

	private bool 明细对账3202查询()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		if (!dbHelper.明细对账3202表头(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		DZMain = new DataSet();
		DZMain = dbHelper.dsReturn.Copy();
		if (DZMain == null || DZMain.Tables.Count <= 0 || DZMain.Tables[0].Rows.Count <= 0)
		{
			MessageBox.Show("对账表头数据为空，对账设定医疗费总额、基金支付总额、现金支付总额=0！", "系统提示");
			InitList();
			LoadControl();
		}
		else
		{
			DataRow jSRow = DZMain.Tables[0].Rows[0];
			InitList();
			ConfigList(jSRow);
			LoadControl();
		}
		BindJSMX(txtBillDate.Value.ToString("yyyy-MM-dd"));
		if (!dbHelper.明细对账3202计算(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构, DateTime.Now.ToString("yyyyMMddHHmmss"), ClientYB.sign_no, objLogInfo.UserName))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbHelper.明细对账3202计算数据(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		ZEDZMain = dbHelper.dsReturn.Copy();
		if (ZEDZMain == null || ZEDZMain.Tables.Count <= 0 || ZEDZMain.Tables["结算总额"].Rows.Count <= 0)
		{
			MessageBox.Show("总额对账信息数据为空，不允许进行总额对账！", "系统提示");
			return false;
		}
		DataRow dataRow = ZEDZMain.Tables["结算总额"].Rows[0];
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("医疗费总额:" + dataRow["医疗费总额"].ToString());
		stringBuilder.AppendLine("基金支付总额:" + dataRow["基金支付总额"].ToString());
		stringBuilder.AppendLine("现金支付金额:" + dataRow["现金支付金额"].ToString());
		stringBuilder.AppendLine("定点医药机构结算笔数:" + dataRow["定点医药机构结算笔数"].ToString());
		((Control)txtAcctInfo).Text = stringBuilder.ToString();
		return true;
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		((Control)btn总额对账).Enabled = false;
		((Control)txtAcctInfo).Text = "";
		Grid_Clear_FocusedRowChanged();
		if ((AcctCheckType != emAcctCheckType.总额对账 || 总额对账3201查询()) && (AcctCheckType != emAcctCheckType.明细对账 || 明细对账3202查询()))
		{
			((Control)btn总额对账).Enabled = true;
		}
	}

	private bool 总额对账3201()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		string text = "医药机构费用结算对总账3201";
		string RetCheck = "";
		string RetCheckMsg = "";
		if (!ClientYB.医药机构费用结算对总账_3201(ZEDZMain.Tables[0].Rows[0], ref RetCheck, ref RetCheckMsg))
		{
			text = text + "返回值：" + ClientYB.DB_returnValue;
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, DZFYearPeriod, "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201");
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		text = text + "返回值：" + ClientYB.DB_returnValue;
		string text2 = RetCheck;
		if (text2 == "0")
		{
			text2 = "对账：平";
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, DZFYearPeriod, "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201" + text2);
		}
		else
		{
			text2 = "对账：不平";
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, DZFYearPeriod, "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201" + text2);
			text2 = text2 + " 提示信息：" + RetCheckMsg;
		}
		MessageBox.Show("当前日期" + text2);
		if (!dbHelper.总额对账3201更新(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构, DateTime.Now.ToString("yyyyMMddHHmmss"), ClientYB.sign_no, objLogInfo.UserName, RetCheck, RetCheckMsg))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	private bool 明细对账3202()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		string text = "明细对账3202";
		string text2 = "";
		string text3 = "";
		DataSet dataSet = new DataSet();
		if (!ClientYB.医药机构费用结算对明细账_3202(ZEDZMain.Tables["结算总额"].Rows[0], ZEDZMain.Tables["结算明细"]))
		{
			text = text + "返回值：" + ClientYB.DB_returnValue;
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, DZFYearPeriod, "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对明细账3202");
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		dataSet = ClientYB.dsReturn.Copy();
		if (!dbHelper.明细对账3202更新(objLogInfo.OrgCode, txtBillDate.Value.ToString("yyyy-MM-dd"), 险种类型, 清算类别, 清算方式, 清算经办机构, DateTime.Now.ToString("yyyyMMddHHmmss"), ClientYB.sign_no, objLogInfo.UserName, dataSet.Tables[0]))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		明细对账异常处理界面 明细对账异常处理界面2 = new 明细对账异常处理界面(dataSet, ClientYB, dbHelper, objAppCommon, ZEDZMain.Tables["结算明细"]);
		try
		{
			((Form)明细对账异常处理界面2).ShowDialog();
		}
		finally
		{
			((IDisposable)明细对账异常处理界面2)?.Dispose();
		}
		return true;
	}

	private void btn总额对账_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		string text = "对账平衡关系式检测";
		if (((Control)txtJS_Amt).Text.ToString().Trim() == "")
		{
			MessageBox.Show("医疗费总额为空！", "系统提示");
		}
		else if (((Control)txtJS_PoolAmt).Text.ToString().Trim() == "")
		{
			MessageBox.Show("基金支付总额为空！", "系统提示");
		}
		else if (((Control)txtJS_XJ).Text.ToString().Trim() == "")
		{
			MessageBox.Show("现金支付总额为空！", "系统提示");
		}
		else if (!AcctList["记账总额"].Equals(AcctList["POS总额"]))
		{
			ErrorMsg = "当前日期记账总额【" + AcctList["记账总额"] + "】不等于POS总额【" + AcctList["POS总额"] + "】,请校对汇总数据！";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
		}
		else if (!AcctList["接口总额"].Equals(AcctList["结算总额"]))
		{
			ErrorMsg = "当前日期接口总额【" + AcctList["接口总额"] + "】不等于结算总额【" + AcctList["结算总额"] + "】,请校对汇总数据！";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
		}
		else if (!AcctList["接口YBK"].Equals(AcctList["ERPYBK"]))
		{
			ErrorMsg = "当前日期接口结算总额(InsAccAmt)【" + AcctList["接口YBK"] + "】不等于YBK结算总额(ERPYBK)【" + AcctList["ERPYBK"] + "】,请校对汇总数据！";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
		}
		else if (!AcctList["接口YBK"].Equals(AcctList["JSYBK"]))
		{
			ErrorMsg = "当前日期接口结算总额(InsAccAmt)【" + AcctList["接口YBK"] + "】不等于中心端结算总额(JSYBK)【" + AcctList["JSYBK"] + "】,请校对汇总数据！";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
		}
		else if (!AcctList["ERP现金"].Equals(AcctList["接口现金"]))
		{
			ErrorMsg = "当前日期ERP现金(SubDFKFS-XJ)【" + AcctList["ERP现金"] + "】不等于接口现金(SubFHD总额-InsAccAmt)【" + AcctList["接口现金"] + "】,请校对汇总数据！";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
		}
		else if (AcctCheckType == emAcctCheckType.总额对账)
		{
			总额对账3201();
		}
		else if (AcctCheckType == emAcctCheckType.明细对账)
		{
			明细对账3202();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
	}

	private void btnQZChalk_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)GridJSMX.advGridView).GetDataRow(((ColumnView)GridJSMX.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("没有选中要记账的单据！", "系统提示");
			return;
		}
		string billNo = dataRow["BillNo"].ToString();
		string billType = dataRow["BillType"].ToString();
		if (!dbHelper.QZChalk(billNo, billType))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		MessageBox.Show("强制记账成功！", "系统提示");
		BindJSMX(txtBillDate.Value.ToString("yyyy-MM-dd"));
	}

	private void btn费用明细查询5204_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)GridJSMX.advGridView).GetDataRow(((ColumnView)GridJSMX.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("没有选中查询的单据！", "系统提示");
			return;
		}
		string 人员编号 = dataRow["人员编号"].ToString();
		string 就诊ID = dataRow["就诊ID"].ToString();
		string 结算ID = dataRow["结算ID"].ToString();
		if (!ClientYB.费用明细查询_5204(人员编号, 就诊ID, 结算ID))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		ShowGrid.BestFitAllColumns = "1";
		ShowGrid.Display("1", "费用明细查询_5204", dataSet);
	}

	private void btn结算信息查询5203_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)GridJSMX.advGridView).GetDataRow(((ColumnView)GridJSMX.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("没有选中查询的单据！", "系统提示");
			return;
		}
		string 人员编号 = dataRow["人员编号"].ToString();
		string 就诊ID = dataRow["就诊ID"].ToString();
		string 结算ID = dataRow["结算ID"].ToString();
		if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		ShowGrid.BestFitAllColumns = "1";
		ShowGrid.Display("1", "结算信息查询_5203", dataSet);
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
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected Obj, but got Unknown
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected Obj, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected Obj, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Expected Obj, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Expected Obj, but got Unknown
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Expected Obj, but got Unknown
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Expected Obj, but got Unknown
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Expected Obj, but got Unknown
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Expected Obj, but got Unknown
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected Obj, but got Unknown
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Expected Obj, but got Unknown
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Expected Obj, but got Unknown
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Expected Obj, but got Unknown
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Expected Obj, but got Unknown
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Expected Obj, but got Unknown
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ab: Expected Obj, but got Unknown
		//IL_1243: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Expected Obj, but got Unknown
		//IL_12d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dd: Expected Obj, but got Unknown
		//IL_13af: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b9: Expected Obj, but got Unknown
		//IL_143c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1446: Expected Obj, but got Unknown
		//IL_14d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14dd: Expected Obj, but got Unknown
		//IL_15f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fc: Expected Obj, but got Unknown
		//IL_17e7: Unknown result type (might be due to invalid IL or missing references)
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frm总额明细对账));
		txtJZAmt = new TextBox();
		label5 = new Label();
		btnQuery = new Button();
		txtJK_InsAccAmt = new TextBox();
		label1 = new Label();
		txtYBKAmt = new TextBox();
		label2 = new Label();
		txtJS_PoolAmt = new TextBox();
		label3 = new Label();
		txtJS_Amt = new TextBox();
		label4 = new Label();
		txtJK_FeeAmt = new TextBox();
		label6 = new Label();
		txtJS_XJ = new TextBox();
		label9 = new Label();
		label7 = new Label();
		txt业务周期号 = new TextBox();
		btnCancel = new Button();
		btn总额对账 = new Button();
		groupBox1 = new GroupBox();
		panel1 = new Panel();
		Grid_Clear = new BrowGrid();
		txtAcctInfo = new RichTextBox();
		txtJS_GRZH = new TextBox();
		label11 = new Label();
		txtBillDate = new DateTimePicker();
		label10 = new Label();
		label8 = new Label();
		txtPOSAmt = new TextBox();
		btnQZChalk = new Button();
		lblTipInfo = new Label();
		statusStrip1 = new StatusStrip();
		groupBox2 = new GroupBox();
		GridJSMX = new BrowGrid();
		btn结算信息查询5203 = new Button();
		btn费用明细查询5204 = new Button();
		((Control)groupBox1).SuspendLayout();
		((Control)panel1).SuspendLayout();
		((Control)groupBox2).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)txtJZAmt).Enabled = false;
		((Control)txtJZAmt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJZAmt).ForeColor = Color.Blue;
		((Control)txtJZAmt).Location = new Point(103, 21);
		((Control)txtJZAmt).Name = "txtJZAmt";
		((Control)txtJZAmt).Size = new Size(120, 21);
		((Control)txtJZAmt).TabIndex = 27;
		((Control)txtJZAmt).Text = "0";
		((Control)label5).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label5).Location = new Point(11, 19);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(90, 23);
		((Control)label5).TabIndex = 26;
		((Control)label5).Text = "ERP记账总额";
		label5.TextAlign = (ContentAlignment)16;
		((Control)btnQuery).Location = new Point(709, 16);
		((Control)btnQuery).Name = "btnQuery";
		((Control)btnQuery).Size = new Size(81, 23);
		((Control)btnQuery).TabIndex = 25;
		((Control)btnQuery).Text = "1-查询/加载";
		((ButtonBase)btnQuery).TextAlign = (ContentAlignment)16;
		((ButtonBase)btnQuery).UseVisualStyleBackColor = true;
		((Control)txtJK_InsAccAmt).Enabled = false;
		((Control)txtJK_InsAccAmt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJK_InsAccAmt).ForeColor = Color.Blue;
		((Control)txtJK_InsAccAmt).Location = new Point(103, 107);
		((Control)txtJK_InsAccAmt).Name = "txtJK_InsAccAmt";
		((Control)txtJK_InsAccAmt).Size = new Size(120, 21);
		((Control)txtJK_InsAccAmt).TabIndex = 32;
		((Control)txtJK_InsAccAmt).Text = "0";
		((Control)label1).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(11, 105);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(90, 23);
		((Control)label1).TabIndex = 31;
		((Control)label1).Text = "接口结算总额";
		label1.TextAlign = (ContentAlignment)16;
		((Control)txtYBKAmt).Enabled = false;
		((Control)txtYBKAmt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtYBKAmt).ForeColor = Color.Blue;
		((Control)txtYBKAmt).Location = new Point(103, 134);
		((Control)txtYBKAmt).Name = "txtYBKAmt";
		((Control)txtYBKAmt).Size = new Size(120, 21);
		((Control)txtYBKAmt).TabIndex = 34;
		((Control)txtYBKAmt).Text = "0";
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(11, 137);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(90, 23);
		((Control)label2).TabIndex = 33;
		((Control)label2).Text = "YBK总额";
		label2.TextAlign = (ContentAlignment)16;
		((Control)txtJS_PoolAmt).Enabled = false;
		((Control)txtJS_PoolAmt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJS_PoolAmt).ForeColor = Color.Red;
		((Control)txtJS_PoolAmt).Location = new Point(335, 49);
		((Control)txtJS_PoolAmt).Name = "txtJS_PoolAmt";
		((Control)txtJS_PoolAmt).Size = new Size(103, 21);
		((Control)txtJS_PoolAmt).TabIndex = 40;
		((Control)txtJS_PoolAmt).Text = "0";
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(229, 46);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(105, 23);
		((Control)label3).TabIndex = 39;
		((Control)label3).Text = "结算基金总额";
		label3.TextAlign = (ContentAlignment)16;
		((Control)txtJS_Amt).Enabled = false;
		((Control)txtJS_Amt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJS_Amt).ForeColor = Color.Red;
		((Control)txtJS_Amt).Location = new Point(335, 21);
		((Control)txtJS_Amt).Name = "txtJS_Amt";
		((Control)txtJS_Amt).Size = new Size(103, 21);
		((Control)txtJS_Amt).TabIndex = 38;
		((Control)txtJS_Amt).Text = "0";
		((Control)label4).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(229, 19);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(105, 23);
		((Control)label4).TabIndex = 37;
		((Control)label4).Text = "结算总额";
		label4.TextAlign = (ContentAlignment)16;
		((Control)txtJK_FeeAmt).Enabled = false;
		((Control)txtJK_FeeAmt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJK_FeeAmt).ForeColor = Color.Blue;
		((Control)txtJK_FeeAmt).Location = new Point(103, 77);
		((Control)txtJK_FeeAmt).Name = "txtJK_FeeAmt";
		((Control)txtJK_FeeAmt).Size = new Size(120, 21);
		((Control)txtJK_FeeAmt).TabIndex = 36;
		((Control)txtJK_FeeAmt).Text = "0";
		((Control)label6).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label6).Location = new Point(11, 73);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(90, 23);
		((Control)label6).TabIndex = 35;
		((Control)label6).Text = "接口总额";
		label6.TextAlign = (ContentAlignment)16;
		((Control)txtJS_XJ).Enabled = false;
		((Control)txtJS_XJ).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJS_XJ).ForeColor = Color.Red;
		((Control)txtJS_XJ).Location = new Point(335, 107);
		((Control)txtJS_XJ).Name = "txtJS_XJ";
		((Control)txtJS_XJ).Size = new Size(103, 21);
		((Control)txtJS_XJ).TabIndex = 42;
		((Control)txtJS_XJ).Text = "0";
		((Control)label9).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label9).Location = new Point(229, 105);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(105, 23);
		((Control)label9).TabIndex = 41;
		((Control)label9).Text = "结算现金总额";
		label9.TextAlign = (ContentAlignment)16;
		((Control)label7).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(444, 46);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(84, 23);
		((Control)label7).TabIndex = 45;
		((Control)label7).Text = "业务周期号";
		label7.TextAlign = (ContentAlignment)16;
		((Control)txt业务周期号).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txt业务周期号).ForeColor = Color.Green;
		((Control)txt业务周期号).Location = new Point(527, 49);
		((Control)txt业务周期号).Name = "txt业务周期号";
		((Control)txt业务周期号).Size = new Size(167, 23);
		((Control)txt业务周期号).TabIndex = 46;
		((Control)txt业务周期号).Text = "0123456789";
		((Control)btnCancel).Location = new Point(709, 105);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 49;
		((Control)btnCancel).Text = "退出";
		((ButtonBase)btnCancel).TextAlign = (ContentAlignment)16;
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		((Control)btn总额对账).Enabled = false;
		((Control)btn总额对账).Location = new Point(709, 47);
		((Control)btn总额对账).Name = "btn总额对账";
		((Control)btn总额对账).Size = new Size(81, 23);
		((Control)btn总额对账).TabIndex = 48;
		((Control)btn总额对账).Text = "2-总额对账";
		((ButtonBase)btn总额对账).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn总额对账).UseVisualStyleBackColor = true;
		((Control)btn总额对账).Click += btn总额对账_Click;
		((Control)groupBox1).Controls.Add((Control)(object)btn费用明细查询5204);
		((Control)groupBox1).Controls.Add((Control)(object)btn结算信息查询5203);
		((Control)groupBox1).Controls.Add((Control)(object)panel1);
		((Control)groupBox1).Controls.Add((Control)(object)txtJS_GRZH);
		((Control)groupBox1).Controls.Add((Control)(object)label11);
		((Control)groupBox1).Controls.Add((Control)(object)txtBillDate);
		((Control)groupBox1).Controls.Add((Control)(object)label10);
		((Control)groupBox1).Controls.Add((Control)(object)label8);
		((Control)groupBox1).Controls.Add((Control)(object)txtPOSAmt);
		((Control)groupBox1).Controls.Add((Control)(object)btnQZChalk);
		((Control)groupBox1).Controls.Add((Control)(object)lblTipInfo);
		((Control)groupBox1).Controls.Add((Control)(object)txtYBKAmt);
		((Control)groupBox1).Controls.Add((Control)(object)btnCancel);
		((Control)groupBox1).Controls.Add((Control)(object)btnQuery);
		((Control)groupBox1).Controls.Add((Control)(object)btn总额对账);
		((Control)groupBox1).Controls.Add((Control)(object)label5);
		((Control)groupBox1).Controls.Add((Control)(object)txt业务周期号);
		((Control)groupBox1).Controls.Add((Control)(object)txtJZAmt);
		((Control)groupBox1).Controls.Add((Control)(object)label7);
		((Control)groupBox1).Controls.Add((Control)(object)label1);
		((Control)groupBox1).Controls.Add((Control)(object)txtJS_XJ);
		((Control)groupBox1).Controls.Add((Control)(object)txtJK_InsAccAmt);
		((Control)groupBox1).Controls.Add((Control)(object)label9);
		((Control)groupBox1).Controls.Add((Control)(object)label2);
		((Control)groupBox1).Controls.Add((Control)(object)txtJS_PoolAmt);
		((Control)groupBox1).Controls.Add((Control)(object)label6);
		((Control)groupBox1).Controls.Add((Control)(object)label3);
		((Control)groupBox1).Controls.Add((Control)(object)txtJK_FeeAmt);
		((Control)groupBox1).Controls.Add((Control)(object)txtJS_Amt);
		((Control)groupBox1).Controls.Add((Control)(object)label4);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1128, 344);
		((Control)groupBox1).TabIndex = 50;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "总额信息";
		((Control)panel1).Controls.Add((Control)(object)Grid_Clear);
		((Control)panel1).Controls.Add((Control)(object)txtAcctInfo);
		((Control)panel1).Dock = (DockStyle)2;
		((Control)panel1).Location = new Point(3, 163);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(825, 178);
		((Control)panel1).TabIndex = 87;
		((ControlBase)Grid_Clear).CtrlObject = null;
		((Control)Grid_Clear).Dock = (DockStyle)5;
		((ControlBase)Grid_Clear).FacadeURL = "";
		Grid_Clear.IsAllowSelected = false;
		Grid_Clear.IsUseColumnColor = false;
		Grid_Clear.KeyField = "";
		((ControlBase)Grid_Clear).LinkType = (emLinkType)0;
		((Control)Grid_Clear).Location = new Point(0, 0);
		((Control)Grid_Clear).Margin = new Padding(2);
		((Control)Grid_Clear).Name = "Grid_Clear";
		((ControlBase)Grid_Clear).NetInfo = "";
		((ControlBase)Grid_Clear).RemoteDataType = "";
		((ControlBase)Grid_Clear).RemoteUserGuid = "";
		Grid_Clear.ShowCaption = false;
		((Control)Grid_Clear).Size = new Size(486, 178);
		((ControlBase)Grid_Clear).SysDate = new DateTime(0L);
		((Control)Grid_Clear).TabIndex = 86;
		Grid_Clear.TipCaption = "";
		((Control)txtAcctInfo).Dock = (DockStyle)4;
		((Control)txtAcctInfo).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtAcctInfo).ForeColor = Color.Blue;
		((Control)txtAcctInfo).Location = new Point(486, 0);
		((Control)txtAcctInfo).Name = "txtAcctInfo";
		((Control)txtAcctInfo).Size = new Size(339, 178);
		((Control)txtAcctInfo).TabIndex = 85;
		((Control)txtAcctInfo).Text = "";
		((Control)txtJS_GRZH).Enabled = false;
		((Control)txtJS_GRZH).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtJS_GRZH).ForeColor = Color.Red;
		((Control)txtJS_GRZH).Location = new Point(335, 77);
		((Control)txtJS_GRZH).Name = "txtJS_GRZH";
		((Control)txtJS_GRZH).Size = new Size(103, 21);
		((Control)txtJS_GRZH).TabIndex = 57;
		((Control)txtJS_GRZH).Text = "0";
		((Control)label11).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label11).Location = new Point(229, 73);
		((Control)label11).Name = "label11";
		((Control)label11).Size = new Size(105, 23);
		((Control)label11).TabIndex = 56;
		((Control)label11).Text = "结算个人账户总额";
		label11.TextAlign = (ContentAlignment)16;
		((Control)txtBillDate).Location = new Point(527, 21);
		((Control)txtBillDate).Name = "txtBillDate";
		((Control)txtBillDate).Size = new Size(167, 21);
		((Control)txtBillDate).TabIndex = 55;
		((Control)label10).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label10).Location = new Point(444, 19);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(77, 23);
		((Control)label10).TabIndex = 54;
		((Control)label10).Text = "对账日期";
		label10.TextAlign = (ContentAlignment)16;
		((Control)label8).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label8).Location = new Point(11, 46);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(90, 23);
		((Control)label8).TabIndex = 52;
		((Control)label8).Text = "POS销售单总额";
		label8.TextAlign = (ContentAlignment)16;
		((Control)txtPOSAmt).Enabled = false;
		((Control)txtPOSAmt).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtPOSAmt).ForeColor = Color.Blue;
		((Control)txtPOSAmt).Location = new Point(103, 49);
		((Control)txtPOSAmt).Name = "txtPOSAmt";
		((Control)txtPOSAmt).Size = new Size(120, 21);
		((Control)txtPOSAmt).TabIndex = 53;
		((Control)txtPOSAmt).Text = "0";
		((Control)btnQZChalk).Location = new Point(709, 76);
		((Control)btnQZChalk).Name = "btnQZChalk";
		((Control)btnQZChalk).Size = new Size(77, 23);
		((Control)btnQZChalk).TabIndex = 51;
		((Control)btnQZChalk).Text = "3-强制记账";
		((ButtonBase)btnQZChalk).TextAlign = (ContentAlignment)16;
		((ButtonBase)btnQZChalk).UseVisualStyleBackColor = true;
		lblTipInfo.BorderStyle = (BorderStyle)1;
		((Control)lblTipInfo).Dock = (DockStyle)4;
		((Control)lblTipInfo).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)lblTipInfo).ForeColor = Color.Red;
		((Control)lblTipInfo).Location = new Point(828, 17);
		((Control)lblTipInfo).Name = "lblTipInfo";
		((Control)lblTipInfo).Size = new Size(297, 324);
		((Control)lblTipInfo).TabIndex = 50;
		((Control)lblTipInfo).Text = componentResourceManager.GetString("lblTipInfo.Text");
		((Control)statusStrip1).Location = new Point(0, 568);
		((Control)statusStrip1).Name = "statusStrip1";
		((Control)statusStrip1).Size = new Size(1128, 22);
		((Control)statusStrip1).TabIndex = 51;
		((Control)statusStrip1).Text = "statusStrip1";
		((Control)groupBox2).Controls.Add((Control)(object)GridJSMX);
		((Control)groupBox2).Dock = (DockStyle)5;
		((Control)groupBox2).Location = new Point(0, 344);
		((Control)groupBox2).Name = "groupBox2";
		((Control)groupBox2).Size = new Size(1128, 224);
		((Control)groupBox2).TabIndex = 52;
		groupBox2.TabStop = false;
		((Control)groupBox2).Text = "明细信息";
		((ControlBase)GridJSMX).CtrlObject = null;
		((Control)GridJSMX).Dock = (DockStyle)5;
		((ControlBase)GridJSMX).FacadeURL = "";
		GridJSMX.IsAllowSelected = false;
		GridJSMX.IsUseColumnColor = false;
		GridJSMX.KeyField = "";
		((ControlBase)GridJSMX).LinkType = (emLinkType)0;
		((Control)GridJSMX).Location = new Point(3, 17);
		((Control)GridJSMX).Margin = new Padding(2);
		((Control)GridJSMX).Name = "GridJSMX";
		((ControlBase)GridJSMX).NetInfo = "";
		((ControlBase)GridJSMX).RemoteDataType = "";
		((ControlBase)GridJSMX).RemoteUserGuid = "";
		GridJSMX.ShowCaption = false;
		((Control)GridJSMX).Size = new Size(1122, 204);
		((ControlBase)GridJSMX).SysDate = new DateTime(0L);
		((Control)GridJSMX).TabIndex = 84;
		GridJSMX.TipCaption = "";
		((Control)btn结算信息查询5203).Location = new Point(527, 78);
		((Control)btn结算信息查询5203).Name = "btn结算信息查询5203";
		((Control)btn结算信息查询5203).Size = new Size(110, 23);
		((Control)btn结算信息查询5203).TabIndex = 88;
		((Control)btn结算信息查询5203).Text = "结算信息查询5203";
		((ButtonBase)btn结算信息查询5203).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn结算信息查询5203).UseVisualStyleBackColor = true;
		((Control)btn费用明细查询5204).Location = new Point(527, 107);
		((Control)btn费用明细查询5204).Name = "btn费用明细查询5204";
		((Control)btn费用明细查询5204).Size = new Size(110, 23);
		((Control)btn费用明细查询5204).TabIndex = 89;
		((Control)btn费用明细查询5204).Text = "费用明细查询5204";
		((ButtonBase)btn费用明细查询5204).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn费用明细查询5204).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1128, 590);
		((Control)this).Controls.Add((Control)(object)groupBox2);
		((Control)this).Controls.Add((Control)(object)statusStrip1);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm总额明细对账";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "总额对账";
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)panel1).ResumeLayout(false);
		((Control)groupBox2).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
