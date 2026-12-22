using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using Drug.AppUtils;
using Drug.WebAPI.JsonUtils;
using Newtonsoft.Json.Linq;

namespace Drug.AppWin.Insurance;

public class InsureParaOut
{
	public static string ErrorMsg = "";

	public static Dictionary<string, string> NameValue = new Dictionary<string, string>();

	public static Dictionary<string, string> FieldValue = new Dictionary<string, string>();

	private static DataTable dtNameRecored = new DataTable();

	private static DataTable dtValueRecord = new DataTable();

	public static DataSet ValueRecord = new DataSet();

	public static DataSet NameRecord = new DataSet();

	public static DataSet DLoadRecord = new DataSet();

	public static bool 明细审核分析服务2(string ParaValue, string 交易编号)
	{
		string text = "明细审核分析服务_" + 交易编号;
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【明细审核分析服务_" + 交易编号 + "】";
		text3 = "result";
		text4 = "result";
		text6 = "违规信息";
		stringBuilder.Clear();
		stringBuilder.Append("jr_id,rule_id,rule_name,vola_cont,patn_id,mdtrt_id,vola_amt,");
		stringBuilder.Append("vola_amt_stas,sev_deg,vola_evid,vola_bhvr_type,task_id");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("违规标识,规则ID,规则名称,违规内容,参保人ID,就诊ID,违规金额,");
		stringBuilder.Append("违规金额计算状态,严重程度,违规依据,违规行为分类,任务ID");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("jr_id$$违规标识$$CHAR$$[违规标识]~~rule_id$$规则ID$$CHAR$$[规则ID]~~");
		stringBuilder.Append("rule_name$$规则名称$$CHAR$$[规则名称]~~vola_cont$$违规内容$$CHAR$$[违规内容]~~");
		stringBuilder.Append("patn_id$$参保人ID$$CHAR$$[参保人ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("vola_amt$$违规金额$$DECIMAL$$[违规金额]~~");
		stringBuilder.Append("vola_amt_stas$$违规金额计算状态$$CHAR$$[违规金额计算状态]~~sev_deg$$严重程度$$CHAR$$[严重程度]~~");
		stringBuilder.Append("vola_evid$$违规依据$$CHAR$$[违规依据]~~vola_bhvr_type$$违规行为分类$$CHAR$$[违规行为分类]~~");
		stringBuilder.Append("task_id$$任务ID$$CHAR$$[任务ID]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool GetParaOutValue(string FOprName, string ParaValue)
	{
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("infcode$$交易状态码$$CHAR$$[交易状态码]~~inf_refmsgid$$接收方报文ID$$CHAR$$[接收方报文ID]~~");
		stringBuilder.Append("refmsg_time$$接收报文时间$$CHAR$$[接收报文时间]~~respond_time$$响应报文时间$$CHAR$$[响应报文时间]~~");
		stringBuilder.Append("cainfo$$数字签名信息$$CHAR$$[数字签名信息]~~signtype$$签名类型$$CHAR$$[签名类型]~~");
		stringBuilder.Append("err_msg$$错误信息$$CHAR$$[错误信息]~~warn_msg$$提示信息$$CHAR$$[提示信息]~~");
		stringBuilder.Append("output$$交易输出$$CHAR$$[交易输出]");
		text = stringBuilder.ToString();
		NameValue.Clear();
		FieldValue.Clear();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(FOprName, ParaValue, text, NameValue, FieldValue))
		{
			ErrorMsg = FOprName + "解析返回失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		LogHelper.WriteLog(FOprName + "返回Key", AccesserHelperUtils.ConvertDictionaryToString(FieldValue));
		LogHelper.WriteLog(FOprName + "返回Value", AccesserHelperUtils.ConvertDictionaryToString(NameValue));
		if (!FieldValue.ContainsKey("infcode"))
		{
			ErrorMsg = FOprName + "接口返回信息不包含节点：infcode,返回数据异常:" + ParaValue;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		if (FieldValue["infcode"].ToString().Trim() != "0")
		{
			if (FieldValue.ContainsKey("err_msg"))
			{
				ErrorMsg = FOprName + "接口返回交易状态【infcode：" + FieldValue["infcode"] + "】,交易失败：" + FieldValue["err_msg"];
				LogHelper.WriteLog(FOprName, ErrorMsg);
				return false;
			}
			ErrorMsg = FOprName + "接口返回交易状态【infcode：" + FieldValue["infcode"] + "】,交易不成功！";
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		return true;
	}

	private static bool Check_Empty_output(string FOprName)
	{
		string text = FieldValue["output"].ToString();
		if (text.ToString().Trim() == "")
		{
			ErrorMsg = FOprName + "接口返回信息包含交易输出节点：output空值！";
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		return true;
	}

	private static bool GetNodeValueByName(string FOprName, string RetValue, string NodeName, ref string NodeValue)
	{
		JObject val = JObject.Parse(RetValue);
		if (val[NodeName] == null)
		{
			NodeValue = "";
		}
		else
		{
			NodeValue = ((object)val[NodeName]).ToString();
		}
		return true;
	}

	public static bool Check_NoRetValue(string FOprName, string ParaValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(FOprName, ParaValue))
		{
			return false;
		}
		return true;
	}

	private static bool GetNameValueRecord(string FOprName, string NodeName, string ValueName, string ValueColumns, string CName, string NameColumns, string DataKey, bool ArrayFlag)
	{
		string NodeValue = "";
		FOprName = FOprName + "节点【" + NodeName + "】解析数据表";
		try
		{
			dtNameRecored = DataTableUtils.CreateDT(CName, NameColumns);
			dtValueRecord = DataTableUtils.CreateDT(ValueName, ValueColumns);
			ValueRecord.Tables.Add(dtValueRecord);
			NameRecord.Tables.Add(dtNameRecored);
			if (!GetNodeValueByName(FOprName, FieldValue["output"], NodeName, ref NodeValue))
			{
				return false;
			}
			if (NodeValue.ToString().Trim() == "")
			{
				ErrorMsg = FOprName + "接口返回信息【" + NodeName + "】空值！";
				LogHelper.WriteLog(FOprName, ErrorMsg);
				return false;
			}
			if (ArrayFlag)
			{
				if (!JParaOutUtils.GetParaOut_NameValueRecord_Array(FOprName, NodeValue, DataKey, dtNameRecored, dtValueRecord))
				{
					ErrorMsg = JParaOutUtils.ErrorMsg;
					return false;
				}
			}
			else if (!JParaOutUtils.GetParaOut_NameValueRecord(FOprName, NodeValue, DataKey, dtNameRecored, dtValueRecord))
			{
				ErrorMsg = JParaOutUtils.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + "异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	public static bool 签到_9001(string ParaValue, ref string sign_time, ref string sign_no)
	{
		string text = "签到_9001";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		string NodeValue = "";
		GetNodeValueByName(text + "节点result", FieldValue["output"], "signinoutb", ref NodeValue);
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息signoutoutb空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		GetNodeValueByName(text + "节点sign_time  ", NodeValue, "sign_time", ref sign_time);
		GetNodeValueByName(text + "节点sign_no  ", NodeValue, "sign_no", ref sign_no);
		if (sign_no.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息sign_no空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool 签退_9002(string ParaValue, ref string sign_time)
	{
		string text = "签退_9002";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		string NodeValue = "";
		GetNodeValueByName(text + "节点result", FieldValue["output"], "signoutoutb", ref NodeValue);
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息signoutoutb空值，签退失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		GetNodeValueByName(text + "节点sign_time  ", NodeValue, "sign_time", ref sign_time);
		return true;
	}

	public static bool 人员信息获取_1101(string ParaValue, string ProCode)
	{
		string text = "人员信息获取_1101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		if (ProCode == "4401")
		{
			JArray val = JArray.Parse(FieldValue["output"]);
			FieldValue["output"] = ((object)val[0]).ToString();
		}
		text8 = "【基本信息-baseinfo】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "psn_no,psn_cert_type,certno,psn_name,gend,naty,brdy,age";
		text7 = "人员编号,人员证件类型,证件号码,人员姓名,性别,民族,出生日期,年龄";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~psn_name$$人员姓名$$CHAR$$[人员姓名]~~");
		stringBuilder.Append("gend$$性别$$CHAR$$[性别]~~naty$$民族$$CHAR$$[民族]~~");
		stringBuilder.Append("brdy$$出生日期$$CHAR$$[出生日期]~~age$$年龄$$CHAR$$[年龄]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【参保信息-insuinfo】";
		text3 = "insuinfo";
		text4 = "insuinfo";
		text6 = "参保信息";
		text5 = "balc,insutype,psn_type,psn_insu_stas,psn_insu_date,paus_insu_date,cvlserv_flag,insuplc_admdvs,emp_name";
		text7 = "余额,险种类型,人员类别,人员参保状态,个人参保日期,暂停参保日期,公务员标志,参保地医保区划,单位名称";
		stringBuilder.Clear();
		stringBuilder.Append("balc$$余额$$CHAR$$[余额]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("psn_type$$人员类别$$CHAR$$[人员类别]~~psn_insu_stas$$人员参保状态$$CHAR$$[人员参保状态]~~");
		stringBuilder.Append("psn_insu_date$$个人参保日期$$CHAR$$[个人参保日期]~~paus_insu_date$$暂停参保日期$$CHAR$$[暂停参保日期]~~");
		stringBuilder.Append("cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~insuplc_admdvs$$参保地医保区划$$CHAR$$[参保地医保区划]~~");
		stringBuilder.Append("emp_name$$单位名称$$CHAR$$[单位名称]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		if (ProCode != "4401")
		{
			text8 = "【身份信息列表-idetinfo】";
			text3 = "idetinfo";
			text4 = "idetinfo";
			text6 = "身份信息";
			text5 = "psn_idet_type,psn_type_lv,memo,begntime,endtime";
			text7 = "人员身份类别,人员类别等级,备注,开始时间,结束时间";
			stringBuilder.Clear();
			stringBuilder.Append("psn_idet_type$$人员身份类别$$CHAR$$[人员身份类别]~~psn_type_lv$$人员类别等级$$CHAR$$[人员类别等级]~~");
			stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
			stringBuilder.Append("endtime$$结束时间$$CHAR$$[结束时间]");
			text2 = stringBuilder.ToString();
			if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
			{
				return false;
			}
			if (NodeValue.ToString().Trim() == "")
			{
				ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
			{
				return false;
			}
		}
		return true;
	}

	public static bool 社保卡密码校验_90991(string ParaValue)
	{
		string text = "社保卡密码校验_90991";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息-result】";
		text3 = "result";
		text4 = "result";
		text6 = "基本信息";
		text5 = "psn_no,card_stat,certno,psn_name,check_stat,sscno_check_stat";
		text7 = "人员编号,社保卡状态,证件号码,人员姓名,校验结果,社保卡号校验结果";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~card_stat$$社保卡状态$$CHAR$$[社保卡状态]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~psn_name$$人员姓名$$CHAR$$[人员姓名]~~");
		stringBuilder.Append("check_stat$$校验结果$$CHAR$$[校验结果]~~sscno_check_stat$$社保卡号校验结果$$CHAR$$[社保卡号校验结果]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 待遇享受检查_2001(string ParaValue)
	{
		string text = "人员信息获取_1101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【待遇检查-trtinfo】";
		text3 = "trtinfo";
		text4 = "trtinfo";
		text6 = "待遇检查";
		text5 = "psn_no,trt_chk_type,fund_pay_type,trt_enjymnt_flag,begndate,enddate,trt_chk_rslt";
		text7 = "人员编号,待遇检查类型,基金支付类型,基金款项待遇享受标志,开始日期,结束日期,待遇检查结果";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~trt_chk_type$$待遇检查类型$$CHAR$$[待遇检查类型]~~");
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~trt_enjymnt_flag$$基金款项待遇享受标志$$CHAR$$[基金款项待遇享受标志]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("trt_chk_rslt$$待遇检查结果$$CHAR$$[待遇检查结果]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 就诊信息查询_5201(string ParaValue)
	{
		string text = "就诊信息查询_5201";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【就诊信息查询-mdtrtinfo】";
		text3 = "mdtrtinfo";
		text4 = "mdtrtinfo";
		text6 = "就诊信息查询";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,psn_no,psn_cert_type,certno,psn_name,gend,naty,brdy,");
		stringBuilder.Append("age,coner_name,tel,insutype,psn_type,maf_psn_flag,cvlserv_flag,flxempe_flag,");
		stringBuilder.Append("nwb_flag,insu_optins,emp_name,begntime,endtime,mdtrt_cert_type,med_type,ars_year_ipt_flag,");
		stringBuilder.Append("pre_pay_flag,ipt_otp_no,medrcdno,atddr_no,chfpdr_name,adm_dept_codg,adm_dept_name,adm_bed,");
		stringBuilder.Append("dscg_maindiag_code,dscg_maindiag_name,dscg_dept_codg,dscg_dept_name,dscg_bed,dscg_way,main_cond_dscr,dise_codg,");
		stringBuilder.Append("dise_name,oprn_oprt_code,oprn_oprt_name,otp_diag_info,inhosp_stas,die_date,ipt_days,fpsc_no,");
		stringBuilder.Append("matn_type,birctrl_type,latechb_flag,geso_val,fetts,fetus_cnt,pret_flag,birctrl_matn_date,");
		stringBuilder.Append("cop_flag,opter_id,opter_name,opt_time,memo");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,人员编号,人员证件类型,证件号码,人员姓名,性别,民族,出生日期,");
		stringBuilder.Append("年龄,联系人姓名,联系电话,险种类型,人员类别,医疗救助对象标志,公务员标志,灵活就业标志,");
		stringBuilder.Append("新生儿标志,参保机构医保区划,单位名称,开始时间,结束时间,就诊凭证类型,医疗类别,跨年度住院标志,");
		stringBuilder.Append("先行支付标志,住院/门诊号,病历号,主治医生编码,主诊医师姓名,入院科室编码,入院科室名称,入院床位,");
		stringBuilder.Append("住院主诊断代码,住院主诊断名称,出院科室编码,出院科室名称,出院床位,离院方式,主要病情描述,病种编码,");
		stringBuilder.Append("病种名称,手术操作代码,手术操作名称,门诊诊断信息,在院状态,死亡日期,住院天数,计划生育服务证号,");
		stringBuilder.Append("生育类别,计划生育手术类别,晚育标志,孕周数,胎次,胎儿数,早产标志,计划生育手术或生育日期,");
		stringBuilder.Append("伴有并发症标志,经办人ID,经办人姓名,经办时间,备注");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~gend$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("naty$$民族$$CHAR$$[民族]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("age$$年龄$$CHAR$$[年龄]~~coner_name$$联系人姓名$$CHAR$$[联系人姓名]~~");
		stringBuilder.Append("tel$$联系电话$$CHAR$$[联系电话]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("psn_type$$人员类别$$CHAR$$[人员类别]~~maf_psn_flag$$医疗救助对象标志$$CHAR$$[医疗救助对象标志]~~");
		stringBuilder.Append("cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~flxempe_flag$$灵活就业标志$$CHAR$$[灵活就业标志]~~");
		stringBuilder.Append("nwb_flag$$新生儿标志$$CHAR$$[新生儿标志]~~insu_optins$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~");
		stringBuilder.Append("emp_name$$单位名称$$CHAR$$[单位名称]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("endtime$$结束时间$$CHAR$$[结束时间]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~ars_year_ipt_flag$$跨年度住院标志$$CHAR$$[跨年度住院标志]~~");
		stringBuilder.Append("pre_pay_flag$$先行支付标志$$CHAR$$[先行支付标志]~~ipt_otp_no$$住院/门诊号$$CHAR$$[住院/门诊号]~~");
		stringBuilder.Append("medrcdno$$病历号$$CHAR$$[病历号]~~atddr_no$$主治医生编码$$CHAR$$[主治医生编码]~~");
		stringBuilder.Append("chfpdr_name$$主诊医师姓名$$CHAR$$[主诊医师姓名]~~adm_dept_codg$$入院科室编码$$CHAR$$[入院科室编码]~~");
		stringBuilder.Append("adm_dept_name$$入院科室名称$$CHAR$$[入院科室名称]~~adm_bed$$入院床位$$CHAR$$[入院床位]~~");
		stringBuilder.Append("dscg_maindiag_code$$住院主诊断代码$$CHAR$$[住院主诊断代码]~~dscg_maindiag_name$$住院主诊断名称$$CHAR$$[住院主诊断名称]~~");
		stringBuilder.Append("dscg_dept_codg$$出院科室编码$$CHAR$$[出院科室编码]~~dscg_dept_name$$出院科室名称$$CHAR$$[出院科室名称]~~");
		stringBuilder.Append("dscg_bed$$出院床位$$CHAR$$[出院床位]~~dscg_way$$离院方式$$CHAR$$[离院方式]~~");
		stringBuilder.Append("main_cond_dscr$$主要病情描述$$CHAR$$[主要病情描述]~~dise_codg$$病种编码$$CHAR$$[病种编码]~~");
		stringBuilder.Append("dise_name$$病种名称$$CHAR$$[病种名称]~~oprn_oprt_code$$手术操作代码$$CHAR$$[手术操作代码]~~");
		stringBuilder.Append("oprn_oprt_name$$手术操作名称$$CHAR$$[手术操作名称]~~otp_diag_info$$门诊诊断信息$$CHAR$$[门诊诊断信息]~~");
		stringBuilder.Append("inhosp_stas$$在院状态$$CHAR$$[在院状态]~~die_date$$死亡日期$$CHAR$$[死亡日期]~~");
		stringBuilder.Append("ipt_days$$住院天数$$CHAR$$[住院天数]~~fpsc_no$$计划生育服务证号$$CHAR$$[计划生育服务证号]~~");
		stringBuilder.Append("matn_type$$生育类别$$CHAR$$[生育类别]~~birctrl_type$$计划生育手术类别$$CHAR$$[计划生育手术类别]~~");
		stringBuilder.Append("latechb_flag$$晚育标志$$CHAR$$[晚育标志]~~geso_val$$孕周数$$CHAR$$[孕周数]~~");
		stringBuilder.Append("fetts$$胎次$$CHAR$$[胎次]~~fetus_cnt$$胎儿数$$CHAR$$[胎儿数]~~");
		stringBuilder.Append("pret_flag$$早产标志$$CHAR$$[早产标志]~~birctrl_matn_date$$计划生育手术或生育日期$$CHAR$$[计划生育手术或生育日期]~~");
		stringBuilder.Append("cop_flag$$伴有并发症标志$$CHAR$$[伴有并发症标志]~~opter_id$$经办人ID$$CHAR$$[经办人ID]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~opt_time$$经办时间$$CHAR$$[经办时间]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 诊断信息查询_5202(string ParaValue)
	{
		string text = "诊断信息查询_5202";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【诊断信息查询-diseinfo】";
		text3 = "diseinfo";
		text4 = "diseinfo";
		text6 = "诊断信息查询";
		stringBuilder.Clear();
		stringBuilder.Append("diag_info_id,mdtrt_id,psn_no,inout_diag_type,diag_type,maindiag_flag,diag_srt_no,diag_code,");
		stringBuilder.Append("diag_name,adm_cond,diag_dept,dise_dor_no,dise_dor_name,diag_time,opter_id,opter_name,opt_time");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("诊断信息ID,就诊ID,人员编号,出入院诊断类别,诊断类别,主诊断标志,诊断排序号,诊断代码,");
		stringBuilder.Append("诊断名称,入院病情,诊断科室,诊断医生编码,诊断医生姓名,诊断时间,经办人ID,经办人姓名,经办时间");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("diag_info_id$$诊断信息ID$$CHAR$$[诊断信息ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~inout_diag_type$$出入院诊断类别$$CHAR$$[出入院诊断类别]~~");
		stringBuilder.Append("diag_type$$诊断类别$$CHAR$$[诊断类别]~~maindiag_flag$$主诊断标志$$CHAR$$[主诊断标志]~~");
		stringBuilder.Append("diag_srt_no$$诊断排序号$$CHAR$$[诊断排序号]~~diag_code$$诊断代码$$CHAR$$[诊断代码]~~");
		stringBuilder.Append("diag_name$$诊断名称$$CHAR$$[诊断名称]~~adm_cond$$入院病情$$CHAR$$[入院病情]~~");
		stringBuilder.Append("diag_dept$$诊断科室$$CHAR$$[诊断科室]~~dise_dor_no$$诊断医生编码$$CHAR$$[诊断医生编码]~~");
		stringBuilder.Append("dise_dor_name$$诊断医生姓名$$CHAR$$[诊断医生姓名]~~diag_time$$诊断时间$$CHAR$$[诊断时间]~~");
		stringBuilder.Append("opter_id$$经办人ID$$CHAR$$[经办人ID]~~opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~");
		stringBuilder.Append("opt_time$$经办时间$$CHAR$$[经办时间]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 慢特病用药记录查询_5205(string ParaValue)
	{
		string text = "慢特病用药记录查询_5205";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【慢特病用药记录-feedetail】";
		text3 = "feedetail";
		text4 = "feedetail";
		text6 = "慢特病用药记录";
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn,rx_drord_no,fixmedins_code,fixmedins_name,psn_no,med_type,fee_ocur_time,cnt,");
		stringBuilder.Append("pric,chrgitm_lv,hilist_code,hilist_name,list_type,med_list_codg,medins_list_codg,medins_list_name,");
		stringBuilder.Append("med_chrgitm_type,prodname,spec,dosform_name,lmt_used_flag,hosp_prep_flag,hosp_appr_flag,tcmdrug_used_way,");
		stringBuilder.Append("prodplac_type,bas_medn_flag,hi_nego_drug_flag,chld_medc_flag,etip_flag,etip_hosp_code,dscg_tkdrug_flag,list_sp_item_flag,matn_fee_flag");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("费用明细流水号,处方/医嘱号,定点医药机构编号,定点医药机构名称,人员编号,医疗类别,费用发生时间,数量,");
		stringBuilder.Append("单价,收费项目等级,医保目录编码,医保目录名称,目录类别,医疗目录编码,医药机构目录编码,医药机构目录名称,");
		stringBuilder.Append("医疗收费项目类别,商品名,规格,剂型名称,限制使用标志,医院制剂标志,医院审批标志,中药使用方式,");
		stringBuilder.Append("生产地类别,基本药物标志,医保谈判药品标志,儿童用药标志,外检标志,外检医院编码,出院带药标志,目录特项标志,生育费用标志");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~rx_drord_no$$处方/医嘱号$$CHAR$$[处方/医嘱号]~~");
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("fee_ocur_time$$费用发生时间$$CHAR$$[费用发生时间]~~cnt$$数量$$CHAR$$[数量]~~");
		stringBuilder.Append("pric$$单价$$CHAR$$[单价]~~chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~");
		stringBuilder.Append("hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~hilist_name$$医保目录名称$$CHAR$$[医保目录名称]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~");
		stringBuilder.Append("medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~medins_list_name$$医药机构目录名称$$CHAR$$[医药机构目录名称]~~");
		stringBuilder.Append("med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~prodname$$商品名$$CHAR$$[商品名]~~");
		stringBuilder.Append("spec$$规格$$CHAR$$[规格]~~dosform_name$$剂型名称$$CHAR$$[剂型名称]~~");
		stringBuilder.Append("lmt_used_flag$$限制使用标志$$CHAR$$[限制使用标志]~~hosp_prep_flag$$医院制剂标志$$CHAR$$[医院制剂标志]~~");
		stringBuilder.Append("hosp_appr_flag$$医院审批标志$$CHAR$$[医院审批标志]~~tcmdrug_used_way$$中药使用方式$$CHAR$$[中药使用方式]~~");
		stringBuilder.Append("prodplac_type$$生产地类别$$CHAR$$[生产地类别]~~bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~");
		stringBuilder.Append("hi_nego_drug_flag$$医保谈判药品标志$$CHAR$$[医保谈判药品标志]~~chld_medc_flag$$儿童用药标志$$CHAR$$[儿童用药标志]~~");
		stringBuilder.Append("etip_flag$$外检标志$$CHAR$$[外检标志]~~etip_hosp_code$$外检医院编码$$CHAR$$[外检医院编码]~~");
		stringBuilder.Append("dscg_tkdrug_flag$$出院带药标志$$CHAR$$[出院带药标志]~~list_sp_item_flag$$目录特项标志$$CHAR$$[目录特项标志]~~");
		stringBuilder.Append("matn_fee_flag$$生育费用标志$$CHAR$$[生育费用标志]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 累计信息查询_5206(string ParaValue)
	{
		string text = "累计信息查询_5206";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【累计查询-cuminfo】";
		text3 = "cuminfo";
		text4 = "cuminfo";
		text6 = "累计查询";
		stringBuilder.Clear();
		stringBuilder.Append("insutype,year,cum_ym,cum_type_code,cum");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("险种类型,年度,累计年月,累计类别代码,累计值");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("insutype$$险种类型$$CHAR$$[险种类型]~~year$$年度$$CHAR$$[年度]~~");
		stringBuilder.Append("cum_ym$$累计年月$$CHAR$$[累计年月]~~cum_type_code$$累计类别代码$$CHAR$$[累计类别代码]~~");
		stringBuilder.Append("cum$$累计值$$CHAR$$[累计值]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 慢特病备案查询_5301(string ParaValue)
	{
		string text = "慢特病备案查询_5301";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【备案查询列表-feedetail】";
		text3 = "feedetail";
		text4 = "feedetail";
		text6 = "备案查询";
		text5 = "opsp_dise_code,opsp_dise_name,begndate,enddate";
		text7 = "门慢门特病种目录代码,门慢门特病种名称,开始日期,结束日期";
		stringBuilder.Clear();
		stringBuilder.Append("opsp_dise_code$$门慢门特病种目录代码$$CHAR$$[门慢门特病种目录代码]~~opsp_dise_name$$门慢门特病种名称$$CHAR$$[门慢门特病种名称]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 人员定点信息查询_5302(string ParaValue)
	{
		string text = "人员定点信息查询_5302";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【备案查询列表-psnfixmedin】";
		text3 = "psnfixmedin";
		text4 = "psnfixmedin";
		text6 = "备案查询";
		text5 = "psn_no,insutype,fix_srt_no,fixmedins_code,fixmedins_name,begndate,enddate,memo";
		text7 = "人员编号,险种类型,定点排序号,定点医药机构编号,定点医药机构名称,开始日期,结束日期,备注";
		stringBuilder.Clear();
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("fix_srt_no$$定点排序号$$CHAR$$[定点排序号]~~fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("enddate$$结束日期$$CHAR$$[结束日期]~~memo$$备注$$CHAR$$[备注]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构信息获取1201(string ParaValue)
	{
		string text = "医药机构信息获取1201";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息-medinsinfo】";
		text3 = "medinsinfo";
		text4 = "medinsinfo";
		text6 = "基本信息";
		text5 = "fixmedins_code,fixmedins_name,uscc,fixmedins_type,hosp_lv";
		text7 = "定点医药机构编号,定点医药机构名称,统一社会信用代码,定点医疗服务机构类型,医院等级";
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~");
		stringBuilder.Append("uscc$$统一社会信用代码$$CHAR$$[统一社会信用代码]~~fixmedins_type$$定点医疗服务机构类型$$CHAR$$[定点医疗服务机构类型]~~");
		stringBuilder.Append("hosp_lv$$医院等级$$CHAR$$[医院等级]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 字典表查询_1901(string ParaValue)
	{
		string text = "字典表查询_1901";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【字典下载-list】";
		text3 = "list";
		text4 = "list";
		text6 = "字典下载";
		text5 = "type,label,value,parentValue,sort,valiFlag,createUser,createDate,version";
		text7 = "字典类型,字典标签,字典键值,父字典键值,序号,权限标识,创建账户,创建时间,版本号";
		stringBuilder.Clear();
		stringBuilder.Append("type$$字典类型$$CHAR$$[字典类型]~~label$$字典标签$$CHAR$$[字典标签]~~");
		stringBuilder.Append("value$$字典键值$$CHAR$$[字典键值]~~parentValue$$父字典键值$$CHAR$$[父字典键值]~~");
		stringBuilder.Append("sort$$序号$$CHAR$$[序号]~~valiFlag$$权限标识$$CHAR$$[权限标识]~~");
		stringBuilder.Append("createUser$$创建账户$$CHAR$$[创建账户]~~createDate$$创建时间$$CHAR$$[创建时间]~~");
		stringBuilder.Append("version$$版本号$$CHAR$$[版本号]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医执人员信息查询_5102(string ParaValue)
	{
		string text = "医执人员信息查询_5102";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【明细列表-feedetail】";
		text3 = "feedetail";
		text4 = "feedetail";
		text6 = "明细列表";
		stringBuilder.Clear();
		stringBuilder.Append("psn_cert_type,certno,prac_psn_no,prac_psn_code,prac_psn_name,prac_psn_type,prac_psn_cert,prac_cert_no,");
		stringBuilder.Append("hi_dr_flag,begntime,endtime,chg_rea");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("人员证件类型,证件号码,执业人员自编号,执业人员代码,执业人员姓名,执业人员分类,执业人员资格证书编码,执业证书编号,");
		stringBuilder.Append("医保医师标志,开始时间,结束时间,变更原因");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("prac_psn_no$$执业人员自编号$$CHAR$$[执业人员自编号]~~prac_psn_code$$执业人员代码$$CHAR$$[执业人员代码]~~");
		stringBuilder.Append("prac_psn_name$$执业人员姓名$$CHAR$$[执业人员姓名]~~prac_psn_type$$执业人员分类$$CHAR$$[执业人员分类]~~");
		stringBuilder.Append("prac_psn_cert$$执业人员资格证书编码$$CHAR$$[执业人员资格证书编码]~~prac_cert_no$$执业证书编号$$CHAR$$[执业证书编号]~~");
		stringBuilder.Append("hi_dr_flag$$医保医师标志$$CHAR$$[医保医师标志]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("endtime$$结束时间$$CHAR$$[结束时间]~~chg_rea$$变更原因$$CHAR$$[变更原因]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 目录对照上传_3301(string ParaValue)
	{
		string fOprName = "目录对照上传_3301";
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(fOprName, ParaValue))
		{
			return false;
		}
		return true;
	}

	public static bool 目录对照撤销_3302(string ParaValue)
	{
		string fOprName = "目录对照撤销_3302";
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(fOprName, ParaValue))
		{
			return false;
		}
		return true;
	}

	public static bool 文件上传_9101(string FOprName, string ParaValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(FOprName, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(FOprName))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【无节点】";
		text2 = "data";
		text4 = "data";
		text6 = "输出信息";
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no,filename,fixmedins_code,dld_end_time");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("文件查询号,文件名,医药机构编号,下载截止日期");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no$$文件查询号$$CHAR$$[文件查询号]~~filename$$文件名$$CHAR$$[文件名]~~");
		stringBuilder.Append("dld_end_time$$下载截止日期$$CHAR$$[下载截止日期]~~fixmedins_code$$医药机构编号$$CHAR$$[医药机构编号]");
		text = stringBuilder.ToString();
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		ValueRecord.Tables.Add(dtValueRecord);
		NameRecord.Tables.Add(dtNameRecored);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(FOprName, FieldValue["output"], text, dtNameRecored, dtValueRecord))
		{
			ErrorMsg = JParaOutUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public static bool DLoadFile_Check(string FOprName, string ParaValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(FOprName, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(FOprName))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【无节点】";
		text2 = "data";
		text4 = "data";
		text6 = "下载信息";
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no,filename,dld_end_time,data_cnt");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("文件查询号,文件名,下载截止日期,数据量");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no$$文件查询号$$CHAR$$[文件查询号]~~filename$$文件名$$CHAR$$[文件名]~~");
		stringBuilder.Append("dld_end_time$$下载截止日期$$CHAR$$[下载截止日期]~~data_cnt$$数据量$$CHAR$$[数据量]");
		text = stringBuilder.ToString();
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		ValueRecord.Tables.Add(dtValueRecord);
		NameRecord.Tables.Add(dtNameRecored);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(FOprName, FieldValue["output"], text, dtNameRecored, dtValueRecord))
		{
			ErrorMsg = JParaOutUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	private static bool ReadDLoadFileRecord(string FOprName, string FileName)
	{
		string text = "";
		string[] array = null;
		DataRow dataRow = null;
		int num = 0;
		try
		{
			LogHelper.WriteLog(FOprName, "读取文件【" + FileName + "】开始");
			using (StreamReader streamReader = new StreamReader(FileName, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
			{
				while (!streamReader.EndOfStream)
				{
					text = streamReader.ReadLine();
					if (!(text.ToString() == ""))
					{
						array = text.Split(new char[1] { '\t' });
						num = ((array.Length >= DLoadRecord.Tables[0].Columns.Count) ? DLoadRecord.Tables[0].Columns.Count : array.Length);
						dataRow = DLoadRecord.Tables[0].NewRow();
						for (int i = 0; i < num; i++)
						{
							dataRow[i] = array[i];
						}
						DLoadRecord.Tables[0].Rows.Add(dataRow);
					}
				}
			}
			LogHelper.WriteLog(FOprName, "读取文件【" + FileName + "】成功");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	public static bool ReadDLoadFileRecord(string FOprName, string 交易编号, string RecordName, string FileName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		DataTable dataTable = null;
		switch (交易编号)
		{
		case "1301":
			stringBuilder.Append("医疗目录编码,药品商品名,通用名编号,药品通用名,化学名称,别名,英文名称,注册名称,");
			stringBuilder.Append("药监本位码,药品剂型,药品剂型名称,药品类别,药品类别名称,药品规格,药品规格代码,注册剂型,");
			stringBuilder.Append("注册规格,注册规格代码,每次用量,使用频次,酸根盐基,国家药品编号,用法,中成药标志,");
			stringBuilder.Append("生产地类别,生产地类别名称,计价单位类型,非处方药标志,非处方药标志名称,包装材质,包装材质名称,包装规格,");
			stringBuilder.Append("包装数量,功能主治,给药途径,说明书,开始日期,结束日期,最小使用单位,最小销售单位,");
			stringBuilder.Append("最小计量单位,最小包装数量,最小包装单位,最小制剂单位,最小包装单位名称,最小制剂单位名称,转换比,药品有效期,");
			stringBuilder.Append("最小计价单位,五笔助记码,拼音助记码,分包装厂家,生产企业编号,生产企业名称,特殊限价药品标志,特殊药品标志,");
			stringBuilder.Append("限制使用范围,限制使用标志,药品注册证号,药品注册证号开始日期,药品注册证号结束日期,批准文号,批准文号开始日期,批准文号结束日期,");
			stringBuilder.Append("市场状态,市场状态名称,药品注册批件电子档案,药品补充申请批件电子档案,国家医保药品目录备注,基本药物标志名称,基本药物标志,增值税调整药品标志,");
			stringBuilder.Append("增值税调整药品名称,上市药品目录集药品,医保谈判药品标志,医保谈判药品名称,卫健委药品编码,备注,有效标志,唯一记录号,");
			stringBuilder.Append("数据创建时间,数据更新时间,版本号,版本名称,儿童用药,公司名称,仿制药一致性评价药品,经销企业,");
			stringBuilder.Append("经销企业联系人,经销企业授权书电子档案,国家医保药品目录剂型,国家医保药品目录甲乙类标识");
			break;
		case "1302":
			stringBuilder.Append("医疗目录编码,单味药名称,单复方标志,质量等级,中草药年份,药用部位,安全计量,常规用法,");
			stringBuilder.Append("性味,归经,品种,开始日期,结束日期,有效标志,唯一记录号,数据创建时间,");
			stringBuilder.Append("数据更新时间,版本号,版本名称,药材名称,功能主治,炮制方法,功效分类,药材种来源,");
			stringBuilder.Append("国家医保支付政策,省级医保支付政策,标准名称,标准页码,标准电子档案");
			break;
		case "1303":
			stringBuilder.Append("医疗目录编码,药品商品名,别名,英文名称,剂型,剂型名称,注册剂型,成分,");
			stringBuilder.Append("功能主治,性状,药品规格,药品规格代码,注册规格,注册规格代码,给药途径,贮藏,");
			stringBuilder.Append("使用频次,每次用量,药品类别,药品类别名称,非处方药标志,非处方药标志名称,包装材质,包装材质名称,");
			stringBuilder.Append("包装规格,说明书,包装数量,最小使用单位,最小销售单位,最小计量单位,最小包装数量,最小包装单位,");
			stringBuilder.Append("最小制剂单位,最小制剂单位名称,药品有效期,最小计价单位,不良反应,注意事项,禁忌,生产企业编号,");
			stringBuilder.Append("生产企业名称,生产企业地址,特殊限价药品标志,批准文号,批准文号开始日期,批准文号结束日期,药品注册证号,药品注册证号开始日期,");
			stringBuilder.Append("药品注册证号结束日期,转换比,限制使用范围,最小包装单位名称,注册名称,分包装厂家,市场状态,药品注册批件电子档案,");
			stringBuilder.Append("药品补充申请批件电子档案,国家医保药品目录编号,国家医保药品目录备注,增值税调整药品标志,增值税调整药品名称,上市药品目录集药品,卫健委药品编码,备注,");
			stringBuilder.Append("有效标志,开始时间,结束时间,唯一记录号,数据创建时间,数据更新时间,版本号,版本名称,");
			stringBuilder.Append("自制剂许可证号,儿童用药,老年患者用药,医疗机构联系人姓名,医疗机构联系人电话,自制剂许可证电子档案");
			break;
		case "1305":
			stringBuilder.Append("医疗目录编码,计价单位,计价单位名称,诊疗项目说明,诊疗除外内容,诊疗项目内涵,有效标志,备注,");
			stringBuilder.Append("服务项目类别,医疗服务项目名称,项目说明,开始日期,结束日期,唯一记录号,版本号,版本名称");
			break;
		case "1306":
			stringBuilder.Append("医疗目录编码,耗材名称,医疗器械唯一标识码,医保通用名代码,医保通用名,产品型号,规格代码,规格,");
			stringBuilder.Append("耗材分类,规格型号,材质代码,耗材材质,包装规格,包装数量,产品包装材质,包装单位,");
			stringBuilder.Append("产品转换比,最小使用单位,生产地类别,生产地类别名称,产品标准,产品有效期,性能结构与组成,适用范围,");
			stringBuilder.Append("产品使用方法,产品图片编号,产品质量标准,说明书,其他证明材料,专机专用标志,专机名称,组套名称,");
			stringBuilder.Append("机套标志,限制使用标志,医保限用范围,最小销售单位,高值耗材标志,医用材料分类代码,植入材料和人体器官标志,灭菌标志,");
			stringBuilder.Append("灭菌标志名称,植入或介入类标志,植入或介入类名称,一次性使用标志,一次性使用标志名称,注册备案人名称,开始日期,结束日期,");
			stringBuilder.Append("医疗器械管理类别,医疗器械管理类别名称,注册备案号,注册备案产品名称,结构及组成,其他内容,批准日期,注册备案人住所,");
			stringBuilder.Append("注册证有效期开始时间,注册证有效期结束时间,生产企业编号,生产企业名称,生产地址,代理人企业,代理人企业地址,生产国或地区,");
			stringBuilder.Append("售后服务机构,注册或备案证电子档案,产品影像,有效标志,唯一记录号,版本号,版本名称");
			break;
		case "1307":
			stringBuilder.Append("西医疾病诊断ID,章,章代码范围,章名称,节代码范围,节名称,类目代码,类目名称,");
			stringBuilder.Append("亚目代码,亚目名称,诊断代码,诊断名称,使用标记,国标版诊断代码,国标版诊断名称,临床版诊断代码,");
			stringBuilder.Append("临床版诊断名称,备注,有效标志,唯一记录号,数据创建时间,数据更新时间,版本号,");
			stringBuilder.Append("版本名称");
			break;
		case "1309":
			stringBuilder.Append("慢特病种目录代码,慢特病种大类名称,慢特病种细分类名称,医保区划,备注,有效标志,唯一记录号,数据创建时间,");
			stringBuilder.Append("数据更新时间,版本号,病种内涵,版本名称,诊疗指南页码,诊疗指南电子档案,门慢门特病种名称,");
			stringBuilder.Append("门慢门特病种大类代码");
			break;
		case "1310":
			stringBuilder.Append("病种结算目录ID,按病种结算病种目录代码,按病种结算病种名称,限定手术操作代码,限定手术操作名称,有效标志,唯一记录号,数据创建时间,");
			stringBuilder.Append("数据更新时间,版本号,病种内涵,备注,版本名称,诊疗指南页码,诊疗指南电子档案");
			break;
		case "1314":
			stringBuilder.Append("中医疾病诊断ID,科别类目代码,科别类目名称,专科系统分类目代码,专科系统分类目名称,疾病分类代码,疾病分类名称,备注,");
			stringBuilder.Append("有效标志,唯一记录号,数据创建时间,数据更新时间,版本号,版本名称");
			break;
		case "1315":
			stringBuilder.Append("中医证候ID,证候类目代码,证候类目名称,证候属性代码,证候属性,证候分类代码,证候分类名称,备注,");
			stringBuilder.Append("有效标志,唯一记录号,数据创建时间,数据更新时间,版本号,版本名称");
			break;
		case "3202":
			stringBuilder.Append("人员编号,就诊ID,结算ID,发送方报文ID,对账结果,退费结算标志,备注");
			break;
		}
		dataTable = DataTableUtils.CreateDT(RecordName, stringBuilder.ToString());
		DLoadRecord.Tables.Clear();
		DLoadRecord.Tables.Add(dataTable);
		if (!ReadDLoadFileRecord(FOprName, FileName))
		{
			return false;
		}
		return true;
	}

	public static bool 民族药品目录查询_1304(string ParaValue)
	{
		string text = "民族药品目录查询_1304";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "recordCounts,pages,firstPage,lastPage,size,startRow,endRow,pageSize,pageNum";
		text7 = "记录数,总页数,首页标志,尾页标志,本页记录数,开始行记录数,结束行记录数,每页数据量大小,当前页码";
		stringBuilder.Clear();
		stringBuilder.Append("recordCounts$$记录数$$CHAR$$[记录数]~~pages$$总页数$$CHAR$$[总页数]~~");
		stringBuilder.Append("firstPage$$首页标志$$CHAR$$[首页标志]~~");
		stringBuilder.Append("lastPage$$尾页标志$$CHAR$$[尾页标志]~~size$$本页记录数$$CHAR$$[本页记录数]~~");
		stringBuilder.Append("startRow$$开始行记录数$$CHAR$$[开始行记录数]~~endRow$$结束行记录数$$CHAR$$[结束行记录数]~~");
		stringBuilder.Append("pageSize$$每页数据量大小$$CHAR$$[每页数据量大小]~~pageNum$$当前页码$$CHAR$$[当前页码]");
		text2 = stringBuilder.ToString();
		string text9 = FieldValue["output"];
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text + text8, text9, text2, dtNameRecored, dtValueRecord))
		{
			return false;
		}
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		text8 = "【数据集-data】";
		text3 = "data";
		text4 = "data";
		text6 = "数据集";
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg,drug_prodname,genname_codg,drug_genname,ethdrug_type,chemname,alis,eng_name,");
		stringBuilder.Append("dosform,each_dos,used_frqu,nat_drug_no,used_mtd,ing,chrt,defs,");
		stringBuilder.Append("tabo,mnan,stog,drug_spec,prcunt_type,otc_flag,pacmatl,pacspec,");
		stringBuilder.Append("min_useunt,min_salunt,manl,rute,begndate,enddate,pham_type,memo,");
		stringBuilder.Append("pac_cnt,min_unt,min_pac_cnt,min_pacunt,min_prepunt,drug_expy,efcc_atd,min_prcunt,");
		stringBuilder.Append("wubi,pinyin,vali_flag,rid,crte_time,updt_time,crter_id,crter_name,");
		stringBuilder.Append("crte_optins_no,opter_id,opter_name,opt_time,optins_no,ver");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医疗目录编码,药品商品名,通用名编号,药品通用名,民族药种类,化学名称,别名,英文名称,");
		stringBuilder.Append("剂型,每次用量,使用频次,国家药品编号,用法,成分,性状,不良反应,");
		stringBuilder.Append("禁忌,注意事项,贮藏,药品规格,计价单位类型,非处方药标志,包装材质,包装规格,");
		stringBuilder.Append("最小使用单位,最小销售单位,说明书,给药途径,开始日期,结束日期,药理分类,备注,");
		stringBuilder.Append("包装数量,最小计量单位,最小包装数量,最小包装单位,最小制剂单位,药品有效期,功能主治,最小计价单位,");
		stringBuilder.Append("五笔助记码,拼音助记码,有效标志,唯一记录号,数据创建时间,数据更新时间,创建人,创建人姓名,");
		stringBuilder.Append("创建经办机构,经办人,经办人姓名,经办时间,经办机构,版本号");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~drug_prodname$$药品商品名$$CHAR$$[药品商品名]~~");
		stringBuilder.Append("genname_codg$$通用名编号$$CHAR$$[通用名编号]~~drug_genname$$药品通用名$$CHAR$$[药品通用名]~~");
		stringBuilder.Append("ethdrug_type$$民族药种类$$CHAR$$[民族药种类]~~chemname$$化学名称$$CHAR$$[化学名称]~~");
		stringBuilder.Append("alis$$别名$$CHAR$$[别名]~~eng_name$$英文名称$$CHAR$$[英文名称]~~");
		stringBuilder.Append("dosform$$剂型$$CHAR$$[剂型]~~each_dos$$每次用量$$CHAR$$[每次用量]~~");
		stringBuilder.Append("used_frqu$$使用频次$$CHAR$$[使用频次]~~nat_drug_no$$国家药品编号$$CHAR$$[国家药品编号]~~");
		stringBuilder.Append("used_mtd$$用法$$CHAR$$[用法]~~ing$$成分$$CHAR$$[成分]~~");
		stringBuilder.Append("chrt$$性状$$CHAR$$[性状]~~defs$$不良反应$$CHAR$$[不良反应]~~");
		stringBuilder.Append("tabo$$禁忌$$CHAR$$[禁忌]~~mnan$$注意事项$$CHAR$$[注意事项]~~");
		stringBuilder.Append("stog$$贮藏$$CHAR$$[贮藏]~~drug_spec$$药品规格$$CHAR$$[药品规格]~~");
		stringBuilder.Append("prcunt_type$$计价单位类型$$CHAR$$[计价单位类型]~~otc_flag$$非处方药标志$$CHAR$$[非处方药标志]~~");
		stringBuilder.Append("pacmatl$$包装材质$$CHAR$$[包装材质]~~pacspec$$包装规格$$CHAR$$[包装规格]~~");
		stringBuilder.Append("min_useunt$$最小使用单位$$CHAR$$[最小使用单位]~~min_salunt$$最小销售单位$$CHAR$$[最小销售单位]~~");
		stringBuilder.Append("manl$$说明书$$CHAR$$[说明书]~~rute$$给药途径$$CHAR$$[给药途径]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("pham_type$$药理分类$$CHAR$$[药理分类]~~memo$$备注$$CHAR$$[备注]~~");
		stringBuilder.Append("pac_cnt$$包装数量$$CHAR$$[包装数量]~~min_unt$$最小计量单位$$CHAR$$[最小计量单位]~~");
		stringBuilder.Append("min_pac_cnt$$最小包装数量$$CHAR$$[最小包装数量]~~min_pacunt$$最小包装单位$$CHAR$$[最小包装单位]~~");
		stringBuilder.Append("min_prepunt$$最小制剂单位$$CHAR$$[最小制剂单位]~~drug_expy$$药品有效期$$CHAR$$[药品有效期]~~");
		stringBuilder.Append("efcc_atd$$功能主治$$CHAR$$[功能主治]~~min_prcunt$$最小计价单位$$CHAR$$[最小计价单位]~~");
		stringBuilder.Append("wubi$$五笔助记码$$CHAR$$[五笔助记码]~~pinyin$$拼音助记码$$CHAR$$[拼音助记码]~~");
		stringBuilder.Append("vali_flag$$有效标志$$CHAR$$[有效标志]~~rid$$唯一记录号$$CHAR$$[唯一记录号]~~");
		stringBuilder.Append("crte_time$$数据创建时间$$CHAR$$[数据创建时间]~~updt_time$$数据更新时间$$CHAR$$[数据更新时间]~~");
		stringBuilder.Append("crter_id$$创建人$$CHAR$$[创建人]~~crter_name$$创建人姓名$$CHAR$$[创建人姓名]~~");
		stringBuilder.Append("crte_optins_no$$创建经办机构$$CHAR$$[创建经办机构]~~opter_id$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~opt_time$$经办时间$$CHAR$$[经办时间]~~");
		stringBuilder.Append("optins_no$$经办机构$$CHAR$$[经办机构]~~ver$$版本号$$CHAR$$[版本号]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医保目录信息查询_1312(string ParaValue)
	{
		string text = "医保目录信息查询_1312";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "recordCounts,pages,firstPage,lastPage,size,startRow,endRow,pageSize,pageNum";
		text7 = "记录数,总页数,首页标志,尾页标志,本页记录数,开始行记录数,结束行记录数,每页数据量大小,当前页码";
		stringBuilder.Clear();
		stringBuilder.Append("recordCounts$$记录数$$CHAR$$[记录数]~~pages$$总页数$$CHAR$$[总页数]~~");
		stringBuilder.Append("firstPage$$首页标志$$CHAR$$[首页标志]~~");
		stringBuilder.Append("lastPage$$尾页标志$$CHAR$$[尾页标志]~~size$$本页记录数$$CHAR$$[本页记录数]~~");
		stringBuilder.Append("startRow$$开始行记录数$$CHAR$$[开始行记录数]~~endRow$$结束行记录数$$CHAR$$[结束行记录数]~~");
		stringBuilder.Append("pageSize$$每页数据量大小$$CHAR$$[每页数据量大小]~~pageNum$$当前页码$$CHAR$$[当前页码]");
		text2 = stringBuilder.ToString();
		string text9 = FieldValue["output"];
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text + text8, text9, text2, dtNameRecored, dtValueRecord))
		{
			return false;
		}
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		text8 = "【数据集-data】";
		text3 = "data";
		text4 = "data";
		text6 = "数据集";
		stringBuilder.Clear();
		stringBuilder.Append("hilist_code,hilist_name,insu_admdvs,begndate,enddate,med_chrgitm_type,chrgitm_lv,lmt_used_flag,");
		stringBuilder.Append("list_type,med_use_flag,matn_used_flag,hilist_use_type,lmt_cpnd_type,wubi,pinyin,memo,");
		stringBuilder.Append("vali_flag,rid,updt_time,crter_id,crter_name,crte_time,crte_optins_no,opter_id,");
		stringBuilder.Append("opter_name,opt_time,optins_no,poolarea_no");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医保目录编码,医保目录名称,参保机构医保区划,开始日期,结束日期,医疗收费项目类别,收费项目等级,限制使用标志,");
		stringBuilder.Append("目录类别,医疗使用标志,生育使用标志,医保目录使用类别,限复方使用类型,五笔助记码,拼音助记码,备注,");
		stringBuilder.Append("有效标志,唯一记录号,更新时间,创建人,创建人姓名,创建时间,创建机构,经办人,");
		stringBuilder.Append("经办人姓名,经办时间,经办机构,统筹区");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~hilist_name$$医保目录名称$$CHAR$$[医保目录名称]~~");
		stringBuilder.Append("insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~begndate$$开始日期$$CHAR$$[开始日期]~~");
		stringBuilder.Append("enddate$$结束日期$$CHAR$$[结束日期]~~med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~");
		stringBuilder.Append("chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~lmt_used_flag$$限制使用标志$$CHAR$$[限制使用标志]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_use_flag$$医疗使用标志$$CHAR$$[医疗使用标志]~~");
		stringBuilder.Append("matn_used_flag$$生育使用标志$$CHAR$$[生育使用标志]~~hilist_use_type$$医保目录使用类别$$CHAR$$[医保目录使用类别]~~");
		stringBuilder.Append("lmt_cpnd_type$$限复方使用类型$$CHAR$$[限复方使用类型]~~wubi$$五笔助记码$$CHAR$$[五笔助记码]~~");
		stringBuilder.Append("pinyin$$拼音助记码$$CHAR$$[拼音助记码]~~memo$$备注$$CHAR$$[备注]~~");
		stringBuilder.Append("vali_flag$$有效标志$$CHAR$$[有效标志]~~rid$$唯一记录号$$CHAR$$[唯一记录号]~~");
		stringBuilder.Append("updt_time$$更新时间$$CHAR$$[更新时间]~~crter_id$$创建人$$CHAR$$[创建人]~~");
		stringBuilder.Append("crter_name$$创建人姓名$$CHAR$$[创建人姓名]~~crte_time$$创建时间$$CHAR$$[创建时间]~~");
		stringBuilder.Append("crte_optins_no$$创建机构$$CHAR$$[创建机构]~~opter_id$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~opt_time$$经办时间$$CHAR$$[经办时间]~~");
		stringBuilder.Append("optins_no$$经办机构$$CHAR$$[经办机构]~~poolarea_no$$统筹区$$CHAR$$[统筹区]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗目录与医保目录匹配信息查询_1316(string ParaValue)
	{
		string text = "医疗目录与医保目录匹配信息查询_1316";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "recordCounts,pages,firstPage,lastPage,size,startRow,endRow,pageSize,pageNum";
		text7 = "记录数,总页数,首页标志,尾页标志,本页记录数,开始行记录数,结束行记录数,每页数据量大小,当前页码";
		stringBuilder.Clear();
		stringBuilder.Append("recordCounts$$记录数$$CHAR$$[记录数]~~pages$$总页数$$CHAR$$[总页数]~~");
		stringBuilder.Append("firstPage$$首页标志$$CHAR$$[首页标志]~~");
		stringBuilder.Append("lastPage$$尾页标志$$CHAR$$[尾页标志]~~size$$本页记录数$$CHAR$$[本页记录数]~~");
		stringBuilder.Append("startRow$$开始行记录数$$CHAR$$[开始行记录数]~~endRow$$结束行记录数$$CHAR$$[结束行记录数]~~");
		stringBuilder.Append("pageSize$$每页数据量大小$$CHAR$$[每页数据量大小]~~pageNum$$当前页码$$CHAR$$[当前页码]");
		text2 = stringBuilder.ToString();
		string text9 = FieldValue["output"];
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text + text8, text9, text2, dtNameRecored, dtValueRecord))
		{
			return false;
		}
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		text8 = "【数据集-data】";
		text3 = "data";
		text4 = "data";
		text6 = "数据集";
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg,hilist_code,list_type,insu_admdvs,begndate,enddate,memo,vali_flag,");
		stringBuilder.Append("rid,updt_time,crter_id,crter_name,crte_time,crte_optins_no,opter_id,opter_name,");
		stringBuilder.Append("opt_time,optins_no,poolarea_no");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医疗目录编码,医保目录编码,目录类别,参保机构医保区划,开始日期,结束日期,备注,有效标志,");
		stringBuilder.Append("唯一记录号,更新时间,创建人,创建人姓名,创建时间,创建机构,经办人,经办人姓名,");
		stringBuilder.Append("经办时间,经办机构,统筹区");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("rid$$唯一记录号$$CHAR$$[唯一记录号]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("crter_id$$创建人$$CHAR$$[创建人]~~crter_name$$创建人姓名$$CHAR$$[创建人姓名]~~");
		stringBuilder.Append("crte_time$$创建时间$$CHAR$$[创建时间]~~crte_optins_no$$创建机构$$CHAR$$[创建机构]~~");
		stringBuilder.Append("opter_id$$经办人$$CHAR$$[经办人]~~opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~");
		stringBuilder.Append("opt_time$$经办时间$$CHAR$$[经办时间]~~optins_no$$经办机构$$CHAR$$[经办机构]~~");
		stringBuilder.Append("poolarea_no$$统筹区$$CHAR$$[统筹区]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构目录匹配信息查询_1317(string ParaValue)
	{
		string text = "医药机构目录匹配信息查询_1317";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "recordCounts,pages,firstPage,lastPage,size,startRow,endRow,pageSize,pageNum";
		text7 = "记录数,总页数,首页标志,尾页标志,本页记录数,开始行记录数,结束行记录数,每页数据量大小,当前页码";
		stringBuilder.Clear();
		stringBuilder.Append("recordCounts$$记录数$$CHAR$$[记录数]~~pages$$总页数$$CHAR$$[总页数]~~");
		stringBuilder.Append("firstPage$$首页标志$$CHAR$$[首页标志]~~");
		stringBuilder.Append("lastPage$$尾页标志$$CHAR$$[尾页标志]~~size$$本页记录数$$CHAR$$[本页记录数]~~");
		stringBuilder.Append("startRow$$开始行记录数$$CHAR$$[开始行记录数]~~endRow$$结束行记录数$$CHAR$$[结束行记录数]~~");
		stringBuilder.Append("pageSize$$每页数据量大小$$CHAR$$[每页数据量大小]~~pageNum$$当前页码$$CHAR$$[当前页码]");
		text2 = stringBuilder.ToString();
		string text9 = FieldValue["output"];
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text + text8, text9, text2, dtNameRecored, dtValueRecord))
		{
			return false;
		}
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		text8 = "【数据集-data】";
		text3 = "data";
		text4 = "data";
		text6 = "数据集";
		stringBuilder.Clear();
		stringBuilder.Append("fixmedins_code,medins_list_codg,medins_list_name,insu_admdvs,list_type,med_list_codg,begndate,enddate,");
		stringBuilder.Append("aprvno,dosform,exct_cont,item_cont,prcunt,spec,pacspec,memo,");
		stringBuilder.Append("vali_flag,rid,updt_time,crter_id,crter_name,crte_time,crte_optins_no,opter_id,");
		stringBuilder.Append("opter_name,opt_time,optins_no,poolarea_no");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("定点医药机构编号,定点医药机构目录编号,定点医药机构目录名称,参保机构医保区划,目录类别,医疗目录编码,开始日期,结束日期,");
		stringBuilder.Append("批准文号,剂型,除外内容,项目内涵,计价单位,规格,包装规格,备注,");
		stringBuilder.Append("有效标志,唯一记录号,更新时间,创建人,创建人姓名,创建时间,创建机构,经办人,");
		stringBuilder.Append("经办人姓名,经办时间,经办机构,统筹区");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~medins_list_codg$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("medins_list_name$$定点医药机构目录名称$$CHAR$$[定点医药机构目录名称]~~insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("aprvno$$批准文号$$CHAR$$[批准文号]~~dosform$$剂型$$CHAR$$[剂型]~~");
		stringBuilder.Append("exct_cont$$除外内容$$CHAR$$[除外内容]~~item_cont$$项目内涵$$CHAR$$[项目内涵]~~");
		stringBuilder.Append("prcunt$$计价单位$$CHAR$$[计价单位]~~spec$$规格$$CHAR$$[规格]~~");
		stringBuilder.Append("pacspec$$包装规格$$CHAR$$[包装规格]~~memo$$备注$$CHAR$$[备注]~~");
		stringBuilder.Append("vali_flag$$有效标志$$CHAR$$[有效标志]~~rid$$唯一记录号$$CHAR$$[唯一记录号]~~");
		stringBuilder.Append("updt_time$$更新时间$$CHAR$$[更新时间]~~crter_id$$创建人$$CHAR$$[创建人]~~");
		stringBuilder.Append("crter_name$$创建人姓名$$CHAR$$[创建人姓名]~~crte_time$$创建时间$$CHAR$$[创建时间]~~");
		stringBuilder.Append("crte_optins_no$$创建机构$$CHAR$$[创建机构]~~opter_id$$经办人$$CHAR$$[经办人]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~opt_time$$经办时间$$CHAR$$[经办时间]~~");
		stringBuilder.Append("optins_no$$经办机构$$CHAR$$[经办机构]~~poolarea_no$$统筹区$$CHAR$$[统筹区]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医保目录限价信息查询_1318(string ParaValue)
	{
		string text = "医保目录限价信息查询_1318";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "recordCounts,pages,firstPage,lastPage,size,startRow,endRow,pageSize,pageNum";
		text7 = "记录数,总页数,首页标志,尾页标志,本页记录数,开始行记录数,结束行记录数,每页数据量大小,当前页码";
		stringBuilder.Clear();
		stringBuilder.Append("recordCounts$$记录数$$CHAR$$[记录数]~~pages$$总页数$$CHAR$$[总页数]~~");
		stringBuilder.Append("firstPage$$首页标志$$CHAR$$[首页标志]~~");
		stringBuilder.Append("lastPage$$尾页标志$$CHAR$$[尾页标志]~~size$$本页记录数$$CHAR$$[本页记录数]~~");
		stringBuilder.Append("startRow$$开始行记录数$$CHAR$$[开始行记录数]~~endRow$$结束行记录数$$CHAR$$[结束行记录数]~~");
		stringBuilder.Append("pageSize$$每页数据量大小$$CHAR$$[每页数据量大小]~~pageNum$$当前页码$$CHAR$$[当前页码]");
		text2 = stringBuilder.ToString();
		string text9 = FieldValue["output"];
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text + text8, text9, text2, dtNameRecored, dtValueRecord))
		{
			return false;
		}
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		text8 = "【数据集-data】";
		text3 = "data";
		text4 = "data";
		text6 = "数据集";
		stringBuilder.Clear();
		stringBuilder.Append("hilist_code,hilist_lmtpric_type,overlmt_dspo_way,insu_admdvs,begndate,enddate,hilist_pric_uplmt_amt,vali_flag,");
		stringBuilder.Append("rid,updt_time,crter_id,crter_name,crte_time,crte_optins_no,opter_id,opter_name,");
		stringBuilder.Append("opt_time,optins_no,tabname,poolarea_no");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医保目录编码,医保目录限价类型,医保目录超限处理方式,参保机构医保区划,开始日期,结束日期,医保目录定价上限金额,有效标志,");
		stringBuilder.Append("唯一记录号,更新时间,创建人,创建人姓名,创建时间,创建机构,经办人,经办人姓名,");
		stringBuilder.Append("经办时间,经办机构,表名,统筹区");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~hilist_lmtpric_type$$医保目录限价类型$$CHAR$$[医保目录限价类型]~~");
		stringBuilder.Append("overlmt_dspo_way$$医保目录超限处理方式$$CHAR$$[医保目录超限处理方式]~~insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("hilist_pric_uplmt_amt$$医保目录定价上限金额$$CHAR$$[医保目录定价上限金额]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("rid$$唯一记录号$$CHAR$$[唯一记录号]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("crter_id$$创建人$$CHAR$$[创建人]~~crter_name$$创建人姓名$$CHAR$$[创建人姓名]~~");
		stringBuilder.Append("crte_time$$创建时间$$CHAR$$[创建时间]~~crte_optins_no$$创建机构$$CHAR$$[创建机构]~~");
		stringBuilder.Append("opter_id$$经办人$$CHAR$$[经办人]~~opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~");
		stringBuilder.Append("opt_time$$经办时间$$CHAR$$[经办时间]~~optins_no$$经办机构$$CHAR$$[经办机构]~~");
		stringBuilder.Append("tabname$$表名$$CHAR$$[表名]~~poolarea_no$$统筹区$$CHAR$$[统筹区]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 医保目录先自付比例信息查询_1319(string ParaValue)
	{
		string text = "医保目录先自付比例信息查询_1319";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息】";
		text3 = "baseinfo";
		text4 = "baseinfo";
		text6 = "基本信息";
		text5 = "recordCounts,pages,firstPage,lastPage,size,startRow,endRow,pageSize,pageNum";
		text7 = "记录数,总页数,首页标志,尾页标志,本页记录数,开始行记录数,结束行记录数,每页数据量大小,当前页码";
		stringBuilder.Clear();
		stringBuilder.Append("recordCounts$$记录数$$CHAR$$[记录数]~~pages$$总页数$$CHAR$$[总页数]~~");
		stringBuilder.Append("firstPage$$首页标志$$CHAR$$[首页标志]~~");
		stringBuilder.Append("lastPage$$尾页标志$$CHAR$$[尾页标志]~~size$$本页记录数$$CHAR$$[本页记录数]~~");
		stringBuilder.Append("startRow$$开始行记录数$$CHAR$$[开始行记录数]~~endRow$$结束行记录数$$CHAR$$[结束行记录数]~~");
		stringBuilder.Append("pageSize$$每页数据量大小$$CHAR$$[每页数据量大小]~~pageNum$$当前页码$$CHAR$$[当前页码]");
		text2 = stringBuilder.ToString();
		string text9 = FieldValue["output"];
		dtNameRecored = DataTableUtils.CreateDT(text6, text7);
		dtValueRecord = DataTableUtils.CreateDT(text4, text5);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text + text8, text9, text2, dtNameRecored, dtValueRecord))
		{
			return false;
		}
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		text8 = "【数据集-data】";
		text3 = "data";
		text4 = "data";
		text6 = "数据集";
		stringBuilder.Clear();
		stringBuilder.Append("hilist_code,selfpay_prop_psn_type,selfpay_prop_type,insu_admdvs,begndate,enddate,selfpay_prop,vali_flag,");
		stringBuilder.Append("rid,updt_time,crter_id,crter_name,crte_time,crte_optins_no,opter_id,opter_name,");
		stringBuilder.Append("opt_time,optins_no,tabname,poolarea_no");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医保目录编码,医保目录自付比例人员类别,目录自付比例类别,参保机构医保区划,开始日期,结束日期,自付比例,有效标志,");
		stringBuilder.Append("唯一记录号,更新时间,创建人,创建人姓名,创建时间,创建机构,经办人,经办人姓名,");
		stringBuilder.Append("经办时间,经办机构,表名,统筹区");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~selfpay_prop_psn_type$$医保目录自付比例人员类别$$CHAR$$[医保目录自付比例人员类别]~~");
		stringBuilder.Append("selfpay_prop_type$$目录自付比例类别$$CHAR$$[目录自付比例类别]~~insu_admdvs$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("selfpay_prop$$自付比例$$CHAR$$[自付比例]~~vali_flag$$有效标志$$CHAR$$[有效标志]~~");
		stringBuilder.Append("rid$$唯一记录号$$CHAR$$[唯一记录号]~~updt_time$$更新时间$$CHAR$$[更新时间]~~");
		stringBuilder.Append("crter_id$$创建人$$CHAR$$[创建人]~~crter_name$$创建人姓名$$CHAR$$[创建人姓名]~~");
		stringBuilder.Append("crte_time$$创建时间$$CHAR$$[创建时间]~~crte_optins_no$$创建机构$$CHAR$$[创建机构]~~");
		stringBuilder.Append("opter_id$$经办人$$CHAR$$[经办人]~~opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~");
		stringBuilder.Append("opt_time$$经办时间$$CHAR$$[经办时间]~~optins_no$$经办机构$$CHAR$$[经办机构]~~");
		stringBuilder.Append("tabname$$表名$$CHAR$$[表名]~~poolarea_no$$统筹区$$CHAR$$[统筹区]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 药店预结算_2101(string ParaValue, string ProCode, string 参保地医保区划)
	{
		string text = "药店预结算_2101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,psn_no,psn_name,psn_cert_type,certno,gend,naty,brdy,");
		stringBuilder.Append("age,insutype,psn_type,cvlserv_flag,setl_time,mdtrt_cert_type,med_type,medfee_sumamt,");
		stringBuilder.Append("fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,");
		stringBuilder.Append("hifes_pay,hifmi_pay,hifob_pay,maf_pay,oth_pay,fund_pay_sumamt,psn_part_amt,acct_pay,");
		stringBuilder.Append("psn_cash_pay,balc,acct_mulaid_pay,medins_setl_id,clr_optins,clr_way,clr_type,psn_part_am");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,人员编号,人员姓名,人员证件类型,证件号码,性别,民族,出生日期,");
		stringBuilder.Append("年龄,险种类型,人员类别,公务员标志,结算时间,就诊凭证类型,医疗类别,医疗费总额,");
		stringBuilder.Append("全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,");
		stringBuilder.Append("企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,");
		stringBuilder.Append("个人现金支出,余额,个人账户共济支付金额,医药机构结算ID,清算经办机构,清算方式,清算类别,个人负担金额");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~gend$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("naty$$民族$$CHAR$$[民族]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("age$$年龄$$CHAR$$[年龄]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("psn_type$$人员类别$$CHAR$$[人员类别]~~cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_selfpay$$超限价自费费用$$DECIMAL$$[超限价自费费用]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("act_pay_dedc$$实际支付起付线$$DECIMAL$$[实际支付起付线]~~hifp_pay$$基本医疗保险统筹基金支出$$DECIMAL$$[基本医疗保险统筹基金支出]~~");
		stringBuilder.Append("pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$DECIMAL$$[基本医疗保险统筹基金支付比例]~~cvlserv_pay$$公务员医疗补助资金支出$$DECIMAL$$[公务员医疗补助资金支出]~~");
		stringBuilder.Append("hifes_pay$$企业补充医疗保险基金支出$$DECIMAL$$[企业补充医疗保险基金支出]~~hifmi_pay$$居民大病保险资金支出$$DECIMAL$$[居民大病保险资金支出]~~");
		stringBuilder.Append("hifob_pay$$职工大额医疗费用补助基金支出$$DECIMAL$$[职工大额医疗费用补助基金支出]~~maf_pay$$医疗救助基金支出$$DECIMAL$$[医疗救助基金支出]~~");
		stringBuilder.Append("oth_pay$$其他支出$$DECIMAL$$[其他支出]~~fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~");
		stringBuilder.Append("psn_part_amt$$个人负担总金额$$DECIMAL$$[个人负担总金额]~~acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~");
		stringBuilder.Append("psn_cash_pay$$个人现金支出$$DECIMAL$$[个人现金支出]~~balc$$余额$$DECIMAL$$[余额]~~");
		stringBuilder.Append("acct_mulaid_pay$$个人账户共济支付金额$$DECIMAL$$[个人账户共济支付金额]~~medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]~~");
		stringBuilder.Append("clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~clr_way$$清算方式$$CHAR$$[清算方式]~~");
		stringBuilder.Append("clr_type$$清算类别$$CHAR$$[清算类别]~~psn_part_am$$个人负担金额$$DECIMAL$$[个人负担金额]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		if (ProCode == "4403")
		{
			text8 = "【惠医保结算信息-exp_content】";
			text3 = "exp_content";
			text4 = "exp_content";
			text6 = "惠医保结算信息";
			stringBuilder.Clear();
			stringBuilder.AppendLine("psn_amt_cum_one,psn_amt_one,reim_pay_cum_one,reim_pay_one,psn_amt_cum_two,psn_amt_two,reim_pay_cum_two,reim_pay_two,");
			stringBuilder.AppendLine("psn_amt_cum_three,psn_amt_three,reim_pay_cum_three,reim_pay_three,psn_amt_cum_four,psn_amt_four,reim_pay_cum_four,reim_pay_four,");
			stringBuilder.AppendLine("psn_amt_cum_five,psn_amt_five,reim_pay_cum_five,reim_pay_five,hmb_insu_flag");
			text5 = stringBuilder.ToString();
			stringBuilder.Clear();
			stringBuilder.AppendLine("本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,");
			stringBuilder.AppendLine("本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,");
			stringBuilder.AppendLine("本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,本次报销总计");
			text7 = stringBuilder.ToString();
			stringBuilder.Clear();
			stringBuilder.AppendLine("psn_amt_cum_one$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_one$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_one$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_one$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_two$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_two$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_two$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_two$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_three$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_three$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_three$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_three$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_four$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_four$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_four$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_four$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_five$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_five$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_five$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_five$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("hmb_insu_flag$$本次报销总计$$DECIMAL$$[本次报销总计]");
			text2 = stringBuilder.ToString();
			JObject val = JObject.Parse(FieldValue["output"]);
			JToken val2 = val["setlinfo"];
			JToken val3 = JToken.op_Implicit(((object)val2[(object)"exp_content"]).ToString());
			if (((IEnumerable<JToken>)val3).Contains(JToken.op_Implicit("hmb_insu_flag")))
			{
				if (!GetNodeValueByName(text + text8, ((object)val3).ToString(), text3, ref NodeValue))
				{
					return false;
				}
				if (NodeValue.ToString().Trim() == "")
				{
					ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
					LogHelper.WriteLog(text, ErrorMsg);
					return false;
				}
				if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
				{
					return false;
				}
			}
		}
		text8 = "【结算基金分项信息-setldetail】";
		text3 = "setldetail";
		text4 = "setldetail";
		text6 = "基金分项";
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,setl_proc_info");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("基金支付类型,符合政策范围金额,本次可支付限额金额,基金支付金额,基金支付类型名称,结算过程信息");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("crt_payb_lmt_amt$$本次可支付限额金额$$DECIMAL$$[本次可支付限额金额]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]~~");
		stringBuilder.Append("fund_pay_type_name$$基金支付类型名称$$CHAR$$[基金支付类型名称]~~setl_proc_info$$结算过程信息$$CHAR$$[结算过程信息]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		text8 = "【明细分割信息-detlcutinfo】";
		text3 = "detlcutinfo";
		text4 = "detlcutinfo";
		text6 = "明细信息";
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn,det_item_fee_sumamt,cnt,pric,pric_uplmt_amt,selfpay_prop,fulamt_ownpay_amt,overlmt_amt,");
		stringBuilder.Append("preselfpay_amt,inscp_scp_amt,chrgitm_lv,med_chrgitm_type,bas_medn_flag,hi_nego_drug_flag,chld_medc_flag,list_sp_item_flag,");
		stringBuilder.Append("drt_reim_flag,memo");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("费用明细流水号,明细项目费用总额,数量,单价,定价上限金额,自付比例,全自费金额,超限价金额,");
		stringBuilder.Append("先行自付金额,符合政策范围金额,收费项目等级,医疗收费项目类别,基本药物标志,医保谈判药品标志,儿童用药标志,目录特项标志,");
		stringBuilder.Append("直报标志,备注");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~");
		stringBuilder.Append("cnt$$数量$$DECIMAL$$[数量]~~pric$$单价$$DECIMAL$$[单价]~~");
		stringBuilder.Append("pric_uplmt_amt$$定价上限金额$$DECIMAL$$[定价上限金额]~~selfpay_prop$$自付比例$$DECIMAL$$[自付比例]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_amt$$超限价金额$$DECIMAL$$[超限价金额]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~");
		stringBuilder.Append("bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~hi_nego_drug_flag$$医保谈判药品标志$$CHAR$$[医保谈判药品标志]~~");
		stringBuilder.Append("chld_medc_flag$$儿童用药标志$$CHAR$$[儿童用药标志]~~list_sp_item_flag$$目录特项标志$$CHAR$$[目录特项标志]~~");
		stringBuilder.Append("drt_reim_flag$$直报标志$$CHAR$$[直报标志]~~memo$$备注$$CHAR$$[备注]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			text8 = "【明细分割信息-detlCutInfo】";
			text3 = "detlCutInfo";
			text4 = "detlCutInfo";
			if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
			{
				return false;
			}
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			NameRecord.Tables.Add("明细信息");
		}
		else if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 药店结算_2102(string ParaValue, string ProCode, string 参保地医保区划)
	{
		string text = "药店结算_2102";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("setl_id,mdtrt_id,psn_no,psn_name,psn_cert_type,certno,gend,naty,brdy,");
		stringBuilder.Append("age,insutype,psn_type,cvlserv_flag,setl_time,mdtrt_cert_type,med_type,medfee_sumamt,");
		stringBuilder.Append("fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,");
		stringBuilder.Append("hifes_pay,hifmi_pay,hifob_pay,maf_pay,oth_pay,fund_pay_sumamt,psn_part_amt,acct_pay,");
		stringBuilder.Append("psn_cash_pay,balc,acct_mulaid_pay,medins_setl_id,clr_optins,clr_way,clr_type,psn_part_am");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("结算ID,就诊ID,人员编号,人员姓名,人员证件类型,证件号码,性别,民族,出生日期,");
		stringBuilder.Append("年龄,险种类型,人员类别,公务员标志,结算时间,就诊凭证类型,医疗类别,医疗费总额,");
		stringBuilder.Append("全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,");
		stringBuilder.Append("企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,");
		stringBuilder.Append("个人现金支出,余额,个人账户共济支付金额,医药机构结算ID,清算经办机构,清算方式,清算类别,个人负担金额");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~gend$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("naty$$民族$$CHAR$$[民族]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("age$$年龄$$CHAR$$[年龄]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("psn_type$$人员类别$$CHAR$$[人员类别]~~cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_selfpay$$超限价自费费用$$DECIMAL$$[超限价自费费用]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("act_pay_dedc$$实际支付起付线$$DECIMAL$$[实际支付起付线]~~hifp_pay$$基本医疗保险统筹基金支出$$DECIMAL$$[基本医疗保险统筹基金支出]~~");
		stringBuilder.Append("pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$DECIMAL$$[基本医疗保险统筹基金支付比例]~~cvlserv_pay$$公务员医疗补助资金支出$$DECIMAL$$[公务员医疗补助资金支出]~~");
		stringBuilder.Append("hifes_pay$$企业补充医疗保险基金支出$$DECIMAL$$[企业补充医疗保险基金支出]~~hifmi_pay$$居民大病保险资金支出$$DECIMAL$$[居民大病保险资金支出]~~");
		stringBuilder.Append("hifob_pay$$职工大额医疗费用补助基金支出$$DECIMAL$$[职工大额医疗费用补助基金支出]~~maf_pay$$医疗救助基金支出$$DECIMAL$$[医疗救助基金支出]~~");
		stringBuilder.Append("oth_pay$$其他支出$$DECIMAL$$[其他支出]~~fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~");
		stringBuilder.Append("psn_part_amt$$个人负担总金额$$DECIMAL$$[个人负担总金额]~~acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~");
		stringBuilder.Append("psn_cash_pay$$个人现金支出$$DECIMAL$$[个人现金支出]~~balc$$余额$$DECIMAL$$[余额]~~");
		stringBuilder.Append("acct_mulaid_pay$$个人账户共济支付金额$$DECIMAL$$[个人账户共济支付金额]~~medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]~~");
		stringBuilder.Append("clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~clr_way$$清算方式$$CHAR$$[清算方式]~~");
		stringBuilder.Append("clr_type$$清算类别$$CHAR$$[清算类别]~~psn_part_am$$个人负担金额$$DECIMAL$$[个人负担金额]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		if (ProCode == "4403")
		{
			text8 = "【惠医保结算信息-exp_content】";
			text3 = "exp_content";
			text4 = "exp_content";
			text6 = "惠医保结算信息";
			stringBuilder.Clear();
			stringBuilder.AppendLine("psn_amt_cum_one,psn_amt_one,reim_pay_cum_one,reim_pay_one,psn_amt_cum_two,psn_amt_two,reim_pay_cum_two,reim_pay_two,");
			stringBuilder.AppendLine("psn_amt_cum_three,psn_amt_three,reim_pay_cum_three,reim_pay_three,psn_amt_cum_four,psn_amt_four,reim_pay_cum_four,reim_pay_four,");
			stringBuilder.AppendLine("psn_amt_cum_five,psn_amt_five,reim_pay_cum_five,reim_pay_five,hmb_insu_flag");
			text5 = stringBuilder.ToString();
			stringBuilder.Clear();
			stringBuilder.AppendLine("本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,");
			stringBuilder.AppendLine("本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,");
			stringBuilder.AppendLine("本年度个人负担费用累计,本次个人负担费用,本年度累计报销费用,本次报销,本次报销总计");
			text7 = stringBuilder.ToString();
			stringBuilder.Clear();
			stringBuilder.AppendLine("psn_amt_cum_one$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_one$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_one$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_one$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_two$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_two$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_two$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_two$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_three$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_three$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_three$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_three$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_four$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_four$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_four$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_four$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("psn_amt_cum_five$$本年度个人负担费用累计$$DECIMAL$$[本年度个人负担费用累计]~~psn_amt_five$$本次个人负担费用$$DECIMAL$$[本次个人负担费用]~~");
			stringBuilder.AppendLine("reim_pay_cum_five$$本年度累计报销费用$$DECIMAL$$[本年度累计报销费用]~~reim_pay_five$$本次报销$$DECIMAL$$[本次报销]~~");
			stringBuilder.AppendLine("hmb_insu_flag$$本次报销总计$$DECIMAL$$[本次报销总计]");
			text2 = stringBuilder.ToString();
			JObject val = JObject.Parse(FieldValue["output"]);
			JToken val2 = val["setlinfo"];
			JToken val3 = JToken.op_Implicit(((object)val2[(object)"exp_content"]).ToString());
			if (((IEnumerable<JToken>)val3).Contains(JToken.op_Implicit("hmb_insu_flag")))
			{
				if (!GetNodeValueByName(text + text8, ((object)val3).ToString(), text3, ref NodeValue))
				{
					return false;
				}
				if (NodeValue.ToString().Trim() == "")
				{
					ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
					LogHelper.WriteLog(text, ErrorMsg);
					return false;
				}
				if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
				{
					return false;
				}
			}
		}
		text8 = "【结算基金分项信息-setldetail】";
		text3 = "setldetail";
		text4 = "setldetail";
		text6 = "基金分项";
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,setl_proc_info");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("基金支付类型,符合政策范围金额,本次可支付限额金额,基金支付金额,基金支付类型名称,结算过程信息");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("crt_payb_lmt_amt$$本次可支付限额金额$$DECIMAL$$[本次可支付限额金额]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]~~");
		stringBuilder.Append("fund_pay_type_name$$基金支付类型名称$$CHAR$$[基金支付类型名称]~~setl_proc_info$$结算过程信息$$CHAR$$[结算过程信息]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		text8 = "【明细分割信息-detlcutinfo】";
		text3 = "detlcutinfo";
		text4 = "detlcutinfo";
		text6 = "明细信息";
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn,det_item_fee_sumamt,cnt,pric,pric_uplmt_amt,selfpay_prop,fulamt_ownpay_amt,overlmt_amt,");
		stringBuilder.Append("preselfpay_amt,inscp_scp_amt,chrgitm_lv,med_chrgitm_type,bas_medn_flag,hi_nego_drug_flag,chld_medc_flag,list_sp_item_flag,");
		stringBuilder.Append("drt_reim_flag,memo");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("费用明细流水号,明细项目费用总额,数量,单价,定价上限金额,自付比例,全自费金额,超限价金额,");
		stringBuilder.Append("先行自付金额,符合政策范围金额,收费项目等级,医疗收费项目类别,基本药物标志,医保谈判药品标志,儿童用药标志,目录特项标志,");
		stringBuilder.Append("直报标志,备注");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~");
		stringBuilder.Append("cnt$$数量$$DECIMAL$$[数量]~~pric$$单价$$DECIMAL$$[单价]~~");
		stringBuilder.Append("pric_uplmt_amt$$定价上限金额$$DECIMAL$$[定价上限金额]~~selfpay_prop$$自付比例$$DECIMAL$$[自付比例]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_amt$$超限价金额$$DECIMAL$$[超限价金额]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~");
		stringBuilder.Append("bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~hi_nego_drug_flag$$医保谈判药品标志$$CHAR$$[医保谈判药品标志]~~");
		stringBuilder.Append("chld_medc_flag$$儿童用药标志$$CHAR$$[儿童用药标志]~~list_sp_item_flag$$目录特项标志$$CHAR$$[目录特项标志]~~");
		stringBuilder.Append("drt_reim_flag$$直报标志$$CHAR$$[直报标志]~~memo$$备注$$CHAR$$[备注]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			text8 = "【明细分割信息-detlCutInfo】";
			text3 = "detlCutInfo";
			text4 = "detlCutInfo";
			if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
			{
				return false;
			}
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			NameRecord.Tables.Add("明细信息");
		}
		else if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 药店结算撤销_2103(string ParaValue)
	{
		string text = "药店结算撤销_2103";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,setl_id,clr_optins,medfee_sumamt,setl_time,fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,");
		stringBuilder.Append("inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,hifes_pay,hifmi_pay,hifob_pay,");
		stringBuilder.Append("maf_pay,oth_pay,fund_pay_sumamt,psn_pay,acct_pay,cash_payamt,balc,acct_mulaid_pay,medins_setl_id");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,结算ID,清算经办机构,医疗费总额,结算时间,全自费金额,超限价自费费用,先行自付金额,");
		stringBuilder.Append("符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,");
		stringBuilder.Append("医疗救助基金支出,其他支出,基金支付总额,个人支付金额,个人账户支出,现金支付金额,余额,个人账户共济支付金额,医药机构结算ID");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~setl_id$$结算ID$$CHAR$$[结算ID]~~");
		stringBuilder.Append("clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~");
		stringBuilder.Append("overlmt_selfpay$$超限价自费费用$$DECIMAL$$[超限价自费费用]~~preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~");
		stringBuilder.Append("inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~act_pay_dedc$$实际支付起付线$$DECIMAL$$[实际支付起付线]~~");
		stringBuilder.Append("hifp_pay$$基本医疗保险统筹基金支出$$DECIMAL$$[基本医疗保险统筹基金支出]~~pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$DECIMAL$$[基本医疗保险统筹基金支付比例]~~");
		stringBuilder.Append("cvlserv_pay$$公务员医疗补助资金支出$$DECIMAL$$[公务员医疗补助资金支出]~~hifes_pay$$企业补充医疗保险基金支出$$DECIMAL$$[企业补充医疗保险基金支出]~~");
		stringBuilder.Append("hifmi_pay$$居民大病保险资金支出$$DECIMAL$$[居民大病保险资金支出]~~hifob_pay$$职工大额医疗费用补助基金支出$$DECIMAL$$[职工大额医疗费用补助基金支出]~~");
		stringBuilder.Append("maf_pay$$医疗救助基金支出$$DECIMAL$$[医疗救助基金支出]~~oth_pay$$其他支出$$DECIMAL$$[其他支出]~~");
		stringBuilder.Append("fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~psn_pay$$个人支付金额$$DECIMAL$$[个人支付金额]~~");
		stringBuilder.Append("acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~cash_payamt$$现金支付金额$$DECIMAL$$[现金支付金额]~~");
		stringBuilder.Append("balc$$余额$$DECIMAL$$[余额]~~acct_mulaid_pay$$个人账户共济支付金额$$DECIMAL$$[个人账户共济支付金额]~~");
		stringBuilder.Append("medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【结算基金分项信息-setldetail】";
		text3 = "setldetail";
		text4 = "setldetail";
		text6 = "基金分项";
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,setl_proc_info");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("基金支付类型,符合政策范围金额,本次可支付限额金额,基金支付金额,基金支付类型名称,结算过程信息");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("crt_payb_lmt_amt$$本次可支付限额金额$$DECIMAL$$[本次可支付限额金额]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]~~");
		stringBuilder.Append("fund_pay_type_name$$基金支付类型名称$$CHAR$$[基金支付类型名称]~~setl_proc_info$$结算过程信息$$CHAR$$[结算过程信息]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 结算信息查询_5203(string ParaValue)
	{
		string text = "结算信息查询_5203";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("setl_id,mdtrt_id,psn_no,psn_name,psn_cert_type,certno,gend,naty,");
		stringBuilder.Append("brdy,age,insutype,psn_type,cvlserv_flag,flxempe_flag,nwb_flag,insu_optins,");
		stringBuilder.Append("emp_name,pay_loc,fixmedins_code,fixmedins_name,hosp_lv,fixmedins_poolarea,lmtpric_hosp_lv,dedc_hosp_lv,");
		stringBuilder.Append("begndate,enddate,setl_time,mdtrt_cert_type,med_type,clr_type,clr_way,clr_optins,");
		stringBuilder.Append("medfee_sumamt,fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,");
		stringBuilder.Append("cvlserv_pay,hifes_pay,hifmi_pay,hifob_pay,maf_pay,oth_pay,fund_pay_sumamt,psn_pay,");
		stringBuilder.Append("acct_pay,cash_payamt,balc,acct_mulaid_pay,medins_setl_id,refd_setl_flag,year,dise_codg,");
		stringBuilder.Append("dise_name,invono,opter_id,opter_name,opt_time");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("结算ID,就诊ID,人员编号,人员姓名,人员证件类型,证件号码,性别,民族,");
		stringBuilder.Append("出生日期,年龄,险种类型,人员类别,公务员标志,灵活就业标志,新生儿标志,参保机构医保区划,");
		stringBuilder.Append("单位名称,支付地点类别,定点医药机构编号,定点医药机构名称,医院等级,定点归属机构,限价医院等级,起付线医院等级,");
		stringBuilder.Append("开始日期,结束日期,结算时间,就诊凭证类型,医疗类别,清算类别,清算方式,清算经办机构,");
		stringBuilder.Append("医疗费总额,全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,");
		stringBuilder.Append("公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人支付金额,");
		stringBuilder.Append("个人账户支出,现金支付金额,余额,个人账户共济支付金额,医药机构结算ID,退费结算标志,年度,病种编码,");
		stringBuilder.Append("病种名称,发票号,经办人ID,经办人姓名,经办时间");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~psn_name$$人员姓名$$CHAR$$[人员姓名]~~");
		stringBuilder.Append("psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("gend$$性别$$CHAR$$[性别]~~naty$$民族$$CHAR$$[民族]~~");
		stringBuilder.Append("brdy$$出生日期$$CHAR$$[出生日期]~~age$$年龄$$CHAR$$[年龄]~~");
		stringBuilder.Append("insutype$$险种类型$$CHAR$$[险种类型]~~psn_type$$人员类别$$CHAR$$[人员类别]~~");
		stringBuilder.Append("cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~flxempe_flag$$灵活就业标志$$CHAR$$[灵活就业标志]~~");
		stringBuilder.Append("nwb_flag$$新生儿标志$$CHAR$$[新生儿标志]~~insu_optins$$参保机构医保区划$$CHAR$$[参保机构医保区划]~~");
		stringBuilder.Append("emp_name$$单位名称$$CHAR$$[单位名称]~~pay_loc$$支付地点类别$$CHAR$$[支付地点类别]~~");
		stringBuilder.Append("fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~");
		stringBuilder.Append("hosp_lv$$医院等级$$CHAR$$[医院等级]~~fixmedins_poolarea$$定点归属机构$$CHAR$$[定点归属机构]~~");
		stringBuilder.Append("lmtpric_hosp_lv$$限价医院等级$$CHAR$$[限价医院等级]~~dedc_hosp_lv$$起付线医院等级$$CHAR$$[起付线医院等级]~~");
		stringBuilder.Append("begndate$$开始日期$$CHAR$$[开始日期]~~enddate$$结束日期$$CHAR$$[结束日期]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~clr_type$$清算类别$$CHAR$$[清算类别]~~");
		stringBuilder.Append("clr_way$$清算方式$$CHAR$$[清算方式]~~clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~");
		stringBuilder.Append("medfee_sumamt$$医疗费总额$$CHAR$$[医疗费总额]~~fulamt_ownpay_amt$$全自费金额$$CHAR$$[全自费金额]~~");
		stringBuilder.Append("overlmt_selfpay$$超限价自费费用$$CHAR$$[超限价自费费用]~~preselfpay_amt$$先行自付金额$$CHAR$$[先行自付金额]~~");
		stringBuilder.Append("inscp_scp_amt$$符合政策范围金额$$CHAR$$[符合政策范围金额]~~act_pay_dedc$$实际支付起付线$$CHAR$$[实际支付起付线]~~");
		stringBuilder.Append("hifp_pay$$基本医疗保险统筹基金支出$$CHAR$$[基本医疗保险统筹基金支出]~~pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$CHAR$$[基本医疗保险统筹基金支付比例]~~");
		stringBuilder.Append("cvlserv_pay$$公务员医疗补助资金支出$$CHAR$$[公务员医疗补助资金支出]~~hifes_pay$$企业补充医疗保险基金支出$$CHAR$$[企业补充医疗保险基金支出]~~");
		stringBuilder.Append("hifmi_pay$$居民大病保险资金支出$$CHAR$$[居民大病保险资金支出]~~hifob_pay$$职工大额医疗费用补助基金支出$$CHAR$$[职工大额医疗费用补助基金支出]~~");
		stringBuilder.Append("maf_pay$$医疗救助基金支出$$CHAR$$[医疗救助基金支出]~~oth_pay$$其他支出$$CHAR$$[其他支出]~~");
		stringBuilder.Append("fund_pay_sumamt$$基金支付总额$$CHAR$$[基金支付总额]~~psn_pay$$个人支付金额$$CHAR$$[个人支付金额]~~");
		stringBuilder.Append("acct_pay$$个人账户支出$$CHAR$$[个人账户支出]~~cash_payamt$$现金支付金额$$CHAR$$[现金支付金额]~~");
		stringBuilder.Append("balc$$余额$$CHAR$$[余额]~~acct_mulaid_pay$$个人账户共济支付金额$$CHAR$$[个人账户共济支付金额]~~");
		stringBuilder.Append("medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]~~refd_setl_flag$$退费结算标志$$CHAR$$[退费结算标志]~~");
		stringBuilder.Append("year$$年度$$CHAR$$[年度]~~dise_codg$$病种编码$$CHAR$$[病种编码]~~");
		stringBuilder.Append("dise_name$$病种名称$$CHAR$$[病种名称]~~invono$$发票号$$CHAR$$[发票号]~~");
		stringBuilder.Append("opter_id$$经办人ID$$CHAR$$[经办人ID]~~opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~");
		stringBuilder.Append("opt_time$$经办时间$$CHAR$$[经办时间]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 费用明细查询_5204(string ParaValue)
	{
		string text = "费用明细查询_5204";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text9 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text5 = "setlinfo";
		text7 = "结算明细信息";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,setl_id,feedetl_sn,rx_drord_no,med_type,fee_ocur_time,cnt,pric,");
		stringBuilder.Append("sin_dos_dscr,used_frqu_dscr,prd_days,medc_way_dscr,det_item_fee_sumamt,pric_uplmt_amt,selfpay_prop,fulamt_ownpay_amt,");
		stringBuilder.Append("overlmt_amt,preselfpay_amt,inscp_scp_amt,chrgitm_lv,hilist_code,hilist_name,list_type,med_list_codg,");
		stringBuilder.Append("medins_list_codg,medins_list_name,med_chrgitm_type,prodname,spec,dosform_name,bilg_dept_codg,bilg_dept_name,");
		stringBuilder.Append("bilg_dr_codg,bilg_dr_name,acord_dept_codg,acord_dept_name,orders_dr_code,orders_dr_name,lmt_used_flag,hosp_prep_flag,");
		stringBuilder.Append("hosp_appr_flag,tcmdrug_used_way,prodplac_type,bas_medn_flag,hi_nego_drug_flag,chld_medc_flag,etip_flag,etip_hosp_code,");
		stringBuilder.Append("dscg_tkdrug_flag,list_sp_item_flag,matn_fee_flag,drt_reim_flag,memo,opter_id,opter_name,opt_time");
		text6 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,结算ID,费用明细流水号,处方医嘱号,医疗类别,费用发生时间,数量,单价,");
		stringBuilder.Append("单次剂量描述,使用频次描述,周期天数,用药途径描述,明细项目费用总额,定价上限金额,自付比例,全自费金额,");
		stringBuilder.Append("超限价金额,先行自付金额,符合政策范围金额,收费项目等级,医保目录编码,医保目录名称,目录类别,医疗目录编码,");
		stringBuilder.Append("医药机构目录编码,医药机构目录名称,医疗收费项目类别,商品名,规格,剂型名称,开单科室编码,开单科室名称,");
		stringBuilder.Append("开单医生编码,开单医师姓名,受单科室编码,受单科室名称,受单医生编码,受单医生姓名,限制使用标志,医院制剂标志,");
		stringBuilder.Append("医院审批标志,中药使用方式,生产地类别,基本药物标志,医保谈判药品标志,儿童用药标志,外检标志,外检医院编码,");
		stringBuilder.Append("出院带药标志,目录特项标志,生育费用标志,直报标志,备注,经办人ID,经办人姓名,经办时间");
		text8 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~setl_id$$结算ID$$CHAR$$[结算ID]~~");
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~rx_drord_no$$处方医嘱号$$CHAR$$[处方/医嘱号]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~fee_ocur_time$$费用发生时间$$CHAR$$[费用发生时间]~~");
		stringBuilder.Append("cnt$$数量$$CHAR$$[数量]~~pric$$单价$$CHAR$$[单价]~~");
		stringBuilder.Append("sin_dos_dscr$$单次剂量描述$$CHAR$$[单次剂量描述]~~used_frqu_dscr$$使用频次描述$$CHAR$$[使用频次描述]~~");
		stringBuilder.Append("prd_days$$周期天数$$CHAR$$[周期天数]~~medc_way_dscr$$用药途径描述$$CHAR$$[用药途径描述]~~");
		stringBuilder.Append("det_item_fee_sumamt$$明细项目费用总额$$CHAR$$[明细项目费用总额]~~pric_uplmt_amt$$定价上限金额$$CHAR$$[定价上限金额]~~");
		stringBuilder.Append("selfpay_prop$$自付比例$$CHAR$$[自付比例]~~fulamt_ownpay_amt$$全自费金额$$CHAR$$[全自费金额]~~");
		stringBuilder.Append("overlmt_amt$$超限价金额$$CHAR$$[超限价金额]~~preselfpay_amt$$先行自付金额$$CHAR$$[先行自付金额]~~");
		stringBuilder.Append("inscp_scp_amt$$符合政策范围金额$$CHAR$$[符合政策范围金额]~~chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~");
		stringBuilder.Append("hilist_code$$医保目录编码$$CHAR$$[医保目录编码]~~hilist_name$$医保目录名称$$CHAR$$[医保目录名称]~~");
		stringBuilder.Append("list_type$$目录类别$$CHAR$$[目录类别]~~med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~");
		stringBuilder.Append("medins_list_codg$$医药机构目录编码$$CHAR$$[医药机构目录编码]~~medins_list_name$$医药机构目录名称$$CHAR$$[医药机构目录名称]~~");
		stringBuilder.Append("med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~prodname$$商品名$$CHAR$$[商品名]~~");
		stringBuilder.Append("spec$$规格$$CHAR$$[规格]~~dosform_name$$剂型名称$$CHAR$$[剂型名称]~~");
		stringBuilder.Append("bilg_dept_codg$$开单科室编码$$CHAR$$[开单科室编码]~~bilg_dept_name$$开单科室名称$$CHAR$$[开单科室名称]~~");
		stringBuilder.Append("bilg_dr_codg$$开单医生编码$$CHAR$$[开单医生编码]~~bilg_dr_name$$开单医师姓名$$CHAR$$[开单医师姓名]~~");
		stringBuilder.Append("acord_dept_codg$$受单科室编码$$CHAR$$[受单科室编码]~~acord_dept_name$$受单科室名称$$CHAR$$[受单科室名称]~~");
		stringBuilder.Append("orders_dr_code$$受单医生编码$$CHAR$$[受单医生编码]~~orders_dr_name$$受单医生姓名$$CHAR$$[受单医生姓名]~~");
		stringBuilder.Append("lmt_used_flag$$限制使用标志$$CHAR$$[限制使用标志]~~hosp_prep_flag$$医院制剂标志$$CHAR$$[医院制剂标志]~~");
		stringBuilder.Append("hosp_appr_flag$$医院审批标志$$CHAR$$[医院审批标志]~~tcmdrug_used_way$$中药使用方式$$CHAR$$[中药使用方式]~~");
		stringBuilder.Append("prodplac_type$$生产地类别$$CHAR$$[生产地类别]~~bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~");
		stringBuilder.Append("hi_nego_drug_flag$$医保谈判药品标志$$CHAR$$[医保谈判药品标志]~~chld_medc_flag$$儿童用药标志$$CHAR$$[儿童用药标志]~~");
		stringBuilder.Append("etip_flag$$外检标志$$CHAR$$[外检标志]~~etip_hosp_code$$外检医院编码$$CHAR$$[外检医院编码]~~");
		stringBuilder.Append("dscg_tkdrug_flag$$出院带药标志$$CHAR$$[出院带药标志]~~list_sp_item_flag$$目录特项标志$$CHAR$$[目录特项标志]~~");
		stringBuilder.Append("matn_fee_flag$$生育费用标志$$CHAR$$[生育费用标志]~~drt_reim_flag$$直报标志$$CHAR$$[直报标志]~~");
		stringBuilder.Append("memo$$备注$$CHAR$$[备注]~~opter_id$$经办人ID$$CHAR$$[经办人ID]~~");
		stringBuilder.Append("opter_name$$经办人姓名$$CHAR$$[经办人姓名]~~opt_time$$经办时间$$CHAR$$[经办时间]");
		text2 = stringBuilder.ToString();
		dtNameRecored = DataTableUtils.CreateDT(text7, text8);
		dtValueRecord = DataTableUtils.CreateDT(text5, text6);
		ValueRecord.Tables.Add(dtValueRecord);
		NameRecord.Tables.Add(dtNameRecored);
		if (!JParaOutUtils.GetParaOut_NameValueRecord_Array(text, FieldValue["output"], text2, dtNameRecored, dtValueRecord))
		{
			ErrorMsg = text + JParaOutUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public static bool 医药机构费用结算对总账_3201(string ParaValue)
	{
		string text = "医药机构费用结算对总账_3201";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【对账结果-stmtinfo】";
		text3 = "stmtinfo";
		text4 = "stmtinfo";
		text6 = "对账结果";
		stringBuilder.Clear();
		stringBuilder.Append("setl_optins,stmt_rslt,stmt_rslt_dscr");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("结算经办机构,对账结果,对账结果说明");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_optins$$结算经办机构$$CHAR$$[结算经办机构]~~stmt_rslt$$对账结果$$CHAR$$[对账结果]~~");
		stringBuilder.Append("stmt_rslt_dscr$$对账结果说明$$CHAR$$[对账结果说明]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 医药机构费用结算对明细账_3202(string ParaValue)
	{
		string text = "医药机构费用结算对明细账_3202";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【对账结果-fileinfo】";
		text3 = "fileinfo";
		text4 = "fileinfo";
		text6 = "对账文件";
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no,filename,dld_endtime");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("文件查询号,文件名称,下载截止时间");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("file_qury_no$$文件查询号$$CHAR$$[文件查询号]~~filename$$文件名称$$CHAR$$[文件名称]~~");
		stringBuilder.Append("dld_endtime$$下载截止时间$$CHAR$$[下载截止时间]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗保障基金结算清单信息上传_4101(string ParaValue)
	{
		string text = "医疗保障基金结算清单信息上传_4101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text9 = "【清单列表号-data】";
		text3 = "data";
		text5 = "data";
		text7 = "清单列表号";
		stringBuilder.Clear();
		stringBuilder.Append("setl_list_id");
		text6 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("清单流水号");
		text8 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_list_id$$清单流水号$$CHAR$$[清单流水号]");
		text2 = stringBuilder.ToString();
		dtNameRecored = DataTableUtils.CreateDT(text7, text8.ToString());
		dtValueRecord = DataTableUtils.CreateDT(text5, text6.ToString());
		NameRecord.Tables.Add(dtNameRecored);
		ValueRecord.Tables.Add(dtValueRecord);
		if (!JParaOutUtils.GetParaOut_NameValueRecord(text, FieldValue["output"], text2, dtNameRecored, dtValueRecord))
		{
			ErrorMsg = JParaOutUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public static bool 医疗保障基金结算清单信息状态修改_4102(string ParaValue)
	{
		string fOprName = "医疗保障基金结算清单信息状态修改_4102";
		StringBuilder stringBuilder = new StringBuilder();
		if (!GetParaOutValue(fOprName, ParaValue))
		{
			return false;
		}
		return true;
	}

	public static bool 医疗保障基金结算清单信息查询_4103(string ParaValue)
	{
		string text = "医疗保障基金结算清单信息查询_4103";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算清单信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算清单信息";
		stringBuilder.Clear();
		stringBuilder.AppendLine("setl_id,setl_list_sn,psn_no,mdtrt_id,fixmedins_name,fixmedins_code,hi_setl_lv,medcasno,");
		stringBuilder.AppendLine("dcla_time,psn_name,gend,brdy,age,age_days,ntly,naty,");
		stringBuilder.AppendLine("psn_cert_type,certno,prfs,curr_addr,emp_name,emp_addr,emp_tel,emp_poscode,");
		stringBuilder.AppendLine("coner_name,patn_rlts,coner_addr,coner_tel,insutype,sp_psn_type,insu_admdvs,nwb_adm_type,");
		stringBuilder.AppendLine("nwb_bir_wt,nwb_adm_wt,mul_nwb_bir_wt,mul_nwb_adm_wt,opsp_diag_caty,opsp_mdtrt_time,ipt_med_type,adm_way_code,");
		stringBuilder.AppendLine("trt_type,adm_time,dscg_time,adm_caty,refl_caty,dscg_caty,act_ipt_days,otp_wm_diag,");
		stringBuilder.AppendLine("otp_wm_diag_dise_code,otp_tcm_diag,otp_tcm_diag_dise_code,diag_code_cnt,oprn_oprt_code_cnt,vent_used_days,vent_used_h_cnt,vent_used_m_cnt,");
		stringBuilder.AppendLine("bfadm_coma_days,bfadm_coma_h_cnt,bfadm_coma_m_cnt,afadm_coma_days,afadm_coma_h_cnt,afadm_coma_m_cnt,spga_nurscare_days,lv1_nurscare_days,");
		stringBuilder.AppendLine("scd_nurscare_days,lv3_nurscare_days,dscg_way,acp_optins_name,acp_optins_code,dscg31days_rinp_flag,rinp_pup,chfpdr_name,");
		stringBuilder.AppendLine("chfpdr_code,biz_sn,bill_code,bill_no,setl_begndate,setl_enddate,psn_selfpay_amt,psn_ownpay_fee,");
		stringBuilder.AppendLine("acct_payamt,psn_cashpay,hi_paymtd,medins_fill_dept,medins_fill_psn,hi_no,hi_type,opsp_dise_name,");
		stringBuilder.AppendLine("opsp_dise_code,dscg_diag,resp_nurs_name,resp_nurs_code,hsorg_opter_code,stas_type,hsorg_opter_name,hsorg_name,");
		stringBuilder.AppendLine("hsorg_code,chk_cont");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("结算ID,结算清单流水号,人员编号,就诊ID,定点医药机构名称,定点医药机构编号,医保结算等级,病案号,");
		stringBuilder.Append("申报时间,人员姓名,性别,出生日期,年龄,（年龄不足1周岁）年龄,国籍,民族,");
		stringBuilder.Append("患者证件类别,证件号码,职业,现住址,单位名称,单位地址,单位电话,邮编,");
		stringBuilder.Append("联系人姓名,与患者关系,联系人地址,联系人电话,险种类型,特殊人员类型,参保所属医保区划,新生儿入院类型,");
		stringBuilder.Append("新生儿出生体重,新生儿入院体重,多新生儿出生体重,多新生儿入院体重,门诊慢特病诊断科别,门诊慢特病就诊日期,住院医疗类型,入院途径,");
		stringBuilder.Append("治疗类别,入院时间,出院时间,入院科别,转科科别,出院科别,实际住院天数,门（急）诊西医诊断,");
		stringBuilder.Append("西医诊断疾病代码,门（急）诊中医诊断,中医诊断代码,诊断代码计数,手术操作代码计数,呼吸机使用天数,呼吸机使用小时数,呼吸机使用分钟数,");
		stringBuilder.Append("入院前颅脑损伤患者昏迷天数,入院前颅脑损伤患者昏迷小时数,入院前颅脑损伤患者昏迷分钟数,入院后颅脑损伤患者昏迷天数,入院后颅脑损伤患者昏迷小时数,入院后颅脑损伤患者昏迷分钟数,特级护理天数,一级护理天数,");
		stringBuilder.Append("二级护理天数,三级护理天数,离院方式,拟接收机构名称,拟接收机构代码,出院31天内再住院计划标志,出院31天内再住院目的,主诊医师姓名,");
		stringBuilder.Append("主诊医师代码,业务流水号,票据代码,票据号码,结算开始日期,结算结束日期,个人自付,个人自费,");
		stringBuilder.Append("个人账户支出,个人现金支付,医保支付方式,医疗机构填报部门,医疗机构填报人,医保编号,医保类型,门慢门特病种名称,");
		stringBuilder.Append("门慢门特病种目录代码,出院诊断,责任护士姓名,责任护士代码,医保机构经办人代码,状态分类,医保机构经办人,医保机构,");
		stringBuilder.Append("医保机构代码,审核内容");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~setl_list_sn$$结算清单流水号$$CHAR$$[结算清单流水号]~~");
		stringBuilder.Append("psn_no$$人员编号$$CHAR$$[人员编号]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("fixmedins_name$$定点医药机构名称$$CHAR$$[定点医药机构名称]~~fixmedins_code$$定点医药机构编号$$CHAR$$[定点医药机构编号]~~");
		stringBuilder.Append("hi_setl_lv$$医保结算等级$$CHAR$$[医保结算等级]~~medcasno$$病案号$$CHAR$$[病案号]~~");
		stringBuilder.Append("dcla_time$$申报时间$$CHAR$$[申报时间]~~psn_name$$人员姓名$$CHAR$$[人员姓名]~~");
		stringBuilder.Append("gend$$性别$$CHAR$$[性别]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("age$$年龄$$DECIMAL$$[年龄]~~age_days$$（年龄不足1周岁）年龄$$DECIMAL$$[（年龄不足1周岁）年龄]~~");
		stringBuilder.Append("ntly$$国籍$$CHAR$$[国籍]~~naty$$民族$$CHAR$$[民族]~~");
		stringBuilder.Append("psn_cert_type$$患者证件类别$$CHAR$$[患者证件类别]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("prfs$$职业$$CHAR$$[职业]~~curr_addr$$现住址$$CHAR$$[现住址]~~");
		stringBuilder.Append("emp_name$$单位名称$$CHAR$$[单位名称]~~emp_addr$$单位地址$$CHAR$$[单位地址]~~");
		stringBuilder.Append("emp_tel$$单位电话$$CHAR$$[单位电话]~~emp_poscode$$邮编$$CHAR$$[邮编]~~");
		stringBuilder.Append("coner_name$$联系人姓名$$CHAR$$[联系人姓名]~~patn_rlts$$与患者关系$$CHAR$$[与患者关系]~~");
		stringBuilder.Append("coner_addr$$联系人地址$$CHAR$$[联系人地址]~~coner_tel$$联系人电话$$CHAR$$[联系人电话]~~");
		stringBuilder.Append("insutype$$险种类型$$CHAR$$[险种类型]~~sp_psn_type$$特殊人员类型$$CHAR$$[特殊人员类型]~~");
		stringBuilder.Append("insu_admdvs$$参保所属医保区划$$CHAR$$[参保所属医保区划]~~nwb_adm_type$$新生儿入院类型$$CHAR$$[新生儿入院类型]~~");
		stringBuilder.Append("nwb_bir_wt$$新生儿出生体重$$DECIMAL$$[新生儿出生体重]~~nwb_adm_wt$$新生儿入院体重$$DECIMAL$$[新生儿入院体重]~~");
		stringBuilder.Append("mul_nwb_bir_wt$$多新生儿出生体重$$CHAR$$[多新生儿出生体重]~~mul_nwb_adm_wt$$多新生儿入院体重$$CHAR$$[多新生儿入院体重]~~");
		stringBuilder.Append("opsp_diag_caty$$门诊慢特病诊断科别$$CHAR$$[门诊慢特病诊断科别]~~opsp_mdtrt_time$$门诊慢特病就诊日期$$CHAR$$[门诊慢特病就诊日期]~~");
		stringBuilder.Append("ipt_med_type$$住院医疗类型$$CHAR$$[住院医疗类型]~~adm_way_code$$入院途径$$CHAR$$[入院途径]~~");
		stringBuilder.Append("trt_type$$治疗类别$$CHAR$$[治疗类别]~~adm_time$$入院时间$$CHAR$$[入院时间]~~");
		stringBuilder.Append("dscg_time$$出院时间$$CHAR$$[出院时间]~~adm_caty$$入院科别$$CHAR$$[入院科别]~~");
		stringBuilder.Append("refl_caty$$转科科别$$CHAR$$[转科科别]~~dscg_caty$$出院科别$$CHAR$$[出院科别]~~");
		stringBuilder.Append("act_ipt_days$$实际住院天数$$DECIMAL$$[实际住院天数]~~otp_wm_diag$$门（急）诊西医诊断$$CHAR$$[门（急）诊西医诊断]~~");
		stringBuilder.Append("otp_wm_diag_dise_code$$西医诊断疾病代码$$CHAR$$[西医诊断疾病代码]~~otp_tcm_diag$$门（急）诊中医诊断$$CHAR$$[门（急）诊中医诊断]~~");
		stringBuilder.Append("otp_tcm_diag_dise_code$$中医诊断代码$$CHAR$$[中医诊断代码]~~diag_code_cnt$$诊断代码计数$$DECIMAL$$[诊断代码计数]~~");
		stringBuilder.Append("oprn_oprt_code_cnt$$手术操作代码计数$$DECIMAL$$[手术操作代码计数]~~vent_used_days$$呼吸机使用天数$$DECIMAL$$[呼吸机使用天数]~~");
		stringBuilder.Append("vent_used_h_cnt$$呼吸机使用小时数$$DECIMAL$$[呼吸机使用小时数]~~vent_used_m_cnt$$呼吸机使用分钟数$$DECIMAL$$[呼吸机使用分钟数]~~");
		stringBuilder.Append("bfadm_coma_days$$入院前颅脑损伤患者昏迷天数$$DECIMAL$$[入院前颅脑损伤患者昏迷天数]~~bfadm_coma_h_cnt$$入院前颅脑损伤患者昏迷小时数$$DECIMAL$$[入院前颅脑损伤患者昏迷小时数]~~");
		stringBuilder.Append("bfadm_coma_m_cnt$$入院前颅脑损伤患者昏迷分钟数$$DECIMAL$$[入院前颅脑损伤患者昏迷分钟数]~~afadm_coma_days$$入院后颅脑损伤患者昏迷天数$$DECIMAL$$[入院后颅脑损伤患者昏迷天数]~~");
		stringBuilder.Append("afadm_coma_h_cnt$$入院后颅脑损伤患者昏迷小时数$$DECIMAL$$[入院后颅脑损伤患者昏迷小时数]~~afadm_coma_m_cnt$$入院后颅脑损伤患者昏迷分钟数$$DECIMAL$$[入院后颅脑损伤患者昏迷分钟数]~~");
		stringBuilder.Append("spga_nurscare_days$$特级护理天数$$DECIMAL$$[特级护理天数]~~lv1_nurscare_days$$一级护理天数$$DECIMAL$$[一级护理天数]~~");
		stringBuilder.Append("scd_nurscare_days$$二级护理天数$$DECIMAL$$[二级护理天数]~~lv3_nurscare_days$$三级护理天数$$DECIMAL$$[三级护理天数]~~");
		stringBuilder.Append("dscg_way$$离院方式$$CHAR$$[离院方式]~~acp_optins_name$$拟接收机构名称$$CHAR$$[拟接收机构名称]~~");
		stringBuilder.Append("acp_optins_code$$拟接收机构代码$$CHAR$$[拟接收机构代码]~~dscg31days_rinp_flag$$出院31天内再住院计划标志$$CHAR$$[出院31天内再住院计划标志]~~");
		stringBuilder.Append("rinp_pup$$出院31天内再住院目的$$CHAR$$[出院31天内再住院目的]~~chfpdr_name$$主诊医师姓名$$CHAR$$[主诊医师姓名]~~");
		stringBuilder.Append("chfpdr_code$$主诊医师代码$$CHAR$$[主诊医师代码]~~biz_sn$$业务流水号$$CHAR$$[业务流水号]~~");
		stringBuilder.Append("bill_code$$票据代码$$CHAR$$[票据代码]~~bill_no$$票据号码$$CHAR$$[票据号码]~~");
		stringBuilder.Append("setl_begndate$$结算开始日期$$CHAR$$[结算开始日期]~~setl_enddate$$结算结束日期$$CHAR$$[结算结束日期]~~");
		stringBuilder.Append("psn_selfpay_amt$$个人自付$$DECIMAL$$[个人自付]~~psn_ownpay_fee$$个人自费$$DECIMAL$$[个人自费]~~");
		stringBuilder.Append("acct_payamt$$个人账户支出$$DECIMAL$$[个人账户支出]~~psn_cashpay$$个人现金支付$$DECIMAL$$[个人现金支付]~~");
		stringBuilder.Append("hi_paymtd$$医保支付方式$$CHAR$$[医保支付方式]~~medins_fill_dept$$医疗机构填报部门$$CHAR$$[医疗机构填报部门]~~");
		stringBuilder.Append("medins_fill_psn$$医疗机构填报人$$CHAR$$[医疗机构填报人]~~hi_no$$医保编号$$CHAR$$[医保编号]~~");
		stringBuilder.Append("hi_type$$医保类型$$CHAR$$[医保类型]~~opsp_dise_name$$门慢门特病种名称$$CHAR$$[门慢门特病种名称]~~");
		stringBuilder.Append("opsp_dise_code$$门慢门特病种目录代码$$CHAR$$[门慢门特病种目录代码]~~dscg_diag$$出院诊断$$CHAR$$[出院诊断]~~");
		stringBuilder.Append("resp_nurs_name$$责任护士姓名$$CHAR$$[责任护士姓名]~~resp_nurs_code$$责任护士代码$$CHAR$$[责任护士代码]~~");
		stringBuilder.Append("hsorg_opter_code$$医保机构经办人代码$$CHAR$$[医保机构经办人代码]~~stas_type$$状态分类$$CHAR$$[状态分类]~~");
		stringBuilder.Append("hsorg_opter_name$$医保机构经办人$$CHAR$$[医保机构经办人]~~hsorg_name$$医保机构$$CHAR$$[医保机构]~~");
		stringBuilder.Append("hsorg_code$$医保机构代码$$CHAR$$[医保机构代码]~~chk_cont$$审核内容$$CHAR$$[审核内容]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【基金支付信息-payinfo】";
		text3 = "payinfo";
		text4 = "payinfo";
		text6 = "基金支付信息";
		stringBuilder.Clear();
		stringBuilder.AppendLine("setl_id,psn_no,mdtrt_id,fund_pay_type,poolarea_fund_pay_type,poolarea_fund_pay_name,fund_payamt");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.AppendLine("结算ID,人员编号,就诊ID,基金支付类型,统筹区基金支付类型,统筹区基金支付类型名称,基金支付金额");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~");
		stringBuilder.Append("poolarea_fund_pay_type$$统筹区基金支付类型$$CHAR$$[统筹区基金支付类型]~~poolarea_fund_pay_name$$统筹区基金支付类型名称$$CHAR$$[统筹区基金支付类型名称]~~");
		stringBuilder.Append("fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		text8 = "【门诊慢特病诊断信息-opspdiseinfo】";
		text3 = "opspdiseinfo";
		text4 = "opspdiseinfo";
		text6 = "门诊慢特病诊断信息";
		stringBuilder.Clear();
		stringBuilder.AppendLine("setl_list_opsp_trt_id,mdtrt_id,setl_id,psn_no,diag_code,diag_name,oprn_oprt_name,");
		stringBuilder.AppendLine("oprn_oprt_code");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.AppendLine("结算清单门慢门特诊疗信息ID,就诊ID,结算ID,人员编号,诊断代码,诊断名称,手术操作名称,");
		stringBuilder.AppendLine("手术操作代码");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.AppendLine("setl_list_opsp_trt_id$$结算清单门慢门特诊疗信息ID$$CHAR$$[结算清单门慢门特诊疗信息ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.AppendLine("setl_id$$结算ID$$CHAR$$[结算ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.AppendLine("diag_code$$诊断代码$$CHAR$$[诊断代码]~~diag_name$$诊断名称$$CHAR$$[诊断名称]~~");
		stringBuilder.AppendLine("oprn_oprt_name$$手术操作名称$$CHAR$$[手术操作名称]~~oprn_oprt_code$$手术操作代码$$CHAR$$[手术操作代码]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方查询_7202(string ParaValue)
	{
		string text = "电子处方查询_7202";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【处方信息-data】";
		text3 = "data";
		text4 = "data";
		text6 = "处方信息";
		stringBuilder.Clear();
		stringBuilder.Append("auth_rxno,diag_name,fixmedins_code,fixmedins_name,prsc_time,dept_name,valid_end_time");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医保处方授权编号,主诊断名称,定点医疗机构编号,定点医疗机构名称,开方时间,科室名称,有效截止时间");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("auth_rxno$$医保处方授权编号$$CHAR$$[医保处方授权编号]~~diag_name$$主诊断名称$$CHAR$$[主诊断名称]~~");
		stringBuilder.Append("fixmedins_code$$定点医疗机构编号$$CHAR$$[定点医疗机构编号]~~fixmedins_name$$定点医疗机构名称$$CHAR$$[定点医疗机构名称]~~");
		stringBuilder.Append("prsc_time$$开方时间$$CHAR$$[开方时间]~~dept_name$$科室名称$$CHAR$$[科室名称]~~");
		stringBuilder.Append("valid_end_time$$有效截止时间$$CHAR$$[有效截止时间]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方下载_7203(string ParaValue)
	{
		string text = "电子处方下载_7203";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【主数据-data】";
		text3 = "data";
		text4 = "data";
		text6 = "主数据";
		stringBuilder.Clear();
		stringBuilder.Append("hi_rxno,fixmedins_code,fixmedins_name,prsc_time,rx_drug_nums,rx_way_codg,rx_way_name,rx_freq_codg,");
		stringBuilder.Append("rx_freq_name,rx_dosunt,rx_doscnt,rx_drord_dscr,valid_days,valid_end_time,rept_flag,max_rept_cnt,");
		stringBuilder.Append("reptd_cnt,min_inrv_days,rx_file");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医保处方编号,定点医疗机构编号,定点医疗机构名称,开方时间,药品数量剂数,处方整剂用法编号,处方整剂用法名称,处方整剂频次编号,");
		stringBuilder.Append("处方整剂频次名称,处方整剂剂量单位,处方整剂单次剂量数,处方整剂医嘱说明,处方有效天数,有效截止时间,复用多次使用标志,最大复用次数,");
		stringBuilder.Append("已复用次数,使用最小间隔天数,处方原件");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("hi_rxno$$医保处方编号$$CHAR$$[医保处方编号]~~fixmedins_code$$定点医疗机构编号$$CHAR$$[定点医疗机构编号]~~");
		stringBuilder.Append("fixmedins_name$$定点医疗机构名称$$CHAR$$[定点医疗机构名称]~~prsc_time$$开方时间$$CHAR$$[开方时间]~~");
		stringBuilder.Append("rx_drug_nums$$药品数量剂数$$CHAR$$[药品数量剂数]~~rx_way_codg$$处方整剂用法编号$$CHAR$$[处方整剂用法编号]~~");
		stringBuilder.Append("rx_way_name$$处方整剂用法名称$$CHAR$$[处方整剂用法名称]~~rx_freq_codg$$处方整剂频次编号$$CHAR$$[处方整剂频次编号]~~");
		stringBuilder.Append("rx_freq_name$$处方整剂频次名称$$CHAR$$[处方整剂频次名称]~~rx_dosunt$$处方整剂剂量单位$$CHAR$$[处方整剂剂量单位]~~");
		stringBuilder.Append("rx_doscnt$$处方整剂单次剂量数$$CHAR$$[处方整剂单次剂量数]~~rx_drord_dscr$$处方整剂医嘱说明$$CHAR$$[处方整剂医嘱说明]~~");
		stringBuilder.Append("valid_days$$处方有效天数$$CHAR$$[处方有效天数]~~valid_end_time$$有效截止时间$$CHAR$$[有效截止时间]~~");
		stringBuilder.Append("rept_flag$$复用多次使用标志$$CHAR$$[复用多次使用标志]~~max_rept_cnt$$最大复用次数$$CHAR$$[最大复用次数]~~");
		stringBuilder.Append("reptd_cnt$$已复用次数$$CHAR$$[已复用次数]~~min_inrv_days$$使用最小间隔天数$$CHAR$$[使用最小间隔天数]~~");
		stringBuilder.Append("rx_file$$处方原件$$CHAR$$[处方原件]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【主数据-rxdrugdetail】";
		text3 = "rxdrugdetail";
		text4 = "rxdrugdetail";
		text6 = "明细信息";
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg,fixmedins_hilist_id,hosp_prep_flag,rx_item_type_code,rx_item_type_name,tcmdrug_type_name,tcmdrug_type_code,tcmherb_foote,");
		stringBuilder.Append("medn_type_code,medn_type_name,main_medc_flag,urgt_flag,bas_medn_flag,imp_drug_flag,prod_barc,drug_prodname,");
		stringBuilder.Append("genname_codg,drug_genname,chemname,drugstdcode,drug_dosform,drug_spec,prdr_name,drug_pric,");
		stringBuilder.Append("drug_cnt,drug_cnt_unit,drug_sumamt,medc_way_codg,medc_way_dscr,medc_starttime,medc_endtime,medc_days,");
		stringBuilder.Append("drug_dosunt,sin_doscnt,sin_dosunt,used_frqu_codg,used_frqu_name,drug_totlnt,drug_totlnt_emp,dise_codg,sel_sign");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医疗目录编码,定点医药机构目录编号,院内制剂标志,处方项目分类代码,处方项目分类名称,中药类别名称,中药类别代码,草药脚注,");
		stringBuilder.Append("药物类型代码,药物类型,主要用药标志,加急标志,基本药物标志,是否进口药品,药品条形编码,药品商品名,");
		stringBuilder.Append("通用名编码,药品通用名,化学名称,药品本位码,药品剂型,药品规格,生厂厂家,药品单价,");
		stringBuilder.Append("药品数量,药品数量单位,药品总金额,用药途径代码,用药途径描述,用药开始时间,用药结束时间,用药天数,");
		stringBuilder.Append("药品剂量单位,单次用量,单次剂量单位,使用频次编码,使用频次名称,用药总量,用药总量单位,病种编码,核销标识");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg$$医疗目录编码$$CHAR$$[医疗目录编码]~~fixmedins_hilist_id$$定点医药机构目录编号$$CHAR$$[定点医药机构目录编号]~~");
		stringBuilder.Append("hosp_prep_flag$$院内制剂标志$$CHAR$$[院内制剂标志]~~rx_item_type_code$$处方项目分类代码$$CHAR$$[处方项目分类代码]~~");
		stringBuilder.Append("rx_item_type_name$$处方项目分类名称$$CHAR$$[处方项目分类名称]~~tcmdrug_type_name$$中药类别名称$$CHAR$$[中药类别名称]~~");
		stringBuilder.Append("tcmdrug_type_code$$中药类别代码$$CHAR$$[中药类别代码]~~tcmherb_foote$$草药脚注$$CHAR$$[草药脚注]~~");
		stringBuilder.Append("medn_type_code$$药物类型代码$$CHAR$$[药物类型代码]~~medn_type_name$$药物类型$$CHAR$$[药物类型]~~");
		stringBuilder.Append("main_medc_flag$$主要用药标志$$CHAR$$[主要用药标志]~~urgt_flag$$加急标志$$CHAR$$[加急标志]~~");
		stringBuilder.Append("bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~imp_drug_flag$$是否进口药品$$CHAR$$[是否进口药品]~~");
		stringBuilder.Append("prod_barc$$药品条形编码$$CHAR$$[药品条形编码]~~drug_prodname$$药品商品名$$CHAR$$[药品商品名]~~");
		stringBuilder.Append("genname_codg$$通用名编码$$CHAR$$[通用名编码]~~drug_genname$$药品通用名$$CHAR$$[药品通用名]~~");
		stringBuilder.Append("chemname$$化学名称$$CHAR$$[化学名称]~~drugstdcode$$药品本位码$$CHAR$$[药品本位码]~~");
		stringBuilder.Append("drug_dosform$$药品剂型$$CHAR$$[药品剂型]~~drug_spec$$药品规格$$CHAR$$[药品规格]~~");
		stringBuilder.Append("prdr_name$$生厂厂家$$CHAR$$[生厂厂家]~~drug_pric$$药品单价$$CHAR$$[药品单价]~~");
		stringBuilder.Append("drug_cnt$$药品数量$$CHAR$$[药品数量]~~drug_cnt_unit$$药品数量单位$$CHAR$$[药品数量单位]~~");
		stringBuilder.Append("drug_sumamt$$药品总金额$$CHAR$$[药品总金额]~~medc_way_codg$$用药途径代码$$CHAR$$[用药途径代码]~~");
		stringBuilder.Append("medc_way_dscr$$用药途径描述$$CHAR$$[用药途径描述]~~medc_starttime$$用药开始时间$$CHAR$$[用药开始时间]~~");
		stringBuilder.Append("medc_endtime$$用药结束时间$$CHAR$$[用药结束时间]~~medc_days$$用药天数$$CHAR$$[用药天数]~~");
		stringBuilder.Append("drug_dosunt$$药品剂量单位$$CHAR$$[药品剂量单位]~~sin_doscnt$$单次用量$$CHAR$$[单次用量]~~");
		stringBuilder.Append("sin_dosunt$$单次剂量单位$$CHAR$$[单次剂量单位]~~used_frqu_codg$$使用频次编码$$CHAR$$[使用频次编码]~~");
		stringBuilder.Append("used_frqu_name$$使用频次名称$$CHAR$$[使用频次名称]~~drug_totlnt$$用药总量$$CHAR$$[用药总量]~~");
		stringBuilder.Append("drug_totlnt_emp$$用药总量单位$$CHAR$$[用药总量单位]~~dise_codg$$病种编码$$CHAR$$[病种编码]~~sel_sign$$核销标识$$CHAR$$[核销标识]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		text8 = "【门诊信息-mdtrtinfo】";
		text3 = "mdtrtinfo";
		text4 = "mdtrtinfo";
		text6 = "门诊信息";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,med_type,ipt_op_no,psn_no,patn_name,age,patn_ht,patn_wt,");
		stringBuilder.Append("gend,geso_val,nwb_flag,nwb_age,suck_prd_flag,algs_his,insuplc_admdvs,psn_cert_type,");
		stringBuilder.Append("certno,insutype,prsc_dept_name,prsc_dept_code,prsc_dr_name,phar_name,phar_chk_time,mdtrt_time,");
		stringBuilder.Append("dise_codg,dise_name,sp_dise_flag,diag_code,diag_name,dise_cond_dscr,fstdiag");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,医疗类别,住院门诊号,人员编号,患者姓名,年龄,患者身高,患者体重,");
		stringBuilder.Append("性别,妊娠孕周,新生儿标志,新生儿日月龄,哺乳期标志,过敏史,参保地医保区划,人员证件类型,");
		stringBuilder.Append("证件号码,险种类型,开方科室名称,开方科室编号,开方医师姓名,药师姓名,医疗机构药师审方时间,就诊时间,");
		stringBuilder.Append("病种编码,病种名称,是否特殊病种,主诊断代码,主诊断名称,疾病病情描述,是否初诊");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~med_type$$医疗类别$$CHAR$$[医疗类别]~~");
		stringBuilder.Append("ipt_op_no$$住院门诊号$$CHAR$$[住院门诊号]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("patn_name$$患者姓名$$CHAR$$[患者姓名]~~age$$年龄$$CHAR$$[年龄]~~");
		stringBuilder.Append("patn_ht$$患者身高$$CHAR$$[患者身高]~~patn_wt$$患者体重$$CHAR$$[患者体重]~~");
		stringBuilder.Append("gend$$性别$$CHAR$$[性别]~~geso_val$$妊娠孕周$$CHAR$$[妊娠孕周]~~");
		stringBuilder.Append("nwb_flag$$新生儿标志$$CHAR$$[新生儿标志]~~nwb_age$$新生儿日月龄$$CHAR$$[新生儿日月龄]~~");
		stringBuilder.Append("suck_prd_flag$$哺乳期标志$$CHAR$$[哺乳期标志]~~algs_his$$过敏史$$CHAR$$[过敏史]~~");
		stringBuilder.Append("insuplc_admdvs$$参保地医保区划$$CHAR$$[参保地医保区划]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("prsc_dept_name$$开方科室名称$$CHAR$$[开方科室名称]~~prsc_dept_code$$开方科室编号$$CHAR$$[开方科室编号]~~");
		stringBuilder.Append("prsc_dr_name$$开方医师姓名$$CHAR$$[开方医师姓名]~~phar_name$$药师姓名$$CHAR$$[药师姓名]~~");
		stringBuilder.Append("phar_chk_time$$医疗机构药师审方时间$$CHAR$$[医疗机构药师审方时间]~~mdtrt_time$$就诊时间$$CHAR$$[就诊时间]~~");
		stringBuilder.Append("dise_codg$$病种编码$$CHAR$$[病种编码]~~dise_name$$病种名称$$CHAR$$[病种名称]~~");
		stringBuilder.Append("sp_dise_flag$$是否特殊病种$$CHAR$$[是否特殊病种]~~diag_code$$主诊断代码$$CHAR$$[主诊断代码]~~");
		stringBuilder.Append("diag_name$$主诊断名称$$CHAR$$[主诊断名称]~~dise_cond_dscr$$疾病病情描述$$CHAR$$[疾病病情描述]~~");
		stringBuilder.Append("fstdiag$$是否初诊$$CHAR$$[是否初诊]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【诊断信息-diseinfo】";
		text3 = "diseinfo";
		text4 = "diseinfo";
		text6 = "诊断信息";
		stringBuilder.Clear();
		stringBuilder.Append("diag_type,maindiag_flag,diag_srt_no,diag_code,diag_name,diag_dept,dise_dor_no,dise_dor_name,diag_time");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("诊断类别,主诊断标志,诊断排序号,诊断代码,诊断名称,诊断科室,诊断医生编码,诊断医生姓名,诊断时间");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("diag_type$$诊断类别$$CHAR$$[诊断类别]~~maindiag_flag$$主诊断标志$$CHAR$$[主诊断标志]~~");
		stringBuilder.Append("diag_srt_no$$诊断排序号$$CHAR$$[诊断排序号]~~diag_code$$诊断代码$$CHAR$$[诊断代码]~~");
		stringBuilder.Append("diag_name$$诊断名称$$CHAR$$[诊断名称]~~diag_dept$$诊断科室$$CHAR$$[诊断科室]~~");
		stringBuilder.Append("dise_dor_no$$诊断医生编码$$CHAR$$[诊断医生编码]~~dise_dor_name$$诊断医生姓名$$CHAR$$[诊断医生姓名]~~");
		stringBuilder.Append("diag_time$$诊断时间$$CHAR$$[诊断时间]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool DSoft_GetPersonInfo(string ReaderType, string ParaValue, Dictionary<string, string> ParaList)
	{
		string text = "东软动态库读卡DSoft_GetPersonInfo";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text3 = "";
		string text4 = "";
		stringBuilder.Clear();
		stringBuilder.Append("data$$解码出参$$CHAR$$[解码出参]~~code$$中台相应码$$CHAR$$[中台相应码]~~");
		stringBuilder.Append("message$$错误信息$$CHAR$$[错误信息]");
		text2 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldValue(text, ParaValue, text2, dictionary))
		{
			ErrorMsg = text + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (dictionary["code"].ToString().Trim() != "0")
		{
			ErrorMsg = text + "读卡失败：" + dictionary["message"].ToString();
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (dictionary["data"].ToString().Trim() == "")
		{
			ErrorMsg = text + "读卡返回空信息";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("读卡类型", ReaderType);
		ParaList.Add("行政区划代码", "");
		ParaList.Add("社会保障号码", "");
		ParaList.Add("卡号", "");
		ParaList.Add("卡识别码", "");
		ParaList.Add("姓名", "");
		ParaList.Add("卡复位信息", "");
		ParaList.Add("规范版本", "");
		ParaList.Add("发卡日期", "");
		ParaList.Add("卡有效期", "");
		ParaList.Add("终端机编号", "");
		ParaList.Add("终端设备号", "");
		ParaList.Add("输出参数", "");
		ParaList.Add("业务卡串", "");
		ParaList.Add("身份证号", "");
		ParaList.Add("证件类型", "");
		ParaList.Add("令牌", "");
		ParaList.Add("参保地区编码", "");
		ParaList.Add("电子凭证索引号", "");
		ParaList.Add("性别", "");
		ParaList.Add("出生日期", "");
		ParaList.Add("国籍", "");
		ParaList.Add("邮箱", "");
		ParaList.Add("扩展参数", "");
		ParaList.Add("人员识别号", "");
		ParaList.Add("社保卡发卡地区行政区划代码", "");
		ParaList.Add("证件号码", "");
		ParaList.Add("民族", "");
		ParaList.Add("住址", "");
		ParaList.Add("签发机关", "");
		ParaList.Add("有效期起始日期", "");
		ParaList.Add("有效期截止日期", "");
		switch (ReaderType)
		{
		case "01":
			ParaList["输出参数"] = dictionary["data"].ToString().Trim();
			NameValue.Clear();
			FieldValue.Clear();
			stringBuilder.Clear();
			stringBuilder.Append("idNo$$身份证号$$CHAR$$[身份证号]~~userName$$姓名$$CHAR$$[姓名]~~");
			stringBuilder.Append("idType$$证件类型$$CHAR$$[证件类型]~~ecToken$$令牌$$CHAR$$[令牌]~~");
			stringBuilder.Append("insuOrg$$参保地区编码$$CHAR$$[参保地区编码]~~ecIndexNo$$电子凭证索引号$$CHAR$$[电子凭证索引号]~~");
			stringBuilder.Append("gender$$性别$$CHAR$$[性别]~~birthday$$出生日期$$CHAR$$[出生日期]~~");
			stringBuilder.Append("nationality$$国籍$$CHAR$$[国籍]~~email$$邮箱$$CHAR$$[邮箱]~~");
			stringBuilder.Append("extra$$扩展参数$$CHAR$$[扩展参数]");
			text2 = stringBuilder.ToString();
			if (!JParaOutUtils.GetParaOut_FieldNameValue(text + "data解析", dictionary["data"].ToString().Trim(), text2, NameValue, FieldValue))
			{
				ErrorMsg = JParaOutUtils.ErrorMsg;
				LogHelper.WriteLog(text + "data解析", ErrorMsg);
				return false;
			}
			ParaList["行政区划代码"] = NameValue["参保地区编码"];
			ParaList["社会保障号码"] = "";
			ParaList["卡号"] = "";
			ParaList["卡识别码"] = "";
			ParaList["姓名"] = NameValue["姓名"];
			ParaList["卡复位信息"] = "";
			ParaList["规范版本"] = "";
			ParaList["发卡日期"] = "";
			ParaList["卡有效期"] = "";
			ParaList["终端机编号"] = "";
			ParaList["终端设备号"] = "";
			ParaList["输出参数"] = "";
			ParaList["业务卡串"] = "";
			ParaList["身份证号"] = NameValue["身份证号"];
			ParaList["证件类型"] = NameValue["证件类型"];
			ParaList["令牌"] = NameValue["令牌"];
			ParaList["参保地区编码"] = NameValue["参保地区编码"];
			ParaList["电子凭证索引号"] = NameValue["电子凭证索引号"];
			ParaList["性别"] = NameValue["性别"];
			ParaList["出生日期"] = NameValue["出生日期"];
			ParaList["国籍"] = NameValue["国籍"];
			ParaList["邮箱"] = NameValue["邮箱"];
			ParaList["扩展参数"] = NameValue["扩展参数"];
			ParaList["人员识别号"] = "";
			ParaList["社保卡发卡地区行政区划代码"] = NameValue["参保地区编码"];
			ParaList["证件号码"] = NameValue["身份证号"];
			ParaList["民族"] = "";
			ParaList["户籍地址"] = "";
			ParaList["签发机关"] = "";
			ParaList["有效期起始日期"] = "";
			ParaList["有效期截止日期"] = "";
			break;
		case "02":
		{
			ParaList["输出参数"] = dictionary["data"].ToString().Trim();
			NameValue.Clear();
			FieldValue.Clear();
			stringBuilder.Clear();
			stringBuilder.Append("SFZInfo$$身份证信息$$CHAR$$[身份证信息]~~BusiSFZInfo$$业务身份证信息$$CHAR$$[业务身份证信息]");
			text2 = stringBuilder.ToString();
			if (!JParaOutUtils.GetParaOut_FieldNameValue(text + "data解析", dictionary["data"].ToString().Trim(), text2, NameValue, FieldValue))
			{
				ErrorMsg = JParaOutUtils.ErrorMsg;
				LogHelper.WriteLog(text + "data解析", ErrorMsg);
				return false;
			}
			if (FieldValue["SFZInfo"].ToString().Trim() == "")
			{
				ErrorMsg = "身份证读卡返回信息空值！";
				LogHelper.WriteLog(text + "data解析", ErrorMsg);
				return false;
			}
			ParaList["业务卡串"] = FieldValue["BusiSFZInfo"].ToString().Trim();
			string[] array = FieldValue["SFZInfo"].ToString().Trim().Trim()
				.Split(new char[1] { '|' });
			if (array.Length >= 1)
			{
				ParaList["身份证号"] = array[0];
			}
			if (array.Length >= 2)
			{
				ParaList["姓名"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["性别"] = array[2];
			}
			if (array.Length >= 4)
			{
				ParaList["民族"] = array[3];
			}
			if (array.Length >= 5)
			{
				ParaList["出生日期"] = array[4];
			}
			if (array.Length >= 6)
			{
				ParaList["户籍地址"] = array[5];
			}
			if (array.Length >= 7)
			{
				ParaList["签发机构"] = array[6];
			}
			if (array.Length >= 8)
			{
				ParaList["有效期起始日期"] = array[7];
			}
			if (array.Length >= 9)
			{
				ParaList["有效期截止日期"] = array[8];
			}
			ParaList["社会保障号码"] = ParaList["身份证号"];
			ParaList["证件号码"] = ParaList["身份证号"];
			break;
		}
		case "03":
		{
			ParaList["输出参数"] = dictionary["data"].ToString().Trim();
			NameValue.Clear();
			FieldValue.Clear();
			stringBuilder.Clear();
			stringBuilder.Append("CardInfo$$卡串$$CHAR$$[卡串]~~BusiCardInfo$$业务卡串信息$$CHAR$$[业务卡串信息]");
			text2 = stringBuilder.ToString();
			if (!JParaOutUtils.GetParaOut_FieldNameValue(text + "data解析", dictionary["data"].ToString().Trim(), text2, NameValue, FieldValue))
			{
				ErrorMsg = JParaOutUtils.ErrorMsg;
				LogHelper.WriteLog(text + "data解析", ErrorMsg);
				return false;
			}
			if (FieldValue["CardInfo"].ToString().Trim() == "")
			{
				ErrorMsg = "社会保障卡读卡返回信息空值！";
				LogHelper.WriteLog(text + "data解析", ErrorMsg);
				return false;
			}
			ParaList["业务卡串"] = FieldValue["BusiCardInfo"].ToString().Trim();
			string[] array2 = FieldValue["CardInfo"].ToString().Trim().Trim()
				.Split(new char[1] { '|' });
			if (array2.Length >= 1)
			{
				ParaList["行政区划代码"] = array2[0];
			}
			if (array2.Length >= 2)
			{
				ParaList["社会保障号码"] = array2[1];
			}
			if (array2.Length >= 3)
			{
				ParaList["卡号"] = array2[2];
			}
			if (array2.Length >= 4)
			{
				ParaList["卡识别码"] = array2[3];
			}
			if (array2.Length >= 5)
			{
				ParaList["姓名"] = array2[4];
			}
			if (array2.Length >= 6)
			{
				ParaList["卡复位信息"] = array2[5];
			}
			if (array2.Length >= 7)
			{
				ParaList["规范版本"] = array2[6];
			}
			if (array2.Length >= 8)
			{
				ParaList["发卡日期"] = array2[7];
			}
			if (array2.Length >= 9)
			{
				ParaList["卡有效期"] = array2[8];
			}
			if (array2.Length >= 10)
			{
				ParaList["终端机编号"] = array2[9];
			}
			if (array2.Length >= 11)
			{
				ParaList["终端设备号"] = array2[10];
			}
			ParaList["身份证号"] = ParaList["社会保障号码"];
			ParaList["参保地区编码"] = ParaList["行政区划代码"];
			ParaList["社保卡发卡地区行政区划代码"] = ParaList["行政区划代码"];
			ParaList["人员识别号"] = ParaList["卡识别码"];
			ParaList["证件号码"] = ParaList["社会保障号码"];
			ParaList["有效期起始日期"] = ParaList["发卡日期"];
			ParaList["有效期截止日期"] = ParaList["卡有效期"];
			break;
		}
		case "04":
			ParaList["输出参数"] = dictionary["data"].ToString().Trim();
			NameValue.Clear();
			FieldValue.Clear();
			stringBuilder.Clear();
			stringBuilder.Append("si_no$$社会保障号码$$CHAR$$[社会保障号码]~~si_card_no$$人员识别号$$CHAR$$[人员识别号]~~");
			stringBuilder.Append("si_card_issue_area$$社保卡发卡地区行政区划代码$$CHAR$$[社保卡发卡地区行政区划代码]~~name$$姓名$$CHAR$$[姓名]~~");
			stringBuilder.Append("gender$$性别$$CHAR$$[性别]~~id_type$$证件类型$$CHAR$$[证件类型]~~");
			stringBuilder.Append("id_no$$证件号码$$CHAR$$[证件号码]");
			text2 = stringBuilder.ToString();
			if (!JParaOutUtils.GetParaOut_FieldNameValue(text + "data解析", dictionary["data"].ToString().Trim(), text2, NameValue, FieldValue))
			{
				ErrorMsg = JParaOutUtils.ErrorMsg;
				LogHelper.WriteLog(text + "data解析", ErrorMsg);
				return false;
			}
			ParaList["行政区划代码"] = NameValue["社保卡发卡地区行政区划代码"];
			ParaList["社会保障号码"] = NameValue["社会保障号码"];
			ParaList["卡号"] = "";
			ParaList["卡识别码"] = NameValue["人员识别号"];
			ParaList["姓名"] = NameValue["姓名"];
			ParaList["卡复位信息"] = "";
			ParaList["规范版本"] = "";
			ParaList["发卡日期"] = "";
			ParaList["卡有效期"] = "";
			ParaList["终端机编号"] = "";
			ParaList["终端设备号"] = "";
			ParaList["输出参数"] = "";
			ParaList["业务卡串"] = "";
			ParaList["身份证号"] = NameValue["证件号码"];
			ParaList["证件类型"] = NameValue["证件类型"];
			ParaList["令牌"] = "";
			ParaList["参保地区编码"] = NameValue["社保卡发卡地区行政区划代码"];
			ParaList["电子凭证索引号"] = "";
			ParaList["性别"] = NameValue["性别"];
			ParaList["出生日期"] = "";
			ParaList["国籍"] = "";
			ParaList["邮箱"] = "";
			ParaList["扩展参数"] = "";
			ParaList["人员识别号"] = NameValue["人员识别号"];
			ParaList["社保卡发卡地区行政区划代码"] = NameValue["社保卡发卡地区行政区划代码"];
			ParaList["证件号码"] = NameValue["证件号码"];
			ParaList["民族"] = "";
			ParaList["户籍地址"] = "";
			ParaList["签发机关"] = "";
			ParaList["有效期起始日期"] = "";
			ParaList["有效期截止日期"] = "";
			break;
		}
		return true;
	}

	public static bool 电子医保凭证_New(string ParaValue)
	{
		string text = "电子医保凭证_6101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息-OutData】";
		text3 = "OutData";
		text4 = "OutData";
		text6 = "基本信息";
		text5 = "userName,idNo,idType,ecToken,insuOrg,authNo,ecIndexNo,gender,birthday,nationality,email";
		text7 = "用户姓名,证件号码,证件类型,身份核验令牌,参保地行政区划,授权流水号,外部索引号,性别,出生日期,国籍,电子邮箱";
		stringBuilder.Clear();
		stringBuilder.Append("userName$$用户姓名$$CHAR$$[用户姓名]~~idNo$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("idType$$证件类型$$CHAR$$[证件类型]~~ecToken$$身份核验令牌$$CHAR$$[身份核验令牌]~~");
		stringBuilder.Append("insuOrg$$参保地行政区划$$CHAR$$[参保地行政区划]~~authNo$$授权流水号$$CHAR$$[授权流水号]~~");
		stringBuilder.Append("ecIndexNo$$外部索引号$$CHAR$$[外部索引号]~~gender$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("birthday$$出生日期$$CHAR$$[出生日期]~~nationality$$国籍$$CHAR$$[国籍]");
		stringBuilder.Append("~~email$$电子邮箱$$CHAR$$[电子邮箱]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 电子医保凭证(string ReaderType, string ParaValue, Dictionary<string, string> ParaList)
	{
		string text = "电子医保凭证";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text3 = "";
		string text4 = "";
		stringBuilder.Clear();
		stringBuilder.Append("code$$返回值代码$$CHAR$$[返回值代码]~~data$$数据域$$CHAR$$[数据域]~~");
		stringBuilder.Append("message$$提示信息$$CHAR$$[提示信息]~~orgId$$机构ID$$CHAR$$[机构ID]");
		text2 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldValue(text, ParaValue, text2, dictionary))
		{
			ErrorMsg = text + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (dictionary["code"].ToString().Trim() != "0")
		{
			ErrorMsg = text + "解析电子医保凭证失败：" + dictionary["message"].ToString();
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (dictionary["data"].ToString().Trim() == "")
		{
			ErrorMsg = text + "电子医保凭证返回空信息";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		ParaList.Clear();
		ParaList.Add("读卡类型", ReaderType);
		ParaList.Add("行政区划代码", "");
		ParaList.Add("社会保障号码", "");
		ParaList.Add("卡号", "");
		ParaList.Add("卡识别码", "");
		ParaList.Add("姓名", "");
		ParaList.Add("卡复位信息", "");
		ParaList.Add("规范版本", "");
		ParaList.Add("发卡日期", "");
		ParaList.Add("卡有效期", "");
		ParaList.Add("终端机编号", "");
		ParaList.Add("终端设备号", "");
		ParaList.Add("输出参数", "");
		ParaList.Add("业务卡串", "");
		ParaList.Add("身份证号", "");
		ParaList.Add("证件类型", "");
		ParaList.Add("令牌", "");
		ParaList.Add("参保地区编码", "");
		ParaList.Add("电子凭证索引号", "");
		ParaList.Add("性别", "");
		ParaList.Add("出生日期", "");
		ParaList.Add("国籍", "");
		ParaList.Add("邮箱", "");
		ParaList.Add("扩展参数", "");
		ParaList.Add("人员识别号", "");
		ParaList.Add("社保卡发卡地区行政区划代码", "");
		ParaList.Add("证件号码", "");
		ParaList.Add("民族", "");
		ParaList.Add("住址", "");
		ParaList.Add("签发机关", "");
		ParaList.Add("有效期起始日期", "");
		ParaList.Add("有效期截止日期", "");
		ParaList["输出参数"] = dictionary["data"].ToString().Trim();
		NameValue.Clear();
		FieldValue.Clear();
		stringBuilder.Clear();
		stringBuilder.Append("idNo$$参保人身份证$$CHAR$$[参保人身份证]~~idType$$证件类型$$CHAR$$[证件类型]~~");
		stringBuilder.Append("userName$$参保人姓名$$CHAR$$[参保人姓名]~~ecToken$$令牌$$CHAR$$[令牌]~~");
		stringBuilder.Append("insuOrg$$参保地区编码$$CHAR$$[参保地区编码]~~ecIndexNo$$电子凭证索引号$$CHAR$$[电子凭证索引号]~~");
		stringBuilder.Append("gender$$性别$$CHAR$$[性别]~~birthday$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("nationality$$国籍$$CHAR$$[国籍]~~email$$电子邮箱$$CHAR$$[电子邮箱]");
		text2 = stringBuilder.ToString();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(text + "data解析", dictionary["data"].ToString().Trim(), text2, NameValue, FieldValue))
		{
			ErrorMsg = JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(text + "data解析", ErrorMsg);
			return false;
		}
		ParaList["行政区划代码"] = NameValue["参保地区编码"];
		ParaList["社会保障号码"] = "";
		ParaList["卡号"] = "";
		ParaList["卡识别码"] = "";
		ParaList["姓名"] = NameValue["参保人姓名"];
		ParaList["卡复位信息"] = "";
		ParaList["规范版本"] = "";
		ParaList["发卡日期"] = "";
		ParaList["卡有效期"] = "";
		ParaList["终端机编号"] = "";
		ParaList["终端设备号"] = "";
		ParaList["输出参数"] = "";
		ParaList["业务卡串"] = "";
		ParaList["身份证号"] = NameValue["参保人身份证"];
		ParaList["证件类型"] = NameValue["证件类型"];
		ParaList["令牌"] = NameValue["令牌"];
		ParaList["参保地区编码"] = NameValue["参保地区编码"];
		ParaList["电子凭证索引号"] = NameValue["电子凭证索引号"];
		ParaList["性别"] = NameValue["性别"];
		ParaList["出生日期"] = NameValue["出生日期"];
		ParaList["国籍"] = NameValue["国籍"];
		ParaList["邮箱"] = NameValue["电子邮箱"];
		ParaList["扩展参数"] = "";
		ParaList["人员识别号"] = "";
		ParaList["社保卡发卡地区行政区划代码"] = NameValue["参保地区编码"];
		ParaList["证件号码"] = NameValue["参保人身份证"];
		ParaList["民族"] = "";
		ParaList["户籍地址"] = "";
		ParaList["签发机关"] = "";
		ParaList["有效期起始日期"] = "";
		ParaList["有效期截止日期"] = "";
		return true;
	}

	public static bool 广州_签到_9001(string ParaValue, ref string sign_time, string 省份代码, ref string sign_no)
	{
		string text = "广东市_签到_9001";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		string NodeValue = "";
		if (省份代码 == "4407")
		{
			GetNodeValueByName(text + "节点result", FieldValue["output"], "signinoutb", ref NodeValue);
		}
		else
		{
			GetNodeValueByName(text + "节点result", FieldValue["output"], "result", ref NodeValue);
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息result空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		GetNodeValueByName(text + "节点sign_time  ", NodeValue, "sign_time", ref sign_time);
		GetNodeValueByName(text + "节点sign_no  ", NodeValue, "sign_no", ref sign_no);
		if (sign_no.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息sign_no空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool RX_GetParaOutValue(string FOprName, string ParaValue)
	{
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("infcode$$返回码$$CHAR$$[返回码]~~warn_msg$$返回信息$$CHAR$$[返回信息]~~");
		stringBuilder.Append("cainfo$$错误返回值$$CHAR$$[错误返回值]~~err_msg$$错误信息$$CHAR$$[错误信息]~~");
		stringBuilder.Append("refmsg_time$$调用日期$$CHAR$$[调用日期]~~signType$$签名方式$$CHAR$$[签名方式]~~");
		stringBuilder.Append("respond_time$$回应日期$$CHAR$$[回应日期]~~inf_refmsgid$$信息ID$$CHAR$$[信息ID]");
		text = stringBuilder.ToString();
		NameValue.Clear();
		FieldValue.Clear();
		if (!JParaOutUtils.GetParaOut_FieldNameValue(FOprName, ParaValue, text, NameValue, FieldValue))
		{
			ErrorMsg = FOprName + "解析返回失败：" + JParaOutUtils.ErrorMsg;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		LogHelper.WriteLog(FOprName + "返回Key", AccesserHelperUtils.ConvertDictionaryToString(FieldValue));
		LogHelper.WriteLog(FOprName + "返回Value", AccesserHelperUtils.ConvertDictionaryToString(NameValue));
		if (!FieldValue.ContainsKey("infcode"))
		{
			ErrorMsg = FOprName + "接口返回信息不包含节点：infcode,返回数据异常:" + ParaValue;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		if (FieldValue["infcode"].ToString().Trim() != "0")
		{
			if (FieldValue.ContainsKey("err_msg"))
			{
				ErrorMsg = FOprName + "接口返回交易状态【infcode：" + FieldValue["infcode"] + "】,交易失败：" + FieldValue["err_msg"];
				LogHelper.WriteLog(FOprName, ErrorMsg);
				return false;
			}
			ErrorMsg = FOprName + "接口返回交易状态【infcode：" + FieldValue["infcode"] + "】,交易不成功！";
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool 获取人员详细信息_1160(string ParaValue)
	{
		string text = "获取人员详细信息_1160";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息-spinfo】";
		text3 = "spinfo";
		text4 = "spinfo";
		text6 = "基本信息";
		text5 = "psn_trt_no,psn_med_trt_type,psn_med_trt_type_name,dise_no,dise_name,begntime,endtime";
		text7 = "个人待遇申请号,个人待遇申请号类型,个人待遇申请号类型名称,病种编码,病种名称,开始时间,结束时间";
		stringBuilder.Clear();
		stringBuilder.Append("psn_trt_no$$个人待遇申请号$$CHAR$$[个人待遇申请号]~~psn_med_trt_type$$个人待遇申请号类型$$CHAR$$[个人待遇申请号类型]~~");
		stringBuilder.Append("psn_med_trt_type_name$$个人待遇申请号类型名称$$CHAR$$[个人待遇申请号类型名称]~~dise_no$$病种编码$$CHAR$$[病种编码]~~");
		stringBuilder.Append("dise_name$$病种名称$$CHAR$$[病种名称]~~begntime$$开始时间$$CHAR$$[开始时间]~~");
		stringBuilder.Append("endtime$$结束时间$$CHAR$$[结束时间]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["data"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方线下流转授权_CFYYJG101(string ParaValue)
	{
		string text = "电子处方线下流转授权_CFYYJG101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text9 = "【基本信息-output】";
		text3 = "output";
		text7 = "基本信息";
		text6 = "auth_rxno,epc_token,expires_in,prsc_fixmedins_code,prsc_fixmedins_name,prsc_time,dept_name,dise_codg,dise_name,vali_end_time";
		text8 = "医保处方授权编号,电子处方访问令牌,令牌过期时间,定点医药机构编码,定点医药机构名称,开方时间,科室名称,病种编码,病种名称,处方有效截止时间";
		if (!RX_GetNameValueRecord(text + text9, text3, text6, text8, text7, ParaValue, "Json数组"))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方二维码解码_CFYYJG102(string ParaValue)
	{
		string text = "电子处方二维码解码_CFYYJG102";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息-rx_auth_result】";
		text3 = "rx_auth_result";
		text4 = "rx_auth_result";
		text6 = "基本信息";
		text5 = "auth_rxno,epc_token,expires_in";
		text7 = "医保处方授权编号,电子处方访问令牌,令牌过期时间";
		stringBuilder.Clear();
		stringBuilder.Append("auth_rxno$$医保处方授权编号$$CHAR$$[医保处方授权编号]~~epc_token$$电子处方访问令牌$$CHAR$$[电子处方访问令牌]~~");
		stringBuilder.Append("expires_in$$令牌过期时间$$CHAR$$[令牌过期时间]");
		text2 = stringBuilder.ToString();
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方线上流转令牌获取_CFYYJG103(string ParaValue)
	{
		string fOprName = "电子处方线上流转令牌获取_CFYYJG103";
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(fOprName, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		JObject val = JObject.Parse(ParaValue);
		string text9 = ((object)val["output"]).ToString();
		JObject val2 = JObject.Parse(text9);
		DataTable dataTable = new DataTable("Datas");
		DataColumn dataColumn = null;
		dataColumn = dataTable.Columns.Add("医保处方授权编号", Type.GetType("System.String"));
		dataColumn = dataTable.Columns.Add("电子处方访问令牌", Type.GetType("System.String"));
		dataColumn = dataTable.Columns.Add("令牌过期时间", Type.GetType("System.String"));
		DataRow dataRow = dataTable.NewRow();
		dataRow["医保处方授权编号"] = val2["auth_rxno"];
		dataRow["电子处方访问令牌"] = val2["epc_token"];
		dataRow["令牌过期时间"] = val2["expires_in"];
		dataTable.Rows.Add(dataRow);
		NameRecord.Tables.Add(dataTable);
		return true;
	}

	public static bool 电子处方下载_CFYYJG104(string ParaValue)
	{
		string text = "电子处方下载_CFYYJG104";
		StringBuilder stringBuilder = new StringBuilder();
		JObject val = JObject.Parse(ParaValue);
		string paraValue = ((object)val["output"]).ToString();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text6 = "【处方信息-output】";
		text2 = "output";
		text4 = "处方信息";
		stringBuilder.Clear();
		stringBuilder.AppendLine("hi_rxno,rx_trace_code,fixmedins_code,fixmedins_name,prsc_time,prsc_dept_name,vali_end_time,rx_type_code,");
		stringBuilder.AppendLine("rx_type_name,rx_stas_codg,rx_stas_name,long_rx_flag,rx_file,file_suffix");
		text3 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医保处方编号,处方追溯码,定点医疗机构编号,定点医疗机构名称,开方时间,开方科室名称,有效截止时间,处方类别代码,");
		stringBuilder.Append("处方类别名称,医保处方状态编码,医保处方状态名称,长期处方标志,处方原件,处方文件后缀");
		text5 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text6, text2, text3, text5, text4, ParaValue, "Json对象"))
		{
			return false;
		}
		text6 = "【处方明细信息-rx_detl_list】";
		text2 = "rx_detl_list";
		text4 = "处方明细";
		stringBuilder.Clear();
		stringBuilder.Append("med_list_codg,fixmedins_hilist_id,hosp_prep_flag,rx_item_type_code,rx_item_type_name,tcmdrug_type_name,tcmdrug_type_code,tcmherb_foote,");
		stringBuilder.Append("medn_type_code,medn_type_name,main_medc_flag,urgt_flag,bas_medn_flag,imp_drug_flag,drug_prodname,drug_genname,");
		stringBuilder.Append("drug_dosform,drug_spec,prdr_name,medc_way_codg,medc_way_dscr,medc_begntime,medc_endtime,medc_days,");
		stringBuilder.Append("drug_cnt,drug_dosunt,sin_doscnt,sin_dosunt,used_frqu_codg,used_frqu_name,drug_totlcnt,drug_totlcnt_emp,");
		stringBuilder.Append("hosp_appr_flag");
		text3 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医疗目录编码,定点医药机构目录编号,医疗机构制剂标志,处方项目分类代码,处方项目分类名称,中药类别名称,中药类别代码,草药脚注,");
		stringBuilder.Append("药物类型代码,药物类型,主要用药标志,加急标志,基本药物标志,是否进口药品,药品商品名,药品通用名,");
		stringBuilder.Append("药品剂型,药品规格,生厂厂家,用药途径代码,用药途径描述,用药开始时间,用药结束时间,用药天数,");
		stringBuilder.Append("药品发药数量,药品发药单位,单次用量,单次剂量单位,使用频次编码,使用频次名称,用药总量,用药总量单位,");
		stringBuilder.Append("医院审批标志");
		text5 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text6, text2, text3, text5, text4, paraValue, "Json数组"))
		{
			return false;
		}
		text6 = "【处方门诊信息-rx_otpinfo】";
		text2 = "rx_otpinfo";
		text4 = "处方门诊";
		stringBuilder.Clear();
		stringBuilder.Append("med_type,otp_ipt_flag,patn_name,patn_age,gend,nwb_flag,nwb_age,suck_prd_flag,");
		stringBuilder.Append("algs_his,maindiag_code,maindiag_name,dise_codg,dise_name,dise_cond_dscr");
		text3 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("医疗类别,门诊住院标志,姓名,年龄,性别,新生儿标志,新生儿日,哺乳期标志,");
		stringBuilder.Append("过敏史,主诊断代码,主诊断名称,病种编码,病种名称,疾病病情描述");
		text5 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text6, text2, text3, text5, text4, paraValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方信息核验_CFYYJG105(string ParaValue)
	{
		string text = "电子处方信息核验_CFYYJG105";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【处方核验-output】";
		text4 = "output";
		text6 = "处方核验";
		text5 = "rx_sign_verify_sn,sign_cert_sn,sign_cert_dn";
		text7 = "处方签名验签流水号,签名机构证书SN,签名机构证书DN";
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 电子处方药师审方信息上传_CFYYJG106(string ParaValue)
	{
		string text = "电子处方药师审方信息上传_CFYYJG106";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【药师审核-output】";
		text4 = "output";
		text6 = "药师审核";
		text5 = "rx_chk_biz_sn";
		text7 = "处方审核业务流水号";
		stringBuilder.Clear();
		stringBuilder.Append("rx_chk_biz_sn$$处方审核业务流水号$$CHAR$$[处方审核业务流水号]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 药品销售出库明细上传_CFYYJG107(string ParaValue)
	{
		string text = "药品销售出库明细上传_CFYYJG107";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【销售出库-output】";
		text4 = "output";
		text6 = "销售出库";
		text5 = "flag";
		text7 = "成功标志";
		stringBuilder.Clear();
		stringBuilder.Append("flag$$成功标志$$CHAR$$[成功标志]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 药品销售出库明细撤销_CFYYJG108(string ParaValue)
	{
		string text = "药品销售出库明细撤销_CFYYJG108";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【销售撤销-output】";
		text4 = "output";
		text6 = "销售撤销";
		text5 = "flag";
		text7 = "成功标志";
		stringBuilder.Clear();
		stringBuilder.Append("flag$$成功标志$$CHAR$$[成功标志]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 药品配送信息同步_CFYYJG109(string ParaValue)
	{
		string text = "药品配送信息同步_CFYYJG109";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【配送同步-output】";
		text4 = "output";
		text6 = "配送同步";
		text5 = "flag";
		text7 = "成功标志";
		stringBuilder.Clear();
		stringBuilder.Append("flag$$成功标志$$CHAR$$[成功标志]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 药品配送签收确认_CFYYJG110(string ParaValue)
	{
		string text = "药品配送签收确认_CFYYJG110";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【配送确认-output】";
		text4 = "output";
		text6 = "配送确认";
		text5 = "flag";
		text7 = "成功标志";
		stringBuilder.Clear();
		stringBuilder.Append("flag$$成功标志$$CHAR$$[成功标志]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 获取电子处方访问令牌_CFYYJG111(string ParaValue)
	{
		string text = "获取电子处方访问令牌_CFYYJG111";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【获取电子处方访问令牌_CFYYJG111】";
		text4 = "output";
		text6 = "获取电子处方访问令牌";
		text5 = "ec_token,expires_in";
		text7 = "电子处方访问令牌,令牌过期时间";
		stringBuilder.Clear();
		stringBuilder.Append("ec_token$$电子处方访问令牌$$CHAR$$[电子处方访问令牌]~~expires_in$$令牌过期时间$$CHAR$$[令牌过期时间]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 药品追溯码四码对照信息查询_ZSMCJ003(string ParaValue)
	{
		string text = "药品追溯码四码对照信息查询_ZSMCJ003";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		JObject val = JObject.Parse(ParaValue);
		string text3 = ((object)val["output"]).ToString();
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!RX_GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【药品追溯码四码对照信息查询_ZSMCJ003】";
		text4 = "output";
		text6 = "追溯码查询";
		text5 = "ec_token,expires_in";
		text7 = "电子处方访问令牌,令牌过期时间";
		stringBuilder.Clear();
		stringBuilder.Append("ec_token$$电子处方访问令牌$$CHAR$$[电子处方访问令牌]~~expires_in$$令牌过期时间$$CHAR$$[令牌过期时间]");
		text2 = stringBuilder.ToString();
		if (!RX_GetNameValueRecord(text + text8, text4, text5, text7, text6, ParaValue, "Json对象"))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_签到_9001(string ParaValue, ref string sign_time, ref string sign_no)
	{
		string text = "职工双通道_签到_9001";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		string NodeValue = "";
		GetNodeValueByName(text + "节点result", FieldValue["output"], "result", ref NodeValue);
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息signoutoutb空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		GetNodeValueByName(text + "节点sign_time  ", NodeValue, "sign_time", ref sign_time);
		GetNodeValueByName(text + "节点sign_no  ", NodeValue, "sign_no", ref sign_no);
		if (sign_no.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息sign_no空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool 职工双通道_签退_9002(string ParaValue, ref string sign_time)
	{
		string text = "药店结算_签退_9002";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		string NodeValue = "";
		GetNodeValueByName(text + "节点result", FieldValue["output"], "signoutoutb", ref NodeValue);
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息signoutoutb空值，签退失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		GetNodeValueByName(text + "节点sign_time  ", NodeValue, "sign_time", ref sign_time);
		return true;
	}

	public static bool 职工双通道_广东省签到_9001(string ParaValue, ref string sign_time, ref string sign_no)
	{
		string text = "职工双通道_广东省签到_9001";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		string NodeValue = "";
		GetNodeValueByName(text + "节点signinoutb", FieldValue["output"], "signinoutb", ref NodeValue);
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息signoutoutb空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		GetNodeValueByName(text + "节点sign_time  ", NodeValue, "sign_time", ref sign_time);
		GetNodeValueByName(text + "节点sign_no  ", NodeValue, "sign_no", ref sign_no);
		if (sign_no.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回签到信息sign_no空值，签到失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		return true;
	}

	public static bool 职工双通道_人员信息获取_1101(string ParaValue)
	{
		string text = "职工双通道_人员信息获取_1101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text9 = "【基本信息-baseinfo】";
		text3 = "baseinfo";
		text7 = "基本信息";
		text6 = "psn_no,psn_cert_type,certno,psn_name,gend,naty,brdy,age";
		text8 = "人员编号,人员证件类型,证件号码,人员姓名,性别,民族,出生日期,年龄";
		if (!RX_GetNameValueRecord(text + text9, text3, text6, text8, text7, FieldValue["output"], "Json对象"))
		{
			return false;
		}
		text9 = "【参保信息-insuinfo】";
		text3 = "insuinfo";
		text7 = "参保信息";
		text6 = "balc,insutype,psn_type,cvlserv_flag,insuplc_admdvs,emp_name";
		text8 = "余额,险种类型,人员类别,人员参保状态,参保地医保区划,单位名称";
		if (!RX_GetNameValueRecord(text + text9, text3, text6, text8, text7, FieldValue["output"], "Json数组"))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_药店预结算_2101(string ParaValue, string ProCode)
	{
		string text = "职工双通道_药店预结算_2101";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,psn_no,psn_name,psn_cert_type,certno,gend,naty,brdy,");
		stringBuilder.Append("age,insutype,psn_type,cvlserv_flag,setl_time,mdtrt_cert_type,med_type,medfee_sumamt,");
		stringBuilder.Append("fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,");
		stringBuilder.Append("hifes_pay,hifmi_pay,hifob_pay,maf_pay,oth_pay,fund_pay_sumamt,psn_part_amt,acct_pay,");
		stringBuilder.Append("psn_cash_pay,balc,acct_mulaid_pay,medins_setl_id,clr_optins,clr_way,clr_type");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,人员编号,人员姓名,人员证件类型,证件号码,性别,民族,出生日期,");
		stringBuilder.Append("年龄,险种类型,人员类别,公务员标志,结算时间,就诊凭证类型,医疗类别,医疗费总额,");
		stringBuilder.Append("全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,");
		stringBuilder.Append("企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,");
		stringBuilder.Append("个人现金支出,余额,个人账户共济支付金额,医药机构结算ID,清算经办机构,清算方式,清算类别");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~gend$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("naty$$民族$$CHAR$$[民族]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("age$$年龄$$CHAR$$[年龄]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("psn_type$$人员类别$$CHAR$$[人员类别]~~cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_selfpay$$超限价自费费用$$DECIMAL$$[超限价自费费用]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("act_pay_dedc$$实际支付起付线$$DECIMAL$$[实际支付起付线]~~hifp_pay$$基本医疗保险统筹基金支出$$DECIMAL$$[基本医疗保险统筹基金支出]~~");
		stringBuilder.Append("pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$DECIMAL$$[基本医疗保险统筹基金支付比例]~~cvlserv_pay$$公务员医疗补助资金支出$$DECIMAL$$[公务员医疗补助资金支出]~~");
		stringBuilder.Append("hifes_pay$$企业补充医疗保险基金支出$$DECIMAL$$[企业补充医疗保险基金支出]~~hifmi_pay$$居民大病保险资金支出$$DECIMAL$$[居民大病保险资金支出]~~");
		stringBuilder.Append("hifob_pay$$职工大额医疗费用补助基金支出$$DECIMAL$$[职工大额医疗费用补助基金支出]~~maf_pay$$医疗救助基金支出$$DECIMAL$$[医疗救助基金支出]~~");
		stringBuilder.Append("oth_pay$$其他支出$$DECIMAL$$[其他支出]~~fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~");
		stringBuilder.Append("psn_part_amt$$个人负担总金额$$DECIMAL$$[个人负担总金额]~~acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~");
		stringBuilder.Append("psn_cash_pay$$个人现金支出$$DECIMAL$$[个人现金支出]~~balc$$余额$$DECIMAL$$[余额]~~");
		stringBuilder.Append("acct_mulaid_pay$$个人账户共济支付金额$$DECIMAL$$[个人账户共济支付金额]~~medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]~~");
		stringBuilder.Append("clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~clr_way$$清算方式$$CHAR$$[清算方式]~~");
		stringBuilder.Append("clr_type$$清算类别$$CHAR$$[清算类别]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【结算基金分项信息-setldetail】";
		text3 = "setldetail";
		text4 = "setldetail";
		text6 = "基金分项";
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,setl_proc_info");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("基金支付类型,符合政策范围金额,本次可支付限额金额,基金支付金额,基金支付类型名称,结算过程信息");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("crt_payb_lmt_amt$$本次可支付限额金额$$DECIMAL$$[本次可支付限额金额]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]~~");
		stringBuilder.Append("fund_pay_type_name$$基金支付类型名称$$CHAR$$[基金支付类型名称]~~setl_proc_info$$结算过程信息$$CHAR$$[结算过程信息]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		text8 = "【明细分割信息-detlcutinfo】";
		text3 = "detlcutinfo";
		text4 = "detlcutinfo";
		text6 = "明细信息";
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn,det_item_fee_sumamt,cnt,pric,pric_uplmt_amt,selfpay_prop,fulamt_ownpay_amt,overlmt_amt,");
		stringBuilder.Append("preselfpay_amt,inscp_scp_amt,chrgitm_lv,med_chrgitm_type,bas_medn_flag,hi_nego_drug_flag,chld_medc_flag,list_sp_item_flag,");
		stringBuilder.Append("drt_reim_flag,memo");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("费用明细流水号,明细项目费用总额,数量,单价,定价上限金额,自付比例,全自费金额,超限价金额,");
		stringBuilder.Append("先行自付金额,符合政策范围金额,收费项目等级,医疗收费项目类别,基本药物标志,医保谈判药品标志,儿童用药标志,目录特项标志,");
		stringBuilder.Append("直报标志,备注");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~");
		stringBuilder.Append("cnt$$数量$$DECIMAL$$[数量]~~pric$$单价$$DECIMAL$$[单价]~~");
		stringBuilder.Append("pric_uplmt_amt$$定价上限金额$$DECIMAL$$[定价上限金额]~~selfpay_prop$$自付比例$$DECIMAL$$[自付比例]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_amt$$超限价金额$$DECIMAL$$[超限价金额]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~");
		stringBuilder.Append("bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~hi_nego_drug_flag$$医保谈判药品标志$$CHAR$$[医保谈判药品标志]~~");
		stringBuilder.Append("chld_medc_flag$$儿童用药标志$$CHAR$$[儿童用药标志]~~list_sp_item_flag$$目录特项标志$$CHAR$$[目录特项标志]~~");
		stringBuilder.Append("drt_reim_flag$$直报标志$$CHAR$$[直报标志]~~memo$$备注$$CHAR$$[备注]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			text8 = "【明细分割信息-detlCutInfo】";
			text3 = "detlCutInfo";
			text4 = "detlCutInfo";
			if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
			{
				return false;
			}
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			NameRecord.Tables.Add("明细信息");
		}
		else if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_药店结算_2102(string ParaValue, string ProCode)
	{
		string text = "药店结算_药店结算_2102";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("setl_id,mdtrt_id,psn_no,psn_name,psn_cert_type,certno,gend,naty,brdy,");
		stringBuilder.Append("age,insutype,psn_type,cvlserv_flag,setl_time,mdtrt_cert_type,med_type,medfee_sumamt,");
		stringBuilder.Append("fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,");
		stringBuilder.Append("hifes_pay,hifmi_pay,hifob_pay,maf_pay,oth_pay,fund_pay_sumamt,psn_part_am,acct_pay,");
		stringBuilder.Append("psn_cash_pay,balc,acct_mulaid_pay,medins_setl_id,clr_optins,clr_way,clr_type");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("结算ID,就诊ID,人员编号,人员姓名,人员证件类型,证件号码,性别,民族,出生日期,");
		stringBuilder.Append("年龄,险种类型,人员类别,公务员标志,结算时间,就诊凭证类型,医疗类别,医疗费总额,");
		stringBuilder.Append("全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,");
		stringBuilder.Append("企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,");
		stringBuilder.Append("个人现金支出,余额,个人账户共济支付金额,医药机构结算ID,清算经办机构,清算方式,清算类别");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("setl_id$$结算ID$$CHAR$$[结算ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~psn_no$$人员编号$$CHAR$$[人员编号]~~");
		stringBuilder.Append("psn_name$$人员姓名$$CHAR$$[人员姓名]~~psn_cert_type$$人员证件类型$$CHAR$$[人员证件类型]~~");
		stringBuilder.Append("certno$$证件号码$$CHAR$$[证件号码]~~gend$$性别$$CHAR$$[性别]~~");
		stringBuilder.Append("naty$$民族$$CHAR$$[民族]~~brdy$$出生日期$$CHAR$$[出生日期]~~");
		stringBuilder.Append("age$$年龄$$CHAR$$[年龄]~~insutype$$险种类型$$CHAR$$[险种类型]~~");
		stringBuilder.Append("psn_type$$人员类别$$CHAR$$[人员类别]~~cvlserv_flag$$公务员标志$$CHAR$$[公务员标志]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~mdtrt_cert_type$$就诊凭证类型$$CHAR$$[就诊凭证类型]~~");
		stringBuilder.Append("med_type$$医疗类别$$CHAR$$[医疗类别]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_selfpay$$超限价自费费用$$DECIMAL$$[超限价自费费用]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("act_pay_dedc$$实际支付起付线$$DECIMAL$$[实际支付起付线]~~hifp_pay$$基本医疗保险统筹基金支出$$DECIMAL$$[基本医疗保险统筹基金支出]~~");
		stringBuilder.Append("pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$DECIMAL$$[基本医疗保险统筹基金支付比例]~~cvlserv_pay$$公务员医疗补助资金支出$$DECIMAL$$[公务员医疗补助资金支出]~~");
		stringBuilder.Append("hifes_pay$$企业补充医疗保险基金支出$$DECIMAL$$[企业补充医疗保险基金支出]~~hifmi_pay$$居民大病保险资金支出$$DECIMAL$$[居民大病保险资金支出]~~");
		stringBuilder.Append("hifob_pay$$职工大额医疗费用补助基金支出$$DECIMAL$$[职工大额医疗费用补助基金支出]~~maf_pay$$医疗救助基金支出$$DECIMAL$$[医疗救助基金支出]~~");
		stringBuilder.Append("oth_pay$$其他支出$$DECIMAL$$[其他支出]~~fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~");
		stringBuilder.Append("psn_part_amt$$个人负担总金额$$DECIMAL$$[个人负担总金额]~~acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~");
		stringBuilder.Append("psn_cash_pay$$个人现金支出$$DECIMAL$$[个人现金支出]~~balc$$余额$$DECIMAL$$[余额]~~");
		stringBuilder.Append("acct_mulaid_pay$$个人账户共济支付金额$$DECIMAL$$[个人账户共济支付金额]~~medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]~~");
		stringBuilder.Append("clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~clr_way$$清算方式$$CHAR$$[清算方式]~~");
		stringBuilder.Append("clr_type$$清算类别$$CHAR$$[清算类别]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【结算基金分项信息-setldetail】";
		text3 = "setldetail";
		text4 = "setldetail";
		text6 = "基金分项";
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,setl_proc_info");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("基金支付类型,符合政策范围金额,本次可支付限额金额,基金支付金额,基金支付类型名称,结算过程信息");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("crt_payb_lmt_amt$$本次可支付限额金额$$DECIMAL$$[本次可支付限额金额]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]~~");
		stringBuilder.Append("fund_pay_type_name$$基金支付类型名称$$CHAR$$[基金支付类型名称]~~setl_proc_info$$结算过程信息$$CHAR$$[结算过程信息]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		text8 = "【明细分割信息-detlcutinfo】";
		text3 = "detlcutinfo";
		text4 = "detlcutinfo";
		text6 = "明细信息";
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn,det_item_fee_sumamt,cnt,pric,pric_uplmt_amt,selfpay_prop,fulamt_ownpay_amt,overlmt_amt,");
		stringBuilder.Append("preselfpay_amt,inscp_scp_amt,chrgitm_lv,med_chrgitm_type,bas_medn_flag,hi_nego_drug_flag,chld_medc_flag,list_sp_item_flag,");
		stringBuilder.Append("drt_reim_flag,memo");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("费用明细流水号,明细项目费用总额,数量,单价,定价上限金额,自付比例,全自费金额,超限价金额,");
		stringBuilder.Append("先行自付金额,符合政策范围金额,收费项目等级,医疗收费项目类别,基本药物标志,医保谈判药品标志,儿童用药标志,目录特项标志,");
		stringBuilder.Append("直报标志,备注");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("feedetl_sn$$费用明细流水号$$CHAR$$[费用明细流水号]~~det_item_fee_sumamt$$明细项目费用总额$$DECIMAL$$[明细项目费用总额]~~");
		stringBuilder.Append("cnt$$数量$$DECIMAL$$[数量]~~pric$$单价$$DECIMAL$$[单价]~~");
		stringBuilder.Append("pric_uplmt_amt$$定价上限金额$$DECIMAL$$[定价上限金额]~~selfpay_prop$$自付比例$$DECIMAL$$[自付比例]~~");
		stringBuilder.Append("fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~overlmt_amt$$超限价金额$$DECIMAL$$[超限价金额]~~");
		stringBuilder.Append("preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("chrgitm_lv$$收费项目等级$$CHAR$$[收费项目等级]~~med_chrgitm_type$$医疗收费项目类别$$CHAR$$[医疗收费项目类别]~~");
		stringBuilder.Append("bas_medn_flag$$基本药物标志$$CHAR$$[基本药物标志]~~hi_nego_drug_flag$$医保谈判药品标志$$CHAR$$[医保谈判药品标志]~~");
		stringBuilder.Append("chld_medc_flag$$儿童用药标志$$CHAR$$[儿童用药标志]~~list_sp_item_flag$$目录特项标志$$CHAR$$[目录特项标志]~~");
		stringBuilder.Append("drt_reim_flag$$直报标志$$CHAR$$[直报标志]~~memo$$备注$$CHAR$$[备注]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			text8 = "【明细分割信息-detlCutInfo】";
			text3 = "detlCutInfo";
			text4 = "detlCutInfo";
			if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
			{
				return false;
			}
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			NameRecord.Tables.Add("明细信息");
		}
		else if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 职工双通道_药店结算撤销_2103(string ParaValue)
	{
		string text = "药店结算_药店结算撤销_2103";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【结算信息-setlinfo】";
		text3 = "setlinfo";
		text4 = "setlinfo";
		text6 = "结算信息";
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id,setl_id,clr_optins,medfee_sumamt,setl_time,fulamt_ownpay_amt,overlmt_selfpay,preselfpay_amt,");
		stringBuilder.Append("inscp_scp_amt,act_pay_dedc,hifp_pay,pool_prop_selfpay,cvlserv_pay,hifes_pay,hifmi_pay,hifob_pay,");
		stringBuilder.Append("maf_pay,oth_pay,fund_pay_sumamt,psn_pay,acct_pay,cash_payamt,balc,acct_mulaid_pay,medins_setl_id");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("就诊ID,结算ID,清算经办机构,医疗费总额,结算时间,全自费金额,超限价自费费用,先行自付金额,");
		stringBuilder.Append("符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,");
		stringBuilder.Append("医疗救助基金支出,其他支出,基金支付总额,个人支付金额,个人账户支出,现金支付金额,余额,个人账户共济支付金额,医药机构结算ID");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~setl_id$$结算ID$$CHAR$$[结算ID]~~");
		stringBuilder.Append("clr_optins$$清算经办机构$$CHAR$$[清算经办机构]~~medfee_sumamt$$医疗费总额$$DECIMAL$$[医疗费总额]~~");
		stringBuilder.Append("setl_time$$结算时间$$CHAR$$[结算时间]~~fulamt_ownpay_amt$$全自费金额$$DECIMAL$$[全自费金额]~~");
		stringBuilder.Append("overlmt_selfpay$$超限价自费费用$$DECIMAL$$[超限价自费费用]~~preselfpay_amt$$先行自付金额$$DECIMAL$$[先行自付金额]~~");
		stringBuilder.Append("inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~act_pay_dedc$$实际支付起付线$$DECIMAL$$[实际支付起付线]~~");
		stringBuilder.Append("hifp_pay$$基本医疗保险统筹基金支出$$DECIMAL$$[基本医疗保险统筹基金支出]~~pool_prop_selfpay$$基本医疗保险统筹基金支付比例$$DECIMAL$$[基本医疗保险统筹基金支付比例]~~");
		stringBuilder.Append("cvlserv_pay$$公务员医疗补助资金支出$$DECIMAL$$[公务员医疗补助资金支出]~~hifes_pay$$企业补充医疗保险基金支出$$DECIMAL$$[企业补充医疗保险基金支出]~~");
		stringBuilder.Append("hifmi_pay$$居民大病保险资金支出$$DECIMAL$$[居民大病保险资金支出]~~hifob_pay$$职工大额医疗费用补助基金支出$$DECIMAL$$[职工大额医疗费用补助基金支出]~~");
		stringBuilder.Append("maf_pay$$医疗救助基金支出$$DECIMAL$$[医疗救助基金支出]~~oth_pay$$其他支出$$DECIMAL$$[其他支出]~~");
		stringBuilder.Append("fund_pay_sumamt$$基金支付总额$$DECIMAL$$[基金支付总额]~~psn_pay$$个人支付金额$$DECIMAL$$[个人支付金额]~~");
		stringBuilder.Append("acct_pay$$个人账户支出$$DECIMAL$$[个人账户支出]~~cash_payamt$$现金支付金额$$DECIMAL$$[现金支付金额]~~");
		stringBuilder.Append("balc$$余额$$DECIMAL$$[余额]~~acct_mulaid_pay$$个人账户共济支付金额$$DECIMAL$$[个人账户共济支付金额]~~");
		stringBuilder.Append("medins_setl_id$$医药机构结算ID$$CHAR$$[医药机构结算ID]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: false))
		{
			return false;
		}
		text8 = "【结算基金分项信息-setldetail】";
		text3 = "setldetail";
		text4 = "setldetail";
		text6 = "基金分项";
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type,inscp_scp_amt,crt_payb_lmt_amt,fund_payamt,fund_pay_type_name,setl_proc_info");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("基金支付类型,符合政策范围金额,本次可支付限额金额,基金支付金额,基金支付类型名称,结算过程信息");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("fund_pay_type$$基金支付类型$$CHAR$$[基金支付类型]~~inscp_scp_amt$$符合政策范围金额$$DECIMAL$$[符合政策范围金额]~~");
		stringBuilder.Append("crt_payb_lmt_amt$$本次可支付限额金额$$DECIMAL$$[本次可支付限额金额]~~fund_payamt$$基金支付金额$$DECIMAL$$[基金支付金额]~~");
		stringBuilder.Append("fund_pay_type_name$$基金支付类型名称$$CHAR$$[基金支付类型名称]~~setl_proc_info$$结算过程信息$$CHAR$$[结算过程信息]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	private static bool RX_GetNameValueRecord(string FOprName, string NodeName, string ValueColumns, string NameColumns, string TableName, string ParaValue, string JosnType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		FOprName = FOprName + "节点【" + NodeName + "】解析数据表";
		string text = "";
		JObject val = new JObject();
		DataTable result = new DataTable();
		try
		{
			JObject val2 = JObject.Parse(ParaValue);
			if (val2[NodeName] == null)
			{
				ErrorMsg = FOprName + "接口返回信息【" + NodeName + "】空值！";
				LogHelper.WriteLog(FOprName, ErrorMsg);
				return false;
			}
			LogHelper.WriteLog(FOprName, "Josn解析开始");
			if (JosnType == "Json数组")
			{
				text = ((object)val2[NodeName]).ToString();
				LogHelper.WriteLog(FOprName, "Json数组解析后数据,节点名：" + NodeName + "数据" + text);
				if (!JarDataTable(text, ref result))
				{
					ErrorMsg = FOprName + "接口返回信息【" + NodeName + "】空值！";
					LogHelper.WriteLog(FOprName, ErrorMsg);
					return false;
				}
			}
			else if (JosnType == "Json对象")
			{
				JToken val3 = val2[NodeName];
				val = (JObject)(object)((val3 is JObject) ? val3 : null);
				LogHelper.WriteLog(FOprName, "Json对象解析后数据,节点名：" + NodeName + "数据" + ((object)val).ToString());
				if (!JobDataTable(val, ref result))
				{
					ErrorMsg = FOprName + "接口返回信息【" + NodeName + "】空值！";
					LogHelper.WriteLog(FOprName, ErrorMsg);
					return false;
				}
			}
			string[] array = ValueColumns.Trim().Split(new char[1] { ',' });
			string[] array2 = NameColumns.Trim().Split(new char[1] { ',' });
			LogHelper.WriteLog("字典长度", array.Length + "-----分割标识-----" + array2.Length);
			for (int i = 0; i < array.Length; i++)
			{
				if (result.Columns.Contains(array[i]) && !(array[i] == ""))
				{
					result.Columns[array[i]].ColumnName = array2[i];
				}
			}
			result.TableName = TableName;
			NameRecord.Tables.Add(result.Copy());
			LogHelper.WriteLog(FOprName, "Json解析结束 表数据条数：" + result.Rows.Count);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + "异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	public static bool JarDataTable(string json, ref DataTable result)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		DataTable dataTable = new DataTable();
		try
		{
			JavaScriptSerializer val = new JavaScriptSerializer();
			val.MaxJsonLength = int.MaxValue;
			ArrayList arrayList = val.Deserialize<ArrayList>(json);
			if (arrayList.Count > 0)
			{
				foreach (Dictionary<string, object> item in arrayList)
				{
					if (Enumerable.Count(item.Keys) == 0)
					{
						result = dataTable;
						return true;
					}
					if (dataTable.Columns.Count == 0)
					{
						foreach (string key in item.Keys)
						{
							if (item[key] != null)
							{
								dataTable.Columns.Add(key, typeof(string));
							}
						}
					}
					DataRow dataRow = dataTable.NewRow();
					foreach (string key2 in item.Keys)
					{
						if (dataTable.Columns.Contains(key2) && item[key2] != null)
						{
							dataRow[key2] = item[key2];
						}
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			result = dataTable;
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "Json转换DataTable异常：" + ex.Message;
			LogHelper.WriteLog("Json转换DataTable", ErrorMsg);
			return false;
		}
	}

	public static bool JobDataTable(JObject json, ref DataTable result)
	{
		DataTable dataTable = new DataTable();
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, JToken> item in json)
			{
				dictionary.Add(item.Key, item.Value);
			}
			if (dictionary.Count > 0)
			{
				if (Enumerable.Count(dictionary.Keys) == 0)
				{
					result = dataTable;
					return true;
				}
				if (dataTable.Columns.Count == 0)
				{
					foreach (string key in dictionary.Keys)
					{
						if (dictionary[key] != null)
						{
							dataTable.Columns.Add(key, typeof(string));
						}
					}
				}
				DataRow dataRow = dataTable.NewRow();
				foreach (string key2 in dictionary.Keys)
				{
					if (dictionary[key2] != null)
					{
						dataRow[key2] = dictionary[key2];
					}
				}
				dataTable.Rows.Add(dataRow);
			}
			result = dataTable;
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "Json转换DataTable异常：" + ex.Message;
			LogHelper.WriteLog("Json转换DataTable", ErrorMsg);
			return false;
		}
	}

	public static bool 粤医保库存上传_YDZF102(string ParaValue)
	{
		string text = "粤医保库存上传_YDZF102";
		JObject val = JObject.Parse(ParaValue);
		if (val.Property("code") != null)
		{
			if (((object)val["code"]).ToString() != "0")
			{
				ErrorMsg = text + "接口返回" + ((object)val["message"]).ToString() + "失败！";
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
		}
		else
		{
			if (val.Property("infcode") == null)
			{
				ErrorMsg = text + "接口返回:code incode 节点均不存在,请检查出参失败！";
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			if (((object)val["infcode"]).ToString() != "0")
			{
				ErrorMsg = text + "接口返回" + ((object)val["err_msg"]).ToString() + "失败！";
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
		}
		return true;
	}

	public static bool 明细审核分析服务(string ParaValue, string 交易编号)
	{
		string text = "明细审核分析服务_" + 交易编号;
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		JObject val = JObject.Parse(FieldValue["output"]);
		if (val["result"] == null)
		{
			return true;
		}
		text8 = "【明细审核分析服务_" + 交易编号 + "】";
		text3 = "result";
		text4 = "result";
		text6 = "违规信息";
		stringBuilder.Clear();
		stringBuilder.Append("jr_id,rule_id,rule_name,vola_cont,patn_id,mdtrt_id,vola_amt,");
		stringBuilder.Append("vola_amt_stas,sev_deg,vola_evid,vola_bhvr_type,task_id");
		text5 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("违规标识,规则ID,规则名称,违规内容,参保人ID,就诊ID,违规金额,");
		stringBuilder.Append("违规金额计算状态,严重程度,违规依据,违规行为分类,任务ID");
		text7 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("jr_id$$违规标识$$CHAR$$[违规标识]~~rule_id$$规则ID$$CHAR$$[规则ID]~~");
		stringBuilder.Append("rule_name$$规则名称$$CHAR$$[规则名称]~~vola_cont$$违规内容$$CHAR$$[违规内容]~~");
		stringBuilder.Append("patn_id$$参保人ID$$CHAR$$[参保人ID]~~mdtrt_id$$就诊ID$$CHAR$$[就诊ID]~~");
		stringBuilder.Append("vola_amt$$违规金额$$DECIMAL$$[违规金额]~~");
		stringBuilder.Append("vola_amt_stas$$违规金额计算状态$$CHAR$$[违规金额计算状态]~~sev_deg$$严重程度$$CHAR$$[严重程度]~~");
		stringBuilder.Append("vola_evid$$违规依据$$CHAR$$[违规依据]~~vola_bhvr_type$$违规行为分类$$CHAR$$[违规行为分类]~~");
		stringBuilder.Append("task_id$$任务ID$$CHAR$$[任务ID]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 事前提醒服务反馈服务3103(string ParaVaule)
	{
		string text = "事前提醒服务反馈服务3103";
		try
		{
			JObject val = JObject.Parse(ParaVaule);
			if (string.IsNullOrEmpty(((object)val["err_msg"]).ToString()))
			{
				return true;
			}
			ErrorMsg = text + "=>" + ((object)val["err_msg"]).ToString();
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text, ex.Message);
			return false;
		}
	}

	public static bool 提取异地清分明细_3260(string ParaValue, ref string 总行数)
	{
		string text = "提取异地清分明细_3260";
		StringBuilder stringBuilder = new StringBuilder();
		string text2 = "";
		string text3 = "";
		string NodeValue = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(text, ParaValue))
		{
			return false;
		}
		if (!Check_Empty_output(text))
		{
			return false;
		}
		NameRecord.Tables.Clear();
		ValueRecord.Tables.Clear();
		text8 = "【基本信息-data】";
		text3 = "data";
		text4 = "data";
		text6 = "基本信息";
		text5 = "seqno,mdtrtarea,medins_no,certno,mdtrt_id,mdtrt_setl_time,setl_sn,fulamt_advpay_flag,medfee_sumamt,optins_pay_sumamt";
		text7 = "顺序号,就医地医保区划,医疗机构编号,证件号码,就诊登记号,就诊结算时间,结算流水号,全额垫付标志,总费用,经办机构支付总额";
		stringBuilder.Clear();
		stringBuilder.Append("seqno$$顺序号$$CHAR$$[顺序号]~~mdtrtarea$$就医地医保区划$$CHAR$$[就医地医保区划]~~");
		stringBuilder.Append("medins_no$$医疗机构编号$$CHAR$$[医疗机构编号]~~certno$$证件号码$$CHAR$$[证件号码]~~");
		stringBuilder.Append("mdtrt_id$$就诊登记号$$CHAR$$[就诊登记号]~~mdtrt_setl_time$$就诊结算时间$$CHAR$$[就诊结算时间]~~");
		stringBuilder.Append("setl_sn$$结算流水号$$CHAR$$[结算流水号]~~fulamt_advpay_flag$$全额垫付标志$$CHAR$$[全额垫付标志]~~");
		stringBuilder.Append("medfee_sumamt$$总费用$$CHAR$$[总费用]~~optins_pay_sumamt$$经办机构支付总额$$CHAR$$[经办机构支付总额]");
		text2 = stringBuilder.ToString();
		if (!GetNodeValueByName(text + text8, FieldValue["output"], text3, ref NodeValue))
		{
			return false;
		}
		JObject val = JObject.Parse(FieldValue["output"]);
		总行数 = ((object)val["totalrow"]).ToString();
		JArray val2 = JArray.Parse(((object)val["data"]).ToString());
		if (val2 == null || ((JContainer)val2).Count == 0)
		{
			ErrorMsg = text + "data空数据";
			return false;
		}
		if (NodeValue.ToString().Trim() == "")
		{
			ErrorMsg = text + "接口返回" + text8 + "空值，失败！";
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!GetNameValueRecord(text + text8, text3, text4, text5, text6, text7, text2, ArrayFlag: true))
		{
			return false;
		}
		return true;
	}

	public static bool 异地清分结果确认_3261(string ParaValue)
	{
		string fOprName = "异地清分结果确认_3261";
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		if (!GetParaOutValue(fOprName, ParaValue))
		{
			return false;
		}
		return true;
	}

	public static bool 异地清分结果确认回退_3262(string ParaValue)
	{
		string fOprName = "异地清分结果确认回退_3262";
		if (!GetParaOutValue(fOprName, ParaValue))
		{
			return false;
		}
		return true;
	}
}
