using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Drug.AppUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Drug.AppWin.Insurance;

public class ReadICAPI
{
	public static bool InitFlag = false;

	public static string ErrorMsg = "";

	[DllImport("SSCard.dll", EntryPoint = "Init")]
	private static extern int DLL_Init(string url, string user);

	[DllImport("SSCard.dll", EntryPoint = "ReadCardBas")]
	private static extern int DLL_ReadCardBas(StringBuilder pOutBuff, int nOutBuffLen, StringBuilder pSignBuff, int nSignBuffLen);

	[DllImport("SSCard.dll", EntryPoint = "VerifyPIN")]
	private static extern int DLL_VerifyPIN(StringBuilder pOutBuff, int nOutBuffLen);

	[DllImport("SSCard.dll", EntryPoint = "ChangePIN")]
	private static extern int DLL_ChangePIN(StringBuilder pOutBuff, int nOutBuffLen);

	[DllImport("SSCard.dll", EntryPoint = "ReadSFZ")]
	private static extern int DLL_ReadSFZ(StringBuilder pOutBuff, int nOutBuffLen, StringBuilder pSignBuff, int nSignBuffLen);

	[DllImport("SSCard.dll", EntryPoint = "GetQRBase")]
	private static extern int DLL_GetQRBase(int nTimeout, StringBuilder pOutBuff, int nOutBuffLen, StringBuilder pSignBuff, int nSignBuffLen);

