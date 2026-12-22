using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm明细审核事前事中服务 : Form
{
	public string Msg = "";

	private IContainer components = null;

	private Button btnCancel;

	private Button btnConfirm;

	private TextBox txtReason;

	private Label label1;

	private TextBox txt_Info;

	public frm明细审核事前事中服务()
	{
		InitializeComponent();
	}

	public bool LoadFrom(DataSet MxshSet)
	{
		string text = string.Empty;
		for (int i = 0; i < MxshSet.Tables.Count; i++)
		{
			text = text + MxshSet.Tables["违规信息"].Rows[i]["规则名称"].ToString() + "\n";
			text = text + MxshSet.Tables["违规信息"].Rows[i]["违规内容"].ToString() + "\n";
		}
		((Control)txt_Info).Text = text;
		return true;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
		((Form)this).Close();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(((Control)txtReason).Text))
		{
			MessageBox.Show("继续结算，请输入处理原因。");
		}
		Msg = ((Control)txtReason).Text;
		((Form)this).DialogResult = (DialogResult)1;
	}

	private void frm明细审核事前事中服务_Load(object sender, EventArgs e)
	{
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
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		btnCancel = new Button();
		btnConfirm = new Button();
		txtReason = new TextBox();
		label1 = new Label();
		txt_Info = new TextBox();
		((Control)this).SuspendLayout();
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).ForeColor = Color.Black;
		((Control)btnCancel).Location = new Point(537, 290);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 3;
		((Control)btnCancel).Text = "取消结算";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		btnConfirm.DialogResult = (DialogResult)2;
		((Control)btnConfirm).ForeColor = Color.Black;
		((Control)btnConfirm).Location = new Point(449, 290);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(75, 23);
		((Control)btnConfirm).TabIndex = 2;
		((Control)btnConfirm).Text = "继续结算";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)txtReason).Location = new Point(7, 187);
		((Control)txtReason).Margin = new Padding(2);
		((TextBoxBase)txtReason).Multiline = true;
		((Control)txtReason).Name = "txtReason";
		((Control)txtReason).Size = new Size(605, 98);
		((Control)txtReason).TabIndex = 5;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(9, 165);
		((Control)label1).Margin = new Padding(2, 0, 2, 0);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(161, 12);
		((Control)label1).TabIndex = 6;
		((Control)label1).Text = "处理原因（继续结算必填）：";
		((Control)txt_Info).Location = new Point(13, 13);
		((TextBoxBase)txt_Info).Multiline = true;
		((Control)txt_Info).Name = "txt_Info";
		((Control)txt_Info).Size = new Size(599, 149);
		((Control)txt_Info).TabIndex = 7;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(617, 325);
		((Control)this).Controls.Add((Control)(object)txt_Info);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)txtReason);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm);
		((Control)this).ForeColor = Color.Red;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm明细审核事前事中服务";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "事前事中提醒";
		((Form)this).Load += frm明细审核事前事中服务_Load;
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
