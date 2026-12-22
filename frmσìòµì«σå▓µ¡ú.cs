using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class frm单据冲正 : Form
{
	private IAppCommon objAppCommon = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient ClientYB = null;

	private ILogInfo objLogInfo = null;

	private ISystemProfile objSystemProfile = null;

	private IContainer components = null;

	private Button btn单据冲正;

	private Button btn退出;

	private TextBox txt人员编号;

	private Label label1;

	private Label label2;

	private TextBox txt原报文ID;

	private Label label3;

	private ComboBox com交易类别;

	private Label label4;

	private Label label5;

	private Label label6;

	private TextBox txt参保地区划;

	public frm单据冲正(AuxAccesser dbLocalHelper, MedPOSAccesser dbHelper, IAppCommon objAppCommon, InsureClient ClientYB)
	{
		this.dbLocalHelper = dbLocalHelper;
		this.dbHelper = dbHelper;
		this.ClientYB = ClientYB;
		this.objAppCommon = objAppCommon;
		objSystemProfile = objAppCommon.SystemProfile;
		objLogInfo = objAppCommon.LogInfo;
		InitializeComponent();
		((Form)this).Load += 单据冲正_Load;
	}

	private void 单据冲正_Load(object sender, EventArgs e)
	{
		((Control)btn单据冲正).Click += Btn单据冲正_Click;
		((Control)btn退出).Click += Btn退出_Click;
		List<string> dataSource = new List<string> { "2101", "2102", "2103" };
		com交易类别.DataSource = dataSource;
		((ListControl)com交易类别).SelectedIndex = 1;
	}

	private void Btn退出_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Btn单据冲正_Click(object sender, EventArgs e)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		ClientYB.Set_insuplc_admdvs(objSystemProfile.ListKey["GDSSZ-mdtrtarea_admvs"], ((Control)txt参保地区划).Text, objSystemProfile.ListKey["GDSSZAppKey"], objSystemProfile.ListKey["GDSSZAppKeyName"]);
		if (!ClientYB.冲正交易_2601(((Control)txt人员编号).Text, ((Control)txt原报文ID).Text, ((Control)com交易类别).Text))
		{
			MessageBox.Show("冲正交易失败,提示信息：" + ClientYB.ErrorMsg);
			LogHelper.WriteLog("冲正交易失败", ClientYB.ErrorMsg);
		}
		else
		{
			MessageBox.Show("冲正成功,请对账确认");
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
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Expected Obj, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Expected Obj, but got Unknown
		btn单据冲正 = new Button();
		btn退出 = new Button();
		txt人员编号 = new TextBox();
		label1 = new Label();
		label2 = new Label();
		txt原报文ID = new TextBox();
		label3 = new Label();
		com交易类别 = new ComboBox();
		label4 = new Label();
		label5 = new Label();
		label6 = new Label();
		txt参保地区划 = new TextBox();
		((Control)this).SuspendLayout();
		((Control)btn单据冲正).ForeColor = Color.Red;
		((Control)btn单据冲正).Location = new Point(141, 194);
		((Control)btn单据冲正).Name = "btn单据冲正";
		((Control)btn单据冲正).RightToLeft = (RightToLeft)0;
		((Control)btn单据冲正).Size = new Size(75, 23);
		((Control)btn单据冲正).TabIndex = 0;
		((Control)btn单据冲正).Text = "单据冲正";
		((ButtonBase)btn单据冲正).UseVisualStyleBackColor = true;
		((Control)btn退出).Location = new Point(257, 194);
		((Control)btn退出).Name = "btn退出";
		((Control)btn退出).RightToLeft = (RightToLeft)0;
		((Control)btn退出).Size = new Size(75, 23);
		((Control)btn退出).TabIndex = 1;
		((Control)btn退出).Text = "退出";
		((ButtonBase)btn退出).UseVisualStyleBackColor = true;
		((Control)txt人员编号).Location = new Point(141, 82);
		((Control)txt人员编号).Name = "txt人员编号";
		((Control)txt人员编号).Size = new Size(191, 21);
		((Control)txt人员编号).TabIndex = 2;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(72, 86);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(65, 12);
		((Control)label1).TabIndex = 3;
		((Control)label1).Text = "人员编号：";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(71, 114);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(65, 12);
		((Control)label2).TabIndex = 5;
		((Control)label2).Text = "原报文ID：";
		((Control)txt原报文ID).Location = new Point(141, 109);
		((Control)txt原报文ID).Name = "txt原报文ID";
		((Control)txt原报文ID).Size = new Size(191, 21);
		((Control)txt原报文ID).TabIndex = 4;
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(71, 167);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(65, 12);
		((Control)label3).TabIndex = 7;
		((Control)label3).Text = "交易类型：";
		((ListControl)com交易类别).FormattingEnabled = true;
		((Control)com交易类别).Location = new Point(141, 163);
		((Control)com交易类别).Name = "com交易类别";
		((Control)com交易类别).Size = new Size(191, 20);
		((Control)com交易类别).TabIndex = 8;
		((Control)label4).AutoSize = true;
		((Control)label4).Font = new Font("宋体", 26.25f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label4).ForeColor = Color.Red;
		((Control)label4).Location = new Point(150, 21);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(159, 35);
		((Control)label4).TabIndex = 9;
		((Control)label4).Text = "交易冲正";
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("宋体", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label5).ForeColor = Color.Red;
		((Control)label5).Location = new Point(0, 237);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(309, 19);
		((Control)label5).TabIndex = 10;
		((Control)label5).Text = "注：冲正后无法撤回，请谨慎使用";
		((Control)label6).AutoSize = true;
		((Control)label6).Location = new Point(36, 139);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(101, 12);
		((Control)label6).TabIndex = 12;
		((Control)label6).Text = "参保地区划编码：";
		((Control)txt参保地区划).Location = new Point(141, 136);
		((Control)txt参保地区划).Name = "txt参保地区划";
		((Control)txt参保地区划).Size = new Size(191, 21);
		((Control)txt参保地区划).TabIndex = 11;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(447, 265);
		((Control)this).Controls.Add((Control)(object)label6);
		((Control)this).Controls.Add((Control)(object)txt参保地区划);
		((Control)this).Controls.Add((Control)(object)label5);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)com交易类别);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)txt原报文ID);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)txt人员编号);
		((Control)this).Controls.Add((Control)(object)btn退出);
		((Control)this).Controls.Add((Control)(object)btn单据冲正);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm单据冲正";
		((Control)this).Text = "单据冲正";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
