using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppInterface;

namespace Drug.AppWin.Insurance;

public class 广东银联POS机收款 : Form
{
	public ObjectFactory MainFactory = null;

	public AuxAccesser dbLocalHelper = null;

	public MedPOSAccesser dbHelper = null;

	public IAppCommon objAppCommon = null;

	private POSTransAPI_4407_4401 PosApi = new POSTransAPI_4407_4401();

	public string PosType = "";

	public string PosCom = "";

	private DataSet SaleRecord = null;

	private string 费用明细总额 = "";

	private string 医保可支付金额 = "";

	public string Billno = "";

	public double SumDeductionAmount = 0.0;

	private IContainer components = null;

	private GroupBox groupBox1;

	private TextBox txtSumDeductionAmount;

	private Label label6;

	private TextBox txtPayableAmount;

	private Label label5;

	private TextBox txtDeductionAmount;

	private TextBox txtYbAmount;

	private TextBox txtERPAmount;

	private Label label4;

	private Label label3;

	private Label label2;

	private GroupBox groupBox3;

	private DataGridView gridPosPay;

	private Button btnEndPay;

	private Button btnExit;

	private Button btnPay;

	public 广东银联POS机收款(AuxAccesser dbAccesser, IAppCommon objAppCommon, ObjectFactory MainFactory, MedPOSAccesser dbHelper, string 费用明细总额, string 医保可支付金额, string 流水号)
	{
		InitializeComponent();
		dbLocalHelper = dbAccesser;
		this.objAppCommon = objAppCommon;
		this.MainFactory = MainFactory;
		this.dbHelper = dbHelper;
		((Form)this).Load += 广东银联POS机收款_Load;
		this.费用明细总额 = 费用明细总额;
		this.医保可支付金额 = 医保可支付金额;
		Billno = 流水号;
	}

	private void 广东银联POS机收款_Load(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		((Form)this).ControlBox = false;
		((Control)this).KeyDown += FrmPay_KeyDown;
		((Control)btnEndPay).Click += BtnEndPay_Click;
		((Control)btnExit).Click += BtnExit_Click;
		((Control)btnPay).Click += BtnPay_Click;
		gridPosPay.SelectionMode = (DataGridViewSelectionMode)1;
		PosType = objAppCommon.SystemProfile.ListKey["GDSSZ-PosType"].ToString();
		PosCom = objAppCommon.SystemProfile.ListKey["GDSSZ_PosCom"].ToString();
		((Control)txtERPAmount).Text = 费用明细总额;
		((Control)txtYbAmount).Text = 费用明细总额;
		((Control)txtPayableAmount).Text = 医保可支付金额;
		((Control)txtDeductionAmount).Text = 医保可支付金额;
		((Control)txtSumDeductionAmount).Text = SumDeductionAmount.ToString();
	}

