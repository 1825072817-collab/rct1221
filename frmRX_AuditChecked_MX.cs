using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frmRX_AuditChecked_MX : Form
{
	public Dictionary<string, string> RXParaList = new Dictionary<string, string>();

	public string PSN_Name = "";

	public string PSN_CertNo = "";

	public DataSet dsRecord = new DataSet();

	private IContainer components = null;

	private BrowGrid Grid_RX;

	private Panel panel4;

	private TextBox txt_PSN_CertNo;

	private Label label1;

	private Button btn_Confirm;

	private TextBox txt_PSN_Name;

	private Label label6;

	private Button btn_RX_Query;

	private Panel panel5;

	public frmRX_AuditChecked_MX(string PSN_Name, string PSN_CertNo, DataSet DS)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		InitializeComponent();
		((Control)txt_PSN_Name).Text = PSN_Name;
		((Control)txt_PSN_CertNo).Text = PSN_CertNo;
		((Control)btn_RX_Query).Click += Btn_RX_Query_Click;
		((Control)txt_PSN_Name).KeyDown += Txt_SqlWhere_KeyDown;
		((Control)btn_Confirm).Click += Btn_Confirm_Click;
		dsRecord = DS;
	}

	private void Btn_Confirm_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = ((ColumnView)Grid_RX.advGridView).GetDataRow(((ColumnView)Grid_RX.advGridView).FocusedRowHandle);
		if (dataRow == null)
		{
			MessageBox.Show("未选择任何患者处方！", "系统提示");
			return;
		}
		RXParaList.Clear();
		RXParaList.Add("医保处方启用标志", "1");
		RXParaList.Add("医保处方患者姓名", dataRow["患者姓名"].ToString());
		RXParaList.Add("医保处方授权编号", dataRow["医保处方授权编号"].ToString());
		RXParaList.Add("医保处方编号", dataRow["医保处方编号"].ToString());
		RXParaList.Add("处方签名验签流水号", dataRow["处方签名验签流水号"].ToString());
		RXParaList.Add("处方审核业务流水号", dataRow["处方审核业务流水号"].ToString());
		RXParaList.Add("主诊断代码", dataRow["主诊断代码"].ToString());
		RXParaList.Add("主诊断名称", dataRow["主诊断名称"].ToString());
		RXParaList.Add("病种编码", dataRow["病种编码"].ToString());
		RXParaList.Add("病种名称", dataRow["病种名称"].ToString());
		RXParaList.Add("医疗类别", dataRow["医疗类别"].ToString());
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}

	private void Txt_SqlWhere_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)e.KeyCode == 13)
		{
			BindData();
		}
	}

	private bool BindData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (dsRecord == null)
		{
			MessageBox.Show("未查询到患者电子处方！", "系统提示");
			return false;
		}
		Grid_RX.BoundToDataSet(dsRecord, dsRecord.Tables[0].TableName);
		if (!((Control)Grid_RX).Visible)
		{
			((Control)Grid_RX).Visible = true;
		}
		if (dsRecord.Tables[0].Rows.Count <= 500)
		{
			Grid_RX.advGridView.BestFitColumns();
		}
		return true;
	}

	private void Btn_RX_Query_Click(object sender, EventArgs e)
	{
		BindData();
		((Control)btn_Confirm).Enabled = true;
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
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Grid_RX = new BrowGrid();
		panel4 = new Panel();
		txt_PSN_CertNo = new TextBox();
		label1 = new Label();
		btn_Confirm = new Button();
		txt_PSN_Name = new TextBox();
		label6 = new Label();
		btn_RX_Query = new Button();
		panel5 = new Panel();
		((Control)panel4).SuspendLayout();
		((Control)this).SuspendLayout();
		((ControlBase)Grid_RX).CtrlObject = null;
		((Control)Grid_RX).Dock = (DockStyle)5;
		((ControlBase)Grid_RX).FacadeURL = "";
		Grid_RX.IsAllowSelected = false;
		Grid_RX.IsUseColumnColor = false;
		Grid_RX.KeyField = "";
		((ControlBase)Grid_RX).LinkType = (emLinkType)0;
		((Control)Grid_RX).Location = new Point(0, 42);
		((Control)Grid_RX).Margin = new Padding(2);
		((Control)Grid_RX).Name = "Grid_RX";
		((ControlBase)Grid_RX).NetInfo = "";
		((ControlBase)Grid_RX).RemoteDataType = "";
		((ControlBase)Grid_RX).RemoteUserGuid = "";
		Grid_RX.ShowCaption = false;
		((Control)Grid_RX).Size = new Size(800, 370);
		((ControlBase)Grid_RX).SysDate = new DateTime(0L);
		((Control)Grid_RX).TabIndex = 94;
		Grid_RX.TipCaption = "";
		((Control)Grid_RX).Visible = false;
		((Control)panel4).Controls.Add((Control)(object)txt_PSN_CertNo);
		((Control)panel4).Controls.Add((Control)(object)label1);
		((Control)panel4).Controls.Add((Control)(object)btn_Confirm);
		((Control)panel4).Controls.Add((Control)(object)txt_PSN_Name);
		((Control)panel4).Controls.Add((Control)(object)label6);
		((Control)panel4).Controls.Add((Control)(object)btn_RX_Query);
		((Control)panel4).Dock = (DockStyle)1;
		((Control)panel4).Location = new Point(0, 0);
		((Control)panel4).Name = "panel4";
		((Control)panel4).Size = new Size(800, 42);
		((Control)panel4).TabIndex = 93;
		((Control)txt_PSN_CertNo).Enabled = false;
		((Control)txt_PSN_CertNo).Location = new Point(272, 9);
		((Control)txt_PSN_CertNo).Name = "txt_PSN_CertNo";
		((Control)txt_PSN_CertNo).Size = new Size(187, 21);
		((Control)txt_PSN_CertNo).TabIndex = 95;
		((Control)label1).Location = new Point(183, 7);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(83, 23);
		((Control)label1).TabIndex = 94;
		((Control)label1).Text = "身份证号码";
		label1.TextAlign = (ContentAlignment)16;
		((Control)btn_Confirm).Enabled = false;
		((Control)btn_Confirm).Location = new Point(541, 7);
		((Control)btn_Confirm).Name = "btn_Confirm";
		((Control)btn_Confirm).Size = new Size(70, 23);
		((Control)btn_Confirm).TabIndex = 93;
		((Control)btn_Confirm).Text = "选择";
		((ButtonBase)btn_Confirm).UseVisualStyleBackColor = true;
		((Control)txt_PSN_Name).Enabled = false;
		((Control)txt_PSN_Name).Location = new Point(49, 9);
		((Control)txt_PSN_Name).Name = "txt_PSN_Name";
		((Control)txt_PSN_Name).Size = new Size(126, 21);
		((Control)txt_PSN_Name).TabIndex = 92;
		((Control)label6).Location = new Point(9, 7);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(34, 23);
		((Control)label6).TabIndex = 91;
		((Control)label6).Text = "姓名";
		label6.TextAlign = (ContentAlignment)16;
		((Control)btn_RX_Query).Location = new Point(465, 7);
		((Control)btn_RX_Query).Name = "btn_RX_Query";
		((Control)btn_RX_Query).Size = new Size(70, 23);
		((Control)btn_RX_Query).TabIndex = 87;
		((Control)btn_RX_Query).Text = "查询";
		((ButtonBase)btn_RX_Query).UseVisualStyleBackColor = true;
		((Control)panel5).Dock = (DockStyle)2;
		((Control)panel5).Location = new Point(0, 412);
		((Control)panel5).Name = "panel5";
		((Control)panel5).Size = new Size(800, 38);
		((Control)panel5).TabIndex = 92;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(800, 450);
		((Control)this).Controls.Add((Control)(object)Grid_RX);
		((Control)this).Controls.Add((Control)(object)panel4);
		((Control)this).Controls.Add((Control)(object)panel5);
		((Control)this).Name = "frmRX_AuditChecked_MX";
		((Control)this).Text = "【下载-》审核-》上传】处方查询";
		((Control)panel4).ResumeLayout(false);
		((Control)panel4).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
