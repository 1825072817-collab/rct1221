using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm配送信息上传7205 : Form
{
	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient ClientYB = null;

	private DataSet DataSource = new DataSet();

	private IContainer components = null;

	private BrowGrid GridData;

	private Panel panel3;

	private Panel panel5;

	private Button btnExit;

	private Button btn数据加载;

	private DateTimePicker txtBeginDate;

	private Label label7;

	private DateTimePicker txtEndDate;

	private Label label2;

	private ComboBox cmbInsureType;

	private Label label9;

	private Button btn上传;

	public frm配送信息上传7205(AuxAccesser dbLocalHelper, MedPOSAccesser dbHelper, InsureClient ClientYB)
	{
		InitializeComponent();
		this.ClientYB = ClientYB;
		txtBeginDate.Value = DateTime.Now;
		txtEndDate.Value = DateTime.Now;
		this.dbLocalHelper = dbLocalHelper;
		this.dbHelper = dbHelper;
	}

	public bool BindingData()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!dbLocalHelper.配送信息上传_7205(txtBeginDate.Value.ToString("yyyy-MM-dd"), txtEndDate.Value.ToString("yyyy-MM-dd")))
		{
			MessageBox.Show(dbLocalHelper.ErrorMsg, "系统提示");
			return false;
		}
		DataSource = (DataSet)dbLocalHelper.ReturnHash["Data"];
		GridData.BoundToDataSet(DataSource, DataSource.Tables[0].TableName);
		GridData.advGridView.BestFitColumns();
		if (!((Control)GridData).Visible)
		{
			((Control)GridData).Visible = true;
		}
		return true;
	}

	private void btn数据加载_Click(object sender, EventArgs e)
	{
		((Control)btn上传).Enabled = false;
		if (BindingData())
		{
			((Control)btn上传).Enabled = true;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void btn上传_Click(object sender, EventArgs e)
	{
		if (!GridUtils.CheckSelectedRows("电子处方配送数据选择", GridData.advGridView))
		{
			return;
		}
		DataTable dataTable = GridUtils.ImportSelectedRows(GridData.advGridView);
		foreach (DataRow row in dataTable.Rows)
		{
			if (!ERXUtils.配送信息上传_7205(row["单据编号"].ToString(), row["医保处方编号"].ToString(), row["配送业务编号"].ToString(), row["配送地址"].ToString(), row["配送距离"].ToString(), row["配送企业编码"].ToString(), row["配送企业名称"].ToString(), row["配送员证件类型"].ToString(), row["配送员证件编号"].ToString(), row["配送员姓名"].ToString(), row["配送员电话"].ToString(), row["状态编码"].ToString(), row["状态名称"].ToString(), row["状态描述"].ToString(), row["状态描述变更时间"].ToString(), row["配送员当前经度"].ToString(), row["配送员当前维度"].ToString(), row["配送员经纬度编码类型"].ToString(), dbLocalHelper, ClientYB))
			{
				break;
			}
		}
		BindingData();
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
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Expected Obj, but got Unknown
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Expected Obj, but got Unknown
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Expected Obj, but got Unknown
		GridData = new BrowGrid();
		panel3 = new Panel();
		btn上传 = new Button();
		txtEndDate = new DateTimePicker();
		label2 = new Label();
		btn数据加载 = new Button();
		txtBeginDate = new DateTimePicker();
		label7 = new Label();
		cmbInsureType = new ComboBox();
		label9 = new Label();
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
		((Control)GridData).Location = new Point(0, 47);
		((Control)GridData).Margin = new Padding(2);
		((Control)GridData).Name = "GridData";
		((ControlBase)GridData).NetInfo = "";
		((ControlBase)GridData).RemoteDataType = "";
		((ControlBase)GridData).RemoteUserGuid = "";
		GridData.ShowCaption = false;
		((Control)GridData).Size = new Size(900, 374);
		((ControlBase)GridData).SysDate = new DateTime(0L);
		((Control)GridData).TabIndex = 92;
		GridData.TipCaption = "";
		((Control)GridData).Visible = false;
		((Control)panel3).Controls.Add((Control)(object)btn上传);
		((Control)panel3).Controls.Add((Control)(object)txtEndDate);
		((Control)panel3).Controls.Add((Control)(object)label2);
		((Control)panel3).Controls.Add((Control)(object)btn数据加载);
		((Control)panel3).Controls.Add((Control)(object)txtBeginDate);
		((Control)panel3).Controls.Add((Control)(object)label7);
		((Control)panel3).Controls.Add((Control)(object)cmbInsureType);
		((Control)panel3).Controls.Add((Control)(object)label9);
		((Control)panel3).Controls.Add((Control)(object)btnExit);
		((Control)panel3).Dock = (DockStyle)1;
		((Control)panel3).Location = new Point(0, 0);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(900, 47);
		((Control)panel3).TabIndex = 91;
		((Control)btn上传).Enabled = false;
		((Control)btn上传).Location = new Point(477, 12);
		((Control)btn上传).Name = "btn上传";
		((Control)btn上传).Size = new Size(67, 23);
		((Control)btn上传).TabIndex = 104;
		((Control)btn上传).Text = "上传";
		((ButtonBase)btn上传).UseVisualStyleBackColor = true;
		((Control)btn上传).Click += btn上传_Click;
		((Control)txtEndDate).Location = new Point(278, 12);
		((Control)txtEndDate).Name = "txtEndDate";
		((Control)txtEndDate).Size = new Size(110, 21);
		((Control)txtEndDate).TabIndex = 103;
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(208, 11);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(55, 23);
		((Control)label2).TabIndex = 102;
		((Control)label2).Text = "结束日期";
		label2.TextAlign = (ContentAlignment)16;
		((Control)btn数据加载).Location = new Point(404, 12);
		((Control)btn数据加载).Name = "btn数据加载";
		((Control)btn数据加载).Size = new Size(67, 23);
		((Control)btn数据加载).TabIndex = 101;
		((Control)btn数据加载).Text = " 加载";
		((ButtonBase)btn数据加载).UseVisualStyleBackColor = true;
		((Control)btn数据加载).Click += btn数据加载_Click;
		((Control)txtBeginDate).Location = new Point(76, 12);
		((Control)txtBeginDate).Name = "txtBeginDate";
		((Control)txtBeginDate).Size = new Size(126, 21);
		((Control)txtBeginDate).TabIndex = 100;
		((Control)label7).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(17, 11);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(55, 23);
		((Control)label7).TabIndex = 99;
		((Control)label7).Text = "起始日期";
		label7.TextAlign = (ContentAlignment)16;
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
		((Control)btnExit).Location = new Point(550, 12);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(67, 23);
		((Control)btnExit).TabIndex = 84;
		((Control)btnExit).Text = "退出";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnExit).Click += btnExit_Click;
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 421);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(900, 38);
		((Control)panel5).TabIndex = 90;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(900, 459);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)GridData);
		((Control)this).Controls.Add((Control)(object)panel3);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "frm配送信息上传7205";
		((Control)this).Text = "配送信息上传7205";
		((Control)panel3).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
