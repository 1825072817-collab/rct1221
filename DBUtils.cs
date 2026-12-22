using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class DBUtils
{
	public static string ErrorMsg = "";

	public static bool PreLog = false;

	public static void Replace_MDataKey(Dictionary<string, string> MDataKey, ref string DataSQL)
	{
		foreach (KeyValuePair<string, string> item in MDataKey)
		{
			DataSQL = DataSQL.Replace(item.Key, item.Value);
		}
	}

	public static void GetOpenSQL(IDBAccesser objAccesser, string OpenGuid, string DataSQL, ref string OpenSQL)
	{
		ErrorMsg = "";
		Hashtable hashtable = new Hashtable();
		hashtable = objAccesser.OpenSQL(OpenGuid, DataSQL);
		OpenSQL = hashtable["SelectSQL"].ToString();
	}

	public static bool ExecMsql(IDBAccesser objAccesser, string FName, ArrayList ListSQL)
	{
		if (objAccesser.ExecArrayList(FName, ListSQL))
		{
			return true;
		}
		ErrorMsg = objAccesser.ErrorMsg;
		LogHelper.WriteLog(FName, ErrorMsg);
		return false;
	}

	public static bool ExecMsql(IDBAccesser objAccesser, string FName, string DataSQL)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(DataSQL);
		return ExecMsql(objAccesser, FName, arrayList);
	}

	public static bool ExecMsql(IDBAccesser objAccesser, string FName, string DataSQL, Dictionary<string, string> MDataKey)
	{
		ArrayList arrayList = new ArrayList();
		Replace_MDataKey(MDataKey, ref DataSQL);
		arrayList.Add(DataSQL);
		return ExecMsql(objAccesser, FName, arrayList);
	}

	private static void LarTabLog(string FName, string DeleteSQL, string InsertSQL, DataTable DTSource)
	{
		FName += "【大数据保存-删除+新增SQL】";
		DataRow dataRow = null;
		string text = "";
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < DTSource.Rows.Count; i++)
		{
			dataRow = DTSource.Rows[i];
			if (DeleteSQL.ToString().Trim() != "")
			{
				text = DeleteSQL;
				text = AccesserHelperUtils.ReplaceColumnNameSQL(text, dataRow);
				arrayList.Add(text);
			}
			text = InsertSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, dataRow);
			arrayList.Add(text);
		}
		LogHelper.WriteLog(FName, AccesserHelperUtils.ConvertArrayListToString(arrayList));
	}

	private static void LarTabLog(string FName, string DataSQL, DataTable DTSource)
	{
		FName += "【大数据保存-执行SQL】";
		DataRow dataRow = null;
		string text = "";
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < DTSource.Rows.Count; i++)
		{
			dataRow = DTSource.Rows[i];
			if (DataSQL.ToString().Trim() != "")
			{
				text = DataSQL;
				text = AccesserHelperUtils.ReplaceColumnNameSQL(text, dataRow);
				arrayList.Add(text);
			}
		}
		LogHelper.WriteLog(FName, AccesserHelperUtils.ConvertArrayListToString(arrayList));
	}

	public static bool LarTabSave(string FName, IDBAccesser objAccesser, ILogInfo objLogInfo, ISystemProfile objSystemProfile, DataTable DataRecord, string DataSQL)
	{
		int num = 0;
		DataRow dataRow = null;
		bool flag = false;
		string text = DataRecord.Rows.Count.ToString();
		DataTable dataTable = DataRecord.Copy();
		dataTable.Clear();
		LogHelper.WriteLog(FName, "开始");
		for (int i = 0; i < DataRecord.Rows.Count; i++)
		{
			dataRow = DataRecord.Rows[i];
			dataTable.ImportRow(dataRow);
			num++;
			if (num == int.Parse(objSystemProfile.ListKey["YBMedLarRecordCount"]))
			{
				if (PreLog)
				{
					LarTabLog(FName, DataSQL, dataTable);
				}
				LogHelper.WriteLog(FName, "总行数【" + text + "】当前行【" + i + "】");
				if (!objAccesser.BatchCommonExecute(FName, DataSQL, dataTable))
				{
					ErrorMsg = objAccesser.ErrorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					return false;
				}
				dataTable.Rows.Clear();
				num = 0;
			}
		}
		if (dataTable.Rows.Count > 0)
		{
			LogHelper.WriteLog(FName, "最后保存总行数【" + text + "】当前行【" + dataTable.Rows.Count + "】");
			if (PreLog)
			{
				LarTabLog(FName, DataSQL, dataTable);
			}
			if (!objAccesser.BatchCommonExecute(FName, DataSQL, dataTable))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
		}
		LogHelper.WriteLog(FName, "结束");
		return true;
	}

	public static bool LarTabSave(string FName, IDBAccesser objAccesser, ILogInfo objLogInfo, ISystemProfile objSystemProfile, DataTable DataRecord, string DeleteSQL, string InsertSQL)
	{
		int num = 0;
		DataRow dataRow = null;
		bool flag = false;
		string text = DataRecord.Rows.Count.ToString();
		DataTable dataTable = DataRecord.Copy();
		dataTable.Clear();
		LogHelper.WriteLog(FName, "开始");
		for (int i = 0; i < DataRecord.Rows.Count; i++)
		{
			dataRow = DataRecord.Rows[i];
			dataTable.ImportRow(dataRow);
			num++;
			if (num == int.Parse(objSystemProfile.ListKey["YBMedLarRecordCount"]))
			{
				LogHelper.WriteLog(FName, "总行数【" + text + "】当前行【" + i + "】");
				if (PreLog)
				{
					LarTabLog(FName, DeleteSQL, InsertSQL, dataTable);
				}
				if (!objAccesser.BatchCommonSave(FName, dataTable.TableName, DeleteSQL, InsertSQL, dataTable))
				{
					ErrorMsg = objAccesser.ErrorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					return false;
				}
				dataTable.Rows.Clear();
				num = 0;
			}
		}
		if (dataTable.Rows.Count > 0)
		{
			LogHelper.WriteLog(FName, "最后保存总行数【" + text + "】当前行【" + dataTable.Rows.Count + "】");
			if (PreLog)
			{
				LarTabLog(FName, DeleteSQL, InsertSQL, dataTable);
			}
			if (!objAccesser.BatchCommonSave(FName, dataTable.TableName, DeleteSQL, InsertSQL, dataTable))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
		}
		LogHelper.WriteLog(FName, "结束");
		return true;
	}

	public static DataSet GetDataItem(string OpenGuid, string YBCode, IDBAccesser objAccesser, ILogInfo objLogInfo, ISystemProfile objSystemProfile, ref bool RetValue)
	{
		try
		{
			ErrorMsg = "";
			string text = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DataType,Code,Name, Code ValueMember,Code+'-'+Name DisplayMember");
				stringBuilder.AppendLine("from YBMedComDataItem");
				stringBuilder.AppendLine("Where YBCode='[医保代码]' ");
				stringBuilder.AppendLine("order by DataType,Code");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select DataType,Code,Name, Code ValueMember,Code||'-'||Name DisplayMember");
				stringBuilder.AppendLine("from YBMedComDataItem");
				stringBuilder.AppendLine("Where YBCode='[医保代码]' ");
				stringBuilder.AppendLine("order by DataType,Code");
			}
			hashtable = objAccesser.OpenSQL(OpenGuid, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[组织机构内码]", objLogInfo.OrgGuid);
			text = text.Replace("[门店编号]", objLogInfo.OrgCode);
			text = text.Replace("[医保代码]", YBCode);
			DataSet dataSet = objAccesser.GetDataSet(text);
			RetValue = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			ErrorMsg = OpenGuid + " 异常：" + ex.Message;
			LogHelper.WriteLog(OpenGuid, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet GetDataItemMX(string DataType, DataSet DMRecord)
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

	public static Dictionary<string, string> GetOpenSQL(string YBRomens, IDBAccesser objAccesser)
	{
		return new Dictionary<string, string>();
	}

	public static bool JKParaInOut(string FName, IDBAccesser objAccesser, ILogInfo objLogInfo, ISystemProfile objSystemProfile, string BillNo, string BillType, string InPara, string OUTPara, string FAction)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string OpenSQL = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("[门店编号]", objLogInfo.OrgCode);
		if (BillNo.Length > 50)
		{
			BillNo = BillNo.Substring(0, 50);
		}
		dictionary.Add("[单据编号]", BillNo);
		if (BillType.Length > 50)
		{
			BillType = BillType.Substring(0, 50);
		}
		dictionary.Add("[单据类型]", BillType);
		dictionary.Add("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		if (InPara.Length > 1000)
		{
			InPara = InPara.Substring(0, 1000);
		}
		dictionary.Add("[入参]", InPara.Replace("'", "''"));
		if (OUTPara.Length > 1000)
		{
			OUTPara = OUTPara.Substring(0, 1000);
		}
		dictionary.Add("[出参]", OUTPara.Replace("'", "''"));
		dictionary.Add("[医保操作]", FAction);
		FName = "YBRomens医保接口-出入参数";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedComPara  ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,BILLDATE,INPARA,OUTPARA,FAction)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[单据日期]','[入参]','[出参]','[医保操作]')");
		GetOpenSQL(objAccesser, FName, stringBuilder.ToString(), ref OpenSQL);
		Replace_MDataKey(dictionary, ref OpenSQL);
		arrayList.Add(OpenSQL);
		if (!ExecMsql(objAccesser, FName, arrayList))
		{
			ErrorMsg = ErrorMsg;
			LogHelper.WriteLog("生成日志", ErrorMsg);
			return false;
		}
		return true;
	}

	public static string SafeInputStr_PDD201124(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			Regex regex = new Regex("[a-zA-Z0-9\\u4e00-\\u9fa5，,.。?？!！+-]+");
			string text = string.Empty;
			foreach (Match item in regex.Matches(str))
			{
				text += item.Value.Trim();
			}
			return text;
		}
		return " ";
	}

	public static string ToDBC(string input)
	{
		char[] array = input.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == '\u3000')
			{
				array[i] = ' ';
			}
			else if (array[i] > '\uff00' && array[i] < '｟')
			{
				array[i] = (char)(array[i] - 65248);
			}
		}
		return new string(array);
	}

	public static void RepSpecChar(string OLDData, string NewData, DataTable DataSource)
	{
		foreach (DataRow row in DataSource.Rows)
		{
			foreach (DataColumn column4 in DataSource.Columns)
			{
				if (row[column4].ToString().Trim().Contains(OLDData))
				{
					row[column4] = Encoding.Unicode.GetString(Encoding.Unicode.GetBytes(row[column4].ToString().Trim()));
				}
			}
		}
		foreach (DataRow row2 in DataSource.Rows)
		{
			foreach (DataColumn column5 in DataSource.Columns)
			{
				if (row2[column5].ToString().Trim().Contains(OLDData))
				{
					row2[column5] = SafeInputStr_PDD201124(row2[column5].ToString());
					row2[column5] = ToDBC(row2[column5].ToString());
				}
			}
		}
		foreach (DataRow row3 in DataSource.Rows)
		{
			foreach (DataColumn column6 in DataSource.Columns)
			{
				if (row3[column6].ToString().Trim().Contains(OLDData))
				{
					row3[column6] = row3[column6].ToString().Replace(OLDData, NewData);
				}
			}
		}
	}
}