	[DllImport("NationECCode.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern IntPtr NationEcTrans(StringBuilder strUrl, StringBuilder InData, StringBuilder OutData);

	[DllImport("Des.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int vDesx([MarshalAs(UnmanagedType.LPStr)] StringBuilder sMode, [MarshalAs(UnmanagedType.LPStr)] StringBuilder psSource, [MarshalAs(UnmanagedType.LPStr)] StringBuilder psKey, [MarshalAs(UnmanagedType.LPStr)] StringBuilder psResult);

	[DllImport("sgybdll.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int GDSYBTrans([MarshalAs(UnmanagedType.LPStr)] StringBuilder appname, [MarshalAs(UnmanagedType.LPStr)] StringBuilder transid, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stime, [MarshalAs(UnmanagedType.LPStr)] StringBuilder sjsondata, [MarshalAs(UnmanagedType.LPStr)] StringBuilder outdata);

	[DllImport("SSCard.dll", EntryPoint = "ReadCardBasGZ")]
	private static extern int DLL_ReadCardBasGZ(StringBuilder pOutBuff, int nOutBuffLen, StringBuilder pSignBuff, int nSignBuffLen);

	public static bool Init(string WebURL, string UserAreaInfo)
	{
		string text = "IC读卡初始化";
		string text2 = "";
		int num = 0;
		try
		{
			num = DLL_Init(WebURL, UserAreaInfo);
			text2 = num switch
			{
				0 => "返回值：" + num + "   初始化成功", 
				1 => "返回值：" + num + "   初始化成功，需要重启程序", 
				_ => "返回值：" + num + "   初始化失败", 
			};
			LogHelper.WriteLog(text, text2);
			if (num != 0)
			{
				ErrorMsg = text2;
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

	public static bool DesData(string DesItemName, string DataValue, ref string ReturnValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder(8000);
		stringBuilder.Append("7");
		stringBuilder2.Append(DataValue);
		stringBuilder3.Append("6F9547EFDC7647ED9917E7E5E752F8E7");
		string text = "解密项目【" + DesItemName + "】";
		int num = vDesx(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4);
		if (num != 0)
		{
			ErrorMsg = "解密项目【" + DesItemName + "】失败：" + stringBuilder4.ToString();
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		ReturnValue = stringBuilder4.ToString();
		return true;
	}

	public static bool ReadCardBas(Dictionary<string, string> ParaList)
	{
		int num = 5000;
		int num2 = 5000;
		StringBuilder stringBuilder = new StringBuilder(num);
		StringBuilder stringBuilder2 = new StringBuilder(num2);
		int num3 = 0;
		string text = "";
		string text2 = "IC读卡";
		ParaList.Clear();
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
		ParaList.Add("签名信息", "");
		try
		{
			num3 = DLL_ReadCardBas(stringBuilder, num, stringBuilder2, num2);
			text = "返回值：" + num3 + " 返回信息：" + stringBuilder.ToString() + " 就诊登记许可：" + stringBuilder2.ToString();
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder.ToString();
			ParaList["签名信息"] = stringBuilder2.ToString();
			if (num3 != 0)
			{
				ErrorMsg = text2 + "读卡失败：" + stringBuilder.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder.ToString().Split(new char[1] { '|' });
			if (array.Length >= 1)
			{
				ParaList["行政区划代码"] = array[0];
			}
			if (array.Length >= 2)
			{
				ParaList["社会保障号码"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["卡号"] = array[2];
			}
			if (array.Length >= 4)
			{
				ParaList["卡识别码"] = array[3];
			}
			if (array.Length >= 5)
			{
				ParaList["姓名"] = array[4];
			}
			if (array.Length >= 6)
			{
				ParaList["卡复位信息"] = array[5];
			}
			if (array.Length >= 7)
			{
				ParaList["规范版本"] = array[6];
			}
			if (array.Length >= 8)
			{
				ParaList["发卡日期"] = array[7];
			}
			if (array.Length >= 9)
			{
				ParaList["卡有效期"] = array[8];
			}
			if (array.Length >= 10)
			{
				ParaList["终端机编号"] = array[9];
			}
			if (array.Length >= 11)
			{
				ParaList["终端设备号"] = array[10];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool ReadCardBasZQ(Dictionary<string, string> ParaList)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder(8000);
		stringBuilder.Append("02");
		stringBuilder2.Append("01");
		stringBuilder3.Append(DateTime.Now.ToString("yyyyMMddhhmmss"));
		JObject val = new JObject();
		val.Add("needbalance", JToken.op_Implicit("N"));
		stringBuilder4.Append(((JToken)val).ToString((Formatting)0, new JsonConverter[0]));
		int num = 0;
		string text = "";
		string text2 = "IC读卡";
		ParaList.Clear();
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
		ParaList.Add("签名信息", "");
		try
		{
			LogHelper.WriteLog("读卡输入参数：", "【AppName:" + stringBuilder.ToString() + "】【TranID:" + stringBuilder2.ToString() + "】【Time:" + stringBuilder3.ToString() + "】【JsonData:" + stringBuilder4.ToString() + "】");
			num = GDSYBTrans(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder5);
			text = "返回值：" + num + " 返回信息：" + stringBuilder5.ToString();
			LogHelper.WriteLog("读卡输出参数：", text);
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder5.ToString();
			if (num != 0)
			{
				ErrorMsg = text2 + "读卡失败：" + stringBuilder5.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder5.ToString().Trim().Split(new char[1] { '|' });
			string ReturnValue = "";
			if (array.Length >= 1)
			{
				ParaList["行政区划代码"] = array[0];
			}
			if (array.Length >= 2)
			{
				if (!DesData("社会保障号码", array[1], ref ReturnValue))
				{
					return false;
				}
				ParaList["社会保障号码"] = ReturnValue;
			}
			if (array.Length >= 3)
			{
				if (!DesData("卡号", array[2], ref ReturnValue))
				{
					return false;
				}
				ParaList["卡号"] = ReturnValue;
			}
			if (array.Length >= 4)
			{
				ParaList["卡识别码"] = array[3];
			}
			if (array.Length >= 5)
			{
				ParaList["姓名"] = array[4];
			}
			if (array.Length >= 6)
			{
				ParaList["卡复位信息"] = array[5];
			}
			if (array.Length >= 7)
			{
				ParaList["规范版本"] = array[6];
			}
			if (array.Length >= 8)
			{
				ParaList["发卡日期"] = array[7];
			}
			if (array.Length >= 9)
			{
				ParaList["卡有效期"] = array[8];
			}
			if (array.Length >= 10)
			{
				ParaList["终端机编号"] = array[9];
			}
			if (array.Length >= 11)
			{
				ParaList["终端设备号"] = array[10];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool ReadCardBasZH(Dictionary<string, string> ParaList)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder(8000);
		stringBuilder.Append("02");
		stringBuilder2.Append("01");
		stringBuilder3.Append(DateTime.Now.ToString("yyyyMMddhhmmss"));
		JObject val = new JObject();
		val.Add("needbalance", JToken.op_Implicit("N"));
		stringBuilder4.Append(((JToken)val).ToString((Formatting)0, new JsonConverter[0]));
		int num = 0;
		string text = "";
		string text2 = "IC读卡";
		ParaList.Clear();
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
		ParaList.Add("签名信息", "");
		try
		{
			LogHelper.WriteLog("读卡输入参数：", "【AppName:" + stringBuilder.ToString() + "】【TranID:" + stringBuilder2.ToString() + "】【Time:" + stringBuilder3.ToString() + "】【JsonData:" + stringBuilder4.ToString() + "】");
			num = GDSYBTrans(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder5);
			text = "返回值：" + num + " 返回信息：" + stringBuilder5.ToString();
			LogHelper.WriteLog("读卡输出参数：", text);
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder5.ToString();
			if (num != 0)
			{
				ErrorMsg = text2 + "读卡失败：" + stringBuilder5.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder5.ToString().Trim().Split(new char[1] { '|' });
			string text3 = "";
			if (array.Length >= 1)
			{
				ParaList["行政区划代码"] = array[0];
			}
			if (array.Length >= 2)
			{
				ParaList["社会保障号码"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["卡号"] = array[2];
			}
			if (array.Length >= 4)
			{
				ParaList["卡识别码"] = array[3];
			}
			if (array.Length >= 5)
			{
				ParaList["姓名"] = array[4];
			}
			if (array.Length >= 6)
			{
				ParaList["卡复位信息"] = array[5];
			}
			if (array.Length >= 7)
			{
				ParaList["规范版本"] = array[6];
			}
			if (array.Length >= 8)
			{
				ParaList["发卡日期"] = array[7];
			}
			if (array.Length >= 9)
			{
				ParaList["卡有效期"] = array[8];
			}
			if (array.Length >= 10)
			{
				ParaList["终端机编号"] = array[9];
			}
			if (array.Length >= 11)
			{
				ParaList["终端设备号"] = array[10];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool ReadCardBasGZ(Dictionary<string, string> ParaList)
	{
		int num = 5000;
		int num2 = 5000;
		StringBuilder stringBuilder = new StringBuilder(num);
		StringBuilder stringBuilder2 = new StringBuilder(num2);
		int num3 = 0;
		string text = "";
		string text2 = "IC读卡";
		ParaList.Clear();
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
		ParaList.Add("签名信息", "");
		try
		{
			num3 = DLL_ReadCardBasGZ(stringBuilder, num, stringBuilder2, num2);
			text = "返回值：" + num3 + " 返回信息：" + stringBuilder.ToString() + " 就诊登记许可：" + stringBuilder2.ToString();
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder.ToString();
			ParaList["签名信息"] = stringBuilder2.ToString();
			if (num3 != 0)
			{
				ErrorMsg = text2 + "读卡失败：" + stringBuilder.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder.ToString().Split(new char[1] { '|' });
			if (array.Length >= 1)
			{
				ParaList["行政区划代码"] = array[0];
			}
			if (array.Length >= 2)
			{
				ParaList["社会保障号码"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["卡号"] = array[2];
			}
			if (array.Length >= 4)
			{
				ParaList["卡识别码"] = array[3];
			}
			if (array.Length >= 5)
			{
				ParaList["姓名"] = array[4];
			}
			if (array.Length >= 6)
			{
				ParaList["卡复位信息"] = array[5];
			}
			if (array.Length >= 7)
			{
				ParaList["规范版本"] = array[6];
			}
			if (array.Length >= 8)
			{
				ParaList["发卡日期"] = array[7];
			}
			if (array.Length >= 9)
			{
				ParaList["卡有效期"] = array[8];
			}
			if (array.Length >= 10)
			{
				ParaList["终端机编号"] = array[9];
			}
			if (array.Length >= 11)
			{
				ParaList["终端设备号"] = array[10];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool VerifyPin()
	{
		int num = 0;
		string text = "";
		string text2 = "校验社保卡PIN码";
		int num2 = 1024;
		StringBuilder stringBuilder = new StringBuilder(num2);
		try
		{
			num = DLL_VerifyPIN(stringBuilder, num2);
			if (num == 0)
			{
				text = "返回值：" + num + "   成功";
				LogHelper.WriteLog(text2, text);
				return true;
			}
			text = text2 + "返回值：" + num + "  失败:" + stringBuilder.ToString();
			LogHelper.WriteLog(text2, text);
			ErrorMsg = text;
			return false;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + " 异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool ChangePin()
	{
		int num = 0;
		string text = "";
		string text2 = "修改社保卡PIN码";
		int num2 = 1024;
		StringBuilder stringBuilder = new StringBuilder(num2);
		try
		{
			num = DLL_ChangePIN(stringBuilder, num2);
			if (num == 0)
			{
				text = "返回值：" + num + "   成功";
				LogHelper.WriteLog(text2, text);
				return true;
			}
			text = text2 + "返回值：" + num + "  失败:" + stringBuilder.ToString();
			LogHelper.WriteLog(text2, text);
			ErrorMsg = text;
			return false;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + " 异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool ReadSFZ(Dictionary<string, string> ParaList)
	{
		int num = 5120;
		int num2 = 5120;
		StringBuilder stringBuilder = new StringBuilder(num);
		StringBuilder stringBuilder2 = new StringBuilder(num2);
		int num3 = 0;
		string text = "";
		string text2 = "读身份证信息";
		ParaList.Clear();
		ParaList.Add("公民身份号码", "");
		ParaList.Add("姓名", "");
		ParaList.Add("性别", "");
		ParaList.Add("民族", "");
		ParaList.Add("出生日期", "");
		ParaList.Add("户籍地址", "");
		ParaList.Add("签发机构", "");
		ParaList.Add("有效期", "");
		ParaList.Add("照片", "");
		ParaList.Add("输出参数", "");
		ParaList.Add("签名信息", "");
		try
		{
			num3 = DLL_ReadSFZ(stringBuilder, num, stringBuilder2, num2);
			text = "返回值：" + num3 + " 返回信息：" + stringBuilder.ToString() + " 就诊登记许可：" + stringBuilder2.ToString();
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder.ToString();
			ParaList["签名信息"] = stringBuilder2.ToString();
			if (num3 != 0)
			{
				ErrorMsg = text2 + " 失败：" + stringBuilder.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder.ToString().Trim().Split(new char[1] { '^' });
			if (array.Length >= 1)
			{
				ParaList["公民身份号码"] = array[0];
			}
			if (array.Length >= 2)
			{
				ParaList["姓名"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["性别"] = array[3];
			}
			if (array.Length >= 4)
			{
				ParaList["民族"] = array[4];
			}
			if (array.Length >= 5)
			{
				ParaList["出生日期"] = array[5];
			}
			if (array.Length >= 6)
			{
				ParaList["户籍地址"] = array[6];
			}
			if (array.Length >= 7)
			{
				ParaList["签发机构"] = array[7];
			}
			if (array.Length >= 8)
			{
				ParaList["有效期"] = array[8];
			}
			if (array.Length >= 9)
			{
				ParaList["照片"] = array[9];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool GetQRBase(ref string DataEWM, ref string DSignInfo)
	{
		int nTimeout = 10;
		int num = 0;
		string text = "";
		string text2 = "读取二维码信息";
		int num2 = 1024;
		int num3 = 2048;
		StringBuilder stringBuilder = new StringBuilder(num2);
		StringBuilder stringBuilder2 = new StringBuilder(num3);
		try
		{
			num = DLL_GetQRBase(nTimeout, stringBuilder, num2, stringBuilder2, num3);
			if (num == 0)
			{
				text = "返回值：" + num + "  成功 二维码：" + stringBuilder.ToString();
				LogHelper.WriteLog(text2, text);
				DataEWM = stringBuilder.ToString();
				DSignInfo = stringBuilder2.ToString();
				return true;
			}
			text = text2 + "返回值：" + num + "  失败:" + stringBuilder.ToString();
			LogHelper.WriteLog(text2, text);
			ErrorMsg = text;
			return false;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + " 异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool GetQRBase(string AppKeyCode, string AppKeyName, string DZPZWebURL, Dictionary<string, string> ParaList)
	{
		string DataValue = "";
		if (!InsureParaIn.电子医保凭证("02121", "0", AppKeyCode, "内科", AppKeyCode, AppKeyCode, AppKeyCode, ref DataValue))
		{
			ErrorMsg = InsureParaIn.ErrorMsg;
			return false;
		}
		StringBuilder inData = new StringBuilder(DataValue);
		StringBuilder stringBuilder = new StringBuilder(4096);
		StringBuilder strUrl = new StringBuilder(DZPZWebURL);
		IntPtr ptr = NationEcTrans(strUrl, inData, stringBuilder);
		string text = Marshal.PtrToStringAnsi(ptr);
		LogHelper.WriteLog("【电子凭证出参】", text);
		if (text != "0000")
		{
			ErrorMsg = "电子凭证出错-00:" + text;
			return false;
		}
		LogHelper.WriteLog("【电子凭证出参-outputInfo】", stringBuilder.ToString());
		if (!InsureParaOut.电子医保凭证("01", stringBuilder.ToString(), ParaList))
		{
			ErrorMsg = "电子凭证出错-01:" + InsureParaOut.ErrorMsg;
			return false;
		}
		return true;
	}

	public static bool ReadIC(string WebURL, string AreaInfo, Dictionary<string, string> ParaList)
	{
		if (!InitFlag)
		{
			LogHelper.WriteLog("读卡初始化地址", WebURL + "||" + AreaInfo);
			if (!Init(WebURL, AreaInfo))
			{
				return false;
			}
		}
		InitFlag = true;
		if (!ReadCardBas(ParaList))
		{
			return false;
		}
		return true;
	}

	public static bool ReadICGZ(string WebURL, string AreaInfo, Dictionary<string, string> ParaList)
	{
		if (!InitFlag)
		{
			LogHelper.WriteLog("读卡初始化地址", WebURL + "||" + AreaInfo);
			if (!Init(WebURL, AreaInfo))
			{
				return false;
			}
		}
		InitFlag = true;
		if (!ReadCardBasGZ(ParaList))
		{
			return false;
		}
		return true;
	}

	public static bool ReadICZQ(string WebURL, string AreaInfo, Dictionary<string, string> ParaList)
	{
		if (!ReadCardBasZQ(ParaList))
		{
			return false;
		}
		return true;
	}

	public static bool ReadSFZZQ(Dictionary<string, string> ParaList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder(8000);
		stringBuilder.Append("02");
		stringBuilder2.Append("05");
		stringBuilder3.Append(DateTime.Now.ToString("yyyyMMddhhmmss"));
		int num = 0;
		string text = "";
		string text2 = "读身份证信息";
		ParaList.Clear();
		ParaList.Add("公民身份号码", "");
		ParaList.Add("姓名", "");
		ParaList.Add("性别", "");
		ParaList.Add("民族", "");
		ParaList.Add("出生日期", "");
		ParaList.Add("户籍地址", "");
		ParaList.Add("签发机构", "");
		ParaList.Add("有效期", "");
		ParaList.Add("照片", "");
		ParaList.Add("输出参数", "");
		ParaList.Add("签名信息", "");
		try
		{
			LogHelper.WriteLog(text2 + "输入参数：", "【AppName:" + stringBuilder.ToString() + "】【TranID:" + stringBuilder2.ToString() + "】【Time:" + stringBuilder3.ToString() + "】【JsonData:" + stringBuilder4.ToString() + "】");
			num = GDSYBTrans(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder5);
			text = "返回值：" + num + " 返回信息：" + stringBuilder5.ToString();
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder5.ToString();
			if (num != 0)
			{
				ErrorMsg = text2 + " 失败：" + stringBuilder5.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder5.ToString().Trim().Split(new char[1] { '^' });
			string ReturnValue = "";
			if (array.Length >= 1)
			{
				if (!DesData("公民身份号码", array[0], ref ReturnValue))
				{
					return false;
				}
				ParaList["公民身份号码"] = ReturnValue;
			}
			if (array.Length >= 2)
			{
				ParaList["姓名"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["性别"] = array[3];
			}
			if (array.Length >= 4)
			{
				ParaList["民族"] = array[4];
			}
			if (array.Length >= 5)
			{
				ParaList["出生日期"] = array[5];
			}
			if (array.Length >= 6)
			{
				ParaList["户籍地址"] = array[6];
			}
			if (array.Length >= 7)
			{
				ParaList["签发机构"] = array[7];
			}
			if (array.Length >= 8)
			{
				ParaList["有效期"] = array[8];
			}
			if (array.Length >= 9)
			{
				ParaList["照片"] = array[9];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool GetQRBaseZQ(ref string DataEWM, ref string DSignInfo)
	{
		string text = "读取电子医保凭证";
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder(8000);
		stringBuilder.Append("02");
		stringBuilder2.Append("40");
		stringBuilder3.Append(DateTime.Now.ToString("yyyyMMddhhmmss"));
		int num = 0;
		string text2 = "";
		try
		{
			LogHelper.WriteLog(text + "输入参数：", "【AppName:" + stringBuilder.ToString() + "】【TranID:" + stringBuilder2.ToString() + "】【Time:" + stringBuilder3.ToString() + "】【JsonData:" + stringBuilder4.ToString() + "】");
			num = GDSYBTrans(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder5);
			if (num == 0)
			{
				text2 = "返回值：" + num + "  成功 二维码：" + stringBuilder5.ToString();
				LogHelper.WriteLog(text, text2);
				DataEWM = stringBuilder5.ToString();
				return true;
			}
			text2 = text + "返回值：" + num + "  失败:" + stringBuilder5.ToString();
			LogHelper.WriteLog(text, text2);
			ErrorMsg = text2;
			return false;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public static bool ReadICZH(string WebURL, string AreaInfo, Dictionary<string, string> ParaList)
	{
		if (!ReadCardBasZH(ParaList))
		{
			return false;
		}
		return true;
	}

	public static bool ReadSFZZH(Dictionary<string, string> ParaList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder(8000);
		stringBuilder.Append("02");
		stringBuilder2.Append("05");
		stringBuilder3.Append(DateTime.Now.ToString("yyyyMMddhhmmss"));
		int num = 0;
		string text = "";
		string text2 = "读身份证信息";
		ParaList.Clear();
		ParaList.Add("公民身份号码", "");
		ParaList.Add("姓名", "");
		ParaList.Add("性别", "");
		ParaList.Add("民族", "");
		ParaList.Add("出生日期", "");
		ParaList.Add("户籍地址", "");
		ParaList.Add("签发机构", "");
		ParaList.Add("有效期", "");
		ParaList.Add("照片", "");
		ParaList.Add("输出参数", "");
		ParaList.Add("签名信息", "");
		try
		{
			LogHelper.WriteLog(text2 + "输入参数：", "【AppName:" + stringBuilder.ToString() + "】【TranID:" + stringBuilder2.ToString() + "】【Time:" + stringBuilder3.ToString() + "】【JsonData:" + stringBuilder4.ToString() + "】");
			num = GDSYBTrans(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder5);
			text = "返回值：" + num + " 返回信息：" + stringBuilder5.ToString();
			LogHelper.WriteLog(text2, text);
			ParaList["输出参数"] = stringBuilder5.ToString();
			if (num != 0)
			{
				ErrorMsg = text2 + " 失败：" + stringBuilder5.ToString();
				LogHelper.WriteLog(text2, ErrorMsg);
				return false;
			}
			string[] array = stringBuilder5.ToString().Trim().Split(new char[1] { '^' });
			if (array.Length >= 1)
			{
				ParaList["公民身份号码"] = array[0];
			}
			if (array.Length >= 2)
			{
				ParaList["姓名"] = array[1];
			}
			if (array.Length >= 3)
			{
				ParaList["性别"] = array[3];
			}
			if (array.Length >= 4)
			{
				ParaList["民族"] = array[4];
			}
			if (array.Length >= 5)
			{
				ParaList["出生日期"] = array[5];
			}
			if (array.Length >= 6)
			{
				ParaList["户籍地址"] = array[6];
			}
			if (array.Length >= 7)
			{
				ParaList["签发机构"] = array[7];
			}
			if (array.Length >= 8)
			{
				ParaList["有效期"] = array[8];
			}
			if (array.Length >= 9)
			{
				ParaList["照片"] = array[9];
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text2 + "异常：" + ex.Message;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
	}

	public static bool GetQRBaseZH(ref string DataEWM, ref string DSignInfo)
	{
		string text = "读取电子医保凭证";
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		StringBuilder stringBuilder5 = new StringBuilder(8000);
		stringBuilder.Append("02");
		stringBuilder2.Append("40");
		stringBuilder3.Append(DateTime.Now.ToString("yyyyMMddhhmmss"));
		int num = 0;
		string text2 = "";
		try
		{
			LogHelper.WriteLog(text + "输入参数：", "【AppName:" + stringBuilder.ToString() + "】【TranID:" + stringBuilder2.ToString() + "】【Time:" + stringBuilder3.ToString() + "】【JsonData:" + stringBuilder4.ToString() + "】");
			num = GDSYBTrans(stringBuilder, stringBuilder2, stringBuilder3, stringBuilder4, stringBuilder5);
			if (num == 0)
			{
				text2 = "返回值：" + num + "  成功 二维码：" + stringBuilder5.ToString();
				LogHelper.WriteLog(text, text2);
				DataEWM = stringBuilder5.ToString();
				return true;
			}
			text2 = text + "返回值：" + num + "  失败:" + stringBuilder5.ToString();
			LogHelper.WriteLog(text, text2);
			ErrorMsg = text2;
			return false;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}
}
