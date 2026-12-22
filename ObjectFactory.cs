using System;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class ObjectFactory
{
	private static ObjectFactory uniqueIns = null;

	private static object lockRes = new object();

	private string FName = "";

	public string ErrorMsg = "";

	public bool HasError = false;

	public static ObjectFactory GetInstance()
	{
		if (uniqueIns != null)
		{
			return uniqueIns;
		}
		if (uniqueIns == null)
		{
			lock (lockRes)
			{
				if (uniqueIns == null)
				{
					uniqueIns = new ObjectFactory();
				}
			}
		}
		return uniqueIns;
	}

	public MainAppFactory CreateMainAppFactory(string MedCode, string MedName, string FacadeURL, emLinkType LinkType)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		FName = "创建主程序对象-MainAppFactory";
		ErrorMsg = "";
		HasError = false;
		try
		{
			LogHelper.LogDir = "基线版医保";
			LogHelper.SubBH = "";
			MainAppFactory instance = MainAppFactory.GetInstance();
			instance.MedCode = MedCode;
			instance.MedName = MedName;
			if (!instance.Init(FacadeURL, LinkType))
			{
				HasError = true;
				ErrorMsg = "主程序对象创建失败！";
				LogHelper.WriteLog(FName, ErrorMsg);
				return null;
			}
			return instance;
		}
		catch (Exception ex)
		{
			HasError = true;
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return null;
		}
	}

	public bool InitPara(string MedCode, string MedName, IAppCommon AppCommon, bool ParaItemCheck)
	{
		FName = "初始化参数-InitPara";
		ErrorMsg = "";
		HasError = false;
		try
		{
			PlugInPara val = (PlugInPara)(object)new MedSystemProfile();
			if (!val.Init(MedCode, MedName, MedName, AppCommon))
			{
				HasError = true;
				ErrorMsg = FName + val.errorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return false;
			}
			if (ParaItemCheck)
			{
				MedSystemProfile medSystemProfile = (MedSystemProfile)(object)val;
				if (!medSystemProfile.CheckParaItem())
				{
					HasError = true;
					ErrorMsg = FName + val.errorMsg;
					LogHelper.WriteLog(FName, ErrorMsg);
					return false;
				}
			}
			if (val.ParaList.ContainsKey("ProCode") && val.ParaList["ProCode"]?.ToString().Trim() != "")
			{
				AppCommon.Accesser.ProCode = val.ParaList["ProCode"];
			}
			return true;
		}
		catch (Exception ex)
		{
			HasError = false;
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return false;
		}
	}

	public AuxAccesser CreateLocalAccesser(IAppCommon AppCommon)
	{
		FName = "创建本地数据访问对象-AuxAccesser";
		ErrorMsg = "";
		HasError = false;
		try
		{
			AuxAccesser auxAccesser = new AuxAccesser();
			if (!auxAccesser.Init(AppCommon))
			{
				HasError = true;
				ErrorMsg = auxAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return null;
			}
			return auxAccesser;
		}
		catch (Exception ex)
		{
			HasError = true;
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return null;
		}
	}

	public InsureClient CreateInsureClient(IAppCommon AppCommon)
	{
		FName = "创建医保接口对象-InsureClient";
		ErrorMsg = "";
		HasError = false;
		try
		{
			InsureClient insureClient = new InsureClient(AppCommon.SystemProfile.ListKey["GDSSZAppKey"], AppCommon.SystemProfile.OprCode);
			if (!insureClient.Init(AppCommon))
			{
				HasError = true;
				ErrorMsg = insureClient.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return null;
			}
			string orgCode = AppCommon.LogInfo.OrgCode;
			string orgName = AppCommon.LogInfo.OrgName;
			string 上传WebURL = AppCommon.SystemProfile.ListKey["GDSSZWebURL"];
			string 门店IP = AppCommon.SystemProfile.ListKey["GDSSZSubIP"];
			string 门店MAC = AppCommon.SystemProfile.ListKey["GDSSZSubMac"];
			string 就医地医保区划代码 = AppCommon.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			string 接收方系统代码 = AppCommon.SystemProfile.ListKey["GDSSZ-recer_sys_code"];
			string 数字签名信息 = AppCommon.SystemProfile.ListKey["GDSSZ-cainfo"];
			string 设备编号 = AppCommon.SystemProfile.ListKey["GDSSZ-dev_no"];
			string 设备安全信息 = AppCommon.SystemProfile.ListKey["GDSSZ-dev_safe_info"];
			string 签名类型 = AppCommon.SystemProfile.ListKey["GDSSZ-signtype"];
			string 接口版本号 = AppCommon.SystemProfile.ListKey["GDSSZ-infver"];
			string 经办人类别 = "1";
			string userCode = AppCommon.LogInfo.UserCode;
			string userName = AppCommon.LogInfo.UserName;
			string 定点医药机构编号 = AppCommon.SystemProfile.ListKey["GDSSZAppKey"];
			string 定点医药机构名称 = AppCommon.SystemProfile.ListKey["GDSSZAppKeyName"];
			string 签到流水号 = "";
			if (!insureClient.Init(orgCode, orgName, 上传WebURL, 门店IP, 门店MAC, 就医地医保区划代码, 接收方系统代码, 数字签名信息, 设备编号, 设备安全信息, 签名类型, 接口版本号, 经办人类别, userCode, userName, 定点医药机构编号, 定点医药机构名称, 签到流水号))
			{
				HasError = true;
				ErrorMsg = insureClient.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return null;
			}
			insureClient.APIParaFlag = AppCommon.SystemProfile.ListKey["GDSSZ-APIParaFlag"];
			return insureClient;
		}
		catch (Exception ex)
		{
			HasError = true;
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return null;
		}
	}

	public MedPOSAccesser CreatePOSAccesser(string MedCode, string MedName, IAppCommon AppCommon)
	{
		FName = "创建POS数据访问对象-MedPOSAccesser";
		ErrorMsg = "";
		HasError = false;
		try
		{
			MedPOSAccesser medPOSAccesser = new MedPOSAccesser();
			if (!medPOSAccesser.Init(MedCode, MedName, AppCommon))
			{
				HasError = true;
				ErrorMsg = medPOSAccesser.ErrorMsg;
				LogHelper.WriteLog(FName, ErrorMsg);
				return null;
			}
			return medPOSAccesser;
		}
		catch (Exception ex)
		{
			HasError = true;
			ErrorMsg = FName + "异常：" + ex.Message;
			LogHelper.WriteLog(FName, ErrorMsg);
			return null;
		}
	}
}
