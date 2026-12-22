using System;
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

public class 明细对账异常处理界面 : Form
{
	private IAppCommon objAppCommon = null;

	private AuxAccesser dbLocalHelper = null;

	private ISystemProfile objSystemProfile = null;

	private InsureClient ClientYB = null;

	private DataSet 明细对账数据 = new DataSet();

	private DataTable 明细对账不平数据 = new DataTable();

	private DataTable 本地数据 = new DataTable();

	private DataSet DS_Data5203 = new DataSet();

	private DataSet DS_Data5204 = new DataSet();

	private DataSet DS_DataBalance = new DataSet();

	private DataSet DS_DataExp = new DataSet();

	private string 就医地区划 = "";

	private string 参保地区划 = "";

	private string 人员编号 = "";

	private string 单据编号 = "";

	private string 单据类型 = "";

	private string 原单流水号 = "";

	private string 就诊ID = "";

	private string 结算ID = "";

	private string 门店编号 = "";

	private string 操作员编码 = "";

	private string 结算时间 = "";

	private string 费用明细流水号 = "";

	private string 费用明细流水号_原单流水号 = "";

	private IContainer components = null;

	private Panel panel1;

	private Button but_退出;

	private Button but_导出;

	private Button but_异地数据冲正;

	private Button but_按照原单补单;

	private GroupBox groupBox1;

	private BrowGrid browGridMain;

	private GroupBox groupBox2;

	private BrowGrid browGridMain_不平;

	private Button but_本地数据冲正;

	private Button but_按照医保补单;

	private Label label1;

	private TextBox txt_报文;

	private Button but_医保补单数据回滚;

	public 明细对账异常处理界面(DataSet 明细对账数据, InsureClient ClientYB, AuxAccesser dbLocalHelper, IAppCommon objAppCommon, DataTable 本地数据)
	{
		InitializeComponent();
		this.dbLocalHelper = dbLocalHelper;
		this.ClientYB = ClientYB;
		this.objAppCommon = objAppCommon;
		objSystemProfile = objAppCommon.SystemProfile;
		this.明细对账数据 = 明细对账数据;
		this.本地数据 = 本地数据;
		((Form)this).Load += 明细对账冲正界面_Load;
	}

