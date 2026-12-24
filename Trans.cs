using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Drug.AppFactory;
using Drug.AppUtils;
using Newtonsoft.Json;

namespace Drug.AppWin.Insurance;

public class Trans : POS_Base
{
	private ObjectFactory MainFactory = null;

	// 电子处方测试保护开关：测试版保持 true；正式生产版必须改为 false 后重新编译。
	private const bool RX_SIMULATION_MODE = true;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient ClientYB = null;

	private DataSet dsReadCard = new DataSet();

	private Dictionary<string, string> ListCardKeys = new Dictionary<string, string>();

	private string RXNo = "";

	private string ReaderType = "";

	private string EWMCode = "";

	private string PhoneNo = "";

	private Dictionary<string, string> BZList = new Dictionary<string, string>();

	private string MedType = "41";

	private string POSGUID = "";

	public bool RXUpLoad = false;

	private NationEcCode EcCode = new NationEcCode();

	private Dictionary<string, string> EcList = new Dictionary<string, string>();

	public Dictionary<string, string> Listobject = new Dictionary<string, string>();

	private DataTable operationData = new DataTable();

	private DataTable prescriptionData = new DataTable();

	private DataTable diagnosisData = new DataTable();

	private string qrCode = "";

	private string sOrgTraceNo = "";

	private string sDt = "";

	private string sRefNo = "";

	private string sMerOrderNo = "";

	private string returnType = "撤消";

