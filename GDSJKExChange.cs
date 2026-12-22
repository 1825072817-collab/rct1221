using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class GDSJKExChange
{
	public static Hashtable InPara = new Hashtable();

	public static Hashtable OutPara = new Hashtable();

	public static Dictionary<string, string> LogKey = new Dictionary<string, string>();

	public static string ErrorMsg = "";

	public static string RandomData()
	{
		Random random = new Random();
		return random.Next(1000, 10000).ToString();
	}

	public static void InitKey(string WebURL, string PassID, string SecreKey, string 交易编号, string 发送方报文ID, string 就医地医保区划, string 参保地医保区划, string 接收方系统代码, string 设备编号, string 设备安全信息, string 数字签名信息, string 签名类型, string 接口版本号, string 经办人类别, string 经办人, string 经办人姓名, string 交易时间, string 定点医药机构编号, string 定点医药机构名称, string 交易签到流水号)
	{
		InPara.Clear();
		LogKey.Clear();
		InPara.Add("GDSSZWebURL", WebURL);
		InPara.Add("GDSSZPassID", PassID);
		InPara.Add("GDSSZSecreKey", SecreKey);
		InPara.Add("infno", 交易编号);
		InPara.Add("msgid", 发送方报文ID);
		InPara.Add("mdtrtarea_admvs", 就医地医保区划);
		InPara.Add("insuplc_admdvs", 参保地医保区划);
		InPara.Add("recer_sys_code", 接收方系统代码);
		InPara.Add("dev_no", 设备编号);
		InPara.Add("dev_safe_info", 设备安全信息);
		InPara.Add("cainfo", 数字签名信息);
		InPara.Add("signtype", 签名类型);
		InPara.Add("infver", 接口版本号);
		InPara.Add("opter_type", 经办人类别);
		InPara.Add("opter", 经办人);
		InPara.Add("opter_name", 经办人姓名);
		InPara.Add("inf_time", 交易时间);
		InPara.Add("fixmedins_code", 定点医药机构编号);
		InPara.Add("fixmedins_name", 定点医药机构名称);
		InPara.Add("sign_no", 交易签到流水号);
		LogKey.Add("[交易编号]", 交易编号);
		LogKey.Add("[发送方报文ID]", 发送方报文ID);
		LogKey.Add("[就医地医保区划]", 就医地医保区划);
		LogKey.Add("[参保地医保区划]", 参保地医保区划);
		LogKey.Add("[接收方系统代码]", 接收方系统代码);
		LogKey.Add("[设备编号]", 设备编号);
		LogKey.Add("[设备安全信息]", 设备安全信息);
		LogKey.Add("[数字签名信息]", 数字签名信息);
		LogKey.Add("[签名类型]", 签名类型);
		LogKey.Add("[接口版本号]", 接口版本号);
		LogKey.Add("[经办人类别]", 经办人类别);
		LogKey.Add("[经办人]", 经办人);
		LogKey.Add("[经办人姓名]", 经办人姓名);
		LogKey.Add("[交易时间]", 交易时间);
		LogKey.Add("[定点医药机构编号]", 定点医药机构编号);
		LogKey.Add("[定点医药机构名称]", 定点医药机构名称);
		LogKey.Add("交易签到流水号]", 交易签到流水号);
	}

	public static void AddInputKey(string KeyName, object KeyValue)
	{
		if (InPara.ContainsKey(KeyName))
		{
			InPara[KeyName] = KeyValue;
		}
		else
		{
			InPara.Add(KeyName, KeyValue);
		}
	}

	public static void AddOutputKey(string 交易状态码, string 接收方报文ID, string 接收报文时间, string 响应报文时间, string 错误信息, string 交易输出)
	{
		if (!LogKey.ContainsKey("[交易状态码]"))
		{
			LogKey.Add("[交易状态码]", 交易状态码);
		}
		else
		{
			LogKey["[交易状态码]"] = 交易状态码;
		}
		if (!LogKey.ContainsKey("[接收方报文ID]"))
		{
			LogKey.Add("[接收方报文ID]", 接收方报文ID);
		}
		else
		{
			LogKey["[接收方报文ID]"] = 接收方报文ID;
		}
		if (!LogKey.ContainsKey("[接收报文时间]"))
		{
			LogKey.Add("[接收报文时间]", 接收报文时间);
		}
		else
		{
			LogKey["[接收报文时间]"] = 接收报文时间;
		}
		if (!LogKey.ContainsKey("[响应报文时间]"))
		{
			LogKey.Add("[响应报文时间]", 响应报文时间);
		}
		else
		{
			LogKey["[响应报文时间]"] = 响应报文时间;
		}
		if (!LogKey.ContainsKey("[错误信息]"))
		{
			LogKey.Add("[错误信息]", 错误信息);
		}
		else
		{
			LogKey["[错误信息]"] = 错误信息;
		}
		if (!LogKey.ContainsKey("[交易输出]"))
		{
			LogKey.Add("[交易输出]", 交易输出);
		}
		else
		{
			LogKey["[交易输出]"] = 交易输出;
		}
	}

	public static bool SaveLog(IAppCommon AppCommon, Dictionary<string, string> LogKey)
	{
		string text = "";
		string text2 = "广东省日志保存";
		IDBAccesser accesser = AppCommon.Accesser;
		try
		{
			LogKey.Add("[门店编号]", AppCommon.LogInfo.OrgCode);
			LogKey.Add("[单据日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Insert Into YBMedGDS_LogInfo ");
			stringBuilder.AppendLine("(SUBBH,BILLDATE,INFNO,MSGID,MDTRTAREA_ADMVS,INSUPLC_ADMDVS,RECER_SYS_CODE,DEV_NO,");
			stringBuilder.AppendLine("DEV_SAFE_INFO,CAINFO,SIGNTYPE,INFVER,OPTER_TYPE,OPTER,OPTER_NAME,INF_TIME,");
			stringBuilder.AppendLine("FIXMEDINS_CODE,FIXMEDINS_NAME,SIGN_NO,INPUT,INFCODE,INF_REFMSGID,REFMSG_TIME,RESPOND_TIME,");
			stringBuilder.AppendLine("ERR_MSG,OUTPUT)");
			stringBuilder.AppendLine("Values ('[门店编号]','[单据日期]','[交易编号]','[发送方报文ID]','[就医地医保区划]','[参保地医保区划]','[接收方系统代码]','[设备编号]',");
			stringBuilder.AppendLine("'[设备安全信息]','[数字签名信息]','[签名类型]','[接口版本号]','[经办人类别]','[经办人]','[经办人姓名]','[交易时间]',");
			stringBuilder.AppendLine("'[定点医药机构编号]','[定点医药机构名称]','[交易签到流水号]','[交易输入]','[交易状态码]','[接收方报文ID]','[接收报文时间]','[响应报文时间]',");
			stringBuilder.AppendLine("'[错误信息]','[交易输出]')");
			text = stringBuilder.ToString();
			Hashtable hashtable = accesser.OpenSQL("YBRomen广东省医保-广东省日志保存", stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			if (LogKey.ContainsKey("[交易输入]") && LogKey["[交易输入]"].ToString().Trim().Length > 2000)
			{
				LogKey["[交易输入]"] = LogKey["[交易输入]"].Substring(0, 2000);
			}
			if (LogKey.ContainsKey("[交易输出]") && LogKey["[交易输出]"].ToString().Trim().Length > 2000)
			{
				LogKey["[交易输出]"] = LogKey["[交易输出]"].Substring(0, 2000);
			}
			DBUtils.Replace_MDataKey(LogKey, ref text);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text);
			if (!accesser.ExecArrayList(text2, arrayList))
			{
				ErrorMsg = text2 + "失败:" + accesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + " 异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}
}
