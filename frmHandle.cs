using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using OfficeUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frmHandle : FormBase, IInsureMainApp
{
	private string MedCode = "";

	private string MedName = "";

	private string ErrorMsg = "";

	private MainAppFactory MainApp = null;

	private ObjectFactory MainFactory = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient WebClientYB = null;

	private IContainer components = null;

	private TabControl TabList;

	private Panel panel5;

	private Button btnExit;

	private Button btnExport;

	private Panel panel2;

	private PictureBox pictureBox1;

	private TabPage Tab目录下载;

	private BrowGrid GridMLDLoad;

	private Panel panel8;

	private Button btn医药机构信息获取1201;

	private Button btn字典表查询1901;

	private Button btn医保目录限价信息查询1318;

	private Button btn医药机构目录匹配信息查询1317;

	private Button btn医疗目录与医保目录匹配信息查询1316;

	private Button btn医保目录先自付比例信息查询1319;

	private Button btn中医证候目录下载1315;

	private Button btn中医疾病目录下载1314;

	private Button btn医保目录信息查询1312;

	private Button btn按病种付费病种目录下载1310;

	private Button btn门诊慢特病种目录下载1309;

	private Button btn疾病与诊断目录下载1307;

	private Button btn医用耗材目录下载1306;

	private Button btn医疗服务项目目录下载1305;

	private Button btn民族药品目录查询1304;

	private Button btn医疗机构制剂目录下载1303;

	private Button btn_中药饮片目录下载1302;

	private Button btn_西药中成药目录下载1301;

	private TabPage Tab人员信息查询其它;

	private BrowGrid browGrid1;

	private Panel panel3;

	private Button btn人员信息获取1101;

	private Button btn签退9002;

	private Button btn签到9001;

	private TabPage Tab目录上传取消;

	private BrowGrid GridMLULoad;

	private Panel panel4;

	private Button btn目录加载;

	private ComboBox cmb目录操作;

	private Label label1;

	private Button btn目录操作;

	private Button btn冲正交易2601;

	private Button btn医执人员信息查询5102;

	private Button btn单笔结算下载;

	private TabPage Tab商品盘存上传;

	private BrowGrid Grid商品盘存;

	private Panel panel7;

	private Button btn商品盘存加载;

	private Button btn商品盘存上传;

	private ComboBox cmb商品盘存分类;

	private Label label5;

	private TabPage Tab采购销售单据上传;

	private BrowGrid Grid单据上传;

	private Panel panel6;

	private RmDateTime txt单据上传结束日期;

	private RmDateTime txt单据上传起始日期;

	private Button btn单据上传加载;

	private Button btn单据上传;

	private ComboBox cmb单据上传类型;

	private Label label2;

	private TabPage Tab商品库存变更;

	private BrowGrid Grid商品库存变更;

	private Panel panel9;

	private RmDateTime txt商品库存变更结束日期;

	private RmDateTime txt商品库存变更起始日期;

	private Button btn商品库存变更加载;

	private Button btn商品库存变更上传;

	private ComboBox cmb商品库存变更分类;

	private Label label3;

	private TabPage Tab商品信息删除;

	private BrowGrid Grid进销存删除;

	private Panel panel10;

	private Button btn进销存删除加载;

	private Button btn进销存删除;

	private ComboBox cmb进销存删除分类;

	private Label label4;

	private RmDateTime txt进销存删除结束日期;

	private RmDateTime txt进销存删除起始日期;

	private Button btn总额对账3201;

	private Button btn明细对账3202;

	private Button btn结算清单上传4101;

	private TabPage Tab期初数据;

	private BrowGrid GridExcel;

	private Panel panel11;

	private Button btnExcel文件导入;

	private Button btn国家目录导入;

	private Button btn国家目录匹配导入;

	private Button btn电子处方未核销上传7206;

	private Button btn电子处方配送7205;

	private ComboBox cmbImportType;

	private Label label6;

	private TextBox txtDLoadQueryKey;

	private Label label10;

	private TextBox txtEndNo;

	private Label label9;

	private TextBox txtStartNo;

	private Label label8;

	private Button btn目录下载查询;

	private ComboBox cmbDLoadType;

	private Label label7;

	private Button btn_日期范围总额对账;

	private Button btn_ZSMCJ003;

	public ISystemProfile ParaSystem => MainApp.SystemProfile;

	public ILogInfo OprLogIn => MainApp.LogInfo;

	public IDBAccesser Accesser => MainApp.Accesser;

	public AuxAccesser DataClient => dbLocalHelper;

	public InsureClient ClientYB => WebClientYB;

	public frmHandle()
	{
		InitializeComponent();
		((Form)this).Load += frmHandle_Load;
	}

	private void ConfigUpLoadType()
	{
		txt单据上传起始日期.Value = DateTime.Now;
		txt单据上传结束日期.Value = DateTime.Now;
		txt商品库存变更起始日期.Value = DateTime.Now;
		txt商品库存变更结束日期.Value = DateTime.Now;
		txt进销存删除起始日期.Value = DateTime.Now;
		txt进销存删除结束日期.Value = DateTime.Now;
		bool RetValue = false;
		DataTable upLoadType = Pur_Sell_Balance_DBUtils.GetUpLoadType(emUpLoadType.商品盘存, MainApp.Accesser, ref RetValue);
		cmb商品盘存分类.DataSource = upLoadType;
		((ListControl)cmb商品盘存分类).DisplayMember = "DisplayMember";
		((ListControl)cmb商品盘存分类).ValueMember = "ValueMember";
		((ListControl)cmb商品盘存分类).SelectedIndex = 0;
		DataTable upLoadType2 = Pur_Sell_Balance_DBUtils.GetUpLoadType(emUpLoadType.单据上传, MainApp.Accesser, ref RetValue);
		cmb单据上传类型.DataSource = upLoadType2;
		((ListControl)cmb单据上传类型).DisplayMember = "DisplayMember";
		((ListControl)cmb单据上传类型).ValueMember = "ValueMember";
		((ListControl)cmb单据上传类型).SelectedIndex = 0;
		DataTable upLoadType3 = Pur_Sell_Balance_DBUtils.GetUpLoadType(emUpLoadType.商品库存变更, MainApp.Accesser, ref RetValue);
		cmb商品库存变更分类.DataSource = upLoadType3;
		((ListControl)cmb商品库存变更分类).DisplayMember = "DisplayMember";
		((ListControl)cmb商品库存变更分类).ValueMember = "ValueMember";
		((ListControl)cmb商品库存变更分类).SelectedIndex = 0;
		DataTable upLoadType4 = Pur_Sell_Balance_DBUtils.GetUpLoadType(emUpLoadType.商品信息删除, MainApp.Accesser, ref RetValue);
		cmb进销存删除分类.DataSource = upLoadType4;
		((ListControl)cmb进销存删除分类).DisplayMember = "DisplayMember";
		((ListControl)cmb进销存删除分类).ValueMember = "ValueMember";
		((ListControl)cmb进销存删除分类).SelectedIndex = 0;
	}

	private bool CreateObject()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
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
		if (MainApp.SystemProfile.ListKey["ProCode"].ToString() == "4401")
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
		ConfigUpLoadType();
		DataTable dataSource = Insure_QC_Import.ReaderType();
		cmbImportType.DataSource = dataSource;
		((ListControl)cmbImportType).DisplayMember = "DisplayMember";
		((ListControl)cmbImportType).ValueMember = "ValueMember";
		((ListControl)cmbImportType).SelectedIndex = 0;
		DataTable dataSource2 = ML_DLoad_Query.目录下载查询类型();
		cmbDLoadType.DataSource = dataSource2;
		((ListControl)cmbDLoadType).DisplayMember = "DisplayMember";
		((ListControl)cmbDLoadType).ValueMember = "ValueMember";
		((ListControl)cmbDLoadType).SelectedIndex = 0;
		return true;
	}

	private void RegButtonClick()
	{
		((Control)btn_西药中成药目录下载1301).Click += Btn西药中成药目录下载1301_Click;
		((Control)btn_中药饮片目录下载1302).Click += Btn中药饮片目录下载1302_Click;
		((Control)btn医疗机构制剂目录下载1303).Click += Btn医疗机构制剂目录下载1303_Click;
		((Control)btn民族药品目录查询1304).Click += Btn民族药品目录查询1304_Click;
		((Control)btn医疗服务项目目录下载1305).Click += Btn医疗服务项目目录下载1305_Click;
		((Control)btn医用耗材目录下载1306).Click += Btn医用耗材目录下载1306_Click;
		((Control)btn疾病与诊断目录下载1307).Click += Btn疾病与诊断目录下载1307_Click;
		((Control)btn门诊慢特病种目录下载1309).Click += Btn门诊慢特病种目录下载1309_Click;
		((Control)btn按病种付费病种目录下载1310).Click += Btn按病种付费病种目录下载1310_Click;
		((Control)btn医保目录信息查询1312).Click += Btn医保目录信息查询1312_Click;
		((Control)btn中医疾病目录下载1314).Click += Btn中医疾病目录下载1314_Click;
		((Control)btn中医证候目录下载1315).Click += Btn中医证候目录下载1315_Click;
		((Control)btn医疗目录与医保目录匹配信息查询1316).Click += Btn医疗目录与医保目录匹配信息查询1316_Click;
		((Control)btn医药机构目录匹配信息查询1317).Click += Btn医药机构目录匹配信息查询1317_Click;
		((Control)btn医保目录限价信息查询1318).Click += Btn医保目录限价信息查询1318_Click;
		((Control)btn医保目录先自付比例信息查询1319).Click += Btn医保目录先自付比例信息查询1319_Click;
		((Control)btn字典表查询1901).Click += Btn字典表查询1901_Click;
		((Control)btn医药机构信息获取1201).Click += Btn医药机构信息获取1201_Click;
		((Control)btn目录下载查询).Click += btn目录下载查询_Click;
		((Control)btn人员信息获取1101).Click += Btn人员信息获取1101_Click;
		((Control)btn医执人员信息查询5102).Click += Btn医执人员信息查询5102_Click;
		((Control)btn单笔结算下载).Click += Btn单笔结算下载_Click;
		((Control)btn冲正交易2601).Click += Btn冲正交易2601_Click;
		((Control)btn总额对账3201).Click += Btn总额对账3201_Click;
		((Control)btn明细对账3202).Click += Btn明细对账3202_Click;
		((Control)btn结算清单上传4101).Click += Btn结算清单上传4101_Click;
		((Control)btn签到9001).Click += Btn签到9001_Click;
		((Control)btn签退9002).Click += Btn签退9002_Click;
		((Control)btn电子处方未核销上传7206).Click += Btn电子处方未核销上传7206_Click;
		((Control)btn电子处方配送7205).Click += Btn电子处方配送7205_Click;
		((Control)btn_日期范围总额对账).Click += btn_日期范围总额对账_Click;
		((Control)btn_ZSMCJ003).Click += Btn_ZSMCJ003_Click;
		DataTable dataTable = DataTableUtils.CreateDT("目录操作", "DisplayMember,ValueMember");
		DataTableUtils.AddRow(dataTable, "【3301】目录对照上传", "3301");
		DataTableUtils.AddRow(dataTable, "【3302】目录对照撤销", "3302");
		DataTableUtils.AddRow(dataTable, "【3302A】门店目录调整", "3302A");
		cmb目录操作.DataSource = dataTable;
		((ListControl)cmb目录操作).DisplayMember = "DisplayMember";
		((ListControl)cmb目录操作).ValueMember = "ValueMember";
		((ListControl)cmb目录操作).SelectedIndex = 0;
		cmb目录操作.SelectedIndexChanged += Cmb目录操作_SelectedIndexChanged;
		((Control)btn目录加载).Click += Btn目录加载_Click;
		((Control)btn目录操作).Click += Btn目录操作_Click;
		cmb商品盘存分类.SelectedIndexChanged += Cmb商品盘存分类_SelectedIndexChanged;
		((Control)btn商品盘存加载).Click += Btn商品盘存加载_Click;
		((Control)btn商品盘存上传).Click += Btn商品盘存上传_Click;
		cmb单据上传类型.SelectedIndexChanged += Cmb单据上传类型_SelectedIndexChanged;
		((Control)btn单据上传加载).Click += Btn单据上传加载_Click;
		((Control)btn单据上传).Click += Btn单据上传_Click;
		cmb商品库存变更分类.SelectedIndexChanged += Cmb商品库存变更分类_SelectedIndexChanged;
		((Control)btn商品库存变更加载).Click += Btn商品库存变更加载_Click;
		((Control)btn商品库存变更上传).Click += Btn商品库存变更上传_Click;
		cmb进销存删除分类.SelectedIndexChanged += Cmb进销存删除分类_SelectedIndexChanged;
		((Control)btn进销存删除加载).Click += Btn进销存删除加载_Click;
		((Control)btn进销存删除).Click += Btn进销存删除_Click;
		((Control)btn国家目录导入).Click += Btn国家目录导入_Click;
		((Control)btn国家目录匹配导入).Click += Btn国家目录匹配导入_Click;
		((Control)btnExcel文件导入).Click += btnExcel文件导入_Click;
	}

	private void Btn_ZSMCJ003_Click(object sender, EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!ClientYB.药品追溯码四码对照信息查询_ZSMCJ003_JS("0"))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		((CollectionBase)(object)((ColumnView)GridMLDLoad.advGridView).Columns).Clear();
		GridMLDLoad.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		if (!((Control)GridMLDLoad).Visible)
		{
			((Control)GridMLDLoad).Visible = true;
		}
	}

	private void FormLayoutConfig()
	{
		if (!GlobalControl.InOutFlag)
		{
			TabList.TabPages.Remove(Tab商品盘存上传);
			TabList.TabPages.Remove(Tab采购销售单据上传);
			TabList.TabPages.Remove(Tab商品库存变更);
			TabList.TabPages.Remove(Tab商品信息删除);
		}
		if (MainApp.SystemProfile.ListKey["GDSSZ-QCTabShowFlag"] == "1")
		{
			GlobalControl.QCImportFlag = true;
		}
		else
		{
			GlobalControl.QCImportFlag = false;
		}
		if (!GlobalControl.QCImportFlag)
		{
			TabList.TabPages.Remove(Tab期初数据);
		}
		if (!GlobalControl.MLUpLoadFlag)
		{
			TabList.TabPages.Remove(Tab目录上传取消);
		}
		if (!GlobalControl.RXFlag)
		{
			((Control)btn电子处方未核销上传7206).Visible = false;
			((Control)btn电子处方配送7205).Visible = false;
		}
		if (!GlobalControl.JSListFlag)
		{
			((Control)btn结算清单上传4101).Visible = false;
		}
		if (!GlobalControl.NegFlag)
		{
			((Control)btn冲正交易2601).Visible = false;
		}
		if (!GlobalControl.医执人员信息查询_5102)
		{
			((Control)btn医执人员信息查询5102).Visible = false;
		}
		if (!GlobalControl.单笔结算查询)
		{
			((Control)btn单笔结算下载).Visible = false;
		}
	}

	private void frmHandle_Load(object sender, EventArgs e)
	{
		if (!CreateObject())
		{
			((Form)this).Close();
			return;
		}
		TabList.SelectedIndex = 1;
		RegButtonClick();
		FormLayoutConfig();
	}

	private void Bind商品盘存()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> mKey = new Dictionary<string, string>();
		bool RetValue = false;
		DataSet upLoadData = Pur_Sell_Balance_DBUtils.GetUpLoadData(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("yyyy-MM-dd"), mKey, ((ListControl)cmb商品盘存分类).SelectedValue.ToString(), ((Control)cmb商品盘存分类).Text, MainApp.Accesser, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(Pur_Sell_Balance_DBUtils.ErrorMsg, "系统提示");
			((Control)btn商品盘存上传).Enabled = false;
			return;
		}
		((Control)btn商品盘存上传).Enabled = true;
		((Control)Grid商品盘存).Visible = true;
		((CollectionBase)(object)((ColumnView)Grid商品盘存.advGridView).Columns).Clear();
		Grid商品盘存.BoundToDataSet(upLoadData, upLoadData.Tables[0].TableName);
	}

	private void Btn商品盘存上传_Click(object sender, EventArgs e)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (!Pur_Sell_Balance_UpLoadUtil.UpLoadHandle(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, ((ListControl)cmb商品盘存分类).SelectedValue.ToString(), ((Control)cmb商品盘存分类).Text, Grid商品盘存, MainApp.Accesser, ClientYB, MainApp.LogInfo.UserName))
		{
			MessageBox.Show(Pur_Sell_Balance_UpLoadUtil.ErrorMsg, "系统提示");
		}
		Bind商品盘存();
	}

	private void Btn商品盘存加载_Click(object sender, EventArgs e)
	{
		Bind商品盘存();
	}

	private void Cmb商品盘存分类_SelectedIndexChanged(object sender, EventArgs e)
	{
		Bind商品盘存();
	}

	private void Bind单据上传()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> mKey = new Dictionary<string, string>();
		bool RetValue = false;
		DataSet upLoadData = Pur_Sell_Balance_DBUtils.GetUpLoadData(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, txt单据上传起始日期.Value.ToString("yyyy-MM-dd"), txt单据上传结束日期.Value.ToString("yyyy-MM-dd"), mKey, ((ListControl)cmb单据上传类型).SelectedValue.ToString(), ((Control)cmb单据上传类型).Text, MainApp.Accesser, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(Pur_Sell_Balance_DBUtils.ErrorMsg, "系统提示");
			((Control)btn单据上传).Enabled = false;
			return;
		}
		((Control)btn单据上传).Enabled = true;
		((Control)Grid单据上传).Visible = true;
		((CollectionBase)(object)((ColumnView)Grid单据上传.advGridView).Columns).Clear();
		Grid单据上传.BoundToDataSet(upLoadData, upLoadData.Tables[0].TableName);
	}

	private void Btn单据上传_Click(object sender, EventArgs e)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (!Pur_Sell_Balance_UpLoadUtil.UpLoadHandle(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, ((ListControl)cmb单据上传类型).SelectedValue.ToString(), ((Control)cmb单据上传类型).Text, Grid单据上传, MainApp.Accesser, ClientYB, MainApp.LogInfo.UserName))
		{
			MessageBox.Show(Pur_Sell_Balance_UpLoadUtil.ErrorMsg, "系统提示");
		}
		Bind单据上传();
	}

	private void Btn单据上传加载_Click(object sender, EventArgs e)
	{
		Bind单据上传();
	}

	private void Cmb单据上传类型_SelectedIndexChanged(object sender, EventArgs e)
	{
		Bind单据上传();
	}

	private void Bind商品库存变更()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> mKey = new Dictionary<string, string>();
		bool RetValue = false;
		DataSet upLoadData = Pur_Sell_Balance_DBUtils.GetUpLoadData(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, txt商品库存变更起始日期.Value.ToString("yyyy-MM-dd"), txt商品库存变更结束日期.Value.ToString("yyyy-MM-dd"), mKey, ((ListControl)cmb商品库存变更分类).SelectedValue.ToString(), ((Control)cmb商品库存变更分类).Text, MainApp.Accesser, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(Pur_Sell_Balance_DBUtils.ErrorMsg, "系统提示");
			((Control)btn商品库存变更上传).Enabled = false;
			return;
		}
		((Control)btn商品库存变更上传).Enabled = true;
		((Control)Grid商品库存变更).Visible = true;
		((CollectionBase)(object)((ColumnView)Grid商品库存变更.advGridView).Columns).Clear();
		Grid商品库存变更.BoundToDataSet(upLoadData, upLoadData.Tables[0].TableName);
	}

	private void Btn商品库存变更上传_Click(object sender, EventArgs e)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (!Pur_Sell_Balance_UpLoadUtil.UpLoadHandle(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, ((ListControl)cmb商品库存变更分类).SelectedValue.ToString(), ((Control)cmb商品库存变更分类).Text, Grid商品库存变更, MainApp.Accesser, ClientYB, MainApp.LogInfo.UserName))
		{
			MessageBox.Show(Pur_Sell_Balance_UpLoadUtil.ErrorMsg, "系统提示");
		}
		Bind商品库存变更();
	}

	private void Btn商品库存变更加载_Click(object sender, EventArgs e)
	{
		Bind商品库存变更();
	}

	private void Cmb商品库存变更分类_SelectedIndexChanged(object sender, EventArgs e)
	{
		Bind商品库存变更();
	}

	private void Bind进销存删除()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("[进销存数据类型]", ((ListControl)cmb进销存删除分类).SelectedValue.ToString());
		bool RetValue = false;
		DataSet upLoadData = Pur_Sell_Balance_DBUtils.GetUpLoadData(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, txt进销存删除起始日期.Value.ToString("yyyy-MM-dd"), txt进销存删除结束日期.Value.ToString("yyyy-MM-dd"), dictionary, "3507", ((Control)cmb进销存删除分类).Text, MainApp.Accesser, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(Pur_Sell_Balance_DBUtils.ErrorMsg, "系统提示");
			((Control)btn进销存删除).Enabled = false;
			return;
		}
		((Control)btn进销存删除).Enabled = true;
		((Control)Grid进销存删除).Visible = true;
		((CollectionBase)(object)((ColumnView)Grid进销存删除.advGridView).Columns).Clear();
		Grid进销存删除.BoundToDataSet(upLoadData, upLoadData.Tables[0].TableName);
	}

	private void Btn进销存删除_Click(object sender, EventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!Pur_Sell_Balance_UpLoadUtil.UpLoadHandle(MainApp.SystemProfile.ClientDBType, MainApp.LogInfo.OrgCode, "3507", ((Control)cmb进销存删除分类).Text, Grid进销存删除, MainApp.Accesser, ClientYB, MainApp.LogInfo.UserName))
		{
			MessageBox.Show(Pur_Sell_Balance_UpLoadUtil.ErrorMsg, "系统提示");
		}
		Bind进销存删除();
	}

	private void Btn进销存删除加载_Click(object sender, EventArgs e)
	{
		Bind进销存删除();
	}

	private void Cmb进销存删除分类_SelectedIndexChanged(object sender, EventArgs e)
	{
		Bind进销存删除();
	}

	private bool 目录对照上传3301(DataRow ItemRow)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		string 货号 = ItemRow["货号"].ToString();
		string 品名 = ItemRow["品名"].ToString();
		if (!ClientYB.目录对照上传_3301(货号, 品名, ItemRow))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbLocalHelper.目录对照上传3301更新(货号, ItemRow))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	private void 目录对照上传3301(DataTable dtUpLoad)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		foreach (DataRow row in dtUpLoad.Rows)
		{
			if (!目录对照上传3301(row) && (int)MessageBox.Show("是否操作剩余记录?", "系统提示", (MessageBoxButtons)4, (MessageBoxIcon)32) == 7)
			{
				BindUpLoadML("3301");
				return;
			}
		}
		BindUpLoadML("3301");
	}

	private bool 目录对照撤销3302(DataRow ItemRow)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		string 货号 = ItemRow["货号"].ToString();
		string 品名 = ItemRow["品名"].ToString();
		if (!ClientYB.目录对照撤销_3302(货号, 品名, ItemRow))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbLocalHelper.目录对照撤销3302更新(货号, ItemRow))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	private void 目录对照撤销3302(DataTable dtUpLoad)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		foreach (DataRow row in dtUpLoad.Rows)
		{
			if (!目录对照撤销3302(row) && (int)MessageBox.Show("是否操作剩余记录?", "系统提示", (MessageBoxButtons)4, (MessageBoxIcon)32) == 7)
			{
				BindUpLoadML("3302");
				return;
			}
		}
		BindUpLoadML("3302");
	}

	private bool 门店已上传目录对照撤销3302A(DataRow ItemRow)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		string 货号 = ItemRow["货号"].ToString();
		string 品名 = ItemRow["品名"].ToString();
		if (!ClientYB.目录对照撤销_3302(货号, 品名, ItemRow))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		if (!dbLocalHelper.门店已上传目录撤销3302A更新(MainApp.SystemProfile.ListKey["GDSSZ-ZBCode"], 货号, ItemRow))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		return true;
	}

	private void 门店已上传目录对照撤销3302A(DataTable dtUpLoad)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		foreach (DataRow row in dtUpLoad.Rows)
		{
			if (!门店已上传目录对照撤销3302A(row) && (int)MessageBox.Show("是否操作剩余记录?", "系统提示", (MessageBoxButtons)4, (MessageBoxIcon)32) == 7)
			{
				BindUpLoadML("3302A");
				return;
			}
		}
		BindUpLoadML("3302A");
	}

	private void Btn目录操作_Click(object sender, EventArgs e)
	{
		string text = ((ListControl)cmb目录操作).SelectedValue.ToString();
		if (GridUtils.CheckSelectedRows(((Control)cmb目录操作).Text, GridMLULoad.advGridView))
		{
			DataTable dtUpLoad = GridUtils.ImportSelectedRows(GridMLULoad.advGridView);
			switch (text)
			{
			case "3301":
				目录对照上传3301(dtUpLoad);
				break;
			case "3302":
				目录对照撤销3302(dtUpLoad);
				break;
			case "3302A":
				门店已上传目录对照撤销3302A(dtUpLoad);
				break;
			}
		}
	}

	private void Btn目录加载_Click(object sender, EventArgs e)
	{
		BindUpLoadML(((ListControl)cmb目录操作).SelectedValue.ToString());
	}

	private bool BindUpLoadML(string ValueMember)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = new DataSet();
		string text = "";
		switch (ValueMember)
		{
		case "3301":
			if (!dbLocalHelper.目录对照上传3301())
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				((Control)btn目录操作).Enabled = false;
				return false;
			}
			text = "目录上传";
			break;
		case "3302":
			if (!dbLocalHelper.目录对照撤销3302())
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				((Control)btn目录操作).Enabled = false;
				return false;
			}
			text = "目录取消";
			break;
		case "3302A":
			if (!dbLocalHelper.门店已上传目录撤销3302A(MainApp.SystemProfile.ListKey["GDSSZ-ZBCode"]))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				((Control)btn目录操作).Enabled = false;
				return false;
			}
			text = "门店目录调整";
			break;
		}
		((Control)btn目录操作).Text = text;
		((Control)btn目录操作).Enabled = true;
		((Control)GridMLULoad).Visible = true;
		((CollectionBase)(object)((ColumnView)GridMLULoad.advGridView).Columns).Clear();
		dataSet = dbLocalHelper.dsReturn.Copy();
		GridMLULoad.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		return true;
	}

	private void Cmb目录操作_SelectedIndexChanged(object sender, EventArgs e)
	{
		BindUpLoadML(((ListControl)cmb目录操作).SelectedValue.ToString());
	}

	private void Btn人员信息获取1101_Click(object sender, EventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> paraList = new Dictionary<string, string>();
		frmCardInfo frmCardInfo2 = new frmCardInfo("", MainApp.Accesser, MainApp.LogInfo, MainApp.SystemProfile, dbHelper, ClientYB);
		try
		{
			frmCardInfo2.ParaList = paraList;
			if (frmCardInfo2.LoadForm())
			{
				((Form)frmCardInfo2).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frmCardInfo2)?.Dispose();
		}
	}

	private void Btn医执人员信息查询5102_Click(object sender, EventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		frm医执人员信息查询5102 frm医执人员信息查询5103 = new frm医执人员信息查询5102(MainApp.Accesser, MainApp.SystemProfile, MainApp.LogInfo, ClientYB);
		try
		{
			if (frm医执人员信息查询5103.FormLoad())
			{
				((Form)frm医执人员信息查询5103).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm医执人员信息查询5103)?.Dispose();
		}
	}

	private void Btn单笔结算下载_Click(object sender, EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		frm单笔结算下载参数 frm单笔结算下载参数2 = new frm单笔结算下载参数();
		string 人员编号;
		string 就诊ID;
		string 结算ID;
		try
		{
			if ((int)((Form)frm单笔结算下载参数2).ShowDialog() != 1)
			{
				return;
			}
			人员编号 = frm单笔结算下载参数2.人员编号;
			就诊ID = frm单笔结算下载参数2.就诊ID;
			结算ID = frm单笔结算下载参数2.结算ID;
		}
		finally
		{
			((IDisposable)frm单笔结算下载参数2)?.Dispose();
		}
		if (CommonUtils.结算下载((IAppCommon)(object)MainApp, dbHelper, ClientYB, 人员编号, 就诊ID, 结算ID))
		{
			MessageBox.Show("诊断信息+结算信息+费用明细下载成功！");
		}
	}

	private void Btn冲正交易2601_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		string 人员编号 = "";
		string 原报文MsgID = "";
		string 原交易号码 = "";
		string billNo = "";
		string billType = "";
		frm冲正交易参数 frm冲正交易参数2 = new frm冲正交易参数();
		try
		{
			if ((int)((Form)frm冲正交易参数2).ShowDialog() != 1)
			{
				return;
			}
			人员编号 = frm冲正交易参数2.人员编号;
			原报文MsgID = frm冲正交易参数2.原报文MsgID;
			原交易号码 = frm冲正交易参数2.原交易号码;
		}
		finally
		{
			((IDisposable)frm冲正交易参数2)?.Dispose();
		}
		if (!CommonUtils.冲正交易((IAppCommon)(object)MainApp, dbLocalHelper, ClientYB, billNo, billType, 人员编号, 原报文MsgID, 原交易号码))
		{
			MessageBox.Show("冲正交易失败：" + CommonUtils.ErrorMsg, "系统提示");
		}
		else
		{
			MessageBox.Show("冲正交易成功！");
		}
	}

	private void btn_日期范围总额对账_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		frm日期范围总额对账 frm日期范围总额对账2 = new frm日期范围总额对账(dbLocalHelper, (IAppCommon)(object)MainApp, ClientYB);
		try
		{
			if ((int)((Form)frm日期范围总额对账2).ShowDialog() == 1)
			{
			}
		}
		finally
		{
			((IDisposable)frm日期范围总额对账2)?.Dispose();
		}
	}

	private void Btn总额对账3201_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		frm总额明细对账 frm总额明细对账2 = new frm总额明细对账(ClientYB.sign_no, dbLocalHelper, (IAppCommon)(object)MainApp, ClientYB, emAcctCheckType.总额对账, "");
		try
		{
			if ((int)((Form)frm总额明细对账2).ShowDialog() == 1)
			{
			}
		}
		finally
		{
			((IDisposable)frm总额明细对账2)?.Dispose();
		}
	}

	private void Btn明细对账3202_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		frm总额明细对账 frm总额明细对账2 = new frm总额明细对账(ClientYB.sign_no, dbLocalHelper, (IAppCommon)(object)MainApp, ClientYB, emAcctCheckType.明细对账, "");
		try
		{
			((Form)frm总额明细对账2).ShowDialog();
		}
		finally
		{
			((IDisposable)frm总额明细对账2)?.Dispose();
		}
	}

	private void Btn结算清单上传4101_Click(object sender, EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		frm结算基金清单上传 frm结算基金清单上传2 = new frm结算基金清单上传(ClientYB.sign_no, dbLocalHelper, (IAppCommon)(object)MainApp, ClientYB, "");
		try
		{
			((Form)frm结算基金清单上传2).ShowDialog();
		}
		finally
		{
			((IDisposable)frm结算基金清单上传2)?.Dispose();
		}
	}

	private void Btn签到9001_Click(object sender, EventArgs e)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ClientYB.sign_no.ToString().Trim() == "")
		{
			ClientYB.签到_9001();
		}
		else
		{
			MessageBox.Show("签到成功");
		}
	}

	private void Btn签退9002_Click(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		string sign_no = ClientYB.sign_no;
		if ((int)MessageBox.Show("确认要将当前签到流水号【" + ClientYB.sign_no + "】签退吗?", "系统提示", (MessageBoxButtons)4) == 6 && ClientYB.签退_9002())
		{
			MessageBox.Show("签退成功");
			((Form)this).Close();
		}
	}

	private void Btn电子处方未核销上传7206_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		frm电子处方未核销上传7206 frm电子处方未核销上传7207 = new frm电子处方未核销上传7206(dbLocalHelper, dbHelper, ClientYB);
		try
		{
			((Form)frm电子处方未核销上传7207).ShowDialog();
		}
		finally
		{
			((IDisposable)frm电子处方未核销上传7207)?.Dispose();
		}
	}

	private void Btn电子处方配送7205_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		frm配送信息上传7205 frm配送信息上传7206 = new frm配送信息上传7205(dbLocalHelper, dbHelper, ClientYB);
		try
		{
			((Form)frm配送信息上传7206).ShowDialog();
		}
		finally
		{
			((IDisposable)frm配送信息上传7206)?.Dispose();
		}
	}

	private void btn目录下载查询_Click(object sender, EventArgs e)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		bool RetValue = false;
		DataSet dataSet = ML_DLoad_Query.中心目录查询(((ListControl)cmbDLoadType).SelectedValue.ToString(), ((Control)cmbDLoadType).Text, MainApp.Accesser, MainApp.SystemProfile, MainApp.LogInfo, ((Control)txtStartNo).Text, ((Control)txtEndNo).Text, ((Control)txtDLoadQueryKey).Text, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(ML_DLoad_Query.ErrorMsg, "系统提示");
			return;
		}
		((CollectionBase)(object)((ColumnView)GridMLDLoad.advGridView).Columns).Clear();
		GridMLDLoad.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		if (!((Control)GridMLDLoad).Visible)
		{
			((Control)GridMLDLoad).Visible = true;
		}
	}

	private void Btn医药机构信息获取1201_Click(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string 定点医疗服务机构类型 = "2";
		if (!ClientYB.医药机构信息获取_1201(定点医疗服务机构类型))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		dataSet = ClientYB.dsReturn.Copy();
		BindML(dataSet);
		if (!dbLocalHelper.医药机构信息获取1201(dataSet))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
	}

	private void Btn字典表查询1901_Click(object sender, EventArgs e)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		DataSet dataSet = null;
		DataSet dataSet2 = null;
		DataSet dataSet3 = null;
		text3 = MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
		text5 = "1";
		text4 = "2000-01-01";
		text3 = "";
		if (!dbLocalHelper.字典表下载1901类型())
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		dataSet3 = dbLocalHelper.dsReturn.Copy();
		int num = 0;
		for (int i = 0; i < dataSet3.Tables[0].Rows.Count; i++)
		{
			text = dataSet3.Tables[0].Rows[i]["DataType"].ToString();
			text2 = dataSet3.Tables[0].Rows[i]["ParentCode"].ToString();
			if (dataSet3.Tables[0].Rows[i]["ParentCode"].ToString() != "")
			{
				text3 = dataSet3.Tables[0].Rows[i]["ParentCode"].ToString();
			}
			if (!ClientYB.字典表查询_1901(text, text2, text3, text4, text5))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (i == 0)
			{
				dataSet2 = dataSet.Copy();
				continue;
			}
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				dataSet2.Tables[0].ImportRow(row);
			}
		}
		BindML(dataSet2);
		if (!dbLocalHelper.字典表查询1901(dataSet2))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
		}
	}

	private void Btn医保目录先自付比例信息查询1319_Click(object sender, EventArgs e)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string EndFlag = "false";
		string 更新时间 = MainApp.SystemProfile.ListKey["GDSSZ-MLUpdateDate"];
		string text = "1";
		string 本页数据量 = MainApp.SystemProfile.ListKey["GDSSZ-DLoadPageSize"];
		string 参保机构医保区划 = MainApp.SystemProfile.ListKey["GDSSZ1316-insu_admdvs"];
		string 开始日期 = "";
		while (EndFlag.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!ClientYB.医保目录先自付比例信息查询_1319(开始日期, 参保机构医保区划, 更新时间, text, 本页数据量, ref EndFlag))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医保目录先自付比例信息查询1319(dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			text = (int.Parse(text) + 1).ToString();
			if (!dbLocalHelper.目录下载版本号更新("1319", text))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("医保目录先自付比例信息查询1319下载成功！");
	}

	private void Btn医保目录限价信息查询1318_Click(object sender, EventArgs e)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string EndFlag = "false";
		string 更新时间 = MainApp.SystemProfile.ListKey["GDSSZ-MLUpdateDate"];
		string text = "1";
		string 本页数据量 = MainApp.SystemProfile.ListKey["GDSSZ-DLoadPageSize"];
		string 参保机构医保区划 = MainApp.SystemProfile.ListKey["GDSSZ1316-insu_admdvs"];
		string 开始日期 = "2000-01-01";
		while (EndFlag.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!ClientYB.医保目录限价信息查询_1318(开始日期, 参保机构医保区划, 更新时间, text, 本页数据量, ref EndFlag))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医保目录限价信息查询1318(dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			text = (int.Parse(text) + 1).ToString();
			if (!dbLocalHelper.目录下载版本号更新("1318", text))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("医保目录限价信息查询1318下载成功！");
	}

	private void Btn医药机构目录匹配信息查询1317_Click(object sender, EventArgs e)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string EndFlag = "false";
		string 更新时间 = MainApp.SystemProfile.ListKey["GDSSZ-MLUpdateDate"];
		string text = "1";
		string 本页数据量 = MainApp.SystemProfile.ListKey["GDSSZ-DLoadPageSize"];
		string 参保机构医保区划 = MainApp.SystemProfile.ListKey["GDSSZ1316-insu_admdvs"];
		while (EndFlag.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!ClientYB.医药机构目录匹配信息查询_1317(MainApp.SystemProfile.AppOrgID, 参保机构医保区划, 更新时间, text, 本页数据量, ref EndFlag))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医药机构目录匹配信息查询1317(dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			text = (int.Parse(text) + 1).ToString();
		}
		MessageBox.Show("医药机构目录匹配信息查询1317下载成功！");
	}

	private void Btn医疗目录与医保目录匹配信息查询1316_Click(object sender, EventArgs e)
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string EndFlag = "false";
		string 更新时间 = MainApp.SystemProfile.ListKey["GDSSZ-MLUpdateDate"];
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1316Verion"];
		string 本页数据量 = MainApp.SystemProfile.ListKey["GDSSZ-DLoadPageSize"];
		string 参保机构医保区划 = MainApp.SystemProfile.ListKey["GDSSZ1316-insu_admdvs"];
		string 医保目录编码 = "";
		while (EndFlag.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!ClientYB.医疗目录与医保目录匹配信息查询_1316(医保目录编码, 参保机构医保区划, 更新时间, text, 本页数据量, ref EndFlag))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				continue;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医疗目录与医保目录匹配信息查询1316(dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (!dbLocalHelper.目录下载版本号更新("1316", text))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			text = (int.Parse(text) + 1).ToString();
		}
		MessageBox.Show("医疗目录与医保目录匹配信息查询1316下载成功！");
	}

	private void Btn中医证候目录下载1315_Click(object sender, EventArgs e)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1315Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.中医证候目录下载_1315(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.中医证候目录下载1315(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (text2.Equals("null", StringComparison.InvariantCultureIgnoreCase))
			{
				break;
			}
			if (!dbLocalHelper.目录下载版本号更新("1315", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn中医疾病目录下载1314_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1314Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.中医疾病目录下载_1314(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.中医疾病目录下载1314(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1314", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn医保目录信息查询1312_Click(object sender, EventArgs e)
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string EndFlag = "false";
		string 更新时间 = MainApp.SystemProfile.ListKey["GDSSZ-MLUpdateDate"];
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1312Verion"];
		string 本页数据量 = MainApp.SystemProfile.ListKey["GDSSZ-DLoadPageSize"];
		string 参保机构医保区划 = MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
		string 医保目录编码 = "";
		while (EndFlag.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!ClientYB.医保目录信息查询_1312(医保目录编码, 参保机构医保区划, 更新时间, text, 本页数据量, ref EndFlag))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医保目录信息查询1312(dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (!dbLocalHelper.目录下载版本号更新("1312", text))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			text = (int.Parse(text) + 1).ToString();
		}
		MessageBox.Show("医保目录信息查询1312下载成功！");
	}

	private void Btn按病种付费病种目录下载1310_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1310Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.按病种付费病种目录下载_1310(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.按病种付费病种目录下载1310(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1310", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn门诊慢特病种目录下载1309_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1309Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.门诊慢特病种目录下载_1309(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.门诊慢特病种目录下载1309(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1309", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn疾病与诊断目录下载1307_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1307Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.疾病与诊断目录下载_1307(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.疾病与诊断目录下载1307(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1307", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn医用耗材目录下载1306_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1306Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.医用耗材目录下载_1306(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医用耗材目录下载1306(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1306", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn医疗服务项目目录下载1305_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1305Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.医疗服务项目目录下载_1305(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医疗服务项目目录下载1305(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1305", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn民族药品目录查询1304_Click(object sender, EventArgs e)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		string EndFlag = "false";
		string 更新时间 = MainApp.SystemProfile.ListKey["GDSSZ-MLUpdateDate"];
		string text = "1";
		string 本页数据量 = MainApp.SystemProfile.ListKey["GDSSZ-DLoadPageSize"];
		string text2 = MainApp.SystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
		while (EndFlag.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			if (!ClientYB.民族药品目录查询_1304(更新时间, text, 本页数据量, ref EndFlag))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.民族药品目录查询1304(dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			text = (int.Parse(text) + 1).ToString();
		}
		MessageBox.Show("民族药品目录查询1304下载成功！");
	}

	private void Btn医疗机构制剂目录下载1303_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1303Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.医疗机构制剂目录下载_1303(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.医疗机构制剂目录下载1303(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1303", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn中药饮片目录下载1302_Click(object sender, EventArgs e)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1302Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.中药饮片目录下载_1302(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (!dbLocalHelper.中药饮片目录下载1302(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1302", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void Btn西药中成药目录下载1301_Click(object sender, EventArgs e)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = null;
		int num = 0;
		string text = MainApp.SystemProfile.ListKey["GDSSZ-1301Verion"];
		string text2 = text;
		while (num <= 500)
		{
			if (!ClientYB.西药中成药目录下载_1301(text2))
			{
				MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dataSet = ClientYB.dsReturn.Copy();
			dataSet.WriteXml("西药中成药目录下载_1301.xml");
			if (!dbLocalHelper.西药中成药目录下载1301(text2, dataSet))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				break;
			}
			text2 = dataSet.Tables[0].Rows[0]["版本名称"].ToString();
			if (!dbLocalHelper.目录下载版本号更新("1301", text2))
			{
				MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		MessageBox.Show("目录下载成功");
	}

	private void BindML(DataSet MLData)
	{
		if (!((Control)GridMLDLoad).Visible)
		{
			((Control)GridMLDLoad).Visible = true;
		}
		((CollectionBase)(object)((ColumnView)GridMLDLoad.advGridView).Columns).Clear();
		GridMLDLoad.BoundToDataSet(MLData, MLData.Tables[0].TableName);
	}

	private void btnExcel文件导入_Click(object sender, EventArgs e)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (Insure_QC_Import.Read_ExcelFile(MainApp.SystemProfile.ListKey["GDSSZ-ZBCode"], ((ListControl)cmbImportType).SelectedValue.ToString(), ((Control)cmbImportType).Text, MainApp.Accesser, MainApp.SystemProfile, MainApp.LogInfo, GridExcel))
		{
			MessageBox.Show(((Control)cmbImportType).Text + "导入成功！");
		}
	}

	private void Btn国家目录匹配导入_Click(object sender, EventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = new DataSet();
		if (!ExcelReader.ReaderFile(dataSet))
		{
			LogHelper.WriteLog("国家目录匹配导入", ExcelReader.ErrorMsg);
			MessageBox.Show(ExcelReader.ErrorMsg, "系统提示");
			return;
		}
		if (!dbLocalHelper.国家目录匹配保存(dataSet))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		((CollectionBase)(object)((ColumnView)GridExcel.advGridView).Columns).Clear();
		GridExcel.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		if (!((Control)GridExcel).Visible)
		{
			((Control)GridExcel).Visible = true;
		}
	}

	private void Btn国家目录导入_Click(object sender, EventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		DataSet dataSet = new DataSet();
		if (!ExcelReader.ReaderFile(dataSet))
		{
			LogHelper.WriteLog("国家目录导入", ExcelReader.ErrorMsg);
			MessageBox.Show(ExcelReader.ErrorMsg, "系统提示");
			return;
		}
		if (!dbLocalHelper.国家目录保存(dataSet))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return;
		}
		((CollectionBase)(object)((ColumnView)GridExcel.advGridView).Columns).Clear();
		GridExcel.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		if (!((Control)GridExcel).Visible)
		{
			((Control)GridExcel).Visible = true;
		}
	}

	private void btn字典表查询测试_Click(object sender, EventArgs e)
	{
		ClientYB.字典表查询_1901("PSN_CERT_TYPE", "", "", "2000-01-01", "1");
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
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected Obj, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected Obj, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected Obj, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected Obj, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected Obj, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected Obj, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected Obj, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected Obj, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected Obj, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected Obj, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected Obj, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected Obj, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected Obj, but got Unknown
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Expected Obj, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected Obj, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected Obj, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected Obj, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected Obj, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected Obj, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected Obj, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected Obj, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected Obj, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected Obj, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected Obj, but got Unknown
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected Obj, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected Obj, but got Unknown
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected Obj, but got Unknown
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected Obj, but got Unknown
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Expected Obj, but got Unknown
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Expected Obj, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected Obj, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Expected Obj, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected Obj, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Expected Obj, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Expected Obj, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected Obj, but got Unknown
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected Obj, but got Unknown
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Expected Obj, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Expected Obj, but got Unknown
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected Obj, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Expected Obj, but got Unknown
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected Obj, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected Obj, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected Obj, but got Unknown
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected Obj, but got Unknown
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b08: Expected Obj, but got Unknown
		//IL_208d: Unknown result type (might be due to invalid IL or missing references)
		//IL_215d: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2585: Unknown result type (might be due to invalid IL or missing references)
		//IL_28e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_29b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_307b: Unknown result type (might be due to invalid IL or missing references)
		//IL_314b: Unknown result type (might be due to invalid IL or missing references)
		//IL_338a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3527: Unknown result type (might be due to invalid IL or missing references)
		//IL_3814: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_407e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4628: Unknown result type (might be due to invalid IL or missing references)
		//IL_4632: Expected Obj, but got Unknown
		//IL_470f: Unknown result type (might be due to invalid IL or missing references)
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmHandle));
		TabList = new TabControl();
		Tab目录下载 = new TabPage();
		GridMLDLoad = new BrowGrid();
		panel8 = new Panel();
		btn_ZSMCJ003 = new Button();
		txtDLoadQueryKey = new TextBox();
		label10 = new Label();
		txtEndNo = new TextBox();
		label9 = new Label();
		txtStartNo = new TextBox();
		label8 = new Label();
		btn目录下载查询 = new Button();
		cmbDLoadType = new ComboBox();
		label7 = new Label();
		btn医用耗材目录下载1306 = new Button();
		btn医药机构信息获取1201 = new Button();
		btn_西药中成药目录下载1301 = new Button();
		btn字典表查询1901 = new Button();
		btn_中药饮片目录下载1302 = new Button();
		btn医保目录限价信息查询1318 = new Button();
		btn医疗机构制剂目录下载1303 = new Button();
		btn医药机构目录匹配信息查询1317 = new Button();
		btn民族药品目录查询1304 = new Button();
		btn医疗目录与医保目录匹配信息查询1316 = new Button();
		btn医疗服务项目目录下载1305 = new Button();
		btn医保目录先自付比例信息查询1319 = new Button();
		btn疾病与诊断目录下载1307 = new Button();
		btn中医证候目录下载1315 = new Button();
		btn门诊慢特病种目录下载1309 = new Button();
		btn中医疾病目录下载1314 = new Button();
		btn按病种付费病种目录下载1310 = new Button();
		btn医保目录信息查询1312 = new Button();
		Tab人员信息查询其它 = new TabPage();
		browGrid1 = new BrowGrid();
		panel3 = new Panel();
		btn_日期范围总额对账 = new Button();
		btn电子处方配送7205 = new Button();
		btn电子处方未核销上传7206 = new Button();
		btn结算清单上传4101 = new Button();
		btn明细对账3202 = new Button();
		btn总额对账3201 = new Button();
		btn单笔结算下载 = new Button();
		btn医执人员信息查询5102 = new Button();
		btn冲正交易2601 = new Button();
		btn人员信息获取1101 = new Button();
		btn签退9002 = new Button();
		btn签到9001 = new Button();
		Tab目录上传取消 = new TabPage();
		GridMLULoad = new BrowGrid();
		panel4 = new Panel();
		btn目录加载 = new Button();
		cmb目录操作 = new ComboBox();
		label1 = new Label();
		btn目录操作 = new Button();
		Tab商品盘存上传 = new TabPage();
		Grid商品盘存 = new BrowGrid();
		panel7 = new Panel();
		btn商品盘存加载 = new Button();
		btn商品盘存上传 = new Button();
		cmb商品盘存分类 = new ComboBox();
		label5 = new Label();
		Tab采购销售单据上传 = new TabPage();
		Grid单据上传 = new BrowGrid();
		panel6 = new Panel();
		txt单据上传结束日期 = new RmDateTime();
		txt单据上传起始日期 = new RmDateTime();
		btn单据上传加载 = new Button();
		btn单据上传 = new Button();
		cmb单据上传类型 = new ComboBox();
		label2 = new Label();
		Tab商品库存变更 = new TabPage();
		Grid商品库存变更 = new BrowGrid();
		panel9 = new Panel();
		txt商品库存变更结束日期 = new RmDateTime();
		txt商品库存变更起始日期 = new RmDateTime();
		btn商品库存变更加载 = new Button();
		btn商品库存变更上传 = new Button();
		cmb商品库存变更分类 = new ComboBox();
		label3 = new Label();
		Tab商品信息删除 = new TabPage();
		Grid进销存删除 = new BrowGrid();
		panel10 = new Panel();
		txt进销存删除结束日期 = new RmDateTime();
		txt进销存删除起始日期 = new RmDateTime();
		btn进销存删除加载 = new Button();
		btn进销存删除 = new Button();
		cmb进销存删除分类 = new ComboBox();
		label4 = new Label();
		Tab期初数据 = new TabPage();
		GridExcel = new BrowGrid();
		panel11 = new Panel();
		cmbImportType = new ComboBox();
		label6 = new Label();
		btnExcel文件导入 = new Button();
		btn国家目录导入 = new Button();
		btn国家目录匹配导入 = new Button();
		panel5 = new Panel();
		btnExit = new Button();
		btnExport = new Button();
		panel2 = new Panel();
		pictureBox1 = new PictureBox();
		((Control)TabList).SuspendLayout();
		((Control)Tab目录下载).SuspendLayout();
		((Control)panel8).SuspendLayout();
		((Control)Tab人员信息查询其它).SuspendLayout();
		((Control)panel3).SuspendLayout();
		((Control)Tab目录上传取消).SuspendLayout();
		((Control)panel4).SuspendLayout();
		((Control)Tab商品盘存上传).SuspendLayout();
		((Control)panel7).SuspendLayout();
		((Control)Tab采购销售单据上传).SuspendLayout();
		((Control)panel6).SuspendLayout();
		((Control)Tab商品库存变更).SuspendLayout();
		((Control)panel9).SuspendLayout();
		((Control)Tab商品信息删除).SuspendLayout();
		((Control)panel10).SuspendLayout();
		((Control)Tab期初数据).SuspendLayout();
		((Control)panel11).SuspendLayout();
		((Control)panel5).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((ISupportInitialize)pictureBox1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)TabList).Controls.Add((Control)(object)Tab目录下载);
		((Control)TabList).Controls.Add((Control)(object)Tab人员信息查询其它);
		((Control)TabList).Controls.Add((Control)(object)Tab目录上传取消);
		((Control)TabList).Controls.Add((Control)(object)Tab商品盘存上传);
		((Control)TabList).Controls.Add((Control)(object)Tab采购销售单据上传);
		((Control)TabList).Controls.Add((Control)(object)Tab商品库存变更);
		((Control)TabList).Controls.Add((Control)(object)Tab商品信息删除);
		((Control)TabList).Controls.Add((Control)(object)Tab期初数据);
		((Control)TabList).Dock = (DockStyle)5;
		((Control)TabList).Location = new Point(0, 61);
		TabList.Multiline = true;
		((Control)TabList).Name = "TabList";
		TabList.SelectedIndex = 0;
		((Control)TabList).Size = new Size(1209, 565);
		((Control)TabList).TabIndex = 11;
		((Control)Tab目录下载).Controls.Add((Control)(object)GridMLDLoad);
		((Control)Tab目录下载).Controls.Add((Control)(object)panel8);
		Tab目录下载.Location = new Point(4, 22);
		((Control)Tab目录下载).Name = "Tab目录下载";
		((Control)Tab目录下载).Size = new Size(1201, 539);
		Tab目录下载.TabIndex = 7;
		((Control)Tab目录下载).Text = "目录+字典表下载";
		Tab目录下载.UseVisualStyleBackColor = true;
		((ControlBase)GridMLDLoad).CtrlObject = null;
		((Control)GridMLDLoad).Dock = (DockStyle)5;
		((ControlBase)GridMLDLoad).FacadeURL = "";
		GridMLDLoad.IsAllowSelected = false;
		GridMLDLoad.IsUseColumnColor = false;
		GridMLDLoad.KeyField = "";
		((ControlBase)GridMLDLoad).LinkType = (emLinkType)0;
		((Control)GridMLDLoad).Location = new Point(0, 156);
		((Control)GridMLDLoad).Margin = new Padding(2);
		((Control)GridMLDLoad).Name = "GridMLDLoad";
		((ControlBase)GridMLDLoad).NetInfo = "";
		((ControlBase)GridMLDLoad).RemoteDataType = "";
		((ControlBase)GridMLDLoad).RemoteUserGuid = "";
		GridMLDLoad.ShowCaption = false;
		((Control)GridMLDLoad).Size = new Size(1201, 383);
		((ControlBase)GridMLDLoad).SysDate = new DateTime(0L);
		((Control)GridMLDLoad).TabIndex = 87;
		GridMLDLoad.TipCaption = "";
		((Control)GridMLDLoad).Visible = false;
		((Control)panel8).Controls.Add((Control)(object)btn_ZSMCJ003);
		((Control)panel8).Controls.Add((Control)(object)txtDLoadQueryKey);
		((Control)panel8).Controls.Add((Control)(object)label10);
		((Control)panel8).Controls.Add((Control)(object)txtEndNo);
		((Control)panel8).Controls.Add((Control)(object)label9);
		((Control)panel8).Controls.Add((Control)(object)txtStartNo);
		((Control)panel8).Controls.Add((Control)(object)label8);
		((Control)panel8).Controls.Add((Control)(object)btn目录下载查询);
		((Control)panel8).Controls.Add((Control)(object)cmbDLoadType);
		((Control)panel8).Controls.Add((Control)(object)label7);
		((Control)panel8).Controls.Add((Control)(object)btn医用耗材目录下载1306);
		((Control)panel8).Controls.Add((Control)(object)btn医药机构信息获取1201);
		((Control)panel8).Controls.Add((Control)(object)btn_西药中成药目录下载1301);
		((Control)panel8).Controls.Add((Control)(object)btn字典表查询1901);
		((Control)panel8).Controls.Add((Control)(object)btn_中药饮片目录下载1302);
		((Control)panel8).Controls.Add((Control)(object)btn医保目录限价信息查询1318);
		((Control)panel8).Controls.Add((Control)(object)btn医疗机构制剂目录下载1303);
		((Control)panel8).Controls.Add((Control)(object)btn医药机构目录匹配信息查询1317);
		((Control)panel8).Controls.Add((Control)(object)btn民族药品目录查询1304);
		((Control)panel8).Controls.Add((Control)(object)btn医疗目录与医保目录匹配信息查询1316);
		((Control)panel8).Controls.Add((Control)(object)btn医疗服务项目目录下载1305);
		((Control)panel8).Controls.Add((Control)(object)btn医保目录先自付比例信息查询1319);
		((Control)panel8).Controls.Add((Control)(object)btn疾病与诊断目录下载1307);
		((Control)panel8).Controls.Add((Control)(object)btn中医证候目录下载1315);
		((Control)panel8).Controls.Add((Control)(object)btn门诊慢特病种目录下载1309);
		((Control)panel8).Controls.Add((Control)(object)btn中医疾病目录下载1314);
		((Control)panel8).Controls.Add((Control)(object)btn按病种付费病种目录下载1310);
		((Control)panel8).Controls.Add((Control)(object)btn医保目录信息查询1312);
		((Control)panel8).Dock = (DockStyle)1;
		((Control)panel8).Location = new Point(0, 0);
		((Control)panel8).Name = "panel8";
		((Control)panel8).Size = new Size(1201, 156);
		((Control)panel8).TabIndex = 86;
		((Control)btn_ZSMCJ003).ForeColor = Color.Red;
		((Control)btn_ZSMCJ003).Location = new Point(852, 94);
		((Control)btn_ZSMCJ003).Name = "btn_ZSMCJ003";
		((Control)btn_ZSMCJ003).Size = new Size(104, 23);
		((Control)btn_ZSMCJ003).TabIndex = 99;
		((Control)btn_ZSMCJ003).Text = "追溯码信息查询";
		((ButtonBase)btn_ZSMCJ003).UseVisualStyleBackColor = true;
		((Control)txtDLoadQueryKey).Location = new Point(422, 124);
		((Control)txtDLoadQueryKey).Name = "txtDLoadQueryKey";
		((Control)txtDLoadQueryKey).Size = new Size(136, 21);
		((Control)txtDLoadQueryKey).TabIndex = 98;
		((Control)label10).Location = new Point(366, 124);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(59, 23);
		((Control)label10).TabIndex = 97;
		((Control)label10).Text = "查询条件";
		label10.TextAlign = (ContentAlignment)16;
		((Control)txtEndNo).Location = new Point(629, 127);
		((Control)txtEndNo).Name = "txtEndNo";
		((Control)txtEndNo).Size = new Size(140, 21);
		((Control)txtEndNo).TabIndex = 96;
		((Control)txtEndNo).Text = "500";
		((Control)label9).Location = new Point(564, 124);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(59, 23);
		((Control)label9).TabIndex = 95;
		((Control)label9).Text = "结束序号";
		label9.TextAlign = (ContentAlignment)16;
		((Control)txtStartNo).Location = new Point(629, 98);
		((Control)txtStartNo).Name = "txtStartNo";
		((Control)txtStartNo).Size = new Size(140, 21);
		((Control)txtStartNo).TabIndex = 94;
		((Control)txtStartNo).Text = "1";
		((Control)label8).Location = new Point(564, 97);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(59, 23);
		((Control)label8).TabIndex = 93;
		((Control)label8).Text = "起始序号";
		label8.TextAlign = (ContentAlignment)16;
		((Control)btn目录下载查询).Location = new Point(775, 94);
		((Control)btn目录下载查询).Name = "btn目录下载查询";
		((Control)btn目录下载查询).Size = new Size(70, 23);
		((Control)btn目录下载查询).TabIndex = 92;
		((Control)btn目录下载查询).Text = "目录下载查询";
		((ButtonBase)btn目录下载查询).UseVisualStyleBackColor = true;
		((ListControl)cmbDLoadType).FormattingEnabled = true;
		((Control)cmbDLoadType).Location = new Point(422, 97);
		((Control)cmbDLoadType).Name = "cmbDLoadType";
		((Control)cmbDLoadType).Size = new Size(136, 20);
		((Control)cmbDLoadType).TabIndex = 91;
		((Control)label7).Location = new Point(366, 96);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(59, 23);
		((Control)label7).TabIndex = 90;
		((Control)label7).Text = "查询类型";
		label7.TextAlign = (ContentAlignment)16;
		((Control)btn医用耗材目录下载1306).Location = new Point(8, 39);
		((Control)btn医用耗材目录下载1306).Name = "btn医用耗材目录下载1306";
		((Control)btn医用耗材目录下载1306).Size = new Size(175, 23);
		((Control)btn医用耗材目录下载1306).TabIndex = 73;
		((Control)btn医用耗材目录下载1306).Text = "【1306】医用耗材目录下载";
		((ButtonBase)btn医用耗材目录下载1306).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn医用耗材目录下载1306).UseVisualStyleBackColor = true;
		((Control)btn医药机构信息获取1201).Location = new Point(189, 126);
		((Control)btn医药机构信息获取1201).Name = "btn医药机构信息获取1201";
		((Control)btn医药机构信息获取1201).Size = new Size(170, 23);
		((Control)btn医药机构信息获取1201).TabIndex = 87;
		((Control)btn医药机构信息获取1201).Text = "【1201】医药机构信息获取";
		((ButtonBase)btn医药机构信息获取1201).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn医药机构信息获取1201).UseVisualStyleBackColor = true;
		((Control)btn_西药中成药目录下载1301).Location = new Point(7, 10);
		((Control)btn_西药中成药目录下载1301).Name = "btn_西药中成药目录下载1301";
		((Control)btn_西药中成药目录下载1301).Size = new Size(176, 23);
		((Control)btn_西药中成药目录下载1301).TabIndex = 68;
		((Control)btn_西药中成药目录下载1301).Text = "【1301】西药中成药目录下载";
		((ButtonBase)btn_西药中成药目录下载1301).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_西药中成药目录下载1301).UseVisualStyleBackColor = true;
		((Control)btn字典表查询1901).Location = new Point(189, 97);
		((Control)btn字典表查询1901).Name = "btn字典表查询1901";
		((Control)btn字典表查询1901).Size = new Size(170, 23);
		((Control)btn字典表查询1901).TabIndex = 84;
		((Control)btn字典表查询1901).Text = "【1901】字典表查询";
		((ButtonBase)btn字典表查询1901).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn字典表查询1901).UseVisualStyleBackColor = true;
		((Control)btn_中药饮片目录下载1302).Location = new Point(189, 10);
		((Control)btn_中药饮片目录下载1302).Name = "btn_中药饮片目录下载1302";
		((Control)btn_中药饮片目录下载1302).Size = new Size(170, 23);
		((Control)btn_中药饮片目录下载1302).TabIndex = 69;
		((Control)btn_中药饮片目录下载1302).Text = "【1302】中药饮片目录下载";
		((ButtonBase)btn_中药饮片目录下载1302).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn_中药饮片目录下载1302).UseVisualStyleBackColor = true;
		((Control)btn医保目录限价信息查询1318).Location = new Point(775, 67);
		((Control)btn医保目录限价信息查询1318).Name = "btn医保目录限价信息查询1318";
		((Control)btn医保目录限价信息查询1318).Size = new Size(181, 23);
		((Control)btn医保目录限价信息查询1318).TabIndex = 83;
		((Control)btn医保目录限价信息查询1318).Text = "【1318】医保目录限价信息查询";
		((ButtonBase)btn医保目录限价信息查询1318).UseVisualStyleBackColor = true;
		((Control)btn医疗机构制剂目录下载1303).Location = new Point(364, 10);
		((Control)btn医疗机构制剂目录下载1303).Name = "btn医疗机构制剂目录下载1303";
		((Control)btn医疗机构制剂目录下载1303).Size = new Size(192, 23);
		((Control)btn医疗机构制剂目录下载1303).TabIndex = 70;
		((Control)btn医疗机构制剂目录下载1303).Text = "【1303】医疗机构制剂目录下载";
		((ButtonBase)btn医疗机构制剂目录下载1303).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn医疗机构制剂目录下载1303).UseVisualStyleBackColor = true;
		((Control)btn医药机构目录匹配信息查询1317).Location = new Point(564, 68);
		((Control)btn医药机构目录匹配信息查询1317).Name = "btn医药机构目录匹配信息查询1317";
		((Control)btn医药机构目录匹配信息查询1317).Size = new Size(205, 23);
		((Control)btn医药机构目录匹配信息查询1317).TabIndex = 82;
		((Control)btn医药机构目录匹配信息查询1317).Text = "【1317】医药机构目录匹配信息查询";
		((ButtonBase)btn医药机构目录匹配信息查询1317).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn医药机构目录匹配信息查询1317).UseVisualStyleBackColor = true;
		((Control)btn民族药品目录查询1304).Location = new Point(564, 10);
		((Control)btn民族药品目录查询1304).Name = "btn民族药品目录查询1304";
		((Control)btn民族药品目录查询1304).Size = new Size(205, 23);
		((Control)btn民族药品目录查询1304).TabIndex = 71;
		((Control)btn民族药品目录查询1304).Text = "【1304】民族药品目录查询";
		((ButtonBase)btn民族药品目录查询1304).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn民族药品目录查询1304).UseVisualStyleBackColor = true;
		((Control)btn医疗目录与医保目录匹配信息查询1316).Location = new Point(365, 68);
		((Control)btn医疗目录与医保目录匹配信息查询1316).Name = "btn医疗目录与医保目录匹配信息查询1316";
		((Control)btn医疗目录与医保目录匹配信息查询1316).Size = new Size(193, 23);
		((Control)btn医疗目录与医保目录匹配信息查询1316).TabIndex = 81;
		((Control)btn医疗目录与医保目录匹配信息查询1316).Text = "【1316】医疗目录与医保目录匹配信息查询";
		((ButtonBase)btn医疗目录与医保目录匹配信息查询1316).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn医疗目录与医保目录匹配信息查询1316).UseVisualStyleBackColor = true;
		((Control)btn医疗服务项目目录下载1305).Location = new Point(775, 9);
		((Control)btn医疗服务项目目录下载1305).Name = "btn医疗服务项目目录下载1305";
		((Control)btn医疗服务项目目录下载1305).Size = new Size(181, 23);
		((Control)btn医疗服务项目目录下载1305).TabIndex = 72;
		((Control)btn医疗服务项目目录下载1305).Text = "【1305】医疗服务项目目录下载";
		((ButtonBase)btn医疗服务项目目录下载1305).UseVisualStyleBackColor = true;
		((Control)btn医保目录先自付比例信息查询1319).Location = new Point(8, 97);
		((Control)btn医保目录先自付比例信息查询1319).Name = "btn医保目录先自付比例信息查询1319";
		((Control)btn医保目录先自付比例信息查询1319).Size = new Size(175, 52);
		((Control)btn医保目录先自付比例信息查询1319).TabIndex = 80;
		((Control)btn医保目录先自付比例信息查询1319).Text = "【1319】医保目录先自付比例信息查询";
		((ButtonBase)btn医保目录先自付比例信息查询1319).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn医保目录先自付比例信息查询1319).UseVisualStyleBackColor = true;
		((Control)btn疾病与诊断目录下载1307).Location = new Point(189, 39);
		((Control)btn疾病与诊断目录下载1307).Name = "btn疾病与诊断目录下载1307";
		((Control)btn疾病与诊断目录下载1307).Size = new Size(170, 23);
		((Control)btn疾病与诊断目录下载1307).TabIndex = 74;
		((Control)btn疾病与诊断目录下载1307).Text = "【1307】疾病与诊断目录下载";
		((ButtonBase)btn疾病与诊断目录下载1307).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn疾病与诊断目录下载1307).UseVisualStyleBackColor = true;
		((Control)btn中医证候目录下载1315).Location = new Point(189, 68);
		((Control)btn中医证候目录下载1315).Name = "btn中医证候目录下载1315";
		((Control)btn中医证候目录下载1315).Size = new Size(170, 23);
		((Control)btn中医证候目录下载1315).TabIndex = 79;
		((Control)btn中医证候目录下载1315).Text = "【1315】中医证候目录下载";
		((ButtonBase)btn中医证候目录下载1315).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn中医证候目录下载1315).UseVisualStyleBackColor = true;
		((Control)btn门诊慢特病种目录下载1309).Location = new Point(365, 39);
		((Control)btn门诊慢特病种目录下载1309).Name = "btn门诊慢特病种目录下载1309";
		((Control)btn门诊慢特病种目录下载1309).Size = new Size(191, 23);
		((Control)btn门诊慢特病种目录下载1309).TabIndex = 75;
		((Control)btn门诊慢特病种目录下载1309).Text = "【1309】门诊慢特病种目录下载";
		((ButtonBase)btn门诊慢特病种目录下载1309).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn门诊慢特病种目录下载1309).UseVisualStyleBackColor = true;
		((Control)btn中医疾病目录下载1314).Location = new Point(7, 68);
		((Control)btn中医疾病目录下载1314).Name = "btn中医疾病目录下载1314";
		((Control)btn中医疾病目录下载1314).Size = new Size(176, 23);
		((Control)btn中医疾病目录下载1314).TabIndex = 78;
		((Control)btn中医疾病目录下载1314).Text = "【1314】中医疾病目录下载";
		((ButtonBase)btn中医疾病目录下载1314).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn中医疾病目录下载1314).UseVisualStyleBackColor = true;
		((Control)btn按病种付费病种目录下载1310).Location = new Point(564, 39);
		((Control)btn按病种付费病种目录下载1310).Name = "btn按病种付费病种目录下载1310";
		((Control)btn按病种付费病种目录下载1310).Size = new Size(205, 23);
		((Control)btn按病种付费病种目录下载1310).TabIndex = 76;
		((Control)btn按病种付费病种目录下载1310).Text = "【1310】按病种付费病种目录下载";
		((ButtonBase)btn按病种付费病种目录下载1310).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn按病种付费病种目录下载1310).UseVisualStyleBackColor = true;
		((Control)btn医保目录信息查询1312).Location = new Point(775, 38);
		((Control)btn医保目录信息查询1312).Name = "btn医保目录信息查询1312";
		((Control)btn医保目录信息查询1312).Size = new Size(181, 23);
		((Control)btn医保目录信息查询1312).TabIndex = 77;
		((Control)btn医保目录信息查询1312).Text = "【1312】医保目录信息查询";
		((ButtonBase)btn医保目录信息查询1312).UseVisualStyleBackColor = true;
		((Control)Tab人员信息查询其它).Controls.Add((Control)(object)browGrid1);
		((Control)Tab人员信息查询其它).Controls.Add((Control)(object)panel3);
		Tab人员信息查询其它.Location = new Point(4, 22);
		((Control)Tab人员信息查询其它).Name = "Tab人员信息查询其它";
		((Control)Tab人员信息查询其它).Padding = new Padding(3);
		((Control)Tab人员信息查询其它).Size = new Size(1201, 539);
		Tab人员信息查询其它.TabIndex = 8;
		((Control)Tab人员信息查询其它).Text = "人员信息查询+其它";
		Tab人员信息查询其它.UseVisualStyleBackColor = true;
		((ControlBase)browGrid1).CtrlObject = null;
		((Control)browGrid1).Dock = (DockStyle)5;
		((ControlBase)browGrid1).FacadeURL = "";
		browGrid1.IsAllowSelected = false;
		browGrid1.IsUseColumnColor = false;
		browGrid1.KeyField = "";
		((ControlBase)browGrid1).LinkType = (emLinkType)0;
		((Control)browGrid1).Location = new Point(3, 79);
		((Control)browGrid1).Margin = new Padding(2);
		((Control)browGrid1).Name = "browGrid1";
		((ControlBase)browGrid1).NetInfo = "";
		((ControlBase)browGrid1).RemoteDataType = "";
		((ControlBase)browGrid1).RemoteUserGuid = "";
		browGrid1.ShowCaption = false;
		((Control)browGrid1).Size = new Size(1195, 457);
		((ControlBase)browGrid1).SysDate = new DateTime(0L);
		((Control)browGrid1).TabIndex = 89;
		browGrid1.TipCaption = "";
		((Control)browGrid1).Visible = false;
		((Control)panel3).Controls.Add((Control)(object)btn_日期范围总额对账);
		((Control)panel3).Controls.Add((Control)(object)btn电子处方配送7205);
		((Control)panel3).Controls.Add((Control)(object)btn电子处方未核销上传7206);
		((Control)panel3).Controls.Add((Control)(object)btn结算清单上传4101);
		((Control)panel3).Controls.Add((Control)(object)btn明细对账3202);
		((Control)panel3).Controls.Add((Control)(object)btn总额对账3201);
		((Control)panel3).Controls.Add((Control)(object)btn单笔结算下载);
		((Control)panel3).Controls.Add((Control)(object)btn医执人员信息查询5102);
		((Control)panel3).Controls.Add((Control)(object)btn冲正交易2601);
		((Control)panel3).Controls.Add((Control)(object)btn人员信息获取1101);
		((Control)panel3).Controls.Add((Control)(object)btn签退9002);
		((Control)panel3).Controls.Add((Control)(object)btn签到9001);
		((Control)panel3).Dock = (DockStyle)1;
		((Control)panel3).Location = new Point(3, 3);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(1195, 76);
		((Control)panel3).TabIndex = 88;
		((Control)btn_日期范围总额对账).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_日期范围总额对账).ForeColor = Color.Red;
		((Control)btn_日期范围总额对账).Location = new Point(581, 13);
		((Control)btn_日期范围总额对账).Name = "btn_日期范围总额对账";
		((Control)btn_日期范围总额对账).Size = new Size(273, 23);
		((Control)btn_日期范围总额对账).TabIndex = 106;
		((Control)btn_日期范围总额对账).Text = "【对账在这】日期范围总额对账";
		((ButtonBase)btn_日期范围总额对账).UseVisualStyleBackColor = true;
		((Control)btn电子处方配送7205).Location = new Point(284, 42);
		((Control)btn电子处方配送7205).Name = "btn电子处方配送7205";
		((Control)btn电子处方配送7205).Size = new Size(140, 23);
		((Control)btn电子处方配送7205).TabIndex = 96;
		((Control)btn电子处方配送7205).Text = "【7205】电子处方配送";
		((ButtonBase)btn电子处方配送7205).UseVisualStyleBackColor = true;
		((Control)btn电子处方未核销上传7206).Location = new Point(103, 42);
		((Control)btn电子处方未核销上传7206).Name = "btn电子处方未核销上传7206";
		((Control)btn电子处方未核销上传7206).Size = new Size(175, 23);
		((Control)btn电子处方未核销上传7206).TabIndex = 95;
		((Control)btn电子处方未核销上传7206).Text = "【7206】电子处方未核销上传";
		((ButtonBase)btn电子处方未核销上传7206).UseVisualStyleBackColor = true;
		((Control)btn结算清单上传4101).Location = new Point(430, 42);
		((Control)btn结算清单上传4101).Name = "btn结算清单上传4101";
		((Control)btn结算清单上传4101).Size = new Size(145, 23);
		((Control)btn结算清单上传4101).TabIndex = 94;
		((Control)btn结算清单上传4101).Text = "【4101】结算清单上传";
		((ButtonBase)btn结算清单上传4101).UseVisualStyleBackColor = true;
		((Control)btn明细对账3202).Location = new Point(266, 13);
		((Control)btn明细对账3202).Name = "btn明细对账3202";
		((Control)btn明细对账3202).Size = new Size(111, 23);
		((Control)btn明细对账3202).TabIndex = 93;
		((Control)btn明细对账3202).Text = "【3202】明细对账";
		((ButtonBase)btn明细对账3202).UseVisualStyleBackColor = true;
		((Control)btn明细对账3202).Visible = false;
		((Control)btn总额对账3201).Location = new Point(149, 14);
		((Control)btn总额对账3201).Name = "btn总额对账3201";
		((Control)btn总额对账3201).Size = new Size(111, 23);
		((Control)btn总额对账3201).TabIndex = 92;
		((Control)btn总额对账3201).Text = "【3201】总额对账";
		((ButtonBase)btn总额对账3201).UseVisualStyleBackColor = true;
		((Control)btn总额对账3201).Visible = false;
		((Control)btn单笔结算下载).Location = new Point(5, 43);
		((Control)btn单笔结算下载).Name = "btn单笔结算下载";
		((Control)btn单笔结算下载).Size = new Size(92, 23);
		((Control)btn单笔结算下载).TabIndex = 91;
		((Control)btn单笔结算下载).Text = "单笔结算下载";
		((ButtonBase)btn单笔结算下载).UseVisualStyleBackColor = true;
		((Control)btn医执人员信息查询5102).Location = new Point(698, 42);
		((Control)btn医执人员信息查询5102).Name = "btn医执人员信息查询5102";
		((Control)btn医执人员信息查询5102).Size = new Size(169, 23);
		((Control)btn医执人员信息查询5102).TabIndex = 90;
		((Control)btn医执人员信息查询5102).Text = "【5102】医执人员信息查询";
		((ButtonBase)btn医执人员信息查询5102).UseVisualStyleBackColor = true;
		((Control)btn冲正交易2601).Location = new Point(581, 42);
		((Control)btn冲正交易2601).Name = "btn冲正交易2601";
		((Control)btn冲正交易2601).Size = new Size(111, 23);
		((Control)btn冲正交易2601).TabIndex = 89;
		((Control)btn冲正交易2601).Text = "【2601】冲正交易";
		((ButtonBase)btn冲正交易2601).UseVisualStyleBackColor = true;
		((Control)btn人员信息获取1101).Location = new Point(5, 14);
		((Control)btn人员信息获取1101).Name = "btn人员信息获取1101";
		((Control)btn人员信息获取1101).Size = new Size(134, 23);
		((Control)btn人员信息获取1101).TabIndex = 88;
		((Control)btn人员信息获取1101).Text = "【1101】人员信息获取";
		((ButtonBase)btn人员信息获取1101).UseVisualStyleBackColor = true;
		((Control)btn签退9002).Location = new Point(481, 13);
		((Control)btn签退9002).Name = "btn签退9002";
		((Control)btn签退9002).Size = new Size(89, 23);
		((Control)btn签退9002).TabIndex = 86;
		((Control)btn签退9002).Text = "【9002】签退";
		((ButtonBase)btn签退9002).UseVisualStyleBackColor = true;
		((Control)btn签到9001).Location = new Point(383, 13);
		((Control)btn签到9001).Name = "btn签到9001";
		((Control)btn签到9001).Size = new Size(92, 23);
		((Control)btn签到9001).TabIndex = 85;
		((Control)btn签到9001).Text = "【9001】签到";
		((ButtonBase)btn签到9001).UseVisualStyleBackColor = true;
		((Control)Tab目录上传取消).Controls.Add((Control)(object)GridMLULoad);
		((Control)Tab目录上传取消).Controls.Add((Control)(object)panel4);
		Tab目录上传取消.Location = new Point(4, 22);
		((Control)Tab目录上传取消).Name = "Tab目录上传取消";
		((Control)Tab目录上传取消).Padding = new Padding(3);
		((Control)Tab目录上传取消).Size = new Size(1201, 539);
		Tab目录上传取消.TabIndex = 9;
		((Control)Tab目录上传取消).Text = "目录上传/撤销";
		Tab目录上传取消.UseVisualStyleBackColor = true;
		((ControlBase)GridMLULoad).CtrlObject = null;
		((Control)GridMLULoad).Dock = (DockStyle)5;
		((ControlBase)GridMLULoad).FacadeURL = "";
		GridMLULoad.IsAllowSelected = false;
		GridMLULoad.IsUseColumnColor = false;
		GridMLULoad.KeyField = "";
		((ControlBase)GridMLULoad).LinkType = (emLinkType)0;
		((Control)GridMLULoad).Location = new Point(3, 51);
		((Control)GridMLULoad).Margin = new Padding(2);
		((Control)GridMLULoad).Name = "GridMLULoad";
		((ControlBase)GridMLULoad).NetInfo = "";
		((ControlBase)GridMLULoad).RemoteDataType = "";
		((ControlBase)GridMLULoad).RemoteUserGuid = "";
		GridMLULoad.ShowCaption = false;
		((Control)GridMLULoad).Size = new Size(1195, 485);
		((ControlBase)GridMLULoad).SysDate = new DateTime(0L);
		((Control)GridMLULoad).TabIndex = 90;
		GridMLULoad.TipCaption = "";
		((Control)GridMLULoad).Visible = false;
		((Control)panel4).Controls.Add((Control)(object)btn目录加载);
		((Control)panel4).Controls.Add((Control)(object)cmb目录操作);
		((Control)panel4).Controls.Add((Control)(object)label1);
		((Control)panel4).Controls.Add((Control)(object)btn目录操作);
		((Control)panel4).Dock = (DockStyle)1;
		((Control)panel4).Location = new Point(3, 3);
		((Control)panel4).Name = "panel4";
		((Control)panel4).Size = new Size(1195, 48);
		((Control)panel4).TabIndex = 89;
		((Control)btn目录加载).Location = new Point(256, 12);
		((Control)btn目录加载).Name = "btn目录加载";
		((Control)btn目录加载).Size = new Size(70, 23);
		((Control)btn目录加载).TabIndex = 87;
		((Control)btn目录加载).Text = "数据加载";
		((ButtonBase)btn目录加载).UseVisualStyleBackColor = true;
		((ListControl)cmb目录操作).FormattingEnabled = true;
		((Control)cmb目录操作).Location = new Point(77, 15);
		((Control)cmb目录操作).Name = "cmb目录操作";
		((Control)cmb目录操作).Size = new Size(171, 20);
		((Control)cmb目录操作).TabIndex = 86;
		((Control)label1).Location = new Point(13, 11);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(59, 23);
		((Control)label1).TabIndex = 85;
		((Control)label1).Text = "目录操作";
		label1.TextAlign = (ContentAlignment)16;
		((Control)btn目录操作).Location = new Point(332, 12);
		((Control)btn目录操作).Name = "btn目录操作";
		((Control)btn目录操作).Size = new Size(66, 23);
		((Control)btn目录操作).TabIndex = 84;
		((Control)btn目录操作).Text = "目录操作";
		((ButtonBase)btn目录操作).UseVisualStyleBackColor = true;
		((Control)Tab商品盘存上传).Controls.Add((Control)(object)Grid商品盘存);
		((Control)Tab商品盘存上传).Controls.Add((Control)(object)panel7);
		Tab商品盘存上传.Location = new Point(4, 22);
		((Control)Tab商品盘存上传).Name = "Tab商品盘存上传";
		((Control)Tab商品盘存上传).Padding = new Padding(3);
		((Control)Tab商品盘存上传).Size = new Size(1201, 539);
		Tab商品盘存上传.TabIndex = 10;
		((Control)Tab商品盘存上传).Text = "商品盘存上传";
		Tab商品盘存上传.UseVisualStyleBackColor = true;
		((ControlBase)Grid商品盘存).CtrlObject = null;
		((Control)Grid商品盘存).Dock = (DockStyle)5;
		((ControlBase)Grid商品盘存).FacadeURL = "";
		Grid商品盘存.IsAllowSelected = false;
		Grid商品盘存.IsUseColumnColor = false;
		Grid商品盘存.KeyField = "";
		((ControlBase)Grid商品盘存).LinkType = (emLinkType)0;
		((Control)Grid商品盘存).Location = new Point(3, 41);
		((Control)Grid商品盘存).Margin = new Padding(2);
		((Control)Grid商品盘存).Name = "Grid商品盘存";
		((ControlBase)Grid商品盘存).NetInfo = "";
		((ControlBase)Grid商品盘存).RemoteDataType = "";
		((ControlBase)Grid商品盘存).RemoteUserGuid = "";
		Grid商品盘存.ShowCaption = false;
		((Control)Grid商品盘存).Size = new Size(1195, 495);
		((ControlBase)Grid商品盘存).SysDate = new DateTime(0L);
		((Control)Grid商品盘存).TabIndex = 89;
		Grid商品盘存.TipCaption = "";
		((Control)Grid商品盘存).Visible = false;
		((Control)panel7).Controls.Add((Control)(object)btn商品盘存加载);
		((Control)panel7).Controls.Add((Control)(object)btn商品盘存上传);
		((Control)panel7).Controls.Add((Control)(object)cmb商品盘存分类);
		((Control)panel7).Controls.Add((Control)(object)label5);
		((Control)panel7).Dock = (DockStyle)1;
		((Control)panel7).Location = new Point(3, 3);
		((Control)panel7).Name = "panel7";
		((Control)panel7).Size = new Size(1195, 38);
		((Control)panel7).TabIndex = 88;
		((Control)btn商品盘存加载).Location = new Point(278, 8);
		((Control)btn商品盘存加载).Name = "btn商品盘存加载";
		((Control)btn商品盘存加载).Size = new Size(89, 23);
		((Control)btn商品盘存加载).TabIndex = 62;
		((Control)btn商品盘存加载).Text = "商品盘存加载";
		((ButtonBase)btn商品盘存加载).UseVisualStyleBackColor = true;
		((Control)btn商品盘存上传).Enabled = false;
		((Control)btn商品盘存上传).Location = new Point(373, 8);
		((Control)btn商品盘存上传).Name = "btn商品盘存上传";
		((Control)btn商品盘存上传).Size = new Size(89, 23);
		((Control)btn商品盘存上传).TabIndex = 61;
		((Control)btn商品盘存上传).Text = "商品盘存上传";
		((ButtonBase)btn商品盘存上传).UseVisualStyleBackColor = true;
		((ListControl)cmb商品盘存分类).FormattingEnabled = true;
		((Control)cmb商品盘存分类).Location = new Point(89, 9);
		((Control)cmb商品盘存分类).Name = "cmb商品盘存分类";
		((Control)cmb商品盘存分类).Size = new Size(183, 20);
		((Control)cmb商品盘存分类).TabIndex = 1;
		((Control)label5).Location = new Point(5, 6);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(78, 23);
		((Control)label5).TabIndex = 0;
		((Control)label5).Text = "商品盘存分类";
		label5.TextAlign = (ContentAlignment)16;
		((Control)Tab采购销售单据上传).Controls.Add((Control)(object)Grid单据上传);
		((Control)Tab采购销售单据上传).Controls.Add((Control)(object)panel6);
		Tab采购销售单据上传.Location = new Point(4, 22);
		((Control)Tab采购销售单据上传).Name = "Tab采购销售单据上传";
		((Control)Tab采购销售单据上传).Padding = new Padding(3);
		((Control)Tab采购销售单据上传).Size = new Size(1201, 539);
		Tab采购销售单据上传.TabIndex = 11;
		((Control)Tab采购销售单据上传).Text = "采购销售单据上传";
		Tab采购销售单据上传.UseVisualStyleBackColor = true;
		((ControlBase)Grid单据上传).CtrlObject = null;
		((Control)Grid单据上传).Dock = (DockStyle)5;
		((ControlBase)Grid单据上传).FacadeURL = "";
		Grid单据上传.IsAllowSelected = false;
		Grid单据上传.IsUseColumnColor = false;
		Grid单据上传.KeyField = "";
		((ControlBase)Grid单据上传).LinkType = (emLinkType)0;
		((Control)Grid单据上传).Location = new Point(3, 43);
		((Control)Grid单据上传).Margin = new Padding(2);
		((Control)Grid单据上传).Name = "Grid单据上传";
		((ControlBase)Grid单据上传).NetInfo = "";
		((ControlBase)Grid单据上传).RemoteDataType = "";
		((ControlBase)Grid单据上传).RemoteUserGuid = "";
		Grid单据上传.ShowCaption = false;
		((Control)Grid单据上传).Size = new Size(1195, 493);
		((ControlBase)Grid单据上传).SysDate = new DateTime(0L);
		((Control)Grid单据上传).TabIndex = 89;
		Grid单据上传.TipCaption = "";
		((Control)Grid单据上传).Visible = false;
		((Control)panel6).Controls.Add((Control)(object)txt单据上传结束日期);
		((Control)panel6).Controls.Add((Control)(object)txt单据上传起始日期);
		((Control)panel6).Controls.Add((Control)(object)btn单据上传加载);
		((Control)panel6).Controls.Add((Control)(object)btn单据上传);
		((Control)panel6).Controls.Add((Control)(object)cmb单据上传类型);
		((Control)panel6).Controls.Add((Control)(object)label2);
		((Control)panel6).Dock = (DockStyle)1;
		((Control)panel6).Location = new Point(3, 3);
		((Control)panel6).Name = "panel6";
		((Control)panel6).Size = new Size(1195, 40);
		((Control)panel6).TabIndex = 88;
		txt单据上传结束日期.AimField = "";
		txt单据上传结束日期.Caption = "结束日期:";
		txt单据上传结束日期.CaptionWidth = 60;
		((ControlBase)txt单据上传结束日期).CtrlObject = null;
		txt单据上传结束日期.DefaultValue = "";
		((ControlBase)txt单据上传结束日期).FacadeURL = "";
		txt单据上传结束日期.FieldName = "";
		txt单据上传结束日期.IsMust = false;
		((ControlBase)txt单据上传结束日期).LinkType = (emLinkType)0;
		((Control)txt单据上传结束日期).Location = new Point(447, 8);
		((Control)txt单据上传结束日期).Margin = new Padding(5);
		txt单据上传结束日期.MaxValue = "0001-01-01 00:00";
		txt单据上传结束日期.MinValue = "0001-01-01 00:00";
		((Control)txt单据上传结束日期).Name = "txt单据上传结束日期";
		((ControlBase)txt单据上传结束日期).NetInfo = "";
		txt单据上传结束日期.Relation = "";
		((ControlBase)txt单据上传结束日期).RemoteDataType = "";
		((ControlBase)txt单据上传结束日期).RemoteUserGuid = "";
		((Control)txt单据上传结束日期).Size = new Size(175, 20);
		((ControlBase)txt单据上传结束日期).SysDate = new DateTime(0L);
		((Control)txt单据上传结束日期).TabIndex = 64;
		txt单据上传结束日期.TextBoxEnabled = true;
		txt单据上传结束日期.UpdateReadOnly = "";
		txt单据上传结束日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		txt单据上传起始日期.AimField = "";
		txt单据上传起始日期.Caption = "起始日期:";
		txt单据上传起始日期.CaptionWidth = 60;
		((ControlBase)txt单据上传起始日期).CtrlObject = null;
		txt单据上传起始日期.DefaultValue = "";
		((ControlBase)txt单据上传起始日期).FacadeURL = "";
		txt单据上传起始日期.FieldName = "";
		txt单据上传起始日期.IsMust = false;
		((ControlBase)txt单据上传起始日期).LinkType = (emLinkType)0;
		((Control)txt单据上传起始日期).Location = new Point(266, 8);
		((Control)txt单据上传起始日期).Margin = new Padding(5);
		txt单据上传起始日期.MaxValue = "0001-01-01 00:00";
		txt单据上传起始日期.MinValue = "0001-01-01 00:00";
		((Control)txt单据上传起始日期).Name = "txt单据上传起始日期";
		((ControlBase)txt单据上传起始日期).NetInfo = "";
		txt单据上传起始日期.Relation = "";
		((ControlBase)txt单据上传起始日期).RemoteDataType = "";
		((ControlBase)txt单据上传起始日期).RemoteUserGuid = "";
		((Control)txt单据上传起始日期).Size = new Size(175, 20);
		((ControlBase)txt单据上传起始日期).SysDate = new DateTime(0L);
		((Control)txt单据上传起始日期).TabIndex = 63;
		txt单据上传起始日期.TextBoxEnabled = true;
		txt单据上传起始日期.UpdateReadOnly = "";
		txt单据上传起始日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		((Control)btn单据上传加载).Location = new Point(628, 7);
		((Control)btn单据上传加载).Name = "btn单据上传加载";
		((Control)btn单据上传加载).Size = new Size(89, 23);
		((Control)btn单据上传加载).TabIndex = 62;
		((Control)btn单据上传加载).Text = "单据上传加载";
		((ButtonBase)btn单据上传加载).UseVisualStyleBackColor = true;
		((Control)btn单据上传).Enabled = false;
		((Control)btn单据上传).Location = new Point(732, 5);
		((Control)btn单据上传).Name = "btn单据上传";
		((Control)btn单据上传).Size = new Size(89, 23);
		((Control)btn单据上传).TabIndex = 61;
		((Control)btn单据上传).Text = "单据上传";
		((ButtonBase)btn单据上传).UseVisualStyleBackColor = true;
		((ListControl)cmb单据上传类型).FormattingEnabled = true;
		((Control)cmb单据上传类型).Location = new Point(99, 11);
		((Control)cmb单据上传类型).Name = "cmb单据上传类型";
		((Control)cmb单据上传类型).Size = new Size(153, 20);
		((Control)cmb单据上传类型).TabIndex = 1;
		((Control)label2).Location = new Point(5, 8);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(88, 23);
		((Control)label2).TabIndex = 0;
		((Control)label2).Text = "单据上传分类";
		label2.TextAlign = (ContentAlignment)16;
		((Control)Tab商品库存变更).Controls.Add((Control)(object)Grid商品库存变更);
		((Control)Tab商品库存变更).Controls.Add((Control)(object)panel9);
		Tab商品库存变更.Location = new Point(4, 22);
		((Control)Tab商品库存变更).Name = "Tab商品库存变更";
		((Control)Tab商品库存变更).Padding = new Padding(3);
		((Control)Tab商品库存变更).Size = new Size(1201, 539);
		Tab商品库存变更.TabIndex = 12;
		((Control)Tab商品库存变更).Text = "商品库存变更";
		Tab商品库存变更.UseVisualStyleBackColor = true;
		((ControlBase)Grid商品库存变更).CtrlObject = null;
		((Control)Grid商品库存变更).Dock = (DockStyle)5;
		((ControlBase)Grid商品库存变更).FacadeURL = "";
		Grid商品库存变更.IsAllowSelected = false;
		Grid商品库存变更.IsUseColumnColor = false;
		Grid商品库存变更.KeyField = "";
		((ControlBase)Grid商品库存变更).LinkType = (emLinkType)0;
		((Control)Grid商品库存变更).Location = new Point(3, 47);
		((Control)Grid商品库存变更).Margin = new Padding(2);
		((Control)Grid商品库存变更).Name = "Grid商品库存变更";
		((ControlBase)Grid商品库存变更).NetInfo = "";
		((ControlBase)Grid商品库存变更).RemoteDataType = "";
		((ControlBase)Grid商品库存变更).RemoteUserGuid = "";
		Grid商品库存变更.ShowCaption = false;
		((Control)Grid商品库存变更).Size = new Size(1195, 489);
		((ControlBase)Grid商品库存变更).SysDate = new DateTime(0L);
		((Control)Grid商品库存变更).TabIndex = 85;
		Grid商品库存变更.TipCaption = "";
		((Control)Grid商品库存变更).Visible = false;
		((Control)panel9).Controls.Add((Control)(object)txt商品库存变更结束日期);
		((Control)panel9).Controls.Add((Control)(object)txt商品库存变更起始日期);
		((Control)panel9).Controls.Add((Control)(object)btn商品库存变更加载);
		((Control)panel9).Controls.Add((Control)(object)btn商品库存变更上传);
		((Control)panel9).Controls.Add((Control)(object)cmb商品库存变更分类);
		((Control)panel9).Controls.Add((Control)(object)label3);
		((Control)panel9).Dock = (DockStyle)1;
		((Control)panel9).Location = new Point(3, 3);
		((Control)panel9).Name = "panel9";
		((Control)panel9).Size = new Size(1195, 44);
		((Control)panel9).TabIndex = 84;
		txt商品库存变更结束日期.AimField = "";
		txt商品库存变更结束日期.Caption = "结束日期:";
		txt商品库存变更结束日期.CaptionWidth = 60;
		((ControlBase)txt商品库存变更结束日期).CtrlObject = null;
		txt商品库存变更结束日期.DefaultValue = "";
		((ControlBase)txt商品库存变更结束日期).FacadeURL = "";
		txt商品库存变更结束日期.FieldName = "";
		txt商品库存变更结束日期.IsMust = false;
		((ControlBase)txt商品库存变更结束日期).LinkType = (emLinkType)0;
		((Control)txt商品库存变更结束日期).Location = new Point(448, 8);
		((Control)txt商品库存变更结束日期).Margin = new Padding(5);
		txt商品库存变更结束日期.MaxValue = "0001-01-01 00:00";
		txt商品库存变更结束日期.MinValue = "0001-01-01 00:00";
		((Control)txt商品库存变更结束日期).Name = "txt商品库存变更结束日期";
		((ControlBase)txt商品库存变更结束日期).NetInfo = "";
		txt商品库存变更结束日期.Relation = "";
		((ControlBase)txt商品库存变更结束日期).RemoteDataType = "";
		((ControlBase)txt商品库存变更结束日期).RemoteUserGuid = "";
		((Control)txt商品库存变更结束日期).Size = new Size(175, 20);
		((ControlBase)txt商品库存变更结束日期).SysDate = new DateTime(0L);
		((Control)txt商品库存变更结束日期).TabIndex = 70;
		txt商品库存变更结束日期.TextBoxEnabled = true;
		txt商品库存变更结束日期.UpdateReadOnly = "";
		txt商品库存变更结束日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		txt商品库存变更起始日期.AimField = "";
		txt商品库存变更起始日期.Caption = "起始日期:";
		txt商品库存变更起始日期.CaptionWidth = 60;
		((ControlBase)txt商品库存变更起始日期).CtrlObject = null;
		txt商品库存变更起始日期.DefaultValue = "";
		((ControlBase)txt商品库存变更起始日期).FacadeURL = "";
		txt商品库存变更起始日期.FieldName = "";
		txt商品库存变更起始日期.IsMust = false;
		((ControlBase)txt商品库存变更起始日期).LinkType = (emLinkType)0;
		((Control)txt商品库存变更起始日期).Location = new Point(267, 8);
		((Control)txt商品库存变更起始日期).Margin = new Padding(5);
		txt商品库存变更起始日期.MaxValue = "0001-01-01 00:00";
		txt商品库存变更起始日期.MinValue = "0001-01-01 00:00";
		((Control)txt商品库存变更起始日期).Name = "txt商品库存变更起始日期";
		((ControlBase)txt商品库存变更起始日期).NetInfo = "";
		txt商品库存变更起始日期.Relation = "";
		((ControlBase)txt商品库存变更起始日期).RemoteDataType = "";
		((ControlBase)txt商品库存变更起始日期).RemoteUserGuid = "";
		((Control)txt商品库存变更起始日期).Size = new Size(175, 20);
		((ControlBase)txt商品库存变更起始日期).SysDate = new DateTime(0L);
		((Control)txt商品库存变更起始日期).TabIndex = 69;
		txt商品库存变更起始日期.TextBoxEnabled = true;
		txt商品库存变更起始日期.UpdateReadOnly = "";
		txt商品库存变更起始日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		((Control)btn商品库存变更加载).Location = new Point(629, 7);
		((Control)btn商品库存变更加载).Name = "btn商品库存变更加载";
		((Control)btn商品库存变更加载).Size = new Size(114, 23);
		((Control)btn商品库存变更加载).TabIndex = 68;
		((Control)btn商品库存变更加载).Text = "商品库存变更加载";
		((ButtonBase)btn商品库存变更加载).UseVisualStyleBackColor = true;
		((Control)btn商品库存变更上传).Enabled = false;
		((Control)btn商品库存变更上传).Location = new Point(749, 6);
		((Control)btn商品库存变更上传).Name = "btn商品库存变更上传";
		((Control)btn商品库存变更上传).Size = new Size(117, 23);
		((Control)btn商品库存变更上传).TabIndex = 67;
		((Control)btn商品库存变更上传).Text = "商品库存变更上传";
		((ButtonBase)btn商品库存变更上传).UseVisualStyleBackColor = true;
		((ListControl)cmb商品库存变更分类).FormattingEnabled = true;
		((Control)cmb商品库存变更分类).Location = new Point(111, 9);
		((Control)cmb商品库存变更分类).Name = "cmb商品库存变更分类";
		((Control)cmb商品库存变更分类).Size = new Size(150, 20);
		((Control)cmb商品库存变更分类).TabIndex = 66;
		((Control)label3).Location = new Point(6, 8);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(109, 23);
		((Control)label3).TabIndex = 65;
		((Control)label3).Text = "商品库存变更分类";
		label3.TextAlign = (ContentAlignment)16;
		((Control)Tab商品信息删除).Controls.Add((Control)(object)Grid进销存删除);
		((Control)Tab商品信息删除).Controls.Add((Control)(object)panel10);
		Tab商品信息删除.Location = new Point(4, 22);
		((Control)Tab商品信息删除).Name = "Tab商品信息删除";
		((Control)Tab商品信息删除).Padding = new Padding(3);
		((Control)Tab商品信息删除).Size = new Size(1201, 539);
		Tab商品信息删除.TabIndex = 13;
		((Control)Tab商品信息删除).Text = "商品信息删除";
		Tab商品信息删除.UseVisualStyleBackColor = true;
		((ControlBase)Grid进销存删除).CtrlObject = null;
		((Control)Grid进销存删除).Dock = (DockStyle)5;
		((ControlBase)Grid进销存删除).FacadeURL = "";
		Grid进销存删除.IsAllowSelected = false;
		Grid进销存删除.IsUseColumnColor = false;
		Grid进销存删除.KeyField = "";
		((ControlBase)Grid进销存删除).LinkType = (emLinkType)0;
		((Control)Grid进销存删除).Location = new Point(3, 47);
		((Control)Grid进销存删除).Margin = new Padding(2);
		((Control)Grid进销存删除).Name = "Grid进销存删除";
		((ControlBase)Grid进销存删除).NetInfo = "";
		((ControlBase)Grid进销存删除).RemoteDataType = "";
		((ControlBase)Grid进销存删除).RemoteUserGuid = "";
		Grid进销存删除.ShowCaption = false;
		((Control)Grid进销存删除).Size = new Size(1195, 489);
		((ControlBase)Grid进销存删除).SysDate = new DateTime(0L);
		((Control)Grid进销存删除).TabIndex = 87;
		Grid进销存删除.TipCaption = "";
		((Control)Grid进销存删除).Visible = false;
		((Control)panel10).Controls.Add((Control)(object)txt进销存删除结束日期);
		((Control)panel10).Controls.Add((Control)(object)txt进销存删除起始日期);
		((Control)panel10).Controls.Add((Control)(object)btn进销存删除加载);
		((Control)panel10).Controls.Add((Control)(object)btn进销存删除);
		((Control)panel10).Controls.Add((Control)(object)cmb进销存删除分类);
		((Control)panel10).Controls.Add((Control)(object)label4);
		((Control)panel10).Dock = (DockStyle)1;
		((Control)panel10).Location = new Point(3, 3);
		((Control)panel10).Name = "panel10";
		((Control)panel10).Size = new Size(1195, 44);
		((Control)panel10).TabIndex = 86;
		txt进销存删除结束日期.AimField = "";
		txt进销存删除结束日期.Caption = "结束日期:";
		txt进销存删除结束日期.CaptionWidth = 60;
		((ControlBase)txt进销存删除结束日期).CtrlObject = null;
		txt进销存删除结束日期.DefaultValue = "";
		((ControlBase)txt进销存删除结束日期).FacadeURL = "";
		txt进销存删除结束日期.FieldName = "";
		txt进销存删除结束日期.IsMust = false;
		((ControlBase)txt进销存删除结束日期).LinkType = (emLinkType)0;
		((Control)txt进销存删除结束日期).Location = new Point(448, 8);
		((Control)txt进销存删除结束日期).Margin = new Padding(5);
		txt进销存删除结束日期.MaxValue = "0001-01-01 00:00";
		txt进销存删除结束日期.MinValue = "0001-01-01 00:00";
		((Control)txt进销存删除结束日期).Name = "txt进销存删除结束日期";
		((ControlBase)txt进销存删除结束日期).NetInfo = "";
		txt进销存删除结束日期.Relation = "";
		((ControlBase)txt进销存删除结束日期).RemoteDataType = "";
		((ControlBase)txt进销存删除结束日期).RemoteUserGuid = "";
		((Control)txt进销存删除结束日期).Size = new Size(175, 20);
		((ControlBase)txt进销存删除结束日期).SysDate = new DateTime(0L);
		((Control)txt进销存删除结束日期).TabIndex = 70;
		txt进销存删除结束日期.TextBoxEnabled = true;
		txt进销存删除结束日期.UpdateReadOnly = "";
		txt进销存删除结束日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		txt进销存删除起始日期.AimField = "";
		txt进销存删除起始日期.Caption = "起始日期:";
		txt进销存删除起始日期.CaptionWidth = 60;
		((ControlBase)txt进销存删除起始日期).CtrlObject = null;
		txt进销存删除起始日期.DefaultValue = "";
		((ControlBase)txt进销存删除起始日期).FacadeURL = "";
		txt进销存删除起始日期.FieldName = "";
		txt进销存删除起始日期.IsMust = false;
		((ControlBase)txt进销存删除起始日期).LinkType = (emLinkType)0;
		((Control)txt进销存删除起始日期).Location = new Point(267, 8);
		((Control)txt进销存删除起始日期).Margin = new Padding(5);
		txt进销存删除起始日期.MaxValue = "0001-01-01 00:00";
		txt进销存删除起始日期.MinValue = "0001-01-01 00:00";
		((Control)txt进销存删除起始日期).Name = "txt进销存删除起始日期";
		((ControlBase)txt进销存删除起始日期).NetInfo = "";
		txt进销存删除起始日期.Relation = "";
		((ControlBase)txt进销存删除起始日期).RemoteDataType = "";
		((ControlBase)txt进销存删除起始日期).RemoteUserGuid = "";
		((Control)txt进销存删除起始日期).Size = new Size(175, 20);
		((ControlBase)txt进销存删除起始日期).SysDate = new DateTime(0L);
		((Control)txt进销存删除起始日期).TabIndex = 69;
		txt进销存删除起始日期.TextBoxEnabled = true;
		txt进销存删除起始日期.UpdateReadOnly = "";
		txt进销存删除起始日期.Value = new DateTime(1900, 1, 1, 0, 0, 0, 0);
		((Control)btn进销存删除加载).Location = new Point(629, 7);
		((Control)btn进销存删除加载).Name = "btn进销存删除加载";
		((Control)btn进销存删除加载).Size = new Size(72, 23);
		((Control)btn进销存删除加载).TabIndex = 68;
		((Control)btn进销存删除加载).Text = "数据加载";
		((ButtonBase)btn进销存删除加载).UseVisualStyleBackColor = true;
		((Control)btn进销存删除).Enabled = false;
		((Control)btn进销存删除).Location = new Point(707, 7);
		((Control)btn进销存删除).Name = "btn进销存删除";
		((Control)btn进销存删除).Size = new Size(102, 23);
		((Control)btn进销存删除).TabIndex = 67;
		((Control)btn进销存删除).Text = "批次流水号删除";
		((ButtonBase)btn进销存删除).UseVisualStyleBackColor = true;
		((ListControl)cmb进销存删除分类).FormattingEnabled = true;
		((Control)cmb进销存删除分类).Location = new Point(88, 13);
		((Control)cmb进销存删除分类).Name = "cmb进销存删除分类";
		((Control)cmb进销存删除分类).Size = new Size(173, 20);
		((Control)cmb进销存删除分类).TabIndex = 66;
		((Control)label4).Location = new Point(6, 10);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(76, 23);
		((Control)label4).TabIndex = 65;
		((Control)label4).Text = "进销存分类";
		label4.TextAlign = (ContentAlignment)16;
		((Control)Tab期初数据).Controls.Add((Control)(object)GridExcel);
		((Control)Tab期初数据).Controls.Add((Control)(object)panel11);
		Tab期初数据.Location = new Point(4, 22);
		((Control)Tab期初数据).Name = "Tab期初数据";
		((Control)Tab期初数据).Padding = new Padding(3);
		((Control)Tab期初数据).Size = new Size(1201, 539);
		Tab期初数据.TabIndex = 14;
		((Control)Tab期初数据).Text = "期初数据导入";
		Tab期初数据.UseVisualStyleBackColor = true;
		((ControlBase)GridExcel).CtrlObject = null;
		((Control)GridExcel).Dock = (DockStyle)5;
		((ControlBase)GridExcel).FacadeURL = "";
		GridExcel.IsAllowSelected = false;
		GridExcel.IsUseColumnColor = false;
		GridExcel.KeyField = "";
		((ControlBase)GridExcel).LinkType = (emLinkType)0;
		((Control)GridExcel).Location = new Point(3, 47);
		((Control)GridExcel).Margin = new Padding(2);
		((Control)GridExcel).Name = "GridExcel";
		((ControlBase)GridExcel).NetInfo = "";
		((ControlBase)GridExcel).RemoteDataType = "";
		((ControlBase)GridExcel).RemoteUserGuid = "";
		GridExcel.ShowCaption = false;
		((Control)GridExcel).Size = new Size(1195, 489);
		((ControlBase)GridExcel).SysDate = new DateTime(0L);
		((Control)GridExcel).TabIndex = 89;
		GridExcel.TipCaption = "";
		((Control)GridExcel).Visible = false;
		((Control)panel11).Controls.Add((Control)(object)cmbImportType);
		((Control)panel11).Controls.Add((Control)(object)label6);
		((Control)panel11).Controls.Add((Control)(object)btnExcel文件导入);
		((Control)panel11).Controls.Add((Control)(object)btn国家目录导入);
		((Control)panel11).Controls.Add((Control)(object)btn国家目录匹配导入);
		((Control)panel11).Dock = (DockStyle)1;
		((Control)panel11).Location = new Point(3, 3);
		((Control)panel11).Name = "panel11";
		((Control)panel11).Size = new Size(1195, 44);
		((Control)panel11).TabIndex = 88;
		((ListControl)cmbImportType).FormattingEnabled = true;
		((Control)cmbImportType).Location = new Point(87, 13);
		((Control)cmbImportType).Name = "cmbImportType";
		((Control)cmbImportType).Size = new Size(151, 20);
		((Control)cmbImportType).TabIndex = 88;
		((Control)label6).Location = new Point(6, 10);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(77, 23);
		((Control)label6).TabIndex = 87;
		((Control)label6).Text = "期初导入类型";
		label6.TextAlign = (ContentAlignment)16;
		((Control)btnExcel文件导入).Location = new Point(253, 10);
		((Control)btnExcel文件导入).Name = "btnExcel文件导入";
		((Control)btnExcel文件导入).Size = new Size(99, 23);
		((Control)btnExcel文件导入).TabIndex = 69;
		((Control)btnExcel文件导入).Text = "Excel文件导入";
		((ButtonBase)btnExcel文件导入).UseVisualStyleBackColor = true;
		((Control)btn国家目录导入).Location = new Point(817, 3);
		((Control)btn国家目录导入).Name = "btn国家目录导入";
		((Control)btn国家目录导入).Size = new Size(99, 23);
		((Control)btn国家目录导入).TabIndex = 68;
		((Control)btn国家目录导入).Text = "1-国家目录导入";
		((ButtonBase)btn国家目录导入).UseVisualStyleBackColor = true;
		((Control)btn国家目录导入).Visible = false;
		((Control)btn国家目录匹配导入).Location = new Point(922, 3);
		((Control)btn国家目录匹配导入).Name = "btn国家目录匹配导入";
		((Control)btn国家目录匹配导入).Size = new Size(122, 23);
		((Control)btn国家目录匹配导入).TabIndex = 67;
		((Control)btn国家目录匹配导入).Text = "2-国家目录匹配导入";
		((ButtonBase)btn国家目录匹配导入).UseVisualStyleBackColor = true;
		((Control)btn国家目录匹配导入).Visible = false;
		((Control)panel5).Controls.Add((Control)(object)btnExit);
		((Control)panel5).Controls.Add((Control)(object)btnExport);
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 626);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(1209, 38);
		((Control)panel5).TabIndex = 12;
		((Control)btnExit).Anchor = (AnchorStyles)9;
		((Control)btnExit).Location = new Point(1116, 7);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExport).Anchor = (AnchorStyles)9;
		((Control)btnExport).Location = new Point(1032, 7);
		((Control)btnExport).Name = "btnExport";
		((Control)btnExport).Size = new Size(71, 23);
		((Control)btnExport).TabIndex = 83;
		((Control)btnExport).Text = "导出Excel";
		((ButtonBase)btnExport).UseVisualStyleBackColor = true;
		((Control)btnExport).Visible = false;
		((Control)panel2).BackColor = Color.White;
		((Control)panel2).Controls.Add((Control)(object)pictureBox1);
		((Control)panel2).Dock = (DockStyle)1;
		((Control)panel2).Location = new Point(0, 0);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(1209, 61);
		((Control)panel2).TabIndex = 15;
		pictureBox1.Image = (Image)componentResourceManager.GetObject("pictureBox1.Image");
		((Control)pictureBox1).Location = new Point(84, 6);
		((Control)pictureBox1).Name = "pictureBox1";
		((Control)pictureBox1).Size = new Size(367, 53);
		pictureBox1.SizeMode = (PictureBoxSizeMode)2;
		pictureBox1.TabIndex = 0;
		pictureBox1.TabStop = false;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1209, 664);
		((Control)this).Controls.Add((Control)(object)TabList);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Control)this).Controls.Add((Control)(object)panel2);
		((Control)this).Cursor = Cursors.IBeam;
		((Form)this).Margin = new Padding(4);
		((Control)this).Name = "frmHandle";
		((Control)this).Text = "基线版医保管理中心";
		((Control)TabList).ResumeLayout(false);
		((Control)Tab目录下载).ResumeLayout(false);
		((Control)panel8).ResumeLayout(false);
		((Control)panel8).PerformLayout();
		((Control)Tab人员信息查询其它).ResumeLayout(false);
		((Control)panel3).ResumeLayout(false);
		((Control)Tab目录上传取消).ResumeLayout(false);
		((Control)panel4).ResumeLayout(false);
		((Control)Tab商品盘存上传).ResumeLayout(false);
		((Control)panel7).ResumeLayout(false);
		((Control)Tab采购销售单据上传).ResumeLayout(false);
		((Control)panel6).ResumeLayout(false);
		((Control)Tab商品库存变更).ResumeLayout(false);
		((Control)panel9).ResumeLayout(false);
		((Control)Tab商品信息删除).ResumeLayout(false);
		((Control)panel10).ResumeLayout(false);
		((Control)Tab期初数据).ResumeLayout(false);
		((Control)panel11).ResumeLayout(false);
		((Control)panel5).ResumeLayout(false);
		((Control)panel2).ResumeLayout(false);
		((Control)panel2).PerformLayout();
		((ISupportInitialize)pictureBox1).EndInit();
		((Control)this).ResumeLayout(false);
	}
}
