using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class CheckPwd : Form
{
	private IContainer components = null;

	private Label label1;

	private TextBox txt_pwd;

	private Button btn_enter;

	private Button btn_exit;

	public string SbkPwd => ((Control)txt_pwd).Text;

	public CheckPwd()
	{
		InitializeComponent();
	}

	private void CheckPwd_Load(object sender, EventArgs e)
	{
		((Control)txt_pwd).Focus();
	}

	private void btn_enter_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (((object)txt_pwd).ToString().Trim() == "")
		{
			MessageBox.Show("社保卡密码没有输入！", "系统提示");
			return;
		}
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}

	private void btn_exit_Click(object sender, EventArgs e)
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
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		label1 = new Label();
		txt_pwd = new TextBox();
		btn_enter = new Button();
		btn_exit = new Button();
		((Control)this).SuspendLayout();
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("宋体", 10.5f);
		((Control)label1).Location = new Point(30, 30);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(116, 18);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "社保卡密码：";
		((Control)txt_pwd).Location = new Point(152, 29);
		((Control)txt_pwd).Name = "txt_pwd";
		txt_pwd.PasswordChar = '*';
		((Control)txt_pwd).Size = new Size(264, 25);
		((Control)txt_pwd).TabIndex = 1;
		((Control)txt_pwd).Text = "000000";
		((Control)btn_enter).Font = new Font("宋体", 10.8f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_enter).Location = new Point(234, 77);
		((Control)btn_enter).Name = "btn_enter";
		((Control)btn_enter).Size = new Size(87, 33);
		((Control)btn_enter).TabIndex = 2;
		((Control)btn_enter).Text = "确认";
		((ButtonBase)btn_enter).UseVisualStyleBackColor = true;
		((Control)btn_enter).Click += btn_enter_Click;
		((Control)btn_exit).Font = new Font("宋体", 10.8f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_exit).Location = new Point(341, 77);
		((Control)btn_exit).Name = "btn_exit";
		((Control)btn_exit).Size = new Size(75, 33);
		((Control)btn_exit).TabIndex = 3;
		((Control)btn_exit).Text = "取消";
		((ButtonBase)btn_exit).UseVisualStyleBackColor = true;
		((Control)btn_exit).Click += btn_exit_Click;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(8f, 15f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(446, 122);
		((Control)this).Controls.Add((Control)(object)btn_exit);
		((Control)this).Controls.Add((Control)(object)btn_enter);
		((Control)this).Controls.Add((Control)(object)txt_pwd);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Name = "CheckPwd";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "密码检测";
		((Form)this).Load += CheckPwd_Load;
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
