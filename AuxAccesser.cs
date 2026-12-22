using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class AuxAccesser
{
	private ILogInfo objLogInfo = null;

	private IDBAccesser objAccesser = null;

	public ISystemProfile objSystemProfile = null;

	public Hashtable ReturnHash = new Hashtable();

	public DataSet dsReturn = new DataSet();

	private bool CheckInit = false;

	public string ErrorMsg = "";

	private string OperationType = "";

	private string FName = "";

	private Dictionary<string, string> MDataKey = new Dictionary<string, string>();

	public string RX_AuditDoc_Sql = "";

	public string RX_SaleMain_Sql = "";

	public string RX_SaleMX_Sql = "";

	public string RX_DB_MainSql = "";

	public string RX_DB_ZDSql = "";

	public string RX_DB_MXSql = "";

	public string RX_DB_SPSql = "";

	public string FOprName { get; set; }

	public bool Init(IAppCommon AppCommon)
	{
		DBUtils.PreLog = true;
		if (CheckInit)
		{
			return true;
		}
		objSystemProfile = AppCommon.SystemProfile;
		objLogInfo = AppCommon.LogInfo;
		objAccesser = AppCommon.Accesser;
		CheckInit = true;
		return true;
	}

	private void CutRecord(DataTable DataRecord)
	{
		foreach (DataRow row in DataRecord.Rows)
		{
			foreach (DataColumn column in DataRecord.Columns)
			{
				HttpUtility.UrlEncode(row[column].ToString(), Encoding.UTF8);
				row[column] = ConvertToEn(row[column].ToString());
				row[column] = Encoding.GetEncoding("GBK").GetString(Encoding.Default.GetBytes(row[column].ToString()));
				row[column] = row[column].ToString().Replace("\n", "").Replace("\r", "")
					.Replace("\t", "")
					.Replace("'", "")
					.Replace("\"", "");
				if (row[column].ToString().Trim().Length > 500)
				{
					row[column] = row[column].ToString().Substring(1, 500);
				}
			}
		}
		DataRecord.AcceptChanges();
	}

	public static string ConvertToEn(string text)
	{
		char[] array = text.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			int num = "。；，？！、“”‘’（）—".IndexOf(array[i]);
			if (num != -1)
			{
				array[i] = ".;,?!\\\"\"''()-"[num];
			}
		}
		return new string(array);
	}

	public bool 医药机构信息获取1201(DataSet DataSource)
	{
		FName = "医药机构信息获取1201";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-医药机构信息获取1201删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_AppKeyInfo ");
			stringBuilder.AppendLine("Where FIXMEDINS_CODE='[定点医药机构编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			OperationType = "YBRomens广东省医保-医药机构信息获取1201新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_AppKeyInfo ");
			stringBuilder.AppendLine("(FIXMEDINS_CODE,FIXMEDINS_NAME,USCC,FIXMEDINS_TYPE,HOSP_LV)");
			stringBuilder.AppendLine("Values ('[定点医药机构编号]','[定点医药机构名称]','[统一社会信用代码]','[定点医疗服务机构类型]','[医院等级]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("医药机构信息获取1201删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 字典表下载1901类型()
	{
		FName = "字典表下载1901类型";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-字典表下载1901类型";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("SELECT DETAILNO, DATATYPE,DATATYPENAME,PARENTCODE,AREACODE");
			stringBuilder.AppendLine("FROM YBMEDGDS_DOCDICT");
			stringBuilder.AppendLine("ORDER BY DETAILNO");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 字典表查询1901(DataSet DataSource)
	{
		FName = "字典表查询1901";
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens广东省医保-字典表查询1901删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_DictData ");
			stringBuilder.AppendLine("Where TYPE='[字典类型]' and LABEL='[字典标签]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			OperationType = "YBRomens广东省医保-字典表查询1901新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_DictData ");
			stringBuilder.AppendLine("(TYPE,LABEL,VALUE,PARENTVALUE,SORT,VALIFLAG,CREATEUSER,CREATEDATE,");
			stringBuilder.AppendLine("VERSION,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[字典类型]','[字典标签]','[字典键值]','[父字典键值]','[序号]','[权限标识]','[创建账户]','[创建时间]',");
			stringBuilder.AppendLine("'[版本号]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("字典表查询1901删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			OperationType = "YBRomens广东省医保-ERP通用字典删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedComDataItem");
			stringBuilder.AppendLine("Where YBCode='YBKGDSSZ' and  DataType In (Select DataType From YBMEDGDS_DOCDICT)");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text3 = hashtable["SelectSQL"].ToString();
			text3 = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text3 = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text3 = text.Replace("[门店编码]", objLogInfo.OrgCode);
			arrayList.Add(text3);
			OperationType = "YBRomens广东省医保-ERP通用字典新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedComDataItem(Guid,YBCode,DataType,DataTypeName,Code,Name,YBTableName,Notes)");
				stringBuilder.AppendLine("select 'YBKGDSSZ'+'_'+DataType+'_'+A.Value Guid,'YBKGDSSZ' as YBCode,B.DataType,B.DataTypeName,A.Value as  Code,A.Label as  Name,B.DataTypeName+'_'+A.Label as  YBTableName, Convert(varchar(10),getdate(),126) as Notes");
				stringBuilder.AppendLine("from YBMedGDS_DictData A Inner Join  YBMEDGDS_DOCDICT B on a.type=b.datatype");
				stringBuilder.AppendLine("Order By B.DataType,A.Value");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedComDataItem(Guid,YBCode,DataType,DataTypeName,Code,Name,YBTableName,Notes)");
				stringBuilder.AppendLine("select 'YBKGDSSZ'||'_'||DataType||'_'||A.Value Guid,'YBKGDSSZ' as YBCode,B.DataType,B.DataTypeName,A.Value as  Code,A.Label as  Name,B.DataTypeName||'_'||A.Label as  YBTableName, to_char(sysdate,'yyyy-MM-dd hh24:mi:ss')as Notes");
				stringBuilder.AppendLine("from YBMedGDS_DictData A Inner Join  YBMEDGDS_DOCDICT b on a.type=b.datatype");
				stringBuilder.AppendLine("Order By B.DataType,A.Value");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text3 = hashtable["SelectSQL"].ToString();
			text3 = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text3 = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text3 = text.Replace("[门店编码]", objLogInfo.OrgCode);
			arrayList.Add(text3);
			if (!objAccesser.ExecArrayList("字典表1901保存", arrayList))
			{
				ErrorMsg = "字典表1901保存失败：" + objAccesser.ErrorMsg;
				LogHelper.WriteLog("字典表1901保存", ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	private bool CopyML(string InfoCode, string FOprName, string VersionCode)
	{
		string text = FOprName + "-" + InfoCode + " 版本号：" + VersionCode;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("InfoCode", InfoCode);
		dictionary.Add("VersionCode", VersionCode);
		if (!objAccesser.ExecListProcNo(text, "YBMedGDS_CopyML", dictionary))
		{
			ErrorMsg = text + " 失败:" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public bool 医保目录先自付比例信息查询1319(DataSet DataSource)
	{
		FName = "医保目录先自付比例信息查询1319";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-目录先自付比例信息查询1319删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1319   ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-目录先自付比例信息查询1319新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1319 ");
			stringBuilder.AppendLine("(HILIST_CODE,SELFPAY_PROP_PSN_TYPE,SELFPAY_PROP_TYPE,INSU_ADMDVS,BEGNDATE,ENDDATE,SELFPAY_PROP,VALI_FLAG,");
			stringBuilder.AppendLine("RID,UPDT_TIME,CRTER_ID,CRTER_NAME,CRTE_TIME,CRTE_OPTINS_NO,OPTER_ID,OPTER_NAME,");
			stringBuilder.AppendLine("OPT_TIME,OPTINS_NO,TABNAME,POOLAREA_NO,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医保目录编码]','[医保目录自付比例人员类别]','[目录自付比例类别]','[参保机构医保区划]','[开始日期]','[结束日期]','[自付比例]','[有效标志]',");
			stringBuilder.AppendLine("'[唯一记录号]','[更新时间]','[创建人]','[创建人姓名]','[创建时间]','[创建机构]','[经办人]','[经办人姓名]',");
			stringBuilder.AppendLine("'[经办时间]','[经办机构]','[表名]','[统筹区]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("目录先自付比例信息查询1319删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1319", "目录先自付比例信息查询", ""))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医保目录限价信息查询1318(DataSet DataSource)
	{
		FName = "医保目录限价信息查询1318";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-目录限价信息查询1318删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1318  ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-目录限价信息查询1318新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1318 ");
			stringBuilder.AppendLine("(HILIST_CODE,HILIST_LMTPRIC_TYPE,OVERLMT_DSPO_WAY,INSU_ADMDVS,BEGNDATE,ENDDATE,HILIST_PRIC_UPLMT_AMT,VALI_FLAG,");
			stringBuilder.AppendLine("RID,UPDT_TIME,CRTER_ID,CRTER_NAME,CRTE_TIME,CRTE_OPTINS_NO,OPTER_ID,OPTER_NAME,");
			stringBuilder.AppendLine("OPT_TIME,OPTINS_NO,TABNAME,POOLAREA_NO,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医保目录编码]','[医保目录限价类型]','[医保目录超限处理方式]','[参保机构医保区划]','[开始日期]','[结束日期]','[医保目录定价上限金额]','[有效标志]',");
			stringBuilder.AppendLine("'[唯一记录号]','[更新时间]','[创建人]','[创建人姓名]','[创建时间]','[创建机构]','[经办人]','[经办人姓名]',");
			stringBuilder.AppendLine("'[经办时间]','[经办机构]','[表名]','[统筹区]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("目录限价信息查询1318删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1318", "目录限价信息查询", ""))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医药机构目录匹配信息查询1317(DataSet DataSource)
	{
		FName = "医药机构目录匹配信息查询1317";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-目录匹配信息查询1317删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1317 ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-目录匹配信息查询1317新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1317 ");
			stringBuilder.AppendLine("(FIXMEDINS_CODE,MEDINS_LIST_CODG,MEDINS_LIST_NAME,INSU_ADMDVS,LIST_TYPE,MED_LIST_CODG,BEGNDATE,ENDDATE,");
			stringBuilder.AppendLine("APRVNO,DOSFORM,EXCT_CONT,ITEM_CONT,PRCUNT,SPEC,PACSPEC,MEMO,");
			stringBuilder.AppendLine("VALI_FLAG,RID,UPDT_TIME,CRTER_ID,CRTER_NAME,CRTE_TIME,CRTE_OPTINS_NO,OPTER_ID,");
			stringBuilder.AppendLine("OPTER_NAME,OPT_TIME,OPTINS_NO,POOLAREA_NO,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[定点医药机构编号]','[定点医药机构目录编号]','[定点医药机构目录名称]','[参保机构医保区划]','[目录类别]','[医疗目录编码]','[开始日期]','[结束日期]',");
			stringBuilder.AppendLine("'[批准文号]','[剂型]','[除外内容]','[项目内涵]','[计价单位]','[规格]','[包装规格]','[备注]',");
			stringBuilder.AppendLine("'[有效标志]','[唯一记录号]','[更新时间]','[创建人]','[创建人姓名]','[创建时间]','[创建机构]','[经办人]',");
			stringBuilder.AppendLine("'[经办人姓名]','[经办时间]','[经办机构]','[统筹区]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("目录匹配信息查询1317新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1317", "目录匹配信息查询", ""))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医疗目录与医保目录匹配信息查询1316(DataSet DataSource)
	{
		FName = "医疗目录与医保目录匹配信息查询1316";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-目录匹配信息查询1316删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1316 ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-目录匹配信息查询1316新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1316 ");
			stringBuilder.AppendLine("(MED_LIST_CODG,HILIST_CODE,LIST_TYPE,INSU_ADMDVS,BEGNDATE,ENDDATE,MEMO,VALI_FLAG,");
			stringBuilder.AppendLine("RID,UPDT_TIME,CRTER_ID,CRTER_NAME,CRTE_TIME,CRTE_OPTINS_NO,OPTER_ID,OPTER_NAME,");
			stringBuilder.AppendLine("OPT_TIME,OPTINS_NO,POOLAREA_NO,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医疗目录编码]','[医保目录编码]','[目录类别]','[参保机构医保区划]','[开始日期]','[结束日期]','[备注]','[有效标志]',");
			stringBuilder.AppendLine("'[唯一记录号]','[更新时间]','[创建人]','[创建人姓名]','[创建时间]','[创建机构]','[经办人]','[经办人姓名]',");
			stringBuilder.AppendLine("'[经办时间]','[经办机构]','[统筹区]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("目录匹配信息查询1316新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1316", "目录匹配信息查询", ""))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 中医证候目录下载1315(string 版本号, DataSet DataSource)
	{
		FName = "中医证候目录下载1315【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-中医证候目录下载1315删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1315   ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-中医证候目录下载1315新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1315 ");
			stringBuilder.AppendLine("(ZYZHID,ZHLMDM,ZHLMMC,ZHSXDM,ZHSX,ZHFLDM,ZHFLMC,BZ,");
			stringBuilder.AppendLine("YXBZ,WYJLH,SJCJSJ,SJGXSJ,BBH,BBMC,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[中医证候ID]','[证候类目代码]','[证候类目名称]','[证候属性代码]','[证候属性]','[证候分类代码]','[证候分类名称]','[备注]',");
			stringBuilder.AppendLine("'[有效标志]','[唯一记录号]','[数据创建时间]','[数据更新时间]','[版本号]','[版本名称]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("中医证候目录下载1315删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1315", "中医证候目录下载1315", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 中医疾病目录下载1314(string 版本号, DataSet DataSource)
	{
		FName = "中医疾病目录下载1314【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-中医疾病目录下载1314删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1314  ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-中医疾病目录下载1314新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1314 ");
			stringBuilder.AppendLine("(ZYJBZDID,KBLMDM,KBLMMC,ZKXTFLMDM,ZKXTFLMMC,JBFLDM,JBFLMC,BZ,");
			stringBuilder.AppendLine("YXBZ,WYJLH,SJCJSJ,SJGXSJ,BBH,BBMC,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[中医疾病诊断ID]','[科别类目代码]','[科别类目名称]','[专科系统分类目代码]','[专科系统分类目名称]','[疾病分类代码]','[疾病分类名称]','[备注]',");
			stringBuilder.AppendLine("'[有效标志]','[唯一记录号]','[数据创建时间]','[数据更新时间]','[版本号]','[版本名称]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("中医疾病目录下载1314删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1314", "中医疾病目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医保目录信息查询1312(DataSet DataSource)
	{
		FName = "医保目录信息查询1312";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-医保目录信息查询1312删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1312  ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-医保目录信息查询1312新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1312 ");
			stringBuilder.AppendLine("(HILIST_CODE,HILIST_NAME,INSU_ADMDVS,BEGNDATE,ENDDATE,MED_CHRGITM_TYPE,CHRGITM_LV,LMT_USED_FLAG,");
			stringBuilder.AppendLine("LIST_TYPE,MED_USE_FLAG,MATN_USED_FLAG,HILIST_USE_TYPE,LMT_CPND_TYPE,WUBI,PINYIN,MEMO,");
			stringBuilder.AppendLine("VALI_FLAG,RID,UPDT_TIME,CRTER_ID,CRTER_NAME,CRTE_TIME,CRTE_OPTINS_NO,OPTER_ID,");
			stringBuilder.AppendLine("OPTER_NAME,OPT_TIME,OPTINS_NO,POOLAREA_NO,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医保目录编码]','[医保目录名称]','[参保机构医保区划]','[开始日期]','[结束日期]','[医疗收费项目类别]','[收费项目等级]','[限制使用标志]',");
			stringBuilder.AppendLine("'[目录类别]','[医疗使用标志]','[生育使用标志]','[医保目录使用类别]','[限复方使用类型]','[五笔助记码]','[拼音助记码]','[备注]',");
			stringBuilder.AppendLine("'[有效标志]','[唯一记录号]','[更新时间]','[创建人]','[创建人姓名]','[创建时间]','[创建机构]','[经办人]',");
			stringBuilder.AppendLine("'[经办人姓名]','[经办时间]','[经办机构]','[统筹区]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("医保目录信息查询1312删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1312", "医保目录信息查询", ""))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 按病种付费病种目录下载1310(string 版本号, DataSet DataSource)
	{
		FName = "按病种付费病种目录下载1310【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-按病种付费病种目录下载1310删除";
			stringBuilder.Clear();
			stringBuilder.AppendLine("Delete From YBMedGDS_1310 ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-按病种付费病种目录下载1310新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1310 ");
			stringBuilder.AppendLine("(BZJSMLID,ABZJSBZMLDM,ABZJSBZMC,XDSSCZDM,XDSSCZMC,YXBZ,WYJLH,SJCJSJ,");
			stringBuilder.AppendLine("SJGXSJ,BBH,BZNH,BZ,BBMC,ZLZNYM,ZLZNDZDA,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[病种结算目录ID]','[按病种结算病种目录代码]','[按病种结算病种名称]','[限定手术操作代码]','[限定手术操作名称]','[有效标志]','[唯一记录号]','[数据创建时间]',");
			stringBuilder.AppendLine("'[数据更新时间]','[版本号]','[病种内涵]','[备注]','[版本名称]','[诊疗指南页码]','[诊疗指南电子档案]','[消息号ID]','[业务周期号]' )");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("按病种付费病种目录下载1310删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1310", "按病种付费病种目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 门诊慢特病种目录下载1309(string 版本号, DataSet DataSource)
	{
		FName = "门诊慢特病种目录下载1309【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			foreach (DataRow row in DataSource.Tables[0].Rows)
			{
				if (row["病种内涵"].ToString().Length > 2000)
				{
					row["病种内涵"] = row["病种内涵"].ToString().Substring(1, 1900);
				}
			}
			OperationType = "YBRomens广东省医保-门诊慢特病种目录下载1309删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1309   ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-门诊慢特病种目录下载1309新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1309 ");
			stringBuilder.AppendLine("(MTBZMLDM,MTBZDLMC,MTBZXFLMC,YBQH,BZ,YXBZ,WYJLH,SJCJSJ,");
			stringBuilder.AppendLine("SJGXSJ,BBH,BZNH,BBMC,ZLZNYM,ZLZNDZDA,MMMTBZMC,");
			stringBuilder.AppendLine("MMMTBZDLDM,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[慢特病种目录代码]','[慢特病种大类名称]','[慢特病种细分类名称]','[医保区划]','[备注]','[有效标志]','[唯一记录号]','[数据创建时间]',");
			stringBuilder.AppendLine("'[数据更新时间]','[版本号]','[病种内涵]','[版本名称]','[诊疗指南页码]','[诊疗指南电子档案]','[门慢门特病种名称]',");
			stringBuilder.AppendLine("'[门慢门特病种大类代码]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			DBUtils.PreLog = true;
			if (!DBUtils.LarTabSave("门诊慢特病种目录下载1309删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1309", "门诊慢特病种目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 疾病与诊断目录下载1307(string 版本号, DataSet DataSource)
	{
		FName = "疾病与诊断目录下载1307【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-疾病与诊断目录下载1307删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1307   ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-疾病与诊断目录下载1307新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1307 ");
			stringBuilder.AppendLine("(XYJBZDID,Z,ZDMFW,ZMC,JDMFW,JMC,LMDM,LMMC,");
			stringBuilder.AppendLine("YMDM,YMMC,ZDDM,ZDMC,SYBJ,GBBZDDM,GBBZDMC,LCBZDDM,");
			stringBuilder.AppendLine("LCBZDMC,BZ,YXBZ,WYJLH,SJCJSJ,SJGXSJ,BBH,");
			stringBuilder.AppendLine("BBMC,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[西医疾病诊断ID]','[章]','[章代码范围]','[章名称]','[节代码范围]','[节名称]','[类目代码]','[类目名称]',");
			stringBuilder.AppendLine("'[亚目代码]','[亚目名称]','[诊断代码]','[诊断名称]','[使用标记]','[国标版诊断代码]','[国标版诊断名称]','[临床版诊断代码]',");
			stringBuilder.AppendLine("'[临床版诊断名称]','[备注]','[有效标志]','[唯一记录号]','[数据创建时间]','[数据更新时间]','[版本号]',");
			stringBuilder.AppendLine("'[版本名称]','[消息号ID]','[业务周期号]' )");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("疾病与诊断目录下载1307删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1307", "疾病与诊断目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医用耗材目录下载1306(string 版本号, DataSet DataSource)
	{
		FName = "医用耗材目录下载1306【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-医用耗材目录下载1306删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1306   ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-医用耗材目录下载1306新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1306 ");
			stringBuilder.AppendLine("(YLMLBM,HCMC,YLQXWYBSM,YBTYMDM,YBTYM,CPXH,GGDM,GG,");
			stringBuilder.AppendLine("HCFL,GGXH,CZDM,HCCZ,BZGG,BZSL,CPBZCZ,BZDW,");
			stringBuilder.AppendLine("CPZHB,ZXSYDW,SCDLB,SCDLBMC,CPBZ,CPYXQ,XNJGYZC,SYFW,");
			stringBuilder.AppendLine("CPSYFF,CPTPBH,CPZLBZ,SMS,QTZMCL,ZJZYBZ,ZJMC,ZTMC,");
			stringBuilder.AppendLine("JTBZ,XZSYBZ,YBXYFW,ZXXSDW,GZHCBZ,YYCLFLDM,ZRCLHRTQGBZ,MJBZ,");
			stringBuilder.AppendLine("MJBZMC,ZRHJRLBZ,ZRHJRLMC,YCXSYBZ,YCXSYBZMC,ZCBARMC,KSRQ,JSRQ,");
			stringBuilder.AppendLine("YLQXGLLB,YLQXGLLBMC,ZCBAH,ZCBACPMC,JGJZC,QTNR,PZRQ,ZCBARZS,");
			stringBuilder.AppendLine("ZCZYXQKSSJ,ZCZYXQJSSJ,SCQYBH,SCQYMC,SCDZ,DLRQY,DLRQYDZ,SCGHDQ,");
			stringBuilder.AppendLine("SHFWJG,ZCHBAZDZDA,CPYX,YXBZ,WYJLH,BBH,BBMC,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医疗目录编码]','[耗材名称]','[医疗器械唯一标识码]','[医保通用名代码]','[医保通用名]','[产品型号]','[规格代码]','[规格]',");
			stringBuilder.AppendLine("'[耗材分类]','[规格型号]','[材质代码]','[耗材材质]','[包装规格]','[包装数量]','[产品包装材质]','[包装单位]',");
			stringBuilder.AppendLine("'[产品转换比]','[最小使用单位]','[生产地类别]','[生产地类别名称]','[产品标准]','[产品有效期]','[性能结构与组成]','[适用范围]',");
			stringBuilder.AppendLine("'[产品使用方法]','[产品图片编号]','[产品质量标准]','[说明书]','[其他证明材料]','[专机专用标志]','[专机名称]','[组套名称]',");
			stringBuilder.AppendLine("'[机套标志]','[限制使用标志]','[医保限用范围]','[最小销售单位]','[高值耗材标志]','[医用材料分类代码]','[植入材料和人体器官标志]','[灭菌标志]',");
			stringBuilder.AppendLine("'[灭菌标志名称]','[植入或介入类标志]','[植入或介入类名称]','[一次性使用标志]','[一次性使用标志名称]','[注册备案人名称]','[开始日期]','[结束日期]',");
			stringBuilder.AppendLine("'[医疗器械管理类别]','[医疗器械管理类别名称]','[注册备案号]','[注册备案产品名称]','[结构及组成]','[其他内容]','[批准日期]','[注册备案人住所]',");
			stringBuilder.AppendLine("'[注册证有效期开始时间]','[注册证有效期结束时间]','[生产企业编号]','[生产企业名称]','[生产地址]','[代理人企业]','[代理人企业地址]','[生产国或地区]',");
			stringBuilder.AppendLine("'[售后服务机构]','[注册或备案证电子档案]','[产品影像]','[有效标志]','[唯一记录号]','[版本号]','[版本名称]','[消息号ID]','[业务周期号]' )");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("医用耗材目录下载1306删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1306", "医用耗材目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医疗服务项目目录下载1305(string 版本号, DataSet DataSource)
	{
		FName = "医疗服务项目目录下载1305【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-医疗服务项目目录下载1305删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1305   ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-医疗服务项目目录下载1305新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1305 ");
			stringBuilder.AppendLine("(YLMLBM,JJDW,JJDWMC,ZLXMSM,ZLCWNR,ZLXMNH,YXBZ,BZ,");
			stringBuilder.AppendLine("FWXMLB,YLFWXMMC,XMSM,KSRQ,JSRQ,WYJLH,BBH,");
			stringBuilder.AppendLine("BBMC,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医疗目录编码]','[计价单位]','[计价单位名称]','[诊疗项目说明]','[诊疗除外内容]','[诊疗项目内涵]','[有效标志]','[备注]',");
			stringBuilder.AppendLine("'[服务项目类别]','[医疗服务项目名称]','[项目说明]','[开始日期]','[结束日期]','[唯一记录号]','[版本号]',");
			stringBuilder.AppendLine("'[版本名称]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("医疗服务项目目录下载1305删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1305", "医疗服务项目目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 民族药品目录查询1304(DataSet DataSource)
	{
		FName = "民族药品目录查询1304";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-民族药品目录查询1304删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1304 ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-民族药品目录查询1304新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1304 ");
			stringBuilder.AppendLine("(MED_LIST_CODG,DRUG_PRODNAME,GENNAME_CODG,DRUG_GENNAME,ETHDRUG_TYPE,CHEMNAME,ALIS,ENG_NAME,");
			stringBuilder.AppendLine("DOSFORM,EACH_DOS,USED_FRQU,NAT_DRUG_NO,USED_MTD,ING,CHRT,DEFS,");
			stringBuilder.AppendLine("TABO,MNAN,STOG,DRUG_SPEC,PRCUNT_TYPE,OTC_FLAG,PACMATL,PACSPEC,");
			stringBuilder.AppendLine("MIN_USEUNT,MIN_SALUNT,MANL,RUTE,BEGNDATE,ENDDATE,PHAM_TYPE,MEMO,");
			stringBuilder.AppendLine("PAC_CNT,MIN_UNT,MIN_PAC_CNT,MIN_PACUNT,MIN_PREPUNT,DRUG_EXPY,EFCC_ATD,MIN_PRCUNT,");
			stringBuilder.AppendLine("WUBI,PINYIN,VALI_FLAG,RID,CRTE_TIME,UPDT_TIME,CRTER_ID,CRTER_NAME,");
			stringBuilder.AppendLine("CRTE_OPTINS_NO,OPTER_ID,OPTER_NAME,OPT_TIME,OPTINS_NO,VER,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医疗目录编码]','[药品商品名]','[通用名编号]','[药品通用名]','[民族药种类]','[化学名称]','[别名]','[英文名称]',");
			stringBuilder.AppendLine("'[剂型]','[每次用量]','[使用频次]','[国家药品编号]','[用法]','[成分]','[性状]','[不良反应]',");
			stringBuilder.AppendLine("'[禁忌]','[注意事项]','[贮藏]','[药品规格]','[计价单位类型]','[非处方药标志]','[包装材质]','[包装规格]',");
			stringBuilder.AppendLine("'[最小使用单位]','[最小销售单位]','[说明书]','[给药途径]','[开始日期]','[结束日期]','[药理分类]','[备注]',");
			stringBuilder.AppendLine("'[包装数量]','[最小计量单位]','[最小包装数量]','[最小包装单位]','[最小制剂单位]','[药品有效期]','[功能主治]','[最小计价单位]',");
			stringBuilder.AppendLine("'[五笔助记码]','[拼音助记码]','[有效标志]','[唯一记录号]','[数据创建时间]','[数据更新时间]','[创建人]','[创建人姓名]',");
			stringBuilder.AppendLine("'[创建经办机构]','[经办人]','[经办人姓名]','[经办时间]','[经办机构]','[版本号]','[消息号ID]','[业务周期号]' )");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("民族药品目录查询1304删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1304", "民族药品目录", ""))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医疗机构制剂目录下载1303(string 版本号, DataSet DataSource)
	{
		FName = "医疗机构制剂目录下载1303【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-医疗机构制剂目录下载1303删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1303  ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-医疗机构制剂目录下载1303新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1303 ");
			stringBuilder.AppendLine("(YLMLBM,YPSPM,BM,YWMC,JX,JXMC,ZCJX,CF,");
			stringBuilder.AppendLine("GNZZ,XZ,YPGG,YPGGDM,ZCGG,ZCGGDM,GYTJ,ZC,");
			stringBuilder.AppendLine("SYPC,MCYL,YPLB,YPLBMC,FCFYBZ,FCFYBZMC,BZCZ,BZCZMC,");
			stringBuilder.AppendLine("BZGG,SMS,BZSL,ZXSYDW,ZXXSDW,ZXJLDW,ZXBZSL,ZXBZDW,");
			stringBuilder.AppendLine("ZXZJDW,ZXZJDWMC,YPYXQ,ZXJJDW,BLFY,ZYSX,JJ,SCQYBH,");
			stringBuilder.AppendLine("SCQYMC,SCQYDZ,TSXJYPBZ,PZWH,PZWHKSRQ,PZWHJSRQ,YPZCZH,YPZCZHKSRQ,");
			stringBuilder.AppendLine("YPZCZHJSRQ,ZHB,XZSYFW,ZXBZDWMC,ZCMC,FBZCJ,SCZT,YPZCPJDZDA,");
			stringBuilder.AppendLine("YPBCSQPJDZDA,GJYBYPMLBH,GJYBYPMLBZ,ZZSDZYPBZ,ZZSDZYPMC,SSYPMLJYP,WJWYPBM,BZ,");
			stringBuilder.AppendLine("YXBZ,KSSJ,JSSJ,WYJLH,SJCJSJ,SJGXSJ,BBH,BBMC,");
			stringBuilder.AppendLine("ZZJXKZH,ETYY,LNHZYY,YLJGLXRXM,YLJGLXRDH,ZZJXKZDZDA,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医疗目录编码]','[药品商品名]','[别名]','[英文名称]','[剂型]','[剂型名称]','[注册剂型]','[成分]',");
			stringBuilder.AppendLine("'[功能主治]','[性状]','[药品规格]','[药品规格代码]','[注册规格]','[注册规格代码]','[给药途径]','[贮藏]',");
			stringBuilder.AppendLine("'[使用频次]','[每次用量]','[药品类别]','[药品类别名称]','[非处方药标志]','[非处方药标志名称]','[包装材质]','[包装材质名称]',");
			stringBuilder.AppendLine("'[包装规格]','[说明书]','[包装数量]','[最小使用单位]','[最小销售单位]','[最小计量单位]','[最小包装数量]','[最小包装单位]',");
			stringBuilder.AppendLine("'[最小制剂单位]','[最小制剂单位名称]','[药品有效期]','[最小计价单位]','[不良反应]','[注意事项]','[禁忌]','[生产企业编号]',");
			stringBuilder.AppendLine("'[生产企业名称]','[生产企业地址]','[特殊限价药品标志]','[批准文号]','[批准文号开始日期]','[批准文号结束日期]','[药品注册证号]','[药品注册证号开始日期]',");
			stringBuilder.AppendLine("'[药品注册证号结束日期]','[转换比]','[限制使用范围]','[最小包装单位名称]','[注册名称]','[分包装厂家]','[市场状态]','[药品注册批件电子档案]',");
			stringBuilder.AppendLine("'[药品补充申请批件电子档案]','[国家医保药品目录编号]','[国家医保药品目录备注]','[增值税调整药品标志]','[增值税调整药品名称]','[上市药品目录集药品]','[卫健委药品编码]','[备注]',");
			stringBuilder.AppendLine("'[有效标志]','[开始时间]','[结束时间]','[唯一记录号]','[数据创建时间]','[数据更新时间]','[版本号]','[版本名称]',");
			stringBuilder.AppendLine("'[自制剂许可证号]','[儿童用药]','[老年患者用药]','[医疗机构联系人姓名]','[医疗机构联系人电话]','[自制剂许可证电子档案]','[消息号ID]','[业务周期号]' )");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("医疗机构制剂目录下载1303删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1303", "医疗机构制剂目录下载保存", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 中药饮片目录下载1302(string 版本号, DataSet DataSource)
	{
		FName = "中药饮片目录下载1302【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-中药饮片目录下载1302删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1302  ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-中药饮片目录下载1302新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_1302 ");
			stringBuilder.AppendLine("(YLMLBM,DWYMC,DFFBZ,ZLDJ,ZCYNF,YYBW,AQJL,CGYF,");
			stringBuilder.AppendLine("XW,GJ,PZ,KSRQ,JSRQ,YXBZ,WYJLH,SJCJSJ,");
			stringBuilder.AppendLine("SJGXSJ,BBH,BBMC,YCMC,GNZZ,PZFF,GXFL,YCZLY,");
			stringBuilder.AppendLine("GJYBZFZC,SJYBZFZC,BZMC,BZYM,BZDZDA,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[医疗目录编码]','[单味药名称]','[单复方标志]','[质量等级]','[中草药年份]','[药用部位]','[安全计量]','[常规用法]',");
			stringBuilder.AppendLine("'[性味]','[归经]','[品种]','[开始日期]','[结束日期]','[有效标志]','[唯一记录号]','[数据创建时间]',");
			stringBuilder.AppendLine("'[数据更新时间]','[版本号]','[版本名称]','[药材名称]','[功能主治]','[炮制方法]','[功效分类]','[药材种来源]',");
			stringBuilder.AppendLine("'[国家医保支付政策]','[省级医保支付政策]','[标准名称]','[标准页码]','[标准电子档案]','[消息号ID]','[业务周期号]' )");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("中药饮片目录下载1302删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1302", "中药饮片目录下载保存", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 西药中成药目录下载1301(string 版本号, DataSet DataSource)
	{
		FName = "西药中成药目录下载1301版本号【" + 版本号 + "】";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			CutRecord(DataSource.Tables[0]);
			OperationType = "YBRomens广东省医保-西药中成药目录下载1301删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_1301 ");
			string text3 = "";
			if (DataSource.Tables[0].Rows.Count > 0)
			{
				text3 = DataSource.Tables[0].Rows[0]["版本名称"].ToString();
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[版本名称]", text3);
			if (!DBUtils.ExecMsql(objAccesser, FName, text))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-西药中成药目录下载1301新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedGDS_1301");
				stringBuilder.AppendLine("(YLMLBM,YPSPM,TYMBH,YPTYM,HXMC,BM,YWMC,ZCMC,");
				stringBuilder.AppendLine("YJBWM,YPJX,YPJXMC,YPLB,YPLBMC,YPGG,YPGGDM,ZCJX,");
				stringBuilder.AppendLine("ZCGG,ZCGGDM,MCYL,SYPC,SGYJ,GJYPBH,YF,ZCYBZ,");
				stringBuilder.AppendLine("SCDLB,SCDLBMC,JJDWLX,FCFYBZ,FCFYBZMC,BZCZ,BZCZMC,BZGG,");
				stringBuilder.AppendLine("BZSL,GNZZ,GYTJ,SMS,KSRQ,JSRQ,ZXSYDW,ZXXSDW,");
				stringBuilder.AppendLine("ZXJLDW,ZXBZSL,ZXBZDW,ZXZJDW,ZXBZDWMC,ZXZJDWMC,ZHB,YPYXQ,");
				stringBuilder.AppendLine("ZXJJDW,WBZJM,PYZJM,FBZCJ,SCQYBH,SCQYMC,TSXJYPBZ,TSYPBZ,");
				stringBuilder.AppendLine("XZSYFW,XZSYBZ,YPZCZH,YPZCZHKSRQ,YPZCZHJSRQ,PZWH,PZWHKSRQ,PZWHJSRQ,");
				stringBuilder.AppendLine("SCZT,SCZTMC,YPZCPJDZDA,YPBCSQPJDZDA,GJYBYPMLBZ,JBYWBZMC,JBYWBZ,ZZSDZYPBZ,");
				stringBuilder.AppendLine("ZZSDZYPMC,SSYPMLJYP,YBTPYPBZ,YBTPYPMC,WJWYPBM,BZ,YXBZ,WYJLH,");
				stringBuilder.AppendLine("SJCJSJ,SJGXSJ,BBH,BBMC,ETYY,GSMC,FZYYZXPJYP,JXQY,");
				stringBuilder.AppendLine("JXQYLXR,JXQYSQSDZDA,GJYBYPMLJX,GJYBYPMLJYLBS,MsgID,FYearPeriod)");
				stringBuilder.AppendLine(" select '[医疗目录编码]' As YLMLBM,'[药品商品名]' As YPSPM,'[通用名编号]' As TYMBH,'[药品通用名]' As YPTYM,'[化学名称]' As HXMC,'[别名]' As BM,'[英文名称]' As YWMC,'[注册名称]' As ZCMC,");
				stringBuilder.AppendLine("'[药监本位码]' As YJBWM,'[药品剂型]' As YPJX,'[药品剂型名称]' As YPJXMC,'[药品类别]' As YPLB,'[药品类别名称]' As YPLBMC,'[药品规格]' As YPGG,'[药品规格代码]' As YPGGDM,'[注册剂型]' As ZCJX,");
				stringBuilder.AppendLine("'[注册规格]' As ZCGG,'[注册规格代码]' As ZCGGDM,substring('[每次用量]',1,2000) As MCYL,'[使用频次]' As SYPC,'[酸根盐基]' As SGYJ,'[国家药品编号]' As GJYPBH,'[用法]' As YF,'[中成药标志]' As ZCYBZ,");
				stringBuilder.AppendLine("'[生产地类别]' As SCDLB,'[生产地类别名称]' As SCDLBMC,'[计价单位类型]' As JJDWLX,'[非处方药标志]' As FCFYBZ,'[非处方药标志名称]' As FCFYBZMC,'[包装材质]' As BZCZ,'[包装材质名称]' As BZCZMC,'[包装规格]' As BZGG,");
				stringBuilder.AppendLine("'[包装数量]' As BZSL,'[功能主治-不保存]' As GNZZ,'[给药途径]' As GYTJ,'[说明书-不保存]' As SMS,'[开始日期]' As KSRQ,'[结束日期]' As JSRQ,'[最小使用单位]' As ZXSYDW,'[最小销售单位]' As ZXXSDW,");
				stringBuilder.AppendLine("'[最小计量单位]' As ZXJLDW,'[最小包装数量]' As ZXBZSL,'[最小包装单位]' As ZXBZDW,'[最小制剂单位]' As ZXZJDW,'[最小包装单位名称]' As ZXBZDWMC,'[最小制剂单位名称]' As ZXZJDWMC,'[转换比]' As ZHB,'[药品有效期]' As YPYXQ,");
				stringBuilder.AppendLine("'[最小计价单位]' As ZXJJDW,'[五笔助记码]' As WBZJM,'[拼音助记码]' As PYZJM,'[分包装厂家]' As FBZCJ,'[生产企业编号]' As SCQYBH,'[生产企业名称]' As SCQYMC,'[特殊限价药品标志]' As TSXJYPBZ,'[特殊药品标志]' As TSYPBZ,");
				stringBuilder.AppendLine("'[限制使用范围]' As XZSYFW,'[限制使用标志]' As XZSYBZ,'[药品注册证号]' As YPZCZH,'[药品注册证号开始日期]' As YPZCZHKSRQ,'[药品注册证号结束日期]' As YPZCZHJSRQ,'[批准文号]' As PZWH,'[批准文号开始日期]' As PZWHKSRQ,'[批准文号结束日期]' As PZWHJSRQ,");
				stringBuilder.AppendLine("'[市场状态]' As SCZT,'[市场状态名称]' As SCZTMC,'[药品注册批件电子档案-不保存]' As YPZCPJDZDA,'[药品补充申请批件电子档案-不保存]' As YPBCSQPJDZDA,'[国家医保药品目录备注]' As GJYBYPMLBZ,'[基本药物标志名称]' As JBYWBZMC,'[基本药物标志]' As JBYWBZ,'[增值税调整药品标志]' As ZZSDZYPBZ,");
				stringBuilder.AppendLine("'[增值税调整药品名称]' As ZZSDZYPMC,'[上市药品目录集药品-不保存]' As SSYPMLJYP,'[医保谈判药品标志]' As YBTPYPBZ,'[医保谈判药品名称]' As YBTPYPMC,'[卫健委药品编码]' As WJWYPBM,'[备注]' As BZ,'[有效标志]' As YXBZ,'[唯一记录号]' As WYJLH,");
				stringBuilder.AppendLine("'[数据创建时间]' As SJCJSJ,'[数据更新时间]' As SJGXSJ,'[版本号]' As BBH,'[版本名称]' As BBMC,'[儿童用药]' As ETYY,'[公司名称]' As GSMC,'[仿制药一致性评价药品]' As FZYYZXPJYP,'[经销企业]' As JXQY,");
				stringBuilder.AppendLine("'[经销企业联系人]' As JXQYLXR,'[经销企业授权书电子档案-不保存]' As JXQYSQSDZDA,'[国家医保药品目录剂型]' As GJYBYPMLJX,'[国家医保药品目录甲乙类标识]' As GJYBYPMLJYLBS,'[消息号ID]' As MSGID,'[业务周期号]' As FYearPeriod");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Insert Into YBMedGDS_1301");
				stringBuilder.AppendLine("(YLMLBM,YPSPM,TYMBH,YPTYM,HXMC,BM,YWMC,ZCMC,");
				stringBuilder.AppendLine("YJBWM,YPJX,YPJXMC,YPLB,YPLBMC,YPGG,YPGGDM,ZCJX,");
				stringBuilder.AppendLine("ZCGG,ZCGGDM,MCYL,SYPC,SGYJ,GJYPBH,YF,ZCYBZ,");
				stringBuilder.AppendLine("SCDLB,SCDLBMC,JJDWLX,FCFYBZ,FCFYBZMC,BZCZ,BZCZMC,BZGG,");
				stringBuilder.AppendLine("BZSL,GNZZ,GYTJ,SMS,KSRQ,JSRQ,ZXSYDW,ZXXSDW,");
				stringBuilder.AppendLine("ZXJLDW,ZXBZSL,ZXBZDW,ZXZJDW,ZXBZDWMC,ZXZJDWMC,ZHB,YPYXQ,");
				stringBuilder.AppendLine("ZXJJDW,WBZJM,PYZJM,FBZCJ,SCQYBH,SCQYMC,TSXJYPBZ,TSYPBZ,");
				stringBuilder.AppendLine("XZSYFW,XZSYBZ,YPZCZH,YPZCZHKSRQ,YPZCZHJSRQ,PZWH,PZWHKSRQ,PZWHJSRQ,");
				stringBuilder.AppendLine("SCZT,SCZTMC,YPZCPJDZDA,YPBCSQPJDZDA,GJYBYPMLBZ,JBYWBZMC,JBYWBZ,ZZSDZYPBZ,");
				stringBuilder.AppendLine("ZZSDZYPMC,SSYPMLJYP,YBTPYPBZ,YBTPYPMC,WJWYPBM,BZ,YXBZ,WYJLH,");
				stringBuilder.AppendLine("SJCJSJ,SJGXSJ,BBH,BBMC,ETYY,GSMC,FZYYZXPJYP,JXQY,");
				stringBuilder.AppendLine("JXQYLXR,JXQYSQSDZDA,GJYBYPMLJX,GJYBYPMLJYLBS,MsgID,FYearPeriod)");
				stringBuilder.AppendLine("select substr('[医疗目录编码]',1,500) As YLMLBM,substr('[药品商品名]',1,500) As YPSPM,substr('[通用名编号]',1,500) As TYMBH,substr('[药品通用名]',1,500) As YPTYM,substr('[化学名称]',1,500) As HXMC,substr('[别名]',1,500) As BM,substr('[英文名称]',1,500) As YWMC,substr('[注册名称]',1,500) As ZCMC,");
				stringBuilder.AppendLine("substr('[药监本位码]',1,500) As YJBWM,substr('[药品剂型]',1,500) As YPJX,substr('[药品剂型名称]',1,500) As YPJXMC,substr('[药品类别]',1,500) As YPLB,substr('[药品类别名称]',1,500) As YPLBMC,substr('[药品规格]',1,500) As YPGG,substr('[药品规格代码]',1,500) As YPGGDM,substr('[注册剂型]',1,500) As ZCJX,");
				stringBuilder.AppendLine("substr('[注册规格]',1,500) As ZCGG,substr('[注册规格代码]',1,500) As ZCGGDM,substr('[每次用量]',1,500) As MCYL,substr('[使用频次]',1,500) As SYPC,substr('[酸根盐基]',1,500) As SGYJ,substr('[国家药品编号]',1,500) As GJYPBH,substr('[用法]',1,500) As YF,substr('[中成药标志]',1,500) As ZCYBZ,");
				stringBuilder.AppendLine("substr('[生产地类别]',1,500) As SCDLB,substr('[生产地类别名称]',1,500) As SCDLBMC,substr('[计价单位类型]',1,500) As JJDWLX,substr('[非处方药标志]',1,500) As FCFYBZ,substr('[非处方药标志名称]',1,500) As FCFYBZMC,substr('[包装材质]',1,500) As BZCZ,substr('[包装材质名称]',1,500) As BZCZMC,substr('[包装规格]',1,500) As BZGG,");
				stringBuilder.AppendLine("substr('[包装数量]',1,500) As BZSL,substr('[功能主治-不保存]',1,500) As GNZZ,substr('[给药途径]',1,500) As GYTJ,substr('[说明书-不保存]',1,500) As SMS,substr('[开始日期]',1,500) As KSRQ,substr('[结束日期]',1,500) As JSRQ,substr('[最小使用单位]',1,500) As ZXSYDW,substr('[最小销售单位]',1,500) As ZXXSDW,");
				stringBuilder.AppendLine("substr('[最小计量单位]',1,500) As ZXJLDW,substr('[最小包装数量]',1,500) As ZXBZSL,substr('[最小包装单位]',1,500) As ZXBZDW,substr('[最小制剂单位]',1,500) As ZXZJDW,substr('[最小包装单位名称]',1,500) As ZXBZDWMC,substr('[最小制剂单位名称]',1,500) As ZXZJDWMC,substr('[转换比]',1,500) As ZHB,substr('[药品有效期]',1,500) As YPYXQ,");
				stringBuilder.AppendLine("substr('[最小计价单位]',1,500) As ZXJJDW,substr('[五笔助记码]',1,500) As WBZJM,substr('[拼音助记码]',1,500) As PYZJM,substr('[分包装厂家]',1,500) As FBZCJ,substr('[生产企业编号]',1,500) As SCQYBH,substr('[生产企业名称]',1,500) As SCQYMC,substr('[特殊限价药品标志]',1,500) As TSXJYPBZ,substr('[特殊药品标志]',1,500) As TSYPBZ,");
				stringBuilder.AppendLine("substr('[限制使用范围]',1,500) As XZSYFW,substr('[限制使用标志]',1,500) As XZSYBZ,substr('[药品注册证号]',1,500) As YPZCZH,substr('[药品注册证号开始日期]',1,500) As YPZCZHKSRQ,substr('[药品注册证号结束日期]',1,500) As YPZCZHJSRQ,substr('[批准文号]',1,500) As PZWH,substr('[批准文号开始日期]',1,500) As PZWHKSRQ,substr('[批准文号结束日期]',1,500) As PZWHJSRQ,");
				stringBuilder.AppendLine("substr('[市场状态]',1,500) As SCZT,substr('[市场状态名称]',1,500) As SCZTMC,substr('[药品注册批件电子档案-不保存]',1,500) As YPZCPJDZDA,substr('[药品补充申请批件电子档案-不保存]',1,500) As YPBCSQPJDZDA,substr('[国家医保药品目录备注]',1,500) As GJYBYPMLBZ,substr('[基本药物标志名称]',1,500) As JBYWBZMC,substr('[基本药物标志]',1,500) As JBYWBZ,substr('[增值税调整药品标志]',1,500) As ZZSDZYPBZ,");
				stringBuilder.AppendLine("substr('[增值税调整药品名称]',1,500) As ZZSDZYPMC,substr('[上市药品目录集药品-不保存]',1,500) As SSYPMLJYP,substr('[医保谈判药品标志]',1,500) As YBTPYPBZ,substr('[医保谈判药品名称]',1,500) As YBTPYPMC,substr('[卫健委药品编码]',1,500) As WJWYPBM,substr('[备注]',1,500) As BZ,substr('[有效标志]',1,500) As YXBZ,substr('[唯一记录号]',1,500) As WYJLH,");
				stringBuilder.AppendLine("substr('[数据创建时间]',1,500) As SJCJSJ,substr('[数据更新时间]',1,500) As SJGXSJ,substr('[版本号]',1,500) As BBH,substr('[版本名称]',1,500) As BBMC,substr('[儿童用药]',1,500) As ETYY,substr('[公司名称]',1,500) As GSMC,substr('[仿制药一致性评价药品]',1,500) As FZYYZXPJYP,substr('[经销企业]',1,500) As JXQY,");
				stringBuilder.AppendLine("substr('[经销企业联系人]',1,500) As JXQYLXR,substr('[经销企业授权书电子档案-不保存]',1,500) As JXQYSQSDZDA,substr('[国家医保药品目录剂型]',1,500) As GJYBYPMLJX,substr('[国家医保药品目录甲乙类标识]',1,500) As GJYBYPMLJYLBS,substr('[消息号ID]',1,500) As MSGID,substr('[业务周期号]',1,500) As FYearPeriod ");
				stringBuilder.AppendLine("from dual");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("西药中成药目录下载1301删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML("1301", "西药中成药目录下载", text3))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 目录对照上传3301()
	{
		FName = "目录对照上传3301";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-目录对照上传3301";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH as 货号,B.PM as 品名, A.HH 定点医药机构目录编号,A.C_YBMC 定点医药机构目录名称,A.ItemDetailType 目录类别,a0.Name as 目录类别名称,");
				stringBuilder.AppendLine("A.C_YBBH as 医疗目录编码,'2000-01-01' 开始日期,'2099-12-31' 结束日期,B.PZWH as 批准文号,A.ModelCode 剂型,");
				stringBuilder.AppendLine("'' 除外内容,'' 项目内涵,A.UnitName 计价单位,A.Standard 规格,A.Standard 包装规格,'' 备注");
				stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join YW_KCK B on B.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedComDataItem  a0 on a.YBCode=a0.YBCode and a0.DataType='LIST_TYPE' and a0.Code=A.ItemDetailType ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.YBCode='YBKGDSSZ' and isnull(A.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("order By A.HH");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH as 货号,B.PM as 品名, A.HH 定点医药机构目录编号,A.C_YBMC 定点医药机构目录名称,A.ItemDetailType 目录类别,a0.Name as 目录类别名称,");
				stringBuilder.AppendLine("A.C_YBBH as 医疗目录编码,'2000-01-01' 开始日期,'2099-12-31' 结束日期,B.PZWH as 批准文号,A.ModelCode 剂型,");
				stringBuilder.AppendLine("'' 除外内容,'' 项目内涵,A.UnitName 计价单位,A.Standard 规格,A.Standard 包装规格,'' 备注");
				stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join YW_KCK B on B.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedComDataItem  a0 on a.YBCode=a0.YBCode and a0.DataType='LIST_TYPE' and a0.Code=A.ItemDetailType ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.YBCode='YBKGDSSZ'  and nvl(A.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("order By A.HH");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 目录对照上传3301更新(string 货号, DataRow ItemRow)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string OpenSQL = "";
		string text = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[货号]", 货号);
		MDataKey.Add("[定点编号]", objSystemProfile.AppOrgID);
		MDataKey.Add("[上传标志]", "1");
		MDataKey.Add("[上传人]", objLogInfo.UserRealGuid);
		MDataKey.Add("[上传时间]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		text = "YBRomen广东省医保-目录对照上传3301更新";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Update YBMedComSubSPXM Set ");
		stringBuilder.AppendLine("C_IsSC='[上传标志]',C_SCGuid='[上传人]',C_SCRQ='[上传时间]' ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and HH='[货号]' and YBCode='YBKGDSSZ' ");
		DBUtils.GetOpenSQL(objAccesser, text, stringBuilder.ToString(), ref OpenSQL);
		DBUtils.Replace_MDataKey(MDataKey, ref OpenSQL);
		OpenSQL = AccesserHelperUtils.ReplaceColumnNameSQL(OpenSQL, ItemRow);
		arrayList.Add(OpenSQL);
		text = "YBRomen广东省医保-目录对照上传3301更新【" + 货号 + "】";
		if (!DBUtils.ExecMsql(objAccesser, text, arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 目录对照撤销3302()
	{
		FName = "目录对照撤销3302";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-目录对照撤销3302";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH as 货号,B.PM as 品名, A.HH 定点医药机构目录编号,A.C_YBMC 定点医药机构目录名称,A.ItemDetailType 目录类别,a0.Name as 目录类别名称,");
				stringBuilder.AppendLine("A.C_YBBH as 医疗目录编码,'2000-01-01' 开始日期,'2099-12-31' 结束日期,B.PZWH as 批准文号,A.ModelCode 剂型,");
				stringBuilder.AppendLine("'' 除外内容,'' 项目内涵,A.UnitName 计价单位,A.Standard 规格,A.Standard 包装规格,'' 备注");
				stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join YW_KCK B on B.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedComDataItem  a0 on a.YBCode=a0.YBCode and a0.DataType='LIST_TYPE' and a0.Code=A.ItemDetailType ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.YBCode='YBKGDSSZ'  and isnull(A.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("order By A.HH");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH as 货号,B.PM as 品名, A.HH 定点医药机构目录编号,A.C_YBMC 定点医药机构目录名称,A.ItemDetailType 目录类别,a0.Name as 目录类别名称,");
				stringBuilder.AppendLine("A.C_YBBH as 医疗目录编码,'2000-01-01' 开始日期,'2099-12-31' 结束日期,B.PZWH as 批准文号,A.ModelCode 剂型,");
				stringBuilder.AppendLine("'' 除外内容,'' 项目内涵,A.UnitName 计价单位,A.Standard 规格,A.Standard 包装规格,'' 备注");
				stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join YW_KCK B on B.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedComDataItem  a0 on a.YBCode=a0.YBCode and a0.DataType='LIST_TYPE' and a0.Code=A.ItemDetailType ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.YBCode='YBKGDSSZ'  and nvl(A.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("order By A.HH");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 目录对照撤销3302更新(string 货号, DataRow ItemRow)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string OpenSQL = "";
		string text = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[货号]", 货号);
		MDataKey.Add("[定点编号]", objSystemProfile.AppOrgID);
		MDataKey.Add("[上传标志]", "0");
		MDataKey.Add("[上传人]", objLogInfo.UserRealGuid);
		MDataKey.Add("[上传时间]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		text = "YBRomen广东省医保-目录对照撤销3302更新";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Update YBMedComSubSPXM Set ");
		stringBuilder.AppendLine("C_IsSC='[上传标志]',C_SCGuid='[上传人]',C_SCRQ='[上传时间]' ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and HH='[货号]' and YBCode='YBKGDSSZ' ");
		DBUtils.GetOpenSQL(objAccesser, text, stringBuilder.ToString(), ref OpenSQL);
		DBUtils.Replace_MDataKey(MDataKey, ref OpenSQL);
		OpenSQL = AccesserHelperUtils.ReplaceColumnNameSQL(OpenSQL, ItemRow);
		arrayList.Add(OpenSQL);
		text = "YBRomen广东省医保-目录对照撤销3302更新【" + 货号 + "】";
		if (!DBUtils.ExecMsql(objAccesser, text, arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 门店已上传目录撤销3302A(string ZBCode)
	{
		FOprName = "总部门店目录撤销3302A";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = FOprName + "总部编号【" + ZBCode + "】";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", objLogInfo.OrgCode);
			dictionary.Add("ZBBH", ZBCode);
			dictionary.Add("OperatorGuid", objLogInfo.UserRealGuid);
			if (!objAccesser.ExecListProcNo(text2, "YBMedGDS_ZBMLImport", dictionary))
			{
				ErrorMsg = text2 + " 失败:" + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-总部门店目录撤销3302A";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH as 货号,B.PM as 品名, A.HH 定点医药机构目录编号,A.C_YBMC 定点医药机构目录名称,A.ItemDetailType 目录类别,a0.Name as 目录类别名称,");
				stringBuilder.AppendLine("A.C_YBBH as 医疗目录编码,'2000-01-01' 开始日期,'2099-12-31' 结束日期,B.PZWH as 批准文号,A.ModelCode 剂型,");
				stringBuilder.AppendLine("'' 除外内容,'' 项目内涵,A.UnitName 计价单位,A.Standard 规格,A.Standard 包装规格,'' 备注");
				stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join YW_KCK B on B.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedComDataItem  a0 on a.YBCode=a0.YBCode and a0.DataType='LIST_TYPE' and a0.Code=A.ItemDetailType ");
				stringBuilder.AppendLine("Where A.SuBBH='[门店编号]' and  A.YBCode='YBKGDSSZ'  and isnull(A.C_YBBH,' ')<>' ' and isnull(A.C_YBBH,' ')<>isnull(A.C_YBSPBH,' ') and isnull(A.C_YBSPBH,' ')<>' '");
				stringBuilder.AppendLine("order By A.HH");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH as 货号,B.PM as 品名, A.HH 定点医药机构目录编号,A.C_YBMC 定点医药机构目录名称,A.ItemDetailType 目录类别,a0.Name as 目录类别名称,");
				stringBuilder.AppendLine("A.C_YBBH as 医疗目录编码,'2000-01-01' 开始日期,'2099-12-31' 结束日期,B.PZWH as 批准文号,A.ModelCode 剂型,");
				stringBuilder.AppendLine("'' 除外内容,'' 项目内涵,A.UnitName 计价单位,A.Standard 规格,A.Standard 包装规格,'' 备注");
				stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join YW_KCK B on B.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedComDataItem  a0 on a.YBCode=a0.YBCode and a0.DataType='LIST_TYPE' and a0.Code=A.ItemDetailType ");
				stringBuilder.AppendLine("Where A.SuBBH='[门店编号]' and  A.YBCode='YBKGDSSZ'  and nvl(A.C_YBBH,' ')<>' ' and nvl(A.C_YBBH,' ')<>nvl(A.C_YBSPBH,' ') and nvl(A.C_YBSPBH,' ')<>' ' ");
				stringBuilder.AppendLine("order By A.HH");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 门店已上传目录撤销3302A更新(string 总部编号, string 货号, DataRow ItemRow)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string OpenSQL = "";
		string text = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[货号]", 货号);
		MDataKey.Add("[定点编号]", objSystemProfile.AppOrgID);
		MDataKey.Add("[上传标志]", "0");
		MDataKey.Add("[上传人]", objLogInfo.UserRealGuid);
		MDataKey.Add("[上传时间]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		text = "YBRomen广东省医保-总部门店目录撤销3302A更新";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("Update A Set  A.C_IsSC='[上传标志]',A.C_SCGuid='[上传人]',A.C_SCRQ='[上传时间]',A.C_YBBH=A.C_YBSPBH ");
			stringBuilder.AppendLine("A.C_YBMC=B.C_YBMC,A.MODELCODE=B.ModelCode,A.UNITNAME=B.UnitName,");
			stringBuilder.AppendLine("A.STANDARD=B.Standard,A.FACTORY=B.Factory,A.ProductArea=B.ProductArea, A.MONITORCODE=B.MONITORCODE,A.PRODUCTCODE=B.PRODUCTCODE,A.SPECCODE=B.SPECCODE,");
			stringBuilder.AppendLine("A.EQMANAGETYPE=B.EQMANAGETYPE,A.REGCODE=B.REGCODE,A.ZXTS=B.ZXTS,A.MAXPRICE=B.MAXPRICE,A.NOTES=B.NOTES,");
			stringBuilder.AppendLine("A.ITEMTYPE=B.ITEMTYPE,A.ITEMDETAILTYPE=B.ITEMDETAILTYPE,A.CFFL=B.CFFL,");
			stringBuilder.AppendLine("A.C_YBBH=B.C_YBBH,A.C_YBSPBH=B.C_YBBH, A.ZXCode=B.ZXCode,A.ZXMC=B.ZXMC,A.ZXDMAXPRICE =B.ZXDMAXPRICE");
			stringBuilder.AppendLine("From  YBMedComSubSPXM A Inner Join ");
			stringBuilder.AppendLine("(Select  B.GUID,A.YBCODE,B.SubBH,A.HH,A.C_YBMC,A.MODELCODE,A.UNITNAME,");
			stringBuilder.AppendLine("A.STANDARD,A.FACTORY,A.ProductArea, A.MONITORCODE,A.PRODUCTCODE,A.SPECCODE,");
			stringBuilder.AppendLine("A.EQMANAGETYPE,A.REGCODE,A.ZXTS,A.MAXPRICE,A.NOTES,A.ITEMTYPE,A.ITEMDETAILTYPE,A.CFFL,A.C_YBBH,A.ZXCode,A.ZXMC,A.ZXDMAXPRICE");
			stringBuilder.AppendLine("From YBMedComSubSPXM A Inner Join YBMedComSubSPXM  B On  A.SuBBH='[总部编号]' and B.SubBH='[门店编号]' and A.YBCode=B.YBCode and  A.HH=B.HH ");
			stringBuilder.AppendLine("Where  A.SubBH='[总部编号]'  and B.SubBH='[门店编号]' and A.HH='[货号]' ) B on A.SubBH='[门店编号]' and A.YBCode=B.YBCode and  A.HH=B.HH ");
			stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.HH='[货号]' ");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("Merge Into YBMedComSubSPXM A using");
			stringBuilder.AppendLine("(Select  B.GUID,A.YBCODE,B.SubBH,A.HH,A.C_YBMC,A.MODELCODE,A.UNITNAME,");
			stringBuilder.AppendLine("A.STANDARD,A.FACTORY,A.ProductArea, A.MONITORCODE,A.PRODUCTCODE,A.SPECCODE,");
			stringBuilder.AppendLine("A.EQMANAGETYPE,A.REGCODE,A.ZXTS,A.MAXPRICE,A.NOTES,A.ITEMTYPE,A.ITEMDETAILTYPE,A.CFFL,A.C_YBBH,A.ZXCode,A.ZXMC,A.ZXDMAXPRICE");
			stringBuilder.AppendLine("From YBMedComSubSPXM A Inner Join YBMedComSubSPXM  B On  A.SuBBH='[总部编号]' and B.SubBH='[门店编号]' and A.YBCode=B.YBCode and  A.HH=B.HH ");
			stringBuilder.AppendLine("Where  A.SubBH='[总部编号]'  and B.SubBH='[门店编号]' and A.HH='[货号]' ) B on (A.SubBH='[门店编号]' and A.YBCode=B.YBCode and  A.HH=B.HH)");
			stringBuilder.AppendLine("When Matched Then Update Set  A.C_IsSC='[上传标志]',A.C_SCGuid='[上传人]',A.C_SCRQ='[上传时间]',A.C_YBBH=A.C_YBSPBH ");
			stringBuilder.AppendLine("A.C_YBMC=B.C_YBMC,A.MODELCODE=B.ModelCode,A.UNITNAME=B.UnitName,");
			stringBuilder.AppendLine("A.STANDARD=B.Standard,A.FACTORY=B.Factory,A.ProductArea=B.ProductArea, A.MONITORCODE=B.MONITORCODE,A.PRODUCTCODE=B.PRODUCTCODE,A.SPECCODE=B.SPECCODE,");
			stringBuilder.AppendLine("A.EQMANAGETYPE=B.EQMANAGETYPE,A.REGCODE=B.REGCODE,A.ZXTS=B.ZXTS,A.MAXPRICE=B.MAXPRICE,A.NOTES=B.NOTES,");
			stringBuilder.AppendLine("A.ITEMTYPE=B.ITEMTYPE,A.ITEMDETAILTYPE=B.ITEMDETAILTYPE,A.CFFL=B.CFFL,");
			stringBuilder.AppendLine("A.C_YBBH=B.C_YBBH,A.C_YBSPBH=B.C_YBBH, A.ZXCode=B.ZXCode,A.ZXMC=B.ZXMC,A.ZXDMAXPRICE =B.ZXDMAXPRICE");
			stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.HH='[货号]'  ");
		}
		DBUtils.GetOpenSQL(objAccesser, text, stringBuilder.ToString(), ref OpenSQL);
		DBUtils.Replace_MDataKey(MDataKey, ref OpenSQL);
		OpenSQL = AccesserHelperUtils.ReplaceColumnNameSQL(OpenSQL, ItemRow);
		arrayList.Add(OpenSQL);
		text = "YBRomen广东省医保-YBRomen广东省医保-总部门店目录撤销3302A更新【" + 货号 + "】";
		if (!DBUtils.ExecMsql(objAccesser, text, arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 医执人员信息查询5102(DataSet DataSource)
	{
		FName = "医执人员信息查询5102";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-医执人员信息查询5102删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_ZXDoctorInfo ");
			stringBuilder.AppendLine("Where CERTNO='[证件号码]' and PRAC_PSN_CODE='[执业人员代码]' and PRAC_CERT_NO='[执业证书编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			OperationType = "YBRomens广东省医保-医执人员信息查询5102新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_ZXDoctorInfo ");
			stringBuilder.AppendLine("(PSN_CERT_TYPE,CERTNO,PRAC_PSN_NO,PRAC_PSN_CODE,PRAC_PSN_NAME,PRAC_PSN_TYPE,PRAC_PSN_CERT,PRAC_CERT_NO,");
			stringBuilder.AppendLine("HI_DR_FLAG,BEGNTIME,ENDTIME,CHG_REA,MSGID,FYEARPERIOD)");
			stringBuilder.AppendLine("Values ('[人员证件类型]','[证件号码]','[执业人员自编号]','[执业人员代码]','[执业人员姓名]','[执业人员分类]','[执业人员资格证书编码]','[执业证书编号]',");
			stringBuilder.AppendLine("'[医保医师标志]','[开始时间]','[结束时间]','[变更原因]','[消息ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			if (!DBUtils.LarTabSave("医执人员信息查询5102删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 冲正交易2601(string SubBH, string BillNo, string BillType)
	{
		string text = "冲正交易2601【门店编号:" + SubBH + ",单据编号：" + BillNo + ",单据类型：" + BillType;
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", objLogInfo.OrgCode);
			dictionary.Add("BillNo", BillNo);
			dictionary.Add("BillType", BillType);
			if (!objAccesser.ExecListProcNo(text, "YBMEDGDSSZExpNeg", dictionary))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			ErrorMsg = text + "异常：" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 总额明细对账_Data入参(string SubBH)
	{
		FName = "总额明细对账_Data入参";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-总额明细对账_Data入参";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select Distinct  INSUTYPE AS 险种类型,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
			stringBuilder.AppendLine("From YBMedGDS_Exp");
			stringBuilder.AppendLine("Where  SubBH='[门店编号]'");
			stringBuilder.AppendLine("Order by CLR_OPTINS");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201表头(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构)
	{
		FName = "总额对账3201表头";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-总额对账3201表头";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  isnull(SUM(isnull(t0.JSHJ,0)),0) 记账总额,isnull(SUM(isnull(D.AmountTax,0)),0) as POS总额,");
				stringBuilder.AppendLine("isnull(SUM(isnull(B.FEEAMT,0)),0) AS 接口总额,isnull(SUM(isnull(C.MEDFEE_SUMAMT,0)),0) as 结算总额,");
				stringBuilder.AppendLine("isnull(SUM(isnull(B.INSACCAMT,0)),0) as 接口YBK,isnull(SUM(isnull(E.FKJE,0)),0) as ERPYBK,  ");
				stringBuilder.AppendLine("isnull(SUM(isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)),0) as JSYBK,");
				stringBuilder.AppendLine("isnull(SUM(isnull(C.FUND_PAY_SUMAMT,0)),0) 结算基金总额,  isnull(SUM(C.ACCT_PAY),0) AS 结算个人账户总额,isnull(SUM(isnull(C.PSN_CASH_PAY,0)),0) 结算现金,");
				stringBuilder.AppendLine("isnull(SUM(isnull(t0.JSHJ,0)-isnull(B.INSACCAMT,0)),0) 接口现金, isnull(SUM(isnull(t0.JSHJ,0)-isnull(E.FKJE,0)),0) ERP现金");
				stringBuilder.AppendLine("From  YBMedComBalance B Inner Join YBMedGDS_Exp C on C.SUBBH=B.SUBBH and C.BILLNO=B.BILLNO and C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("Left Join (Select A.Guid, A.BranchGuid as SubBH,A.BillNo,A.BillType,SuM(B.AmountTax) as AmountTax");
				stringBuilder.AppendLine("           From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid ");
				stringBuilder.AppendLine("           Where A.BranchGuid='[门店编号]' and A.BillDate='[单据日期]'");
				stringBuilder.AppendLine("           Group By A.Guid, A.BranchGuid,A.BillNo,A.BillType");
				stringBuilder.AppendLine("           ) D On B.SUBBH=D.SubBH and D.BillNo=B.LSH");
				stringBuilder.AppendLine("           left Join SubDFKFS E On E.SubBH=B.SubBH and E.XHLSH=B.LSH and Upper(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("Left Join ( Select SubBH,LSH,Sum(JSHJ) as JSHJ From   ");
				stringBuilder.AppendLine("SubFHD  Where SubBH='[门店编号]' and KDRQ='[单据日期]' ");
				stringBuilder.AppendLine("Group By SubBH,LSH) t0 on t0.SubBH=B.SubBH and t0.LSH=B.LSH     ");
				stringBuilder.AppendLine("left Join YBMedGDS_ICBaseInfo t1 On B.SubBH=t1.SubBH and B.BillNo=t1.BillNo and B.BillType=t1.BillType ");
				stringBuilder.AppendLine("Left Join Organization t2 On t2.code=B.subbh");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t3 on t3.YBCode='YBKGDSSZ' and t3.DataType='INSUTYPE' and C.INSUTYPE=t3.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t4 on t4.YBCode='YBKGDSSZ' and t4.DataType='MDTRT_CERT_TYPE' and C.MDTRT_CERT_TYPE=t4.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t5 on t4.YBCode='YBKGDSSZ' and t5.DataType='MED_TYPE' and C.MED_TYPE=t5.Code");
				stringBuilder.AppendLine("Where B.YBCODE='YBKGDSSZ' and  B.SubBH='[门店编号]'  and B.BillDate='[单据日期]'  and B.DataType='结算' and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'    and C.CLR_TYPE='[清算类别]'  ");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  nvl(SUM(nvl(t0.JSHJ,0)),0) 记账总额,nvl(SUM(nvl(D.AmountTax,0)),0) as POS总额,");
				stringBuilder.AppendLine("nvl(SUM(nvl(B.FEEAMT,0)),0) AS 接口总额,nvl(SUM(nvl(C.MEDFEE_SUMAMT,0)),0) as 结算总额,");
				stringBuilder.AppendLine("nvl(SUM(nvl(B.INSACCAMT,0)),0) as 接口YBK,nvl(SUM(nvl(E.FKJE,0)),0) as ERPYBK,  ");
				stringBuilder.AppendLine("nvl(SUM(nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0)),0) as JSYBK,");
				stringBuilder.AppendLine("nvl(SUM(nvl(C.FUND_PAY_SUMAMT,0)),0) 结算基金总额,  nvl(SUM(C.ACCT_PAY),0) AS 结算个人账户总额,nvl(SUM(nvl(C.PSN_CASH_PAY,0)),0) 结算现金,");
				stringBuilder.AppendLine("nvl(SUM(nvl(t0.JSHJ,0)-nvl(B.INSACCAMT,0)),0) 接口现金, nvl(SUM(nvl(t0.JSHJ,0)-nvl(E.FKJE,0)),0) ERP现金");
				stringBuilder.AppendLine("From  YBMedComBalance B Inner Join YBMedGDS_Exp C on C.SUBBH=B.SUBBH and C.BILLNO=B.BILLNO and C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("Left Join (Select A.Guid, A.BranchGuid as SubBH,A.BillNo,A.BillType,SuM(B.AmountTax) as AmountTax");
				stringBuilder.AppendLine("           From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid ");
				stringBuilder.AppendLine("           Where A.BranchGuid='[门店编号]' and A.BillDate=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("           Group By A.Guid, A.BranchGuid,A.BillNo,A.BillType");
				stringBuilder.AppendLine("           ) D On B.SUBBH=D.SubBH and D.BillNo=B.LSH");
				stringBuilder.AppendLine("           left Join SubDFKFS E On E.SubBH=B.SubBH and E.XHLSH=B.LSH and Upper(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("Left Join ( Select SubBH,LSH,Sum(JSHJ) as JSHJ From   ");
				stringBuilder.AppendLine("SubFHD  Where SubBH='[门店编号]' and KDRQ=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("Group By SubBH,LSH) t0 on t0.SubBH=B.SubBH and t0.LSH=B.LSH     ");
				stringBuilder.AppendLine("left Join YBMedGDS_ICBaseInfo t1 On B.SubBH=t1.SubBH and B.BillNo=t1.BillNo and B.BillType=t1.BillType ");
				stringBuilder.AppendLine("Left Join Organization t2 On t2.code=B.subbh");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t3 on t3.YBCode='YBKGDSSZ' and t3.DataType='INSUTYPE' and C.INSUTYPE=t3.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t4 on t4.YBCode='YBKGDSSZ' and t4.DataType='MDTRT_CERT_TYPE' and C.MDTRT_CERT_TYPE=t4.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t5 on t4.YBCode='YBKGDSSZ' and t5.DataType='MED_TYPE' and C.MED_TYPE=t5.Code");
				stringBuilder.AppendLine("Where B.YBCODE='YBKGDSSZ' and  B.SubBH='[门店编号]'  and B.BillDate=to_date('[单据日期]','yyyy-MM-dd')  and B.DataType='结算' and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'   and C.CLR_TYPE='[清算类别]' ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201表体明细(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构)
	{
		FName = "总额对账3201表体明细";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-总额对账3201表体明细";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B.SubBH,B.BillNo,B.BillType,  ");
				stringBuilder.AppendLine("Case When isnull(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
				stringBuilder.AppendLine("Case When isnull(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
				stringBuilder.AppendLine("case when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算' Then '已结算未记账'   ");
				stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='结算' Then '已结算已记账'  ");
				stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='预结算' Then '预结算未记账'  ");
				stringBuilder.AppendLine("Else isnull(B.DataType,' ') End  as ERP单据状态,");
				stringBuilder.AppendLine("B.CheckFlag 总额对账标志, B.CheckMXFlag 明细对账标志,B.UpLoadFlag 基金上传标志,");
				stringBuilder.AppendLine("B.LSH as 流水号,B.BillDate as 单据日期,Case When isnull(B.BillType,' ')='5' then '销售' When isnull(B.BillType,' ')='7' then '销售退回' Else '其它' End  as 单据类型名称, ");
				stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,isnull(t3.Name,C.INSUTYPE) AS 险种类型,");
				stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,isnull(t4.name,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,isnull(t5.name,C.MED_TYPE) AS 医疗类别,");
				stringBuilder.AppendLine("isnull(t0.JSHJ,0) 记账总额,isnull(D.AmountTax,0) as POS总额,isnull(t0.JSHJ,0)-isnull(D.AmountTax,0) as ERP总额差异,");
				stringBuilder.AppendLine("isnull(B.FEEAMT,0) AS 接口总额,isnull(C.MEDFEE_SUMAMT,0) as 结算总额,isnull(B.FEEAMT,0)-isnull(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
				stringBuilder.AppendLine("isnull(B.INSACCAMT,0) as 接口YBK,isnull(E.FKJE,0) as ERPYBK,  isnull(B.INSACCAMT,0) -isnull(E.FKJE,0) as 接口与ERP收款YBK差异,");
				stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0) as JSYBK, isnull(B.INSACCAMT,0)- (isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)) as 接口与中心YBK差异,");
				stringBuilder.AppendLine("isnull(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,isnull(C.PSN_CASH_PAY,0) 结算现金,");
				stringBuilder.AppendLine("isnull(t0.JSHJ,0)-isnull(B.INSACCAMT,0) 接口现金, isnull(t0.JSHJ,0)-isnull(E.FKJE,0) ERP现金,(isnull(t0.JSHJ,0)-isnull(B.INSACCAMT,0))-(isnull(t0.JSHJ,0)-isnull(E.FKJE,0)) 接口与ERP现金差异,");
				stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0) AS 医疗费总额,isnull(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,isnull(C.ACCT_PAY,0) AS 个人账户支付金额,");
				stringBuilder.AppendLine("Case When isnull(B.BillType,'100')='7' Then '1' Else '0' End 退费结算标志,");
				stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
				stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
				stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
				stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
				stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
				stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
				stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
				stringBuilder.AppendLine("From  YBMedComBalance B Inner Join YBMedGDS_Exp C on C.SUBBH=B.SUBBH and C.BILLNO=B.BILLNO and C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("Left Join (Select A.Guid, A.BranchGuid as SubBH,A.BillNo,A.BillType,SuM(B.AmountTax) as AmountTax");
				stringBuilder.AppendLine("           From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid ");
				stringBuilder.AppendLine("           Where A.BranchGuid='[门店编号]' and A.BillDate='[单据日期]'");
				stringBuilder.AppendLine("           Group By A.Guid, A.BranchGuid,A.BillNo,A.BillType");
				stringBuilder.AppendLine("           ) D On B.SUBBH=D.SubBH and D.BillNo=B.LSH");
				stringBuilder.AppendLine("           left Join SubDFKFS E On E.SubBH=B.SubBH and E.XHLSH=B.LSH and Upper(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("Left Join ( Select SubBH,LSH,Sum(JSHJ) as JSHJ From   ");
				stringBuilder.AppendLine("SubFHD  Where SubBH='[门店编号]' and KDRQ='[单据日期]' ");
				stringBuilder.AppendLine("Group By SubBH,LSH) t0 on t0.SubBH=B.SubBH and t0.LSH=B.LSH     ");
				stringBuilder.AppendLine("left Join YBMedGDS_ICBaseInfo t1 On B.SubBH=t1.SubBH and B.BillNo=t1.BillNo and B.BillType=t1.BillType ");
				stringBuilder.AppendLine("Left Join Organization t2 On t2.code=B.subbh");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t3 on t3.YBCode='YBKGDSSZ' and t3.DataType='INSUTYPE' and C.INSUTYPE=t3.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t4 on t4.YBCode='YBKGDSSZ' and t4.DataType='MDTRT_CERT_TYPE' and C.MDTRT_CERT_TYPE=t4.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t5 on t4.YBCode='YBKGDSSZ' and t5.DataType='MED_TYPE' and C.MED_TYPE=t5.Code");
				stringBuilder.AppendLine("Where B.YBCODE='YBKGDSSZ' and  B.SubBH='[门店编号]'  and B.BillDate='[单据日期]'  and B.DataType='结算' and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'     and C.CLR_TYPE='[清算类别]'   ");
				stringBuilder.AppendLine("order by B.BillDate,B.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
				stringBuilder.AppendLine("Case When nvl(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
				stringBuilder.AppendLine("Case When nvl(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
				stringBuilder.AppendLine("case when nvl(t0.LsH,' ')=' ' and  nvl(B.DataType,' ')='结算' Then '已结算未记账'   ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='结算' Then '已结算已记账'  ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='预结算' Then '预结算未记账'  ");
				stringBuilder.AppendLine("Else nvl(B.DataType,' ') End  as ERP单据状态,");
				stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
				stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN nvl(B.BILLTYPE,' ')='5' THEN '销售' WHEN nvl(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
				stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,nvl(T3.NAME,C.INSUTYPE) AS 险种类型,");
				stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,nvl(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,nvl(T5.NAME,C.MED_TYPE) AS 医疗类别,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0) 记账总额,nvl(D.AMOUNTTAX,0) AS POS总额,nvl(T0.JSHJ,0)-nvl(D.AMOUNTTAX,0) AS ERP总额差异,");
				stringBuilder.AppendLine("nvl(B.FEEAMT,0) AS 接口总额,nvl(C.MEDFEE_SUMAMT,0) AS 结算总额,nvl(B.FEEAMT,0)-nvl(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
				stringBuilder.AppendLine("nvl(B.INSACCAMT,0) AS 接口YBK,nvl(E.FKJE,0) AS ERPYBK,  nvl(B.INSACCAMT,0) -nvl(E.FKJE,0) AS 接口与ERP收款YBK差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0) AS JSYBK, nvl(B.INSACCAMT,0)- (nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
				stringBuilder.AppendLine("nvl(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,nvl(C.PSN_CASH_PAY,0) 结算现金,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0) 接口现金, nvl(T0.JSHJ,0)-nvl(E.FKJE,0) ERP现金,(nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0))-(nvl(T0.JSHJ,0)-nvl(E.FKJE,0)) 接口与ERP现金差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0) AS 医疗费总额,nvl(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,nvl(C.ACCT_PAY,0) AS 个人账户支付金额,");
				stringBuilder.AppendLine("CASE WHEN nvl(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
				stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
				stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
				stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
				stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
				stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
				stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
				stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
				stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
				stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
				stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
				stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
				stringBuilder.AppendLine("           LEFT JOIN SUBDFKFS E ON E.SUBBH=B.SUBBH AND E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("LEFT JOIN ( SELECT SUBBH,LSH,SUM(JSHJ) AS JSHJ FROM   ");
				stringBuilder.AppendLine("SUBFHD  WHERE SUBBH='[门店编号]' AND KDRQ=to_date('[单据日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("GROUP BY SUBBH,LSH) T0 ON T0.SUBBH=B.SUBBH AND T0.LSH=B.LSH     ");
				stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
				stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
				stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine(" AND B.DATATYPE='结算' and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'   and   C.CLR_TYPE='[清算类别]'  ");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201计算(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构, string MsgID, string FYearPeriod, string OperatorGuid)
	{
		FName = "总额对账3201计算【" + SubBH + "】【" + BillDate + "】";
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", SubBH);
		MDataKey.Add("[单据日期]", BillDate);
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", SubBH);
			dictionary.Add("BillDate", BillDate);
			dictionary.Add("INSUTYPE", 险种类型);
			dictionary.Add("JSType", 清算类别);
			dictionary.Add("JSOrgCode", 清算经办机构);
			dictionary.Add("MsgID", MsgID);
			dictionary.Add("FYearPeriod", FYearPeriod);
			dictionary.Add("OperatorGuid", OperatorGuid);
			if (!objAccesser.ExecListProcNo(FName, "YBMedGDS_CreAcctZE", dictionary))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201计算数据(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构)
	{
		FName = "总额对账3201计算数据";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-总额对账3201计算数据";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select SUBBH AS 门店编号,BILLDATE AS 单据日期,INSUTYPE AS 险种,CLR_TYPE AS 清算类别,SETL_OPTINS AS 结算经办机构,STMT_BEGNDATE AS 对账开始日期,");
			stringBuilder.AppendLine("STMT_ENDDATE AS 对账结束日期");
			stringBuilder.AppendLine(",MEDFEE_SUMAMT AS 医疗费总额,FUND_PAY_SUMAMT AS 基金支付总额,ACCT_PAY AS 个人账户支付金额,FIXMEDINS_SETL_CNT AS 定点医药机构结算笔数,");
			stringBuilder.AppendLine("STMT_RSLT AS 对账结果,STMT_RSLT_DSCR AS 对账结果说明,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
			stringBuilder.AppendLine("From YBMedGDS_AcctZE");
			stringBuilder.AppendLine("Where SubBH='[门店编号]'  and BILLDATE='[单据日期]' and INSUTYPE='[险种]'  and CLR_TYPE='[清算类别]' and SETL_OPTINS='[结算经办机构]' ");
			stringBuilder.AppendLine("Order by SUBBH,BILLDATE");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201更新(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 结算经办机构, string MsgID, string FYearPeriod, string OperatorGuid, string AcctFlag, string AcctMsg)
	{
		FName = "总额对账3201更新【" + SubBH + "】【" + BillDate + "】";
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", SubBH);
		MDataKey.Add("[单据日期]", BillDate);
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", SubBH);
			dictionary.Add("BillDate", BillDate);
			dictionary.Add("INSUTYPE", 险种类型);
			dictionary.Add("JSType", 清算类别);
			dictionary.Add("JSOrgCode", 结算经办机构);
			dictionary.Add("MsgID", MsgID);
			dictionary.Add("FYearPeriod", FYearPeriod);
			dictionary.Add("OperatorGuid", OperatorGuid);
			dictionary.Add("AcctFlag", AcctFlag);
			dictionary.Add("AcctMsg", AcctMsg);
			if (!objAccesser.ExecListProcNo(FName, "YBMedGDS_AcctZEUpdate", dictionary))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 明细对账3202表头(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构)
	{
		FName = "明细对账3202表头";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-明细对账3202表头";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  isnull(SUM(isnull(t0.JSHJ,0)),0) 记账总额,isnull(SUM(isnull(D.AmountTax,0)),0) as POS总额,");
				stringBuilder.AppendLine("isnull(SUM(isnull(B.FEEAMT,0)),0) AS 接口总额,isnull(SUM(isnull(C.MEDFEE_SUMAMT,0)),0) as 结算总额,");
				stringBuilder.AppendLine("isnull(SUM(isnull(B.INSACCAMT,0)),0) as 接口YBK,isnull(SUM(isnull(E.FKJE,0)),0) as ERPYBK,  ");
				stringBuilder.AppendLine("isnull(SUM(isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)),0) as JSYBK,");
				stringBuilder.AppendLine("isnull(SUM(isnull(C.FUND_PAY_SUMAMT,0)),0) 结算基金总额,  isnull(SUM(C.ACCT_PAY),0) AS 结算个人账户总额,isnull(SUM(isnull(C.PSN_CASH_PAY,0)),0) 结算现金,");
				stringBuilder.AppendLine("isnull(SUM(isnull(t0.JSHJ,0)-isnull(B.INSACCAMT,0)),0) 接口现金, isnull(SUM(isnull(t0.JSHJ,0)-isnull(E.FKJE,0)),0) ERP现金");
				stringBuilder.AppendLine("From  YBMedComBalance B Inner Join YBMedGDS_Exp C on C.SUBBH=B.SUBBH and C.BILLNO=B.BILLNO and C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("Left Join (Select A.Guid, A.BranchGuid as SubBH,A.BillNo,A.BillType,SuM(B.AmountTax) as AmountTax");
				stringBuilder.AppendLine("           From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid ");
				stringBuilder.AppendLine("           Where A.BranchGuid='[门店编号]' and A.BillDate='[单据日期]'");
				stringBuilder.AppendLine("           Group By A.Guid, A.BranchGuid,A.BillNo,A.BillType");
				stringBuilder.AppendLine("           ) D On B.SUBBH=D.SubBH and D.BillNo=B.LSH");
				stringBuilder.AppendLine("           left Join SubDFKFS E On E.SubBH=B.SubBH and E.XHLSH=B.LSH and Upper(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("Left Join ( Select SubBH,LSH,Sum(JSHJ) as JSHJ From   ");
				stringBuilder.AppendLine("SubFHD  Where SubBH='[门店编号]' and KDRQ='[单据日期]' ");
				stringBuilder.AppendLine("Group By SubBH,LSH) t0 on t0.SubBH=B.SubBH and t0.LSH=B.LSH     ");
				stringBuilder.AppendLine("left Join YBMedGDS_ICBaseInfo t1 On B.SubBH=t1.SubBH and B.BillNo=t1.BillNo and B.BillType=t1.BillType ");
				stringBuilder.AppendLine("Left Join Organization t2 On t2.code=B.subbh");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t3 on t3.YBCode='YBKGDSSZ' and t3.DataType='INSUTYPE' and C.INSUTYPE=t3.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t4 on t4.YBCode='YBKGDSSZ' and t4.DataType='MDTRT_CERT_TYPE' and C.MDTRT_CERT_TYPE=t4.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t5 on t4.YBCode='YBKGDSSZ' and t5.DataType='MED_TYPE' and C.MED_TYPE=t5.Code");
				stringBuilder.AppendLine("Where B.YBCODE='YBKGDSSZ' and  B.SubBH='[门店编号]'  and B.BillDate='[单据日期]'  and B.DataType='结算'  and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'    and C.CLR_TYPE='[清算类别]'  ");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  nvl(SUM(nvl(t0.JSHJ,0)),0) 记账总额,nvl(SUM(nvl(D.AmountTax,0)),0) as POS总额,");
				stringBuilder.AppendLine("nvl(SUM(nvl(B.FEEAMT,0)),0) AS 接口总额,nvl(SUM(nvl(C.MEDFEE_SUMAMT,0)),0) as 结算总额,");
				stringBuilder.AppendLine("nvl(SUM(nvl(B.INSACCAMT,0)),0) as 接口YBK,nvl(SUM(nvl(E.FKJE,0)),0) as ERPYBK,  ");
				stringBuilder.AppendLine("nvl(SUM(nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0)),0) as JSYBK,");
				stringBuilder.AppendLine("nvl(SUM(nvl(C.FUND_PAY_SUMAMT,0)),0) 结算基金总额,  nvl(SUM(C.ACCT_PAY),0) AS 结算个人账户总额,nvl(SUM(nvl(C.PSN_CASH_PAY,0)),0) 结算现金,");
				stringBuilder.AppendLine("nvl(SUM(nvl(t0.JSHJ,0)-nvl(B.INSACCAMT,0)),0) 接口现金, nvl(SUM(nvl(t0.JSHJ,0)-nvl(E.FKJE,0)),0) ERP现金");
				stringBuilder.AppendLine("From  YBMedComBalance B Inner Join YBMedGDS_Exp C on C.SUBBH=B.SUBBH and C.BILLNO=B.BILLNO and C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("Left Join (Select A.Guid, A.BranchGuid as SubBH,A.BillNo,A.BillType,SuM(B.AmountTax) as AmountTax");
				stringBuilder.AppendLine("           From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid ");
				stringBuilder.AppendLine("           Where A.BranchGuid='[门店编号]' and A.BillDate=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("           Group By A.Guid, A.BranchGuid,A.BillNo,A.BillType");
				stringBuilder.AppendLine("           ) D On B.SUBBH=D.SubBH and D.BillNo=B.LSH");
				stringBuilder.AppendLine("           left Join SubDFKFS E On E.SubBH=B.SubBH and E.XHLSH=B.LSH and Upper(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("Left Join ( Select SubBH,LSH,Sum(JSHJ) as JSHJ From   ");
				stringBuilder.AppendLine("SubFHD  Where SubBH='[门店编号]' and KDRQ=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("Group By SubBH,LSH) t0 on t0.SubBH=B.SubBH and t0.LSH=B.LSH     ");
				stringBuilder.AppendLine("left Join YBMedGDS_ICBaseInfo t1 On B.SubBH=t1.SubBH and B.BillNo=t1.BillNo and B.BillType=t1.BillType ");
				stringBuilder.AppendLine("Left Join Organization t2 On t2.code=B.subbh");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t3 on t3.YBCode='YBKGDSSZ' and t3.DataType='INSUTYPE' and C.INSUTYPE=t3.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t4 on t4.YBCode='YBKGDSSZ' and t4.DataType='MDTRT_CERT_TYPE' and C.MDTRT_CERT_TYPE=t4.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t5 on t4.YBCode='YBKGDSSZ' and t5.DataType='MED_TYPE' and C.MED_TYPE=t5.Code");
				stringBuilder.AppendLine("Where B.YBCODE='YBKGDSSZ' and  B.SubBH='[门店编号]'  and B.BillDate=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("and B.DataType='结算' and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'   and   C.CLR_TYPE='[清算类别]' ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 明细对账3202表体明细(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构)
	{
		FName = "明细对账3202表体明细";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-明细对账3202表体明细";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B.SubBH,B.BillNo,B.BillType,  ");
				stringBuilder.AppendLine("Case When isnull(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
				stringBuilder.AppendLine("Case When isnull(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
				stringBuilder.AppendLine("case when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算' Then '已结算未记账'   ");
				stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='结算' Then '已结算已记账'  ");
				stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='预结算' Then '预结算未记账'  ");
				stringBuilder.AppendLine("Else isnull(B.DataType,' ') End  as ERP单据状态,");
				stringBuilder.AppendLine("B.CheckFlag 总额对账标志, B.CheckMXFlag 明细对账标志,B.UpLoadFlag 基金上传标志,");
				stringBuilder.AppendLine("B.LSH as 流水号,B.BillDate as 单据日期,Case When isnull(B.BillType,' ')='5' then '销售' When isnull(B.BillType,' ')='7' then '销售退回' Else '其它' End  as 单据类型名称, ");
				stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,isnull(t3.Name,C.INSUTYPE) AS 险种类型,");
				stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,isnull(t4.name,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,isnull(t5.name,C.MED_TYPE) AS 医疗类别,");
				stringBuilder.AppendLine("isnull(t0.JSHJ,0) 记账总额,isnull(D.AmountTax,0) as POS总额,isnull(t0.JSHJ,0)-isnull(D.AmountTax,0) as ERP总额差异,");
				stringBuilder.AppendLine("isnull(B.FEEAMT,0) AS 接口总额,isnull(C.MEDFEE_SUMAMT,0) as 结算总额,isnull(B.FEEAMT,0)-isnull(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
				stringBuilder.AppendLine("isnull(B.INSACCAMT,0) as 接口YBK,isnull(E.FKJE,0) as ERPYBK,  isnull(B.INSACCAMT,0) -isnull(E.FKJE,0) as 接口与ERP收款YBK差异,");
				stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0) as JSYBK, isnull(B.INSACCAMT,0)- (isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)) as 接口与中心YBK差异,");
				stringBuilder.AppendLine("isnull(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,isnull(C.PSN_CASH_PAY,0) 结算现金,");
				stringBuilder.AppendLine("isnull(t0.JSHJ,0)-isnull(B.INSACCAMT,0) 接口现金, isnull(t0.JSHJ,0)-isnull(E.FKJE,0) ERP现金,(isnull(t0.JSHJ,0)-isnull(B.INSACCAMT,0))-(isnull(t0.JSHJ,0)-isnull(E.FKJE,0)) 接口与ERP现金差异,");
				stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0) AS 医疗费总额,isnull(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,isnull(C.ACCT_PAY,0) AS 个人账户支付金额,");
				stringBuilder.AppendLine("Case When isnull(B.BillType,'100')='7' Then '1' Else '0' End 退费结算标志,");
				stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
				stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
				stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
				stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
				stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
				stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
				stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
				stringBuilder.AppendLine("From  YBMedComBalance B Inner Join YBMedGDS_Exp C on C.SUBBH=B.SUBBH and C.BILLNO=B.BILLNO and C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("Left Join (Select A.Guid, A.BranchGuid as SubBH,A.BillNo,A.BillType,SuM(B.AmountTax) as AmountTax");
				stringBuilder.AppendLine("           From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid ");
				stringBuilder.AppendLine("           Where A.BranchGuid='[门店编号]' and A.BillDate='[单据日期]'");
				stringBuilder.AppendLine("           Group By A.Guid, A.BranchGuid,A.BillNo,A.BillType");
				stringBuilder.AppendLine("           ) D On B.SUBBH=D.SubBH and D.BillNo=B.LSH");
				stringBuilder.AppendLine("           left Join SubDFKFS E On E.SubBH=B.SubBH and E.XHLSH=B.LSH and Upper(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("Left Join ( Select SubBH,LSH,Sum(JSHJ) as JSHJ From   ");
				stringBuilder.AppendLine("SubFHD  Where SubBH='[门店编号]' and KDRQ='[单据日期]' ");
				stringBuilder.AppendLine("Group By SubBH,LSH) t0 on t0.SubBH=B.SubBH and t0.LSH=B.LSH     ");
				stringBuilder.AppendLine("left Join YBMedGDS_ICBaseInfo t1 On B.SubBH=t1.SubBH and B.BillNo=t1.BillNo and B.BillType=t1.BillType ");
				stringBuilder.AppendLine("Left Join Organization t2 On t2.code=B.subbh");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t3 on t3.YBCode='YBKGDSSZ' and t3.DataType='INSUTYPE' and C.INSUTYPE=t3.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t4 on t4.YBCode='YBKGDSSZ' and t4.DataType='MDTRT_CERT_TYPE' and C.MDTRT_CERT_TYPE=t4.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t5 on t4.YBCode='YBKGDSSZ' and t5.DataType='MED_TYPE' and C.MED_TYPE=t5.Code");
				stringBuilder.AppendLine("Where B.YBCODE='YBKGDSSZ' and  B.SubBH='[门店编号]'  and B.BillDate='[单据日期]'  and B.DataType='结算' and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'   and   C.CLR_TYPE='[清算类别]'  ");
				stringBuilder.AppendLine("order by B.BillDate,B.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
				stringBuilder.AppendLine("Case When nvl(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
				stringBuilder.AppendLine("Case When nvl(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
				stringBuilder.AppendLine("case when nvl(t0.LsH,' ')=' ' and  nvl(B.DataType,' ')='结算' Then '已结算未记账'   ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='结算' Then '已结算已记账'  ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='预结算' Then '预结算未记账'  ");
				stringBuilder.AppendLine("Else nvl(B.DataType,' ') End  as ERP单据状态,");
				stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
				stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN nvl(B.BILLTYPE,' ')='5' THEN '销售' WHEN nvl(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
				stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,nvl(T3.NAME,C.INSUTYPE) AS 险种类型,");
				stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,nvl(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,nvl(T5.NAME,C.MED_TYPE) AS 医疗类别,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0) 记账总额,nvl(D.AMOUNTTAX,0) AS POS总额,nvl(T0.JSHJ,0)-nvl(D.AMOUNTTAX,0) AS ERP总额差异,");
				stringBuilder.AppendLine("nvl(B.FEEAMT,0) AS 接口总额,nvl(C.MEDFEE_SUMAMT,0) AS 结算总额,nvl(B.FEEAMT,0)-nvl(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
				stringBuilder.AppendLine("nvl(B.INSACCAMT,0) AS 接口YBK,nvl(E.FKJE,0) AS ERPYBK,  nvl(B.INSACCAMT,0) -nvl(E.FKJE,0) AS 接口与ERP收款YBK差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0) AS JSYBK, nvl(B.INSACCAMT,0)- (nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
				stringBuilder.AppendLine("nvl(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,nvl(C.PSN_CASH_PAY,0) 结算现金,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0) 接口现金, nvl(T0.JSHJ,0)-nvl(E.FKJE,0) ERP现金,(nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0))-(nvl(T0.JSHJ,0)-nvl(E.FKJE,0)) 接口与ERP现金差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0) AS 医疗费总额,nvl(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,nvl(C.ACCT_PAY,0) AS 个人账户支付金额,");
				stringBuilder.AppendLine("CASE WHEN nvl(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
				stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
				stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
				stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
				stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
				stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
				stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
				stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
				stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
				stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
				stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
				stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
				stringBuilder.AppendLine("           LEFT JOIN SUBDFKFS E ON E.SUBBH=B.SUBBH AND E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("LEFT JOIN ( SELECT SUBBH,LSH,SUM(JSHJ) AS JSHJ FROM   ");
				stringBuilder.AppendLine("SUBFHD  WHERE SUBBH='[门店编号]' AND KDRQ=to_date('[单据日期]','yyyy-MM-dd')");
				stringBuilder.AppendLine("GROUP BY SUBBH,LSH) T0 ON T0.SUBBH=B.SUBBH AND T0.LSH=B.LSH     ");
				stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
				stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
				stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE=to_date('[单据日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine(" AND B.DATATYPE='结算'  and C.INSUTYPE='[险种]'  and C.CLR_OPTINS='[清算经办机构]'   and   C.CLR_TYPE='[清算类别]'  ");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 明细对账3202计算(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构, string MsgID, string FYearPeriod, string OperatorGuid)
	{
		FName = "明细对账3202计算【" + SubBH + "】【" + BillDate + "】";
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", SubBH);
		MDataKey.Add("[单据日期]", BillDate);
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", SubBH);
			dictionary.Add("BillDate", BillDate);
			dictionary.Add("INSUTYPE", 险种类型);
			dictionary.Add("JSType", 清算类别);
			dictionary.Add("JSOrgCode", 清算经办机构);
			dictionary.Add("MsgID", MsgID);
			dictionary.Add("FYearPeriod", FYearPeriod);
			dictionary.Add("OperatorGuid", OperatorGuid);
			if (!objAccesser.ExecListProcNo(FName, "YBMedGDS_CreAcctMXZE", dictionary))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 明细对账3202计算数据(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 清算经办机构)
	{
		FName = "明细对账3202计算数据";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			OperationType = "YBRomens广东省医保-明细对账3202计算数据主表";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select SUBBH AS 门店编号,BILLDATE AS 单据日期,SETL_OPTINS AS 结算经办机构,clr_type as 清算类别, FILE_QURY_NO AS 文件查询号,STMT_BEGNDATE AS 对账开始日期,STMT_ENDDATE AS 对账结束日期,MEDFEE_SUMAMT AS 医疗费总额");
			stringBuilder.AppendLine(",FUND_PAY_SUMAMT AS 基金支付总额,CASH_PAYAMT AS 现金支付金额,FIXMEDINS_SETL_CNT AS 定点医药机构结算笔数,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
			stringBuilder.AppendLine("From YBMedGDS_AcctMXZE");
			stringBuilder.AppendLine("Where SubBH='[门店编号]'  and BILLDATE='[单据日期]'  ");
			stringBuilder.AppendLine("Order by SUBBH,BILLDATE");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dataSet = objAccesser.GetDataSet(text);
			dataSet.Tables[0].TableName = "结算总额";
			OperationType = "YBRomens广东省医保-明细对账3202计算数据子表";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select SUBBH AS 门店编号,BILLNO AS 单据编号,BILLTYPE AS 单据类型,BILLDATE AS 单据日期,SETL_ID AS 结算ID,MDTRT_ID AS 就诊ID,PSN_NO AS 人员编号");
			stringBuilder.AppendLine(",MEDFEE_SUMAMT AS 医疗费总额,FUND_PAY_SUMAMT AS 基金支付总额,ACCT_PAY AS 个人账户支出,REFD_SETL_FLAG AS 退费结算标志,MSGID AS 发送方报文ID,STMT_RSLT AS 对账结果,FREFD_SETL_FLAG AS 返回退费结算标志,MEMO AS 备注");
			stringBuilder.AppendLine(",FMSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
			stringBuilder.AppendLine("From YBMedGDS_AcctMX");
			stringBuilder.AppendLine("Where SubBH='[门店编号]'  and BILLDATE='[单据日期]'  ");
			stringBuilder.AppendLine("Order by SUBBH,BILLDATE");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[单据日期]", BillDate);
			text = text.Replace("[险种]", 险种类型);
			text = text.Replace("[险种类型]", 险种类型);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 清算经办机构);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			dataSet2 = objAccesser.GetDataSet(text);
			dataSet2.Tables[0].TableName = "结算明细";
			dsReturn = new DataSet();
			dsReturn.Tables.Add(dataSet.Tables[0].Copy());
			dsReturn.Tables.Add(dataSet2.Tables[0].Copy());
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 明细对账3202更新(string SubBH, string BillDate, string 险种类型, string 清算类别, string 清算方式, string 结算经办机构, string MsgID, string FYearPeriod, string OperatorGuid, DataTable DataSource)
	{
		FName = "医药机构费用结算对总账3201更新【" + SubBH + "】【" + BillDate + "】";
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", SubBH);
		MDataKey.Add("[单据日期]", BillDate);
		try
		{
			ErrorMsg = "";
			OperationType = "YBRomens广东省医保-中心端下载3202明细删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_AcctZXDMX ");
			stringBuilder.AppendLine("Where SETL_ID='[结算ID]' and MDTRT_ID='[就诊ID]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text3 = hashtable["SelectSQL"].ToString();
			text3 = text3.Replace("[门店编号]", SubBH);
			text3 = text3.Replace("[单据日期]", BillDate);
			text3 = text3.Replace("[险种]", 险种类型);
			text3 = text3.Replace("[清算类别]", 清算类别);
			text3 = text3.Replace("[结算经办机构]", 结算经办机构);
			OperationType = "YBRomens广东省医保-中心端下载3202明细新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_AcctZXDMX ");
			stringBuilder.AppendLine("(SETL_ID,MDTRT_ID,PSN_NO,REFD_SETL_FLAG,MSGID,");
			stringBuilder.AppendLine("STMT_RSLT,FREFD_SETL_FLAG,MEMO,FMSGID,FYEARPERIOD)");
			stringBuilder.AppendLine("Values ('[结算ID]','[就诊ID]','[人员编号]','[退费结算标志]','[发送方报文ID]',");
			stringBuilder.AppendLine("'[对账结果]','[退费结算标志]','[备注]','[消息号ID]','[业务周期号]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text4 = hashtable["SelectSQL"].ToString();
			text4 = text4.Replace("[门店编号]", SubBH);
			text4 = text4.Replace("[单据日期]", BillDate);
			text4 = text4.Replace("[险种]", 险种类型);
			text4 = text4.Replace("[清算类别]", 清算类别);
			text4 = text4.Replace("[结算经办机构]", 结算经办机构);
			if (!DBUtils.LarTabSave(FName + " 删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource, text3, text4))
			{
				ErrorMsg = FName + DBUtils.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", SubBH);
			dictionary.Add("BillDate", BillDate);
			dictionary.Add("INSUTYPE", 险种类型);
			dictionary.Add("JSType", 清算类别);
			dictionary.Add("JSOrgCode", 结算经办机构);
			dictionary.Add("MsgID", MsgID);
			dictionary.Add("FYearPeriod", FYearPeriod);
			dictionary.Add("OperatorGuid", OperatorGuid);
			if (!objAccesser.ExecListProcNo(FName, "YBMedGDS_AcctZEMXUpdate", dictionary))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 结算清单4101计算(string SubBH, string BeginDate, string EndDate, string MsgID, string FYearPeriod, string OperatorGuid)
	{
		FName = "结算清单4101计算【" + SubBH + "】【" + BeginDate + "," + EndDate + "】";
		ErrorMsg = "";
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", SubBH);
			dictionary.Add("BeginDate", BeginDate);
			dictionary.Add("EndDate", EndDate);
			dictionary.Add("MsgID", MsgID);
			dictionary.Add("FYearPeriod", FYearPeriod);
			dictionary.Add("OperatorGuid", OperatorGuid);
			if (!objAccesser.ExecListProcNo(FName, "YBMedGDS_CreAcctJSList", dictionary))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 结算清单4101计算数据(string SubBH, string BeginDate, string EndDate, string Flag)
	{
		FName = "结算清单4101计算数据";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			DataSet dataSet3 = new DataSet();
			DataSet dataSet4 = new DataSet();
			OperationType = "YBRomens广东省医保-结算清单4101计算主表_新";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B.SubBH,B.BillNo,B.BillType, A.PSN_NO AS 人员编号,  B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,FIXMEDINS_NAME AS 定点医药机构名称");
				stringBuilder.AppendLine(",FIXMEDINS_CODE AS 定点医药机构编号,HI_SETL_LV AS 医保结算等级,HI_NO AS 医保编号,MEDCASNO AS 病案号,DCLA_TIME AS 申报时间,PSN_NAME AS 人员姓名,GEND AS 性别,BRDY AS 出生日期");
				stringBuilder.AppendLine(",AGE AS 年龄,NTLY AS 国籍,NWB_AGE AS 年龄,NATY AS 民族,PATN_CERT_TYPE AS 患者证件类别,CERTNO AS 证件号码,PRFS AS 职业,CURR_ADDR AS 现住址");
				stringBuilder.AppendLine(",EMP_NAME AS 单位名称,EMP_ADDR AS 单位地址,EMP_TEL AS 单位电话,POSCODE AS 邮编,CONER_NAME AS 联系人姓名,PATN_RLTS AS 与患者关系,CONER_ADDR AS 联系人地址,CONER_TEL AS 联系人电话");
				stringBuilder.AppendLine(",HI_TYPE AS 医保类型,INSUPLC AS 参保地,SP_PSN_TYPE AS 特殊人员类型,NWB_ADM_TYPE AS 新生儿入院类型,NWB_BIR_WT AS 新生儿出生体重,NWB_ADM_WT AS 新生儿入院体重,OPSP_DIAG_CATY AS 门诊慢特病诊断科别,OPSP_MDTRT_DATE AS 门诊慢特病就诊日期");
				stringBuilder.AppendLine(",IPT_MED_TYPE AS 住院医疗类型,ADM_WAY AS 入院途径,TRT_TYPE AS 治疗类别,ADM_TIME AS 入院时间,ADM_CATY AS 入院科别,REFLDEPT_DEPT AS 转科科别,DSCG_TIME AS 出院时间,DSCG_CATY AS 出院科别");
				stringBuilder.AppendLine(",ACT_IPT_DAYS AS 实际住院天数,OTP_WM_DISE AS 门急诊西医诊断,WM_DISE_CODE AS 西医诊断疾病代码,OTP_TCM_DISE AS 门急诊中医诊断,TCM_DISE_CODE AS 中医诊断代码,DIAG_CODE_CNT AS 诊断代码计数,MAINDIAG_FLAG AS 主诊断标志,OPRN_OPRT_CODE_CNT AS 手术操作代码计数");
				stringBuilder.AppendLine(",VENT_USED_DURA AS 呼吸机使用时长,PWCRY_BFADM_COMA_DURA AS 颅脑损伤患者入院前昏迷时长,PWCRY_AFADM_COMA_DURA AS 颅脑损伤患者入院后昏迷时长,BLD_CAT AS 输血品种,BLD_AMT AS 输血量,BLD_UNT AS 输血计量单位,SPGA_NURSCARE_DAYS AS 特级护理天数,LV1_NURSCARE_DAYS AS 一级护理天数");
				stringBuilder.AppendLine(",SCD_NURSCARE_DAYS AS 二级护理天数,LV3_NURSCARE_DAYS AS 三级护理天数,DSCG_WAY AS 离院方式,ACP_MEDINS_NAME AS 拟接收机构名称,ACP_OPTINS_CODE AS 拟接收机构代码,BILL_CODE AS 票据代码,BILL_NO AS 票据号码,BIZ_SN AS 业务流水号");
				stringBuilder.AppendLine(",DAYS_RINP_FLAG_31 AS 出院天内再住院计划标志,DAYS_RINP_PUP_31 AS 出院天内再住院目的,CHFPDR_NAME AS 主诊医师姓名,CHFPDR_CODE AS 主诊医师代码,SETL_BEGN_DATE AS 结算开始日期,SETL_END_DATE AS 结算结束日期,PSN_SELFPAY AS 个人自付,PSN_OWNPAY AS 个人自费");
				stringBuilder.AppendLine(",ACCT_PAY AS 个人账户支出,PSN_CASHPAY AS 个人现金支付,HI_PAYMTD AS 医保支付方式,HSORG AS 医保机构,HSORG_OPTER AS 医保机构经办人,MEDINS_FILL_DEPT AS 医疗机构填报部门,MEDINS_FILL_PSN AS 医疗机构填报人,MSGID AS 消息ID");
				stringBuilder.AppendLine(",FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("From YBMedGDS_JSList A Inner Join  YBMedComBalance B On A.SubBH =B.SubBH and A.BillNo=b.BillNo and A.BillType=B.BillType");
				stringBuilder.AppendLine("Where B.SubBH='[门店编号]' and  B.BillDate Between '[起始日期]' and '[结束日期]' and isnull(B.DataType,' ')='结算' and isnull(B.CancelFlag,0)='0' and isnull(B.UpLoadFlag,0)='[上传标志]' ");
				stringBuilder.AppendLine("Order by B.BillDate,B.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE, A.PSN_NO AS 人员编号,  B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,FIXMEDINS_NAME AS 定点医药机构名称");
				stringBuilder.AppendLine(",FIXMEDINS_CODE AS 定点医药机构编号,HI_SETL_LV AS 医保结算等级,HI_NO AS 医保编号,MEDCASNO AS 病案号,DCLA_TIME AS 申报时间,PSN_NAME AS 人员姓名,GEND AS 性别,BRDY AS 出生日期");
				stringBuilder.AppendLine(",AGE AS 年龄,NTLY AS 国籍,NWB_AGE AS 年龄,NATY AS 民族,PATN_CERT_TYPE AS 患者证件类别,CERTNO AS 证件号码,PRFS AS 职业,CURR_ADDR AS 现住址");
				stringBuilder.AppendLine(",EMP_NAME AS 单位名称,EMP_ADDR AS 单位地址,EMP_TEL AS 单位电话,POSCODE AS 邮编,CONER_NAME AS 联系人姓名,PATN_RLTS AS 与患者关系,CONER_ADDR AS 联系人地址,CONER_TEL AS 联系人电话");
				stringBuilder.AppendLine(",HI_TYPE AS 医保类型,INSUPLC AS 参保地,SP_PSN_TYPE AS 特殊人员类型,NWB_ADM_TYPE AS 新生儿入院类型,NWB_BIR_WT AS 新生儿出生体重,NWB_ADM_WT AS 新生儿入院体重,OPSP_DIAG_CATY AS 门诊慢特病诊断科别,OPSP_MDTRT_DATE AS 门诊慢特病就诊日期");
				stringBuilder.AppendLine(",IPT_MED_TYPE AS 住院医疗类型,ADM_WAY AS 入院途径,TRT_TYPE AS 治疗类别,ADM_TIME AS 入院时间,ADM_CATY AS 入院科别,REFLDEPT_DEPT AS 转科科别,DSCG_TIME AS 出院时间,DSCG_CATY AS 出院科别");
				stringBuilder.AppendLine(",ACT_IPT_DAYS AS 实际住院天数,OTP_WM_DISE AS 门急诊西医诊断,WM_DISE_CODE AS 西医诊断疾病代码,OTP_TCM_DISE AS 门急诊中医诊断,TCM_DISE_CODE AS 中医诊断代码,DIAG_CODE_CNT AS 诊断代码计数,MAINDIAG_FLAG AS 主诊断标志,OPRN_OPRT_CODE_CNT AS 手术操作代码计数");
				stringBuilder.AppendLine(",VENT_USED_DURA AS 呼吸机使用时长,PWCRY_BFADM_COMA_DURA AS 颅脑损伤患者入院前昏迷时长,PWCRY_AFADM_COMA_DURA AS 颅脑损伤患者入院后昏迷时长,BLD_CAT AS 输血品种,BLD_AMT AS 输血量,BLD_UNT AS 输血计量单位,SPGA_NURSCARE_DAYS AS 特级护理天数,LV1_NURSCARE_DAYS AS 一级护理天数");
				stringBuilder.AppendLine(",SCD_NURSCARE_DAYS AS 二级护理天数,LV3_NURSCARE_DAYS AS 三级护理天数,DSCG_WAY AS 离院方式,ACP_MEDINS_NAME AS 拟接收机构名称,ACP_OPTINS_CODE AS 拟接收机构代码,BILL_CODE AS 票据代码,BILL_NO AS 票据号码,BIZ_SN AS 业务流水号");
				stringBuilder.AppendLine(",DAYS_RINP_FLAG_31 AS 出院天内再住院计划标志,DAYS_RINP_PUP_31 AS 出院天内再住院目的,CHFPDR_NAME AS 主诊医师姓名,CHFPDR_CODE AS 主诊医师代码,SETL_BEGN_DATE AS 结算开始日期,SETL_END_DATE AS 结算结束日期,PSN_SELFPAY AS 个人自付,PSN_OWNPAY AS 个人自费");
				stringBuilder.AppendLine(",ACCT_PAY AS 个人账户支出,PSN_CASHPAY AS 个人现金支付,HI_PAYMTD AS 医保支付方式,HSORG AS 医保机构,HSORG_OPTER AS 医保机构经办人,MEDINS_FILL_DEPT AS 医疗机构填报部门,MEDINS_FILL_PSN AS 医疗机构填报人,MSGID AS 消息ID");
				stringBuilder.AppendLine(",FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("FROM YBMEDGDS_JSLIST A INNER JOIN  YBMEDCOMBALANCE B ON A.SUBBH =B.SUBBH AND A.BILLNO=B.BILLNO AND A.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("WHERE B.SUBBH='[门店编号]' AND  B.BILLDATE BETWEEN  to_date('[起始日期]','yyyy-MM-dd')  AND  to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("AND nvl(B.DATATYPE,' ')='结算' AND nvl(B.CANCELFLAG,0)='0' AND nvl(B.UPLOADFLAG,0)='[上传标志]' ");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			text = text.Replace("[上传标志]", Flag);
			dataSet = objAccesser.GetDataSet(text);
			dataSet.Tables[0].TableName = "结算清单";
			OperationType = "YBRomens广东省医保-结算清单4101计算基金分项";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  B.SubBH,B.BillNo,B.BillType, B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,");
				stringBuilder.AppendLine("MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,FUND_PAY_TYPE AS 基金支付类型,FUND_PAYAMT AS 基金支付金额,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("From YBMedGDS_JSListFund A Inner Join  YBMedComBalance B On A.SubBH =B.SubBH and A.BillNo=b.BillNo and A.BillType=B.BillType");
				stringBuilder.AppendLine("Where B.SubBH='[门店编号]' and  B.BillDate Between '[起始日期]' and '[结束日期]' and isnull(B.DataType,' ')='结算' and isnull(B.CancelFlag,0)='0'");
				stringBuilder.AppendLine("Order by B.BillDate,B.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT  B.SUBBH,B.BILLNO,B.BILLTYPE, B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,");
				stringBuilder.AppendLine("MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,FUND_PAY_TYPE AS 基金支付类型,FUND_PAYAMT AS 基金支付金额,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("FROM YBMEDGDS_JSLISTFUND A INNER JOIN  YBMEDCOMBALANCE B ON A.SUBBH =B.SUBBH AND A.BILLNO=B.BILLNO AND A.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("WHERE B.SUBBH='[门店编号]' AND  B.BILLDATE BETWEEN   to_date('[起始日期]','yyyy-MM-dd')  AND  to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("AND nvl(B.DATATYPE,' ')='结算' AND nvl(B.CANCELFLAG,0)='0'");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			dataSet2 = objAccesser.GetDataSet(text);
			dataSet2.Tables[0].TableName = "基金分项";
			OperationType = "YBRomens广东省医保-结算清单4101计算诊断信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  B.SubBH,B.BillNo,B.BillType, B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,");
				stringBuilder.AppendLine("MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,DIAG_NAME AS 诊断名称,DIAG_CODE AS 诊断代码");
				stringBuilder.AppendLine(",OPRN_OPRT_NAME AS 手术操作名称,OPRN_OPRT_CODE AS 手术操作代码,MAINDIAG_FLAG AS 主诊断标志,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("From YBMedGDS_JSListMZZD A Inner Join  YBMedComBalance B On A.SubBH =B.SubBH and A.BillNo=b.BillNo and A.BillType=B.BillType");
				stringBuilder.AppendLine("Where B.SubBH='[门店编号]' and  B.BillDate Between '[起始日期]' and '[结束日期]' and isnull(B.DataType,' ')='结算' and isnull(B.CancelFlag,0)='0'");
				stringBuilder.AppendLine("Order by B.BillDate,B.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT  B.SUBBH,B.BILLNO,B.BILLTYPE, B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,");
				stringBuilder.AppendLine("MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,DIAG_NAME AS 诊断名称,DIAG_CODE AS 诊断代码");
				stringBuilder.AppendLine(",OPRN_OPRT_NAME AS 手术操作名称,OPRN_OPRT_CODE AS 手术操作代码,MAINDIAG_FLAG AS 主诊断标志,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("FROM YBMEDGDS_JSLISTMZZD A INNER JOIN  YBMEDCOMBALANCE B ON A.SUBBH =B.SUBBH AND A.BILLNO=B.BILLNO AND A.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("WHERE B.SUBBH='[门店编号]' AND  B.BILLDATE BETWEEN to_date('[起始日期]','yyyy-MM-dd')  AND  to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("AND nvl(B.DATATYPE,' ')='结算' AND nvl(B.CANCELFLAG,0)='0'");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			dataSet3 = objAccesser.GetDataSet(text);
			dataSet3 = objAccesser.GetDataSet(text);
			dataSet3.Tables[0].TableName = "诊断信息";
			OperationType = "YBRomens广东省医保-结算清单4101计算收费项目";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select  B.SubBH,B.BillNo,B.BillType,B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,");
				stringBuilder.AppendLine("MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,MED_CHRGITM AS 医疗收费项目,AMT AS 金额");
				stringBuilder.AppendLine(",CLAA_SUMFEE AS 甲类费用合计,CLAB_AMT AS 乙类金额,FULAMT_OWNPAY_AMT AS 全自费金额,OTH_AMT AS 其他金额,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("From YBMedGDS_JSListSFXM A Inner Join  YBMedComBalance B On A.SubBH =B.SubBH and A.BillNo=b.BillNo and A.BillType=B.BillType");
				stringBuilder.AppendLine("Where B.SubBH='[门店编号]' and  B.BillDate Between '[起始日期]' and '[结束日期]' and isnull(B.DataType,' ')='结算' and isnull(B.CancelFlag,0)='0'");
				stringBuilder.AppendLine("Order by B.BillDate,B.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT  B.SUBBH,B.BILLNO,B.BILLTYPE,B.SUBBH AS 门店编号,B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.BILLDATE AS 单据日期,");
				stringBuilder.AppendLine("MDTRT_ID AS 就诊ID,SETL_ID AS 结算ID,MED_CHRGITM AS 医疗收费项目,AMT AS 金额");
				stringBuilder.AppendLine(",CLAA_SUMFEE AS 甲类费用合计,CLAB_AMT AS 乙类金额,FULAMT_OWNPAY_AMT AS 全自费金额,OTH_AMT AS 其他金额,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
				stringBuilder.AppendLine("FROM YBMEDGDS_JSLISTSFXM A INNER JOIN  YBMEDCOMBALANCE B ON A.SUBBH =B.SUBBH AND A.BILLNO=B.BILLNO AND A.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("WHERE B.SUBBH='[门店编号]' AND  B.BILLDATE  Between to_date('[起始日期]','yyyy-MM-dd')  AND  to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("AND nvl(B.DATATYPE,' ')='结算' AND nvl(B.CANCELFLAG,0)='0'");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			dataSet4 = objAccesser.GetDataSet(text);
			dataSet4 = objAccesser.GetDataSet(text);
			dataSet4.Tables[0].TableName = "收费项目";
			dsReturn = new DataSet();
			dsReturn.Tables.Add(dataSet.Tables[0].Copy());
			dsReturn.Tables.Add(dataSet4.Tables[0].Copy());
			dsReturn.Tables.Add(dataSet2.Tables[0].Copy());
			dsReturn.Tables.Add(dataSet3.Tables[0].Copy());
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 结算清单4101更新(string SubBH, string BillNo, string BillType, string JSBillNo, string OperatorGuid)
	{
		FName = "结算清单4101更新【" + SubBH + "," + BillNo + "," + BillNo + "," + JSBillNo + "】";
		ErrorMsg = "";
		try
		{
			ErrorMsg = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", SubBH);
			dictionary.Add("BillNo", BillNo);
			dictionary.Add("BillType", BillType);
			dictionary.Add("JSBillNo", JSBillNo);
			dictionary.Add("OperatorGuid", OperatorGuid);
			if (!objAccesser.ExecListProcNo(FName, "YBMedGDS_AcctJSListUpdate", dictionary))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 医疗保障基金结算清单信息上传4101(DataSet DataSource, ref string JSBillNo)
	{
		return true;
	}

	public bool LarTabSave(string FName, IDBAccesser objAccesser, ILogInfo objLogInfo, ISystemProfile objSystemProfile, DataTable DataRecord, string DeleteSQL, string InsertSQL)
	{
		int num = 0;
		DataRow dataRow = null;
		bool flag = false;
		string text = DataRecord.Rows.Count.ToString();
		DataTable dataTable = DataRecord.Copy();
		dataTable.Clear();
		LogHelper.WriteLog(FName, "开始");
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		for (int i = 0; i < DataRecord.Rows.Count; i++)
		{
			dataRow = DataRecord.Rows[i];
			dataTable.ImportRow(dataRow);
			num++;
			if (num != int.Parse(objSystemProfile.ListKey["YBMedLarRecordCount"]))
			{
				continue;
			}
			LogHelper.WriteLog(FName, "总行数【" + text + "】当前行【" + i + "】");
			stringBuilder.AppendLine("Begin");
			foreach (DataRow row in dataTable.Rows)
			{
				text2 = DeleteSQL + ";";
				text2 = AccesserHelperUtils.ReplaceColumnNameSQL(text2, row);
				stringBuilder.AppendLine(text2);
				text2 = InsertSQL + ";";
				text2 = AccesserHelperUtils.ReplaceColumnNameSQL(text2, row);
				stringBuilder.AppendLine(text2);
			}
			stringBuilder.AppendLine("End;");
			text3 = this.objAccesser.ExecSql(stringBuilder.ToString());
			if (text3 != "")
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			stringBuilder.Clear();
			dataTable.Rows.Clear();
			num = 0;
		}
		if (dataTable.Rows.Count > 0)
		{
			LogHelper.WriteLog(FName, "最后保存总行数【" + text + "】当前行【" + dataTable.Rows.Count + "】");
			stringBuilder.Clear();
			stringBuilder.AppendLine("Begin");
			foreach (DataRow row2 in dataTable.Rows)
			{
				text2 = DeleteSQL + ";";
				text2 = AccesserHelperUtils.ReplaceColumnNameSQL(text2, row2);
				stringBuilder.AppendLine(text2);
				text2 = InsertSQL + ";";
				text2 = AccesserHelperUtils.ReplaceColumnNameSQL(text2, row2);
				stringBuilder.AppendLine(text2);
			}
			stringBuilder.AppendLine("End;");
			LogHelper.WriteLog(FName, stringBuilder.ToString());
			text3 = this.objAccesser.ExecSql(stringBuilder.ToString());
			if (text3 != "")
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
		}
		LogHelper.WriteLog(FName, "结束");
		return true;
	}

	public bool 国家目录保存(DataSet DataSource)
	{
		FName = "国家目录保存";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-国家目录删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_GJML ");
			stringBuilder.AppendLine("Where YPDM='[药品代码]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			OperationType = "YBRomens广东省医保-国家目录新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_GJML ");
			stringBuilder.AppendLine("(YPDM,ZCMC,SPMC,ZCJX,ZCGG,BZCZ,ZXBZSL,ZXZJDW,");
			stringBuilder.AppendLine("ZXBZDW,YPQY,PZWH,YPBWM,JYL,BH,YPMC,JX,");
			stringBuilder.AppendLine("SXMLLB,SYBMLBM,SYBMLMC)");
			stringBuilder.AppendLine("Values ('[药品代码]','[注册名称]','[商品名称]','[注册剂型]','[注册规格]','[包装材质]','[最小包装数量]','[最小制剂单位]',");
			stringBuilder.AppendLine("'[最小包装单位]','[药品企业]','[批准文号]','[药品本位码]','[甲乙类]','[编号]','[药品名称]','[剂型]',");
			stringBuilder.AppendLine("'[三项目录类别]','[市医保目录编码]','[市医保目录名称]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			string text3 = "&";
			string text4 = "@#^";
			DBUtils.RepSpecChar(text3, text4, DataSource.Tables[0]);
			bool flag = false;
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				if (!DBUtils.LarTabSave("国家目录导入", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
				{
					LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
					ErrorMsg = FName + DBUtils.ErrorMsg;
					return false;
				}
			}
			else if (!LarTabSave("国家目录导入", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
			{
				LogHelper.WriteLog(FName, ErrorMsg);
				ErrorMsg = FName + ErrorMsg;
				return false;
			}
			stringBuilder.Clear();
			stringBuilder.Append("YPDM=Replace(YPDM,'[源字符串]','[目标字符串]'),ZCMC=Replace(ZCMC,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("SPMC=Replace(SPMC,'[源字符串]','[目标字符串]'),ZCJX=Replace(ZCJX,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("ZCGG=Replace(ZCGG,'[源字符串]','[目标字符串]'),BZCZ=Replace(BZCZ,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("ZXBZSL=Replace(ZXBZSL,'[源字符串]','[目标字符串]'),ZXZJDW=Replace(ZXZJDW,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("ZXBZDW=Replace(ZXBZDW,'[源字符串]','[目标字符串]'),YPQY=Replace(YPQY,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("PZWH=Replace(PZWH,'[源字符串]','[目标字符串]'),YPBWM=Replace(YPBWM,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("JYL=Replace(JYL,'[源字符串]','[目标字符串]'),BH=Replace(BH,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("YPMC=Replace(YPMC,'[源字符串]','[目标字符串]'),JX=Replace(JX,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("SXMLLB=Replace(SXMLLB,'[源字符串]','[目标字符串]'),SYBMLBM=Replace(SYBMLBM,'[源字符串]','[目标字符串]'),");
			stringBuilder.Append("SYBMLMC=Replace(SYBMLMC,'[源字符串]','[目标字符串]')");
			string text5 = "update YBMedGDS_GJML Set " + stringBuilder.ToString();
			text5 = text5.Replace("[源字符串]", text4);
			text5 = text5.Replace("[目标字符串]", text3);
			LogHelper.WriteLog(FName, text5);
			if (!DBUtils.ExecMsql(objAccesser, "国家目录导入字符替换", text5))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 国家目录匹配保存(DataSet DataSource)
	{
		FName = "国家目录匹配保存";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-国家目录匹配删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_GJMLMatch ");
			stringBuilder.AppendLine("Where YPDM='[药品代码]' and HH='[货号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			OperationType = "YBRomens广东省医保-国家目录匹配新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_GJMLMatch ");
			stringBuilder.AppendLine("(SXMLLB,YPDM,ZCMC,SYBMLBM,SYBMLMC,YPBWM,HH,PM,CFYBZ)");
			stringBuilder.AppendLine("Values ('[三项目录类别]','[国家医疗目录编码]','[国家医疗目录名称]','[深圳市医保目录编码]','[深圳市医保目录名称]','[药品本位码]','[货号]','[品名]','[处方药标志]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			if (!DBUtils.LarTabSave("国家目录匹配导入", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 期初总部目录数据生成()
	{
		LogHelper.WriteLog("期初总部目录数据生成", "开放存储过程处理");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SubBH", objLogInfo.OrgCode);
		dictionary.Add("OperatorGuid", objLogInfo.UserRealGuid);
		if (!objAccesser.ExecListProcNo("期初总部目录数据生成", "YBMedGDSSZ_CreQCML", dictionary))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			LogHelper.WriteLog("期初总部目录数据生成", ErrorMsg);
			return false;
		}
		return true;
	}

	public bool 期初总部目录数据()
	{
		FName = "期初总部目录数据";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广州创智医保-期初总部目录数据";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[门店编码]", objLogInfo.OrgCode);
			text = text.Replace("[门店总部编号]", objSystemProfile.ListKey["GZCZMainCode"]);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 期初目录匹配保存(string 总部组织机构编号, DataSet DataSource)
	{
		FName = "期初目录匹配保存";
		try
		{
			string text = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-期初目录删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_GJML ");
			stringBuilder.AppendLine("Where YPDM='[药品代码]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			OperationType = "YBRomens广东省医保-新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_GJML ");
			stringBuilder.AppendLine("(YPDM,ZCMC,SPMC,ZCJX,ZCGG,BZCZ,ZXBZSL,ZXZJDW,");
			stringBuilder.AppendLine("ZXBZDW,YPQY,PZWH,YPBWM,JYL,BH,YPMC,JX,");
			stringBuilder.AppendLine("SXMLLB,SYBMLBM,SYBMLMC)");
			stringBuilder.AppendLine("Values ('[药品代码]','[注册名称]','[商品名称]','[注册剂型]','[注册规格]','[包装材质]','[最小包装数量]','[最小制剂单位]',");
			stringBuilder.AppendLine("'[最小包装单位]','[药品企业]','[批准文号]','[药品本位码]','[甲乙类]','[编号]','[药品名称]','[剂型]',");
			stringBuilder.AppendLine("'[三项目录类别]','[市医保目录编码]','[市医保目录名称]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			string text3 = "&";
			string text4 = "@#^";
			DBUtils.RepSpecChar(text3, text4, DataSource.Tables[0]);
			bool flag = false;
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				if (!DBUtils.LarTabSave("国家目录导入", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
				{
					LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
					ErrorMsg = FName + DBUtils.ErrorMsg;
					return false;
				}
			}
			else if (!LarTabSave("国家目录导入", objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], text, text2))
			{
				LogHelper.WriteLog(FName, ErrorMsg);
				ErrorMsg = FName + ErrorMsg;
				return false;
			}
			string text5 = "update YBMedGDS_GJML Set " + stringBuilder.ToString();
			text5 = text5.Replace("[源字符串]", text4);
			text5 = text5.Replace("[目标字符串]", text3);
			LogHelper.WriteLog(FName, text5);
			if (!DBUtils.ExecMsql(objAccesser, "国家目录导入字符替换", text5))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方核销_7206未上传(string 起始日期, string 结束日期)
	{
		string text = "电子处方核销_7206未上传";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方核销_7206未上传";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.SubBH 门店编号,A.BillNo 单据编号,C.psn_name as 姓名, C.RXNo as 医保处方编号,E.CertType 审核药师证件类型,E.CertNo 审核药师证件号码,E.PharmacyName 审核药师姓名,E.PharmacyCertNo 审核药师执业资格证号,");
				stringBuilder.AppendLine("t0.CertType 配药人证件类型,t0.CertNo 配药人证件编号,t0.PharmacyName 配药人姓名,");
				stringBuilder.AppendLine("t1.CertType 核对发药人证件类型,t1.CertNo 核对发药人证件编码,t1.PharmacyName 核对发药人姓名,");
				stringBuilder.AppendLine("1 as  医保费用结算类型, D.setl_id 结算ID,D.setl_time 销售时间,A.SubBH+'_'+A.BillNo 备注,C.AuthorRXNo 下载处方时识别码,");
				stringBuilder.AppendLine("1 as 支付方式,D.fund_pay_sumamt as  基金支付总额,D.psn_part_amt 个人负担总金额,D.acct_pay 个人账户支出,D.psn_cash_pay 个人现金支出,D.setl_time 结算时间");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Inner Join POSSellOut t2 On A.SubBH=t2.BranchGuid and A.BillNo=t2.BillNo and A.BillType='5' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and t2.BillDate Between '[起始日期]' and '[结束日期]' and isnull(C.RXNo,' ')<>' ' and isnull(C.RXCheckFlag,'0')='0' ");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.SubBH 门店编号,A.BillNo 单据编号,C.psn_name as 姓名, C.RXNo as 医保处方编号,E.CertType 审核药师证件类型,E.CertNo 审核药师证件号码,E.PharmacyName 审核药师姓名,E.PharmacyCertNo 审核药师执业资格证号,");
				stringBuilder.AppendLine("t0.CertType 配药人证件类型,t0.CertNo 配药人证件编号,t0.PharmacyName 配药人姓名,");
				stringBuilder.AppendLine("t1.CertType 核对发药人证件类型,t1.CertNo 核对发药人证件编码,t1.PharmacyName 核对发药人姓名,");
				stringBuilder.AppendLine("1 as  医保费用结算类型, D.setl_id 结算ID,D.setl_time 销售时间,A.SubBH||'_'||A.BillNo 备注,C.AuthorRXNo 下载处方时识别码,");
				stringBuilder.AppendLine("1 as 支付方式,D.fund_pay_sumamt as  基金支付总额,D.psn_part_amt 个人负担总金额,D.acct_pay 个人账户支出,D.psn_cash_pay 个人现金支出,D.setl_time 结算时间");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Inner Join POSSellOut t2 On A.SubBH=t2.BranchGuid and A.BillNo=t2.BillNo and A.BillType='5' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and to_char(t2.BillDate,'yyyy-MM-dd') Between '[起始日期]' and '[结束日期]' and nvl(C.RXNo,' ')<>' ' and nvl(C.RXCheckFlag,'0')='0' ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[起始日期]", 起始日期);
			text2 = text2.Replace("[结束日期]", 结束日期);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 配送信息上传_7205(string 起始日期, string 结束日期)
	{
		string text = "配送信息上传_7205";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-配送信息上传_7205";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.SubBH 门店编号,A.BillNo 单据编号,C.psn_name as 姓名, t3.HI_RXNO AS 医保处方编号,t3.DELV_NO AS 配送业务编号,t3.DELV_ADDR AS 配送地址,t3.DELV_DIST AS 配送距离,");
				stringBuilder.AppendLine("t3.DELV_ENTP_NO AS 配送企业编码,t3.DELV_ENTP_NAME AS 配送企业名称,t3.DELVER_CERT_TYPE AS 配送员证件类型,");
				stringBuilder.AppendLine("t3.DELVER_CERTNO AS 配送员证件编号,t3.DELVER_NAME AS 配送员姓名,t3.DELVER_TEL AS 配送员电话,t3.DELV_STAS_CODG AS 状态编码,t3.DELV_STAS_NAME AS 状态名称,");
				stringBuilder.AppendLine("t3.DELV_STAS_DSCR AS 状态描述,t3.DELV_STAS_TIME AS 状态描述变更时间,");
				stringBuilder.AppendLine("t3.DELVER_LNG AS 配送员当前经度,t3.DELVER_LAT AS 配送员当前维度,t3.DELVER_GEO_TYPE AS 配送员经纬度编码类型");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Inner Join POSSellOut t2 On A.SubBH=t2.BranchGuid and A.BillNo=t2.BillNo and A.BillType='5' ");
				stringBuilder.AppendLine("Inner  Join YBMedGDS_RXDelivery t3 on   A.SubBH=t3.SubBH and A.BillNo=t3.BillNo and A.BillType=t3.BillType");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and t2.BillDate Between '[起始日期]' and '[结束日期]'  ");
				stringBuilder.AppendLine("and isnull(C.RXNo,' ')<>' ' and isnull(C.RXDeliveryFlag,'0')='0' ");
				stringBuilder.AppendLine("Order By A.SubBH,t2.BillDate,t2.BillNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.SubBH 门店编号,A.BillNo 单据编号,C.psn_name as 姓名, t3.HI_RXNO AS 医保处方编号,t3.DELV_NO AS 配送业务编号,t3.DELV_ADDR AS 配送地址,t3.DELV_DIST AS 配送距离,");
				stringBuilder.AppendLine("t3.DELV_ENTP_NO AS 配送企业编码,t3.DELV_ENTP_NAME AS 配送企业名称,t3.DELVER_CERT_TYPE AS 配送员证件类型,");
				stringBuilder.AppendLine("t3.DELVER_CERTNO AS 配送员证件编号,t3.DELVER_NAME AS 配送员姓名,t3.DELVER_TEL AS 配送员电话,t3.DELV_STAS_CODG AS 状态编码,t3.DELV_STAS_NAME AS 状态名称,");
				stringBuilder.AppendLine("t3.DELV_STAS_DSCR AS 状态描述,t3.DELV_STAS_TIME AS 状态描述变更时间,");
				stringBuilder.AppendLine("t3.DELVER_LNG AS 配送员当前经度,t3.DELVER_LAT AS 配送员当前维度,t3.DELVER_GEO_TYPE AS 配送员经纬度编码类型");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Inner Join POSSellOut t2 On A.SubBH=t2.BranchGuid and A.BillNo=t2.BillNo and A.BillType='5' ");
				stringBuilder.AppendLine("Inner  Join YBMedGDS_RXDelivery t3 on   A.SubBH=t3.SubBH and A.BillNo=t3.BillNo and A.BillType=t3.BillType");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and to_char(t2.BillDate,'yyyy-MM-dd') Between '[起始日期]' and '[结束日期]'  ");
				stringBuilder.AppendLine("and nvl(C.RXNo,' ')<>' ' and nvl(C.RXDeliveryFlag,'0')='0' ");
				stringBuilder.AppendLine("Order By A.SubBH,t2.BillDate,t2.BillNo");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[起始日期]", 起始日期);
			text2 = text2.Replace("[结束日期]", 结束日期);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 配送信息上传_7205更新(string BillNo)
	{
		string text = "配送信息上传_7205";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-配送信息上传_7205更新";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update  YBMedGDS_ICBaseInfo set RXDeliveryFlag='1',RXDeliveryGuid='[操作人]',RXDeliveryDate='[操作日期]'");
			stringBuilder.AppendLine("where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='5'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			text2 = text2.Replace("[操作日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[操作人]", objLogInfo.UserCode + "-" + objLogInfo.UserName);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 目录下载版本号更新(string InfoCode, string VersionCode)
	{
		string text = "";
		string text2 = "";
		switch (InfoCode)
		{
		case "1301":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1301Verion' ";
			text2 = "【1301】西药中成药目录下载最大版本号";
			break;
		case "1302":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1302Verion' ";
			text2 = "【1302】中药饮片目录下载最大版本号";
			break;
		case "1303":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1303Verion' ";
			text2 = "【1303】医疗机构制剂目录下载最大版本号";
			break;
		case "1305":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1305Verion' ";
			text2 = "【1305】医疗服务项目目录下载最大版本号";
			break;
		case "1306":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1306Verion' ";
			text2 = "【1306】医用耗材目录下载最大版本号";
			break;
		case "1307":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1307Verion' ";
			text2 = "【1307】疾病与诊断目录下载最大版本号";
			break;
		case "1309":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1309Verion' ";
			text2 = "【1309】门诊慢特病种目录下载最大版本号";
			break;
		case "1310":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1310Verion' ";
			text2 = "【1310】按病种付费病种目录下载最大版本号";
			break;
		case "1312":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1312Verion' ";
			text2 = "【1312】医保目录信息查询当前页数";
			break;
		case "1314":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1314Verion' ";
			text2 = "【1314】中医疾病目录下载最大版本号";
			break;
		case "1315":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1315Verion' ";
			text2 = "【1315】中医证候目录下载最大版本号";
			break;
		case "1316":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1316Verion' ";
			text2 = "【1316】医疗目录与医保目录匹配信息查询当前页数";
			break;
		case "1318":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1318Verion' ";
			text2 = "【1318】医保目录限价信息查询当前页数";
			break;
		case "1319":
			text = "update T_SystemProfile Set FValue='[版本号]' Where FKey='GDSSZ-1319Verion' ";
			text2 = "【1319】医保目录先自付比例信息查询当前页数";
			break;
		}
		text = text.Replace("[版本号]", VersionCode);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList(text2 + "更新", arrayList))
		{
			ErrorMsg = text2 + "更新失败：" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(text2 + "更新", text + "失败：" + objAccesser.ErrorMsg);
			return false;
		}
		return true;
	}

	public bool QZChalk(string BillNo, string BillType)
	{
		string text = "单据编号【" + BillNo + "," + BillType + "】强制记账";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SubBH", objLogInfo.OrgCode);
		dictionary.Add("BillGuid", BillNo);
		dictionary.Add("BillType", BillType);
		if (!objAccesser.ExecListProcNo(text, "YBMedGDS_ExpHandle", dictionary))
		{
			ErrorMsg = text + " 失败:" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public bool 按月份对账信息保存(string 年, string 月, string 险种名称, string 清算类别名称, string 清算经办机构, string 医疗费总额, string 基金支付总额, string 个人账户支付金额, string 定点医药机构结算笔数, string 对账结果, string 对账提示信息)
	{
		FName = "按月份对账信息保存";
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-月对账数据删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMED_MonthZE ");
			stringBuilder.AppendLine("Where SUBBH='[门店编号]' AND YEAR='[年份]' AND MONTH='[月份]' AND  INSUTYPE='[险种名称]' AND CLR_TYPE='[清算类别名称]' AND SETL_OPTINS='[清算经办机构]' ");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[年份]", 年);
			text = text.Replace("[月份]", 月);
			text = text.Replace("[险种名称]", 险种名称);
			text = text.Replace("[清算类别名称]", 清算类别名称);
			text = text.Replace("[清算经办机构]", 清算经办机构);
			arrayList.Add(text);
			OperationType = "YBRomens深圳市医保-月对账数据保存";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMED_MonthZE ");
			stringBuilder.AppendLine("(GUID,SUBBH,YEAR,MONTH,INSUTYPE,CLR_TYPE,SETL_OPTINS,");
			stringBuilder.AppendLine("STMT_BEGNDATE,FUND_PAY_SUMAMT,ACCT_PAY,FIXMEDINS_SETL_CNT,FCHECKMSG,RETCHECKMSG)");
			stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[年份]','[月份]','[险种名称]','[清算类别名称]','[清算经办机构]',");
			stringBuilder.AppendLine("'[医疗费总额]','[基金支付总额]','[个人账户支付金额]','[定点医疗机构笔数]','[对账结果]','[中心返回信息]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[内码]", Guid.NewGuid().ToString());
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[年份]", 年);
			text2 = text2.Replace("[月份]", 月);
			text2 = text2.Replace("[险种名称]", 险种名称);
			text2 = text2.Replace("[清算类别名称]", 清算类别名称);
			text2 = text2.Replace("[清算经办机构]", 清算经办机构);
			text2 = text2.Replace("[医疗费总额]", 医疗费总额);
			text2 = text2.Replace("[基金支付总额]", 基金支付总额);
			text2 = text2.Replace("[个人账户支付金额]", 个人账户支付金额);
			text2 = text2.Replace("[定点医疗机构笔数]", 定点医药机构结算笔数);
			text2 = text2.Replace("[对账结果]", 对账结果);
			text2 = text2.Replace("[中心返回信息]", 对账提示信息);
			arrayList.Add(text2);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 查询参保地信息_预结算(string 人员编号)
	{
		FName = "查询参保地信息";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-查询参保地信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("select b.INSUPLC_ADMDVS from YBMEDGDS_PREEXP a ");
			stringBuilder.AppendLine("left join YBMEDGDS_DKICINSUREINFO b on a.PSN_NO = b.PSN_NO and a.INSUTYPE = b.INSUTYPE ");
			stringBuilder.AppendLine("where a.PSN_NO ='[人员编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[人员编号]", 人员编号);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public virtual bool 生成ybmedcombalance数据(string 医保类型, string 门店编号, string 流水号, string 结算单号, string 销售类型, string 结算类型, string 总金额, string 范围内金额, string 统筹金额, string 刷卡金额, string 红冲标志, string 日期, string 销售流水号, string 就诊ID, string 结算ID)
	{
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		stringBuilder.Clear();
		stringBuilder.AppendLine("select YBCode 医保类型,SubBH 门店编号,BillNo 销售流水号,BillType 单据类型,RecCode 门诊单据号,BillCode 结算单号,DataType 单据状态,FeeAmt 总金额,");
		stringBuilder.AppendLine("FeeValid 范围内金额,PoolAmt 统筹金额,InsAccAmt 刷卡金额,CardInfo 读卡信息,BudgetInfo 结算信息,CancelFlag 红冲标志,BillDate 销售日期,LSH 单据号,");
		stringBuilder.AppendLine("Notes1 就诊ID,Notes2 结算ID,Notes3 备注3,Notes4 备注4,DZFlag 对账结果,ExpFlag 异常单标志,CheckFlag 总额对账标志,CheckGuid 总额对账人,");
		stringBuilder.AppendLine("CheckDate 总额对账日期,CheckMXFlag 明细对账标志,CheckMXGuid 明细对账人,CheckMXDate 明细对账日期,UpLoadFlag 基金上传标志,UpLoadGuid 基金上传人,UpLoadDate 基金上传日期,JSBillNo 结算清单流水号 from ybmedcombalance");
		stringBuilder.AppendLine("where billno='[流水号]'");
		text = stringBuilder.ToString();
		text = text.Replace("[流水号]", 销售流水号);
		dsReturn = objAccesser.GetDataSet(text);
		if (dsReturn.Tables[0].Rows.Count > 0)
		{
			return true;
		}
		string text2 = "";
		arrayList.Clear();
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("insert into YBMedComBalance(YBCODE, SUBBH, BILLNO, BILLTYPE, RECCODE, BILLCODE, DATATYPE, FEEAMT, FEEVALID, POOLAMT, ");
			stringBuilder.AppendLine("                INSACCAMT, CARDINFO, BUDGETINFO, CANCELFLAG, BILLDATE, LSH, NOTES1, NOTES2, NOTES3, NOTES4, DZFLAG, ");
			stringBuilder.AppendLine("                EXPFLAG, CheckFlag, CheckGuid, CheckDate, CheckMXFlag, CheckMXGuid, CheckMXDate, UpLoadFlag, UpLoadGuid, ");
			stringBuilder.AppendLine("                UpLoadDate, JSBillNo)");
			stringBuilder.AppendLine("                values('[医保类型]','[门店编号]','[销售流水号]','[销售类型]','[门店编号]-[流水号]','[结算单号]','[结算类型]',[总金额],[范围内金额],[统筹金额],[刷卡金额],'',''");
			stringBuilder.AppendLine("                ,'[红冲标志]','[日期]','[流水号]','[就诊ID]','[结算ID]','','','','','','','','','','','','','','')");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("insert into YBMedComBalance(YBCODE, SUBBH, BILLNO, BILLTYPE, RECCODE, BILLCODE, DATATYPE, FEEAMT, FEEVALID, POOLAMT, ");
			stringBuilder.AppendLine("                INSACCAMT, CARDINFO, BUDGETINFO, CANCELFLAG, BILLDATE, LSH, NOTES1, NOTES2, NOTES3, NOTES4, DZFLAG, ");
			stringBuilder.AppendLine("                EXPFLAG, CheckFlag, CheckGuid, CheckDate, CheckMXFlag, CheckMXGuid, CheckMXDate, UpLoadFlag, UpLoadGuid, ");
			stringBuilder.AppendLine("                UpLoadDate, JSBillNo)");
			stringBuilder.AppendLine("                values('[医保类型]','[门店编号]','[销售流水号]','[销售类型]','[门店编号]-[流水号]','[结算单号]','[结算类型]',[总金额],[范围内金额],[统筹金额],[刷卡金额],'',''");
			stringBuilder.AppendLine("                ,'[红冲标志]',to_date('[日期]','yyyy-MM-dd'),'[流水号]','[就诊ID]','[结算ID]','','','','','','','','','','','','','','')");
		}
		text2 = stringBuilder.ToString();
		text2 = text2.Replace("[医保类型]", 医保类型);
		text2 = text2.Replace("[门店编号]", 门店编号);
		text2 = text2.Replace("[销售流水号]", 销售流水号);
		text2 = text2.Replace("[结算单号]", 结算单号);
		text2 = text2.Replace("[销售类型]", 销售类型);
		text2 = text2.Replace("[结算类型]", 结算类型);
		text2 = text2.Replace("[总金额]", 总金额);
		text2 = text2.Replace("[范围内金额]", 范围内金额);
		text2 = text2.Replace("[统筹金额]", 统筹金额);
		text2 = text2.Replace("[刷卡金额]", 刷卡金额);
		text2 = text2.Replace("[红冲标志]", 红冲标志);
		text2 = text2.Replace("[日期]", 日期);
		text2 = text2.Replace("[流水号]", 流水号);
		text2 = text2.Replace("[就诊ID]", 就诊ID);
		text2 = text2.Replace("[结算ID]", 结算ID);
		arrayList.Add(text2);
		LogHelper.WriteLog("生成ybmedcombalance数据", text2);
		if (!objAccesser.ExecArrayList("生成表记录【Ybmedcombalance】", arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.AppendLine("select YBCode 医保类型,SubBH 门店编号,BillNo 销售流水号,BillType 单据类型,RecCode 门诊单据号,BillCode 结算单号,DataType 单据状态,FeeAmt 总金额,");
		stringBuilder.AppendLine("FeeValid 范围内金额,PoolAmt 统筹金额,InsAccAmt 刷卡金额,CardInfo 读卡信息,BudgetInfo 结算信息,CancelFlag 红冲标志,BillDate 销售日期,LSH 单据号,");
		stringBuilder.AppendLine("Notes1 就诊ID,Notes2 结算ID,Notes3 备注3,Notes4 备注4,DZFlag 对账结果,ExpFlag 异常单标志,CheckFlag 总额对账标志,CheckGuid 总额对账人,");
		stringBuilder.AppendLine("CheckDate 总额对账日期,CheckMXFlag 明细对账标志,CheckMXGuid 明细对账人,CheckMXDate 明细对账日期,UpLoadFlag 基金上传标志,UpLoadGuid 基金上传人,UpLoadDate 基金上传日期,JSBillNo 结算清单流水号 from ybmedcombalance");
		stringBuilder.AppendLine("where billno='[流水号]'");
		text = stringBuilder.ToString();
		text = text.Replace("[流水号]", 销售流水号);
		dsReturn = objAccesser.GetDataSet(text);
		if (dsReturn.Tables[0].Rows.Count == 0)
		{
			ErrorMsg = "【Ybmedcombalance】生成数据失败！";
			return false;
		}
		return true;
	}

	public virtual bool 生成ybmedcombalance数据_退费(string 医保类型, string 门店编号, string 流水号, string 结算单号, string 销售类型, string 结算类型, string 总金额, string 范围内金额, string 统筹金额, string 刷卡金额, string 红冲标志, string 日期, string 销售流水号, string 就诊ID, string 结算ID)
	{
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		stringBuilder.Clear();
		stringBuilder.Append("DELETE ybmedcombalance WHERE BILLNO='[单据编号]' AND BILLTYPE='7'");
		text = stringBuilder.ToString();
		text = text.Replace("[单据编号]", 销售流水号);
		arrayList.Add(text);
		string text2 = "";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("insert into YBMedComBalance(YBCODE, SUBBH, BILLNO, BILLTYPE, RECCODE, BILLCODE, DATATYPE, FEEAMT, FEEVALID, POOLAMT, ");
			stringBuilder.AppendLine("                INSACCAMT, CARDINFO, BUDGETINFO, CANCELFLAG, BILLDATE, LSH, NOTES1, NOTES2, NOTES3, NOTES4, DZFLAG, ");
			stringBuilder.AppendLine("                EXPFLAG, CheckFlag, CheckGuid, CheckDate, CheckMXFlag, CheckMXGuid, CheckMXDate, UpLoadFlag, UpLoadGuid, ");
			stringBuilder.AppendLine("                UpLoadDate, JSBillNo)");
			stringBuilder.AppendLine("                values('[医保类型]','[门店编号]','[销售流水号]','[销售类型]','[门店编号]-[流水号]','[结算单号]','[结算类型]',-[总金额],-[范围内金额],-[统筹金额],-[刷卡金额],'',''");
			stringBuilder.AppendLine("                ,'[红冲标志]','[日期]','[流水号]_TH','[就诊ID]','[结算ID]','','','','','','','','','','','','','','')");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("insert into YBMedComBalance(YBCODE, SUBBH, BILLNO, BILLTYPE, RECCODE, BILLCODE, DATATYPE, FEEAMT, FEEVALID, POOLAMT, ");
			stringBuilder.AppendLine("                INSACCAMT, CARDINFO, BUDGETINFO, CANCELFLAG, BILLDATE, LSH, NOTES1, NOTES2, NOTES3, NOTES4, DZFLAG, ");
			stringBuilder.AppendLine("                EXPFLAG, CheckFlag, CheckGuid, CheckDate, CheckMXFlag, CheckMXGuid, CheckMXDate, UpLoadFlag, UpLoadGuid, ");
			stringBuilder.AppendLine("                UpLoadDate, JSBillNo)");
			stringBuilder.AppendLine("                values('[医保类型]','[门店编号]','[销售流水号]','[销售类型]','[门店编号]-[流水号]','[结算单号]','[结算类型]',-[总金额],-[范围内金额],-[统筹金额],-[刷卡金额],'',''");
			stringBuilder.AppendLine("                ,'[红冲标志]',to_date('[日期]','yyyy-MM-dd'),'[流水号]_TH','[就诊ID]','[结算ID]','','','','','','','','','','','','','','')");
		}
		text2 = stringBuilder.ToString();
		text2 = text2.Replace("[医保类型]", 医保类型);
		text2 = text2.Replace("[门店编号]", 门店编号);
		text2 = text2.Replace("[销售流水号]", 销售流水号);
		text2 = text2.Replace("[结算单号]", 结算单号);
		text2 = text2.Replace("[销售类型]", 销售类型);
		text2 = text2.Replace("[结算类型]", 结算类型);
		text2 = text2.Replace("[总金额]", 总金额);
		text2 = text2.Replace("[范围内金额]", 范围内金额);
		text2 = text2.Replace("[统筹金额]", 统筹金额);
		text2 = text2.Replace("[刷卡金额]", 刷卡金额);
		text2 = text2.Replace("[红冲标志]", 红冲标志);
		text2 = text2.Replace("[日期]", 日期);
		text2 = text2.Replace("[流水号]", 流水号);
		text2 = text2.Replace("[就诊ID]", 就诊ID);
		text2 = text2.Replace("[结算ID]", 结算ID);
		arrayList.Add(text2);
		LogHelper.WriteLog("生成ybmedcombalance数据_退费", text2);
		if (!objAccesser.ExecArrayList("生成表记录【Ybmedcombalance】", arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		return true;
	}

	public virtual bool 生成ybmedgds_exp数据(DataTable dt, string 门店编号, string 销售类型, string 销售流水号, string 流水号, string 结算ID, string 险种, string 清算经办机构, string 人员编号, string 清算类别, string 清算方式, string 基金支付总额)
	{
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		stringBuilder.Clear();
		stringBuilder.AppendLine("select SubBH 门店编号,BillNo 单据编号,BillType 单据类型,setl_id 结算ID,mdtrt_id 就诊ID,psn_no 人员编号,psn_name 人员姓名,psn_cert_type 人员证件类型,");
		stringBuilder.AppendLine("certno 证件号码,gend 性别,naty 民族,brdy 出生日期,age 年龄,insutype 险种类型,psn_type 人员类别,cvlserv_flag 公务员标志,");
		stringBuilder.AppendLine("setl_time 结算时间,mdtrt_cert_type 就诊凭证类型,med_type 医疗类别,medfee_sumamt 医疗费总额,fulamt_ownpay_amt 全自费金额,overlmt_selfpay 超限价自费费用,preselfpay_amt 先行自付金额,inscp_scp_amt 符合政策范围金额,");
		stringBuilder.AppendLine("act_pay_dedc 实际支付起付线,hifp_pay 基本医疗保险统筹基金支出,pool_prop_selfpay 基本医疗保险统筹基金支付比例,cvlserv_pay 公务员医疗补助资金支出,hifes_pay 企业补充医疗保险基金支出,hifmi_pay 居民大病保险资金支出,hifob_pay 职工大额医疗费用补助基金支出,maf_pay 医疗救助基金支出,");
		stringBuilder.AppendLine("oth_pay 其他支出,fund_pay_sumamt 基金支付总额,psn_part_amt 个人负担总金额,acct_pay 个人账户支出,psn_cash_pay 个人现金支出,balc 余额,acct_mulaid_pay 个人账户共济支付金额,medins_setl_id 医药机构结算ID,");
		stringBuilder.AppendLine("clr_optins 清算经办机构,clr_way 清算方式,clr_type 清算类别,MSGID 消息ID,FYearPeriod 业务周期号");
		stringBuilder.AppendLine("from ybmedgds_exp where billno='[流水号]' AND clr_optins IS NOT NULL");
		text = stringBuilder.ToString();
		text = text.Replace("[流水号]", 流水号);
		dsReturn = objAccesser.GetDataSet(text);
		if (dsReturn.Tables[0].Rows.Count > 0)
		{
			return true;
		}
		string text2 = "";
		stringBuilder.Clear();
		stringBuilder.Append("DELETE YBMedGDS_Exp WHERE BILLNO='[单据编号]' AND BILLTYPE='5'");
		text2 = stringBuilder.ToString();
		text2 = text2.Replace("[单据编号]", 销售流水号);
		string text3 = "";
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Insert Into YBMedGDS_Exp ");
			stringBuilder.AppendLine("    (SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("    CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("    SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("    ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("    OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("    CLR_OPTINS,CLR_WAY,CLR_TYPE)");
			stringBuilder.AppendLine("    Select TOP 1 '[门店编号]' AS 门店编号,'[销售流水号]' AS 单据编号,'[销售类型]' AS 单据类型,'[结算ID]' AS 结算ID,'[就诊ID]' AS 就诊ID,'[人员编号]' AS 人员编号,'[人员姓名]' AS 人员姓名");
			stringBuilder.AppendLine("    ,'[人员证件类型]' AS 人员证件类型,'[证件号码]' AS 证件号码,'[性别]' AS 性别,'[民族]' AS 民族,'[出生日期]' AS 出生日期,'[年龄]' AS 年龄,'[险种类型]' AS 险种类型,'[人员类别]' AS 人员类别");
			stringBuilder.AppendLine("    ,'[公务员标志]' AS 公务员标志,'[结算时间]' AS 结算时间,'[就诊凭证类型]' AS 就诊凭证类型,'[医疗类别]' AS 医疗类别,[医疗费总额] AS 医疗费总额,[全自费金额] AS 全自费金额,[超限价自费费用] AS 超限价自费费用,[先行自付金额] AS 先行自付金额");
			stringBuilder.AppendLine("    ,[符合政策范围金额] AS 符合政策范围金额,[实际支付起付线] AS 实际支付起付线,[基本医疗保险统筹基金支出] AS 基本医疗保险统筹基金支出,[基本医疗保险统筹基金支付比例] AS 基本医疗保险统筹基金支付比例,[公务员医疗补助资金支出] AS 公务员医疗补助资金支出,[企业补充医疗保险基金支出] AS 企业补充医疗保险基金支出,[居民大病保险资金支出] AS 居民大病保险资金支出,[职工大额医疗费用补助基金支出] AS 职工大额医疗费用补助基金支出");
			stringBuilder.AppendLine("    ,[医疗救助基金支出] AS 医疗救助基金支出,0 AS 其他支出,[基金支付总额],[个人支付金额] AS 个人负担总金额,[个人账户支出] AS 个人账户支出,[现金支付金额] AS 个人现金支出,[余额] AS 余额,[个人账户共济支付金额] AS 个人账户共济支付金额");
			stringBuilder.AppendLine("    ,'[医药机构结算ID]' AS 医药机构结算ID,'[清算经办机构]' AS 清算经办机构,'[清算方式]','[清算类别]'");
			stringBuilder.AppendLine("    From sys.tables  ");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Insert Into YBMedGDS_Exp ");
			stringBuilder.AppendLine("    (SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("    CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("    SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("    ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("    OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("    CLR_OPTINS,CLR_WAY,CLR_TYPE)");
			stringBuilder.AppendLine("    Select '[门店编号]' AS 门店编号,'[销售流水号]' AS 单据编号,'[销售类型]' AS 单据类型,'[结算ID]' AS 结算ID,'[就诊ID]' AS 就诊ID,'[人员编号]' AS 人员编号,'[人员姓名]' AS 人员姓名");
			stringBuilder.AppendLine("    ,'[人员证件类型]' AS 人员证件类型,'[证件号码]' AS 证件号码,'[性别]' AS 性别,'[民族]' AS 民族,'[出生日期]' AS 出生日期,'[年龄]' AS 年龄,'[险种类型]' AS 险种类型,'[人员类别]' AS 人员类别");
			stringBuilder.AppendLine("    ,'[公务员标志]' AS 公务员标志,'[结算时间]' AS 结算时间,'[就诊凭证类型]' AS 就诊凭证类型,'[医疗类别]' AS 医疗类别,[医疗费总额] AS 医疗费总额,[全自费金额] AS 全自费金额,[超限价自费费用] AS 超限价自费费用,[先行自付金额] AS 先行自付金额");
			stringBuilder.AppendLine("    ,[符合政策范围金额] AS 符合政策范围金额,[实际支付起付线] AS 实际支付起付线,[基本医疗保险统筹基金支出] AS 基本医疗保险统筹基金支出,'[基本医疗保险统筹基金支付比例]' AS 基本医疗保险统筹基金支付比例,[公务员医疗补助资金支出] AS 公务员医疗补助资金支出,[企业补充医疗保险基金支出] AS 企业补充医疗保险基金支出,[居民大病保险资金支出] AS 居民大病保险资金支出,[职工大额医疗费用补助基金支出] AS 职工大额医疗费用补助基金支出");
			stringBuilder.AppendLine("    ,[医疗救助基金支出] AS 医疗救助基金支出,[其他支出] AS 其他支出,[基金支付总额],[个人支付金额] AS 个人负担总金额,[个人账户支出] AS 个人账户支出,[现金支付金额] AS 个人现金支出,[余额] AS 余额,[个人账户共济支付金额] AS 个人账户共济支付金额");
			stringBuilder.AppendLine("    ,'[医药机构结算ID]' AS 医药机构结算ID,'[清算经办机构]' AS 清算经办机构,'[清算方式]','[清算类别]'");
			stringBuilder.AppendLine("    From dual  ");
		}
		text3 = stringBuilder.ToString();
		text3 = text3.Replace("[门店编号]", 门店编号);
		text3 = text3.Replace("[销售流水号]", 销售流水号);
		text3 = text3.Replace("[销售类型]", 销售类型);
		text3 = text3.Replace("[清算经办机构]", 清算经办机构);
		text3 = text3.Replace("[结算ID]", 结算ID);
		text3 = text3.Replace("[清算类别]", 清算类别);
		text3 = text3.Replace("[清算方式]", 清算方式);
		text3 = text3.Replace("[基金支付总额]", 基金支付总额);
		text3 = text3.Replace("[人员编号]", 人员编号);
		LogHelper.WriteLog("删除YBMEDGDS_EXP数据", text2);
		LogHelper.WriteLog("生成YBMEDGDS_EXP数据", text3);
		if (!DBUtils.LarTabSave("生成表记录【Ybmedgds_exp】", objAccesser, objLogInfo, objSystemProfile, dt, text2, text3))
		{
			LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
			ErrorMsg = FName + DBUtils.ErrorMsg;
			return false;
		}
		arrayList.Clear();
		stringBuilder.Clear();
		text = "";
		stringBuilder.Clear();
		stringBuilder.AppendLine("select * from ybmedgds_icbaseinfo where billno='[销售流水号]' and billtype='[销售类型]' ");
		text = stringBuilder.ToString();
		text = text.Replace("[销售流水号]", 销售流水号);
		text = text.Replace("[销售类型]", 销售类型);
		dsReturn = objAccesser.GetDataSet(text);
		if (dsReturn.Tables[0].Rows.Count > 0)
		{
			return true;
		}
		stringBuilder.Clear();
		if (销售类型 == "5")
		{
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("update ybmedgds_icbaseinfo set billno='[销售流水号]' where billtype='5' and  billno in ");
				stringBuilder.AppendLine(" (select top 1 a.billno from ybmedgds_icbaseinfo a left join ybmedgds_exp b on a.billno = b.billno where a.subbh='[门店编号]' and  a.psn_no = '[人员编号]' and isnull(b.billno, ' ') = ' ')");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("update ybmedgds_icbaseinfo set billno='[销售流水号]' where billtype='5' and  billno in ");
				stringBuilder.AppendLine(" (select a.billno from ybmedgds_icbaseinfo a left join ybmedgds_exp b on a.billno = b.billno where a.subbh='[门店编号]' and a.psn_no = '[人员编号]' and nvl(b.billno, ' ') = ' '  and rownum < 2)");
			}
		}
		else if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("insert into YBMedGDS_ICBaseInfo(SUBBH, BILLNO, BILLTYPE, MDTRT_CERT_TYPE, MDTRT_CERT_NO, CARD_SN, PSN_NO, PSN_CERT_TYPE, CERTNO, PSN_NAME, GEND, NATY, BRDY, AGE, MedType, MSGID, FYearPeriod, diag_type, diag_code, diag_name, dise_codg, dise_name, AuthorRXNo, RXNo, RXAuditCode, RXConfirmCode, RXAuditIdea, RXAuditStatus, RXOutCode, RXCheckCode, RXDeliveryFlag, RXAuditFlag, RXAuditGuid, RXAuditDate, RXCheckFlag, RXCheckGuid, RXCheckDate, RXDeliveryGuid, RXDeliveryDate, CBDCode, JYDCode, phone, mattertop, mattercenter)");
			stringBuilder.AppendLine("select SUBBH, '[销售流水号]', '7', MDTRT_CERT_TYPE, MDTRT_CERT_NO, CARD_SN, PSN_NO, PSN_CERT_TYPE, CERTNO, PSN_NAME, GEND, NATY, BRDY, AGE, MedType, MSGID, FYearPeriod, diag_type, diag_code, diag_name, dise_codg, dise_name, AuthorRXNo, RXNo, RXAuditCode, RXConfirmCode, RXAuditIdea, RXAuditStatus, RXOutCode, RXCheckCode, RXDeliveryFlag, RXAuditFlag, RXAuditGuid, RXAuditDate, RXCheckFlag, RXCheckGuid, RXCheckDate, RXDeliveryGuid, RXDeliveryDate, CBDCode, JYDCode, phone, mattertop, mattercenter from YBMedGDS_ICBaseInfo where billno in");
			stringBuilder.AppendLine(" (select top 1 a.billno from ybmedgds_icbaseinfo a left join ybmedgds_exp b on a.billno = b.billno where a.subbh = '[门店编号]' and  a.psn_no = '[人员编号]' and isnull(b.billno, ' ') = ' ')");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("insert into YBMedGDS_ICBaseInfo(SUBBH, BILLNO, BILLTYPE, MDTRT_CERT_TYPE, MDTRT_CERT_NO, CARD_SN, PSN_NO, PSN_CERT_TYPE, CERTNO, PSN_NAME, GEND, NATY, BRDY, AGE, MedType, MSGID, FYearPeriod, diag_type, diag_code, diag_name, dise_codg, dise_name, AuthorRXNo, RXNo, RXAuditCode, RXConfirmCode, RXAuditIdea, RXAuditStatus, RXOutCode, RXCheckCode, RXDeliveryFlag, RXAuditFlag, RXAuditGuid, RXAuditDate, RXCheckFlag, RXCheckGuid, RXCheckDate, RXDeliveryGuid, RXDeliveryDate, CBDCode, JYDCode, phone, mattertop, mattercenter)");
			stringBuilder.AppendLine("select SUBBH, '[销售流水号]', '7', MDTRT_CERT_TYPE, MDTRT_CERT_NO, CARD_SN, PSN_NO, PSN_CERT_TYPE, CERTNO, PSN_NAME, GEND, NATY, BRDY, AGE, MedType, MSGID, FYearPeriod, diag_type, diag_code, diag_name, dise_codg, dise_name, AuthorRXNo, RXNo, RXAuditCode, RXConfirmCode, RXAuditIdea, RXAuditStatus, RXOutCode, RXCheckCode, RXDeliveryFlag, RXAuditFlag, RXAuditGuid, RXAuditDate, RXCheckFlag, RXCheckGuid, RXCheckDate, RXDeliveryGuid, RXDeliveryDate, CBDCode, JYDCode, phone, mattertop, mattercenter from YBMedGDS_ICBaseInfo where billno in");
			stringBuilder.AppendLine(" (select a.billno from ybmedgds_icbaseinfo a left join ybmedgds_exp b on a.billno = b.billno where rownum=1 and a.subbh = '[门店编号]' and  a.psn_no = '[人员编号]' and NVL(b.billno, ' ') = ' ')");
		}
		text3 = stringBuilder.ToString();
		text3 = text3.Replace("[门店编号]", 门店编号);
		text3 = text3.Replace("[销售流水号]", 销售流水号);
		text3 = text3.Replace("[人员编号]", 人员编号);
		arrayList.Add(text3);
		text = "";
		stringBuilder.Clear();
		stringBuilder.AppendLine("select SubBH 门店编号,BillNo 单据编号,BillType 单据类型,setl_id 结算ID,mdtrt_id 就诊ID,psn_no 人员编号,psn_name 人员姓名,psn_cert_type 人员证件类型,");
		stringBuilder.AppendLine("certno 证件号码,gend 性别,naty 民族,brdy 出生日期,age 年龄,insutype 险种类型,psn_type 人员类别,cvlserv_flag 公务员标志,");
		stringBuilder.AppendLine("setl_time 结算时间,mdtrt_cert_type 就诊凭证类型,med_type 医疗类别,medfee_sumamt 医疗费总额,fulamt_ownpay_amt 全自费金额,overlmt_selfpay 超限价自费费用,preselfpay_amt 先行自付金额,inscp_scp_amt 符合政策范围金额,");
		stringBuilder.AppendLine("act_pay_dedc 实际支付起付线,hifp_pay 基本医疗保险统筹基金支出,pool_prop_selfpay 基本医疗保险统筹基金支付比例,cvlserv_pay 公务员医疗补助资金支出,hifes_pay 企业补充医疗保险基金支出,hifmi_pay 居民大病保险资金支出,hifob_pay 职工大额医疗费用补助基金支出,maf_pay 医疗救助基金支出,");
		stringBuilder.AppendLine("oth_pay 其他支出,fund_pay_sumamt 基金支付总额,psn_part_amt 个人负担总金额,acct_pay 个人账户支出,psn_cash_pay 个人现金支出,balc 余额,acct_mulaid_pay 个人账户共济支付金额,medins_setl_id 医药机构结算ID,");
		stringBuilder.AppendLine("clr_optins 清算经办机构,clr_way 清算方式,clr_type 清算类别,MSGID 消息ID,FYearPeriod 业务周期号");
		stringBuilder.AppendLine("from ybmedgds_exp where billno='[流水号]'");
		text = stringBuilder.ToString();
		text = text.Replace("[流水号]", 流水号);
		dsReturn = objAccesser.GetDataSet(text);
		if (dsReturn.Tables[0].Rows.Count == 0)
		{
			ErrorMsg = "【Ybmedgds_exp】生成数据失败！";
			return false;
		}
		return true;
	}

	public virtual bool 生成ybmedgds_exp数据_退费(DataTable dt, string 门店编号, string 销售类型, string 销售流水号, string 流水号, string 结算ID, string 险种, string 清算经办机构, string 人员编号, string 清算类别, string 清算方式, string 基金支付总额)
	{
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		stringBuilder.Clear();
		stringBuilder.Append("DELETE YBMedGDS_Exp WHERE BILLNO='[单据编号]' AND BILLTYPE='7'");
		text = stringBuilder.ToString();
		text = text.Replace("[单据编号]", 销售流水号);
		string text2 = "";
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Insert Into YBMedGDS_Exp ");
			stringBuilder.AppendLine("    (SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("    CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("    SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("    ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("    OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("    CLR_OPTINS,CLR_WAY,CLR_TYPE)");
			stringBuilder.AppendLine("    Select TOP 1 '[门店编号]' AS 门店编号,'[销售流水号]' AS 单据编号,'[销售类型]' AS 单据类型,'[结算ID]' AS 结算ID,'[就诊ID]' AS 就诊ID,'[人员编号]' AS 人员编号,'[人员姓名]' AS 人员姓名");
			stringBuilder.AppendLine("    ,'[人员证件类型]' AS 人员证件类型,'[证件号码]' AS 证件号码,'[性别]' AS 性别,'[民族]' AS 民族,'[出生日期]' AS 出生日期,'[年龄]' AS 年龄,'[险种类型]' AS 险种类型,'[人员类别]' AS 人员类别");
			stringBuilder.AppendLine("    ,'[公务员标志]' AS 公务员标志,'[结算时间]' AS 结算时间,'[就诊凭证类型]' AS 就诊凭证类型,'[医疗类别]' AS 医疗类别");
			stringBuilder.AppendLine("    ,-[医疗费总额] AS 医疗费总额,-[全自费金额] AS 全自费金额,-[超限价自费费用] AS 超限价自费费用,-[先行自付金额] AS 先行自付金额");
			stringBuilder.AppendLine("    ,-[符合政策范围金额] AS 符合政策范围金额,-[实际支付起付线] AS 实际支付起付线");
			stringBuilder.AppendLine("    ,-[基本医疗保险统筹基金支出] AS 基本医疗保险统筹基金支出,[基本医疗保险统筹基金支付比例] AS 基本医疗保险统筹基金支付比例");
			stringBuilder.AppendLine("    ,-[公务员医疗补助资金支出] AS 公务员医疗补助资金支出,-[企业补充医疗保险基金支出] AS 企业补充医疗保险基金支出");
			stringBuilder.AppendLine("    ,-[居民大病保险资金支出] AS 居民大病保险资金支出,-[职工大额医疗费用补助基金支出] AS 职工大额医疗费用补助基金支出");
			stringBuilder.AppendLine("    ,-[医疗救助基金支出] AS 医疗救助基金支出,-[其他支出] AS 其他支出,-[基金支付总额] AS 基金支付总额");
			stringBuilder.AppendLine("    ,-[个人支付金额] AS 个人负担总金额,-[个人账户支出] AS 个人账户支出,-[现金支付金额] AS 个人现金支出");
			stringBuilder.AppendLine("    ,-[余额] AS 余额,-[个人账户共济支付金额] AS 个人账户共济支付金额");
			stringBuilder.AppendLine("    ,'[医药机构结算ID]' AS 医药机构结算ID,'[清算经办机构]' AS 清算经办机构,'[清算方式]','[清算类别]'");
			stringBuilder.AppendLine("    From sys.tables  ");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("Insert Into YBMedGDS_Exp ");
			stringBuilder.AppendLine("    (SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("    CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("    SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("    ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("    OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("    CLR_OPTINS,CLR_WAY,CLR_TYPE)");
			stringBuilder.AppendLine("    Select '[门店编号]' AS 门店编号,'[销售流水号]' AS 单据编号,'[销售类型]' AS 单据类型,'[结算ID]' AS 结算ID,'[就诊ID]' AS 就诊ID,'[人员编号]' AS 人员编号,'[人员姓名]' AS 人员姓名");
			stringBuilder.AppendLine("    ,'[人员证件类型]' AS 人员证件类型,'[证件号码]' AS 证件号码,'[性别]' AS 性别,'[民族]' AS 民族,'[出生日期]' AS 出生日期,'[年龄]' AS 年龄,'[险种类型]' AS 险种类型,'[人员类别]' AS 人员类别");
			stringBuilder.AppendLine("    ,'[公务员标志]' AS 公务员标志,'[结算时间]' AS 结算时间,'[就诊凭证类型]' AS 就诊凭证类型,'[医疗类别]' AS 医疗类别,[医疗费总额] AS 医疗费总额,[全自费金额] AS 全自费金额,[超限价自费费用] AS 超限价自费费用,[先行自付金额] AS 先行自付金额");
			stringBuilder.AppendLine("    ,[符合政策范围金额] AS 符合政策范围金额,[实际支付起付线] AS 实际支付起付线,[基本医疗保险统筹基金支出] AS 基本医疗保险统筹基金支出,'[基本医疗保险统筹基金支付比例]' AS 基本医疗保险统筹基金支付比例,[公务员医疗补助资金支出] AS 公务员医疗补助资金支出,[企业补充医疗保险基金支出] AS 企业补充医疗保险基金支出,[居民大病保险资金支出] AS 居民大病保险资金支出,[职工大额医疗费用补助基金支出] AS 职工大额医疗费用补助基金支出");
			stringBuilder.AppendLine("    ,[医疗救助基金支出] AS 医疗救助基金支出,[其他支出] AS 其他支出,[基金支付总额],[个人支付金额] AS 个人负担总金额,[个人账户支出] AS 个人账户支出,[现金支付金额] AS 个人现金支出,[余额] AS 余额,[个人账户共济支付金额] AS 个人账户共济支付金额");
			stringBuilder.AppendLine("    ,'[医药机构结算ID]' AS 医药机构结算ID,'[清算经办机构]' AS 清算经办机构,'[清算方式]','[清算类别]'");
			stringBuilder.AppendLine("    From dual  ");
		}
		text2 = stringBuilder.ToString();
		text2 = text2.Replace("[门店编号]", 门店编号);
		text2 = text2.Replace("[销售流水号]", 销售流水号);
		text2 = text2.Replace("[销售类型]", 销售类型);
		text2 = text2.Replace("[清算经办机构]", 清算经办机构);
		text2 = text2.Replace("[结算ID]", 结算ID);
		text2 = text2.Replace("[清算类别]", 清算类别);
		text2 = text2.Replace("[清算方式]", 清算方式);
		text2 = text2.Replace("[基金支付总额]", 基金支付总额);
		text2 = text2.Replace("[人员编号]", 人员编号);
		LogHelper.WriteLog("删除YBMEDGDS_EXP数据_退费", text);
		LogHelper.WriteLog("生成YBMEDGDS_EXP数据_退费", text2);
		if (!DBUtils.LarTabSave("生成表记录【Ybmedgds_exp】", objAccesser, objLogInfo, objSystemProfile, dt, text, text2))
		{
			LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
			ErrorMsg = FName + DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 获取异常单流水号(string 补单流水号, string 结算时间, string 门店编号, string RECCODE)
	{
		FName = "获取异常单流水号";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-获取异常单流水号";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select a.* from YBMEDGDS_EXPSTATUS a ");
				stringBuilder.AppendLine("left join YBMEDCOMBALANCE b on a.billno = b.billno and b. DATATYPE='预结算' ");
				stringBuilder.AppendLine("left join YBMEDGDS_EXP c on c.PSN_NO=a.PSN_NO and  c.BILLNO='[补单流水号]' and c.MEDFEE_SUMAMT = b.FEEAMT  ");
				stringBuilder.AppendLine("where b.SUBBH='[门店编号]' and CONVERT(VARCHAR,B.BILLDATE, 23)='[结算时间]' AND B.RECCODE='[RECCODE]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select a.* from YBMEDGDS_EXPSTATUS a ");
				stringBuilder.AppendLine("left join YBMEDCOMBALANCE b on a.billno = b.billno and b. DATATYPE='预结算' ");
				stringBuilder.AppendLine("left join YBMEDGDS_EXP c on c.PSN_NO=a.PSN_NO and  c.BILLNO='[补单流水号]' and c.MEDFEE_SUMAMT = b.FEEAMT  ");
				stringBuilder.AppendLine("where b.SUBBH='[门店编号]' and to_char(b.BILLDATE,'yyyy-MM-dd')='[结算时间]' ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[补单流水号]", 补单流水号);
			text = text.Replace("[结算时间]", 结算时间);
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[RECCODE]", RECCODE);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 检测原单是否存在并关联保刷卡记录(string 单据编号, string 补单流水号, ref int 检测结果)
	{
		FName = "检测原单是否已记账";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			stringBuilder.Clear();
			if (objSystemProfile.ListKey["YBMedG3ERPVersion"] == "0")
			{
				stringBuilder.AppendLine("select * from fhdzk where lsh = '[单据编号]'");
			}
			else
			{
				stringBuilder.AppendLine("select * from subfhd where lsh = '[单据编号]'");
			}
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", 单据编号);
			DataSet dataSet = objAccesser.GetDataSet(text);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				检测结果 = 1;
				return true;
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select billno from ybmedgds_exp where billno='[补单流水号]' and billtype='5'");
			text = stringBuilder.ToString();
			text = text.Replace("[补单流水号]", 补单流水号);
			DataSet dataSet2 = objAccesser.GetDataSet(text);
			if (dataSet2.Tables[0].Rows.Count == 0)
			{
				检测结果 = 2;
				return true;
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from possellout where billno='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", 单据编号);
			DataSet dataSet3 = objAccesser.GetDataSet(text);
			if (dataSet3.Tables[0].Rows.Count == 0)
			{
				OperationType = "YBRomens广东省医保-补单_插入POSELLOUT数据";
				stringBuilder.Clear();
				arrayList.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("insert into POSSELLOUT  ");
				stringBuilder.AppendLine("select * from DELPOSSELLOUT where billno ='[单据编号]' and billtime=(SELECT MAX(billtime) FROM DELPOSSELLOUT WHERE billno='[单据编号]')");
				hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
				text = hashtable["SelectSQL"].ToString();
				text = text.Replace("[单据编号]", 单据编号);
				arrayList.Add(text);
				if (!objAccesser.ExecArrayList(FName, arrayList))
				{
					ErrorMsg = FName + objAccesser.ErrorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					检测结果 = 3;
					return true;
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from  POSSELLOUTdetail where SELLOUTGUID =(select GUID from POSSELLOUT where billno ='[单据编号]')");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", 单据编号);
			DataSet dataSet4 = objAccesser.GetDataSet(text);
			if (dataSet4.Tables[0].Rows.Count == 0)
			{
				OperationType = "YBRomens广东省医保-补单_插入POSELLOUTDetail数据";
				stringBuilder.Clear();
				arrayList.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("insert into POSSELLOUTDETAIL   ");
				stringBuilder.AppendLine("select GUID,SELLOUTGUID,DETAILNO,WAREHOUSEGUID,MATERIELGUID,MEASUREUNITGUID,EMPLOYEEGUID,DISCOUNTPRICE,UNITPRICETAX,DISCOUNTRATE,AMOUNTTAX");
				stringBuilder.AppendLine(", COEFFICIENT, ISTRAN, NOTES, AUXQUANTITY, SINGLEQUANTITY, FCOUNT, ISAUDITING, BATCHNO, BATCHNUMBER, VALIDDATE, null, null, null");
				stringBuilder.AppendLine(", COSTPRICE, COSTAMOUNT, BATCHPRICE, BATCHDATE, BALANCEBASEPRICE, null, null, NOTALLOWMODIFY, NOTALLOWDELETED, null, NOINTEGRAL, INTEGRALVALUE");
				stringBuilder.AppendLine(", JFMEMBERGUID, NOABATE, RIGHTOPTCODE, WORKSHIFTID, GG, SN, DW, RTVQUANTITYCURRENT, RTVQUANTITYTOTAL, BILLTIME, AMOUNTTAX_FT, CXTYPE, BILLTYPE, RETURN_PRICE, ZZSL");
				stringBuilder.AppendLine("from(select  DISTINCT b.DETAILNO, b.GUID, b.SELLOUTGUID, b.WAREHOUSEGUID, b.MATERIELGUID, b.MEASUREUNITGUID, b.EMPLOYEEGUID, b.DISCOUNTPRICE, b.UNITPRICETAX");
				stringBuilder.AppendLine(", b.DISCOUNTRATE, b.AMOUNTTAX, b.COEFFICIENT, b.ISTRAN, b.NOTES, b.AUXQUANTITY, b.SINGLEQUANTITY, b.FCOUNT, b.ISAUDITING, b.BATCHNO, b.BATCHNUMBER, b.VALIDDATE");
				stringBuilder.AppendLine(", null,null, null, b.COSTPRICE, b.COSTAMOUNT, b.BATCHPRICE, b.BATCHDATE, b.BALANCEBASEPRICE,null, null");
				stringBuilder.AppendLine(", b.NOTALLOWMODIFY, b.NOTALLOWDELETED,null, b.NOINTEGRAL, b.INTEGRALVALUE, b.JFMEMBERGUID, b.NOABATE, b.RIGHTOPTCODE, b.WORKSHIFTID, b.GG");
				stringBuilder.AppendLine(", b.SN, b.DW, b.RTVQUANTITYCURRENT, b.RTVQUANTITYTOTAL, b.BILLTIME, b.AMOUNTTAX_FT, b.CXTYPE, b.BILLTYPE, b.RETURN_PRICE, b.ZZSL");
				stringBuilder.AppendLine("from YBMEDCOMSELLOUTDETAIL a");
				stringBuilder.AppendLine("left  join DELPOSSELLOUTDETAIL b on a.SELLOUTGUID = b.SELLOUTGUID  and a.AUXQUANTITY = b.AUXQUANTITY");
				stringBuilder.AppendLine(" where a.SELLOUTGUID = (select GUID from DELPOSSELLOUT where billno ='[单据编号]' and billtime=(SELECT MAX(billtime) FROM DELPOSSELLOUT WHERE billno='[单据编号]')))");
				hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
				text = hashtable["SelectSQL"].ToString();
				text = text.Replace("[单据编号]", 单据编号);
				arrayList.Add(text);
				if (!objAccesser.ExecArrayList(FName, arrayList))
				{
					ErrorMsg = FName + objAccesser.ErrorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					检测结果 = 4;
					return true;
				}
			}
			OperationType = "YBRomens广东省医保-补单记录流水号更新原单流水号";
			stringBuilder.Clear();
			arrayList.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update YBMEDGDS_EXP set BILLNO='[原单流水号]' ");
			stringBuilder.AppendLine("where BILLNO='[补单流水号]' and BILLTYPE='5'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[原单流水号]", 单据编号);
			text = text.Replace("[补单流水号]", 补单流水号);
			arrayList.Add(text);
			if (!objAccesser.ExecArrayList(FName, arrayList))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-补单记录流水号更新读卡信息表";
			stringBuilder.Clear();
			arrayList.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update YBMEDGDS_ICBASEINFO set BILLNO='[原单流水号]' ");
			stringBuilder.AppendLine("where BILLNO='[补单流水号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[原单流水号]", 单据编号);
			text = text.Replace("[补单流水号]", 补单流水号);
			arrayList.Add(text);
			if (!objAccesser.ExecArrayList(FName, arrayList))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			OperationType = "YBRomens广东省医保-更新预结算数据单据状态（补单）";
			stringBuilder.Clear();
			arrayList.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update YBMEDCOMBALANCE set DATATYPE='结算' ");
			stringBuilder.AppendLine("where BILLNO='[原单流水号]' and BILLTYPE='5'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[原单流水号]", 单据编号);
			arrayList.Add(text);
			if (!objAccesser.ExecArrayList(FName, arrayList))
			{
				ErrorMsg = FName + objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 更新补单存储过程(string 门店编号, string 流水号, string 结算ID)
	{
		return true;
	}

	public virtual bool 修改ybmedcombalance_作废流水号(string 单据编号, string 单据类型)
	{
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		arrayList.Clear();
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("update ybmedcombalance set billno=billno+'_作废' where billno='[单据编号]' and billtype='[单据类型]'");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("update ybmedcombalance set billno=billno||'_作废' where billno='[单据编号]' and billtype='[单据类型]'");
		}
		text = stringBuilder.ToString();
		text = text.Replace("[单据编号]", 单据编号);
		text = text.Replace("[单据类型]", 单据类型);
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList("修改表记录【ybmedcombalance】", arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 强制记账销售数据为空问题处理(string 单据编号)
	{
		FName = "强制记账销售数据为空问题处理";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from possellout where billno='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", 单据编号);
			DataSet dataSet = objAccesser.GetDataSet(text);
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				OperationType = "YBRomens广东省医保-补单_插入POSELLOUT数据";
				stringBuilder.Clear();
				arrayList.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("insert into POSSELLOUT  ");
				stringBuilder.AppendLine("select * from DELPOSSELLOUT where billno ='[单据编号]' and billtime=(SELECT MAX(billtime) FROM DELPOSSELLOUT WHERE billno='[单据编号]')");
				hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
				text = hashtable["SelectSQL"].ToString();
				text = text.Replace("[单据编号]", 单据编号);
				arrayList.Add(text);
				if (!objAccesser.ExecArrayList(FName, arrayList))
				{
					ErrorMsg = FName + objAccesser.ErrorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					return true;
				}
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("select * from  POSSELLOUTdetail where SELLOUTGUID =(select GUID from POSSELLOUT where billno ='[单据编号]')");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", 单据编号);
			DataSet dataSet2 = objAccesser.GetDataSet(text);
			if (dataSet2.Tables[0].Rows.Count == 0)
			{
				OperationType = "YBRomens广东省医保-补单_插入POSELLOUTDetail数据";
				stringBuilder.Clear();
				arrayList.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("insert into POSSELLOUTDETAIL   ");
				stringBuilder.AppendLine("select GUID,SELLOUTGUID,DETAILNO,WAREHOUSEGUID,MATERIELGUID,MEASUREUNITGUID,EMPLOYEEGUID,DISCOUNTPRICE,UNITPRICETAX,DISCOUNTRATE,AMOUNTTAX\r\n                                        , COEFFICIENT, ISTRAN, NOTES, AUXQUANTITY, SINGLEQUANTITY, FCOUNT, ISAUDITING, BATCHNO, BATCHNUMBER, VALIDDATE, POLICYGUID, POLICYDETAILGUID, COURTESYCARDTYPEID\r\n                                        , COSTPRICE, COSTAMOUNT, BATCHPRICE, BATCHDATE, BALANCEBASEPRICE, APPGUID, APPDETAILGUID, NOTALLOWMODIFY, NOTALLOWDELETED, POLICYTYPE, NOINTEGRAL, INTEGRALVALUE\r\n                                        , JFMEMBERGUID, NOABATE, RIGHTOPTCODE, WORKSHIFTID, GG, SN, DW, RTVQUANTITYCURRENT, RTVQUANTITYTOTAL, BILLTIME, AMOUNTTAX_FT, CXTYPE, BILLTYPE, RETURN_PRICE, ZZSL\r\n                                        from(select  DISTINCT b.DETAILNO, b.GUID, b.SELLOUTGUID, b.WAREHOUSEGUID, b.MATERIELGUID, b.MEASUREUNITGUID, b.EMPLOYEEGUID, b.DISCOUNTPRICE, b.UNITPRICETAX\r\n                                        , b.DISCOUNTRATE, b.AMOUNTTAX, b.COEFFICIENT, b.ISTRAN, b.NOTES, b.AUXQUANTITY, b.SINGLEQUANTITY, b.FCOUNT, b.ISAUDITING, b.BATCHNO, b.BATCHNUMBER, b.VALIDDATE\r\n                                        , b.POLICYGUID, b.POLICYDETAILGUID, b.COURTESYCARDTYPEID, b.COSTPRICE, b.COSTAMOUNT, b.BATCHPRICE, b.BATCHDATE, b.BALANCEBASEPRICE, b.APPGUID, b.APPDETAILGUID\r\n                                        , b.NOTALLOWMODIFY, b.NOTALLOWDELETED, b.POLICYTYPE, b.NOINTEGRAL, b.INTEGRALVALUE, b.JFMEMBERGUID, b.NOABATE, b.RIGHTOPTCODE, b.WORKSHIFTID, b.GG\r\n                                        , b.SN, b.DW, b.RTVQUANTITYCURRENT, b.RTVQUANTITYTOTAL, b.BILLTIME, b.AMOUNTTAX_FT, b.CXTYPE, b.BILLTYPE, b.RETURN_PRICE, b.ZZSL\r\n                                        from YBMEDCOMSELLOUTDETAIL a\r\n                                        left  join DELPOSSELLOUTDETAIL b on a.SELLOUTGUID = b.SELLOUTGUID  and a.AUXQUANTITY = b.AUXQUANTITY\r\n                                        where a.SELLOUTGUID = (select GUID from DELPOSSELLOUT where billno ='[单据编号]' and billtime=(SELECT MAX(billtime) FROM DELPOSSELLOUT WHERE billno='[单据编号]')))");
				hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
				text = hashtable["SelectSQL"].ToString();
				text = text.Replace("[单据编号]", 单据编号);
				arrayList.Add(text);
				if (!objAccesser.ExecArrayList(FName, arrayList))
				{
					ErrorMsg = FName + objAccesser.ErrorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					return true;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 更新医保数据回滚(string 单据编号, string 单据类型)
	{
		FName = "更新医保数据回滚";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-回滚ybmedgds_exp数据";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From ybmedgds_exp ");
			stringBuilder.AppendLine("Where billno='[单据编号]' and subbh='[门店编号]' and billtype='[单据类型]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[单据编号]", 单据编号);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[单据类型]", 单据类型);
			arrayList.Add(text);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public virtual bool 根据流水号检测异常记录是否存在(string 流水号)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Clear();
		string text = "";
		stringBuilder.Clear();
		stringBuilder.AppendLine("select BILLFLAG 异常单标志 from YBMEDGDS_EXPSTATUS where billno= '[流水号]' ");
		text = stringBuilder.ToString();
		text = text.Replace("[流水号]", 流水号);
		dsReturn = objAccesser.GetDataSet(text);
		if (dsReturn.Tables[0].Rows.Count == 0)
		{
			ErrorMsg = "【YBMEDGDS_EXPSTATUS】异常单数据查询失败！";
			return false;
		}
		return true;
	}

	public bool 更新BILLFLAG(string billno)
	{
		string text = "更新BILLFLAG【流水号：" + billno + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens深圳市医保-更新BILLFLAG";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMEDGDS_EXPSTATUS Set  BILLFLAG ='3'  Where billno='[流水号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[流水号]", billno);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 预结算单据查询(string 起始日期, string 结束日期)
	{
		FName = "预结算单据查询";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			OperationType = "YBRomens深圳市医保-预结算单据查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT A.SUBBH AS 门店编号, A.BILLNO AS 单据编号,A.DataType AS 单据类型,B.psn_name 人员姓名,B.age AS 年龄,B.gend 性别,");
				stringBuilder.AppendLine("A.BILLDATE AS 单据类型,A.InsAccAmt AS 刷卡金额,A.FeeAmt AS 总金额 FROM YBMEDCOMBALANCE ");
				stringBuilder.AppendLine("A LEFT JOIN YBMedGDS_ICBaseInfo B ON A.BILLNO = B.BILLNO WHERE A.SUBBH = '[门店编号]' AND A.DATATYPE = '预结算' ");
				stringBuilder.AppendLine("and Convert(varchar(10),A.BillDate,126) Between '[开始日期]' and '[结束日期]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT A.SUBBH AS 门店编号, A.BILLNO AS 单据编号,A.DataType AS 单据类型,B.psn_name 人员姓名,B.age AS 年龄,B.gend 性别,");
				stringBuilder.AppendLine("A.BILLDATE AS 单据类型,A.InsAccAmt AS 刷卡金额,A.FeeAmt AS 总金额,B.INSUPLC_ADMDVS AS 参保地区规划 FROM YBMEDCOMBALANCE A");
				stringBuilder.AppendLine("LEFT JOIN YBMedGDS_ICBaseInfo B ON A.BILLNO = B.BILLNO ");
				stringBuilder.AppendLine("WHERE A.SUBBH = '[门店编号]' AND A.DATATYPE = '预结算' ");
				stringBuilder.AppendLine("and to_char(A.BillDate,'yyyy-MM-dd') Between '[开始日期]' and '[结束日期]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[开始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dataSet = objAccesser.GetDataSet(text);
			dataSet.Tables[0].TableName = "返回信息";
			OperationType = "YBRomens深圳市医保-预结算转换后单据查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT A.SUBBH AS 门店编号, A.BILLNO AS 单据编号,A.DataType AS 单据类型,B.psn_name 人员姓名,B.age AS 年龄,B.gend 性别,");
				stringBuilder.AppendLine("A.BILLDATE AS 单据类型,A.InsAccAmt AS 刷卡金额,A.FeeAmt AS 总金额 FROM YBMEDCOMBALANCE ");
				stringBuilder.AppendLine("A LEFT JOIN YBMedGDS_ICBaseInfo B ON A.BILLNO = B.BILLNO WHERE A.SUBBH = '[门店编号]' AND A.DATATYPE = '结算' ");
				stringBuilder.AppendLine("and Convert(varchar(10),A.BillDate,126) Between '[开始日期]' and '[结束日期]'AND A.NOTES3='转换后数据'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT A.SUBBH AS 门店编号, A.BILLNO AS 单据编号,A.DataType AS 单据类型,B.psn_name 人员姓名,B.age AS 年龄,B.gend 性别,");
				stringBuilder.AppendLine("A.BILLDATE AS 单据类型,A.InsAccAmt AS 刷卡金额,A.FeeAmt AS 总金额 FROM YBMEDCOMBALANCE ");
				stringBuilder.AppendLine("A LEFT JOIN YBMedGDS_ICBaseInfo B ON A.BILLNO = B.BILLNO WHERE A.SUBBH = '[门店编号]' AND A.DATATYPE = '结算' ");
				stringBuilder.AppendLine("and to_char(A.BillDate,'yyyy-MM-dd') Between '[开始日期]' and '[结束日期]' AND A.NOTES3='转换后数据'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[开始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dataSet2 = objAccesser.GetDataSet(text);
			dataSet2.Tables[0].TableName = "返回信息调整后";
			dsReturn = new DataSet();
			dsReturn.Tables.Add(dataSet.Tables[0].Copy());
			dsReturn.Tables.Add(dataSet2.Tables[0].Copy());
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 预结算数据转结算(string Billno, string 结算经办机构, DataSet DataSet)
	{
		FName = "预结算数据转结算";
		try
		{
			LogHelper.WriteLog(FName, "开始");
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			if (DataSet.Tables[0].Rows.Count == 0)
			{
				OperationType = "YBRomens深圳市医保-预结算数据参保地调整";
				stringBuilder.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("UPDATE YBMedGDS_PreExp SET CLR_OPTINS='[结算经办机构]',CLR_WAY='1' WHERE BILLNO='[单据编号]' ");
				text = stringBuilder.ToString();
				text = text.Replace("[单据编号]", Billno);
				text = text.Replace("[结算经办机构]", 结算经办机构);
				arrayList.Add(text);
				OperationType = "YBRomens深圳市医保-预结算转换信息插入";
				stringBuilder.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("INSERT INTO YBMedGDS_Exp SELECT * FROM YBMedGDS_PreExp WHERE BILLNO='[单据编号]' ");
				text = stringBuilder.ToString();
				text = text.Replace("[单据编号]", Billno);
				arrayList.Add(text);
				OperationType = "YBRomens深圳市医保-预结算转换明细信息插入";
				stringBuilder.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("INSERT INTO YBMedGDS_ExpMX  SELECT * FROM YBMedGDS_PreExpMX  WHERE BILLNO='[单据编号]' ");
				text = stringBuilder.ToString();
				text = text.Replace("[单据编号]", Billno);
				arrayList.Add(text);
				OperationType = "YBRomens深圳市医保-预结算转换基金信息插入";
				stringBuilder.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("INSERT INTO YBMedGDS_ExpFund  SELECT * FROM YBMedGDS_PreExpFund WHERE BILLNO='[单据编号]' ");
				text = stringBuilder.ToString();
				text = text.Replace("[单据编号]", Billno);
				arrayList.Add(text);
			}
			OperationType = "YBRomens深圳市医保-预结算信息转换结算";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDCOMBALANCE SET DATATYPE='结算',NOTES3='转换后数据' WHERE BILLNO='[单据编号]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			LogHelper.WriteLog(FName, "开始处理");
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 转结算数据还原(string Billno)
	{
		FName = "转结算数据还原";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-预结算数据参保地删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMedGDS_PreExp SET CLR_OPTINS='',CLR_WAY='' WHERE BILLNO='[单据编号]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			OperationType = "YBRomens深圳市医保-预结算信息插入删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete YBMedGDS_Exp WHERE BILLNO='[单据编号]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			OperationType = "YBRomens深圳市医保-预结算明细信息插入删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete YBMedGDS_ExpMX WHERE BILLNO='[单据编号]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			OperationType = "YBRomens深圳市医保-预结算基金信息插入删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete YBMedGDS_ExpFund WHERE BILLNO='[单据编号]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			OperationType = "YBRomens深圳市医保-预结算信息转结算删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDCOMBALANCE SET DATATYPE='预结算', NOTES3 = '' WHERE BILLNO='[单据编号]' ");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 日结处理(string 开始日期, string 结束日期, string 门店编号)
	{
		FName = "日结处理";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-日结处理";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMEDGDS_ACCTZE set STMT_RSLT='0' where TO_DATE(BILLDATE,'YYYY-MM-DD')  between '[开始日期]' and '[结束日期]'  and SUBBH='[门店编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[开始日期]", 开始日期);
			text = text.Replace("[结束日期]", 结束日期);
			text = text.Replace("[门店编号]", 门店编号);
			arrayList.Add(text);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 退费回滚(string Billno)
	{
		FName = "退费回滚";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-退费回滚";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From POSRetailReceive Where BillGuid =(Select Guid From POSSellOut Where OriginalNo='[单据编号]')");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From POSSellOutDetail Where SellOutGuid=(Select Guid From POSSellOut Where OriginalNo='[单据编号]')");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From POSSellOut Where OriginalNo='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 查询原单结算信息(string Billno)
	{
		FName = "查询原单结算信息";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = new DataSet();
			OperationType = "YBRomens深圳市医保-结算异常数据查询-正式";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT setl_id 结算ID,");
				stringBuilder.AppendLine("mdtrt_id 就诊ID,psn_no 人员编号  FROM YBMedGDS_Exp WHERE BILLNO='[流水号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT setl_id 结算ID,");
				stringBuilder.AppendLine("mdtrt_id 就诊ID,psn_no 人员编号  FROM YBMedGDS_Exp WHERE BILLNO='[流水号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[流水号]", Billno);
			dataSet = objAccesser.GetDataSet(text);
			dataSet.Tables[0].TableName = "返回信息";
			dsReturn = new DataSet();
			dsReturn.Tables.Add(dataSet.Tables[0].Copy());
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 结算异常数据查询(string 起始日期, string 结束日期)
	{
		FName = "结算异常数据查询";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = new DataSet();
			OperationType = "YBRomens深圳市医保-结算异常数据查询-正式";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT SubBH 门店编号,BillNo 单据编号,BillType 单据类型,BillDate 单据日期,InfoCode 交易编号,InfoName 交易名称,MsgID 消息号ID,setl_id 结算ID,");
				stringBuilder.AppendLine("mdtrt_id 就诊ID,psn_no 人员编号,psn_name 人员姓名,InputInfo 入参串,OutputInfo 出参串,BillFlag 单据状态,ExpFlag 异常处理标志,ExpGuid 异常处理人,");
				stringBuilder.AppendLine("ExpDate 异常处理日期 FROM YBMedGDS_ExpStatus WHERE Convert(varchar(10),BillDate,126) Between '[开始日期]' and '[结束日期]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT SubBH 门店编号,BillNo 单据编号,BillType 单据类型,BillDate 单据日期,InfoCode 交易编号,InfoName 交易名称,MsgID 消息号ID,setl_id 结算ID,");
				stringBuilder.AppendLine("mdtrt_id 就诊ID,psn_no 人员编号,psn_name 人员姓名,InputInfo 入参串,OutputInfo 出参串,BillFlag 单据状态,ExpFlag 异常处理标志,ExpGuid 异常处理人,");
				stringBuilder.AppendLine("ExpDate 异常处理日期 FROM YBMedGDS_ExpStatus WHERE BillDate Between '[开始日期]' and '[结束日期]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[开始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dataSet = objAccesser.GetDataSet(text);
			dataSet.Tables[0].TableName = "返回信息";
			dsReturn = new DataSet();
			dsReturn.Tables.Add(dataSet.Tables[0].Copy());
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 退费数据保存(string Billno)
	{
		FName = "退费数据保存";
		try
		{
			LogHelper.WriteLog(FName, "开始");
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-退费数据插入";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("INSERT INTO YBMedGDS_Exp(SubBH,BillNo,BillType,setl_id,mdtrt_id,psn_no,psn_name,psn_cert_type,");
			stringBuilder.AppendLine("certno,gend,naty,brdy,age,insutype,psn_type,cvlserv_flag,");
			stringBuilder.AppendLine("setl_time,mdtrt_cert_type,med_type,medfee_sumamt,fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,inscp_scp_amt,");
			stringBuilder.AppendLine("act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,hifes_pay,hifmi_pay,hifob_pay,maf_pay,");
			stringBuilder.AppendLine("oth_pay,fund_pay_sumamt,psn_part_amt,acct_pay,psn_cash_pay,balc,acct_mulaid_pay,medins_setl_id,");
			stringBuilder.AppendLine("clr_optins,clr_way,clr_type)");
			stringBuilder.AppendLine("SELECT SubBH,BillNo,'7',setl_id,mdtrt_id,psn_no,psn_name,psn_cert_type,");
			stringBuilder.AppendLine("certno,gend,naty,brdy,age,insutype,psn_type,cvlserv_flag,");
			stringBuilder.AppendLine("setl_time,mdtrt_cert_type,med_type,medfee_sumamt*-1,fulamt_ownpay_amt*-1,overlmt_selfpay*-1,preselfpay_amt*-1,inscp_scp_amt*-1,");
			stringBuilder.AppendLine("act_pay_dedc,hifp_pay*-1,pool_prop_selfpay*-1,cvlserv_pay*-1,hifes_pay*-1,hifmi_pay*-1,hifob_pay*-1,maf_pay*-1,");
			stringBuilder.AppendLine("oth_pay*-1,fund_pay_sumamt*-1,psn_part_amt*-1,acct_pay*-1,psn_cash_pay*-1,balc,acct_mulaid_pay*-1,medins_setl_id,");
			stringBuilder.AppendLine("'320199','1',clr_type FROM YBMedGDS_Exp WHERE BILLNO='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			OperationType = "YBRomens广东省医保-退费数据明细插入";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("INSERT INTO YBMedGDS_ExpMX(SubBH,BillNo,BillType,feedetl_sn,det_item_fee_sumamt,cnt,pric,pric_uplmt_amt,");
			stringBuilder.AppendLine("selfpay_prop,fulamt_ownpay_amt,overlmt_amt,preselfpay_amt,inscp_scp_amt,chrgitm_lv,med_chrgitm_type,bas_medn_flag,");
			stringBuilder.AppendLine("hi_nego_drug_flag,chld_medc_flag,list_sp_item_flag,drt_reim_flag,memo) ");
			stringBuilder.AppendLine("SELECT SubBH,BillNo,'7',feedetl_sn,det_item_fee_sumamt*-1,cnt*-1,pric,pric_uplmt_amt,selfpay_prop,");
			stringBuilder.AppendLine("fulamt_ownpay_amt*-1,overlmt_amt,preselfpay_amt,inscp_scp_amt,chrgitm_lv,med_chrgitm_type,bas_medn_flag,hi_nego_drug_flag,");
			stringBuilder.AppendLine("chld_medc_flag,list_sp_item_flag,drt_reim_flag,memo FROM YBMedGDS_ExpMX");
			stringBuilder.AppendLine("WHERE BILLNO='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			OperationType = "YBRomens广东省医保-退费数据基金插入";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("INSERT INTO YBMedGDS_ExpFund(SubBH,BillNo,BillType,fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,");
			stringBuilder.AppendLine("setl_proc_info) ");
			stringBuilder.AppendLine("SELECT SubBH,BillNo,'7',fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt*-1,fund_pay_type_name,");
			stringBuilder.AppendLine("setl_proc_info FROM YBMedGDS_ExpFund  WHERE BILLNO='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			LogHelper.WriteLog(FName, "开始处理");
			OperationType = "YBRomens广东省医保-退费数据调整";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDCOMBALANCE SET LSH='[单据编号]'||'TH',billdate='[单据日期]' WHERE BILLNO='[单据编号]' and billtype='7'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			text = text.Replace("[单据日期]", DateTime.Now.ToString("yy-M月 -dd"));
			arrayList.Add(text);
			LogHelper.WriteLog(FName, "开始处理");
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 冲正单据屏蔽(string Billno)
	{
		FName = "冲正单据屏蔽";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-异常冲正单据屏蔽";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDCOMBALANCE SET DATATYPE='门店异常冲正' WHERE BILLNO='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 冲正单据还原(string Billno)
	{
		FName = "冲正单据还原";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens深圳市医保-异常冲正单据还原";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDCOMBALANCE SET DATATYPE='结算' WHERE BILLNO='[单据编号]'");
			text = stringBuilder.ToString();
			text = text.Replace("[单据编号]", Billno);
			arrayList.Add(text);
			if (!DBUtils.ExecMsql(objAccesser, OperationType, arrayList))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 目前结算信息查询(string Billno)
	{
		FName = "目前结算信息查询";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			OperationType = "YBRomens深圳市医保-目前结算信息查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT * FROM YBMEDGDS_EXP WHERE BILLNO='[单据编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT * FROM YBMEDGDS_EXP WHERE BILLNO='[单据编号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[单据编号]", Billno);
			dataSet = objAccesser.GetDataSet(text);
			dataSet.Tables[0].TableName = "查询信息";
			dsReturn = new DataSet();
			dsReturn.Tables.Add(dataSet.Tables[0].Copy());
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201_日期范围(string SubBH, string BeginDate, string EndDate)
	{
		FName = "总额对账3201_日期范围";
		try
		{
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens深圳市医保-总额对账3201_日期范围";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.SUBBH AS 门店编号,B.INSUTYPE AS 险种,t0.Name as 险种名称, B.CLR_TYPE AS 清算类别,t1.Name as 清算类别名称, B.CLR_OPTINS AS 结算经办机构,'[起始日期]' AS 对账开始日期,'[结束日期]' AS 对账结束日期,");
				stringBuilder.AppendLine("Sum(isnull(B.MEDFEE_SUMAMT,0)) AS 医疗费总额,Sum(isnull(B.FUND_PAY_SUMAMT,0)) AS 基金支付总额,SUM(isnull(B.ACCT_PAY,0)) AS 个人账户支付金额,Sum(isnull(B.PSN_CASH_PAY,0)) AS 现金支付金额,");
				stringBuilder.AppendLine("Count(*)  AS 定点医药机构结算笔数,0   AS 对账结果,''  AS 对账结果说明");
				stringBuilder.AppendLine("From YBMedComBalance A Inner Join YBMedGDS_Exp  B On A.SubBH=B.SubBH and A.BillNo=B.BillNo and A.BillType=B.BillType");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t0 on t0.YBCode='YBKGDSSZ' and t0.DataType='INSUTYPE' and t0.Code=B.INSUTYPE");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t1 on t1.YBCode='YBKGDSSZ' and t1.DataType='CLR_TYPE' and t1.Code=B.CLR_TYPE");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillDate Between '[起始日期]' and '[结束日期]' and A.DataType='结算'");
				stringBuilder.AppendLine("Group By A.SubBH,B.INSUTYPE,B.CLR_TYPE,B.CLR_OPTINS,t0.Name,t1.Name");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("--NOT IN (9903,9901,99972,99970)");
				stringBuilder.AppendLine("Select A.SUBBH AS 门店编号,B.INSUTYPE AS 险种,t0.Name as 险种名称, B.CLR_TYPE AS 清算类别,t1.Name as 清算类别名称, B.CLR_OPTINS AS ");
				stringBuilder.AppendLine("结算经办机构,'[起始日期]' AS 对账开始日期,'[结束日期]' AS 对账结束日期,");
				stringBuilder.AppendLine("Sum(nvl(B.MEDFEE_SUMAMT,0)) AS 医疗费总额,Sum(nvl(B.FUND_PAY_SUMAMT,0)) AS 基金支付总额,SUM(nvl(B.ACCT_PAY,0)+nvl(B.acct_mulaid_pay,0)) AS 个人账户支付金额,Sum(nvl(B.PSN_CASH_PAY,0)) AS 现金支付金额,");
				stringBuilder.AppendLine("Count(*)  AS 定点医药机构结算笔数,0   AS 对账结果,''  AS 对账结果说明");
				stringBuilder.AppendLine("From YBMedComBalance A Inner Join YBMedGDS_Exp  B On A.SubBH=B.SubBH and A.BillNo=B.BillNo and A.BillType=B.BillType");
				stringBuilder.AppendLine("--Inner join YBMedSubExpCol D on D.SubBH=A.SubBH and D.YBCode='YBKGDSSZ' and D.ExpCol='GDSSZ-mdtrtarea_admvs'");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t0 on t0.YBCode='YBKGDSSZ' and t0.DataType='INSUTYPE' and t0.Code=B.INSUTYPE");
				stringBuilder.AppendLine("Left Join YBMedComDataItem t1 on t1.YBCode='YBKGDSSZ' and t1.DataType='CLR_TYPE' and t1.Code=B.CLR_TYPE");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and to_char(A.BillDate,'yyyy-MM-dd') Between '[起始日期]' and '[结束日期]' and A.DataType='结算'");
				stringBuilder.AppendLine("Group By A.SubBH,B.INSUTYPE,B.CLR_TYPE, B.CLR_OPTINS,t0.Name,t1.Name");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201表体明细_日期范围(string SubBH, string BeginDate, string EndDate, string 险种, string 清算类别, string 清算方式, string 结算经办机构)
	{
		FName = "总额对账3201表体明细_日期范围";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens深圳市医保-明细-日期范围";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				if (objSystemProfile.ListKey["YBMedG3ERPVersion"] == "0")
				{
					stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
					stringBuilder.AppendLine("Case When isnull(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
					stringBuilder.AppendLine("Case When isnull(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
					stringBuilder.AppendLine("case when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算' and isnull(B.ExpFlag,'0')<>'9' Then '已结算未记账'   ");
					stringBuilder.AppendLine("    when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算'  and isnull(B.ExpFlag,'0')='9'  Then '已结算未记账【撤单不要记账】'   ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='结算' Then '已结算已记账'  ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='预结算' Then '预结算未记账'  ");
					stringBuilder.AppendLine("Else isnull(B.DataType,' ') End  as ERP单据状态,");
					stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
					stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN isnull(B.BILLTYPE,' ')='5' THEN '销售' WHEN isnull(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
					stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,isnull(T3.NAME,C.INSUTYPE) AS 险种类型,");
					stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,isnull(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,isnull(T5.NAME,C.MED_TYPE) AS 医疗类别,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0) 记账总额,isnull(D.AMOUNTTAX,0) AS POS总额,isnull(T0.JSHJ,0)-isnull(D.AMOUNTTAX,0) AS ERP总额差异,");
					stringBuilder.AppendLine("isnull(B.FEEAMT,0) AS 接口总额,isnull(C.MEDFEE_SUMAMT,0) AS 结算总额,isnull(B.FEEAMT,0)-isnull(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
					stringBuilder.AppendLine("isnull(B.INSACCAMT,0) AS 接口YBK,isnull(E.FKJE,0) AS ERPYBK,  isnull(B.INSACCAMT,0) -isnull(E.FKJE,0) AS 接口与ERP收款YBK差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0) AS JSYBK, isnull(B.INSACCAMT,0)- (isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
					stringBuilder.AppendLine("isnull(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,isnull(C.PSN_CASH_PAY,0) 结算现金,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0) 接口现金, isnull(T0.JSHJ,0)-isnull(E.FKJE,0) ERP现金,(isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0))-(isnull(T0.JSHJ,0)-isnull(E.FKJE,0)) 接口与ERP现金差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0) AS 医疗费总额,isnull(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,isnull(C.ACCT_PAY,0) AS 个人账户支付金额,");
					stringBuilder.AppendLine("CASE WHEN isnull(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
					stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
					stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
					stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
					stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
					stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
					stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
					stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
					stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
					stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
					stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
					stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
					stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
					stringBuilder.AppendLine("           LEFT JOIN DFKFS E ON  E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
					stringBuilder.AppendLine("LEFT JOIN ( SELECT LSH,SUM(JSHJ) AS JSHJ FROM   ");
					stringBuilder.AppendLine("FHDZK  WHERE  KDRQ Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("GROUP BY LSH) T0 ON  T0.LSH=B.LSH     ");
					stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
					stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
					stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("AND B.DATATYPE='结算' and C.INSUTYPE='[险种]'    and   C.CLR_TYPE='[清算类别]' ");
					stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
				}
				else
				{
					stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
					stringBuilder.AppendLine("Case When isnull(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
					stringBuilder.AppendLine("Case When isnull(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
					stringBuilder.AppendLine("case when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算' and isnull(B.ExpFlag,'0')<>'9' Then '已结算未记账'   ");
					stringBuilder.AppendLine("    when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算'  and isnull(B.ExpFlag,'0')='9'  Then '已结算未记账【撤单不要记账】'   ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='结算' Then '已结算已记账'  ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='预结算' Then '预结算未记账'  ");
					stringBuilder.AppendLine("Else isnull(B.DataType,' ') End  as ERP单据状态,");
					stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
					stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN isnull(B.BILLTYPE,' ')='5' THEN '销售' WHEN isnull(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
					stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,isnull(T3.NAME,C.INSUTYPE) AS 险种类型,");
					stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,isnull(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,isnull(T5.NAME,C.MED_TYPE) AS 医疗类别,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0) 记账总额,isnull(D.AMOUNTTAX,0) AS POS总额,isnull(T0.JSHJ,0)-isnull(D.AMOUNTTAX,0) AS ERP总额差异,");
					stringBuilder.AppendLine("isnull(B.FEEAMT,0) AS 接口总额,isnull(C.MEDFEE_SUMAMT,0) AS 结算总额,isnull(B.FEEAMT,0)-isnull(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
					stringBuilder.AppendLine("isnull(B.INSACCAMT,0) AS 接口YBK,isnull(E.FKJE,0) AS ERPYBK,  isnull(B.INSACCAMT,0) -isnull(E.FKJE,0) AS 接口与ERP收款YBK差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0) AS JSYBK, isnull(B.INSACCAMT,0)- (isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
					stringBuilder.AppendLine("isnull(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,isnull(C.PSN_CASH_PAY,0) 结算现金,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0) 接口现金, isnull(T0.JSHJ,0)-isnull(E.FKJE,0) ERP现金,(isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0))-(isnull(T0.JSHJ,0)-isnull(E.FKJE,0)) 接口与ERP现金差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0) AS 医疗费总额,isnull(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,isnull(C.ACCT_PAY,0) AS 个人账户支付金额,");
					stringBuilder.AppendLine("CASE WHEN isnull(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
					stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
					stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
					stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
					stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
					stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
					stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
					stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
					stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
					stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
					stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
					stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE  Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
					stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
					stringBuilder.AppendLine("           LEFT JOIN SUBDFKFS E ON E.SUBBH=B.SUBBH AND E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
					stringBuilder.AppendLine("LEFT JOIN ( SELECT SUBBH,LSH,SUM(JSHJ) AS JSHJ FROM   ");
					stringBuilder.AppendLine("SUBFHD  WHERE SUBBH='[门店编号]' AND KDRQ Between '[起始日期]' and '[结束日期]' ");
					stringBuilder.AppendLine("GROUP BY SUBBH,LSH) T0 ON T0.SUBBH=B.SUBBH AND T0.LSH=B.LSH     ");
					stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
					stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
					stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE Between '[起始日期]' and '[结束日期]' ");
					stringBuilder.AppendLine(" AND B.DATATYPE='结算' and C.INSUTYPE='[险种]'    and   C.CLR_TYPE='[清算类别]' ");
					stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
				}
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
				stringBuilder.AppendLine("Case When nvl(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
				stringBuilder.AppendLine("Case When nvl(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
				stringBuilder.AppendLine("case when nvl(t0.LsH,' ')=' ' and  nvl(B.DataType,' ')='结算' and nvl(B.ExpFlag,'0')<>'9' Then '已结算未记账'   ");
				stringBuilder.AppendLine("    when nvl(t0.LsH,' ')=' ' and  nvl(B.DataType,' ')='结算'  and nvl(B.ExpFlag,'0')='9'  Then '已结算未记账【撤单不要记账】'   ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='结算' Then '已结算已记账'  ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='预结算' Then '预结算未记账'  ");
				stringBuilder.AppendLine("Else nvl(B.DataType,' ') End  as ERP单据状态,");
				stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
				stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN nvl(B.BILLTYPE,' ')='5' THEN '销售' WHEN nvl(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
				stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,nvl(T3.NAME,C.INSUTYPE) AS 险种类型,");
				stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,nvl(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,nvl(T5.NAME,C.MED_TYPE) AS 医疗类别,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0) 记账总额,nvl(D.AMOUNTTAX,0) AS POS总额,nvl(T0.JSHJ,0)-nvl(D.AMOUNTTAX,0) AS ERP总额差异,");
				stringBuilder.AppendLine("nvl(B.FEEAMT,0) AS 接口总额,nvl(C.MEDFEE_SUMAMT,0) AS 结算总额,nvl(B.FEEAMT,0)-nvl(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
				stringBuilder.AppendLine("nvl(B.INSACCAMT,0) AS 接口YBK,nvl(E.FKJE,0) AS ERPYBK,  nvl(B.INSACCAMT,0) -nvl(E.FKJE,0) AS 接口与ERP收款YBK差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0) AS JSYBK, nvl(B.INSACCAMT,0)- (nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
				stringBuilder.AppendLine("nvl(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,nvl(C.PSN_CASH_PAY,0) 结算现金,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0) 接口现金, nvl(T0.JSHJ,0)-nvl(E.FKJE,0) ERP现金,(nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0))-(nvl(T0.JSHJ,0)-nvl(E.FKJE,0)) 接口与ERP现金差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0) AS 医疗费总额,nvl(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,nvl(C.ACCT_PAY,0) AS 个人账户支付金额,nvl(C.ACCT_PAY,0) AS 个人账户支出,");
				stringBuilder.AppendLine("CASE WHEN nvl(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
				stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
				stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
				stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
				stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
				stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
				stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
				stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
				stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
				stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
				stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND TO_CHAR(A.BILLDATE,'yyyy-MM-dd')  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
				stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
				stringBuilder.AppendLine("           LEFT JOIN SUBDFKFS E ON E.SUBBH=B.SUBBH AND E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("LEFT JOIN ( SELECT SUBBH,LSH,SUM(JSHJ) AS JSHJ FROM   ");
				stringBuilder.AppendLine("SUBFHD  WHERE SUBBH='[门店编号]' AND KDRQ Between to_date('[起始日期]','yyyy-MM-dd') and to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("GROUP BY SUBBH,LSH) T0 ON T0.SUBBH=B.SUBBH AND T0.LSH=B.LSH     ");
				stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
				stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
				stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND TO_CHAR(B.BILLDATE,'yyyy-MM-dd') Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine(" AND B.DATATYPE='结算' and C.INSUTYPE='[险种]'    and   C.CLR_TYPE='[清算类别]' --and nvl(B.ExpFlag,'0')<>'9'");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			text = text.Replace("[险种]", 险种);
			text = text.Replace("[清算类别]", 清算类别);
			text = text.Replace("[清算方式]", 清算方式);
			text = text.Replace("[结算经办机构]", 结算经办机构);
			text = text.Replace("[清算经办机构]", 结算经办机构);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 总额对账3201全表体明细_日期范围(string SubBH, string BeginDate, string EndDate)
	{
		FName = "总额对账3201全表体明细_日期范围";
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens深圳市医保-总额对账3201全表体明细_日期范围";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				if (objSystemProfile.ListKey["YBMedG3ERPVersion"] == "0")
				{
					stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
					stringBuilder.AppendLine("Case When isnull(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
					stringBuilder.AppendLine("Case When isnull(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
					stringBuilder.AppendLine("case when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算' and isnull(B.ExpFlag,'0')<>'9' Then '已结算未记账'   ");
					stringBuilder.AppendLine("    when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算'  and isnull(B.ExpFlag,'0')='9'  Then '已结算未记账【撤单不要记账】'   ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='结算' Then '已结算已记账'  ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='预结算' Then '预结算未记账'  ");
					stringBuilder.AppendLine("Else isnull(B.DataType,' ') End  as ERP单据状态,");
					stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
					stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN isnull(B.BILLTYPE,' ')='5' THEN '销售' WHEN isnull(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
					stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,isnull(T3.NAME,C.INSUTYPE) AS 险种类型,");
					stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,isnull(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,isnull(T5.NAME,C.MED_TYPE) AS 医疗类别,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0) 记账总额,isnull(D.AMOUNTTAX,0) AS POS总额,isnull(T0.JSHJ,0)-isnull(D.AMOUNTTAX,0) AS ERP总额差异,");
					stringBuilder.AppendLine("isnull(B.FEEAMT,0) AS 接口总额,isnull(C.MEDFEE_SUMAMT,0) AS 结算总额,isnull(B.FEEAMT,0)-isnull(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
					stringBuilder.AppendLine("isnull(B.INSACCAMT,0) AS 接口YBK,isnull(E.FKJE,0) AS ERPYBK,  isnull(B.INSACCAMT,0) -isnull(E.FKJE,0) AS 接口与ERP收款YBK差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0) AS JSYBK, isnull(B.INSACCAMT,0)- (isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
					stringBuilder.AppendLine("isnull(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,isnull(C.PSN_CASH_PAY,0) 结算现金,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0) 接口现金, isnull(T0.JSHJ,0)-isnull(E.FKJE,0) ERP现金,(isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0))-(isnull(T0.JSHJ,0)-isnull(E.FKJE,0)) 接口与ERP现金差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0) AS 医疗费总额,isnull(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,isnull(C.ACCT_PAY,0) AS 个人账户支付金额,");
					stringBuilder.AppendLine("CASE WHEN isnull(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
					stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
					stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
					stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
					stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
					stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
					stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
					stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
					stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
					stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
					stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
					stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
					stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
					stringBuilder.AppendLine("           LEFT JOIN DFKFS E ON  E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
					stringBuilder.AppendLine("LEFT JOIN ( SELECT LSH,SUM(JSHJ) AS JSHJ FROM   ");
					stringBuilder.AppendLine("FHDZK  WHERE  KDRQ Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("GROUP BY LSH) T0 ON  T0.LSH=B.LSH     ");
					stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
					stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
					stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("AND B.DATATYPE='结算' --and C.INSUTYPE='[险种]'    and   C.CLR_TYPE='[清算类别]' ");
					stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
				}
				else
				{
					stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
					stringBuilder.AppendLine("Case When isnull(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
					stringBuilder.AppendLine("Case When isnull(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
					stringBuilder.AppendLine("case when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算' and isnull(B.ExpFlag,'0')<>'9' Then '已结算未记账'   ");
					stringBuilder.AppendLine("    when isnull(t0.LsH,' ')=' ' and  isnull(B.DataType,' ')='结算'  and isnull(B.ExpFlag,'0')='9'  Then '已结算未记账【撤单不要记账】'   ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='结算' Then '已结算已记账'  ");
					stringBuilder.AppendLine("when isnull(t0.LsH,' ')<>' ' and  isnull(B.DataType,' ')='预结算' Then '预结算未记账'  ");
					stringBuilder.AppendLine("Else isnull(B.DataType,' ') End  as ERP单据状态,");
					stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
					stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN isnull(B.BILLTYPE,' ')='5' THEN '销售' WHEN isnull(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
					stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,isnull(T3.NAME,C.INSUTYPE) AS 险种类型,");
					stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,isnull(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,isnull(T5.NAME,C.MED_TYPE) AS 医疗类别,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0) 记账总额,isnull(D.AMOUNTTAX,0) AS POS总额,isnull(T0.JSHJ,0)-isnull(D.AMOUNTTAX,0) AS ERP总额差异,");
					stringBuilder.AppendLine("isnull(B.FEEAMT,0) AS 接口总额,isnull(C.MEDFEE_SUMAMT,0) AS 结算总额,isnull(B.FEEAMT,0)-isnull(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
					stringBuilder.AppendLine("isnull(B.INSACCAMT,0) AS 接口YBK,isnull(E.FKJE,0) AS ERPYBK,  isnull(B.INSACCAMT,0) -isnull(E.FKJE,0) AS 接口与ERP收款YBK差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0) AS JSYBK, isnull(B.INSACCAMT,0)- (isnull(C.MEDFEE_SUMAMT,0)-isnull(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
					stringBuilder.AppendLine("isnull(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,isnull(C.PSN_CASH_PAY,0) 结算现金,");
					stringBuilder.AppendLine("isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0) 接口现金, isnull(T0.JSHJ,0)-isnull(E.FKJE,0) ERP现金,(isnull(T0.JSHJ,0)-isnull(B.INSACCAMT,0))-(isnull(T0.JSHJ,0)-isnull(E.FKJE,0)) 接口与ERP现金差异,");
					stringBuilder.AppendLine("isnull(C.MEDFEE_SUMAMT,0) AS 医疗费总额,isnull(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,isnull(C.ACCT_PAY,0) AS 个人账户支付金额,");
					stringBuilder.AppendLine("CASE WHEN isnull(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
					stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
					stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
					stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
					stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
					stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
					stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
					stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
					stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
					stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
					stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
					stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE  Between '[起始日期]' and '[结束日期]'");
					stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
					stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
					stringBuilder.AppendLine("           LEFT JOIN SUBDFKFS E ON E.SUBBH=B.SUBBH AND E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
					stringBuilder.AppendLine("LEFT JOIN ( SELECT SUBBH,LSH,SUM(JSHJ) AS JSHJ FROM   ");
					stringBuilder.AppendLine("SUBFHD  WHERE SUBBH='[门店编号]' AND KDRQ Between '[起始日期]' and '[结束日期]' ");
					stringBuilder.AppendLine("GROUP BY SUBBH,LSH) T0 ON T0.SUBBH=B.SUBBH AND T0.LSH=B.LSH     ");
					stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
					stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
					stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
					stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE Between '[起始日期]' and '[结束日期]' ");
					stringBuilder.AppendLine(" AND B.DATATYPE='结算' --and C.INSUTYPE='[险种]'    and   C.CLR_TYPE='[清算类别]' ");
					stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
				}
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.SUBBH,B.BILLNO,B.BILLTYPE,  ");
				stringBuilder.AppendLine("Case When nvl(B.BillType,' ')='5' Then '销售' Else '销售退回' End 单据类型,");
				stringBuilder.AppendLine("Case When nvl(B.DataType,' ')='结算' Then '结算' Else '预结算' End 接口单据状态,  ");
				stringBuilder.AppendLine("case when nvl(t0.LsH,' ')=' ' and  nvl(B.DataType,' ')='结算' and nvl(B.ExpFlag,'0')<>'9' Then '已结算未记账'   ");
				stringBuilder.AppendLine("    when nvl(t0.LsH,' ')=' ' and  nvl(B.DataType,' ')='结算'  and nvl(B.ExpFlag,'0')='9'  Then '已结算未记账【撤单不要记账】'   ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='结算' Then '已结算已记账'  ");
				stringBuilder.AppendLine("when nvl(t0.LsH,' ')<>' ' and  nvl(B.DataType,' ')='预结算' Then '预结算未记账'  ");
				stringBuilder.AppendLine("Else nvl(B.DataType,' ') End  as ERP单据状态,");
				stringBuilder.AppendLine("B.CHECKFLAG 总额对账标志, B.CHECKMXFLAG 明细对账标志,B.UPLOADFLAG 基金上传标志,");
				stringBuilder.AppendLine("B.LSH AS 流水号,B.BILLDATE AS 单据日期,CASE WHEN nvl(B.BILLTYPE,' ')='5' THEN '销售' WHEN nvl(B.BILLTYPE,' ')='7' THEN '销售退回' ELSE '其它' END  AS 单据类型名称, ");
				stringBuilder.AppendLine("C.SETL_ID AS 结算ID,C.MDTRT_ID AS 就诊ID,C.PSN_NO AS 人员编号,C.PSN_NAME AS 人员姓名,C.CERTNO AS 证件号码,nvl(T3.NAME,C.INSUTYPE) AS 险种类型,");
				stringBuilder.AppendLine("C.SETL_TIME AS 结算时间,nvl(T4.NAME,C.MDTRT_CERT_TYPE) AS 就诊凭证类型,nvl(T5.NAME,C.MED_TYPE) AS 医疗类别,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0) 记账总额,nvl(D.AMOUNTTAX,0) AS POS总额,nvl(T0.JSHJ,0)-nvl(D.AMOUNTTAX,0) AS ERP总额差异,");
				stringBuilder.AppendLine("nvl(B.FEEAMT,0) AS 接口总额,nvl(C.MEDFEE_SUMAMT,0) AS 结算总额,nvl(B.FEEAMT,0)-nvl(C.MEDFEE_SUMAMT,0)  接口总额与结算总额差异,");
				stringBuilder.AppendLine("nvl(B.INSACCAMT,0) AS 接口YBK,nvl(E.FKJE,0) AS ERPYBK,  nvl(B.INSACCAMT,0) -nvl(E.FKJE,0) AS 接口与ERP收款YBK差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0) AS JSYBK, nvl(B.INSACCAMT,0)- (nvl(C.MEDFEE_SUMAMT,0)-nvl(C.PSN_CASH_PAY,0)) AS 接口与中心YBK差异,");
				stringBuilder.AppendLine("nvl(C.FUND_PAY_SUMAMT,0) 结算基金总额,  C.ACCT_PAY AS 结算个人账户总额,nvl(C.PSN_CASH_PAY,0) 结算现金,");
				stringBuilder.AppendLine("nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0) 接口现金, nvl(T0.JSHJ,0)-nvl(E.FKJE,0) ERP现金,(nvl(T0.JSHJ,0)-nvl(B.INSACCAMT,0))-(nvl(T0.JSHJ,0)-nvl(E.FKJE,0)) 接口与ERP现金差异,");
				stringBuilder.AppendLine("nvl(C.MEDFEE_SUMAMT,0) AS 医疗费总额,nvl(C.FUND_PAY_SUMAMT,0) AS 基金支付总额,nvl(C.ACCT_PAY,0) AS 个人账户支付金额,nvl(C.ACCT_PAY,0) AS 个人账户支出,");
				stringBuilder.AppendLine("CASE WHEN nvl(B.BILLTYPE,'100')='7' THEN '1' ELSE '0' END 退费结算标志,");
				stringBuilder.AppendLine("FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
				stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,");
				stringBuilder.AppendLine("POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,");
				stringBuilder.AppendLine("HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
				stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,PSN_PART_AMT AS 个人负担总金额,");
				stringBuilder.AppendLine("PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
				stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
				stringBuilder.AppendLine("FROM  YBMEDCOMBALANCE B INNER JOIN YBMEDGDS_EXP C ON C.SUBBH=B.SUBBH AND C.BILLNO=B.BILLNO AND C.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("LEFT JOIN (SELECT A.GUID, A.BRANCHGUID AS SUBBH,A.BILLNO,A.BILLTYPE,SUM(B.AMOUNTTAX) AS AMOUNTTAX");
				stringBuilder.AppendLine("           FROM POSSELLOUT A INNER JOIN POSSELLOUTDETAIL B ON A.GUID=B.SELLOUTGUID ");
				stringBuilder.AppendLine("           WHERE A.BRANCHGUID='[门店编号]' AND A.BILLDATE Between to_date('[起始日期]','yyyy-MM-dd') and to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("           GROUP BY A.GUID, A.BRANCHGUID,A.BILLNO,A.BILLTYPE");
				stringBuilder.AppendLine("           ) D ON B.SUBBH=D.SUBBH AND D.BILLNO=B.LSH");
				stringBuilder.AppendLine("           LEFT JOIN SUBDFKFS E ON E.SUBBH=B.SUBBH AND E.XHLSH=B.LSH AND UPPER(E.FKFSID)='YBK'");
				stringBuilder.AppendLine("LEFT JOIN ( SELECT SUBBH,LSH,SUM(JSHJ) AS JSHJ FROM   ");
				stringBuilder.AppendLine("SUBFHD  WHERE SUBBH='[门店编号]' AND KDRQ Between to_date('[起始日期]','yyyy-MM-dd') and to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine("GROUP BY SUBBH,LSH) T0 ON T0.SUBBH=B.SUBBH AND T0.LSH=B.LSH     ");
				stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_ICBASEINFO T1 ON B.SUBBH=T1.SUBBH AND B.BILLNO=T1.BILLNO AND B.BILLTYPE=T1.BILLTYPE ");
				stringBuilder.AppendLine("LEFT JOIN ORGANIZATION T2 ON T2.CODE=B.SUBBH");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T3 ON T3.YBCODE='YBKGDSSZ' AND T3.DATATYPE='INSUTYPE' AND C.INSUTYPE=T3.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T4 ON T4.YBCODE='YBKGDSSZ' AND T4.DATATYPE='MDTRT_CERT_TYPE' AND C.MDTRT_CERT_TYPE=T4.CODE");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMDATAITEM T5 ON T4.YBCODE='YBKGDSSZ' AND T5.DATATYPE='MED_TYPE' AND C.MED_TYPE=T5.CODE");
				stringBuilder.AppendLine("WHERE B.YBCODE='YBKGDSSZ' AND  B.SUBBH='[门店编号]'  AND B.BILLDATE Between to_date('[起始日期]','yyyy-MM-dd') and to_date('[结束日期]','yyyy-MM-dd') ");
				stringBuilder.AppendLine(" AND B.DATATYPE='结算' --and C.INSUTYPE='[险种]'    and   C.CLR_TYPE='[清算类别]' and nvl(B.ExpFlag,'0')<>'9'");
				stringBuilder.AppendLine("ORDER BY B.BILLDATE,B.BILLNO");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString().ToUpper());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", SubBH);
			text = text.Replace("[起始日期]", BeginDate);
			text = text.Replace("[结束日期]", EndDate);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_调拨入库_101(string 门店编号, string 起始日期, string 结束日期)
	{
		DataSet dataSet = new DataSet();
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_库存变更_101";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-101^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-101' as 单据类型, '3502-101商品库存变更(调拨入库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'101' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-101商品库存变更(调拨入库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-101' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-101^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1  and isnull(A.Tag,' ')='+' and isnull(A.DJLX,' ')='3' and isnull(A.FType,' ')='3' and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("and 1=2 ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select a0.code as 门店编号, m0.C_YBBH as 医疗目录编码,'101' as 库存变更类型,T1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine(" C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10)) as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("T1.LSJ as 单价,abs(B.Quantity) 当前数量,nvl(T1.SFCF,0) AS 处方药标志,to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-101' as 备注 ,0 as 拆零标志");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and 1=2  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.DJLX,' ')='3' and nvl(A.FType,' ')='3' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_调拨出库_102(string 门店编号, string 起始日期, string 结束日期)
	{
		DataSet dataSet = new DataSet();
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_调拨出库_102";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-102^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-102' as 单据类型, '3502-102商品库存变更(调拨出库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'102' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-102商品库存变更(调拨出库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-102' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-102^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]'  and  A.BillDate  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')='4' and isnull(A.FType,' ')='4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("and 1=2");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select a0.code as 门店编号, m0.C_YBBH as 医疗目录编码,'102' as 库存变更类型,T1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine(" C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10)) as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("T1.LSJ as 单价,abs(B.Quantity) 当前数量,nvl(T1.SFCF,0) AS 处方药标志,to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-102' as 备注 ,0 as 拆零标志");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]'  and 1=2  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.DJLX,' ')='4' and nvl(A.FType,' ')='4'  and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_盘盈_103(string 门店编号, string 起始日期, string 结束日期)
	{
		DataSet dataSet = new DataSet();
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_盘盈_103";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-103^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-103' as 单据类型, '3502-103商品库存变更(盘盈)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'103' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-103商品库存变更(盘盈)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-103' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-103^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1  and isnull(A.Tag,' ')='+' and isnull(A.DJLX,' ')='3' and isnull(A.FType,' ')='3' and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select '103^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum 单据内码,a0.code as 门店编号, m0.C_YBBH as 医疗目录编码,'103' as 库存变更类型,T1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine(" C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10)) as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("T1.LSJ as 单价,abs(B.Quantity) 当前数量,nvl(T1.SFCF,0) AS 处方药标志,to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("'' as 备注 ,0 as 拆零标志");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='103' and t3.BillGuid='103^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]'  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='+'  and nvl(A.DJLX,' ')='3' and nvl(A.FType,' ')='3' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and nvl(t3.UpLoadFlag,'0')='0'");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_盘损_104(string 门店编号, string 起始日期, string 结束日期)
	{
		DataSet dataSet = new DataSet();
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_盘损_104";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-104^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-104' as 单据类型, '3502-104商品库存变更(盘损)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'104' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-104商品库存变更(盘损)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-104' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-104^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')='4' and isnull(A.FType,' ')='4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select '104^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum 单据内码,a0.code as 门店编号, m0.C_YBBH as 医疗目录编码,'104' as 库存变更类型,T1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine(" C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10)) as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("T1.LSJ as 单价,abs(B.Quantity) 当前数量,nvl(T1.SFCF,0) AS 处方药标志,to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-104' as 备注 ,0 as 拆零标志");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='104' and t3.BillGuid='104^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]'  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-'  and nvl(A.DJLX,' ')='4' and nvl(A.FType,' ')='4' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and nvl(t3.UpLoadFlag,'0')='0' ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_销毁_105(string 门店编号, string 起始日期, string 结束日期)
	{
		DataSet dataSet = new DataSet();
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_销毁_105";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-105^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-105' as 单据类型, '3502-105商品库存变更(销毁)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'105' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-105商品库存变更(销毁)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-105' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-105^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')='4' and isnull(A.FType,' ')='4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("and 1=2 ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-105^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-105' as 单据类型, '3502-105商品库存变更(销毁)' as 单据类型名称, A.BillNo as 单据编号,to_char(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'105' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-105商品库存变更(销毁)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-105' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-105^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and 1=2 and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')  ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-' and nvl(A.DJLX,' ')='4' and nvl(A.FType,' ')='4'  and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_其他入库_106(string 门店编号, string 起始日期, string 结束日期)
	{
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_其他入库_106";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-106^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-106' as 单据类型, '3502-106商品库存变更(其他入库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'106' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-106商品库存变更(其他入库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-106' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-106^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='+' and isnull(A.DJLX,' ')<>'3' and isnull(A.FType,' ')<>'3' and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select '106^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum 单据内码, a0.code as 门店编号, m0.C_YBBH as 医疗目录编码,'106' as 库存变更类型,T1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine(" C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10)) as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("T1.LSJ as 单价,abs(B.Quantity) 当前数量,nvl(T1.SFCF,0) AS 处方药标志,to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-106' as 备注 ,0 as 拆零标志");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='106' and t3.BillGuid='106^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]'  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='+'  and nvl(A.DJLX,' ')<>'3' and nvl(A.FType,' ')<>'3' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and nvl(t3.UpLoadFlag,'0')='0' ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_其他出库_107(string 门店编号, string 起始日期, string 结束日期)
	{
		DataSet dataSet = new DataSet();
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-粤医保_其他出库_107";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-107^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-107' as 单据类型, '3502-107商品库存变更(其他出库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'107' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-107商品库存变更(其他出库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-107' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-107^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')<>'4' and isnull(A.FType,' ')<>'4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '107^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum 单据内码,a0.code as 门店编号, m0.C_YBBH as 医疗目录编码,'107' as 库存变更类型,T1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine(" C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10)) as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("T1.LSJ as 单价,abs(B.Quantity) 当前数量,nvl(T1.SFCF,0) AS 处方药标志,to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-107' as 备注 ,0 as 拆零标志");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='107' and t3.BillGuid='107^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]'  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-'  and nvl(A.DJLX,' ')<>'4' and nvl(A.FType,' ')<>'4' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and nvl(t3.UpLoadFlag,'0')='0' ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text = stringBuilder.ToString();
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", 门店编号);
			text = text.Replace("[起始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保_上传数据保存(DataTable DataSource, string 单据类型, string 单据类型名称, string 错误信息)
	{
		FName = "上传记录【单据类型:" + 单据类型 + "】【单据类型名称:" + 单据类型名称 + "】";
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens广东省医保-粤医保上传记录删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_InOutRecord ");
			stringBuilder.AppendLine("Where DataType='[单据类型]' and BillGuid='[单据内码]' and SUBBH='[门店编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据类型]", 单据类型);
			OperationType = "YBRomens广东省医保-粤医保上传记录新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_InOutRecord");
			stringBuilder.AppendLine("(GUID,SUBBH,DATATYPE,DATATYPENAME,BILLGUID,PCLSH,");
			stringBuilder.AppendLine("UPLOADFLAG,UPLOADDATE,UPLOADGUID,ERRORMSG)");
			stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[单据类型]','[单据类型名称]','[单据内码]','[定点医药机构批次流水号]',");
			stringBuilder.AppendLine("'[上传标志]','[上传日期]','[上传人]','[错误信息]')");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[内码]", Guid.NewGuid().ToString());
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据类型]", 单据类型);
			text2 = text2.Replace("[单据类型名称]", 单据类型名称);
			text2 = text2.Replace("[上传标志]", "1");
			text2 = text2.Replace("[上传日期]", DateTime.Now.ToString("yyy-MM-dd"));
			text2 = text2.Replace("[上传人]", objLogInfo.UserName);
			text2 = text2.Replace("[错误信息]", 错误信息);
			if (!DBUtils.LarTabSave("YBRomens广东省医保-粤医保上传记录删除新增", objAccesser, objLogInfo, objSystemProfile, DataSource, text, text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool RX_DLoad(string authRxno, string hiRxno, DataSet RXRecord, Dictionary<string, string> extraList)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "电子处方保存";
		text4 = "YBRomens广东省医保-电子处方下载处方信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMed_RX_Main ");
		stringBuilder.AppendLine("Where hiRxno='[医保处方编号]'");
		hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[医保处方编号]", hiRxno);
		text = text.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		arrayList.Add(text);
		text4 = "YBRomens广东省医保-电子处方下载处方明细删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMed_RX_Detail  ");
		stringBuilder.AppendLine("Where hiRxno='[医保处方编号]'");
		hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[医保处方编号]", hiRxno);
		text = text.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		arrayList.Add(text);
		text4 = "YBRomens广东省医保-电子处方下载就诊信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMed_RX_JZXX ");
		stringBuilder.AppendLine("Where hiRxno='[医保处方编号]'");
		hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[医保处方编号]", hiRxno);
		text = text.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		arrayList.Add(text);
		text4 = "电子处方下载删除";
		if (!objAccesser.ExecArrayList(text4, arrayList))
		{
			ErrorMsg = text4 + "失败：" + objAccesser.ErrorMsg;
			return false;
		}
		arrayList.Clear();
		text4 = "YBRomens广东省医保-电子处方下载处方信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMed_RX_Main ");
		stringBuilder.AppendLine("(authRxno,HIRXNO,RXTRACECODE,FIXMEDINSCODE,FIXMEDINSNAME,PRSCTIME,PRSCDEPTNAME,VALIENDTIME,RXTYPECODE,");
		stringBuilder.AppendLine("RXTYPENAME,LONGRXFLAG,RXFILE,FILESUFFIX)");
		stringBuilder.AppendLine("Values ('[医保处方授权编号]','[医保处方编号]','[处方追溯码]','[定点医疗机构编号]','[定点医疗机构名称]','[开方时间]','[开方科室名称]','[有效截止时间]','[处方类别代码]',");
		stringBuilder.AppendLine("'[处方类别名称]','[长期处方标志]','','[处方文件后缀]')");
		hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
		text2 = hashtable["SelectSQL"].ToString();
		text2 = text2.Replace("[医保处方授权编号]", authRxno);
		text2 = text2.Replace("[医保处方编号]", hiRxno);
		text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		foreach (DataRow row in RXRecord.Tables["处方信息"].Rows)
		{
			text3 = text2;
			text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row);
			arrayList.Add(text3);
		}
		text4 = "YBRomens广东省医保-电子处方下载处方明细新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMed_RX_Detail ");
		stringBuilder.AppendLine("(HIRXNO,MEDLISTCODG,FIXMEDINSHILISTID,HOSPPREPFLAG,RXITEMTYPECODE,RXITEMTYPENAME,TCMDRUGTYPENAME,TCMDRUGTYPECODE,");
		stringBuilder.AppendLine("TCMHERBFOOTE,MEDNTYPECODE,MEDNTYPENAME,MAINMEDCFLAG,URGTFLAG,BASMEDNFLAG,IMPDRUGFLAG,DRUGPRODNAME,");
		stringBuilder.AppendLine("DRUGGENNAME,DRUGDOSFORM,DRUGSPEC,PRDRNAME,MEDCWAYCODG,MEDCWAYDSCR,MEDCBEGNTIME,MEDCENDTIME,");
		stringBuilder.AppendLine("MEDCDAYS,DRUGCNT,DRUGDOSUNT,SINDOSCNT,SINDOSUNT,USEDFRQUCODG,USEDFRQUNAME,DRUGTOTLCNT,");
		stringBuilder.AppendLine("DRUGTOTLCNTEMP,HOSPAPPRFLAG)");
		stringBuilder.AppendLine("Values ('[医保处方编号]','[医疗目录编码]','[定点医药机构目录编号]','[医疗机构制剂标志]','[处方项目分类代码]','[处方项目分类名称]','[中药类别名称]','[中药类别代码]',");
		stringBuilder.AppendLine("'[草药脚注]','[药物类型代码]','[药物类型]','[主要用药标志]','[加急标志]','[基本药物标志]','[是否进口药品]','[药品商品名]',");
		stringBuilder.AppendLine("'[药品通用名]','[药品剂型]','[药品规格]','[生厂厂家]','[用药途径代码]','[用药途径描述]','[用药开始时间]','[用药结束时间]',");
		stringBuilder.AppendLine("'[用药天数]','[药品发药数量]','[药品发药单位]','[单次用量]','[单次剂量单位]','[使用频次编码]','[使用频次名称]','[用药总量]',");
		stringBuilder.AppendLine("'[用药总量单位]','[医院审批标志]')");
		hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
		text2 = hashtable["SelectSQL"].ToString();
		text2 = text2.Replace("[医保处方授权编号]", authRxno);
		text2 = text2.Replace("[医保处方编号]", hiRxno);
		text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		foreach (DataRow row2 in RXRecord.Tables["处方明细"].Rows)
		{
			text3 = text2;
			text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row2);
			arrayList.Add(text3);
		}
		text4 = "YBRomens广东省医保-电子处方下载就诊信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMed_RX_JZXX ");
		stringBuilder.AppendLine("(HIRXNO,MEDTYPE,OTPIPTFLAG,PATNNAME,PATNAGE,PATNHGT,PATNWT,GEND,");
		stringBuilder.AppendLine("GESOVAL,NWBFLAG,NWBAGE,SUCKPRDFLAG,ALGSHIS,MAINDIAGCODE,MAINDIAGNAME,");
		stringBuilder.AppendLine("DISECONDDSCR,DISECODE,DISENAME");
		stringBuilder.AppendLine("Values ('[医保处方编号]','[医疗类别]','[门诊住院标志]','[姓名]','[年龄]','[患者身高]','[患者体重]','[性别]',");
		stringBuilder.AppendLine("'[妊娠(孕周)]','[新生儿标志]','[新生儿日]','[哺乳期标志]','[过敏史]','[主诊断代码]','[主诊断名称]',");
		stringBuilder.AppendLine("'[疾病病情描述]','[病种编码]','[病种名称]')");
		hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
		text2 = hashtable["SelectSQL"].ToString();
		text2 = text2.Replace("[医保处方授权编号]", authRxno);
		text2 = text2.Replace("[医保处方编号]", hiRxno);
		text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		foreach (DataRow row3 in RXRecord.Tables["处方门诊"].Rows)
		{
			text3 = text2;
			text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row3);
			arrayList.Add(text3);
		}
		string value = "Update YBMed_RX_JZXX Set PSN_CERTNO='" + extraList["PSN_CERTNO"] + "'  WHERE HIRXNO='" + hiRxno + "' ";
		arrayList.Add(value);
		text4 = "电子处方下载新增";
		if (!objAccesser.ExecArrayList(text4, arrayList))
		{
			ErrorMsg = text4 + "失败：" + objAccesser.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool RX_Verify(string hiRxno, string rxSignVerifySn, string signCertSn, string signCertDn, string signTime)
	{
		string text = "电子处方核验更新";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			string text3 = "YBRomens广东省医保-电子处方核验更新";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update  YBMed_RX_Main set  rxSignVerifySn='[处方签名验签流水号]',signCertSn='[签名机构证书SN]',signCertDn='[签名机构证书DN]',signTime='[核验时间]' Where HIRXNO='[医保处方编号]' ");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[医保处方编号]", hiRxno);
			text2 = text2.Replace("[处方签名验签流水号]", rxSignVerifySn);
			text2 = text2.Replace("[签名机构证书SN]", signCertSn);
			text2 = text2.Replace("[签名机构证书DN]", signCertDn);
			text2 = text2.Replace("[核验时间]", signTime);
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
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

	public virtual DataSet GetDataItem(ref bool RetValue)
	{
		string text = "YBRomens广东省医保-数据字典";
		try
		{
			ErrorMsg = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DataType,Code,Name, Code ValueMember,Name DisplayMember");
				stringBuilder.AppendLine("from YBMedComDataItem");
				stringBuilder.AppendLine("Where YBCode='[医保代码]' ");
				stringBuilder.AppendLine("order by DataType,Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DataType,Code,Name, Code ValueMember,Name DisplayMember");
				stringBuilder.AppendLine("from YBMedComDataItem");
				stringBuilder.AppendLine("Where YBCode='[医保代码]' ");
				stringBuilder.AppendLine("order by DataType,Code");
			}
			hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[医保代码]", "YBKGDSSZ");
			DataSet dataSet = objAccesser.GetDataSet(text2);
			RetValue = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public virtual DataSet GetDataItemMX(string DataType, DataSet DMRecord)
	{
		DataSet dataSet = DMRecord.Copy();
		dataSet.Tables[0].Clear();
		DataRow[] array = DMRecord.Tables[0].Select("DataType='" + DataType + "'", "");
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			dataSet.Tables[0].ImportRow(row);
		}
		return dataSet;
	}

	public virtual DataSet Get_DocInfo(string CertNo, ref bool execFlag)
	{
		string text = "获取药师医保码";
		try
		{
			execFlag = false;
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-获取药师医保码";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			if (RX_AuditDoc_Sql.ToString() == "")
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称 ");
				stringBuilder.AppendLine("from YBMedComDoctor where YBCode = '[医保类型]' and OrgGuid = '[组织机构内码]' and CertNo = '[身份证号]'");
			}
			else
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(RX_AuditDoc_Sql);
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[身份证号]", CertNo);
			text2 = text2.Replace("[医保类型]", "YBKGDSSZ");
			LogHelper.WriteLog(text, text2);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				ErrorMsg = text + " 未配置门店药师信息！";
				execFlag = false;
				return null;
			}
			execFlag = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			execFlag = false;
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public virtual DataSet Get_DocInfo(ref bool execFlag)
	{
		string text = "获取药师医保码";
		try
		{
			execFlag = false;
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-获取药师医保码_全部";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			if (RX_AuditDoc_Sql.ToString() == "")
			{
				stringBuilder.AppendLine("select Code as 编码,Name as 名称,CertNo as 身份证号码 ");
				stringBuilder.AppendLine("from YBMedComDoctor where YBCode = '[医保类型]' and OrgGuid = '[组织机构内码]' ");
			}
			else
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(RX_AuditDoc_Sql);
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[医保类型]", "YBKGDSSZ");
			LogHelper.WriteLog(text, text2);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				ErrorMsg = text + " 未配置门店药师信息！";
				execFlag = false;
				return null;
			}
			execFlag = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			execFlag = false;
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public virtual bool RX_CheckUpLoad(Dictionary<string, string> MainKey)
	{
		string text = "电子处方药师审方信息上传存储";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			string text3 = "";
			text3 = "YBRomens广东省医保-电子处方药师审方信息上传删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMed_RX_CheckUpLoad Where HIRXNO='[医保处方编号]' ");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[医保处方编号]", MainKey["医保处方编号"].ToString());
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			arrayList.Add(text2);
			stringBuilder.Clear();
			text3 = "YBRomens广东省医保-电子处方药师审方信息上传新增";
			stringBuilder.AppendLine("Insert Into YBMed_RX_CheckUpLoad ");
			stringBuilder.AppendLine("(HIRXNO,EPCTOKEN,ECTOKEN,FIXMEDINSCODE,FIXMEDINSNAME,PHARCERTTYPE,PHARCERTNO,PHARNAME,");
			stringBuilder.AppendLine("PHARCODE,RXCHKOPNN,RXCHKSTASCODG,RXCHKTIME,RXSIGNVERIFYSN,rxChkBizSn)");
			stringBuilder.AppendLine("Values ('[医保处方编号]','[电子处方令牌]','[审方药师电子凭证令牌]','[定点医药机构编号]','[定点医药机构名称]','[审方药师证件类型]','[审方药师证件号码]','[审方药师姓名]',");
			stringBuilder.AppendLine("'[审方医保药师代码]','[处方审核意见]','[处方审核状态代码]','[处方审核时间]','[处方签名验签流水号]','[处方审核业务流水号]')");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[医保处方编号]", MainKey["医保处方编号"].ToString());
			text2 = text2.Replace("[电子处方令牌]", MainKey["电子处方令牌"].ToString());
			text2 = text2.Replace("[审方药师电子凭证令牌]", MainKey["审方药师电子凭证令牌"].ToString());
			text2 = text2.Replace("[定点医药机构编号]", MainKey["定点医药机构编号"].ToString());
			text2 = text2.Replace("[定点医药机构名称]", MainKey["定点医药机构名称"].ToString());
			text2 = text2.Replace("[审方药师证件类型]", MainKey["审方药师证件类型"].ToString());
			text2 = text2.Replace("[审方药师证件号码]", MainKey["审方药师证件号码"].ToString());
			text2 = text2.Replace("[审方药师姓名]", MainKey["审方药师姓名"].ToString());
			text2 = text2.Replace("[审方医保药师代码]", MainKey["审方医保药师代码"].ToString());
			text2 = text2.Replace("[处方审核意见]", MainKey["处方审核意见"].ToString());
			text2 = text2.Replace("[处方审核状态代码]", MainKey["处方审核状态代码"].ToString());
			text2 = text2.Replace("[处方审核时间]", MainKey["处方审核时间"].ToString());
			text2 = text2.Replace("[处方签名验签流水号]", MainKey["处方签名验签流水号"].ToString());
			text2 = text2.Replace("[处方审核业务流水号]", MainKey["处方审核业务流水号"].ToString());
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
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

	public virtual DataSet RX_SaleMX_UpLoad(string hiRxno, string BillNo, string rxChkBizSn, ref bool execFlag)
	{
		execFlag = false;
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string text = "";
		string text2 = "";
		DataSet dataSet = new DataSet();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Clear();
		dictionary.Add("[医保处方编号]", hiRxno);
		dictionary.Add("[单据编号]", BillNo);
		dictionary.Add("[处方审核业务流水号]", rxChkBizSn);
		dictionary.Add("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		DataSet dataSet2 = new DataSet();
		text2 = "YBRomens广东省医保-药品销售出库明细表头";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		if (RX_SaleMain_Sql.ToString() == "")
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine("select A.HIRXNO AS 医保处方编号,A.FIXMEDINSCODE AS 定点医药机构编号,A.FIXMEDINSNAME AS 定点医药机构名称,");
			stringBuilder.AppendLine("A.PHARCERTTYPE AS 复核药师证件类型,A.PHARCERTNO AS 复核药师证件编号,A.PHARNAME AS 复核药师姓名,");
			stringBuilder.AppendLine("'' 配药人证件类型,'' 配药人证件编号,'' 配药人姓名,'[处方审核业务流水号]' 处方审核业务流水号,'1' 医疗保险结算标志位,0 现金支付总费用 ");
			stringBuilder.AppendLine("from YBMed_RX_CheckUpLoad A ");
			stringBuilder.AppendLine("where A.HIRXNO='[医保处方编号]'");
		}
		else
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine(RX_SaleMain_Sql);
		}
		hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			text = text.Replace(item.Key, item.Value);
		}
		text = text.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		dataSet = objAccesser.GetDataSet(text);
		dataSet.Tables[0].TableName = "主数据";
		dataSet2.Tables.Add(dataSet.Tables[0].Copy());
		text2 = "YBRomens广东省医保-药品销售出库明细表体";
		if (RX_SaleMX_Sql.ToString().Trim() == "")
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C0.RecCode+'-'+ C.DetailNo as 零售单据号,A.BillNo 销售出库单据号,convert(varchar(10),A.BILLDATE,126)+' '+A.BillTime 销售出库时间,");
				stringBuilder.AppendLine("D.C_YBBH as  医疗目录编码,D.HH 医药机构目录编码,G.DRUGPRODNAME 药品商品名,G.DRUGGENNAME 通用名, G.drugSpec 规格, G.drugDosform 剂型, ");
				stringBuilder.AppendLine("G.prdrName 厂家, F.PZWH 批准文号, C.BatchNo 生产批号, C.BatchNumber 批次号,'' 药品本位码,'' 药品追溯码,F.TM 药品条形码,'' 货架位号,");
				stringBuilder.AppendLine("Floor(AuxQuantity) 数量,G.drugTotlcntEmp 用药总量单位, C.AmountTax 药品金额, c1.AuthorRXNo 处方审核业务流水号");
				stringBuilder.AppendLine("From POSSellOut A  Inner Join  POSSellOutDetail C On A.Guid=C.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComBalance C0 on C0.SubBH=A.BranchGuid and C0.BillType='5' and C0.BillNo=A.BillNo");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=c0.SUBBH and c1.BILLNo=c0.BILLNO and c1.BILLTYPE=c0.BILLTYPE");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM D On  D.SubBH=A.BranchGuid and  D.HH=C.MaterielGuid and D.YBCode='YBKGDSSZ'  and SUBSTRING(c1.JYDCode,1,4)=SUBSTRING(D.areacode,1,4)");
				stringBuilder.AppendLine("Inner Join YW_KCK F on F.HH=D.HH");
				stringBuilder.AppendLine("inner Join YBMed_RX_Detail G on D.C_YBBH = G.MEDLISTCODG and G.HIRXNO = '[医保处方编号]' and c1.rxno=G.Hirxno");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'  ");
				stringBuilder.AppendLine("and isnull(F.FOnlyMoney,0)=0 and  isnull(C.AuxQuantity,0)>0 and isnull(C.AmountTax,0)>0 ");
				stringBuilder.AppendLine("and isnull(D.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("Order By C.DetailNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C0.RecCode||'-'|| C.DetailNo as 零售单据号,A.BillNo 销售出库单据号,to_char(A.BILLDATE,'yyyy-MM-dd HH:mm:ss') 销售出库时间,");
				stringBuilder.AppendLine("D.C_YBBH as  医疗目录编码,D.HH 医药机构目录编码,G.DRUGPRODNAME 药品商品名,G.DRUGGENNAME 通用名, G.drugSpec 规格, G.drugDosform 剂型, ");
				stringBuilder.AppendLine("G.prdrName 厂家, F.PZWH 批准文号, C.BatchNo 生产批号, C.BatchNumber 批次号,'' 药品本位码,'' 药品追溯码,F.TM 药品条形码,'' 货架位号,");
				stringBuilder.AppendLine("Floor(AuxQuantity) 数量,G.drugTotlcntEmp 用药总量单位, C.AmountTax 药品金额, c1.AuthorRXNo 处方审核业务流水号");
				stringBuilder.AppendLine("From POSSellOut A  Inner Join  POSSellOutDetail C On A.Guid=C.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComBalance C0 on C0.SubBH=A.BranchGuid and C0.BillType='5' and C0.BillNo=A.BillNo");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=c0.SUBBH and c1.BILLNo=c0.BILLNO and c1.BILLTYPE=c0.BILLTYPE");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM D On  D.SubBH=A.BranchGuid and  D.HH=C.MaterielGuid and D.YBCode='YBKGDSSZ'  and substr(c1.JYDCode,1,4)=substr(D.areacode,1,4)");
				stringBuilder.AppendLine("Inner Join YW_KCK F on F.HH=D.HH");
				stringBuilder.AppendLine("inner Join YBMed_RX_Detail G on D.C_YBBH = G.MEDLISTCODG and G.HIRXNO = '[医保处方编号]' and c1.rxno=G.Hirxno");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'  ");
				stringBuilder.AppendLine("and nvl(F.FOnlyMoney,0)=0 and  nvl(C.AuxQuantity,0)>0 and nvl(C.AmountTax,0)>0 ");
				stringBuilder.AppendLine("and nvl(D.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("Order By C.DetailNo");
			}
		}
		else
		{
			stringBuilder.Clear();
			stringBuilder.AppendLine(RX_SaleMX_Sql);
		}
		hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
		text = hashtable["SelectSQL"].ToString();
		text = text.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			text = text.Replace(item2.Key, item2.Value);
		}
		dataSet = objAccesser.GetDataSet(text);
		dataSet.Tables[0].TableName = "明细信息";
		dataSet2.Tables.Add(dataSet.Tables[0].Copy());
		if (dataSet2.Tables["主数据"].Rows.Count < 0)
		{
			ErrorMsg = "主数据 记录数等于零";
			execFlag = false;
			return null;
		}
		if (dataSet2.Tables["明细信息"].Rows.Count < 0)
		{
			ErrorMsg = "明细信息 记录数等于零";
			execFlag = false;
			return null;
		}
		execFlag = true;
		return dataSet2;
	}

	public virtual bool RX_Suspend(string HIRXNO)
	{
		string text = "电子处方【" + HIRXNO + "】挂单【门店编号" + objLogInfo.OrgCode + ",操作人员编号" + objLogInfo.UserCode + "】";
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SUBBH", objLogInfo.OrgCode);
			dictionary.Add("HIRXNO", HIRXNO);
			dictionary.Add("OPRCODE", objLogInfo.UserCode);
			if (!objAccesser.ExecListProcNo(text, "YBMed_RX_CreatePOS", dictionary))
			{
				ErrorMsg = text + " 存储过程【YBMed_RX_CreatePOS】失败：" + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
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

	public virtual DataSet Get_RX_Main(string RXNo, ref bool execFlag)
	{
		string text = "电子处方主表信息";
		try
		{
			execFlag = false;
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-电子处方主表信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			if (RX_DB_MainSql.ToString() == "")
			{
				stringBuilder.AppendLine("Select FIXMEDINSCODE AS 定点医疗机构编号,FIXMEDINSNAME AS 定点医疗机构名称,PRSCDEPTNAME AS 开方科室名称,");
				stringBuilder.AppendLine("PRSCTIME AS 开方时间,VALIENDTIME AS 有效截止时间,RXTYPENAME AS 处方类别名称,LONGRXFLAG AS 长期处方标志,");
				stringBuilder.AppendLine("AUTHRXNO AS 医保处方授权编号,HIRXNO AS 医保处方编号,RXTRACECODE AS 处方追溯码,RXTYPECODE AS 处方类别编号,");
				stringBuilder.AppendLine("RXFILE AS 处方原件,FILESUFFIX AS 处方文件后缀,RXSIGNVERIFYSN AS 处方签名验签流水号,SIGNCERTSN AS 签名机构证书SN,");
				stringBuilder.AppendLine("SIGNCERTDN AS 签名机构证书DN,SIGNTIME AS 核验时间");
				stringBuilder.AppendLine("From YBMed_RX_Main");
				stringBuilder.AppendLine("Where HIRXNO='[医保处方编号]' ");
				stringBuilder.AppendLine("Order by HIRXNO");
			}
			else
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(RX_DB_MainSql);
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			text2 = text2.Replace("[医保处方编号]", RXNo);
			LogHelper.WriteLog(text, text2);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				ErrorMsg = text + " 处方主表信息数据空值！";
				execFlag = false;
				return null;
			}
			execFlag = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			execFlag = false;
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public virtual DataSet Get_RX_JZXX(string RXNo, ref bool execFlag)
	{
		string text = "电子处方诊断信息";
		try
		{
			execFlag = false;
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-电子处方诊断信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			if (RX_DB_ZDSql.ToString() == "")
			{
				stringBuilder.AppendLine("Select C.Name AS 医疗类别, PATNNAME AS 患者姓名,B.Name AS 性别,PATNAGE AS 年龄,OTPIPTFLAG AS 门诊住院标志,MAINDIAGCODE AS 主诊断代码,MAINDIAGNAME AS 主诊断名称,");
				stringBuilder.AppendLine("DISECONDDSCR AS 疾病病情描述,PATNHGT AS 患者身高,HIRXNO AS 医保处方编号,PATNWT AS 患者体重,");
				stringBuilder.AppendLine("GESOVAL AS 妊娠孕周,NWBFLAG AS 新生儿标志,NWBAGE AS 新生儿日月龄,SUCKPRDFLAG AS 哺乳期标志,ALGSHIS AS 过敏史");
				stringBuilder.AppendLine("From YBMed_RX_JZXX  A Left Join YBMedComDataItem B On B.YBCode='YBKGDSSZ' and B.DataType='GEND' and A.GEND=B.Code");
				stringBuilder.AppendLine("Left Join YBMedComDataItem C On C.YBCode='YBKGDSSZ' and C.DataType='MED_TYPE' and A.MEDTYPE=C.Code");
				stringBuilder.AppendLine("Where A.HIRXNO='[医保处方编号]'");
			}
			else
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(RX_DB_ZDSql);
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			text2 = text2.Replace("[医保处方编号]", RXNo);
			LogHelper.WriteLog(text, text2);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				ErrorMsg = text + " 处方诊断信息数据空值！";
				execFlag = false;
				return null;
			}
			execFlag = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			execFlag = false;
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public virtual DataSet Get_RX_Detail(string RXNo, ref bool execFlag)
	{
		string text = "电子处方明细信息";
		try
		{
			execFlag = false;
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-电子处方明细信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C.HH 货号,C.PM as 品名,A.MEDLISTCODG AS 医疗目录编码,'' ERP医保目录编码,");
				stringBuilder.AppendLine("A.DRUGPRODNAME AS 药品商品名,A.DRUGGENNAME AS 药品通用名,A.DRUGDOSFORM AS 药品剂型,C.JX as ERP剂型, A.DRUGSPEC AS 药品规格,C.GG as ERP规格, A.PRDRNAME AS 生厂厂家,C.SCDW as ERP生产单位,");
				stringBuilder.AppendLine("A.DRUGTOTLCNT AS 用药总量,A.DRUGTOTLCNTEMP AS 用药总量单位,A.DRUGCNT AS 药品发药总量,A.DRUGDOSUNT AS 药品发药单位,");
				stringBuilder.AppendLine("A.RXITEMTYPENAME AS 处方项目分类名称,A.TCMDRUGTYPENAME AS 中药类别名称,");
				stringBuilder.AppendLine("A.MEDCWAYDSCR AS 用药途径描述,A.MEDCBEGNTIME AS 用药开始时间,A.MEDCENDTIME AS 用药结束时间,A.MEDCDAYS AS 用药天数,");
				stringBuilder.AppendLine("A.SINDOSCNT AS 单次用量,A.SINDOSUNT AS 单次剂量单位,A.USEDFRQUNAME AS 使用频次名称,");
				stringBuilder.AppendLine("A.MEDNTYPENAME AS 药物类型,A.MAINMEDCFLAG AS 主要用药标志,A.URGTFLAG AS 加急标志,A.BASMEDNFLAG AS 基本药物标志,A.IMPDRUGFLAG AS 是否进口药品,");
				stringBuilder.AppendLine("A.HIRXNO AS 医保处方编号,A.FIXMEDINSHILISTID AS 定点医药机构目录编号,A.HOSPPREPFLAG AS 院内制剂标志,");
				stringBuilder.AppendLine("A.RXITEMTYPECODE AS 处方项目分类代码,A.TCMDRUGTYPECODE AS 中药类别代码,A.TCMHERBFOOTE AS 草药脚注,");
				stringBuilder.AppendLine("A.MEDNTYPECODE AS 药物类型代码,A.MEDCWAYCODG AS 用药途径代码,A.USEDFRQUCODG AS 使用频次编码,A.HOSPAPPRFLAG AS 医院审批标志 ");
				stringBuilder.AppendLine("From YBMed_RX_Detail A  LEFT Join YW_KCK C on C.HH=A.HH ");
				stringBuilder.AppendLine("Where A.HIRXNO='[医保处方编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C.HH 货号,C.PM as 品名,A.MEDLISTCODG AS 医疗目录编码,'' ERP医保目录编码,");
				stringBuilder.AppendLine("A.DRUGPRODNAME AS 药品商品名,A.DRUGGENNAME AS 药品通用名,A.DRUGDOSFORM AS 药品剂型,C.JX as ERP剂型, A.DRUGSPEC AS 药品规格,C.GG as ERP规格, A.PRDRNAME AS 生厂厂家,C.SCDW as ERP生产单位,");
				stringBuilder.AppendLine("A.DRUGTOTLCNT AS 用药总量,A.DRUGTOTLCNTEMP AS 用药总量单位,A.DRUGCNT AS 药品发药总量,A.DRUGDOSUNT AS 药品发药单位,");
				stringBuilder.AppendLine("A.RXITEMTYPENAME AS 处方项目分类名称,A.TCMDRUGTYPENAME AS 中药类别名称,");
				stringBuilder.AppendLine("A.MEDCWAYDSCR AS 用药途径描述,A.MEDCBEGNTIME AS 用药开始时间,A.MEDCENDTIME AS 用药结束时间,A.MEDCDAYS AS 用药天数,");
				stringBuilder.AppendLine("A.SINDOSCNT AS 单次用量,A.SINDOSUNT AS 单次剂量单位,A.USEDFRQUNAME AS 使用频次名称,");
				stringBuilder.AppendLine("A.MEDNTYPENAME AS 药物类型,A.MAINMEDCFLAG AS 主要用药标志,A.URGTFLAG AS 加急标志,A.BASMEDNFLAG AS 基本药物标志,A.IMPDRUGFLAG AS 是否进口药品,");
				stringBuilder.AppendLine("A.HIRXNO AS 医保处方编号,A.FIXMEDINSHILISTID AS 定点医药机构目录编号,A.HOSPPREPFLAG AS 院内制剂标志,");
				stringBuilder.AppendLine("A.RXITEMTYPECODE AS 处方项目分类代码,A.TCMDRUGTYPECODE AS 中药类别代码,A.TCMHERBFOOTE AS 草药脚注,");
				stringBuilder.AppendLine("A.MEDNTYPECODE AS 药物类型代码,A.MEDCWAYCODG AS 用药途径代码,A.USEDFRQUCODG AS 使用频次编码,A.HOSPAPPRFLAG AS 医院审批标志 ");
				stringBuilder.AppendLine("From YBMed_RX_Detail A  LEFT Join YW_KCK C on C.HH=A.HH ");
				stringBuilder.AppendLine("Where A.HIRXNO='[医保处方编号]'");
			}
			if (RX_DB_MXSql.ToString() != "")
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(RX_DB_MXSql);
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			text2 = text2.Replace("[医保处方编号]", RXNo);
			LogHelper.WriteLog(text, text2);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				ErrorMsg = text + " 处方明细信息数据空值！";
				execFlag = false;
				return null;
			}
			execFlag = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			execFlag = false;
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public virtual DataSet Get_RX_SP_MLMatch(string MEDLISTCODG, ref bool execFlag)
	{
		string text = "电子处方商品匹配信息";
		try
		{
			execFlag = false;
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-电子处方商品匹配信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH 货号,A.PM as 品名,  '[医疗目录编码]' AS 医疗目录编码,B.C_YBBH ERP医保目录编码,");
				stringBuilder.AppendLine("A.JX as 剂型, A.GG as 规格,A.CD as 产地, A.SCDW as 生产单位,A.PZWH as 批准文号");
				stringBuilder.AppendLine("From YW_KCK A Inner Join YBMedComSubSPXM B On  B.SubBH='00' and B.YBCode='YBKGDSSZ'  and B.HH=A.HH");
				stringBuilder.AppendLine("and substring(B.C_YBBH,1,11) = substring('[医疗目录编码]',1,11)   ");
				stringBuilder.AppendLine("order by A.HH");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HH 货号,A.PM as 品名,  '[医疗目录编码]' AS 医疗目录编码,B.C_YBBH ERP医保目录编码,");
				stringBuilder.AppendLine("A.JX as 剂型, A.GG as 规格,A.CD as 产地, A.SCDW as 生产单位,A.PZWH as 批准文号");
				stringBuilder.AppendLine("From YW_KCK A Inner Join YBMedComSubSPXM B On  B.SubBH='00' and B.YBCode='YBKGDSSZ'  and B.HH=A.HH");
				stringBuilder.AppendLine("and substr(B.C_YBBH,1,11) = substr('[医疗目录编码]',1,11)   ");
				stringBuilder.AppendLine("order by A.HH");
			}
			if (RX_DB_SPSql.ToString() != "")
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine(RX_DB_SPSql);
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			text2 = text2.Replace("[医疗目录编码]", MEDLISTCODG);
			LogHelper.WriteLog(text, text2);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count == 0)
			{
				ErrorMsg = text + " 处方本地ERP商品目录匹配数据空值！";
				execFlag = false;
				return null;
			}
			execFlag = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			execFlag = false;
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public virtual bool Update_RX_Detail_HH(string RXNo, string MEDLISTCODG, string HH)
	{
		string text = "电子处方明细关联商品信息";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			string text3 = "";
			text3 = "YBRomens广东省医保-电子处方明细关联商品信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMed_RX_Detail Set HH='[货号]' Where HIRXNO = '[医保处方编号]' and MEDLISTCODG = '[医疗目录编码]' ");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[医保处方编号]", RXNo);
			text2 = text2.Replace("[医疗目录编码]", MEDLISTCODG);
			text2 = text2.Replace("[货号]", HH);
			text2 = text2.Replace("[定点编码]", objSystemProfile.ListKey["GDSSZAppKey"]);
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text, arrayList))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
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

	public bool 线上处方获取(string 定点机构编码, ref DataSet 线上处方)
	{
		string text = "获取线上处方获取";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = "YBRomens广东省医保-获取线上处方获取";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("SELECT HIRXNO 医保处方号,AUTHNO 电子凭证线上流水号,AUTHCIRCBIZSN 线上流转业务流水号,FIXMEDINSCODE 处方审核机构编号,FIXMEDINSNAME 处方审核机构名称 ");
			stringBuilder.AppendLine("FROM YBMED_YYBRECEIVERXINFO WHERE FIXMEDINSCODE='[定点机构编码]' AND EXPIRESIN< TO_CHAR(SYSDATE,'yyyy-MM-dd') ");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[定点机构编码]", 定点机构编码);
			LogHelper.WriteLog(text, text2);
			线上处方 = objAccesser.GetDataSet(text2);
			if (线上处方 == null || 线上处方.Tables.Count == 0 || 线上处方.Tables[0].Rows.Count == 0)
			{
				ErrorMsg = text + " 未获取到线上处方信息！";
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return true;
		}
	}

	public bool 异地对账数据保存(DataTable DataSource, string 开始行数, string 结束行数, string 确认日期)
	{
		FName = "上传记录【单据类型:" + 开始行数 + "】【单据类型名称:" + 结束行数 + "】";
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			OperationType = "YBRomens广东省医保-异地对账数据删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_ACCT_3260 ");
			stringBuilder.AppendLine("Where MDTRT_ID='[就诊登记号]' and SETL_SN='[结算流水号]' and SUBBH='[门店编号]' AND CNFM_FLAG!='1'");
			text = stringBuilder.ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			OperationType = "YBRomens广东省医保-异地对账数据保存";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_ACCT_3260");
			stringBuilder.AppendLine("(SubBH,seqno,mdtrtarea,medins_no,certno,mdtrt_id,");
			stringBuilder.AppendLine("mdtrt_setl_time,setl_sn,fulamt_advpay_flag,medfee_sumamt,");
			stringBuilder.AppendLine("optins_pay_sumamt,cnfm_flag,acct_flag,DATATIME)");
			stringBuilder.AppendLine("Values ('[门店编号]','[顺序号]','[就医地医保区划]','[医疗机构编号]','[证件号码]','[就诊登记号]',");
			stringBuilder.AppendLine("'[就诊结算时间]','[结算流水号]','[全额垫付标志]','[总费用]','[经办机构支付总额]','[确认标志]','[对账标志]',[确认日期])");
			text2 = stringBuilder.ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[确认标志]", "0");
			text2 = text2.Replace("[对账标志]", "1");
			text2 = text2.Replace("[确认日期]", 确认日期);
			if (!DBUtils.LarTabSave("YBRomens广东省医保-异地对账数据删除保存", objAccesser, objLogInfo, objSystemProfile, DataSource, text, text2))
			{
				LogHelper.WriteLog(FName, DBUtils.ErrorMsg);
				ErrorMsg = FName + DBUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 异地对账数据查询(string 起始日期, string 结束日期, string 生成期间)
	{
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-异地对账查询_N";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE WHEN B.BILLNO IS NULL THEN '对账失败' ELSE '对账成功' END AS 本地单据对账结果, CASE WHEN B.MEDFEE_SUMAMT=A.MEDFEE_SUMAMT THEN '金额平' ELSE '金额不平' END AS 本地金额对账结果 ,");
				stringBuilder.AppendLine("A.CNFM_FLAG AS 确认标志,A.SUBBH AS 门店编号,CAST(A.MEDFEE_SUMAMT AS DECIMAL(18, 2)) AS 中心端总费用,CAST(B.MEDFEE_SUMAMT AS DECIMAL(18, 2)) AS 本地总费用,A.seqno AS 顺序号,A.MDTRTAREA AS 就医地医保区划,A.CERTNO AS 证件号码,A.MDTRT_ID AS 就诊登记号,");
				stringBuilder.AppendLine("A.MDTRT_SETL_TIME AS 就诊结算时间,A.SETL_SN AS 结算流水号,A.fulamt_advpay_flag AS 全额垫付标志,");
				stringBuilder.AppendLine(" CAST(A.OPTINS_PAY_SUMAMT AS DECIMAL(18, 2)) AS 经办机构支付总额 FROM YBMEDGDS_ACCT_3260 A");
				stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_EXP B ON A.SUBBH=B.SUBBH AND A.MDTRT_ID=B.MDTRT_ID AND A.SETL_SN=B.SETL_ID AND B.SETL_TIME  Between '[开始日期]' AND '[结束日期]' ");
				stringBuilder.AppendLine("WHERE  A.SUBBH='[门店编号]' AND A.MDTRT_SETL_TIME  Between '[开始日期]' AND '[结束日期]' AND A.DATATIME='[生成期间]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE WHEN B.BILLNO IS NULL THEN '对账失败' ELSE '对账成功' END AS 本地单据对账结果, CASE WHEN B.MEDFEE_SUMAMT=A.MEDFEE_SUMAMT THEN '金额平' ELSE '金额不平' END AS 本地金额对账结果 ,");
				stringBuilder.AppendLine("A.CNFM_FLAG AS 确认标志,A.SUBBH AS 门店编号,TRUNC(A.MEDFEE_SUMAMT, 2) AS 中心端总费用,TRUNC(B.MEDFEE_SUMAMT, 2) AS 本地总费用,A.seqno AS 顺序号,A.MDTRTAREA AS 就医地医保区划,A.CERTNO AS 证件号码,A.MDTRT_ID AS 就诊登记号,");
				stringBuilder.AppendLine("A.MDTRT_SETL_TIME AS 就诊结算时间,A.SETL_SN AS 结算流水号,A.fulamt_advpay_flag AS 全额垫付标志,");
				stringBuilder.AppendLine("TRUNC(A.OPTINS_PAY_SUMAMT, 2) AS 经办机构支付总额 FROM YBMEDGDS_ACCT_3260 A");
				stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_EXP B ON A.SUBBH=B.SUBBH AND A.MDTRT_ID=B.MDTRT_ID AND A.SETL_SN=B.SETL_ID AND B.SETL_TIME  Between '[开始日期]' AND '[结束日期]' ");
				stringBuilder.AppendLine("WHERE  A.SUBBH='[门店编号]' AND A.MDTRT_SETL_TIME  Between '[开始日期]' AND '[结束日期]' AND A.DATATIME='[生成期间]'");
			}
			text = stringBuilder.ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[开始日期]", 起始日期);
			text = text.Replace("[结束日期]", 结束日期 + " 23:59:59");
			text = text.Replace("[生成期间]", 生成期间);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 异地对账数据查询_Time(string 生成期间)
	{
		string text = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		OperationType = "YBRomens广东省医保-异地对账查询_Time";
		try
		{
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT MDTRT_SETL_TIME AS 结算时间 FROM YBMEDGDS_ACCT_3260 WHERE DATATIME='[生成期间]'  AND SUBBH='[门店编号]' ORDER BY MDTRT_SETL_TIME");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT MDTRT_SETL_TIME AS 结算时间 FROM YBMEDGDS_ACCT_3260 WHERE DATATIME='[生成期间]' AND SUBBH='[门店编号]' ORDER BY MDTRT_SETL_TIME");
			}
			text = stringBuilder.ToString();
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[生成期间]", 生成期间);
			dsReturn = objAccesser.GetDataSet(text);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public bool 异地对账数据确认修改(string 确认标志, DataTable YDTable, string 确认年月)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string OpenSQL = "";
		string text = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[确认标志]", 确认标志);
		MDataKey.Add("[确认年月]", 确认年月);
		text = "YBRomen广东省医保-异地对账数据确认修改_NEW";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Update YBMedGDS_ACCT_3260 Set ");
		stringBuilder.AppendLine("CNFM_FLAG='[确认标志]',DATATIME='[确认年月]'");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and MDTRT_ID='[就诊登记号]' and SETL_SN='[结算流水号]' ");
		DBUtils.GetOpenSQL(objAccesser, text, stringBuilder.ToString(), ref OpenSQL);
		DBUtils.Replace_MDataKey(MDataKey, ref OpenSQL);
		foreach (DataRow row in YDTable.Rows)
		{
			string value = AccesserHelperUtils.ReplaceColumnNameSQL(OpenSQL, row);
			arrayList.Add(value);
		}
		text = "YBRomen广东省医保-目录对照上传3301更新";
		if (!DBUtils.ExecMsql(objAccesser, text, arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 异地对账数据确认修改_ALL(string 确认标志, string 确认年月)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string OpenSQL = "";
		string text = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[确认标志]", 确认标志);
		MDataKey.Add("[确认年月]", 确认年月);
		text = "YBRomen广东省医保-异地对账数据确认修改";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Update YBMedGDS_ACCT_3260 Set ");
		stringBuilder.AppendLine("CNFM_FLAG='[确认标志]'");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' AND DATATIME='[确认年月]'");
		DBUtils.GetOpenSQL(objAccesser, text, stringBuilder.ToString(), ref OpenSQL);
		DBUtils.Replace_MDataKey(MDataKey, ref OpenSQL);
		arrayList.Add(OpenSQL);
		text = "YBRomen广东省医保-目录对照上传3301更新";
		if (!DBUtils.ExecMsql(objAccesser, text, arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}
}
