using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class InsureExp_JSLog
{
	public static string ErrorMsg = "";

	public static bool Insert_JSInfo(string FOprName, IDBAccesser objAccesser, string 门店编号, string 单据编号, string 单据类型, string 单据日期, string 交易编号, string 交易名称, string 消息号ID, string 结算ID, string 就诊ID, string 人员编号, string 人员姓名, string 入参串)
	{
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Insert Into YBMedGDS_ExpStatus ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,BILLDATE,INFOCODE,INFONAME,MSGID,SETL_ID,");
		stringBuilder.AppendLine("MDTRT_ID,PSN_NO,PSN_NAME,INPUTINFO,OUTPUTINFO,BILLFLAG,EXPFLAG,EXPGUID,");
		stringBuilder.AppendLine("EXPDATE)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[单据日期]','[交易编号]','[交易名称]','[消息号ID]','[结算ID]',");
		stringBuilder.AppendLine("'[就诊ID]','[人员编号]','[人员姓名]','[入参串]','[出参串]','[单据状态]','[异常处理标志]','[异常处理人]',");
		stringBuilder.AppendLine("'[异常处理日期]')");
		text = stringBuilder.ToString();
		text = text.Replace("[门店编号]", 门店编号);
		text = text.Replace("[单据编号]", 单据编号);
		text = text.Replace("[单据类型]", 单据类型);
		text = text.Replace("[单据日期]", 单据日期);
		text = text.Replace("[交易编号]", 交易编号);
		text = text.Replace("[交易名称]", 交易名称);
		text = text.Replace("[消息号ID]", 消息号ID);
		text = text.Replace("[结算ID]", 结算ID);
		text = text.Replace("[就诊ID]", 就诊ID);
		text = text.Replace("[人员编号]", 人员编号);
		text = text.Replace("[人员姓名]", 人员姓名);
		text = ((入参串.ToString().Length <= 2000) ? text.Replace("[入参串]", 入参串) : text.Replace("[入参串]", 入参串.Substring(1, 2000)));
		text = text.Replace("[出参串]", "");
		text = text.Replace("[单据状态]", "0");
		text = text.Replace("[异常处理标志]", "0");
		text = text.Replace("[异常处理人]", "");
		text = text.Replace("[异常处理日期]", "");
		ArrayList arrayList = new ArrayList();
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList(FOprName + "日志生成", arrayList))
		{
			ErrorMsg = FOprName + "失败：" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool Update_JSStatus(string FOprName, IDBAccesser objAccesser, string 门店编号, string 单据编号, string 单据类型, string 单据状态, string 出参串)
	{
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("update  YBMedGDS_ExpStatus Set BILLFLAG='[单据状态]' ,OUTPUTINFO='[出参串]' ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'");
		text = stringBuilder.ToString();
		text = text.Replace("[门店编号]", 门店编号);
		text = text.Replace("[单据编号]", 单据编号);
		text = text.Replace("[单据类型]", 单据类型);
		text = text.Replace("[单据状态]", 单据状态);
		text = ((出参串.ToString().Length <= 2000) ? text.Replace("[出参串]", 出参串) : text.Replace("[出参串]", 出参串.Substring(1, 2000)));
		ArrayList arrayList = new ArrayList();
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList(FOprName + "单据状态更新", arrayList))
		{
			ErrorMsg = FOprName + "失败：" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool Update_JSExpFlag(string FOprName, IDBAccesser objAccesser, string 门店编号, string 单据编号, string 单据类型, string 异常处理人)
	{
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("update  YBMedGDS_ExpStatus Set EXPFLAG='[异常处理标志]',EXPGUID='[异常处理人]',EXPDATE='[异常处理日期]'");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'");
		text = stringBuilder.ToString();
		text = text.Replace("[门店编号]", 门店编号);
		text = text.Replace("[单据编号]", 单据编号);
		text = text.Replace("[单据类型]", 单据类型);
		text = text.Replace("[异常处理标志]", "1");
		text = text.Replace("[异常处理人]", 异常处理人);
		text = text.Replace("[异常处理日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		ArrayList arrayList = new ArrayList();
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList(FOprName + "异常单状态更新", arrayList))
		{
			ErrorMsg = FOprName + "失败：" + objAccesser.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("SubBH", 门店编号);
		dictionary.Add("BillNo", 单据编号);
		dictionary.Add("BillType", 单据类型);
		if (!objAccesser.ExecListProcNo(FOprName + "冲正交易开放处理", "YBMEDGDSSZExpNeg", dictionary))
		{
			ErrorMsg = FOprName + objAccesser.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		return true;
	}
}
