using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class frmReadICCheck : Form
{
	private IContainer components = null;

	private Panel panel1;

	private Button btn读取二维码;

	private Button btn读取身份证;

	private Button btn修改密码;

	private Button btn读取基本信息;

	private Button btn校验密码;

	private Button btn初始化;

	private TextBox txtAreaInfo;

	private Label label2;

	private TextBox txtWebURL;

	private Label label1;

	private StatusStrip statusStrip1;

	private RichTextBox txtResult;

	public frmReadICCheck()
	{
		InitializeComponent();
	}

	private void btn初始化_Click(object sender, EventArgs e)
	{
		if (!ReadICAPI.Init(((Control)txtWebURL).Text, ((Control)txtAreaInfo).Text))
		{
			((Control)txtResult).Text = ReadICAPI.ErrorMsg;
		}
		else
		{
			((Control)txtResult).Text = "初始化成功！";
		}
	}

	private void btn读取基本信息_Click(object sender, EventArgs e)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!ReadICAPI.ReadCardBas(dictionary))
		{
			((Control)txtResult).Text = ReadICAPI.ErrorMsg;
			return;
		}
		string text = AccesserHelperUtils.ConvertDictionaryToString(dictionary);
		((Control)txtResult).Text = text;
	}

	private void btn读取身份证_Click(object sender, EventArgs e)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!ReadICAPI.ReadSFZ(dictionary))
		{
			((Control)txtResult).Text = ReadICAPI.ErrorMsg;
			return;
		}
		string text = AccesserHelperUtils.ConvertDictionaryToString(dictionary);
		((Control)txtResult).Text = text;
	}

	private void btn校验密码_Click(object sender, EventArgs e)
	{
		if (!ReadICAPI.VerifyPin())
		{
			((Control)txtResult).Text = ReadICAPI.ErrorMsg;
		}
		else
		{
			((Control)txtResult).Text = "校验密码成功！";
		}
	}

	private void btn修改密码_Click(object sender, EventArgs e)
	{
		if (!ReadICAPI.ChangePin())
		{
			((Control)txtResult).Text = ReadICAPI.ErrorMsg;
		}
		else
		{
			((Control)txtResult).Text = "修改密码成功！";
		}
	}

	private void btn读取二维码_Click(object sender, EventArgs e)
	{
		string DataEWM = "";
		string DSignInfo = "";
		if (!ReadICAPI.GetQRBase(ref DataEWM, ref DSignInfo))
		{
			((Control)txtResult).Text = ReadICAPI.ErrorMsg;
		}
		else
		{
			((Control)txtResult).Text = "二维码：" + DataEWM + " 数字签名信息：" + DSignInfo;
		}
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
		panel1 = new Panel();
		statusStrip1 = new StatusStrip();
		txtResult = new RichTextBox();
		label1 = new Label();
		txtWebURL = new TextBox();
		txtAreaInfo = new TextBox();
		label2 = new Label();
		btn初始化 = new Button();
		btn校验密码 = new Button();
		btn读取基本信息 = new Button();
		btn修改密码 = new Button();
		btn读取二维码 = new Button();
		btn读取身份证 = new Button();
		((Control)panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)panel1).Controls.Add((Control)(object)btn读取二维码);
		((Control)panel1).Controls.Add((Control)(object)btn读取身份证);
		((Control)panel1).Controls.Add((Control)(object)btn修改密码);
		((Control)panel1).Controls.Add((Control)(object)btn读取基本信息);
		((Control)panel1).Controls.Add((Control)(object)btn校验密码);
		((Control)panel1).Controls.Add((Control)(object)btn初始化);
		((Control)panel1).Controls.Add((Control)(object)txtAreaInfo);
		((Control)panel1).Controls.Add((Control)(object)label2);
		((Control)panel1).Controls.Add((Control)(object)txtWebURL);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Dock = (DockStyle)1;
		((Control)panel1).Location = new Point(0, 0);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(800, 98);
		((Control)panel1).TabIndex = 0;
		((Control)statusStrip1).Location = new Point(0, 428);
		((Control)statusStrip1).Name = "statusStrip1";
		((Control)statusStrip1).Size = new Size(800, 22);
		((Control)statusStrip1).TabIndex = 1;
		((Control)statusStrip1).Text = "statusStrip1";
		((Control)txtResult).Dock = (DockStyle)5;
		((Control)txtResult).Location = new Point(0, 98);
		((Control)txtResult).Name = "txtResult";
		((Control)txtResult).Size = new Size(800, 330);
		((Control)txtResult).TabIndex = 2;
		((Control)txtResult).Text = "";
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(12, 19);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(41, 12);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "WebURL";
		((Control)txtWebURL).Location = new Point(83, 17);
		((Control)txtWebURL).Name = "txtWebURL";
		((Control)txtWebURL).Size = new Size(343, 21);
		((Control)txtWebURL).TabIndex = 1;
		((Control)txtWebURL).Text = "http://igb.hsa.gdgov.cn/gdyb_inf/poc/api/card/initDll";
		((Control)txtAreaInfo).Location = new Point(83, 53);
		((Control)txtAreaInfo).Name = "txtAreaInfo";
		((Control)txtAreaInfo).Size = new Size(343, 21);
		((Control)txtAreaInfo).TabIndex = 3;
		((Control)txtAreaInfo).Text = "440300";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(12, 55);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(53, 12);
		((Control)label2).TabIndex = 2;
		((Control)label2).Text = "地区编码";
		((Control)btn初始化).Location = new Point(449, 10);
		((Control)btn初始化).Name = "btn初始化";
		((Control)btn初始化).Size = new Size(92, 23);
		((Control)btn初始化).TabIndex = 4;
		((Control)btn初始化).Text = "初始化";
		((ButtonBase)btn初始化).UseVisualStyleBackColor = true;
		((Control)btn初始化).Click += btn初始化_Click;
		((Control)btn校验密码).Location = new Point(449, 44);
		((Control)btn校验密码).Name = "btn校验密码";
		((Control)btn校验密码).Size = new Size(92, 23);
		((Control)btn校验密码).TabIndex = 5;
		((Control)btn校验密码).Text = "检验PIN";
		((ButtonBase)btn校验密码).UseVisualStyleBackColor = true;
		((Control)btn校验密码).Click += btn校验密码_Click;
		((Control)btn读取基本信息).Location = new Point(547, 10);
		((Control)btn读取基本信息).Name = "btn读取基本信息";
		((Control)btn读取基本信息).Size = new Size(92, 23);
		((Control)btn读取基本信息).TabIndex = 6;
		((Control)btn读取基本信息).Text = "读取基本信息";
		((ButtonBase)btn读取基本信息).UseVisualStyleBackColor = true;
		((Control)btn读取基本信息).Click += btn读取基本信息_Click;
		((Control)btn修改密码).Location = new Point(547, 44);
		((Control)btn修改密码).Name = "btn修改密码";
		((Control)btn修改密码).Size = new Size(92, 23);
		((Control)btn修改密码).TabIndex = 7;
		((Control)btn修改密码).Text = "修改PIN";
		((ButtonBase)btn修改密码).UseVisualStyleBackColor = true;
		((Control)btn修改密码).Click += btn修改密码_Click;
		((Control)btn读取二维码).Location = new Point(645, 44);
		((Control)btn读取二维码).Name = "btn读取二维码";
		((Control)btn读取二维码).Size = new Size(92, 23);
		((Control)btn读取二维码).TabIndex = 9;
		((Control)btn读取二维码).Text = "扫描二维码";
		((ButtonBase)btn读取二维码).UseVisualStyleBackColor = true;
		((Control)btn读取二维码).Click += btn读取二维码_Click;
		((Control)btn读取身份证).Location = new Point(645, 10);
		((Control)btn读取身份证).Name = "btn读取身份证";
		((Control)btn读取身份证).Size = new Size(92, 23);
		((Control)btn读取身份证).TabIndex = 8;
		((Control)btn读取身份证).Text = "读取身份证";
		((ButtonBase)btn读取身份证).UseVisualStyleBackColor = true;
		((Control)btn读取身份证).Click += btn读取身份证_Click;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(800, 450);
		((Control)this).Controls.Add((Control)(object)txtResult);
		((Control)this).Controls.Add((Control)(object)statusStrip1);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Control)this).Name = "frmReadICCheck";
		((Control)this).Text = "读取卡信息";
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
