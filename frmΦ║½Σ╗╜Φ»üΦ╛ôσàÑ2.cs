using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm身份证输入2 : Form
{
	private string WebURL = "";

	private string IsInput = "";

	private string AreaCode = "";

	private Dictionary<string, string> DKPairs = new Dictionary<string, string>();

	private IContainer components = null;

	private TextBox txt_身份证号码;

	private Label label1;

	private Button btnCancel;

	private Button btnConfirm;

	private GroupBox groupBox1;

	private TextBox txt_参保地;

	private Label label2;

	private TextBox txt_姓名;

	private Label label3;

	private Label label4;

	public string 姓名 => ((Control)txt_姓名).Text;

	public string 身份证 => ((Control)txt_身份证号码).Text;

	public string 参保地 => ((Control)txt_参保地).Text;

	public frm身份证输入2(string ProCode)
	{
		InitializeComponent();
		((Form)this).Load += frm身份证输入2_Load;
		((Control)txt_参保地).Text = ProCode;
	}

	private void frm身份证输入2_Load(object sender, EventArgs e)
	{
		((ContainerControl)this).ActiveControl = (Control)(object)txt_身份证号码;
		((Control)txt_身份证号码).Focus();
		if (IsInput == "0")
		{
			((TextBoxBase)txt_身份证号码).ReadOnly = true;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
		((Form)this).Close();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (身份证.ToString().Trim() == "")
		{
			MessageBox.Show("身份证号码没有输入！", "系统提示");
			return;
		}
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected Obj, but got Unknown
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected Obj, but got Unknown
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Expected Obj, but got Unknown
		txt_身份证号码 = new TextBox();
		label1 = new Label();
		btnCancel = new Button();
		btnConfirm = new Button();
		groupBox1 = new GroupBox();
		txt_参保地 = new TextBox();
		label2 = new Label();
		txt_姓名 = new TextBox();
		label3 = new Label();
		label4 = new Label();
		((Control)this).SuspendLayout();
		((Control)txt_身份证号码).Location = new Point(69, 30);
		((TextBoxBase)txt_身份证号码).Multiline = true;
		((Control)txt_身份证号码).Name = "txt_身份证号码";
		((Control)txt_身份证号码).Size = new Size(190, 23);
		((Control)txt_身份证号码).TabIndex = 0;
		((Control)label1).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(12, 30);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(51, 23);
		((Control)label1).TabIndex = 4;
		((Control)label1).Text = "身份证";
		label1.TextAlign = (ContentAlignment)16;
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).Location = new Point(93, 110);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 3;
		((Control)btnCancel).Text = "取消";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		btnConfirm.DialogResult = (DialogResult)2;
		((Control)btnConfirm).Location = new Point(12, 110);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(75, 23);
		((Control)btnConfirm).TabIndex = 2;
		((Control)btnConfirm).Text = "确定";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)groupBox1).Location = new Point(0, 90);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(558, 13);
		((Control)groupBox1).TabIndex = 5;
		groupBox1.TabStop = false;
		((Control)txt_参保地).Location = new Point(319, 30);
		((TextBoxBase)txt_参保地).Multiline = true;
		((Control)txt_参保地).Name = "txt_参保地";
		((Control)txt_参保地).Size = new Size(190, 23);
		((Control)txt_参保地).TabIndex = 6;
		((Control)txt_参保地).Text = "440100";
		((Control)label2).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(262, 30);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(51, 23);
		((Control)label2).TabIndex = 7;
		((Control)label2).Text = "参保地";
		label2.TextAlign = (ContentAlignment)16;
		((Control)txt_姓名).Location = new Point(69, 59);
		((TextBoxBase)txt_姓名).Multiline = true;
		((Control)txt_姓名).Name = "txt_姓名";
		((Control)txt_姓名).Size = new Size(190, 23);
		((Control)txt_姓名).TabIndex = 8;
		((Control)label3).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label3).Location = new Point(12, 59);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(51, 23);
		((Control)label3).TabIndex = 9;
		((Control)label3).Text = "姓名";
		label3.TextAlign = (ContentAlignment)16;
		((Control)label4).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label4).ForeColor = Color.Red;
		((Control)label4).Location = new Point(262, 58);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(265, 24);
		((Control)label4).TabIndex = 10;
		((Control)label4).Text = "参保地可不输入，不输入为身份证前六位";
		label4.TextAlign = (ContentAlignment)16;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(562, 143);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)txt_姓名);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)txt_参保地);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)txt_身份证号码);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm身份证输入2";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "身份证输入";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
