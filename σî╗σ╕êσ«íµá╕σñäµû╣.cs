using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;
using Spire.PdfViewer.Forms;

namespace Drug.AppWin.Insurance;

public class 医师审核处方 : Form
{
	private DataSet 处方信息 = new DataSet();

	private DataSet 执业医师 = new DataSet();

	private ISystemProfile objSystemProfile = null;

	private string Type = "";

	private IContainer components = null;

	private Button Btn_YSSM;

	private ComboBox ComBox_审核状态;

	private Label label5;

	private Label label4;

	private ComboBox ComBox_执业医师;

	private Label label3;

	private TextBox Box_身份证号;

	private Label label2;

	private Label label1;

	private TextBox Box_电子令牌;

	private Button Btn_QX;

	private Button Btn_QR;

	private Panel panel1;

	private Panel panel2;

	private Panel panel3;

	private GroupBox groupBox3;

	private BrowGrid GridCFMZXX;

	private GroupBox groupBox1;

	private BrowGrid GridCFXX;

	private GroupBox groupBox4;

	private PdfViewer PDFViewCF;

	private GroupBox groupBox2;

	private BrowGrid GridCFMX;

	public string 电子令牌 => ((Control)Box_电子令牌).Text;

	public string 身份证号 => ((Control)Box_身份证号).Text;

	public string 审核状态 => ((ListControl)ComBox_审核状态).SelectedValue.ToString();

	public string 审核理由 => ((Control)ComBox_审核状态).Text.ToString();

	public string 执业医师编号 => ((ListControl)ComBox_执业医师).SelectedValue.ToString();

	public string 执业医师姓名 => ((Control)ComBox_执业医师).Text.ToString();

	public 医师审核处方(string StdType, DataSet 处方信息, DataSet 执业医师, ISystemProfile objSystemProfile)
	{
		((Form)this).Load += 电子二维码界面_Load;
		InitializeComponent();
		Type = StdType;
		if (StdType == "市直双通道")
		{
			((Control)label2).Visible = false;
			((Control)Btn_YSSM).Visible = false;
			((Control)Box_电子令牌).Visible = false;
		}
		this.处方信息 = 处方信息;
		this.执业医师 = 执业医师;
		this.objSystemProfile = objSystemProfile;
	}

	private void 电子二维码界面_Load(object sender, EventArgs e)
	{
		((Control)Btn_QR).Click += Btn_QR_Click;
		((Control)Btn_QX).Click += Btn_QX_Click;
		((Control)Btn_YSSM).Click += Btn_YSSM_Click;
		((CollectionBase)(object)((ColumnView)GridCFXX.advGridView).Columns).Clear();
		GridCFXX.BoundToDataSet(处方信息, 处方信息.Tables["处方信息"].TableName);
		GridCFXX.advGridView.BestFitColumns();
		((Control)GridCFXX).Visible = true;
		((CollectionBase)(object)((ColumnView)GridCFMX.advGridView).Columns).Clear();
		GridCFMX.BoundToDataSet(处方信息, 处方信息.Tables["处方明细"].TableName);
		GridCFMX.advGridView.BestFitColumns();
		((Control)GridCFMX).Visible = true;
		if (处方信息.Tables.Contains("门诊信息"))
		{
			((CollectionBase)(object)((ColumnView)GridCFMZXX.advGridView).Columns).Clear();
			GridCFMZXX.BoundToDataSet(处方信息, 处方信息.Tables["门诊信息"].TableName);
			GridCFMZXX.advGridView.BestFitColumns();
			((Control)GridCFMZXX).Visible = true;
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new DictionaryEntry("审核通过 ", "1"));
		arrayList.Add(new DictionaryEntry("审核不通过 ", "2"));
		arrayList.Add(new DictionaryEntry("已审核 ", "3"));
		ComBox_审核状态.DataSource = arrayList;
		((ListControl)ComBox_审核状态).DisplayMember = "Key";
		((ListControl)ComBox_审核状态).ValueMember = "Value";
		((ListControl)ComBox_审核状态).SelectedIndex = 0;
		ComBox_执业医师.DataSource = 执业医师.Tables[0];
		((ListControl)ComBox_执业医师).DisplayMember = "DisplayMember";
		((ListControl)ComBox_执业医师).ValueMember = "ValueMember";
		((ListControl)ComBox_执业医师).SelectedIndex = 0;
		if (Type == "职工双通道")
		{
			byte[] buffer = Convert.FromBase64String(处方信息.Tables["处方信息"].Rows[0]["处方原件"].ToString());
			string text = Environment.CurrentDirectory + "\\处方图片";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = text + "\\" + 处方信息.Tables["处方信息"].Rows[0]["医保处方编号"].ToString() + "." + 处方信息.Tables["处方信息"].Rows[0]["处方文件后缀"].ToString();
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			BinaryWriter binaryWriter = new BinaryWriter(File.Open(path, FileMode.CreateNew));
			binaryWriter.Write(buffer);
			binaryWriter.Close();
			Stream stream = new MemoryStream(buffer);
			PDFViewCF.LoadFromStream(stream);
		}
	}

