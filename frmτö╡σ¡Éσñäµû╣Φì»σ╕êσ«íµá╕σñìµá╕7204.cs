using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frm电子处方药师审核复核7204 : Form
{
	private MedPOSAccesser dbHelper = null;

	private string BillNo = "";

	private string BillType = "";

	private DataSet AuditCode = new DataSet();

	private DataSet ConfirmCode = new DataSet();

	private DataSet OutCode = new DataSet();

	private DataSet CheckCode = new DataSet();

	private IContainer components = null;

	private Button btnCancel;

	private Button btnConfirm;

	private GroupBox groupBox1;

	private Label label9;

	private ComboBox cmb审核药师;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private ComboBox cmb核对人;

	private Label label2;

	private ComboBox cmb配药人;

	private Label label1;

	private TextBox txt审核意见;

	private Label label5;

	private Label label10;

	private ComboBox cmb复核药师;

	private Label label8;

	private TextBox txt审核状态;

	public frm电子处方药师审核复核7204(string BillNo, string BillType, MedPOSAccesser dbHelper)
	{
		InitializeComponent();
		this.BillNo = BillNo;
		this.BillType = BillType;
		this.dbHelper = dbHelper;
	}

	private bool BindComboBox(string FOprName, DataTable dtRecord, ComboBox cmbList)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (dtRecord.Rows.Count <= 0)
		{
			MessageBox.Show(FOprName + "不存在记录！", "系统提示");
			return false;
		}
		cmbList.DataSource = dtRecord;
		((ListControl)cmbList).DisplayMember = "DisplayMember";
		((ListControl)cmbList).ValueMember = "ValueMember";
		((ListControl)cmbList).SelectedIndex = 0;
		return true;
	}

	public bool FormLoad()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		if (!dbHelper.电子处方审核_7204药师())
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		AuditCode = (DataSet)dbHelper.ReturnHash["Data"];
		if (!BindComboBox("审核药师", AuditCode.Tables[0], cmb审核药师))
		{
			return false;
		}
		if (!dbHelper.电子处方审核_7204复核药师())
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		ConfirmCode = (DataSet)dbHelper.ReturnHash["Data"];
		if (!BindComboBox("复核药师", ConfirmCode.Tables[0], cmb复核药师))
		{
			return false;
		}
		if (!dbHelper.电子处方核销_7206配药人())
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		OutCode = (DataSet)dbHelper.ReturnHash["Data"];
		if (!BindComboBox("配药人", ConfirmCode.Tables[0], cmb配药人))
		{
			return false;
		}
		if (!dbHelper.电子处方核销_7206核对人())
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return false;
		}
		CheckCode = (DataSet)dbHelper.ReturnHash["Data"];
		if (!BindComboBox("核对人", ConfirmCode.Tables[0], cmb核对人))
		{
			return false;
		}
		return true;
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!dbHelper.电子处方审核复核保存(BillNo, BillType, ((ListControl)cmb审核药师).SelectedValue.ToString(), ((ListControl)cmb复核药师).SelectedValue.ToString(), ((Control)txt审核意见).Text, ((Control)txt审核状态).Text, ((ListControl)cmb配药人).SelectedValue.ToString(), ((ListControl)cmb核对人).SelectedValue.ToString()))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		((Form)this).DialogResult = (DialogResult)1;
		((Form)this).Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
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
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Expected Obj, but got Unknown
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Expected Obj, but got Unknown
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Expected Obj, but got Unknown
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Expected Obj, but got Unknown
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Expected Obj, but got Unknown
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Expected Obj, but got Unknown
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Expected Obj, but got Unknown
		btnCancel = new Button();
		btnConfirm = new Button();
		groupBox1 = new GroupBox();
		label9 = new Label();
		cmb审核药师 = new ComboBox();
		tabControl1 = new TabControl();
		tabPage1 = new TabPage();
		txt审核状态 = new TextBox();
		cmb核对人 = new ComboBox();
		label2 = new Label();
		cmb配药人 = new ComboBox();
		label1 = new Label();
		txt审核意见 = new TextBox();
		label5 = new Label();
		label10 = new Label();
		cmb复核药师 = new ComboBox();
		label8 = new Label();
		((Control)tabControl1).SuspendLayout();
		((Control)tabPage1).SuspendLayout();
		((Control)this).SuspendLayout();
		btnCancel.DialogResult = (DialogResult)2;
		((Control)btnCancel).Location = new Point(420, 301);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 110;
		((Control)btnCancel).Text = "取消";
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		btnConfirm.DialogResult = (DialogResult)2;
		((Control)btnConfirm).Location = new Point(339, 301);
		((Control)btnConfirm).Name = "btnConfirm";
		((Control)btnConfirm).Size = new Size(75, 23);
		((Control)btnConfirm).TabIndex = 109;
		((Control)btnConfirm).Text = "确定";
		((ButtonBase)btnConfirm).UseVisualStyleBackColor = true;
		((Control)btnConfirm).Click += btnConfirm_Click;
		((Control)groupBox1).Location = new Point(-4, 281);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1000, 5);
		((Control)groupBox1).TabIndex = 112;
		groupBox1.TabStop = false;
		((Control)label9).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label9).Location = new Point(15, 11);
		((Control)label9).Name = "label9";
		((Control)label9).Size = new Size(54, 23);
		((Control)label9).TabIndex = 124;
		((Control)label9).Text = "审核药师";
		label9.TextAlign = (ContentAlignment)16;
		cmb审核药师.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmb审核药师).FormattingEnabled = true;
		((Control)cmb审核药师).Location = new Point(117, 14);
		((Control)cmb审核药师).Name = "cmb审核药师";
		((Control)cmb审核药师).Size = new Size(155, 20);
		((Control)cmb审核药师).TabIndex = 125;
		((Control)tabControl1).Controls.Add((Control)(object)tabPage1);
		((Control)tabControl1).Dock = (DockStyle)1;
		((Control)tabControl1).Location = new Point(0, 0);
		((Control)tabControl1).Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		((Control)tabControl1).Size = new Size(572, 268);
		((Control)tabControl1).TabIndex = 134;
		((Control)tabPage1).Controls.Add((Control)(object)txt审核状态);
		((Control)tabPage1).Controls.Add((Control)(object)cmb核对人);
		((Control)tabPage1).Controls.Add((Control)(object)label2);
		((Control)tabPage1).Controls.Add((Control)(object)cmb配药人);
		((Control)tabPage1).Controls.Add((Control)(object)label1);
		((Control)tabPage1).Controls.Add((Control)(object)txt审核意见);
		((Control)tabPage1).Controls.Add((Control)(object)label5);
		((Control)tabPage1).Controls.Add((Control)(object)label10);
		((Control)tabPage1).Controls.Add((Control)(object)cmb复核药师);
		((Control)tabPage1).Controls.Add((Control)(object)label8);
		((Control)tabPage1).Controls.Add((Control)(object)cmb审核药师);
		((Control)tabPage1).Controls.Add((Control)(object)label9);
		tabPage1.Location = new Point(4, 22);
		((Control)tabPage1).Name = "tabPage1";
		((Control)tabPage1).Padding = new Padding(3);
		((Control)tabPage1).Size = new Size(564, 242);
		tabPage1.TabIndex = 0;
		((Control)tabPage1).Text = "药师审核+复核+出库+核对";
		tabPage1.UseVisualStyleBackColor = true;
		((Control)txt审核状态).Enabled = false;
		((Control)txt审核状态).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txt审核状态).ForeColor = Color.Red;
		((Control)txt审核状态).Location = new Point(117, 76);
		((Control)txt审核状态).Name = "txt审核状态";
		((Control)txt审核状态).Size = new Size(155, 21);
		((Control)txt审核状态).TabIndex = 138;
		((Control)txt审核状态).Text = "1";
		cmb核对人.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmb核对人).FormattingEnabled = true;
		((Control)cmb核对人).Location = new Point(335, 42);
		((Control)cmb核对人).Name = "cmb核对人";
		((Control)cmb核对人).Size = new Size(156, 20);
		((Control)cmb核对人).TabIndex = 137;
		((Control)label2).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label2).Location = new Point(288, 40);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(56, 23);
		((Control)label2).TabIndex = 136;
		((Control)label2).Text = "核对人";
		label2.TextAlign = (ContentAlignment)16;
		cmb配药人.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmb配药人).FormattingEnabled = true;
		((Control)cmb配药人).Location = new Point(335, 14);
		((Control)cmb配药人).Name = "cmb配药人";
		((Control)cmb配药人).Size = new Size(156, 20);
		((Control)cmb配药人).TabIndex = 135;
		((Control)label1).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(288, 13);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(68, 23);
		((Control)label1).TabIndex = 134;
		((Control)label1).Text = "配药人";
		label1.TextAlign = (ContentAlignment)16;
		((Control)txt审核意见).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txt审核意见).ForeColor = Color.Red;
		((Control)txt审核意见).Location = new Point(117, 103);
		((TextBoxBase)txt审核意见).Multiline = true;
		((Control)txt审核意见).Name = "txt审核意见";
		((Control)txt审核意见).Size = new Size(374, 116);
		((Control)txt审核意见).TabIndex = 130;
		((Control)txt审核意见).Text = "同意！";
		((Control)label5).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label5).Location = new Point(19, 103);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(92, 23);
		((Control)label5).TabIndex = 131;
		((Control)label5).Text = "处方审核意见";
		label5.TextAlign = (ContentAlignment)16;
		((Control)label10).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label10).Location = new Point(17, 69);
		((Control)label10).Name = "label10";
		((Control)label10).Size = new Size(84, 34);
		((Control)label10).TabIndex = 132;
		((Control)label10).Text = "审核状态1-通过";
		label10.TextAlign = (ContentAlignment)16;
		cmb复核药师.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)cmb复核药师).FormattingEnabled = true;
		((Control)cmb复核药师).Location = new Point(117, 42);
		((Control)cmb复核药师).Name = "cmb复核药师";
		((Control)cmb复核药师).Size = new Size(155, 20);
		((Control)cmb复核药师).TabIndex = 129;
		((Control)label8).Font = new Font("宋体", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label8).Location = new Point(17, 40);
		((Control)label8).Name = "label8";
		((Control)label8).Size = new Size(84, 23);
		((Control)label8).TabIndex = 128;
		((Control)label8).Text = "复核药师";
		label8.TextAlign = (ContentAlignment)16;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(572, 343);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)tabControl1);
		((Control)this).Controls.Add((Control)(object)btnCancel);
		((Control)this).Controls.Add((Control)(object)btnConfirm);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm电子处方药师审核复核";
		((Control)this).Text = "电子处方";
		((Control)tabControl1).ResumeLayout(false);
		((Control)tabPage1).ResumeLayout(false);
		((Control)tabPage1).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
