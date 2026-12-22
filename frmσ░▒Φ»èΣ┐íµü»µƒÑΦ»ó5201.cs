using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm就诊信息查询5201 : Form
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

	private Label label3;

	private TextBox txtRecCode;

	private Label label4;

	private TextBox txtPersonCBD;

	private Button btn诊断信息查询5202;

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

	public string MedType
	{
		set
		{
			((ListControl)cmbMedType).SelectedValue = value;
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

	public frm就诊信息查询5201(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, InsureClient ClientYB)
	{
		InitializeComponent();
		this.objAccesser = objAccesser;
		this.objSystemProfile = objSystemProfile;
		this.objLogInfo = objLogInfo;
		this.ClientYB = ClientYB;
	}

	public bool FormLoad()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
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
		return true;
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((Control)btn诊断信息查询5202).Enabled = false;
		if (!ClientYB.就诊信息查询_5201(((Control)txtPersonNo).Text, ((ListControl)cmbMedType).SelectedValue.ToString(), txtBeginDate.Value.ToString("yyyy-MM-dd"), txtEndDate.Value.ToString("yyyy-MM-dd"), ((Control)txtRecCode).Text))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		string text = "";
		string text2 = "";
		text = "人员证件类型,性别,民族,险种类型,人员类别,医疗救助对象标志,公务员标志,就诊凭证类型,医疗类别";
		text2 = "psn_cert_type,gend,naty,insutype,psn_type,maf_psn_flag,cvlserv_flag,mdtrt_cert_type,med_type".ToString().ToUpper();
		DataTable table = DictionaryUtils.ZYDictionary(dataSet.Tables[0], text, text2, DicData);
		dataSet.Tables.Clear();
		dataSet.Tables.Add(table);
		((CollectionBase)(object)((ColumnView)GridData.advGridView).Columns).Clear();
		GridData.BoundToDataSet(dataSet, dataSet.Tables[0].TableName);
		GridData.advGridView.BestFitColumns();
		((Control)GridData).Visible = true;
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			((Control)btn诊断信息查询5202).Enabled = true;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void btn诊断信息查询5202_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)GridData.advGridView).GetDataRow(((ColumnView)GridData.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("未选择查询的记录", "系统提示");
			return;
		}
		if (!ClientYB.诊断信息查询_5202(dataRow["人员编号"].ToString(), dataRow["就诊ID"].ToString()))
		{
			MessageBox.Show(ClientYB.ErrorMsg, "系统提示");
			return;
		}
		DataSet dataSet = ClientYB.dsReturn.Copy();
		ShowGrid.BestFitAllColumns = "1";
		ShowGrid.Display("1", "诊断信息查询_5202", dataSet);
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
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected Obj, but got Unknown
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Expected Obj, but got Unknown
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Expected Obj, but got Unknown
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Expected Obj, but got Unknown
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Expected Obj, but got Unknown
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Expected Obj, but got Unknown
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Expected Obj, but got Unknown
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Expected Obj, but got Unknown
		GridData = new BrowGrid();
		panel3 = new Panel();
		btn诊断信息查询5202 = new Button();
		label4 = new Label();
		txtPersonCBD = new TextBox();
		label3 = new Label();
		txtRecCode = new TextBox();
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
		((Control)GridData).Location = new Point(0, 105);
		((Control)GridData).Margin = new Padding(2);
		((Control)GridData).Name = "GridData";
		((ControlBase)GridData).NetInfo = "";
		((ControlBase)GridData).RemoteDataType = "";
		((ControlBase)GridData).RemoteUserGuid = "";
		GridData.ShowCaption = false;
		((Control)GridData).Size = new Size(1034, 307);
		((ControlBase)GridData).SysDate = new DateTime(0L);
		((Control)GridData).TabIndex = 92;
		GridData.TipCaption = "";
		((Control)GridData).Visible = false;
		((Control)panel3).Controls.Add((Control)(object)btn诊断信息查询5202);
		((Control)panel3).Controls.Add((Control)(object)label4);
		((Control)panel3).Controls.Add((Control)(object)txtPersonCBD);
		((Control)panel3).Controls.Add((Control)(object)label3);
		((Control)panel3).Controls.Add((Control)(object)txtRecCode);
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
		((Control)panel3).Size = new Size(1034, 105);
		((Control)panel3).TabIndex = 91;
		((Control)btn诊断信息查询5202).Enabled = false;
		((Control)btn诊断信息查询5202).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btn诊断信息查询5202).ForeColor = Color.Red;
		((Control)btn诊断信息查询5202).Location = new Point(771, 49);
		((Control)btn诊断信息查询5202).Name = "btn诊断信息查询5202";
		((Control)btn诊断信息查询5202).Size = new Size(138, 23);
		((Control)btn诊断信息查询5202).TabIndex = 118;
		((Control)btn诊断信息查询5202).Text = "诊断信息查询(5202)";
		((ButtonBase)btn诊断信息查询5202).TextAlign = (ContentAlignment)1;
		((ButtonBase)btn诊断信息查询5202).UseVisualStyleBackColor = true;
		((Control)btn诊断信息查询5202).Click += btn诊断信息查询5202_Click;
		((Control)label4).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).Location = new Point(9, 69);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(100, 23);
		((Control)label4).TabIndex = 108;
		((Control)label4).Text = "参保地医保区划";
		label4.TextAlign = (ContentAlignment)16;
		((Control)txtPersonCBD).ForeColor = Color.Red;
		((Control)txtPersonCBD).Location = new Point(115, 71);
		((Control)txtPersonCBD).Name = "txtPersonCBD";
		((Control)txtPersonCBD).Size = new Size(143, 21);
		((Control)txtPersonCBD).TabIndex = 109;
		((Control)label3).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(12, 42);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(53, 23);
		((Control)label3).TabIndex = 104;
		((Control)label3).Text = "就诊ID";
		label3.TextAlign = (ContentAlignment)16;
		((Control)txtRecCode).ForeColor = Color.Red;
		((Control)txtRecCode).Location = new Point(71, 43);
		((Control)txtRecCode).Name = "txtRecCode";
		((Control)txtRecCode).Size = new Size(187, 21);
		((Control)txtRecCode).TabIndex = 105;
		((Control)txtEndDate).Location = new Point(324, 44);
		((Control)txtEndDate).Name = "txtEndDate";
		((Control)txtEndDate).Size = new Size(187, 21);
		((Control)txtEndDate).TabIndex = 103;
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(265, 41);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(55, 23);
		((Control)label2).TabIndex = 102;
		((Control)label2).Text = "结束时间";
		label2.TextAlign = (ContentAlignment)16;
		((Control)btnQuery).Location = new Point(769, 20);
		((Control)btnQuery).Name = "btnQuery";
		((Control)btnQuery).Size = new Size(67, 23);
		((Control)btnQuery).TabIndex = 101;
		((Control)btnQuery).Text = "查询";
		((ButtonBase)btnQuery).UseVisualStyleBackColor = true;
		((Control)btnQuery).Click += btnQuery_Click;
		((Control)txtBeginDate).Location = new Point(324, 17);
		((Control)txtBeginDate).Name = "txtBeginDate";
		((Control)txtBeginDate).Size = new Size(187, 21);
		((Control)txtBeginDate).TabIndex = 100;
		((Control)label7).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(265, 14);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(55, 23);
		((Control)label7).TabIndex = 99;
		((Control)label7).Text = "开始时间";
		label7.TextAlign = (ContentAlignment)16;
		cmbMedType.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmbMedType).FormattingEnabled = true;
		((Control)cmbMedType).Location = new Point(576, 20);
		((Control)cmbMedType).Name = "cmbMedType";
		((Control)cmbMedType).Size = new Size(187, 20);
		((Control)cmbMedType).TabIndex = 98;
		((Control)label1).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(516, 17);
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
		((Control)btnExit).Location = new Point(842, 20);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExit).Click += btnExit_Click;
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 412);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(1034, 38);
		((Control)panel5).TabIndex = 90;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1034, 450);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)GridData);
		((Control)this).Controls.Add((Control)(object)panel3);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "frm就诊信息查询5201";
		((Control)this).Text = "就诊信息查询5201";
		((Control)panel3).ResumeLayout(false);
		((Control)panel3).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
