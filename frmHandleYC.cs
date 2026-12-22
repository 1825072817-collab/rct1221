using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frmHandleYC : FormBase, IInsureMainApp
{
	private string MedCode = "";

	private string MedName = "";

	private string ErrorMsg = "";

	private MainAppFactory MainApp = null;

	private ObjectFactory MainFactory = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient WebClientYB = null;

	private string 险种 = "";

	private string 清算类别 = "";

	private string 结算经办机构 = "";

	private IContainer components = null;

	private GroupBox groupBox1;

	private Panel panel1;

	private Panel panel3;

	private Panel panel2;

	private Button btn_总额对账;

	private Label label2;

	private TextBox box_单据编号;

	private Button btn_删除退费记录;

	private RmDateTime RmTime_结束日期;

	private RmDateTime RmTime_起始日期;

	private Button btn_Exit;

	private Button btn_单据加载;

	private Button btn_单据冲正;

	private Button btn_数据还原;

	private Button btn_预结算转结算;

	private TabControl Tab_异常数据显示;

	private TabPage tab_预结算数据;

	private BrowGrid Grid_预结算数据;

	private TabPage tab_转换后数据;

	private BrowGrid Grid_转换后数据;

	private Label label1;

	private TextBox Txt_经办机构;

	private Button btn_冲正单据屏蔽;

	private Button btn_屏蔽单据撤回;

	private Label label5;

	private TabPage tabPage1;

	private Button Btn_总额对账手动;

	private TextBox box_结算笔数;

	private Label labaleJS;

	private TextBox box_清算类别;

	private Label label7;

	private TextBox box_个人账户支付金额;

	private Label label8;

	private TextBox box_医疗费总额;

	private Label label9;

	private RmDateTime RmTime_结束起始日期;

	private RmDateTime RmTime_对账起始日期;

	private TextBox box_险种;

	private Label label6;

	private TextBox box_基金支付总额;

	private Label label4;

	private TextBox box_经办机构;

	private Label label3;

	private Button btn_数据退费;

	public ISystemProfile ParaSystem => MainApp.SystemProfile;

	public ILogInfo OprLogIn => MainApp.LogInfo;

	public IDBAccesser Accesser => MainApp.Accesser;

	public AuxAccesser DataClient => dbLocalHelper;

	public InsureClient ClientYB => WebClientYB;

	public frmHandleYC()
	{
		InitializeComponent();
		((Form)this).Load += frm_异常单处理_Load;
	}

	private void Btn_单据加载_Click(object sender, EventArgs e)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		string text = "单据加载";
		try
		{
			if (!dbLocalHelper.预结算单据查询(RmTime_起始日期.Value.ToString("yyyy-MM-dd"), RmTime_结束日期.Value.ToString("yyyy-MM-dd")))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			DataSet dataSet = dbLocalHelper.dsReturn.Copy();
			((CollectionBase)(object)((ColumnView)Grid_预结算数据.advGridView).Columns).Clear();
			Grid_预结算数据.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
			((CollectionBase)(object)((ColumnView)Grid_转换后数据.advGridView).Columns).Clear();
			Grid_转换后数据.BoundToDataSet(dataSet, dataSet.Tables[1].TableName);
			((Control)btn_预结算转结算).Enabled = true;
			((Control)btn_数据还原).Enabled = true;
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text + "异常：", ex.Message);
		}
	}

	private void frm_异常单处理_Load(object sender, EventArgs e)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Invalid comparison between Unknown and I4
		if (!CreateObject())
		{
			((Form)this).Close();
			return;
		}
		((Control)btn_单据加载).Click += Btn_单据加载_Click;
		((Control)btn_Exit).Click += Btn_Exit_Click;
		((Control)btn_预结算转结算).Click += Btn_预结算转结算_Click;
		((Control)btn_数据还原).Click += Btn_数据还原_Click;
		((Control)btn_单据冲正).Click += Btn_单据冲正_Click;
		((Control)btn_删除退费记录).Click += Btn_删除退费记录_Click;
		((Control)btn_总额对账).Click += Btn_总额对账_Click;
		((Control)btn_冲正单据屏蔽).Click += Btn_冲正单据屏蔽_Click;
		((Control)btn_屏蔽单据撤回).Click += Btn_屏蔽单据撤回_Click;
		((Control)Btn_总额对账手动).Click += Btn_总额对账手动_Click;
		((Control)btn_数据退费).Click += Btn_数据退费_Click;
		((Control)btn_预结算转结算).Enabled = false;
		((Control)btn_数据还原).Enabled = false;
		((Control)btn_单据冲正).Enabled = true;
		RmTime_结束日期.Value = DateTime.Now;
		RmTime_起始日期.Value = DateTime.Now;
		frm账号登录 frm账号登录2 = new frm账号登录();
		try
		{
			if ((int)((Form)frm账号登录2).ShowDialog() != 1)
			{
				((Control)btn_单据加载).Enabled = false;
			}
		}
		finally
		{
			((IDisposable)frm账号登录2)?.Dispose();
		}
	}

	private void Btn_数据退费_Click(object sender, EventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (!dbLocalHelper.查询原单结算信息(((Control)box_单据编号).Text))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = dbLocalHelper.dsReturn.Copy();
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			MessageBox.Show(((Control)box_单据编号).Text + "未找到原单数据");
		}
		else if (!ClientYB.药店结算撤销_2103(((Control)box_单据编号).Text, "", dataSet.Tables[0].Rows[0]["人员编号"].ToString(), "", dataSet.Tables[0].Rows[0]["就诊ID"].ToString(), dataSet.Tables[0].Rows[0]["结算ID"].ToString()))
		{
			ExpoundMsg.ShowMsg("药店结算撤销_2103：", ClientYB.ErrorMsg);
		}
		else
		{
			MessageBox.Show("已退费");
		}
	}

	private void Btn_总额对账手动_Click(object sender, EventArgs e)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		string RetCheck = "";
		string RetCheckMsg = "";
		if (!ClientYB.医药机构费用结算对总账_3201_输入参数(((Control)box_险种).Text, ((Control)box_清算类别).Text, ((Control)box_经办机构).Text, ((Control)RmTime_对账起始日期).Text, ((Control)RmTime_结束起始日期).Text, ((Control)box_医疗费总额).Text, ((Control)box_基金支付总额).Text, ((Control)box_个人账户支付金额).Text, ((Control)box_结算笔数).Text, ref RetCheck, ref RetCheckMsg))
		{
			ExpoundMsg.ShowMsg("医药机构费用结算对总账_3201_输入参数：", ClientYB.ErrorMsg);
		}
		else if (RetCheck == "0")
		{
			MessageBox.Show("对账：平");
		}
		else
		{
			MessageBox.Show("对账：不平提示信息：" + RetCheckMsg);
		}
	}

	private void Btn_屏蔽单据撤回_Click(object sender, EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!dbLocalHelper.冲正单据还原(((Control)box_单据编号).Text))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show(((Control)box_单据编号).Text + "：总额对账还原成功");
		}
	}

	private void Btn_冲正单据屏蔽_Click(object sender, EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!dbLocalHelper.冲正单据屏蔽(((Control)box_单据编号).Text))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show(((Control)box_单据编号).Text + "：总额对账屏蔽成功");
		}
	}

	private void Btn_总额对账_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)Grid_转换后数据.advGridView).GetDataRow(((ColumnView)Grid_转换后数据.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("请选择需要还原的数据！", "系统提示");
			return;
		}
		险种 = dataRow["险种"].ToString();
		清算类别 = dataRow["清算类别"].ToString();
		结算经办机构 = dataRow["结算经办机构"].ToString();
		string RetCheck = "";
		string RetCheckMsg = "";
		if (险种 != "" && 清算类别 != "" && 结算经办机构 != "")
		{
			MessageBox.Show("请将预结算数据转换为结算后再试");
			return;
		}
		if (!dbLocalHelper.总额对账3201_日期范围(OprLogIn.OrgCode, RmTime_起始日期.Value.ToString("yyyy-MM-dd"), RmTime_结束日期.Value.ToString("yyyy-MM-dd")))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = dbLocalHelper.dsReturn.Copy();
		DataRow[] array = dataSet.Tables[0].Select($"险种='{险种}',清算类别='{清算类别}',结算经办机构='{结算经办机构}'");
		险种 = "";
		清算类别 = "";
		结算经办机构 = "";
		if (array == null)
		{
			MessageBox.Show("[险种]" + 险种 + "[清算类别]" + 清算类别 + "[结算经办机构]" + 结算经办机构 + "：为空不允许进行对照");
		}
		else
		{
			ClientYB.Set_insuplc_admdvs(MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], MainApp.SystemProfile.ListKey["GDSSZAppKey"], MainApp.SystemProfile.ListKey["GDSSZAppKeyName"]);
			if (!ClientYB.医药机构费用结算对总账_3201(array[0], ref RetCheck, ref RetCheckMsg))
			{
				ExpoundMsg.ShowMsg("医药机构费用结算对总账3201失败：", ClientYB.ErrorMsg);
			}
			else if (RetCheck == "0")
			{
				MessageBox.Show("对账：平");
			}
			else
			{
				MessageBox.Show("对账：不平提示信息：" + RetCheckMsg);
			}
		}
	}

	private void Btn_删除退费记录_Click(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!dbLocalHelper.退费回滚(((Control)box_单据编号).Text))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show("已退费或已拆单退费问题处理完毕");
		}
	}

	private void Btn_单据冲正_Click(object sender, EventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		frm单据冲正 frm单据冲正2 = new frm单据冲正(dbLocalHelper, dbHelper, (IAppCommon)(object)MainApp, ClientYB);
		try
		{
			((Form)frm单据冲正2).ShowDialog();
		}
		finally
		{
			((IDisposable)frm单据冲正2)?.Dispose();
		}
	}

	private void Btn_数据还原_Click(object sender, EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		string text = "数据还原";
		try
		{
			DataRow dataRow = ((ColumnView)Grid_转换后数据.advGridView).GetDataRow(((ColumnView)Grid_转换后数据.advGridView).FocusedRowHandle);
			if (dataRow == null)
			{
				MessageBox.Show("请选择需要还原的数据！", "系统提示");
				return;
			}
			if (!dbLocalHelper.转结算数据还原(dataRow["单据编号"].ToString()))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			MessageBox.Show("数据还原成功");
			Btn_单据加载_Click(null, null);
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text + "异常：", ex.Message);
		}
	}

	private void Btn_预结算转结算_Click(object sender, EventArgs e)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		string text = "预结算转结算";
		try
		{
			LogHelper.WriteLog(text, "获取选中行开始");
			DataRow dataRow = ((ColumnView)Grid_预结算数据.advGridView).GetDataRow(((ColumnView)Grid_预结算数据.advGridView).FocusedRowHandle);
			LogHelper.WriteLog(text, "获取选中行结束");
			if (dataRow == null)
			{
				MessageBox.Show("未选择要冲正的销售退回单据！", "系统提示");
				return;
			}
			if (((Control)Txt_经办机构).Text == "")
			{
				MessageBox.Show("当前未输入经办机构，默认为系统参数GDSSZ-mdtrtarea_admvs");
			}
			string text2 = "";
			text2 = ((!(((Control)Txt_经办机构).Text != "")) ? MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"] : ((Control)Txt_经办机构).Text);
			if (!dbLocalHelper.目前结算信息查询(dataRow["单据编号"].ToString()))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			DataSet dataSet = dbLocalHelper.dsReturn.Copy();
			if (!dbLocalHelper.预结算数据转结算(dataRow["单据编号"].ToString(), text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			MessageBox.Show("数据转换成功");
			Btn_单据加载_Click(null, null);
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog(text + "异常：", ex.Message);
		}
	}

	private void Btn_Exit_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private bool CreateObject()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11de: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e8: Expected Obj, but got Unknown
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_146d: Expected Obj, but got Unknown
		//IL_1502: Unknown result type (might be due to invalid IL or missing references)
		//IL_150c: Expected Obj, but got Unknown
		//IL_1660: Unknown result type (might be due to invalid IL or missing references)
		//IL_166a: Expected Obj, but got Unknown
		//IL_17cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d5: Expected Obj, but got Unknown
		//IL_18f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb7: Expected Obj, but got Unknown
		//IL_1d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d53: Expected Obj, but got Unknown
		//IL_1de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df0: Expected Obj, but got Unknown
		//IL_1e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea6: Expected Obj, but got Unknown
		//IL_1fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fae: Expected Obj, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmHandleYC));
		groupBox1 = new GroupBox();
		panel3 = new Panel();
		Tab_异常数据显示 = new TabControl();
		tab_预结算数据 = new TabPage();
		Grid_预结算数据 = new BrowGrid();
		tab_转换后数据 = new TabPage();
		Grid_转换后数据 = new BrowGrid();
		tabPage1 = new TabPage();
		box_结算笔数 = new TextBox();
		labaleJS = new Label();
		box_清算类别 = new TextBox();
		label7 = new Label();
		box_个人账户支付金额 = new TextBox();
		label8 = new Label();
		box_医疗费总额 = new TextBox();
		label9 = new Label();
		RmTime_结束起始日期 = new RmDateTime();
		RmTime_对账起始日期 = new RmDateTime();
		box_险种 = new TextBox();
		label6 = new Label();
		box_基金支付总额 = new TextBox();
		label4 = new Label();
		box_经办机构 = new TextBox();
		label3 = new Label();
		Btn_总额对账手动 = new Button();
		panel2 = new Panel();
		btn_屏蔽单据撤回 = new Button();
		btn_冲正单据屏蔽 = new Button();
		label1 = new Label();
		Txt_经办机构 = new TextBox();
		btn_总额对账 = new Button();
		label2 = new Label();
		box_单据编号 = new TextBox();
		btn_删除退费记录 = new Button();
		RmTime_结束日期 = new RmDateTime();
		RmTime_起始日期 = new RmDateTime();
		btn_Exit = new Button();
		btn_单据加载 = new Button();
		btn_单据冲正 = new Button();
		btn_数据还原 = new Button();
		btn_预结算转结算 = new Button();
		label5 = new Label();
		panel1 = new Panel();
		btn_数据退费 = new Button();
		((Control)groupBox1).SuspendLayout();
		((Control)panel3).SuspendLayout();
		((Control)Tab_异常数据显示).SuspendLayout();
		((Control)tab_预结算数据).SuspendLayout();
		((Control)tab_转换后数据).SuspendLayout();
		((Control)tabPage1).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((Control)panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)groupBox1).Controls.Add((Control)(object)panel3);
		((Control)groupBox1).Controls.Add((Control)(object)panel2);
		((Control)groupBox1).Dock = (DockStyle)5;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1180, 569);
		((Control)groupBox1).TabIndex = 3;
		groupBox1.TabStop = false;
		((Control)panel3).Controls.Add((Control)(object)Tab_异常数据显示);
		((Control)panel3).Dock = (DockStyle)5;
		((Control)panel3).Location = new Point(3, 309);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(1174, 257);
		((Control)panel3).TabIndex = 121;
		((Control)Tab_异常数据显示).Controls.Add((Control)(object)tab_预结算数据);
		((Control)Tab_异常数据显示).Controls.Add((Control)(object)tab_转换后数据);
		((Control)Tab_异常数据显示).Controls.Add((Control)(object)tabPage1);
		((Control)Tab_异常数据显示).Dock = (DockStyle)5;
		((Control)Tab_异常数据显示).Location = new Point(0, 0);
		((Control)Tab_异常数据显示).Name = "Tab_异常数据显示";
		Tab_异常数据显示.SelectedIndex = 0;
		((Control)Tab_异常数据显示).Size = new Size(1174, 257);
		((Control)Tab_异常数据显示).TabIndex = 4;
		((Control)tab_预结算数据).Controls.Add((Control)(object)Grid_预结算数据);
		tab_预结算数据.Location = new Point(4, 22);
		((Control)tab_预结算数据).Name = "tab_预结算数据";
		((Control)tab_预结算数据).Padding = new Padding(3);
		((Control)tab_预结算数据).Size = new Size(1166, 231);
		tab_预结算数据.TabIndex = 0;
		((Control)tab_预结算数据).Text = "预结算数据";
		tab_预结算数据.UseVisualStyleBackColor = true;
		((ControlBase)Grid_预结算数据).CtrlObject = null;
		((Control)Grid_预结算数据).Dock = (DockStyle)5;
		((ControlBase)Grid_预结算数据).FacadeURL = "";
		Grid_预结算数据.IsAllowSelected = false;
		Grid_预结算数据.IsUseColumnColor = false;
		Grid_预结算数据.KeyField = "";
		((ControlBase)Grid_预结算数据).LinkType = (emLinkType)0;
		((Control)Grid_预结算数据).Location = new Point(3, 3);
		((Control)Grid_预结算数据).Name = "Grid_预结算数据";
		((ControlBase)Grid_预结算数据).NetInfo = "";
		((ControlBase)Grid_预结算数据).RemoteDataType = "";
		((ControlBase)Grid_预结算数据).RemoteUserGuid = "";
		Grid_预结算数据.ShowCaption = false;
		((Control)Grid_预结算数据).Size = new Size(1160, 225);
		((ControlBase)Grid_预结算数据).SysDate = new DateTime(0L);
		((Control)Grid_预结算数据).TabIndex = 93;
		Grid_预结算数据.TipCaption = "";
		((Control)tab_转换后数据).Controls.Add((Control)(object)Grid_转换后数据);
		tab_转换后数据.Location = new Point(4, 22);
		((Control)tab_转换后数据).Name = "tab_转换后数据";
		((Control)tab_转换后数据).Padding = new Padding(3);
		((Control)tab_转换后数据).Size = new Size(1166, 225);
		tab_转换后数据.TabIndex = 1;
		((Control)tab_转换后数据).Text = "转换后数据";
		tab_转换后数据.UseVisualStyleBackColor = true;
		((ControlBase)Grid_转换后数据).CtrlObject = null;
		((Control)Grid_转换后数据).Dock = (DockStyle)5;
		((ControlBase)Grid_转换后数据).FacadeURL = "";
		Grid_转换后数据.IsAllowSelected = false;
		Grid_转换后数据.IsUseColumnColor = false;
		Grid_转换后数据.KeyField = "";
		((ControlBase)Grid_转换后数据).LinkType = (emLinkType)0;
		((Control)Grid_转换后数据).Location = new Point(3, 3);
		((Control)Grid_转换后数据).Name = "Grid_转换后数据";
		((ControlBase)Grid_转换后数据).NetInfo = "";
		((ControlBase)Grid_转换后数据).RemoteDataType = "";
		((ControlBase)Grid_转换后数据).RemoteUserGuid = "";
		Grid_转换后数据.ShowCaption = false;
		((Control)Grid_转换后数据).Size = new Size(1160, 219);
		((ControlBase)Grid_转换后数据).SysDate = new DateTime(0L);
		((Control)Grid_转换后数据).TabIndex = 92;
		Grid_转换后数据.TipCaption = "";
		((Control)tabPage1).Controls.Add((Control)(object)box_结算笔数);
		((Control)tabPage1).Controls.Add((Control)(object)labaleJS);
		((Control)tabPage1).Controls.Add((Control)(object)box_清算类别);
		((Control)tabPage1).Controls.Add((Control)(object)label7);
		((Control)tabPage1).Controls.Add((Control)(object)box_个人账户支付金额);
		((Control)tabPage1).Controls.Add((Control)(object)label8);
		((Control)tabPage1).Controls.Add((Control)(object)box_医疗费总额);
		((Control)tabPage1).Controls.Add((Control)(object)label9);
		((Control)tabPage1).Controls.Add((Control)(object)RmTime_结束起始日期);
		((Control)tabPage1).Controls.Add((Control)(object)RmTime_对账起始日期);
		((Control)tabPage1).Controls.Add((Control)(object)box_险种);
		((Control)tabPage1).Controls.Add((Control)(object)label6);
		((Control)tabPage1).Controls.Add((Control)(object)box_基金支付总额);
		((Control)tabPage1).Controls.Add((Control)(object)label4);
		((Control)tabPage1).Controls.Add((Control)(object)box_经办机构);
		((Control)tabPage1).Controls.Add((Control)(object)label3);
		((Control)tabPage1).Controls.Add((Control)(object)Btn_总额对账手动);
		tabPage1.Location = new Point(4, 22);
		((Control)tabPage1).Name = "tabPage1";
		((Control)tabPage1).Padding = new Padding(3);
		((Control)tabPage1).Size = new Size(1166, 225);
		tabPage1.TabIndex = 2;
		((Control)tabPage1).Text = "总额对账手动";
		tabPage1.UseVisualStyleBackColor = true;
		((Control)box_结算笔数).Location = new Point(342, 91);
		((Control)box_结算笔数).Name = "box_结算笔数";
		((Control)box_结算笔数).Size = new Size(136, 21);
		((Control)box_结算笔数).TabIndex = 151;
		((Control)labaleJS).AutoSize = true;
		((Control)labaleJS).Location = new Point(283, 95);
		((Control)labaleJS).Name = "labaleJS";
		((Control)labaleJS).Size = new Size(65, 12);
		((Control)labaleJS).TabIndex = 150;
		((Control)labaleJS).Text = "结算笔数：";
		((Control)box_清算类别).Location = new Point(95, 88);
		((Control)box_清算类别).Name = "box_清算类别";
		((Control)box_清算类别).Size = new Size(136, 21);
		((Control)box_清算类别).TabIndex = 149;
		((Control)label7).AutoSize = true;
		((Control)label7).Location = new Point(35, 91);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(65, 12);
		((Control)label7).TabIndex = 148;
		((Control)label7).Text = "清算类别：";
		((Control)box_个人账户支付金额).Location = new Point(342, 67);
		((Control)box_个人账户支付金额).Name = "box_个人账户支付金额";
		((Control)box_个人账户支付金额).Size = new Size(136, 21);
		((Control)box_个人账户支付金额).TabIndex = 147;
		((Control)label8).AutoSize = true;
		((Control)label8).Location = new Point(235, 71);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(113, 12);
		((Control)label8).TabIndex = 146;
		((Control)label8).Text = "个人账户支付金额：";
		((Control)box_医疗费总额).Location = new Point(342, 18);
		((Control)box_医疗费总额).Name = "box_医疗费总额";
		((Control)box_医疗费总额).Size = new Size(136, 21);
		((Control)box_医疗费总额).TabIndex = 145;
		((Control)label9).AutoSize = true;
		((Control)label9).Location = new Point(270, 22);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(77, 12);
		((Control)label9).TabIndex = 144;
		((Control)label9).Text = "医疗费总额：";
		RmTime_结束起始日期.AimField = "";
		RmTime_结束起始日期.Caption = "结束日期:";
		RmTime_结束起始日期.CaptionWidth = 60;
		((ControlBase)RmTime_结束起始日期).CtrlObject = null;
		RmTime_结束起始日期.DefaultValue = "";
		((ControlBase)RmTime_结束起始日期).FacadeURL = "";
		RmTime_结束起始日期.FieldName = "";
		RmTime_结束起始日期.IsMust = false;
		((ControlBase)RmTime_结束起始日期).LinkType = (emLinkType)0;
		((Control)RmTime_结束起始日期).Location = new Point(37, 41);
		((Control)RmTime_结束起始日期).Margin = new Padding(7);
		RmTime_结束起始日期.MaxValue = "0001-01-01 00:00";
		RmTime_结束起始日期.MinValue = "0001-01-01 00:00";
		((Control)RmTime_结束起始日期).Name = "RmTime_结束起始日期";
		((ControlBase)RmTime_结束起始日期).NetInfo = "";
		RmTime_结束起始日期.Relation = "";
		((ControlBase)RmTime_结束起始日期).RemoteDataType = "";
		((ControlBase)RmTime_结束起始日期).RemoteUserGuid = "";
		((Control)RmTime_结束起始日期).Size = new Size(194, 21);
		((ControlBase)RmTime_结束起始日期).SysDate = new DateTime(0L);
		((Control)RmTime_结束起始日期).TabIndex = 137;
		RmTime_结束起始日期.TextBoxEnabled = true;
		RmTime_结束起始日期.UpdateReadOnly = "";
		RmTime_结束起始日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		RmTime_对账起始日期.AimField = "";
		RmTime_对账起始日期.Caption = "起始日期:";
		RmTime_对账起始日期.CaptionWidth = 60;
		((ControlBase)RmTime_对账起始日期).CtrlObject = null;
		RmTime_对账起始日期.DefaultValue = "";
		((ControlBase)RmTime_对账起始日期).FacadeURL = "";
		RmTime_对账起始日期.FieldName = "";
		RmTime_对账起始日期.IsMust = false;
		((ControlBase)RmTime_对账起始日期).LinkType = (emLinkType)0;
		((Control)RmTime_对账起始日期).Location = new Point(37, 18);
		((Control)RmTime_对账起始日期).Margin = new Padding(7);
		RmTime_对账起始日期.MaxValue = "0001-01-01 00:00";
		RmTime_对账起始日期.MinValue = "0001-01-01 00:00";
		((Control)RmTime_对账起始日期).Name = "RmTime_对账起始日期";
		((ControlBase)RmTime_对账起始日期).NetInfo = "";
		RmTime_对账起始日期.Relation = "";
		((ControlBase)RmTime_对账起始日期).RemoteDataType = "";
		((ControlBase)RmTime_对账起始日期).RemoteUserGuid = "";
		((Control)RmTime_对账起始日期).Size = new Size(194, 24);
		((ControlBase)RmTime_对账起始日期).SysDate = new DateTime(0L);
		((Control)RmTime_对账起始日期).TabIndex = 136;
		RmTime_对账起始日期.TextBoxEnabled = true;
		RmTime_对账起始日期.UpdateReadOnly = "";
		RmTime_对账起始日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		((Control)box_险种).Location = new Point(95, 64);
		((Control)box_险种).Name = "box_险种";
		((Control)box_险种).Size = new Size(136, 21);
		((Control)box_险种).TabIndex = 143;
		((Control)label6).AutoSize = true;
		((Control)label6).Location = new Point(49, 67);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(41, 12);
		((Control)label6).TabIndex = 142;
		((Control)label6).Text = "险种：";
		((Control)box_基金支付总额).Location = new Point(342, 43);
		((Control)box_基金支付总额).Name = "box_基金支付总额";
		((Control)box_基金支付总额).Size = new Size(136, 21);
		((Control)box_基金支付总额).TabIndex = 141;
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(258, 46);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(89, 12);
		((Control)label4).TabIndex = 140;
		((Control)label4).Text = "基金支付总额：";
		((Control)box_经办机构).Location = new Point(95, 112);
		((Control)box_经办机构).Name = "box_经办机构";
		((Control)box_经办机构).Size = new Size(136, 21);
		((Control)box_经办机构).TabIndex = 139;
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(35, 115);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(65, 12);
		((Control)label3).TabIndex = 138;
		((Control)label3).Text = "经办机构：";
		((Control)Btn_总额对账手动).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)Btn_总额对账手动).ForeColor = Color.Red;
		((Control)Btn_总额对账手动).Location = new Point(342, 115);
		((Control)Btn_总额对账手动).Name = "Btn_总额对账手动";
		((Control)Btn_总额对账手动).Size = new Size(136, 26);
		((Control)Btn_总额对账手动).TabIndex = 137;
		((Control)Btn_总额对账手动).Text = "总额对账手动";
		((ButtonBase)Btn_总额对账手动).UseVisualStyleBackColor = true;
		((Control)panel2).Controls.Add((Control)(object)btn_数据退费);
		((Control)panel2).Controls.Add((Control)(object)btn_屏蔽单据撤回);
		((Control)panel2).Controls.Add((Control)(object)btn_冲正单据屏蔽);
		((Control)panel2).Controls.Add((Control)(object)label1);
		((Control)panel2).Controls.Add((Control)(object)Txt_经办机构);
		((Control)panel2).Controls.Add((Control)(object)btn_总额对账);
		((Control)panel2).Controls.Add((Control)(object)label2);
		((Control)panel2).Controls.Add((Control)(object)box_单据编号);
		((Control)panel2).Controls.Add((Control)(object)btn_删除退费记录);
		((Control)panel2).Controls.Add((Control)(object)RmTime_结束日期);
		((Control)panel2).Controls.Add((Control)(object)RmTime_起始日期);
		((Control)panel2).Controls.Add((Control)(object)btn_Exit);
		((Control)panel2).Controls.Add((Control)(object)btn_单据加载);
		((Control)panel2).Controls.Add((Control)(object)btn_单据冲正);
		((Control)panel2).Controls.Add((Control)(object)btn_数据还原);
		((Control)panel2).Controls.Add((Control)(object)btn_预结算转结算);
		((Control)panel2).Controls.Add((Control)(object)label5);
		((Control)panel2).Dock = (DockStyle)1;
		((Control)panel2).Location = new Point(3, 17);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(1174, 292);
		((Control)panel2).TabIndex = 120;
		((Control)btn_屏蔽单据撤回).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_屏蔽单据撤回).ForeColor = Color.Red;
		((Control)btn_屏蔽单据撤回).Location = new Point(1001, 4);
		((Control)btn_屏蔽单据撤回).Name = "btn_屏蔽单据撤回";
		((Control)btn_屏蔽单据撤回).Size = new Size(110, 28);
		((Control)btn_屏蔽单据撤回).TabIndex = 135;
		((Control)btn_屏蔽单据撤回).Text = "屏蔽单据撤回";
		((ButtonBase)btn_屏蔽单据撤回).UseVisualStyleBackColor = true;
		((Control)btn_冲正单据屏蔽).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_冲正单据屏蔽).ForeColor = Color.Red;
		((Control)btn_冲正单据屏蔽).Location = new Point(885, 5);
		((Control)btn_冲正单据屏蔽).Name = "btn_冲正单据屏蔽";
		((Control)btn_冲正单据屏蔽).Size = new Size(110, 25);
		((Control)btn_冲正单据屏蔽).TabIndex = 134;
		((Control)btn_冲正单据屏蔽).Text = "冲正单据屏蔽";
		((ButtonBase)btn_冲正单据屏蔽).UseVisualStyleBackColor = true;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(542, 43);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(65, 12);
		((Control)label1).TabIndex = 133;
		((Control)label1).Text = "经办机构：";
		((Control)Txt_经办机构).Location = new Point(613, 37);
		((Control)Txt_经办机构).Name = "Txt_经办机构";
		((Control)Txt_经办机构).Size = new Size(150, 21);
		((Control)Txt_经办机构).TabIndex = 132;
		((Control)btn_总额对账).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_总额对账).ForeColor = Color.Red;
		((Control)btn_总额对账).Location = new Point(419, 35);
		((Control)btn_总额对账).Name = "btn_总额对账";
		((Control)btn_总额对账).Size = new Size(108, 26);
		((Control)btn_总额对账).TabIndex = 131;
		((Control)btn_总额对账).Text = "总额对账(测试)";
		((ButtonBase)btn_总额对账).UseVisualStyleBackColor = true;
		((Control)btn_总额对账).Visible = false;
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(542, 12);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(65, 12);
		((Control)label2).TabIndex = 130;
		((Control)label2).Text = "单据编号：";
		((Control)box_单据编号).Location = new Point(613, 6);
		((Control)box_单据编号).Name = "box_单据编号";
		((Control)box_单据编号).Size = new Size(150, 21);
		((Control)box_单据编号).TabIndex = 129;
		((Control)btn_删除退费记录).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_删除退费记录).ForeColor = Color.Red;
		((Control)btn_删除退费记录).Location = new Point(769, 7);
		((Control)btn_删除退费记录).Name = "btn_删除退费记录";
		((Control)btn_删除退费记录).Size = new Size(110, 25);
		((Control)btn_删除退费记录).TabIndex = 128;
		((Control)btn_删除退费记录).Text = "删除退费记录";
		((ButtonBase)btn_删除退费记录).UseVisualStyleBackColor = true;
		RmTime_结束日期.AimField = "";
		RmTime_结束日期.Caption = "结束日期:";
		RmTime_结束日期.CaptionWidth = 60;
		((ControlBase)RmTime_结束日期).CtrlObject = null;
		RmTime_结束日期.DefaultValue = "";
		((ControlBase)RmTime_结束日期).FacadeURL = "";
		RmTime_结束日期.FieldName = "";
		RmTime_结束日期.IsMust = false;
		((ControlBase)RmTime_结束日期).LinkType = (emLinkType)0;
		((Control)RmTime_结束日期).Location = new Point(16, 37);
		((Control)RmTime_结束日期).Margin = new Padding(7);
		RmTime_结束日期.MaxValue = "0001-01-01 00:00";
		RmTime_结束日期.MinValue = "0001-01-01 00:00";
		((Control)RmTime_结束日期).Name = "RmTime_结束日期";
		((ControlBase)RmTime_结束日期).NetInfo = "";
		RmTime_结束日期.Relation = "";
		((ControlBase)RmTime_结束日期).RemoteDataType = "";
		((ControlBase)RmTime_结束日期).RemoteUserGuid = "";
		((Control)RmTime_结束日期).Size = new Size(170, 21);
		((ControlBase)RmTime_结束日期).SysDate = new DateTime(0L);
		((Control)RmTime_结束日期).TabIndex = 127;
		RmTime_结束日期.TextBoxEnabled = true;
		RmTime_结束日期.UpdateReadOnly = "";
		RmTime_结束日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		RmTime_起始日期.AimField = "";
		RmTime_起始日期.Caption = "起始日期:";
		RmTime_起始日期.CaptionWidth = 60;
		((ControlBase)RmTime_起始日期).CtrlObject = null;
		RmTime_起始日期.DefaultValue = "";
		((ControlBase)RmTime_起始日期).FacadeURL = "";
		RmTime_起始日期.FieldName = "";
		RmTime_起始日期.IsMust = false;
		((ControlBase)RmTime_起始日期).LinkType = (emLinkType)0;
		((Control)RmTime_起始日期).Location = new Point(16, 7);
		((Control)RmTime_起始日期).Margin = new Padding(7);
		RmTime_起始日期.MaxValue = "0001-01-01 00:00";
		RmTime_起始日期.MinValue = "0001-01-01 00:00";
		((Control)RmTime_起始日期).Name = "RmTime_起始日期";
		((ControlBase)RmTime_起始日期).NetInfo = "";
		RmTime_起始日期.Relation = "";
		((ControlBase)RmTime_起始日期).RemoteDataType = "";
		((ControlBase)RmTime_起始日期).RemoteUserGuid = "";
		((Control)RmTime_起始日期).Size = new Size(170, 24);
		((ControlBase)RmTime_起始日期).SysDate = new DateTime(0L);
		((Control)RmTime_起始日期).TabIndex = 126;
		RmTime_起始日期.TextBoxEnabled = true;
		RmTime_起始日期.UpdateReadOnly = "";
		RmTime_起始日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		((Control)btn_Exit).Location = new Point(191, 34);
		((Control)btn_Exit).Margin = new Padding(3, 2, 3, 2);
		((Control)btn_Exit).Name = "btn_Exit";
		((Control)btn_Exit).Size = new Size(108, 26);
		((Control)btn_Exit).TabIndex = 125;
		((Control)btn_Exit).Text = "退出";
		((ButtonBase)btn_Exit).UseVisualStyleBackColor = true;
		((Control)btn_单据加载).ForeColor = Color.Black;
		((Control)btn_单据加载).Location = new Point(191, 4);
		((Control)btn_单据加载).Margin = new Padding(3, 2, 3, 2);
		((Control)btn_单据加载).Name = "btn_单据加载";
		((Control)btn_单据加载).Size = new Size(108, 28);
		((Control)btn_单据加载).TabIndex = 124;
		((Control)btn_单据加载).Text = "预结算单据加载";
		((ButtonBase)btn_单据加载).UseVisualStyleBackColor = true;
		((Control)btn_单据冲正).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_单据冲正).ForeColor = Color.Red;
		((Control)btn_单据冲正).Location = new Point(419, 5);
		((Control)btn_单据冲正).Name = "btn_单据冲正";
		((Control)btn_单据冲正).Size = new Size(108, 26);
		((Control)btn_单据冲正).TabIndex = 123;
		((Control)btn_单据冲正).Text = "单据冲正(手动)";
		((ButtonBase)btn_单据冲正).UseVisualStyleBackColor = true;
		((Control)btn_数据还原).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_数据还原).ForeColor = Color.Red;
		((Control)btn_数据还原).Location = new Point(305, 34);
		((Control)btn_数据还原).Name = "btn_数据还原";
		((Control)btn_数据还原).Size = new Size(108, 27);
		((Control)btn_数据还原).TabIndex = 121;
		((Control)btn_数据还原).Text = "数据还原";
		((ButtonBase)btn_数据还原).UseVisualStyleBackColor = true;
		((Control)btn_预结算转结算).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_预结算转结算).ForeColor = Color.Red;
		((Control)btn_预结算转结算).Location = new Point(305, 5);
		((Control)btn_预结算转结算).Name = "btn_预结算转结算";
		((Control)btn_预结算转结算).Size = new Size(108, 27);
		((Control)btn_预结算转结算).TabIndex = 122;
		((Control)btn_预结算转结算).Text = "预结算转结算";
		((ButtonBase)btn_预结算转结算).UseVisualStyleBackColor = true;
		label5.BorderStyle = (BorderStyle)2;
		((Control)label5).Dock = (DockStyle)2;
		((Control)label5).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label5).ForeColor = Color.Red;
		((Control)label5).Location = new Point(0, 73);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(1174, 219);
		((Control)label5).TabIndex = 120;
		((Control)label5).Text = componentResourceManager.GetString("label5.Text");
		((Control)panel1).Controls.Add((Control)(object)groupBox1);
		((Control)panel1).Dock = (DockStyle)5;
		((Control)panel1).Location = new Point(0, 0);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(1180, 569);
		((Control)panel1).TabIndex = 1;
		((Control)btn_数据退费).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_数据退费).ForeColor = Color.Red;
		((Control)btn_数据退费).Location = new Point(769, 36);
		((Control)btn_数据退费).Name = "btn_数据退费";
		((Control)btn_数据退费).Size = new Size(110, 26);
		((Control)btn_数据退费).TabIndex = 136;
		((Control)btn_数据退费).Text = "数据退费(手动)";
		((ButtonBase)btn_数据退费).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1180, 569);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frmHandleYC";
		((Control)this).Text = "异常单处理";
		((Control)groupBox1).ResumeLayout(false);
		((Control)panel3).ResumeLayout(false);
		((Control)Tab_异常数据显示).ResumeLayout(false);
		((Control)tab_预结算数据).ResumeLayout(false);
		((Control)tab_转换后数据).ResumeLayout(false);
		((Control)tabPage1).ResumeLayout(false);
		((Control)tabPage1).PerformLayout();
		((Control)panel2).ResumeLayout(false);
		((Control)panel2).PerformLayout();
		((Control)panel1).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