	public override bool InitChild()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		base.MedCode = "YBKGDSSZ";
		base.MedName = "基线版医保";
		MainFactory = ObjectFactory.GetInstance();
		if (!MainFactory.InitPara(base.MedCode, base.MedName, base.objAppCommon, ParaItemCheck: true))
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		base.objSystemProfile = base.objAppCommon.SystemProfile;
		base.objLogInfo = base.objAppCommon.LogInfo;
		base.objAccesser = base.objAppCommon.Accesser;
		dbHelper = MainFactory.CreatePOSAccesser(base.MedCode, base.MedName, base.objAppCommon);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper.LoadOpenSQL();
		dbLocalHelper = MainFactory.CreateLocalAccesser(base.objAppCommon);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		ClientYB = MainFactory.CreateInsureClient(base.objAppCommon);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (base.objSystemProfile.ListKey["RX_Enable"].ToString() == "1")
		{
			if (base.objSystemProfile.ListKey["ProCode"].ToString() == "4401")
			{
				if (!FYearPeriodUtils.RX_GZ_Load(base.objAppCommon, ClientYB))
				{
					MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
					return false;
				}
			}
			else if (!FYearPeriodUtils.RX_Load(base.objAppCommon, ClientYB))
			{
				MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
				return false;
			}
		}
		if (base.objSystemProfile.ListKey["ProCode"].ToString() == "4401" || base.objSystemProfile.ListKey["ProCode"].ToString() == "4407")
		{
			if (!FYearPeriodUtils.GZ_Load(base.objAppCommon, ClientYB))
			{
				MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
				return false;
			}
		}
		else if (!FYearPeriodUtils.Load(base.objAppCommon, ClientYB))
		{
			MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
			return false;
		}
		return true;
	}

	public override bool GetPersonCardInfo(Hashtable hashPara)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		string text = "读卡(ReadCard)";
		LogHelper.WriteLog(text, "开始");
		LogHelper.WriteLog("POS传递卡信息", base.objMainApp.YBCardInfo);
		POSGUID = "";
		if (base.objMainApp.YBCardInfo.ToString() != "" && !base.objMainApp.YBCardInfo.Contains("<<"))
		{
			POSGUID = base.objMainApp.YBCardInfo;
		}
		if (base.objMainApp.MedCode == "")
		{
			base.objMainApp.MedCode = "YBKGDSSZ";
		}
		if (base.objMainApp.MedName == "")
		{
			base.objMainApp.MedName = "基线版医保";
		}
		string value = "";
		string value2 = "";
		string value3 = "";
		string value4 = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		DataRow dataRow = null;
		string text7 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		frmCardInfo frmCardInfo2 = new frmCardInfo(POSGUID, base.objAccesser, base.objLogInfo, base.objSystemProfile, dbHelper, ClientYB);
		try
		{
			frmCardInfo2.ParaList = dictionary;
			if (!frmCardInfo2.LoadForm())
			{
				return false;
			}
			if ((int)((Form)frmCardInfo2).ShowDialog() != 1)
			{
				return false;
			}
			dsReadCard = frmCardInfo2.dsReadCard.Copy();
			dataRow = dsReadCard.Tables["基本信息"].Rows[0];
			value = dataRow["人员姓名"].ToString();
			if (dataRow["性别"].ToString().Trim() == "1")
			{
				value2 = "男";
			}
			else
			{
				value2 = ((!(dataRow["性别"].ToString().Trim() == "2")) ? "未知" : "女");
			}
			DateTime dateTime = DateTime.ParseExact(dataRow["出生日期"].ToString(), "yyyy-MM-dd", CultureInfo.CurrentCulture);
			value3 = (DateTime.Now.Year - dateTime.Year).ToString();
			value4 = dataRow["证件号码"].ToString();
			text6 = frmCardInfo2.CardInfo;
			base.CardType = frmCardInfo2.BalanceCode;
			text7 = frmCardInfo2.POSLeftInfo;
		}
		finally
		{
			((IDisposable)frmCardInfo2)?.Dispose();
		}
		string value5 = "";
		string text8 = "";
		text6 = text6.Replace("[购药类型]", base.CardType);
		text6 += "<<POSPara;YBKGDSSZ,基线版医保;";
		if (!dictionary.ContainsKey("AuditInfo:"))
		{
			dictionary.Add("AuditInfo:", value5);
		}
		if (!dictionary.ContainsKey("MedCode:"))
		{
			dictionary.Add("MedCode:", "YBKGDSSZ");
		}
		if (!dictionary.ContainsKey("MedName:"))
		{
			dictionary.Add("MedName:", "基线版医保");
		}
		if (!dictionary.ContainsKey("POSGUID:"))
		{
			dictionary.Add("POSGUID:", POSGUID);
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			text6 = string.Concat(text6, "<<" + item.Key + item.Value);
		}
		text2 = dictionary["科室名称:"];
		text3 = dictionary["医师名称:"];
		text4 = dictionary["处方日期:"];
		text5 = dictionary["病情诊断:"];
		if (POSGUID.ToString().Trim() != "")
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add("[POSGUID]", POSGUID);
			dictionary2.Add("[内码]", POSGUID);
			dictionary2.Add("[门店编号]", base.objLogInfo.OrgCode);
			dictionary2.Add("[单据编号]", "");
			dictionary2.Add("[单据类型]", "");
			dictionary2.Add("[姓名]", value);
			dictionary2.Add("[性别]", value2);
			dictionary2.Add("[年龄]", value3);
			dictionary2.Add("[身份证号码]", value4);
			dictionary2.Add("[科室]", text2);
			dictionary2.Add("[医师]", text3);
			dictionary2.Add("[处方日期]", text4);
			dictionary2.Add("[病情诊断]", text5);
			dictionary2.Add("[家庭住址]", dictionary["家庭住址:"]);
			if (!dbHelper.POS_SaveCFDJ(dictionary2))
			{
				MessageBox.Show("POS处方登记保存失败：" + dbHelper.ErrorMsg, "系统提示");
				return false;
			}
		}
		base.objMainApp.YBCardInfo = text6;
		base.objMainApp.YBCardInfoText = text7;
		LogHelper.WriteLog("【ReadCard】替换关键字【结束】 合成信息一：", text6);
		LogHelper.WriteLog("【ReadCard】替换关键字【结束】 合成信息二：", text7);
		return true;
	}

	private bool AnalyseCardInfo()
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			dsReadCard = new DataSet();
			DataSet dataSet = new DataSet();
			LogHelper.WriteLog("【GetCardDataSetByString】", "开始:" + base.objMainApp.YBCardInfo);
			ListCardKeys = CardInfoHelper.CardInfoList(base.objMainApp.YBCardInfo);
			ClientYB.Set_insuplc_admdvs(ListCardKeys["参保地医保区划"]);
			if (!dbHelper.CardInfoSave(ListCardKeys["接口内码"], base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, ListCardKeys["医疗类别代码"], ListCardKeys, ListCardKeys["医保处方编号"].ToString()))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "【GetCardDataSetByString】 异常：" + ex.Message;
			LogHelper.WriteLog("【GetCardDataSetByString】", base.ErrorMsg);
			MessageBox.Show(base.ErrorMsg, "系统提示");
			return false;
		}
	}

	private bool PreExpenseCheck()
	{
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			LogHelper.WriteLog("【PreExpenseCheck】", "开始");
			// TEST模拟处方禁止进入真实POS销售及医保结算流程
if (ListCardKeys != null
    && ListCardKeys.ContainsKey("医保处方编号")
    && ListCardKeys["医保处方编号"] != null
    && ListCardKeys["医保处方编号"].StartsWith("TEST-", StringComparison.OrdinalIgnoreCase))
{
    LogHelper.WriteLog("【PreExpenseCheck】", "检测到TEST模拟处方，禁止进入真实销售及医保结算。");
    MessageBox.Show(
        "当前是电子处方模拟数据，不能用于真实销售、医保结算或处方核销。",
        "模拟测试保护",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning);
    return false;
}
			if (!dbHelper.GetRecCode(base.objMainApp.BillNo, ref base.RecCode))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			if (!dbHelper.ExecProc("刷卡销售前检测", "YBMEDGDSSZSELLOUTCHECK", base.objMainApp.BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			if (ListCardKeys["医保处方编号"].ToString() != "")
			{
				if (!dbHelper.RX_GetSellOutDetail(base.objMainApp.BillNo))
				{
					MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
					return false;
				}
			}
			else if (!dbHelper.GetSellOutDetail(base.objMainApp.BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			base.SaleRecord = (DataSet)dbHelper.ReturnHash["Data"];
			foreach (DataRow row in base.SaleRecord.Tables[0].Rows)
			{
				if (base.objSystemProfile.ListKey["GDSSZ-LimitDoctor"] == "1")
				{
					row["开单医生编码"] = ListCardKeys["医师代码"];
					row["开单医师姓名"] = ListCardKeys["医师名称"];
				}
				else
				{
					row["开单医生编码"] = "";
					row["开单医师姓名"] = "";
				}
				if (ListCardKeys["医保处方编号"].ToString() != "")
				{
					row["外购处方标志"] = "1";
					row["处方号"] = ListCardKeys["医保处方编号"];
				}
			}
			base.SaleRecord.AcceptChanges();
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "【PreExpenseCheck】异常：" + ex.Message;
			LogHelper.WriteLog("【PreExpenseCheck】", base.ErrorMsg);
			MessageBox.Show("【PreExpenseCheck】" + base.ErrorMsg, "系统提示");
			return false;
		}
	}

	private bool SaleBalance()
	{
		//IL_1c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_342b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cae: Expected Obj, but got Unknown
		//IL_1d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0c: Invalid comparison between Unknown and I4
		//IL_1a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b64: Invalid comparison between Unknown and I4
		//IL_1f07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_212f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2078: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2438: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b13: Expected Obj, but got Unknown
		//IL_256b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2804: Invalid comparison between Unknown and I4
		//IL_26e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2830: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3271: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f5: Unknown result type (might be due to invalid IL or missing references)
		string text = "SaleBalance-结算";
		try
		{
			LogHelper.WriteLog("【SaleBalance】", "预结算调用");
			DataRow dataRow = base.SaleRecord.Tables[0].Rows[0];
			if (!dbHelper.GetSUMSale("YBRomens广东省医保-销售总额", base.objMainApp.BillNo, ref base.SaleAmt))
			{
				return false;
			}
			base.FeeAmt = base.SaleRecord.Tables[0].Compute("SUM(明细项目费用总额)", "").ToString();
			LogHelper.WriteLog("【SaleBalance】单据【" + base.objMainApp.BillNo + "】总金额：" + base.SaleAmt, "");
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
			string text12 = "";
			string text13 = "";
			string text14 = "";
			string text15 = "";
			string text16 = "";
			string text17 = "";
			string text18 = "";
			string text19 = "";
			string text20 = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string 现金支付金额 = "";
			string 社保卡识别码 = "";
			string 社保卡号 = "";
			string 社保卡版本号 = "";
			text2 = ListCardKeys["人员编号"];
			text3 = ListCardKeys["参保地医保区划"];
			LogHelper.WriteLog("参保地区划", text3);
			text4 = ListCardKeys["就诊凭证类型"];
			text5 = ListCardKeys["就诊凭证编号"];
			text6 = DateTime.Now.ToString("yyyy-MM-dd");
			text7 = base.FeeAmt;
			text8 = ListCardKeys["险种类型"];
			text9 = ListCardKeys["病种编码"];
			text10 = ListCardKeys["病种名称"];
			text11 = ListCardKeys["个人账户使用标志"];
			text12 = ListCardKeys["医疗类别代码"];
			text15 = ListCardKeys["终端读卡标识"];
			text19 = ListCardKeys["医保电子凭证二维码"];
			text16 = ListCardKeys["定点医疗机构本次业务流水号"];
			text17 = ListCardKeys["输出信息"];
			text18 = ListCardKeys["签名信息"];
			if (text3.Substring(0, 2) == "44" && text4 == "02")
			{
				text4 = "03";
			}
			DataTable dataTable = base.SaleRecord.Tables[0];
			foreach (DataRow row in dataTable.Rows)
			{
				List<durg_trac_info_Model> list = new List<durg_trac_info_Model>();
				string text21 = row["追溯码节点信息"].ToString().Trim();
				if (!string.IsNullOrEmpty(text21))
				{
					if (text21.Contains(","))
					{
						string[] array = text21.Split(new char[1] { ',' });
						for (int i = 0; i < array.Length; i++)
						{
							durg_trac_info_Model durg_trac_info_Model2 = new durg_trac_info_Model();
							durg_trac_info_Model2.feedetl_sn = row["费用明细流水号"].ToString();
							durg_trac_info_Model2.drug_trac_codg = array[i];
							durg_trac_info_Model2.trdn_flag = row["拆零标志"].ToString();
							list.Add(durg_trac_info_Model2);
						}
					}
					else
					{
						durg_trac_info_Model durg_trac_info_Model3 = new durg_trac_info_Model();
						durg_trac_info_Model3.feedetl_sn = row["费用明细流水号"].ToString();
						durg_trac_info_Model3.drug_trac_codg = text21;
						durg_trac_info_Model3.trdn_flag = row["拆零标志"].ToString();
						list.Add(durg_trac_info_Model3);
					}
				}
				row["追溯码节点信息"] = JsonConvert.SerializeObject((object)list);
			}
			if (!ClientYB.药店预结算_2101(text2, text3, text4, text5, text6, text7, text8, text9, text10, text11, text12, base.SaleRecord.Tables[0], text17, text18))
			{
				DBUtils.JKParaInOut("预结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "预结算失败");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			DBUtils.JKParaInOut("预结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "预结算成功");
			DataSet dataSet = new DataSet();
			dataSet = ClientYB.dsReturn.Copy();
			string empty = string.Empty;
			string empty2 = string.Empty;
			AccesserHelperUtils.CreateRowInfo("结算信息合成", dataSet.Tables["结算信息"], ref empty, ref empty2);
			LogHelper.WriteLog("【SaleBalance】", "预结算成功-开始数据处理");
			string text22 = base.SaleRecord.Tables[0].Compute("SUM(明细项目费用总额)", "").ToString();
			base.FeeAmt = dataSet.Tables["结算信息"].Rows[0]["医疗费总额"].ToString();
			if (decimal.Parse(base.FeeAmt) != decimal.Parse(text22))
			{
				base.ErrorMsg = "预结算上传费用总额【" + text22 + "】，医保计算返回费用总额【" + base.FeeAmt + "】，两者不等，不允许医保刷卡！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统提示");
				return false;
			}
			base.PoolAmt = dataSet.Tables["结算信息"].Rows[0]["基金支付总额"].ToString();
			if (base.objSystemProfile.ListKey["ProCode"] == "4401" && (dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString() == "" || dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString() == "0"))
			{
				if (dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString() == "")
				{
					dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"] = dataSet.Tables["结算信息"].Rows[0]["个人负担金额"].ToString();
					dataSet.Tables["结算信息"].Rows[0]["个人现金支出"] = dataSet.Tables["结算信息"].Rows[0]["个人负担金额"].ToString();
				}
				else
				{
					dataSet.Tables["结算信息"].Rows[0]["个人现金支出"] = dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString();
				}
			}
			if (decimal.Parse(dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString()) != decimal.Parse(dataSet.Tables["结算信息"].Rows[0]["基金支付总额"].ToString()) + decimal.Parse(dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString()) + decimal.Parse(dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString()))
			{
			}
			base.FeeValid = (decimal.Parse(base.FeeAmt) - decimal.Parse(dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString())).ToString();
			LogHelper.WriteLog("【SaleBalance】预结算", "【医疗费总额:" + base.FeeAmt + "】【总报销金额：" + base.FeeValid + "】【统筹支付总额:" + base.PoolAmt + "】");
			base.objMainApp.DeductAmount = base.FeeValid;
			base.objMainApp.YBResult = true;
			base.InsAccAmt = base.FeeValid;
			base.BillCode = dataSet.Tables["结算信息"].Rows[0]["就诊ID"].ToString();
			text13 = dataSet.Tables["结算信息"].Rows[0]["就诊ID"].ToString();
			AccesserHelperUtils.CreateRowInfo("结算信息合成", dataSet.Tables["结算信息"], ref empty, ref empty2);
			string expInfoNew = BalanceInfoHelper.GetExpInfoNew(base.objSystemProfile.ListKey["GDSSZBalanceInfoDisplay"], dataSet.Tables["结算信息"].Rows[0]);
			DataSet dataSet2 = new DataSet();
			dataSet2.Tables.Add(dataSet.Tables["明细信息"].Copy());
			bool flag = true;
			try
			{
				if (base.objSystemProfile.ListKey["GDSSZ-Warning_Enable"] == "1")
				{
					LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->开始");
					DataTable dataTable2 = base.SaleRecord.Tables[0];
					LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->字典变量赋值");
					Listobject.Add("医保处方号", ListCardKeys["医保处方编号"].ToString().Trim());
					Listobject.Add("人员编号", ListCardKeys["人员编号"].ToString().Trim());
					Listobject.Add("就诊凭证类型", ListCardKeys["就诊凭证类型"].ToString().Trim());
					Listobject.Add("就诊凭证编号", ListCardKeys["就诊凭证编号"].ToString().Trim());
					Listobject.Add("医疗费总额", base.FeeAmt);
					Listobject.Add("险种类型", ListCardKeys["险种类型"].ToString().Trim());
					Listobject.Add("病种编码", "无");
					Listobject.Add("病种名称", "无");
					Listobject.Add("个人账户使用标志", ListCardKeys["个人账户使用标志"].ToString().Trim());
					Listobject.Add("就医地医保区划", base.objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"].ToString());
					Listobject.Add("就诊ID", text13);
					Listobject.Add("总报销金额", base.FeeValid);
					Listobject.Add("统筹支付总额", base.PoolAmt);
					Listobject.Add("个人现金支出", dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString());
					Listobject.Add("开始时间", dataRow["费用发生时间"].ToString());
					Listobject.Add("多统筹标志", "0");
					Listobject.Add("统筹编码", "0");
					Listobject.Add("医师代码", ListCardKeys["医师代码"]);
					Listobject.Add("医师名称", ListCardKeys["医师名称"]);
					Listobject.Add("参保地医保区划", ListCardKeys["参保地医保区划"]);
					Listobject.Add("接口内码", ListCardKeys["接口内码"]);
					Listobject.Add("医疗类别代码", ListCardKeys["医疗类别代码"]);
					Listobject.Add("GDSSZAppKey", base.objSystemProfile.ListKey["GDSSZAppKey"]);
					Listobject.Add("GDSSZAppKeyName", base.objSystemProfile.ListKey["GDSSZAppKeyName"]);
					Listobject.Add("姓名", ListCardKeys["人员姓名"]);
					Listobject.Add("性别", ListCardKeys["人员性别"]);
					Listobject.Add("年龄", ListCardKeys["人员年龄"]);
					Listobject.Add("出生日期", ListCardKeys["出生日期"]);
					Listobject.Add("身份证号码", ListCardKeys["身份证号码"]);
					Listobject.Add("就诊标识", GetGuid());
					Listobject.Add("入院科室标识", GetGuid());
					Listobject.Add("出院科室标识", GetGuid());
					Listobject.Add("任务ID", GetGuid());
					Listobject.Add("入院日期", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
					Listobject.Add("出院日期", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
					prescriptionData.Columns.Add("处方医嘱标识", typeof(string));
					prescriptionData.Columns.Add("处方号", typeof(string));
					prescriptionData.Columns.Add("组编号", typeof(string));
					prescriptionData.Columns.Add("是否为长期医嘱", typeof(string));
					prescriptionData.Columns.Add("目录类别", typeof(string));
					prescriptionData.Columns.Add("收费类别", typeof(string));
					prescriptionData.Columns.Add("医嘱行为", typeof(string));
					prescriptionData.Columns.Add("医保目录代码", typeof(string));
					prescriptionData.Columns.Add("医保目录名称", typeof(string));
					prescriptionData.Columns.Add("医保目录药品剂型", typeof(string));
					prescriptionData.Columns.Add("医保目录等级", typeof(string));
					prescriptionData.Columns.Add("医保目录价格", typeof(string));
					prescriptionData.Columns.Add("一级医院目录价格", typeof(string));
					prescriptionData.Columns.Add("二级医院目录价格", typeof(string));
					prescriptionData.Columns.Add("三级医院目录价格", typeof(string));
					prescriptionData.Columns.Add("医保目录备注", typeof(string));
					prescriptionData.Columns.Add("医院目录代码", typeof(string));
					prescriptionData.Columns.Add("医院目录名称", typeof(string));
					prescriptionData.Columns.Add("医院目录药品剂型", typeof(string));
					prescriptionData.Columns.Add("数量", typeof(string));
					prescriptionData.Columns.Add("单价", typeof(string));
					prescriptionData.Columns.Add("总费用", typeof(string));
					prescriptionData.Columns.Add("自费金额", typeof(string));
					prescriptionData.Columns.Add("自付金额", typeof(string));
					prescriptionData.Columns.Add("规格", typeof(string));
					prescriptionData.Columns.Add("数量单位", typeof(string));
					prescriptionData.Columns.Add("医嘱开始日期", typeof(string));
					prescriptionData.Columns.Add("医嘱停止日期", typeof(string));
					prescriptionData.Columns.Add("下达医嘱的科室标识", typeof(string));
					prescriptionData.Columns.Add("下达医嘱科室名称", typeof(string));
					prescriptionData.Columns.Add("开处方医嘱医生标识", typeof(string));
					prescriptionData.Columns.Add("开处方医嘱医生姓名", typeof(string));
					prescriptionData.Columns.Add("开处方医嘱医职称", typeof(string));
					prescriptionData.Columns.Add("是否当前处方医嘱", typeof(string));
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->" + (j + 1) + "_销售变量赋值");
						DataRow dataRow3 = prescriptionData.NewRow();
						dataRow3["处方医嘱标识"] = GetGuid();
						dataRow3["处方号"] = base.objMainApp.BillNo;
						dataRow3["组编号"] = null;
						dataRow3["是否为长期医嘱"] = "0";
						dataRow3["目录类别"] = dataTable2.Rows[j]["目录类别"].ToString();
						dataRow3["收费类别"] = "11";
						dataRow3["医嘱行为"] = "1";
						dataRow3["医保目录代码"] = dataTable2.Rows[j]["医疗目录编码"].ToString();
						dataRow3["医保目录名称"] = dataTable2.Rows[j]["医疗目录名称"].ToString();
						dataRow3["医保目录药品剂型"] = null;
						dataRow3["医保目录等级"] = "01";
						dataRow3["医保目录价格"] = double.Parse(dataTable2.Rows[j]["单价"].ToString()).ToString("#0.0000");
						dataRow3["一级医院目录价格"] = "0";
						dataRow3["二级医院目录价格"] = "0";
						dataRow3["三级医院目录价格"] = "0";
						dataRow3["医保目录备注"] = null;
						dataRow3["医院目录代码"] = dataTable2.Rows[j]["医疗目录编码"].ToString();
						dataRow3["医院目录名称"] = dataTable2.Rows[j]["医疗目录名称"].ToString();
						dataRow3["医院目录药品剂型"] = null;
						dataRow3["数量"] = dataTable2.Rows[j]["数量"].ToString();
						dataRow3["单价"] = double.Parse(dataTable2.Rows[j]["单价"].ToString()).ToString("#0.0000");
						dataRow3["总费用"] = dataTable2.Rows[j]["明细项目费用总额"].ToString();
						dataRow3["自费金额"] = "0";
						dataRow3["自付金额"] = "0";
						dataRow3["规格"] = dataTable2.Rows[j]["规格"].ToString();
						dataRow3["数量单位"] = dataTable2.Rows[j]["药品单位"].ToString();
						dataRow3["医嘱开始日期"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
						dataRow3["医嘱停止日期"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
						dataRow3["下达医嘱的科室标识"] = "1";
						dataRow3["下达医嘱科室名称"] = "西药科室";
						dataRow3["开处方医嘱医生标识"] = "1";
						dataRow3["开处方医嘱医生姓名"] = ListCardKeys["医师名称"];
						dataRow3["开处方医嘱医职称"] = "9";
						dataRow3["是否当前处方医嘱"] = "1";
						prescriptionData.Rows.Add(dataRow3);
					}
					diagnosisData.Columns.Add("诊断标识", typeof(string));
					diagnosisData.Columns.Add("出入诊断类别", typeof(string));
					diagnosisData.Columns.Add("主诊断标志", typeof(string));
					diagnosisData.Columns.Add("诊断排序号", typeof(string));
					diagnosisData.Columns.Add("诊断疾病编码", typeof(string));
					diagnosisData.Columns.Add("诊断疾病名称", typeof(string));
					diagnosisData.Columns.Add("诊断日期", typeof(string));
					DataRow dataRow4 = diagnosisData.NewRow();
					LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->诊断变量赋值");
					dataRow4["诊断标识"] = GetGuid();
					dataRow4["出入诊断类别"] = "1";
					dataRow4["主诊断标志"] = "1";
					dataRow4["诊断排序号"] = "1";
					dataRow4["诊断疾病编码"] = "无";
					dataRow4["诊断疾病名称"] = "无";
					dataRow4["诊断日期"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
					diagnosisData.Rows.Add(dataRow4);
					if (!ClientYB.明细审核分析服务("3101", Listobject, operationData, prescriptionData, diagnosisData))
					{
						DBUtils.JKParaInOut("明细审核事中分析服务", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "明细审核事中分析服务失败");
						MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
						return false;
					}
					LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->结束");
					DBUtils.JKParaInOut("明细审核事中分析服务", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "明细审核事中分析服务成功");
					DataSet dataSet3 = new DataSet();
					dataSet3 = ClientYB.dsReturn.Copy();
					if (dataSet3.Tables.Contains("违规信息") && dataSet3.Tables["违规信息"].Rows.Count > 0)
					{
						LogHelper.WriteLog("【SaleBalance】", "3103 审核服务->开始");
						frm明细审核事前事中服务 frm明细审核事前事中服务2 = new frm明细审核事前事中服务();
						try
						{
							if (!frm明细审核事前事中服务2.LoadFrom(dataSet3))
							{
								return false;
							}
							((Form)frm明细审核事前事中服务2).ShowDialog();
							if ((int)((Form)frm明细审核事前事中服务2).DialogResult != 1)
							{
								if (!ClientYB.事前提醒服务反馈服务("3103", dataSet3.Tables["违规信息"], "2", frm明细审核事前事中服务2.Msg))
								{
									MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
									return false;
								}
								return false;
							}
							while (string.IsNullOrEmpty(frm明细审核事前事中服务2.Msg))
							{
								((Form)frm明细审核事前事中服务2).ShowDialog();
							}
							if (!ClientYB.事前提醒服务反馈服务("3103", dataSet3.Tables["违规信息"], "1", frm明细审核事前事中服务2.Msg))
							{
								MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
								return false;
							}
						}
						finally
						{
							((IDisposable)frm明细审核事前事中服务2)?.Dispose();
						}
						LogHelper.WriteLog("【SaleBalance】", "3103 审核服务->结束");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("3101&3103事前提醒服务异常：" + ex.Message);
				LogHelper.WriteLog("【SaleBalance】", "3101&3103事前提醒服务异常：->" + ex.Message);
				return false;
			}
			frmExpInfo val = new frmExpInfo();
			try
			{
				string text23 = (decimal.Parse(base.SaleAmt) - decimal.Parse(base.InsAccAmt)).ToString("0.00");
				val.Init("预结算", expInfoNew, base.SaleAmt, base.FeeAmt, base.InsAccAmt, text23, "", dataSet2);
				if ((int)((Form)val).ShowDialog() == 2)
				{
					return false;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			LogHelper.WriteLog("【SaleBalance】", "更新单据预结算状态 ");
			bool flag2 = false;
			if (!dbHelper.UpdateDataType("预结算", base.objMainApp.BillNo, base.objMainApp.BillType, "预结算", base.RecCode, base.BillCode, base.objMainApp.YBCardInfo, empty, decimal.Parse(base.FeeAmt), decimal.Parse(base.FeeValid), decimal.Parse(base.PoolAmt), decimal.Parse(base.InsAccAmt), "", "", "", ""))
			{
				base.ErrorMsg = "医保【预结算结算】成功，更新POS单据状态失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			LogHelper.WriteLog("【SaleBalance】", "保存预结算信息");
			if (!dbHelper.PreJSSave(base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, base.BillCode, ListCardKeys["医疗类别代码"], dataSet))
			{
				base.ErrorMsg = "医保【预结算】成功，保存预结算信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			if (dataSet.Tables.Contains("惠医保结算信息") && dbHelper.惠医保结算信息保存(base.objMainApp.BillNo, "预结算", dataSet.Tables["惠医保结算信息"]))
			{
				base.ErrorMsg = "医保【预结算】成功，保存预结算【惠医保基金信息失败】信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4407")
			{
				LogHelper.WriteLog("【POS消费接口调用开始】", "");
				POSTransAPI_4407_4401 pOSTransAPI_4407_ = new POSTransAPI_4407_4401();
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				if (ListCardKeys["就诊凭证类型"] == "03")
				{
					if (!pOSTransAPI_4407_.ICcardConsume(dictionary2, string.Format("{0:N2}", Convert.ToDecimal(base.FeeAmt).ToString("#.00")), base.BillCode, base.objSystemProfile.ListKey["GDSSZ-PosAddress"]))
					{
						MessageBox.Show(pOSTransAPI_4407_.ErrorMsg);
						return false;
					}
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					dictionary3 = dictionary2;
					dictionary3.Add("[POSGUID]", POSGUID);
					dictionary3.Add("[门店编号]", base.objLogInfo.OrgCode);
					dictionary3.Add("[单据编号]", base.objMainApp.BillNo);
					dictionary3.Add("[单据类型]", "5");
					if (!dbHelper.POS_SaveConsumption_江门梅州(dictionary3))
					{
						MessageBox.Show("社保卡POS消费记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
						return false;
					}
				}
				if (ListCardKeys["就诊凭证类型"] == "01")
				{
					if (!pOSTransAPI_4407_.QrcodeConsume(dictionary2, string.Format("{0:N2}", Convert.ToDecimal(base.FeeAmt).ToString("#.00")), "04", "", DateTime.Now.ToString("MMdd"), "", base.BillCode, "", "消费", base.objSystemProfile.ListKey["GDSSZ-PosAddress"]))
					{
						MessageBox.Show(pOSTransAPI_4407_.ErrorMsg);
						return false;
					}
					Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
					dictionary4 = dictionary2;
					dictionary4.Add("[POSGUID]", POSGUID);
					dictionary4.Add("[门店编号]", base.objLogInfo.OrgCode);
					dictionary4.Add("[单据编号]", base.objMainApp.BillNo);
					dictionary4.Add("[单据类型]", "5");
					if (!dbHelper.POS_SaveConsumption_江门梅州(dictionary4))
					{
						MessageBox.Show("社保卡POS消费记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
						return false;
					}
				}
				text20 = dictionary2["[交易金额]"].ToString();
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4404" && text3.Substring(0, 4) == "4404")
			{
				string 医保电子凭证二维码 = "";
				if (text4 == "01")
				{
					医保电子凭证二维码 = text19;
				}
				if (!POSTransAPI_4404.IC_YBTrans(text4, "1", base.objSystemProfile.ListKey["GDSSZAppKey"], text13, 医保电子凭证二维码, base.FeeAmt, base.FeeAmt, base.PoolAmt, "", "", "", "", "", dictionary))
				{
					MessageBox.Show("POS支付失败：" + POSTransAPI_4404.ErrMsg);
					return false;
				}
				Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
				dictionary5["[单据编号]"] = base.objMainApp.BillNo;
				dictionary5["[单据类型]"] = "5";
				dictionary5["[返回值]"] = dictionary["返回值"];
				dictionary5["[返回信息]"] = dictionary["返回信息"];
				dictionary5["[交易类型]"] = dictionary["交易类型"];
				dictionary5["[商户号]"] = dictionary["商户号"];
				dictionary5["[终端号]"] = dictionary["终端号"];
				dictionary5["[交易金额]"] = dictionary["交易金额"];
				dictionary5["[凭证号]"] = dictionary["凭证号"];
				dictionary5["[交易日期]"] = dictionary["交易日期"];
				dictionary5["[交易时间]"] = dictionary["交易时间"];
				dictionary5["[系统参考号]"] = dictionary["交易时间"];
				text20 = dictionary5["[交易金额]"].ToString();
				if (!dbHelper.POS_SaveConsumption_珠海(dictionary5))
				{
					MessageBox.Show("社保卡POS消费记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				现金支付金额 = (double.Parse(text7) - double.Parse(dictionary["交易金额"])).ToString();
				社保卡识别码 = ListCardKeys["社保卡识别码"];
				社保卡号 = ListCardKeys["社保卡号"];
				社保卡版本号 = ListCardKeys["社保卡版本号"];
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4408A" && text3.Substring(0, 4) == "4408")
			{
				string 医保电子凭证二维码2 = "";
				if (text4 == "01")
				{
					医保电子凭证二维码2 = text5;
				}
				if (!POSTransAPI_4404.IC_YBTrans(text4, "1", base.objSystemProfile.ListKey["GDSSZAppKey"], text13, 医保电子凭证二维码2, base.FeeAmt, base.FeeAmt, base.PoolAmt, "", "", "", "", "", dictionary))
				{
					MessageBox.Show("POS支付失败：" + POSTransAPI_4404.ErrMsg);
					return false;
				}
				Dictionary<string, string> dictionary6 = new Dictionary<string, string>();
				dictionary6["[单据编号]"] = base.objMainApp.BillNo;
				dictionary6["[单据类型]"] = "5";
				dictionary6["[返回值]"] = dictionary["返回值"];
				dictionary6["[返回信息]"] = dictionary["返回信息"];
				dictionary6["[交易类型]"] = dictionary["交易类型"];
				dictionary6["[商户号]"] = dictionary["商户号"];
				dictionary6["[终端号]"] = dictionary["终端号"];
				dictionary6["[交易金额]"] = dictionary["交易金额"];
				dictionary6["[凭证号]"] = dictionary["凭证号"];
				dictionary6["[交易日期]"] = dictionary["交易日期"];
				dictionary6["[交易时间]"] = dictionary["交易时间"];
				dictionary6["[系统参考号]"] = dictionary["交易时间"];
				text20 = dictionary6["[交易金额]"].ToString();
				if (!dbHelper.POS_SaveConsumption_珠海(dictionary6))
				{
					MessageBox.Show("社保卡POS消费记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				现金支付金额 = (double.Parse(text7) - double.Parse(dictionary["交易金额"])).ToString();
				社保卡识别码 = ListCardKeys["社保卡识别码"];
				社保卡号 = ListCardKeys["社保卡号"];
				社保卡版本号 = ListCardKeys["社保卡版本号"];
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4401" && base.objSystemProfile.ListKey["GDSSZ-PosCheck2102"] == "1")
			{
				广东银联POS机收款 广东银联POS机收款2 = new 广东银联POS机收款(dbLocalHelper, base.objAppCommon, MainFactory, dbHelper, text7, (decimal.Parse(base.FeeAmt) - decimal.Parse(base.PoolAmt)).ToString(), base.objMainApp.BillNo);
				try
				{
					((Form)广东银联POS机收款2).ShowDialog();
					if ((int)((Form)广东银联POS机收款2).DialogResult != 1)
					{
						MessageBox.Show("银联支付失败，已取消结算");
						return false;
					}
					text20 = Convert.ToString(广东银联POS机收款2.SumDeductionAmount);
					LogHelper.WriteLog(text, "银联支付成功");
				}
				finally
				{
					((IDisposable)广东银联POS机收款2)?.Dispose();
				}
			}
			LogHelper.WriteLog("【SaleBalance】", "结算开始");
			DataSet dataSet4 = new DataSet();
			EcCode.Load(base.objSystemProfile.ListKey["GDSSZ-DZPZWebURL"], base.objSystemProfile.ListKey["GDSSZAppKey"], base.objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.药店结算_2102(base.objMainApp.BillNo, "", text2, text3, text4, text5, text6, text7, "", text8, text9, text10, text11, text12, base.SaleRecord.Tables[0], text17, text18))
			{
				if (text15 != "0" && !EcCode.Settle_Notify(text16, "FAIL", "", base.objSystemProfile.OprCode, base.objSystemProfile.OprName, text7, "drugStore", "", "", DateTime.Now.ToString("yyyy-MM-dd"), base.objMainApp.BillNo, "", "", "", "", "", "", "", "", "", "", "", "", EcList))
				{
					LogHelper.WriteLog("结算信息提醒", ReadICAPI.ErrorMsg);
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
				}
				DBUtils.JKParaInOut("结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算失败-开始进行药店发票信息查询");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			DBUtils.JKParaInOut("结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算成功");
			LogHelper.WriteLog("结算成功", "结算保存+收据下载+发票查询下载调用");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("当前顾客已成功结算扣费，请收银员务必收款记账！");
			stringBuilder.AppendLine("如不能正常记账，请在异常单据强制记账！");
			stringBuilder.AppendLine("如异常单据强制记账失败，请联系信息部处理！");
			stringBuilder.AppendLine("记账失败的单据必须于月底前处理完毕！！！！");
			stringBuilder.AppendLine("以上信息请特殊关注！");
			frmReceiveInfo val2 = new frmReceiveInfo("1", (ConfirmCancelType)0, "结算成功", stringBuilder.ToString());
			try
			{
				((Form)val2).ShowDialog();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			dataSet4 = ClientYB.dsReturn.Copy();
			if (text15 != "0" && !EcCode.Settle_Notify(text16, "SUCCESS", "", base.objSystemProfile.OprCode, base.objSystemProfile.OprName, text7, "drugStore", "", "", DateTime.Now.ToString("yyyy-MM-dd"), base.objMainApp.BillNo, dataSet4.Tables["结算信息"].Rows[0]["全自费金额"].ToString(), dataSet4.Tables["结算信息"].Rows[0]["符合政策范围金额"].ToString(), dataSet4.Tables["结算信息"].Rows[0]["个人账户支出"].ToString(), dataSet4.Tables["结算信息"].Rows[0]["基本医疗保险统筹基金支出"].ToString(), dataSet4.Tables["结算信息"].Rows[0]["职工大额医疗费用补助基金支出"].ToString(), dataSet4.Tables["结算信息"].Rows[0]["公务员医疗补助资金支出"].ToString(), dataSet4.Tables["结算信息"].Rows[0]["医疗救助基金支出"].ToString(), "0", "0", "0", "0", dataSet4.Tables["结算信息"].Rows[0]["余额"].ToString(), EcList))
			{
				LogHelper.WriteLog("结算信息提醒", ReadICAPI.ErrorMsg);
				MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
			}
			LogHelper.WriteLog("【SaleBalance】", "分析返回结算数据表");
			base.BillCode = dataSet4.Tables["结算信息"].Rows[0]["结算ID"].ToString();
			text14 = base.BillCode;
			if (base.objSystemProfile.ListKey["ProCode"] == "4404" && text3.Substring(0, 4) == "4404" && !ClientYB.个账支付回写_90514(text2, text4, text5, text14, dictionary["交易金额"], 现金支付金额, 社保卡识别码, 社保卡号, 社保卡版本号))
			{
				MessageBox.Show("结算成功，个人支付回写_90514上传失败：" + ClientYB.ErrorMsg);
			}
			if (decimal.Parse(dataSet4.Tables["结算信息"].Rows[0]["医疗费总额"].ToString()) <= 0m)
			{
				MessageBox.Show("结算后医疗费总额小于等于零,不允许记账！", "系统提示");
				return false;
			}
			base.FeeAmt = dataSet4.Tables["结算信息"].Rows[0]["医疗费总额"].ToString();
			base.PoolAmt = dataSet4.Tables["结算信息"].Rows[0]["基金支付总额"].ToString();
			if (dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString() == "")
			{
				if (dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString() == "")
				{
					dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"] = dataSet4.Tables["结算信息"].Rows[0]["个人负担金额"].ToString();
					dataSet.Tables["结算信息"].Rows[0]["个人现金支出"] = dataSet4.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString();
				}
				else
				{
					dataSet.Tables["结算信息"].Rows[0]["个人现金支出"] = dataSet4.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString();
				}
			}
			base.FeeValid = (decimal.Parse(base.FeeAmt) - decimal.Parse(dataSet4.Tables["结算信息"].Rows[0]["个人现金支出"].ToString())).ToString();
			if (text20 != "" && text20 != "0")
			{
				base.FeeValid = text20;
			}
			LogHelper.WriteLog("【SaleBalance】结算", "【医疗费总额:" + base.FeeAmt + "】【总报销金额：" + base.FeeValid + "】【统筹支付总额:" + base.PoolAmt + "】");
			base.objMainApp.DeductAmount = base.FeeValid;
			base.objMainApp.YBResult = true;
			base.InsAccAmt = base.FeeValid;
			AccesserHelperUtils.CreateRowInfo("结算信息合成", dataSet4.Tables["结算信息"], ref empty, ref empty2);
			LogHelper.WriteLog("【SaleBalance】", "保存结算信息");
			if (!dbHelper.JSSave(base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, base.BillCode, ListCardKeys["医疗类别代码"], dataSet4))
			{
				base.ErrorMsg = "医保【结算】成功，保存结算信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			if (dataSet4.Tables.Contains("惠医保结算信息") && dbHelper.惠医保结算信息保存(base.objMainApp.BillNo, "结算", dataSet4.Tables["惠医保结算信息"]))
			{
				base.ErrorMsg = "医保【预结算】成功，保存预结算【惠医保基金信息失败】信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			if (ListCardKeys["医保处方号"].ToString().Trim() != "" && !ERXUtils.电子处方核销_7206(base.objMainApp.BillNo, ListCardKeys["医保处方号"].ToString().Trim(), dbHelper, ClientYB))
			{
				MessageBox.Show("处方核销失败，请后续进行核销处方！", "系统提示");
			}
			LogHelper.WriteLog("【SaleBalance】", "更新单据结算状态");
			if (!dbHelper.UpdateDataType("结算", base.objMainApp.BillNo, base.objMainApp.BillType, "结算", base.RecCode, base.BillCode, base.objMainApp.YBCardInfo, empty, decimal.Parse(base.FeeAmt), decimal.Parse(base.FeeValid), decimal.Parse(base.PoolAmt), decimal.Parse(base.InsAccAmt), text13, text14, "", ""))
			{
				base.ErrorMsg = "医保【预结算结算】成功，更新POS单据状态失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			}
			LogHelper.WriteLog("结算成功强制提示收银员记账", "");
			LogHelper.WriteLog("【SaleBalance】", "结束");
			LogHelper.WriteLog(text, "结束");
			return true;
		}
		catch (Exception ex2)
		{
			base.ErrorMsg = text + "异常：" + ex2.Message;
			LogHelper.WriteLog(text, base.ErrorMsg);
			MessageBox.Show(base.ErrorMsg, "系统提示");
			return false;
		}
	}

	private bool RX_SaleBalance()
	{
		//IL_1c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Expected Obj, but got Unknown
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Invalid comparison between Unknown and I4
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e23: Expected Obj, but got Unknown
		//IL_1e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2249: Unknown result type (might be due to invalid IL or missing references)
		//IL_2250: Expected Obj, but got Unknown
		//IL_21d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2253: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b65: Invalid comparison between Unknown and I4
		//IL_1bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		string text = "RX_SaleBalance-双通道处方结算";
		try
		{
			LogHelper.WriteLog("【RX_SaleBalance】", "处方结算调用");
			DataRow dataRow = base.SaleRecord.Tables[0].Rows[0];
			if (!dbHelper.GetSUMSale("YBRomens广东省医保-销售总额", base.objMainApp.BillNo, ref base.SaleAmt))
			{
				return false;
			}
			base.FeeAmt = base.SaleRecord.Tables[0].Compute("SUM(明细项目费用总额)", "true").ToString();
			LogHelper.WriteLog("【SaleBalance】单据【" + base.objMainApp.BillNo + "】总金额：" + base.SaleAmt, "");
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string 病种编码 = "";
			string 病种名称 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
			string text12 = "";
			string text13 = "";
			string text14 = "";
			string text15 = "";
			string text16 = "";
			string text17 = "";
			string text18 = "";
			string text19 = "";
			string text20 = "";
			text19 = ListCardKeys["医生名称"];
			text20 = ListCardKeys["医生编码"];
			text2 = ListCardKeys["人员编号"];
			text3 = ListCardKeys["参保地医保区划"];
			text4 = ListCardKeys["就诊凭证类型"];
			text5 = ListCardKeys["就诊凭证编号"];
			text6 = dataRow["费用发生时间"].ToString();
			text7 = base.FeeAmt;
			text8 = ListCardKeys["险种类型"];
			text9 = ListCardKeys["个人账户使用标志"];
			text10 = ListCardKeys["医疗类别代码"];
			if (text10 != "41")
			{
				病种编码 = ListCardKeys["病种编码"];
				病种名称 = ListCardKeys["病种名称"];
				text17 = ListCardKeys["诊断代码"];
				text18 = ListCardKeys["诊断名称"];
			}
			text14 = dataRow["开单医生编码"].ToString();
			text15 = dataRow["开单医师姓名"].ToString();
			text13 = ListCardKeys["医保处方编号"];
			text16 = ListCardKeys["处方审核业务流水号"];
			DataTable dataTable = base.SaleRecord.Tables[0];
			foreach (DataRow row in dataTable.Rows)
			{
				List<durg_trac_info_Model> list = new List<durg_trac_info_Model>();
				string text21 = row["追溯码节点信息"].ToString().Trim();
				if (!string.IsNullOrEmpty(text21))
				{
					if (text21.Contains(","))
					{
						string[] array = text21.Split(new char[1] { ',' });
						for (int i = 0; i < array.Length; i++)
						{
							durg_trac_info_Model durg_trac_info_Model2 = new durg_trac_info_Model();
							durg_trac_info_Model2.feedetl_sn = row["费用明细流水号"].ToString();
							durg_trac_info_Model2.drug_trac_codg = array[i];
							durg_trac_info_Model2.trdn_flag = row["拆零标志"].ToString();
							list.Add(durg_trac_info_Model2);
						}
					}
					else
					{
						durg_trac_info_Model durg_trac_info_Model3 = new durg_trac_info_Model();
						durg_trac_info_Model3.feedetl_sn = row["费用明细流水号"].ToString();
						durg_trac_info_Model3.drug_trac_codg = text21;
						durg_trac_info_Model3.trdn_flag = row["拆零标志"].ToString();
						list.Add(durg_trac_info_Model3);
					}
				}
				row["追溯码节点信息"] = JsonConvert.SerializeObject((object)list);
			}
			if (!ClientYB.职工双通道_药店预结算_2101(text2, text3, text4, text5, text6, text7, text8, 病种编码, 病种名称, text9, text10, base.SaleRecord.Tables[0]))
			{
				DBUtils.JKParaInOut("预结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "预结算失败");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			DBUtils.JKParaInOut("预结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "预结算成功");
			DataSet dataSet = new DataSet();
			dataSet = ClientYB.dsReturn.Copy();
			string budgetInfo = "";
			string text22 = "";
			AccesserHelperUtils.CreateRowInfo("结算信息合成", dataSet.Tables["结算信息"], ref budgetInfo, ref text22);
			LogHelper.WriteLog("【StdSaleBalance】", "预结算成功-开始数据处理");
			string text23 = base.SaleRecord.Tables[0].Compute("SUM(明细项目费用总额)", "").ToString();
			base.FeeAmt = dataSet.Tables["结算信息"].Rows[0]["医疗费总额"].ToString();
			if (decimal.Parse(base.FeeAmt) != decimal.Parse(text23))
			{
				base.ErrorMsg = "预结算上传费用总额【" + text23 + "】，医保计算返回费用总额【" + base.FeeAmt + "】，两者不等，不允许医保刷卡！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统提示");
				return false;
			}
			base.PoolAmt = dataSet.Tables["结算信息"].Rows[0]["基金支付总额"].ToString();
			LogHelper.WriteLog("【StdSaleBalance】", dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString());
			base.FeeValid = (decimal.Parse(base.FeeAmt) - decimal.Parse(dataSet.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString())).ToString();
			LogHelper.WriteLog("【SaleBalance】预结算", "【医疗费总额:" + base.FeeAmt + "】【总报销金额：" + base.FeeValid + "】【统筹支付总额:" + base.PoolAmt + "】");
			base.objMainApp.DeductAmount = base.FeeValid;
			base.objMainApp.YBResult = true;
			base.InsAccAmt = base.FeeValid;
			base.BillCode = dataSet.Tables["结算信息"].Rows[0]["就诊ID"].ToString();
			text11 = dataSet.Tables["结算信息"].Rows[0]["就诊ID"].ToString();
			AccesserHelperUtils.CreateRowInfo("结算信息合成", dataSet.Tables["结算信息"], ref budgetInfo, ref text22);
			string expInfoNew = BalanceInfoHelper.GetExpInfoNew(base.objSystemProfile.ListKey["GDSSZBalanceInfoDisplay"], dataSet.Tables["结算信息"].Rows[0]);
			DataSet dataSet2 = new DataSet();
			dataSet2.Tables.Add(dataSet.Tables["明细信息"].Copy());
			frmExpInfo val = new frmExpInfo();
			try
			{
				string text24 = (decimal.Parse(base.SaleAmt) - decimal.Parse(base.InsAccAmt)).ToString("0.00");
				val.Init("预结算", expInfoNew, base.SaleAmt, base.FeeAmt, base.InsAccAmt, text24, "", dataSet2);
				if ((int)((Form)val).ShowDialog() == 2)
				{
					return false;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			LogHelper.WriteLog("【SaleBalance】", "更新单据预结算状态 ");
			bool flag = false;
			if (!dbHelper.UpdateDataType("预结算", base.objMainApp.BillNo, base.objMainApp.BillType, "预结算", base.RecCode, base.BillCode, base.objMainApp.YBCardInfo, budgetInfo, decimal.Parse(base.FeeAmt), decimal.Parse(base.FeeValid), decimal.Parse(base.PoolAmt), decimal.Parse(base.InsAccAmt), "", "", "", ""))
			{
				base.ErrorMsg = "医保【预结算结算】成功，更新POS单据状态失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			LogHelper.WriteLog("【SaleBalance】", "保存预结算信息");
			if (!dbHelper.PreJSSave(base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, base.BillCode, ListCardKeys["医疗类别代码"], dataSet))
			{
				base.ErrorMsg = "医保【预结算】成功，保存预结算信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4403" || base.objSystemProfile.ListKey["ProCode"] == "4401" || base.objSystemProfile.ListKey["ProCode"] == "4409")
			{
				try
				{
					if (base.objSystemProfile.ListKey["GDSSZ-Warning_Enable"] == "1")
					{
						LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->开始");
						DataTable dataTable2 = base.SaleRecord.Tables[0];
						LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->字典变量赋值");
						Listobject.Add("医保处方号", ListCardKeys["医保处方编号"].ToString().Trim());
						Listobject.Add("人员编号", ListCardKeys["人员编号"].ToString().Trim());
						Listobject.Add("就诊凭证类型", ListCardKeys["就诊凭证类型"].ToString().Trim());
						Listobject.Add("就诊凭证编号", ListCardKeys["就诊凭证编号"].ToString().Trim());
						Listobject.Add("医疗费总额", base.FeeAmt);
						Listobject.Add("险种类型", ListCardKeys["险种类型"].ToString().Trim());
						Listobject.Add("病种编码", "无");
						Listobject.Add("病种名称", "无");
						Listobject.Add("个人账户使用标志", ListCardKeys["个人账户使用标志"].ToString().Trim());
						Listobject.Add("就医地医保区划", base.objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"].ToString());
						Listobject.Add("就诊ID", text11);
						Listobject.Add("总报销金额", base.FeeValid);
						Listobject.Add("统筹支付总额", base.PoolAmt);
						Listobject.Add("个人现金支出", dataSet.Tables["结算信息"].Rows[0]["个人现金支出"].ToString());
						Listobject.Add("开始时间", dataRow["费用发生时间"].ToString());
						Listobject.Add("多统筹标志", "0");
						Listobject.Add("统筹编码", "0");
						Listobject.Add("医师代码", ListCardKeys["医师代码"]);
						Listobject.Add("医师名称", ListCardKeys["医师名称"]);
						Listobject.Add("参保地医保区划", ListCardKeys["参保地医保区划"]);
						Listobject.Add("接口内码", ListCardKeys["接口内码"]);
						if (base.objSystemProfile.ListKey["ProCode"] == "4403")
						{
							Listobject.Add("医疗类别代码", "99");
						}
						else
						{
							Listobject.Add("医疗类别代码", ListCardKeys["医疗类别代码"]);
						}
						Listobject.Add("GDSSZAppKey", base.objSystemProfile.ListKey["GDSSZAppKey"]);
						Listobject.Add("GDSSZAppKeyName", base.objSystemProfile.ListKey["GDSSZAppKeyName"]);
						Listobject.Add("姓名", ListCardKeys["人员姓名"]);
						Listobject.Add("性别", ListCardKeys["人员性别"]);
						Listobject.Add("年龄", ListCardKeys["人员年龄"]);
						Listobject.Add("出生日期", ListCardKeys["出生日期"]);
						Listobject.Add("身份证号码", ListCardKeys["身份证号码"]);
						Listobject.Add("就诊标识", GetGuid());
						Listobject.Add("入院科室标识", GetGuid());
						Listobject.Add("出院科室标识", GetGuid());
						Listobject.Add("任务ID", GetGuid());
						Listobject.Add("入院日期", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
						Listobject.Add("出院日期", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
						prescriptionData.Columns.Add("处方医嘱标识", typeof(string));
						prescriptionData.Columns.Add("处方号", typeof(string));
						prescriptionData.Columns.Add("组编号", typeof(string));
						prescriptionData.Columns.Add("是否为长期医嘱", typeof(string));
						prescriptionData.Columns.Add("目录类别", typeof(string));
						prescriptionData.Columns.Add("收费类别", typeof(string));
						prescriptionData.Columns.Add("医嘱行为", typeof(string));
						prescriptionData.Columns.Add("医保目录代码", typeof(string));
						prescriptionData.Columns.Add("医保目录名称", typeof(string));
						prescriptionData.Columns.Add("医保目录药品剂型", typeof(string));
						prescriptionData.Columns.Add("医保目录等级", typeof(string));
						prescriptionData.Columns.Add("医保目录价格", typeof(string));
						prescriptionData.Columns.Add("一级医院目录价格", typeof(string));
						prescriptionData.Columns.Add("二级医院目录价格", typeof(string));
						prescriptionData.Columns.Add("三级医院目录价格", typeof(string));
						prescriptionData.Columns.Add("医保目录备注", typeof(string));
						prescriptionData.Columns.Add("医院目录代码", typeof(string));
						prescriptionData.Columns.Add("医院目录名称", typeof(string));
						prescriptionData.Columns.Add("医院目录药品剂型", typeof(string));
						prescriptionData.Columns.Add("数量", typeof(string));
						prescriptionData.Columns.Add("单价", typeof(string));
						prescriptionData.Columns.Add("总费用", typeof(string));
						prescriptionData.Columns.Add("自费金额", typeof(string));
						prescriptionData.Columns.Add("自付金额", typeof(string));
						prescriptionData.Columns.Add("规格", typeof(string));
						prescriptionData.Columns.Add("数量单位", typeof(string));
						prescriptionData.Columns.Add("医嘱开始日期", typeof(string));
						prescriptionData.Columns.Add("医嘱停止日期", typeof(string));
						prescriptionData.Columns.Add("下达医嘱的科室标识", typeof(string));
						prescriptionData.Columns.Add("下达医嘱科室名称", typeof(string));
						prescriptionData.Columns.Add("开处方医嘱医生标识", typeof(string));
						prescriptionData.Columns.Add("开处方医嘱医生姓名", typeof(string));
						prescriptionData.Columns.Add("开处方医嘱医职称", typeof(string));
						prescriptionData.Columns.Add("是否当前处方医嘱", typeof(string));
						for (int j = 0; j < dataTable2.Rows.Count; j++)
						{
							LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->" + (j + 1) + "_销售变量赋值");
							DataRow dataRow3 = prescriptionData.NewRow();
							dataRow3["处方医嘱标识"] = GetGuid();
							dataRow3["处方号"] = dataTable2.Rows[j]["处方号"].ToString();
							dataRow3["组编号"] = null;
							dataRow3["是否为长期医嘱"] = "0";
							dataRow3["目录类别"] = "102";
							dataRow3["收费类别"] = "11";
							dataRow3["医嘱行为"] = "1";
							dataRow3["医保目录代码"] = dataTable2.Rows[j]["医疗目录编码"].ToString();
							dataRow3["医保目录名称"] = dataTable2.Rows[j]["医疗目录名称"].ToString();
							dataRow3["医保目录药品剂型"] = null;
							dataRow3["医保目录等级"] = "01";
							dataRow3["医保目录价格"] = double.Parse(dataTable2.Rows[j]["单价"].ToString()).ToString("#0.0000");
							dataRow3["一级医院目录价格"] = "0";
							dataRow3["二级医院目录价格"] = "0";
							dataRow3["三级医院目录价格"] = "0";
							dataRow3["医保目录备注"] = null;
							dataRow3["医院目录代码"] = dataTable2.Rows[j]["医疗目录编码"].ToString();
							dataRow3["医院目录名称"] = dataTable2.Rows[j]["医疗目录名称"].ToString();
							dataRow3["医院目录药品剂型"] = null;
							dataRow3["数量"] = dataTable2.Rows[j]["数量"].ToString();
							dataRow3["单价"] = double.Parse(dataTable2.Rows[j]["单价"].ToString()).ToString("#0.0000");
							dataRow3["总费用"] = dataTable2.Rows[j]["明细项目费用总额"].ToString();
							dataRow3["自费金额"] = "0";
							dataRow3["自付金额"] = "0";
							dataRow3["规格"] = dataTable2.Rows[j]["规格"].ToString();
							dataRow3["数量单位"] = dataTable2.Rows[j]["药品单位"].ToString();
							dataRow3["医嘱开始日期"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
							dataRow3["医嘱停止日期"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
							dataRow3["下达医嘱的科室标识"] = "1";
							dataRow3["下达医嘱科室名称"] = "西药科室";
							dataRow3["开处方医嘱医生标识"] = "1";
							dataRow3["开处方医嘱医生姓名"] = ListCardKeys["医师名称"];
							dataRow3["开处方医嘱医职称"] = "9";
							dataRow3["是否当前处方医嘱"] = "1";
							prescriptionData.Rows.Add(dataRow3);
						}
						diagnosisData.Columns.Add("诊断标识", typeof(string));
						diagnosisData.Columns.Add("出入诊断类别", typeof(string));
						diagnosisData.Columns.Add("主诊断标志", typeof(string));
						diagnosisData.Columns.Add("诊断排序号", typeof(string));
						diagnosisData.Columns.Add("诊断疾病编码", typeof(string));
						diagnosisData.Columns.Add("诊断疾病名称", typeof(string));
						diagnosisData.Columns.Add("诊断日期", typeof(string));
						DataRow dataRow4 = diagnosisData.NewRow();
						LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->诊断变量赋值");
						dataRow4["诊断标识"] = GetGuid();
						dataRow4["出入诊断类别"] = "1";
						dataRow4["主诊断标志"] = "1";
						dataRow4["诊断排序号"] = "1";
						dataRow4["诊断疾病编码"] = "无";
						dataRow4["诊断疾病名称"] = "无";
						dataRow4["诊断日期"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
						diagnosisData.Rows.Add(dataRow4);
						if (!ClientYB.明细审核分析服务("3101", Listobject, operationData, prescriptionData, diagnosisData))
						{
							DBUtils.JKParaInOut("明细审核事中分析服务", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "明细审核事中分析服务失败");
							MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
							return false;
						}
						LogHelper.WriteLog("【SaleBalance】", "3101-3102 事前审核服务->结束");
						DBUtils.JKParaInOut("明细审核事中分析服务", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "明细审核事中分析服务成功");
						DataSet dataSet3 = new DataSet();
						dataSet3 = ClientYB.dsReturn.Copy();
						if (dataSet3.Tables.Contains("违规信息") && dataSet3.Tables["违规信息"].Rows.Count > 0)
						{
							LogHelper.WriteLog("【SaleBalance】", "3103 审核服务->开始");
							frm明细审核事前事中服务 frm明细审核事前事中服务2 = new frm明细审核事前事中服务();
							try
							{
								if (!frm明细审核事前事中服务2.LoadFrom(dataSet3))
								{
									return false;
								}
								((Form)frm明细审核事前事中服务2).ShowDialog();
								if ((int)((Form)frm明细审核事前事中服务2).DialogResult != 1)
								{
									if (!ClientYB.事前提醒服务反馈服务("3103", dataSet3.Tables["违规信息"], "2", frm明细审核事前事中服务2.Msg))
									{
										MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
										return false;
									}
									return false;
								}
								while (string.IsNullOrEmpty(frm明细审核事前事中服务2.Msg))
								{
									((Form)frm明细审核事前事中服务2).ShowDialog();
								}
								if (!ClientYB.事前提醒服务反馈服务("3103", dataSet3.Tables["违规信息"], "1", frm明细审核事前事中服务2.Msg))
								{
									MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
									return false;
								}
							}
							finally
							{
								((IDisposable)frm明细审核事前事中服务2)?.Dispose();
							}
							LogHelper.WriteLog("【SaleBalance】", "3103 审核服务->结束");
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("3101&3103事前提醒服务异常：" + ex.Message);
					LogHelper.WriteLog("【SaleBalance】", "3101&3103事前提醒服务异常：->" + ex.Message);
					return false;
				}
			}
			LogHelper.WriteLog("【SaleBalance】", "结算开始");
			DataSet dataSet4 = new DataSet();
			if (!ClientYB.职工双通道_药店结算_2102(base.objMainApp.BillNo, "", text2, text3, text4, text5, text6, text7, "", text8, 病种编码, 病种名称, text9, text10, base.SaleRecord.Tables[0]))
			{
				DBUtils.JKParaInOut("结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算失败-开始进行药店发票信息查询");
				return false;
			}
			DBUtils.JKParaInOut("结算", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算成功");
			LogHelper.WriteLog("结算成功", "结算保存+收据下载+发票查询下载调用");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("当前顾客已成功结算扣费，请收银员务必收款记账！");
			stringBuilder.AppendLine("如不能正常记账，请在异常单据强制记账！");
			stringBuilder.AppendLine("如异常单据强制记账失败，请联系信息部处理！");
			stringBuilder.AppendLine("记账失败的单据必须于月底前处理完毕！！！！");
			stringBuilder.AppendLine("以上信息请特殊关注！");
			frmReceiveInfo val2 = new frmReceiveInfo("1", (ConfirmCancelType)0, "结算成功", stringBuilder.ToString());
			try
			{
				((Form)val2).ShowDialog();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			dataSet4 = ClientYB.dsReturn.Copy();
			LogHelper.WriteLog("【SaleBalance】", "分析返回结算数据表");
			base.BillCode = dataSet4.Tables["结算信息"].Rows[0]["结算ID"].ToString();
			if (decimal.Parse(dataSet4.Tables["结算信息"].Rows[0]["医疗费总额"].ToString()) <= 0m)
			{
				MessageBox.Show("结算后医疗费总额小于等于零,不允许记账！", "系统提示");
				return false;
			}
			base.FeeAmt = dataSet4.Tables["结算信息"].Rows[0]["医疗费总额"].ToString();
			base.FeeValid = (decimal.Parse(base.FeeAmt) - decimal.Parse(dataSet4.Tables["结算信息"].Rows[0]["个人负担总金额"].ToString())).ToString();
			base.PoolAmt = dataSet4.Tables["结算信息"].Rows[0]["基金支付总额"].ToString();
			LogHelper.WriteLog("【SaleBalance】结算", "【医疗费总额:" + base.FeeAmt + "】【总报销金额：" + base.FeeValid + "】【统筹支付总额:" + base.PoolAmt + "】");
			base.objMainApp.DeductAmount = base.FeeValid;
			base.objMainApp.YBResult = true;
			base.InsAccAmt = base.FeeValid;
			AccesserHelperUtils.CreateRowInfo("结算信息合成", dataSet4.Tables["结算信息"], ref budgetInfo, ref text22);
			LogHelper.WriteLog("【SaleBalance】", "保存结算信息");
			if (!dbHelper.JSSave(base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, base.BillCode, ListCardKeys["医疗类别代码"], dataSet4))
			{
				base.ErrorMsg = "医保【结算】成功，保存结算信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
				return false;
			}
			text11 = dataSet4.Tables[0].Rows[0]["就诊ID"].ToString();
			text12 = dataSet4.Tables[0].Rows[0]["结算ID"].ToString();
			LogHelper.WriteLog("【SaleBalance】", "更新单据结算状态");
			if (!dbHelper.UpdateDataType("结算", base.objMainApp.BillNo, base.objMainApp.BillType, "结算", base.RecCode, base.BillCode, base.objMainApp.YBCardInfo, budgetInfo, decimal.Parse(base.FeeAmt), decimal.Parse(base.FeeValid), decimal.Parse(base.PoolAmt), decimal.Parse(base.InsAccAmt), text11, text12, "", ""))
			{
				base.ErrorMsg = "医保【预结算结算】成功，更新POS单据状态失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			}
			LogHelper.WriteLog("结算成功强制提示收银员记账", "");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendLine("【二次提醒：】 当前顾客已成功结算扣费，请收银员务必收款记账！");
			stringBuilder2.AppendLine("如不能正常记账，请在异常单据强制记账！");
			stringBuilder2.AppendLine("如异常单据强制记账失败，请联系信息部处理！");
			stringBuilder2.AppendLine("记账失败的单据必须于月底前处理完毕！！！！");
			stringBuilder2.AppendLine("以上信息请特殊关注！");
			frmReceiveInfo val3 = new frmReceiveInfo("1", (ConfirmCancelType)0, "结算成功", stringBuilder2.ToString());
			try
			{
				((Form)val3).ShowDialog();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			LogHelper.WriteLog("【SaleBalance】", "结束");
			LogHelper.WriteLog(text, "结束");
			return true;
		}
		catch (Exception ex2)
		{
			base.ErrorMsg = text + "异常：" + ex2.Message;
			LogHelper.WriteLog(text, base.ErrorMsg);
			MessageBox.Show(base.ErrorMsg, "系统提示");
			return false;
		}
	}

	private bool GetJSData()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		LogHelper.WriteLog("【GetJSData】结算信息", "开始");
		DataSet dataSet = new DataSet();
		if (!dbHelper.GetJS(base.objMainApp.BillNo, "YBRomens广州创智医保-余额表结算选择"))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		dataSet = (DataSet)dbHelper.ReturnHash["Data"];
		base.RecCode = dataSet.Tables[0].Rows[0]["RecCode"].ToString();
		base.BillCode = dataSet.Tables[0].Rows[0]["BillCode"].ToString();
		base.DataType = dataSet.Tables[0].Rows[0]["DataType"].ToString();
		base.FeeAmt = dataSet.Tables[0].Rows[0]["FeeAmt"].ToString();
		base.FeeValid = dataSet.Tables[0].Rows[0]["InsAccAmt"].ToString();
		base.PoolAmt = dataSet.Tables[0].Rows[0]["PoolAmt"].ToString();
		base.InsAccAmt = dataSet.Tables[0].Rows[0]["InsAccAmt"].ToString();
		LogHelper.WriteLog("【GetJSData】结算信息", "结束");
		return true;
	}

	public override bool PreExpense(Hashtable hashKey)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		base.objMainApp.YBResult = false;
		base.objMainApp.DeductAmount = "0";
		try
		{
			LogHelper.WriteLog("【PreExpense】", "开始");
			// 测试模式总闸：在解析销售单和调用任何医保交易接口之前拦截。
			// 不返回医保成功，不调用普通2101、电子处方结算或后续核销。
			if (RX_SIMULATION_MODE)
			{
				base.objMainApp.YBResult = false;
				base.objMainApp.DeductAmount = "0";
				LogHelper.WriteLog("【电子处方模拟测试】", "RX_SIMULATION_MODE=true，已阻止真实医保预结算/结算流程。");
				MessageBox.Show(
					"当前为电子处方开发测试模式。\r\n\r\n"
					+ "已阻止真实医保预结算、结算及处方核销。\r\n"
					+ "本次不会产生医保结算成功结果。",
					"模拟测试保护",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);
				return false;
			}
			if (!AnalyseCardInfo())
			{
				return false;
			}
			if (!PreExpenseCheck())
			{
				return false;
			}
			if (ListCardKeys["医保处方编号"].ToString() != "")
			{
				if (!RX_SaleBalance())
				{
					if (!ClientYB.药品销售出库明细撤销_CFYYJG108(ListCardKeys["医保处方编号"], "1", ListCardKeys["处方审核业务流水号"]))
					{
						MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
						return false;
					}
					return false;
				}
			}
			else if (!SaleBalance())
			{
				return false;
			}
			LogHelper.WriteLog("【PreExpense】", "结束");
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "PreExpense异常：" + ex.Message;
			LogHelper.WriteLog("【PreExpense】", base.ErrorMsg);
			MessageBox.Show(base.ErrorMsg, "系统提示");
			return false;
		}
		finally
		{
			((POS_Base)this).Close();
		}
	}

	public override bool Expense(Hashtable hashKey)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		base.objMainApp.YBResult = false;
		base.objMainApp.DeductAmount = "0";
		try
		{
			if (!GetJSData())
			{
				return false;
			}
			base.objMainApp.DeductAmount = base.InsAccAmt;
			base.objMainApp.YBResult = true;
			LogHelper.WriteLog("【Expense】结算", "成功");
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "结算数据获取异常：" + ex.Message;
			MessageBox.Show(base.ErrorMsg, "系统提示");
			return false;
		}
	}

	private bool ReturnCheck()
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		base.objMainApp.YBResult = false;
		base.objMainApp.DeductAmount = "0";
		try
		{
			if (!((POS_Base)this).ReturnParaCheck())
			{
				return false;
			}
			if (!dbHelper.ExecProc("销售退回检测", "YBMedGDSSZSellOutReturnCheck", base.objMainApp.BillNo))
			{
				return false;
			}
			if (!GetJSData())
			{
				return false;
			}
			string deductAmount = (decimal.Parse(base.InsAccAmt) * -1m).ToString();
			base.objMainApp.DeductAmount = deductAmount;
			base.objMainApp.YBResult = true;
			LogHelper.WriteLog("【ReturnCheck】", "结束");
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "异常：" + ex.Message;
			LogHelper.WriteLog("【UnPreExpense】退费预结算", base.ErrorMsg);
			MessageBox.Show("【UnPreExpense】退费预结算" + base.ErrorMsg, "系统提示");
			return false;
		}
	}

	public override bool UnPreExpense(Hashtable hashKey)
	{
		if (!ReturnCheck())
		{
			return false;
		}
		return true;
	}

	private bool SaleReturnBalance()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_112f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Invalid comparison between Unknown and I4
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Invalid comparison between Unknown and I4
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f02: Expected Obj, but got Unknown
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			LogHelper.WriteLog("【SaleReturnBalance】", "开始");
			DataSet dataSet = new DataSet();
			string text = ListCardKeys["终端读卡标识"];
			string outBizNo = ListCardKeys["定点医疗机构本次业务流水号"];
			string text2 = ListCardKeys["人员编号"];
			string text3 = ListCardKeys["参保地医保区划"];
			string text4 = ListCardKeys["医疗类别代码"];
			string text5 = ListCardKeys["就诊凭证类型"];
			string text6 = ListCardKeys["就诊凭证编号"];
			if (!dbHelper.GetExpData(base.objMainApp.BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dataSet = (DataSet)dbHelper.ReturnHash["Data"];
			text2 = dataSet.Tables[0].Rows[0]["人员编号"].ToString();
			text4 = dataSet.Tables[0].Rows[0]["医疗类别"].ToString();
			string 就诊ID = dataSet.Tables[0].Rows[0]["就诊ID"].ToString();
			string 结算ID = dataSet.Tables[0].Rows[0]["结算ID"].ToString();
			dataSet = new DataSet();
			EcCode.Load(base.objSystemProfile.ListKey["GDSSZ-DZPZWebURL"], base.objSystemProfile.ListKey["GDSSZAppKey"], base.objSystemProfile.ListKey["GDSSZAppKeyName"]);
			if (base.objSystemProfile.ListKey["ProCode"] == "4401" && base.objSystemProfile.ListKey["GDSSZ-PosCheck2103"] == "1")
			{
				广东银联POS机退费 广东银联POS机退费2 = new 广东银联POS机退费(dbLocalHelper, base.objAppCommon, MainFactory, dbHelper, base.objMainApp.BillNo);
				try
				{
					((Form)广东银联POS机退费2).ShowDialog();
					if ((int)((Form)广东银联POS机退费2).DialogResult == 1)
					{
						LogHelper.WriteLog("2103退费", "银联退费成功");
					}
					else
					{
						DialogResult val = MessageBox.Show("是否跳过银联POS机器退费流程？", "确认", (MessageBoxButtons)4, (MessageBoxIcon)32);
						if ((int)val != 6)
						{
							return false;
						}
					}
				}
				finally
				{
					((IDisposable)广东银联POS机退费2)?.Dispose();
				}
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4407")
			{
				DataSet PosSet = new DataSet();
				if (!dbHelper.Get_POS_SaveConsumption_江门梅州(base.objMainApp.BillNo, ref PosSet))
				{
					MessageBox.Show("社保卡POS" + returnType + "记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				sOrgTraceNo = PosSet.Tables[0].Rows[0]["交易凭证号"].ToString();
				sDt = PosSet.Tables[0].Rows[0]["原交易日期"].ToString();
				sRefNo = PosSet.Tables[0].Rows[0]["系统参考号"].ToString();
				sMerOrderNo = PosSet.Tables[0].Rows[0]["商户订单号"].ToString();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				POSTransAPI_4407_4401 pOSTransAPI_4407_ = new POSTransAPI_4407_4401();
				if (ListCardKeys["就诊凭证类型"] == "03")
				{
					if (!pOSTransAPI_4407_.ICcardReturn(dictionary, string.Format("{0:N2}", Convert.ToDecimal(base.FeeAmt).ToString("#.00")), sOrgTraceNo, sDt, sRefNo, sMerOrderNo, returnType, base.objSystemProfile.ListKey["GDSSZ-PosAddress"]))
					{
						MessageBox.Show(pOSTransAPI_4407_.ErrorMsg);
						return false;
					}
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2 = dictionary;
					dictionary2.Add("[POSGUID]", POSGUID);
					dictionary2.Add("[门店编号]", base.objLogInfo.OrgCode);
					dictionary2.Add("[单据编号]", base.objMainApp.BillNo);
					dictionary2.Add("[单据类型]", "7");
					if (!dbHelper.POS_SaveConsumption_江门梅州(dictionary2))
					{
						MessageBox.Show("社保卡POS" + returnType + "记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
						return false;
					}
				}
				if (ListCardKeys["就诊凭证类型"] == "01")
				{
					if (!pOSTransAPI_4407_.QrcodeConsume(dictionary, string.Format("{0:N2}", Convert.ToDecimal(base.FeeAmt).ToString("#.00")), "04", sOrgTraceNo, DateTime.Now.ToString("MMdd"), sRefNo, sMerOrderNo, qrCode, returnType, base.objSystemProfile.ListKey["GDSSZ-PosAddress"]))
					{
						MessageBox.Show(pOSTransAPI_4407_.ErrorMsg);
						return false;
					}
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					dictionary3 = dictionary;
					dictionary3.Add("[POSGUID]", POSGUID);
					dictionary3.Add("[门店编号]", base.objLogInfo.OrgCode);
					dictionary3.Add("[单据编号]", base.objMainApp.BillNo);
					dictionary3.Add("[单据类型]", "7");
					if (!dbHelper.POS_SaveConsumption_江门梅州(dictionary3))
					{
						MessageBox.Show("社保卡POS消费记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
						return false;
					}
				}
			}
			if (base.objSystemProfile.ListKey["ProCode"] == "4404" && text3.Substring(0, 4) == "4404")
			{
				if (!dbHelper.Get_POS_SaveConsumption_珠海(base.objMainApp.BillNo))
				{
					MessageBox.Show("社保卡POS" + returnType + "记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				DataTable dataTable = dbHelper.dsReturn.Tables[0].Copy();
				string 交易类型 = "";
				DateTime today = DateTime.Today;
				if (DateTime.TryParse(dataTable.Rows[0]["结算交易日期"].ToString(), out var result))
				{
					交易类型 = ((!(today.Date == result.Date)) ? "3" : "2");
				}
				else
				{
					MessageBox.Show("日期字符串格式无效。");
				}
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				string 医保电子凭证二维码 = "";
				if (text5 == "01")
				{
					医保电子凭证二维码 = text6;
				}
				if (!POSTransAPI_4404.IC_YBTrans(text5, 交易类型, base.objSystemProfile.ListKey["GDSSZAppKey"], 就诊ID, 医保电子凭证二维码, base.FeeAmt, base.FeeAmt, base.PoolAmt, dataTable.Rows[0]["凭证号"].ToString(), dataTable.Rows[0]["系统参考号"].ToString(), DateTime.Now.ToString("mmDD"), "", "", dictionary4))
				{
					MessageBox.Show("POS退费失败:" + POSTransAPI_4404.ErrMsg + "已继续执行医保退费,该单据通过POS手动退费,凭证号:" + dataTable.Rows[0]["凭证号"].ToString() + "金额：" + base.FeeAmt);
				}
				else
				{
					Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
					dictionary5["[单据编号]"] = base.objMainApp.BillNo;
					dictionary5["[单据类型]"] = "7";
					dictionary5["[返回值]"] = dictionary4["返回值"];
					dictionary5["[返回信息]"] = dictionary4["返回信息"];
					dictionary5["[交易类型]"] = dictionary4["交易类型"];
					dictionary5["[商户号]"] = dictionary4["商户号"];
					dictionary5["[终端号]"] = dictionary4["终端号"];
					dictionary5["[交易金额]"] = dictionary4["交易金额"];
					dictionary5["[凭证号]"] = dictionary4["凭证号"];
					dictionary5["[交易日期]"] = dictionary4["交易日期"];
					dictionary5["[交易时间]"] = dictionary4["交易时间"];
					dictionary5["[系统参考号]"] = dictionary4["系统参考号"];
					if (!dbHelper.POS_SaveConsumption_珠海(dictionary5))
					{
						MessageBox.Show("社保卡POS消费记录保存失败：" + dbHelper.ErrorMsg, "系统提示");
						return false;
					}
				}
			}
			if (!ClientYB.药店结算撤销_2103(base.objMainApp.BillNo, "", text2, text3, 就诊ID, 结算ID))
			{
				if (text != "0" && !EcCode.Settle_Notify(outBizNo, "REFUND_FAIL", "", base.objSystemProfile.OprCode, base.objSystemProfile.OprName, dataSet.Tables["结算信息"].Rows[0]["医疗费总额"].ToString(), "drugStore", ListCardKeys["身份证号码"], ListCardKeys["人员姓名"], DateTime.Now.ToString("yyyy-MM-dd"), base.objMainApp.BillNo, "", "", "", "", "", "", "", "", "", "", "", "", EcList))
				{
					LogHelper.WriteLog("退费信息提醒", ReadICAPI.ErrorMsg);
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
				}
				DBUtils.JKParaInOut("结算退费", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算退费失败");
				return false;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (text != "0" && !EcCode.Settle_Notify(outBizNo, "REFUND_SUCCESS", "", base.objSystemProfile.OprCode, base.objSystemProfile.OprName, dataSet.Tables["结算信息"].Rows[0]["医疗费总额"].ToString(), "drugStore", "", "", DateTime.Now.ToString("yyyy-MM-dd"), base.objMainApp.BillNo, dataSet.Tables["结算信息"].Rows[0]["全自费金额"].ToString(), dataSet.Tables["结算信息"].Rows[0]["符合政策范围金额"].ToString(), dataSet.Tables["结算信息"].Rows[0]["个人账户支出"].ToString(), dataSet.Tables["结算信息"].Rows[0]["基本医疗保险统筹基金支出"].ToString(), dataSet.Tables["结算信息"].Rows[0]["职工大额医疗费用补助基金支出"].ToString(), dataSet.Tables["结算信息"].Rows[0]["公务员医疗补助资金支出"].ToString(), dataSet.Tables["结算信息"].Rows[0]["医疗救助基金支出"].ToString(), "0", "0", "0", "0", dataSet.Tables["结算信息"].Rows[0]["余额"].ToString(), EcList))
			{
				LogHelper.WriteLog("结算信息提醒", ReadICAPI.ErrorMsg);
				MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
			}
			DBUtils.JKParaInOut("结算退费", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算退费成功");
			LogHelper.WriteLog("结算退费成功强制提示收银员记账", "");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("当前顾客已成功结算退费，请收银员务必收款记账！");
			stringBuilder.AppendLine("如不能正常记账，请在异常单据强制记账！");
			stringBuilder.AppendLine("如异常单据强制记账失败，请联系信息部处理！");
			stringBuilder.AppendLine("记账失败的单据必须于月底前处理完毕！！！！");
			stringBuilder.AppendLine("以上信息请特殊关注！");
			frmReceiveInfo val2 = new frmReceiveInfo("1", (ConfirmCancelType)0, "结算退费成功", stringBuilder.ToString());
			try
			{
				((Form)val2).ShowDialog();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			就诊ID = dataSet.Tables["结算信息"].Rows[0]["就诊ID"].ToString();
			结算ID = dataSet.Tables["结算信息"].Rows[0]["结算ID"].ToString();
			if (!dbHelper.UnJSSave(base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, 结算ID, text4, dataSet))
			{
				base.ErrorMsg = "医保【结算退费】成功，生成退费单据信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleReturnBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			}
			bool flag = false;
			if (!dbHelper.UpdateDataType("结算", base.objMainApp.BillNo, base.objMainApp.BillType, "结算", base.RecCode, base.BillCode, "", "", 0m, 0m, 0m, 0m, 就诊ID, 结算ID, "", ""))
			{
				base.ErrorMsg = "医保【结算退费】成功，更新单据确认状态【结算状态】信息失败，请联系雨人工程师查询确认！本笔单据必须记账！";
				LogHelper.WriteLog("【SaleReturnBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			}
			if (!dbHelper.ExecProc("退费分解数据保存", "YBMedGDSSZReturnBalance", base.objMainApp.BillNo))
			{
				base.ErrorMsg = "退费分解数据保存失败，请暂停收银，联系雨人工程师查询！";
				LogHelper.WriteLog("【Sa  leReturnBalance】退费生成账务平衡数据失败！ ", base.ErrorMsg);
				MessageBox.Show("退费生成账务平衡数据 " + base.ErrorMsg, "系统温馨提示");
			}
			LogHelper.WriteLog("【SaleReturnBalance】", "结束");
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "异常：" + ex;
			LogHelper.WriteLog("【SaleReturnBalance】", base.ErrorMsg);
			MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			return false;
		}
	}

	private bool RX_SaleReturnBalance()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected Obj, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			LogHelper.WriteLog("【SaleReturnBalance】", "开始");
			DataSet dataSet = new DataSet();
			string 人员编号 = ListCardKeys["人员编号"];
			string 参保地医保区划 = ListCardKeys["参保地医保区划"];
			string cardType = ListCardKeys["医疗类别代码"];
			if (!dbHelper.GetExpData(base.objMainApp.BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dataSet = (DataSet)dbHelper.ReturnHash["Data"];
			string text = dataSet.Tables[0].Rows[0]["就诊ID"].ToString();
			string text2 = dataSet.Tables[0].Rows[0]["结算ID"].ToString();
			dataSet = new DataSet();
			if (!ClientYB.职工双通道_药店结算撤销_2103(base.objMainApp.BillNo, "", 人员编号, 参保地医保区划, text, text2))
			{
				DBUtils.JKParaInOut("结算退费", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算退费失败");
				return false;
			}
			dataSet = ClientYB.dsReturn.Copy();
			DBUtils.JKParaInOut("结算退费", base.objAccesser, base.objLogInfo, base.objSystemProfile, base.objMainApp.BillNo, base.objMainApp.BillType, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, "结算退费成功");
			LogHelper.WriteLog("结算退费成功强制提示收银员记账", "");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("当前顾客已成功结算退费，请收银员务必收款记账！");
			stringBuilder.AppendLine("如不能正常记账，请在异常单据强制记账！");
			stringBuilder.AppendLine("如异常单据强制记账失败，请联系信息部处理！");
			stringBuilder.AppendLine("记账失败的单据必须于月底前处理完毕！！！！");
			stringBuilder.AppendLine("以上信息请特殊关注！");
			frmReceiveInfo val = new frmReceiveInfo("1", (ConfirmCancelType)0, "结算退费成功", stringBuilder.ToString());
			try
			{
				((Form)val).ShowDialog();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (!dbHelper.UnJSSave(base.objMainApp.BillNo, base.objMainApp.BillType, base.RecCode, text2, cardType, dataSet))
			{
				base.ErrorMsg = "医保【结算退费】成功，生成退费单据信息失败，请联系雨人工程师查询确认！";
				LogHelper.WriteLog("【SaleReturnBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			}
			bool flag = false;
			if (!dbHelper.UpdateDataType("结算", base.objMainApp.BillNo, base.objMainApp.BillType, "结算", base.RecCode, base.BillCode, "", "", 0m, 0m, 0m, 0m, text, text2, "", ""))
			{
				base.ErrorMsg = "医保【结算退费】成功，更新单据确认状态【结算状态】信息失败，请联系雨人工程师查询确认！本笔单据必须记账！";
				LogHelper.WriteLog("【SaleReturnBalance】", base.ErrorMsg);
				MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			}
			if (!dbHelper.ExecProc("退费分解数据保存", "YBMedGDSSZReturnBalance", base.objMainApp.BillNo))
			{
				base.ErrorMsg = "退费分解数据保存失败，请暂停收银，联系雨人工程师查询！";
				LogHelper.WriteLog("【SaleReturnBalance】退费生成账务平衡数据失败！ ", base.ErrorMsg);
				MessageBox.Show("退费生成账务平衡数据 " + base.ErrorMsg, "系统温馨提示");
			}
			LogHelper.WriteLog("【SaleReturnBalance】", "结束");
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "异常：" + ex;
			LogHelper.WriteLog("【SaleReturnBalance】", base.ErrorMsg);
			MessageBox.Show(base.ErrorMsg, "系统温馨提示");
			return false;
		}
	}

	public override bool UnExense(Hashtable hashPara)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		base.objMainApp.YBResult = false;
		base.objMainApp.DeductAmount = "0";
		try
		{
			if (!ReturnCheck())
			{
				return false;
			}
			if (!AnalyseCardInfo())
			{
				return false;
			}
			if (ListCardKeys["医保处方编号"].ToString() != "")
			{
				if (!RX_SaleReturnBalance())
				{
					return false;
				}
			}
			else if (!SaleReturnBalance())
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			base.ErrorMsg = "异常：" + ex.Message;
			LogHelper.WriteLog("【UnPreExpense】退费预结算", base.ErrorMsg);
			MessageBox.Show("【UnPreExpense】退费预结算" + base.ErrorMsg, "系统提示");
			return false;
		}
		finally
		{
			((POS_Base)this).Close();
		}
	}

	public override bool Negative(Hashtable hashKey)
	{
		return ((POS_Base)this).Negative(hashKey);
	}

	public static int CreateRandSeed()
	{
		int num = 0;
		string text = Guid.NewGuid().ToString();
		return text.GetHashCode();
	}

	private static int NextRandom(int numSeeds, int length)
	{
		byte[] array = new byte[length];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetBytes(array);
		uint num = 0u;
		for (int i = 0; i < length; i++)
		{
			num |= (uint)(array[i] << (length - 1 - i) * 8);
		}
		return (int)(num % numSeeds) + 1;
	}

	public string GetGuid()
	{
		string text = DateTime.Now.ToString("yyMMddHHmmssms");
		int num = CreateRandSeed();
		int num2 = NextRandom(1000, 2);
		num = num - 500 + num2;
		Random random = new Random(num);
		text += random.Next(1000, 10000);
		random = new Random(num - 1);
		return text + random.Next(10, 99);
	}
}
