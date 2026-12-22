using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class ERXUtils
{
	private static string ErrorMsg = "";

	public static bool 电子处方查询7202(MedPOSAccesser dbHelper, InsureClient ClientYB, Dictionary<string, string> RetParaList, string 人员编号, string 人员证件类型, string 证件号码, string 人员姓名, string 就诊凭证类型, string 就诊凭证编号, string 卡识别码, string 定点医疗机构处方编号, string 参保地医保区划, string 终端IP, string 操作人ID, string 操作人姓名, string 操作机构, string 电子处方令牌, ref string AutorRXNo, ref string RXNo)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Invalid comparison between Unknown and I4
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		string text = "【" + 人员姓名 + "】电子处方查询7202";
		LogHelper.WriteLog(text, "开始");
		if (!ClientYB.电子处方查询_7202(人员编号, 人员证件类型, 证件号码, 人员姓名, 就诊凭证类型, 就诊凭证编号, 卡识别码, 定点医疗机构处方编号, 参保地医保区划, 终端IP, 操作人ID, 操作人姓名, 操作机构))
		{
			ErrorMsg = text + "失败：" + ClientYB.ErrorMsg + " ！";
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = text + "无备案处方！";
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		if (!dbHelper.电子处方查询7202(dataSet))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		if (dataSet.Tables[0].Rows.Count == 1)
		{
			AutorRXNo = dataSet.Tables[0].Rows[0]["医保处方授权编号"].ToString();
		}
		frmSelectGrid val = new frmSelectGrid(text, dataSet);
		try
		{
			if ((int)((Form)val).ShowDialog() != 1)
			{
				return false;
			}
			AutorRXNo = val.DataSelect.Rows[0]["医保处方授权编号"].ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		text = "【" + 人员姓名 + "】-电子处方下载7203处方号-【" + RXNo + "】下载";
		LogHelper.WriteLog(text, "开始");
		if (!ClientYB.电子处方下载_7203(电子处方令牌, AutorRXNo, 参保地医保区划, ref RXNo))
		{
			ErrorMsg = text + "失败：" + ClientYB.ErrorMsg;
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		DataSet dataSet2 = ClientYB.dsReturn.Copy();
		if (dataSet2 == null || dataSet2.Tables.Count <= 0 || dataSet2.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = text + "无处方信息！";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			return false;
		}
		LogHelper.WriteLog(text, "成功结束");
		string value = dataSet2.Tables[0].Rows[0]["处方有效天数"].ToString();
		string value2 = dataSet2.Tables[0].Rows[0]["有效截止时间"].ToString();
		string value3 = dataSet2.Tables[0].Rows[0]["开方时间"].ToString();
		RetParaList.Add("开方时间", value3);
		RetParaList.Add("处方有效天数", value);
		RetParaList.Add("有效截止时间", value2);
		LogHelper.WriteLog(text + "保存", "开始");
		if (!dbHelper.电子处方下载7203(RXNo, dataSet2))
		{
			ErrorMsg = text + "保存失败：" + dbHelper.ErrorMsg;
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		LogHelper.WriteLog("外配处方【" + RXNo + "】保存", "成功结束");
		if (!dbHelper.电子处方下载7203_自定义(RXNo))
		{
			ErrorMsg = text + "电子处方下载7203_自定义数据：" + dbHelper.ErrorMsg;
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
		dataSet2 = dbHelper.RetRecord.Copy();
		frm电子处方数据 frm电子处方数据2 = new frm电子处方数据();
		try
		{
			frm电子处方数据2.FormLoad(dataSet2);
			((Form)frm电子处方数据2).ShowDialog();
		}
		finally
		{
			((IDisposable)frm电子处方数据2)?.Dispose();
		}
		return true;
	}

	public static bool 电子处方审核_7204(string DZRXNo, string BillNo, MedPOSAccesser dbHelper, InsureClient ClientYB)
	{
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "处方信息填写");
			frm电子处方药师审核复核7204 frm电子处方药师审核复核7205 = new frm电子处方药师审核复核7204(BillNo, "5", dbHelper);
			try
			{
				if (!frm电子处方药师审核复核7205.FormLoad())
				{
					return false;
				}
				if ((int)((Form)frm电子处方药师审核复核7205).ShowDialog() != 1)
				{
					return false;
				}
			}
			finally
			{
				((IDisposable)frm电子处方药师审核复核7205)?.Dispose();
			}
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "审核");
			DataSet dataSet = null;
			if (!dbHelper.电子处方审核_7204(BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dataSet = (DataSet)dbHelper.ReturnHash["Data"];
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "数据集");
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "数据集记录=0");
				MessageBox.Show("当前顾客电子处方没有审核，不允许进行销售！", "系统提示");
				return false;
			}
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "接口调用");
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (!ClientYB.电子处方审核_7204(dataRow["医保处方编号"].ToString(), dataRow["药师证件类型"].ToString(), dataRow["药师证件号码"].ToString(), dataRow["药师姓名"].ToString(), dataRow["药师执业资格证号"].ToString(), dataRow["执业药师签名"].ToString(), dataRow["复核药师证件类型"].ToString(), dataRow["复核药师证件编号"].ToString(), dataRow["复核药师姓名"].ToString(), dataRow["处方审核意见"].ToString(), dataRow["处方审核状态代码"].ToString(), dataRow["处方审核时间"].ToString(), dataRow["审方附件"].ToString()))
			{
				LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "接口调用失败");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", "接口调用成功");
			if (!dbHelper.电子处方审核_7204更新(BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "电子处方审核异常：" + ex.Message;
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方审核", ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			return false;
		}
	}

	public static bool 配送信息上传_7205(string BillNo, string 医保处方编号, string 配送业务编号, string 配送地址, string 配送距离, string 配送企业编码, string 配送企业名称, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话, string 状态编码, string 状态名称, string 状态描述, string 状态描述变更时间, string 配送员当前经度, string 配送员当前维度, string 配送员经纬度编码类型, AuxAccesser dbLocalHelper, InsureClient ClientYB)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		string text = "配送信息上传_7205单据编号【" + BillNo + "】医保处方编号【" + 医保处方编号 + "】";
		try
		{
			if (!ClientYB.配送信息上传_7205(医保处方编号, 配送业务编号, 配送地址, 配送距离, 配送企业编码, 配送企业名称, 配送员证件类型, 配送员证件编号, 配送员姓名, 配送员电话, 状态编码, 状态名称, 状态描述, 状态描述变更时间, 配送员当前经度, 配送员当前维度, 配送员经纬度编码类型))
			{
				LogHelper.WriteLog(text, "接口调用失败");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			LogHelper.WriteLog(text, "接口调用成功");
			if (!dbLocalHelper.配送信息上传_7205更新(BillNo))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			return false;
		}
	}

	public static bool 电子处方核销_7206(string BillNo, string DZRXNo, MedPOSAccesser dbHelper, InsureClient ClientYB)
	{
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		string text = "医保处方号【" + DZRXNo + "】处方核销";
		DataSet dataSet = null;
		try
		{
			LogHelper.WriteLog(text, "开始");
			if (!dbHelper.电子处方核销_7206(BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dataSet = (DataSet)dbHelper.ReturnHash["Data"];
			if (dataSet.Tables["主表"].Rows.Count <= 0)
			{
				LogHelper.WriteLog(text, "数据集记录=0");
				MessageBox.Show("当前顾客待核销的电子处方不存在！", "系统提示");
				return false;
			}
			LogHelper.WriteLog("医保处方号【" + DZRXNo + "】处方核销", "接口调用");
			DataRow dataRow = dataSet.Tables["主表"].Rows[0];
			if (!ClientYB.电子处方核销_7206(dataRow["医保处方编号"].ToString(), dataRow["审核药师证件类型"].ToString(), dataRow["审核药师证件号码"].ToString(), dataRow["审核药师姓名"].ToString(), dataRow["审核药师执业资格证号"].ToString(), dataRow["配药人证件类型"].ToString(), dataRow["配药人证件编号"].ToString(), dataRow["配药人姓名"].ToString(), dataRow["核对发药人证件类型"].ToString(), dataRow["核对发药人证件编码"].ToString(), dataRow["核对发药人姓名"].ToString(), dataRow["医保费用结算类型"].ToString(), dataRow["结算ID"].ToString(), dataRow["销售时间"].ToString(), dataRow["备注"].ToString(), dataRow["下载处方时识别码"].ToString(), dataRow["支付方式"].ToString(), dataRow["基金支付总额"].ToString(), dataRow["个人负担总金额"].ToString(), dataRow["个人账户支出"].ToString(), dataRow["个人现金支出"].ToString(), dataRow["结算时间"].ToString(), dataSet.Tables["子表"]))
			{
				LogHelper.WriteLog(text, "接口调用失败");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			LogHelper.WriteLog(text, "接口调用成功");
			if (!dbHelper.电子处方核销_7206更新(BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			return false;
		}
	}

	public static bool 撤销处方核销_7207(string BillNo, MedPOSAccesser dbHelper, InsureClient ClientYB)
	{
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		string text = "BillNo【" + BillNo + "】 撤销处方核销";
		DataSet dataSet = null;
		try
		{
			LogHelper.WriteLog(text, "开始");
			if (!dbHelper.撤销处方核销_7207(BillNo))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			dataSet = (DataSet)dbHelper.ReturnHash["Data"];
			if (dataSet.Tables["主表"].Rows.Count <= 0)
			{
				LogHelper.WriteLog(text, "当前顾客待撤销的电子处方不存在！数据集记录=0");
				return true;
			}
			LogHelper.WriteLog("BillNo【" + BillNo + "】 撤销处方核销", "接口调用");
			DataRow dataRow = dataSet.Tables["主表"].Rows[0];
			if (!ClientYB.撤销处方核销_7207(dataRow["医保处方编号"].ToString(), dataRow["审核药师证件类型"].ToString(), dataRow["审核药师证件号码"].ToString(), dataRow["审核药师姓名"].ToString(), dataSet.Tables["子表"]))
			{
				LogHelper.WriteLog(text, "接口调用失败");
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return false;
			}
			LogHelper.WriteLog(text, "接口调用成功");
			if (!dbHelper.撤销处方核销_7207更新(dataRow["医保处方编号"].ToString()))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			return false;
		}
	}
}
