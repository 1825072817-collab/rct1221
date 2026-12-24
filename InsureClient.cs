using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Drug.AppInterface;
using Drug.AppUtils;
using Drug.Insurance.Common;

namespace Drug.AppWin.Insurance;

public class InsureClient : Client_Base
{
	// Build #15：测试模式下只开放真实读卡及 CFYYJG111/101/104 处方读取链路。
	private const bool RX_SIMULATION_MODE = true;

	private bool BlockRealTransactionInSimulation(string FOprName, string APICode)
	{
		if (!RX_SIMULATION_MODE) return false;
		string code = (APICode ?? string.Empty).Trim();
		if (code != "2101" && code != "2102" && code != "3101" && code != "3102" && code != "3103" && code != "7206" && code != "7207") return false;
		ErrorMsg = "Build #15 测试保护：已拦截真实医保交易 " + code + "（" + FOprName + "），未发送网络请求。";
		RetValue = string.Empty;
		DB_outpuInfo = string.Empty;
		LogHelper.WriteLog("【Build15模拟测试保护】", ErrorMsg);
		return true;
	}

	private bool AllowRxPrescriptionReadOnly(string FOprName, string APICode)
	{
		if (!RX_SIMULATION_MODE) return true;
		string code = (APICode ?? string.Empty).Trim();
		if (code == "CFYYJG111" || code == "CFYYJG101" || code == "CFYYJG104" || code == "1101" || code == "9001" || code == "9002") return true;
		ErrorMsg = "Build #15 只允许真实读卡及电子处方查询/授权/下载；已拦截交易：" + code + "（" + FOprName + "），未发送网络请求。";
		RetValue = string.Empty;
		DB_outpuInfo = string.Empty;
		LogHelper.WriteLog("【Build15只读接口保护】", ErrorMsg);
		return false;
	}

	private string infno = "";

	private string msgid = "";

	private string mdtrtarea_admvs = "";

	public string insuplc_admdvs = "";

	private string recer_sys_code = "";

	private string dev_no = "";

	private string dev_safe_info = "";

	private string cainfo = "";

	private string signtype = "";

	private string infver = "";

	private string opter_type = "1";

	private string opter = "";

	private string opter_name = "";

	private string inf_time = "";

	private string fixmedins_code = "";

	private string fixmedins_name = "";

	public string sign_no = "";

	private string input = "";

	private string fixmedins_soft_fcty = "";

	private string SubBH = "";

	private string SubName = "";

	private string WebURL = "";

	private string AccessKey = "";

	private string PassID = "";

	private string SecreKey = "";

	private string SubIP = "";

	private string SubMac = "";

	private string RetValue = "";

	public string RX_WebURL = "";

	public string RX_WebURLJS = "";

	public string rx_sign_no = "";

	private string RX_PassID = "";

	private string RX_SecreKey = "";

	private string RX_DZPZWebURL = "";

	private string ProCode = "";

	private string infcode = "";

	private string inf_refmsgid = "";

	private string refmsg_time = "";

	private string respond_time = "";

	private string err_msg = "";

	private IAppCommon objAppCommon = null;

	private ISystemProfile objSystemProfile = null;

	private ILogInfo objLogInfo = null;

	public string ErrorMsg = "";

	public DataSet dsReturn = new DataSet();

	public string DB_returnValue = "";

	public string DB_inputInfo = "";

	public string DB_outpuInfo = "";

	private Hashtable InPara = new Hashtable();

	private Dictionary<string, string> OutPara = new Dictionary<string, string>();

	private frmAPIParaShow frmPara = new frmAPIParaShow();

	public string DLoadFilePath = "";

	public string DLoadFileUnZipPath = "";

	public string ULoadFilePath = "";

	public string ULoadFileUnZipPath = "";

	public string APIParaFlag
	{
		set
		{
			frmPara.APIParaFlag = value;
		}
	}

	public override bool Init_Child()
	{
		return true;
	}

	public InsureClient(string AppKey, string OprCode)
	{
		fixmedins_code = AppKey;
		if (OprCode.Length > 8)
		{
			opter = OprCode.Substring(0, 8);
		}
		else
		{
			opter = OprCode;
		}
		InsureParaIn.AppOrgID = fixmedins_code;
		InsureParaIn.OprCode = opter;
	}

	private bool YXQCheck()
	{
		if (!GlobalControl.StdVersion && !GlobalControl.YXQ_Check())
		{
			return false;
		}
		return true;
	}

	public bool Init(IAppCommon AppCommon)
	{
		objAppCommon = AppCommon;
		objLogInfo = AppCommon.LogInfo;
		objSystemProfile = AppCommon.SystemProfile;
		WebURL = objSystemProfile.ListKey["GDSSZWebURL"];
		AccessKey = objSystemProfile.ListKey["GDSSZAccessKey"];
		PassID = objSystemProfile.ListKey["GDSSZPassID"];
		SecreKey = objSystemProfile.ListKey["GDSSZSecreKey"];
		infver = objSystemProfile.ListKey["GDSSZ-infver"];
		recer_sys_code = objSystemProfile.ListKey["GDSSZ-recer_sys_code"];
		fixmedins_code = objSystemProfile.ListKey["GDSSZAppKey"];
		fixmedins_name = objSystemProfile.ListKey["GDSSZAppKeyName"];
		SubIP = objSystemProfile.ListKey["GDSSZSubIP"];
		SubMac = objSystemProfile.ListKey["GDSSZSubMac"];
		mdtrtarea_admvs = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
		dev_no = objSystemProfile.ListKey["GDSSZ-dev_no"];
		dev_safe_info = objSystemProfile.ListKey["GDSSZ-dev_safe_info"];
		cainfo = objSystemProfile.ListKey["GDSSZ-cainfo"];
		signtype = objSystemProfile.ListKey["GDSSZ-signtype"];
		fixmedins_soft_fcty = objSystemProfile.ListKey["GDSSZ-fixmedins_soft_fcty"];
		RX_WebURLJS = objSystemProfile.ListKey["RX_WebURLJS"];
		RX_WebURL = objSystemProfile.ListKey["RX_WebURL"];
		RX_PassID = objSystemProfile.ListKey["RX_PassID"];
		RX_SecreKey = objSystemProfile.ListKey["RX_SecreKey"];
		ProCode = objSystemProfile.ListKey["ProCode"];
		if (!YXQCheck())
		{
			return false;
		}
		return true;
	}

	public bool Init(string 门店编号, string 门店名称, string 上传WebURL, string 门店IP, string 门店MAC, string 就医地医保区划代码, string 接收方系统代码, string 数字签名信息, string 设备编号, string 设备安全信息, string 签名类型, string 接口版本号, string 经办人类别, string 经办人, string 经办人姓名, string 定点医药机构编号, string 定点医药机构名称, string 签到流水号)
	{
		SubBH = 门店编号;
		SubName = 门店名称;
		WebURL = 上传WebURL;
		SubIP = 门店IP;
		SubMac = 门店MAC;
		insuplc_admdvs = 就医地医保区划代码;
		recer_sys_code = 接收方系统代码;
		cainfo = 数字签名信息;
		dev_no = 设备编号;
		dev_safe_info = 设备安全信息;
		signtype = 签名类型;
		infver = 接口版本号;
		opter_type = 经办人类别;
		opter = 经办人;
		opter_name = 经办人姓名;
		fixmedins_code = 定点医药机构编号;
		fixmedins_name = 定点医药机构名称;
		sign_no = 签到流水号;
		InsureParaIn.InputKey.Clear();
		InsureParaIn.InputKey.Add("参保地医保区划代码", insuplc_admdvs);
		InsureParaIn.InputKey.Add("就医地医保区划代码", mdtrtarea_admvs);
		InsureParaIn.InputKey.Add("接收方系统代码", recer_sys_code);
		InsureParaIn.InputKey.Add("数字签名信息", cainfo);
		InsureParaIn.InputKey.Add("设备编号", dev_no);
		InsureParaIn.InputKey.Add("设备安全信息", dev_safe_info);
		InsureParaIn.InputKey.Add("签名类型", signtype);
		InsureParaIn.InputKey.Add("接口版本号", infver);
		InsureParaIn.InputKey.Add("经办人类别", opter_type);
		InsureParaIn.InputKey.Add("经办人", opter);
		InsureParaIn.InputKey.Add("终端IP", SubIP);
		InsureParaIn.InputKey.Add("经办人姓名", opter_name);
		InsureParaIn.InputKey.Add("定点医药机构编号", fixmedins_code);
		InsureParaIn.InputKey.Add("定点医药机构名称", fixmedins_name);
		InsureParaIn.InputKey.Add("签到流水号", sign_no);
		InsureParaIn.InputKey.Add("职工签到流水号", rx_sign_no);
		InsureParaIn.InputKey.Add("定点医药机构软件厂商全称", fixmedins_soft_fcty);
		DLoadFilePath = AppDomain.CurrentDomain.BaseDirectory + "FileDownLoad\\";
		DLoadFileUnZipPath = AppDomain.CurrentDomain.BaseDirectory + "FileDownLoadUnZip\\";
		ULoadFilePath = AppDomain.CurrentDomain.BaseDirectory + "FileUpLoad\\";
		ULoadFileUnZipPath = AppDomain.CurrentDomain.BaseDirectory + "FileUpLoadUnZip\\";
		if (!Directory.Exists(DLoadFilePath))
		{
			Directory.CreateDirectory(DLoadFilePath);
		}
		if (!Directory.Exists(DLoadFileUnZipPath))
		{
			Directory.CreateDirectory(DLoadFileUnZipPath);
		}
		if (!Directory.Exists(ULoadFilePath))
		{
			Directory.CreateDirectory(ULoadFilePath);
		}
		if (!Directory.Exists(ULoadFileUnZipPath))
		{
			Directory.CreateDirectory(ULoadFileUnZipPath);
		}
		return true;
	}

