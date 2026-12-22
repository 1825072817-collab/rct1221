using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public abstract class POSAccesserCommon
{
	protected bool InitFlag = false;

	public string ErrorMsg = "";

	protected string MedCode = "";

	protected string MedName = "";

	protected ILogInfo objLogInfo = null;

	protected IDBAccesser objAccesser = null;

	protected ISystemProfile objSystemProfile = null;

	protected Hashtable htResult = new Hashtable();

	protected Dictionary<string, string> MDataKey = new Dictionary<string, string>();

	public Dictionary<string, string> OpenQuery = new Dictionary<string, string>();

	public Hashtable ReturnHash
	{
		get
		{
			return htResult;
		}
		set
		{
			htResult = value;
		}
	}

	public POSAccesserCommon()
	{
	}

	public abstract bool InitChild();

	public bool Init(string MedCode, string MedName, IAppCommon AppCommon)
	{
		try
		{
			ErrorMsg = "";
			if (InitFlag)
			{
				return true;
			}
			LogHelper.WriteLog("【POSAccesserCommon基类Init】初始化", "开始");
			this.MedCode = MedCode;
			this.MedName = MedName;
			objLogInfo = AppCommon.LogInfo;
			objSystemProfile = AppCommon.SystemProfile;
			objAccesser = AppCommon.Accesser;
			InitFlag = true;
			LogHelper.WriteLog("【POSAccesserCommon基类Init】初始化", "结束");
			return InitChild();
		}
		catch (Exception ex)
		{
			ErrorMsg = "【POSAccesser基类Init】初始化异常：" + ex.Message;
			return false;
		}
	}

	public bool ReInit(string MedCode, string MedName, IAppCommon AppCommon)
	{
		try
		{
			ErrorMsg = "";
			LogHelper.WriteLog("【POSAccesserCommon基类ReInit】初始化", "开始");
			this.MedCode = MedCode;
			this.MedName = MedName;
			objLogInfo = AppCommon.LogInfo;
			objSystemProfile = AppCommon.SystemProfile;
			objAccesser = AppCommon.Accesser;
			InitFlag = true;
			LogHelper.WriteLog("【POSAccesserCommon基类ReInit】初始化", "结束");
			return InitChild();
		}
		catch (Exception ex)
		{
			ErrorMsg = "【POSAccesser基类Init】初始化异常：" + ex.Message;
			return false;
		}
	}

	protected string DataSQLReplace(string dataSQL)
	{
		dataSQL = dataSQL.Replace("[组织机构内码]", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("[组织机构代码]", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("[门店编码]", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("[门店编号]", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("{组织机构内码}", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("{组织机构代码}", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("{门店编码}", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("{门店编号}", objLogInfo.OrgGuid);
		dataSQL = dataSQL.Replace("[用户内码]", objLogInfo.UserRealGuid);
		dataSQL = dataSQL.Replace("[用户代码]", objLogInfo.UserCode);
		dataSQL = dataSQL.Replace("{用户内码}", objLogInfo.UserRealGuid);
		dataSQL = dataSQL.Replace("{用户代码}", objLogInfo.UserCode);
		return dataSQL;
	}

	public bool GetBillType(string FBillNo, ref string FBillType, ref string FBillTypeName)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "YBRomens" + MedName + "医保-销售单据类型界定";
			string RetDataSQL = "";
			MDataKey.Clear();
			MDataKey.Add("[门店编号]", objLogInfo.OrgGuid);
			MDataKey.Add("[单据编号]", FBillNo);
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("select SUM(B.AmountTax) as JE");
			stringBuilder.AppendLine("from POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid");
			stringBuilder.AppendLine("Where A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			bool msqlData = GetMsqlData(text, RetDataSQL, "");
			DataSet dataSet = (DataSet)ReturnHash["Data"];
			if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0 || dataSet.Tables[0].Rows[0]["JE"] == null || dataSet.Tables[0].Rows[0]["JE"] == DBNull.Value)
			{
				ErrorMsg = "获取销售记录数等于零";
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			if (decimal.Parse(dataSet.Tables[0].Rows[0]["JE"].ToString()) < 0m)
			{
				FBillType = "7";
			}
			else
			{
				FBillType = "5";
			}
			if (FBillType.Equals("5"))
			{
				FBillTypeName = "零售出库";
			}
			else if (FBillType.Equals("7"))
			{
				FBillTypeName = "零售退回";
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "判断单据类型异常：" + ex.Message;
			LogHelper.WriteLog("判断单据类型", ErrorMsg);
			return false;
		}
	}

	public void GetOpenSQL(string FDefineName, string DataSQL, ref string RetDataSQL)
	{
		ErrorMsg = "";
		Hashtable hashtable = new Hashtable();
		if (!OpenQuery.ContainsKey(FDefineName))
		{
			hashtable = objAccesser.OpenSQL(FDefineName, DataSQL);
			RetDataSQL = hashtable["SelectSQL"].ToString();
		}
		else
		{
			RetDataSQL = OpenQuery[FDefineName];
		}
	}

	public void Replace_MDataKey(ref string DataSQL)
	{
		foreach (KeyValuePair<string, string> item in MDataKey)
		{
			DataSQL = DataSQL.Replace(item.Key, item.Value);
		}
	}

	public void Replace_MsqlByDataRow(DataRow ItemRow, ref string DataSQL)
	{
		DataSQL = AccesserHelperUtils.ReplaceColumnNameSQL(DataSQL, ItemRow);
	}

	public void LogMSQL(string FName, ArrayList ListSQL)
	{
		string text = AccesserHelperUtils.ConvertArrayListToString(ListSQL);
		LogHelper.WriteLog(FName, text);
	}

	public bool GetMsqlData(string FName, string DataSQL, string HiddenCols)
	{
		try
		{
			ReturnHash.Clear();
			Hashtable hashtable = new Hashtable();
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(FName, hashtable, DataSQL, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				return false;
			}
			string[] array = HiddenCols.Split(new char[1] { ',' });
			string[] array2 = array;
			foreach (string name in array2)
			{
				if (dataSet.Tables[0].Columns.Contains(name))
				{
					dataSet.Tables[0].Columns[name].ExtendedProperties["Hidden"] = "1";
				}
			}
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool ExecMsql(string FName, ArrayList ListSQL)
	{
		if (objAccesser.ExecArrayList(FName, ListSQL))
		{
			return true;
		}
		ErrorMsg = objAccesser.ErrorMsg;
		LogHelper.WriteLog(FName, ErrorMsg);
		return false;
	}

	public void Add_CommonColumns(DataTable DataSource, string FCardType, string FBillNo, string FBillType, string FRecCode, string FBillCode)
	{
		if (!DataSource.Columns.Contains("门店编号"))
		{
			DataSource.Columns.Add("门店编号", typeof(string));
		}
		if (!DataSource.Columns.Contains("单据编号"))
		{
			DataSource.Columns.Add("单据编号", typeof(string));
		}
		if (!DataSource.Columns.Contains("流水号"))
		{
			DataSource.Columns.Add("流水号", typeof(string));
		}
		if (!DataSource.Columns.Contains("单据类型"))
		{
			DataSource.Columns.Add("单据类型", typeof(string));
		}
		if (!DataSource.Columns.Contains("定点编号"))
		{
			DataSource.Columns.Add("定点编号", typeof(string));
		}
		if (!DataSource.Columns.Contains("医疗类别"))
		{
			DataSource.Columns.Add("医疗类别", typeof(string));
		}
		if (!DataSource.Columns.Contains("门诊住院号"))
		{
			DataSource.Columns.Add("门诊住院号", typeof(string));
		}
		if (!DataSource.Columns.Contains("结算单号"))
		{
			DataSource.Columns.Add("结算单号", typeof(string));
		}
		foreach (DataRow row in DataSource.Rows)
		{
			row["门店编号"] = objLogInfo.OrgGuid;
			row["单据编号"] = FBillNo;
			row["单据类型"] = FBillType;
			row["定点编号"] = objSystemProfile.AppOrgID;
			row["门诊住院号"] = FRecCode;
			row["结算单号"] = FBillCode;
			row["医疗类别"] = FCardType;
		}
		DataSource.AcceptChanges();
	}

	public bool ExecPub_Procedure(string FName, string FBillNo, string ProcName)
	{
		try
		{
			LogHelper.WriteLog(FName, "执行存储过程:" + ProcName);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", objLogInfo.OrgGuid);
			dictionary.Add("BillGuid", FBillNo);
			if (!objAccesser.ExecListProcNo(FName, ProcName, dictionary))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, "执行存储过程【" + ProcName + "】【" + FBillNo + "】失败：" + objAccesser.ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(FName, "执行存储过程【" + ProcName + "】【" + FBillNo + "】成功");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "执行存储过程【" + ProcName + "】【" + FBillNo + "】 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return true;
		}
	}

	protected bool OpenSQLData(string DataSelectTypeGuid, string DefaultSQL)
	{
		ErrorMsg = "";
		try
		{
			Hashtable hashtable = objAccesser.OpenSQL(DataSelectTypeGuid, DefaultSQL);
			string dataSQL = hashtable["SelectSQL"].ToString();
			dataSQL = DataSQLReplace(dataSQL);
			DataSet dataSet = new DataSet();
			Hashtable hashtable2 = new Hashtable();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable2, dataSQL, ref dataSet))
			{
				if (objAccesser.ErrorMsg == "")
				{
					ErrorMsg = "【" + DataSelectTypeGuid + "】失败!";
				}
				else
				{
					ErrorMsg = objAccesser.ErrorMsg;
				}
				LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "执行【" + DataSelectTypeGuid + "】异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}

	private void AddProcPara(DataTable dtPara, string KeyName, string KeyValue)
	{
		DataRow dataRow = null;
		dataRow = dtPara.NewRow();
		dataRow["KeyName"] = KeyName;
		dataRow["KeyValue"] = KeyValue;
		dtPara.Rows.Add(dataRow);
	}

	public bool ExecProc(string OperationType, string ProcName, string BillGuid)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SubBH", objLogInfo.OrgGuid);
		dictionary.Add("BillGuid", BillGuid);
		return ExecProc(OperationType, ProcName, dictionary);
	}

	public bool ExecProc(string OperationType, string ProcName, Dictionary<string, string> ParaList)
	{
		ErrorMsg = "";
		try
		{
			DataTable dataTable = DataTableUtils.CreateDT("Para", "KeyName,KeyValue");
			foreach (KeyValuePair<string, string> Para in ParaList)
			{
				AddProcPara(dataTable, Para.Key, Para.Value);
			}
			if (!objAccesser.ExecListProcNo(OperationType, ProcName, dataTable))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog("执行存储过程【" + ProcName + "】失败", ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "执行存储过程【" + ProcName + "】异常：" + ex.Message;
			return false;
		}
	}

	public virtual bool DataItem(string DataSelectTypeGuid)
	{
		ErrorMsg = "";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			string text = "";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DataType,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code+','+Name as DisplayMember   ");
				stringBuilder.AppendLine("from YBMedComDataItem Where YBCode='[医保类型]'  Order by DataType,Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DataType,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code||','||Name as DisplayMember   ");
				stringBuilder.AppendLine("from YBMedComDataItem Where YBCode='[医保类型]'   Order by DataType,Code");
			}
			if (!OpenQuery.ContainsKey(DataSelectTypeGuid))
			{
				hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
				text = hashtable2["SelectSQL"].ToString();
			}
			else
			{
				text = OpenQuery[DataSelectTypeGuid];
			}
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			text = text.Replace("[医保类型]", MedCode);
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(DataSelectTypeGuid, text + "   " + ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = DataSelectTypeGuid + "异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}

	public virtual bool GetDoctor(string DataSelectTypeGuid)
	{
		ErrorMsg = "";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			string text = "";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code+','+Name as DisplayMember");
				stringBuilder.AppendLine("from YBMedComDoctor Where YBCode='[医保类型]'  and  OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code||','||Name as DisplayMember");
				stringBuilder.AppendLine("from YBMedComDoctor Where YBCode='[医保类型]'  and OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			if (!OpenQuery.ContainsKey(DataSelectTypeGuid))
			{
				hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
				text = hashtable2["SelectSQL"].ToString();
			}
			else
			{
				text = OpenQuery[DataSelectTypeGuid];
			}
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			text = text.Replace("[医保类型]", MedCode);
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(DataSelectTypeGuid, text + "   " + ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = DataSelectTypeGuid + "异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}

	public virtual bool GetRoom(string DataSelectTypeGuid)
	{
		ErrorMsg = "";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			string text = "";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code+','+Name as DisplayMember");
				stringBuilder.AppendLine("from YBMedComRoom Where YBCode='[医保类型]' and  OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code||','||Name as DisplayMember");
				stringBuilder.AppendLine("from YBMedComRoom Where YBCode='[医保类型]' and OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			if (!OpenQuery.ContainsKey(DataSelectTypeGuid))
			{
				hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
				text = hashtable2["SelectSQL"].ToString();
			}
			else
			{
				text = OpenQuery[DataSelectTypeGuid];
			}
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			text = text.Replace("[医保类型]", MedCode);
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(DataSelectTypeGuid, text + "   " + ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = DataSelectTypeGuid + "异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}

	public virtual bool GetDRCODG(string DataSelectTypeGuid)
	{
		ErrorMsg = "";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			string text = "";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DRCODG as 编码,DRNAME as 名称");
				stringBuilder.AppendLine("from YBMEDCOMDRCODG Where SUBBH='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by DRCODG");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DRCODG as 编码,DRNAME as 名称");
				stringBuilder.AppendLine("from YBMEDCOMDRCODG Where SUBBH='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by DRCODG");
			}
			if (!OpenQuery.ContainsKey(DataSelectTypeGuid))
			{
				hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
				text = hashtable2["SelectSQL"].ToString();
			}
			else
			{
				text = OpenQuery[DataSelectTypeGuid];
			}
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(DataSelectTypeGuid, text + "   " + ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = DataSelectTypeGuid + "异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}

	public virtual bool GetMedKind(string DataSelectTypeGuid)
	{
		ErrorMsg = "";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			string text = "";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code+','+Name as DisplayMember");
				stringBuilder.AppendLine("from YBMedComBalanceCode Where YBCode='[医保类型]' and OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("Code,Name,Code as ValueMember,Code||','||Name as DisplayMember");
				stringBuilder.AppendLine("from YBMedComBalanceCode Where YBCode='[医保类型]' and OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			if (!OpenQuery.ContainsKey(DataSelectTypeGuid))
			{
				hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
				text = hashtable2["SelectSQL"].ToString();
			}
			else
			{
				text = OpenQuery[DataSelectTypeGuid];
			}
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			text = text.Replace("[医保类型]", MedCode);
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(DataSelectTypeGuid, text + "   " + ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = DataSelectTypeGuid + "异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}

	public virtual bool GetJS(string BillNo, string DataSelectTypeGuid)
	{
		ReturnHash.Clear();
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		hashtable["流水号"] = BillNo;
		hashtable["门店编号"] = objLogInfo.OrgGuid;
		stringBuilder.AppendLine("Select SUBBH, BILLNO, BILLTYPE, RECCODE, BILLCODE, DATATYPE, FEEAMT, FEEVALID, POOLAMT, INSACCAMT, ");
		stringBuilder.AppendLine("CARDINFO, BUDGETINFO, CANCELFLAG, BILLDATE, LSH");
		stringBuilder.AppendLine("From YBMedComBalance ");
		stringBuilder.AppendLine("Where YBCode='[医保类型]' and  SubBH='[门店编号]' and   BillNo='[流水号]' and   BillType In('5','10') and DataType='结算'  ");
		Hashtable hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
		string text = hashtable2["SelectSQL"].ToString();
		text = text.Replace("[医保类型]", MedCode);
		if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			ErrorMsg = "余额表结算选择 获取为NULL值，不允医保刷卡！";
			return false;
		}
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = "余额表结算选择 获取为空值，不允销售下单记账！";
			return false;
		}
		htResult["OK"] = "1";
		htResult["Data"] = dataSet.Copy();
		return true;
	}

	public virtual bool JSCheck(string BillNo, string DataSelectTypeGuid)
	{
		string text = "【单据编号:" + BillNo + "】";
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		hashtable["流水号"] = BillNo;
		hashtable["门店编号"] = objLogInfo.OrgGuid;
		stringBuilder.AppendLine("select RecCode,BillCode,DataType  ");
		stringBuilder.AppendLine(" From YBMedComBalance  ");
		stringBuilder.AppendLine("Where  SubBH='[门店编号]' and   BillNo='[流水号]' and   BillType In('5','10') and DataType='结算'  ");
		Hashtable hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
		string text2 = hashtable2["SelectSQL"].ToString();
		text2 = text2.Replace("[医保类型]", MedCode);
		if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text2, ref dataSet))
		{
			ErrorMsg = text + " 获取结算明细失败： " + objAccesser.ErrorMsg;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			ErrorMsg = text + " 销售数据检测【结算】 获取为NULL值，检测失败！ ";
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			ErrorMsg = text + " 已经结算，不允许进行医保刷卡！ ";
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
		return true;
	}

	public virtual void RecCodeRule(string AppValue, int MaxPlaceValue, int RecNo, ref string NewRecNo)
	{
		NewRecNo = AppValue + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RecNo.ToString().PadLeft(MaxPlaceValue.ToString().Length, '0');
	}

	private string ReplaceSaleKey(string DataSQL, string BillNo, string RecCode, string SellOutGuid)
	{
		DataSQL = DataSQL.Replace("[主表内码]", SellOutGuid);
		DataSQL = DataSQL.Replace("[门诊流水号]", RecCode);
		DataSQL = DataSQL.Replace("[门店编号]", objLogInfo.OrgGuid);
		DataSQL = DataSQL.Replace("[单据编号]", BillNo);
		return DataSQL;
	}

	public virtual bool SaveSaleMX(string BillNo, string RecCode, string ZBDeleteType, string ZBInsertType, string MainDelete, string MainInsert, string MXDeleteType, string MXInsertType, string DetailDelete, string DetailInsert)
	{
		try
		{
			string text = "";
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			text = ((!(RecCode.Trim() == "")) ? (objLogInfo.OrgCode + "_" + BillNo + "_" + RecCode) : (objLogInfo.OrgCode + "_" + BillNo));
			if (MainDelete.ToString().Trim() == "")
			{
				stringBuilder.Clear();
				MainDelete = "Delete From YBMedComSellOut Where Guid='[主表内码]'";
				hashtable = objAccesser.OpenSQL(ZBDeleteType, MainDelete);
				MainDelete = hashtable["SelectSQL"].ToString();
			}
			if (MainInsert.ToString().Trim() == "")
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("Insert Into YBMedComSellOut");
				stringBuilder.AppendLine("(Guid, SubBH, BillNo, BillDate, BillTime, BillType, RecCode, BillCode, OperatorGuid)");
				stringBuilder.AppendLine("Select '[主表内码]' Guid,BranchGuid as SubBH,BillNo,BillDate,BillTime,BillType,'[门诊流水号]','[门诊流水号]',OperatorGuid");
				stringBuilder.AppendLine("from POSSellOut");
				stringBuilder.AppendLine("Where BranchGuid='[门店编号]' and BillNo='[单据编号]'");
				MainInsert = stringBuilder.ToString();
				hashtable = objAccesser.OpenSQL(ZBInsertType, MainInsert);
				MainInsert = hashtable["SelectSQL"].ToString();
			}
			if (DetailDelete.ToString().Trim() == "")
			{
				stringBuilder.Clear();
				DetailDelete = "Delete From YBMedComSellOutDetail Where SellOutGuid='[主表内码]'";
				hashtable = objAccesser.OpenSQL(MXDeleteType, DetailDelete);
				DetailDelete = hashtable["SelectSQL"].ToString();
			}
			if (DetailInsert.ToString().Trim() == "")
			{
				stringBuilder.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
				{
					stringBuilder.AppendLine("Insert Into YBMedComSellOutDetail");
					stringBuilder.AppendLine("(Guid, SellOutGuid, EmployeeGuid, DetailNo, HH,AuxQuantity, UnitPriceTax, AmountTax, PH, PCDH)");
					stringBuilder.AppendLine("Select '[主表内码]'+'_'+A.DetailNo,'[主表内码]' as  SellOutGuid,A.EmployeeGuid as EmployeeGuid, A.DetailNo,A.MaterielGuid as  HH,");
					stringBuilder.AppendLine("A.AuxQuantity, A.UnitPriceTax, A.AmountTax,isnull(A.BatchNo,'') PH, isnull(A.BatchNumber,'') PCDH");
					stringBuilder.AppendLine("From POSSellOutDetail A Inner Join POSSellOut B On A.SellOutGuid=B.Guid");
					stringBuilder.AppendLine("Inner Join YW_KCK C on A.MaterielGuid=C.HH\t\t");
					stringBuilder.AppendLine("Where B.BranchGuid='[门店编号]' and B.BillNo='[单据编号]'");
				}
				else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
					stringBuilder.AppendLine("Insert Into YBMedComSellOutDetail");
					stringBuilder.AppendLine("(Guid, SellOutGuid, EmployeeGuid, DetailNo, HH,AuxQuantity, UnitPriceTax, AmountTax, PH, PCDH)");
					stringBuilder.AppendLine("Select '[主表内码]'||'_'||A.DetailNo,'[主表内码]' as  SellOutGuid,A.EmployeeGuid as EmployeeGuid, A.DetailNo,A.MaterielGuid as  HH,");
					stringBuilder.AppendLine("A.AuxQuantity, A.UnitPriceTax, A.AmountTax,nvl(A.BatchNo,'') PH, nvl(A.BatchNumber,'') PCDH");
					stringBuilder.AppendLine("From POSSellOutDetail A Inner Join POSSellOut B On A.SellOutGuid=B.Guid");
					stringBuilder.AppendLine("Inner Join YW_KCK C on A.MaterielGuid=C.HH\t\t");
					stringBuilder.AppendLine("Where B.BranchGuid='[门店编号]' and B.BillNo='[单据编号]'");
				}
				DetailInsert = stringBuilder.ToString();
				hashtable = objAccesser.OpenSQL(MXInsertType, DetailInsert);
				DetailInsert = hashtable["SelectSQL"].ToString();
			}
			ArrayList arrayList = new ArrayList();
			MainDelete = ReplaceSaleKey(MainDelete, BillNo, RecCode, text);
			arrayList.Add(MainDelete);
			DetailDelete = ReplaceSaleKey(DetailDelete, BillNo, RecCode, text);
			arrayList.Add(DetailDelete);
			MainInsert = ReplaceSaleKey(MainInsert, BillNo, RecCode, text);
			arrayList.Add(MainInsert);
			DetailInsert = ReplaceSaleKey(DetailInsert, BillNo, RecCode, text);
			arrayList.Add(DetailInsert);
			string text2 = AccesserHelperUtils.ConvertArrayListToString(arrayList);
			LogHelper.WriteLog("销售明细保存", text2);
			if (!objAccesser.ExecArrayList("销售明细保存", arrayList))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				return false;
			}
			ErrorMsg = "";
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "保存销售明细异常：" + ex.Message;
			LogHelper.WriteLog("保存销售明细", ErrorMsg);
			return false;
		}
	}

	public virtual bool SaveSaleMX(string BillNo, string RecCode, string ZBDeleteType, string ZBInsertType, string MXDeleteType, string MXInsertType)
	{
		return SaveSaleMX(BillNo, RecCode, ZBDeleteType, ZBInsertType, "", "", MXDeleteType, MXInsertType, "", "");
	}

	public virtual bool CreateRecCode(string AppKey, string AppValue, int MaxPlaceValue, string BillNo, string BillProc, ref string NewRecCode)
	{
		ErrorMsg = "";
		try
		{
			if (!UpdateDataType("初始化", BillNo, "5", "初始化", "", "", "", "", 0m, 0m, 0m, 0m, "", "", "", ""))
			{
				return false;
			}
			int num = int.Parse(objAccesser.GetSystemProfile(AppKey + "BillNo", "1", "就诊门诊编号"));
			string text = "";
			if (num >= MaxPlaceValue)
			{
				text = objAccesser.UpdateSystemProfile(AppKey + "BillNo", "1", "就诊门诊编号");
				if (text.Equals("1"))
				{
					ErrorMsg = "更新门诊流水号失败-1：" + objAccesser.ErrorMsg;
					LogHelper.WriteLog("CreateRecCode-生成门诊流水号", ErrorMsg);
					return false;
				}
				num = 1;
			}
			text = objAccesser.UpdateSystemProfile(AppKey + "BillNo", (num + 1).ToString(), "就诊门诊编号");
			if (text.Equals("1"))
			{
				ErrorMsg = "更新门诊流水号失败-2：" + objAccesser.ErrorMsg;
				LogHelper.WriteLog("CreateRecCode-生成门诊流水号", ErrorMsg);
				return false;
			}
			RecCodeRule(AppValue, MaxPlaceValue, num, ref NewRecCode);
			string text2 = "update YBMedComBalance Set RecCode='" + NewRecCode + "'  where BillNo='" + BillNo + "' and SubBH='" + objLogInfo.OrgGuid + "'";
			text = objAccesser.ExecSql(text2);
			if (text.ToString().Trim() != "")
			{
				ErrorMsg = text;
				LogHelper.WriteLog("CreateRecCode-生成门诊流水号失败：", ErrorMsg);
				return false;
			}
			if (BillProc.ToString().Trim() != "")
			{
				LogHelper.WriteLog("执行自定义存储过程【" + BillProc + "】", "");
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("SubBH", objLogInfo.OrgGuid);
				dictionary.Add("BillGuid", BillNo);
				if (!objAccesser.ExecListProcNo("执行自定义存储过程【" + BillProc + "】", BillProc, dictionary))
				{
					ErrorMsg = "执行自定义存储过程【" + BillProc + "】失败：" + objAccesser.ErrorMsg;
					LogHelper.WriteLog("执行自定义存储过程【" + BillProc + "】", ErrorMsg);
					return false;
				}
			}
			string text3 = "select RecCode from YBMedComBalance Where BillNo='" + BillNo + "' and SubBH='" + objLogInfo.OrgGuid + "' ";
			DataSet dataSet = new DataSet();
			objAccesser.GetDataBySQL("生成门诊单据号", new Hashtable(), text3, ref dataSet);
			if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "生成门诊单据号失败，请联系雨人工程师查询确认！";
				return false;
			}
			if (dataSet.Tables[0].Rows[0]["RecCode"].ToString() == "")
			{
				ErrorMsg = "生成门诊流水号为空值，请联系雨人工程师查询确认！";
				return false;
			}
			htResult["RecCode"] = dataSet.Tables[0].Rows[0]["RecCode"].ToString();
			htResult["OK"] = "1";
			NewRecCode = dataSet.Tables[0].Rows[0]["RecCode"].ToString();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "生成门诊流水号异常：" + ex.Message;
			return false;
		}
	}

	public virtual bool SaveSaleRecord(string BillNo, string RecCode, string BillProc)
	{
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			StringBuilder stringBuilder = new StringBuilder("");
			Hashtable hashtable = new Hashtable();
			text = "YBRomens" + MedName + "-销售主表备份";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedComSellOut(Guid, SubBH, BillNo, BillDate, BillTime, BillType, RecCode, BillCode, OperatorGuid)");
				stringBuilder.AppendLine("Select BranchGuid+'_'+BillNo as Guid,BranchGuid as SubBH,BillNo,BillDate,BillTime,BillType,'[门诊流水号]','[门诊流水号]',OperatorGuid");
				stringBuilder.AppendLine("from POSSellOut");
				stringBuilder.AppendLine("Where BranchGuid='[门店内码]' and BillNo='[单据编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedComSellOut(Guid, SubBH, BillNo, BillDate, BillTime, BillType, RecCode, BillCode, OperatorGuid)");
				stringBuilder.AppendLine("Select BranchGuid||'_'||BillNo as Guid,BranchGuid as SubBH,BillNo,BillDate,BillTime,BillType,'[门诊流水号]','[门诊流水号]',OperatorGuid");
				stringBuilder.AppendLine("from POSSellOut");
				stringBuilder.AppendLine("Where BranchGuid='[门店内码]' and BillNo='[单据编号]'");
			}
			hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text = "YBRomens" + MedName + "-销售子表备份";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedComSellOutDetail");
				stringBuilder.AppendLine("(");
				stringBuilder.AppendLine("Guid, SellOutGuid, EmployeeGuid, DetailNo, ItemType, ItemDetailType, HH, C_YBSPBH, C_YBMC, C_YBBH, ");
				stringBuilder.AppendLine("AuxQuantity, UnitPriceTax, AmountTax, PH, PCDH");
				stringBuilder.AppendLine(")");
				stringBuilder.AppendLine("Select newid() as  Guid,B.BranchGuid+'_'+B.BillNo as  SellOutGuid,A.EmployeeGuid as EmployeeGuid, A.DetailNo,'' ItemType,'' as ItemDetailType,");
				stringBuilder.AppendLine("A.MaterielGuid as  HH, isnull(C.HH,' ') as   C_YBSPBH,isnull(C.PM,' ') C_YBMC,isnull(C.BZGG,' ') C_YBBH, ");
				stringBuilder.AppendLine("A.AuxQuantity, A.UnitPriceTax, A.AmountTax,isnull(A.BatchNo,'') PH, isnull(A.BatchNumber,'') PCDH");
				stringBuilder.AppendLine("From POSSellOutDetail A Inner Join POSSellOut B On A.SellOutGuid=B.Guid");
				stringBuilder.AppendLine("Inner Join YW_KCK C on A.MaterielGuid=C.HH\t\t");
				stringBuilder.AppendLine("Where B.BranchGuid='[门店内码]' and B.BillNo='[单据编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedComSellOutDetail");
				stringBuilder.AppendLine("(");
				stringBuilder.AppendLine("Guid, SellOutGuid, EmployeeGuid, DetailNo, ItemType, ItemDetailType, HH, C_YBSPBH, C_YBMC, C_YBBH, ");
				stringBuilder.AppendLine("AuxQuantity, UnitPriceTax, AmountTax, PH, PCDH");
				stringBuilder.AppendLine(")");
				stringBuilder.AppendLine("Select sys_guid() as  Guid,B.BranchGuid||'_'||B.BillNo as  SellOutGuid,A.EmployeeGuid as EmployeeGuid, A.DetailNo,' ' ItemType,' ' as ItemDetailType,");
				stringBuilder.AppendLine("A.MaterielGuid as  HH, ' ' as   C_YBSPBH,' ' C_YBMC,' ' C_YBBH, ");
				stringBuilder.AppendLine("A.AuxQuantity, A.UnitPriceTax, A.AmountTax,nvl(A.BatchNo,'') PH, nvl(A.BatchNumber,'') PCDH");
				stringBuilder.AppendLine("From POSSellOutDetail A Inner Join POSSellOut B On A.SellOutGuid=B.Guid");
				stringBuilder.AppendLine("Inner Join YW_KCK C on A.MaterielGuid=C.HH");
				stringBuilder.AppendLine("Where B.BranchGuid='[门店编号]' and B.BillNo='[单据编号]'");
			}
			hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			text3 = hashtable["SelectSQL"].ToString();
			ArrayList arrayList = new ArrayList();
			text2 = text2.Replace("[门店内码]", objLogInfo.OrgGuid);
			text2 = text2.Replace("[单据编号]", BillNo);
			text2 = text2.Replace("[门诊流水号]", RecCode);
			text3 = text3.Replace("[门店内码]", objLogInfo.OrgGuid);
			text3 = text3.Replace("[单据编号]", BillNo);
			text3 = text3.Replace("[门诊流水号]", RecCode);
			arrayList.Add(text2);
			arrayList.Add(text3);
			LogHelper.WriteLog("SaveSaleRecord", AccesserHelperUtils.ConvertArrayListToString(arrayList));
			if (!objAccesser.ExecArrayList("销售主子表保存", arrayList))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "SaveSaleRecord 异常：" + ex.Message;
			LogHelper.WriteLog("SaveSaleRecord", ErrorMsg);
			return false;
		}
	}

	public virtual bool GetSUMSale(string DataSelectTypeGuid, string BillNo, ref string SaleAmt)
	{
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder("");
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("select SUM(B.AMOUNTTAX_FT) as Amount ");
			stringBuilder.AppendLine("from POSSellOut A Inner Join YBMed_POSSellOutDetail_JS B On A.Guid=B.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[流水号]' and isnull(A.BillType,'') In ('5','10') ");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("select SUM(B.AMOUNTTAX_FT) as Amount ");
			stringBuilder.AppendLine("from POSSellOut A Inner Join YBMed_POSSellOutDetail_JS B On A.Guid=B.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[流水号]' and nvl(A.BillType,' ') In ('5','10') ");
		}
		Hashtable hashtable = objAccesser.InsertIntoDataSelectDefine(DataSelectTypeGuid, DataSelectTypeGuid, DataSelectTypeGuid, DataSelectTypeGuid, DataSelectTypeGuid, stringBuilder.ToString(), "", "", "");
		string text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[流水号]", BillNo);
		text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
		Hashtable hashtable2 = new Hashtable();
		if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable2, text, ref dataSet))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		SaleAmt = decimal.Parse(dataSet.Tables[0].Rows[0]["Amount"].ToString()).ToString("0.00");
		htResult.Clear();
		htResult["Data"] = dataSet.Copy();
		return true;
	}

	public virtual bool UpdateDataType(string YBDataType, string BillNo, string BillType, string DataType, string RecCode, string BillCode, string CardInfo, string BudgetInfo, decimal FeeAmt, decimal FeeValid, decimal PoolAmt, decimal InsAccAmt, string Notes1, string Notes2, string Notes3, string Notes4)
	{
		ArrayList arrayList = new ArrayList();
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		if (BillType == "5")
		{
			stringBuilder.AppendLine("Select SubBH AS 门店编号");
			stringBuilder.AppendLine("From YBMedComBalance ");
			stringBuilder.AppendLine("Where YBCode='[医保类型]' and  SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
			text = text.Replace("[单据编号]", BillNo);
			text = text.Replace("[单据类型]", BillType);
			text = text.Replace("[医保类型]", MedCode);
			DataSet dataSet = objAccesser.GetDataSet(text);
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				string text2 = "";
				stringBuilder.Clear();
				stringBuilder.AppendLine("Insert Into YBMedComBalance ");
				stringBuilder.AppendLine("(YBCode, SubBH,BillNo,BillType,RecCode,BillCode,BillDate)");
				stringBuilder.AppendLine("Values ('[医保类型]', '[门店编号]','[单据编号]','[单据类型]','[门诊流水号]','[结算单号]','[单据日期]')");
				text2 = stringBuilder.ToString();
				text2 = text2.Replace("[医保类型]", MedCode);
				text2 = text2.Replace("[门店编号]", objLogInfo.OrgGuid);
				text2 = text2.Replace("[单据编号]", BillNo);
				text2 = text2.Replace("[单据类型]", BillType);
				text2 = text2.Replace("[门诊流水号]", RecCode);
				text2 = text2.Replace("[结算单号]", BillCode);
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
				{
					text2 = text2.Replace("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				}
				else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
					text2 = text2.Replace("'[单据日期]'", "to_date('" + DateTime.Now.ToString("yyyy-MM-dd") + "','yyyy-MM-dd')");
				}
				arrayList.Clear();
				arrayList.Add(text2);
				if (!objAccesser.ExecArrayList("新增POSSellOut 映射记录", arrayList))
				{
					return false;
				}
			}
		}
		arrayList.Clear();
		stringBuilder.Clear();
		if (YBDataType.ToString().Trim() == "初始化")
		{
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Update YBMedComBalance Set DataType='初始化',RecCode='[就诊号]',");
				stringBuilder.AppendLine(" CardInfo='[卡信息]' ,LSH=Case When isnull('[单据类型]','')='5' Then '[流水号]' ");
				stringBuilder.AppendLine(" When isnull('[单据类型]','')='7' Then '[流水号]'+'_TH' Else '[流水号]' End ");
				stringBuilder.AppendLine(" ,Notes1='[备注1]',Notes2='[备注2]',Notes3='[备注3]',Notes4='[备注4]' ");
				stringBuilder.AppendLine("Where YBCode='[医保类型]' and  BillNo='[流水号]' and SubBH='[组织机构内码]' and BillType='[单据类型]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Update YBMedComBalance  Set DataType='初始化',RecCode='[就诊号]',");
				stringBuilder.AppendLine(" CardInfo='[卡信息]' ,LSH=Case When nvl('[单据类型]',' ')='5' Then '[流水号]' ");
				stringBuilder.AppendLine(" When nvl('[单据类型]',' ')='7' Then '[流水号]'||'_TH' Else '[流水号]' End ");
				stringBuilder.AppendLine(" ,Notes1='[备注1]',Notes2='[备注2]',Notes3='[备注3]',Notes4='[备注4]' ");
				stringBuilder.AppendLine("Where YBCode='[医保类型]' and BillNo='[流水号]' and SubBH='[组织机构内码]' and BillType='[单据类型]'");
			}
		}
		else if (YBDataType.ToString().Trim() == "预结算")
		{
			if (BillType.Equals("5"))
			{
				stringBuilder.AppendLine("Update YBMedComBalance Set DataType='预结算',");
				stringBuilder.AppendLine(" FeeAmt='[医保总金额]',FeeValid='[医保范围内金额]',PoolAmt='[统筹金额]',InsAccAmt='[刷卡金额]' ,");
				stringBuilder.AppendLine("  BillCode='[结算单号]', BudgetInfo='[预结算信息]', CardInfo='[卡信息]' ");
				stringBuilder.AppendLine(" ,Notes1='[备注1]',Notes2='[备注2]',Notes3='[备注3]',Notes4='[备注4]' ");
				stringBuilder.AppendLine(" Where  YBCode='[医保类型]' and BillNo='[流水号]' and SubBH='[组织机构内码]' and BillType='[单据类型]' ");
			}
		}
		else if (YBDataType.ToString().Trim() == "结算")
		{
			if (BillType.Equals("5"))
			{
				stringBuilder.AppendLine("Update YBMedComBalance Set DataType='结算',");
				stringBuilder.AppendLine(" FeeAmt='[医保总金额]',FeeValid='[医保范围内金额]',PoolAmt='[统筹金额]',InsAccAmt='[刷卡金额]' ,");
				stringBuilder.AppendLine("  BillCode='[结算单号]', BudgetInfo='[结算信息]', CardInfo='[卡信息]' ");
				stringBuilder.AppendLine(" ,Notes1='[备注1]',Notes2='[备注2]',Notes3='[备注3]',Notes4='[备注4]' ");
				stringBuilder.AppendLine(" Where YBCode='[医保类型]' and BillNo='[流水号]' and SubBH='[组织机构内码]' and BillType='[单据类型]'");
			}
			else
			{
				YBDataType = "退费结算";
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
				{
					stringBuilder.AppendLine("Insert Into YBMedComBalance ");
					stringBuilder.AppendLine("(YBCode, SubBH,BillNo,BillType,RecCode,BillCode,DataType,FeeAmt,FeeValid,");
					stringBuilder.AppendLine("PoolAmt,InsAccAmt,CardInfo,BudgetInfo,BillDate,Notes1,Notes2,Notes3,Notes4)");
					stringBuilder.AppendLine("Select YBCode, SubBH,BillNo,7 as  BillType,RecCode,BillCode,DataType,FeeAmt*-1,FeeValid*-1,");
					stringBuilder.AppendLine("PoolAmt*-1,InsAccAmt*-1,'[卡信息]' as CardInfo,BudgetInfo,BillDate,'[备注1]','[备注2]','[备注3]','[备注4]' ");
					stringBuilder.AppendLine("From YBMedComBalance ");
					stringBuilder.AppendLine("Where YBCode='[医保类型]' and SubBH='[组织机构内码]' and BillNo='[流水号]' and BillType='5'");
				}
				else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
					stringBuilder.AppendLine("Insert Into YBMedComBalance ");
					stringBuilder.AppendLine("(YBCode,SubBH,BillNo,BillType,RecCode,BillCode,DataType,FeeAmt,FeeValid,");
					stringBuilder.AppendLine("PoolAmt,InsAccAmt,CardInfo,BudgetInfo,BillDate,Notes1,Notes2,Notes3,Notes4)");
					stringBuilder.AppendLine("Select YBCode, SubBH,BillNo,7 as  BillType,RecCode,BillCode,DataType,FeeAmt*-1,FeeValid*-1,");
					stringBuilder.AppendLine("PoolAmt*-1,InsAccAmt*-1,'[卡信息]' as CardInfo,BudgetInfo,BillDate ,'[备注1]','[备注2]','[备注3]','[备注4]' ");
					stringBuilder.AppendLine("From YBMedComBalance ");
					stringBuilder.AppendLine("Where YBCode='[医保类型]' and SubBH='[组织机构内码]' and BillNo='[流水号]' and BillType='5'");
				}
			}
		}
		string text3 = "YBRomens" + MedName + "-" + YBDataType + "开放数据源";
		Hashtable hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[医保类型]", MedCode);
		text = text.Replace("[单据类型]", BillType);
		text = text.Replace("[状态]", DataType);
		text = text.Replace("[就诊号]", RecCode);
		text = text.Replace("[流水号]", BillNo);
		text = text.Replace("[卡信息]", CardInfo);
		text = text.Replace("[医保总金额]", FeeAmt.ToString());
		text = text.Replace("[医保范围内金额]", FeeValid.ToString());
		text = text.Replace("[统筹金额]", PoolAmt.ToString());
		text = text.Replace("[刷卡金额]", InsAccAmt.ToString());
		text = text.Replace("[结算单号]", BillCode);
		text = text.Replace("[结算信息]", BudgetInfo);
		text = text.Replace("[预结算信息]", BudgetInfo);
		text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
		text = text.Replace("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		text = text.Replace("[备注1]", Notes1);
		text = text.Replace("[备注2]", Notes2);
		text = text.Replace("[备注3]", Notes3);
		text = text.Replace("[备注4]", Notes4);
		arrayList.Add(text);
		string text4 = AccesserHelperUtils.ConvertArrayListToString(arrayList);
		LogHelper.WriteLog(text3, text4);
		if (!objAccesser.ExecArrayList("更新单据状态【" + DataType + "】", arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool CheckYWBalance(string ClientVersion, string DataSelectTypeGuid, string BillNo)
	{
		ReturnHash.Clear();
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		hashtable["流水号"] = BillNo;
		hashtable["单据编号"] = BillNo;
		hashtable["门店编号"] = objLogInfo.OrgGuid;
		if (ClientVersion.Equals("0"))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.SJSL as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from (");
			stringBuilder.AppendLine("select A.BranchGuid as SubBH, b.WarehouseGuid as StockID,B.MaterielGuid as HH,SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("from POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("Group by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid");
			stringBuilder.AppendLine(") A Inner Join YwBalance B On A.StockID=B.StockId and A.HH=B.HH");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where B.FYear=0 and B.FPeriod=0");
			stringBuilder.AppendLine("and  isnull(B.sjsl,0)-isnull(A.Quantity,0)<0");
		}
		else if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.SJSL as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("select A.BranchGuid as SubBH, b.WarehouseGuid as StockID,B.MaterielGuid as HH,SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("from POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("Group by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid");
			stringBuilder.AppendLine(") A Inner Join SUBYWK B On A.SubBH=B.SUBBH and  A.StockID=B.StockId and A.HH=B.HH");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where B.FYear=0 and B.FPeriod=0");
			stringBuilder.AppendLine("and  isnull(B.sjsl,0)-isnull(A.Quantity,0)<0");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.SJSL as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("select A.BranchGuid as SubBH, b.WarehouseGuid as StockID,B.MaterielGuid as HH,SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("from POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("Group by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid");
			stringBuilder.AppendLine(") A Inner Join SUBYWK B On A.SubBH=B.SUBBH and  A.StockID=B.StockId and A.HH=B.HH");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where B.FYear=0 and B.FPeriod=0");
			stringBuilder.AppendLine("and  nvl(B.sjsl,0)-nvl(A.Quantity,0)<0");
		}
		Hashtable hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
		string text = hashtable2["SelectSQL"].ToString();
		if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			ErrorMsg = "业务库存选择 为NULL值，不允医保刷卡！";
			return false;
		}
		string text2 = "当前【[货号],[品名]】业务库存【[当前库存]】,销售数量【[数量]】,业务库存-销售小于等于零，业务库存不满足!";
		string text3 = "";
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			text3 = text2;
			text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row);
			stringBuilder2.AppendLine(text3);
		}
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			return true;
		}
		ErrorMsg = stringBuilder2.ToString();
		LogHelper.WriteLog("业务库存校验", ErrorMsg);
		return false;
	}

	public bool CheckPHKSUM(string ClientVersion, string DataSelectTypeGuid, string BillNo)
	{
		ReturnHash.Clear();
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		hashtable["流水号"] = BillNo;
		hashtable["单据编号"] = BillNo;
		hashtable["门店编号"] = objLogInfo.OrgGuid;
		if (ClientVersion.Equals("0"))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.Quantity as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("select A.BranchGuid as SubBH, b.WarehouseGuid as StockID,B.MaterielGuid as HH,SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("from POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("Group by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid");
			stringBuilder.AppendLine(") A Inner Join ");
			stringBuilder.AppendLine("(");
			stringBuilder.AppendLine("\tselect  StockID, HH,SUM(SL) as Quantity ");
			stringBuilder.AppendLine("\tfrom PHK");
			stringBuilder.AppendLine("\tGroup by StockID,HH");
			stringBuilder.AppendLine(")  B On A.StockID=B.StockId and A.HH=B.HH ");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where isnull(B.Quantity,0)-isnull(A.Quantity,0)<0");
		}
		else if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.Quantity as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("select A.BranchGuid as SubBH, b.WarehouseGuid as StockID,B.MaterielGuid as HH,SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("from POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("Group by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid");
			stringBuilder.AppendLine(") A Inner Join ");
			stringBuilder.AppendLine("(");
			stringBuilder.AppendLine("\tselect SUBBH, StockID, HH,SUM(SL) as Quantity ");
			stringBuilder.AppendLine("\tfrom SUBPHK Where SubBH='[门店编号]'");
			stringBuilder.AppendLine("\tGroup by SUBBH, StockID,HH");
			stringBuilder.AppendLine(")  B On A.SubBH=B.SUBBH and  A.StockID=B.StockId and A.HH=B.HH ");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where isnull(B.Quantity,0)-isnull(A.Quantity,0)<0");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.Quantity as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("select A.BranchGuid as SubBH, b.WarehouseGuid as StockID,B.MaterielGuid as HH,SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("from POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("Where  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("Group by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid");
			stringBuilder.AppendLine(") A Inner Join ");
			stringBuilder.AppendLine("(");
			stringBuilder.AppendLine("\tselect SUBBH, StockID, HH,SUM(SL) as Quantity ");
			stringBuilder.AppendLine("\tfrom SUBPHK Where SubBH='[门店编号]'");
			stringBuilder.AppendLine("\tGroup by SUBBH, StockID,HH");
			stringBuilder.AppendLine(")  B On A.SubBH=B.SUBBH and  A.StockID=B.StockId and A.HH=B.HH ");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where nvl(B.Quantity,0)-nvl(A.Quantity,0)<0");
		}
		Hashtable hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
		string text = hashtable2["SelectSQL"].ToString();
		if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			ErrorMsg = "批次库存汇总选择 获取为NULL值，不允医保刷卡！";
			return false;
		}
		string text2 = "当前【[货号],[品名]】批次库存【[当前库存]】,销售数量【[数量]】,批次库存汇总-销售小于等于零，批次库存不满足!";
		string text3 = "";
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			text3 = text2;
			text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row);
			stringBuilder2.AppendLine(text3);
		}
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			return true;
		}
		ErrorMsg = stringBuilder2.ToString();
		LogHelper.WriteLog("批次库存汇总校验", ErrorMsg);
		return false;
	}

	public bool CheckPHKMX(string ClientVersion, string DataSelectTypeGuid, string BillNo)
	{
		ReturnHash.Clear();
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		hashtable["流水号"] = BillNo;
		hashtable["单据编号"] = BillNo;
		hashtable["门店编号"] = objLogInfo.OrgGuid;
		if (ClientVersion.Equals("0"))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.SL as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("\t select A.BranchGuid as SubBH,  b.WarehouseGuid as StockID,B.MaterielGuid as HH,");
			stringBuilder.AppendLine("\t B.BatchNo as PH,B.BatchNumber as PCDH,");
			stringBuilder.AppendLine("\t SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("\tfrom POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("\tWhere  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("\tGroup by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid,B.BatchNo,B.BatchNumber");
			stringBuilder.AppendLine(") A Inner Join PHK  B On A.StockID=B.StockId and A.HH=B.HH and A.PH=B.PH and A.PCDH=B.DH ");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where isnull(B.SL,0)-isnull(A.Quantity,0)<0");
		}
		else if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.SL as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("\t select A.BranchGuid as SubBH,  b.WarehouseGuid as StockID,B.MaterielGuid as HH,");
			stringBuilder.AppendLine("\t B.BatchNo as PH,B.BatchNumber as PCDH,");
			stringBuilder.AppendLine("\t SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("\tfrom POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("\tWhere  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("\tGroup by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid,B.BatchNo,B.BatchNumber");
			stringBuilder.AppendLine(") A Inner Join SUBPHK  B On A.SubBH=B.SubBH and  A.StockID=B.StockId and A.HH=B.HH and A.PH=B.PH and A.PCDH=B.DH");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where B.SubBH='[门店编号]' and  isnull(B.SL,0)-isnull(A.Quantity,0)<0");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Select C.HH as 货号,C.PM 品名,B.SL as 当前库存,A.Quantity as 数量");
			stringBuilder.AppendLine("from(");
			stringBuilder.AppendLine("\t select A.BranchGuid as SubBH,  b.WarehouseGuid as StockID,B.MaterielGuid as HH,");
			stringBuilder.AppendLine("\t B.BatchNo as PH,B.BatchNumber as PCDH,");
			stringBuilder.AppendLine("\t SUM(B.AuxQuantity) as Quantity ");
			stringBuilder.AppendLine("\tfrom POSSellOut a inner join POSSellOutDetail b On a.Guid=b.SellOutGuid");
			stringBuilder.AppendLine("\tWhere  A.BranchGuid='[门店编号]' and A.BillNo='[单据编号]'");
			stringBuilder.AppendLine("\tGroup by A.BranchGuid, B.WarehouseGuid,B.MaterielGuid,B.BatchNo,B.BatchNumber");
			stringBuilder.AppendLine(") A Inner Join SUBPHK  B On A.SubBH=B.SubBH and  A.StockID=B.StockId and A.HH=B.HH and A.PH=B.PH and A.PCDH=B.DH");
			stringBuilder.AppendLine("Inner Join YW_KCK C On C.HH=A.HH");
			stringBuilder.AppendLine("Where B.SubBH='[门店编号]' and  nvl(B.SL,0)-nvl(A.Quantity,0)<0");
		}
		Hashtable hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
		string text = hashtable2["SelectSQL"].ToString();
		if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			ErrorMsg = "批次库存明细选择 获取为NULL值，不允医保刷卡！";
			return false;
		}
		string text2 = "当前【[货号],[品名]】批次库存【[当前库存]】,销售数量【[数量]】,批次库存明细-销售小于等于零，批次库存明细不满足!";
		string text3 = "";
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			text3 = text2;
			text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row);
			stringBuilder2.AppendLine(text3);
		}
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			return true;
		}
		ErrorMsg = stringBuilder2.ToString();
		LogHelper.WriteLog("批次库存明细校验", ErrorMsg);
		return false;
	}

	public bool POS_SaveCFDJ(string POSGuid, string BillNo, string BillType, string 姓名, string 性别, string 年龄, string 身份证号码, string 科室, string 医师, string 处方日期, string 病情诊断)
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		string text3 = "YBRomens通用医保-POS处方登记删除";
		stringBuilder.AppendLine("Delete From YBMedComCFDJ");
		stringBuilder.AppendLine("Where Guid='[内码]'  ");
		hashtable2 = objAccesser.OpenSQL(text3, stringBuilder.ToString());
		text = hashtable2["SelectSQL"].ToString();
		text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
		text = text.Replace("[内码]", POSGuid);
		text = text.Replace("[单据编号]", BillNo);
		text = text.Replace("[单据类型]", BillType);
		arrayList.Add(text);
		text3 = "YBRomens通用医保-POS处方登记新增";
		stringBuilder.Clear();
		stringBuilder.AppendLine("Insert Into YBMedComCFDJ ");
		stringBuilder.AppendLine("(GUID,SUBBH,BILLNO,BILLTYPE,XM,XB,NL,SFZHM,");
		stringBuilder.AppendLine("KS,YS,CFRQ,BQZD)");
		stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[单据编号]','[单据类型]','[姓名]','[性别]','[年龄]','[身份证号码]',");
		stringBuilder.AppendLine("'[科室]','[医师]','[处方日期]','[病情诊断]')");
		hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[内码]", POSGuid);
		text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
		text = text.Replace("[单据编号]", BillNo);
		text = text.Replace("[单据类型]", BillType);
		text = text.Replace("[姓名]", 姓名);
		text = text.Replace("[性别]", 性别);
		text = text.Replace("[年龄]", 年龄);
		text = text.Replace("[身份证号码]", 身份证号码);
		text = text.Replace("[科室]", 科室);
		text = text.Replace("[医师]", 医师);
		text = text.Replace("[处方日期]", 处方日期);
		text = text.Replace("[病情诊断]", 病情诊断);
		arrayList.Add(text);
		text3 = "YBRomens通用医保-POS处方登记删除新增";
		string text4 = AccesserHelperUtils.ConvertArrayListToString(arrayList);
		if (!objAccesser.ExecArrayList(text3, arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		htResult["OK"] = "1";
		return true;
	}

	public bool POS_SaveCFDJ(Dictionary<string, string> CFKeyList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		string text3 = "YBRomens通用医保-POS处方登记删除";
		stringBuilder.AppendLine("Delete From YBMedComCFDJ");
		stringBuilder.AppendLine("Where Guid='[内码]'  ");
		if (!OpenQuery.ContainsKey(text3))
		{
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
		}
		else
		{
			text = OpenQuery[text3];
		}
		text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
		DBUtils.Replace_MDataKey(CFKeyList, ref text);
		arrayList.Add(text);
		text3 = "YBRomens通用医保-POS处方登记新增";
		stringBuilder.Clear();
		stringBuilder.AppendLine("Insert Into YBMedComCFDJ ");
		stringBuilder.AppendLine("(GUID,SUBBH,BILLNO,BILLTYPE,XM,XB,NL,SFZHM,");
		stringBuilder.AppendLine("KS,YS,CFRQ,BQZD,Address)");
		stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[单据编号]','[单据类型]','[姓名]','[性别]','[年龄]','[身份证号码]',");
		stringBuilder.AppendLine("'[科室]','[医师]','[处方日期]','[病情诊断]','[家庭住址]')");
		if (!OpenQuery.ContainsKey(text3))
		{
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
		}
		else
		{
			text2 = OpenQuery[text3];
		}
		DBUtils.Replace_MDataKey(CFKeyList, ref text2);
		arrayList.Add(text2);
		if (!DBUtils.ExecMsql(objAccesser, "POS处方登记删除新增", arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		htResult["OK"] = "1";
		return true;
	}

	public bool GetDBDate(string DateFormat, ref string DBDate)
	{
		ErrorMsg = "";
		string text = "";
		try
		{
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "Select GetDate() as DBDate";
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "Select sysdate as DBDate from dual ";
			}
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL("服务端日期", new Hashtable(), text, ref dataSet))
			{
				ErrorMsg = "服务端日期失败：" + objAccesser.ErrorMsg;
				LogHelper.WriteLog("服务端日期 ", ErrorMsg);
				return false;
			}
			if (DateFormat.ToString().Trim() == "")
			{
				DBDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["DBDate"].ToString()).ToString("yyyy-MM-dd");
			}
			else
			{
				DBDate = DateTime.Parse(dataSet.Tables[0].Rows[0]["DBDate"].ToString()).ToString(DateFormat);
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "服务端日期异常：" + ex.Message;
			LogHelper.WriteLog("服务端日期", ErrorMsg);
			return false;
		}
	}

	public bool GetSpecName(ref DataSet SpecSet)
	{
		ErrorMsg = "";
		string text = "";
		try
		{
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "SELECT CODE AS 病种编码,NAME AS 病种名称 FROM YBMEDGDS_MTBZMLMAX";
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "SELECT CODE AS 病种编码,NAME AS 病种名称  FROM YBMEDGDS_MTBZMLMAX ";
			}
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL("获取最大病种数据", new Hashtable(), text, ref dataSet))
			{
				ErrorMsg = "获取最大病种数据失败：" + objAccesser.ErrorMsg;
				return false;
			}
			SpecSet = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "服务端日期异常：" + ex.Message;
			LogHelper.WriteLog("服务端日期", ErrorMsg);
			return false;
		}
	}

	public virtual bool GetMedInsTap(string fixmedins_code, string fixmedins_name, ref string MedInsTap)
	{
		string text = "";
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.AppendLine("select hosp_lv from YBMedGDS_AppKeyInfo A");
		stringBuilder.AppendLine("Where  A.fixmedins_code='[定点医药机构编号]' and A.fixmedins_name='[定点医药机构名称]'");
		text = stringBuilder.ToString();
		text = text.Replace("[定点医药机构编号]", fixmedins_code);
		text = text.Replace("[定点医药机构名称]", fixmedins_name);
		dataSet = objAccesser.GetDataSet(text);
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			MedInsTap = dataSet.Tables[0].Rows[0]["hosp_lv"].ToString();
			return true;
		}
		return false;
	}

	public bool InsertDoctor_RX(string code, string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		string text3 = "YBRomens深圳医保-事前事中医生删除";
		stringBuilder.AppendLine("Delete From YBMedComDoctor_RX");
		stringBuilder.AppendLine("Where CODE='[编号]' AND ORGGUID='[门店编号]'  ");
		text = stringBuilder.ToString();
		text = text.Replace("[编号]", code);
		text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
		arrayList.Add(text);
		text3 = "YBRomens深圳医保-事前事中医生新增";
		stringBuilder.Clear();
		stringBuilder.AppendLine("Insert Into YBMedComDoctor_RX ");
		stringBuilder.AppendLine("(GUID,YBCode,ORGGUID,CODE,NAME,NOTES)");
		stringBuilder.AppendLine("Values ('[内码]','YBKGDSSZ','[门店编号]','[编号]','[名称]','[备注]')");
		text2 = stringBuilder.ToString();
		text2 = text2.Replace("[内码]", Guid.NewGuid().ToString());
		text2 = text2.Replace("[编号]", code);
		text2 = text2.Replace("[名称]", name);
		text2 = text2.Replace("[门店编号]", objLogInfo.OrgGuid);
		text2 = text2.Replace("[备注]", "");
		arrayList.Add(text2);
		if (!DBUtils.ExecMsql(objAccesser, "事前事中医生删除新增", arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		htResult["OK"] = "1";
		return true;
	}

	public bool DelDoctor_RX(string code)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		string text3 = "YBRomens深圳医保-事前事中医生删除";
		stringBuilder.AppendLine("Delete From YBMedComDoctor_RX");
		stringBuilder.AppendLine("Where CODE='[编号]' AND ORGGUID='[门店编号]'  ");
		text = stringBuilder.ToString();
		text = text.Replace("[编号]", code);
		text = text.Replace("[门店编号]", objLogInfo.OrgGuid);
		arrayList.Add(text);
		if (!DBUtils.ExecMsql(objAccesser, "事前事中医生删除", arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		htResult["OK"] = "1";
		return true;
	}

	public virtual bool GetDoctor_RX(string DataSelectTypeGuid)
	{
		ErrorMsg = "";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			string text = "";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("CODE+'|'+NAME AS 名称编码");
				stringBuilder.AppendLine("from YBMedComDoctor_RX Where YBCode='[医保类型]'  and  OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,");
				stringBuilder.AppendLine("CODE||'|'||NAME AS 名称编码");
				stringBuilder.AppendLine("from YBMedComDoctor_RX Where YBCode='[医保类型]'  and OrgGuid='[组织机构内码]'    ");
				stringBuilder.AppendLine("Order by Code");
			}
			if (!OpenQuery.ContainsKey(DataSelectTypeGuid))
			{
				hashtable2 = objAccesser.OpenSQL(DataSelectTypeGuid, stringBuilder.ToString());
				text = hashtable2["SelectSQL"].ToString();
			}
			else
			{
				text = OpenQuery[DataSelectTypeGuid];
			}
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			text = text.Replace("[医保类型]", MedCode);
			DataSet dataSet = new DataSet();
			if (!objAccesser.GetDataBySQL(DataSelectTypeGuid, hashtable, text, ref dataSet))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(DataSelectTypeGuid, text + "   " + ErrorMsg);
				return false;
			}
			htResult["OK"] = "1";
			htResult["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = DataSelectTypeGuid + "异常：" + ex.Message;
			LogHelper.WriteLog(DataSelectTypeGuid, ErrorMsg);
			return false;
		}
	}
}
