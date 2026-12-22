using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm单笔结算下载参数 : Form
{
	private IContainer components = null;

	private Button btnCancel;

	private Button btnConfirm;

	private GroupBox groupBox1;

	private TextBox txt人员编号;

	private Label label1;

	private TextBox txt就诊ID;

	private Label label2;

	private TextBox txt结算ID;

	private Label label3;

	private Label label7;

	private TextBox txtPersonCBD;

	public string 人员编号 => ((Control)txt人员编号).Text;

	public string 就诊ID => ((Control)txt就诊ID).Text;

	public string 结算ID => ((Control)txt结算ID).Text;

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

	public frm单笔结算下载参数()
	{
		InitializeComponent();
		((Form)this).Load += frm单笔结算下载参数_Load;
	}

	private void frm单笔结算下载参数_Load(object sender, EventArgs e)
	{
		((ContainerControl)this).ActiveControl = (Control)(object)txt人员编号;
		((Control)txt人员编号).Focus();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (人员编号.ToString().Trim() == "")
		{
			MessageBox.Show("人员编号没有输入！", "系统提示");
			return;
		}
		if (就诊ID.ToString().Trim() == "")
		{
			MessageBox.Show("就诊ID没有输入！", "系统提示");
			return;
		}
		if (结算ID.ToString().Trim() == "")
		{
			MessageBox.Show("结算ID没有输入！", "系统提示");
			return;
		}
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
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
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected Obj, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Expected Obj, but got Unknown
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Expected Obj, but got Unknown
		btnCancel = new Button();
		btnConfirm = new Button();
		groupBox1 = new GroupBox();
		txt人员编号 = new TextBox();
		label1 = new Label();
		txt就诊ID = new TextBox();
		label2 = new Label();
		txt结算ID = new TextBox();
		label3 = new Label();
		label7 = new Label();
		txtPersonCBD = new TextBox();
		((Control)this).SuspendLayout();
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).Location = new Point(280, 188);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 3;
		((Control)btnCancel).Text = "取消";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		btnConfirm.DialogResult = (DialogResult)2;
		((Control)btnConfirm).Location = new Point(199, 188);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(75, 23);
		((Control)btnConfirm).TabIndex = 0;
		((Control)btnConfirm).Text = "确定";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)groupBox1).Location = new Point(-4, 168);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1000, 5);
		((Control)groupBox1).TabIndex = 6;
		groupBox1.TabStop = false;
		((Control)txt人员编号).Location = new Point(128, 32);
		((TextBoxBase)txt人员编号).Multiline = true;
		((Control)txt人员编号).Name = "txt人员编号";
		((Control)txt人员编号).Size = new Size(235, 23);
		((Control)txt人员编号).TabIndex = 0;
		((Control)label1).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(40, 32);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(82, 23);
		((Control)label1).TabIndex = 4;
		((Control)label1).Text = "人员编号";
		label1.TextAlign = (ContentAlignment)16;
		((Control)txt就诊ID).Location = new Point(128, 92);
		((TextBoxBase)txt就诊ID).Multiline = true;
		((Control)txt就诊ID).Name = "txt就诊ID";
		((Control)txt就诊ID).Size = new Size(235, 23);
		((Control)txt就诊ID).TabIndex = 7;
		((Control)label2).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(40, 92);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(82, 23);
		((Control)label2).TabIndex = 8;
		((Control)label2).Text = "就诊ID";
		label2.TextAlign = (ContentAlignment)16;
		((Control)txt结算ID).Location = new Point(128, 121);
		((TextBoxBase)txt结算ID).Multiline = true;
		((Control)txt结算ID).Name = "txt结算ID";
		((Control)txt结算ID).Size = new Size(235, 23);
		((Control)txt结算ID).TabIndex = 9;
		((Control)label3).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(40, 121);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(82, 23);
		((Control)label3).TabIndex = 10;
		((Control)label3).Text = "结算ID";
		label3.TextAlign = (ContentAlignment)16;
		((Control)label7).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(22, 59);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(100, 23);
		((Control)label7).TabIndex = 108;
		((Control)label7).Text = "参保地医保区划";
		label7.TextAlign = (ContentAlignment)16;
		((Control)txtPersonCBD).ForeColor = Color.Red;
		((Control)txtPersonCBD).Location = new Point(128, 61);
		((Control)txtPersonCBD).Name = "txtPersonCBD";
		((Control)txtPersonCBD).Size = new Size(235, 21);
		((Control)txtPersonCBD).TabIndex = 109;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(430, 236);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)label7);
		((Control)this).Controls.Add((Control)(object)txtPersonCBD);
		((Control)this).Controls.Add((Control)(object)txt结算ID);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)txt就诊ID);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)txt人员编号);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm单笔结算下载参数";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "结算参数";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
