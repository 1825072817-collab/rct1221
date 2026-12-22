using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm配送数据传导 : Form
{
	private string 配送状态 = "";

	private IContainer components = null;

	private TextBox Box_业务编号;

	private TextBox Box_证件号;

	private Label label1;

	private Label label2;

	private Label label3;

	private Label label4;

	private TextBox Box_姓名;

	private ComboBox ComBox_核验方式;

	private ComboBox ComBox_配送状态;

	private Label label5;

	private Label label6;

	private TextBox Box_配送地址;

	private Label label7;

	private TextBox Box_距离;

	private Label BT;

	private Button But_确认;

	private Button But_取消;

	public frm配送数据传导(string PsType)
	{
		InitializeComponent();
		((Form)this).Load += Frm配送数据传导_Load;
		((Control)ComBox_核验方式).Visible = false;
		配送状态 = PsType;
	}

	private void Frm配送数据传导_Load(object sender, EventArgs e)
	{
		((Control)But_确认).Click += But_确认_Click;
		((Control)But_取消).Click += But_取消_Click;
		((Control)BT).Text = 配送状态;
	}

	private void But_取消_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
		((Form)this).Close();
	}

	private void But_确认_Click(object sender, EventArgs e)
	{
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
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Expected Obj, but got Unknown
		Box_业务编号 = new TextBox();
		Box_证件号 = new TextBox();
		label1 = new Label();
		label2 = new Label();
		label3 = new Label();
		label4 = new Label();
		Box_姓名 = new TextBox();
		ComBox_核验方式 = new ComboBox();
		ComBox_配送状态 = new ComboBox();
		label5 = new Label();
		label6 = new Label();
		Box_配送地址 = new TextBox();
		label7 = new Label();
		Box_距离 = new TextBox();
		BT = new Label();
		But_确认 = new Button();
		But_取消 = new Button();
		((Control)this).SuspendLayout();
		((Control)Box_业务编号).Location = new Point(106, 73);
		((Control)Box_业务编号).Name = "Box_业务编号";
		((Control)Box_业务编号).Size = new Size(121, 21);
		((Control)Box_业务编号).TabIndex = 0;
		((Control)Box_证件号).Location = new Point(106, 105);
		((Control)Box_证件号).Name = "Box_证件号";
		((Control)Box_证件号).Size = new Size(121, 21);
		((Control)Box_证件号).TabIndex = 1;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(14, 78);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(89, 12);
		((Control)label1).TabIndex = 2;
		((Control)label1).Text = "配送业务编号：";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(14, 108);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(89, 12);
		((Control)label2).TabIndex = 3;
		((Control)label2).Text = "配送员证件号：";
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(14, 177);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(89, 12);
		((Control)label3).TabIndex = 7;
		((Control)label3).Text = "签收核验方式：";
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(234, 78);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(77, 12);
		((Control)label4).TabIndex = 6;
		((Control)label4).Text = "配送员姓名：";
		((Control)Box_姓名).Location = new Point(316, 73);
		((Control)Box_姓名).Name = "Box_姓名";
		((Control)Box_姓名).Size = new Size(121, 21);
		((Control)Box_姓名).TabIndex = 4;
		((ListControl)ComBox_核验方式).FormattingEnabled = true;
		((Control)ComBox_核验方式).Location = new Point(106, 174);
		((Control)ComBox_核验方式).Name = "ComBox_核验方式";
		((Control)ComBox_核验方式).Size = new Size(121, 20);
		((Control)ComBox_核验方式).TabIndex = 8;
		((ListControl)ComBox_配送状态).FormattingEnabled = true;
		((Control)ComBox_配送状态).Location = new Point(316, 105);
		((Control)ComBox_配送状态).Name = "ComBox_配送状态";
		((Control)ComBox_配送状态).Size = new Size(121, 20);
		((Control)ComBox_配送状态).TabIndex = 10;
		((Control)label5).AutoSize = true;
		((Control)label5).Location = new Point(235, 109);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(65, 12);
		((Control)label5).TabIndex = 9;
		((Control)label5).Text = "配送状态：";
		((Control)label6).AutoSize = true;
		((Control)label6).Location = new Point(14, 142);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(65, 12);
		((Control)label6).TabIndex = 12;
		((Control)label6).Text = "配送地址：";
		((Control)Box_配送地址).Location = new Point(106, 138);
		((Control)Box_配送地址).Name = "Box_配送地址";
		((Control)Box_配送地址).Size = new Size(121, 21);
		((Control)Box_配送地址).TabIndex = 11;
		((Control)label7).AutoSize = true;
		((Control)label7).Location = new Point(235, 142);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(65, 12);
		((Control)label7).TabIndex = 14;
		((Control)label7).Text = "配送距离：";
		((Control)Box_距离).Location = new Point(316, 137);
		((Control)Box_距离).Name = "Box_距离";
		((Control)Box_距离).Size = new Size(121, 21);
		((Control)Box_距离).TabIndex = 13;
		((Control)BT).AutoSize = true;
		((Control)BT).Font = new Font("宋体", 26.25f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)BT).ForeColor = Color.Red;
		((Control)BT).Location = new Point(152, 18);
		((Control)BT).Name = "BT";
		((Control)BT).Size = new Size(159, 35);
		((Control)BT).TabIndex = 15;
		((Control)BT).Text = "配送信息";
		((Control)But_确认).Location = new Point(258, 174);
		((Control)But_确认).Name = "But_确认";
		((Control)But_确认).Size = new Size(75, 23);
		((Control)But_确认).TabIndex = 16;
		((Control)But_确认).Text = "确认";
		((ButtonBase)But_确认).UseVisualStyleBackColor = true;
		((Control)But_取消).Location = new Point(339, 174);
		((Control)But_取消).Name = "But_取消";
		((Control)But_取消).Size = new Size(75, 23);
		((Control)But_取消).TabIndex = 17;
		((Control)But_取消).Text = "取消";
		((ButtonBase)But_取消).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(471, 245);
		((Control)this).Controls.Add((Control)(object)But_取消);
		((Control)this).Controls.Add((Control)(object)But_确认);
		((Control)this).Controls.Add((Control)(object)BT);
		((Control)this).Controls.Add((Control)(object)label7);
		((Control)this).Controls.Add((Control)(object)Box_距离);
		((Control)this).Controls.Add((Control)(object)label6);
		((Control)this).Controls.Add((Control)(object)Box_配送地址);
		((Control)this).Controls.Add((Control)(object)ComBox_配送状态);
		((Control)this).Controls.Add((Control)(object)label5);
		((Control)this).Controls.Add((Control)(object)ComBox_核验方式);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)Box_姓名);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)Box_证件号);
		((Control)this).Controls.Add((Control)(object)Box_业务编号);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "frm配送数据传导";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "配送信息";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
