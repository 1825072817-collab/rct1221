using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Drug.AppUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Drug.AppWin.Insurance;

public class POSTransAPI_4404
{
	public static string ErrMsg = "";

	[DllImport("sgybdll.dll")]
	public static extern int GetCanBaoBas([MarshalAs(UnmanagedType.LPStr)] StringBuilder pInBuff, [MarshalAs(UnmanagedType.LPStr)] StringBuilder pOutBuff);

	[DllImport("sgybdll.dll")]
	public static extern int YBTrans([MarshalAs(UnmanagedType.LPStr)] StringBuilder pInBuff, [MarshalAs(UnmanagedType.LPStr)] StringBuilder pOutBuff);

	public static bool IC_GetCanBaoBas(string 获取方式, string 机构ID, string 定点医药机构本次业务流水号, string 用码业务类型, string 收款员编号, string 收款员姓名, string 医保科室编码, string 医保科室名称, string 设备类型, string 人脸照片, string 扩展参数, string 医保电子凭证二维码, string 配置文件地址, Dictionary<string, string> DicParaOut)
	{
		string text = "获取参保人基本信息";
		StringBuilder stringBuilder = new StringBuilder(1024);
		StringBuilder stringBuilder2 = new StringBuilder(2048);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idType", 获取方式);
		dictionary.Add("orgId", 机构ID);
		dictionary.Add("outBizNo", 定点医药机构本次业务流水号);
		dictionary.Add("businessType", 用码业务类型);
		dictionary.Add("operatorId", 收款员编号);
		dictionary.Add("operatorName", 收款员姓名);
		dictionary.Add("officeId", 医保科室编码);
		dictionary.Add("officeName", 医保科室名称);
		dictionary.Add("deviceType", 设备类型);
		dictionary.Add("photoData", 人脸照片);
		dictionary.Add("extData", 扩展参数);
		dictionary.Add("qrCode", 医保电子凭证二维码);
		dictionary.Add("sdizhi", 配置文件地址);
		string text2 = JsonConvert.SerializeObject((object)dictionary);
		LogHelper.WriteLog(text + "入参", text2);
		stringBuilder.Append(text2);
		int canBaoBas = GetCanBaoBas(stringBuilder, stringBuilder2);
		LogHelper.WriteLog(text + "出参返回值", canBaoBas.ToString());
		LogHelper.WriteLog(text + "出参", stringBuilder2.ToString());
		if (canBaoBas != 0)
		{
			LogHelper.WriteLog(text + "失败", "详细排查动态库日志");
			ErrMsg = text + "详细排查动态库日志";
			return false;
		}
		JObject val = JObject.Parse(stringBuilder2.ToString());
		if (((object)val["resCode"]).ToString() != "00")
		{
			ErrMsg = text + "失败 返回值：" + ((object)val["resMsg"]).ToString() + "返回信息" + ((object)val["resMsg"]).ToString();
			LogHelper.WriteLog(text, text + "失败 返回值：" + ((object)val["resMsg"]).ToString() + "返回信息" + ((object)val["resMsg"]).ToString());
		}
		DicParaOut.Add("输出参数", "");
		DicParaOut.Add("签名信息", "");
		DicParaOut.Add("公民身份号码", ((object)val["idNo"]).ToString());
		DicParaOut.Add("身份证号", ((object)val["idNo"]).ToString());
		DicParaOut.Add("姓名", ((object)val["userName"]).ToString());
		if (获取方式 != "02")
		{
			DicParaOut.Add("行政区划代码", ((object)val["insuOrg"]).ToString());
		}
		switch (获取方式)
		{
		case "01":
			DicParaOut.Add("令牌", ((object)val["ecToken"]).ToString());
			DicParaOut.Add("证件类型", ((object)val["idICType"]).ToString());
			DicParaOut.Add("渠道ID", ((object)val["chnlId"]).ToString());
			DicParaOut.Add("医保电子凭证二维码", ((object)val["qrcode"]).ToString());
			break;
		case "02":
			DicParaOut.Add("性别", ((object)val["gender"]).ToString());
			DicParaOut.Add("出生日期", ((object)val["birthday"]).ToString());
			break;
		case "03":
			DicParaOut.Add("卡识别码", ((object)val["cardSn"]).ToString());
			DicParaOut.Add("卡号", ((object)val["cardNo"]).ToString());
			DicParaOut.Add("社会保障号码", ((object)val["idNo"]).ToString());
			DicParaOut.Add("卡版本号", ((object)val["cardVersion"]).ToString());
			break;
		case "04":
			DicParaOut.Add("令牌", ((object)val["ecToken"]).ToString());
			DicParaOut.Add("人脸认证人姓名", ((object)val["YLuserName"]).ToString());
			DicParaOut.Add("人脸认证人身份证", ((object)val["YLidNo"]).ToString());
			DicParaOut.Add("证件类型", ((object)val["idICType"]).ToString());
			break;
		case "05":
			DicParaOut.Add("人脸认证人姓名", ((object)val["YLuserName"]).ToString());
			DicParaOut.Add("人脸认证人身份证", ((object)val["YLidNo"]).ToString());
			break;
		case "06":
			DicParaOut.Add("令牌", ((object)val["ecToken"]).ToString());
			DicParaOut.Add("医保电子凭证二维码", ((object)val["qrCode"]).ToString());
			DicParaOut.Add("渠道ID", ((object)val["chnlId"]).ToString());
			DicParaOut.Add("证件类型", ((object)val["idICType"]).ToString());
			break;
		case "07":
			DicParaOut.Add("医保电子凭证二维码", ((object)val["qrCode"]).ToString());
			break;
		}
		return true;
	}

