using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using Drug.AppWin.Insurance.ERPPOS_接口调用;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frmCardInfo : Form, ICardInfo
{
	private string regCode = "";

	private string medNo = "";

	private string auxInfo = "";

	private string ErrorMsg = "";

	private IDBAccesser objAccesser = null;

	private ILogInfo objLogInfo = null;

	private ISystemProfile objSystemProfile = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient ClientYB = null;

	private DataSet YLLBRecord = null;

	private DataSet KSRecord = null;

	private DataSet YSRecord = null;

	private DataSet JBRecord = null;

	private DataSet YSRecord_RX = null;

	public DataSet dsReadCard = new DataSet();

	public DataSet sbkReadCard = new DataSet();

	public string CardInfo = string.Empty;

	public string POSLeftInfo = "";

	public Dictionary<string, string> ParaList = null;

	private DataSet DicData = new DataSet();

	public string JKPOSGuid = "";

	private DataTable dtInsureType = null;

	private DataTable dtJB = new DataTable();

	private bool CheckRXFlag = false;

	private string AuthorRXNo = "";

	private string JKRXNo = "";

	private string XB = "";

	private string 姓名 = "";

	private string 身份证 = "";

	private string 身份证读卡标识 = "0";

	private Dictionary<string, string> RXRetList = new Dictionary<string, string>();

	private string 病种编码 = "";

	private string 病种名称 = "";

	private string 主诊断代码 = "";

	private string 主诊断名称 = "";

	private Dictionary<string, string> ReaderList = new Dictionary<string, string>();

	private NationEcCode ecCode = new NationEcCode();

	private string 终端读卡标识 = "0";

	private IContainer components = null;

	private Button btnConfirm;

	private RichTextBox txtCardInfo;

	private ComboBox cmbMedRoom;

	private Label label3;

	private TextBox txtPhoneNo;

	private Label label14;

	private ComboBox cmbReaderType;

	private Label label18;

	private ComboBox cmbMedType;

	private Label label19;

	private Panel pnlReadCard;

	private Button btnReadCard;

	private Label lblEntInfo;

	private Label lblYXQ;

	private Button btnCancel;

	private Label label9;

	private ComboBox cmbMedDoctor;

	private Label label20;

	private TextBox txtDisNotes;

	private TextBox txtAddress;

	private Label label13;

	private DateTimePicker txtRXDate;

	private Label label7;

	private TextBox txtCFNo;

	private Label label15;

	private TextBox txtCFInfo;

	private Label label16;

	private ComboBox cmbInsureType;

	private Label label5;

	private CheckBox chkAcctPayFlag;

	private Label label1;

	private ComboBox cmbSpecName;

	private Label label4;

	private BrowGrid GridCB;

	private BrowGrid GridSF;

	private Button btn人员定点信息查询5302;

	private Button btn慢特病备案查询5301;

	private Button btn累计信息查询5206;

	private Button btn慢特病用药记录查询5205;

	private Button btn就诊信息查询5201;

	private Button btn待遇享受检查2001;

	private Button btnRXQuery;

	private ComboBox cmbZDType;

	private Label label6;

	private TabControl tabControl1;

	private TabPage tabBaseInfo;

	private TabPage tabInsureInfo;

	private TabPage tabIDInfo;

	private TabControl tabControl2;

	private TabPage tabReadIC;

	private TabPage tabQuery;

	private GroupBox groupBox1;

	private RadioButton rdb_DZYBPZ;

	private RadioButton rdb_SFZ;

	private RadioButton rdb_YBK;

	private RadioButton rdb_WJYBK;

	private TextBox txtRXNo;

	private Button btn_电子处方查询;

	private Label lblRXNo;

	private TextBox txtCFDH;

	private Label label2;

	private Button btn_补单退费;

	private Button btn_处方查询;

	private ComboBox cmbPsnCearType;

	private Label label8;

	private Button button1;

	private RadioButton rdb_RLSB;

	private RadioButton rdb_SFZDK;

	private Label label10;

	private ComboBox cmbMedDoctor_RX;

	private Button btn_医生信息维护;

	private Label label12;

	public string EntMedInfo
	{
		set
		{
			((Control)lblEntInfo).Text = value;
		}
	}

	public string YXQ
	{
		set
		{
			if (value.ToString().Trim() == "")
			{
				((Control)lblYXQ).Visible = false;
				return;
			}
			((Control)lblYXQ).Visible = true;
			((Control)lblYXQ).Text = value;
		}
	}

	public string BalanceCode
	{
		get
		{
			return ((ListControl)cmbMedType).SelectedValue.ToString();
		}
		set
		{
			((ListControl)cmbMedType).SelectedValue = value;
		}
	}

	public string MedRoom
	{
		get
		{
			return ((ListControl)cmbMedRoom).SelectedValue.ToString();
		}
		set
		{
			((ListControl)cmbMedRoom).SelectedValue = value;
		}
	}

	public string MedDoctor
	{
		get
		{
			return ((ListControl)cmbMedDoctor).SelectedValue.ToString();
		}
		set
		{
			((ListControl)cmbMedDoctor).SelectedValue = value;
		}
	}

	public string AccountPay
	{
		get
		{
			if (chkAcctPayFlag.Checked)
			{
				return "1";
			}
			return "0";
		}
		set
		{
			if (value.Equals("1"))
			{
				chkAcctPayFlag.Checked = true;
			}
			else
			{
				chkAcctPayFlag.Checked = false;
			}
		}
	}

	public string RecCode
	{
		get
		{
			return regCode;
		}
		set
		{
			regCode = value;
		}
	}

	public string XZBZ
	{
		get
		{
			return ((Control)cmbInsureType).Text;
		}
		set
		{
		}
	}

	public string SpecName
	{
		get
		{
			if (((ListControl)cmbSpecName).SelectedIndex < 0)
			{
				return "";
			}
			return ((ListControl)cmbSpecName).SelectedValue.ToString();
		}
		set
		{
			((ListControl)cmbSpecName).SelectedValue = value;
		}
	}

	public string MedNo
	{
		get
		{
			return medNo;
		}
		set
		{
			medNo = value;
		}
	}

	public string AuxInfo
	{
		get
		{
			return auxInfo;
		}
		set
		{
			auxInfo = value;
		}
	}

	public string RXNo
	{
		get
		{
			return "";
		}
		set
		{
		}
	}

	public frmCardInfo(string JKPOSGuid, IDBAccesser objAccesser, ILogInfo objLogInfo, ISystemProfile objSystemProfile, MedPOSAccesser dbHelper, InsureClient ClientYB)
	{
		InitializeComponent();
		this.JKPOSGuid = JKPOSGuid;
		chkAcctPayFlag.Checked = true;
		((ListControl)cmbInsureType).SelectedIndex = 0;
		this.objAccesser = objAccesser;
		this.objLogInfo = objLogInfo;
		this.objSystemProfile = objSystemProfile;
		this.dbHelper = dbHelper;
		this.ClientYB = ClientYB;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)btnCancel).Click += btnCancel_Click;
		((Control)btnReadCard).Click += btnReadCard_Click;
		((Control)btnRXQuery).Click += BtnRXQuery_Click;
		((Control)btn_补单退费).Click += Btn_补单退费_Click;
		((Control)btn_处方查询).Click += Btn_处方查询_Click;
		((Control)btn_电子处方查询).Click += Btn_电子处方查询_Click;
		((Control)btn_医生信息维护).Click += Btn_医生信息维护_Click;
		((Form)this).KeyPreview = true;
	}

	private void BindComboBox(ComboBox cmbControl, DataTable DTSource, string DisplayMember, string ValueMember)
	{
		cmbControl.DataSource = DTSource;
		((ListControl)cmbControl).DisplayMember = DisplayMember;
		((ListControl)cmbControl).ValueMember = ValueMember;
		if (DTSource.Rows.Count > 0)
		{
			((ListControl)cmbControl).SelectedIndex = 0;
		}
		else
		{
			((ListControl)cmbControl).SelectedIndex = -1;
		}
	}

	public bool LoadForm()
	{
		//IL_1337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfd: Expected Obj, but got Unknown
		string text = "读卡-LoadForm";
		((Control)txtCardInfo).Text = "";
		((Control)btnConfirm).Enabled = false;
		if (JKPOSGuid.ToString().Trim() == "")
		{
			JKPOSGuid = objLogInfo.OrgCode + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + GDSJKExChange.RandomData();
		}
		try
		{
			LogHelper.WriteLog(text, "开始");
			bool RetValue = false;
			if (DataCash.GetInstance()[objLogInfo.OrgCode, "DataItem"] == null)
			{
				DicData = DBUtils.GetDataItem("YBRomens广东省医保-数据字典", "YBKGDSSZ", objAccesser, objLogInfo, objSystemProfile, ref RetValue);
				if (!RetValue)
				{
					MessageBox.Show(DBUtils.ErrorMsg, "系统提示");
					return false;
				}
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, "DataItem", (emCashType)4, (object)DicData);
			}
			else
			{
				DicData = (DataSet)DataCash.GetInstance()[objLogInfo.OrgCode, "DataItem"];
			}
			DataTable dataTable = DataTableUtils.CreateDT("就诊凭证类型", "DisplayMember,ValueMember");
			DataTableUtils.AddRow(dataTable, "01-医保电子凭证", "01");
			DataTableUtils.AddRow(dataTable, "02-居民身份证", "02");
			DataTableUtils.AddRow(dataTable, "03-社会保障卡", "03");
			DataTableUtils.AddRow(dataTable, "99-外籍社会保障卡", "99");
			cmbReaderType.DataSource = dataTable;
			((ListControl)cmbReaderType).DisplayMember = "DisplayMember";
			((ListControl)cmbReaderType).ValueMember = "ValueMember";
			((ListControl)cmbReaderType).SelectedValue = "01";
			rdb_DZYBPZ.Checked = true;
			LogHelper.WriteLog(text, "医疗统筹类别");
			if (DataCash.GetInstance()[objLogInfo.OrgCode, "MedType"] == null)
			{
				if (!dbHelper.GetMedKind("YBRomens广东省医保-医疗统筹类别"))
				{
					MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				YLLBRecord = (DataSet)dbHelper.ReturnHash["Data"];
				if (YLLBRecord.Tables[0].Rows.Count <= 0)
				{
					MessageBox.Show("医疗类别没有配置,不允许进行医保业务！", "系统提示");
					return false;
				}
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, "MedType", (emCashType)4, (object)YLLBRecord);
			}
			else
			{
				YLLBRecord = (DataSet)DataCash.GetInstance()[objLogInfo.OrgCode, "MedType"];
			}
			BindComboBox(cmbMedType, YLLBRecord.Tables[0].Copy(), "DisplayMember", "ValueMember");
			((ListControl)cmbMedType).SelectedValue = "41";
			LogHelper.WriteLog(text, "医师选择");
			if (DataCash.GetInstance()[objLogInfo.OrgCode, "Doctor"] == null)
			{
				if (!dbHelper.GetDoctor("YBRomens广东省医保-医师选择-需求版"))
				{
					MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				YSRecord = (DataSet)dbHelper.ReturnHash["Data"];
				if (YSRecord.Tables[0].Rows.Count <= 0)
				{
					MessageBox.Show("药店药师没有配置,不允许进行医保业务！", "系统提示");
					return false;
				}
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, "Doctor", (emCashType)4, (object)YSRecord);
				BindComboBox(cmbMedDoctor, YSRecord.Tables[0], "DisplayMember", "ValueMember");
			}
			else
			{
				YSRecord = (DataSet)DataCash.GetInstance()[objLogInfo.OrgCode, "Doctor"];
				BindComboBox(cmbMedDoctor, YSRecord.Tables[0], "DisplayMember", "ValueMember");
			}
			LogHelper.WriteLog(text, "医生选择");
			if (!dbHelper.GetDoctor_RX("YBRomens广东省医保-医生选择"))
			{
				LogHelper.WriteLog(text, dbHelper.ErrorMsg);
			}
			else
			{
				YSRecord_RX = (DataSet)dbHelper.ReturnHash["Data"];
				if (YSRecord_RX.Tables[0].Rows.Count >= 0)
				{
					BindComboBox(cmbMedDoctor_RX, YSRecord_RX.Tables[0], "名称编码", "编码");
				}
			}
			LogHelper.WriteLog(text, "科室选择");
			if (DataCash.GetInstance()[objLogInfo.OrgCode, "Room"] == null)
			{
				if (!dbHelper.GetRoom("YBRomens广东省医保-科室选择"))
				{
					MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				KSRecord = (DataSet)dbHelper.ReturnHash["Data"];
				if (KSRecord.Tables[0].Rows.Count <= 0)
				{
					MessageBox.Show("药店科室没有配置,不允许进行医保业务！", "系统提示");
					return false;
				}
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, "Room", (emCashType)4, (object)KSRecord);
			}
			else
			{
				KSRecord = (DataSet)DataCash.GetInstance()[objLogInfo.OrgCode, "Room"];
			}
			BindComboBox(cmbMedRoom, KSRecord.Tables[0], "DisplayMember", "ValueMember");
			dtInsureType = DataTableUtils.CreateDT("险种信息", "DisplayMember,ValueMember");
			cmbInsureType.DataSource = dtInsureType;
			((ListControl)cmbInsureType).DisplayMember = "DisplayMember";
			((ListControl)cmbInsureType).ValueMember = "ValueMember";
			((ListControl)cmbInsureType).SelectedIndex = -1;
			dtJB = DataTableUtils.CreateDT("病种信息", "DisplayMember,ValueMember,主诊断代码,主诊断名称,疾病病情描述");
			DataTableUtils.AddRow(dtJB, "未设置", "");
			cmbSpecName.DataSource = dtJB;
			((ListControl)cmbSpecName).DisplayMember = "DisplayMember";
			((ListControl)cmbSpecName).ValueMember = "ValueMember";
			((ListControl)cmbSpecName).SelectedIndex = 0;
			DataSet dataSet = null;
			if (DataCash.GetInstance()[objLogInfo.OrgCode, "Disease"] == null)
			{
				if (!dbHelper.GetBZ())
				{
					MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
					return false;
				}
				dataSet = (DataSet)dbHelper.ReturnHash["Data"];
				DataCash.GetInstance().AddKey(objLogInfo.OrgCode, "Disease", (emCashType)4, (object)dataSet);
			}
			else
			{
				dataSet = (DataSet)DataCash.GetInstance()[objLogInfo.OrgCode, "Disease"];
			}
			DataRow dataRow = null;
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				dataRow = dtJB.NewRow();
				dataRow["DisplayMember"] = dataSet.Tables[0].Rows[i]["DisplayMember"];
				dataRow["ValueMember"] = dataSet.Tables[0].Rows[i]["ValueMember"];
				dataRow["主诊断代码"] = "";
				dataRow["主诊断名称"] = "";
				dataRow["疾病病情描述"] = "";
				dtJB.Rows.Add(dataRow);
			}
			DataSet dataItemMX = DBUtils.GetDataItemMX("DIAG_TYPE", DicData);
			cmbZDType.DataSource = dataItemMX.Tables[0];
			((ListControl)cmbZDType).DisplayMember = "DisplayMember";
			((ListControl)cmbZDType).ValueMember = "ValueMember";
			((ListControl)cmbZDType).SelectedIndex = 0;
			ParaList.Add("接口内码:", JKPOSGuid);
			ParaList.Add("医疗类别代码:", ((ListControl)cmbMedType).SelectedValue.ToString().Trim());
			ParaList.Add("医疗类别名称:", ((Control)cmbMedType).Text.ToString().Trim());
			ParaList.Add("科室代码:", ((ListControl)cmbMedRoom).SelectedValue.ToString().Trim());
			ParaList.Add("科室名称:", ((Control)cmbMedRoom).Text.ToString().Trim());
			string text2 = "";
			if (cmbMedDoctor.SelectedItem != null)
			{
				if (cmbMedDoctor.SelectedItem is DataRowView dataRowView)
				{
					text2 = dataRowView["DisplayMember"].ToString();
				}
				ParaList.Add("医师代码:", ((ListControl)cmbMedDoctor).SelectedValue.ToString().Trim());
				ParaList.Add("医师名称:", text2.Split(new char[1] { ',' })[1]);
			}
			else
			{
				ParaList.Add("医师代码:", "");
				ParaList.Add("医师名称:", "");
			}
			ParaList.Add("顾客联系电话:", ((Control)txtPhoneNo).Text.ToString().Trim());
			ParaList.Add("病情诊断:", ((Control)txtDisNotes).Text.ToString().Trim());
			ParaList.Add("家庭住址:", ((Control)txtAddress).Text.ToString().Trim());
			ParaList.Add("处方日期:", DateTime.Now.ToString("yyyy-MM-dd"));
			ParaList.Add("身份证号码:", "");
			ParaList.Add("人员编号:", "");
			ParaList.Add("就诊凭证类型:", ((ListControl)cmbReaderType).SelectedValue.ToString());
			ParaList.Add("就诊凭证编号:", "");
			ParaList.Add("卡识别码:", "");
			ParaList.Add("就诊凭证类型名称:", ((Control)cmbReaderType).Text.ToString());
			ParaList.Add("险种类型:", "");
			ParaList.Add("病种编码:", "");
			ParaList.Add("病种名称:", "");
			ParaList.Add("个人账户使用标志:", "1");
			ParaList.Add("电子凭证:", "");
			ParaList.Add("参保地医保区划:", "");
			ParaList.Add("诊断类别:", "");
			ParaList.Add("诊断类别名称:", "");
			ParaList.Add("诊断代码:", "");
			ParaList.Add("诊断名称:", "");
			ParaList.Add("医保处方启用标志:", "0");
			ParaList.Add("授权医保处方号:", "");
			ParaList.Add("医保处方号:", "");
			ParaList.Add("定点医疗机构处方编号:", "");
			ParaList["处方审核业务流水号:"] = "";
			ParaList["医保处方编号:"] = "";
			ParaList["社保卡识别码:"] = "";
			ParaList["社保卡号:"] = "";
			ParaList["社保卡版本号:"] = "";
			ParaList["医保电子凭证二维码:"] = "";
			ParaList["处方标志:"] = "";
			((Control)this).KeyDown += frmCardInfo_KeyDown;
			LogHelper.WriteLog(text, "结束");
			((Control)btn人员定点信息查询5302).Click += Btn人员定点信息查询5302_Click;
			((Control)btn就诊信息查询5201).Click += Btn就诊信息查询5201_Click;
			((Control)btn待遇享受检查2001).Click += Btn待遇享受检查2001_Click;
			((Control)btn慢特病备案查询5301).Click += Btn慢特病备案查询5301_Click;
			((Control)btn慢特病用药记录查询5205).Click += Btn慢特病用药记录查询5205_Click;
			((Control)btn累计信息查询5206).Click += Btn累计信息查询5206_Click;
			rdb_YBK.CheckedChanged += Rdb_YBK_CheckedChanged;
			rdb_SFZ.CheckedChanged += Rdb_SFZ_CheckedChanged;
			rdb_DZYBPZ.CheckedChanged += Rdb_DZYBPZ_CheckedChanged;
			rdb_RLSB.CheckedChanged += Rdb_RLSB_CheckedChanged;
			rdb_SFZDK.CheckedChanged += Rdb_SFZDK_CheckedChanged;
			if (objSystemProfile.ListKey["GDSSZ-AcctPayFlag"] == "1")
			{
				chkAcctPayFlag.Checked = true;
			}
			else
			{
				chkAcctPayFlag.Checked = false;
			}
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new DictionaryEntry("居民身份证 ", "01"));
			arrayList.Add(new DictionaryEntry("中国人民解放军军官证 ", "02"));
			arrayList.Add(new DictionaryEntry("中国人民武装警察警官证 ", "03"));
			arrayList.Add(new DictionaryEntry("香港特区护照 ", "04"));
			arrayList.Add(new DictionaryEntry("澳门特区护照 ", "05"));
			arrayList.Add(new DictionaryEntry("台湾居民来往大陆通行证 ", "06"));
			arrayList.Add(new DictionaryEntry("外国人永久居留证 ", "07"));
			arrayList.Add(new DictionaryEntry("外国人护照 ", "08"));
			arrayList.Add(new DictionaryEntry("残疾人证 ", "09"));
			arrayList.Add(new DictionaryEntry("军烈属证明 ", "10"));
			arrayList.Add(new DictionaryEntry("外国人就业证 ", "11"));
			arrayList.Add(new DictionaryEntry("外国专家证 ", "12"));
			arrayList.Add(new DictionaryEntry("外国人常驻记者证 ", "13"));
			arrayList.Add(new DictionaryEntry("台港澳人员就业证 ", "14"));
			arrayList.Add(new DictionaryEntry("回国定居专家证 ", "15"));
			arrayList.Add(new DictionaryEntry("中国护照 ", "16"));
			arrayList.Add(new DictionaryEntry("港澳台居民居住证 ", "17"));
			arrayList.Add(new DictionaryEntry("港澳通行证 ", "18"));
			arrayList.Add(new DictionaryEntry("护照 ", "19"));
			arrayList.Add(new DictionaryEntry("临时居民身份证 ", "20"));
			arrayList.Add(new DictionaryEntry("军人身份证 ", "21"));
			arrayList.Add(new DictionaryEntry("武装警察身份证 ", "22"));
			arrayList.Add(new DictionaryEntry("准新生儿社保卡 ", "23"));
			arrayList.Add(new DictionaryEntry("香港居民居住证 ", "1701"));
			arrayList.Add(new DictionaryEntry("澳门居民居住证 ", "1702"));
			arrayList.Add(new DictionaryEntry("台湾居民居住证 ", "1703"));
			arrayList.Add(new DictionaryEntry("暂住证 ", "9901"));
			arrayList.Add(new DictionaryEntry("保密人员证件 ", "9902"));
			arrayList.Add(new DictionaryEntry("其他就业证件 ", "9903"));
			arrayList.Add(new DictionaryEntry("海外高层次工作居住证 ", "9904"));
			arrayList.Add(new DictionaryEntry("扶贫人口编码 ", "990102"));
			cmbPsnCearType.DataSource = arrayList;
			((ListControl)cmbPsnCearType).DisplayMember = "Key";
			((ListControl)cmbPsnCearType).ValueMember = "Value";
			((ListControl)cmbPsnCearType).SelectedIndex = 0;
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "加载读卡窗体异常:" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			return false;
		}
	}

	private void Rdb_DZYBPZ_CheckedChanged(object sender, EventArgs e)
	{
		if (rdb_DZYBPZ.Checked)
		{
			((ListControl)cmbReaderType).SelectedValue = "01";
			终端读卡标识 = "0";
		}
	}

	private void Rdb_RLSB_CheckedChanged(object sender, EventArgs e)
	{
		if (rdb_RLSB.Checked)
		{
			((ListControl)cmbReaderType).SelectedValue = "01";
			终端读卡标识 = "终端人脸识别";
		}
	}

	private void Rdb_SFZ_CheckedChanged(object sender, EventArgs e)
	{
		if (rdb_SFZ.Checked)
		{
			((ListControl)cmbReaderType).SelectedValue = "02";
			终端读卡标识 = "0";
			身份证读卡标识 = "0";
		}
	}

	private void Rdb_YBK_CheckedChanged(object sender, EventArgs e)
	{
		if (rdb_YBK.Checked)
		{
			((ListControl)cmbReaderType).SelectedValue = "03";
			终端读卡标识 = "0";
		}
	}

	private void rdb_WJYBK_CheckedChanged(object sender, EventArgs e)
	{
		if (rdb_WJYBK.Checked)
		{
			((ListControl)cmbReaderType).SelectedValue = "99";
			终端读卡标识 = "0";
		}
	}

	private void Rdb_SFZDK_CheckedChanged(object sender, EventArgs e)
	{
		if (rdb_SFZDK.Checked)
		{
			((ListControl)cmbReaderType).SelectedValue = "02";
			终端读卡标识 = "0";
			身份证读卡标识 = "1";
		}
	}

	private void frmCardInfo_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		if ((int)e.KeyCode == 116)
		{
			btnReadCard_Click(null, null);
		}
		if ((int)e.KeyCode == 13 && ((Control)btnConfirm).Enabled)
		{
			btnConfirm_Click(null, null);
		}
		if ((int)e.KeyCode == 27)
		{
			btnCancel_Click(null, null);
		}
		if ((int)e.KeyCode == 117)
		{
			BtnRXQuery_Click(null, null);
		}
	}

	private void Btn_电子处方查询_Click(object sender, EventArgs e)
	{
		try
		{
			if (dsReadCard == null || !dsReadCard.Tables.Contains("基本信息") || dsReadCard.Tables["基本信息"].Rows.Count == 0)
			{
				MessageBox.Show("请先完成医保读卡！", "系统提示");
				return;
			}
			if (!ParaList.ContainsKey("就诊凭证类型:") || ParaList["就诊凭证类型:"] != "03")
			{
				// 无实体社保卡的开发/验收环境：仅演示处方选择窗口，不调用医保接口、不写入GDS表、不设置真实处方标志。
				DataSet mockAuthData = new DataSet("电子处方模拟数据");
				DataTable mockTable = new DataTable("基本信息");
				mockTable.Columns.Add("医保处方号", typeof(string));
				mockTable.Columns.Add("电子处方访问令牌", typeof(string));
				mockTable.Columns.Add("医保处方授权编号", typeof(string));
				mockTable.Columns.Add("处方状态", typeof(string));
				mockTable.Columns.Add("开方时间", typeof(string));
				mockTable.Columns.Add("提示", typeof(string));
				mockTable.Rows.Add("TEST-RX-DO-NOT-USE", "TEST-TOKEN-DO-NOT-USE", "TEST-AUTH-DO-NOT-USE", "模拟数据（非医保真实处方）", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "仅用于检查选择窗口；不会下载、入库、结算或核销");
			mockAuthData.Tables.Add(mockTable);
				using (电子处方线下流转授权 selector = new 电子处方线下流转授权(mockAuthData, "线下"))
				{
					if (selector.ShowDialog() == DialogResult.OK)
					{
						ShowMockPrescriptionDownload();
					}
				}
				return;
			}
			if (!ParaList.ContainsKey("社保卡号:") || string.IsNullOrEmpty(ParaList["社保卡号:"].Trim()))
			{
				MessageBox.Show("读卡器没有返回社保卡卡号/读卡流水号，不能调用 CFYYJG111。请检查社保卡读卡返回值。", "系统提示");
				return;
			}

			DataRow person = dsReadCard.Tables["基本信息"].Rows[0];
			string personCertType = person["人员证件类型"].ToString().Trim();
			string certNo = person["证件号码"].ToString().Trim();
			string personName = person["人员姓名"].ToString().Trim();
			string cardSerialNo = ParaList["社保卡号:"].Trim();
			string insuAdmdvs = ParaList.ContainsKey("参保地医保区划:") ? ParaList["参保地医保区划:"].Trim() : "";
			if (dsReadCard.Tables.Contains("参保信息") && dsReadCard.Tables["参保信息"].Rows.Count > 0 && cmbInsureType.SelectedValue != null)
			{
				string selectedInsuType = cmbInsureType.SelectedValue.ToString();
				foreach (DataRow insuRow in dsReadCard.Tables["参保信息"].Rows)
				{
					if (insuRow["险种类型"].ToString() == selectedInsuType)
					{
						insuAdmdvs = insuRow["参保地医保区划"].ToString();
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(insuAdmdvs))
				ClientYB.Set_insuplc_admdvs(insuAdmdvs);
			if (string.IsNullOrEmpty(personCertType) || string.IsNullOrEmpty(certNo) || string.IsNullOrEmpty(personName))
			{
				MessageBox.Show("读卡返回的人员证件类型、证件号码或姓名为空，不能查询电子处方。", "系统提示");
				return;
			}

			// 1. CFYYJG111: only the social-security-card credential type is accepted by the specification.
			if (!ClientYB.获取电子处方访问令牌_CFYYJG111("03", cardSerialNo, personCertType, certNo, personName))
			{
				MessageBox.Show("获取电子处方访问令牌失败：" + ClientYB.ErrorMsg, "医保接口提示");
				return;
			}
			DataSet tokenData = ClientYB.dsReturn.Copy();
			if (tokenData.Tables.Count == 0 || tokenData.Tables[0].Rows.Count == 0 || !tokenData.Tables[0].Columns.Contains("电子处方访问令牌"))
			{
				MessageBox.Show("CFYYJG111 已返回，但没有取得电子处方访问令牌。", "系统提示");
				return;
			}
			string ecToken = tokenData.Tables[0].Rows[0]["电子处方访问令牌"].ToString();
			if (string.IsNullOrEmpty(ecToken))
			{
				MessageBox.Show("CFYYJG111 返回的电子处方访问令牌为空。", "系统提示");
				return;
			}

			// 2. CFYYJG101: use ec_token from 111; do not confuse it with the epc_token returned by 101.
			if (!ClientYB.电子处方线下流转授权_CFYYJG101(personCertType, certNo, ecToken, "0", "", insuAdmdvs, personName))
			{
				MessageBox.Show("电子处方线下授权查询失败：" + ClientYB.ErrorMsg, "医保接口提示");
				return;
			}
			DataSet authData = ClientYB.dsReturn.Copy();
			if (!authData.Tables.Contains("基本信息") || authData.Tables["基本信息"].Rows.Count == 0)
			{
				MessageBox.Show("医保电子处方中心没有返回待取药处方。", "系统提示");
				return;
			}

			// Always let the cashier choose from the returned list, including the single-record case.
			string epcToken = "";
			string authRxno = "";
			using (电子处方线下流转授权 selector = new 电子处方线下流转授权(authData, "线下"))
			{
				if (selector.ShowDialog() != DialogResult.OK)
					return;
				epcToken = selector.epcToken;
				authRxno = selector.authRxno;
			}
			if (string.IsNullOrEmpty(epcToken) || string.IsNullOrEmpty(authRxno))
			{
				MessageBox.Show("所选处方缺少电子处方令牌或医保处方授权编号。", "系统提示");
				return;
			}

			// 3. CFYYJG104: download the selected prescription only.
			if (!ClientYB.电子处方下载_CFYYJG104(epcToken, authRxno))
			{
				MessageBox.Show("下载所选电子处方失败：" + ClientYB.ErrorMsg, "医保接口提示");
				return;
			}
			DataSet rxData = ClientYB.dsReturn.Copy();
			if (!rxData.Tables.Contains("处方信息") || rxData.Tables["处方信息"].Rows.Count == 0
				|| !rxData.Tables.Contains("处方明细") || !rxData.Tables.Contains("处方门诊"))
			{
				MessageBox.Show("CFYYJG104 返回的数据结构不完整，缺少处方信息、处方明细或处方门诊。", "系统提示");
				return;
			}
			string hiRxno = rxData.Tables["处方信息"].Rows[0]["医保处方编号"].ToString();
			if (string.IsNullOrEmpty(hiRxno))
			{
				MessageBox.Show("CFYYJG104 未返回医保处方编号。", "系统提示");
				return;
			}

			// Build #15 只读验收：真实下载结果只在窗口展示，不写入 GDS/业务数据库，
			// 不回填 POS 处方编号，不设置真实处方标志，不关联销售。
			ShowReadOnlyPrescriptionData(rxData, hiRxno);
			return;
		}
		catch (Exception ex)
		{
			LogHelper.WriteLog("CFYYJG111-101-104电子处方选择", ex.ToString());
			MessageBox.Show("电子处方查询/选择异常：" + ex.Message, "系统提示");
		}
	}


	// 仅用于无实体社保卡开发/验收环境的模拟下载展示；不调用医保接口、不写数据库、不进入结算或核销。
	private void ShowMockPrescriptionDownload()
	{
		using (Form form = new Form())
		{
			form.Text = "电子处方模拟下载（TEST ONLY）";
			form.StartPosition = FormStartPosition.CenterParent;
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
			form.MinimizeBox = false;
			form.MaximizeBox = false;
			form.Width = 760;
			form.Height = 430;

			Label title = new Label();
			title.Left = 16; title.Top = 14; title.Width = 710; title.Height = 28;
			title.Text = "模拟处方：TEST-RX-DO-NOT-USE    状态：测试数据，不是真实医保处方";
			title.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
			form.Controls.Add(title);

			Label patient = new Label();
			patient.Left = 16; patient.Top = 48; patient.Width = 710; patient.Height = 24;
			patient.Text = "患者：当前测试读卡人员    开方时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm");
			form.Controls.Add(patient);

			DataTable drugs = new DataTable("模拟药品明细");
			drugs.Columns.Add("药品名称");
			drugs.Columns.Add("规格");
			drugs.Columns.Add("用法用量");
			drugs.Columns.Add("数量");
			drugs.Columns.Add("单位");
			drugs.Rows.Add("测试药品A（禁止销售）", "10mg×10片", "口服，每日2次", "1", "盒");
			drugs.Rows.Add("测试药品B（禁止销售）", "0.25g×12粒", "口服，每日3次", "2", "盒");

			DataGridView grid = new DataGridView();
			grid.Left = 16; grid.Top = 82; grid.Width = 710; grid.Height = 220;
			grid.ReadOnly = true;
			grid.AllowUserToAddRows = false;
			grid.AllowUserToDeleteRows = false;
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			grid.DataSource = drugs;
			form.Controls.Add(grid);

			Label warning = new Label();
			warning.Left = 16; warning.Top = 312; warning.Width = 710; warning.Height = 38;
			warning.ForeColor = System.Drawing.Color.DarkRed;
			warning.Text = "重要：以下均为虚构测试数据。模拟下载只验证明细展示，不写入 YBMedGDS 表，不可用于销售、医保结算或 7206/7207。";
			form.Controls.Add(warning);

			Button download = new Button();
			download.Text = "模拟下载（仅展示）";
			download.Left = 500; download.Top = 350; download.Width = 145; download.Height = 30;
			download.DialogResult = DialogResult.OK;
			form.Controls.Add(download);
			Button cancel = new Button();
			cancel.Text = "关闭";
			cancel.Left = 655; cancel.Top = 350; cancel.Width = 70; cancel.Height = 30;
			cancel.DialogResult = DialogResult.Cancel;
			form.Controls.Add(cancel);
			form.AcceptButton = download;
			form.CancelButton = cancel;

			if (form.ShowDialog(this) == DialogResult.OK)
				MessageBox.Show("模拟下载展示完成。没有调用医保接口，没有写入数据库，也没有设置真实处方标志。", "模拟测试");
		}
	}


	// Build #15：真实电子处方只读展示。仅绑定内存 DataSet，不写数据库、不回填 POS、不触发结算/核销。
	private void ShowReadOnlyPrescriptionData(DataSet rxData, string hiRxno)
	{
		using (Form form = new Form())
		{
			form.Text = "医保电子处方只读验收 - " + hiRxno;
			form.StartPosition = FormStartPosition.CenterParent;
			form.Width = 1050;
			form.Height = 680;
			form.MinimizeBox = false;
			form.MaximizeBox = true;

			Label title = new Label();
			title.Left = 12;
			title.Top = 12;
			title.Width = 1000;
			title.Height = 28;
			title.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
			title.Text = "真实医保处方编号：" + hiRxno + "    （只读验收，不关联销售单）";
			form.Controls.Add(title);

			TabControl tabs = new TabControl();
			tabs.Left = 12;
			tabs.Top = 48;
			tabs.Width = 1010;
			tabs.Height = 535;
			foreach (DataTable table in rxData.Tables)
			{
				TabPage page = new TabPage(table.TableName);
				DataGridView grid = new DataGridView();
				grid.Dock = DockStyle.Fill;
				grid.ReadOnly = true;
				grid.AllowUserToAddRows = false;
				grid.AllowUserToDeleteRows = false;
				grid.AllowUserToOrderColumns = true;
				grid.AutoGenerateColumns = true;
				grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
				grid.DataSource = table;
				page.Controls.Add(grid);
				tabs.TabPages.Add(page);
			}
			form.Controls.Add(tabs);

			Label warning = new Label();
			warning.Left = 14;
			warning.Top = 590;
			warning.Width = 820;
			warning.Height = 35;
			warning.ForeColor = Color.DarkRed;
			warning.Text = "只读验收：处方数据仅在当前窗口展示；不写入 GDS/业务数据库，不回填 POS 处方编号，不执行医保结算或处方核销。";
			form.Controls.Add(warning);

			Button close = new Button();
			close.Text = "关闭";
			close.Left = 925;
			close.Top = 590;
			close.Width = 90;
			close.Height = 30;
			close.DialogResult = DialogResult.OK;
			form.Controls.Add(close);
			form.AcceptButton = close;
			form.CancelButton = close;
			form.ShowDialog(this);
		}
	}

	private DataSet BuildGDSRxDataSet(DataSet rxData, string authRxno, string epcToken, DataRow person, string insuAdmdvs)
	{
		DataSet result = new DataSet();
		DataTable main = CreateRxTable("主数据", "医保处方授权编号,电子处方令牌,医保处方编号,定点医疗机构编号,定点医疗机构名称,开方时间,药品数量剂数,处方整剂用法编号,处方整剂用法名称,处方整剂频次编号,处方整剂频次名称,处方整剂剂量单位,处方整剂单次剂量数,处方整剂医嘱说明,处方有效天数,有效截止时间,复用多次使用标志,最大复用次数,已复用次数,使用最小间隔天数,处方原件,消息号ID,业务周期号");
		DataRow rxMain = main.NewRow();
		DataRow info = rxData.Tables["处方信息"].Rows[0];
		SetRxValue(rxMain, "医保处方授权编号", authRxno);
		SetRxValue(rxMain, "电子处方令牌", epcToken);
		SetRxValue(rxMain, "医保处方编号", GetRxValue(info, "医保处方编号"));
		SetRxValue(rxMain, "定点医疗机构编号", GetRxValue(info, "定点医疗机构编号"));
		SetRxValue(rxMain, "定点医疗机构名称", GetRxValue(info, "定点医疗机构名称"));
		SetRxValue(rxMain, "开方时间", GetRxValue(info, "开方时间"));
		SetRxValue(rxMain, "药品数量剂数", rxData.Tables["处方明细"].Rows.Count.ToString());
		SetRxValue(rxMain, "有效截止时间", GetRxValue(info, "有效截止时间"));
		SetRxValue(rxMain, "处方原件", GetRxValue(info, "处方原件"));
		SetRxValue(rxMain, "消息号ID", "");
		SetRxValue(rxMain, "业务周期号", "");
		main.Rows.Add(rxMain);
		result.Tables.Add(main);

		DataTable mz = CreateRxTable("门诊信息", "医保处方编号,就诊ID,医疗类别,住院门诊号,人员编号,患者姓名,年龄,患者身高,患者体重,性别,妊娠孕周,新生儿标志,新生儿日月龄,哺乳期标志,过敏史,参保地医保区划,人员证件类型,证件号码,险种类型,开方科室名称,开方科室编号,开方医师姓名,药师姓名,医疗机构药师审方时间,就诊时间,病种编码,病种名称,是否特殊病种,主诊断代码,主诊断名称,疾病病情描述,是否初诊,消息号ID,业务周期号");
		DataRow mzRow = mz.NewRow();
		DataRow otp = rxData.Tables["处方门诊"].Rows.Count > 0 ? rxData.Tables["处方门诊"].Rows[0] : null;
		SetRxValue(mzRow, "医保处方编号", GetRxValue(info, "医保处方编号"));
		SetRxValue(mzRow, "人员编号", GetRxValue(person, "人员编号"));
		SetRxValue(mzRow, "患者姓名", GetRxValue(person, "人员姓名"));
		SetRxValue(mzRow, "年龄", GetRxValue(person, "年龄"));
		SetRxValue(mzRow, "性别", GetRxValue(person, "性别"));
		SetRxValue(mzRow, "参保地医保区划", insuAdmdvs);
		SetRxValue(mzRow, "人员证件类型", GetRxValue(person, "人员证件类型"));
		SetRxValue(mzRow, "证件号码", GetRxValue(person, "证件号码"));
		if (otp != null)
		{
			SetRxValue(mzRow, "医疗类别", GetRxValue(otp, "医疗类别"));
			SetRxValue(mzRow, "患者姓名", string.IsNullOrEmpty(GetRxValue(otp, "姓名")) ? GetRxValue(person, "人员姓名") : GetRxValue(otp, "姓名"));
			SetRxValue(mzRow, "年龄", string.IsNullOrEmpty(GetRxValue(otp, "年龄")) ? GetRxValue(person, "年龄") : GetRxValue(otp, "年龄"));
			SetRxValue(mzRow, "性别", string.IsNullOrEmpty(GetRxValue(otp, "性别")) ? GetRxValue(person, "性别") : GetRxValue(otp, "性别"));
			SetRxValue(mzRow, "新生儿标志", GetRxValue(otp, "新生儿标志"));
			SetRxValue(mzRow, "新生儿日月龄", GetRxValue(otp, "新生儿日"));
			SetRxValue(mzRow, "哺乳期标志", GetRxValue(otp, "哺乳期标志"));
			SetRxValue(mzRow, "过敏史", GetRxValue(otp, "过敏史"));
			SetRxValue(mzRow, "病种编码", GetRxValue(otp, "病种编码"));
			SetRxValue(mzRow, "病种名称", GetRxValue(otp, "病种名称"));
			SetRxValue(mzRow, "主诊断代码", GetRxValue(otp, "主诊断代码"));
			SetRxValue(mzRow, "主诊断名称", GetRxValue(otp, "主诊断名称"));
			SetRxValue(mzRow, "疾病病情描述", GetRxValue(otp, "疾病病情描述"));
		}
		SetRxValue(mzRow, "开方科室名称", GetRxValue(info, "开方科室名称"));
		SetRxValue(mzRow, "消息号ID", "");
		SetRxValue(mzRow, "业务周期号", "");
		mz.Rows.Add(mzRow);
		result.Tables.Add(mz);

		DataTable zd = CreateRxTable("诊断信息", "医保处方编号,诊断类别,主诊断标志,诊断排序号,诊断代码,诊断名称,诊断科室,诊断医生编码,诊断医生姓名,诊断时间,消息号ID,业务周期号");
		result.Tables.Add(zd);

		DataTable mx = CreateRxTable("明细信息", "医保处方编号,医疗目录编码,定点医药机构目录编号,院内制剂标志,处方项目分类代码,处方项目分类名称,中药类别名称,中药类别代码,草药脚注,药物类型代码,药物类型,主要用药标志,加急标志,基本药物标志,是否进口药品,药品条形编码,药品商品名,通用名编码,药品通用名,化学名称,药品本位码,药品剂型,药品规格,生厂厂家,药品单价,药品数量,药品数量单位,药品总金额,用药途径代码,用药途径描述,用药开始时间,用药结束时间,用药天数,药品剂量单位,单次用量,单次剂量单位,使用频次编码,使用频次名称,用药总量,用药总量单位,病种编码,消息号ID,业务周期号");
		foreach (DataRow src in rxData.Tables["处方明细"].Rows)
		{
			DataRow dst = mx.NewRow();
			SetRxValue(dst, "医保处方编号", GetRxValue(info, "医保处方编号"));
			SetRxValue(dst, "医疗目录编码", GetRxValue(src, "医疗目录编码"));
			SetRxValue(dst, "定点医药机构目录编号", GetRxValue(src, "定点医药机构目录编号"));
			SetRxValue(dst, "院内制剂标志", GetRxValue(src, "医疗机构制剂标志"));
			SetRxValue(dst, "处方项目分类代码", GetRxValue(src, "处方项目分类代码"));
			SetRxValue(dst, "处方项目分类名称", GetRxValue(src, "处方项目分类名称"));
			SetRxValue(dst, "中药类别名称", GetRxValue(src, "中药类别名称"));
			SetRxValue(dst, "中药类别代码", GetRxValue(src, "中药类别代码"));
			SetRxValue(dst, "草药脚注", GetRxValue(src, "草药脚注"));
			SetRxValue(dst, "药物类型代码", GetRxValue(src, "药物类型代码"));
			SetRxValue(dst, "药物类型", GetRxValue(src, "药物类型"));
			SetRxValue(dst, "主要用药标志", GetRxValue(src, "主要用药标志"));
			SetRxValue(dst, "加急标志", GetRxValue(src, "加急标志"));
			SetRxValue(dst, "基本药物标志", GetRxValue(src, "基本药物标志"));
			SetRxValue(dst, "是否进口药品", GetRxValue(src, "是否进口药品"));
			SetRxValue(dst, "药品条形编码", GetRxValue(src, "药品条形编码"));
			SetRxValue(dst, "药品商品名", GetRxValue(src, "药品商品名"));
			SetRxValue(dst, "通用名编码", GetRxValue(src, "通用名编码"));
			SetRxValue(dst, "药品通用名", GetRxValue(src, "药品通用名"));
			SetRxValue(dst, "化学名称", GetRxValue(src, "化学名称"));
			SetRxValue(dst, "药品本位码", GetRxValue(src, "药品本位码"));
			SetRxValue(dst, "药品剂型", GetRxValue(src, "药品剂型"));
			SetRxValue(dst, "药品规格", GetRxValue(src, "药品规格"));
			SetRxValue(dst, "生厂厂家", GetRxValue(src, "生厂厂家"));
			SetRxValue(dst, "药品单价", GetRxValue(src, "药品单价"));
			SetRxValue(dst, "药品数量", GetRxValue(src, "药品发药数量"));
			SetRxValue(dst, "药品数量单位", GetRxValue(src, "药品数量单位"));
			SetRxValue(dst, "药品总金额", GetRxValue(src, "药品总金额"));
			SetRxValue(dst, "用药途径代码", GetRxValue(src, "用药途径代码"));
			SetRxValue(dst, "用药途径描述", GetRxValue(src, "用药途径描述"));
			SetRxValue(dst, "用药开始时间", GetRxValue(src, "用药开始时间"));
			SetRxValue(dst, "用药结束时间", GetRxValue(src, "用药结束时间"));
			SetRxValue(dst, "用药天数", GetRxValue(src, "用药天数"));
			SetRxValue(dst, "药品剂量单位", GetRxValue(src, "药品发药单位"));
			SetRxValue(dst, "单次用量", GetRxValue(src, "单次用量"));
			SetRxValue(dst, "单次剂量单位", GetRxValue(src, "单次剂量单位"));
			SetRxValue(dst, "使用频次编码", GetRxValue(src, "使用频次编码"));
			SetRxValue(dst, "使用频次名称", GetRxValue(src, "使用频次名称"));
			SetRxValue(dst, "用药总量", GetRxValue(src, "用药总量"));
			SetRxValue(dst, "用药总量单位", GetRxValue(src, "用药总量单位"));
			SetRxValue(dst, "病种编码", GetRxValue(otp, "病种编码"));
			SetRxValue(dst, "消息号ID", "");
			SetRxValue(dst, "业务周期号", "");
			mx.Rows.Add(dst);
		}
		result.Tables.Add(mx);
		return result;
	}

	private DataTable CreateRxTable(string tableName, string columnNames)
	{
		DataTable table = new DataTable(tableName);
		string[] columns = columnNames.Split(',');
		for (int i = 0; i < columns.Length; i++) table.Columns.Add(columns[i], typeof(string));
		return table;
	}

	private string GetRxValue(DataRow row, string columnName)
	{
		if (row == null || row.Table == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value) return "";
		return row[columnName].ToString();
	}

	private void SetRxValue(DataRow row, string columnName, string value)
	{
		if (row.Table.Columns.Contains(columnName)) row[columnName] = value == null ? "" : value;
	}

	private void Btn_处方查询_Click(object sender, EventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		if (!dbHelper.电子处方选择获取(dsReadCard.Tables["基本信息"].Rows[0]["人员姓名"].ToString()))
		{
			LogHelper.WriteLog("【frmCardInfo_职工】职工已有处方查询", ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统温馨提示");
			return;
		}
		DataSet dataSet = new DataSet();
		dataSet = (DataSet)dbHelper.ReturnHash["Data"];
		if (dataSet.Tables[0].Rows.Count > 1)
		{
			frmRX_AuditChecked_MX frmRX_AuditChecked_MX2 = new frmRX_AuditChecked_MX(dsReadCard.Tables["基本信息"].Rows[0]["人员姓名"].ToString(), dsReadCard.Tables["基本信息"].Rows[0]["证件号码"].ToString(), dataSet);
			if ((int)((Form)frmRX_AuditChecked_MX2).ShowDialog() != 1)
			{
				return;
			}
			((Control)txtRXNo).Text = frmRX_AuditChecked_MX2.RXParaList["医保处方编号"];
			ParaList["医保处方号"] = frmRX_AuditChecked_MX2.RXParaList["医保处方编号"];
			ParaList["处方审核业务流水号:"] = frmRX_AuditChecked_MX2.RXParaList["处方审核业务流水号"].ToString();
			ParaList["医保处方编号:"] = frmRX_AuditChecked_MX2.RXParaList["医保处方编号"];
			((ListControl)cmbMedType).SelectedValue = frmRX_AuditChecked_MX2.RXParaList["医疗类别"].ToString();
			病种编码 = frmRX_AuditChecked_MX2.RXParaList["病种编码"].ToString();
			病种名称 = frmRX_AuditChecked_MX2.RXParaList["病种名称"].ToString();
			主诊断代码 = frmRX_AuditChecked_MX2.RXParaList["主诊断代码"].ToString();
			主诊断名称 = frmRX_AuditChecked_MX2.RXParaList["主诊断名称"].ToString();
		}
		else
		{
			((Control)txtRXNo).Text = dataSet.Tables[0].Rows[0]["医保处方编号"].ToString();
			ParaList["处方审核业务流水号:"] = dataSet.Tables[0].Rows[0]["处方审核业务流水号"].ToString();
			ParaList["医保处方编号:"] = dataSet.Tables[0].Rows[0]["医保处方编号"].ToString();
			ParaList["医保处方号"] = dataSet.Tables[0].Rows[0]["医保处方编号"].ToString();
			((ListControl)cmbMedType).SelectedValue = dataSet.Tables[0].Rows[0]["医疗类别"].ToString();
			病种编码 = dataSet.Tables[0].Rows[0]["病种编码"].ToString();
			病种名称 = dataSet.Tables[0].Rows[0]["病种名称"].ToString();
			主诊断代码 = dataSet.Tables[0].Rows[0]["主诊断代码"].ToString();
			主诊断名称 = dataSet.Tables[0].Rows[0]["主诊断名称"].ToString();
		}
		ParaList["处方标志:"] = "1";
	}

	private void Btn_医生信息维护_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		深圳事前事中医生维护 深圳事前事中医生维护2 = new 深圳事前事中医生维护(dbHelper);
		((Form)深圳事前事中医生维护2).ShowDialog();
		if (深圳事前事中医生维护2.YSRecord.Tables[0].Rows.Count <= 0)
		{
			MessageBox.Show("请先维护医生信息再试");
		}
		else
		{
			BindComboBox(cmbMedDoctor_RX, 深圳事前事中医生维护2.YSRecord.Tables[0], "名称编码", "编码");
		}
	}

	private void Btn待遇享受检查2001_Click(object sender, EventArgs e)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		if (dsReadCard.Tables["参保信息"].Rows.Count <= 0)
		{
			MessageBox.Show("当前操作人员未有参加的险种信息，不享受相关待遇！", "系统提示");
			return;
		}
		frm人员待遇享受检查2001 frm人员待遇享受检查2002 = new frm人员待遇享受检查2001(objAccesser, objSystemProfile, objLogInfo, ClientYB);
		try
		{
			if (frm人员待遇享受检查2002.FormLoad())
			{
				frm人员待遇享受检查2002.PersonNo = dataRow["人员编号"].ToString();
				frm人员待遇享受检查2002.MedType = ((ListControl)cmbMedType).SelectedValue.ToString();
				frm人员待遇享受检查2002.PersonCBD = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
				((Form)frm人员待遇享受检查2002).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm人员待遇享受检查2002)?.Dispose();
		}
	}

	private void Btn就诊信息查询5201_Click(object sender, EventArgs e)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		frm就诊信息查询5201 frm就诊信息查询5202 = new frm就诊信息查询5201(objAccesser, objSystemProfile, objLogInfo, ClientYB);
		try
		{
			if (frm就诊信息查询5202.FormLoad())
			{
				frm就诊信息查询5202.PersonNo = dataRow["人员编号"].ToString();
				frm就诊信息查询5202.MedType = ((ListControl)cmbMedType).SelectedValue.ToString();
				frm就诊信息查询5202.PersonCBD = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
				((Form)frm就诊信息查询5202).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm就诊信息查询5202)?.Dispose();
		}
	}

	private void Btn慢特病用药记录查询5205_Click(object sender, EventArgs e)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		frm慢特病用药记录查询5205 frm慢特病用药记录查询5206 = new frm慢特病用药记录查询5205(objAccesser, objSystemProfile, objLogInfo, ClientYB);
		try
		{
			if (frm慢特病用药记录查询5206.FormLoad())
			{
				frm慢特病用药记录查询5206.PersonNo = dataRow["人员编号"].ToString();
				frm慢特病用药记录查询5206.PersonCBD = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
				((Form)frm慢特病用药记录查询5206).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm慢特病用药记录查询5206)?.Dispose();
		}
	}

	private void Btn累计信息查询5206_Click(object sender, EventArgs e)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		frm人员累计信息查询5206 frm人员累计信息查询5207 = new frm人员累计信息查询5206(objAccesser, objSystemProfile, objLogInfo, ClientYB);
		try
		{
			if (frm人员累计信息查询5207.FormLoad())
			{
				frm人员累计信息查询5207.PersonNo = dataRow["人员编号"].ToString();
				frm人员累计信息查询5207.PersonCBD = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
				((Form)frm人员累计信息查询5207).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm人员累计信息查询5207)?.Dispose();
		}
	}

	private void Btn慢特病备案查询5301_Click(object sender, EventArgs e)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		frm人员慢特病备案查询5301 frm人员慢特病备案查询5302 = new frm人员慢特病备案查询5301(objAccesser, objSystemProfile, objLogInfo, ClientYB);
		try
		{
			if (frm人员慢特病备案查询5302.FormLoad())
			{
				frm人员慢特病备案查询5302.PersonNo = dataRow["人员编号"].ToString();
				frm人员慢特病备案查询5302.PersonCBD = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
				((Form)frm人员慢特病备案查询5302).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm人员慢特病备案查询5302)?.Dispose();
		}
	}

	private void Btn人员定点信息查询5302_Click(object sender, EventArgs e)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		frm人员定点信息查询5302 frm人员定点信息查询5303 = new frm人员定点信息查询5302(objAccesser, objSystemProfile, objLogInfo, ClientYB);
		try
		{
			if (frm人员定点信息查询5303.FormLoad())
			{
				frm人员定点信息查询5303.PersonNo = dataRow["人员编号"].ToString();
				frm人员定点信息查询5303.PersonCBD = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
				((Form)frm人员定点信息查询5303).ShowDialog();
			}
		}
		finally
		{
			((IDisposable)frm人员定点信息查询5303)?.Dispose();
		}
	}

	private void btnReadCard_Click(object sender, EventArgs e)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_112a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1223: Unknown result type (might be due to invalid IL or missing references)
		//IL_1923: Unknown result type (might be due to invalid IL or missing references)
		//IL_124b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1273: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1313: Unknown result type (might be due to invalid IL or missing references)
		//IL_133b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1363: Unknown result type (might be due to invalid IL or missing references)
		//IL_139f: Unknown result type (might be due to invalid IL or missing references)
		string text = "读卡";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = objSystemProfile.ListKey["GDSSZPOSCardInfo"];
		string text6 = "";
		string text7 = "";
		string value = "";
		string text8 = "";
		string DataEWM = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		string text12 = "01";
		string 证件号码 = "";
		string text13 = "";
		string text14 = "";
		string text15 = "";
		string text16 = "";
		string text17 = "";
		text8 = ((ListControl)cmbReaderType).SelectedValue.ToString();
		((Control)btnConfirm).Enabled = false;
		((Control)btn待遇享受检查2001).Enabled = false;
		((Control)btn就诊信息查询5201).Enabled = false;
		((Control)btn慢特病用药记录查询5205).Enabled = false;
		((Control)btn累计信息查询5206).Enabled = false;
		((Control)btn慢特病备案查询5301).Enabled = false;
		((Control)btn人员定点信息查询5302).Enabled = false;
		((Control)btnRXQuery).Enabled = false;
		switch (text8)
		{
		case "03":
		{
			text9 = "";
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			if (objSystemProfile.ListKey["ProCode"] == "4401")
			{
				if (!ReadICAPI.ReadICGZ(objSystemProfile.ListKey["GDSSZReadICWebURL"], objSystemProfile.ListKey["GDSSZReadICAreaCode"], dictionary3))
				{
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
					return;
				}
			}
			else if (objSystemProfile.ListKey["ProCode"] == "4412" || objSystemProfile.ListKey["ProCode"] == "4407")
			{
				if (!ReadICAPI.ReadICZQ(objSystemProfile.ListKey["GDSSZReadICWebURL"], objSystemProfile.ListKey["GDSSZReadICAreaCode"], dictionary3))
				{
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
					return;
				}
			}
			else if (objSystemProfile.ListKey["ProCode"] == "4404" || objSystemProfile.ListKey["ProCode"] == "4408A")
			{
				if (!POSTransAPI_4404.IC_GetCanBaoBas("03", objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKey"] + DateTime.Now.ToString("yyyyMMddHHmmss"), "02121", "01", "青岛雨诺", "01", "内科", "", "", "", "", "", dictionary3))
				{
					MessageBox.Show(POSTransAPI_4404.ErrMsg, "系统提示");
					return;
				}
				ParaList["社保卡识别码:"] = dictionary3["卡识别码"];
				ParaList["社保卡号:"] = dictionary3["卡号"];
				ParaList["社保卡版本号:"] = dictionary3["卡版本号"];
			}
			else if (!ReadICAPI.ReadIC(objSystemProfile.ListKey["GDSSZReadICWebURL"], objSystemProfile.ListKey["GDSSZReadICAreaCode"], dictionary3))
			{
				MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
				return;
			}
			text10 = "1";
			text8 = "03";
			DataEWM = dictionary3["社会保障号码"];
			if (objSystemProfile.ListKey["ProCode"] == "4412")
			{
				证件号码 = dictionary3["社会保障号码"];
			}
			text13 = dictionary3["姓名"];
			text9 = dictionary3["卡识别码"];
			text11 = dictionary3["卡号"];
			// CFYYJG111 requires the serial/number returned by the social-security-card reader.
			// Keep it separately; 就诊凭证编号 remains unchanged for the existing 1101/POS flow.
			ParaList["社保卡号:"] = text11;
			text14 = dictionary3["行政区划代码"];
			if (text14 != "")
			{
				if (text14.Substring(0, 4) != "4401" && objSystemProfile.ListKey["ProCode"] == "4401")
				{
					证件号码 = dictionary3["社会保障号码"];
				}
			}
			else
			{
				text14 = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			}
			text15 = dictionary3["输出参数"];
			text16 = dictionary3["签名信息"];
			break;
		}
		case "02":
		{
			if (身份证读卡标识 == "0")
			{
				if (objSystemProfile.ListKey["GDSSZ-IsInputIdCardNo"] == "1")
				{
					frm身份证输入2 frm身份证输入3 = new frm身份证输入2(objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"]);
					try
					{
						((Form)frm身份证输入3).ShowDialog();
						DataEWM = frm身份证输入3.身份证;
						text13 = frm身份证输入3.姓名;
						text14 = ((!(frm身份证输入3.参保地.ToString() == "")) ? frm身份证输入3.参保地 : frm身份证输入3.身份证.Substring(0, 6));
					}
					finally
					{
						((IDisposable)frm身份证输入3)?.Dispose();
					}
					break;
				}
				MessageBox.Show("当前地区禁止使用身份证输入 参数值：GDSSZ-IsInputIdCardNo");
				return;
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			if (objSystemProfile.ListKey["ProCode"] == "4412")
			{
				if (!ReadICAPI.ReadSFZZQ(dictionary2))
				{
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
					return;
				}
				LogHelper.WriteLog("身份证信息", AccesserHelperUtils.ConvertDictionaryToString(dictionary2));
			}
			else if (objSystemProfile.ListKey["ProCode"] == "4404" || objSystemProfile.ListKey["ProCode"] == "4408A")
			{
				if (!POSTransAPI_4404.IC_GetCanBaoBas("02", objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKey"] + DateTime.Now.ToString("yyyyMMddHHmmss"), "02121", "01", "青岛雨诺", "01", "内科", "", "", "", "", "", dictionary2))
				{
					MessageBox.Show(POSTransAPI_4404.ErrMsg, "系统提示");
					return;
				}
			}
			else
			{
				if (!ReadICAPI.Init(objSystemProfile.ListKey["GDSSZReadICWebURL"], objSystemProfile.ListKey["GDSSZReadICAreaCode"]))
				{
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
					return;
				}
				if (!ReadICAPI.ReadSFZ(dictionary2))
				{
					MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
					return;
				}
				LogHelper.WriteLog("身份证信息", AccesserHelperUtils.ConvertDictionaryToString(dictionary2));
			}
			DataEWM = dictionary2["公民身份号码"];
			text13 = dictionary2["姓名"];
			text15 = dictionary2["输出参数"];
			text16 = dictionary2["签名信息"];
			break;
		}
		case "01":
			if (终端读卡标识 == "0")
			{
				if (objSystemProfile.ListKey["ProCode"] == "4412")
				{
					string DSignInfo = "";
					if (!ReadICAPI.GetQRBaseZQ(ref DataEWM, ref DSignInfo))
					{
						MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
						return;
					}
				}
				else if (objSystemProfile.ListKey["ProCode"] == "4404" || objSystemProfile.ListKey["ProCode"] == "4408A")
				{
					string 医保电子凭证二维码 = "";
					if (objSystemProfile.ListKey["ProCode"] == "4408A")
					{
						Get_qrCode get_qrCode = new Get_qrCode();
						((Form)get_qrCode).ShowDialog();
						医保电子凭证二维码 = get_qrCode.qr_Code;
					}
					Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
					if (!POSTransAPI_4404.IC_GetCanBaoBas("01", objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKey"] + DateTime.Now.ToString("yyyyMMddHHmmss"), "02121", "01", "青岛雨诺", "01", "内科", "", "", "", 医保电子凭证二维码, "", dictionary4))
					{
						MessageBox.Show(POSTransAPI_4404.ErrMsg, "系统提示");
						return;
					}
					DataEWM = dictionary4["令牌"];
					证件号码 = dictionary4["身份证号"];
					text13 = dictionary4["姓名"];
					text14 = dictionary4["行政区划代码"];
					text17 = dictionary4["医保电子凭证二维码"];
					ParaList["医保电子凭证二维码:"] = text17;
				}
				else
				{
					if (!ReadICAPI.GetQRBase(objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"], objSystemProfile.ListKey["GDSSZ-DZPZWebURL"], ReaderList))
					{
						MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
						return;
					}
					DataEWM = ReaderList["令牌"];
					证件号码 = ReaderList["身份证号"];
					text13 = ReaderList["姓名"];
					text14 = ReaderList["行政区划代码"];
				}
			}
			else if (objSystemProfile.ListKey["ProCode"] == "4404" || objSystemProfile.ListKey["ProCode"] == "4408A")
			{
				Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
				if (!POSTransAPI_4404.IC_GetCanBaoBas("04", objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKey"] + DateTime.Now.ToString("yyyyMMddHHmmss"), "02121", "01", "青岛雨诺", "01", "内科", "", "", "", "", "", dictionary5))
				{
					MessageBox.Show(POSTransAPI_4404.ErrMsg, "系统提示");
					return;
				}
				DataEWM = dictionary5["令牌"];
				证件号码 = dictionary5["身份证号"];
				text13 = dictionary5["姓名"];
				text14 = dictionary5["行政区划代码"];
			}
			else
			{
				ecCode.Load(objSystemProfile.ListKey["GDSSZ-DZPZWebURL"], objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
				string text18 = 终端读卡标识;
				string text19 = text18;
				if (text19 == "终端人脸识别" && !ecCode.Ec_Auth(Check_EcPWD: false, ReaderList))
				{
					LogHelper.WriteLog(text, ecCode.ErrorMsg);
					MessageBox.Show(ecCode.ErrorMsg, "系统提示");
					return;
				}
				DataEWM = ReaderList["令牌"];
				text9 = "";
				text12 = ReaderList["证件类型"];
				证件号码 = ReaderList["参保人身份证"];
				text13 = ReaderList["参保人姓名"];
				text14 = ReaderList["参保地区编码"];
			}
			break;
		case "99":
		{
			text9 = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (!ReadICAPI.ReadIC(objSystemProfile.ListKey["GDSSZReadICWebURL"], objSystemProfile.ListKey["GDSSZReadICAreaCode"], dictionary))
			{
				MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
				return;
			}
			text8 = "99";
			DataEWM = dictionary["社会保障号码"];
			证件号码 = dictionary["社会保障号码"];
			text13 = "";
			text12 = "";
			break;
		}
		}
		text12 = ((ListControl)cmbPsnCearType).SelectedValue.ToString();
		switch (text12)
		{
		default:
			if (!(text12 == "13"))
			{
				break;
			}
			goto case "07";
		case "07":
		case "08":
		case "11":
		case "12":
			if (text8 == "03")
			{
				DataEWM = text11;
			}
			break;
		}
		ClientYB.Set_insuplc_admdvs(objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], text14, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
		string RetValue = "";
		if (!ClientYB.人员信息获取_1101("0", text8, DataEWM, text9, ((ListControl)cmbMedRoom).SelectedValue.ToString(), ((Control)cmbMedRoom).Text.ToString(), text12, 证件号码, text13, text15, text16, ref RetValue))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		LogHelper.WriteLog(text, "处理开始");
		dsReadCard = ClientYB.dsReturn.Copy();
		if (objSystemProfile.ListKey["GDSSZ-IsCheckPwd"] == "1")
		{
			if (dsReadCard.Tables["参保信息"].Rows.Count <= 0)
			{
				MessageBox.Show("当前顾客没有参加的险种！", "系统提示");
				return;
			}
			text14 = dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString();
			ClientYB.Set_insuplc_admdvs(text14);
			ParaList["人员姓名:"] = text13;
			ParaList["输出信息:"] = text15;
			ParaList["签名信息:"] = text16;
			ParaList["参保地医保区划:"] = text14;
			ParaList["就医地医保区划:"] = objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"];
			if (text10 == "1" && objSystemProfile.ListKey["ProCode"] == "4403")
			{
				CheckPwd checkPwd = new CheckPwd();
				try
				{
					((Form)checkPwd).ShowDialog();
					text7 = checkPwd.SbkPwd;
					if (!ClientYB.社保卡密码校验_90991(objSystemProfile.ListKey["GDSSZAppKey"], dsReadCard.Tables["基本信息"].Rows[0]["人员编号"].ToString(), text7, text11))
					{
						MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
						return;
					}
					sbkReadCard = ClientYB.dsReturn.Copy();
					string text20 = sbkReadCard.Tables["基本信息"].Rows[0]["校验结果"].ToString();
					string text21 = sbkReadCard.Tables["基本信息"].Rows[0]["社保卡状态"].ToString();
					string text22 = sbkReadCard.Tables["基本信息"].Rows[0]["社保卡号校验结果"].ToString();
					switch (text21)
					{
					case "00":
						MessageBox.Show("社保卡未激活", "系统提示");
						return;
					case "20":
						MessageBox.Show("社保卡已窗口挂失", "系统提示");
						return;
					case "218":
						MessageBox.Show("社保卡已电话挂失", "系统提示");
						return;
					case "21":
						MessageBox.Show("社保卡已单位网上申报挂失", "系统提示");
						return;
					case "23":
						MessageBox.Show("社保卡已保健办挂失", "系统提示");
						return;
					case "24":
						MessageBox.Show("社保卡已个人网上挂失", "系统提示");
						return;
					case "25":
						MessageBox.Show("社保卡已网上服务大厅挂失 ", "系统提示");
						return;
					case "30":
						MessageBox.Show("社保卡已注销", "系统提示");
						return;
					case "40":
						MessageBox.Show("社保卡已回收", "系统提示");
						return;
					case "99":
						MessageBox.Show("社保卡制卡中（无效卡）", "系统提示");
						return;
					default:
						if (text20 == "0")
						{
						}
						if (text22 == "0")
						{
							MessageBox.Show("当前使用的社会保障卡已失效", "系统提示");
							return;
						}
						break;
					}
				}
				finally
				{
					((IDisposable)checkPwd)?.Dispose();
				}
			}
		}
		ParaList["人员编号:"] = dsReadCard.Tables["基本信息"].Rows[0]["人员编号"].ToString();
		ParaList["身份证号码:"] = dsReadCard.Tables["基本信息"].Rows[0]["证件号码"].ToString();
		ParaList["就诊凭证类型:"] = ((ListControl)cmbReaderType).SelectedValue.ToString();
		ParaList["就诊凭证编号:"] = DataEWM;
		ParaList["卡识别码:"] = text9;
		ParaList["就诊凭证类型名称:"] = ((Control)cmbReaderType).Text.ToString();
		ParaList["电子凭证:"] = value;
		ParaList["人员姓名:"] = dsReadCard.Tables["基本信息"].Rows[0]["人员姓名"].ToString();
		ParaList["人员性别:"] = dsReadCard.Tables["基本信息"].Rows[0]["性别"].ToString();
		ParaList["人员年龄:"] = dsReadCard.Tables["基本信息"].Rows[0]["年龄"].ToString();
		ParaList["出生日期:"] = dsReadCard.Tables["基本信息"].Rows[0]["出生日期"].ToString();
		ParaList["输出信息:"] = text15;
		ParaList["签名信息:"] = text16;
		if (终端读卡标识 == "0")
		{
			ParaList["终端读卡标识:"] = "0";
			ParaList["定点医疗机构本次业务流水号:"] = "";
		}
		else if (objSystemProfile.ListKey["ProCode"] == "4404" || objSystemProfile.ListKey["ProCode"] == "4408A")
		{
			ParaList["终端读卡标识:"] = "0";
			ParaList["定点医疗机构本次业务流水号:"] = "";
		}
		else
		{
			ParaList["终端读卡标识:"] = 终端读卡标识;
			ParaList["定点医疗机构本次业务流水号:"] = ReaderList["定点医药机构本次业务流水号AUTHOUT"];
		}
		if (dsReadCard == null || dsReadCard.Tables.Count <= 0)
		{
			ErrorMsg = text + "获取个人信息返回数据为NULL值";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, "Error");
			return;
		}
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		AccesserHelperUtils.CreateRowInfo("读卡合成信息", dsReadCard.Tables["基本信息"], ref text3, ref text4);
		LogHelper.WriteLog(text, "ICInfo:" + text3);
		LogHelper.WriteLog(text, "ICInfoText:" + text4);
		CardInfoHelper.MedCode = "YBKGDSSZ";
		CardInfoHelper.MedName = "基线版医保";
		LogHelper.WriteLog(text, "开始合并卡信息" + text5);
		text2 = "";
		CardInfo = CardInfoHelper.GetCardInfo(objSystemProfile.AppOrgID, text5, objSystemProfile.ListKey["GDSSZPOSCardInfo"], ref POSLeftInfo, objSystemProfile.ListKey["GDSSZCardInfoDisplay"], ref text2, dsReadCard.Tables["基本信息"]);
		if (((ListControl)cmbMedType).SelectedValue.ToString() != "41" && ((ListControl)cmbMedType).SelectedValue.ToString() != "11" && ((ListControl)cmbMedType).SelectedValue.ToString() != "110104")
		{
			ClientYB.Set_insuplc_admdvs(dsReadCard.Tables["参保信息"].Rows[0]["参保地医保区划"].ToString());
			if (!ClientYB.慢特病备案查询_5301(dataRow["人员编号"].ToString()))
			{
				MessageBox.Show("当前选择医疗类别：" + ((Control)cmbMedType).Text + " 获取顾客备案病种失败：" + ClientYB.ErrorMsg, "系统提示");
				return;
			}
			dtJB = DataTableUtils.CreateDT("病种信息", "DisplayMember,ValueMember,主诊断代码,主诊断名称,疾病病情描述");
			DataSet dataSet = ClientYB.dsReturn.Copy();
			DataRow dataRow2 = null;
			if (dataSet.Tables.Count > 0)
			{
				for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
				{
					if (!string.IsNullOrEmpty(dataSet.Tables[0].Rows[i]["结束日期"].ToString()) && Convert.ToDateTime(dataSet.Tables[0].Rows[i]["结束日期"].ToString()).Year >= DateTime.Now.Year && (Convert.ToDateTime(dataSet.Tables[0].Rows[i]["结束日期"].ToString()).Month >= DateTime.Now.Month || (Convert.ToDateTime(dataSet.Tables[0].Rows[i]["结束日期"].ToString()).Year > DateTime.Now.Year && Convert.ToDateTime(dataSet.Tables[0].Rows[i]["结束日期"].ToString()).Month < DateTime.Now.Month)))
					{
						dataRow2 = dtJB.NewRow();
						dataRow2["DisplayMember"] = dataSet.Tables[0].Rows[i]["门慢门特病种名称"];
						dataRow2["ValueMember"] = dataSet.Tables[0].Rows[i]["门慢门特病种目录代码"];
						dtJB.Rows.Add(dataRow2);
					}
				}
			}
			if (dtJB.Rows.Count > 0)
			{
				cmbSpecName.DataSource = dtJB;
				((ListControl)cmbSpecName).DisplayMember = "DisplayMember";
				((ListControl)cmbSpecName).ValueMember = "ValueMember";
				((ListControl)cmbSpecName).SelectedIndex = 0;
			}
			else
			{
				MessageBox.Show("当前选择医疗类别：" + ((Control)cmbMedType).Text + " 顾客备案病种都不在有效期内", "系统提示");
			}
		}
		string text23 = "";
		string text24 = "";
		text23 = "人员证件类型,性别,民族";
		text24 = "psn_cert_type,gend,naty".ToString().ToUpper();
		DataTable dataTable = DictionaryUtils.ZYDictionary(dsReadCard.Tables["基本信息"], text23, text24, DicData);
		XB = dataTable.Rows[0]["性别"].ToString();
		POSLeftInfo = "";
		CardInfoHelper.GetCardInfo(objSystemProfile.AppOrgID, text5, objSystemProfile.ListKey["GDSSZPOSCardInfo"], ref POSLeftInfo, objSystemProfile.ListKey["GDSSZCardInfoDisplay"], ref text2, dataTable);
		((Control)txtCardInfo).Text = text2;
		((Control)txtCardInfo).Visible = true;
		text23 = "险种类型,人员类别,人员参保状态,公务员标志";
		text24 = "insutype,psn_type,psn_insu_stas,cvlserv_flag".ToString().ToUpper();
		DataTable table = DictionaryUtils.ZYDictionary(dsReadCard.Tables["参保信息"], text23, text24, DicData);
		DataSet dataSet2 = new DataSet();
		dataSet2.Tables.Add(table);
		((CollectionBase)(object)((ColumnView)GridCB.advGridView).Columns).Clear();
		GridCB.BoundToDataSet(dataSet2, dataSet2.Tables[0].TableName);
		GridCB.advGridView.BestFitColumns();
		((Control)GridCB).Visible = true;
		if (dsReadCard.Tables.Contains("身份信息"))
		{
			text23 = "人员身份类别,人员类别等级";
			text24 = "psn_idet_type,psn_type_lv".ToString().ToUpper();
			DataTable table2 = DictionaryUtils.ZYDictionary(dsReadCard.Tables["身份信息"], text23, text24, DicData);
			DataSet dataSet3 = new DataSet();
			dataSet3.Tables.Add(table2);
			((CollectionBase)(object)((ColumnView)GridSF.advGridView).Columns).Clear();
			GridSF.BoundToDataSet(dataSet3, dataSet3.Tables[0].TableName);
			GridSF.advGridView.BestFitColumns();
			((Control)GridSF).Visible = true;
		}
		if (!dbHelper.ReadCard_Save(ParaList, dsReadCard))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		dtInsureType.Rows.Clear();
		StringBuilder stringBuilder = new StringBuilder();
		DataTable dataTable2 = dsReadCard.Tables["参保信息"];
		ArrayList arrayList = new ArrayList();
		string selectedText = "";
		foreach (DataRow row in dataTable2.Rows)
		{
			string text25 = "正常参保";
			if (row["暂停参保日期"].ToString() != "")
			{
				text25 = "停止参保";
			}
			string text26 = row["单位名称"].ToString();
			if (row["单位名称"].ToString() == "")
			{
				text26 = "无单位";
			}
			switch (row["险种类型"].ToString())
			{
			case "310":
				if (text25 == "正常参保")
				{
					selectedText = "职工基本医疗保险|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString();
				}
				arrayList.Add(new DictionaryEntry("职工基本医疗保险|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("职工基本医疗保险:" + row["余额"].ToString());
				break;
			case "320":
				arrayList.Add(new DictionaryEntry("公务员医疗补助|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("公务员医疗补助:" + row["余额"].ToString());
				break;
			case "330":
				arrayList.Add(new DictionaryEntry("大额医疗费用补助|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("大额医疗费用补助:" + row["余额"].ToString());
				break;
			case "340":
				arrayList.Add(new DictionaryEntry("离休人员医疗保障|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("离休人员医疗保障:" + row["余额"].ToString());
				break;
			case "390":
				arrayList.Add(new DictionaryEntry("居民基本医疗保险|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("城乡居民基本医疗保险:" + row["余额"].ToString());
				break;
			case "392":
				arrayList.Add(new DictionaryEntry("居民大病医疗保险|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("城乡居民大病医疗保险:" + row["余额"].ToString());
				break;
			case "510":
				arrayList.Add(new DictionaryEntry("生育保险|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("生育保险:" + row["余额"].ToString());
				break;
			default:
				arrayList.Add(new DictionaryEntry("未知险种|" + row["参保地医保区划"].ToString() + "|" + text26 + "|" + text25 + "|" + row["余额"].ToString(), row["险种类型"].ToString()));
				stringBuilder.AppendLine("未知险种:" + row["余额"].ToString());
				break;
			}
		}
		cmbInsureType.DataSource = arrayList;
		((ListControl)cmbInsureType).DisplayMember = "Key";
		((ListControl)cmbInsureType).ValueMember = "Value";
		cmbInsureType.SelectedText = selectedText;
		((ListControl)cmbInsureType).SelectedValue = "310";
		((Control)txtCardInfo).Text = ((Control)txtCardInfo).Text + stringBuilder;
		((Control)btnConfirm).Enabled = true;
		((Control)btn待遇享受检查2001).Enabled = true;
		((Control)btn就诊信息查询5201).Enabled = true;
		((Control)btn慢特病用药记录查询5205).Enabled = true;
		((Control)btn累计信息查询5206).Enabled = true;
		((Control)btn慢特病备案查询5301).Enabled = true;
		((Control)btn人员定点信息查询5302).Enabled = true;
		((Control)btnRXQuery).Enabled = true;
		LogHelper.WriteLog("CardInfo", CardInfo);
		LogHelper.WriteLog(text, "处理结束");
		((Control)btn_处方查询).Enabled = true;
		// 任何方式只要成功完成医保读卡并进入此处，均允许点击电子处方按钮。
		// 具体接口是否支持该凭证类型，在按钮事件中按接口规范校验，不能伪造社保卡流水号。
		((Control)btn_电子处方查询).Enabled = dsReadCard != null
			&& dsReadCard.Tables.Contains("基本信息")
			&& dsReadCard.Tables["基本信息"].Rows.Count > 0;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
		((Form)this).Close();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Invalid comparison between Unknown and I4
		if (dsReadCard == null || dsReadCard.Tables.Count <= 0 || !dsReadCard.Tables.Contains("基本信息") || dsReadCard.Tables["基本信息"].Rows.Count <= 0)
		{
			MessageBox.Show("请先进行医保读卡！", "系统提示");
			return;
		}
		if (((ListControl)cmbMedType).SelectedIndex < 0)
		{
			MessageBox.Show("医疗类别未设置，不允许医保划卡！", "温馨提示");
			return;
		}
		if (((ListControl)cmbInsureType).SelectedIndex < 0)
		{
			MessageBox.Show("310险种未找到，请手动选择险种！", "温馨提示");
			return;
		}
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		LogHelper.WriteLog("【确定】-开始", CardInfo);
		CardInfo = CardInfo.Replace("[医疗类别]", ((ListControl)cmbMedType).SelectedValue.ToString());
		if (((ListControl)cmbMedRoom).SelectedIndex < 0)
		{
			MessageBox.Show("执行科室未设置，不允许医保划卡！", "温馨提示");
			return;
		}
		CardInfo = CardInfo.Replace("[科室]", ((ListControl)cmbMedRoom).SelectedValue.ToString());
		if (((ListControl)cmbMedDoctor).SelectedIndex < 0)
		{
			MessageBox.Show("医生未设置，不允许医保划卡！", "温馨提示");
			return;
		}
		CardInfo = CardInfo.Replace("[医生]", ((ListControl)cmbMedDoctor).SelectedValue.ToString());
		CardInfo = CardInfo.Replace("[账户支付标志]", AccountPay);
		CardInfo = CardInfo.Replace("[映射流水号]", regCode);
		string text = ((Control)cmbInsureType).Text.ToString().Trim();
		text = text.Split(new char[1] { '|' })[0];
		CardInfo = CardInfo.Replace("[险种标志]", text);
		if (SpecName.ToString().ToString() == "")
		{
			CardInfo = CardInfo.Replace("[慢性病]", " # ");
		}
		else
		{
			CardInfo = CardInfo.Replace("[慢性病]", SpecName + "#" + ((Control)cmbSpecName).Text.ToString());
		}
		CardInfo = CardInfo.Replace("[处方号]", MedNo);
		CardInfo = CardInfo.Replace("[附加信息]", AuxInfo);
		string text2 = "";
		if (cmbMedDoctor.SelectedItem != null)
		{
			if (cmbMedDoctor.SelectedItem is DataRowView dataRowView)
			{
				text2 = dataRowView["DisplayMember"].ToString();
			}
			ParaList["医师代码:"] = ((ListControl)cmbMedDoctor).SelectedValue.ToString().Trim();
			ParaList["医师名称:"] = text2.Split(new char[1] { ',' })[0];
		}
		ParaList["科室代码:"] = ((ListControl)cmbMedRoom).SelectedValue.ToString().Trim();
		ParaList["科室名称:"] = ((Control)cmbMedRoom).Text.ToString().Trim();
		ParaList["顾客联系电话:"] = ((Control)txtPhoneNo).Text.ToString().Trim();
		ParaList["处方日期:"] = txtRXDate.Value.ToString("yyyy-MM-dd");
		ParaList["病情诊断:"] = ((Control)txtDisNotes).Text.ToString().Trim();
		ParaList["家庭住址:"] = ((Control)txtAddress).Text.ToString().Trim();
		ParaList["险种类型:"] = ((ListControl)cmbInsureType).SelectedValue.ToString();
		ParaList["定点医疗机构处方编号:"] = ((Control)txtCFDH).Text.ToString().Trim();
		ParaList["诊断类别:"] = ((ListControl)cmbSpecName).SelectedValue.ToString();
		ParaList["诊断类别名称:"] = ((ListControl)cmbSpecName).SelectedValue.ToString();
		ParaList["病种编码:"] = ((ListControl)cmbSpecName).SelectedValue.ToString();
		ParaList["诊断代码:"] = ((ListControl)cmbSpecName).SelectedValue.ToString();
		if (cmbMedDoctor_RX.SelectedItem == null)
		{
			ParaList["医生名称:"] = "";
			ParaList["医生编码:"] = "";
		}
		else
		{
			ParaList["医生名称:"] = ((Control)cmbMedDoctor_RX).Text.Split(new char[1] { '|' })[1].ToString();
			ParaList["医生编码:"] = ((ListControl)cmbMedDoctor_RX).SelectedValue.ToString();
		}
		if (((ListControl)cmbSpecName).SelectedValue.ToString().Trim() == "")
		{
			ParaList["病种名称:"] = "";
			ParaList["诊断名称:"] = "";
		}
		else
		{
			ParaList["病种名称:"] = ((Control)cmbSpecName).Text.ToString();
			ParaList["诊断名称:"] = ((Control)cmbSpecName).Text.ToString();
			if (CheckRXFlag)
			{
				string text3 = ((ListControl)cmbSpecName).SelectedValue.ToString();
				DataRow[] array = dtJB.Select("ValueMember='" + text3 + "'", "");
				if (array.Length != 0)
				{
					ParaList["诊断代码:"] = array[0]["主诊断代码"].ToString();
					ParaList["诊断名称:"] = array[0]["主诊断名称"].ToString();
				}
			}
		}
		if (chkAcctPayFlag.Checked)
		{
			ParaList["个人账户使用标志:"] = "1";
		}
		else
		{
			ParaList["个人账户使用标志:"] = "0";
		}
		DataRow[] array2 = dsReadCard.Tables["参保信息"].Select("险种类型='" + ((ListControl)cmbInsureType).SelectedValue.ToString() + "'", "");
		string[] array3 = ((Control)cmbInsureType).Text.ToString().Split(new char[1] { '|' });
		ParaList["参保地医保区划:"] = array3[1].ToString();
		LogHelper.WriteLog("参保地拆分后数据", ParaList["参保地医保区划:"]);
		ParaList["医疗类别代码:"] = ((ListControl)cmbMedType).SelectedValue.ToString().Trim();
		ParaList["医疗类别名称:"] = ((Control)cmbMedType).Text.ToString().Trim();
		if (ParaList["处方标志:"] == "1")
		{
			if (objSystemProfile.ListKey["ProCode"] == "4401")
			{
				if (ParaList["参保地医保区划:"].ToString().Substring(0, 4) == "4403")
				{
					if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "110104")
					{
						ParaList["医疗类别代码:"] = "118801";
					}
					else if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "140104")
					{
						ParaList["医疗类别代码:"] = "148801";
					}
				}
				else if (ParaList["参保地医保区划:"].ToString().Substring(0, 4) != "4401")
				{
					if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "110104")
					{
						ParaList["医疗类别代码:"] = "11";
					}
					else if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "140104")
					{
						ParaList["医疗类别代码:"] = "14";
					}
				}
			}
			else if (objSystemProfile.ListKey["ProCode"] == "4403" && ParaList["参保地医保区划:"].ToString().Substring(0, 4) != "4403")
			{
				if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "118801")
				{
					ParaList["医疗类别代码:"] = "11";
				}
				else if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "148801")
				{
					ParaList["医疗类别代码:"] = "14";
				}
			}
		}
		if (decimal.Parse(array2[0]["余额"].ToString()) == 0m)
		{
			string text4 = "当前顾客选择刷卡： 险种：" + ((Control)cmbInsureType).Text + " 余额：" + array2[0]["余额"].ToString() + " 确认要继续吗？";
			if ((int)MessageBox.Show(text4, "系统预警提示", (MessageBoxButtons)4, (MessageBoxIcon)16) == 7)
			{
				return;
			}
		}
		POSLeftInfo = POSLeftInfo + " " + XB + " " + ((Control)cmbInsureType).Text + " 余额：" + array2[0]["余额"].ToString();
		if (ParaList["医保处方编号:"] != "")
		{
			if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "110104")
			{
				ParaList["病种编码:"] = "110104";
				ParaList["病种名称:"] = 病种名称;
			}
			else if (((ListControl)cmbMedType).SelectedValue.ToString().Trim() == "11")
			{
				ParaList["病种编码:"] = "110";
				ParaList["病种名称:"] = "普通门诊";
			}
			else if (病种编码 != "")
			{
				ParaList["病种编码:"] = 病种编码;
				ParaList["病种名称:"] = 病种名称;
			}
			else
			{
				ParaList["病种编码:"] = 主诊断代码;
				ParaList["病种名称:"] = 主诊断名称;
			}
			ParaList["诊断代码:"] = 主诊断代码;
			ParaList["诊断名称:"] = 主诊断名称;
		}
		LogHelper.WriteLog("【确定】-结束", CardInfo);
		((Form)this).Close();
		((Form)this).DialogResult = (DialogResult)1;
	}

	private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
	{
	}

	private void frmCardInfo_Load(object sender, EventArgs e)
	{
	}

	private void tabReadIC_Click(object sender, EventArgs e)
	{
	}

	private void button1_Click_1(object sender, EventArgs e)
	{
	}

	private void Btn_补单退费_Click(object sender, EventArgs e)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		string text = "读卡";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = objSystemProfile.ListKey["GDSSZPOSCardInfo"];
		string text6 = "";
		string text7 = "";
		string value = "";
		string text8 = "";
		string value2 = "";
		string value3 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "01";
		string text12 = "";
		string text13 = "";
		text8 = ((ListControl)cmbReaderType).SelectedValue.ToString();
		((Control)btnConfirm).Enabled = false;
		((Control)btn待遇享受检查2001).Enabled = false;
		((Control)btn就诊信息查询5201).Enabled = false;
		((Control)btn慢特病用药记录查询5205).Enabled = false;
		((Control)btn累计信息查询5206).Enabled = false;
		((Control)btn慢特病备案查询5301).Enabled = false;
		((Control)btn人员定点信息查询5302).Enabled = false;
		((Control)btnRXQuery).Enabled = false;
		if (!ClientYB.人员信息获取_1101_默认入参("{\"output\":{\"idetinfo\":[],\"baseinfo\":{\"certno\":\"362329198699999999\",\"psn_no\":\"44030000000621099999\",\"gend\":\"1\",\"exp_content\":null,\"brdy\":\"1999-11-12\",\"naty\":\"01\",\"psn_cert_type\":\"01\",\"psn_name\":\"补单数据退费\",\"age\":99},\"insuinfo\":[{\"insuplc_admdvs\":\"441599\",\"psn_insu_date\":\"2009-06-01\",\"cvlserv_flag\":\"0\",\"balc\":99999,\"emp_name\":\"默认单位\",\"psn_type\":\"1101\",\"psn_insu_stas\":\"1\",\"insutype\":\"310\",\"paus_insu_date\":null}]},\"infcode\":0,\"warn_msg\":null,\"cainfo\":null,\"err_msg\":null,\"refmsg_time\":\"202204022015222222385\",\"signtype\":null,\"respond_time\":\"20220402201535535\",\"inf_refmsgid\":\"440300202204022015351332327368\"}"))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		LogHelper.WriteLog(text, "处理开始");
		dsReadCard = ClientYB.dsReturn.Copy();
		ParaList["人员编号:"] = dsReadCard.Tables["基本信息"].Rows[0]["人员编号"].ToString();
		ParaList["身份证号码:"] = dsReadCard.Tables["基本信息"].Rows[0]["证件号码"].ToString();
		ParaList["就诊凭证类型:"] = ((ListControl)cmbReaderType).SelectedValue.ToString();
		ParaList["就诊凭证编号:"] = value2;
		ParaList["卡识别码:"] = value3;
		ParaList["就诊凭证类型名称:"] = ((Control)cmbReaderType).Text.ToString();
		ParaList["电子凭证:"] = value;
		if (dsReadCard == null || dsReadCard.Tables.Count <= 0)
		{
			ErrorMsg = text + "获取个人信息返回数据为NULL值";
			LogHelper.WriteLog(text, ErrorMsg);
			MessageBox.Show(ErrorMsg, "系统提示");
			LogHelper.WriteLog(text, "Error");
			return;
		}
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		AccesserHelperUtils.CreateRowInfo("读卡合成信息", dsReadCard.Tables["基本信息"], ref text3, ref text4);
		LogHelper.WriteLog(text, "ICInfo:" + text3);
		LogHelper.WriteLog(text, "ICInfoText:" + text4);
		CardInfoHelper.MedCode = "YBKGDSSZ";
		CardInfoHelper.MedName = "基线版医保";
		LogHelper.WriteLog(text, "开始合并卡信息");
		text2 = "";
		CardInfo = CardInfoHelper.GetCardInfo(objSystemProfile.AppOrgID, text5, objSystemProfile.ListKey["GDSSZPOSCardInfo"], ref POSLeftInfo, objSystemProfile.ListKey["GDSSZCardInfoDisplay"], ref text2, dsReadCard.Tables["基本信息"]);
		string text14 = "";
		string text15 = "";
		text14 = "人员证件类型,性别,民族";
		text15 = "psn_cert_type,gend,naty".ToString().ToUpper();
		DataTable dataTable = DictionaryUtils.ZYDictionary(dsReadCard.Tables["基本信息"], text14, text15, DicData);
		XB = dataTable.Rows[0]["性别"].ToString();
		POSLeftInfo = "";
		CardInfoHelper.GetCardInfo(objSystemProfile.AppOrgID, text5, objSystemProfile.ListKey["GDSSZPOSCardInfo"], ref POSLeftInfo, objSystemProfile.ListKey["GDSSZCardInfoDisplay"], ref text2, dataTable);
		((Control)txtCardInfo).Text = text2;
		((Control)txtCardInfo).Visible = true;
		text14 = "险种类型,人员类别,人员参保状态,公务员标志";
		text15 = "insutype,psn_type,psn_insu_stas,cvlserv_flag".ToString().ToUpper();
		DataTable dataTable2 = DictionaryUtils.ZYDictionary(dsReadCard.Tables["参保信息"], text14, text15, DicData);
		DataSet dataSet = new DataSet();
		dataSet.Tables.Add(dataTable2);
		((CollectionBase)(object)((ColumnView)GridCB.advGridView).Columns).Clear();
		GridCB.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		GridCB.advGridView.BestFitColumns();
		((Control)GridCB).Visible = true;
		text14 = "人员身份类别,人员类别等级";
		text15 = "psn_idet_type,psn_type_lv".ToString().ToUpper();
		DataTable table = DictionaryUtils.ZYDictionary(dsReadCard.Tables["身份信息"], text14, text15, DicData);
		DataSet dataSet2 = new DataSet();
		dataSet2.Tables.Add(table);
		((CollectionBase)(object)((ColumnView)GridSF.advGridView).Columns).Clear();
		GridSF.BoundToDataSet(dataSet2, dataSet2.Tables[0].TableName);
		GridSF.advGridView.BestFitColumns();
		((Control)GridSF).Visible = true;
		if (!dbHelper.ReadCard_Save(ParaList, dsReadCard))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		dtInsureType.Rows.Clear();
		StringBuilder stringBuilder = new StringBuilder();
		string text16 = "310";
		string text17 = "";
		for (int i = 0; i < dsReadCard.Tables["参保信息"].Rows.Count; i++)
		{
			DataTableUtils.AddRow(dtInsureType, dataTable2.Rows[i]["险种类型"].ToString(), dsReadCard.Tables["参保信息"].Rows[i]["险种类型"].ToString());
			stringBuilder.AppendLine(dataTable2.Rows[i]["险种类型"].ToString() + ":" + dsReadCard.Tables["参保信息"].Rows[i]["余额"].ToString());
			if (decimal.Parse(dsReadCard.Tables["参保信息"].Rows[i]["余额"].ToString()) > 0m)
			{
				text17 = dsReadCard.Tables["参保信息"].Rows[i]["险种类型"].ToString();
			}
		}
		if (text17.ToString().Trim() != "")
		{
			((ListControl)cmbInsureType).SelectedValue = text17;
		}
		else
		{
			DataRow[] array = dataTable2.Select("险种类型='" + text16 + "'", "");
			if (array.Length != 0)
			{
				text17 = text16;
			}
			if (text17.ToString().Trim() == "")
			{
				((ListControl)cmbInsureType).SelectedIndex = 0;
			}
			else
			{
				((ListControl)cmbInsureType).SelectedValue = text17;
			}
		}
		((Control)txtCardInfo).Text = ((Control)txtCardInfo).Text + stringBuilder;
		((Control)btnConfirm).Enabled = true;
		((Control)btn待遇享受检查2001).Enabled = true;
		((Control)btn就诊信息查询5201).Enabled = true;
		((Control)btn慢特病用药记录查询5205).Enabled = true;
		((Control)btn累计信息查询5206).Enabled = true;
		((Control)btn慢特病备案查询5301).Enabled = true;
		((Control)btn人员定点信息查询5302).Enabled = true;
		((Control)btnRXQuery).Enabled = true;
		LogHelper.WriteLog("CardInfo", CardInfo);
		LogHelper.WriteLog(text, "处理结束");
	}

	private void BtnRXQuery_Click(object sender, EventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)txtCFDH).Text == "")
		{
			MessageBox.Show("请输入处方单号！", "系统提示");
			return;
		}
		CheckRXFlag = false;
		Dictionary<string, string> retParaList = new Dictionary<string, string>();
		DataRow dataRow = dsReadCard.Tables["基本信息"].Rows[0];
		DataRow[] array = dsReadCard.Tables["参保信息"].Select("险种类型='" + ((ListControl)cmbInsureType).SelectedValue.ToString() + "'", "");
		ParaList["参保地医保区划:"] = array[0]["参保地医保区划"].ToString();
		string 人员编号 = dataRow["人员编号"].ToString();
		string 人员证件类型 = dataRow["人员证件类型"].ToString();
		string 证件号码 = dataRow["证件号码"].ToString();
		string 人员姓名 = dataRow["人员姓名"].ToString();
		string 就诊凭证类型 = ParaList["就诊凭证类型:"];
		string 就诊凭证编号 = ParaList["就诊凭证编号:"];
		string 卡识别码 = ParaList["卡识别码:"];
		string 参保地医保区划 = ParaList["参保地医保区划:"];
		string 终端IP = objSystemProfile.ListKey["GDSSZSubIP"];
		string oprCode = objSystemProfile.OprCode;
		string oprName = objSystemProfile.OprName;
		string 操作机构 = "深圳医保";
		string 电子处方令牌 = "";
		string text = ((Control)txtCFDH).Text;
		姓名 = 人员姓名;
		身份证 = 证件号码;
		string AutorRXNo = "";
		string RXNo = "";
		if (!ERXUtils.电子处方查询7202(dbHelper, ClientYB, retParaList, 人员编号, 人员证件类型, 证件号码, 人员姓名, 就诊凭证类型, 就诊凭证编号, 卡识别码, text, 参保地医保区划, 终端IP, oprCode, oprName, 操作机构, 电子处方令牌, ref AutorRXNo, ref RXNo))
		{
			return;
		}
		ParaList["授权医保处方号:"] = AutorRXNo;
		ParaList["医保处方号:"] = RXNo;
		((Control)txtCFNo).Text = RXNo;
		dtJB = DataTableUtils.CreateDT("病种信息", "DisplayMember,ValueMember,主诊断代码,主诊断名称,疾病病情描述");
		DataTableUtils.AddRow(dtJB, "未设置", "");
		cmbSpecName.DataSource = dtJB;
		((ListControl)cmbSpecName).DisplayMember = "DisplayMember";
		((ListControl)cmbSpecName).ValueMember = "ValueMember";
		((ListControl)cmbSpecName).SelectedIndex = 0;
		if (!dbHelper.GetRXBZ(RXNo))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = (DataSet)dbHelper.ReturnHash["Data"];
		DataRow dataRow2 = null;
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			dtJB.Rows.Clear();
		}
		for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
		{
			dataRow2 = dtJB.NewRow();
			dataRow2["DisplayMember"] = dataSet.Tables[0].Rows[i]["DisplayMember"];
			dataRow2["ValueMember"] = dataSet.Tables[0].Rows[i]["ValueMember"];
			dataRow2["主诊断代码"] = dataSet.Tables[0].Rows[i]["主诊断代码"];
			dataRow2["主诊断名称"] = dataSet.Tables[0].Rows[i]["主诊断名称"];
			dataRow2["疾病病情描述"] = dataSet.Tables[0].Rows[i]["疾病病情描述"];
			dtJB.Rows.Add(dataRow2);
		}
		((ListControl)cmbSpecName).SelectedIndex = 0;
		ParaList["医保处方启用标志:"] = "1";
		CheckRXFlag = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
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
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected Obj, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected Obj, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected Obj, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected Obj, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected Obj, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected Obj, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected Obj, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected Obj, but got Unknown
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected Obj, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected Obj, but got Unknown
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected Obj, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected Obj, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected Obj, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected Obj, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected Obj, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Expected Obj, but got Unknown
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Expected Obj, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected Obj, but got Unknown
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected Obj, but got Unknown
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0773: Expected Obj, but got Unknown
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Expected Obj, but got Unknown
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_132e: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c5: Expected Obj, but got Unknown
		//IL_1454: Unknown result type (might be due to invalid IL or missing references)
		//IL_145e: Expected Obj, but got Unknown
		//IL_14f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fe: Expected Obj, but got Unknown
		//IL_1663: Unknown result type (might be due to invalid IL or missing references)
		//IL_166d: Expected Obj, but got Unknown
		//IL_171e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1728: Expected Obj, but got Unknown
		//IL_17bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c5: Expected Obj, but got Unknown
		//IL_1862: Unknown result type (might be due to invalid IL or missing references)
		//IL_186c: Expected Obj, but got Unknown
		//IL_190f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Expected Obj, but got Unknown
		//IL_19ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b5: Expected Obj, but got Unknown
		//IL_1a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4e: Expected Obj, but got Unknown
		//IL_1b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4d: Expected Obj, but got Unknown
		//IL_1fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb2: Expected Obj, but got Unknown
		//IL_2119: Unknown result type (might be due to invalid IL or missing references)
		//IL_2123: Expected Obj, but got Unknown
		//IL_21ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c4: Expected Obj, but got Unknown
		//IL_2265: Unknown result type (might be due to invalid IL or missing references)
		//IL_226f: Expected Obj, but got Unknown
		//IL_22eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f5: Expected Obj, but got Unknown
		//IL_238b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2395: Expected Obj, but got Unknown
		//IL_2428: Unknown result type (might be due to invalid IL or missing references)
		//IL_2432: Expected Obj, but got Unknown
		//IL_24c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24cb: Expected Obj, but got Unknown
		//IL_2568: Unknown result type (might be due to invalid IL or missing references)
		//IL_2572: Expected Obj, but got Unknown
		//IL_26db: Unknown result type (might be due to invalid IL or missing references)
		//IL_26e5: Expected Obj, but got Unknown
		//IL_2764: Unknown result type (might be due to invalid IL or missing references)
		//IL_276e: Expected Obj, but got Unknown
		//IL_27fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2804: Expected Obj, but got Unknown
		//IL_28ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f6: Expected Obj, but got Unknown
		//IL_2986: Unknown result type (might be due to invalid IL or missing references)
		//IL_2990: Expected Obj, but got Unknown
		//IL_2aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aad: Expected Obj, but got Unknown
		//IL_2b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b3f: Expected Obj, but got Unknown
		//IL_2cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d73: Expected Obj, but got Unknown
		//IL_2e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e2d: Expected Obj, but got Unknown
		//IL_2ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee3: Expected Obj, but got Unknown
		//IL_2f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f9d: Expected Obj, but got Unknown
		//IL_304d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3057: Expected Obj, but got Unknown
		//IL_3103: Unknown result type (might be due to invalid IL or missing references)
		//IL_310d: Expected Obj, but got Unknown
		//IL_31ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_31d4: Expected Obj, but got Unknown
		//IL_3272: Unknown result type (might be due to invalid IL or missing references)
		//IL_327c: Expected Obj, but got Unknown
		txtCardInfo = new RichTextBox();
		btnConfirm = new Button();
		txtPhoneNo = new TextBox();
		label14 = new Label();
		cmbMedRoom = new ComboBox();
		label3 = new Label();
		cmbReaderType = new ComboBox();
		label18 = new Label();
		cmbMedType = new ComboBox();
		label19 = new Label();
		pnlReadCard = new Panel();
		tabControl1 = new TabControl();
		tabBaseInfo = new TabPage();
		tabInsureInfo = new TabPage();
		GridCB = new BrowGrid();
		tabIDInfo = new TabPage();
		GridSF = new BrowGrid();
		tabControl2 = new TabControl();
		tabReadIC = new TabPage();
		label12 = new Label();
		btn_医生信息维护 = new Button();
		label10 = new Label();
		cmbMedDoctor_RX = new ComboBox();
		cmbPsnCearType = new ComboBox();
		button1 = new Button();
		label8 = new Label();
		btn_处方查询 = new Button();
		btn_补单退费 = new Button();
		lblRXNo = new Label();
		txtRXNo = new TextBox();
		btn_电子处方查询 = new Button();
		txtCFDH = new TextBox();
		label2 = new Label();
		groupBox1 = new GroupBox();
		rdb_SFZDK = new RadioButton();
		rdb_RLSB = new RadioButton();
		rdb_WJYBK = new RadioButton();
		rdb_DZYBPZ = new RadioButton();
		rdb_SFZ = new RadioButton();
		rdb_YBK = new RadioButton();
		label6 = new Label();
		cmbZDType = new ComboBox();
		txtDisNotes = new TextBox();
		label20 = new Label();
		btnRXQuery = new Button();
		txtAddress = new TextBox();
		label1 = new Label();
		label7 = new Label();
		txtCFInfo = new TextBox();
		label13 = new Label();
		btnCancel = new Button();
		txtRXDate = new DateTimePicker();
		cmbSpecName = new ComboBox();
		label9 = new Label();
		btnReadCard = new Button();
		label15 = new Label();
		cmbMedDoctor = new ComboBox();
		label4 = new Label();
		txtCFNo = new TextBox();
		cmbInsureType = new ComboBox();
		label16 = new Label();
		label5 = new Label();
		chkAcctPayFlag = new CheckBox();
		tabQuery = new TabPage();
		btn慢特病备案查询5301 = new Button();
		btn待遇享受检查2001 = new Button();
		btn就诊信息查询5201 = new Button();
		btn慢特病用药记录查询5205 = new Button();
		btn人员定点信息查询5302 = new Button();
		btn累计信息查询5206 = new Button();
		lblEntInfo = new Label();
		lblYXQ = new Label();
		((Control)pnlReadCard).SuspendLayout();
		((Control)tabControl1).SuspendLayout();
		((Control)tabBaseInfo).SuspendLayout();
		((Control)tabInsureInfo).SuspendLayout();
		((Control)tabIDInfo).SuspendLayout();
		((Control)tabControl2).SuspendLayout();
		((Control)tabReadIC).SuspendLayout();
		((Control)groupBox1).SuspendLayout();
		((Control)tabQuery).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)txtCardInfo).Dock = (DockStyle)5;
		((Control)txtCardInfo).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtCardInfo).ForeColor = Color.Blue;
		((Control)txtCardInfo).Location = new Point(3, 3);
		((Control)txtCardInfo).Name = "txtCardInfo";
		((Control)txtCardInfo).Size = new Size(581, 155);
		((Control)txtCardInfo).TabIndex = 0;
		((Control)txtCardInfo).Text = "1\n2\n3\n4\n5\n6\n7\n8\n";
		((Control)txtCardInfo).Visible = false;
		((Control)btnConfirm).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnConfirm).ForeColor = Color.Red;
		((Control)btnConfirm).Location = new Point(475, 56);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(107, 25);
		((Control)btnConfirm).TabIndex = 2;
		((Control)btnConfirm).Text = "确定(Enter)";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)txtPhoneNo).ForeColor = Color.Red;
		((Control)txtPhoneNo).Location = new Point(914, 132);
		((Control)txtPhoneNo).Name = "txtPhoneNo";
		((Control)txtPhoneNo).Size = new Size(155, 21);
		((Control)txtPhoneNo).TabIndex = 45;
		((Control)txtPhoneNo).Visible = false;
		((Control)label14).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label14).Location = new Point(839, 132);
		((Control)label14).Name = "label14";
		((Control)label14).Size = new Size(68, 23);
		((Control)label14).TabIndex = 44;
		((Control)label14).Text = "顾客电话";
		label14.TextAlign = (ContentAlignment)16;
		((Control)label14).Visible = false;
		cmbMedRoom.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbMedRoom).FormattingEnabled = true;
		((Control)cmbMedRoom).Location = new Point(77, 88);
		((Control)cmbMedRoom).Name = "cmbMedRoom";
		((Control)cmbMedRoom).Size = new Size(152, 20);
		((Control)cmbMedRoom).TabIndex = 16;
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(8, 85);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(55, 23);
		((Control)label3).TabIndex = 15;
		((Control)label3).Text = "执行科室";
		label3.TextAlign = (ContentAlignment)16;
		cmbReaderType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbReaderType).FormattingEnabled = true;
		cmbReaderType.ItemHeight = 12;
		((Control)cmbReaderType).Location = new Point(619, 241);
		((Control)cmbReaderType).Name = "cmbReaderType";
		((Control)cmbReaderType).Size = new Size(126, 20);
		((Control)cmbReaderType).TabIndex = 70;
		((Control)cmbReaderType).Visible = false;
		((Control)label18).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label18).Location = new Point(531, 237);
		((Control)label18).Name = "label18";
		((Control)label18).Size = new Size(82, 26);
		((Control)label18).TabIndex = 69;
		((Control)label18).Text = "就诊凭证类型";
		label18.TextAlign = (ContentAlignment)16;
		((Control)label18).Visible = false;
		cmbMedType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbMedType).FormattingEnabled = true;
		cmbMedType.ItemHeight = 12;
		((Control)cmbMedType).Location = new Point(77, 33);
		((Control)cmbMedType).Name = "cmbMedType";
		((Control)cmbMedType).Size = new Size(152, 20);
		((Control)cmbMedType).TabIndex = 68;
		((Control)label19).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label19).Location = new Point(8, 32);
		((Control)label19).Name = "label19";
		((Control)label19).Size = new Size(60, 23);
		((Control)label19).TabIndex = 67;
		((Control)label19).Text = "医疗类别";
		label19.TextAlign = (ContentAlignment)16;
		((Control)pnlReadCard).Controls.Add((Control)(object)tabControl1);
		((Control)pnlReadCard).Controls.Add((Control)(object)tabControl2);
		((Control)pnlReadCard).Dock = (DockStyle)5;
		((Control)pnlReadCard).Location = new Point(0, 0);
		((Control)pnlReadCard).Name = "pnlReadCard";
		((Control)pnlReadCard).Size = new Size(595, 431);
		((Control)pnlReadCard).TabIndex = 71;
		((Control)tabControl1).Controls.Add((Control)(object)tabBaseInfo);
		((Control)tabControl1).Controls.Add((Control)(object)tabInsureInfo);
		((Control)tabControl1).Controls.Add((Control)(object)tabIDInfo);
		((Control)tabControl1).Dock = (DockStyle)5;
		((Control)tabControl1).Location = new Point(0, 244);
		((Control)tabControl1).Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		((Control)tabControl1).Size = new Size(595, 187);
		((Control)tabControl1).TabIndex = 116;
		((Control)tabBaseInfo).Controls.Add((Control)(object)txtCardInfo);
		tabBaseInfo.Location = new Point(4, 22);
		((Control)tabBaseInfo).Name = "tabBaseInfo";
		((Control)tabBaseInfo).Padding = new Padding(3);
		((Control)tabBaseInfo).Size = new Size(587, 161);
		tabBaseInfo.TabIndex = 0;
		((Control)tabBaseInfo).Text = "基本信息";
		tabBaseInfo.UseVisualStyleBackColor = true;
		((Control)tabInsureInfo).Controls.Add((Control)(object)GridCB);
		tabInsureInfo.Location = new Point(4, 22);
		((Control)tabInsureInfo).Name = "tabInsureInfo";
		((Control)tabInsureInfo).Padding = new Padding(3);
		((Control)tabInsureInfo).Size = new Size(581, 165);
		tabInsureInfo.TabIndex = 1;
		((Control)tabInsureInfo).Text = "参保信息";
		tabInsureInfo.UseVisualStyleBackColor = true;
		((ControlBase)GridCB).CtrlObject = null;
		((Control)GridCB).Dock = (DockStyle)5;
		((ControlBase)GridCB).FacadeURL = "";
		GridCB.IsAllowSelected = false;
		GridCB.IsUseColumnColor = false;
		GridCB.KeyField = "";
		((ControlBase)GridCB).LinkType = (emLinkType)0;
		((Control)GridCB).Location = new Point(3, 3);
		((Control)GridCB).Margin = new Padding(2);
		((Control)GridCB).Name = "GridCB";
		((ControlBase)GridCB).NetInfo = "";
		((ControlBase)GridCB).RemoteDataType = "";
		((ControlBase)GridCB).RemoteUserGuid = "";
		GridCB.ShowCaption = false;
		((Control)GridCB).Size = new Size(575, 159);
		((ControlBase)GridCB).SysDate = new DateTime(0L);
		((Control)GridCB).TabIndex = 113;
		GridCB.TipCaption = "";
		((Control)GridCB).Visible = false;
		((Control)tabIDInfo).Controls.Add((Control)(object)GridSF);
		tabIDInfo.Location = new Point(4, 22);
		((Control)tabIDInfo).Name = "tabIDInfo";
		((Control)tabIDInfo).Size = new Size(581, 165);
		tabIDInfo.TabIndex = 2;
		((Control)tabIDInfo).Text = "身份信息";
		tabIDInfo.UseVisualStyleBackColor = true;
		((ControlBase)GridSF).CtrlObject = null;
		((Control)GridSF).Dock = (DockStyle)5;
		((ControlBase)GridSF).FacadeURL = "";
		GridSF.IsAllowSelected = false;
		GridSF.IsUseColumnColor = false;
		GridSF.KeyField = "";
		((ControlBase)GridSF).LinkType = (emLinkType)0;
		((Control)GridSF).Location = new Point(0, 0);
		((Control)GridSF).Margin = new Padding(2);
		((Control)GridSF).Name = "GridSF";
		((ControlBase)GridSF).NetInfo = "";
		((ControlBase)GridSF).RemoteDataType = "";
		((ControlBase)GridSF).RemoteUserGuid = "";
		GridSF.ShowCaption = false;
		((Control)GridSF).Size = new Size(581, 165);
		((ControlBase)GridSF).SysDate = new DateTime(0L);
		((Control)GridSF).TabIndex = 113;
		GridSF.TipCaption = "";
		((Control)GridSF).Visible = false;
		((Control)tabControl2).Controls.Add((Control)(object)tabReadIC);
		((Control)tabControl2).Controls.Add((Control)(object)tabQuery);
		((Control)tabControl2).Dock = (DockStyle)1;
		((Control)tabControl2).Location = new Point(0, 0);
		((Control)tabControl2).Name = "tabControl2";
		tabControl2.SelectedIndex = 0;
		((Control)tabControl2).Size = new Size(595, 244);
		((Control)tabControl2).TabIndex = 120;
		((Control)tabReadIC).Controls.Add((Control)(object)label12);
		((Control)tabReadIC).Controls.Add((Control)(object)btn_医生信息维护);
		((Control)tabReadIC).Controls.Add((Control)(object)label10);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbMedDoctor_RX);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbPsnCearType);
		((Control)tabReadIC).Controls.Add((Control)(object)button1);
		((Control)tabReadIC).Controls.Add((Control)(object)label8);
		((Control)tabReadIC).Controls.Add((Control)(object)btn_处方查询);
		((Control)tabReadIC).Controls.Add((Control)(object)btn_补单退费);
		((Control)tabReadIC).Controls.Add((Control)(object)lblRXNo);
		((Control)tabReadIC).Controls.Add((Control)(object)txtRXNo);
		((Control)tabReadIC).Controls.Add((Control)(object)btn_电子处方查询);
		((Control)tabReadIC).Controls.Add((Control)(object)txtCFDH);
		((Control)tabReadIC).Controls.Add((Control)(object)label2);
		((Control)tabReadIC).Controls.Add((Control)(object)groupBox1);
		((Control)tabReadIC).Controls.Add((Control)(object)label6);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbZDType);
		((Control)tabReadIC).Controls.Add((Control)(object)txtDisNotes);
		((Control)tabReadIC).Controls.Add((Control)(object)label20);
		((Control)tabReadIC).Controls.Add((Control)(object)btnRXQuery);
		((Control)tabReadIC).Controls.Add((Control)(object)txtAddress);
		((Control)tabReadIC).Controls.Add((Control)(object)label1);
		((Control)tabReadIC).Controls.Add((Control)(object)label7);
		((Control)tabReadIC).Controls.Add((Control)(object)txtCFInfo);
		((Control)tabReadIC).Controls.Add((Control)(object)label13);
		((Control)tabReadIC).Controls.Add((Control)(object)btnCancel);
		((Control)tabReadIC).Controls.Add((Control)(object)txtRXDate);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbSpecName);
		((Control)tabReadIC).Controls.Add((Control)(object)label9);
		((Control)tabReadIC).Controls.Add((Control)(object)btnReadCard);
		((Control)tabReadIC).Controls.Add((Control)(object)label15);
		((Control)tabReadIC).Controls.Add((Control)(object)btnConfirm);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbMedDoctor);
		((Control)tabReadIC).Controls.Add((Control)(object)label4);
		((Control)tabReadIC).Controls.Add((Control)(object)txtCFNo);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbMedRoom);
		((Control)tabReadIC).Controls.Add((Control)(object)label14);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbInsureType);
		((Control)tabReadIC).Controls.Add((Control)(object)label16);
		((Control)tabReadIC).Controls.Add((Control)(object)label3);
		((Control)tabReadIC).Controls.Add((Control)(object)txtPhoneNo);
		((Control)tabReadIC).Controls.Add((Control)(object)label5);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbReaderType);
		((Control)tabReadIC).Controls.Add((Control)(object)cmbMedType);
		((Control)tabReadIC).Controls.Add((Control)(object)label19);
		((Control)tabReadIC).Controls.Add((Control)(object)chkAcctPayFlag);
		((Control)tabReadIC).Controls.Add((Control)(object)label18);
		tabReadIC.Location = new Point(4, 22);
		((Control)tabReadIC).Name = "tabReadIC";
		((Control)tabReadIC).Padding = new Padding(3);
		((Control)tabReadIC).Size = new Size(587, 218);
		tabReadIC.TabIndex = 0;
		((Control)tabReadIC).Text = "读卡";
		tabReadIC.UseVisualStyleBackColor = true;
		((Control)tabReadIC).Click += tabReadIC_Click;
		((Control)label12).AutoSize = true;
		((Control)label12).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label12).ForeColor = Color.Red;
		((Control)label12).Location = new Point(439, 200);
		((Control)label12).Name = "label12";
		((Control)label12).Size = new Size(140, 12);
		((Control)label12).TabIndex = 206;
		((Control)label12).Text = "版本日期：2026-06-15";
		((Control)btn_医生信息维护).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_医生信息维护).ForeColor = Color.Red;
		((Control)btn_医生信息维护).Location = new Point(351, 111);
		((Control)btn_医生信息维护).Name = "btn_医生信息维护";
		((Control)btn_医生信息维护).Size = new Size(107, 26);
		((Control)btn_医生信息维护).TabIndex = 204;
		((Control)btn_医生信息维护).Text = "医生信息维护";
		((ButtonBase)btn_医生信息维护).UseVisualStyleBackColor = true;
		((Control)label10).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label10).Location = new Point(7, 111);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(54, 23);
		((Control)label10).TabIndex = 202;
		((Control)label10).Text = "执行医生";
		label10.TextAlign = (ContentAlignment)16;
		cmbMedDoctor_RX.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbMedDoctor_RX).FormattingEnabled = true;
		((Control)cmbMedDoctor_RX).Location = new Point(77, 114);
		((Control)cmbMedDoctor_RX).Name = "cmbMedDoctor_RX";
		((Control)cmbMedDoctor_RX).Size = new Size(268, 20);
		((Control)cmbMedDoctor_RX).TabIndex = 203;
		cmbPsnCearType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbPsnCearType).FormattingEnabled = true;
		cmbPsnCearType.ItemHeight = 12;
		((Control)cmbPsnCearType).Location = new Point(306, 87);
		((Control)cmbPsnCearType).Name = "cmbPsnCearType";
		((Control)cmbPsnCearType).Size = new Size(152, 20);
		((Control)cmbPsnCearType).TabIndex = 200;
		((Control)button1).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)button1).ForeColor = Color.Red;
		((Control)button1).Location = new Point(640, 169);
		((Control)button1).Name = "button1";
		((Control)button1).Size = new Size(107, 25);
		((Control)button1).TabIndex = 201;
		((Control)button1).Text = "异常退费";
		((ButtonBase)button1).UseVisualStyleBackColor = true;
		((Control)button1).Click += button1_Click_1;
		((Control)label8).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label8).Location = new Point(235, 85);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(54, 23);
		((Control)label8).TabIndex = 199;
		((Control)label8).Text = "人员类别";
		label8.TextAlign = (ContentAlignment)16;
		((Control)btn_处方查询).Enabled = false;
		((Control)btn_处方查询).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn_处方查询).ForeColor = Color.Red;
		((Control)btn_处方查询).Location = new Point(475, 108);
		((Control)btn_处方查询).Name = "btn_处方查询";
		((Control)btn_处方查询).Size = new Size(107, 26);
		((Control)btn_处方查询).TabIndex = 198;
		((Control)btn_处方查询).Text = "处方查询(F7)";
		((ButtonBase)btn_处方查询).UseVisualStyleBackColor = true;
		((Control)btn_补单退费).Enabled = false;
		((Control)btn_补单退费).Font = new Font("宋体", 10f, (FontStyle)1);
		((Control)btn_补单退费).ForeColor = Color.Red;
		((Control)btn_补单退费).Location = new Point(660, 90);
		((Control)btn_补单退费).Name = "btn_补单退费";
		((Control)btn_补单退费).Size = new Size(109, 25);
		((Control)btn_补单退费).TabIndex = 144;
		((Control)btn_补单退费).Text = "补单退费";
		((ButtonBase)btn_补单退费).UseVisualStyleBackColor = true;
		((Control)btn_补单退费).Visible = false;
		((Control)lblRXNo).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)lblRXNo).Location = new Point(8, 168);
		((Control)lblRXNo).Name = "lblRXNo";
		((Control)lblRXNo).Size = new Size(63, 23);
		((Control)lblRXNo).TabIndex = 143;
		((Control)lblRXNo).Text = "处方编号";
		lblRXNo.TextAlign = (ContentAlignment)16;
		((Control)txtRXNo).Enabled = false;
		((Control)txtRXNo).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtRXNo).ForeColor = Color.Red;
		((Control)txtRXNo).Location = new Point(77, 168);
		((TextBoxBase)txtRXNo).Multiline = true;
		((Control)txtRXNo).Name = "txtRXNo";
		((Control)txtRXNo).Size = new Size(381, 22);
		((Control)txtRXNo).TabIndex = 142;
		((Control)btn_电子处方查询).Enabled = false;
		((Control)btn_电子处方查询).Font = new Font("宋体", 10f, (FontStyle)1);
		((Control)btn_电子处方查询).ForeColor = Color.Red;
		((Control)btn_电子处方查询).Location = new Point(475, 168); // Place beside prescription number inside the 595px form client area.
		((Control)btn_电子处方查询).Name = "btn_电子处方查询";
		((Control)btn_电子处方查询).Size = new Size(109, 25);
		((Control)btn_电子处方查询).TabIndex = 141;
		((Control)btn_电子处方查询).Text = "医保电子处方选择";
		((ButtonBase)btn_电子处方查询).UseVisualStyleBackColor = true;
		((Control)txtCFDH).ForeColor = Color.Red;
		((Control)txtCFDH).Location = new Point(897, 5);
		((Control)txtCFDH).Name = "txtCFDH";
		((Control)txtCFDH).Size = new Size(152, 21);
		((Control)txtCFDH).TabIndex = 122;
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(825, 3);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(65, 23);
		((Control)label2).TabIndex = 121;
		((Control)label2).Text = "处方单号";
		label2.TextAlign = (ContentAlignment)16;
		((Control)groupBox1).Controls.Add((Control)(object)rdb_SFZDK);
		((Control)groupBox1).Controls.Add((Control)(object)rdb_RLSB);
		((Control)groupBox1).Controls.Add((Control)(object)rdb_WJYBK);
		((Control)groupBox1).Controls.Add((Control)(object)rdb_DZYBPZ);
		((Control)groupBox1).Controls.Add((Control)(object)rdb_SFZ);
		((Control)groupBox1).Controls.Add((Control)(object)rdb_YBK);
		((Control)groupBox1).Location = new Point(3, -4);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(579, 33);
		((Control)groupBox1).TabIndex = 120;
		groupBox1.TabStop = false;
		((Control)rdb_SFZDK).AutoSize = true;
		((Control)rdb_SFZDK).Location = new Point(179, 11);
		((Control)rdb_SFZDK).Name = "rdb_SFZDK";
		((Control)rdb_SFZDK).Size = new Size(83, 16);
		((Control)rdb_SFZDK).TabIndex = 203;
		((Control)rdb_SFZDK).Text = "身份证读卡";
		((ButtonBase)rdb_SFZDK).UseVisualStyleBackColor = true;
		((Control)rdb_RLSB).AutoSize = true;
		((Control)rdb_RLSB).Location = new Point(459, 11);
		((Control)rdb_RLSB).Name = "rdb_RLSB";
		((Control)rdb_RLSB).Size = new Size(71, 16);
		((Control)rdb_RLSB).TabIndex = 202;
		((Control)rdb_RLSB).Text = "人脸识别";
		((ButtonBase)rdb_RLSB).UseVisualStyleBackColor = true;
		((Control)rdb_WJYBK).AutoSize = true;
		((Control)rdb_WJYBK).Location = new Point(370, 11);
		((Control)rdb_WJYBK).Name = "rdb_WJYBK";
		((Control)rdb_WJYBK).Size = new Size(83, 16);
		((Control)rdb_WJYBK).TabIndex = 3;
		((Control)rdb_WJYBK).Text = "外籍医保卡";
		((ButtonBase)rdb_WJYBK).UseVisualStyleBackColor = true;
		rdb_WJYBK.CheckedChanged += rdb_WJYBK_CheckedChanged;
		((Control)rdb_DZYBPZ).AutoSize = true;
		((Control)rdb_DZYBPZ).Location = new Point(269, 11);
		((Control)rdb_DZYBPZ).Name = "rdb_DZYBPZ";
		((Control)rdb_DZYBPZ).Size = new Size(95, 16);
		((Control)rdb_DZYBPZ).TabIndex = 2;
		((Control)rdb_DZYBPZ).Text = "电子医保凭证";
		((ButtonBase)rdb_DZYBPZ).UseVisualStyleBackColor = true;
		((Control)rdb_SFZ).AutoSize = true;
		((Control)rdb_SFZ).Location = new Point(70, 11);
		((Control)rdb_SFZ).Name = "rdb_SFZ";
		((Control)rdb_SFZ).Size = new Size(107, 16);
		((Control)rdb_SFZ).TabIndex = 1;
		((Control)rdb_SFZ).Text = "身份证手动输入";
		((ButtonBase)rdb_SFZ).UseVisualStyleBackColor = true;
		((Control)rdb_YBK).AutoSize = true;
		rdb_YBK.Checked = true;
		((Control)rdb_YBK).Location = new Point(5, 11);
		((Control)rdb_YBK).Name = "rdb_YBK";
		((Control)rdb_YBK).Size = new Size(59, 16);
		((Control)rdb_YBK).TabIndex = 0;
		rdb_YBK.TabStop = true;
		((Control)rdb_YBK).Text = "医保卡";
		((ButtonBase)rdb_YBK).UseVisualStyleBackColor = true;
		((Control)label6).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label6).Location = new Point(236, 30);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(65, 23);
		((Control)label6).TabIndex = 118;
		((Control)label6).Text = "诊断类别";
		label6.TextAlign = (ContentAlignment)16;
		cmbZDType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbZDType).FormattingEnabled = true;
		cmbZDType.ItemHeight = 12;
		((Control)cmbZDType).Location = new Point(306, 32);
		((Control)cmbZDType).Name = "cmbZDType";
		((Control)cmbZDType).Size = new Size(152, 20);
		((Control)cmbZDType).TabIndex = 119;
		((Control)txtDisNotes).ForeColor = Color.Red;
		((Control)txtDisNotes).Location = new Point(914, 106);
		((Control)txtDisNotes).Name = "txtDisNotes";
		((Control)txtDisNotes).Size = new Size(155, 21);
		((Control)txtDisNotes).TabIndex = 92;
		((Control)txtDisNotes).Visible = false;
		((Control)label20).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label20).Location = new Point(838, 104);
		((Control)label20).Name = "label20";
		((Control)label20).Size = new Size(65, 23);
		((Control)label20).TabIndex = 91;
		((Control)label20).Text = "病情诊断";
		label20.TextAlign = (ContentAlignment)16;
		((Control)label20).Visible = false;
		((Control)btnRXQuery).Enabled = false;
		((Control)btnRXQuery).Font = new Font("宋体", 9.2f, (FontStyle)1);
		((Control)btnRXQuery).ForeColor = Color.Red;
		((Control)btnRXQuery).Location = new Point(1055, 9);
		((Control)btnRXQuery).Name = "btnRXQuery";
		((Control)btnRXQuery).Size = new Size(94, 25);
		((Control)btnRXQuery).TabIndex = 117;
		((Control)btnRXQuery).Text = "外购处方查询";
		((ButtonBase)btnRXQuery).TextAlign = (ContentAlignment)16;
		((ButtonBase)btnRXQuery).UseVisualStyleBackColor = true;
		((Control)txtAddress).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtAddress).ForeColor = Color.Red;
		((Control)txtAddress).Location = new Point(923, 28);
		((Control)txtAddress).Name = "txtAddress";
		((Control)txtAddress).Size = new Size(126, 21);
		((Control)txtAddress).TabIndex = 90;
		((Control)txtAddress).Visible = false;
		((Control)label1).Font = new Font("宋体", 9.5f, (FontStyle)1);
		((Control)label1).ForeColor = Color.Red;
		((Control)label1).Location = new Point(7, 193);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(436, 19);
		((Control)label1).TabIndex = 108;
		((Control)label1).Text = "医疗类别 14:门诊慢特病 41:定点药店购药";
		label1.TextAlign = (ContentAlignment)16;
		((Control)label7).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(835, 158);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(55, 23);
		((Control)label7).TabIndex = 93;
		((Control)label7).Text = "处方日期";
		label7.TextAlign = (ContentAlignment)16;
		((Control)label7).Visible = false;
		((Control)txtCFInfo).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtCFInfo).ForeColor = Color.Red;
		((Control)txtCFInfo).Location = new Point(924, 73);
		((TextBoxBase)txtCFInfo).Multiline = true;
		((Control)txtCFInfo).Name = "txtCFInfo";
		((Control)txtCFInfo).Size = new Size(126, 24);
		((Control)txtCFInfo).TabIndex = 99;
		((Control)txtCFInfo).Visible = false;
		((Control)label13).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label13).Location = new Point(837, 26);
		((Control)label13).Name = "label13";
		((Control)label13).Size = new Size(68, 23);
		((Control)label13).TabIndex = 89;
		((Control)label13).Text = "家庭住址";
		label13.TextAlign = (ContentAlignment)16;
		((Control)label13).Visible = false;
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnCancel).ForeColor = Color.Red;
		((Control)btnCancel).Location = new Point(475, 81);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(107, 25);
		((Control)btnCancel).TabIndex = 72;
		((Control)btnCancel).Text = "取消(Esc)";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)txtRXDate).Location = new Point(904, 158);
		((Control)txtRXDate).Name = "txtRXDate";
		((Control)txtRXDate).Size = new Size(152, 21);
		((Control)txtRXDate).TabIndex = 94;
		((Control)txtRXDate).Visible = false;
		cmbSpecName.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbSpecName).FormattingEnabled = true;
		cmbSpecName.ItemHeight = 12;
		((Control)cmbSpecName).Location = new Point(306, 58);
		((Control)cmbSpecName).Name = "cmbSpecName";
		((Control)cmbSpecName).Size = new Size(152, 20);
		((Control)cmbSpecName).TabIndex = 110;
		((Control)label9).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label9).Location = new Point(7, 57);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(54, 23);
		((Control)label9).TabIndex = 77;
		((Control)label9).Text = "执业药师";
		label9.TextAlign = (ContentAlignment)16;
		((Control)btnReadCard).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnReadCard).ForeColor = Color.Red;
		((Control)btnReadCard).Location = new Point(475, 30);
		((Control)btnReadCard).Name = "btnReadCard";
		((Control)btnReadCard).Size = new Size(107, 25);
		((Control)btnReadCard).TabIndex = 71;
		((Control)btnReadCard).Text = "读卡(F5)";
		((ButtonBase)btnReadCard).UseVisualStyleBackColor = true;
		((Control)label15).Font = new Font("宋体", 9f);
		((Control)label15).Location = new Point(838, 52);
		((Control)label15).Name = "label15";
		((Control)label15).Size = new Size(86, 19);
		((Control)label15).TabIndex = 96;
		((Control)label15).Text = "外购处方号";
		((Control)label15).Visible = false;
		cmbMedDoctor.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbMedDoctor).FormattingEnabled = true;
		((Control)cmbMedDoctor).Location = new Point(77, 60);
		((Control)cmbMedDoctor).Name = "cmbMedDoctor";
		((Control)cmbMedDoctor).Size = new Size(152, 20);
		((Control)cmbMedDoctor).TabIndex = 78;
		((Control)label4).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(236, 57);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(54, 23);
		((Control)label4).TabIndex = 109;
		((Control)label4).Text = "病种";
		label4.TextAlign = (ContentAlignment)16;
		((Control)txtCFNo).Enabled = false;
		((Control)txtCFNo).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtCFNo).ForeColor = Color.Red;
		((Control)txtCFNo).Location = new Point(924, 46);
		((Control)txtCFNo).Name = "txtCFNo";
		((Control)txtCFNo).Size = new Size(126, 21);
		((Control)txtCFNo).TabIndex = 97;
		((Control)txtCFNo).Visible = false;
		cmbInsureType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbInsureType).FormattingEnabled = true;
		cmbInsureType.Items.AddRange(new object[3] { "C|医疗", "D|工伤", "E|生育 " });
		((Control)cmbInsureType).Location = new Point(77, 140);
		((Control)cmbInsureType).Name = "cmbInsureType";
		((Control)cmbInsureType).Size = new Size(381, 20);
		((Control)cmbInsureType).TabIndex = 105;
		((Control)label16).Font = new Font("宋体", 9f);
		((Control)label16).Location = new Point(838, 79);
		((Control)label16).Name = "label16";
		((Control)label16).Size = new Size(92, 20);
		((Control)label16).TabIndex = 98;
		((Control)label16).Text = "外配处方信息";
		((Control)label16).Visible = false;
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("宋体", 9f);
		((Control)label5).Location = new Point(8, 143);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(53, 12);
		((Control)label5).TabIndex = 118;
		((Control)label5).Text = "险种类型";
		((Control)chkAcctPayFlag).AutoSize = true;
		chkAcctPayFlag.CheckAlign = (ContentAlignment)64;
		chkAcctPayFlag.Checked = true;
		chkAcctPayFlag.CheckState = (CheckState)1;
		((Control)chkAcctPayFlag).Location = new Point(475, 139);
		((Control)chkAcctPayFlag).Name = "chkAcctPayFlag";
		((Control)chkAcctPayFlag).Size = new Size(96, 16);
		((Control)chkAcctPayFlag).TabIndex = 103;
		((Control)chkAcctPayFlag).Text = "账户支付标志";
		((ButtonBase)chkAcctPayFlag).UseVisualStyleBackColor = true;
		((Control)tabQuery).Controls.Add((Control)(object)btn慢特病备案查询5301);
		((Control)tabQuery).Controls.Add((Control)(object)btn待遇享受检查2001);
		((Control)tabQuery).Controls.Add((Control)(object)btn就诊信息查询5201);
		((Control)tabQuery).Controls.Add((Control)(object)btn慢特病用药记录查询5205);
		((Control)tabQuery).Controls.Add((Control)(object)btn人员定点信息查询5302);
		((Control)tabQuery).Controls.Add((Control)(object)btn累计信息查询5206);
		tabQuery.Location = new Point(4, 22);
		((Control)tabQuery).Name = "tabQuery";
		((Control)tabQuery).Padding = new Padding(3);
		((Control)tabQuery).Size = new Size(581, 218);
		tabQuery.TabIndex = 1;
		((Control)tabQuery).Text = "其他查询";
		tabQuery.UseVisualStyleBackColor = true;
		((Control)btn慢特病备案查询5301).Enabled = false;
		((Control)btn慢特病备案查询5301).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn慢特病备案查询5301).ForeColor = Color.Red;
		((Control)btn慢特病备案查询5301).Location = new Point(476, 18);
		((Control)btn慢特病备案查询5301).Name = "btn慢特病备案查询5301";
		((Control)btn慢特病备案查询5301).Size = new Size(148, 23);
		((Control)btn慢特病备案查询5301).TabIndex = 115;
		((Control)btn慢特病备案查询5301).Text = "慢特病备案查询(5301)";
		((ButtonBase)btn慢特病备案查询5301).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn慢特病备案查询5301).UseVisualStyleBackColor = true;
		((Control)btn待遇享受检查2001).Enabled = false;
		((Control)btn待遇享受检查2001).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn待遇享受检查2001).ForeColor = Color.Red;
		((Control)btn待遇享受检查2001).Location = new Point(7, 18);
		((Control)btn待遇享受检查2001).Name = "btn待遇享受检查2001";
		((Control)btn待遇享受检查2001).Size = new Size(138, 23);
		((Control)btn待遇享受检查2001).TabIndex = 111;
		((Control)btn待遇享受检查2001).Text = "待遇享受检查(2001)";
		((ButtonBase)btn待遇享受检查2001).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn待遇享受检查2001).UseVisualStyleBackColor = true;
		((Control)btn就诊信息查询5201).Enabled = false;
		((Control)btn就诊信息查询5201).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn就诊信息查询5201).ForeColor = Color.Red;
		((Control)btn就诊信息查询5201).Location = new Point(151, 18);
		((Control)btn就诊信息查询5201).Name = "btn就诊信息查询5201";
		((Control)btn就诊信息查询5201).Size = new Size(138, 23);
		((Control)btn就诊信息查询5201).TabIndex = 112;
		((Control)btn就诊信息查询5201).Text = "就诊信息查询(5201)";
		((ButtonBase)btn就诊信息查询5201).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn就诊信息查询5201).UseVisualStyleBackColor = true;
		((Control)btn慢特病用药记录查询5205).Enabled = false;
		((Control)btn慢特病用药记录查询5205).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn慢特病用药记录查询5205).ForeColor = Color.Red;
		((Control)btn慢特病用药记录查询5205).Location = new Point(295, 18);
		((Control)btn慢特病用药记录查询5205).Name = "btn慢特病用药记录查询5205";
		((Control)btn慢特病用药记录查询5205).Size = new Size(175, 23);
		((Control)btn慢特病用药记录查询5205).TabIndex = 113;
		((Control)btn慢特病用药记录查询5205).Text = "慢特病用药记录查询(5205)";
		((ButtonBase)btn慢特病用药记录查询5205).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn慢特病用药记录查询5205).UseVisualStyleBackColor = true;
		((Control)btn人员定点信息查询5302).Enabled = false;
		((Control)btn人员定点信息查询5302).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn人员定点信息查询5302).ForeColor = Color.Red;
		((Control)btn人员定点信息查询5302).Location = new Point(7, 52);
		((Control)btn人员定点信息查询5302).Name = "btn人员定点信息查询5302";
		((Control)btn人员定点信息查询5302).Size = new Size(175, 23);
		((Control)btn人员定点信息查询5302).TabIndex = 116;
		((Control)btn人员定点信息查询5302).Text = "人员定点信息查询(5302)";
		((ButtonBase)btn人员定点信息查询5302).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn人员定点信息查询5302).UseVisualStyleBackColor = true;
		((Control)btn累计信息查询5206).Enabled = false;
		((Control)btn累计信息查询5206).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn累计信息查询5206).ForeColor = Color.Red;
		((Control)btn累计信息查询5206).Location = new Point(194, 52);
		((Control)btn累计信息查询5206).Name = "btn累计信息查询5206";
		((Control)btn累计信息查询5206).Size = new Size(138, 23);
		((Control)btn累计信息查询5206).TabIndex = 114;
		((Control)btn累计信息查询5206).Text = "累计信息查询(5206)";
		((ButtonBase)btn累计信息查询5206).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn累计信息查询5206).UseVisualStyleBackColor = true;
		lblEntInfo.BorderStyle = (BorderStyle)2;
		((Control)lblEntInfo).Dock = (DockStyle)2;
		((Control)lblEntInfo).Font = new Font("宋体", 26.25f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)lblEntInfo).ForeColor = Color.Red;
		((Control)lblEntInfo).Location = new Point(0, 431);
		((Control)lblEntInfo).Name = "lblEntInfo";
		((Control)lblEntInfo).Size = new Size(595, 8);
		((Control)lblEntInfo).TabIndex = 72;
		lblEntInfo.TextAlign = (ContentAlignment)16;
		lblYXQ.BorderStyle = (BorderStyle)2;
		((Control)lblYXQ).Dock = (DockStyle)2;
		((Control)lblYXQ).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)lblYXQ).ForeColor = Color.FromArgb(0, 0, 192);
		((Control)lblYXQ).Location = new Point(0, 439);
		((Control)lblYXQ).Name = "lblYXQ";
		((Control)lblYXQ).Size = new Size(595, 24);
		((Control)lblYXQ).TabIndex = 73;
		lblYXQ.TextAlign = (ContentAlignment)16;
		((Form)this).AcceptButton = (IButtonControl)(object)btnConfirm;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).CancelButton = (IButtonControl)(object)btnCancel;
		((Form)this).ClientSize = new Size(595, 463);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)pnlReadCard);
		((Control)this).Controls.Add((Control)(object)lblEntInfo);
		((Control)this).Controls.Add((Control)(object)lblYXQ);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frmCardInfo";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "读卡";
		((Form)this).Load += frmCardInfo_Load;
		((Control)pnlReadCard).ResumeLayout(false);
		((Control)tabControl1).ResumeLayout(false);
		((Control)tabBaseInfo).ResumeLayout(false);
		((Control)tabInsureInfo).ResumeLayout(false);
		((Control)tabIDInfo).ResumeLayout(false);
		((Control)tabControl2).ResumeLayout(false);
		((Control)tabReadIC).ResumeLayout(false);
		((Control)tabReadIC).PerformLayout();
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)tabQuery).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
