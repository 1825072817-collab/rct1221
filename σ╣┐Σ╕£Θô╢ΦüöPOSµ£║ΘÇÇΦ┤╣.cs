using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppInterface;

namespace Drug.AppWin.Insurance;

public class 广东银联POS机退费 : Form
{
	public ObjectFactory MainFactory = null;

	public AuxAccesser dbLocalHelper = null;

	public MedPOSAccesser dbHelper = null;

	public IAppCommon objAppCommon = null;

	public ISystemProfile objSystemProfile = null;

	public double SumRefundAmount = 0.0;

	public double SumSetRefundAmount = 0.0;

	public string GUID = "";

	public string Billno = "";

	public string PosType = "";

	public string PosCom = "";

	private POSTransAPI_4407_4401 PosApi = new POSTransAPI_4407_4401();

	private IContainer components = null;

	private GroupBox groupBox1;

	private TextBox txtSumSetRefundAmount;

	private Label label2;

	private TextBox txtRefundTransaction;

	private Label label1;

	private TextBox txtSumRefundAmount;

	private Label label6;

	private TextBox txtRefundAmount;

	private Label label3;

	private GroupBox groupBox3;

	private DataGridView gridPosRefund;

	private Button btnEndRefund;

	private Button btnRefund;

	private Button btnTGRefund;

	public 广东银联POS机退费(AuxAccesser dbAccesser, IAppCommon objAppCommon, ObjectFactory MainFactory, MedPOSAccesser dbHelper, string 流水号)
	{
		InitializeComponent();
		dbLocalHelper = dbAccesser;
		this.objAppCommon = objAppCommon;
		this.MainFactory = MainFactory;
		this.dbHelper = dbHelper;
		((Form)this).Load += 广东银联POS机退费_Load;
		Billno = 流水号;
	}

