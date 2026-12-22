using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Drug.AppUtils;
using Drug.WebAPI.JsonUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Drug.AppWin.Insurance;

public class NationEcCode
{
	public string ErrorMsg = "";

	public static Dictionary<string, string> NameValue = new Dictionary<string, string>();

	public static Dictionary<string, string> FieldValue = new Dictionary<string, string>();

	public string DZPZWebURL = "";

	public string orgId = "";

	public string orgName = "";

	public string businessType = "";

	public string operatorId = "";

	public string operatorName = "";

	public string officeId = "";

	public string officeName = "";

	public string deviceType = "";

	public void Load(string DZPZWebURL, string orgId, string orgName, string businessType, string operatorId, string operatorName, string officeId, string officeName, string deviceType)
	{
		this.DZPZWebURL = DZPZWebURL;
		this.orgId = orgId;
		this.orgName = orgName;
		this.businessType = businessType;
		this.operatorId = operatorId;
		this.operatorName = operatorName;
		this.officeId = officeId;
		this.officeName = officeName;
		this.deviceType = deviceType;
	}

	public void Load(string DZPZWebURL, string orgId, string orgName, string businessType)
	{
		this.DZPZWebURL = DZPZWebURL;
		this.orgId = orgId;
		this.orgName = orgName;
		this.businessType = businessType;
		operatorId = orgId;
		operatorName = orgName;
		officeId = orgId;
		officeName = "内科";
		deviceType = "";
	}

	public void Load(string DZPZWebURL, string orgId, string orgName)
	{
		this.DZPZWebURL = DZPZWebURL;
		this.orgId = orgId;
		this.orgName = orgName;
		businessType = "02121";
		operatorId = orgId;
		operatorName = orgName;
		officeId = orgId;
		officeName = "内科";
		deviceType = "";
	}

	public virtual bool LoadChild()
	{
		return true;
	}

