using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm账号登录 : Form
{
	private IContainer components = null;

	private Button btn_登录;

	private Button btn_取消;

	private TextBox txt_账号;

	private TextBox txt_密码;

	private Label label1;

	private Label label2;

	public frm账号登录()
	{
		InitializeComponent();
		((Control)btn_登录).Click += Btn_登录_Click;
		((Control)btn_取消).Click += Btn_取消_Click;
	}

	private void Btn_取消_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)7;
		((Form)this).Close();
	}

	private void Btn_登录_Click(object sender, EventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)txt_账号).Text == "M" || ((Control)txt_账号).Text == "m")
		{
			if (((Control)txt_密码).Text == "YBROMENS" || ((Control)txt_密码).Text == "ybromens")
			{
				((Form)this).DialogResult = (DialogResult)1;
				((Form)this).Close();
			}
			else
			{
				MessageBox.Show("密码错误");
			}
		}
		else
		{
			MessageBox.Show("账号错误");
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
		btn_登录 = new Button();
		btn_取消 = new Button();
		txt_账号 = new TextBox();
		txt_密码 = new TextBox();
		label1 = new Label();
		label2 = new Label();
		((Control)this).SuspendLayout();
		((Control)btn_登录).Location = new Point(60, 138);
		((Control)btn_登录).Name = "btn_登录";
		((Control)btn_登录).Size = new Size(82, 23);
		((Control)btn_登录).TabIndex = 0;
		((Control)btn_登录).Text = "授权登录";
		((ButtonBase)btn_登录).UseVisualStyleBackColor = true;
		btn_取消.DialogResult = (DialogResult)2;
		((Control)btn_取消).Location = new Point(171, 138);
		((Control)btn_取消).Name = "btn_取消";
		((Control)btn_取消).Size = new Size(75, 23);
		((Control)btn_取消).TabIndex = 1;
		((Control)btn_取消).Text = "取消登录";
		((ButtonBase)btn_取消).UseVisualStyleBackColor = true;
		((Control)txt_账号).Location = new Point(112, 43);
		((Control)txt_账号).Name = "txt_账号";
		((Control)txt_账号).Size = new Size(134, 21);
		((Control)txt_账号).TabIndex = 2;
		((Control)txt_密码).Location = new Point(112, 81);
		((Control)txt_密码).Name = "txt_密码";
		txt_密码.PasswordChar = '*';
		((Control)txt_密码).Size = new Size(134, 21);
		((Control)txt_密码).TabIndex = 3;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(58, 48);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(41, 12);
		((Control)label1).TabIndex = 4;
		((Control)label1).Text = "账号：";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(58, 86);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(41, 12);
		((Control)label2).TabIndex = 5;
		((Control)label2).Text = "密码：";
		((Form)this).AcceptButton = (IButtonControl)(object)btn_登录;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).CancelButton = (IButtonControl)(object)btn_取消;
		((Form)this).ClientSize = new Size(324, 200);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)txt_密码);
		((Control)this).Controls.Add((Control)(object)txt_账号);
		((Control)this).Controls.Add((Control)(object)btn_取消);
		((Control)this).Controls.Add((Control)(object)btn_登录);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "账号登录";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "账号登录";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
