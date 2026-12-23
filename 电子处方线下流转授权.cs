using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class 电子处方线下流转授权 : Form
{
	public string epcToken = "";

	public string authRxno = "";

	public string auth_circ_biz_sn = "";

	public string hi_rxno = "";

	private IContainer components = null;

	private Label lblRXType;

	private BrowGrid GridData;

	private Button btnCancel;

	private Button btnConfirm_线下;

	private GroupBox groupBox1;

	private Button btnConfirm_线上;

	public 电子处方线下流转授权(DataSet RXRecord, string Type)
	{
		InitializeComponent();
		GridData.BoundToDataSet(RXRecord, RXRecord.Tables[0].TableName);
		GridData.advGridView.BestFitColumns();
		((Control)btnCancel).Click += btnCancel_Click;
		((Control)btnConfirm_线下).Click += btnConfirm_线下_Click;
		((Control)btnConfirm_线上).Click += BtnConfirm_线上_Click;
		((Control)btnConfirm_线下).Visible = false;
		((Control)btnConfirm_线上).Visible = false;
		if (Type == "线上")
		{
			((Control)btnConfirm_线上).Visible = true;
			((ContainerControl)this).ActiveControl = (Control)(object)btnConfirm_线下;
			((Control)btnConfirm_线下).Focus();
		}
		else
		{
			((Control)btnConfirm_线下).Visible = true;
			((ContainerControl)this).ActiveControl = (Control)(object)btnConfirm_线下;
			((Control)btnConfirm_线下).Focus();
		}
	}

	private void BtnConfirm_线上_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)GridData.advGridView).GetDataRow(((ColumnView)GridData.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("未选择处方记录！", "系统提示");
			return;
		}
		hi_rxno = dataRow["医保处方号"].ToString();
		auth_circ_biz_sn = dataRow["线上流转业务流水号"].ToString();
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}

	private void frmRX_Select_Load(object sender, EventArgs e)
	{
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
		((Form)this).Close();
	}

	private void btnConfirm_线下_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)GridData.advGridView).GetDataRow(((ColumnView)GridData.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("未选择处方记录！", "系统提示");
			return;
		}
		epcToken = dataRow["电子处方访问令牌"].ToString();
		authRxno = dataRow["医保处方授权编号"].ToString();
		((Form)this).DialogResult = (DialogResult)1;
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
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		lblRXType = new Label();
		GridData = new BrowGrid();
		btnCancel = new Button();
		btnConfirm_线下 = new Button();
		groupBox1 = new GroupBox();
		btnConfirm_线上 = new Button();
		((Control)this).SuspendLayout();
		((Control)lblRXType).Font = new Font("宋体", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)lblRXType).ForeColor = Color.Red;
		((Control)lblRXType).Location = new Point(35, 236);
		((Control)lblRXType).Name = "lblRXType";
		((Control)lblRXType).Size = new Size(157, 31);
		((Control)lblRXType).TabIndex = 133;
		((Control)lblRXType).Text = "电子处方正试版";
		lblRXType.TextAlign = (ContentAlignment)16;
		((ControlBase)GridData).CtrlObject = null;
		((Control)GridData).Dock = (DockStyle)1;
		((ControlBase)GridData).FacadeURL = "";
		GridData.IsAllowSelected = false;
		GridData.IsUseColumnColor = false;
		GridData.KeyField = "";
		((ControlBase)GridData).LinkType = (emLinkType)0;
		((Control)GridData).Location = new Point(0, 0);
		((Control)GridData).Margin = new Padding(8, 8, 8, 8);
		((Control)GridData).Name = "GridData";
		((ControlBase)GridData).NetInfo = "";
		((ControlBase)GridData).RemoteDataType = "";
		((ControlBase)GridData).RemoteUserGuid = "";
		GridData.ShowCaption = false;
		((Control)GridData).Size = new Size(602, 212);
		((ControlBase)GridData).SysDate = new DateTime(0L);
		((Control)GridData).TabIndex = 132;
		GridData.TipCaption = "";
		((Control)btnCancel).Location = new Point(320, 243);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 130;
		((Control)btnCancel).Text = "取消";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnConfirm_线下).Location = new Point(239, 243);
		((Control)btnConfirm_线下).Name = "btnConfirm_线下";
		((Control)btnConfirm_线下).Size = new Size(75, 23);
		((Control)btnConfirm_线下).TabIndex = 129;
		((Control)btnConfirm_线下).Text = "确定";
		((ButtonBase)btnConfirm_线下).UseVisualStyleBackColor = true;
		((Control)groupBox1).Location = new Point(0, 212);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(800, 11);
		((Control)groupBox1).TabIndex = 131;
		groupBox1.TabStop = false;
		((Control)btnConfirm_线上).Location = new Point(401, 242);
		((Control)btnConfirm_线上).Name = "btnConfirm_线上";
		((Control)btnConfirm_线上).Size = new Size(75, 23);
		((Control)btnConfirm_线上).TabIndex = 134;
		((Control)btnConfirm_线上).Text = "确定";
		((ButtonBase)btnConfirm_线上).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(602, 292);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)btnConfirm_线上);
		((Control)this).Controls.Add((Control)(object)lblRXType);
		((Control)this).Controls.Add((Control)(object)GridData);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm_线下);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "电子处方线下流转授权";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "电子处方线下流转授权";
		((Control)this).ResumeLayout(false);
	}
}