	[DllImport("NationECCode.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, EntryPoint = "NationEcTrans")]
	public static extern IntPtr Read_NationEcCode([MarshalAs(UnmanagedType.LPStr)] StringBuilder EcDZPZWebURL, [MarshalAs(UnmanagedType.LPStr)] StringBuilder inputInfo, [MarshalAs(UnmanagedType.LPStr)] StringBuilder outputInfo);

	private static string RandomData()
	{
		Random random = new Random();
		return random.Next(1000, 10000).ToString();
	}

	public virtual bool Creat_ParaIn(string TransType, string TrasTypeName, string InData, string ExtraData, ref string RetValue)
	{
		bool flag = false;
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~transType$$交易类型_接口类型编码$$CHAR$$[交易类型_接口类型编码]");
			text = stringBuilder.ToString();
			dictionary.Add("机构ID_定点编码", orgId);
			dictionary.Add("交易类型_接口类型编码", TransType);
			JObject paraIn_DataKey = JParaInUtils.GetParaIn_DataKey(TrasTypeName, text, dictionary, ref flag);
			if (!flag)
			{
				ErrorMsg = TrasTypeName + "生成公用入参失败:" + JParaInUtils.ErrorMsg;
				LogHelper.WriteLog(TrasTypeName, ErrorMsg);
				return false;
			}
			if (paraIn_DataKey == null || ((object)paraIn_DataKey).ToString().Trim() == "")
			{
				ErrorMsg = TrasTypeName + "生成公用入参空值！";
				LogHelper.WriteLog(TrasTypeName, ErrorMsg);
				return false;
			}
			paraIn_DataKey.Add("data", (JToken)(object)JObject.Parse(InData));
			if (ExtraData.ToString().Trim() == "")
			{
				paraIn_DataKey.Add("extra", (JToken)null);
			}
			else
			{
				paraIn_DataKey.Add("extra", (JToken)(object)JObject.Parse(ExtraData));
			}
			RetValue = ((JToken)paraIn_DataKey).ToString((Formatting)0, new JsonConverter[0]);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = TrasTypeName + "生成公用入参异常：" + ex.Message;
			LogHelper.WriteLog(TrasTypeName, ErrorMsg);
			return false;
		}
	}

	public virtual bool EcCode_Handle(string TransTypeName, string InData, ref string RetValue)
	{
		LogHelper.WriteLog(TransTypeName + "入参1", InData);
		StringBuilder inputInfo = new StringBuilder(InData);
		StringBuilder stringBuilder = new StringBuilder(4096);
		LogHelper.WriteLog(TransTypeName + "DZPZWebURL", DZPZWebURL);
		StringBuilder ecDZPZWebURL = new StringBuilder(DZPZWebURL);
		try
		{
			LogHelper.WriteLog(TransTypeName + "入参", InData);
			IntPtr ptr = Read_NationEcCode(ecDZPZWebURL, inputInfo, stringBuilder);
			string text = Marshal.PtrToStringAnsi(ptr);
			LogHelper.WriteLog(TransTypeName + "返回值：【" + text + "】出参", stringBuilder.ToString());
			if (text != "0000")
			{
				ErrorMsg = TransTypeName + "执行失败代码：" + text + " 详细信息：" + stringBuilder.ToString();
				LogHelper.WriteLog(TransTypeName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(TransTypeName + "出参1", stringBuilder.ToString());
			RetValue = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ErrorMsg = TransTypeName + "执行异常：" + ex.Message;
			LogHelper.WriteLog(TransTypeName, ErrorMsg);
			return false;
		}
		return true;
	}

	public virtual bool Get_EcValue(string TransType, string TransTypeName, string RetValue, ref string OutData)
	{
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~code$$返回码$$CHAR$$[返回码]~~");
			stringBuilder.Append("message$$返回信息$$CHAR$$[返回信息]~~data$$接口响应参数$$CHAR$$[接口响应参数]~~");
			stringBuilder.Append("extra$$扩展参数$$CHAR$$[扩展参数]");
			text = stringBuilder.ToString();
			if (!JParaOutUtils.GetParaOut_FieldValue(TransTypeName, RetValue, text, dictionary))
			{
				ErrorMsg = TransTypeName + "失败：" + JParaOutUtils.ErrorMsg;
				LogHelper.WriteLog(TransTypeName, ErrorMsg);
				return false;
			}
			if (dictionary["code"].ToString().Trim() != "0")
			{
				ErrorMsg = TransTypeName + "失败：" + dictionary["message"].ToString();
				LogHelper.WriteLog(TransTypeName, ErrorMsg);
				return false;
			}
			if (dictionary["data"].ToString().Trim() == "")
			{
				ErrorMsg = TransTypeName + "返回空信息";
				LogHelper.WriteLog(TransTypeName, ErrorMsg);
				return false;
			}
			OutData = dictionary["data"].ToString().Trim();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = TransTypeName + "解析凭证数据异常：" + ex.Message;
			LogHelper.WriteLog(TransTypeName, ErrorMsg);
			return false;
		}
	}

	public void Show_Dictionary(string TransTypeName, Dictionary<string, string> ParaList)
	{
		ShowForm.ShowMessage(TransTypeName, AccesserHelperUtils.ConvertDictionaryToString(ParaList));
	}

	public virtual bool Ec_Query(bool Check_EcPWD, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string extraData = "";
		string text = "";
		string OutData = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text3 = "ec.query";
		string text4 = "【ec.query】电子凭证二维码解码接口";
		stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~businessType$$用码业务类型$$CHAR$$[用码业务类型]~~");
		stringBuilder.Append("operatorId$$收款员编号$$CHAR$$[收款员编号]~~operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~");
		stringBuilder.Append("officeId$$医保科室编号$$CHAR$$[医保科室编号]~~officeName$$科室名称$$CHAR$$[科室名称]~~");
		stringBuilder.Append("deviceType$$设备类型$$CHAR$$[设备类型]");
		text2 = stringBuilder.ToString();
		dictionary.Add("机构ID_定点编码", orgId);
		dictionary.Add("用码业务类型", businessType);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("设备类型", deviceType);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text4, text2, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text4 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text4, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(text3, text4, paraIn_DataValue, extraData, ref RetValue))
		{
			return false;
		}
		text = "";
		if (!EcCode_Handle(text4, RetValue, ref text))
		{
			return false;
		}
		if (!Get_EcValue(text3, text4, text, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("idNo$$参保人身份证$$CHAR$$[参保人身份证]~~idType$$证件类型$$CHAR$$[证件类型]~~");
		stringBuilder.Append("userName$$参保人姓名$$CHAR$$[参保人姓名]~~ecToken$$令牌$$CHAR$$[令牌]~~");
		stringBuilder.Append("insuOrg$$参保地区编码$$CHAR$$[参保地区编码]~~ecIndexNo$$电子凭证索引号$$CHAR$$[电子凭证索引号]~~");
		stringBuilder.Append("gender$$性别$$CHAR$$[性别]~~birthday$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("nationality$$国籍$$CHAR$$[国籍]~~email$$电子邮箱$$CHAR$$[电子邮箱]~~");
		text2 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text4 + "data解析", OutData, text2, NameValue, FieldValue))
		{
			ErrorMsg = text4 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text4 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("参保人身份证", NameValue["参保人身份证"]);
		ParaList.Add("证件类型", NameValue["证件类型"]);
		ParaList.Add("参保人姓名", NameValue["参保人姓名"]);
		ParaList.Add("令牌", NameValue["令牌"]);
		ParaList.Add("参保地区编码", NameValue["参保地区编码"]);
		ParaList.Add("电子凭证索引号", NameValue["电子凭证索引号"]);
		ParaList.Add("性别", NameValue["性别"]);
		ParaList.Add("出生日期", NameValue["出生日期"]);
		ParaList.Add("国籍", NameValue["国籍"]);
		ParaList.Add("电子邮箱", NameValue["电子邮箱"]);
		ParaList.Add("交易类型", text3);
		ParaList.Add("交易类型名称", text4);
		return true;
	}

	public virtual bool QrCode_Query(bool Check_EcPWD, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string extraData = "";
		string text = "";
		string OutData = "";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text4 = "cn.nhsa.qrcode.get";
		string text5 = "【cn.nhsa.qrcode.get】终端医保电子凭证码解码接口";
		text2 = orgId + "_qrcodeget_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RandomData();
		stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~");
		stringBuilder.Append("businessType$$用码业务类型$$CHAR$$[用码业务类型]~~operatorId$$收款员编号$$CHAR$$[收款员编号]~~");
		stringBuilder.Append("operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~officeId$$医保科室编号$$CHAR$$[医保科室编号]~~");
		stringBuilder.Append("officeName$$科室名称$$CHAR$$[科室名称]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text3 = stringBuilder.ToString();
		dictionary.Add("机构ID_定点编码", orgId);
		dictionary.Add("用码业务类型", businessType);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("设备类型", deviceType);
		dictionary.Add("定点医药机构本次业务流水号", text2);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text5, text3, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text5 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text5, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(text4, text5, paraIn_DataValue, extraData, ref RetValue))
		{
			return false;
		}
		text = "";
		if (!EcCode_Handle(text5, RetValue, ref text))
		{
			return false;
		}
		if (!Get_EcValue(text4, text5, text, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("idNo$$参保人身份证$$CHAR$$[参保人身份证]~~idType$$证件类型$$CHAR$$[证件类型]~~");
		stringBuilder.Append("userName$$参保人姓名$$CHAR$$[参保人姓名]~~ecToken$$令牌$$CHAR$$[令牌]~~");
		stringBuilder.Append("insuOrg$$参保地区编码$$CHAR$$[参保地区编码]~~ecIndexNo$$电子凭证索引号$$CHAR$$[电子凭证索引号]~~");
		stringBuilder.Append("gender$$性别$$CHAR$$[性别]~~birthday$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("nationality$$国籍$$CHAR$$[国籍]~~email$$电子邮箱$$CHAR$$[电子邮箱]~~");
		stringBuilder.Append("extra$$扩展参数$$CHAR$$[扩展参数]");
		text3 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text5 + "data解析", OutData, text3, NameValue, FieldValue))
		{
			ErrorMsg = text5 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text5 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("参保人身份证", NameValue["参保人身份证"]);
		ParaList.Add("证件类型", NameValue["证件类型"]);
		ParaList.Add("参保人姓名", NameValue["参保人姓名"]);
		ParaList.Add("令牌", NameValue["令牌"]);
		ParaList.Add("参保地区编码", NameValue["参保地区编码"]);
		ParaList.Add("电子凭证索引号", NameValue["电子凭证索引号"]);
		ParaList.Add("性别", NameValue["性别"]);
		ParaList.Add("出生日期", NameValue["出生日期"]);
		ParaList.Add("国籍", NameValue["国籍"]);
		ParaList.Add("电子邮箱", NameValue["电子邮箱"]);
		ParaList.Add("扩展参数", NameValue["扩展参数"]);
		ParaList.Add("交易类型", text4);
		ParaList.Add("交易类型名称", text5);
		ParaList.Add("定点医药机构本次业务流水号", text2);
		return true;
	}

	public virtual bool Ec_Pass_Check(string idNo, string idType, string userName, string ecToken, string mdtrtCertType, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string text = "";
		string text2 = "";
		string OutData = "";
		string text3 = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text4 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string transType = "cn.nhsa.ec.pwd";
		string text5 = "【cn.nhsa.ec.pwd】医保电子凭证密码核验接口";
		text3 = orgId + "_ecpwd_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RandomData();
		stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~idNo$$人员证件号码$$CHAR$$[人员证件号码]~~");
		stringBuilder.Append("idType$$人员证件类型$$CHAR$$[人员证件类型]~~userName$$人员姓名$$CHAR$$[人员姓名]~~");
		stringBuilder.Append("businessType$$办理业务类型$$CHAR$$[办理业务类型]~~ecToken$$身份核验令牌$$CHAR$$[身份核验令牌]~~");
		stringBuilder.Append("operatorId$$收款员编号$$CHAR$$[收款员编号]~~operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~");
		stringBuilder.Append("officeId$$医保科室编号$$CHAR$$[医保科室编号]~~officeName$$科室名称$$CHAR$$[科室名称]~~");
		stringBuilder.Append("mdtrtCertType$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		dictionary.Add("机构ID_定点编码", orgId);
		dictionary.Add("人员证件号码", idNo);
		dictionary.Add("人员证件类型", idType);
		dictionary.Add("人员姓名", userName);
		dictionary.Add("办理业务类型", businessType);
		dictionary.Add("身份核验令牌", ecToken);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("就诊凭证类型", mdtrtCertType);
		dictionary.Add("扩展参数", text);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text5, text4, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text5 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text5, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(transType, text5, paraIn_DataValue, text, ref RetValue))
		{
			return false;
		}
		text2 = "";
		if (!EcCode_Handle(text5, RetValue, ref text2))
		{
			return false;
		}
		if (!Get_EcValue(transType, text5, text2, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("pwdFlag$$密码核验结果$$CHAR$$[密码核验结果]~~ecToken$$身份核验令牌$$CHAR$$[身份核验令牌]~~");
		stringBuilder.Append("extra$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text5 + "data解析", OutData, text4, NameValue, FieldValue))
		{
			ErrorMsg = text5 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text5 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("密码核验结果", NameValue["密码核验结果"]);
		ParaList.Add("身份核验令牌", NameValue["身份核验令牌"]);
		ParaList.Add("扩展参数", NameValue["扩展参数"]);
		if (NameValue["密码核验结果"] != "1")
		{
			ErrorMsg = text5 + " 密码输入错误！";
			LogHelper.WriteLog(text5, ErrorMsg);
			return false;
		}
		return true;
	}

	public virtual bool Ec_Auth(bool Check_EcPWD, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string text = "";
		string text2 = "";
		string OutData = "";
		string text3 = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text4 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text5 = "cn.nhsa.ec.auth";
		string text6 = "【cn.nhsa.ec.auth】刷脸获取医保用户身份授权接口";
		text3 = orgId + "_ecauth_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RandomData();
		stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~");
		stringBuilder.Append("businessType$$用码业务类型$$CHAR$$[用码业务类型]~~operatorId$$收款员编号$$CHAR$$[收款员编号]~~");
		stringBuilder.Append("operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~officeId$$医保科室编号$$CHAR$$[医保科室编号]~~");
		stringBuilder.Append("officeName$$科室名称$$CHAR$$[科室名称]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		dictionary.Add("机构ID_定点编码", orgId);
		dictionary.Add("定点医药机构本次业务流水号", text3);
		dictionary.Add("用码业务类型", businessType);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("扩展参数", text);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text6, text4, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text6 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text6, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(text5, text6, paraIn_DataValue, text, ref RetValue))
		{
			return false;
		}
		text2 = "";
		if (!EcCode_Handle(text6, RetValue, ref text2))
		{
			return false;
		}
		if (!Get_EcValue(text5, text6, text2, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("authNo$$实人认证业务流水号$$CHAR$$[实人认证业务流水号]~~outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~");
		stringBuilder.Append("extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text6 + "data解析", OutData, text4, NameValue, FieldValue))
		{
			ErrorMsg = text6 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text6 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("实人认证业务流水号AUTH", NameValue["实人认证业务流水号"]);
		ParaList.Add("定点医药机构本次业务流水号AUTHOUT", NameValue["定点医药机构本次业务流水号"]);
		ParaList.Add("扩展参数AUTH", NameValue["扩展参数"]);
		ParaList.Add("交易类型AUTH", text5);
		ParaList.Add("交易类型名称AUTH", text6);
		ParaList.Add("定点医药机构本次业务流水号AUTHIN", text3);
		if (!Ec_AuthCheck(Check_EcPWD, NameValue["实人认证业务流水号"], ParaList))
		{
			return false;
		}
		return true;
	}

	public virtual bool Ec_AuthCheck(bool Check_EcPWD, string authNo, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string text = "";
		string text2 = "";
		string OutData = "";
		string text3 = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text4 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text5 = "cn.nhsa.auth.check";
		string text6 = "【cn.nhsa.auth.check】刷脸授权获取医保身份接口";
		text3 = orgId + "_ecauthcheck_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RandomData();
		stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~");
		stringBuilder.Append("authNo$$实人认证业务流水号$$CHAR$$[实人认证业务流水号]~~businessType$$用码业务类型$$CHAR$$[用码业务类型]~~");
		stringBuilder.Append("operatorId$$收款员编号$$CHAR$$[收款员编号]~~operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~");
		stringBuilder.Append("officeId$$医保科室编号$$CHAR$$[医保科室编号]~~officeName$$科室名称$$CHAR$$[科室名称]~~");
		stringBuilder.Append("extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		dictionary.Add("机构ID_定点编码", orgId);
		dictionary.Add("定点医药机构本次业务流水号", text3);
		dictionary.Add("实人认证业务流水号", authNo);
		dictionary.Add("用码业务类型", businessType);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("扩展参数", text);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text6, text4, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text6 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text6, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(text5, text6, paraIn_DataValue, text, ref RetValue))
		{
			return false;
		}
		text2 = "";
		if (!EcCode_Handle(text6, RetValue, ref text2))
		{
			return false;
		}
		if (!Get_EcValue(text5, text6, text2, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("authNo$$实人认证业务流水号$$CHAR$$[实人认证业务流水号]~~idNo$$参保人身份证$$CHAR$$[参保人身份证]~~");
		stringBuilder.Append("idType$$证件类型$$CHAR$$[证件类型]~~userName$$参保人姓名$$CHAR$$[参保人姓名]~~");
		stringBuilder.Append("ecToken$$令牌$$CHAR$$[令牌]~~insuOrg$$参保地区编码$$CHAR$$[参保地区编码]~~");
		stringBuilder.Append("ecIndexNo$$电子凭证索引号$$CHAR$$[电子凭证索引号]~~gender$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("birthday$$出生日期$$CHAR$$[出生日期]~~nationality$$国籍$$CHAR$$[国籍]~~");
		stringBuilder.Append("email$$电子邮箱$$CHAR$$[电子邮箱]~~extra$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text6 + "data解析", OutData, text4, NameValue, FieldValue))
		{
			ErrorMsg = text6 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text6 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Add("实人认证业务流水号AUTHCHECK", NameValue["实人认证业务流水号"]);
		ParaList.Add("参保人身份证", NameValue["参保人身份证"]);
		ParaList.Add("证件类型", NameValue["证件类型"]);
		ParaList.Add("参保人姓名", NameValue["参保人姓名"]);
		ParaList.Add("令牌", NameValue["令牌"]);
		ParaList.Add("参保地区编码", NameValue["参保地区编码"]);
		ParaList.Add("电子凭证索引号", NameValue["电子凭证索引号"]);
		ParaList.Add("性别", NameValue["性别"]);
		ParaList.Add("出生日期", NameValue["出生日期"]);
		ParaList.Add("国籍", NameValue["国籍"]);
		ParaList.Add("电子邮箱", NameValue["电子邮箱"]);
		ParaList.Add("扩展参数AUTHCHECK", NameValue["扩展参数"]);
		ParaList.Add("交易类型AUTHCHECK", text5);
		ParaList.Add("交易类型名称AUTHCHECK", text6);
		ParaList.Add("定点医药机构本次业务流水号AUTHCHECKIN", text3);
		ParaList.Add("定点医药机构本次业务流水号", text3);
		return true;
	}

	public virtual bool Cert(bool Check_EcPWD, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string text = "";
		string text2 = "";
		string OutData = "";
		string text3 = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text4 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text5 = "cn.nhsa.cert.get";
		string text6 = "【cn.nhsa.cert.get】身份证读卡器接口";
		text3 = orgId + "_certget_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RandomData();
		stringBuilder.Append("orgId$$机构ID_定点编码$$CHAR$$[机构ID_定点编码]~~outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~");
		stringBuilder.Append("businessType$$用码业务类型$$CHAR$$[用码业务类型]~~operatorId$$收款员编号$$CHAR$$[收款员编号]~~");
		stringBuilder.Append("operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~officeId$$医保科室编号$$CHAR$$[医保科室编号]~~");
		stringBuilder.Append("officeName$$科室名称$$CHAR$$[科室名称]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		dictionary.Add("机构ID_定点编码", orgId);
		dictionary.Add("定点医药机构本次业务流水号", text3);
		dictionary.Add("用码业务类型", businessType);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("扩展参数", text);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text6, text4, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text6 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text6, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(text5, text6, paraIn_DataValue, text, ref RetValue))
		{
			return false;
		}
		text2 = "";
		if (!EcCode_Handle(text6, RetValue, ref text2))
		{
			return false;
		}
		if (!Get_EcValue(text5, text6, text2, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("idNo$$身份证号$$CHAR$$[身份证号]~~userName$$姓名$$CHAR$$[姓名]~~");
		stringBuilder.Append("nation$$民族$$CHAR$$[民族]~~gender$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("birthday$$出生日期$$CHAR$$[出生日期]~~address$$地址$$CHAR$$[地址]~~");
		stringBuilder.Append("photo$$照片$$CHAR$$[照片]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text6 + "data解析", OutData, text4, NameValue, FieldValue))
		{
			ErrorMsg = text6 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text6 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("定点医药机构本次业务流水号CERTIN", text3);
		ParaList.Add("民族", NameValue["民族"]);
		ParaList.Add("地址", NameValue["地址"]);
		ParaList.Add("照片", NameValue["照片"]);
		ParaList.Add("扩展参数CERT", NameValue["扩展参数"]);
		ParaList.Add("交易类型CERT", text5);
		ParaList.Add("交易类型名称CERT", text6);
		if (!CertCheck(Check_EcPWD, NameValue["身份证号"], NameValue["姓名"], ParaList))
		{
			return false;
		}
		return true;
	}

	public virtual bool CertCheck(bool Check_EcPWD, string idNo, string userName, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string text = "";
		string text2 = "";
		string OutData = "";
		string text3 = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text4 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string transType = "cn.nhsa.cert.check";
		string text5 = "【cn.nhsa.cert.check】刷脸核身接口";
		text3 = orgId + "_certcheck_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + RandomData();
		stringBuilder.Append("orgId$$机构ID$$CHAR$$[机构ID]~~idNo$$身份证$$CHAR$$[身份证]~~");
		stringBuilder.Append("userName$$用户姓名$$CHAR$$[用户姓名]~~outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~");
		stringBuilder.Append("businessType$$用码业务类型$$CHAR$$[用码业务类型]~~operatorId$$收款员编号$$CHAR$$[收款员编号]~~");
		stringBuilder.Append("operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~officeId$$医保科室编号$$CHAR$$[医保科室编号]~~");
		stringBuilder.Append("officeName$$科室名称$$CHAR$$[科室名称]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		dictionary.Add("机构ID", orgId);
		dictionary.Add("身份证", idNo);
		dictionary.Add("用户姓名", userName);
		dictionary.Add("定点医药机构本次业务流水号", text3);
		dictionary.Add("用码业务类型", businessType);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("医保科室编号", officeId);
		dictionary.Add("科室名称", officeName);
		dictionary.Add("扩展参数", text);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text5, text4, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text5 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text5, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(transType, text5, paraIn_DataValue, text, ref RetValue))
		{
			return false;
		}
		text2 = "";
		if (!EcCode_Handle(text5, RetValue, ref text2))
		{
			return false;
		}
		if (!Get_EcValue(transType, text5, text2, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~idNo$$参保人身份证$$CHAR$$[参保人身份证]~~");
		stringBuilder.Append("idType$$证件类型$$CHAR$$[证件类型]~~userName$$参保人姓名$$CHAR$$[参保人姓名]~~");
		stringBuilder.Append("ecToken$$令牌$$CHAR$$[令牌]~~insuOrg$$参保地区编码$$CHAR$$[参保地区编码]~~");
		stringBuilder.Append("ecIndexNo$$电子凭证索引号$$CHAR$$[电子凭证索引号]~~gender$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("birthday$$出生日期$$CHAR$$[出生日期]~~nationality$$国籍$$CHAR$$[国籍]~~");
		stringBuilder.Append("email$$电子邮箱$$CHAR$$[电子邮箱]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text4 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text5 + "data解析", OutData, text4, NameValue, FieldValue))
		{
			ErrorMsg = text5 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text5 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Add("定点医药机构本次业务流水号CERTCHECKIN", text3);
		ParaList.Add("定点医药机构本次业务流水号CERTCHECKOUT", NameValue["定点医药机构本次业务流水号"]);
		ParaList.Add("参保人身份证", NameValue["参保人身份证"]);
		ParaList.Add("证件类型", NameValue["证件类型"]);
		ParaList.Add("参保人姓名", NameValue["参保人姓名"]);
		ParaList.Add("令牌", NameValue["令牌"]);
		ParaList.Add("参保地区编码", NameValue["参保地区编码"]);
		ParaList.Add("电子凭证索引号", NameValue["电子凭证索引号"]);
		ParaList.Add("性别", NameValue["性别"]);
		ParaList.Add("出生日期", NameValue["出生日期"]);
		ParaList.Add("国籍", NameValue["国籍"]);
		ParaList.Add("电子邮箱", NameValue["电子邮箱"]);
		ParaList.Add("扩展参数CERTCHECK", NameValue["扩展参数"]);
		return true;
	}

	public virtual bool Settle_Notify(string outBizNo, string medicalSettleState, string authNo, string operatorId, string operatorName, string totalFee, string bizType, string idNo, string userName, string setlTime, string medicalSettleNo, string ownAmt, string hifAmt, string acctAmt, string hifpAmt, string hifmiAmt, string cvlservAmt, string maAmt, string hosPreAmt, string medOverLmtAmt, string mafAmt, string cvlservDedcAmt, string balance, Dictionary<string, string> ParaList)
	{
		string RetValue = "";
		string extraData = "";
		string text = "";
		string OutData = "";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text3 = "cn.nhsa.settle.notify";
		string text4 = "【cn.nhsa.settle.notify】结算结果通知接口";
		stringBuilder.Append("outBizNo$$核身或者刷脸的医疗机构业务流水号$$CHAR$$[核身或者刷脸的医疗机构业务流水号]~~medicalSettleState$$医保自费结算状态$$CHAR$$[医保自费结算状态]~~");
		stringBuilder.Append("authNo$$实人认证业务流水号$$CHAR$$[实人认证业务流水号]~~operatorId$$收款员编号$$CHAR$$[收款员编号]~~");
		stringBuilder.Append("operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~totalFee$$总费用$$CHAR$$[总费用]~~");
		stringBuilder.Append("bizType$$业务场景$$CHAR$$[业务场景]~~idNo$$身份证$$CHAR$$[身份证]~~");
		stringBuilder.Append("userName$$姓名$$CHAR$$[姓名]~~setlTime$$结算时间$$CHAR$$[结算时间]~~");
		stringBuilder.Append("hospitalName$$定点机构名称$$CHAR$$[定点机构名称]~~medicalSettleNo$$医保单据流水号$$CHAR$$[医保单据流水号]~~");
		stringBuilder.Append("ownAmt$$自费费用$$CHAR$$[自费费用]~~hifAmt$$医保报销费用$$CHAR$$[医保报销费用]~~");
		stringBuilder.Append("acctAmt$$个人帐户支出$$CHAR$$[个人帐户支出]~~hifpAmt$$统筹基金支出$$CHAR$$[统筹基金支出]~~");
		stringBuilder.Append("hifmiAmt$$大额医疗保险支出$$CHAR$$[大额医疗保险支出]~~cvlservAmt$$公务员补助$$CHAR$$[公务员补助]~~");
		stringBuilder.Append("maAmt$$医疗救助$$CHAR$$[医疗救助]~~hosPreAmt$$单病种定点医疗机构垫支$$CHAR$$[单病种定点医疗机构垫支]~~");
		stringBuilder.Append("medOverLmtAmt$$药品超标扣款金额$$CHAR$$[药品超标扣款金额]~~mafAmt$$扶贫救助$$CHAR$$[扶贫救助]~~");
		stringBuilder.Append("cvlservDedcAmt$$历史起付公务员返还$$CHAR$$[历史起付公务员返还]~~balance$$帐户余额$$CHAR$$[帐户余额]");
		text2 = stringBuilder.ToString();
		dictionary.Add("核身或者刷脸的医疗机构业务流水号", outBizNo);
		dictionary.Add("医保自费结算状态", medicalSettleState);
		dictionary.Add("实人认证业务流水号", authNo);
		dictionary.Add("收款员编号", operatorId);
		dictionary.Add("收款员姓名", operatorName);
		dictionary.Add("总费用", TryGetAbsoluteValue(totalFee));
		dictionary.Add("业务场景", "drugStore");
		dictionary.Add("身份证", idNo);
		dictionary.Add("姓名", userName);
		dictionary.Add("结算时间", setlTime);
		dictionary.Add("定点机构名称", orgName);
		dictionary.Add("医保单据流水号", medicalSettleNo);
		dictionary.Add("自费费用", TryGetAbsoluteValue(totalFee));
		dictionary.Add("医保报销费用", TryGetAbsoluteValue(hifAmt));
		dictionary.Add("个人帐户支出", TryGetAbsoluteValue(acctAmt));
		dictionary.Add("统筹基金支出", TryGetAbsoluteValue(hifpAmt));
		dictionary.Add("大额医疗保险支出", TryGetAbsoluteValue(hifmiAmt));
		dictionary.Add("公务员补助", TryGetAbsoluteValue(cvlservAmt));
		dictionary.Add("医疗救助", TryGetAbsoluteValue(maAmt));
		dictionary.Add("单病种定点医疗机构垫支", TryGetAbsoluteValue(hosPreAmt));
		dictionary.Add("药品超标扣款金额", TryGetAbsoluteValue(medOverLmtAmt));
		dictionary.Add("扶贫救助", TryGetAbsoluteValue(mafAmt));
		dictionary.Add("历史起付公务员返还", TryGetAbsoluteValue(cvlservDedcAmt));
		dictionary.Add("帐户余额", balance);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text4, text2, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text4 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text4, ErrorMsg);
			return false;
		}
		if (!Creat_ParaIn(text3, text4, paraIn_DataValue, extraData, ref RetValue))
		{
			return false;
		}
		text = "";
		if (!EcCode_Handle(text4, RetValue, ref text))
		{
			return false;
		}
		if (!Get_EcValue(text3, text4, text, ref OutData))
		{
			return false;
		}
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("outBizNo$$定点医药机构本次业务流水号$$CHAR$$[定点医药机构本次业务流水号]~~extData$$扩展参数$$CHAR$$[扩展参数]");
		text2 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text4 + "data解析", OutData, text2, NameValue, FieldValue))
		{
			ErrorMsg = text4 + "data解析失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text4 + "data解析", ErrorMsg);
			return false;
		}
		ParaList.Clear();
		dictionary.Add("定点医药机构本次业务流水号", NameValue["定点医药机构本次业务流水号"]);
		dictionary.Add("扩展参数", NameValue["扩展参数"]);
		ParaList.Add("交易类型", text3);
		ParaList.Add("交易类型名称", text4);
		return true;
	}

	public string TryGetAbsoluteValue(string input)
	{
		double num = 0.0;
		if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return Math.Abs(result).ToString();
		}
		return "0";
	}
}