	private void 广东银联POS机退费_Load(object sender, EventArgs e)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		((Control)btnEndRefund).Click += BtnEndRefund_Click;
		((Control)btnRefund).Click += BtnRefund_Click;
		((Control)btnTGRefund).Click += BtnTGRefund_Click;
		PosType = objAppCommon.SystemProfile.ListKey["GDSSZ-PosType"].ToString();
		PosCom = objAppCommon.SystemProfile.ListKey["GDSSZ_PosCom"].ToString();
		if (!dbHelper.GetPosSelDetail_广州明细(Billno))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		DataTable dataTable = dbHelper.dsReturn.Tables[0].Copy();
		if (dataTable.Rows.Count == 0)
		{
			MessageBox.Show("获取退费明细为空");
			((Form)this).DialogResult = (DialogResult)7;
			return;
		}
		SumSetRefundAmount = Convert.ToDouble(dataTable.Rows[0]["金额"].ToString());
		if (PosType == "0")
		{
			((Control)txtRefundTransaction).Text = "传统POS为机手动输入";
		}
		else
		{
			((Control)txtRefundTransaction).Text = dataTable.Rows[0]["交易凭证号"].ToString();
		}
		((Control)txtSumSetRefundAmount).Text = SumSetRefundAmount.ToString();
		((Control)txtRefundAmount).Text = SumSetRefundAmount.ToString();
	}

	private void BtnTGRefund_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (SumRefundAmount > 0.0)
		{
			MessageBox.Show($"当前汇总退款总额({SumRefundAmount}大于0,已发生退费禁止跳过");
			return;
		}
		((Form)this).Close();
		((Form)this).DialogResult = (DialogResult)7;
	}

	private void BtnRefund_Click(object sender, EventArgs e)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("[门店编号]", objAppCommon.LogInfo.OrgCode);
		dictionary.Add("[单据编号]", Billno);
		dictionary.Add("[单据类型]", "7");
		dictionary.Add("[POS类型]", PosType);
		dictionary.Add("[交易类型]", "1");
		dictionary.Add("[内码]", GUID);
		if (!PosApi.PosProcess('1', Convert.ToInt32(Convert.ToDecimal(((Control)txtRefundAmount).Text) * 100m), ((Control)txtRefundTransaction).Text, int.Parse(PosCom), PosType, dictionary))
		{
			MessageBox.Show("银联POS交易失败,错误信息：" + PosApi.ErrMsg);
			return;
		}
		dictionary["[金额]"] = Convert.ToDouble((double)Convert.ToInt32(dictionary["[金额]"].ToString()) / 100.0).ToString();
		if (!dbHelper.POS_SaveConsumption_广州(dictionary))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		SumRefundAmount += Convert.ToDouble(dictionary["[金额]"].ToString());
		((Control)txtSumRefundAmount).Text = SumRefundAmount.ToString();
		if (!dbHelper.GetPosSelDetail_广州(Billno))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
		}
		else
		{
			gridPosRefund.DataSource = dbHelper.dsReturn.Tables[0].Copy();
		}
	}

	private void BtnEndRefund_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (SumSetRefundAmount != SumRefundAmount)
		{
			MessageBox.Show($"当前汇总退款总额({SumRefundAmount})与订单支付总额{SumSetRefundAmount}不一致,禁止结束退费");
			return;
		}
		((Form)this).Close();
		((Form)this).DialogResult = (DialogResult)1;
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
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected Obj, but got Unknown
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected Obj, but got Unknown
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected Obj, but got Unknown
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Expected Obj, but got Unknown
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Expected Obj, but got Unknown
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Expected Obj, but got Unknown
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Expected Obj, but got Unknown
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected Obj, but got Unknown
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Expected Obj, but got Unknown
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Expected Obj, but got Unknown
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Expected Obj, but got Unknown
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		groupBox1 = new GroupBox();
		txtSumSetRefundAmount = new TextBox();
		label2 = new Label();
		txtRefundTransaction = new TextBox();
		label1 = new Label();
		txtSumRefundAmount = new TextBox();
		label6 = new Label();
		txtRefundAmount = new TextBox();
		label3 = new Label();
		groupBox3 = new GroupBox();
		gridPosRefund = new DataGridView();
		btnEndRefund = new Button();
		btnRefund = new Button();
		btnTGRefund = new Button();
		((Control)groupBox1).SuspendLayout();
		((Control)groupBox3).SuspendLayout();
		((ISupportInitialize)gridPosRefund).BeginInit();
		((Control)this).SuspendLayout();
		((Control)groupBox1).Controls.Add((Control)(object)txtSumSetRefundAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label2);
		((Control)groupBox1).Controls.Add((Control)(object)txtRefundTransaction);
		((Control)groupBox1).Controls.Add((Control)(object)label1);
		((Control)groupBox1).Controls.Add((Control)(object)txtSumRefundAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label6);
		((Control)groupBox1).Controls.Add((Control)(object)txtRefundAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label3);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Font = new Font("楷体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)groupBox1).ForeColor = Color.Red;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(499, 213);
		((Control)groupBox1).TabIndex = 24;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "交易信息";
		((Control)txtSumSetRefundAmount).Enabled = false;
		((Control)txtSumSetRefundAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtSumSetRefundAmount).ForeColor = Color.Black;
		((Control)txtSumSetRefundAmount).Location = new Point(268, 121);
		((Control)txtSumSetRefundAmount).Margin = new Padding(2);
		((Control)txtSumSetRefundAmount).Name = "txtSumSetRefundAmount";
		((Control)txtSumSetRefundAmount).Size = new Size(188, 30);
		((Control)txtSumSetRefundAmount).TabIndex = 47;
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label2).ForeColor = Color.Black;
		((Control)label2).Location = new Point(33, 124);
		((Control)label2).Margin = new Padding(2, 0, 2, 0);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(230, 20);
		((Control)label2).TabIndex = 46;
		((Control)label2).Text = "订单总退款金额（元）:";
		((Control)txtRefundTransaction).Enabled = false;
		((Control)txtRefundTransaction).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtRefundTransaction).ForeColor = Color.Black;
		((Control)txtRefundTransaction).Location = new Point(268, 36);
		((Control)txtRefundTransaction).Margin = new Padding(2);
		((Control)txtRefundTransaction).Name = "txtRefundTransaction";
		((Control)txtRefundTransaction).Size = new Size(188, 30);
		((Control)txtRefundTransaction).TabIndex = 45;
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label1).ForeColor = Color.Black;
		((Control)label1).Location = new Point(33, 39);
		((Control)label1).Margin = new Padding(2, 0, 2, 0);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(167, 20);
		((Control)label1).TabIndex = 44;
		((Control)label1).Text = "退款订单交易号:";
		((Control)txtSumRefundAmount).Enabled = false;
		((Control)txtSumRefundAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtSumRefundAmount).ForeColor = Color.Black;
		((Control)txtSumRefundAmount).Location = new Point(268, 161);
		((Control)txtSumRefundAmount).Margin = new Padding(2);
		((Control)txtSumRefundAmount).Name = "txtSumRefundAmount";
		((Control)txtSumRefundAmount).Size = new Size(188, 30);
		((Control)txtSumRefundAmount).TabIndex = 43;
		((Control)label6).AutoSize = true;
		((Control)label6).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label6).ForeColor = Color.Black;
		((Control)label6).Location = new Point(33, 164);
		((Control)label6).Margin = new Padding(2, 0, 2, 0);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(209, 20);
		((Control)label6).TabIndex = 42;
		((Control)label6).Text = "汇总退款金额（元）:";
		((Control)txtRefundAmount).Enabled = false;
		((Control)txtRefundAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtRefundAmount).ForeColor = Color.Black;
		((Control)txtRefundAmount).Location = new Point(268, 77);
		((Control)txtRefundAmount).Margin = new Padding(2);
		((Control)txtRefundAmount).Name = "txtRefundAmount";
		((Control)txtRefundAmount).Size = new Size(188, 30);
		((Control)txtRefundAmount).TabIndex = 39;
		((Control)label3).AutoSize = true;
		((Control)label3).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label3).ForeColor = Color.Black;
		((Control)label3).Location = new Point(33, 80);
		((Control)label3).Margin = new Padding(2, 0, 2, 0);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(209, 20);
		((Control)label3).TabIndex = 35;
		((Control)label3).Text = "实际退款金额（元）:";
		((Control)groupBox3).Controls.Add((Control)(object)gridPosRefund);
		((Control)groupBox3).Dock = (DockStyle)1;
		((Control)groupBox3).Font = new Font("楷体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)groupBox3).ForeColor = Color.Red;
		((Control)groupBox3).Location = new Point(0, 213);
		((Control)groupBox3).Name = "groupBox3";
		((Control)groupBox3).Size = new Size(499, 242);
		((Control)groupBox3).TabIndex = 25;
		groupBox3.TabStop = false;
		((Control)groupBox3).Text = "已退款信息";
		gridPosRefund.AllowUserToAddRows = false;
		gridPosRefund.AllowUserToDeleteRows = false;
		gridPosRefund.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		((Control)gridPosRefund).Dock = (DockStyle)5;
		((Control)gridPosRefund).Location = new Point(3, 22);
		((Control)gridPosRefund).Margin = new Padding(2);
		((Control)gridPosRefund).Name = "gridPosRefund";
		gridPosRefund.ReadOnly = true;
		gridPosRefund.RowHeadersWidth = 51;
		gridPosRefund.RowTemplate.Height = 27;
		((Control)gridPosRefund).Size = new Size(493, 217);
		((Control)gridPosRefund).TabIndex = 1;
		((Control)btnEndRefund).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnEndRefund).Location = new Point(185, 486);
		((Control)btnEndRefund).Margin = new Padding(2);
		((Control)btnEndRefund).Name = "btnEndRefund";
		((Control)btnEndRefund).Size = new Size(138, 42);
		((Control)btnEndRefund).TabIndex = 27;
		((Control)btnEndRefund).Text = "结束退费";
		((ButtonBase)btnEndRefund).UseVisualStyleBackColor = true;
		((Control)btnRefund).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnRefund).Location = new Point(43, 486);
		((Control)btnRefund).Margin = new Padding(2);
		((Control)btnRefund).Name = "btnRefund";
		((Control)btnRefund).Size = new Size(138, 42);
		((Control)btnRefund).TabIndex = 26;
		((Control)btnRefund).Text = "退费";
		((ButtonBase)btnRefund).UseVisualStyleBackColor = true;
		((Control)btnTGRefund).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnTGRefund).Location = new Point(327, 486);
		((Control)btnTGRefund).Margin = new Padding(2);
		((Control)btnTGRefund).Name = "btnTGRefund";
		((Control)btnTGRefund).Size = new Size(138, 42);
		((Control)btnTGRefund).TabIndex = 28;
		((Control)btnTGRefund).Text = "跳过退费";
		((ButtonBase)btnTGRefund).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(499, 561);
		((Control)this).Controls.Add((Control)(object)btnTGRefund);
		((Control)this).Controls.Add((Control)(object)btnEndRefund);
		((Control)this).Controls.Add((Control)(object)btnRefund);
		((Control)this).Controls.Add((Control)(object)groupBox3);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "广东银联POS机退费";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "广东银联POS机退费";
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)groupBox3).ResumeLayout(false);
		((ISupportInitialize)gridPosRefund).EndInit();
		((Control)this).ResumeLayout(false);
	}
}
