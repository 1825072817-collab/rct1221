using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm冲正交易参数 : Form
{
	private IContainer components = null;

	private Button btnCancel;

	private Button btnConfirm;

	private GroupBox groupBox1;

	private TextBox txt人员编号;

	private Label label1;

	private TextBox txt原报文MsgID;

	private Label label2;

	private TextBox txt原交易号码;

	private Label label3;

	private Label label4;

	private TextBox txt单据编号;

	private Label label5;

	private TextBox txt单据类型;

	private Label label6;

	private Label label7;

	private TextBox txtPersonCBD;

	public string 单据编号 => ((Control)txt单据编号).Text;

	public string 单据类型 => ((Control)txt单据类型).Text;

	public string 人员编号 => ((Control)txt人员编号).Text;

	public string 原报文MsgID => ((Control)txt原报文MsgID).Text;

	public string 原交易号码 => ((Control)txt原交易号码).Text;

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

	public frm冲正交易参数()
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
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (单据编号.ToString().Trim() == "")
		{
			MessageBox.Show("单据编号没有输入！", "系统提示");
			return;
		}
		if (单据类型.ToString().Trim() == "")
		{
			MessageBox.Show("单据类型没有输入！", "系统提示");
			return;
		}
		if (人员编号.ToString().Trim() == "")
		{
			MessageBox.Show("人员编号没有输入！", "系统提示");
			return;
		}
		if (原报文MsgID.ToString().Trim() == "")
		{
			MessageBox.Show("原报文MsgID没有输入！", "系统提示");
			return;
		}
		if (原交易号码.ToString().Trim() == "")
		{
			MessageBox.Show("原交易号码没有输入！", "系统提示");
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
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected Obj, but got Unknown
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected Obj, but got Unknown
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Expected Obj, but got Unknown
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Expected Obj, but got Unknown
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Expected Obj, but got Unknown
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Expected Obj, but got Unknown
		btnCancel = new Button();
		btnConfirm = new Button();
		groupBox1 = new GroupBox();
		txt人员编号 = new TextBox();
		label1 = new Label();
		txt原报文MsgID = new TextBox();
		label2 = new Label();
		txt原交易号码 = new TextBox();
		label3 = new Label();
		label4 = new Label();
		txt单据编号 = new TextBox();
		label5 = new Label();
		txt单据类型 = new TextBox();
		label6 = new Label();
		label7 = new Label();
		txtPersonCBD = new TextBox();
		((Control)this).SuspendLayout();
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).Location = new Point(280, 315);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 3;
		((Control)btnCancel).Text = "取消";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		btnConfirm.DialogResult = (DialogResult)2;
		((Control)btnConfirm).Location = new Point(199, 315);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(75, 23);
		((Control)btnConfirm).TabIndex = 0;
		((Control)btnConfirm).Text = "确定";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)groupBox1).Location = new Point(-4, 295);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1000, 5);
		((Control)groupBox1).TabIndex = 6;
		groupBox1.TabStop = false;
		((Control)txt人员编号).Location = new Point(129, 71);
		((TextBoxBase)txt人员编号).Multiline = true;
		((Control)txt人员编号).Name = "txt人员编号";
		((Control)txt人员编号).Size = new Size(235, 23);
		((Control)txt人员编号).TabIndex = 0;
		((Control)label1).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(31, 71);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(92, 23);
		((Control)label1).TabIndex = 4;
		((Control)label1).Text = "人员编号";
		label1.TextAlign = (ContentAlignment)16;
		((Control)txt原报文MsgID).Location = new Point(129, 131);
		((TextBoxBase)txt原报文MsgID).Multiline = true;
		((Control)txt原报文MsgID).Name = "txt原报文MsgID";
		((Control)txt原报文MsgID).Size = new Size(235, 23);
		((Control)txt原报文MsgID).TabIndex = 7;
		((Control)label2).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(31, 131);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(92, 23);
		((Control)label2).TabIndex = 8;
		((Control)label2).Text = "原报文MsgID";
		label2.TextAlign = (ContentAlignment)16;
		((Control)txt原交易号码).Location = new Point(129, 160);
		((TextBoxBase)txt原交易号码).Multiline = true;
		((Control)txt原交易号码).Name = "txt原交易号码";
		((Control)txt原交易号码).Size = new Size(235, 23);
		((Control)txt原交易号码).TabIndex = 9;
		((Control)label3).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(31, 160);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(92, 23);
		((Control)label3).TabIndex = 10;
		((Control)label3).Text = "原交易号码";
		label3.TextAlign = (ContentAlignment)16;
		((Control)label4).Font = new Font("宋体", 10.5f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label4).ForeColor = Color.Red;
		((Control)label4).Location = new Point(2, 201);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(438, 93);
		((Control)label4).TabIndex = 11;
		((Control)label4).Text = "原报文MsgID：\r\n\t将需要冲正的交易信息（原交易）中的msgid发送方报文ID”放入本次输入的omsgid原发送方报文ID中\r\n原交易号码：\r\n\t将需要冲正的交易信息（原交易）中的“infno 交易编号”放入本次输入的“oinfno 原交易编号”中";
		((Control)txt单据编号).Location = new Point(129, 12);
		((TextBoxBase)txt单据编号).Multiline = true;
		((Control)txt单据编号).Name = "txt单据编号";
		((Control)txt单据编号).Size = new Size(235, 23);
		((Control)txt单据编号).TabIndex = 12;
		((Control)label5).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label5).Location = new Point(31, 12);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(92, 23);
		((Control)label5).TabIndex = 13;
		((Control)label5).Text = "单据编号";
		label5.TextAlign = (ContentAlignment)16;
		((Control)txt单据类型).Location = new Point(129, 41);
		((TextBoxBase)txt单据类型).Multiline = true;
		((Control)txt单据类型).Name = "txt单据类型";
		((Control)txt单据类型).Size = new Size(235, 23);
		((Control)txt单据类型).TabIndex = 14;
		((Control)txt单据类型).Text = "5/7";
		((Control)label6).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label6).Location = new Point(31, 41);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(92, 23);
		((Control)label6).TabIndex = 15;
		((Control)label6).Text = "单据类型";
		label6.TextAlign = (ContentAlignment)16;
		((Control)label7).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label7).Location = new Point(23, 98);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(100, 23);
		((Control)label7).TabIndex = 106;
		((Control)label7).Text = "参保地医保区划";
		label7.TextAlign = (ContentAlignment)16;
		((Control)txtPersonCBD).ForeColor = Color.Red;
		((Control)txtPersonCBD).Location = new Point(129, 100);
		((Control)txtPersonCBD).Name = "txtPersonCBD";
		((Control)txtPersonCBD).Size = new Size(235, 21);
		((Control)txtPersonCBD).TabIndex = 107;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(477, 367);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)label7);
		((Control)this).Controls.Add((Control)(object)txtPersonCBD);
		((Control)this).Controls.Add((Control)(object)txt单据类型);
		((Control)this).Controls.Add((Control)(object)label6);
		((Control)this).Controls.Add((Control)(object)txt单据编号);
		((Control)this).Controls.Add((Control)(object)label5);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)txt原交易号码);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)txt原报文MsgID);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)txt人员编号);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm冲正交易参数";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "冲正交易参数";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
