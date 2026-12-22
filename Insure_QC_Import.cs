using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Drug.AppUtils;
using OfficeUtils;
using Romens.Common.Win.Controls;

namespace Drug.AppWin.Insurance;

internal class Insure_QC_Import
{
	public static string ErrorMsg = "";

	private static bool CopyML(string FOprName, string ReaderCode, string ReaderName, IDBAccesser objAccesser)
	{
		string text = FOprName + "-" + ReaderCode + " 期初导入：" + ReaderName;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ReaderCode", ReaderCode);
		if (!objAccesser.ExecListProcNo(text, "YBMedGDS_CopyQCML", dictionary))
		{
			ErrorMsg = text + " 失败:" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool 总部目录匹配保存(string ZBCode, DataTable DataSource, IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo)
	{
		string text = "期初总部目录匹配保存【" + ZBCode + "】";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			text2 = "YBRomens广东省医保-期初总部目录匹配删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_QCMLMatch ");
			stringBuilder.AppendLine("Where ZBBH='[总部编号]' ");
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text3 = hashtable["SelectSQL"].ToString();
			text3 = text3.Replace("[总部编号]", ZBCode);
			if (!DBUtils.ExecMsql(objAccesser, text, text3))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			text2 = "YBRomens广东省医保-期初总部目录匹配新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_QCMLMatch ");
			stringBuilder.AppendLine("(ZBBH,HH,PM,ITEMTYPE,ITEMDETAILTYPE,CFFL,ZXCODE,ZXNAME)");
			stringBuilder.AppendLine("Values ('[总部编号]','[货号]','[品名]','[目录分类]','[目录类别]','[处方药标志]','[中心编码]','[中心名称]')");
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text4 = hashtable["SelectSQL"].ToString();
			text4 = text4.Replace("[总部编号]", ZBCode);
			if (!DBUtils.LarTabSave(text, objAccesser, objLogInfo, objSystemProfile, DataSource, text4))
			{
				LogHelper.WriteLog(text, DBUtils.ErrorMsg);
				ErrorMsg = text + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML(text, "01", "期初目录匹配导入", objAccesser))
			{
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

	public static bool 门店药师保存(DataTable DataSource, IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo)
	{
		string text = "期初门店药师保存";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			text2 = "YBRomens广东省医保-期初门店药师删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_QCSubDoctor ");
			stringBuilder.AppendLine("Where SUBBH='[门店编号]' and DOCCODE='[医保药师代码]'");
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text3 = hashtable["SelectSQL"].ToString();
			if (!DBUtils.ExecMsql(objAccesser, text, text3))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			text2 = "YBRomens广东省医保-期初门店药师新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_QCSubDoctor ");
			stringBuilder.AppendLine("(SUBBH,DOCCODE,DOCNAME,CERTNO,CERTAPPLYCODE)");
			stringBuilder.AppendLine("Values ('[门店编号]','[医保药师代码]','[姓名]','[证件号码]','[执业资格证]')");
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text4 = hashtable["SelectSQL"].ToString();
			if (!DBUtils.LarTabSave(text, objAccesser, objLogInfo, objSystemProfile, DataSource, text3, text4))
			{
				LogHelper.WriteLog(text, DBUtils.ErrorMsg);
				ErrorMsg = text + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML(text, "02", text, objAccesser))
			{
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

	public static bool 门店定点信息保存(DataTable DataSource, IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo)
	{
		string text = "期初门店药师定点信息保存";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			text2 = "YBRomens广东省医保-期初门店定点信息删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_QCSubConfig ");
			stringBuilder.AppendLine("Where SUBBH='[门店编号]' and APPKEY='[定点编码]'");
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text3 = hashtable["SelectSQL"].ToString();
			if (!DBUtils.ExecMsql(objAccesser, text, text3))
			{
				ErrorMsg = DBUtils.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			text2 = "YBRomens广东省医保-期初门店定点信息新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_QCSubConfig ");
			stringBuilder.AppendLine("(SUBBH,APPKEY,APPKEYNAME,AREACODE)");
			stringBuilder.AppendLine("Values ('[门店编号]','[定点编码]','[定点名称]','[地区区划]')");
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text4 = hashtable["SelectSQL"].ToString();
			if (!DBUtils.LarTabSave(text, objAccesser, objLogInfo, objSystemProfile, DataSource, text3, text4))
			{
				LogHelper.WriteLog(text, DBUtils.ErrorMsg);
				ErrorMsg = text + DBUtils.ErrorMsg;
				return false;
			}
			if (!CopyML(text, "03", text, objAccesser))
			{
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

	public static DataTable ReaderType()
	{
		DataTable dataTable = DataTableUtils.CreateDT("文件类型", "DisplayMember,ValueMember");
		DataTableUtils.AddRow(dataTable, "期初药品匹配", "01");
		DataTableUtils.AddRow(dataTable, "期初门店药师", "02");
		DataTableUtils.AddRow(dataTable, "期初门店定点信息", "03");
		return dataTable;
	}

	public static bool Read_ExcelFile(string ZBCode, string ReaderCode, string ReaderName, IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, BrowGrid GridExcel)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = new DataSet();
		if (!ExcelReader.ReaderFile(dataSet))
		{
			LogHelper.WriteLog("国家目录匹配导入", ExcelReader.ErrorMsg);
			MessageBox.Show(ExcelReader.ErrorMsg, "系统提示");
			return false;
		}
		((CollectionBase)(object)((ColumnView)GridExcel.advGridView).Columns).Clear();
		GridExcel.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		if (!((Control)GridExcel).Visible)
		{
			((Control)GridExcel).Visible = true;
		}
		switch (ReaderCode)
		{
		case "01":
			if (!总部目录匹配保存(ZBCode, dataSet.Tables[0], objAccesser, objSystemProfile, objLogInfo))
			{
				MessageBox.Show(ErrorMsg, "系统提示");
				return false;
			}
			break;
		case "02":
			if (!门店药师保存(dataSet.Tables[0], objAccesser, objSystemProfile, objLogInfo))
			{
				MessageBox.Show(ErrorMsg, "系统提示");
				return false;
			}
			break;
		case "03":
			if (!门店定点信息保存(dataSet.Tables[0], objAccesser, objSystemProfile, objLogInfo))
			{
				MessageBox.Show(ErrorMsg, "系统提示");
				return false;
			}
			break;
		}
		return true;
	}
}
