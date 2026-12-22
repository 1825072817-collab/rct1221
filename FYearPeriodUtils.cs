using System;
using System.Collections;
using System.Data;
using System.Text;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class FYearPeriodUtils
{
	public static string ErrorMsg = "";

	private static IDBAccesser objAccesser;

	private static ILogInfo objLogInfo;

	private static ISystemProfile objSystemProfile;

	public static bool RX_GZ_Load(IAppCommon AppCommon, InsureClient ClientYB)
	{
		objAccesser = AppCommon.Accesser;
		objLogInfo = AppCommon.LogInfo;
		objSystemProfile = AppCommon.SystemProfile;
		DataSet YWZQHRecord = new DataSet();
		string text = "";
		try
		{
			if (!职工双通的业务周期号查询(ref YWZQHRecord))
			{
				return false;
			}
			if (YWZQHRecord.Tables[0].Rows.Count <= 0)
			{
				if (!ClientYB.职工双通道_签到_9001(objSystemProfile.ListKey["RX_SignID"], objSystemProfile.ListKey["RX_SignPDW"]))
				{
					ErrorMsg = ClientYB.ErrorMsg;
					return false;
				}
				text = ClientYB.rx_sign_no;
				if (!职工双通道业务周期号保存(text))
				{
					return false;
				}
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", text);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = text;
				}
			}
			else
			{
				ClientYB.rx_sign_no = YWZQHRecord.Tables[0].Rows[0]["FYearPeriod"].ToString();
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", ClientYB.rx_sign_no);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = ClientYB.rx_sign_no;
				}
			}
			LogHelper.WriteLog("广州签到流水号", ClientYB.rx_sign_no);
			ClientYB.InitSignNo();
			return true;
		}
		catch (Exception ex)
		{
			string text2 = "业务周期号初始化异常：" + ex.Message;
			LogHelper.WriteLog("业务周期号加载", text2);
			return false;
		}
	}

	public static bool RX_Load(IAppCommon AppCommon, InsureClient ClientYB)
	{
		objAccesser = AppCommon.Accesser;
		objLogInfo = AppCommon.LogInfo;
		objSystemProfile = AppCommon.SystemProfile;
		DataSet YWZQHRecord = new DataSet();
		string text = "";
		try
		{
			if (!职工双通的业务周期号查询(ref YWZQHRecord))
			{
				return false;
			}
			if (YWZQHRecord.Tables[0].Rows.Count <= 0)
			{
				if (!ClientYB.职工双通道_广东省签到_9001())
				{
					ErrorMsg = ClientYB.ErrorMsg;
					return false;
				}
				text = ClientYB.rx_sign_no;
				if (!职工双通道业务周期号保存(text))
				{
					return false;
				}
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", text);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = text;
				}
			}
			else
			{
				ClientYB.rx_sign_no = YWZQHRecord.Tables[0].Rows[0]["FYearPeriod"].ToString();
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", ClientYB.rx_sign_no);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = ClientYB.rx_sign_no;
				}
			}
			LogHelper.WriteLog("广东省职工签到流水号", ClientYB.rx_sign_no);
			ClientYB.InitSignNo();
			return true;
		}
		catch (Exception ex)
		{
			string text2 = "业务周期号初始化异常：" + ex.Message;
			LogHelper.WriteLog("业务周期号加载", text2);
			return false;
		}
	}

	public static bool 业务周期号签退_职工(string FYearPeriod)
	{
		string text = "业务周期号签退_职工";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Update YBMedGDS_FYearPeriod_RX set OutFlag='[签退标志]',OutDate='[签退日期]'");
			stringBuilder.AppendLine("where FYearPeriod='[业务周期号]'");
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			text = "YBRomens广东省医保-业务周期号签退";
			Hashtable hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			string text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[业务周期号]", FYearPeriod);
			text2 = text2.Replace("[签退标志]", "1");
			text2 = text2.Replace("[签退日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + "失败：" + objAccesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static bool 职工双通的业务周期号查询(ref DataSet YWZQHRecord)
	{
		string text = "YBRomens广东省医保-职工双通的业务周期号查询";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select Guid,SubBH,BillDate,LogInGuid,FYearPeriod,InFlag,InDate,OutFlag,OutDate");
				stringBuilder.AppendLine("From YBMedGDS_FYearPeriod_RX");
				stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillDate='[单据日期]' ");
				stringBuilder.AppendLine("and LogInGuid='[登录人员]' and isnull(InFlag,'0')='1' and Isnull(OutFlag,'0')='0'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select Guid,SubBH,BillDate,LogInGuid,FYearPeriod,InFlag,InDate,OutFlag,OutDate");
				stringBuilder.AppendLine("From YBMedGDS_FYearPeriod_RX");
				stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillDate='[单据日期]' ");
				stringBuilder.AppendLine("and LogInGuid='[登录人员]' and nvl(InFlag,'0')='1' and nvl(OutFlag,'0')='0'");
			}
			Hashtable hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			string text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[登录人员]", objLogInfo.UserCode);
			YWZQHRecord = objAccesser.GetDataSet(text2);
			LogHelper.WriteLog("职工签到流水号查询语句", text2);
			if (YWZQHRecord.Tables[0].Rows.Count > 0)
			{
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, DateTime.Now.ToString("yyyyMMdd"), "FYearPeriod", (emCashType)4, (object)YWZQHRecord);
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static bool 职工双通道业务周期号保存(string FYearPeriod)
	{
		string text = "职工双通道业务周期号保存";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Insert Into YBMedGDS_FYearPeriod_RX ");
			stringBuilder.AppendLine("(Guid,SubBH,BillDate,LogInGuid,FYearPeriod,InFlag,InDate,OutFlag,");
			stringBuilder.AppendLine("OutDate)");
			stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[单据日期]','[登录人员]','[业务周期号]','[签到标志]','[签到日期]','[签退标志]',");
			stringBuilder.AppendLine("'[签退日期]')");
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			text = "YBRomens广东省医保-职工双通道业务周期号保存";
			Hashtable hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			string text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[内码]", objLogInfo.OrgGuid + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + objLogInfo.UserCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[登录人员]", objLogInfo.UserCode);
			text2 = text2.Replace("[业务周期号]", FYearPeriod);
			text2 = text2.Replace("[签到标志]", "1");
			text2 = text2.Replace("[签到日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			text2 = text2.Replace("[签退标志]", "0");
			text2 = text2.Replace("[签退日期]", " ");
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + "失败:" + objAccesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static bool Load(IAppCommon AppCommon, InsureClient ClientYB)
	{
		DataSet YWZQHRecord = new DataSet();
		string text = "";
		try
		{
			objAccesser = AppCommon.Accesser;
			objLogInfo = AppCommon.LogInfo;
			objSystemProfile = AppCommon.SystemProfile;
			if (!药店结算业务周期号查询(ref YWZQHRecord))
			{
				return false;
			}
			if (YWZQHRecord.Tables[0].Rows.Count <= 0)
			{
				if (!ClientYB.签到_9001())
				{
					ErrorMsg = ClientYB.ErrorMsg;
					return false;
				}
				text = ClientYB.sign_no;
				if (!药店结算业务周期号保存(text))
				{
					return false;
				}
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", text);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = text;
				}
			}
			else
			{
				ClientYB.sign_no = YWZQHRecord.Tables[0].Rows[0]["FYearPeriod"].ToString();
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", ClientYB.sign_no);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = ClientYB.sign_no;
				}
			}
			LogHelper.WriteLog("签到流水号", ClientYB.sign_no);
			ClientYB.InitSignNo();
			return true;
		}
		catch (Exception ex)
		{
			string text2 = "业务周期号初始化异常：" + ex.Message;
			LogHelper.WriteLog("业务周期号加载", text2);
			return false;
		}
	}

	public static bool GZ_Load(IAppCommon AppCommon, InsureClient ClientYB)
	{
		DataSet YWZQHRecord = new DataSet();
		string text = "";
		try
		{
			objAccesser = AppCommon.Accesser;
			objLogInfo = AppCommon.LogInfo;
			objSystemProfile = AppCommon.SystemProfile;
			if (!药店结算业务周期号查询(ref YWZQHRecord))
			{
				return false;
			}
			if (YWZQHRecord.Tables[0].Rows.Count <= 0)
			{
				if (!ClientYB.广州_签到_9001(objSystemProfile.ListKey["GDSSZ_SignID"], objSystemProfile.ListKey["GDSSZ_SignPDW"], objSystemProfile.ListKey["ProCode"]))
				{
					ErrorMsg = ClientYB.ErrorMsg;
					return false;
				}
				text = ClientYB.sign_no;
				if (!药店结算业务周期号保存(text))
				{
					return false;
				}
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", text);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = text;
				}
			}
			else
			{
				ClientYB.sign_no = YWZQHRecord.Tables[0].Rows[0]["FYearPeriod"].ToString();
				if (!AppCommon.SystemProfile.ListKey.ContainsKey("FYearPeriod"))
				{
					AppCommon.SystemProfile.ListKey.Add("FYearPeriod", ClientYB.sign_no);
				}
				else
				{
					AppCommon.SystemProfile.ListKey["FYearPeriod"] = ClientYB.sign_no;
				}
			}
			LogHelper.WriteLog("签到流水号", ClientYB.sign_no);
			ClientYB.InitSignNo();
			return true;
		}
		catch (Exception ex)
		{
			string text2 = "业务周期号初始化异常：" + ex.Message;
			LogHelper.WriteLog("业务周期号加载", text2);
			return false;
		}
	}

	public static bool 业务周期号签退(string FYearPeriod)
	{
		string text = "业务周期号签退";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Update YBMedGDS_FYearPeriod set OutFlag='[签退标志]',OutDate='[签退日期]'");
			stringBuilder.AppendLine("where FYearPeriod='[业务周期号]'");
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			text = "YBRomens广东省医保-业务周期号签退";
			Hashtable hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			string text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[业务周期号]", FYearPeriod);
			text2 = text2.Replace("[签退标志]", "1");
			text2 = text2.Replace("[签退日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + "失败：" + objAccesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static bool 药店结算业务周期号查询(ref DataSet YWZQHRecord)
	{
		string text = "YBRomens广东省医保-业务周期号查询";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select Guid,SubBH,BillDate,LogInGuid,FYearPeriod,InFlag,InDate,OutFlag,OutDate");
				stringBuilder.AppendLine("From YBMedGDS_FYearPeriod");
				stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillDate='[单据日期]' ");
				stringBuilder.AppendLine("and LogInGuid='[登录人员]' and isnull(InFlag,'0')='1' and Isnull(OutFlag,'0')='0'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select Guid,SubBH,BillDate,LogInGuid,FYearPeriod,InFlag,InDate,OutFlag,OutDate");
				stringBuilder.AppendLine("From YBMedGDS_FYearPeriod");
				stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillDate='[单据日期]' ");
				stringBuilder.AppendLine("and LogInGuid='[登录人员]' and nvl(InFlag,'0')='1' and nvl(OutFlag,'0')='0'");
			}
			Hashtable hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			string text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[登录人员]", objLogInfo.UserCode);
			YWZQHRecord = objAccesser.GetDataSet(text2);
			if (YWZQHRecord.Tables[0].Rows.Count > 0)
			{
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, DateTime.Now.ToString("yyyyMMdd"), "FYearPeriod", (emCashType)4, (object)YWZQHRecord);
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static bool 药店结算业务周期号保存(string FYearPeriod)
	{
		string text = "YBRomens广东省医保-业务周期号保存";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Insert Into YBMedGDS_FYearPeriod");
			stringBuilder.AppendLine("(Guid,SubBH,BillDate,LogInGuid,FYearPeriod,InFlag,InDate,OutFlag,");
			stringBuilder.AppendLine("OutDate)");
			stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[单据日期]','[登录人员]','[业务周期号]','[签到标志]','[签到日期]','[签退标志]',");
			stringBuilder.AppendLine("'[签退日期]')");
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			Hashtable hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			string text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[内码]", objLogInfo.OrgGuid + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + objLogInfo.UserCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[登录人员]", objLogInfo.UserCode);
			text2 = text2.Replace("[业务周期号]", FYearPeriod);
			text2 = text2.Replace("[签到标志]", "1");
			text2 = text2.Replace("[签到日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			text2 = text2.Replace("[签退标志]", "0");
			text2 = text2.Replace("[签退日期]", " ");
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + "失败:" + objAccesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static void AddMsgID_FYearPeriod(string MsgID, string FYearPeriod, DataSet DataList)
	{
		foreach (DataTable table in DataList.Tables)
		{
			table.Columns.Add("消息号ID", typeof(string));
			table.Columns.Add("业务周期号", typeof(string));
			foreach (DataRow row in table.Rows)
			{
				row["消息号ID"] = MsgID;
				row["业务周期号"] = FYearPeriod;
			}
			table.AcceptChanges();
		}
	}
}
