using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Drug.AppUtils;
using Drug.WebAPI.JsonUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Drug.AppWin.Insurance;

public class InsureParaIn
{
	public static string AppOrgID = "";

	public static string OprCode = "";

	public static string ErrorMsg = "";

	public static Dictionary<string, string> InputKey = new Dictionary<string, string>();

	private static string RandomData()
	{
		Random random = new Random();
		return random.Next(1000, 10000).ToString();
	}

	private static bool GetParaInValue(string FOprName, string 交易编号, string ParaValue, ref string RetValue)
	{
		bool flag = false;
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string value = InputKey["定点医药机构编号"] + DateTime.Now.ToString("yyyyMMddHHmmss") + RandomData();
		string value2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("infno$$交易编号$$CHAR$$[交易编号]~~msgid$$发送方报文ID$$CHAR$$[发送方报文ID]~~");
		stringBuilder.Append("insuplc_admdvs$$参保地医保区划代码$$CHAR$$[参保地医保区划代码]~~mdtrtarea_admvs$$就医地医保区划代码$$CHAR$$[就医地医保区划代码]~~");
		stringBuilder.Append("recer_sys_code$$接收方系统代码$$CHAR$$[接收方系统代码]~~cainfo$$数字签名信息$$CHAR$$[数字签名信息]~~");
		stringBuilder.Append("dev_no$$设备编号$$CHAR$$[设备编号]~~dev_safe_info$$设备安全信息$$CHAR$$[设备安全信息]~~");
		stringBuilder.Append("signtype$$签名类型$$CHAR$$[签名类型]~~infver$$接口版本号$$CHAR$$[接口版本号]~~");
		stringBuilder.Append("opter_type$$经办人类别$$CHAR$$[经办人类别]~~opter$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~inf_time$$交易时间$$CHAR$$[交易时间]~~");
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~");
		stringBuilder.Append("sign_no$$签到流水号$$CHAR$$[签到流水号]~~fixmedins_soft_fcty$$定点医药机构软件厂商全称$$CHAR$$[定点医药机构软件厂商全称]");
		text = stringBuilder.ToString();
		dictionary.Add("交易编号", 交易编号);
		dictionary.Add("发送方报文ID", value);
		dictionary.Add("参保地医保区划代码", InputKey["参保地医保区划代码"]);
		dictionary.Add("就医地医保区划代码", InputKey["就医地医保区划代码"]);
		dictionary.Add("接收方系统代码", InputKey["接收方系统代码"]);
		dictionary.Add("数字签名信息", InputKey["数字签名信息"]);
		dictionary.Add("设备编号", InputKey["设备编号"]);
		dictionary.Add("设备安全信息", InputKey["设备安全信息"]);
		dictionary.Add("签名类型", InputKey["签名类型"]);
		dictionary.Add("接口版本号", InputKey["接口版本号"]);
		dictionary.Add("经办人类别", InputKey["经办人类别"]);
		dictionary.Add("经办人", InputKey["经办人"]);
		dictionary.Add("经办人姓名", InputKey["经办人姓名"]);
		dictionary.Add("交易时间", value2);
		dictionary.Add("定点医药机构编号", InputKey["定点医药机构编号"]);
		dictionary.Add("定点医药机构名称", InputKey["定点医药机构名称"]);
		dictionary.Add("签到流水号", InputKey["签到流水号"]);
		dictionary.Add("定点医药机构软件厂商全称", InputKey["定点医药机构软件厂商全称"]);
		JObject paraIn_DataKey = JParaInUtils.GetParaIn_DataKey(FOprName, text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = FOprName + "生成公用入参失败:" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		if (paraIn_DataKey == null || ((object)paraIn_DataKey).ToString().Trim() == "")
		{
			ErrorMsg = FOprName + "生成公用入参空值！";
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		paraIn_DataKey.Add("input", (JToken)(object)JObject.Parse(ParaValue));
		RetValue = ((JToken)paraIn_DataKey).ToString((Formatting)0, new JsonConverter[0]);
		return true;
	}

	public static bool 签到_9001(string Mac地址, string IP地址, string 操作员编号, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "签到_9001";
		stringBuilder.Append("mac$$MAC地址$$CHAR$$[MAC地址]~~ip$$IP地址$$CHAR$$[IP地址]~~");
		stringBuilder.Append("opter_no$$操作员编号$$CHAR$$[操作员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("MAC地址", Mac地址);
		dictionary.Add("IP地址", IP地址);
		dictionary.Add("操作员编号", 操作员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("signIn", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "9001", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 签退_9002(string 操作员编号, string 签到流水号, ref string DataValue)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "签退_9002";
		stringBuilder.Append("opter_no$$操作员编号$$CHAR$$[操作员编号]~~sign_no$$签到流水号$$CHAR$$[签到流水号]");
		text = stringBuilder.ToString();
		dictionary.Add("签到流水号", 签到流水号);
		dictionary.Add("操作员编号", 操作员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("signOut", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "9002", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 字典表查询_1901(string 字典类型, string 父字典键值, string 行政区划, string 查询日期, string 有效标志, ref string DataValue)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "字典表查询_1901";
		stringBuilder.Append("type$$字典类型$$CHAR$$[字典类型]~~parentValue$$父字典键值$$CHAR$$[父字典键值]~~");
		stringBuilder.Append("admdvs$$行政区划$$CHAR$$[行政区划]~~date$$查询日期$$CHAR$$[查询日期]~~");
		stringBuilder.Append("valiFlag$$有效标志$$CHAR$$[有效标志]~~vali_flag$$有效标志$$CHAR$$[有效标志]");
		text = stringBuilder.ToString();
		dictionary.Add("字典类型", 字典类型);
		dictionary.Add("父字典键值", 父字典键值);
		dictionary.Add("行政区划", 行政区划);
		dictionary.Add("查询日期", 查询日期);
		dictionary.Add("有效标志", 有效标志);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1901", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构信息获取1201(string 定点医疗服务机构类型, string 定点医药机构编号, string 定点医药机构名称, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医药机构信息获取1201";
		stringBuilder.Append("fixmedins_type$$定点医疗服务机构类型$$CHAR$$[定点医疗服务机构类型]~~fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~");
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]");
		text = stringBuilder.ToString();
		dictionary.Add("定点医疗服务机构类型", 定点医疗服务机构类型);
		dictionary.Add("定点医药机构名称", 定点医药机构名称);
		dictionary.Add("定点医药机构编号", 定点医药机构编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("medinsinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1201", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医执人员信息查询_5102(string 执业人员分类, string 人员证件类型, string 证件号码, string 执业人员姓名, string 执业人员代码, ref string DataValue)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医执人员信息查询_5102";
		stringBuilder.Append("prac_psn_type$$执业人员分类$$CHAR$$[执业人员分类]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~prac_psn_name$$执业人员姓名$$CHAR$$[执业人员姓名]~~");
		stringBuilder.Append("prac_psn_code$$执业人员代码$$CHAR$$[执业人员代码]");
		text = stringBuilder.ToString();
		dictionary.Add("执业人员分类", 执业人员分类);
		dictionary.Add("人员证件类型", 人员证件类型);
		dictionary.Add("证件号码", 证件号码);
		dictionary.Add("执业人员姓名", 执业人员姓名);
		dictionary.Add("执业人员代码", 执业人员代码);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5102", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 人员信息获取_1101(string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 开始时间, string 人员证件类型, string 证件号码, string 人员姓名, string 输出信息, string 签名信息, ref string DataValue)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "人员信息获取_1101";
		stringBuilder.Append("mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~");
		stringBuilder.Append("card_sn$$卡识别码$$CHAR$$[卡识别码]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]");
		if (就诊凭证类型 == "03" || 就诊凭证类型 == "02")
		{
			stringBuilder.Append("~~orgin_card_info$$输出信息$$CHAR$$[输出信息]~~sign$$签名信息$$CHAR$$[签名信息]");
			dictionary.Add("输出信息", 输出信息);
			dictionary.Add("签名信息", 签名信息);
		}
		text = stringBuilder.ToString();
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("卡识别码", 卡识别码);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("人员证件类型", 人员证件类型);
		dictionary.Add("证件号码", 证件号码);
		dictionary.Add("人员姓名", 人员姓名);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1101", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 社保卡密码校验_90991(string 医药机构编码, string 人员编号, string 社保卡密码, string 社会保障卡卡号, ref string DataValue)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "社保卡密码校验_90991";
		stringBuilder.Append("fixmedins_code$$医药机构编码$$CHAR$$[医药机构编码]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("card_pwd$$社保卡密码$$CHAR$$[社保卡密码]~~sscno$$社会保障卡卡号$$CHAR$$[社会保障卡卡号]");
		text = stringBuilder.ToString();
		dictionary.Add("医药机构编码", 医药机构编码);
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("社保卡密码", 社保卡密码);
		dictionary.Add("社会保障卡卡号", 社会保障卡卡号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "90991", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 人员信息获取_1101_银海(string 交易类型, string 读卡类型, string 定点医药机构编号, string 定点医药机构名称, string 业务类型, string 经办人编码, string 经办人姓名, string 经办人类别, string 科室编码, string 科室名称, string 就医地行政区划代码, string 设备编号, string 设备安全信息, string 数字签名信息, string 签名类型, string 接口版本号, string 交易时间, string 交易签到流水号, string 开始时间, ref string DataValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "人员信息获取_1101_银海";
		stringBuilder.Append("trns_type$$交易类型$$CHAR$$[交易类型]~~read_way$$读卡类型$$CHAR$$[读卡类型]~~");
		stringBuilder.Append("medins_no$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_no$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~businessType$$业务类型$$CHAR$$[业务类型]~~");
		stringBuilder.Append("opter$$经办人编码$$CHAR$$[经办人编码]~~opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~");
		stringBuilder.Append("opter_type$$经办人类别$$CHAR$$[经办人类别]~~dept_no$$科室编码$$CHAR$$[科室编码]~~");
		stringBuilder.Append("dept_name$$科室名称$$CHAR$$[科室名称]~~mdtrtarea_admvs$$就医地行政区划代码$$CHAR$$[就医地行政区划代码]~~");
		stringBuilder.Append("dev_no$$设备编号$$CHAR$$[设备编号]~~dev_safe_info$$设备安全信息$$CHAR$$[设备安全信息]~~");
		stringBuilder.Append("cainfo$$数字签名信息$$CHAR$$[数字签名信息]~~signtype$$签名类型$$CHAR$$[签名类型]~~");
		stringBuilder.Append("infver$$接口版本号$$CHAR$$[接口版本号]~~inf_time$$交易时间$$CHAR$$[交易时间]~~");
		stringBuilder.Append("sign_no$$交易签到流水号$$CHAR$$[交易签到流水号]~~begntime$$开始时间$$CHAR$$[开始时间]");
		text = stringBuilder.ToString();
		dictionary.Add("交易类型", 交易类型);
		dictionary.Add("读卡类型", 读卡类型);
		dictionary.Add("定点医药机构编号", 定点医药机构编号);
		dictionary.Add("定点医药机构名称", 定点医药机构名称);
		dictionary.Add("业务类型", 业务类型);
		dictionary.Add("经办人编码", 经办人编码);
		dictionary.Add("经办人姓名", 经办人姓名);
		dictionary.Add("经办人类别", 经办人类别);
		dictionary.Add("科室编码", 科室编码);
		dictionary.Add("科室名称", 科室名称);
		dictionary.Add("就医地行政区划代码", 就医地行政区划代码);
		dictionary.Add("设备编号", 设备编号);
		dictionary.Add("设备安全信息", 设备安全信息);
		dictionary.Add("数字签名信息", 数字签名信息);
		dictionary.Add("签名类型", 签名类型);
		dictionary.Add("接口版本号", 接口版本号);
		dictionary.Add("交易时间", 交易时间);
		dictionary.Add("交易签到流水号", 交易签到流水号);
		dictionary.Add("开始时间", 开始时间);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		DataValue = paraIn_DataValue;
		return true;
	}

	public static bool 待遇享受检查_2001(string 人员编号, string 险种类型, string 定点医药机构编号, string 医疗类别, string 开始时间, string 结束时间, string 病种编码, string 病种名称, string 手术操作代码, string 手术操作名称, string 生育类别, string 计划生育手术类别, string 参保地医保区划, ref string DataValue)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "待遇享受检查_2001";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("begntime$$开始时间$$CHAR$$[开始时间]~~endtime$$结束时间$$CHAR$$[结束时间]~~");
		stringBuilder.Append("dise_codg$$病种编码$$CHAR$$[病种编码]~~dise_name$$病种名称$$CHAR$$[病种名称]~~");
		stringBuilder.Append("oprn_oprt_code$$手术操作代码$$CHAR$$[手术操作代码]~~oprn_oprt_name$$手术操作名称$$CHAR$$[手术操作名称]~~");
		stringBuilder.Append("matn_type$$生育类别$$CHAR$$[生育类别]~~birctrl_type$$计划生育手术类别$$CHAR$$[计划生育手术类别]~~insuplc_admdvs$$参保地医保区划$$CHAR$$[参保地医保区划]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("险种类型", 险种类型);
		dictionary.Add("定点医药机构编号", 定点医药机构编号);
		dictionary.Add("医疗类别", 医疗类别);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("结束时间", 结束时间);
		dictionary.Add("病种编码", 病种编码);
		dictionary.Add("病种名称", 病种名称);
		dictionary.Add("手术操作代码", 手术操作代码);
		dictionary.Add("手术操作名称", 手术操作名称);
		dictionary.Add("生育类别", 生育类别);
		dictionary.Add("计划生育手术类别", 计划生育手术类别);
		dictionary.Add("参保地医保区划", 参保地医保区划);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "2001", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 就诊信息查询_5201(string 人员编号, string 开始时间, string 结束时间, string 医疗类别, string 就诊ID, ref string DataValue)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "就诊信息查询_5201";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("endtime$$结束时间$$CHAR$$[结束时间]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("结束时间", 结束时间);
		dictionary.Add("医疗类别", 医疗类别);
		dictionary.Add("就诊ID", 就诊ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5201", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 诊断信息查询_5202(string 人员编号, string 就诊ID, ref string DataValue)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "诊断信息查询_5202";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~psn_no$$人员编号$$CHAR$$[人员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("就诊ID", 就诊ID);
		dictionary.Add("人员编号", 人员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5202", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 慢特病用药记录查询_5205(string 人员编号, string 开始时间, string 结束时间, ref string DataValue)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "慢特病用药记录查询_5205";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("endtime$$结束时间$$CHAR$$[结束时间]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("结束时间", 结束时间);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5205", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 累计信息查询_5206(string 人员编号, string 累计年月, ref string DataValue)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "累计信息查询_5206";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~cum_ym$$累计年月$$CHAR$$[累计年月]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("累计年月", 累计年月);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5206", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 慢特病备案查询_5301(string 人员编号, ref string DataValue)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "慢特病备案查询_5301";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5301", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 人员定点信息查询_5302(string 人员编号, string 业务申请类型, ref string DataValue)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "人员定点信息查询_5302";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~biz_appy_type$$业务申请类型$$CHAR$$[业务申请类型]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("业务申请类型", 业务申请类型);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5302", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 目录对照上传_3301(bool DataArray, DataRow ItemRow, ref string DataValue)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "目录对照上传_3301";
		stringBuilder.Append("fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("aprvno$$批准文号$$CHAR$$[批准文号]~~dosform$$剂型$$CHAR$$[剂型]~~");
		stringBuilder.Append("exct_cont$$除外内容$$CHAR$$[除外内容]~~item_cont$$项目内涵$$CHAR$$[项目内涵]~~");
		stringBuilder.Append("prcunt$$计价单位$$CHAR$$[计价单位]~~spec$$规格$$CHAR$$[规格]~~");
		stringBuilder.Append("pacspec$$包装规格$$CHAR$$[包装规格]~~memo$$备注$$CHAR$$[备注]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		if (DataArray)
		{
			JObject val = JObject.Parse(paraIn_DataValue);
			JArray val2 = new JArray();
			val2.Add((JToken)(object)val);
			JObject val3 = new JObject();
			val3.Add("data", (JToken)(object)val2);
			paraIn_DataValue = ((object)val3).ToString();
		}
		else
		{
			JObject val4 = new JObject();
			val4.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
			paraIn_DataValue = ((object)val4).ToString();
		}
		if (!GetParaInValue(text2, "3301", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 目录对照撤销_3302(string 定点医药机构编号, DataRow ItemRow, ref string DataValue)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "目录对照撤销_3302";
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]");
		text = stringBuilder.ToString();
		text = text.Replace("[定点医药机构编号]", 定点医药机构编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3302", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品盘存_3501(DataRow ItemRow, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品盘存_3501";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~rx_flag$$处方药标志$$CHAR$$[处方药标志]~~");
		stringBuilder.Append("invdate$$盘存日期$$CHAR$$[盘存日期]~~inv_cnt$$库存数量$$DECIMAL$$[库存数量]~~");
		stringBuilder.Append("manu_lotnum$$生产批号$$CHAR$$[生产批号]~~fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~");
		stringBuilder.Append("manu_date$$生产日期$$CHAR$$[生产日期]~~expy_end$$有效期止$$CHAR$$[有效期止]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("invinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3501", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品库存变更_3502(DataRow ItemRow, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品库存变更_3502";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~inv_chg_type$$库存变更类型$$CHAR$$[库存变更类型]~~");
		stringBuilder.Append("fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~");
		stringBuilder.Append("fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~pric$$单价$$DECIMAL$$[单价]~~");
		stringBuilder.Append("cnt$$数量$$DECIMAL$$[数量]~~rx_flag$$处方药标志$$CHAR$$[处方药标志]~~");
		stringBuilder.Append("inv_chg_time$$库存变更时间$$CHAR$$[库存变更时间]~~inv_chg_opter_name$$库存变更经办人姓名$$CHAR$$[库存变更经办人姓名]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~trdn_flag$$拆零标志$$CHAR$$[拆零标志]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("invinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3502", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品采购_3503(DataRow ItemRow, ref string DataValue)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品采购_3503";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~dynt_no$$随货单号$$CHAR$$[随货单号]~~");
		stringBuilder.Append("fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~spler_name$$供应商名称$$CHAR$$[供应商名称]~~");
		stringBuilder.Append("spler_pmtno$$供应商许可证号$$CHAR$$[供应商许可证号]~~manu_lotnum$$生产批号$$CHAR$$[生产批号]~~");
		stringBuilder.Append("prodentp_Name$$生产厂家名称$$CHAR$$[生产厂家名称]~~aprvno$$批准文号$$CHAR$$[批准文号]~~");
		stringBuilder.Append("manu_date$$生产日期$$CHAR$$[生产日期]~~expy_end$$有效期止$$CHAR$$[有效期止]~~");
		stringBuilder.Append("finl_trns_pric$$最终成交单价$$DECIMAL$$[最终成交单价]~~purc_retn_cnt$$采购退货数量$$DECIMAL$$[采购退货数量]~~");
		stringBuilder.Append("purc_invo_codg$$采购发票编码$$CHAR$$[采购发票编码]~~purc_invo_no$$采购发票号$$CHAR$$[采购发票号]~~");
		stringBuilder.Append("rx_flag$$处方药标志$$CHAR$$[处方药标志]~~purc_retn_stoin_time$$采购退货入库时间$$CHAR$$[采购退货入库时间]~~");
		stringBuilder.Append("purc_retn_opter_name$$采购退货经办人姓名$$CHAR$$[采购退货经办人姓名]~~prod_geay_flag$$商品赠送标志$$CHAR$$[商品赠送标志]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("purcinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3503", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品采购退货_3504(DataRow ItemRow, ref string DataValue)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品采购退货_3504";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~");
		stringBuilder.Append("spler_name$$供应商名称$$CHAR$$[供应商名称]~~spler_pmtno$$供应商许可证号$$CHAR$$[供应商许可证号]~~");
		stringBuilder.Append("manu_date$$生产日期$$CHAR$$[生产日期]~~expy_end$$有效期止$$CHAR$$[有效期止]~~");
		stringBuilder.Append("finl_trns_pric$$最终成交单价$$DECIMAL$$[最终成交单价]~~purc_retn_cnt$$采购退货数量$$DECIMAL$$[采购退货数量]~~");
		stringBuilder.Append("purc_invo_codg$$采购发票编码$$CHAR$$[采购发票编码]~~purc_invo_no$$采购发票号$$CHAR$$[采购发票号]~~");
		stringBuilder.Append("rx_flag$$处方药标志$$CHAR$$[处方药标志]~~purc_retn_stoin_time$$采购退货入库时间$$CHAR$$[采购退货入库时间]~~");
		stringBuilder.Append("purc_retn_opter_name$$采购退货经办人姓名$$CHAR$$[采购退货经办人姓名]~~memo$$备注$$CHAR$$[备注]~~");
		stringBuilder.Append("medins_prod_purc_no$$商品采购流水号$$CHAR$$[商品采购流水号]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("purcinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3504", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品销售_3505(DataRow ItemRow, ref string DataValue)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品销售_3505";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~");
		stringBuilder.Append("prsc_dr_cert_type$$开方医师证件类型$$CHAR$$[开方医师证件类型]~~prsc_dr_certno$$开方医师证件号码$$CHAR$$[开方医师证件号码]~~");
		stringBuilder.Append("prsc_dr_name$$开方医师姓名$$CHAR$$[开方医师姓名]~~phar_cert_type$$药师证件类型$$CHAR$$[药师证件类型]~~");
		stringBuilder.Append("phar_certno$$药师证件号码$$CHAR$$[药师证件号码]~~phar_name$$药师姓名$$CHAR$$[药师姓名]~~");
		stringBuilder.Append("phar_prac_cert_no$$药师执业资格证号$$CHAR$$[药师执业资格证号]~~hi_feesetl_type$$医保费用结算类型$$CHAR$$[医保费用结算类型]~~");
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~mdtrt_sn$$就医流水号$$CHAR$$[就医流水号]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~psn_name$$人员姓名$$CHAR$$[人员姓名]~~");
		stringBuilder.Append("manu_lotnum$$生产批号$$CHAR$$[生产批号]~~manu_date$$生产日期$$CHAR$$[生产日期]~~");
		stringBuilder.Append("expy_end$$有效期止$$CHAR$$[有效期止]~~rx_flag$$处方药标志$$CHAR$$[处方药标志]~~");
		stringBuilder.Append("trdn_flag$$拆零标志$$CHAR$$[拆零标志]~~finl_trns_pric$$最终成交单价$$DECIMAL$$[最终成交单价]~~");
		stringBuilder.Append("rxno$$处方号$$CHAR$$[处方号]~~rx_circ_flag$$外购处方标志$$CHAR$$[外购处方标志]~~");
		stringBuilder.Append("rtal_docno$$零售单据号$$CHAR$$[零售单据号]~~stoout_no$$销售出库单据号$$CHAR$$[销售出库单据号]~~");
		stringBuilder.Append("bchno$$批次号$$CHAR$$[批次号]~~drug_trac_codg$$药品追溯码$$CHAR$$[药品追溯码]~~");
		stringBuilder.Append("drug_prod_barc$$药品条形码$$CHAR$$[药品条形码]~~shelf_posi$$货架位$$CHAR$$[货架位]~~");
		stringBuilder.Append("sel_retn_cnt$$销售退货数量$$DECIMAL$$[销售退货数量]~~sel_retn_time$$销售退货时间$$CHAR$$[销售退货时间]~~");
		stringBuilder.Append("sel_retn_opter_name$$销售退货经办人姓名$$CHAR$$[销售退货经办人姓名]~~memo$$备注$$CHAR$$[备注]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("selinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3505", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品销售退货_3506(DataRow ItemRow, ref string DataValue)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品销售退货_3506";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~");
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~manu_lotnum$$生产批号$$CHAR$$[生产批号]~~");
		stringBuilder.Append("manu_date$$生产日期$$CHAR$$[生产日期]~~expy_end$$有效期止$$CHAR$$[有效期止]~~");
		stringBuilder.Append("rx_flag$$处方药标志$$CHAR$$[处方药标志]~~trdn_flag$$拆零标志$$CHAR$$[拆零标志]~~");
		stringBuilder.Append("finl_trns_pric$$最终成交单价$$DECIMAL$$[最终成交单价]~~sel_retn_cnt$$销售退货数量$$DECIMAL$$[销售退货数量]~~");
		stringBuilder.Append("sel_retn_time$$销售退货时间$$CHAR$$[销售退货时间]~~sel_retn_opter_name$$销售退货经办人姓名$$CHAR$$[销售退货经办人姓名]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~medins_prod_sel_no$$商品销售流水号$$CHAR$$[商品销售流水号]~~mdtrtSn$$就医流水号$$CHAR$$[就医流水号]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("selinfo", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3506", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 商品信息删除_3507(DataRow ItemRow, ref string DataValue)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		bool flag = false;
		string text2 = "商品信息删除_3507";
		stringBuilder.Append("fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~inv_data_type$$进销存数据类型$$CHAR$$[进销存数据类型]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3507", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 文件下载版本号(string 交易编号, string 版本号, ref string DataValue)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "文件下载版本号";
		stringBuilder.Clear();
		stringBuilder.Append("ver$$版本号$$CHAR$$[版本号]");
		text = stringBuilder.ToString();
		dictionary.Add("版本号", 版本号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, 交易编号, paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 文件上传_9101(string FOprName, string 文件数据, string 文件名, string 医药机构编号, ref string DataValue)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = true;
		string text2 = "";
		stringBuilder.Clear();
		stringBuilder.Append("in$$文件数据$$CHAR$$[文件数据]~~filename$$文件名$$CHAR$$[文件名]~~");
		stringBuilder.Append("fixmedins_code$$医药机构编号$$CHAR$$[医药机构编号]");
		text = stringBuilder.ToString();
		dictionary.Add("文件数据", 文件数据);
		dictionary.Add("文件名", 文件名);
		dictionary.Add("医药机构编号", 医药机构编号);
		text2 = " {      \"in\": " + 文件数据 + ",      \"filename\": \"" + 文件名 + "\",      \"fixmedins_code\": \"" + 医药机构编号 + "\"    } ";
		if (!flag)
		{
			ErrorMsg = FOprName + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("fsUploadIn", (JToken)(object)JObject.Parse(text2));
		text2 = ((JToken)val).ToString((Formatting)0, new JsonConverter[0]);
		if (!GetParaInValue(FOprName, "9101", text2, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 文件上传_9101_DQ(string FOprName, string 文件数据, string 文件名, string 医药机构编号, ref string DataValue)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "";
		stringBuilder.Clear();
		stringBuilder.Append("in$$文件数据$$CHAR$$[文件数据]~~filename$$文件名$$CHAR$$[文件名]~~");
		stringBuilder.Append("fixmedins_code$$医药机构编号$$CHAR$$[医药机构编号]");
		text = stringBuilder.ToString();
		dictionary.Add("文件数据", 文件数据);
		dictionary.Add("文件名", 文件名);
		dictionary.Add("医药机构编号", 医药机构编号);
		text2 = JParaInUtils.GetParaIn_DataValue(FOprName + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = FOprName + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("fsUploadIn", (JToken)(object)JObject.Parse(text2));
		text2 = ((object)val).ToString();
		if (!GetParaInValue(FOprName, "9101", text2, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 文件下载_9102(string DLoadName, string 文件查询号, string 文件名, string 医药机构编号, ref string DataValue)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "文件下载_9102【" + DLoadName + "】";
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no$$文件查询号$$CHAR$$[文件查询号]~~filename$$文件名$$CHAR$$[文件名]~~");
		stringBuilder.Append("fixmedins_code$$医药机构编号$$CHAR$$[医药机构编号]");
		text = stringBuilder.ToString();
		dictionary.Add("文件查询号", 文件查询号);
		dictionary.Add("文件名", 文件名);
		dictionary.Add("医药机构编号", 医药机构编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("fsDownloadIn", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "9102", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 民族药品目录查询_1304(string 医疗目录编码, string 通用名编号, string 药品通用名, string 药品商品名, string 注册名称, string 中草药名称, string 药材名称, string 有效标志, string 唯一记录号, string 版本号, string 版本名称, string 经办开始时间, string 经办结束时间, string 更新时间, string 当前页数, string 本页数据量, ref string DataValue)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "民族药品目录查询_1304";
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~genname_codg$$通用名编号$$CHAR$$[通用名编号]~~");
		stringBuilder.Append("drug_genname$$药品通用名$$CHAR$$[药品通用名]~~drug_prodname$$药品商品名$$CHAR$$[药品商品名]~~");
		stringBuilder.Append("reg_name$$注册名称$$CHAR$$[注册名称]~~tcmherb_name$$中草药名称$$CHAR$$[中草药名称]~~");
		stringBuilder.Append("mlms_name$$药材名称$$CHAR$$[药材名称]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("rid$$唯一记录号$$CHAR$$[唯一记录号]~~ver$$版本号$$CHAR$$[版本号]~~");
		stringBuilder.Append("ver_name$$版本名称$$CHAR$$[版本名称]~~opt_begn_time$$经办开始时间$$CHAR$$[经办开始时间]~~");
		stringBuilder.Append("opt_end_time$$经办结束时间$$CHAR$$[经办结束时间]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("page_num$$当前页数$$INT$$[当前页数]~~page_size$$本页数据量$$INT$$[本页数据量]");
		text = stringBuilder.ToString();
		dictionary.Add("医疗目录编码", 医疗目录编码);
		dictionary.Add("通用名编号", 通用名编号);
		dictionary.Add("药品通用名", 药品通用名);
		dictionary.Add("药品商品名", 药品商品名);
		dictionary.Add("注册名称", 注册名称);
		dictionary.Add("中草药名称", 中草药名称);
		dictionary.Add("药材名称", 药材名称);
		dictionary.Add("有效标志", 有效标志);
		dictionary.Add("唯一记录号", 唯一记录号);
		dictionary.Add("版本号", 版本号);
		dictionary.Add("版本名称", 版本名称);
		dictionary.Add("经办开始时间", 经办开始时间);
		dictionary.Add("经办结束时间", 经办结束时间);
		dictionary.Add("更新时间", 更新时间);
		dictionary.Add("当前页数", 当前页数);
		dictionary.Add("本页数据量", 本页数据量);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1304", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医保目录信息查询_1312(string 查询时间点, string 医保目录编码, string 参保机构医保区划, string 开始日期, string 医保目录名称, string 五笔助记码, string 拼音助记码, string 医疗收费项目类别, string 收费项目等级, string 限制使用标志, string 目录类别, string 医疗使用标志, string 生育使用标志, string 医保目录使用类别, string 限复方使用类型, string 有效标志, string 更新时间, string 当前页数, string 本页数据量, ref string DataValue)
	{
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医保目录信息查询_1312";
		stringBuilder.Append("query_date$$查询时间点$$CHAR$$[查询时间点]~~hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~");
		stringBuilder.Append("insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("hilist_name$$医保目录名称$$CHAR$$[医保目录名称]~~wubi$$五笔助记码$$CHAR$$[五笔助记码]~~");
		stringBuilder.Append("pinyin$$拼音助记码$$CHAR$$[拼音助记码]~~med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~");
		stringBuilder.Append("chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~lmt_used_flag$$限制使用标志$$CHAR$$[限制使用标志]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_use_flag$$医疗使用标志$$CHAR$$[医疗使用标志]~~");
		stringBuilder.Append("matn_used_flag$$生育使用标志$$CHAR$$[生育使用标志]~~hilist_use_type$$医保目录使用类别$$CHAR$$[医保目录使用类别]~~");
		stringBuilder.Append("lmt_cpnd_type$$限复方使用类型$$CHAR$$[限复方使用类型]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("updt_time$$更新时间$$CHAR$$[更新时间]~~page_num$$当前页数$$INT$$[当前页数]~~");
		stringBuilder.Append("page_size$$本页数据量$$INT$$[本页数据量]");
		text = stringBuilder.ToString();
		dictionary.Add("查询时间点", 查询时间点);
		dictionary.Add("医保目录编码", 医保目录编码);
		dictionary.Add("参保机构医保区划", 参保机构医保区划);
		dictionary.Add("开始日期", 开始日期);
		dictionary.Add("医保目录名称", 医保目录名称);
		dictionary.Add("五笔助记码", 五笔助记码);
		dictionary.Add("拼音助记码", 拼音助记码);
		dictionary.Add("医疗收费项目类别", 医疗收费项目类别);
		dictionary.Add("收费项目等级", 收费项目等级);
		dictionary.Add("限制使用标志", 限制使用标志);
		dictionary.Add("目录类别", 目录类别);
		dictionary.Add("医疗使用标志", 医疗使用标志);
		dictionary.Add("生育使用标志", 生育使用标志);
		dictionary.Add("医保目录使用类别", 医保目录使用类别);
		dictionary.Add("限复方使用类型", 限复方使用类型);
		dictionary.Add("有效标志", 有效标志);
		dictionary.Add("更新时间", 更新时间);
		dictionary.Add("当前页数", 当前页数);
		dictionary.Add("本页数据量", 本页数据量);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1312", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗目录与医保目录匹配信息查询_1316(string 查询时间点, string 定点医药机构目录编号, string 医保目录编码, string 目录类别, string 参保机构医保区划, string 开始日期, string 有效标志, string 更新时间, string 当前页数, string 本页数据量, ref string DataValue)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医疗目录与医保目录匹配信息查询_1316";
		stringBuilder.Append("query_date$$查询时间点$$CHAR$$[查询时间点]~~medins_list_codg$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~list_type$$目录类别$$CHAR$$[目录类别]~~");
		stringBuilder.Append("insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("vali_flag$$有效标志$$CHAR$$[有效标志]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("page_num$$当前页数$$CHAR$$[当前页数]~~page_size$$本页数据量$$INT$$[本页数据量]");
		text = stringBuilder.ToString();
		dictionary.Add("查询时间点", 查询时间点);
		dictionary.Add("定点医药机构目录编号", 定点医药机构目录编号);
		dictionary.Add("医保目录编码", 医保目录编码);
		dictionary.Add("目录类别", 目录类别);
		dictionary.Add("参保机构医保区划", 参保机构医保区划);
		dictionary.Add("开始日期", 开始日期);
		dictionary.Add("有效标志", 有效标志);
		dictionary.Add("更新时间", 更新时间);
		dictionary.Add("当前页数", 当前页数);
		dictionary.Add("本页数据量", 本页数据量);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1316", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构目录匹配信息查询_1317(string 查询时间点, string 定点医药机构编号, string 定点医药机构目录编号, string 定点医药机构目录名称, string 参保机构医保区划, string 目录类别, string 医疗目录编码, string 开始日期, string 有效标志, string 更新时间, string 当前页数, string 本页数据量, ref string DataValue)
	{
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医药机构目录匹配信息查询_1317";
		stringBuilder.Append("query_date$$查询时间点$$CHAR$$[查询时间点]~~fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~");
		stringBuilder.Append("medins_list_codg$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~medins_list_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~");
		stringBuilder.Append("insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~list_type$$目录类别$$CHAR$$[目录类别]~~");
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("vali_flag$$有效标志$$CHAR$$[有效标志]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("page_num$$当前页数$$CHAR$$[当前页数]~~page_size$$本页数据量$$CHAR$$[本页数据量]");
		text = stringBuilder.ToString();
		dictionary.Add("查询时间点", 查询时间点);
		dictionary.Add("定点医药机构编号", 定点医药机构编号);
		dictionary.Add("定点医药机构目录编号", 定点医药机构目录编号);
		dictionary.Add("定点医药机构目录名称", 定点医药机构目录名称);
		dictionary.Add("参保机构医保区划", 参保机构医保区划);
		dictionary.Add("目录类别", 目录类别);
		dictionary.Add("医疗目录编码", 医疗目录编码);
		dictionary.Add("开始日期", 开始日期);
		dictionary.Add("有效标志", 有效标志);
		dictionary.Add("更新时间", 更新时间);
		dictionary.Add("当前页数", 当前页数);
		dictionary.Add("本页数据量", 本页数据量);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1317", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医保目录限价信息查询_1318(string 查询时间点, string 医保目录编码, string 医保目录限价类型, string 医保目录超限处理方式, string 参保机构医保区划, string 开始日期, string 结束日期, string 有效标志, string 唯一记录号, string 表名, string 统筹区, string 更新时间, string 当前页数, string 本页数据量, ref string DataValue)
	{
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医保目录限价信息查询_1318";
		stringBuilder.Append("query_date$$查询时间点$$CHAR$$[查询时间点]~~hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~");
		stringBuilder.Append("hilist_lmtpric_type$$医保目录限价类型$$CHAR$$[医保目录限价类型]~~overlmt_dspo_way$$医保目录超限处理方式$$CHAR$$[医保目录超限处理方式]~~");
		stringBuilder.Append("insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("enddate$$结束日期$$CHAR$$[结束日期]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("rid$$唯一记录号$$CHAR$$[唯一记录号]~~tabname$$表名$$CHAR$$[表名]~~");
		stringBuilder.Append("poolarea_no$$统筹区$$CHAR$$[统筹区]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("page_num$$当前页数$$INT$$[当前页数]~~page_size$$本页数据量$$INT$$[本页数据量]");
		text = stringBuilder.ToString();
		dictionary.Add("查询时间点", 查询时间点);
		dictionary.Add("医保目录编码", 医保目录编码);
		dictionary.Add("医保目录限价类型", 医保目录限价类型);
		dictionary.Add("医保目录超限处理方式", 医保目录超限处理方式);
		dictionary.Add("参保机构医保区划", 参保机构医保区划);
		dictionary.Add("开始日期", 开始日期);
		dictionary.Add("结束日期", 结束日期);
		dictionary.Add("有效标志", 有效标志);
		dictionary.Add("唯一记录号", 唯一记录号);
		dictionary.Add("表名", 表名);
		dictionary.Add("统筹区", 统筹区);
		dictionary.Add("更新时间", 更新时间);
		dictionary.Add("当前页数", 当前页数);
		dictionary.Add("本页数据量", 本页数据量);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1318", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医保目录先自付比例信息查询_1319(string 查询时间点, string 医保目录编码, string 医保目录自付比例人员类别, string 目录自付比例类别, string 参保机构医保区划, string 开始日期, string 结束日期, string 有效标志, string 唯一记录号, string 表名, string 统筹区, string 更新时间, string 当前页数, string 本页数据量, ref string DataValue)
	{
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医保目录先自付比例信息查询_1319";
		stringBuilder.Append("query_date$$查询时间点$$CHAR$$[查询时间点]~~hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~");
		stringBuilder.Append("selfpay_prop_psn_type$$医保目录自付比例人员类别$$CHAR$$[医保目录自付比例人员类别]~~selfpay_prop_type$$目录自付比例类别$$CHAR$$[目录自付比例类别]~~");
		stringBuilder.Append("insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("enddate$$结束日期$$CHAR$$[结束日期]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("rid$$唯一记录号$$CHAR$$[唯一记录号]~~tabname$$表名$$CHAR$$[表名]~~");
		stringBuilder.Append("poolarea_no$$统筹区$$CHAR$$[统筹区]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("page_num$$当前页数$$INT$$[当前页数]~~page_size$$本页数据量$$INT$$[本页数据量]");
		text = stringBuilder.ToString();
		dictionary.Add("查询时间点", 查询时间点);
		dictionary.Add("医保目录编码", 医保目录编码);
		dictionary.Add("医保目录自付比例人员类别", 医保目录自付比例人员类别);
		dictionary.Add("目录自付比例类别", 目录自付比例类别);
		dictionary.Add("参保机构医保区划", 参保机构医保区划);
		dictionary.Add("开始日期", 开始日期);
		dictionary.Add("结束日期", 结束日期);
		dictionary.Add("有效标志", 有效标志);
		dictionary.Add("唯一记录号", 唯一记录号);
		dictionary.Add("表名", 表名);
		dictionary.Add("统筹区", 统筹区);
		dictionary.Add("更新时间", 更新时间);
		dictionary.Add("当前页数", 当前页数);
		dictionary.Add("本页数据量", 本页数据量);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "1319", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药店预结算_2101(string 人员编号, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource, string 基本信息, string 签名信息, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药店预结算_2101";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("dise_codg$$病种编码$$CHAR$$[病种编码]~~dise_name$$病种名称$$CHAR$$[病种名称]~~");
		stringBuilder.Append("acct_used_flag$$个人账户使用标志$$CHAR$$[个人账户使用标志]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("医疗费总额", 医疗费总额);
		dictionary.Add("险种类型", 险种类型);
		dictionary.Add("病种编码", 病种编码);
		dictionary.Add("病种名称", 病种名称);
		dictionary.Add("个人账户使用标志", 个人账户使用标志);
		dictionary.Add("医疗类别", 医疗类别);
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < DataSource.Rows.Count; i++)
		{
			if (DataSource.Rows.Count > 0)
			{
				if (i != 0)
				{
					stringBuilder2.Append(",");
				}
				stringBuilder2.Append("{\"med_list_codg\":\u00a0\"" + DataSource.Rows[i]["医疗目录编码"].ToString() + "\",\"drug_dosunt\":\u00a0\"" + DataSource.Rows[i]["药品单位"].ToString() + "\",\"hosp_appr_flag\":\u00a0\"1\"}");
			}
			else
			{
				stringBuilder2.Append("{\"med_list_codg\":\u00a0\"" + DataSource.Rows[i]["医疗目录编码"].ToString() + "\",\"drug_dosunt\":\u00a0\"" + DataSource.Rows[i]["药品单位"].ToString() + "\",\"hosp_appr_flag\":\u00a0\"1\"}");
			}
		}
		string text4 = "{\"fee_detl_ext\":[" + stringBuilder2.ToString() + "],\"new_dual_channel\":\"1\"}";
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "druginfo", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		JObject val3 = JObject.Parse(text4);
		val2.Add("hcard_basinfo", JToken.op_Implicit(基本信息));
		val2.Add("hcard_chkinfo", JToken.op_Implicit(签名信息));
		val2.Add("expContent", (JToken)(object)val3);
		val.Add("druginfo", (JToken)(object)val2);
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~rxno$$处方号$$CHAR$$[处方号]~~");
		stringBuilder.Append("rx_circ_flag$$外购处方标志$$CHAR$$[外购处方标志]~~fee_ocur_time$$费用发生时间$$CHAR$$[费用发生时间]~~");
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~");
		stringBuilder.Append("det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~cnt$$数量$$DECIMAL$$[数量]~~");
		stringBuilder.Append("pric$$单价$$DECIMAL$$[单价]~~sin_dos_dscr$$单次剂量描述$$CHAR$$[单次剂量描述]~~");
		stringBuilder.Append("used_frqu_dscr$$使用频次描述$$CHAR$$[使用频次描述]~~prd_days$$周期天数$$DECIMAL$$[周期天数]~~");
		stringBuilder.Append("medc_way_dscr$$用药途径描述$$CHAR$$[用药途径描述]~~bilg_dr_codg$$开单医生编码$$CHAR$$[开单医生编码]~~");
		stringBuilder.Append("bilg_dr_name$$开单医师姓名$$CHAR$$[开单医师姓名]~~tcmdrug_used_way$$中药使用方式$$CHAR$$[中药使用方式]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "drugdetail", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val4 = JArray.Parse(paraIn_DataValue2);
		val.Add("drugdetail", (JToken)(object)val4);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "2101", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药店结算_2102(string 人员编号, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 发票号, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource, string 基本信息, string 签名信息, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药店结算_2102";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~invono$$发票号$$CHAR$$[发票号]~~");
		stringBuilder.Append("insutype$$险种类型$$CHAR$$[险种类型]~~dise_codg$$病种编码$$CHAR$$[病种编码]~~");
		stringBuilder.Append("dise_name$$病种名称$$CHAR$$[病种名称]~~acct_used_flag$$个人账户使用标志$$CHAR$$[个人账户使用标志]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("mcs_trac_cnt$$耗材追溯码数量$$CHAR$$[耗材追溯码数量]~~minpacunt_drug_trac_cnt$$最小包装追溯码数量$$CHAR$$[最小包装追溯码数量]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("医疗费总额", 医疗费总额);
		dictionary.Add("发票号", 发票号);
		dictionary.Add("险种类型", 险种类型);
		dictionary.Add("病种编码", 病种编码);
		dictionary.Add("病种名称", 病种名称);
		dictionary.Add("个人账户使用标志", 个人账户使用标志);
		dictionary.Add("医疗类别", 医疗类别);
		string value = DataSource.Compute("SUM(结算应上传追溯码数量)", "目录类别='101'and 拆零标志='0'").ToString();
		string value2 = DataSource.Compute("SUM(结算应上传追溯码数量)", "目录类别='301'and 拆零标志='0'").ToString();
		dictionary.Add("耗材追溯码数量", value2);
		dictionary.Add("最小包装追溯码数量", value);
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < DataSource.Rows.Count; i++)
		{
			if (DataSource.Rows.Count > 0)
			{
				if (i != 0)
				{
					stringBuilder2.Append(",");
				}
				stringBuilder2.Append("{\"med_list_codg\":\u00a0\"" + DataSource.Rows[i]["医疗目录编码"].ToString() + "\",\"drug_dosunt\":\u00a0\"" + DataSource.Rows[i]["药品单位"].ToString() + "\",\"hosp_appr_flag\":\u00a0\"1\"}");
			}
			else
			{
				stringBuilder2.Append("{\"med_list_codg\":\u00a0\"" + DataSource.Rows[i]["医疗目录编码"].ToString() + "\",\"drug_dosunt\":\u00a0\"" + DataSource.Rows[i]["药品单位"].ToString() + "\",\"hosp_appr_flag\":\u00a0\"1\"}");
			}
		}
		string text4 = "{\"fee_detl_ext\":[" + stringBuilder2.ToString() + "],\"new_dual_channel\":\"1\"}";
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "druginfo", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		JObject val3 = JObject.Parse(text4);
		val2.Add("hcard_basinfo", JToken.op_Implicit(基本信息));
		val2.Add("hcard_chkinfo", JToken.op_Implicit(签名信息));
		val2.Add("expContent", (JToken)(object)val3);
		val.Add("druginfo", (JToken)(object)val2);
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~rxno$$处方号$$CHAR$$[处方号]~~");
		stringBuilder.Append("rx_circ_flag$$外购处方标志$$CHAR$$[外购处方标志]~~fee_ocur_time$$费用发生时间$$CHAR$$[费用发生时间]~~");
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~");
		stringBuilder.Append("det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~cnt$$数量$$DECIMAL$$[数量]~~");
		stringBuilder.Append("pric$$单价$$DECIMAL$$[单价]~~sin_dos_dscr$$单次剂量描述$$CHAR$$[单次剂量描述]~~");
		stringBuilder.Append("used_frqu_dscr$$使用频次描述$$CHAR$$[使用频次描述]~~prd_days$$周期天数$$DECIMAL$$[周期天数]~~");
		stringBuilder.Append("medc_way_dscr$$用药途径描述$$CHAR$$[用药途径描述]~~bilg_dr_codg$$开单医生编码$$CHAR$$[开单医生编码]~~");
		stringBuilder.Append("bilg_dr_name$$开单医师姓名$$CHAR$$[开单医师姓名]~~tcmdrug_used_way$$中药使用方式$$CHAR$$[中药使用方式]~~drug_trac_info$$追溯码节点信息$$CHAR$$[追溯码节点信息]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "drugdetail", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val4 = JArray.Parse(paraIn_DataValue2);
		foreach (JObject item in val4)
		{
			JObject val5 = item;
			JArray val6 = JArray.Parse(((object)val5["drug_trac_info"]).ToString());
			val5["drug_trac_info"] = (JToken)(object)val6;
		}
		val.Add("drugdetail", (JToken)(object)val4);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "2102", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药店结算撤销_2103(string 结算ID, string 就诊ID, string 人员编号, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药店结算撤销_2103";
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("结算ID", 结算ID);
		dictionary.Add("就诊ID", 就诊ID);
		dictionary.Add("人员编号", 人员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "2103", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 冲正交易_2601(string 人员编号, string 原发送方报文ID, string 原交易编号, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "冲正交易_2601";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~omsgid$$原发送方报文ID$$CHAR$$[原发送方报文ID]~~");
		stringBuilder.Append("oinfno$$原交易编号$$CHAR$$[原交易编号]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("原发送方报文ID", 原发送方报文ID);
		dictionary.Add("原交易编号", 原交易编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "2601", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 结算信息查询_5203(string 人员编号, string 结算ID, string 就诊ID, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "结算信息查询_5203";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~setl_id$$结算ID$$CHAR$$[结算ID]~~");
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("结算ID", 结算ID);
		dictionary.Add("就诊ID", 就诊ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5203", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 费用明细查询_5204(string 人员编号, string 结算ID, string 就诊ID, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "费用明细查询_5204";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~setl_id$$结算ID$$CHAR$$[结算ID]~~");
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("结算ID", 结算ID);
		dictionary.Add("就诊ID", 就诊ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "5204", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构费用结算对总账_3201(string 险种, string 清算类别, string 结算经办机构, string 对账开始日期, string 对账结束日期, string 医疗费总额, string 基金支付总额, string 个人账户支付金额, string 定点医药机构结算笔数, ref string DataValue)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医药机构费用结算对总账_3201";
		stringBuilder.Append("insutype$$险种$$CHAR$$[险种]~~clr_type$$清算类别$$CHAR$$[清算类别]~~");
		stringBuilder.Append("setl_optins$$结算经办机构$$CHAR$$[结算经办机构]~~stmt_begndate$$对账开始日期$$CHAR$$[对账开始日期]~~");
		stringBuilder.Append("stmt_enddate$$对账结束日期$$CHAR$$[对账结束日期]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~acct_pay$$个人账户支付金额$$DECIMAL$$[个人账户支付金额]~~");
		stringBuilder.Append("fixmedins_setl_cnt$$定点医药机构结算笔数$$CHAR$$[定点医药机构结算笔数]");
		text = stringBuilder.ToString();
		dictionary.Add("险种", 险种);
		dictionary.Add("清算类别", 清算类别);
		dictionary.Add("结算经办机构", 结算经办机构);
		dictionary.Add("对账开始日期", 对账开始日期);
		dictionary.Add("对账结束日期", 对账结束日期);
		dictionary.Add("医疗费总额", 医疗费总额);
		dictionary.Add("基金支付总额", 基金支付总额);
		dictionary.Add("个人账户支付金额", 个人账户支付金额);
		dictionary.Add("定点医药机构结算笔数", 定点医药机构结算笔数);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3201", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构费用结算对明细账_3202(string 结算经办机构, string 文件查询号, string 对账开始日期, string 对账结束日期, string 医疗费总额, string 基金支付总额, string 现金支付金额, string 定点医药机构结算笔数, string 清算类别, ref string DataValue)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医药机构费用结算对明细账_3202";
		stringBuilder.Append("setl_optins$$结算经办机构$$CHAR$$[结算经办机构]~~file_qury_no$$文件查询号$$CHAR$$[文件查询号]~~");
		stringBuilder.Append("stmt_begndate$$对账开始日期$$CHAR$$[对账开始日期]~~stmt_enddate$$对账结束日期$$CHAR$$[对账结束日期]~~");
		stringBuilder.Append("medfee_sumamt$$医疗费总额$$CHAR$$[医疗费总额]~~fund_pay_sumamt$$基金支付总额$$CHAR$$[基金支付总额]~~");
		stringBuilder.Append("cash_payamt$$现金支付金额$$CHAR$$[现金支付金额]~~fixmedins_setl_cnt$$定点医药机构结算笔数$$CHAR$$[定点医药机构结算笔数]~~");
		stringBuilder.Append("clr_type$$清算类别$$CHAR$$[清算类别]");
		text = stringBuilder.ToString();
		dictionary.Add("结算经办机构", 结算经办机构);
		dictionary.Add("文件查询号", 文件查询号);
		dictionary.Add("对账开始日期", 对账开始日期);
		dictionary.Add("对账结束日期", 对账结束日期);
		dictionary.Add("医疗费总额", 医疗费总额);
		dictionary.Add("基金支付总额", 基金支付总额);
		dictionary.Add("现金支付金额", 现金支付金额);
		dictionary.Add("定点医药机构结算笔数", 定点医药机构结算笔数);
		dictionary.Add("清算类别", 清算类别);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3202", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗保障基金结算清单信息上传_4101(Dictionary<string, string> MainKey, DataTable 基金支付信息, DataTable 门诊慢特病诊断信息, DataTable 住院诊断信息, DataTable 收费项目信息, DataTable 手术操作信息, DataTable 重症监护信息, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医疗保障基金结算清单信息上传_4101";
		string text3 = "";
		JObject val = new JObject();
		MainKey["呼吸机使用时长"] = "";
		MainKey["颅脑损伤患者入院前昏迷时长"] = "";
		MainKey["颅脑损伤患者入院后昏迷时长"] = "";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~setl_id$$结算ID$$CHAR$$[结算ID]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~");
		stringBuilder.Append("hi_setl_lv$$医保结算等级$$CHAR$$[医保结算等级]~~hi_no$$医保编号$$CHAR$$[医保编号]~~");
		stringBuilder.Append("medcasno$$病案号$$CHAR$$[病案号]~~dcla_time$$申报时间$$CHAR$$[申报时间]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~gend$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("brdy$$出生日期$$CHAR$$[出生日期]~~age$$年龄$$INT$$[年龄]~~");
		stringBuilder.Append("ntly$$国籍$$CHAR$$[国籍]~~nwb_age$$年龄$$INT$$[年龄]~~");
		stringBuilder.Append("naty$$民族$$CHAR$$[民族]~~patn_cert_type$$患者证件类别$$CHAR$$[患者证件类别]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~prfs$$职业$$CHAR$$[职业]~~");
		stringBuilder.Append("curr_addr$$现住址$$CHAR$$[现住址]~~emp_name$$单位名称$$CHAR$$[单位名称]~~");
		stringBuilder.Append("emp_addr$$单位地址$$CHAR$$[单位地址]~~emp_tel$$单位电话$$CHAR$$[单位电话]~~");
		stringBuilder.Append("poscode$$邮编$$CHAR$$[邮编]~~coner_name$$联系人姓名$$CHAR$$[联系人姓名]~~");
		stringBuilder.Append("patn_rlts$$与患者关系$$CHAR$$[与患者关系]~~coner_addr$$联系人地址$$CHAR$$[联系人地址]~~");
		stringBuilder.Append("coner_tel$$联系人电话$$CHAR$$[联系人电话]~~hi_type$$医保类型$$CHAR$$[医保类型]~~");
		stringBuilder.Append("insuplc$$参保地$$CHAR$$[参保地]~~sp_psn_type$$特殊人员类型$$CHAR$$[特殊人员类型]~~");
		stringBuilder.Append("nwb_adm_type$$新生儿入院类型$$CHAR$$[新生儿入院类型]~~nwb_bir_wt$$新生儿出生体重$$DECIMAL$$[新生儿出生体重]~~");
		stringBuilder.Append("nwb_adm_wt$$新生儿入院体重$$DECIMAL$$[新生儿入院体重]~~opsp_diag_caty$$门诊慢特病诊断科别$$CHAR$$[门诊慢特病诊断科别]~~");
		stringBuilder.Append("opsp_mdtrt_date$$门诊慢特病就诊日期$$CHAR$$[门诊慢特病就诊日期]~~ipt_med_type$$住院医疗类型$$CHAR$$[住院医疗类型]~~");
		stringBuilder.Append("adm_way$$入院途径$$CHAR$$[入院途径]~~trt_type$$治疗类别$$CHAR$$[治疗类别]~~");
		stringBuilder.Append("adm_time$$入院时间$$CHAR$$[入院时间]~~adm_caty$$入院科别$$CHAR$$[入院科别]~~");
		stringBuilder.Append("refldept_dept$$转科科别$$CHAR$$[转科科别]~~dscg_time$$出院时间$$CHAR$$[出院时间]~~");
		stringBuilder.Append("dscg_caty$$出院科别$$CHAR$$[出院科别]~~act_ipt_days$$实际住院天数$$INT$$[实际住院天数]~~");
		stringBuilder.Append("otp_wm_dise$$门急诊西医诊断$$CHAR$$[门急诊西医诊断]~~wm_dise_code$$西医诊断疾病代码$$CHAR$$[西医诊断疾病代码]~~");
		stringBuilder.Append("otp_tcm_dise$$门急诊中医诊断$$CHAR$$[门急诊中医诊断]~~tcm_dise_code$$中医诊断代码$$CHAR$$[中医诊断代码]~~");
		stringBuilder.Append("diag_code_cnt$$诊断代码计数$$INT$$[诊断代码计数]~~maindiag_flag$$主诊断标志$$CHAR$$[主诊断标志]~~");
		stringBuilder.Append("oprn_oprt_code_cnt$$手术操作代码计数$$INT$$[手术操作代码计数]~~vent_used_dura$$呼吸机使用时长$$CHAR$$[呼吸机使用时长]~~");
		stringBuilder.Append("pwcry_bfadm_coma_dura$$颅脑损伤患者入院前昏迷时长$$CHAR$$[颅脑损伤患者入院前昏迷时长]~~pwcry_afadm_coma_dura$$颅脑损伤患者入院后昏迷时长$$CHAR$$[颅脑损伤患者入院后昏迷时长]~~");
		stringBuilder.Append("bld_cat$$输血品种$$CHAR$$[输血品种]~~bld_amt$$输血量$$INT$$[输血量]~~");
		stringBuilder.Append("bld_unt$$输血计量单位$$CHAR$$[输血计量单位]~~spga_nurscare_days$$特级护理天数$$INT$$[特级护理天数]~~");
		stringBuilder.Append("lv1_nurscare_days$$一级护理天数$$INT$$[一级护理天数]~~scd_nurscare_days$$二级护理天数$$INT$$[二级护理天数]~~");
		stringBuilder.Append("lv3_nurscare_days$$三级护理天数$$INT$$[三级护理天数]~~dscg_way$$离院方式$$CHAR$$[离院方式]~~");
		stringBuilder.Append("acp_medins_name$$拟接收机构名称$$CHAR$$[拟接收机构名称]~~acp_optins_code$$拟接收机构代码$$CHAR$$[拟接收机构代码]~~");
		stringBuilder.Append("bill_code$$票据代码$$CHAR$$[票据代码]~~bill_no$$票据号码$$CHAR$$[票据号码]~~");
		stringBuilder.Append("biz_sn$$业务流水号$$CHAR$$[业务流水号]~~days_rinp_flag_31$$出院天内再住院计划标志$$CHAR$$[出院天内再住院计划标志]~~");
		stringBuilder.Append("days_rinp_pup_31$$出院天内再住院目的$$CHAR$$[出院天内再住院目的]~~chfpdr_name$$主诊医师姓名$$CHAR$$[主诊医师姓名]~~");
		stringBuilder.Append("chfpdr_code$$主诊医师代码$$CHAR$$[主诊医师代码]~~setl_begn_date$$结算开始日期$$CHAR$$[结算开始日期]~~");
		stringBuilder.Append("setl_end_date$$结算结束日期$$CHAR$$[结算结束日期]~~psn_selfpay$$个人自付$$DECIMAL$$[个人自付]~~");
		stringBuilder.Append("psn_ownpay$$个人自费$$DECIMAL$$[个人自费]~~acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~");
		stringBuilder.Append("psn_cashpay$$个人现金支付$$DECIMAL$$[个人现金支付]~~hi_paymtd$$医保支付方式$$CHAR$$[医保支付方式]~~");
		stringBuilder.Append("hsorg$$医保机构$$CHAR$$[医保机构]~~hsorg_opter$$医保机构经办人$$CHAR$$[医保机构经办人]~~");
		stringBuilder.Append("medins_fill_dept$$医疗机构填报部门$$CHAR$$[医疗机构填报部门]~~medins_fill_psn$$医疗机构填报人$$CHAR$$[医疗机构填报人]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		foreach (KeyValuePair<string, string> item in MainKey)
		{
			dictionary.Add(item.Key, item.Value);
		}
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "结算清单信息-setlinfo", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		val.Add("setlinfo", (JToken)(object)val2);
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "基金支付信息-drugdetail", text, 基金支付信息, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val3 = JArray.Parse(paraIn_DataValue2);
		val.Add("payinfo", (JToken)(object)val3);
		val.Add("opspdiseinfo", (JToken)null);
		stringBuilder.Clear();
		stringBuilder.Append("diag_type$$诊断类别$$CHAR$$[主诊断标志]~~diag_code$$诊断代码$$CHAR$$[诊断代码]~~");
		stringBuilder.Append("diag_name$$诊断名称$$CHAR$$[诊断名称]~~adm_cond_type$$入院病情类型$$CHAR$$1~~");
		stringBuilder.Append("maindiag_flag$$主诊断标志$$CHAR$$[主诊断标志]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue3 = JParaInUtils.GetParaIn_DataValue(text2 + "住院诊断信息-diseinfo", text, 住院诊断信息, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val4 = JArray.Parse(paraIn_DataValue3);
		val.Add("diseinfo", (JToken)(object)val4);
		stringBuilder.Clear();
		val.Add("iteminfo", (JToken)null);
		val.Add("oprninfo", (JToken)null);
		val.Add("icuinfo", (JToken)null);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "4101A", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 结算信息撤销_90306(string 人员编号, string 结算ID, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text2 = "结算信息撤销_90306";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~setl_id$$结算ID$$CHAR$$[结算ID]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("结算ID", 结算ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "查询信息-data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		val.Add("data", (JToken)(object)val2);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "4103", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗保障基金结算清单信息状态修改_4102(DataTable 状态信息, ref string DataValue)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string text = "";
		string text2 = "医疗保障基金结算清单信息状态修改_4102";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~setl_id$$结算ID$$CHAR$$[结算ID]~~stas_type$$审核状态$$CHAR$$1");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "审核状态信息-stastinfo", text, 状态信息, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val2 = JArray.Parse(paraIn_DataValue);
		val.Add("stastinfo", (JToken)(object)val2);
		JObject val3 = new JObject();
		val3.Add("data", (JToken)(object)val);
		text3 = ((object)val3).ToString();
		if (!GetParaInValue(text2, "4102", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗保障基金结算清单信息查询_4103(string 人员编号, string 结算ID, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "医疗保障基金结算清单信息查询_4103";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~setl_id$$结算ID$$CHAR$$[结算ID]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("结算ID", 结算ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "查询信息-data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		val.Add("data", (JToken)(object)val2);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "4103", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方查询_7202(string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 人员证件类型, string 证件号码, string 定点医疗机构处方编号, string 参保地医保区划, string 终端IP, string 操作人ID, string 操作人姓名, string 操作机构, ref string DataValue)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方查询_7202";
		stringBuilder.Append("mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~");
		stringBuilder.Append("card_sn$$卡识别码$$CHAR$$[卡识别码]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~hosp_rxno$$定点医疗机构处方编号$$CHAR$$[定点医疗机构处方编号]~~insuplc_admdvs$$参保地医保区划$$CHAR$$[参保地医保区划]~~");
		stringBuilder.Append("ip_info$$终端IP$$CHAR$$[终端IP]~~opter$$操作人ID$$CHAR$$[操作人ID]~~");
		stringBuilder.Append("opter_name$$操作人姓名$$CHAR$$[操作人姓名]~~optins$$操作机构$$CHAR$$[操作机构]");
		text = stringBuilder.ToString();
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("卡识别码", 卡识别码);
		dictionary.Add("人员证件类型", 人员证件类型);
		dictionary.Add("证件号码", 证件号码);
		dictionary.Add("定点医疗机构处方编号", 定点医疗机构处方编号);
		dictionary.Add("参保地医保区划", 参保地医保区划);
		dictionary.Add("终端IP", 终端IP);
		dictionary.Add("操作人ID", 操作人ID);
		dictionary.Add("操作人姓名", 操作人姓名);
		dictionary.Add("操作机构", 操作机构);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "7202", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方下载_7203(string 电子处方令牌, string 医保处方授权编号, string 参保地医保区划, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方下载_7203";
		stringBuilder.Append("epc_token$$电子处方令牌$$CHAR$$[电子处方令牌]~~auth_rxno$$医保处方授权编号$$CHAR$$[医保处方授权编号]~~");
		stringBuilder.Append("insuplc_admdvs$$参保地医保区划$$CHAR$$[参保地医保区划]");
		text = stringBuilder.ToString();
		dictionary.Add("电子处方令牌", 电子处方令牌);
		dictionary.Add("医保处方授权编号", 医保处方授权编号);
		dictionary.Add("参保地医保区划", 参保地医保区划);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "7203", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方审核_7204(string 医保处方编号, string 药师证件类型, string 药师证件号码, string 药师姓名, string 药师执业资格证号, string 执业药师签名, string 复核药师证件类型, string 复核药师证件编号, string 复核药师姓名, string 处方审核意见, string 处方审核状态代码, string 处方审核时间, string 审方附件, ref string DataValue)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方审核_7204";
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~phar_cert_type$$药师证件类型$$CHAR$$[药师证件类型]~~");
		stringBuilder.Append("phar_certno$$药师证件号码$$CHAR$$[药师证件号码]~~phar_name$$药师姓名$$CHAR$$[药师姓名]~~");
		stringBuilder.Append("phar_prac_cert_no$$药师执业资格证号$$CHAR$$[药师执业资格证号]~~phar_sign_info$$执业药师签名$$CHAR$$[执业药师签名]~~");
		stringBuilder.Append("rchk_phar_cert_type$$复核药师证件类型$$CHAR$$[复核药师证件类型]~~rchk_phar_certno$$复核药师证件编号$$CHAR$$[复核药师证件编号]~~");
		stringBuilder.Append("rchk_phar_name$$复核药师姓名$$CHAR$$[复核药师姓名]~~rx_chk_opnn$$处方审核意见$$CHAR$$[处方审核意见]~~");
		stringBuilder.Append("rx_chk_stas_codg$$处方审核状态代码$$CHAR$$[处方审核状态代码]~~rx_chk_time$$处方审核时间$$CHAR$$[处方审核时间]~~");
		stringBuilder.Append("rx_chk_file$$审方附件$$CHAR$$[审方附件]");
		text = stringBuilder.ToString();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("药师证件类型", 药师证件类型);
		dictionary.Add("药师证件号码", 药师证件号码);
		dictionary.Add("药师姓名", 药师姓名);
		dictionary.Add("药师执业资格证号", 药师执业资格证号);
		dictionary.Add("执业药师签名", 执业药师签名);
		dictionary.Add("复核药师证件类型", 复核药师证件类型);
		dictionary.Add("复核药师证件编号", 复核药师证件编号);
		dictionary.Add("复核药师姓名", 复核药师姓名);
		dictionary.Add("处方审核意见", 处方审核意见);
		dictionary.Add("处方审核状态代码", 处方审核状态代码);
		dictionary.Add("处方审核时间", 处方审核时间);
		dictionary.Add("审方附件", 审方附件);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "7204", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 配送信息上传_7205(string 医保处方编号, string 配送业务编号, string 配送地址, string 配送距离, string 配送企业编码, string 配送企业名称, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话, string 状态编码, string 状态名称, string 状态描述, string 状态描述变更时间, string 配送员当前经度, string 配送员当前维度, string 配送员经纬度编码类型, ref string DataValue)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "配送信息上传_7205";
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~delv_no$$配送业务编号$$CHAR$$[配送业务编号]~~");
		stringBuilder.Append("delv_addr$$配送地址$$CHAR$$[配送地址]~~delv_dist$$配送距离$$CHAR$$[配送距离]~~");
		stringBuilder.Append("delv_entp_no$$配送企业编码$$CHAR$$[配送企业编码]~~delv_entp_name$$配送企业名称$$CHAR$$[配送企业名称]~~");
		stringBuilder.Append("delver_cert_type$$配送员证件类型$$CHAR$$[配送员证件类型]~~delver certno$$配送员证件编号$$CHAR$$[配送员证件编号]~~");
		stringBuilder.Append("delver_name$$配送员姓名$$CHAR$$[配送员姓名]~~delver_tel$$配送员电话$$CHAR$$[配送员电话]~~");
		stringBuilder.Append("delv_stas_codg$$状态编码$$CHAR$$[状态编码]~~delv_stas_name$$状态名称$$CHAR$$[状态名称]~~");
		stringBuilder.Append("delv_stas_dscr$$状态描述$$CHAR$$[状态描述]~~delv_stas_time$$状态描述变更时间$$CHAR$$[状态描述变更时间]~~");
		stringBuilder.Append("delver_lng$$配送员当前经度$$CHAR$$[配送员当前经度]~~delver_lat$$配送员当前维度$$CHAR$$[配送员当前维度]~~");
		stringBuilder.Append("delver_geo_type$$配送员经纬度编码类型$$CHAR$$[配送员经纬度编码类型]");
		text = stringBuilder.ToString();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("配送业务编号", 配送业务编号);
		dictionary.Add("配送地址", 配送地址);
		dictionary.Add("配送距离", 配送距离);
		dictionary.Add("配送企业编码", 配送企业编码);
		dictionary.Add("配送企业名称", 配送企业名称);
		dictionary.Add("配送员证件类型", 配送员证件类型);
		dictionary.Add("配送员证件编号", 配送员证件编号);
		dictionary.Add("配送员姓名", 配送员姓名);
		dictionary.Add("配送员电话", 配送员电话);
		dictionary.Add("状态编码", 状态编码);
		dictionary.Add("状态名称", 状态名称);
		dictionary.Add("状态描述", 状态描述);
		dictionary.Add("状态描述变更时间", 状态描述变更时间);
		dictionary.Add("配送员当前经度", 配送员当前经度);
		dictionary.Add("配送员当前维度", 配送员当前维度);
		dictionary.Add("配送员经纬度编码类型", 配送员经纬度编码类型);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "7205", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方核销_7206(string 医保处方编号, string 审核药师证件类型, string 审核药师证件号码, string 审核药师姓名, string 审核药师执业资格证号, string 配药人证件类型, string 配药人证件编号, string 配药人姓名, string 核对发药人证件类型, string 核对发药人证件编码, string 核对发药人姓名, string 医保费用结算类型, string 结算ID, string 销售时间, string 备注, string 下载处方时识别码, string 支付方式, string 基金支付总额, string 个人负担总金额, string 个人账户支出, string 个人现金支出, string 结算时间, DataTable DataSource, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方核销_7206";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~phar_cert_type$$审核药师证件类型$$CHAR$$[审核药师证件类型]~~");
		stringBuilder.Append("phar_certno$$审核药师证件号码$$CHAR$$[审核药师证件号码]~~phar_name$$审核药师姓名$$CHAR$$[审核药师姓名]~~");
		stringBuilder.Append("phar_prac_cert_no$$审核药师执业资格证号$$CHAR$$[审核药师执业资格证号]~~dspeer_cert_type$$配药人证件类型$$CHAR$$[配药人证件类型]~~");
		stringBuilder.Append("dspeer_certno$$配药人证件编号$$CHAR$$[配药人证件编号]~~dspeer_name$$配药人姓名$$CHAR$$[配药人姓名]~~");
		stringBuilder.Append("pro_cert_type$$核对发药人证件类型$$CHAR$$[核对发药人证件类型]~~pro_certno$$核对发药人证件编码$$CHAR$$[核对发药人证件编码]~~");
		stringBuilder.Append("pro_name$$核对发药人姓名$$CHAR$$[核对发药人姓名]~~hi_feesetl_type$$医保费用结算类型$$CHAR$$[医保费用结算类型]~~");
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~sel_retn_time$$销售时间$$CHAR$$[销售时间]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~download_ide_code$$下载处方时识别码$$CHAR$$[下载处方时识别码]~~");
		stringBuilder.Append("payMode$$支付方式$$CHAR$$[支付方式]~~fund_pay_sumamt$$基金支付总额$$CHAR$$[基金支付总额]~~");
		stringBuilder.Append("psn_part_amt$$个人负担总金额$$CHAR$$[个人负担总金额]~~acct_pay$$个人账户支出$$CHAR$$[个人账户支出]~~");
		stringBuilder.Append("psn_cash_pay$$个人现金支出$$CHAR$$[个人现金支出]~~setl_time$$结算时间$$CHAR$$[结算时间]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("审核药师证件类型", 审核药师证件类型);
		dictionary.Add("审核药师证件号码", 审核药师证件号码);
		dictionary.Add("审核药师姓名", 审核药师姓名);
		dictionary.Add("审核药师执业资格证号", 审核药师执业资格证号);
		dictionary.Add("配药人证件类型", 配药人证件类型);
		dictionary.Add("配药人证件编号", 配药人证件编号);
		dictionary.Add("配药人姓名", 配药人姓名);
		dictionary.Add("核对发药人证件类型", 核对发药人证件类型);
		dictionary.Add("核对发药人证件编码", 核对发药人证件编码);
		dictionary.Add("核对发药人姓名", 核对发药人姓名);
		dictionary.Add("医保费用结算类型", 医保费用结算类型);
		dictionary.Add("结算ID", 结算ID);
		dictionary.Add("销售时间", 销售时间);
		dictionary.Add("备注", 备注);
		dictionary.Add("下载处方时识别码", 下载处方时识别码);
		dictionary.Add("支付方式", 支付方式);
		dictionary.Add("基金支付总额", 基金支付总额);
		dictionary.Add("个人负担总金额", 个人负担总金额);
		dictionary.Add("个人账户支出", 个人账户支出);
		dictionary.Add("个人现金支出", 个人现金支出);
		dictionary.Add("结算时间", 结算时间);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		val.Add("data", (JToken)(object)val2);
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~list_type$$目录类别$$CHAR$$[目录类别]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~genname_codg$$通用名编码$$CHAR$$[通用名编码]~~drug_genname$$通用名$$CHAR$$[通用名]~~");
		stringBuilder.Append("drug_prodname$$药品商品名$$CHAR$$[药品商品名]~~drug_dosform$$剂型$$CHAR$$[剂型]~~");
		stringBuilder.Append("drug_spec$$规格$$CHAR$$[规格]~~aprvno$$批准文号$$CHAR$$[批准文号]~~");
		stringBuilder.Append("manu_lotnum$$生产批号$$CHAR$$[生产批号]~~prdr_name$$生厂厂家$$CHAR$$[生厂厂家]~~");
		stringBuilder.Append("manu_date$$生产日期$$CHAR$$[生产日期]~~expy_end$$有效期止$$CHAR$$[有效期止]~~");
		stringBuilder.Append("rx_flag$$处方药标志$$CHAR$$[处方药标志]~~trdn_flag$$拆零标志$$CHAR$$[拆零标志]~~");
		stringBuilder.Append("finl_trns_pric$$最终成交单价$$CHAR$$[最终成交单价]~~bchno$$批次号$$CHAR$$[批次号]~~");
		stringBuilder.Append("drug_trac_codg$$药品追溯码$$CHAR$$[药品追溯码]~~drug_prod_barc$$药品条形码$$CHAR$$[药品条形码]~~");
		stringBuilder.Append("shelf_posi$$货架位$$CHAR$$[货架位]~~sel_retn_cnt$$销售数量$$CHAR$$[销售数量]~~");
		stringBuilder.Append("drug_cnt_unit$$药品数量单位$$CHAR$$[药品数量单位]~~sumamt$$合计金额$$CHAR$$[合计金额]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "selinfo", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val3 = JArray.Parse(paraIn_DataValue2);
		val.Add("selinfo", (JToken)(object)val3);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "7206", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 撤销处方核销_7207(string 医保处方编号, string 审核药师证件类型, string 审核药师证件号码, string 审核药师姓名, DataTable DataSource, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "撤销处方核销_7207";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~prsc_dr_name$$撤销药师姓名$$CHAR$$[撤销药师姓名]~~");
		stringBuilder.Append("undo_dr_cert_type$$撤销药师证件类型$$CHAR$$[撤销药师证件类型]~~undo_dr_certno$$撤销药师证件号码$$CHAR$$[撤销药师证件号码]~~");
		stringBuilder.Append("undo_rea$$撤销原因描述$$CHAR$$[撤销原因描述]~~undo_time$$撤销时间$$CHAR$$[撤销时间]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("撤销药师姓名", 审核药师姓名);
		dictionary.Add("撤销药师证件类型", 审核药师证件类型);
		dictionary.Add("撤销药师证件号码", 审核药师证件号码);
		dictionary.Add("撤销原因描述", "结算处方撤销");
		dictionary.Add("撤销时间", DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss"));
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		val.Add("data", (JToken)(object)val2);
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~drug_genname$$通用名$$CHAR$$[通用名]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "selinfo", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val3 = JArray.Parse(paraIn_DataValue2);
		val.Add("selinfo", (JToken)(object)val3);
		text3 = ((object)val).ToString();
		if (!GetParaInValue(text2, "7207", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool DSoft_Init(string 服务端IP地址, string 服务端端口, string 超时, string 动态库日志目录, string 电子凭证中台URL, string 社保卡验证密码方式, string API_NAME, string API_VERSION, string ACCESS_KEY, string SECRETKEY, string 定点编号, string EXT, ref string DataValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "DSoft_Init";
		stringBuilder.Append("IP$$服务端IP地址$$CHAR$$[服务端IP地址]~~PORT$$服务端端口$$CHAR$$[服务端端口]~~");
		stringBuilder.Append("TIMEOUT$$超时$$CHAR$$[超时]~~LOG_PATH$$动态库日志目录$$CHAR$$[动态库日志目录]~~");
		stringBuilder.Append("EC_URL$$电子凭证中台URL$$CHAR$$[电子凭证中台URL]~~CARD_PASSTYPE$$社保卡验证密码方式$$CHAR$$[社保卡验证密码方式]~~");
		stringBuilder.Append("API_NAME$$API_NAME$$CHAR$$[API_NAME]~~API_VERSION$$API_VERSION$$CHAR$$[API_VERSION]~~");
		stringBuilder.Append("ACCESS_KEY$$ACCESS_KEY$$CHAR$$[ACCESS_KEY]~~SECRETKEY$$SECRETKEY$$CHAR$$[SECRETKEY]~~");
		stringBuilder.Append("ORG_ID$$定点编号$$CHAR$$[定点编号]~~EXT$$EXT$$CHAR$$[EXT]");
		text = stringBuilder.ToString();
		dictionary.Add("服务端IP地址", 服务端IP地址);
		dictionary.Add("服务端端口", 服务端端口);
		dictionary.Add("超时", 超时);
		dictionary.Add("动态库日志目录", 动态库日志目录);
		dictionary.Add("电子凭证中台URL", 电子凭证中台URL);
		dictionary.Add("社保卡验证密码方式", 社保卡验证密码方式);
		dictionary.Add("API_NAME", API_NAME);
		dictionary.Add("API_VERSION", API_VERSION);
		dictionary.Add("ACCESS_KEY", ACCESS_KEY);
		dictionary.Add("SECRETKEY", SECRETKEY);
		dictionary.Add("定点编号", 定点编号);
		dictionary.Add("EXT", EXT);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "初始化入参", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		DataValue = paraIn_DataValue;
		return true;
	}

	public static bool DSoft_GetPersonInfo(string 定点编号, string 用码业务类型, string 收款员编号, string 收款员姓名, string 医保科室编号, string 科室名称, ref string DataValue)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "DSoft_GetPersonInfo_data";
		stringBuilder.Append("orgId$$定点编号$$CHAR$$[定点编号]~~businessType$$用码业务类型$$CHAR$$[用码业务类型]~~");
		stringBuilder.Append("operatorId$$收款员编号$$CHAR$$[收款员编号]~~operatorName$$收款员姓名$$CHAR$$[收款员姓名]~~");
		stringBuilder.Append("officeId$$医保科室编号$$CHAR$$[医保科室编号]~~officeName$$科室名称$$CHAR$$[科室名称]");
		text = stringBuilder.ToString();
		dictionary.Add("定点编号", 定点编号);
		dictionary.Add("用码业务类型", 用码业务类型);
		dictionary.Add("收款员编号", 收款员编号);
		dictionary.Add("收款员姓名", 收款员姓名);
		dictionary.Add("医保科室编号", 医保科室编号);
		dictionary.Add("科室名称", 科室名称);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		val.Add("transType", JToken.op_Implicit("ec.query"));
		val.Add("orgId", JToken.op_Implicit(定点编号));
		DataValue = ((object)val).ToString();
		return true;
	}

	public static bool 电子医保凭证_New(string 业务类型, string 设备类型, string 科室编号, string 科室名称, string 经办人ID, string 经办人, string 机构ID, ref string DataValue)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子医保凭证";
		JObject val = new JObject();
		stringBuilder.Append("businessType$$业务类型$$CHAR$$[业务类型]~~deviceType$$设备类型$$CHAR$$[设备类型]~~");
		stringBuilder.Append("officeId$$科室编号$$CHAR$$[科室编号]~~officeName$$科室名称$$CHAR$$[科室名称]~~");
		stringBuilder.Append("operatorId$$经办人ID$$CHAR$$[经办人ID]~~operatorName$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("orgId$$机构ID$$CHAR$$[机构ID]");
		text = stringBuilder.ToString();
		dictionary.Add("业务类型", 业务类型);
		dictionary.Add("设备类型", 设备类型);
		dictionary.Add("科室编号", 科室编号);
		dictionary.Add("科室名称", 科室名称);
		dictionary.Add("经办人ID", 经办人ID);
		dictionary.Add("经办人", 经办人);
		dictionary.Add("机构ID", 机构ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "初始化入参", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		val.Add("InData", (JToken)(object)val2);
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "6101", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子医保凭证(string 业务类型, string 设备类型, string 科室编号, string 科室名称, string 经办人ID, string 经办人, string 机构ID, ref string DataValue)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子医保凭证";
		stringBuilder.Append("businessType$$业务类型$$CHAR$$[业务类型]~~deviceType$$设备类型$$CHAR$$[设备类型]~~");
		stringBuilder.Append("officeId$$科室编号$$CHAR$$[科室编号]~~officeName$$科室名称$$CHAR$$[科室名称]~~");
		stringBuilder.Append("operatorId$$经办人ID$$CHAR$$[经办人ID]~~operatorName$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("orgId$$机构ID$$CHAR$$[机构ID]");
		text = stringBuilder.ToString();
		dictionary.Add("业务类型", 业务类型);
		dictionary.Add("设备类型", 设备类型);
		dictionary.Add("科室编号", 科室编号);
		dictionary.Add("科室名称", 科室名称);
		dictionary.Add("经办人ID", 经办人ID);
		dictionary.Add("经办人", 经办人);
		dictionary.Add("机构ID", 机构ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "初始化入参", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		val.Add("orgId", JToken.op_Implicit(机构ID));
		val.Add("transType", JToken.op_Implicit("ec.query"));
		DataValue = ((JToken)val).ToString((Formatting)0, new JsonConverter[0]);
		return true;
	}

	public static bool 广州_签到_9001(string MAC地址, string IP地址, string 登录账号, string 操作员编号, string 登录密码, string 省份代码, ref string DataValue)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "广州_签到_9001";
		string text3 = DateTime.Now.ToString("yyyyMMddHHmmssff");
		登录密码 = text3 + 登录密码;
		登录密码 = MD5Encrypt32(登录密码);
		stringBuilder.Append("mac$$MAC地址$$CHAR$$[MAC地址]~~ip$$IP地址$$CHAR$$[IP地址]~~");
		stringBuilder.Append("userid$$登录账号$$CHAR$$[登录账号]~~opter_no$$操作员编号$$CHAR$$[操作员编号]~~");
		stringBuilder.Append("password$$登录密码$$CHAR$$[登录密码]~~currenttime$$登录时间$$CHAR$$[登录时间]");
		text = stringBuilder.ToString();
		dictionary.Add("MAC地址", MAC地址);
		dictionary.Add("IP地址", IP地址);
		dictionary.Add("登录账号", 登录账号);
		dictionary.Add("操作员编号", 操作员编号);
		dictionary.Add("登录密码", 登录密码);
		dictionary.Add("登录时间", text3);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		if (省份代码 == "4407")
		{
			val.Add("signIn", (JToken)(object)JObject.Parse(paraIn_DataValue));
		}
		else if (省份代码 == "4401")
		{
			val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		}
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "9001", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	private static bool RX_GetParaInValue(string FOprName, string 交易编号, string ParaValue, ref string RetValue)
	{
		bool flag = false;
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string value = InputKey["定点医药机构编号"] + DateTime.Now.ToString("yyyyMMddHHmmss") + RandomData();
		string value2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("infno$$交易编号$$CHAR$$[交易编号]~~msgid$$发送方报文ID$$CHAR$$[发送方报文ID]~~");
		stringBuilder.Append("insuplc_admdvs$$参保地医保区划代码$$CHAR$$[参保地医保区划代码]~~mdtrtarea_admvs$$就医地医保区划代码$$CHAR$$[就医地医保区划代码]~~");
		stringBuilder.Append("recer_sys_code$$接收方系统代码$$CHAR$$[接收方系统代码]~~cainfo$$数字签名信息$$CHAR$$[数字签名信息]~~");
		stringBuilder.Append("dev_no$$设备编号$$CHAR$$[设备编号]~~dev_safe_info$$设备安全信息$$CHAR$$[设备安全信息]~~");
		stringBuilder.Append("signtype$$签名类型$$CHAR$$[签名类型]~~infver$$接口版本号$$CHAR$$[接口版本号]~~");
		stringBuilder.Append("opter_type$$经办人类别$$CHAR$$[经办人类别]~~opter$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~inf_time$$交易时间$$CHAR$$[交易时间]~~");
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~");
		stringBuilder.Append("sign_no$$签到流水号$$CHAR$$[签到流水号]");
		text = stringBuilder.ToString();
		dictionary.Add("交易编号", 交易编号);
		dictionary.Add("发送方报文ID", value);
		dictionary.Add("参保地医保区划代码", InputKey["参保地医保区划代码"]);
		dictionary.Add("就医地医保区划代码", InputKey["就医地医保区划代码"]);
		dictionary.Add("接收方系统代码", InputKey["接收方系统代码"]);
		dictionary.Add("设备编号", InputKey["设备编号"]);
		dictionary.Add("设备安全信息", InputKey["设备安全信息"]);
		dictionary.Add("签名类型", InputKey["签名类型"]);
		dictionary.Add("接口版本号", InputKey["接口版本号"]);
		dictionary.Add("经办人类别", InputKey["经办人类别"]);
		dictionary.Add("经办人", InputKey["经办人"]);
		dictionary.Add("经办人姓名", InputKey["经办人姓名"]);
		dictionary.Add("交易时间", value2);
		dictionary.Add("定点医药机构编号", InputKey["定点医药机构编号"]);
		dictionary.Add("定点医药机构名称", InputKey["定点医药机构名称"]);
		dictionary.Add("签到流水号", InputKey["职工签到流水号"]);
		dictionary.Add("数字签名信息", InputKey["数字签名信息"]);
		JObject paraIn_DataKey = JParaInUtils.GetParaIn_DataKey(FOprName, text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = FOprName + "生成公用入参失败:" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		if (paraIn_DataKey == null || ((object)paraIn_DataKey).ToString().Trim() == "")
		{
			ErrorMsg = FOprName + "生成公用入参空值！";
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		paraIn_DataKey.Add("input", (JToken)(object)JObject.Parse(ParaValue));
		RetValue = ((JToken)paraIn_DataKey).ToString((Formatting)0, new JsonConverter[0]);
		return true;
	}

	public static string MD5Encrypt32(string password)
	{
		string text = "";
		MD5 mD = MD5.Create();
		byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(password));
		for (int i = 0; i < array.Length; i++)
		{
			text += array[i].ToString("X2");
		}
		return text;
	}

	public static bool 获取人员详细信息_1160(string 人员编号, string 开始时间, string 医疗类别, string 持卡就诊基本信息, string 持卡就诊校验信息, ref string DataValue)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "获取人员详细信息_1160";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~hcard_basinfo$$持卡就诊基本信息$$CHAR$$[持卡就诊基本信息]~~");
		stringBuilder.Append("hcard_chkinfo$$持卡就诊校验信息$$CHAR$$[持卡就诊校验信息]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("医疗类别", 医疗类别);
		dictionary.Add("持卡就诊基本信息", 持卡就诊基本信息);
		dictionary.Add("持卡就诊校验信息", 持卡就诊校验信息);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "1160", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方线下流转授权_CFYYJG101(string 人员证件类型, string 证件号码, string 电子凭证令牌, string 异地处方查询标志位, string 异地处方统筹区编号, string 参保地编号, string 姓名, ref string DataValue)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方线下流转授权_CFYYJG101";
		stringBuilder.Append("fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("cert_no$$证件号码$$CHAR$$[证件号码]~~ec_token$$电子凭证令牌$$CHAR$$[电子凭证令牌]~~");
		stringBuilder.Append("ip_info$$终端IP$$CHAR$$[终端IP]~~opter$$操作人ID$$CHAR$$[操作人ID]~~");
		stringBuilder.Append("opter_name$$操作人姓名$$CHAR$$[操作人姓名]~~optins_no$$操作机构$$CHAR$$[操作机构]~~");
		stringBuilder.Append("out_flag$$异地处方查询标志位$$CHAR$$[异地处方查询标志位]~~out_poolarea_no$$异地处方统筹区编号$$CHAR$$[异地处方统筹区编号]~~");
		stringBuilder.Append("insu_admdvs$$参保地编号$$CHAR$$[参保地编号]~~psn_name$$姓名$$CHAR$$[姓名]");
		text = stringBuilder.ToString();
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("人员证件类型", 人员证件类型);
		dictionary.Add("证件号码", 证件号码);
		dictionary.Add("电子凭证令牌", 电子凭证令牌);
		dictionary.Add("终端IP", InputKey["终端IP"]);
		dictionary.Add("操作人ID", InputKey["经办人"]);
		dictionary.Add("操作人姓名", InputKey["经办人姓名"]);
		dictionary.Add("操作机构", InputKey["定点医药机构编号"]);
		dictionary.Add("异地处方查询标志位", 异地处方查询标志位);
		dictionary.Add("异地处方统筹区编号", 异地处方统筹区编号);
		dictionary.Add("参保地编号", 参保地编号);
		dictionary.Add("姓名", 姓名);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_auth_query", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG101", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方二维码解码_CFYYJG102(string 电子处方二维码码值, ref string DataValue)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方二维码解码_CFYYJG102";
		stringBuilder.Append("fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~epc_qrcd$$电子处方二维码码值$$CHAR$$[电子处方二维码码值]~~");
		stringBuilder.Append("dev_info$$终端信息$$CHAR$$[终端信息]~~ip_info$$终端IP$$CHAR$$[终端IP]~~");
		stringBuilder.Append("opter$$操作人ID$$CHAR$$[操作人ID]~~opter_name$$操作人姓名$$CHAR$$[操作人姓名]~~");
		stringBuilder.Append("optins_no$$操作机构$$CHAR$$[操作机构]");
		text = stringBuilder.ToString();
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("电子处方二维码码值", 电子处方二维码码值);
		dictionary.Add("终端信息", InputKey["终端信息"]);
		dictionary.Add("终端IP", InputKey["终端IP"]);
		dictionary.Add("操作人ID", InputKey["经办人"]);
		dictionary.Add("操作人姓名", InputKey["经办人姓名"]);
		dictionary.Add("操作机构", InputKey["定点医药机构编号"]);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_auth_query", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG102", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方线上流转令牌获取_CFYYJG103(string 医保处方编号, string 线上流转授权业务流水号, string 医保电子处方中心渠道应用ID, ref string DataValue)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方线上流转令牌获取_CFYYJG103";
		stringBuilder.Append("fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~");
		stringBuilder.Append("auth_circ_biz_sn$$线上流转授权业务流水号$$CHAR$$[线上流转授权业务流水号]~~ip_info$$终端IP$$CHAR$$[终端IP]~~");
		stringBuilder.Append("opter$$操作人ID$$CHAR$$[操作人ID]~~opter_name$$操作人姓名$$CHAR$$[操作人姓名]~~");
		stringBuilder.Append("optins_no$$操作机构$$CHAR$$[操作机构]~~epcChnlId$$医保电子处方中心渠道应用ID$$CHAR$$[医保电子处方中心渠道应用ID]");
		text = stringBuilder.ToString();
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("线上流转授权业务流水号", 线上流转授权业务流水号);
		dictionary.Add("终端IP", InputKey["终端IP"]);
		dictionary.Add("操作人ID", InputKey["经办人"]);
		dictionary.Add("操作人姓名", InputKey["经办人姓名"]);
		dictionary.Add("操作机构", InputKey["定点医药机构编号"]);
		dictionary.Add("医保电子处方中心渠道应用ID", 医保电子处方中心渠道应用ID);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_token_query", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG103", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方下载_CFYYJG104(string 电子处方令牌, string 医保处方授权编号, ref string DataValue)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方下载_CFYYJG104";
		stringBuilder.Append("fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~epc_token$$电子处方令牌$$CHAR$$[电子处方令牌]~~");
		stringBuilder.Append("auth_rxno$$医保处方授权编号$$CHAR$$[医保处方授权编号]~~dev_info$$终端信息$$CHAR$$[终端信息]~~");
		stringBuilder.Append("ip_info$$终端IP$$CHAR$$[终端IP]~~opter$$操作人ID$$CHAR$$[操作人ID]~~");
		stringBuilder.Append("opter_name$$操作人姓名$$CHAR$$[操作人姓名]~~optins_no$$操作机构$$CHAR$$[操作机构]");
		text = stringBuilder.ToString();
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("电子处方令牌", 电子处方令牌);
		dictionary.Add("医保处方授权编号", 医保处方授权编号);
		dictionary.Add("终端IP", InputKey["终端IP"]);
		dictionary.Add("终端信息", "");
		dictionary.Add("操作人ID", InputKey["经办人"]);
		dictionary.Add("操作人姓名", InputKey["经办人姓名"]);
		dictionary.Add("操作机构", InputKey["定点医药机构编号"]);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_dowload", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG104", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方信息核验_CFYYJG105(string 电子处方令牌, string 医保处方编号, string 处方追溯码, string 处方文件, string 异地处方查询标志位, ref string DataValue)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方信息核验_CFYYJG105";
		stringBuilder.Append("ip_info$$终端IP$$CHAR$$[终端IP]~~opter$$操作人ID$$CHAR$$[操作人ID]~~");
		stringBuilder.Append("opter_name$$操作人姓名$$CHAR$$[操作人姓名]~~optins_no$$操作机构$$CHAR$$[操作机构]~~");
		stringBuilder.Append("out_flag$$异地处方查询标志位$$CHAR$$[异地处方查询标志位]~~fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~");
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~rx_trace_code$$处方追溯码$$CHAR$$[处方追溯码]~~");
		stringBuilder.Append("rx_file$$处方文件$$CHAR$$[处方文件]~~epc_token$$电子处方令牌$$CHAR$$[电子处方令牌]");
		text = stringBuilder.ToString();
		dictionary.Add("终端IP", InputKey["终端IP"]);
		dictionary.Add("操作人ID", "romens");
		dictionary.Add("操作人姓名", "");
		dictionary.Add("操作机构", "青岛雨诺");
		dictionary.Add("异地处方查询标志位", 异地处方查询标志位);
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("处方追溯码", 处方追溯码);
		dictionary.Add("处方文件", 处方文件);
		dictionary.Add("电子处方令牌", 电子处方令牌);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_verify_query", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG105", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方药师审方信息上传_CFYYJG106(string 医保处方编号, string 电子处方令牌, string 审方药师电子凭证令牌, string 审方药师证件类型, string 审方药师证件号码, string 审方医保药师代码, string 审方药师姓名, string 处方审核理由, string 审核时间, string 处方审核状态代码, string 处方签名验签流水号, ref string DataValue)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "电子处方药师审方信息上传_CFYYJG106";
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~epc_token$$电子处方令牌$$CHAR$$[电子处方令牌]~~");
		stringBuilder.Append("ec_token$$审方药师电子凭证令牌$$CHAR$$[审方药师电子凭证令牌]~~fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~phar_cert_type$$审方药师证件类型$$CHAR$$[审方药师证件类型]~~");
		stringBuilder.Append("phar_certno$$审方药师证件号码$$CHAR$$[审方药师证件号码]~~phar_code$$审方医保药师代码$$CHAR$$[审方医保药师代码]~~");
		stringBuilder.Append("phar_name$$审方药师姓名$$CHAR$$[审方药师姓名]~~rx_chk_opnn$$处方审核理由$$CHAR$$[处方审核理由]~~");
		stringBuilder.Append("rx_chk_time$$审核时间$$CHAR$$[审核时间]~~rx_chk_stas_codg$$处方审核状态代码$$CHAR$$[处方审核状态代码]~~");
		stringBuilder.Append("rx_sign_verify_sn$$处方签名验签流水号$$CHAR$$[处方签名验签流水号]");
		text = stringBuilder.ToString();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("电子处方令牌", 电子处方令牌);
		dictionary.Add("审方药师电子凭证令牌", 审方药师电子凭证令牌);
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("定点医药机构名称", InputKey["定点医药机构名称"]);
		dictionary.Add("审方药师证件类型", 审方药师证件类型);
		dictionary.Add("审方药师证件号码", 审方药师证件号码);
		dictionary.Add("审方医保药师代码", 审方医保药师代码);
		dictionary.Add("审方药师姓名", 审方药师姓名);
		dictionary.Add("处方审核理由", 处方审核理由);
		dictionary.Add("审核时间", 审核时间);
		dictionary.Add("处方审核状态代码", 处方审核状态代码);
		dictionary.Add("处方签名验签流水号", 处方签名验签流水号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_chk_up_info", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG106", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药品销售出库明细上传_CFYYJG107(string 医保处方编号, string 处方审核业务流水号, string 复核药师证件类型, string 复核药师证件号码, string 复核药师名称, string 配药人证件类型, string 配药人证件号码, string 配药人姓名, string 医疗保险结算标志位, string 现金支付总费用, DataTable DataSource, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药品销售出库明细上传_CFYYJG107";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~rx_chk_biz_sn$$处方审核业务流水号$$CHAR$$[处方审核业务流水号]~~");
		stringBuilder.Append("rchk_phar_cert_type$$复核药师证件类型$$CHAR$$[复核药师证件类型]~~rchk_phar_certno$$复核药师证件号码$$CHAR$$[复核药师证件号码]~~");
		stringBuilder.Append("rchk_phar_name$$复核药师名称$$CHAR$$[复核药师名称]~~dspeer_cert_type$$配药人证件类型$$CHAR$$[配药人证件类型]~~");
		stringBuilder.Append("dspeer_cert_no$$配药人证件号码$$CHAR$$[配药人证件号码]~~dspeer_name$$配药人姓名$$CHAR$$[配药人姓名]~~");
		stringBuilder.Append("hi_feesetl_flag$$医疗保险结算标志位$$CHAR$$[医疗保险结算标志位]~~psn_cash_pay$$现金支付总费用$$DECIMAL$$[现金支付总费用]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("定点医药机构名称", InputKey["定点医药机构名称"]);
		dictionary.Add("处方审核业务流水号", 处方审核业务流水号);
		dictionary.Add("复核药师证件类型", 复核药师证件类型);
		dictionary.Add("复核药师证件号码", 复核药师证件号码);
		dictionary.Add("复核药师名称", 复核药师名称);
		dictionary.Add("配药人证件类型", 配药人证件类型);
		dictionary.Add("配药人证件号码", 配药人证件号码);
		dictionary.Add("配药人姓名", 配药人姓名);
		dictionary.Add("医疗保险结算标志位", 医疗保险结算标志位);
		dictionary.Add("现金支付总费用", 现金支付总费用);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "rx_sel_drug_info", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val2 = JObject.Parse(paraIn_DataValue);
		stringBuilder.Clear();
		stringBuilder.Append("rtal_docno$$零售单据号$$CHAR$$[零售单据号]~~stoout_no$$销售出库单据号$$CHAR$$[销售出库单据号]~~");
		stringBuilder.Append("stoout_time$$销售出库时间$$CHAR$$[销售出库时间]~~med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~");
		stringBuilder.Append("medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~drug_prodname$$药品商品名$$CHAR$$[药品商品名]~~");
		stringBuilder.Append("drug_genname$$药品通用名$$CHAR$$[药品通用名]~~drug_dosform$$药品剂型$$CHAR$$[药品剂型]~~");
		stringBuilder.Append("drug_spec$$药品规格$$CHAR$$[药品规格]~~aprvno$$批准文号$$CHAR$$[批准文号]~~");
		stringBuilder.Append("bchno$$批次号$$CHAR$$[批次号]~~manu_lotnum$$生产批号$$CHAR$$[生产批号]~~");
		stringBuilder.Append("prdr_name$$生产厂家$$CHAR$$[生产厂家]~~drugstdcode$$药品本位码$$CHAR$$[药品本位码]~~");
		stringBuilder.Append("drug_trace_codg$$药品追溯码$$CHAR$$[药品追溯码]~~drug_prod_barc$$药品条形码$$CHAR$$[药品条形码]~~");
		stringBuilder.Append("shelf_loc$$货架位号$$CHAR$$[货架位号]~~drug_totlcnt$$用药总量$$DECIMAL$$[用药总量]~~");
		stringBuilder.Append("drug_totlcnt_emp$$用药总量单位$$CHAR$$[用药总量单位]~~drug_sumamt$$药品金额$$DECIMAL$$[药品金额]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "rx_sale_drug_detail", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val3 = JArray.Parse(paraIn_DataValue2);
		val2.Add("rx_sale_drug_detl", (JToken)(object)val3);
		val.Add("rx_sel_drug_info", (JToken)(object)val2);
		text3 = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG107", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药品销售出库明细撤销_CFYYJG108(string 医保处方编号, string 医疗保险结算标志位, string 处方审核业务流水号, ref string DataValue)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药品销售出库明细撤销_CFYYJG108";
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~");
		stringBuilder.Append("hi_feesetl_flag$$医疗保险结算标志位$$CHAR$$[医疗保险结算标志位]~~rx_chk_biz_sn$$处方审核业务流水号$$CHAR$$[处方审核业务流水号]");
		text = stringBuilder.ToString();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("医疗保险结算标志位", 医疗保险结算标志位);
		dictionary.Add("处方审核业务流水号", 处方审核业务流水号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_cancel_drug_info", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG108", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药品配送信息同步_CFYYJG109(string 医保处方编号, string 配送单业务编号, string 配送地址, string 配送距离, string 配送企业编码, string 配送企业名称, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话号码, string 状态编码, string 状态名称, string 状态描述, string 状态描述变更时间, string 配送员当前经度, string 配送员当前纬度, string 经纬度编码类型, string 收货人, string 收货人联系电话, ref string DataValue)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药品配送信息同步_CFYYJG109";
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~delv_no$$配送单业务编号$$CHAR$$[配送单业务编号]~~");
		stringBuilder.Append("delv_addr$$配送地址$$CHAR$$[配送地址]~~delv_entp_name$$配送企业名称$$CHAR$$[配送企业名称]~~");
		stringBuilder.Append("delver_cert_type$$配送员证件类型$$CHAR$$[配送员证件类型]~~delv_stas_codg$$状态编码$$CHAR$$[状态编码]~~");
		stringBuilder.Append("delv_stas_name$$状态名称$$CHAR$$[状态名称]~~delv_stas_time$$状态描述变更时间$$CHAR$$[状态描述变更时间]~~");
		stringBuilder.Append("delv_conner$$收货人$$CHAR$$[收货人]~~fixmedins_code$$定点医药机构编码$$CHAR$$[定点医药机构编码]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]");
		text = stringBuilder.ToString();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("配送单业务编号", 配送单业务编号);
		dictionary.Add("配送地址", 配送地址);
		dictionary.Add("配送企业名称", 配送企业名称);
		dictionary.Add("配送员证件类型", 配送员证件类型);
		dictionary.Add("状态编码", 状态编码);
		dictionary.Add("状态名称", 状态名称);
		dictionary.Add("状态描述变更时间", 状态描述变更时间);
		dictionary.Add("收货人", 收货人);
		dictionary.Add("定点医药机构编码", InputKey["定点医药机构编号"]);
		dictionary.Add("定点医药机构名称", InputKey["定点医药机构名称"]);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_delv_sync_info", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG109", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药品配送签收确认_CFYYJG110(string 医保处方编号, string 配送单业务编号, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话号码, string 配送完成时间, string 状态描述, string 配送员当前经度, string 配送员当前纬度, string 经纬度编码类型, string 签收核验方式, ref string DataValue)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药品配送签收确认_CFYYJG110";
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~delv_no$$配送单业务编号$$CHAR$$[配送单业务编号]~~");
		stringBuilder.Append("delv_stas_dscr$$状态描述$$CHAR$$[状态描述]~~delver_cert_type$$配送员证件类型$$CHAR$$[配送员证件类型]~~");
		stringBuilder.Append("delver_certno$$配送员证件编号$$CHAR$$[配送员证件编号]~~delver_name$$配送员姓名$$CHAR$$[配送员姓名]~~");
		stringBuilder.Append("delver_tel$$配送员电话号码$$CHAR$$[配送员电话号码]~~delv_stas_time$$配送完成时间$$CHAR$$[配送完成时间]~~");
		stringBuilder.Append("chk_way_codg$$签收核验方式$$CHAR$$[签收核验方式]");
		text = stringBuilder.ToString();
		dictionary.Add("医保处方编号", 医保处方编号);
		dictionary.Add("配送单业务编号", 配送单业务编号);
		dictionary.Add("状态描述", 状态描述);
		dictionary.Add("配送员证件类型", 配送员证件类型);
		dictionary.Add("配送员证件编号", 配送员证件编号);
		dictionary.Add("配送员姓名", 配送员姓名);
		dictionary.Add("配送员电话号码", 配送员电话号码);
		dictionary.Add("配送完成时间", 配送完成时间);
		dictionary.Add("签收核验方式", 签收核验方式);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("rx_delv_cnfm_info", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG110", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 获取电子处方访问令牌_CFYYJG111(string 就诊凭证类型, string 就诊凭证编号, string 人员证件类型, string 证件号码, string 人员姓名, ref string DataValue)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "获取电子处方访问令牌_CFYYJG111";
		stringBuilder.Append("mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~");
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]");
		text = stringBuilder.ToString();
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("人员证件类型", 人员证件类型);
		dictionary.Add("证件号码", 证件号码);
		dictionary.Add("人员姓名", 人员姓名);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "CFYYJG111", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 药品追溯码四码对照信息查询_ZSMCJ003(string 版本号, ref string DataValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "药品追溯码四码对照信息查询_ZSMCJ003";
		stringBuilder.Append("ver$$版本号$$CHAR$$[版本号]");
		text = stringBuilder.ToString();
		dictionary.Add("版本号", 版本号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		if (!RX_GetParaInValue(text2, "ZSMCJ003", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_广东省签到_9001(string Mac地址, string IP地址, string 操作员编号, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_广东省签到_9001";
		stringBuilder.Append("mac$$MAC地址$$CHAR$$[MAC地址]~~ip$$IP地址$$CHAR$$[IP地址]~~");
		stringBuilder.Append("opter_no$$操作员编号$$CHAR$$[操作员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("MAC地址", Mac地址);
		dictionary.Add("IP地址", IP地址);
		dictionary.Add("操作员编号", 操作员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("signIn", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "9001", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_签到_9001(string MAC地址, string IP地址, string 登录账号, string 操作员编号, string 登录密码, ref string DataValue)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_签到_9001";
		string text3 = DateTime.Now.ToString("yyyyMMddHHmmssff");
		登录密码 = text3 + 登录密码;
		登录密码 = MD5Encrypt32(登录密码);
		stringBuilder.Append("mac$$MAC地址$$CHAR$$[MAC地址]~~ip$$IP地址$$CHAR$$[IP地址]~~");
		stringBuilder.Append("userid$$登录账号$$CHAR$$[登录账号]~~opter_no$$操作员编号$$CHAR$$[操作员编号]~~");
		stringBuilder.Append("password$$登录密码$$CHAR$$[登录密码]~~currenttime$$登录时间$$CHAR$$[登录时间]");
		text = stringBuilder.ToString();
		dictionary.Add("MAC地址", MAC地址);
		dictionary.Add("IP地址", IP地址);
		dictionary.Add("登录账号", 登录账号);
		dictionary.Add("操作员编号", 操作员编号);
		dictionary.Add("登录密码", 登录密码);
		dictionary.Add("登录时间", text3);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "9001", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_签退_9002(string MAC地址, string IP地址, string 操作员编号, string 签到流水号, ref string DataValue)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_签退_9002";
		stringBuilder.AppendLine("mac$$MAC地址$$CHAR$$[MAC地址]~~ip$$IP地址$$CHAR$$[IP地址]~~");
		stringBuilder.AppendLine("sign_no$$签到流水号$$CHAR$$[签到流水号]~~opter_no$$操作员编号$$CHAR$$[操作员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("MAC地址", MAC地址);
		dictionary.Add("IP地址", IP地址);
		dictionary.Add("签到流水号", 签到流水号);
		dictionary.Add("操作员编号", 操作员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("signOut", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "9002", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_人员信息获取_1101(string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 开始时间, string 人员证件类型, string 证件号码, string 人员姓名, ref string DataValue)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_人员信息获取_1101";
		stringBuilder.Append("mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~");
		stringBuilder.Append("card_sn$$卡识别码$$CHAR$$[卡识别码]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]");
		text = stringBuilder.ToString();
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("卡识别码", 卡识别码);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("人员证件类型", 人员证件类型);
		dictionary.Add("证件号码", 证件号码);
		dictionary.Add("人员姓名", 人员姓名);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "1101", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_药店预结算_2101(string 人员编号, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_药店预结算_2101";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("medfee_sumamt$$医疗费总额$$CHAR$$[医疗费总额]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("dise_codg$$病种编码$$CHAR$$[病种编码]~~dise_name$$病种名称$$CHAR$$[病种名称]~~");
		stringBuilder.Append("acct_used_flag$$个人账户使用标志$$CHAR$$[个人账户使用标志]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("医疗费总额", 医疗费总额);
		dictionary.Add("险种类型", 险种类型);
		dictionary.Add("病种编码", 病种编码);
		dictionary.Add("病种名称", 病种名称);
		dictionary.Add("个人账户使用标志", 个人账户使用标志);
		dictionary.Add("医疗类别", 医疗类别);
		JObject val2 = new JObject();
		JArray val3 = new JArray();
		foreach (DataRow row in DataSource.Rows)
		{
			JObject val4 = new JObject();
			val4.Add("med_list_codg", JToken.op_Implicit(row["医疗目录编码"].ToString()));
			val4.Add("drug_dosunt", JToken.op_Implicit(row["药品单位"].ToString()));
			val4.Add("hosp_appr_flag", JToken.op_Implicit(row["医院审批标志"].ToString()));
			val3.Add((JToken)(object)val4);
		}
		val2.Add("fee_detl_ext", (JToken)(object)val3);
		val2.Add("new_dual_channel", JToken.op_Implicit("1"));
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "druginfo", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val5 = JObject.Parse(paraIn_DataValue);
		val5.Add("exp_content", (JToken)(object)val2);
		val.Add("druginfo", (JToken)(object)val5);
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~rxno$$处方号$$CHAR$$[处方号]~~");
		stringBuilder.Append("rx_circ_flag$$外购处方标志$$CHAR$$[外购处方标志]~~fee_ocur_time$$费用发生时间$$CHAR$$[费用发生时间]~~");
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~");
		stringBuilder.Append("det_item_fee_sumamt$$明细项目费用总额$$CHAR$$[明细项目费用总额]~~cnt$$数量$$CHAR$$[数量]~~");
		stringBuilder.Append("pric$$单价$$CHAR$$[单价]~~sin_dos_dscr$$单次剂量描述$$CHAR$$[单次剂量描述]~~");
		stringBuilder.Append("used_frqu_dscr$$使用频次描述$$CHAR$$[使用频次描述]~~prd_days$$周期天数$$CHAR$$[周期天数]~~");
		stringBuilder.Append("medc_way_dscr$$用药途径描述$$CHAR$$[用药途径描述]~~bilg_dr_codg$$开单医生编码$$CHAR$$[开单医生编码]~~");
		stringBuilder.Append("bilg_dr_name$$开单医师姓名$$CHAR$$[开单医师姓名]~~tcmdrug_used_way$$中药使用方式$$CHAR$$[中药使用方式]~~");
		stringBuilder.Append("hosp_appr_flag$$医院审批标志$$CHAR$$[医院审批标志]~~drug_dosunt$$药品发药单位$$CHAR$$[药品单位]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "drugdetail", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val6 = JArray.Parse(paraIn_DataValue2);
		val.Add("drugdetail", (JToken)(object)val6);
		text3 = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "2101", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_药店结算_2102(string 人员编号, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 发票号, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_药店预结算_2101";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("mdtrt_cert_no$$就诊凭证编号$$CHAR$$[就诊凭证编号]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("medfee_sumamt$$医疗费总额$$CHAR$$[医疗费总额]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("dise_codg$$病种编码$$CHAR$$[病种编码]~~dise_name$$病种名称$$CHAR$$[病种名称]~~");
		stringBuilder.Append("acct_used_flag$$个人账户使用标志$$CHAR$$[个人账户使用标志]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("mcs_trac_cnt$$耗材追溯码数量$$CHAR$$[耗材追溯码数量]~~minpacunt_drug_trac_cnt$$最小包装追溯码数量$$CHAR$$[最小包装追溯码数量]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("开始时间", 开始时间);
		dictionary.Add("医疗费总额", 医疗费总额);
		dictionary.Add("险种类型", 险种类型);
		dictionary.Add("病种编码", 病种编码);
		dictionary.Add("病种名称", 病种名称);
		dictionary.Add("个人账户使用标志", 个人账户使用标志);
		dictionary.Add("医疗类别", 医疗类别);
		string value = DataSource.Compute("SUM(结算应上传追溯码数量)", "目录类别='101'and 拆零标志='0'").ToString();
		string value2 = DataSource.Compute("SUM(结算应上传追溯码数量)", "目录类别='301'and 拆零标志='0'").ToString();
		dictionary.Add("耗材追溯码数量", value2);
		dictionary.Add("最小包装追溯码数量", value);
		JObject val2 = new JObject();
		JArray val3 = new JArray();
		foreach (DataRow row in DataSource.Rows)
		{
			JObject val4 = new JObject();
			val4.Add("med_list_codg", JToken.op_Implicit(row["医疗目录编码"].ToString()));
			val4.Add("drug_dosunt", JToken.op_Implicit(row["药品单位"].ToString()));
			val4.Add("hosp_appr_flag", JToken.op_Implicit("1"));
			val3.Add((JToken)(object)val4);
		}
		val2.Add("fee_detl_ext", (JToken)(object)val3);
		val2.Add("new_dual_channel", JToken.op_Implicit("1"));
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "druginfo", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val5 = JObject.Parse(paraIn_DataValue);
		val5.Add("exp_content", (JToken)(object)val2);
		val.Add("druginfo", (JToken)(object)val5);
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~rxno$$处方号$$CHAR$$[处方号]~~");
		stringBuilder.Append("rx_circ_flag$$外购处方标志$$CHAR$$[外购处方标志]~~fee_ocur_time$$费用发生时间$$CHAR$$[费用发生时间]~~");
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~");
		stringBuilder.Append("det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~cnt$$数量$$DECIMAL$$[数量]~~");
		stringBuilder.Append("pric$$单价$$DECIMAL$$[单价]~~sin_dos_dscr$$单次剂量描述$$CHAR$$[单次剂量描述]~~");
		stringBuilder.Append("used_frqu_dscr$$使用频次描述$$CHAR$$[使用频次描述]~~prd_days$$周期天数$$CHAR$$[周期天数]~~");
		stringBuilder.Append("medc_way_dscr$$用药途径描述$$CHAR$$[用药途径描述]~~bilg_dr_codg$$开单医生编码$$CHAR$$[开单医生编码]~~");
		stringBuilder.Append("bilg_dr_name$$开单医师姓名$$CHAR$$[开单医师姓名]~~tcmdrug_used_way$$中药使用方式$$CHAR$$[中药使用方式]~~");
		stringBuilder.Append("hosp_appr_flag$$医院审批标志$$CHAR$$[医院审批标志]~~drug_dosunt$$药品发药单位$$CHAR$$[药品发药单位]~~drug_trac_info$$追溯码节点信息$$CHAR$$[追溯码节点信息]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "drugdetail", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val6 = JArray.Parse(paraIn_DataValue2);
		foreach (JObject item in val6)
		{
			JObject val7 = item;
			JArray val8 = JArray.Parse(((object)val7["drug_trac_info"]).ToString());
			val7["drug_trac_info"] = (JToken)(object)val8;
		}
		val.Add("drugdetail", (JToken)(object)val6);
		text3 = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "2102", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_药店结算撤销_2103(string 结算ID, string 就诊ID, string 人员编号, ref string DataValue)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "职工双通道_药店结算撤销_2103";
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]");
		text = stringBuilder.ToString();
		dictionary.Add("结算ID", 结算ID);
		dictionary.Add("就诊ID", 就诊ID);
		dictionary.Add("人员编号", 人员编号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!RX_GetParaInValue(text2, "2103", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 粤医保库存上传_YDZF102(DataTable DataSource, ref string DataValue)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "粤医保库存上传_YDZF102";
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~inv_chg_type$$库存变更类型$$CHAR$$[库存变更类型]~~");
		stringBuilder.Append("fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~fixmedins_hilist_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~");
		stringBuilder.Append("fixmedins_bchno$$定点医药机构批次流水号$$CHAR$$[定点医药机构批次流水号]~~pric$$单价$$DECIMAL$$[单价]~~");
		stringBuilder.Append("cnt$$当前数量$$DECIMAL$$[当前数量]~~rx_flag$$处方药标志$$CHAR$$[处方药标志]~~");
		stringBuilder.Append("inv_chg_time$$库存变更时间$$CHAR$$[库存变更时间]~~inv_chg_opter_name$$库存变更经办人姓名$$CHAR$$[库存变更经办人姓名]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~trdn_flag$$拆零标志$$CHAR$$[拆零标志]~~");
		stringBuilder.Append("minPacCnt$$最小包装数量$$CHAR$$[最小包装数量]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "data", text, DataSource, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val2 = JArray.Parse(paraIn_DataValue);
		val.Add("data", (JToken)(object)val2);
		text3 = ((JToken)val).ToString((Formatting)0, new JsonConverter[0]);
		if (!RX_GetParaInValue(text2, "YDZF102", text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 明细审核分析服务(string 交易编号, ref string DataValue, Dictionary<string, string> Listobject, DataTable operationData, DataTable prescriptionData, DataTable diagnosisData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Expected Obj, but got Unknown
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Expected Obj, but got Unknown
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Expected Obj, but got Unknown
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Expected Obj, but got Unknown
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Expected Obj, but got Unknown
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Expected Obj, but got Unknown
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "明细审核分析服务_" + 交易编号;
		string text3 = "";
		JObject val = new JObject();
		stringBuilder.Clear();
		stringBuilder.Append("rx_id$$处方医嘱标识$$CHAR$$[处方医嘱标识]~~rxno$$处方号$$CHAR$$[处方号]~~");
		stringBuilder.Append("grpno$$组编号$$CHAR$$[组编号]~~long_drord_flag$$是否为长期医嘱$$CHAR$$[是否为长期医嘱]~~");
		stringBuilder.Append("hilist_type$$目录类别$$CHAR$$[目录类别]~~chrg_type$$收费类别$$CHAR$$[收费类别]~~");
		stringBuilder.Append("drord_bhvr$$医嘱行为$$CHAR$$[医嘱行为]~~hilist_code$$医保目录代码$$CHAR$$[医保目录代码]~~");
		stringBuilder.Append("hilist_name$$医保目录名称$$CHAR$$[医保目录名称]~~hilist_dosform$$医保目录药品剂型$$CHAR$$[医保目录药品剂型]~~");
		stringBuilder.Append("hilist_lv$$医保目录等级$$CHAR$$[医保目录等级]~~hilist_pric$$医保目录价格$$DECIMAL$$[医保目录价格]~~");
		stringBuilder.Append("lv1_hosp_item_pric$$一级医院目录价格$$DECIMAL$$[一级医院目录价格]~~lv2_hosp_item_pric$$二级医院目录价格$$DECIMAL$$[二级医院目录价格]~~");
		stringBuilder.Append("lv3_hosp_item_pric$$三级医院目录价格$$DECIMAL$$[三级医院目录价格]~~hilist_memo$$医保目录备注$$CHAR$$[医保目录备注]~~");
		stringBuilder.Append("hosplist_code$$医院目录代码$$CHAR$$[医院目录代码]~~hosplist_name$$医院目录名称$$CHAR$$[医院目录名称]~~");
		stringBuilder.Append("hosplist_dosform$$医院目录药品剂型$$CHAR$$[医院目录药品剂型]~~cnt$$数量$$DECIMAL$$[数量]~~");
		stringBuilder.Append("pric$$单价$$DECIMAL$$[单价]~~sumamt$$总费用$$DECIMAL$$[总费用]~~");
		stringBuilder.Append("ownpay_amt$$自费金额$$DECIMAL$$[自费金额]~~selfpay_amt$$自付金额$$DECIMAL$$[自付金额]~~");
		stringBuilder.Append("spec$$规格$$CHAR$$[规格]~~spec_unt$$数量单位$$CHAR$$[数量单位]~~");
		stringBuilder.Append("drord_begn_date$$医嘱开始日期$$CHAR$$[医嘱开始日期]~~drord_stop_date$$医嘱停止日期$$CHAR$$[医嘱停止日期]~~");
		stringBuilder.Append("drord_dept_codg$$下达医嘱的科室标识$$CHAR$$[下达医嘱的科室标识]~~drord_dept_name$$下达医嘱科室名称$$CHAR$$[下达医嘱科室名称]~~");
		stringBuilder.Append("drord_dr_codg$$开处方医嘱医生标识$$CHAR$$[开处方医嘱医生标识]~~drord_dr_name$$开处方医嘱医生姓名$$CHAR$$[开处方医嘱医生姓名]~~");
		stringBuilder.Append("drord_dr_profttl$$开处方医嘱医职称$$CHAR$$[开处方医嘱医职称]~~curr_drord_flag$$是否当前处方医嘱$$CHAR$$[是否当前处方医嘱]");
		text = stringBuilder.ToString();
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "fsi_order_dtos", text, prescriptionData, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.Append("dise_id$$诊断标识$$CHAR$$[诊断标识]~~inout_dise_type$$出入诊断类别$$CHAR$$[出入诊断类别]~~");
		stringBuilder.Append("maindise_flag$$主诊断标志$$CHAR$$[主诊断标志]~~dias_srt_no$$诊断排序号$$CHAR$$[诊断排序号]~~");
		stringBuilder.Append("dise_codg$$诊断疾病编码$$CHAR$$[诊断疾病编码]~~dise_name$$诊断疾病名称$$CHAR$$[诊断疾病名称]~~");
		stringBuilder.Append("dise_date$$诊断日期$$CHAR$$[诊断日期]");
		text = stringBuilder.ToString();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "fsi_operation_dtos", text, diagnosisData, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊标识$$CHAR$$[就诊标识]~~medins_id$$医疗服务机构标识$$CHAR$$[医疗服务机构标识]~~");
		stringBuilder.Append("medins_name$$医疗机构名称$$CHAR$$[医疗机构名称]~~medins_admdvs$$医疗机构行政区划编码$$CHAR$$[医疗机构行政区划编码]~~");
		stringBuilder.Append("medins_type$$医疗服务机构类型$$CHAR$$[医疗服务机构类型]~~medins_lv$$医疗机构等级$$CHAR$$[医疗机构等级]~~");
		stringBuilder.Append("adm_date$$入院日期$$CHAR$$[入院日期]~~");
		stringBuilder.Append("dscg_date$$出院日期$$CHAR$$[出院日期]~~dscg_main_dise_codg$$主诊断编码$$CHAR$$[主诊断编码]~~");
		stringBuilder.Append("dscg_main_dise_name$$主诊断名称$$CHAR$$[主诊断名称]~~dr_codg$$医师标识$$CHAR$$[医师标识]~~");
		stringBuilder.Append("adm_dept_codg$$入院科室标识$$CHAR$$[入院科室标识]~~adm_dept_name$$入院科室名称$$CHAR$$[入院科室名称]~~");
		stringBuilder.Append("dscg_dept_codg$$出院科室标识$$CHAR$$[出院科室标识]~~dscg_dept_name$$出院科室名称$$CHAR$$[出院科室名称]~~");
		stringBuilder.Append("med_mdtrt_type$$就诊类型$$CHAR$$[就诊类型]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("matn_stas$$生育状态$$CHAR$$[生育状态]~~medfee_sumamt$$总费用$$DECIMAL$$[总费用]~~");
		stringBuilder.Append("ownpay_amt$$自费金额$$DECIMAL$$[自费金额]~~selfpay_amt$$自付金额$$DECIMAL$$[自付金额]~~");
		stringBuilder.Append("acct_payamt$$个人账户支付金额$$DECIMAL$$[个人账户支付金额]~~ma_amt$$救助金支付金额$$DECIMAL$$[救助金支付金额]~~");
		stringBuilder.Append("hifp_payamt$$统筹金支付金额$$DECIMAL$$[统筹金支付金额]~~setl_totlnum$$结算总次数$$DECIMAL$$[结算总次数]~~");
		stringBuilder.Append("insutype$$险种$$CHAR$$[险种]~~reim_flag$$报销标志$$CHAR$$[报销标志]~~");
		stringBuilder.Append("out_setl_flag$$异地结算标志$$CHAR$$[异地结算标志]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("就诊标识", Listobject["就诊ID"].ToString().Trim());
		dictionary.Add("医疗服务机构标识", Listobject["GDSSZAppKey"].ToString().Trim());
		dictionary.Add("医疗机构名称", Listobject["GDSSZAppKeyName"].ToString().Trim());
		dictionary.Add("医疗机构行政区划编码", InputKey["就医地医保区划代码"]);
		dictionary.Add("医疗服务机构类型", "2");
		dictionary.Add("医疗机构等级", "11");
		dictionary.Add("入院日期", Listobject["入院日期"].ToString().Trim());
		dictionary.Add("出院日期", Listobject["出院日期"].ToString().Trim());
		dictionary.Add("主诊断编码", Listobject["病种编码"].ToString().Trim());
		dictionary.Add("主诊断名称", Listobject["病种名称"].ToString().Trim());
		dictionary.Add("医师标识", Listobject["医师代码"].ToString().Trim());
		dictionary.Add("入院科室标识", Listobject["入院科室标识"].ToString().Trim());
		dictionary.Add("入院科室名称", "无");
		dictionary.Add("出院科室标识", "无");
		dictionary.Add("出院科室名称", "无");
		dictionary.Add("就诊类型", "3");
		dictionary.Add("医疗类别", Listobject["医疗类别代码"].ToString().Trim());
		dictionary.Add("生育状态", "0");
		dictionary.Add("总费用", Listobject["医疗费总额"].ToString().Trim());
		dictionary.Add("自费金额", Listobject["医疗费总额"].ToString().Trim());
		dictionary.Add("自付金额", "0");
		dictionary.Add("个人账户支付金额", Listobject["医疗费总额"].ToString().Trim());
		dictionary.Add("救助金支付金额", "0");
		dictionary.Add("统筹金支付金额", Listobject["统筹支付总额"].ToString().Trim());
		dictionary.Add("结算总次数", "1");
		dictionary.Add("险种", Listobject["险种类型"].ToString().Trim());
		dictionary.Add("报销标志", "0");
		dictionary.Add("异地结算标志", "0");
		string paraIn_DataValue3 = JParaInUtils.GetParaIn_DataValue(text2 + "fsi_encounter_dtos", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.Append("patn_id$$参保人标识$$CHAR$$[参保人标识]~~patn_name$$姓名$$CHAR$$[姓名]~~");
		stringBuilder.Append("gend$$性别$$CHAR$$[性别]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("poolarea$$统筹区编码$$CHAR$$[统筹区编码]~~curr_mdtrt_id$$当前就诊标识$$CHAR$$[当前就诊标识]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("参保人标识", Listobject["人员编号"].ToString().Trim());
		dictionary.Add("姓名", Listobject["姓名"].ToString().Trim());
		dictionary.Add("性别", Listobject["性别"].ToString().Trim());
		dictionary.Add("出生日期", Listobject["出生日期"].ToString().Trim());
		dictionary.Add("统筹区编码", Listobject["参保地医保区划"].ToString().Trim());
		dictionary.Add("当前就诊标识", Listobject["就诊ID"].ToString().Trim());
		string paraIn_DataValue4 = JParaInUtils.GetParaIn_DataValue(text2 + "patient_dtos", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.Append("syscode$$系统编码$$CHAR$$[系统编码]~~");
		stringBuilder.Append("task_id$$任务ID$$CHAR$$[任务ID]~~trig_scen$$触发场景$$CHAR$$[触发场景]");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("系统编码", "G3ERP");
		dictionary.Add("任务ID", Listobject["任务ID"].ToString());
		dictionary.Add("触发场景", "10");
		string paraIn_DataValue5 = JParaInUtils.GetParaIn_DataValue(text2 + "data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val2 = new JArray();
		JObject val3 = JObject.Parse(paraIn_DataValue5);
		JArray val4 = new JArray();
		JObject val5 = JObject.Parse(paraIn_DataValue4);
		JArray val6 = new JArray();
		JObject val7 = JObject.Parse(paraIn_DataValue3);
		JArray val8 = new JArray();
		JArray val9 = JArray.Parse(paraIn_DataValue2);
		JArray val10 = JArray.Parse(paraIn_DataValue);
		JArray val11 = new JArray();
		val.Add("data", (JToken)(object)val3);
		val3.Add("rule_ids", (JToken)(object)val2);
		val6.Add((JToken)(object)val7);
		val5.Add("fsi_encounter_dtos", (JToken)(object)val6);
		JArray val12 = new JArray();
		val5.Add("fsi_his_data_dto", (JToken)(object)val12);
		val7.Add("fsi_diagnose_dtos", (JToken)(object)val9);
		val7.Add("fsi_order_dtos", (JToken)(object)val10);
		JArray val13 = new JArray();
		val7.Add("fsi_operation_dtos", (JToken)(object)val13);
		val7.Add("bedno", (JToken)null);
		val7.Add("wardno", (JToken)null);
		val7.Add("wardarea_codg", (JToken)null);
		val4.Add((JToken)(object)val5);
		val3.Add("patient_dtos", (JToken)(object)val4);
		text3 = ((object)val).ToString();
		LogHelper.WriteLog(text2, text3);
		if (!GetParaInValue(text2, 交易编号, text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 事前提醒反馈服务(string 交易编号, DataTable dtResult, string 处理方式, string 处理原因, ref string DataValue)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "事前提醒服务反馈服务_" + 交易编号;
		string text3 = "";
		stringBuilder.Clear();
		stringBuilder.Append("warn_type$$反馈类型$$CHAR$$[反馈类型]~~");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("反馈类型", "1");
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "data", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.Append("warn_rslt_id$$违规标识$$CHAR$$[违规标识]~~");
		stringBuilder.Append("dspo_way$$处理方式$$CHAR$$[处理方式]~~dspo_way_rea$$处理原因$$CHAR$$[处理原因]~~");
		text = stringBuilder.ToString();
		dictionary.Clear();
		dictionary.Add("违规标识", dtResult.Rows[0]["违规标识"].ToString());
		dictionary.Add("处理方式", 处理方式);
		dictionary.Add("处理原因", 处理原因);
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "warns", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		JArray val2 = JArray.Parse("[" + paraIn_DataValue2 + "]");
		JObject val3 = JObject.Parse(paraIn_DataValue);
		val3.Add("warns", (JToken)(object)val2);
		val.Add("data", (JToken)(object)val3);
		text3 = ((object)val).ToString();
		LogHelper.WriteLog(text2, text3);
		if (!GetParaInValue(text2, 交易编号, text3, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 个账支付回写_90514(string 人员编号, string 就诊凭证类型, string 就诊凭证编号, string 医保结算ID, string 个人支付金额, string 现金支付金额, string 社保卡识别码, string 社保卡号, string 社保卡版本号, ref string DataValue)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "个账支付回写_90514";
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("mdtrt_cert_no$$就诊凭证$$CHAR$$[就诊凭证编号]~~setl_id$$医保结算ID$$CHAR$$[医保结算ID]~~");
		stringBuilder.Append("psn_cash_pay$$个人现金金额$$CHAR$$[个人现金金额]~~acct_pay$$个人支付金额$$CHAR$$[个人支付金额]~~");
		stringBuilder.Append("ssc_sn$$社保卡识别码$$CHAR$$[社保卡识别码]~~sscno$$社保卡号$$CHAR$$[社保卡号]~~ssc_ver$$社保卡版本号$$CHAR$$[社保卡版本号]");
		text = stringBuilder.ToString();
		dictionary.Add("人员编号", 人员编号);
		dictionary.Add("就诊凭证类型", 就诊凭证类型);
		dictionary.Add("就诊凭证编号", 就诊凭证编号);
		dictionary.Add("医保结算ID", 医保结算ID);
		dictionary.Add("个人现金金额", 现金支付金额);
		dictionary.Add("个人支付金额", 个人支付金额);
		dictionary.Add("社保卡识别码", 社保卡识别码);
		dictionary.Add("社保卡号", 社保卡号);
		dictionary.Add("社保卡版本号", 社保卡版本号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		JArray val2 = new JArray();
		val2.Add((JToken)(object)JObject.Parse(paraIn_DataValue));
		val.Add("detail", (JToken)(object)val2);
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "90514", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 提取异地清分明细_3260(string 结算年度, string 结算月份, string 开始行数, ref string DataValue)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "提取异地清分明细_3260";
		stringBuilder.Append("trt_year$$结算年度$$CHAR$$[结算年度]~~trt_month$$结算月份$$CHAR$$[结算月份]~~startrow$$开始行数$$CHAR$$[开始行数]");
		text = stringBuilder.ToString();
		dictionary.Add("结算年度", 结算年度);
		dictionary.Add("结算月份", 结算月份);
		dictionary.Add("开始行数", 开始行数);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3260", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 异地清分结果确认_3261(string 结算年度, string 结算月份, string 总行数, DataTable ItemRow, ref string DataValue)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		JObject val = new JObject();
		string text2 = "提取异地清分明细_3261";
		stringBuilder.Append("trt_year$$结算年度$$CHAR$$[结算年度]~~trt_month$$结算月份$$CHAR$$[结算月份]~~totalrow$$总行数$$CHAR$$[总行数]");
		text = stringBuilder.ToString();
		dictionary.Add("结算年度", 结算年度);
		dictionary.Add("结算月份", 结算月份);
		dictionary.Add("总行数", 总行数);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		stringBuilder.Clear();
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~mdtrt_id$$就诊登记号$$CHAR$$[就诊登记号]~~");
		stringBuilder.Append("mdtrt_setl_time$$就诊结算时间$$CHAR$$[就诊结算时间]~~setl_sn$$结算流水号$$CHAR$$[结算流水号]~~");
		stringBuilder.Append("medfee_sumamt$$中心端总费用$$CHAR$$[中心端总费用]~~optins_pay_sumamt$$经办机构支付总额$$CHAR$$[经办机构支付总额]~~");
		stringBuilder.Append("cnfm_flag$$确认标志$$CHAR$$[确认标志]");
		text = stringBuilder.ToString();
		text = text.Replace("[确认标志]", "1");
		dictionary.Clear();
		string paraIn_DataValue2 = JParaInUtils.GetParaIn_DataValue(text2 + "drugdetail", text, ItemRow, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JArray val2 = JArray.Parse(paraIn_DataValue2);
		val.Add("detail", (JToken)(object)val2);
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3261", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}

	public static bool 异地清分结果确认回退_3262(string 结算年度, string 结算月份, string 原交易流水号, ref string DataValue)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		string text2 = "提取异地清分明细_3261";
		stringBuilder.Append("trt_year$$结算年度$$CHAR$$[结算年度]~~trt_month$$结算月份$$CHAR$$[结算月份]~~otransid$$原交易流水号$$CHAR$$[原交易流水号]");
		text = stringBuilder.ToString();
		dictionary.Add("结算年度", 结算年度);
		dictionary.Add("结算月份", 结算月份);
		dictionary.Add("原交易流水号", 原交易流水号);
		string paraIn_DataValue = JParaInUtils.GetParaIn_DataValue(text2 + "Input数据", text, dictionary, ref flag);
		if (!flag)
		{
			ErrorMsg = text2 + "失败：" + JParaInUtils.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		JObject val = new JObject();
		val.Add("data", (JToken)(object)JObject.Parse(paraIn_DataValue));
		paraIn_DataValue = ((object)val).ToString();
		if (!GetParaInValue(text2, "3262", paraIn_DataValue, ref DataValue))
		{
			return false;
		}
		return true;
	}
}
