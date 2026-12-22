using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm医执人员信息查询5102 : Form
{
	private InsureClient ClientYB = null;

	private DataSet DataSource = new DataSet();

	private IDBAccesser objAccesser = null;

	private ISystemProfile objSystemProfile = null;

	private ILogInfo objLogInfo = null;

	private DataSet DicData = null;

	private IContainer components = null;

	private BrowGrid GridData;

	private Panel panel3;

	private Panel panel5;

	private Button btnExit;

	private Label label20;

	private TextBox txt证件号码;

	private Button btnQuery;

	private ComboBox cmb执业人员分类;

	private Label label3;

	private Label label6;

	private TextBox txt执业人员代码;

	private Label label5;

	private TextBox txt执业人员姓名;

	private ComboBox cmb人员证件类型;

	private Label label4;

	public string PersonNo
	{
		set
		{
			if (value.ToString().Trim() != "")
			{
				((Control)txt证件号码).Text = value;
				((Control)txt证件号码).Enabled = false;
			}
		}
	}

	public frm医执人员信息查询5102(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, InsureClient ClientYB)
	{
		InitializeComponent();
		this.objAccesser = objAccesser;
		this.objSystemProfile = objSystemProfile;
		this.objLogInfo = objLogInfo;
		this.ClientYB = ClientYB;
	}

	public bool FormLoad()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		bool RetValue = false;
		DicData = DBUtils.GetDataItem("YBRomens广东省医保-数据字典", "YBKGDSSZ", objAccesser, objLogInfo, objSystemProfile, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(DBUtils.ErrorMsg, "系统提示");
			return false;
		}
		DataSet dataItemMX = DBUtils.GetDataItemMX("MED_PSN_TYPE", DicData);
		cmb执业人员分类.DataSource = dataItemMX.Tables[0];
		((ListControl)cmb执业人员分类).DisplayMember = "DisplayMember";
		((ListControl)cmb执业人员分类).ValueMember = "ValueMember";
		((ListControl)cmb执业人员分类).SelectedIndex = 0;
		DataSet dataItemMX2 = DBUtils.GetDataItemMX("PSN_CERT_TYPE", DicData);
		cmb人员证件类型.DataSource = dataItemMX2.Tables[0];
		((ListControl)cmb人员证件类型).DisplayMember = "DisplayMember";
		((ListControl)cmb人员证件类型).ValueMember = "ValueMember";
		((ListControl)cmb人员证件类型).SelectedIndex = -1;
		return true;
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		string 执业人员分类 = "";
		string 人员证件类型 = "";
		string text = "";
		string text2 = "";
		string text3 = "";
		if (((ListControl)cmb执业人员分类).SelectedIndex >= 0)
		{
			执业人员分类 = ((ListControl)cmb执业人员分类).SelectedValue.ToString();
		}
		if (((ListControl)cmb人员证件类型).SelectedIndex >= 0)
		{
			人员证件类型 = ((ListControl)cmb人员证件类型).SelectedValue.ToString();
		}
		text = ((Control)txt证件号码).Text.ToString().Trim();
		text2 = ((Control)txt执业人员姓名).Text.ToString().Trim();
		text3 = ((Control)txt执业人员代码).Text.ToString().Trim();
		if (!ClientYB.医执人员信息查询_5102(执业人员分类, 人员证件类型, text, text2, text3))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		string text4 = "";
		string text5 = "";
		text4 = "人员证件类型,执业人员分类,医保医师标志";
		text5 = "PSN_CERT_TYPE,PRAC_PSN_TYPE,HI_DR_FLAG".ToString().ToUpper();
		DataTable table = DictionaryUtils.ZYDictionary(dataSet.Tables[0], text4, text5, DicData);
		dataSet.Tables.Clear();
		dataSet.Tables.Add(table);
		((CollectionBase)(object)((ColumnView)GridData.advGridView).Columns).Clear();
		GridData.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		GridData.advGridView.BestFitColumns();
		((Control)GridData).Visible = true;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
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
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected Obj, but got Unknown
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Expected Obj, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected Obj, but got Unknown
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Expected Obj, but got Unknown
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Expected Obj, but got Unknown
		GridData = new BrowGrid();
		panel3 = new Panel();
		label6 = new Label();
		txt执业人员代码 = new TextBox();
		label5 = new Label();
		txt执业人员姓名 = new TextBox();
		cmb人员证件类型 = new ComboBox();
		label4 = new Label();
		cmb执业人员分类 = new ComboBox();
		label3 = new Label();
		btnQuery = new Button();
		label20 = new Label();
		txt证件号码 = new TextBox();
		btnExit = new Button();
		panel5 = new Panel();
		((Control)panel3).SuspendLayout();
		((Control)this).SuspendLayout();
		((ControlBase)GridData).CtrlObject = null;
		((Control)GridData).Dock = (DockStyle)5;
		((ControlBase)GridData).FacadeURL = "";
		GridData.IsAllowSelected = false;
		GridData.IsUseColumnColor = false;
		GridData.KeyField = "";
		((ControlBase)GridData).LinkType = (emLinkType)0;
		((Control)GridData).Location = new Point(0, 125);
		((Control)GridData).Margin = new Padding(2);
		((Control)GridData).Name = "GridData";
		((ControlBase)GridData).NetInfo = "";
		((ControlBase)GridData).RemoteDataType = "";
		((ControlBase)GridData).RemoteUserGuid = "";
		GridData.ShowCaption = false;
		((Control)GridData).Size = new Size(884, 287);
		((ControlBase)GridData).SysDate = new DateTime(0L);
		((Control)GridData).TabIndex = 92;
		GridData.TipCaption = "";
		((Control)GridData).Visible = false;
		((Control)panel3).Controls.Add((Control)(object)label6);
		((Control)panel3).Controls.Add((Control)(object)txt执业人员代码);
		((Control)panel3).Controls.Add((Control)(object)label5);
		((Control)panel3).Controls.Add((Control)(object)txt执业人员姓名);
		((Control)panel3).Controls.Add((Control)(object)cmb人员证件类型);
		((Control)panel3).Controls.Add((Control)(object)label4);
		((Control)panel3).Controls.Add((Control)(object)cmb执业人员分类);
		((Control)panel3).Controls.Add((Control)(object)label3);
		((Control)panel3).Controls.Add((Control)(object)btnQuery);
		((Control)panel3).Controls.Add((Control)(object)label20);
		((Control)panel3).Controls.Add((Control)(object)txt证件号码);
		((Control)panel3).Controls.Add((Control)(object)btnExit);
		((Control)panel3).Dock = (DockStyle)1;
		((Control)panel3).Location = new Point(0, 0);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(884, 125);
		((Control)panel3).TabIndex = 91;
		((Control)label6).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label6).Location = new Point(16, 79);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(93, 23);
		((Control)label6).TabIndex = 110;
		((Control)label6).Text = "执业人员代码";
		label6.TextAlign = (ContentAlignment)16;
		((Control)txt执业人员代码).ForeColor = Color.Red;
		((Control)txt执业人员代码).Location = new Point(115, 81);
		((Control)txt执业人员代码).Name = "txt执业人员代码";
		((Control)txt执业人员代码).Size = new Size(187, 21);
		((Control)txt执业人员代码).TabIndex = 111;
		((Control)label5).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label5).Location = new Point(324, 47);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(93, 23);
		((Control)label5).TabIndex = 108;
		((Control)label5).Text = "执业人员姓名";
		label5.TextAlign = (ContentAlignment)16;
		((Control)txt执业人员姓名).ForeColor = Color.Red;
		((Control)txt执业人员姓名).Location = new Point(423, 49);
		((Control)txt执业人员姓名).Name = "txt执业人员姓名";
		((Control)txt执业人员姓名).Size = new Size(187, 21);
		((Control)txt执业人员姓名).TabIndex = 109;
		cmb人员证件类型.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmb人员证件类型).FormattingEnabled = true;
		((Control)cmb人员证件类型).Location = new Point(423, 18);
		((Control)cmb人员证件类型).Name = "cmb人员证件类型";
		((Control)cmb人员证件类型).Size = new Size(187, 20);
		((Control)cmb人员证件类型).TabIndex = 107;
		((Control)label4).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(324, 17);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(93, 30);
		((Control)label4).TabIndex = 106;
		((Control)label4).Text = "人员证件类型";
		label4.TextAlign = (ContentAlignment)16;
		cmb执业人员分类.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmb执业人员分类).FormattingEnabled = true;
		((Control)cmb执业人员分类).Location = new Point(115, 17);
		((Control)cmb执业人员分类).Name = "cmb执业人员分类";
		((Control)cmb执业人员分类).Size = new Size(187, 20);
		((Control)cmb执业人员分类).TabIndex = 105;
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(16, 15);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(93, 23);
		((Control)label3).TabIndex = 104;
		((Control)label3).Text = "执业人员分类";
		label3.TextAlign = (ContentAlignment)16;
		((Control)btnQuery).Location = new Point(625, 47);
		((Control)btnQuery).Name = "btnQuery";
		((Control)btnQuery).Size = new Size(67, 23);
		((Control)btnQuery).TabIndex = 101;
		((Control)btnQuery).Text = "查询";
		((ButtonBase)btnQuery).UseVisualStyleBackColor = true;
		((Control)btnQuery).Click += btnQuery_Click;
		((Control)label20).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label20).Location = new Point(16, 47);
		((Control)label20).Name = "label20";
		((Control)label20).Size = new Size(77, 23);
		((Control)label20).TabIndex = 93;
		((Control)label20).Text = "证件号码";
		label20.TextAlign = (ContentAlignment)16;
		((Control)txt证件号码).ForeColor = Color.Red;
		((Control)txt证件号码).Location = new Point(115, 49);
		((Control)txt证件号码).Name = "txt证件号码";
		((Control)txt证件号码).Size = new Size(187, 21);
		((Control)txt证件号码).TabIndex = 94;
		((Control)btnExit).Location = new Point(698, 47);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExit).Click += btnExit_Click;
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 412);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(884, 38);
		((Control)panel5).TabIndex = 90;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(884, 450);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)GridData);
		((Control)this).Controls.Add((Control)(object)panel3);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "frm医执人员信息查询5102";
		((Control)this).Text = "医执人员信息查询5102";
		((Control)panel3).ResumeLayout(false);
		((Control)panel3).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
