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

public class frm人员定点信息查询5302 : Form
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

	private TextBox txtPersonNo;

	private ComboBox cmbMedType;

	private Label label1;

	private Button btnQuery;

	private DateTimePicker txtBeginDate;

	private Label label7;

	private DateTimePicker txtEndDate;

	private Label label2;

	private ComboBox cmbInsureType;

	private Label label9;

	private ComboBox cmbApplyType;

	private Label label3;

	private Label label4;

	private TextBox txtPersonCBD;

	public string PersonNo
	{
		set
		{
			if (value.ToString().Trim() != "")
			{
				((Control)txtPersonNo).Text = value;
				((Control)txtPersonNo).Enabled = false;
			}
		}
	}

	public string PersonCBD
	{
		set
		{
			if (value.ToString().Trim() != "")
			{
				((Control)txtPersonCBD).Text = value;
				((Control)txtPersonCBD).Enabled = false;
			}
		}
	}

	public frm人员定点信息查询5302(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, InsureClient ClientYB)
	{
		InitializeComponent();
		this.objAccesser = objAccesser;
		this.objSystemProfile = objSystemProfile;
		this.objLogInfo = objLogInfo;
		this.ClientYB = ClientYB;
	}

	public bool FormLoad()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		txtBeginDate.Value = DateTime.Now;
		bool RetValue = false;
		DicData = DBUtils.GetDataItem("YBRomens广东省医保-数据字典", "YBKGDSSZ", objAccesser, objLogInfo, objSystemProfile, ref RetValue);
		if (!RetValue)
		{
			MessageBox.Show(DBUtils.ErrorMsg, "系统提示");
			return false;
		}
		DataSet dataItemMX = DBUtils.GetDataItemMX("INSUTYPE", DicData);
		cmbInsureType.DataSource = dataItemMX.Tables[0];
		((ListControl)cmbInsureType).DisplayMember = "DisplayMember";
		((ListControl)cmbInsureType).ValueMember = "ValueMember";
		((ListControl)cmbInsureType).SelectedIndex = 0;
		DataSet dataItemMX2 = DBUtils.GetDataItemMX("MED_TYPE", DicData);
		cmbMedType.DataSource = dataItemMX2.Tables[0];
		((ListControl)cmbMedType).DisplayMember = "DisplayMember";
		((ListControl)cmbMedType).ValueMember = "ValueMember";
		((ListControl)cmbMedType).SelectedIndex = 0;
		DataSet dataItemMX3 = DBUtils.GetDataItemMX("BIZ_APPY_TYPE", DicData);
		cmbApplyType.DataSource = dataItemMX3.Tables[0];
		((ListControl)cmbApplyType).DisplayMember = "DisplayMember";
		((ListControl)cmbApplyType).ValueMember = "ValueMember";
		((ListControl)cmbApplyType).SelectedIndex = -1;
		return true;
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		string 业务申请类型 = "";
		if (((ListControl)cmbApplyType).SelectedIndex >= 0)
		{
			业务申请类型 = ((ListControl)cmbApplyType).SelectedValue.ToString();
		}
		if (!ClientYB.人员定点信息查询_5302(((Control)txtPersonNo).Text, 业务申请类型))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		string text = "";
		string text2 = "";
		text = "险种类型";
		text2 = "insutype".ToString().ToUpper();
		DataTable table = DictionaryUtils.ZYDictionary(dataSet.Tables[0], text, text2, DicData);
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
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Expected Obj, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Expected Obj, but got Unknown
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Expected Obj, but got Unknown
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Expected Obj, but got Unknown
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Expected Obj, but got Unknown
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Expected Obj, but got Unknown
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Expected Obj, but got Unknown
		GridData = new BrowGrid();
		panel3 = new Panel();
		label4 = new Label();
		txtPersonCBD = new TextBox();
		cmbApplyType = new ComboBox();
		label3 = new Label();
		txtEndDate = new DateTimePicker();
		label2 = new Label();
		btnQuery = new Button();
		txtBeginDate = new DateTimePicker();
		label7 = new Label();
		cmbMedType = new ComboBox();
		label1 = new Label();
		cmbInsureType = new ComboBox();
		label9 = new Label();
		label20 = new Label();
		txtPersonNo = new TextBox();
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
		((Control)GridData).Location = new Point(0, 52);
		((Control)GridData).Margin = new Padding(2);
		((Control)GridData).Name = "GridData";
		((ControlBase)GridData).NetInfo = "";
		((ControlBase)GridData).RemoteDataType = "";
		((ControlBase)GridData).RemoteUserGuid = "";
		GridData.ShowCaption = false;
		((Control)GridData).Size = new Size(1149, 360);
		((ControlBase)GridData).SysDate = new DateTime(0L);
		((Control)GridData).TabIndex = 92;
		GridData.TipCaption = "";
		((Control)GridData).Visible = false;
		((Control)panel3).Controls.Add((Control)(object)label4);
		((Control)panel3).Controls.Add((Control)(object)txtPersonCBD);
		((Control)panel3).Controls.Add((Control)(object)cmbApplyType);
		((Control)panel3).Controls.Add((Control)(object)label3);
		((Control)panel3).Controls.Add((Control)(object)txtEndDate);
		((Control)panel3).Controls.Add((Control)(object)label2);
		((Control)panel3).Controls.Add((Control)(object)btnQuery);
		((Control)panel3).Controls.Add((Control)(object)txtBeginDate);
		((Control)panel3).Controls.Add((Control)(object)label7);
		((Control)panel3).Controls.Add((Control)(object)cmbMedType);
		((Control)panel3).Controls.Add((Control)(object)label1);
		((Control)panel3).Controls.Add((Control)(object)cmbInsureType);
		((Control)panel3).Controls.Add((Control)(object)label9);
		((Control)panel3).Controls.Add((Control)(object)label20);
		((Control)panel3).Controls.Add((Control)(object)txtPersonNo);
		((Control)panel3).Controls.Add((Control)(object)btnExit);
		((Control)panel3).Dock = (DockStyle)1;
		((Control)panel3).Location = new Point(0, 0);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(1149, 52);
		((Control)panel3).TabIndex = 91;
		((Control)label4).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(263, 15);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(100, 23);
		((Control)label4).TabIndex = 110;
		((Control)label4).Text = "参保地医保区划";
		label4.TextAlign = (ContentAlignment)16;
		((Control)txtPersonCBD).ForeColor = Color.Red;
		((Control)txtPersonCBD).Location = new Point(372, 18);
		((Control)txtPersonCBD).Name = "txtPersonCBD";
		((Control)txtPersonCBD).Size = new Size(159, 21);
		((Control)txtPersonCBD).TabIndex = 111;
		cmbApplyType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbApplyType).FormattingEnabled = true;
		((Control)cmbApplyType).Location = new Point(640, 18);
		((Control)cmbApplyType).Name = "cmbApplyType";
		((Control)cmbApplyType).Size = new Size(210, 20);
		((Control)cmbApplyType).TabIndex = 105;
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(537, 17);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(111, 23);
		((Control)label3).TabIndex = 104;
		((Control)label3).Text = "业务申请类型";
		label3.TextAlign = (ContentAlignment)16;
		((Control)txtEndDate).Location = new Point(575, 85);
		((Control)txtEndDate).Name = "txtEndDate";
		((Control)txtEndDate).Size = new Size(187, 21);
		((Control)txtEndDate).TabIndex = 103;
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(516, 82);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(55, 23);
		((Control)label2).TabIndex = 102;
		((Control)label2).Text = "结束时间";
		label2.TextAlign = (ContentAlignment)16;
		((Control)btnQuery).Anchor = (AnchorStyles)9;
		((Control)btnQuery).Location = new Point(870, 16);
		((Control)btnQuery).Name = "btnQuery";
		((Control)btnQuery).Size = new Size(67, 23);
		((Control)btnQuery).TabIndex = 101;
		((Control)btnQuery).Text = "查询";
		((ButtonBase)btnQuery).UseVisualStyleBackColor = true;
		((Control)btnQuery).Click += btnQuery_Click;
		((Control)txtBeginDate).Location = new Point(320, 85);
		((Control)txtBeginDate).Name = "txtBeginDate";
		((Control)txtBeginDate).Size = new Size(187, 21);
		((Control)txtBeginDate).TabIndex = 100;
		((Control)label7).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(261, 82);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(55, 23);
		((Control)label7).TabIndex = 99;
		((Control)label7).Text = "开始时间";
		label7.TextAlign = (ContentAlignment)16;
		cmbMedType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbMedType).FormattingEnabled = true;
		((Control)cmbMedType).Location = new Point(282, 126);
		((Control)cmbMedType).Name = "cmbMedType";
		((Control)cmbMedType).Size = new Size(187, 20);
		((Control)cmbMedType).TabIndex = 98;
		((Control)label1).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(222, 123);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(54, 23);
		((Control)label1).TabIndex = 97;
		((Control)label1).Text = "医疗类别";
		label1.TextAlign = (ContentAlignment)16;
		cmbInsureType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbInsureType).FormattingEnabled = true;
		((Control)cmbInsureType).Location = new Point(553, 126);
		((Control)cmbInsureType).Name = "cmbInsureType";
		((Control)cmbInsureType).Size = new Size(187, 20);
		((Control)cmbInsureType).TabIndex = 96;
		((Control)label9).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label9).Location = new Point(493, 123);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(54, 23);
		((Control)label9).TabIndex = 95;
		((Control)label9).Text = "险种类型";
		label9.TextAlign = (ContentAlignment)16;
		((Control)label20).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label20).Location = new Point(12, 15);
		((Control)label20).Name = "label20";
		((Control)label20).Size = new Size(53, 23);
		((Control)label20).TabIndex = 93;
		((Control)label20).Text = "人员编号";
		label20.TextAlign = (ContentAlignment)16;
		((Control)txtPersonNo).ForeColor = Color.Red;
		((Control)txtPersonNo).Location = new Point(71, 16);
		((Control)txtPersonNo).Name = "txtPersonNo";
		((Control)txtPersonNo).Size = new Size(187, 21);
		((Control)txtPersonNo).TabIndex = 94;
		((Control)btnExit).Anchor = (AnchorStyles)9;
		((Control)btnExit).Location = new Point(943, 16);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExit).Click += btnExit_Click;
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 412);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(1149, 38);
		((Control)panel5).TabIndex = 90;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1149, 450);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)GridData);
		((Control)this).Controls.Add((Control)(object)panel3);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "frm人员定点信息查询5302";
		((Control)this).Text = "人员定点信息查询5302";
		((Control)panel3).ResumeLayout(false);
		((Control)panel3).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
