using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using OfficeOpenXml;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class 美团单据导入到医保 : FormBase, IInsureMainApp
{
	private string MedCode = "";

	private string MedName = "";

	private string ErrorMsg = "";

	private MainAppFactory MainApp = null;

	private ObjectFactory MainFactory = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient WebClientYB = null;

	private string 就医地区划 = "";

	private string 参保地区划 = "";

	private string 人员编号 = "";

	private string 就诊ID = "";

	private string 结算ID = "";

	private string 单据类型 = "";

	private string 单据编号 = "";

	private string 门店编号 = "";

	private DataSet DS_Data5203 = new DataSet();

	private DataSet DS_Data5204 = new DataSet();

	private DataSet DS_DataBalance = new DataSet();

	private DataSet DS_DataExp = new DataSet();

	private IContainer components = null;

	private Panel panel1;

	private Button btn_退出系统;

	private Button btn_EXCEL导入;

	private Button btn_OmsGet;

	private DateTimePicker Date_EndTime_Change;

	private DateTimePicker Date_StartTime_Change;

	private Label label2;

	private Label label1;

	private BrowGrid Grid_美团EXCEL数据集;

	private Label label3;

	public ISystemProfile ParaSystem => MainApp.SystemProfile;

	public ILogInfo OprLogIn => MainApp.LogInfo;

	public IDBAccesser Accesser => MainApp.Accesser;

	public AuxAccesser DataClient => dbLocalHelper;

	public InsureClient ClientYB => WebClientYB;

	public 美团单据导入到医保()
	{
		InitializeComponent();
		((Form)this).Load += 美团单据导入到医保_Load;
		((Control)btn_EXCEL导入).Click += Btn_EXCEL导入_Click;
		((Control)btn_OmsGet).Click += Btn_OmsGet_Click;
		((Control)btn_退出系统).Click += Btn_退出系统_Click;
	}

	private void Btn_OmsGet_Click(object sender, EventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		string 开始日期 = Date_StartTime_Change.Value.ToString("yyyy-MM-dd");
		string 结束日期 = Date_EndTime_Change.Value.ToString("yyyy-MM-dd");
		if (!dbHelper.广州美团数据OMS查询(开始日期, 结束日期))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = (DataSet)dbHelper.ReturnHash["Data"];
		DataTable dataTable = dataSet.Tables[0];
		DataTable dataTable2 = new DataTable();
		dataTable2.Columns.Add("美团流水号", typeof(string));
		dataTable2.Columns.Add("结算ID", typeof(string));
		dataTable2.Columns.Add("就诊ID", typeof(string));
		dataTable2.Columns.Add("人员姓名", typeof(string));
		dataTable2.Columns.Add("人员编号", typeof(string));
		dataTable2.Columns.Add("人员证件类型", typeof(string));
		dataTable2.Columns.Add("身份证号", typeof(string));
		dataTable2.Columns.Add("门店编号", typeof(string));
		DataTable dataTable3 = new DataTable();
		dataTable3.Columns.Add("导入标志", typeof(string));
		dataTable3.Columns.Add("返回信息", typeof(string));
		dataTable3.Columns.Add("美团流水号", typeof(string));
		dataTable3.Columns.Add("结算ID", typeof(string));
		dataTable3.Columns.Add("就诊ID", typeof(string));
		dataTable3.Columns.Add("人员姓名", typeof(string));
		dataTable3.Columns.Add("人员编号", typeof(string));
		dataTable3.Columns.Add("人员证件类型", typeof(string));
		dataTable3.Columns.Add("身份证号", typeof(string));
		dataTable3.Columns.Add("门店编号", typeof(string));
		foreach (DataRow row in dataTable.Rows)
		{
			string text = "补单结算数据";
			try
			{
				就医地区划 = MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
				参保地区划 = 就医地区划;
				人员编号 = row["医保人员编号"].ToString();
				就诊ID = row["就诊ID"].ToString();
				结算ID = row["结算ID"].ToString();
				单据编号 = row["订单编号"].ToString();
				LogHelper.WriteLog("执行补单任务详细信息", "【人员编号：" + 人员编号 + "】【参保地区划：" + 参保地区划 + "】【就诊ID：" + 就诊ID + "】【结算ID：" + 结算ID + "】");
				ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, MainApp.SystemProfile.ListKey["GDSSZAppKey"], MainApp.SystemProfile.ListKey["GDSSZAppKeyName"]);
				if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
				{
					MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息" + ClientYB.ErrorMsg);
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["导入标志"] = "-1";
					dataRow2["返回信息"] = ClientYB.ErrorMsg;
					dataRow2["美团流水号"] = row["订单编号"].ToString();
					dataRow2["结算ID"] = 结算ID;
					dataRow2["就诊ID"] = 就诊ID;
					dataRow2["人员姓名"] = "";
					dataRow2["人员编号"] = 人员编号;
					dataRow2["人员证件类型"] = "";
					dataRow2["身份证号"] = "";
					dataRow2["门店编号"] = MainApp.LogInfo.OrgCode;
					dataTable3.Rows.Add(dataRow2);
				}
				else
				{
					DS_Data5203 = ClientYB.dsReturn.Copy();
					DataRow dataRow3 = dataTable2.NewRow();
					dataRow3["美团流水号"] = row["订单编号"].ToString();
					dataRow3["结算ID"] = DS_Data5203.Tables[0].Rows[0]["结算ID"].ToString();
					dataRow3["就诊ID"] = DS_Data5203.Tables[0].Rows[0]["就诊ID"].ToString();
					dataRow3["人员姓名"] = DS_Data5203.Tables[0].Rows[0]["人员姓名"].ToString();
					dataRow3["人员编号"] = DS_Data5203.Tables[0].Rows[0]["人员编号"].ToString();
					dataRow3["人员证件类型"] = DS_Data5203.Tables[0].Rows[0]["人员证件类型"].ToString();
					dataRow3["身份证号"] = DS_Data5203.Tables[0].Rows[0]["证件号码"].ToString();
					dataRow3["门店编号"] = MainApp.LogInfo.OrgCode;
					dataTable2.Rows.Add(dataRow3);
				}
				补单计划_医保(row["退费标志"].ToString());
			}
			catch (Exception ex)
			{
				LogHelper.WriteLog(text, " 异常：" + ex.Message);
			}
		}
		if (!dbHelper.广州美团数据保存(dataTable2))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else if (dataTable3.Rows.Count > 0)
		{
			MessageBox.Show("导入成功,部分失败,失败信息请查看列表");
			Grid_美团EXCEL数据集.BoundToDataTable(dataTable3);
			Grid_美团EXCEL数据集.advGridView.BestFitColumns();
		}
		else
		{
			MessageBox.Show("导入成功,详细信息查看列表");
			Grid_美团EXCEL数据集.BoundToDataTable(dataTable2);
			Grid_美团EXCEL数据集.advGridView.BestFitColumns();
		}
	}

	private void Btn_退出系统_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Btn_EXCEL导入_Click(object sender, EventArgs e)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Invalid comparison between Unknown and I4
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = new DataSet();
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("美团流水号", typeof(string));
		dataTable.Columns.Add("结算ID", typeof(string));
		dataTable.Columns.Add("就诊ID", typeof(string));
		dataTable.Columns.Add("人员姓名", typeof(string));
		dataTable.Columns.Add("人员编号", typeof(string));
		dataTable.Columns.Add("人员证件类型", typeof(string));
		dataTable.Columns.Add("身份证号", typeof(string));
		dataTable.Columns.Add("门店编号", typeof(string));
		DataTable dataTable2 = new DataTable();
		dataTable2.Columns.Add("导入标志", typeof(string));
		dataTable2.Columns.Add("返回信息", typeof(string));
		dataTable2.Columns.Add("美团流水号", typeof(string));
		dataTable2.Columns.Add("结算ID", typeof(string));
		dataTable2.Columns.Add("就诊ID", typeof(string));
		dataTable2.Columns.Add("人员姓名", typeof(string));
		dataTable2.Columns.Add("人员编号", typeof(string));
		dataTable2.Columns.Add("人员证件类型", typeof(string));
		dataTable2.Columns.Add("身份证号", typeof(string));
		dataTable2.Columns.Add("门店编号", typeof(string));
		string text = "";
		string text2 = "";
		string text3 = "";
		OpenFileDialog val = new OpenFileDialog();
		try
		{
			((FileDialog)val).Title = "请选择 Excel 文件";
			((FileDialog)val).Filter = "Excel 文件|*.xlsx|所有文件|*.*";
			val.Multiselect = false;
			((FileDialog)val).InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			if ((int)((CommonDialog)val).ShowDialog() == 1)
			{
				text = ((FileDialog)val).FileName;
				text2 = Path.GetDirectoryName(text);
				text3 = Path.GetFileName(text);
				MessageBox.Show("文件路径：" + text + "\n文件目录：" + text2 + "\n文件名：" + text3, "选择成功");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		dataSet = ImportExcelToDataTable(text).Copy();
		if (dataSet == null)
		{
			MessageBox.Show("当前选择的EXCEL数据集为空");
			return;
		}
		DataTable dataTable3 = dataSet.Tables[0];
		foreach (DataRow row in dataTable3.Rows)
		{
			string text4 = "补单结算数据";
			try
			{
				就医地区划 = MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
				参保地区划 = row["insuplc_admdvs"].ToString();
				人员编号 = row["psn_no"].ToString();
				就诊ID = row["mdtrt_id"].ToString();
				结算ID = row["setl_id"].ToString();
				单据编号 = row["——"].ToString();
				LogHelper.WriteLog("执行补单任务详细信息", "【人员编号：" + 人员编号 + "】【参保地区划：" + 参保地区划 + "】【就诊ID：" + 就诊ID + "】【结算ID：" + 结算ID + "】");
				ClientYB.Set_insuplc_admdvs(就医地区划, 参保地区划, MainApp.SystemProfile.ListKey["GDSSZAppKey"], MainApp.SystemProfile.ListKey["GDSSZAppKeyName"]);
				if (!ClientYB.结算信息查询_5203(人员编号, 就诊ID, 结算ID))
				{
					MessageBox.Show("【人员编号：】" + 人员编号 + "】【参保地：" + 参保地区划 + "】未获取到结算信息" + ClientYB.ErrorMsg);
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["导入标志"] = "-1";
					dataRow2["返回信息"] = ClientYB.ErrorMsg;
					dataRow2["美团流水号"] = row[0].ToString();
					dataRow2["结算ID"] = 结算ID;
					dataRow2["就诊ID"] = 就诊ID;
					dataRow2["人员姓名"] = "";
					dataRow2["人员编号"] = 人员编号;
					dataRow2["人员证件类型"] = "";
					dataRow2["身份证号"] = "";
					dataRow2["门店编号"] = MainApp.LogInfo.OrgCode;
					dataTable2.Rows.Add(dataRow2);
				}
				else
				{
					DS_Data5203 = ClientYB.dsReturn.Copy();
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3["美团流水号"] = row[0].ToString();
					dataRow3["结算ID"] = DS_Data5203.Tables[0].Rows[0]["结算ID"].ToString();
					dataRow3["就诊ID"] = DS_Data5203.Tables[0].Rows[0]["就诊ID"].ToString();
					dataRow3["人员姓名"] = DS_Data5203.Tables[0].Rows[0]["人员姓名"].ToString();
					dataRow3["人员编号"] = DS_Data5203.Tables[0].Rows[0]["人员编号"].ToString();
					dataRow3["人员证件类型"] = DS_Data5203.Tables[0].Rows[0]["人员证件类型"].ToString();
					dataRow3["身份证号"] = DS_Data5203.Tables[0].Rows[0]["证件号码"].ToString();
					dataRow3["门店编号"] = MainApp.LogInfo.OrgCode;
					dataTable.Rows.Add(dataRow3);
				}
				补单计划_医保(row["refund_flag"].ToString());
			}
			catch (Exception ex)
			{
				LogHelper.WriteLog(text4, " 异常：" + ex.Message);
			}
		}
		if (!dbHelper.广州美团数据保存(dataTable))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else if (dataTable2.Rows.Count > 0)
		{
			MessageBox.Show("导入成功,部分失败,失败信息请查看列表");
			Grid_美团EXCEL数据集.BoundToDataTable(dataTable2);
			Grid_美团EXCEL数据集.advGridView.BestFitColumns();
		}
		else
		{
			MessageBox.Show("导入成功,详细信息查看列表");
			Grid_美团EXCEL数据集.BoundToDataTable(dataTable);
			Grid_美团EXCEL数据集.advGridView.BestFitColumns();
		}
	}

	public DataSet ImportExcelToDataTable(string filePath)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		try
		{
			DataSet dataSet = new DataSet();
			FileInfo fileInfo = new FileInfo(filePath);
			ExcelPackage val = new ExcelPackage(fileInfo);
			try
			{
				ExcelWorksheet val2 = val.Workbook.Worksheets[3];
				DataTable dataTable = new DataTable();
				foreach (ExcelRangeBase item in (ExcelRangeBase)val2.Cells[2, 1, 2, val2.Dimension.End.Column])
				{
					dataTable.Columns.Add(item.Text);
				}
				for (int i = 3; i <= val2.Dimension.End.Row; i++)
				{
					DataRow dataRow = dataTable.NewRow();
					bool flag = true;
					for (int j = 1; j <= val2.Dimension.End.Column; j++)
					{
						string value = (string)(dataRow[j - 1] = ((ExcelRangeBase)val2.Cells[i, j]).Text);
						if (!string.IsNullOrEmpty(value))
						{
							flag = false;
						}
					}
					if (!flag)
					{
						dataTable.Rows.Add(dataRow);
					}
				}
				dataSet.Tables.Add(dataTable);
				return dataSet;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("EXCEL转换为DataTable异常：" + ex.Message);
			return null;
		}
	}

	private void 美团单据导入到医保_Load(object sender, EventArgs e)
	{
		if (!CreateObject())
		{
			((Form)this).Close();
		}
		else
		{
			门店编号 = MainApp.LogInfo.OrgCode;
		}
	}

	private bool CreateObject()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		MedCode = "YBKGDSSZ";
		MedName = "基线版医保";
		MainFactory = ObjectFactory.GetInstance();
		MainApp = MainFactory.CreateMainAppFactory(MedCode, MedName, base.facadeURL, base.linkType);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (!MainFactory.InitPara(MedCode, MedName, (IAppCommon)(object)MainApp, ParaItemCheck: true))
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper = MainFactory.CreatePOSAccesser(MedCode, MedName, (IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper.LoadOpenSQL();
		dbLocalHelper = MainFactory.CreateLocalAccesser((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		WebClientYB = MainFactory.CreateInsureClient((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (MainApp.SystemProfile.ListKey["RX_Enable"].ToString() == "1")
		{
			if (MainApp.SystemProfile.ListKey["ProCode"].ToString() == "4401")
			{
				if (!FYearPeriodUtils.RX_GZ_Load((IAppCommon)(object)MainApp, ClientYB))
				{
					MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
					return false;
				}
			}
			else if (!FYearPeriodUtils.RX_Load((IAppCommon)(object)MainApp, ClientYB))
			{
				MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
				return false;
			}
		}
		if (MainApp.SystemProfile.ListKey["ProCode"].ToString() == "4401" || MainApp.SystemProfile.ListKey["ProCode"].ToString() == "4407")
		{
			if (!FYearPeriodUtils.GZ_Load((IAppCommon)(object)MainApp, ClientYB))
			{
				MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
				return false;
			}
		}
		else if (!FYearPeriodUtils.Load((IAppCommon)(object)MainApp, ClientYB))
		{
			MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
			return false;
		}
		return true;
	}

	public bool 补单计划_医保(string 退费标志)
	{
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		string 医保类型 = "YBKGDSSZ";
		string 结算类型 = "结算";
		string 范围内金额 = DS_Data5203.Tables[0].Rows[0]["符合政策范围金额"].ToString();
		string 统筹金额 = DS_Data5203.Tables[0].Rows[0]["基金支付总额"].ToString();
		string 刷卡金额 = (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) - decimal.Parse(DS_Data5203.Tables[0].Rows[0]["现金支付金额"].ToString())).ToString();
		string 日期 = DateTime.Parse(DS_Data5203.Tables[0].Rows[0]["结算时间"].ToString()).ToString("yyyy-MM-dd");
		string text = DateTime.Parse(DS_Data5203.Tables[0].Rows[0]["结算时间"].ToString()).ToString("HH:mm:ss");
		string 总金额 = DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString();
		string 红冲标志 = ((单据类型 == "5") ? "0" : "7");
		string 销售流水号 = 单据编号.Replace("_TH", "");
		if (decimal.Parse(DS_Data5203.Tables[0].Rows[0]["医疗费总额"].ToString()) < 0m)
		{
			单据类型 = "7";
		}
		else
		{
			单据类型 = "5";
		}
		if (!dbLocalHelper.生成ybmedcombalance数据(医保类型, 门店编号, 单据编号, 结算ID, 单据类型, 结算类型, 总金额, 范围内金额, 统筹金额, 刷卡金额, 红冲标志, 日期, 销售流水号, 就诊ID, 结算ID))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		DS_DataBalance = dbLocalHelper.dsReturn.Copy();
		string 险种 = DS_Data5203.Tables[0].Rows[0]["险种类型"].ToString();
		string text2 = DS_Data5203.Tables[0].Rows[0]["清算经办机构"].ToString();
		if (string.IsNullOrEmpty(text2))
		{
			text2 = 就医地区划;
		}
		string text3 = DS_Data5203.Tables[0].Rows[0]["人员编号"].ToString();
		if (text3 == "")
		{
			text3 = 人员编号;
		}
		string text4 = DS_Data5203.Tables[0].Rows[0]["清算类别"].ToString();
		string text5 = DS_Data5203.Tables[0].Rows[0]["清算方式"].ToString();
		if (string.IsNullOrEmpty(text5))
		{
			text5 = "1";
		}
		if (string.IsNullOrEmpty(text4))
		{
			text4 = "41";
		}
		string 基金支付总额 = DS_Data5203.Tables[0].Rows[0]["基金支付总额"].ToString();
		if (!dbLocalHelper.生成ybmedgds_exp数据(DS_Data5203.Tables[0], 门店编号, 单据类型, 销售流水号, 单据编号, 结算ID, 险种, text2, text3, text4, text5, 基金支付总额))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		DS_DataExp = dbLocalHelper.dsReturn.Copy();
		if (退费标志 == "1")
		{
			if (!dbLocalHelper.生成ybmedcombalance数据_退费(医保类型, 门店编号, 单据编号, 结算ID, "7", 结算类型, 总金额, 范围内金额, 统筹金额, 刷卡金额, 红冲标志, 日期, 销售流水号, 就诊ID, 结算ID))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return false;
			}
			if (!dbLocalHelper.生成ybmedgds_exp数据_退费(DS_Data5203.Tables[0], 门店编号, "7", 销售流水号, 单据编号, 结算ID, 险种, text2, text3, text4, text5, 基金支付总额))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return false;
			}
		}
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((FormBase)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected Obj, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected Obj, but got Unknown
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected Obj, but got Unknown
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		panel1 = new Panel();
		label3 = new Label();
		label2 = new Label();
		label1 = new Label();
		Date_EndTime_Change = new DateTimePicker();
		Date_StartTime_Change = new DateTimePicker();
		btn_OmsGet = new Button();
		btn_退出系统 = new Button();
		btn_EXCEL导入 = new Button();
		Grid_美团EXCEL数据集 = new BrowGrid();
		((Control)panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)panel1).Controls.Add((Control)(object)label3);
		((Control)panel1).Controls.Add((Control)(object)label2);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Controls.Add((Control)(object)Date_EndTime_Change);
		((Control)panel1).Controls.Add((Control)(object)Date_StartTime_Change);
		((Control)panel1).Controls.Add((Control)(object)btn_OmsGet);
		((Control)panel1).Controls.Add((Control)(object)btn_退出系统);
		((Control)panel1).Controls.Add((Control)(object)btn_EXCEL导入);
		((Control)panel1).Dock = (DockStyle)1;
		((Control)panel1).Location = new Point(0, 0);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(970, 63);
		((Control)panel1).TabIndex = 0;
		((Control)label3).AutoSize = true;
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label3).ForeColor = Color.Red;
		((Control)label3).Location = new Point(782, 22);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(140, 12);
		((Control)label3).TabIndex = 7;
		((Control)label3).Text = "版本日期：2026-06-22";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(15, 23);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(65, 12);
		((Control)label2).TabIndex = 6;
		((Control)label2).Text = "开始日期：";
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(219, 22);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(65, 12);
		((Control)label1).TabIndex = 5;
		((Control)label1).Text = "结束日期：";
		((Control)Date_EndTime_Change).Location = new Point(288, 18);
		((Control)Date_EndTime_Change).Name = "Date_EndTime_Change";
		((Control)Date_EndTime_Change).Size = new Size(124, 21);
		((Control)Date_EndTime_Change).TabIndex = 4;
		((Control)Date_StartTime_Change).Location = new Point(86, 18);
		((Control)Date_StartTime_Change).Name = "Date_StartTime_Change";
		((Control)Date_StartTime_Change).Size = new Size(124, 21);
		((Control)Date_StartTime_Change).TabIndex = 3;
		((Control)btn_OmsGet).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_OmsGet).ForeColor = Color.Red;
		((Control)btn_OmsGet).Location = new Point(420, 11);
		((Control)btn_OmsGet).Name = "btn_OmsGet";
		((Control)btn_OmsGet).Size = new Size(125, 37);
		((Control)btn_OmsGet).TabIndex = 2;
		((Control)btn_OmsGet).Text = "OMS数据库查询导入";
		((ButtonBase)btn_OmsGet).UseVisualStyleBackColor = true;
		((Control)btn_退出系统).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_退出系统).ForeColor = Color.Red;
		((Control)btn_退出系统).Location = new Point(669, 12);
		((Control)btn_退出系统).Name = "btn_退出系统";
		((Control)btn_退出系统).Size = new Size(107, 37);
		((Control)btn_退出系统).TabIndex = 1;
		((Control)btn_退出系统).Text = "退出系统";
		((ButtonBase)btn_退出系统).UseVisualStyleBackColor = true;
		((Control)btn_EXCEL导入).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_EXCEL导入).ForeColor = Color.Red;
		((Control)btn_EXCEL导入).Location = new Point(556, 12);
		((Control)btn_EXCEL导入).Name = "btn_EXCEL导入";
		((Control)btn_EXCEL导入).Size = new Size(107, 37);
		((Control)btn_EXCEL导入).TabIndex = 0;
		((Control)btn_EXCEL导入).Text = "EXCEL导入";
		((ButtonBase)btn_EXCEL导入).UseVisualStyleBackColor = true;
		((ControlBase)Grid_美团EXCEL数据集).CtrlObject = null;
		((Control)Grid_美团EXCEL数据集).Dock = (DockStyle)5;
		((ControlBase)Grid_美团EXCEL数据集).FacadeURL = "";
		Grid_美团EXCEL数据集.IsAllowSelected = false;
		Grid_美团EXCEL数据集.IsUseColumnColor = false;
		Grid_美团EXCEL数据集.KeyField = "";
		((ControlBase)Grid_美团EXCEL数据集).LinkType = (emLinkType)0;
		((Control)Grid_美团EXCEL数据集).Location = new Point(0, 63);
		((Control)Grid_美团EXCEL数据集).Margin = new Padding(2);
		((Control)Grid_美团EXCEL数据集).Name = "Grid_美团EXCEL数据集";
		((ControlBase)Grid_美团EXCEL数据集).NetInfo = "";
		((ControlBase)Grid_美团EXCEL数据集).RemoteDataType = "";
		((ControlBase)Grid_美团EXCEL数据集).RemoteUserGuid = "";
		Grid_美团EXCEL数据集.ShowCaption = false;
		((Control)Grid_美团EXCEL数据集).Size = new Size(970, 466);
		((ControlBase)Grid_美团EXCEL数据集).SysDate = new DateTime(0L);
		((Control)Grid_美团EXCEL数据集).TabIndex = 91;
		Grid_美团EXCEL数据集.TipCaption = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(970, 529);
		((Control)this).Controls.Add((Control)(object)Grid_美团EXCEL数据集);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "美团单据导入到医保";
		((Control)this).Text = "美团单据导入到医保";
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