	private void 明细对账冲正界面_Load(object sender, EventArgs e)
	{
		((Control)but_导出).Click += But_导出_Click;
		((Control)but_退出).Click += But_退出_Click;
		((Control)but_异地数据冲正).Click += But_异常数据冲正_Click;
		((Control)but_按照原单补单).Click += But_按照原单补单_Click;
		((Control)but_本地数据冲正).Click += But_本地数据冲正_Click;
		((Control)but_按照医保补单).Click += But_按照医保补单_Click;
		((Control)but_医保补单数据回滚).Click += But_医保补单数据回滚_Click;
		browGridMain.BoundToDataSet(明细对账数据, 明细对账数据.Tables[0].TableName);
		browGridMain.advGridView.BestFitColumns();
		明细对账不平数据 = 明细对账数据.Tables[0].Copy();
		明细对账不平数据.Clear();
		string text = "结算ID NOT IN(";
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DataRow row2 in 本地数据.Rows)
		{
			stringBuilder.Append("'" + row2["结算ID"].ToString() + "',");
		}
		text = text + stringBuilder.ToString() + "' ')";
		DataRow[] array = 明细对账数据.Tables[0].Select(text);
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			明细对账不平数据.ImportRow(row);
		}
		browGridMain_不平.BoundToDataTable(明细对账不平数据);
		browGridMain_不平.advGridView.BestFitColumns();
		门店编号 = objAppCommon.LogInfo.OrgCode;
		操作员编码 = objAppCommon.LogInfo.UserRealGuid;
	}

	private void But_多刷单据退费并补单_Click(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		string text = "补单结算数据";
		try
		{
			DataRow dataRow = ((ColumnView)browGridMain_不平.advGridView).GetDataRow(((ColumnView)browGridMain_不平.advGridView).FocusedRowHandle);
			if (dataRow == null)
			{
				MessageBox.Show("请选择需要补全的数据！", "系统提示");
				return;
			}
			if (!dbLocalHelper.查询参保地信息_预结算(dataRow["人员编号"].ToString()))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			DataSet dataSet = dbLocalHelper.dsReturn.Copy();
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				MessageBox.Show("未获取【" + dataRow["人员编号"].ToString() + "】参保地信息", "系统提示");
				return;
			}
			就医地区划 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			参保地区划 = dataSet.Tables[0].Rows[0]["INSUPLC_ADMDVS"].ToString();
			人员编号 = dataRow["人员编号"].ToString();
			就诊ID = dataRow["就诊ID"].ToString();
			结算ID = dataRow["结算ID"].ToString();
			LogHelper.WriteLog("执行补单任务详细信息", "【人员编号：" + 人员编号 + "】【参保地区划：" + 参保地区划 + "】【就诊ID：" + 就诊ID + "【结算ID：" + 结算ID);
			ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
			{
				MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息" + ClientYB.ErrorMsg);
				return;
			}
			DS_Data5203 = ClientYB.dsReturn.Copy();
			if (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) < 0m)
			{
				单据类型 = "7";
			}
			else
			{
				单据类型 = "5";
			}
			单据编号 = "YB_" + 结算ID;
			if (!ClientYB.费用明细查询_5204(人员编号, 就诊ID, 结算ID))
			{
				MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算明细信息" + ClientYB.ErrorMsg);
			}
			else
			{
				DS_Data5204 = ClientYB.dsReturn.Copy();
				if (!补单计划_医保() && !dbLocalHelper.更新医保数据回滚(单据编号, 单据类型))
				{
					MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text, " 异常：" + ex.Message);
		}
	}

	private void But_医保补单数据回滚_Click(object sender, EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		string text = "医保补单数据回滚";
		try
		{
			DataRow dataRow = ((ColumnView)browGridMain.advGridView).GetDataRow(((ColumnView)browGridMain.advGridView).FocusedRowHandle);
			if (dataRow == null)
			{
				MessageBox.Show("请选择需要补全的数据！", "系统提示");
				return;
			}
			if (!dbLocalHelper.查询参保地信息_预结算(dataRow["人员编号"].ToString()))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			DataSet dataSet = dbLocalHelper.dsReturn.Copy();
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				MessageBox.Show("未获取【" + dataRow["人员编号"].ToString() + "】参保地信息", "系统提示");
				return;
			}
			就医地区划 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			参保地区划 = dataSet.Tables[0].Rows[0]["INSUPLC_ADMDVS"].ToString();
			人员编号 = dataRow["人员编号"].ToString();
			就诊ID = dataRow["就诊ID"].ToString();
			结算ID = dataRow["结算ID"].ToString();
			LogHelper.WriteLog("执行补单任务详细信息", "【人员编号：" + 人员编号 + "】【参保地区划：" + 参保地区划 + "】【就诊ID：" + 就诊ID + "【结算ID：" + 结算ID);
			ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
			{
				MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息" + ClientYB.ErrorMsg);
				return;
			}
			DS_Data5203 = ClientYB.dsReturn.Copy();
			if (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) < 0m)
			{
				单据类型 = "7";
			}
			else
			{
				单据类型 = "5";
			}
			单据编号 = "YB_" + 结算ID;
			if (!dbLocalHelper.更新医保数据回滚(单据编号, 单据类型))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			}
			else
			{
				MessageBox.Show("【流水号:" + 单据编号 + "】回滚完成", "系统提示");
			}
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text, " 异常：" + ex.Message);
		}
	}

	private void But_按照医保补单_Click(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		string text = "按照原单补单";
		try
		{
			DataRow dataRow = ((ColumnView)browGridMain_不平.advGridView).GetDataRow(((ColumnView)browGridMain_不平.advGridView).FocusedRowHandle);
			if (dataRow == null)
			{
				MessageBox.Show("请选择需要补全的数据！", "系统提示");
				return;
			}
			if (!dbLocalHelper.查询参保地信息_预结算(dataRow["人员编号"].ToString()))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			DataSet dataSet = dbLocalHelper.dsReturn.Copy();
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				MessageBox.Show("未获取【" + dataRow["人员编号"].ToString() + "】参保地信息", "系统提示");
				return;
			}
			就医地区划 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			参保地区划 = dataSet.Tables[0].Rows[0]["INSUPLC_ADMDVS"].ToString();
			人员编号 = dataRow["人员编号"].ToString();
			就诊ID = dataRow["就诊ID"].ToString();
			结算ID = dataRow["结算ID"].ToString();
			LogHelper.WriteLog("执行补单任务详细信息", "【人员编号：" + 人员编号 + "】【参保地区划：" + 参保地区划 + "】【就诊ID：" + 就诊ID + "【结算ID：" + 结算ID);
			ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
			{
				MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息" + ClientYB.ErrorMsg);
				return;
			}
			DS_Data5203 = ClientYB.dsReturn.Copy();
			if (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) < 0m)
			{
				单据类型 = "7";
			}
			else
			{
				单据类型 = "5";
			}
			单据编号 = "YB_" + 结算ID;
			if (!ClientYB.费用明细查询_5204(人员编号, 就诊ID, 结算ID))
			{
				MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算明细信息" + ClientYB.ErrorMsg);
				return;
			}
			DS_Data5204 = ClientYB.dsReturn.Copy();
			if (!补单计划_医保())
			{
				if (!dbLocalHelper.更新医保数据回滚(单据编号, 单据类型))
				{
					MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				}
			}
			else
			{
				MessageBox.Show("【流水号:" + 单据编号 + "】医保补单完毕，请返回对账界面进行对账业务操作！", "系统提示");
			}
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text, " 异常：" + ex.Message);
		}
	}

	private void But_按照原单补单_Click(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		string text = "按照原单补单";
		try
		{
			DataRow dataRow = ((ColumnView)browGridMain_不平.advGridView).GetDataRow(((ColumnView)browGridMain_不平.advGridView).FocusedRowHandle);
			if (dataRow == null)
			{
				MessageBox.Show("请选择需要补全的数据！", "系统提示");
				return;
			}
			就医地区划 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			参保地区划 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			人员编号 = dataRow["人员编号"].ToString();
			就诊ID = dataRow["就诊ID"].ToString();
			结算ID = dataRow["结算ID"].ToString();
			LogHelper.WriteLog("执行补单任务详细信息", "【人员编号：" + 人员编号 + "】【参保地区划：" + 参保地区划 + "】【就诊ID：" + 就诊ID + "【结算ID：" + 结算ID);
			ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
			{
				MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息" + ClientYB.ErrorMsg);
				return;
			}
			DS_Data5203 = ClientYB.dsReturn.Copy();
			if (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) < 0m)
			{
				单据类型 = "7";
			}
			else
			{
				单据类型 = "5";
			}
			单据编号 = "YB_" + 结算ID;
			int num = 0;
			if (!ClientYB.费用明细查询_5204(人员编号, 就诊ID, 结算ID))
			{
				if (ClientYB.ErrorMsg.Contains("接口返回信息包含交易输出节点：output空值！"))
				{
					MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算明细信息" + ClientYB.ErrorMsg);
				}
				return;
			}
			if (num == 0)
			{
				DS_Data5204 = ClientYB.dsReturn.Copy();
				费用明细流水号 = DS_Data5204.Tables[0].Rows[0]["费用明细流水号"].ToString();
				费用明细流水号_原单流水号 = "";
				单据编号 = 费用明细流水号.Substring(0, 费用明细流水号.Length - 3);
			}
			DS_Data5204 = ClientYB.dsReturn.Copy();
			if (!补单计划_医保())
			{
				if (!dbLocalHelper.更新医保数据回滚(单据编号, 单据类型))
				{
					MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				}
			}
			else if (!补单计划_POS_NEW())
			{
				if (!dbLocalHelper.更新医保数据回滚(单据编号, 单据类型))
				{
					MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				}
			}
			else if (强制记账())
			{
			}
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text, " 异常：" + ex.Message);
		}
	}

	public bool 补单计划_医保()
	{
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		string 医保类型 = "YBKGDSSZ";
		string 结算类型 = "结算";
		string 范围内金额 = DS_Data5203.Tables[0].Rows[0]["符合政策范围金额"].ToString();
		string 统筹金额 = DS_Data5203.Tables[0].Rows[0]["基金支付总额"].ToString();
		string 刷卡金额 = (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) - decimal.Parse(DS_Data5203.Tables[0].Rows[0]["现金支付金额"].ToString())).ToString();
		string 日期 = DateTime.Parse(DS_Data5203.Tables[0].Rows[0]["结算时间"].ToString()).ToString("yyyy-MM-dd");
		string text = DateTime.Parse(DS_Data5203.Tables[0].Rows[0]["结算时间"].ToString()).ToString("HH:mm:ss");
		string 总金额 = DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString();
		string 红冲标志 = ((单据类型 == "5") ? "0" : "7");
		string 销售流水号 = 单据编号.Replace("_TH", "");
		if (!dbLocalHelper.生成ybmedcombalance数据(医保类型, 门店编号, 单据编号, 结算ID, 单据类型, 结算类型, 总金额, 范围内金额, 统筹金额, 刷卡金额, 红冲标志, 日期, 销售流水号, 就诊ID, 结算ID))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		DS_DataBalance = dbLocalHelper.dsReturn.Copy();
		string 险种 = DS_Data5203.Tables[0].Rows[0]["险种类型"].ToString();
		string text2 = DS_Data5203.Tables[0].Rows[0]["清算经办机构"].ToString();
		if (string.IsNullOrEmpty(text2))
		{
			text2 = 就医地区划;
		}
		string text3 = DS_Data5203.Tables[0].Rows[0]["人员编号"].ToString();
		if (text3 == "")
		{
			text3 = 人员编号;
		}
		string text4 = DS_Data5203.Tables[0].Rows[0]["清算类别"].ToString();
		string text5 = DS_Data5203.Tables[0].Rows[0]["清算方式"].ToString();
		if (string.IsNullOrEmpty(text5))
		{
			text5 = "1";
		}
		if (string.IsNullOrEmpty(text4))
		{
			text4 = "41";
		}
		string 基金支付总额 = DS_Data5203.Tables[0].Rows[0]["基金支付总额"].ToString();
		if (!dbLocalHelper.生成ybmedgds_exp数据(DS_Data5203.Tables[0], 门店编号, 单据类型, 销售流水号, 单据编号, 结算ID, 险种, text2, text3, text4, text5, 基金支付总额))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		DS_DataExp = dbLocalHelper.dsReturn.Copy();
		return true;
	}

	public bool 补单计划_POS_NEW()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		string text = DateTime.Parse(DS_Data5203.Tables[0].Rows[0]["结算时间"].ToString()).ToString("yyyy-MM-dd");
		if (!dbLocalHelper.获取异常单流水号(单据编号, text, 门店编号, 费用明细流水号_原单流水号))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		DataSet dataSet = dbLocalHelper.dsReturn.Copy();
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			原单流水号 = dataSet.Tables[0].Rows[0]["BILLNO"].ToString();
			int 检测结果 = 0;
			if (!dbLocalHelper.检测原单是否存在并关联保刷卡记录(原单流水号, 单据编号, ref 检测结果))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return false;
			}
			switch (检测结果)
			{
			case 1:
				MessageBox.Show("原单记录已记账，请联系管理员排查！", "系统提示");
				return false;
			case 2:
				MessageBox.Show("【" + 单据编号 + "】结算记录不存在，请联系管理员排查！", "系统提示");
				return false;
			case 3:
				MessageBox.Show("【" + 原单流水号 + "】销售记录不存在，不允许记账，请联系管理员排查！", "系统提示");
				return false;
			case 4:
				MessageBox.Show("【" + 原单流水号 + "】销售明细记录不存在，不允许记账，请联系管理员排查！", "系统提示");
				return false;
			default:
				单据编号 = 原单流水号;
				return true;
			}
		}
		MessageBox.Show("根据结算记录未获取到原单信息，请联系技术人员排查！", "系统提示");
		return false;
	}

	public bool 强制记账()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!dbLocalHelper.更新补单存储过程(门店编号, 单据编号, 结算ID))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbLocalHelper.QZChalk(单据编号, 单据类型))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		MessageBox.Show("【流水号:" + 单据编号 + "】医保补单记账，请返回对账界面进行对账业务操作！", "系统提示");
		return true;
	}

	private void But_异常数据冲正_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)browGridMain_不平.advGridView).GetDataRow(((ColumnView)browGridMain_不平.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("请选择需要冲正的数据！", "系统提示");
			return;
		}
		if (!dbLocalHelper.查询参保地信息_预结算(dataRow["人员编号"].ToString()))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = dbLocalHelper.dsReturn.Copy();
		if (dataSet.Tables.Count > 0)
		{
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				MessageBox.Show("未获取【" + dataRow["人员编号"].ToString() + "】参保地信息", "系统提示");
			}
			return;
		}
		就医地区划 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
		参保地区划 = dataSet.Tables[0].Rows[0]["INSUPLC_ADMDVS"].ToString();
		人员编号 = dataRow["人员编号"].ToString();
		就诊ID = dataRow["就诊ID"].ToString();
		结算ID = dataRow["结算ID"].ToString();
		ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
		if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
		{
			MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息,请核验是否为异地");
		}
		else
		{
			DS_Data5203 = ClientYB.dsReturn.Copy();
			if ((int)MessageBox.Show("确定将医保数据冲正吗？", "系统提示", (MessageBoxButtons)4) != 7)
			{
				记录冲正();
				MessageBox.Show("冲正成功");
			}
		}
	}

	private void But_本地数据冲正_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)browGridMain_不平.advGridView).GetDataRow(((ColumnView)browGridMain_不平.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("请选择需要冲正的数据！", "系统提示");
			return;
		}
		人员编号 = dataRow["人员编号"].ToString();
		就诊ID = dataRow["就诊ID"].ToString();
		结算ID = dataRow["结算ID"].ToString();
		if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
		{
			MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息,请核验是否为异地");
			return;
		}
		DS_Data5203 = ClientYB.dsReturn.Copy();
		if ((int)MessageBox.Show("确定将医保数据冲正吗？", "系统提示", (MessageBoxButtons)4) != 7)
		{
			string text = "";
			if (DS_Data5203.Tables[0].Rows[0]["医药机构结算ID"].ToString() != "")
			{
				text = DS_Data5203.Tables[0].Rows[0]["医药机构结算ID"].ToString();
			}
			else
			{
				text = ((!(((Control)txt_报文).Text == "")) ? ((Control)txt_报文).Text : dataRow["发送方报文ID"].ToString());
			}
			string text2 = "2102";
			if (double.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) <= 0.0)
			{
				text2 = "2103";
			}
			string text3 = "冲正交易【" + 人员编号 + "】原报文MsgID【" + text + "】原交易号码【" + text2 + "】-冲正交易";
			LogHelper.WriteLog(text3, "开始");
			if (!ClientYB.冲正交易_2601(人员编号, text, text2))
			{
				LogHelper.WriteLog(text3, text3 + ClientYB.ErrorMsg);
				DBUtils.JKParaInOut(text3, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, text + "," + text2, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text3 + "失败");
				MessageBox.Show("单据冲正失败：" + ClientYB.ErrorMsg);
			}
			else if (!dbLocalHelper.修改ybmedcombalance_作废流水号(单据编号.Replace("_TH", ""), 单据类型))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			}
			else
			{
				MessageBox.Show("【流水号:" + 单据编号 + "】单据冲正成功，请返回对账界面进行对账业务操作", "系统提示");
			}
		}
	}

	public void 记录冲正()
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		string text = DS_Data5203.Tables[0].Rows[0]["医药机构结算ID"].ToString();
		string text2 = ((单据类型 == "5") ? "2102" : "2103");
		string text3 = "冲正交易【" + 人员编号 + "】原报文MsgID【" + text + "】原交易号码【" + text2 + "】-冲正交易";
		LogHelper.WriteLog(text3, "开始");
		ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, objAppCommon.SystemProfile.ListKey["GDSSZAppKey"], objAppCommon.SystemProfile.ListKey["GDSSZAppKeyName"]);
		if (!ClientYB.冲正交易_2601(人员编号, text, text2))
		{
			LogHelper.WriteLog(text3, text3 + ClientYB.ErrorMsg);
			DBUtils.JKParaInOut(text3, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, text + "," + text2, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text3 + "失败");
			MessageBox.Show("单据冲正失败：" + ClientYB.ErrorMsg);
		}
		else if (!dbLocalHelper.修改ybmedcombalance_作废流水号(单据编号.Replace("_TH", ""), 单据类型))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show("【流水号:" + 单据编号 + "】单据冲正成功，请返回对账界面进行对账业务操作", "系统提示");
		}
	}

	private void But_退出_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void But_导出_Click(object sender, EventArgs e)
	{
		GridUtils.ExportGrid(browGridMain.advGridView);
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
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected Obj, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Expected Obj, but got Unknown
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Expected Obj, but got Unknown
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		panel1 = new Panel();
		but_医保补单数据回滚 = new Button();
		but_按照医保补单 = new Button();
		label1 = new Label();
		txt_报文 = new TextBox();
		but_本地数据冲正 = new Button();
		but_异地数据冲正 = new Button();
		but_按照原单补单 = new Button();
		but_退出 = new Button();
		but_导出 = new Button();
		groupBox1 = new GroupBox();
		browGridMain = new BrowGrid();
		groupBox2 = new GroupBox();
		browGridMain_不平 = new BrowGrid();
		((Control)panel1).SuspendLayout();
		((Control)groupBox1).SuspendLayout();
		((Control)groupBox2).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)panel1).Controls.Add((Control)(object)but_医保补单数据回滚);
		((Control)panel1).Controls.Add((Control)(object)but_按照医保补单);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Controls.Add((Control)(object)txt_报文);
		((Control)panel1).Controls.Add((Control)(object)but_本地数据冲正);
		((Control)panel1).Controls.Add((Control)(object)but_异地数据冲正);
		((Control)panel1).Controls.Add((Control)(object)but_按照原单补单);
		((Control)panel1).Controls.Add((Control)(object)but_退出);
		((Control)panel1).Controls.Add((Control)(object)but_导出);
		((Control)panel1).Dock = (DockStyle)2;
		((Control)panel1).Location = new Point(0, 510);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(1089, 45);
		((Control)panel1).TabIndex = 0;
		((Control)but_医保补单数据回滚).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)but_医保补单数据回滚).ForeColor = Color.Red;
		((Control)but_医保补单数据回滚).Location = new Point(788, 12);
		((Control)but_医保补单数据回滚).Name = "but_医保补单数据回滚";
		((Control)but_医保补单数据回滚).Size = new Size(137, 23);
		((Control)but_医保补单数据回滚).TabIndex = 11;
		((Control)but_医保补单数据回滚).Text = "5-医保补单数据回滚";
		((ButtonBase)but_医保补单数据回滚).UseVisualStyleBackColor = true;
		((Control)but_按照医保补单).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)but_按照医保补单).ForeColor = Color.Red;
		((Control)but_按照医保补单).Location = new Point(442, 12);
		((Control)but_按照医保补单).Name = "but_按照医保补单";
		((Control)but_按照医保补单).Size = new Size(109, 23);
		((Control)but_按照医保补单).TabIndex = 10;
		((Control)but_按照医保补单).Text = "2-按照医保补单";
		((ButtonBase)but_按照医保补单).UseVisualStyleBackColor = true;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(168, 17);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(47, 12);
		((Control)label1).TabIndex = 9;
		((Control)label1).Text = "报文ID:";
		((Control)txt_报文).Location = new Point(219, 13);
		((Control)txt_报文).Name = "txt_报文";
		((Control)txt_报文).Size = new Size(100, 21);
		((Control)txt_报文).TabIndex = 8;
		((Control)but_本地数据冲正).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)but_本地数据冲正).ForeColor = Color.Red;
		((Control)but_本地数据冲正).Location = new Point(673, 12);
		((Control)but_本地数据冲正).Name = "but_本地数据冲正";
		((Control)but_本地数据冲正).Size = new Size(109, 23);
		((Control)but_本地数据冲正).TabIndex = 7;
		((Control)but_本地数据冲正).Text = "4-本地数据冲正";
		((ButtonBase)but_本地数据冲正).UseVisualStyleBackColor = true;
		((Control)but_异地数据冲正).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)but_异地数据冲正).ForeColor = Color.Red;
		((Control)but_异地数据冲正).Location = new Point(557, 12);
		((Control)but_异地数据冲正).Name = "but_异地数据冲正";
		((Control)but_异地数据冲正).Size = new Size(109, 23);
		((Control)but_异地数据冲正).TabIndex = 6;
		((Control)but_异地数据冲正).Text = "3-异地数据冲正";
		((ButtonBase)but_异地数据冲正).UseVisualStyleBackColor = true;
		((Control)but_按照原单补单).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)but_按照原单补单).ForeColor = Color.Red;
		((Control)but_按照原单补单).Location = new Point(327, 12);
		((Control)but_按照原单补单).Name = "but_按照原单补单";
		((Control)but_按照原单补单).Size = new Size(109, 23);
		((Control)but_按照原单补单).TabIndex = 5;
		((Control)but_按照原单补单).Text = "1-按照原单补单";
		((ButtonBase)but_按照原单补单).UseVisualStyleBackColor = true;
		((Control)but_退出).Location = new Point(1010, 11);
		((Control)but_退出).Name = "but_退出";
		((Control)but_退出).Size = new Size(75, 23);
		((Control)but_退出).TabIndex = 2;
		((Control)but_退出).Text = "退出";
		((ButtonBase)but_退出).UseVisualStyleBackColor = true;
		((Control)but_导出).Location = new Point(929, 12);
		((Control)but_导出).Name = "but_导出";
		((Control)but_导出).Size = new Size(75, 23);
		((Control)but_导出).TabIndex = 1;
		((Control)but_导出).Text = "导出";
		((ButtonBase)but_导出).UseVisualStyleBackColor = true;
		((Control)groupBox1).Controls.Add((Control)(object)browGridMain);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1089, 266);
		((Control)groupBox1).TabIndex = 1;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "明细对账全部数据";
		((ControlBase)browGridMain).CtrlObject = null;
		((Control)browGridMain).Dock = (DockStyle)5;
		((ControlBase)browGridMain).FacadeURL = "";
		browGridMain.IsAllowSelected = false;
		browGridMain.IsUseColumnColor = false;
		browGridMain.KeyField = "";
		((ControlBase)browGridMain).LinkType = (emLinkType)0;
		((Control)browGridMain).Location = new Point(3, 17);
		((Control)browGridMain).Margin = new Padding(2);
		((Control)browGridMain).Name = "browGridMain";
		((ControlBase)browGridMain).NetInfo = "";
		((ControlBase)browGridMain).RemoteDataType = "";
		((ControlBase)browGridMain).RemoteUserGuid = "";
		browGridMain.ShowCaption = false;
		((Control)browGridMain).Size = new Size(1083, 246);
		((ControlBase)browGridMain).SysDate = new DateTime(0L);
		((Control)browGridMain).TabIndex = 90;
		browGridMain.TipCaption = "";
		((Control)groupBox2).BackColor = SystemColors.Control;
		((Control)groupBox2).Controls.Add((Control)(object)browGridMain_不平);
		((Control)groupBox2).Dock = (DockStyle)5;
		((Control)groupBox2).ForeColor = Color.Red;
		((Control)groupBox2).Location = new Point(0, 266);
		((Control)groupBox2).Name = "groupBox2";
		((Control)groupBox2).Size = new Size(1089, 244);
		((Control)groupBox2).TabIndex = 2;
		groupBox2.TabStop = false;
		((Control)groupBox2).Text = "明细对账不平数据";
		((ControlBase)browGridMain_不平).CtrlObject = null;
		((Control)browGridMain_不平).Dock = (DockStyle)5;
		((ControlBase)browGridMain_不平).FacadeURL = "";
		browGridMain_不平.IsAllowSelected = false;
		browGridMain_不平.IsUseColumnColor = false;
		browGridMain_不平.KeyField = "";
		((ControlBase)browGridMain_不平).LinkType = (emLinkType)0;
		((Control)browGridMain_不平).Location = new Point(3, 17);
		((Control)browGridMain_不平).Margin = new Padding(2);
		((Control)browGridMain_不平).Name = "browGridMain_不平";
		((ControlBase)browGridMain_不平).NetInfo = "";
		((ControlBase)browGridMain_不平).RemoteDataType = "";
		((ControlBase)browGridMain_不平).RemoteUserGuid = "";
		browGridMain_不平.ShowCaption = false;
		((Control)browGridMain_不平).Size = new Size(1083, 224);
		((ControlBase)browGridMain_不平).SysDate = new DateTime(0L);
		((Control)browGridMain_不平).TabIndex = 90;
		browGridMain_不平.TipCaption = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1089, 555);
		((Control)this).Controls.Add((Control)(object)groupBox2);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "明细对账异常处理界面";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "明细对账冲正界面";
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox2).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
