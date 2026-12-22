using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppFactory;
using Drug.AppInterface;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frmYBProcedure : Form, IFormApp
{
	private string lsh = "";

	private bool IsSuccess = false;

	private string cardInfo = "";

	private string cardInfoText = "";

	private string subStractAmount = "";

	private string poolAmt = "";

	private bool isReturnFee = false;

	private string returnAmt = "0";

	private ITrans trans = null;

	private bool MainInit = false;

	private MainAppFactory MainApp = null;

	private string medCode = "YBKGDSSZ";

	private string medName = "长沙医保";

	private string inputID = "0";

	private DataSet dsReadCard = new DataSet();

	private Dictionary<string, string> ListCardKeys = new Dictionary<string, string>();

	private IContainer components = null;

	private GroupBox groupBox1;

	private TextBox txtLSH;

	private Label label4;

	private Button 退费;

	private Button 销售;

	private Button 医保辅助;

	private TextBox txtSellOutReturnAmount;

	private Label label1;

	private RichTextBox txtinput;

	private Button btnDemo;

	private Button 测试用例验证;

	private Button button1;

	private Button 目录新增;

	private Button btn药品目录匹配查询;

	private Button btn读卡测试;

	public string BillNo
	{
		get
		{
			lsh = ((Control)txtLSH).Text;
			return lsh;
		}
	}

	public bool YBResult
	{
		get
		{
			return IsSuccess;
		}
		set
		{
			IsSuccess = value;
		}
	}

	public string YBCardInfo
	{
		get
		{
			return cardInfo;
		}
		set
		{
			cardInfo = value;
		}
	}

	public string YBCardInfoText
	{
		get
		{
			return cardInfoText;
		}
		set
		{
			cardInfoText = value;
		}
	}

	public string DeductAmount
	{
		get
		{
			return subStractAmount;
		}
		set
		{
			subStractAmount = value;
		}
	}

	public string PoolInfo
	{
		get
		{
			return poolAmt;
		}
		set
		{
			poolAmt = value;
		}
	}

	public string BillType
	{
		get
		{
			if (!isReturnFee)
			{
				return "5";
			}
			return "7";
		}
	}

	public string SellOutReturnAmount
	{
		get
		{
			return returnAmt;
		}
		set
		{
			returnAmt = value;
		}
	}

	public string MedCode
	{
		get
		{
			return medCode;
		}
		set
		{
			medCode = value;
		}
	}

	public string MedName
	{
		get
		{
			return medName;
		}
		set
		{
			medName = value;
		}
	}

	public string InputID
	{
		get
		{
			return inputID;
		}
		set
		{
			inputID = value;
		}
	}

	public frmYBProcedure()
	{
		InitializeComponent();
	}

	private bool Init()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (MainInit)
		{
			return false;
		}
		MainApp = MainAppFactory.GetInstance();
		MainApp.MedCode = MedCode;
		if (!MainApp.Init("", (emLinkType)0))
		{
			MessageBox.Show("初始化主程序对象失败，请不要做任何操作！", "系统提示");
			return false;
		}
		bool flag = false;
		trans = MainApp.GetMedTrans((IFormApp)(object)this, ref flag);
		if (trans == null)
		{
			MessageBox.Show("初始化交易对象失败，请不要做任何操作！", "系统提示");
			return false;
		}
		if (!trans.Init())
		{
			return false;
		}
		return true;
	}

	private void 退费_Click(object sender, EventArgs e)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (!Init() || !trans.Open())
		{
			return;
		}
		DeductAmount = "0";
		SellOutReturnAmount = ((Control)txtSellOutReturnAmount).Text;
		isReturnFee = true;
		if (!trans.GetPersonCardInfo(new Hashtable()))
		{
			return;
		}
		MessageBox.Show("读卡成功！");
		if (trans.UnPreExpense(new Hashtable()))
		{
			MessageBox.Show("预结算成功！");
			if (trans.UnExense(new Hashtable()) && trans.Close())
			{
				MessageBox.Show("退费结算成功！");
			}
		}
	}

	private void 销售_Click(object sender, EventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!Init() || !trans.Open() || !trans.GetPersonCardInfo(new Hashtable()))
		{
			return;
		}
		MessageBox.Show("读卡成功！");
		if (trans.PreExpense(new Hashtable()))
		{
			MessageBox.Show("预结算成功！");
			if (trans.Expense(new Hashtable()) && trans.Close())
			{
				MessageBox.Show("结算成功！");
			}
		}
	}

	private void 医保辅助_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		frmHandle frmHandle2 = new frmHandle();
		try
		{
			((Form)frmHandle2).ShowDialog();
		}
		finally
		{
			((IDisposable)frmHandle2)?.Dispose();
		}
	}

	private void btnDemo_Click(object sender, EventArgs e)
	{
	}

	private void 测试用例验证_Click(object sender, EventArgs e)
	{
	}

	private void button1_Click(object sender, EventArgs e)
	{
	}

	private void 目录新增_Click(object sender, EventArgs e)
	{
	}

	private void btn药品目录匹配查询_Click(object sender, EventArgs e)
	{
	}

	private void btn读卡测试_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		frmReadICCheck frmReadICCheck2 = new frmReadICCheck();
		try
		{
			((Form)frmReadICCheck2).ShowDialog();
		}
		finally
		{
			((IDisposable)frmReadICCheck2)?.Dispose();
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
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		groupBox1 = new GroupBox();
		btn读卡测试 = new Button();
		btn药品目录匹配查询 = new Button();
		目录新增 = new Button();
		button1 = new Button();
		测试用例验证 = new Button();
		btnDemo = new Button();
		txtSellOutReturnAmount = new TextBox();
		label1 = new Label();
		医保辅助 = new Button();
		销售 = new Button();
		退费 = new Button();
		txtLSH = new TextBox();
		label4 = new Label();
		txtinput = new RichTextBox();
		((Control)groupBox1).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)groupBox1).Controls.Add((Control)(object)btn读卡测试);
		((Control)groupBox1).Controls.Add((Control)(object)btn药品目录匹配查询);
		((Control)groupBox1).Controls.Add((Control)(object)目录新增);
		((Control)groupBox1).Controls.Add((Control)(object)button1);
		((Control)groupBox1).Controls.Add((Control)(object)测试用例验证);
		((Control)groupBox1).Controls.Add((Control)(object)btnDemo);
		((Control)groupBox1).Controls.Add((Control)(object)txtSellOutReturnAmount);
		((Control)groupBox1).Controls.Add((Control)(object)label1);
		((Control)groupBox1).Controls.Add((Control)(object)医保辅助);
		((Control)groupBox1).Controls.Add((Control)(object)销售);
		((Control)groupBox1).Controls.Add((Control)(object)退费);
		((Control)groupBox1).Controls.Add((Control)(object)txtLSH);
		((Control)groupBox1).Controls.Add((Control)(object)label4);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(754, 152);
		((Control)groupBox1).TabIndex = 11;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "主体交易";
		((Control)btn读卡测试).Location = new Point(576, 90);
		((Control)btn读卡测试).Name = "btn读卡测试";
		((Control)btn读卡测试).Size = new Size(75, 23);
		((Control)btn读卡测试).TabIndex = 39;
		((Control)btn读卡测试).Text = "读卡测试";
		((ButtonBase)btn读卡测试).UseVisualStyleBackColor = true;
		((Control)btn读卡测试).Click += btn读卡测试_Click;
		((Control)btn药品目录匹配查询).Location = new Point(454, 90);
		((Control)btn药品目录匹配查询).Name = "btn药品目录匹配查询";
		((Control)btn药品目录匹配查询).Size = new Size(116, 23);
		((Control)btn药品目录匹配查询).TabIndex = 38;
		((Control)btn药品目录匹配查询).Text = "药品目录匹配查询";
		((ButtonBase)btn药品目录匹配查询).UseVisualStyleBackColor = true;
		((Control)btn药品目录匹配查询).Click += btn药品目录匹配查询_Click;
		((Control)目录新增).Location = new Point(614, 12);
		((Control)目录新增).Name = "目录新增";
		((Control)目录新增).Size = new Size(103, 23);
		((Control)目录新增).TabIndex = 37;
		((Control)目录新增).Text = "目录新增";
		((ButtonBase)目录新增).UseVisualStyleBackColor = true;
		((Control)目录新增).Click += 目录新增_Click;
		((Control)button1).Location = new Point(614, 41);
		((Control)button1).Name = "button1";
		((Control)button1).Size = new Size(103, 23);
		((Control)button1).TabIndex = 36;
		((Control)button1).Text = "button1";
		((ButtonBase)button1).UseVisualStyleBackColor = true;
		((Control)button1).Click += button1_Click;
		((Control)测试用例验证).Location = new Point(533, 41);
		((Control)测试用例验证).Name = "测试用例验证";
		((Control)测试用例验证).Size = new Size(88, 23);
		((Control)测试用例验证).TabIndex = 35;
		((Control)测试用例验证).Text = "测试用例验证";
		((ButtonBase)测试用例验证).UseVisualStyleBackColor = true;
		((Control)测试用例验证).Click += 测试用例验证_Click;
		((Control)btnDemo).Location = new Point(533, 12);
		((Control)btnDemo).Name = "btnDemo";
		((Control)btnDemo).Size = new Size(75, 23);
		((Control)btnDemo).TabIndex = 34;
		((Control)btnDemo).Text = " 测试用例";
		((ButtonBase)btnDemo).UseVisualStyleBackColor = true;
		((Control)btnDemo).Click += btnDemo_Click;
		((Control)txtSellOutReturnAmount).Location = new Point(97, 61);
		((Control)txtSellOutReturnAmount).Name = "txtSellOutReturnAmount";
		((Control)txtSellOutReturnAmount).Size = new Size(267, 21);
		((Control)txtSellOutReturnAmount).TabIndex = 33;
		((Control)txtSellOutReturnAmount).Text = "-1";
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(12, 64);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(53, 12);
		((Control)label1).TabIndex = 32;
		((Control)label1).Text = "销售退费";
		((Control)医保辅助).Location = new Point(373, 90);
		((Control)医保辅助).Name = "医保辅助";
		((Control)医保辅助).Size = new Size(75, 23);
		((Control)医保辅助).TabIndex = 31;
		((Control)医保辅助).Text = "医保辅助";
		((ButtonBase)医保辅助).UseVisualStyleBackColor = true;
		((Control)医保辅助).Click += 医保辅助_Click;
		((Control)销售).Location = new Point(373, 29);
		((Control)销售).Name = "销售";
		((Control)销售).Size = new Size(75, 23);
		((Control)销售).TabIndex = 30;
		((Control)销售).Text = "2-销售";
		((ButtonBase)销售).UseVisualStyleBackColor = true;
		((Control)销售).Click += 销售_Click;
		((Control)退费).Location = new Point(373, 61);
		((Control)退费).Name = "退费";
		((Control)退费).Size = new Size(75, 23);
		((Control)退费).TabIndex = 29;
		((Control)退费).Text = "3-退费";
		((ButtonBase)退费).UseVisualStyleBackColor = true;
		((Control)退费).Click += 退费_Click;
		((Control)txtLSH).Location = new Point(97, 29);
		((Control)txtLSH).Name = "txtLSH";
		((Control)txtLSH).Size = new Size(267, 21);
		((Control)txtLSH).TabIndex = 12;
		((Control)txtLSH).Text = "10121202106170207";
		txtLSH.TextAlign = (HorizontalAlignment)1;
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(12, 32);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(65, 12);
		((Control)label4).TabIndex = 11;
		((Control)label4).Text = "销售流水号";
		((Control)txtinput).Dock = (DockStyle)5;
		((Control)txtinput).Location = new Point(0, 152);
		((Control)txtinput).Name = "txtinput";
		((Control)txtinput).Size = new Size(754, 151);
		((Control)txtinput).TabIndex = 12;
		((Control)txtinput).Text = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(754, 303);
		((Control)this).Controls.Add((Control)(object)txtinput);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frmYBProcedure";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "医保过程调用";
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox1).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
