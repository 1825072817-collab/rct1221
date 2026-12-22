using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class frm身份证输入 : Form
{
	private string WebURL = "";

	private string AreaCode = "";

	private IContainer components = null;

	private Button btnCancel;

	private Button btnConfirm;

	private GroupBox groupBox1;

	private TextBox txtSFZCode;

	private Label label1;

	private Button btn读卡;

	public string GDSSZReadICWebURL
	{
		set
		{
			WebURL = value;
		}
	}

	public string GDSSZReadICAreaCode
	{
		set
		{
			AreaCode = value;
		}
	}

	public string SFZCode => ((Control)txtSFZCode).Text;

	public frm身份证输入()
	{
		InitializeComponent();
		((Form)this).Load += frmSFZPassrod_Load;
	}

	private void frmSFZPassrod_Load(object sender, EventArgs e)
	{
		((ContainerControl)this).ActiveControl = (Control)(object)txtSFZCode;
		((Control)txtSFZCode).Focus();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (SFZCode.ToString().Trim() == "")
		{
			MessageBox.Show("身份证号码没有输入！", "系统提示");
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

	private void btn读卡_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!ReadICAPI.Init(WebURL, AreaCode))
		{
			MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
			return;
		}
		if (!ReadICAPI.ReadSFZ(dictionary))
		{
			MessageBox.Show(ReadICAPI.ErrorMsg, "系统提示");
			return;
		}
		MessageBox.Show(AccesserHelperUtils.ConvertDictionaryToString(dictionary));
		((Control)txtSFZCode).Text = dictionary["公民身份号码"];
		MessageBox.Show(((Control)txtSFZCode).Text);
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
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		btnCancel = new Button();
		btnConfirm = new Button();
		groupBox1 = new GroupBox();
		txtSFZCode = new TextBox();
		label1 = new Label();
		btn读卡 = new Button();
		((Control)this).SuspendLayout();
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).Location = new Point(226, 88);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 3;
		((Control)btnCancel).Text = "取消";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		btnConfirm.DialogResult = (DialogResult)2;
		((Control)btnConfirm).Location = new Point(145, 88);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(75, 23);
		((Control)btnConfirm).TabIndex = 0;
		((Control)btnConfirm).Text = "确定";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)groupBox1).Location = new Point(1, 77);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1000, 5);
		((Control)groupBox1).TabIndex = 6;
		groupBox1.TabStop = false;
		((Control)txtSFZCode).Location = new Point(97, 32);
		((TextBoxBase)txtSFZCode).Multiline = true;
		((Control)txtSFZCode).Name = "txtSFZCode";
		((Control)txtSFZCode).Size = new Size(235, 23);
		((Control)txtSFZCode).TabIndex = 0;
		((Control)label1).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(40, 32);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(51, 23);
		((Control)label1).TabIndex = 4;
		((Control)label1).Text = "身份证";
		label1.TextAlign = (ContentAlignment)16;
		btn读卡.DialogResult = (DialogResult)2;
		((Control)btn读卡).Location = new Point(43, 89);
		((Control)btn读卡).Name = "btn读卡";
		((Control)btn读卡).Size = new Size(75, 23);
		((Control)btn读卡).TabIndex = 7;
		((Control)btn读卡).Text = "读卡";
		((ButtonBase)btn读卡).UseVisualStyleBackColor = true;
		((Control)btn读卡).Click += btn读卡_Click;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(352, 124);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)btn读卡);
		((Control)this).Controls.Add((Control)(object)txtSFZCode);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm身份证输入";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "身份证";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
