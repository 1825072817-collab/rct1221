using System;
using System.Collections;
using System.Data;
using System.Text;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win.Controls;

namespace Drug.AppWin.Insurance;

public class Pur_Sell_Balance_UpLoadUtil
{
	public static string ErrorMsg = "";

	public static DataTable GetUpLoadType(emUpLoadType UpLoadType, IDBAccesser objAccesser, ref bool RetValue)
	{
		bool flag = false;
		string text = "YBRomens广东省医保-数据上传类型";
		try
		{
			ErrorMsg = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			stringBuilder.AppendLine("select DataType,DataTypeName, Code,Name, Code ValueMember,Name DisplayMember,Notes");
			stringBuilder.AppendLine("from YBMedComDataItem");
			stringBuilder.AppendLine("Where YBCode='YBKGDSSZ'  and DataType In ('3501','3502','3503','3504','3505','3506','3507')  ");
			stringBuilder.AppendLine("order by DataType,Code");
			hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			DataSet dataSet = objAccesser.GetDataSet(text2);
			DataSet dataSet2 = null;
			switch (UpLoadType)
			{
			case emUpLoadType.商品盘存:
				dataSet2 = DBUtils.GetDataItemMX("3501", dataSet);
				break;
			case emUpLoadType.商品库存变更:
				dataSet2 = DBUtils.GetDataItemMX("3502", dataSet);
				break;
			case emUpLoadType.商品信息删除:
				dataSet2 = DBUtils.GetDataItemMX("3507", dataSet);
				break;
			case emUpLoadType.单据上传:
			{
				dataSet2 = dataSet.Copy();
				dataSet2.Tables[0].Rows.Clear();
				DataRow[] array = dataSet.Tables[0].Select("DataType In ('3503','3504','3505','3506')", "ValueMember ASC");
				DataRow[] array2 = array;
				foreach (DataRow row in array2)
				{
					dataSet2.Tables[0].ImportRow(row);
				}
				break;
			}
			}
			RetValue = true;
			return dataSet2.Tables[0];
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static bool 商品盘存3501(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】商品【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】上传";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品盘存_3501(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品盘存3501(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品盘存3501(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品盘存3501(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool 商品库存变更3502(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】商品【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】上传";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品库存变更_3502(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品库存变更3502(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool 商品采购3503(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】商品【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】上传";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品采购_3503(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品采购3503(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品采购3503(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品采购3503(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool 商品采购退货3504(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】商品【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】上传";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品采购退货_3504(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品采购退货3504(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品采购退货3504(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品采购退货3504(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool 商品销售3505(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】商品【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】上传";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品销售_3505(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品销售3505(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品销售3505(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品销售3505(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool 商品销售退货3506(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】商品【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】上传";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品销售退货_3506(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品销售退货3506(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品销售退货3506(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品销售退货3506(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool 商品信息删除3507(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataRow ItemRow, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		string text = "【" + UpLoadName + "," + UpLoadCode + "】批次流水号【" + ItemRow["定点医药机构批次流水号"].ToString() + "】删除";
		LogHelper.WriteLog(text, "开始");
		try
		{
			if (!ClientYB.商品信息删除_3507(ItemRow))
			{
				ErrorMsg = text + ClientYB.ErrorMsg;
				LogHelper.WriteLog(text + "失败", ErrorMsg);
				Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["单据内码"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(text + "成功", "");
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["单据内码"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, text + "成功！");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text + "失败", ErrorMsg);
			Pur_Sell_Balance_DBUtils.InsertULoad(objAccesser, ClientDBType, 门店编号, ItemRow["单据类型"].ToString(), ItemRow["单据类型名称"].ToString(), ItemRow["Guid"].ToString(), ItemRow["定点医药机构批次流水号"].ToString(), "0", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), OprName, ErrorMsg);
			return false;
		}
	}

	private static bool 商品信息删除3507(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, ref bool RetValue, bool AutoUpLoad)
	{
		foreach (DataRow row in UpLoadMX.Rows)
		{
			if (AutoUpLoad)
			{
				商品信息删除3507(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
				continue;
			}
			RetValue = 商品信息删除3507(ClientDBType, 门店编号, UpLoadCode, UpLoadName, row, objAccesser, ClientYB, OprName);
			if (RetValue)
			{
				continue;
			}
			return false;
		}
		return true;
	}

	public static bool UpLoadBill(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, DataTable UpLoadMX, IDBAccesser objAccesser, InsureClient ClientYB, string OprName, bool AutoUpLoad)
	{
		bool RetValue = false;
		switch (UpLoadCode)
		{
		case "3501-01":
			return 商品盘存3501(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3501-02":
			return 商品盘存3501(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-101":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-102":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-103":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-104":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-105":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-106":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3502-107":
			return 商品库存变更3502(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3503":
			return 商品采购3503(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3504":
			return 商品采购退货3504(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3505":
			return 商品销售3505(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3506":
			return 商品销售退货3506(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		case "3507":
			return 商品信息删除3507(ClientDBType, 门店编号, UpLoadCode, UpLoadName, UpLoadMX, objAccesser, ClientYB, OprName, ref RetValue, AutoUpLoad);
		default:
			RetValue = false;
			ErrorMsg = "操作类型未定义，无效操作！";
			return false;
		}
	}

	private static void GetUpLoadMXByLSH(string PCLSH, DataTable UpLoadMX, DataTable DataSource)
	{
		UpLoadMX.Rows.Clear();
		DataRow[] array = DataSource.Select("定点医药机构批次流水号='" + PCLSH + "'", "");
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			UpLoadMX.ImportRow(row);
		}
	}

	public static bool UpLoadHandle(string ClientDBType, string 门店编号, string UpLoadCode, string UpLoadName, BrowGrid GridUpLoad, IDBAccesser objAccesser, InsureClient ClientYB, string OprName)
	{
		DataTable dataTable = new DataTable();
		DataView dataView = (DataView)((BaseView)GridUpLoad.advGridView).DataSource;
		DataTable dataSource = dataView.ToTable().Copy();
		DataTable dataTable2 = null;
		DataTable dataTable3 = null;
		if (!GridUtils.CheckSelectedRows(UpLoadName, GridUpLoad.advGridView))
		{
			ErrorMsg = "无记录操作！";
			return false;
		}
		dataTable = GridUtils.ImportSelectedRows(GridUpLoad.advGridView);
		dataTable2 = dataTable.Copy();
		dataTable3 = dataTable.DefaultView.ToTable(true, "定点医药机构批次流水号");
		foreach (DataRow row in dataTable3.Rows)
		{
			string pCLSH = row["定点医药机构批次流水号"].ToString();
			GetUpLoadMXByLSH(pCLSH, dataTable2, dataSource);
			if (dataTable2.Rows.Count <= 0 || UpLoadBill(ClientDBType, 门店编号, UpLoadCode, UpLoadName, dataTable2, objAccesser, ClientYB, OprName, AutoUpLoad: false))
			{
				continue;
			}
			return false;
		}
		return true;
	}
}
