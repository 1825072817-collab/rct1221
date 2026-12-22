using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using Drug.AppUtils;
using Newtonsoft.Json;

namespace Drug.AppWin.Insurance;

public class POSTransAPI_4407_4401
{
	public string ErrMsg = "";

	public string ErrorMsg = "";

	public static StringBuilder sappname = new StringBuilder();

	public static StringBuilder stransid = new StringBuilder();

	public static StringBuilder stime = new StringBuilder();

	public static StringBuilder sjsondata = new StringBuilder();

	public static StringBuilder setDizhi = new StringBuilder();

	public static StringBuilder outdata = new StringBuilder(10240);

	[DllImport("loyalty_driver.dll", EntryPoint = "InitCommParam")]
	private static extern void ZN_InitCommParam(int iPortId, string psPortString, int iTimeout, int iPrtLogFlag);

	[DllImport("loyalty_driver.dll", EntryPoint = "PosProcess")]
	private static extern int ZN_PosProcess(char cTranType, int lAmount, StringBuilder psRspInfo, int iTimeout);

	[DllImport("loyalty_ct_driver.dll", EntryPoint = "InitCommParam")]
	private static extern int CT_InitCommParam(int iPortId, string psPortString, int iTimeout, int iPrtLogFlag);

	[DllImport("loyalty_ct_driver.dll", EntryPoint = "PosProcess")]
	private static extern int CT_PosProcess(char cTranType, int lAmount, StringBuilder psRspInfo);

	[DllImport("MisPos.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern int MyMisPos2([MarshalAs(UnmanagedType.LPStr)] StringBuilder sappname, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stransid, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stime, [MarshalAs(UnmanagedType.LPStr)] StringBuilder sjsondata, [MarshalAs(UnmanagedType.LPStr)] StringBuilder setDizhi, [MarshalAs(UnmanagedType.LPStr)] StringBuilder outdata);

	public bool PosProcess(char cTranType, int lAmount, string RspInfo, int Com, string posType, Dictionary<string, string> ReturnValueKeyPairs)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			StringBuilder stringBuilder = new StringBuilder(10240);
			if (cTranType == '1')
			{
				stringBuilder.Append(RspInfo);
			}
			LogHelper.WriteLog("POS交易开始", posType.ToString() + "=>" + ((cTranType == '0') ? "消费" : "撤销") + "=>串口号：" + Com + "=>金额：" + lAmount + "（分）=>原交易凭证：" + stringBuilder.ToString().Trim());
			if (posType == "0")
			{
				if (!CT_PosProcess(cTranType, Com, lAmount, stringBuilder, ReturnValueKeyPairs))
				{
					return false;
				}
			}
			else if (!ZN_PosProcess(cTranType, lAmount, stringBuilder, ReturnValueKeyPairs))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Pos 交易异常：" + ex.Message);
			return false;
		}
	}