	private void Btn_YSSM_Click(object sender, EventArgs e)
	{
	}

	private void Btn_QX_Click(object sender, EventArgs e)
	{
		((Form)this).DialogResult = (DialogResult)2;
		((Form)this).Close();
	}

	private void Btn_QR_Click(object sender, EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)Box_电子令牌).Text.ToString() == "" && Type == "职工双通道")
		{
			MessageBox.Show("医师电子凭证没有输入！", "系统提示");
		}
		else if ((int)MessageBox.Show("您确认是否已经审核过该处方，如果已经审核则将跳过审核过程", "系统提醒", (MessageBoxButtons)4) == 6)
		{
			DataRow dataRow = 执业医师.Tables[0].Select("Code='" + ((ListControl)ComBox_执业医师).SelectedValue.ToString() + "'")[0];
			((Control)Box_身份证号).Text = dataRow["CERTNO"].ToString();
			((Form)this).DialogResult = (DialogResult)1;
			((Form)this).Close();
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
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Expected Obj, but got Unknown
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		Btn_YSSM = new Button();
		ComBox_审核状态 = new ComboBox();
		label5 = new Label();
		label4 = new Label();
		ComBox_执业医师 = new ComboBox();
		label3 = new Label();
		Box_身份证号 = new TextBox();
		label2 = new Label();
		label1 = new Label();
		Box_电子令牌 = new TextBox();
		Btn_QX = new Button();
		Btn_QR = new Button();
		panel1 = new Panel();
		panel3 = new Panel();
		groupBox3 = new GroupBox();
		GridCFMZXX = new BrowGrid();
		groupBox4 = new GroupBox();
		PDFViewCF = new PdfViewer();
		groupBox1 = new GroupBox();
		GridCFXX = new BrowGrid();
		groupBox2 = new GroupBox();
		GridCFMX = new BrowGrid();
		panel2 = new Panel();
		((Control)panel1).SuspendLayout();
		((Control)panel3).SuspendLayout();
		((Control)groupBox3).SuspendLayout();
		((Control)groupBox4).SuspendLayout();
		((Control)groupBox1).SuspendLayout();
		((Control)groupBox2).SuspendLayout();
		((Control)panel2).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)Btn_YSSM).Location = new Point(847, 49);
		((Control)Btn_YSSM).Name = "Btn_YSSM";
		((Control)Btn_YSSM).Size = new Size(99, 23);
		((Control)Btn_YSSM).TabIndex = 107;
		((Control)Btn_YSSM).Text = "药师扫码";
		((ButtonBase)Btn_YSSM).UseVisualStyleBackColor = true;
		((ListControl)ComBox_审核状态).FormattingEnabled = true;
		((Control)ComBox_审核状态).Location = new Point(604, 50);
		((Control)ComBox_审核状态).Name = "ComBox_审核状态";
		((Control)ComBox_审核状态).Size = new Size(121, 20);
		((Control)ComBox_审核状态).TabIndex = 106;
		((Control)label5).AutoSize = true;
		((Control)label5).Location = new Point(536, 54);
		((Control)label5).Name = "label5";
		((Control)label5).Size = new Size(65, 12);
		((Control)label5).TabIndex = 105;
		((Control)label5).Text = "审核状态：";
		((Control)label4).AutoSize = true;
		((Control)label4).Location = new Point(322, 53);
		((Control)label4).Name = "label4";
		((Control)label4).Size = new Size(65, 12);
		((Control)label4).TabIndex = 104;
		((Control)label4).Text = "执业医师：";
		((ListControl)ComBox_执业医师).FormattingEnabled = true;
		((Control)ComBox_执业医师).Location = new Point(390, 50);
		((Control)ComBox_执业医师).Name = "ComBox_执业医师";
		((Control)ComBox_执业医师).Size = new Size(128, 20);
		((Control)ComBox_执业医师).TabIndex = 103;
		((Control)label3).AutoSize = true;
		((Control)label3).Location = new Point(322, 80);
		((Control)label3).Name = "label3";
		((Control)label3).Size = new Size(65, 12);
		((Control)label3).TabIndex = 102;
		((Control)label3).Text = "身份证号：";
		((Control)Box_身份证号).Enabled = false;
		((Control)Box_身份证号).Location = new Point(390, 75);
		((Control)Box_身份证号).Name = "Box_身份证号";
		((Control)Box_身份证号).Size = new Size(128, 21);
		((Control)Box_身份证号).TabIndex = 101;
		((Control)Box_身份证号).Text = "身份证信息会默认赋值";
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(536, 79);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(65, 12);
		((Control)label2).TabIndex = 100;
		((Control)label2).Text = "电子令牌：";
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("宋体", 18f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label1).ForeColor = Color.Red;
		((Control)label1).Location = new Point(487, 9);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(160, 24);
		((Control)label1).TabIndex = 99;
		((Control)label1).Text = "医师审核处方";
		((Control)Box_电子令牌).Location = new Point(604, 75);
		((Control)Box_电子令牌).Name = "Box_电子令牌";
		((Control)Box_电子令牌).Size = new Size(121, 21);
		((Control)Box_电子令牌).TabIndex = 97;
		((Control)Btn_QX).Location = new Point(742, 77);
		((Control)Btn_QX).Name = "Btn_QX";
		((Control)Btn_QX).Size = new Size(99, 23);
		((Control)Btn_QX).TabIndex = 98;
		((Control)Btn_QX).Text = "取消";
		((ButtonBase)Btn_QX).UseVisualStyleBackColor = true;
		((Control)Btn_QR).Location = new Point(742, 48);
		((Control)Btn_QR).Name = "Btn_QR";
		((Control)Btn_QR).Size = new Size(99, 23);
		((Control)Btn_QR).TabIndex = 96;
		((Control)Btn_QR).Text = "审核";
		((ButtonBase)Btn_QR).UseVisualStyleBackColor = true;
		((Control)panel1).Controls.Add((Control)(object)panel3);
		((Control)panel1).Controls.Add((Control)(object)panel2);
		((Control)panel1).Dock = (DockStyle)5;
		((Control)panel1).Location = new Point(0, 0);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(1199, 811);
		((Control)panel1).TabIndex = 8;
		((Control)panel3).Controls.Add((Control)(object)groupBox3);
		((Control)panel3).Controls.Add((Control)(object)groupBox4);
		((Control)panel3).Controls.Add((Control)(object)groupBox1);
		((Control)panel3).Controls.Add((Control)(object)groupBox2);
		((Control)panel3).Dock = (DockStyle)5;
		((Control)panel3).Location = new Point(0, 111);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(1199, 700);
		((Control)panel3).TabIndex = 1;
		((Control)groupBox3).Controls.Add((Control)(object)GridCFMZXX);
		((Control)groupBox3).Location = new Point(852, 348);
		((Control)groupBox3).Name = "groupBox3";
		((Control)groupBox3).Size = new Size(345, 137);
		((Control)groupBox3).TabIndex = 94;
		groupBox3.TabStop = false;
		((Control)groupBox3).Text = "门诊信息";
		((ControlBase)GridCFMZXX).CtrlObject = null;
		((Control)GridCFMZXX).Dock = (DockStyle)5;
		((ControlBase)GridCFMZXX).FacadeURL = "";
		GridCFMZXX.IsAllowSelected = false;
		GridCFMZXX.IsUseColumnColor = false;
		GridCFMZXX.KeyField = "";
		((ControlBase)GridCFMZXX).LinkType = (emLinkType)0;
		((Control)GridCFMZXX).Location = new Point(3, 17);
		((Control)GridCFMZXX).Margin = new Padding(2);
		((Control)GridCFMZXX).Name = "GridCFMZXX";
		((ControlBase)GridCFMZXX).NetInfo = "";
		((ControlBase)GridCFMZXX).RemoteDataType = "";
		((ControlBase)GridCFMZXX).RemoteUserGuid = "";
		GridCFMZXX.ShowCaption = false;
		((Control)GridCFMZXX).Size = new Size(339, 117);
		((ControlBase)GridCFMZXX).SysDate = new DateTime(0L);
		((Control)GridCFMZXX).TabIndex = 89;
		GridCFMZXX.TipCaption = "";
		((Control)GridCFMZXX).Visible = false;
		((Control)groupBox4).Controls.Add((Control)(object)PDFViewCF);
		((Control)groupBox4).Dock = (DockStyle)1;
		((Control)groupBox4).Location = new Point(0, 0);
		((Control)groupBox4).Name = "groupBox4";
		((Control)groupBox4).Size = new Size(1199, 337);
		((Control)groupBox4).TabIndex = 91;
		groupBox4.TabStop = false;
		((Control)groupBox4).Text = "处方图片";
		((Control)PDFViewCF).Dock = (DockStyle)5;
		PDFViewCF.FindTextHighLightColor = Color.FromArgb(200, 153, 193, 218);
		PDFViewCF.FormFillEnabled = false;
		PDFViewCF.IgnoreCase = false;
		PDFViewCF.IsToolBarVisible = true;
		((Control)PDFViewCF).Location = new Point(3, 17);
		((Control)PDFViewCF).Name = "PDFViewCF";
		PDFViewCF.OnRenderPageExceptionEvent = null;
		((Control)PDFViewCF).Size = new Size(1193, 317);
		((Control)PDFViewCF).TabIndex = 0;
		((Control)PDFViewCF).Text = "PDFViewCF";
		PDFViewCF.ViewerBackgroundColor = Color.FromArgb(229, 229, 229);
		((Control)groupBox1).Controls.Add((Control)(object)GridCFXX);
		((Control)groupBox1).Location = new Point(5, 343);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(845, 142);
		((Control)groupBox1).TabIndex = 93;
		groupBox1.TabStop = false;
		((Control)groupBox1).Text = "处方信息";
		((ControlBase)GridCFXX).CtrlObject = null;
		((Control)GridCFXX).Dock = (DockStyle)5;
		((ControlBase)GridCFXX).FacadeURL = "";
		GridCFXX.IsAllowSelected = false;
		GridCFXX.IsUseColumnColor = false;
		GridCFXX.KeyField = "";
		((ControlBase)GridCFXX).LinkType = (emLinkType)0;
		((Control)GridCFXX).Location = new Point(3, 17);
		((Control)GridCFXX).Margin = new Padding(2);
		((Control)GridCFXX).Name = "GridCFXX";
		((ControlBase)GridCFXX).NetInfo = "";
		((ControlBase)GridCFXX).RemoteDataType = "";
		((ControlBase)GridCFXX).RemoteUserGuid = "";
		GridCFXX.ShowCaption = false;
		((Control)GridCFXX).Size = new Size(839, 122);
		((ControlBase)GridCFXX).SysDate = new DateTime(0L);
		((Control)GridCFXX).TabIndex = 90;
		GridCFXX.TipCaption = "";
		((Control)GridCFXX).Visible = false;
		((Control)groupBox2).Controls.Add((Control)(object)GridCFMX);
		((Control)groupBox2).Dock = (DockStyle)2;
		((Control)groupBox2).Location = new Point(0, 490);
		((Control)groupBox2).Name = "groupBox2";
		((Control)groupBox2).Size = new Size(1199, 210);
		((Control)groupBox2).TabIndex = 1;
		groupBox2.TabStop = false;
		((Control)groupBox2).Text = "处方明细";
		((ControlBase)GridCFMX).CtrlObject = null;
		((Control)GridCFMX).Dock = (DockStyle)5;
		((ControlBase)GridCFMX).FacadeURL = "";
		GridCFMX.IsAllowSelected = false;
		GridCFMX.IsUseColumnColor = false;
		GridCFMX.KeyField = "";
		((ControlBase)GridCFMX).LinkType = (emLinkType)0;
		((Control)GridCFMX).Location = new Point(3, 17);
		((Control)GridCFMX).Margin = new Padding(2);
		((Control)GridCFMX).Name = "GridCFMX";
		((ControlBase)GridCFMX).NetInfo = "";
		((ControlBase)GridCFMX).RemoteDataType = "";
		((ControlBase)GridCFMX).RemoteUserGuid = "";
		GridCFMX.ShowCaption = false;
		((Control)GridCFMX).Size = new Size(1193, 190);
		((ControlBase)GridCFMX).SysDate = new DateTime(0L);
		((Control)GridCFMX).TabIndex = 89;
		GridCFMX.TipCaption = "";
		((Control)GridCFMX).Visible = false;
		((Control)panel2).Controls.Add((Control)(object)Btn_YSSM);
		((Control)panel2).Controls.Add((Control)(object)ComBox_审核状态);
		((Control)panel2).Controls.Add((Control)(object)label5);
		((Control)panel2).Controls.Add((Control)(object)label4);
		((Control)panel2).Controls.Add((Control)(object)ComBox_执业医师);
		((Control)panel2).Controls.Add((Control)(object)label3);
		((Control)panel2).Controls.Add((Control)(object)Box_身份证号);
		((Control)panel2).Controls.Add((Control)(object)label2);
		((Control)panel2).Controls.Add((Control)(object)label1);
		((Control)panel2).Controls.Add((Control)(object)Box_电子令牌);
		((Control)panel2).Controls.Add((Control)(object)Btn_QX);
		((Control)panel2).Controls.Add((Control)(object)Btn_QR);
		((Control)panel2).Dock = (DockStyle)1;
		((Control)panel2).Location = new Point(0, 0);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(1199, 111);
		((Control)panel2).TabIndex = 0;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1199, 811);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "医师审核处方";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)panel1).ResumeLayout(false);
		((Control)panel3).ResumeLayout(false);
		((Control)groupBox3).ResumeLayout(false);
		((Control)groupBox4).ResumeLayout(false);
		((Control)groupBox1).ResumeLayout(false);
		((Control)groupBox2).ResumeLayout(false);
		((Control)panel2).ResumeLayout(false);
		((Control)panel2).PerformLayout();
		((Control)this).ResumeLayout(false);
	}
}
