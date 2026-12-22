using System.Collections.Generic;
using System.Text;
using Drug.AppFactory;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class MedSystemProfile : PlugInPara
{
	private static MedSystemProfile uniqueIns = null;

	private static object lockRes = new object();

	public static MedSystemProfile GetInstance()
	{
		return new MedSystemProfile();
	}

	public override bool InitChild()
	{
		StringBuilder stringBuilder = new StringBuilder();
		LogHelper.WriteLog("MedSystemProfile-系统参数初始化", "");
		DataBufferList.GetInstance().AddKey("Doctor", "门店药师");
		DataBufferList.GetInstance().AddKey("Room", "门店科室");
		DataBufferList.GetInstance().AddKey("DataItem", "数据字典");
		DataBufferList.GetInstance().AddKey("ExpoundMsg", "错误信息引申转义");
		ExpoundMsg.Load(base.objAccesser);
		base.ParaLoad.AddT_SystemProfile("YBMedG3ERPVersion", "1", "G3ERP版本0：分部式；1：直连默认 1：直连");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-MLUpdateDate", "2000-01-01", "基线版目录下载更新时间");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-DLoadPageSize", "1000", "基线版接口数据下载每页请求记录数");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-APIParaFlag", "0", "基线版接口参数标志0：不显示；1：显示");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-ConnInfoCode", "1", "基线版接口WebURL连接Code标志 1：连接；0：不连接");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-KCCheckFlag", "1", "结算是否检测库存 0：不检测；1：检测 默认1 ：检测");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-QCTabShowFlag", "0", "期初目录生成页签是否显示 0：不显示；1显示");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-IsInputIdCardNo", "1", "是否允许输入身份证号码 0：不允许；1允许");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-IsCheckPwd", "1", "是否允许检测社保卡密码 0：不允许；1允许");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-AcctPayFlag", "1", "个人账户支出启用标志 0：启用；1不启用");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-PosCheck2102", "1", " 是否启用2102之前调用POS机器收款【阿里需求】1：启用；0不启用");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-PosCheck2103", "1", " 是否启用2103之前调用POS机器退费【阿里需求】1：启用；0不启用");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-PosAddress", "D:\\Romens\\G3ERPEnterprisecs\\zhifuConfig\\", "POS支付接口配置文件地址");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1301Verion", "0", "【1301】西药中成药目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1302Verion", "0", "【1302】中药饮片目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1303Verion", "0", "【1303】医疗机构制剂目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1305Verion", "0", "【1305】医疗服务项目目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1306Verion", "0", "【1306】医用耗材目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1307Verion", "0", "【1307】疾病与诊断目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1309Verion", "0", "【1309】门诊慢特病种目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1310Verion", "0", "【1310】按病种付费病种目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1312Verion", "1", "【1312】医保目录信息查询当前页数");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1314Verion", "0", "【1314】中医疾病目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1316Verion", "1", "【1316】医疗目录与医保目录匹配信息查询当前页数");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1315Verion", "0", "【1315】中医证候目录下载最大版本号");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1318Verion", "1", "【1318】医保目录限价信息查询当前页数");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-1319Verion", "1", "【1319】医保目录先自付比例信息查询当前页数");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-Warning_Enable", "0", "事前事中启用标志 0不启用 1启用");
		stringBuilder.Clear();
		stringBuilder.Append("卡识别码,人员编号,人员证件类型,证件号码,人员姓名,性别,民族,出生日期,年龄");
		base.ParaLoad.AddT_SystemProfile("GDSSZCardInfoDisplay", stringBuilder.ToString(), "POS显示读卡信息");
		stringBuilder.Clear();
		stringBuilder.Append("人员姓名:[人员姓名],年龄:[年龄]");
		base.ParaLoad.AddT_SystemProfile("GDSSZPOSCardInfo", stringBuilder.ToString(), "POS显示读卡信息");
		stringBuilder.Clear();
		stringBuilder.Append("医疗费总额,基本医疗保险统筹基金支出,公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,个人现金支出,余额,个人账户共济支付金额");
		base.ParaLoad.AddT_SystemProfile("GDSSZBalanceInfoDisplay", stringBuilder.ToString(), "POS显示读卡信息");
		stringBuilder.Clear();
		stringBuilder.Append("定点医疗机构编号,定点医疗机构名称,开方时间,有效截止时间,医保处方编号,药品数量剂数,处方整剂用法名称,处方整剂频次名称,");
		stringBuilder.Append("处方整剂剂量单位,处方整剂单次剂量数,处方整剂医嘱说明,处方有效天数,复用多次使用标志,最大复用次数,已复用次数,使用最小间隔天数");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-RXMainInfo", stringBuilder.ToString(), "POS显示读卡信息");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-fixmedins_soft_fcty", "青岛雨诺网络信息股份有限公司", "定点医药机构软件厂商全称");
		base.ParaLoad.AddT_SystemProfile("GDSSZ-LimitDoctor", "1", "预结算上传药师；1：上传；0不上传");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		dictionary.Add("GDSSZAppKey", "定点编码");
		dictionary.Add("GDSSZAppKeyName", "定点名称");
		dictionary.Add("GDSSZAppConfig", "完成标志");
		dictionary.Add("GDSSZWebURL", "上传WebURL:POST数据提交地址");
		dictionary.Add("GDSSZReadICWebURL", "读卡初始地址");
		dictionary.Add("GDSSZReadICAreaCode", "读卡地区编码");
		dictionary.Add("GDSSZAccessKey", "接入码");
		dictionary.Add("GDSSZPassID", "接入密码");
		dictionary.Add("GDSSZSecreKey", "地址登录密钥");
		dictionary.Add("GDSSZ-infver", "版本号由医保下发通知默认V1.0");
		dictionary.Add("GDSSZ-recer_sys_code", "用于多套系统接入区分不同系统使用默认Romens");
		dictionary.Add("GDSSZSubIP", "门店IP地址默认值:127.0.0.1");
		dictionary.Add("GDSSZSubMac", "门店MAC地址默认值：00-00-00-00-00-00");
		dictionary.Add("GDSSZ-mdtrtarea_admvs", "就医地医保区划");
		dictionary.Add("GDSSZ-dev_no", "设备编号");
		dictionary.Add("GDSSZ-dev_safe_info", "设备安全信息");
		dictionary.Add("GDSSZ-cainfo", "数字签名信息");
		dictionary.Add("GDSSZ-signtype", "签名类型");
		dictionary.Add("GDSSZ-data3301", "目录上传3301单多条标志0：单条；1：多条");
		dictionary.Add("GDSSZ-Softwartype", "开发商类型：0：标准 1：地方");
		dictionary.Add("GDSSZ-ZBCode", "总部组织机构编码");
		dictionary.Add("ProCode", "多省份药店所在省份编码前四位，例：黑龙江省药店填写【2300】");
		dictionary.Add("GDSSZ-DZPZWebURL", "电子凭证解码地址");
		dictionary.Add("GDSSZ_SignID", "签到登陆账号【广州市配置其他地市不配置】");
		dictionary.Add("GDSSZ_SignPDW", "签到登陆密码【广州市配置其他地市不配置】");
		dictionary.Add("GDSSZ_ZSM_Enable", "【追溯码】启用标志");
		dictionary.Add("GDSSZ_ZSM_WEBURL", "【追溯码】上传WebURL:POST数据提交地址");
		dictionary.Add("GDSSZ-PosType", "POS机类别 0：传统(COM)；1：智能(WIFI)");
		dictionary.Add("GDSSZ_PosCom", "传统POS机器端口配置");
		dictionary.Add("RX_Enable", "【电子处方流转】是否启用，1：启用，0：不启用");
		dictionary.Add("RX_WebURL", "【电子处方流转】地址");
		dictionary.Add("RX_WebURLJS", "【电子处方流转】结算地址【广州市配置其他地市不配置】");
		dictionary.Add("RX_DZPZWebURL", "【电子处方流转】电子凭证解码地址");
		dictionary.Add("RX_PassID", "【电子处方流转】接入密码");
		dictionary.Add("RX_SecreKey", "【电子处方流转】地址登录密钥");
		dictionary.Add("RX_SignID", "【电子处方流转】签到登陆账号【广州市配置其他地市不配置】");
		dictionary.Add("RX_SignPDW", "【电子处方流转】签到登陆密码【广州市配置其他地市不配置】");
		dictionary.Add("GDSSZYdPay_CFSecretID", "【电子处方流转_线上】获取支付授权码接口SecretID");
		if (!((PlugInPara)this).LoadPara("YBKGDSSZ", "基线版医保", "GDSSZAppKey", dictionary, dictionary2, "GDSSZAppConfig", "YBMedGDSSZPOSSystemProfile"))
		{
			LogHelper.WriteLog("字段扩展失败", base.errorMsg);
			return false;
		}
		if (base.objSystemProfile.OprCode.ToString().Trim() == "" || base.objSystemProfile.OprName.ToString().Trim() == "")
		{
			base.errorMsg = "未设定登录用户代码、密码";
			LogHelper.WriteLog("检测用户名、密码", base.errorMsg);
			return false;
		}
		return true;
	}

	public bool CheckParaItem()
	{
		if (base.ParaList["GDSSZAppKey"].ToString().Trim() == "")
		{
			base.errorMsg = "门店医保药店编码为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZAppKeyName"].ToString().Trim() == "")
		{
			base.errorMsg = "门店医保药店名称为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZWebURL"].ToString().Trim() == "")
		{
			base.errorMsg = "门店上传WebURL:POST数据提交地址为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZReadICWebURL"].ToString().Trim() == "")
		{
			base.errorMsg = "门店读卡初始地址为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZReadICAreaCode"].ToString().Trim() == "")
		{
			base.errorMsg = "门店读卡地区编码为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZPassID"].ToString().Trim() == "")
		{
			base.errorMsg = "门店接入码密码为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZSecreKey"].ToString().Trim() == "")
		{
			base.errorMsg = "门店地址登录密钥为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZ-mdtrtarea_admvs"].ToString().Trim() == "")
		{
			base.errorMsg = "门店就医地医保区划为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["ProCode"].ToString().Trim() == "")
		{
			base.errorMsg = "多省份药店所在省份编码为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZ-ZBCode"].ToString().Trim() == "")
		{
			base.errorMsg = "总部组织机构编码为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["GDSSZ-DZPZWebURL"].ToString().Trim() == "")
		{
			base.errorMsg = "电子凭证解码地址为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["RX_Enable"].ToString().Trim() == "")
		{
			base.errorMsg = "电子处方启用标志为空，不允许进行医保操作！";
			return false;
		}
		if (base.ParaList["RX_Enable"].ToString().Trim() == "1")
		{
			if (base.ParaList["RX_WebURL"].ToString().Trim() == "")
			{
				base.errorMsg = "【电子处方流转】地址为空，不允许进行医保操作！";
				return false;
			}
			if (base.ParaList["RX_DZPZWebURL"].ToString().Trim() == "")
			{
				base.errorMsg = "【电子处方流转】电子凭证解码地址为空，不允许进行医保操作！";
				return false;
			}
			if (base.ParaList["RX_PassID"].ToString().Trim() == "")
			{
				base.errorMsg = "【电子处方流转】接入密码为空，不允许进行医保操作！";
				return false;
			}
			if (base.ParaList["RX_SecreKey"].ToString().Trim() == "")
			{
				base.errorMsg = "【电子处方流转】地址登录密钥为空，不允许进行医保操作！";
				return false;
			}
			if (base.ParaList["GDSSZ-mdtrtarea_admvs"].ToString().Trim() == "4401")
			{
				if (base.ParaList["RX_WebURLJS"].ToString().Trim() == "")
				{
					base.errorMsg = "【电子处方流转】结算地址为空，不允许进行医保操作！";
					return false;
				}
				if (base.ParaList["RX_SignID"].ToString().Trim() == "")
				{
					base.errorMsg = "【电子处方流转】签到登陆账号为空，不允许进行医保操作！";
					return false;
				}
				if (base.ParaList["RX_SignPDW"].ToString().Trim() == "")
				{
					base.errorMsg = "【电子处方流转】签到登陆账号为空，不允许进行医保操作！";
					return false;
				}
			}
		}
		if (base.ParaList["GDSSZ-infver"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-infver", "1.0", "0");
		}
		((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-infver", "V1.0", "0");
		if (base.ParaList["GDSSZSubIP"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZSubIP", "127.0.0.1", "0");
		}
		if (base.ParaList["GDSSZSubMac"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZSubMac", "00-00-00-00-00-00", "0");
		}
		if (base.ParaList["GDSSZ-recer_sys_code"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-recer_sys_code", "Romens", "0");
		}
		if (base.ParaList["GDSSZ-dev_no"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-dev_no", "01", "0");
		}
		if (base.ParaList["GDSSZ-dev_safe_info"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-dev_safe_info", "", "0");
		}
		if (base.ParaList["GDSSZ-cainfo"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-cainfo", "暂不启用", "0");
		}
		if (base.ParaList["GDSSZ-signtype"].ToString().Trim() == "")
		{
			((PlugInPara)this).UpdateSubExpCol("YBKGDSSZ", "GDSSZ-signtype", "SM2", "0");
		}
		base.objSystemProfile.AppOrgID = base.objSystemProfile.ListKey["GDSSZAppKey"];
		return true;
	}
}