	public bool CT_PosProcess(char cTranType, int cCom, int lAmount, StringBuilder psRspInfo, Dictionary<string, string> ReturnValueKeyPairs)
	{
		string text = "传统POS机";
		try
		{
			int num = CT_InitCommParam(cCom, "9600,n,8,1", 1800, 0);
			LogHelper.WriteLog(text, "初始化返回：" + num);
			if (num != 0)
			{
				LogHelper.WriteLog(text, (num == 1) ? "Pos接口初始化超时。" : "Pos接口初始化处理失败。");
				ErrMsg = ((num == 1) ? "Pos接口初始化超时。" : "Pos接口初始化处理失败。");
				return false;
			}
			LogHelper.WriteLog(text, "初始化成功。");
			num = CT_PosProcess(cTranType, lAmount, psRspInfo);
			LogHelper.WriteLog(text, "交易返回：" + num);
			if (num != 0)
			{
				LogHelper.WriteLog(text, (num == 1) ? "Pos交易：串口超时。" : "Pos交易处理失败。");
				ErrMsg = text + ((num == 1) ? "Pos交易：串口超时。" : "Pos交易处理失败。");
				return false;
			}
			string text2 = psRspInfo.ToString();
			if (text2.Length > 2 && text2.Substring(0, 2).Equals("00"))
			{
				LogHelper.WriteLog(text, ((cTranType == '0') ? "消费" : "撤销") + "交易成功。");
				ReturnValueKeyPairs.Add("[响应码]", text2.Substring(0, 2));
				ReturnValueKeyPairs.Add("[终端号]", text2.Substring(2, 8));
				ReturnValueKeyPairs.Add("[商户号]", text2.Substring(10, 15));
				ReturnValueKeyPairs.Add("[卡号]", text2.Substring(25, 20));
				ReturnValueKeyPairs.Add("[金额]", text2.Substring(48, 12));
				ReturnValueKeyPairs.Add("[结算时间]", text2.Substring(60, 14));
				ReturnValueKeyPairs.Add("[参考号]", text2.Substring(74, 12));
				ReturnValueKeyPairs.Add("[交易凭证号]", "");
				ReturnValueKeyPairs.Add("[收银机流水号]", "");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("响应码：" + text2.Substring(0, 2));
				stringBuilder.AppendLine("终端号：" + text2.Substring(2, 8));
				stringBuilder.AppendLine("商户号：" + text2.Substring(10, 15));
				stringBuilder.AppendLine("卡号：" + text2.Substring(25, 20));
				stringBuilder.AppendLine("金额(分)：" + text2.Substring(48, 12));
				stringBuilder.AppendLine("处理时间：" + text2.Substring(60, 14));
				stringBuilder.AppendLine("参考号：" + text2.Substring(74, 12));
				LogHelper.WriteLog(text, "出参解析：\r\n" + stringBuilder.ToString());
				return true;
			}
			LogHelper.WriteLog(text, ((cTranType == '0') ? "消费" : "撤销") + "交易失败。");
			ErrMsg = text + ((cTranType == '0') ? "消费" : "撤销") + "交易失败。";
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text, "交易失败：" + ex.Message);
			return false;
		}
	}

	public bool ZN_PosProcess(char cTranType, int lAmount, StringBuilder psRspInfo, Dictionary<string, string> ReturnValueKeyPairs)
	{
		try
		{
			string text = "智能POS";
			ZN_InitCommParam(1, "9600,0,8,1", 300, 0);
			LogHelper.WriteLog(text, "交易开始 总金额：" + lAmount);
			int num = ZN_PosProcess(cTranType, lAmount, psRspInfo, 300);
			LogHelper.WriteLog(text, "交易返回：" + num);
			if (num != 0)
			{
				LogHelper.WriteLog(text, (num == 1) ? "Pos交易超时。" : "Pos交易处理失败");
				ErrMsg = text + ((num == 1) ? "Pos交易超时。" : "Pos交易处理失败");
				return false;
			}
			string text2 = psRspInfo.ToString();
			LogHelper.WriteLog(text, "出参：\r\n" + text2);
			if (text2.Length > 2 && text2.Substring(0, 2).Equals("00"))
			{
				LogHelper.WriteLog(text, ((cTranType == '0') ? "消费" : "撤销") + "交易成功。");
				ErrMsg = text + ((cTranType == '0') ? "消费" : "撤销") + "交易成功。";
				ReturnValueKeyPairs.Add("[响应码]", text2.Substring(0, 2));
				ReturnValueKeyPairs.Add("[终端号]", text2.Substring(2, 8));
				ReturnValueKeyPairs.Add("[商户号]", text2.Substring(10, 15));
				ReturnValueKeyPairs.Add("[卡号]", text2.Substring(25, 20));
				ReturnValueKeyPairs.Add("[金额]", text2.Substring(48, 12));
				ReturnValueKeyPairs.Add("[结算时间]", text2.Substring(60, 14));
				ReturnValueKeyPairs.Add("[参考号]", text2.Substring(74, 12));
				ReturnValueKeyPairs.Add("[交易凭证号]", text2.Substring(86, 6));
				ReturnValueKeyPairs.Add("[收银机流水号]", text2.Substring(92, 20));
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("响应码：" + text2.Substring(0, 2));
				stringBuilder.AppendLine("终端号：" + text2.Substring(2, 8));
				stringBuilder.AppendLine("商户号：" + text2.Substring(10, 15));
				stringBuilder.AppendLine("卡号：" + text2.Substring(25, 20));
				stringBuilder.AppendLine("金额：" + text2.Substring(48, 12));
				stringBuilder.AppendLine("结算时间：" + text2.Substring(60, 14));
				stringBuilder.AppendLine("参考号：" + text2.Substring(74, 12));
				stringBuilder.AppendLine("交易凭证号：" + text2.Substring(86, 6));
				stringBuilder.AppendLine("收银机流水号：" + text2.Substring(92, 20));
				LogHelper.WriteLog(text, "出参解析：\r\n" + stringBuilder.ToString());
				return true;
			}
			LogHelper.WriteLog(text, ((cTranType == '0') ? "消费" : "撤销") + "交易失败。");
			ErrMsg = text + ((cTranType == '0') ? "消费" : "撤销") + "交易失败。";
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog("智能Pos交易失败：", ex.Message);
			return false;
		}
	}

	public bool SignIn()
	{
		string text = "POS机签到";
		try
		{
			int num = 0;
			sappname.Clear();
			sappname.Append("03");
			stransid.Clear();
			stransid.Append("61");
			stime.Clear();
			stime.Append(DateTime.Now.ToString("yyyymmddhhmmss"));
			sjsondata.Clear();
			sjsondata.Append("");
			setDizhi.Clear();
			setDizhi.Append("D:\\Romens\\G3ERPStdOnlineSubTest\\zhifuConfig\\");
			LogHelper.WriteLog("SignIn入参", sappname.ToString() + "|" + stransid.ToString() + "|" + stime.ToString());
			num = MyMisPos2(sappname, stransid, stime, sjsondata, setDizhi, outdata);
			if (num != 0)
			{
				ErrorMsg = text + " POS机签到-MyMisPos调用失败：" + outdata.ToString();
				return false;
			}
			LogHelper.WriteLog("POS机签到返回结果", outdata.ToString());
			string[] array = outdata.ToString().Trim().Split(new char[1] { '|' });
			if (array.Length >= 1 && array[0].ToString() != "00")
			{
				ErrorMsg = text + " 失败：" + outdata.ToString();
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

	public string ICcardBalanceQuery(string NetworkAddress)
	{
		string text = "社保卡余额查询";
		try
		{
			int num = 0;
			sappname.Clear();
			sappname.Append("03");
			stransid.Clear();
			stransid.Append("22");
			stime.Clear();
			stime.Append(DateTime.Now.ToString("yyyymmddhhmmss"));
			LogHelper.WriteLog("时间格式化:", DateTime.Now.ToString("yyyymmddhhmmss"));
			sjsondata.Clear();
			sjsondata.Append("");
			setDizhi.Clear();
			setDizhi.Append(NetworkAddress);
			LogHelper.WriteLog("ICcardBalanceQuery入参", sappname.ToString() + "|" + stransid.ToString() + "|" + stime.ToString() + "|" + setDizhi.ToString());
			num = MyMisPos2(sappname, stransid, stime, sjsondata, setDizhi, outdata);
			LogHelper.WriteLog("社保卡余额查询-outStr:", num.ToString());
			LogHelper.WriteLog("社保卡余额查询-outdata:", outdata.ToString());
			if (num != 0)
			{
				ErrorMsg = text + " 社保卡余额查询-MyMisPos调用失败：" + outdata.ToString();
				return "";
			}
			LogHelper.WriteLog("社保卡余额查询-outdata:", outdata.ToString());
			string[] array = outdata.ToString().Trim().Split(new char[1] { '|' });
			if (array.Length >= 1 && array[0].ToString() != "00")
			{
				ErrorMsg = text + " 失败：" + array[1].ToString();
				return "";
			}
			if (array.Length >= 5)
			{
				return array[4];
			}
			return "";
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return "";
		}
	}

	public bool ICcardConsume(Dictionary<string, string> ParaList, string Amt, string MerOrderNo, string NetworkAddress)
	{
		string text = "社保卡消费";
		ParaList.Add("商户号", "");
		ParaList.Add("[错误信息]", "");
		ParaList.Add("[商户号]", "");
		ParaList.Add("[终端号]", "");
		ParaList.Add("[交易金额]", "");
		ParaList.Add("[凭证号]", "");
		ParaList.Add("[系统参考号]", "");
		ParaList.Add("[商户单号]", "");
		ParaList.Add("[交易日期]", "");
		ParaList.Add("[交易时间]", "");
		ParaList.Add("[交易分类]", "");
		ParaList.Add("[付款凭证号]", "");
		ParaList.Add("[交易类型]", "");
		ParaList.Add("[PSAM卡号]", "");
		ParaList.Add("[社保卡号]", "");
		ParaList.Add("[商户订单号]", "");
		ParaList.Add("[优惠金额]", "");
		ParaList.Add("[机身号]", "");
		ParaList.Add("[应用名称]", "");
		ParaList.Add("[交易类型transId]", "");
		try
		{
			int num = 0;
			sappname.Clear();
			sappname.Append("03");
			stransid.Clear();
			stransid.Append("11");
			stime.Clear();
			stime.Append(DateTime.Now.ToString("yyyymmddhhmmss"));
			sjsondata.Clear();
			sjsondata.Append("{\"sAmt4\":\"" + Amt + "\",\"sMerOrderNo\":\"" + MerOrderNo + "\"}");
			setDizhi.Clear();
			setDizhi.Append(NetworkAddress);
			LogHelper.WriteLog("ICcardConsume入参", sappname.ToString() + "|" + stransid.ToString() + "|" + stime.ToString() + sjsondata.ToString() + "地址" + NetworkAddress);
			num = MyMisPos2(sappname, stransid, stime, sjsondata, setDizhi, outdata);
			LogHelper.WriteLog("社保卡消费MyMisPos2-outStr接口返回：", num.ToString());
			LogHelper.WriteLog("社保卡消费MyMisPos2-outdata接口返回：", outdata.ToString());
			if (num != 0)
			{
				ErrorMsg = text + " 社保卡消费-MyMisPos调用失败：" + outdata.ToString();
				return false;
			}
			LogHelper.WriteLog("社保卡消费返回结果", outdata.ToString());
			POSOUT pOSOUT = JsonConvert.DeserializeObject<POSOUT>(outdata.ToString());
			if (pOSOUT.resCode.ToString() != "00")
			{
				ParaList["[错误信息]"] = pOSOUT.resMsg;
				ErrorMsg = text + " 失败：" + pOSOUT.resMsg;
				return false;
			}
			ParaList["[商户号]"] = pOSOUT.merchantNo;
			ParaList["[终端号]"] = pOSOUT.terminalNo;
			ParaList["[交易金额]"] = pOSOUT.amt;
			ParaList["[凭证号]"] = pOSOUT.traceNo;
			ParaList["[系统参考号]"] = pOSOUT.refNo;
			ParaList["[商户单号]"] = pOSOUT.sMerOrderNo;
			ParaList["[交易日期]"] = pOSOUT.date;
			ParaList["[交易时间]"] = pOSOUT.time;
			ParaList["[交易分类]"] = pOSOUT.channelName;
			ParaList["[付款凭证号]"] = "";
			ParaList["[交易类型]"] = "";
			ParaList["[PSAM卡号]"] = "";
			ParaList["[社保卡号]"] = "";
			ParaList["[商户订单号]"] = pOSOUT.sMerOrderNo;
			ParaList["[优惠金额]"] = "";
			ParaList["[机身号]"] = "";
			ParaList["[应用名称]"] = pOSOUT.appName;
			ParaList["[交易类型transId]"] = pOSOUT.transId;
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool ICcardReturn(Dictionary<string, string> ParaList, string Amt, string OrgTraceNo, string Dt, string RefNo, string MerOrderNo, string transType, string NetworkAddress)
	{
		string text = "社保卡消费";
		ParaList.Add("[错误信息]", "");
		ParaList.Add("[商户号]", "");
		ParaList.Add("[终端号]", "");
		ParaList.Add("[交易金额]", "");
		ParaList.Add("[凭证号]", "");
		ParaList.Add("[系统参考号]", "");
		ParaList.Add("[商户单号]", "");
		ParaList.Add("[交易日期]", "");
		ParaList.Add("[交易时间]", "");
		ParaList.Add("[交易分类]", "");
		ParaList.Add("[付款凭证号]", "");
		ParaList.Add("[交易类型]", "");
		ParaList.Add("[PSAM卡号]", "");
		ParaList.Add("[社保卡号]", "");
		ParaList.Add("[商户订单号]", "");
		ParaList.Add("[优惠金额]", "");
		ParaList.Add("[机身号]", "");
		ParaList.Add("[应用名称]", "");
		ParaList.Add("[交易类型transId]", "");
		try
		{
			int num = 0;
			sappname.Clear();
			sappname.Append("03");
			stransid.Clear();
			if (transType == "撤消")
			{
				stransid.Append("12");
			}
			if (transType == "退货")
			{
				stransid.Append("14");
			}
			stime.Clear();
			stime.Append(DateTime.Now.ToString("yyyymmddhhmmss"));
			sjsondata.Clear();
			sjsondata.Append("{\"sAmt4\":\"" + Amt + "\",\"sOrgTraceNo\":\"" + OrgTraceNo + "\",\"sDt\":\"" + Dt + "\",\"sRefNo\":\"" + RefNo + "\",\"sMerOrderNo\":\"" + MerOrderNo + "\"}");
			setDizhi.Clear();
			setDizhi.Append(NetworkAddress);
			LogHelper.WriteLog("ICcardReturn入参", sappname.ToString() + "|" + stransid.ToString() + "|" + stime.ToString() + sjsondata.ToString());
			num = MyMisPos2(sappname, stransid, stime, sjsondata, setDizhi, outdata);
			LogHelper.WriteLog("社保卡" + transType + "MyMisPos2接口返回：", num.ToString());
			if (num != 0)
			{
				ErrorMsg = text + " 社保卡" + transType + "-MyMisPos调用失败：" + outdata.ToString();
				return false;
			}
			LogHelper.WriteLog("社保卡" + transType + "返回结果", outdata.ToString());
			POSOUT pOSOUT = JsonConvert.DeserializeObject<POSOUT>(outdata.ToString());
			if (pOSOUT.resCode.ToString() != "00")
			{
				ParaList["[错误信息]"] = pOSOUT.resMsg;
				ErrorMsg = text + " 失败：" + pOSOUT.resMsg;
				LogHelper.WriteLog(text + " |类型：" + transType + "返回结果", outdata.ToString());
				return false;
			}
			ParaList["[商户号]"] = pOSOUT.merchantNo;
			ParaList["[终端号]"] = pOSOUT.terminalNo;
			ParaList["[交易金额]"] = pOSOUT.amt;
			ParaList["[凭证号]"] = pOSOUT.traceNo;
			ParaList["[系统参考号]"] = pOSOUT.refNo;
			ParaList["[商户单号]"] = pOSOUT.sMerOrderNo;
			ParaList["[交易日期]"] = pOSOUT.date;
			ParaList["[交易时间]"] = pOSOUT.time;
			ParaList["[交易分类]"] = pOSOUT.channelName;
			ParaList["[付款凭证号]"] = "";
			ParaList["[交易类型]"] = "";
			ParaList["[PSAM卡号]"] = "";
			ParaList["[社保卡号]"] = "";
			ParaList["[商户订单号]"] = pOSOUT.sMerOrderNo;
			ParaList["[优惠金额]"] = "";
			ParaList["[机身号]"] = "";
			ParaList["[应用名称]"] = pOSOUT.appName;
			ParaList["[交易类型transId]"] = pOSOUT.transId;
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool QrcodeConsume(Dictionary<string, string> ParaList, string Amt, string Type, string OrgTraceNo, string Dt, string RefNo, string MerOrderNo, string qrcode, string transType, string NetworkAddress)
	{
		string text = "扫码消费/撤销/退货";
		ParaList.Add("[错误信息]", "");
		ParaList.Add("[商户号]", "");
		ParaList.Add("[终端号]", "");
		ParaList.Add("[交易金额]", "");
		ParaList.Add("[凭证号]", "");
		ParaList.Add("[系统参考号]", "");
		ParaList.Add("[商户单号]", "");
		ParaList.Add("[交易日期]", "");
		ParaList.Add("[交易时间]", "");
		ParaList.Add("[交易分类]", "");
		ParaList.Add("[付款凭证号]", "");
		ParaList.Add("[交易类型]", "");
		ParaList.Add("[PSAM卡号]", "");
		ParaList.Add("[社保卡号]", "");
		ParaList.Add("[商户订单号]", "");
		ParaList.Add("[优惠金额]", "");
		ParaList.Add("[机身号]", "");
		ParaList.Add("[应用名称]", "");
		ParaList.Add("[交易类型transId]", "");
		try
		{
			int num = 0;
			sappname.Clear();
			sappname.Append("03");
			stransid.Clear();
			if (transType == "消费")
			{
				stransid.Append("51");
			}
			if (transType == "撤消")
			{
				stransid.Append("52");
			}
			if (transType == "退货")
			{
				stransid.Append("54");
			}
			stime.Clear();
			stime.Append(DateTime.Now.ToString("yyyymmddhhmmss"));
			sjsondata.Clear();
			sjsondata.Append("{\"sAmt\":\"" + Amt + "\",\"sType\":\"" + Type + "\",\"sOrgTraceNo\":\"" + OrgTraceNo + "\",\"sDt\":\"" + Dt + "\",\"sRefNo\":\"" + RefNo + "\",\"sMerOrderNo\":\"" + MerOrderNo + "\",\"qrcode\":\"" + qrcode + "\"}");
			LogHelper.WriteLog("ICcardConsume入参", sappname.ToString() + "|" + stransid.ToString() + "|" + stime.ToString() + sjsondata.ToString());
			setDizhi.Clear();
			setDizhi.Append(NetworkAddress);
			num = MyMisPos2(sappname, stransid, stime, sjsondata, setDizhi, outdata);
			LogHelper.WriteLog(text + " |类型：" + transType + " - MyMisPos2接口返回：", num.ToString());
			if (num != 0)
			{
				ErrorMsg = text + " |类型：" + transType + "-MyMisPos调用失败：" + outdata.ToString();
				LogHelper.WriteLog(text + " |类型：" + transType + "返回结果", outdata.ToString());
				return false;
			}
			LogHelper.WriteLog(text + " |类型：" + transType + "返回结果", outdata.ToString());
			POSOUT pOSOUT = JsonConvert.DeserializeObject<POSOUT>(outdata.ToString());
			if (transType == "撤销")
			{
				if (pOSOUT.resCode.ToString() == "FL")
				{
					return true;
				}
				return false;
			}
			if (pOSOUT.resCode.ToString() != "00")
			{
				ParaList["[错误信息]"] = pOSOUT.resMsg;
				ErrorMsg = text + " 失败：" + pOSOUT.resMsg;
				return false;
			}
			ParaList["[商户号]"] = pOSOUT.merchantNo;
			ParaList["[终端号]"] = pOSOUT.terminalNo;
			ParaList["[交易金额]"] = pOSOUT.amt;
			ParaList["[凭证号]"] = pOSOUT.traceNo;
			ParaList["[系统参考号]"] = pOSOUT.refNo;
			ParaList["[商户单号]"] = pOSOUT.sMerOrderNo;
			ParaList["[交易日期]"] = pOSOUT.date;
			ParaList["[交易时间]"] = pOSOUT.time;
			ParaList["[交易分类]"] = pOSOUT.channelName;
			ParaList["[付款凭证号]"] = "";
			ParaList["[交易类型]"] = "";
			ParaList["[PSAM卡号]"] = "";
			ParaList["[社保卡号]"] = "";
			ParaList["[商户订单号]"] = pOSOUT.sMerOrderNo;
			ParaList["[优惠金额]"] = "";
			ParaList["[机身号]"] = "";
			ParaList["[应用名称]"] = pOSOUT.appName;
			ParaList["[交易类型transId]"] = pOSOUT.transId;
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