	public static bool IC_YBTrans(string 获取方式, string 交易类型, string 机构ID, string 就诊ID, string 医保电子凭证二维码, string 交易总金额, string 交易金额, string 统筹金额, string 凭证号, string 系统参考号, string 交易时间, string 是否个帐支付, string 配置文件地址, Dictionary<string, string> DicParaOut)
	{
		string text = "医保个帐交易";
		StringBuilder stringBuilder = new StringBuilder(1024);
		StringBuilder stringBuilder2 = new StringBuilder(2048);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idType", 获取方式);
		dictionary.Add("transType", 交易类型);
		dictionary.Add("orgId", 机构ID);
		dictionary.Add("mdtrt_id", 就诊ID);
		dictionary.Add("qrCode", 医保电子凭证二维码);
		dictionary.Add("totalAmt", 交易总金额);
		dictionary.Add("TCsAmt", 统筹金额);
		dictionary.Add("amt", 交易金额);
		dictionary.Add("traceNo", 凭证号);
		dictionary.Add("refNo", 系统参考号);
		dictionary.Add("transDate", 交易时间);
		dictionary.Add("isAccAmt", 是否个帐支付);
		dictionary.Add("sdizhi", 配置文件地址);
		string text2 = JsonConvert.SerializeObject((object)dictionary);
		LogHelper.WriteLog(text + "入参", text2);
		stringBuilder.Append(text2);
		int num = YBTrans(stringBuilder, stringBuilder2);
		LogHelper.WriteLog(text + "出参返回值", num.ToString());
		LogHelper.WriteLog(text + "出参", stringBuilder2.ToString());
		if (num != 0)
		{
			LogHelper.WriteLog(text + "失败", "详细排查动态库日志");
			ErrMsg = text + "详细排查动态库日志";
			return false;
		}
		JObject val = JObject.Parse(stringBuilder2.ToString());
		if (((object)val["resCode"]).ToString() != "00")
		{
			ErrMsg = text + "失败 返回值：" + ((object)val["resCode"]).ToString() + "返回信息" + ((object)val["resMsg"]).ToString();
			LogHelper.WriteLog(text, text + "失败 返回值：" + ((object)val["resCode"]).ToString() + "返回信息" + ((object)val["resMsg"]).ToString());
			return false;
		}
		DicParaOut.Add("返回值", ((object)val["resCode"]).ToString());
		DicParaOut.Add("返回信息", ((object)val["resMsg"]).ToString());
		DicParaOut.Add("交易类型", 交易类型);
		DicParaOut.Add("商户号", ((object)val["merchantNo"]).ToString());
		DicParaOut.Add("终端号", ((object)val["terminalNo"]).ToString());
		DicParaOut.Add("交易金额", ((object)val["amt"]).ToString());
		DicParaOut.Add("凭证号", ((object)val["traceNo"]).ToString());
		DicParaOut.Add("系统参考号", ((object)val["refNo"]).ToString());
		DicParaOut.Add("交易日期", ((object)val["date"]).ToString());
		DicParaOut.Add("交易时间", ((object)val["time"]).ToString());
		return true;
	}
}
