using System;
using System.Data;
using System.Windows.Forms;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class CommonUtils
{
	public static string ErrorMsg = "";

	public static bool 诊断信息查询(IAppCommon objAppCommon, MedPOSAccesser dbHelper, InsureClient ClientYB, string 人员编号, string 就诊ID)
	{
		string text = "人员编号【" + 人员编号 + "】就诊ID【" + 就诊ID + "】-诊断信息下载";
		LogHelper.WriteLog(text, "开始");
		if (!ClientYB.诊断信息查询_5202(人员编号, 就诊ID))
		{
			ErrorMsg = text + ClientYB.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "成功");
		LogHelper.WriteLog(text, "成功 开始保存诊断信息");
		DataSet dataSet = ClientYB.dsReturn.Copy();
		text += "保存";
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = text + "接口调用成功，中心无数据返回!";
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ErrorMsg, "", text + "无数据");
			return true;
		}
		if (!dbHelper.诊断信息查询(就诊ID, dataSet))
		{
			ErrorMsg = text + dbHelper.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "成功");
		return true;
	}

	public static bool 结算信息查询(IAppCommon objAppCommon, MedPOSAccesser dbHelper, InsureClient ClientYB, string 人员编号, string 就诊ID, string 结算ID)
	{
		string text = "人员编号【" + 人员编号 + "】就诊ID【" + 就诊ID + "】结算ID【" + 结算ID + "】-结算信息查询";
		LogHelper.WriteLog(text, "开始");
		if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
		{
			ErrorMsg = text + ClientYB.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "成功");
		LogHelper.WriteLog(text, "成功 开始保存结算信息");
		DataSet dataSet = ClientYB.dsReturn.Copy();
		text += "保存";
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = text + "接口调用成功，中心无数据返回!";
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ErrorMsg, "", text + "无数据");
			return true;
		}
		if (!dbHelper.结算信息查询(dataSet))
		{
			ErrorMsg = text + dbHelper.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "成功");
		return true;
	}

	public static bool 费用明细查询(IAppCommon objAppCommon, MedPOSAccesser dbHelper, InsureClient ClientYB, string 人员编号, string 就诊ID, string 结算ID)
	{
		string text = "人员编号【" + 人员编号 + "】就诊ID【" + 就诊ID + "】结算ID【" + 结算ID + "】-费用明细查询";
		LogHelper.WriteLog(text, "开始");
		if (!ClientYB.费用明细查询_5204(人员编号, 就诊ID, 结算ID))
		{
			ErrorMsg = text + ClientYB.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, "", text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, "", text + "成功");
		LogHelper.WriteLog(text, "成功 开始保存费用明细查询");
		DataSet dataSet = ClientYB.dsReturn.Copy();
		text += "保存";
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = text + "接口调用成功，中心无数据返回!";
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ErrorMsg, "", text + "无数据");
			return true;
		}
		if (!dbHelper.费用明细信息查询(dataSet))
		{
			ErrorMsg = text + dbHelper.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 就诊ID, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "成功");
		return true;
	}

	public static bool 结算下载(IAppCommon objAppCommon, MedPOSAccesser dbHelper, InsureClient ClientYB, string 人员编号, string 就诊ID, string 结算ID)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		try
		{
			string text = "诊断信息查询+结算信息查询+费用明细查询批量下载";
			LogHelper.WriteLog(text, "诊断信息查询");
			LogHelper.WriteLog(text, "结算信息查询");
			if (!结算信息查询(objAppCommon, dbHelper, ClientYB, 人员编号, 就诊ID, 结算ID) && (int)MessageBox.Show(ErrorMsg + " 是否继续费用明细？", "下载提示", (MessageBoxButtons)4, (MessageBoxIcon)32) == 7)
			{
				return false;
			}
			LogHelper.WriteLog(text, "费用明细查询");
			if (!费用明细查询(objAppCommon, dbHelper, ClientYB, 人员编号, 就诊ID, 结算ID) && (int)MessageBox.Show(ErrorMsg, "下载提示", (MessageBoxButtons)4, (MessageBoxIcon)32) == 7)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			string text2 = "业务周期号初始化异常：" + ex.Message;
			LogHelper.WriteLog("业务周期号加载", text2);
			return false;
		}
	}

	public static bool 冲正交易(IAppCommon objAppCommon, AuxAccesser dbLocalHelper, InsureClient ClientYB, string BillNo, string BillType, string 人员编号, string 原报文MsgID, string 原交易号码)
	{
		string text = "冲正交易【" + 人员编号 + "】原报文MsgID【" + 原报文MsgID + "】原交易号码【" + 原交易号码 + "】-冲正交易";
		LogHelper.WriteLog(text, "开始");
		if (!ClientYB.冲正交易_2601(人员编号, 原报文MsgID, 原交易号码))
		{
			ErrorMsg = text + ClientYB.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 原报文MsgID + "," + 原交易号码, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "失败");
			return false;
		}
		DBUtils.JKParaInOut(text, objAppCommon.Accesser, objAppCommon.LogInfo, objAppCommon.SystemProfile, 人员编号, 原报文MsgID + "," + 原交易号码, ClientYB.DB_inputInfo, ClientYB.DB_outpuInfo, text + "成功");
		LogHelper.WriteLog(text, "成功 开始保存冲正交易");
		if (!dbLocalHelper.冲正交易2601(objAppCommon.LogInfo.OrgCode, BillNo, BillType))
		{
			ErrorMsg = text + " 保存失败：" + dbLocalHelper.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}
}
