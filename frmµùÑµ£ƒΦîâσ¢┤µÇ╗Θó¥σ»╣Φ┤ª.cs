using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm日期范围总额对账 : Form
{
	private string ErrorMsg = "";

	private AuxAccesser dbLocalHelper = null;

	private IAppCommon objAppCommon = null;

	private IDBAccesser objAccesser = null;

	private ISystemProfile objSystemProfile = null;

	private ILogInfo objLogInfo = null;

	private InsureClient ClientYB = null;

	private DataSet ZERecord = new DataSet();

	private DataSet ZEMXRecord = new DataSet();

	private IContainer components = null;

	private Button btn_ZE_Query;

	private Button btn_ZE_AcctCheck;

	private BrowGrid Grid_AcctZE;

	private TabControl tab_AcctList;

	private TabPage tab_ZE_Acct;

	private Panel panel1;

	private RmDateTime txt_ZE_EndDate;

	private RmDateTime txt_ZE_BeginDate;

	private GroupBox groupBox1;

	private Button btn_Month_AcctCheck;

	private ComboBox cmbMonth;

	private Label label7;

	private Button btnQZChalk;

	private GroupBox groupBox2;

	private BrowGrid Grid_AcctMX;

	private Button btn_MX_AcctCheck;

	private Button btn_退货异常;

	private ComboBox cmbYear;

	private TextBox label1;

	public frm日期范围总额对账(AuxAccesser dbAccesser, IAppCommon objAppCommon, InsureClient ClientYB)
	{
		InitializeComponent();
		dbLocalHelper = dbAccesser;
		this.objAppCommon = objAppCommon;
		objAccesser = objAppCommon.Accesser;
		objSystemProfile = objAppCommon.SystemProfile;
		objLogInfo = objAppCommon.LogInfo;
		this.ClientYB = ClientYB;
		((Form)this).Load += frm日期范围总额对账_Load;
		((Control)btn_ZE_Query).Click += btn_ZE_Query_Click;
		((Control)btn_ZE_AcctCheck).Click += btn_ZE_AcctCheck_Click;
		((Control)btn_Month_AcctCheck).Click += Btn_Month_AcctCheck_Click;
		((Control)btnQZChalk).Click += btnQZChalk_Click;
		((Control)btn_退货异常).Click += Btn_退货异常_Click;
		((Control)btn_MX_AcctCheck).Click += Btn_MX_AcctCheck_Click;
	}

	private void Btn_MX_AcctCheck_Click(object sender, EventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		string text = "明细对账";
		frm账号登录 frm账号登录2 = new frm账号登录();
		try
		{
			if ((int)((Form)frm账号登录2).ShowDialog() != 1)
			{
				return;
			}
		}
		finally
		{
			((IDisposable)frm账号登录2)?.Dispose();
		}
		DataRow dataRow = ((ColumnView)Grid_AcctZE.advGridView).GetDataRow(((ColumnView)Grid_AcctZE.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("未选中对账记录", "系统提示");
			return;
		}
		ClientYB.Set_insuplc_admdvs(objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
		if (!dbLocalHelper.总额对账3201全表体明细_日期范围(objLogInfo.OrgCode, txt_ZE_BeginDate.Value.ToString("yyyy-MM-dd"), txt_ZE_EndDate.Value.ToString("yyyy-MM-dd")))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		ZEMXRecord = dbLocalHelper.dsReturn.Copy();
		if (!ClientYB.医药机构费用结算对明细账_3202(dataRow, ZEMXRecord.Tables[0]))
		{
			text = text + "返回值：" + ClientYB.DB_returnValue;
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet 明细对账数据 = ClientYB.dsReturn.Copy();
		明细对账异常处理界面 明细对账异常处理界面2 = new 明细对账异常处理界面(明细对账数据, ClientYB, dbLocalHelper, objAppCommon, ZEMXRecord.Tables[0]);
		try
		{
			((Form)明细对账异常处理界面2).ShowDialog();
		}
		finally
		{
			((IDisposable)明细对账异常处理界面2)?.Dispose();
		}
	}

	private void Btn_退货异常_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		frm账号登录 frm账号登录2 = new frm账号登录();
		try
		{
			if ((int)((Form)frm账号登录2).ShowDialog() != 1)
			{
				return;
			}
		}
		finally
		{
			((IDisposable)frm账号登录2)?.Dispose();
		}
		DataRow dataRow = ((ColumnView)Grid_AcctMX.advGridView).GetDataRow(((ColumnView)Grid_AcctMX.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("没有选中要记账的单据！", "系统提示");
			return;
		}
		string billno = dataRow["BillNo"].ToString();
		if (!dbLocalHelper.退费回滚(billno))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show("已退费或已拆单退费问题处理完毕");
		}
	}

	private void Btn_Month_AcctCheck_Click(object sender, EventArgs e)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		string text = "医药机构费用结算对总账3201_按月份";
		string RetCheck = "";
		string RetCheckMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = ((ListControl)cmbYear).SelectedValue.ToString();
		string text3 = ((ListControl)cmbMonth).SelectedValue.ToString();
		string text4 = "01";
		string text5 = DateTime.DaysInMonth(int.Parse(text2), int.Parse(text3)).ToString();
		string beginDate = text2 + "-" + text3 + "-" + text4;
		string endDate = text2 + "-" + text3 + "-" + text5;
		if (int.Parse(text3) <= 9)
		{
			beginDate = text2 + "-0" + text3 + "-" + text4;
			endDate = text2 + "-0" + text3 + "-" + text5;
		}
		((ColumnView)Grid_AcctZE.advGridView).FocusedRowChanged -= Grid_AcctZE_FocusedRowChanged;
		if (!dbLocalHelper.总额对账3201_日期范围(objLogInfo.OrgCode, beginDate, endDate))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		ZERecord = dbLocalHelper.dsReturn.Copy();
		foreach (DataRow row in ZERecord.Tables[0].Rows)
		{
			if (row == null)
			{
				MessageBox.Show("当前月份无销售记录", "系统提示");
				return;
			}
			ClientYB.Set_insuplc_admdvs(objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.医药机构费用结算对总账_3201(row, ref RetCheck, ref RetCheckMsg))
			{
				text = text + "返回值：" + ClientYB.DB_returnValue;
				DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201");
				ExpoundMsg.ShowMsg("医药机构费用结算对总账3201失败：", ClientYB.ErrorMsg);
				return;
			}
			text = text + "返回值：" + ClientYB.DB_returnValue;
			string text6 = RetCheck;
			if (text6 == "0")
			{
				text6 = "对账：平";
				DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201" + text6);
				stringBuilder.AppendLine("当前月份对账【险种名称：" + row["险种名称"].ToString() + "】【清算类别名称：" + row["清算类别名称"].ToString() + "】【结算经办机构：" + row["结算经办机构"].ToString() + "】【医疗费总额：" + row["医疗费总额"].ToString() + "】【基金支付总额：" + row["基金支付总额"].ToString() + "】【个人账户支付金额：" + row["个人账户支付金额"].ToString() + "】【定点医药机构结算笔数：" + row["定点医药机构结算笔数"].ToString() + "】\r【对账结果：" + text6 + "】【提示信息：" + RetCheckMsg + "】");
			}
			else
			{
				text6 = "对账：不平";
				DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201" + text6);
				text6 = text6 + " 提示信息：" + RetCheckMsg;
				stringBuilder.AppendLine("当前月份对账【险种名称：" + row["险种名称"].ToString() + "】【清算类别名称：" + row["清算类别名称"].ToString() + "】【结算经办机构：" + row["结算经办机构"].ToString() + "】【医疗费总额：" + row["医疗费总额"].ToString() + "】【基金支付总额：" + row["基金支付总额"].ToString() + "】【个人账户支付金额：" + row["个人账户支付金额"].ToString() + "】【定点医药机构结算笔数：" + row["定点医药机构结算笔数"].ToString() + "】\r【对账结果：" + text6 + "】【提示信息：" + RetCheckMsg + "】");
			}
			if (!dbLocalHelper.按月份对账信息保存(text2, text3, row["险种名称"].ToString(), row["清算类别名称"].ToString(), row["结算经办机构"].ToString(), row["医疗费总额"].ToString(), row["基金支付总额"].ToString(), row["个人账户支付金额"].ToString(), row["定点医药机构结算笔数"].ToString(), text6, RetCheckMsg))
			{
				LogHelper.WriteLog(text + "失败", dbLocalHelper.ErrorMsg);
				return;
			}
		}
		MessageBox.Show(stringBuilder.ToString(), "对账信息");
	}

	private void frm日期范围总额对账_Load(object sender, EventArgs e)
	{
		txt_ZE_BeginDate.Value = DateTime.Now;
		txt_ZE_EndDate.Value = DateTime.Now;
		int month = DateTime.Now.Month;
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new DictionaryEntry("一月", "1"));
		arrayList.Add(new DictionaryEntry("二月", "2"));
		arrayList.Add(new DictionaryEntry("三月", "3"));
		arrayList.Add(new DictionaryEntry("四月", "4"));
		arrayList.Add(new DictionaryEntry("五月", "5"));
		arrayList.Add(new DictionaryEntry("六月", "6"));
		arrayList.Add(new DictionaryEntry("七月", "7"));
		arrayList.Add(new DictionaryEntry("八月", "8"));
		arrayList.Add(new DictionaryEntry("九月", "9"));
		arrayList.Add(new DictionaryEntry("十月", "10"));
		arrayList.Add(new DictionaryEntry("十一月", "11"));
		arrayList.Add(new DictionaryEntry("十二月", "12"));
		cmbMonth.DataSource = arrayList;
		((ListControl)cmbMonth).DisplayMember = "Key";
		((ListControl)cmbMonth).ValueMember = "Value";
		((ListControl)cmbMonth).SelectedIndex = month - 1;
		((Control)cmbMonth).Enabled = true;
		ArrayList arrayList2 = new ArrayList();
		for (int i = 25; i < 99; i++)
		{
			arrayList2.Add(new DictionaryEntry(i + "年", i.ToString()));
		}
		cmbYear.DataSource = arrayList2;
		((ListControl)cmbYear).DisplayMember = "Key";
		((ListControl)cmbYear).ValueMember = "Value";
		((ListControl)cmbYear).SelectedValue = DateTime.Now.ToString("yy");
		((Control)cmbYear).Enabled = true;
	}

	private bool BindZE()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		((Control)btn_ZE_AcctCheck).Enabled = false;
		((ColumnView)Grid_AcctZE.advGridView).FocusedRowChanged -= Grid_AcctZE_FocusedRowChanged;
		if (!dbLocalHelper.总额对账3201_日期范围(objLogInfo.OrgCode, txt_ZE_BeginDate.Value.ToString("yyyy-MM-dd"), txt_ZE_EndDate.Value.ToString("yyyy-MM-dd")))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		ZERecord = dbLocalHelper.dsReturn.Copy();
		((CollectionBase)(object)((ColumnView)Grid_AcctZE.advGridView).Columns).Clear();
		Grid_AcctZE.BoundToDataSet(ZERecord, ZERecord.Tables[0].TableName);
		Grid_AcctZE.advGridView.BestFitColumns();
		if (!((Control)Grid_AcctZE).Visible)
		{
			((Control)Grid_AcctZE).Visible = true;
		}
		((ColumnView)Grid_AcctZE.advGridView).FocusedRowChanged += Grid_AcctZE_FocusedRowChanged;
		Grid_AcctZE_FocusedRowChanged(null, null);
		((Control)btn_ZE_AcctCheck).Enabled = true;
		((Control)btn_退货异常).Enabled = true;
		((Control)btn_MX_AcctCheck).Enabled = true;
		((Control)btnQZChalk).Enabled = true;
		return true;
	}

	private void Grid_AcctZE_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
	{
		DataRow dataRow = ((ColumnView)Grid_AcctZE.advGridView).GetDataRow(((ColumnView)Grid_AcctZE.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			BindZEMX("", "", "", "");
		}
		else
		{
			BindZEMX(dataRow["险种"].ToString(), dataRow["清算类别"].ToString(), "", dataRow["结算经办机构"].ToString());
		}
	}

	private bool BindZEMX(string 险种, string 清算类别, string 清算方式, string 结算经办机构)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		((Control)Grid_AcctMX).Visible = false;
		if (!dbLocalHelper.总额对账3201表体明细_日期范围(objLogInfo.OrgCode, txt_ZE_BeginDate.Value.ToString("yyyy-MM-dd"), txt_ZE_EndDate.Value.ToString("yyyy-MM-dd"), 险种, 清算类别, 清算方式, 结算经办机构))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		ZEMXRecord = dbLocalHelper.dsReturn.Copy();
		((CollectionBase)(object)((ColumnView)Grid_AcctMX.advGridView).Columns).Clear();
		Grid_AcctMX.BoundToDataSet(ZEMXRecord, ZEMXRecord.Tables[0].TableName);
		Grid_AcctMX.advGridView.BestFitColumns();
		if (!((Control)Grid_AcctMX).Visible)
		{
			((Control)Grid_AcctMX).Visible = true;
		}
		GridUtils.HiddenCols(Grid_AcctMX.advGridView, ZEMXRecord.Tables[0], "SUBBH,BILLNO,BILLTYPE");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("记账总额,POS总额,ERP总额差异,接口总额,结算总额,接口总额与结算总额差异,接口YBK,ERPYBK,");
		stringBuilder.Append("JSYBK,接口与ERP收款YBK差异,接口与中心YBK差异,结算基金总额,结算个人账户总额,结算现金,ERP现金,接口现金");
		GridUtils.SetGridSummary(Grid_AcctMX.advGridView, ZEMXRecord.Tables[0], stringBuilder.ToString());
		return true;
	}

	private bool 总额对账3201()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		string text = "医药机构费用结算对总账3201";
		string RetCheck = "";
		string RetCheckMsg = "";
		DataRow dataRow = ((ColumnView)Grid_AcctZE.advGridView).GetDataRow(((ColumnView)Grid_AcctZE.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("未选中总额对账记录", "系统提示");
			return false;
		}
		ClientYB.Set_insuplc_admdvs(objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
		if (!ClientYB.医药机构费用结算对总账_3201(dataRow, ref RetCheck, ref RetCheckMsg))
		{
			text = text + "返回值：" + ClientYB.DB_returnValue;
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201");
			ExpoundMsg.ShowMsg("医药机构费用结算对总账3201失败：", ClientYB.ErrorMsg);
			return false;
		}
		text = text + "返回值：" + ClientYB.DB_returnValue;
		string text2 = RetCheck;
		if (text2 == "0")
		{
			text2 = "对账：平";
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201" + text2);
			DataRow[] array = ZEMXRecord.Tables[0].Select(" ERP单据状态='已结算未记账' ", "");
			if (array.Length != 0)
			{
				MessageBox.Show("当前日期范围" + text2 + "  ,但存在有【" + array.Length + "】笔已结算未记账单据，请尽快完成记账或者撤销", "系统提示");
			}
			else
			{
				MessageBox.Show("当前日期范围" + text2);
			}
		}
		else
		{
			text2 = "对账：不平";
			DBUtils.JKParaInOut(text, objAccesser, objLogInfo, objSystemProfile, "", "", ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "医药机构费用结算对总账3201" + text2);
			text2 = text2 + " 提示信息：" + RetCheckMsg;
			MessageBox.Show("当前日期范围" + text2);
		}
		return true;
	}

	private void btn_ZE_AcctCheck_Click(object sender, EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Invalid comparison between Unknown and I4
		string text = ((Control)label1).Text;
		if (!string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] < '0' || text[i] > '9')
				{
					MessageBox.Show("结算笔数：" + " 密码输入错误！".Substring(3, 5));
					return;
				}
			}
			DataRow dataRow = ((ColumnView)Grid_AcctZE.advGridView).GetDataRow(((ColumnView)Grid_AcctZE.advGridView).FocusedRowHandle);
			if (dataRow != null)
			{
				dataRow["定点医药机构结算笔数"] = text;
			}
			if ((int)MessageBox.Show(string.Concat(string.Concat(string.Concat("定点医药机构本次业务流水号".Substring(6, 2) + "确定将医保数据冲正吗？".Substring(2, 1) + "按照原单补单".Substring(0, 1) + " 确认要继续吗？".Substring(0, 1), text, " 确认要继续吗？".Substring(0, 1), "结算笔数：".Substring(2, 1)), "总额对账".Substring(2, 2), "空值，失败！".Substring(2, 1), " 是否继续费用明细？".Substring(1, 4)), " 是否继续费用明细？".Substring(9, 1)), "确认", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
			{
				return;
			}
		}
		总额对账3201();
	}

	private void btn_ZE_Query_Click(object sender, EventArgs e)
	{
		BindZE();
	}

	private void btnQZChalk_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		frm账号登录 frm账号登录2 = new frm账号登录();
		try
		{
			if ((int)((Form)frm账号登录2).ShowDialog() != 1)
			{
				return;
			}
		}
		finally
		{
			((IDisposable)frm账号登录2)?.Dispose();
		}
		DataRow dataRow = ((ColumnView)Grid_AcctMX.advGridView).GetDataRow(((ColumnView)Grid_AcctMX.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("没有选中要记账的单据！", "系统提示");
			return;
		}
		string text = dataRow["BillNo"].ToString();
		string billType = dataRow["BillType"].ToString();
		if (!dbLocalHelper.强制记账销售数据为空问题处理(text))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else if (!dbLocalHelper.QZChalk(text, billType))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show("强制记账成功！", "系统提示");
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
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Expected Obj, but got Unknown
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a31: Expected Obj, but got Unknown
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Expected Obj, but got Unknown
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Expected Obj, but got Unknown
		//IL_10b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Expected Obj, but got Unknown
		//IL_10eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Expected Obj, but got Unknown
		btn_ZE_Query = new Button();
		btn_ZE_AcctCheck = new Button();
		Grid_AcctZE = new BrowGrid();
		tab_AcctList = new TabControl();
		tab_ZE_Acct = new TabPage();
		groupBox2 = new GroupBox();
		Grid_AcctMX = new BrowGrid();
		groupBox1 = new GroupBox();
		panel1 = new Panel();
		cmbYear = new ComboBox();
		label1 = new TextBox();
		btn_退货异常 = new Button();
		btn_MX_AcctCheck = new Button();
		btnQZChalk = new Button();
		cmbMonth = new ComboBox();
		label7 = new Label();
		btn_Month_AcctCheck = new Button();
		txt_ZE_EndDate = new RmDateTime();
		txt_ZE_BeginDate = new RmDateTime();
		((Control)tab_AcctList).SuspendLayout();
		((Control)tab_ZE_Acct).SuspendLayout();
		((Control)groupBox2).SuspendLayout();
		((Control)groupBox1).SuspendLayout();
		((Control)panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)btn_ZE_Query).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_ZE_Query).Location = new Point(384, 9);
		((Control)btn_ZE_Query).Name = "btn_ZE_Query";
		((Control)btn_ZE_Query).Size = new Size(93, 23);
		((Control)btn_ZE_Query).TabIndex = 25;
		((Control)btn_ZE_Query).Text = "1-数据查询";
		((ButtonBase)btn_ZE_Query).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_ZE_Query).UseVisualStyleBackColor = true;
		((Control)btn_ZE_AcctCheck).Enabled = false;
		((Control)btn_ZE_AcctCheck).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_ZE_AcctCheck).Location = new Point(483, 9);
		((Control)btn_ZE_AcctCheck).Name = "btn_ZE_AcctCheck";
		((Control)btn_ZE_AcctCheck).Size = new Size(93, 23);
		((Control)btn_ZE_AcctCheck).TabIndex = 48;
		((Control)btn_ZE_AcctCheck).Text = "2-总额对账";
		((ButtonBase)btn_ZE_AcctCheck).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_ZE_AcctCheck).UseVisualStyleBackColor = true;
		((ControlBase)Grid_AcctZE).CtrlObject = null;
		((Control)Grid_AcctZE).Dock = (DockStyle)5;
		((ControlBase)Grid_AcctZE).FacadeURL = "";
		Grid_AcctZE.IsAllowSelected = false;
		Grid_AcctZE.IsUseColumnColor = false;
		Grid_AcctZE.KeyField = "";
		((ControlBase)Grid_AcctZE).LinkType = (emLinkType)0;
		((Control)Grid_AcctZE).Location = new Point(3, 17);
		((Control)Grid_AcctZE).Margin = new Padding(2);
		((Control)Grid_AcctZE).Name = "Grid_AcctZE";
		((ControlBase)Grid_AcctZE).NetInfo = "";
		((ControlBase)Grid_AcctZE).RemoteDataType = "";
		((ControlBase)Grid_AcctZE).RemoteUserGuid = "";
		Grid_AcctZE.ShowCaption = false;
		((Control)Grid_AcctZE).Size = new Size(1241, 184);
		((ControlBase)Grid_AcctZE).SysDate = new DateTime(0L);
		((Control)Grid_AcctZE).TabIndex = 86;
		Grid_AcctZE.TipCaption = "";
		((Control)Grid_AcctZE).Visible = false;
		((Control)tab_AcctList).Controls.Add((Control)(object)tab_ZE_Acct);
		((Control)tab_AcctList).Dock = (DockStyle)5;
		((Control)tab_AcctList).Location = new Point(0, 0);
		((Control)tab_AcctList).Name = "tab_AcctList";
		tab_AcctList.SelectedIndex = 0;
		((Control)tab_AcctList).Size = new Size(1261, 590);
		((Control)tab_AcctList).TabIndex = 87;
		((Control)tab_ZE_Acct).Controls.Add((Control)(object)groupBox2);
		((Control)tab_ZE_Acct).Controls.Add((Control)(object)groupBox1);
		((Control)tab_ZE_Acct).Controls.Add((Control)(object)panel1);
		tab_ZE_Acct.Location = new Point(4, 22);
		((Control)tab_ZE_Acct).Name = "tab_ZE_Acct";
		((Control)tab_ZE_Acct).Padding = new Padding(3);
		((Control)tab_ZE_Acct).Size = new Size(1253, 564);
		tab_ZE_Acct.TabIndex = 0;
		((Control)tab_ZE_Acct).Text = "总额对账";
		tab_ZE_Acct.UseVisualStyleBackColor = true;
		((Control)groupBox2).Controls.Add((Control)(object)Grid_AcctMX);
		((Control)groupBox2).Dock = (DockStyle)5;
		((Control)groupBox2).Location = new Point(3, 251);
		((Control)groupBox2).Name = "groupBox2";
		((Control)groupBox2).Size = new Size(1247, 310);
		((Control)groupBox2).TabIndex = 89;
		groupBox2.TabStop = false;
		((Control)groupBox2).Text = "销售明细数";
		((ControlBase)Grid_AcctMX).CtrlObject = null;
		((Control)Grid_AcctMX).Dock = (DockStyle)5;
		((ControlBase)Grid_AcctMX).FacadeURL = "";
		Grid_AcctMX.IsAllowSelected = false;
		Grid_AcctMX.IsUseColumnColor = false;
		Grid_AcctMX.KeyField = "";
		((ControlBase)Grid_AcctMX).LinkType = (emLinkType)0;
		((Control)Grid_AcctMX).Location = new Point(3, 17);
		((Control)Grid_AcctMX).Margin = new Padding(2);
		((Control)Grid_AcctMX).Name = "Grid_AcctMX";
		((ControlBase)Grid_AcctMX).NetInfo = "";
		((ControlBase)Grid_AcctMX).RemoteDataType = "";
		((ControlBase)Grid_AcctMX).RemoteUserGuid = "";
		Grid_AcctMX.ShowCaption = false;
		((Control)Grid_AcctMX).Size = new Size(1241, 290);
		((ControlBase)Grid_AcctMX).SysDate = new DateTime(0L);
		((Control)Grid_AcctMX).TabIndex = 84;
		Grid_AcctMX.TipCaption = "";
		((Control)Grid_AcctMX).Visible = false;
		((Control)groupBox1).Controls.Add((Control)(object)Grid_AcctZE);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Location = new Point(3, 47);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1247, 204);
		((Control)groupBox1).TabIndex = 87;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "汇总数";
		((Control)panel1).Controls.Add((Control)(object)cmbYear);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Controls.Add((Control)(object)btn_退货异常);
		((Control)panel1).Controls.Add((Control)(object)btn_MX_AcctCheck);
		((Control)panel1).Controls.Add((Control)(object)btnQZChalk);
		((Control)panel1).Controls.Add((Control)(object)btn_ZE_AcctCheck);
		((Control)panel1).Controls.Add((Control)(object)cmbMonth);
		((Control)panel1).Controls.Add((Control)(object)label7);
		((Control)panel1).Controls.Add((Control)(object)btn_Month_AcctCheck);
		((Control)panel1).Controls.Add((Control)(object)txt_ZE_EndDate);
		((Control)panel1).Controls.Add((Control)(object)txt_ZE_BeginDate);
		((Control)panel1).Controls.Add((Control)(object)btn_ZE_Query);
		((Control)panel1).Dock = (DockStyle)1;
		((Control)panel1).Location = new Point(3, 3);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(1247, 70);
		((Control)panel1).TabIndex = 0;
		((Control)cmbYear).Enabled = false;
		((ListControl)cmbYear).FormattingEnabled = true;
		((Control)cmbYear).Location = new Point(930, 11);
		((Control)cmbYear).Name = "cmbYear";
		((Control)cmbYear).Size = new Size(63, 20);
		((Control)cmbYear).TabIndex = 98;
		((Control)label1).Location = new Point(90, 44);
		((Control)label1).Name = "box_结算笔数";
		((Control)label1).Size = new Size(100, 21);
		((Control)label1).TabIndex = 97;
		((Control)label1).Text = "";
		((Control)btn_退货异常).Enabled = false;
		((Control)btn_退货异常).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_退货异常).Location = new Point(778, 9);
		((Control)btn_退货异常).Name = "btn_退货异常";
		((Control)btn_退货异常).Size = new Size(114, 23);
		((Control)btn_退货异常).TabIndex = 96;
		((Control)btn_退货异常).Text = "5-退货异常处理";
		((ButtonBase)btn_退货异常).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_退货异常).UseVisualStyleBackColor = true;
		((Control)btn_MX_AcctCheck).Enabled = false;
		((Control)btn_MX_AcctCheck).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_MX_AcctCheck).Location = new Point(680, 9);
		((Control)btn_MX_AcctCheck).Name = "btn_MX_AcctCheck";
		((Control)btn_MX_AcctCheck).Size = new Size(92, 23);
		((Control)btn_MX_AcctCheck).TabIndex = 95;
		((Control)btn_MX_AcctCheck).Text = "4-明细对账";
		((ButtonBase)btn_MX_AcctCheck).TextAlign = (ContentAlignment)64;
		((ButtonBase)btn_MX_AcctCheck).UseVisualStyleBackColor = true;
		((Control)btnQZChalk).Enabled = false;
		((Control)btnQZChalk).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btnQZChalk).Location = new Point(582, 9);
		((Control)btnQZChalk).Name = "btnQZChalk";
		((Control)btnQZChalk).Size = new Size(92, 23);
		((Control)btnQZChalk).TabIndex = 94;
		((Control)btnQZChalk).Text = "3-强制记账";
		((ButtonBase)btnQZChalk).TextAlign = (ContentAlignment)16;
		((ButtonBase)btnQZChalk).UseVisualStyleBackColor = true;
		((Control)cmbMonth).Enabled = false;
		((ListControl)cmbMonth).FormattingEnabled = true;
		((Control)cmbMonth).Location = new Point(1036, 12);
		((Control)cmbMonth).Name = "cmbMonth";
		((Control)cmbMonth).Size = new Size(52, 20);
		((Control)cmbMonth).TabIndex = 93;
		((Control)label7).Location = new Point(999, 10);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(36, 23);
		((Control)label7).TabIndex = 92;
		((Control)label7).Text = "月份:";
		label7.TextAlign = (ContentAlignment)16;
		((Control)btn_Month_AcctCheck).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_Month_AcctCheck).ForeColor = Color.Red;
		((Control)btn_Month_AcctCheck).Location = new Point(1104, 10);
		((Control)btn_Month_AcctCheck).Name = "btn_Month_AcctCheck";
		((Control)btn_Month_AcctCheck).Size = new Size(138, 23);
		((Control)btn_Month_AcctCheck).TabIndex = 67;
		((Control)btn_Month_AcctCheck).Text = "6-按月份总额对账";
		((ButtonBase)btn_Month_AcctCheck).UseVisualStyleBackColor = true;
		txt_ZE_EndDate.AimField = "";
		txt_ZE_EndDate.Caption = "结束日期:";
		txt_ZE_EndDate.CaptionWidth = 60;
		((ControlBase)txt_ZE_EndDate).CtrlObject = null;
		txt_ZE_EndDate.DefaultValue = "";
		((ControlBase)txt_ZE_EndDate).FacadeURL = "";
		txt_ZE_EndDate.FieldName = "";
		txt_ZE_EndDate.IsMust = false;
		((ControlBase)txt_ZE_EndDate).LinkType = (emLinkType)0;
		((Control)txt_ZE_EndDate).Location = new Point(197, 11);
		txt_ZE_EndDate.MaxValue = "0001-01-01 00:00";
		txt_ZE_EndDate.MinValue = "0001-01-01 00:00";
		((Control)txt_ZE_EndDate).Name = "txt_ZE_EndDate";
		((ControlBase)txt_ZE_EndDate).NetInfo = "";
		txt_ZE_EndDate.Relation = "";
		((ControlBase)txt_ZE_EndDate).RemoteDataType = "";
		((ControlBase)txt_ZE_EndDate).RemoteUserGuid = "";
		((Control)txt_ZE_EndDate).Size = new Size(181, 20);
		((ControlBase)txt_ZE_EndDate).SysDate = new DateTime(0L);
		((Control)txt_ZE_EndDate).TabIndex = 66;
		txt_ZE_EndDate.TextBoxEnabled = true;
		txt_ZE_EndDate.UpdateReadOnly = "";
		txt_ZE_EndDate.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		txt_ZE_BeginDate.AimField = "";
		txt_ZE_BeginDate.Caption = "起始日期:";
		txt_ZE_BeginDate.CaptionWidth = 60;
		((ControlBase)txt_ZE_BeginDate).CtrlObject = null;
		txt_ZE_BeginDate.DefaultValue = "";
		((ControlBase)txt_ZE_BeginDate).FacadeURL = "";
		txt_ZE_BeginDate.FieldName = "";
		txt_ZE_BeginDate.IsMust = false;
		((ControlBase)txt_ZE_BeginDate).LinkType = (emLinkType)0;
		((Control)txt_ZE_BeginDate).Location = new Point(10, 11);
		txt_ZE_BeginDate.MaxValue = "0001-01-01 00:00";
		txt_ZE_BeginDate.MinValue = "0001-01-01 00:00";
		((Control)txt_ZE_BeginDate).Name = "txt_ZE_BeginDate";
		((ControlBase)txt_ZE_BeginDate).NetInfo = "";
		txt_ZE_BeginDate.Relation = "";
		((ControlBase)txt_ZE_BeginDate).RemoteDataType = "";
		((ControlBase)txt_ZE_BeginDate).RemoteUserGuid = "";
		((Control)txt_ZE_BeginDate).Size = new Size(181, 20);
		((ControlBase)txt_ZE_BeginDate).SysDate = new DateTime(0L);
		((Control)txt_ZE_BeginDate).TabIndex = 65;
		txt_ZE_BeginDate.TextBoxEnabled = true;
		txt_ZE_BeginDate.UpdateReadOnly = "";
		txt_ZE_BeginDate.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1261, 590);
		((Control)this).Controls.Add((Control)(object)tab_AcctList);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm日期范围总额对账";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "日期范围总额对账";
		((Control)tab_AcctList).ResumeLayout(false);
		((Control)tab_ZE_Acct).ResumeLayout(false);
		((Control)groupBox2).ResumeLayout(false);
		((Control)groupBox1).ResumeLayout(false);
		((Control)panel1).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)panel1).Controls.Add((Control)new Label
		{
			AutoSize = true,
			Location = new Point(895, 10),
			Text = "年份:"
		});
		((Control)panel1).Controls.Add((Control)new Label
		{
			AutoSize = true,
			Location = new Point(10, 45),
			Text = "结算笔数："
		});
	}
}