	private void BtnPay_Click(object sender, EventArgs e)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("[门店编号]", objAppCommon.LogInfo.OrgCode);
		dictionary.Add("[单据编号]", Billno);
		dictionary.Add("[单据类型]", "5");
		dictionary.Add("[POS类型]", PosType);
		dictionary.Add("[交易类型]", "0");
		dictionary.Add("[内码]", Guid.NewGuid().ToString());
		if (Convert.ToDouble(((Control)txtDeductionAmount).Text) > Convert.ToDouble(((Control)txtPayableAmount).Text))
		{
			MessageBox.Show("当前输入的【实际扣款金额】>【医保可支付金额】,不允许支付");
			return;
		}
		if (Convert.ToDouble(((Control)txtDeductionAmount).Text) <= 0.0)
		{
			MessageBox.Show("支付金额需要大于0");
			return;
		}
		if (PosCom == "")
		{
			PosCom = "0";
		}
		if (!PosApi.PosProcess('0', Convert.ToInt32(Convert.ToDouble(((Control)txtDeductionAmount).Text) * 100.0), "", int.Parse(PosCom), PosType, dictionary))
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
		SumDeductionAmount += Convert.ToDouble(dictionary["[金额]"].ToString());
		((Control)txtSumDeductionAmount).Text = SumDeductionAmount.ToString();
		((Control)txtPayableAmount).Text = (Convert.ToDouble(((Control)txtPayableAmount).Text) - Convert.ToDouble(dictionary["[金额]"].ToString())).ToString();
		((Control)txtDeductionAmount).Text = ((Control)txtPayableAmount).Text;
		if (!dbHelper.GetPosSelDetail_广州(Billno))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
		}
		else
		{
			gridPosPay.DataSource = dbHelper.dsReturn.Tables[0].Copy();
		}
	}

	private void BtnExit_Click(object sender, EventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (SumDeductionAmount > 0.0)
		{
			MessageBox.Show("当前订单已经发生扣款，扣款金额为：" + SumDeductionAmount + "禁止取消");
			return;
		}
		DialogResult val = MessageBox.Show("您确定要取消么？", "取消确认", (MessageBoxButtons)1);
		if ((int)val == 1)
		{
			((Form)this).DialogResult = (DialogResult)7;
			((Form)this).Close();
		}
	}

	private void BtnEndPay_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		DialogResult val = MessageBox.Show($"是否要结束本次银联POS收款？当前收款金额({SumDeductionAmount})", "取消确认", (MessageBoxButtons)1);
		if ((int)val == 1)
		{
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
		}
	}

	private void FrmPay_KeyDown(object sender, KeyEventArgs e)
	{
		throw new NotImplementedException();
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
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected Obj, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected Obj, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected Obj, but got Unknown
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected Obj, but got Unknown
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Expected Obj, but got Unknown
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Expected Obj, but got Unknown
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Expected Obj, but got Unknown
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Expected Obj, but got Unknown
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Expected Obj, but got Unknown
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Expected Obj, but got Unknown
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Expected Obj, but got Unknown
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Expected Obj, but got Unknown
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Expected Obj, but got Unknown
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Expected Obj, but got Unknown
		//IL_0c2c: Unknown result type (might be due to invalid IL or missing references)
		groupBox1 = new GroupBox();
		txtSumDeductionAmount = new TextBox();
		label6 = new Label();
		txtPayableAmount = new TextBox();
		label5 = new Label();
		txtDeductionAmount = new TextBox();
		txtYbAmount = new TextBox();
		txtERPAmount = new TextBox();
		label4 = new Label();
		label3 = new Label();
		label2 = new Label();
		groupBox3 = new GroupBox();
		gridPosPay = new DataGridView();
		btnEndPay = new Button();
		btnExit = new Button();
		btnPay = new Button();
		((Control)groupBox1).SuspendLayout();
		((Control)groupBox3).SuspendLayout();
		((ISupportInitialize)gridPosPay).BeginInit();
		((Control)this).SuspendLayout();
		((Control)groupBox1).Controls.Add((Control)(object)txtSumDeductionAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label6);
		((Control)groupBox1).Controls.Add((Control)(object)txtPayableAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label5);
		((Control)groupBox1).Controls.Add((Control)(object)txtDeductionAmount);
		((Control)groupBox1).Controls.Add((Control)(object)txtYbAmount);
		((Control)groupBox1).Controls.Add((Control)(object)txtERPAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label4);
		((Control)groupBox1).Controls.Add((Control)(object)label3);
		((Control)groupBox1).Controls.Add((Control)(object)label2);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Font = new Font("楷体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)groupBox1).ForeColor = Color.Red;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(499, 246);
		((Control)groupBox1).TabIndex = 20;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "交易信息";
		((Control)txtSumDeductionAmount).Enabled = false;
		((Control)txtSumDeductionAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtSumDeductionAmount).ForeColor = Color.Black;
		((Control)txtSumDeductionAmount).Location = new Point(269, 200);
		((Control)txtSumDeductionAmount).Margin = new Padding(2);
		((Control)txtSumDeductionAmount).Name = "txtSumDeductionAmount";
		((Control)txtSumDeductionAmount).Size = new Size(188, 30);
		((Control)txtSumDeductionAmount).TabIndex = 43;
		((Control)label6).AutoSize = true;
		((Control)label6).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label6).ForeColor = Color.Black;
		((Control)label6).Location = new Point(34, 203);
		((Control)label6).Margin = new Padding(2, 0, 2, 0);
		((Control)label6).Name = "label6";
		((Control)label6).Size = new Size(209, 20);
		((Control)label6).TabIndex = 42;
		((Control)label6).Text = "汇总扣款金额（元）:";
		((Control)txtPayableAmount).Enabled = false;
		((Control)txtPayableAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtPayableAmount).ForeColor = Color.Black;
		((Control)txtPayableAmount).Location = new Point(269, 112);
		((Control)txtPayableAmount).Margin = new Padding(2);
		((Control)txtPayableAmount).Name = "txtPayableAmount";
		((Control)txtPayableAmount).Size = new Size(188, 30);
		((Control)txtPayableAmount).TabIndex = 41;
		((Control)label5).AutoSize = true;
		((Control)label5).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label5).ForeColor = Color.Black;
		((Control)label5).Location = new Point(34, 115);
		((Control)label5).Margin = new Padding(2, 0, 2, 0);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(230, 20);
		((Control)label5).TabIndex = 40;
		((Control)label5).Text = "医保可支付金额（元）:";
		((Control)txtDeductionAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtDeductionAmount).ForeColor = Color.Black;
		((Control)txtDeductionAmount).Location = new Point(269, 156);
		((Control)txtDeductionAmount).Margin = new Padding(2);
		((Control)txtDeductionAmount).Name = "txtDeductionAmount";
		((Control)txtDeductionAmount).Size = new Size(188, 30);
		((Control)txtDeductionAmount).TabIndex = 39;
		((Control)txtYbAmount).Enabled = false;
		((Control)txtYbAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtYbAmount).ForeColor = Color.Black;
		((Control)txtYbAmount).Location = new Point(269, 68);
		((Control)txtYbAmount).Margin = new Padding(2);
		((Control)txtYbAmount).Name = "txtYbAmount";
		((Control)txtYbAmount).Size = new Size(188, 30);
		((Control)txtYbAmount).TabIndex = 38;
		((Control)txtERPAmount).Enabled = false;
		((Control)txtERPAmount).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtERPAmount).ForeColor = Color.Black;
		((Control)txtERPAmount).Location = new Point(269, 24);
		((Control)txtERPAmount).Margin = new Padding(2);
		((Control)txtERPAmount).Name = "txtERPAmount";
		((Control)txtERPAmount).Size = new Size(188, 30);
		((Control)txtERPAmount).TabIndex = 37;
		((Control)label4).AutoSize = true;
		((Control)label4).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label4).ForeColor = Color.Black;
		((Control)label4).Location = new Point(34, 71);
		((Control)label4).Margin = new Padding(2, 0, 2, 0);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(167, 20);
		((Control)label4).TabIndex = 36;
		((Control)label4).Text = "医保总额（元）:";
		((Control)label3).AutoSize = true;
		((Control)label3).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label3).ForeColor = Color.Black;
		((Control)label3).Location = new Point(34, 159);
		((Control)label3).Margin = new Padding(2, 0, 2, 0);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(209, 20);
		((Control)label3).TabIndex = 35;
		((Control)label3).Text = "实际扣款金额（元）:";
		((Control)label2).AutoSize = true;
		((Control)label2).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label2).ForeColor = Color.Black;
		((Control)label2).Location = new Point(34, 27);
		((Control)label2).Margin = new Padding(2, 0, 2, 0);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(209, 20);
		((Control)label2).TabIndex = 33;
		((Control)label2).Text = "当前收款总额（元）:";
		((Control)groupBox3).Controls.Add((Control)(object)gridPosPay);
		((Control)groupBox3).Dock = (DockStyle)1;
		((Control)groupBox3).Font = new Font("楷体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)groupBox3).ForeColor = Color.Red;
		((Control)groupBox3).Location = new Point(0, 246);
		((Control)groupBox3).Name = "groupBox3";
		((Control)groupBox3).Size = new Size(499, 242);
		((Control)groupBox3).TabIndex = 21;
		groupBox3.TabStop = false;
		((Control)groupBox3).Text = "已扣款信息";
		gridPosPay.AllowUserToAddRows = false;
		gridPosPay.AllowUserToDeleteRows = false;
		gridPosPay.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		((Control)gridPosPay).Dock = (DockStyle)5;
		((Control)gridPosPay).Location = new Point(3, 22);
		((Control)gridPosPay).Margin = new Padding(2);
		((Control)gridPosPay).Name = "gridPosPay";
		gridPosPay.ReadOnly = true;
		gridPosPay.RowHeadersWidth = 51;
		gridPosPay.RowTemplate.Height = 27;
		((Control)gridPosPay).Size = new Size(493, 217);
		((Control)gridPosPay).TabIndex = 1;
		((Control)btnEndPay).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnEndPay).ForeColor = Color.Red;
		((Control)btnEndPay).Location = new Point(171, 503);
		((Control)btnEndPay).Margin = new Padding(2);
		((Control)btnEndPay).Name = "btnEndPay";
		((Control)btnEndPay).Size = new Size(158, 42);
		((Control)btnEndPay).TabIndex = 24;
		((Control)btnEndPay).Text = "结束扣款";
		((ButtonBase)btnEndPay).UseVisualStyleBackColor = true;
		((Control)btnExit).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnExit).Location = new Point(333, 503);
		((Control)btnExit).Margin = new Padding(2);
		((Control)btnExit).Name = "btnExit";
		((Control)btnExit).Size = new Size(158, 42);
		((Control)btnExit).TabIndex = 23;
		((Control)btnExit).Text = "取消";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((Control)btnPay).Font = new Font("楷体", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)btnPay).Location = new Point(9, 503);
		((Control)btnPay).Margin = new Padding(2);
		((Control)btnPay).Name = "btnPay";
		((Control)btnPay).Size = new Size(158, 42);
		((Control)btnPay).TabIndex = 22;
		((Control)btnPay).Text = "扣款";
		((ButtonBase)btnPay).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(499, 561);
		((Control)this).Controls.Add((Control)(object)btnEndPay);
		((Control)this).Controls.Add((Control)(object)btnExit);
		((Control)this).Controls.Add((Control)(object)btnPay);
		((Control)this).Controls.Add((Control)(object)groupBox3);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "广东银联POS机收款";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "广东银联POS机收款";
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)groupBox3).ResumeLayout(false);
		((ISupportInitialize)gridPosPay).EndInit();
		((Control)this).ResumeLayout(false);
	}
}