	public void InitSignNo()
	{
		InsureParaIn.InputKey["签到流水号"] = sign_no;
		InsureParaIn.InputKey["职工签到流水号"] = rx_sign_no;
	}

	public void Set_insuplc_admdvs(string 参保地医保区划)
	{
		insuplc_admdvs = 参保地医保区划;
		InsureParaIn.InputKey["参保地医保区划代码"] = insuplc_admdvs;
	}

	public void Set_insuplc_admdvs(string 就医地区划, string 参保地医保区划, string FAppKey, string FAppKeyName)
	{
		fixmedins_code = FAppKey;
		fixmedins_name = FAppKeyName;
		mdtrtarea_admvs = 就医地区划;
		insuplc_admdvs = 参保地医保区划;
		InsureParaIn.InputKey["参保地医保区划代码"] = insuplc_admdvs;
		InsureParaIn.InputKey["就医地医保区划代码"] = mdtrtarea_admvs;
		InsureParaIn.InputKey["定点医药机构编号"] = fixmedins_code;
		InsureParaIn.InputKey["定点医药机构名称"] = fixmedins_name;
	}

	private void CreateHash(string transCode)
	{
		infno = transCode;
		msgid = fixmedins_code + DateTime.Now.ToString("yyyyMMddHHmmss") + GDSJKExChange.RandomData();
		GDSJKExChange.InitKey(WebURL, PassID, SecreKey, infno, msgid, mdtrtarea_admvs, insuplc_admdvs, recer_sys_code, dev_no, dev_safe_info, cainfo, signtype, infver, opter_type, opter, opter_name, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), fixmedins_code, fixmedins_name, sign_no);
	}

	private void WriteRetLog()
	{
		infcode = InsureParaOut.FieldValue["infcode"];
		inf_refmsgid = InsureParaOut.FieldValue["inf_refmsgid"];
		refmsg_time = InsureParaOut.FieldValue["refmsg_time"];
		respond_time = InsureParaOut.FieldValue["respond_time"];
		err_msg = InsureParaOut.FieldValue["err_msg"];
		GDSJKExChange.AddOutputKey(infcode, inf_refmsgid, refmsg_time, respond_time, err_msg, "");
		GDSJKExChange.SaveLog(objAppCommon, GDSJKExChange.LogKey);
	}

	public override string GetWebURL(string APICode)
	{
		string text = "";
		text = ((!(objSystemProfile.ListKey["GDSSZ-ConnInfoCode"] == "1")) ? WebURL : (WebURL + APICode));
		LogHelper.WriteLog("请求地址：", text);
		return text;
	}

	private bool EncryptSHA256(string FName, string DataString, ref string enCodeValue)
	{
		FName += "-SHA256";
		LogHelper.WriteLog(FName, "加密数据开始：" + DataString);
		enCodeValue = "";
		using SHA256 sHA = SHA256.Create();
		try
		{
			byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(DataString));
			enCodeValue = BitConverter.ToString(array).Replace("-", "").ToLower();
			LogHelper.WriteLog(FName, "加密数据结束：" + enCodeValue);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FName + "加密数据异常：" + ex.Message;
			LogHelper.WriteLog(FName, ex.Message);
			return false;
		}
	}

	public override bool WebAPI_Post(string FOprName, string APICode, string DataString)
	{
		if (BlockRealTransactionInSimulation(FOprName, APICode)) return false;
		LogHelper.WriteLog(FOprName + "接口开始", string.Format("入参：{0}", DataString.Replace("\n", "").Replace("\r", "")));
		try
		{
			DB_inputInfo = DataString.Replace("\n", "").Replace("\r", "");
			frmPara.FShow(InputFlag: true, DataString);
			CreateHash(APICode);
			string text = ((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();
			string text2 = Guid.NewGuid().ToString().Replace("-", "");
			string enCodeValue = "";
			if (!EncryptSHA256(FOprName, text + SecreKey + text2 + text, ref enCodeValue))
			{
				return false;
			}
			string text3 = ((Client_Base)this).GetWebURL(APICode);
			if (ProCode == "4401" && (APICode == "3101" || APICode == "3102" || APICode == "3103"))
			{
				text3 = "http://hosp-gz.gd.hsip.gov.cn/ebus/gdyb_api/prd/hsa/hgs/" + APICode;
			}
			if (ProCode == "4407" && (APICode == "3101" || APICode == "3102" || APICode == "3103"))
			{
				text3 = "http://hosp.gd.hsip.gov.cn/ebus/gdyb_api/prd/hsa/hgs/" + APICode;
			}
			LogHelper.WriteLog(FOprName, "端口号：" + text3);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text3);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json;charset=UTF-8";
			httpWebRequest.Headers.Add("x-tif-paasid", PassID);
			httpWebRequest.Headers.Add("x-tif-timestamp", text);
			httpWebRequest.Headers.Add("x-tif-nonce", text2);
			httpWebRequest.Headers.Add("x-tif-signature", enCodeValue);
			byte[] bytes = Encoding.UTF8.GetBytes(DataString);
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
			RetValue = streamReader.ReadToEnd();
			streamReader.Close();
			responseStream.Close();
			LogHelper.WriteLog(FOprName + "返回值", RetValue);
			DB_outpuInfo = RetValue;
			frmPara.DataString = RetValue;
			frmPara.FShow(InputFlag: false, "");
			string text4 = "";
			string text5 = "";
			text4 = ((DB_inputInfo.ToString().Trim().Length <= 2000) ? DB_inputInfo : DB_inputInfo.Substring(0, 2000));
			text5 = ((DB_outpuInfo.ToString().Trim().Length <= 2000) ? DB_outpuInfo : DB_outpuInfo.Substring(0, 2000));
			string text6 = "";
			text6 = ((FOprName.Length <= 50) ? FOprName : FOprName.Substring(0, 50));
			DBUtils.JKParaInOut(FOprName, objAppCommon.Accesser, objLogInfo, objSystemProfile, text6, text6, text4, text5, text6);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	public bool WebAPI_Post_DLoadFile(string FOprName, string APICode, string DataString, string DLoadFileName, ref string RetUnZipFileName)
	{
		LogHelper.WriteLog(FOprName + "接口开始", string.Format("入参：{0}", DataString.Replace("\n", "").Replace("\r", "")));
		try
		{
			DB_inputInfo = DataString.Replace("\n", "").Replace("\r", "");
			frmPara.FShow(InputFlag: true, DataString);
			CreateHash(APICode);
			string text = ((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();
			string text2 = Guid.NewGuid().ToString().Replace("-", "");
			string enCodeValue = "";
			if (!EncryptSHA256(FOprName, text + SecreKey + text2 + text, ref enCodeValue))
			{
				return false;
			}
			string webURL = ((Client_Base)this).GetWebURL(APICode);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(webURL);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json;charset=UTF-8";
			httpWebRequest.Headers.Add("x-tif-paasid", PassID);
			httpWebRequest.Headers.Add("x-tif-timestamp", text);
			httpWebRequest.Headers.Add("x-tif-nonce", text2);
			httpWebRequest.Headers.Add("x-tif-signature", enCodeValue);
			byte[] bytes = Encoding.UTF8.GetBytes(DataString);
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			string text3 = DLoadFilePath + DLoadFileName;
			LogHelper.WriteLog(FOprName, "文件数据流写入文件：" + text3);
			Stream stream2 = new FileStream(text3, FileMode.Create);
			byte[] array = new byte[1024];
			for (int num = responseStream.Read(array, 0, array.Length); num > 0; num = responseStream.Read(array, 0, array.Length))
			{
				stream2.Write(array, 0, num);
			}
			stream2.Close();
			responseStream.Close();
			string ErrorMsg = "";
			if (!FileZipHelper.UnZipFile(text3, DLoadFileUnZipPath, ref RetUnZipFileName, ref ErrorMsg))
			{
				this.ErrorMsg = ErrorMsg;
				LogHelper.WriteLog(FOprName, "加压文件失败：" + this.ErrorMsg);
				return false;
			}
			RetValue = "文件下载解压成功：" + RetUnZipFileName;
			LogHelper.WriteLog(FOprName, RetValue);
			DB_outpuInfo = RetValue;
			frmPara.DataString = RetValue;
			frmPara.FShow(InputFlag: false, "");
			string text4 = "";
			string text5 = "";
			DBUtils.JKParaInOut(InPara: (DB_inputInfo.ToString().Trim().Length <= 2000) ? DB_inputInfo : DB_inputInfo.Substring(0, 2000), OUTPara: (DB_outpuInfo.ToString().Trim().Length <= 2000) ? DB_outpuInfo : DB_outpuInfo.Substring(0, 2000), FName: "WebAPI_Post_DLoadFile下载文件", objAccesser: objAppCommon.Accesser, objLogInfo: objLogInfo, objSystemProfile: objSystemProfile, BillNo: "WebAPI_Post_DLoadFile下载文件", BillType: "WebAPI_Post_DLoadFile下载文件", FAction: "WebAPI_Post_DLoadFile下载文件");
			return true;
		}
		catch (Exception ex)
		{
			this.ErrorMsg = FOprName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, this.ErrorMsg);
			return false;
		}
	}

	public bool 签到_9001()
	{
		string text = "签到_9001";
		string DataValue = "";
		string text2 = "签到_9001";
		sign_no = "";
		try
		{
			if (!InsureParaIn.签到_9001(SubMac, SubIP, opter, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text2, "9001", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.签到_9001(RetValue, ref sign_time, ref sign_no))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureParaIn.InputKey["签到流水号"] = sign_no;
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public bool 签退_9002()
	{
		string DataValue = "";
		string text = "签退_9002";
		try
		{
			if (!InsureParaIn.签退_9002(opter, sign_no, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "9002", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.签退_9002(RetValue, ref sign_time))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			sign_no = "";
			InsureParaIn.InputKey["签到流水号"] = "";
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public override bool YB_9001(string infno, string infname, string mdtrtarea_admvs, string insuplc_admdvs, ref string sign_no)
	{
		string text = "签到_9001";
		string DataValue = "";
		string text2 = "签到_9001";
		this.sign_no = "";
		try
		{
			if (!InsureParaIn.签到_9001(SubMac, SubIP, opter, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text2, "9001", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.签到_9001(RetValue, ref sign_time, ref this.sign_no))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureParaIn.InputKey["签到流水号"] = this.sign_no;
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public override bool YB_9002(string infno, string infname, string mdtrtarea_admvs, string insuplc_admdvs, string sign_no)
	{
		string DataValue = "";
		string text = "签退_9002";
		try
		{
			if (!InsureParaIn.签退_9002(opter, this.sign_no, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "9002", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.签退_9002(RetValue, ref sign_time))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			this.sign_no = "";
			InsureParaIn.InputKey["签到流水号"] = "";
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public string ReadFileToByte_DQ(string FileName, string RawName)
	{
		FileStream fileStream = null;
		byte[] array = File.ReadAllBytes(FileName);
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append((sbyte)array[i]).Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}
		catch
		{
			return "";
		}
		finally
		{
			fileStream?.Close();
		}
	}

	public string ReadFileToByte(string FileName, string RawName)
	{
		FileStream fileStream = null;
		byte[] array = File.ReadAllBytes(FileName);
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append((sbyte)array[i]).Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}
		catch
		{
			return "";
		}
		finally
		{
			fileStream?.Close();
		}
	}

	public bool 文件上传_9101(string FOprName, string 文件数据, string 文件名)
	{
		string DataValue = "";
		try
		{
			if (!InsureParaIn.文件上传_9101(FOprName, 文件数据, 文件名, fixmedins_code, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(FOprName, "9101", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.文件上传_9101(FOprName, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + "异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	private bool 文件下载_9102(string DLoadName, string WebAPICode, string WebAPIName, string 文件查询号, string 文件名, string 医药机构编号, ref string RetFileName)
	{
		string DataValue = "";
		string text = "文件下载_9102【" + DLoadName + "】";
		string dLoadFileName = WebAPICode + "_" + WebAPIName + "_" + 文件名;
		try
		{
			if (!InsureParaIn.文件下载_9102(DLoadName, 文件查询号, 文件名, 医药机构编号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!WebAPI_Post_DLoadFile(text, "9102", DataValue, dLoadFileName, ref RetFileName))
			{
				return false;
			}
			DBUtils.JKParaInOut(text, objAppCommon.Accesser, objLogInfo, objSystemProfile, "文件下载_9102", 文件查询号, 文件名, 医药机构编号, "文件下载_9102");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医药机构信息获取_1201(string 定点医疗服务机构类型)
	{
		string DataValue = "";
		string text = "医药机构信息获取1201";
		try
		{
			if (!InsureParaIn.医药机构信息获取1201(定点医疗服务机构类型, fixmedins_code, fixmedins_name, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1201", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医药机构信息获取1201(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 字典表查询_1901(string 字典类型, string 父字典键值, string 行政区划, string 查询日期, string 有效标志)
	{
		string DataValue = "";
		string text = "字典表查询_1901";
		APIParaFlag = "0";
		frmPara.APIParaFlag = "0";
		try
		{
			if (!InsureParaIn.字典表查询_1901(字典类型, 父字典键值, 行政区划, 查询日期, 有效标志, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1901", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.字典表查询_1901(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	private bool 目录文件下载(string FOprName, string 交易编号, string 目录名称, string 版本号)
	{
		string DataValue = "";
		try
		{
			if (!InsureParaIn.文件下载版本号(交易编号, 版本号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(FOprName + "版本号下载", 交易编号, DataValue))
			{
				return false;
			}
			if (!InsureParaOut.DLoadFile_Check(FOprName + "版本号下载", RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			string text = dsReturn.Tables[0].Rows[0]["文件查询号"].ToString();
			string text2 = dsReturn.Tables[0].Rows[0]["文件名"].ToString();
			string 医药机构编号 = "plc";
			string RetFileName = "";
			if (!文件下载_9102(FOprName + "文件查询号【" + text + "】文件名【" + text2 + "】下载", 交易编号, 目录名称, text, text2, 医药机构编号, ref RetFileName))
			{
				return false;
			}
			if (!InsureParaOut.ReadDLoadFileRecord(FOprName + "文件【" + RetFileName + "】读取", 交易编号, 目录名称, RetFileName))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = InsureParaOut.DLoadRecord.Copy();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + "异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	public bool 西药中成药目录下载_1301(string 版本号)
	{
		if (!目录文件下载("西药中成药目录下载_1301", "1301", "西药中成药目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 中药饮片目录下载_1302(string 版本号)
	{
		if (!目录文件下载("中药饮片目录下载_1302", "1302", "中药饮片目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 医疗机构制剂目录下载_1303(string 版本号)
	{
		if (!目录文件下载("医疗机构制剂目录下载_1303", "1303", "医疗机构制剂目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 民族药品目录查询_1304(string 更新时间, string 当前页数, string 本页数据量, ref string EndFlag)
	{
		string DataValue = "";
		string text = "民族药品目录查询_1304";
		try
		{
			if (!InsureParaIn.民族药品目录查询_1304("", "", "", "", "", "", "", "", "", "", "", "", "", 更新时间, 当前页数, 本页数据量, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1304", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.民族药品目录查询_1304(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			EndFlag = dsReturn.Tables["基本信息"].Rows[0]["尾页标志"].ToString();
			dsReturn.Tables.Remove("基本信息");
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医疗服务项目目录下载_1305(string 版本号)
	{
		if (!目录文件下载("医疗服务项目目录下载1305", "1305", "医疗服务项目目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 医用耗材目录下载_1306(string 版本号)
	{
		if (!目录文件下载("医用耗材目录下载_1306", "1306", "医用耗材目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 疾病与诊断目录下载_1307(string 版本号)
	{
		if (!目录文件下载("疾病与诊断目录下载_1307", "1307", "疾病与诊断目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 门诊慢特病种目录下载_1309(string 版本号)
	{
		if (!目录文件下载("门诊慢特病种目录下载_1309", "1309", "门诊慢特病种目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 按病种付费病种目录下载_1310(string 版本号)
	{
		if (!目录文件下载("按病种付费病种目录下载_1310", "1310", "按病种付费病种目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 医保目录信息查询_1312(string 医保目录编码, string 参保机构医保区划, string 更新时间, string 当前页数, string 本页数据量, ref string EndFlag)
	{
		string DataValue = "";
		string text = "医保目录信息查询_1312";
		try
		{
			if (!InsureParaIn.医保目录信息查询_1312("", 医保目录编码, 参保机构医保区划, "", "", "", "", "", "", "", "", "", "", "", "", "", 更新时间, 当前页数, 本页数据量, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1312", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医保目录信息查询_1312(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			EndFlag = dsReturn.Tables["基本信息"].Rows[0]["尾页标志"].ToString();
			dsReturn.Tables.Remove("基本信息");
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 中医疾病目录下载_1314(string 版本号)
	{
		if (!目录文件下载("中医疾病目录下载_1314", "1314", "中医疾病目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 中医证候目录下载_1315(string 版本号)
	{
		if (!目录文件下载("中医证候目录下载_1315", "1315", "中医证候目录", 版本号))
		{
			return false;
		}
		return true;
	}

	public bool 医疗目录与医保目录匹配信息查询_1316(string 医保目录编码, string 参保机构医保区划, string 更新时间, string 当前页数, string 本页数据量, ref string EndFlag)
	{
		string DataValue = "";
		string text = "医疗目录与医保目录匹配信息查询_1316";
		try
		{
			if (!InsureParaIn.医疗目录与医保目录匹配信息查询_1316("", "", 医保目录编码, "", 参保机构医保区划, "", "", 更新时间, 当前页数, 本页数据量, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1316", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医疗目录与医保目录匹配信息查询_1316(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			EndFlag = dsReturn.Tables["基本信息"].Rows[0]["尾页标志"].ToString();
			dsReturn.Tables.Remove("基本信息");
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医药机构目录匹配信息查询_1317(string 定点医药机构编号, string 参保机构医保区划, string 更新时间, string 当前页数, string 本页数据量, ref string EndFlag)
	{
		string DataValue = "";
		string text = "医药机构目录匹配信息查询_1317";
		try
		{
			if (!InsureParaIn.医药机构目录匹配信息查询_1317("", 定点医药机构编号, "", "", 参保机构医保区划, "", "", "", "", 更新时间, 当前页数, 本页数据量, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1317", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医药机构目录匹配信息查询_1317(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			EndFlag = dsReturn.Tables["基本信息"].Rows[0]["尾页标志"].ToString();
			dsReturn.Tables.Remove("基本信息");
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医保目录限价信息查询_1318(string 开始日期, string 参保机构医保区划, string 更新时间, string 当前页数, string 本页数据量, ref string EndFlag)
	{
		string DataValue = "";
		string text = "医保目录限价信息查询_1318";
		try
		{
			if (!InsureParaIn.医保目录限价信息查询_1318("", "", "", "", 参保机构医保区划, 开始日期, "", "", "", "", "", 更新时间, 当前页数, 本页数据量, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1318", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医保目录限价信息查询_1318(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			EndFlag = dsReturn.Tables["基本信息"].Rows[0]["尾页标志"].ToString();
			dsReturn.Tables.Remove("基本信息");
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医保目录先自付比例信息查询_1319(string 开始日期, string 参保机构医保区划, string 更新时间, string 当前页数, string 本页数据量, ref string EndFlag)
	{
		string DataValue = "";
		string text = "医保目录先自付比例信息查询_1319";
		try
		{
			if (!InsureParaIn.医保目录先自付比例信息查询_1319("", "", "", "", 参保机构医保区划, 开始日期, "", "", "", "", "", 更新时间, 当前页数, 本页数据量, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "1319", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医保目录先自付比例信息查询_1319(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			EndFlag = dsReturn.Tables["基本信息"].Rows[0]["尾页标志"].ToString();
			dsReturn.Tables.Remove("基本信息");
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 人员信息获取_1101(string SoftwareType, string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 科室编码, string 科室名称, string 人员证件类型, string 证件号码, string 人员姓名, string 输出信息, string 签名信息, ref string RetValue)
	{
		string DataValue = "";
		string text = "人员信息获取_1101";
		try
		{
			if (SoftwareType.ToString().Trim() == "0" || SoftwareType.ToString().Trim() == "")
			{
				LogHelper.WriteLog(text, " 标准读卡");
				if (!InsureParaIn.人员信息获取_1101(就诊凭证类型, 就诊凭证编号, 卡识别码, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 人员证件类型, 证件号码, 人员姓名, 输出信息, 签名信息, ref DataValue))
				{
					ErrorMsg = InsureParaIn.ErrorMsg;
					return false;
				}
				if (!((Client_Base)this).WebAPI_Post(text, "1101", DataValue))
				{
					return false;
				}
			}
			else if (!(SoftwareType.ToString().Trim() == "1"))
			{
			}
			RetValue = this.RetValue;
			if (!InsureParaOut.人员信息获取_1101(this.RetValue, ProCode))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 人员信息获取_1101_默认入参(string DataValue)
	{
		string text = "人员信息获取_1101";
		try
		{
			LogHelper.WriteLog(text, " 标准读卡");
			if (!InsureParaOut.人员信息获取_1101(DataValue, ProCode))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 社保卡密码校验_90991(string fixmedins_code, string psn_no, string card_pwd, string sscno)
	{
		string DataValue = "";
		string text = "社保卡密码校验_90991";
		try
		{
			if (!InsureParaIn.社保卡密码校验_90991(fixmedins_code, psn_no, card_pwd, sscno, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "90991", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.社保卡密码校验_90991(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 待遇享受检查_2001(string 人员编号, string 险种类型, string 定点医药机构编号, string 医疗类别, string 开始时间, string 参保地医保区划)
	{
		string DataValue = "";
		string text = "待遇享受检查_2001";
		try
		{
			if (!InsureParaIn.待遇享受检查_2001(人员编号, 险种类型, 定点医药机构编号, 医疗类别, 开始时间, "", "", "", "", "", "", "", 参保地医保区划, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "2001", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.待遇享受检查_2001(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 就诊信息查询_5201(string 人员编号, string 医疗类别, string 开始时间, string 结束时间, string 就诊ID)
	{
		string DataValue = "";
		string text = "就诊信息查询_5201";
		try
		{
			if (!InsureParaIn.就诊信息查询_5201(人员编号, 开始时间, 结束时间, 医疗类别, 就诊ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5201", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.就诊信息查询_5201(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 诊断信息查询_5202(string 人员编号, string 就诊ID)
	{
		string DataValue = "";
		string text = "诊断信息查询_5202";
		try
		{
			if (!InsureParaIn.诊断信息查询_5202(人员编号, 就诊ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5202", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.诊断信息查询_5202(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 慢特病用药记录查询_5205(string 人员编号, string 开始时间, string 结束时间)
	{
		string DataValue = "";
		string text = "慢特病用药记录查询_5205";
		try
		{
			if (!InsureParaIn.慢特病用药记录查询_5205(人员编号, 开始时间, 结束时间, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5205", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.慢特病用药记录查询_5205(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 累计信息查询_5206(string 人员编号, string 累计年月)
	{
		string DataValue = "";
		string text = "累计信息查询_5206";
		try
		{
			if (!InsureParaIn.累计信息查询_5206(人员编号, 累计年月, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5206", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.累计信息查询_5206(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 慢特病备案查询_5301(string 人员编号)
	{
		string DataValue = "";
		string text = "慢特病备案查询_5301";
		try
		{
			if (!InsureParaIn.慢特病备案查询_5301(人员编号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5301", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.慢特病备案查询_5301(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 人员定点信息查询_5302(string 人员编号, string 业务申请类型)
	{
		string DataValue = "";
		string text = "人员定点信息查询_5302";
		try
		{
			if (!InsureParaIn.人员定点信息查询_5302(人员编号, 业务申请类型, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5302", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.人员定点信息查询_5302(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方查询_7202(string 人员编号, string 人员证件类型, string 证件号码, string 人员姓名, string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 定点医疗机构处方编号, string 参保地医保区划, string 终端IP, string 操作人ID, string 操作人姓名, string 操作机构)
	{
		string DataValue = "";
		string text = "电子处方查询_7202";
		try
		{
			if (!InsureParaIn.电子处方查询_7202(就诊凭证类型, 就诊凭证编号, 卡识别码, 人员证件类型, 证件号码, 定点医疗机构处方编号, 参保地医保区划, 终端IP, 操作人ID, 操作人姓名, 操作机构, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "7202", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方查询_7202(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方下载_7203(string 电子处方令牌, string 医保处方授权编号, string 参保地医保区划, ref string RXNo)
	{
		string DataValue = "";
		string text = "电子处方下载_7203";
		try
		{
			if (!InsureParaIn.电子处方下载_7203(电子处方令牌, 医保处方授权编号, 参保地医保区划, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "7203", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方下载_7203(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			RXNo = dsReturn.Tables["主数据"].Rows[0]["医保处方编号"].ToString();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("电子处方令牌", 电子处方令牌);
			dictionary.Add("医保处方授权编号", 医保处方授权编号);
			dictionary.Add("医保处方编号", RXNo);
			foreach (DataTable table in dsReturn.Tables)
			{
				DataTableUtils.AddColNameValue(table, dictionary);
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方审核_7204(string 医保处方编号, string 药师证件类型, string 药师证件号码, string 药师姓名, string 药师执业资格证号, string 执业药师签名, string 复核药师证件类型, string 复核药师证件编号, string 复核药师姓名, string 处方审核意见, string 处方审核状态代码, string 处方审核时间, string 审方附件)
	{
		string DataValue = "";
		string text = "电子处方审核_7204";
		try
		{
			if (!InsureParaIn.电子处方审核_7204(医保处方编号, 药师证件类型, 药师证件号码, 药师姓名, 药师执业资格证号, 执业药师签名, 复核药师证件类型, 复核药师证件编号, 复核药师姓名, 处方审核意见, 处方审核状态代码, 处方审核时间, 审方附件, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "7204", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 配送信息上传_7205(string 医保处方编号, string 配送业务编号, string 配送地址, string 配送距离, string 配送企业编码, string 配送企业名称, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话, string 状态编码, string 状态名称, string 状态描述, string 状态描述变更时间, string 配送员当前经度, string 配送员当前维度, string 配送员经纬度编码类型)
	{
		string DataValue = "";
		string text = "配送信息上传_7205";
		try
		{
			if (!InsureParaIn.配送信息上传_7205(医保处方编号, 配送业务编号, 配送地址, 配送距离, 配送企业编码, 配送企业名称, 配送员证件类型, 配送员证件编号, 配送员姓名, 配送员电话, 状态编码, 状态名称, 状态描述, 状态描述变更时间, 配送员当前经度, 配送员当前维度, 配送员经纬度编码类型, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "7205", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方核销_7206(string 医保处方编号, string 审核药师证件类型, string 审核药师证件号码, string 审核药师姓名, string 审核药师执业资格证号, string 配药人证件类型, string 配药人证件编号, string 配药人姓名, string 核对发药人证件类型, string 核对发药人证件编码, string 核对发药人姓名, string 医保费用结算类型, string 结算ID, string 销售时间, string 备注, string 下载处方时识别码, string 支付方式, string 基金支付总额, string 个人负担总金额, string 个人账户支出, string 个人现金支出, string 结算时间, DataTable DataSource)
	{
		string DataValue = "";
		string text = "电子处方核销_7206";
		try
		{
			if (!InsureParaIn.电子处方核销_7206(医保处方编号, 审核药师证件类型, 审核药师证件号码, 审核药师姓名, 审核药师执业资格证号, 配药人证件类型, 配药人证件编号, 配药人姓名, 核对发药人证件类型, 核对发药人证件编码, 核对发药人姓名, 医保费用结算类型, 结算ID, 销售时间, 备注, 下载处方时识别码, 支付方式, 基金支付总额, 个人负担总金额, 个人账户支出, 个人现金支出, 结算时间, DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "7206", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 撤销处方核销_7207(string 医保处方编号, string 审核药师证件类型, string 审核药师证件号码, string 审核药师姓名, DataTable DataSource)
	{
		string DataValue = "";
		string text = "撤销处方核销_7207";
		try
		{
			if (!InsureParaIn.撤销处方核销_7207(医保处方编号, 审核药师证件类型, 审核药师证件号码, 审核药师姓名, DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "7207", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 目录对照上传_3301(string 货号, string 品名, DataRow ItemRow)
	{
		string DataValue = "";
		string text = "目录对照上传_3301【" + 货号 + "," + 品名 + "】";
		try
		{
			bool dataArray = false;
			if (objSystemProfile.ListKey["GDSSZ-data3301"].ToString() == "1")
			{
				dataArray = true;
			}
			if (!InsureParaIn.目录对照上传_3301(dataArray, ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3301", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.目录对照上传_3301(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 目录对照撤销_3302(string 货号, string 品名, DataRow ItemRow)
	{
		string DataValue = "";
		string text = "目录对照撤销_3302【" + 货号 + "," + 品名 + "】";
		try
		{
			if (!InsureParaIn.目录对照撤销_3302(fixmedins_code, ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3302", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.目录对照撤销_3302(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药店预结算_2101(string 人员编号, string 参保地医保区划, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource, string 基本信息, string 签名信息)
	{
		string DataValue = "";
		string text = "药店预结算_2101";
		try
		{
			if (!InsureParaIn.药店预结算_2101(人员编号, 就诊凭证类型, 就诊凭证编号, 开始时间, 医疗费总额, 险种类型, 病种编码, 病种名称, 个人账户使用标志, 医疗类别, DataSource, 基本信息, 签名信息, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "2101", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药店预结算_2101(RetValue, ProCode, 参保地医保区划))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "医疗费总额,全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,个人现金支出,余额,个人账户共济支付金额", 0m);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["基金分项"], "符合政策范围金额,本次可支付限额金额,基金支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药店结算_2102(string BillNo, string 人员姓名, string 人员编号, string 参保地医保区划, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 发票号, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource, string 基本信息, string 签名信息)
	{
		string DataValue = "";
		string text = "药店结算_2102";
		try
		{
			if (!InsureParaIn.药店结算_2102(人员编号, 就诊凭证类型, 就诊凭证编号, 开始时间, 医疗费总额, 发票号, 险种类型, 病种编码, 病种名称, 个人账户使用标志, 医疗类别, DataSource, 基本信息, 签名信息, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!InsureExp_JSLog.Insert_JSInfo(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2102", text, msgid, "", "", 人员编号, 人员姓名, DataValue.Replace("\n", "").Replace("\r", "")))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "2102", DataValue))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", "3", RetValue.Replace("\n", "").Replace("\r", ""));
				return false;
			}
			if (!InsureParaOut.药店结算_2102(RetValue, ProCode, 参保地医保区划))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", "2", RetValue.Replace("\n", "").Replace("\r", ""));
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", "1", RetValue.Replace("\n", "").Replace("\r", ""));
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "医疗费总额,全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,个人现金支出,余额,个人账户共济支付金额", 0m);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["基金分项"], "符合政策范围金额,本次可支付限额金额,基金支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药店结算撤销_2103(string BillNo, string 人员姓名, string 人员编号, string 参保地医保区划, string 就诊ID, string 结算ID)
	{
		string DataValue = "";
		string text = "药店结算撤销_2103";
		try
		{
			if (!InsureParaIn.药店结算撤销_2103(结算ID, 就诊ID, 人员编号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!InsureExp_JSLog.Insert_JSInfo(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2103", text, msgid, 结算ID, 就诊ID, 人员编号, 人员姓名, DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "2103", DataValue))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", "3", RetValue);
				return false;
			}
			if (!InsureParaOut.药店结算撤销_2103(RetValue))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", "2", RetValue);
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", "1", RetValue);
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "医疗费总额,全自费金额,超限价自费费用,先行自付金额,符合政策范围金额,实际支付起付线,基本医疗保险统筹基金支出,基本医疗保险统筹基金支付比例,公务员医疗补助资金支出,企业补充医疗保险基金支出,居民大病保险资金支出,职工大额医疗费用补助基金支出,医疗救助基金支出,其他支出,基金支付总额,个人负担总金额,个人账户支出,个人现金支出,余额,个人账户共济支付金额", 0m);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["基金分项"], "符合政策范围金额,本次可支付限额金额,基金支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 冲正交易_2601(string 人员编号, string 原报文MsgID, string 原交易号码)
	{
		string DataValue = "";
		string text = "冲正交易_2601";
		try
		{
			if (!InsureParaIn.冲正交易_2601(人员编号, 原报文MsgID, 原交易号码, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "2601", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医执人员信息查询_5102(string 执业人员分类, string 人员证件类型, string 证件号码, string 执业人员姓名, string 执业人员代码)
	{
		string DataValue = "";
		string text = "医执人员信息查询_5102";
		try
		{
			if (!InsureParaIn.医执人员信息查询_5102(执业人员分类, 人员证件类型, 证件号码, 执业人员姓名, 执业人员代码, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5102", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医执人员信息查询_5102(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 结算信息查询_5203(string 人员编号, string 就诊ID, string 结算ID)
	{
		string DataValue = "";
		string text = "结算信息查询_5203";
		try
		{
			if (!InsureParaIn.结算信息查询_5203(人员编号, 结算ID, 就诊ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5203", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.结算信息查询_5203(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "余额,个人账户共济支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 费用明细查询_5204(string 人员编号, string 就诊ID, string 结算ID)
	{
		string DataValue = "";
		string text = "费用明细查询_5204";
		try
		{
			if (!InsureParaIn.费用明细查询_5204(人员编号, 结算ID, 就诊ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "5204", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.费用明细查询_5204(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品盘存_3501(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品盘存_3501【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品盘存_3501(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3501", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品库存变更_3502(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品库存变更_3502【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品库存变更_3502(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3502", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品采购_3503(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品采购_3503【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品采购_3503(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3503", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品采购退货_3504(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品采购退货_3504【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品采购退货_3504(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3504", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品销售_3505(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品销售_3505【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品销售_3505(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3505", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品销售退货_3506(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品销售退货_3506【" + ItemRow["定点医药机构目录编号"].ToString() + "," + ItemRow["定点医药机构目录名称"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品销售退货_3506(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3506", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 商品信息删除_3507(DataRow ItemRow)
	{
		string DataValue = "";
		string text = "商品信息删除_3507【" + ItemRow["定点医药机构批次流水号"].ToString() + "," + ItemRow["进销存数据类型"].ToString() + "】";
		try
		{
			if (!InsureParaIn.商品信息删除_3507(ItemRow, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3507", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医保电子凭证_6101(string 业务类型, string 设备类型, string 科室编号, string 科室名称, string 经办人ID, string 经办人, string 机构ID)
	{
		string DataValue = "";
		string text = "医保电子凭证_6101";
		try
		{
			if (!InsureParaIn.电子医保凭证_New(业务类型, 设备类型, 科室编号, 科室名称, 经办人ID, 经办人, 机构ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "6101", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子医保凭证_New(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医药机构费用结算对总账_3201(DataRow ItemRow, ref string RetCheck, ref string RetCheckMsg)
	{
		string DataValue = "";
		string text = "医药机构费用结算对总账_3201";
		try
		{
			if (!InsureParaIn.医药机构费用结算对总账_3201(ItemRow["险种"].ToString(), ItemRow["清算类别"].ToString(), ItemRow["结算经办机构"].ToString(), ItemRow["对账开始日期"].ToString(), ItemRow["对账结束日期"].ToString(), ItemRow["医疗费总额"].ToString(), ItemRow["基金支付总额"].ToString(), ItemRow["个人账户支付金额"].ToString(), ItemRow["定点医药机构结算笔数"].ToString(), ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3201", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医药机构费用结算对总账_3201(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			RetCheck = dsReturn.Tables[0].Rows[0]["对账结果"].ToString();
			RetCheckMsg = dsReturn.Tables[0].Rows[0]["对账结果说明"].ToString();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医药机构费用结算对总账_3201_输入参数(string 险种, string 清算类别, string 结算经办机构, string 对账开始日期, string 对账结束日期, string 医疗费总额, string 基金支付总额, string 个人账户支付金额, string 定点医药机构结算笔数, ref string RetCheck, ref string RetCheckMsg)
	{
		string DataValue = "";
		string text = "医药机构费用结算对总账_3201_输入参数";
		try
		{
			if (!InsureParaIn.医药机构费用结算对总账_3201(险种, 清算类别, 结算经办机构, 对账开始日期, 对账结束日期, 医疗费总额, 基金支付总额, 个人账户支付金额, 定点医药机构结算笔数, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3201", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医药机构费用结算对总账_3201(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			RetCheck = dsReturn.Tables[0].Rows[0]["对账结果"].ToString();
			RetCheckMsg = dsReturn.Tables[0].Rows[0]["对账结果说明"].ToString();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	private bool Create_3202_UpLoadFile(DataTable dtSale, ref string fileName)
	{
		string text = "明细对账_3202生成txt文件";
		try
		{
			LogHelper.WriteLog(text, "开始");
			string text2 = "[结算ID]\t[就诊ID]\t[人员编号]\t[医疗费总额]\t[基金支付总额]\t[个人账户支出]\t[退费结算标志]    ";
			fileName = ULoadFileUnZipPath + string.Format("3202_MXDZ_{0}.txt", DateTime.Now.ToString("yyyyMMdd"));
			string text3 = "";
			using (StreamWriter streamWriter = new StreamWriter(fileName))
			{
				foreach (DataRow row in dtSale.Rows)
				{
					text3 = text2;
					text3 = AccesserHelperUtils.ReplaceColumnNameSQL(text3, row);
					streamWriter.WriteLine(text3);
				}
				streamWriter.Close();
			}
			LogHelper.WriteLog(text, "结束");
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	private bool Acct_3202_Check(string 结算经办机构, string 文件查询号, string 对账开始日期, string 对账结束日期, string 医疗费总额, string 基金支付总额, string 现金支付金额, string 定点医药机构结算笔数, string 清算类别)
	{
		string DataValue = "";
		string text = "医药机构费用结算对明细账_3202";
		try
		{
			if (!InsureParaIn.医药机构费用结算对明细账_3202(结算经办机构, 文件查询号, 对账开始日期, 对账结束日期, 医疗费总额, 基金支付总额, 现金支付金额, 定点医药机构结算笔数, 清算类别, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3202", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医药机构费用结算对明细账_3202(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			文件查询号 = dsReturn.Tables[0].Rows[0]["文件查询号"].ToString();
			string text2 = dsReturn.Tables[0].Rows[0]["文件名称"].ToString();
			string 医药机构编号 = fixmedins_code;
			string text3 = "3202";
			string text4 = "明细对账";
			string RetFileName = "";
			if (!文件下载_9102(text + "文件查询号【" + 文件查询号 + "】文件名【" + text2 + "】下载", text3, text4, 文件查询号, text2, 医药机构编号, ref RetFileName))
			{
				return false;
			}
			if (!InsureParaOut.ReadDLoadFileRecord(text + "文件【" + RetFileName + "】读取", text3, text4, RetFileName))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = InsureParaOut.DLoadRecord.Copy();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医药机构费用结算对明细账_3202(DataRow MainRow, DataTable DataSource)
	{
		string fOprName = "明细对账3202";
		string fileName = "";
		string text = "";
		if (!Create_3202_UpLoadFile(DataSource, ref fileName))
		{
			return false;
		}
		string text2 = string.Format("3202_MXDZ_{0}.txt.zip", DateTime.Now.ToString("yyyyMMdd"));
		text = ULoadFilePath + text2;
		FileZipHelper.ZipFile(fileName, text);
		string 文件数据 = ReadFileToByte(text, text2);
		if (!文件上传_9101(fOprName, 文件数据, text2))
		{
			return false;
		}
		string 文件查询号 = dsReturn.Tables[0].Rows[0]["文件查询号"].ToString();
		string text3 = dsReturn.Tables[0].Rows[0]["文件名"].ToString();
		string text4 = fixmedins_code;
		if (!Acct_3202_Check(MainRow["结算经办机构"].ToString(), 文件查询号, MainRow["对账开始日期"].ToString(), MainRow["对账结束日期"].ToString(), MainRow["医疗费总额"].ToString(), MainRow["基金支付总额"].ToString(), MainRow["现金支付金额"].ToString(), MainRow["定点医药机构结算笔数"].ToString(), MainRow["清算类别"].ToString()))
		{
			return false;
		}
		return true;
	}

	public bool 医疗保障基金结算清单信息上传_4101(DataRow MainRow, DataSet DataSource, ref string JSBillNo)
	{
		string DataValue = "";
		string text = "医疗保障基金结算清单信息上传_4101";
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (DataColumn column in MainRow.Table.Columns)
			{
				dictionary.Add(column.ColumnName, MainRow[column].ToString());
			}
			if (!InsureParaIn.医疗保障基金结算清单信息上传_4101(dictionary, DataSource.Tables["基金分项"], DataSource.Tables["诊断信息"], DataSource.Tables["诊断信息"], DataSource.Tables["收费项目"], null, null, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "4101A", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医疗保障基金结算清单信息上传_4101(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			JSBillNo = dsReturn.Tables[0].Rows[0]["清单流水号"].ToString();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 结算信息撤销_90306(string 人员编号, string 结算ID)
	{
		string DataValue = "";
		string text = "结算信息撤销_90306";
		try
		{
			if (!InsureParaIn.结算信息撤销_90306(人员编号, 结算ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "90306", DataValue))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医疗保障基金结算清单信息状态修改_4102(DataTable DataSource)
	{
		string DataValue = "";
		string text = "医疗保障基金结算清单信息状态修改_4102";
		try
		{
			if (!InsureParaIn.医疗保障基金结算清单信息状态修改_4102(DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "4102", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医疗保障基金结算清单信息状态修改_4102(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 医疗保障基金结算清单信息查询_4103(string 人员编号, string 结算ID)
	{
		string DataValue = "";
		string text = "医疗保障基金结算清单信息查询_4103";
		try
		{
			if (!InsureParaIn.医疗保障基金结算清单信息查询_4103(人员编号, 结算ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "4103", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.医疗保障基金结算清单信息查询_4103(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 广州_签到_9001(string 登录账号, string 登录密码, string 省份代码)
	{
		string text = "广州_签到_9001";
		string DataValue = "";
		string text2 = "广州_签到_9001";
		sign_no = "";
		try
		{
			if (!InsureParaIn.广州_签到_9001(SubMac, SubIP, 登录账号, opter, 登录密码, 省份代码, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text2, "9001", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.广州_签到_9001(RetValue, ref sign_time, 省份代码, ref sign_no))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureParaIn.InputKey["签到流水号"] = sign_no;
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public string RX_GetWebURL(string APICode)
	{
		string text = "";
		text = ((!(objSystemProfile.ListKey["GDSSZ-ConnInfoCode"] == "1")) ? RX_WebURL : (RX_WebURL + APICode));
		if (ProCode == "4401")
		{
			switch (APICode)
			{
			default:
				if (!(APICode == "2203"))
				{
					break;
				}
				goto case "9001";
			case "9001":
			case "1101":
			case "1160":
			case "2201":
			case "2202":
				text = RX_WebURLJS + APICode;
				break;
			}
		}
		if (ProCode == "4403" && (APICode == "YDZF102" || APICode == "CFYYJG111"))
		{
			text = "http://phar-sz.gd.hsip.gov.cn/ebus/gdyb_api/prd/hsa/hgs/" + APICode;
		}
		LogHelper.WriteLog("请求地址：", text);
		return text;
	}

	public bool RX_WebAPI_Post(string FOprName, string APICode, string DataString)
	{
		if (!AllowRxPrescriptionReadOnly(FOprName, APICode)) return false;
		if (BlockRealTransactionInSimulation(FOprName, APICode)) return false;
		LogHelper.WriteLog(FOprName + "接口开始", string.Format("入参：{0}", DataString.Replace("\n", "").Replace("\r", "")));
		try
		{
			DB_inputInfo = DataString.Replace("\n", "").Replace("\r", "");
			frmPara.FShow(InputFlag: true, DataString);
			CreateHash(APICode);
			string text = ((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString();
			string text2 = Guid.NewGuid().ToString().Replace("-", "");
			string enCodeValue = "";
			if (!EncryptSHA256(FOprName, text + RX_SecreKey + text2 + text, ref enCodeValue))
			{
				return false;
			}
			string text3 = RX_GetWebURL(APICode);
			LogHelper.WriteLog("【接口加密参数】", "【RX_Passid】" + PassID + "【RX_SecreKey】" + RX_SecreKey);
			LogHelper.WriteLog(FOprName, "端口号：" + text3);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text3);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json;charset=UTF-8";
			httpWebRequest.Headers.Add("x-tif-paasid", RX_PassID);
			httpWebRequest.Headers.Add("x-tif-timestamp", text);
			httpWebRequest.Headers.Add("x-tif-nonce", text2);
			httpWebRequest.Headers.Add("x-tif-signature", enCodeValue);
			LogHelper.WriteLog("接口参数", "【RX_Passid】" + PassID + "【RX_timestamp】" + text + "【RX_nonce】" + text2 + "【RX_signature】" + enCodeValue);
			byte[] bytes = Encoding.UTF8.GetBytes(DataString);
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
			RetValue = streamReader.ReadToEnd();
			streamReader.Close();
			responseStream.Close();
			LogHelper.WriteLog(FOprName + "返回值", RetValue);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + " 异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			return false;
		}
	}

	public bool 获取人员详细信息_1160(string 人员编号, string 开始时间, string 医疗类别, string 持卡就诊基本信息, string 持卡就诊校验信息)
	{
		string DataValue = "";
		string text = "获取人员详细信息_1160";
		try
		{
			if (!InsureParaIn.获取人员详细信息_1160(人员编号, 开始时间, 医疗类别, 持卡就诊基本信息, 持卡就诊校验信息, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "1160", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.获取人员详细信息_1160(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方线下流转授权_CFYYJG101(string 人员证件类型, string 证件号码, string 电子凭证令牌, string 异地处方查询标志位, string 异地处方统筹区编号, string 参保地编号, string 姓名)
	{
		InitSignNo();
		string DataValue = "";
		string text = "电子处方线下流转授权_CFYYJG101";
		try
		{
			if (!InsureParaIn.电子处方线下流转授权_CFYYJG101(人员证件类型, 证件号码, 电子凭证令牌, 异地处方查询标志位, 异地处方统筹区编号, 参保地编号, 姓名, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG101", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方线下流转授权_CFYYJG101(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方二维码解码_CFYYJG102(string 电子处方二维码码值)
	{
		string DataValue = "";
		string text = "电子处方二维码解码_CFYYJG102";
		try
		{
			if (!InsureParaIn.电子处方二维码解码_CFYYJG102(电子处方二维码码值, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG102", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方二维码解码_CFYYJG102(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方线上流转令牌获取_CFYYJG103(string 医保处方编号, string 线上流转授权业务流水号, string 医保电子处方中心渠道应用ID)
	{
		string DataValue = "";
		string text = "电子处方线上流转令牌获取_CFYYJG103";
		try
		{
			if (!InsureParaIn.电子处方线上流转令牌获取_CFYYJG103(医保处方编号, 线上流转授权业务流水号, 医保电子处方中心渠道应用ID, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG103", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方线上流转令牌获取_CFYYJG103(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方下载_CFYYJG104(string 电子处方令牌, string 医保处方授权编号)
	{
		string DataValue = "";
		string text = "电子处方下载_CFYYJG104";
		try
		{
			if (!InsureParaIn.电子处方下载_CFYYJG104(电子处方令牌, 医保处方授权编号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG104", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方下载_CFYYJG104(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方信息核验_CFYYJG105(string 电子处方令牌, string 医保处方编号, string 处方追溯码, string 处方文件, string 异地处方查询标志位)
	{
		string DataValue = "";
		string text = "电子处方信息核验_CFYYJG105";
		try
		{
			if (!InsureParaIn.电子处方信息核验_CFYYJG105(电子处方令牌, 医保处方编号, 处方追溯码, 处方文件, 异地处方查询标志位, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG105", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方信息核验_CFYYJG105(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方药师审方信息上传_CFYYJG106(string 医保处方编号, string 电子处方令牌, string 审方药师电子凭证令牌, string 审方药师证件类型, string 审方药师证件号码, string 审方医保药师代码, string 审方药师姓名, string 处方审核理由, string 审核时间, string 处方审核状态代码, string 处方签名验签流水号)
	{
		string DataValue = "";
		string text = "电子处方药师审方信息上传_CFYYJG106";
		try
		{
			if (!InsureParaIn.电子处方药师审方信息上传_CFYYJG106(医保处方编号, 电子处方令牌, 审方药师电子凭证令牌, 审方药师证件类型, 审方药师证件号码, 审方医保药师代码, 审方药师姓名, 处方审核理由, 审核时间, 处方审核状态代码, 处方签名验签流水号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG106", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.电子处方药师审方信息上传_CFYYJG106(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品销售出库明细上传_CFYYJG107(string 医保处方编号, string 处方审核业务流水号, string 复核药师证件类型, string 复核药师证件号码, string 复核药师名称, string 配药人证件类型, string 配药人证件号码, string 配药人姓名, string 医疗保险结算标志位, string 现金支付总费用, DataTable DataSource)
	{
		string DataValue = "";
		string text = "药品销售出库明细上传_CFYYJG107";
		try
		{
			if (!InsureParaIn.药品销售出库明细上传_CFYYJG107(医保处方编号, 处方审核业务流水号, 复核药师证件类型, 复核药师证件号码, 复核药师名称, 配药人证件类型, 配药人证件号码, 配药人姓名, 医疗保险结算标志位, 现金支付总费用, DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG107", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药品销售出库明细上传_CFYYJG107(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品销售出库明细撤销_CFYYJG108(string 医保处方编号, string 医疗保险结算标志位, string 处方审核业务流水号)
	{
		string DataValue = "";
		string text = "药品销售出库明细撤销_CFYYJG108";
		try
		{
			if (!InsureParaIn.药品销售出库明细撤销_CFYYJG108(医保处方编号, 医疗保险结算标志位, 处方审核业务流水号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG108", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药品销售出库明细撤销_CFYYJG108(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品配送信息同步_CFYYJG109(string 医保处方编号, string 配送单业务编号, string 配送地址, string 配送距离, string 配送企业编码, string 配送企业名称, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话号码, string 状态编码, string 状态名称, string 状态描述, string 状态描述变更时间, string 配送员当前经度, string 配送员当前纬度, string 经纬度编码类型, string 收货人, string 收货人联系电话)
	{
		string DataValue = "";
		string text = "药品配送信息同步_CFYYJG109";
		try
		{
			if (!InsureParaIn.药品配送信息同步_CFYYJG109(医保处方编号, 配送单业务编号, 配送地址, 配送距离, 配送企业编码, 配送企业名称, 配送员证件类型, 配送员证件编号, 配送员姓名, 配送员电话号码, 状态编码, 状态名称, 状态描述, 状态描述变更时间, 配送员当前经度, 配送员当前纬度, 经纬度编码类型, 收货人, 收货人联系电话, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG109", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药品配送信息同步_CFYYJG109(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品配送签收确认_CFYYJG110(string 医保处方编号, string 配送单业务编号, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话号码, string 配送完成时间, string 状态描述, string 配送员当前经度, string 配送员当前纬度, string 经纬度编码类型, string 签收核验方式)
	{
		string DataValue = "";
		string text = "药品配送签收确认_CFYYJG110";
		try
		{
			if (!InsureParaIn.药品配送签收确认_CFYYJG110(医保处方编号, 配送单业务编号, 配送员证件类型, 配送员证件编号, 配送员姓名, 配送员电话号码, 配送完成时间, 状态描述, 配送员当前经度, 配送员当前纬度, 经纬度编码类型, 签收核验方式, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG110", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药品配送签收确认_CFYYJG110(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 获取电子处方访问令牌_CFYYJG111(string 就诊凭证类型, string 就诊凭证编号, string 人员证件类型, string 证件号码, string 人员姓名)
	{
		string DataValue = "";
		string text = "获取电子处方访问令牌_CFYYJG111";
		try
		{
			if (!InsureParaIn.获取电子处方访问令牌_CFYYJG111(就诊凭证类型, 就诊凭证编号, 人员证件类型, 证件号码, 人员姓名, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG111", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.获取电子处方访问令牌_CFYYJG111(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品追溯码四码对照信息查询_ZSMCJ003(string 版本号)
	{
		string DataValue = "";
		string text = "药品追溯码四码对照信息查询_ZSMCJ003";
		try
		{
			if (!InsureParaIn.药品追溯码四码对照信息查询_ZSMCJ003(版本号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "CFYYJG111", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药品追溯码四码对照信息查询_ZSMCJ003(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品追溯码四码对照信息查询_ZSMCJ003_JS(string 版本号)
	{
		string DataValue = "";
		string text = "药品追溯码四码对照信息查询_ZSMCJ003";
		try
		{
			if (!InsureParaIn.药品追溯码四码对照信息查询_ZSMCJ003(版本号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "ZSMCJ003", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.药品追溯码四码对照信息查询_ZSMCJ003(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_广东省签到_9001()
	{
		string text = "职工双通道_广东省签到_9001";
		string DataValue = "";
		string text2 = "职工双通道_广东省签到_9001";
		sign_no = "";
		try
		{
			if (!InsureParaIn.职工双通道_广东省签到_9001(SubMac, SubIP, opter, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text2, "9001", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.职工双通道_广东省签到_9001(RetValue, ref sign_time, ref rx_sign_no))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureParaIn.InputKey["职工签到流水号"] = rx_sign_no;
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_签到_9001(string 登录账号, string 登录密码)
	{
		string DataValue = "";
		string text = "职工双通道_签到_9001";
		try
		{
			if (!InsureParaIn.职工双通道_签到_9001(SubMac, SubIP, 登录账号, opter, 登录密码, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "9001", DataValue))
			{
				return false;
			}
			string sign_time = "";
			if (!InsureParaOut.职工双通道_签到_9001(RetValue, ref sign_time, ref rx_sign_no))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureParaIn.InputKey["职工签到流水号"] = rx_sign_no;
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_签退_9002()
	{
		string DataValue = "";
		string text = "职工双通道_签退_9002";
		try
		{
			if (!InsureParaIn.职工双通道_签退_9002(SubMac, SubIP, opter, sign_no, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "9002", DataValue))
			{
				return false;
			}
			string text2 = "";
			sign_no = "";
			InsureParaIn.InputKey["签到流水号"] = "";
			WriteRetLog();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_人员信息获取_1101(string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 开始时间, string 人员证件类型, string 证件号码, string 人员姓名)
	{
		string DataValue = "";
		string text = "职工双通道_人员信息获取_1101";
		try
		{
			if (!InsureParaIn.职工双通道_人员信息获取_1101(就诊凭证类型, 就诊凭证编号, 卡识别码, 开始时间, 人员证件类型, 证件号码, 人员姓名, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "1101", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.职工双通道_人员信息获取_1101(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_药店预结算_2101(string 人员编号, string 参保地医保区划, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource)
	{
		string DataValue = "";
		string text = "职工双通道_药店预结算_2101";
		try
		{
			if (!InsureParaIn.职工双通道_药店预结算_2101(人员编号, 就诊凭证类型, 就诊凭证编号, 开始时间, 医疗费总额, 险种类型, 病种编码, 病种名称, 个人账户使用标志, 医疗类别, DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "2101", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.职工双通道_药店预结算_2101(RetValue, ProCode))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "余额,个人账户共济支付金额,全自费金额,个人现金支出", 0m);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["基金分项"], "符合政策范围金额,本次可支付限额金额,基金支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_药店结算_2102(string BillNo, string 人员姓名, string 人员编号, string 参保地医保区划, string 就诊凭证类型, string 就诊凭证编号, string 开始时间, string 医疗费总额, string 发票号, string 险种类型, string 病种编码, string 病种名称, string 个人账户使用标志, string 医疗类别, DataTable DataSource)
	{
		string DataValue = "";
		string text = "职工双通道_药店结算_2102";
		try
		{
			if (!InsureParaIn.职工双通道_药店结算_2102(人员编号, 就诊凭证类型, 就诊凭证编号, 开始时间, 医疗费总额, 发票号, 险种类型, 病种编码, 病种名称, 个人账户使用标志, 医疗类别, DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!InsureExp_JSLog.Insert_JSInfo(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2102", text, msgid, "", "", 人员编号, 人员姓名, DataValue.Replace("\n", "").Replace("\r", "")))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "2102", DataValue))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", "3", RetValue.Replace("\n", "").Replace("\r", ""));
				return false;
			}
			if (!InsureParaOut.职工双通道_药店结算_2102(RetValue, ProCode))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", "2", RetValue.Replace("\n", "").Replace("\r", ""));
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "5", "1", RetValue.Replace("\n", "").Replace("\r", ""));
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "余额,个人账户共济支付金额,全自费金额,个人现金支出", 0m);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["基金分项"], "符合政策范围金额,本次可支付限额金额,基金支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工双通道_药店结算撤销_2103(string BillNo, string 人员姓名, string 人员编号, string 参保地医保区划, string 就诊ID, string 结算ID)
	{
		string DataValue = "";
		string text = "职工双通道_药店结算撤销_2103";
		try
		{
			if (!InsureParaIn.职工双通道_药店结算撤销_2103(结算ID, 就诊ID, 人员编号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!InsureExp_JSLog.Insert_JSInfo(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2103", text, msgid, 结算ID, 就诊ID, 人员编号, 人员姓名, DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "2103", DataValue))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", "3", RetValue);
				return false;
			}
			if (!InsureParaOut.职工双通道_药店结算撤销_2103(RetValue))
			{
				InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", "2", RetValue);
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			InsureExp_JSLog.Update_JSStatus(text, objAppCommon.Accesser, objAppCommon.LogInfo.OrgCode, BillNo, "7", "1", RetValue);
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["结算信息"], "余额,个人账户共济支付金额", 0m);
			DataTableUtils.EmpStringToDefaultValue(dsReturn.Tables["基金分项"], "符合政策范围金额,本次可支付限额金额,基金支付金额", 0m);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 粤医保库存上传_YDZF102(DataTable DataSource)
	{
		string DataValue = "";
		string text = "粤医保库存上传_YDZF102";
		try
		{
			if (!InsureParaIn.粤医保库存上传_YDZF102(DataSource, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!RX_WebAPI_Post(text, "YDZF102", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.粤医保库存上传_YDZF102(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 明细审核分析服务(string 交易编号, Dictionary<string, string> Listobject, DataTable operationData, DataTable prescriptionData, DataTable diagnosisData)
	{
		string DataValue = "";
		string text = "【" + 交易编号 + "】明细审核事中分析服务";
		try
		{
			if (!InsureParaIn.明细审核分析服务(交易编号, ref DataValue, Listobject, operationData, prescriptionData, diagnosisData))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, 交易编号, DataValue))
			{
				return false;
			}
			if (!InsureParaOut.明细审核分析服务(RetValue, 交易编号))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			WriteRetLog();
			FYearPeriodUtils.AddMsgID_FYearPeriod(msgid, sign_no, dsReturn);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 事前提醒服务反馈服务(string 交易编号, DataTable dtResult, string 处理方式, string 处理原因)
	{
		string DataValue = "";
		string text = "【" + 交易编号 + "】事前提醒服务反馈服务";
		try
		{
			if (!InsureParaIn.事前提醒反馈服务(交易编号, dtResult, 处理方式, 处理原因, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, 交易编号, DataValue))
			{
				return false;
			}
			if (!InsureParaOut.事前提醒服务反馈服务3103(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 个账支付回写_90514(string 人员编号, string 就诊凭证类型, string 就诊凭证编号, string 医保结算ID, string 个人支付金额, string 现金支付金额, string 社保卡识别码, string 社保卡号, string 社保卡版本号)
	{
		string DataValue = "";
		string text = "个账支付回写_90514";
		try
		{
			if (!InsureParaIn.个账支付回写_90514(人员编号, 就诊凭证类型, 就诊凭证编号, 医保结算ID, 个人支付金额, 现金支付金额, 社保卡识别码, 社保卡号, 社保卡版本号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "90514", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.Check_NoRetValue(text, RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 提取异地清分明细_3260(string 结算年度, string 结算月份, string 开始行数, ref string 总行数)
	{
		dsReturn = new DataSet();
		string DataValue = "";
		string text = "提取异地清分明细_3260";
		try
		{
			if (!InsureParaIn.提取异地清分明细_3260(结算年度, 结算月份, 开始行数, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3260", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.提取异地清分明细_3260(RetValue, ref 总行数))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = InsureParaOut.NameRecord.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 异地清分结果确认_3261(string 结算年度, string 结算月份, string 总行数, DataTable YDTable)
	{
		string DataValue = "";
		string text = "异地清分结果确认_3261";
		try
		{
			if (!InsureParaIn.异地清分结果确认_3261(结算年度, 结算月份, 总行数, YDTable, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3261", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.异地清分结果确认_3261(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 异地清分结果确认回退_3262(string 结算年度, string 结算月份, string 原交易流水号)
	{
		string DataValue = "";
		string text = "异地清分结果确认回退_3262";
		try
		{
			if (!InsureParaIn.异地清分结果确认回退_3262(结算年度, 结算月份, 原交易流水号, ref DataValue))
			{
				ErrorMsg = InsureParaIn.ErrorMsg;
				return false;
			}
			if (!((Client_Base)this).WebAPI_Post(text, "3262", DataValue))
			{
				return false;
			}
			if (!InsureParaOut.异地清分结果确认回退_3262(RetValue))
			{
				ErrorMsg = InsureParaOut.ErrorMsg;
				return false;
			}
			dsReturn = new DataSet();
			dsReturn = InsureParaOut.NameRecord.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}
}
