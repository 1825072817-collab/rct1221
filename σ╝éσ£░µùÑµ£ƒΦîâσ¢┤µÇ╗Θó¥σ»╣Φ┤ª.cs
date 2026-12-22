using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppFactory;
using Drug.AppInterface;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class 异地日期范围总额对账 : FormBase, IInsureMainApp
{
	public class YearItem
	{
		public string DisplayText { get; set; }

		public int Value { get; set; }
	}

	private string MedCode = "";

	private string MedName = "";

	private string ErrorMsg = "";

	private MainAppFactory MainApp = null;

	private ObjectFactory MainFactory = null;

	private AuxAccesser dbLocalHelper = null;

	private MedPOSAccesser dbHelper = null;

	private InsureClient WebClientYB = null;

	private DataSet 异地对账数据 = new DataSet();

	private int NubRow = 10;

	private IContainer components = null;

	private Panel panel1;

	private Button btn_YD_AcctGet;

	private GroupBox groupBox2;

	private BrowGrid Grid_AcctZXYD;

	private Button btn_YD_AcctCancel;

	private Button btn_YD_AcctConfirm;

	private Label label1;

	private TextBox txt_startrow;

	private ComboBox cmbYear;

	private Label label2;

	private ComboBox cmbMonth;

	private Label label7;

	private Label label12;

	public ISystemProfile ParaSystem => MainApp.SystemProfile;

	public ILogInfo OprLogIn => MainApp.LogInfo;

	public IDBAccesser Accesser => MainApp.Accesser;

	public AuxAccesser DataClient => dbLocalHelper;

	public InsureClient ClientYB => WebClientYB;

	public 异地日期范围总额对账()
	{
		InitializeComponent();
		((Form)this).Load += 异地日期范围总额对账_Load;
	}

	private void 异地日期范围总额对账_Load(object sender, EventArgs e)
	{
		if (!CreateObject())
		{
			((Form)this).Close();
			return;
		}
		((Control)btn_YD_AcctGet).Click += Btn_YD_AcctGet_Click;
		((Control)btn_YD_AcctConfirm).Click += Btn_YD_AcctConfirm_Click;
		((Control)btn_YD_AcctCancel).Click += Btn_YD_AcctCancel_Click;
		((Control)txt_startrow).Text = "0";
		int month = DateTime.Now.Month;
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new DictionaryEntry("一月", "01"));
		arrayList.Add(new DictionaryEntry("二月", "02"));
		arrayList.Add(new DictionaryEntry("三月", "03"));
		arrayList.Add(new DictionaryEntry("四月", "04"));
		arrayList.Add(new DictionaryEntry("五月", "05"));
		arrayList.Add(new DictionaryEntry("六月", "06"));
		arrayList.Add(new DictionaryEntry("七月", "07"));
		arrayList.Add(new DictionaryEntry("八月", "08"));
		arrayList.Add(new DictionaryEntry("九月", "09"));
		arrayList.Add(new DictionaryEntry("十月", "10"));
		arrayList.Add(new DictionaryEntry("十一月", "11"));
		arrayList.Add(new DictionaryEntry("十二月", "12"));
		cmbMonth.DataSource = arrayList;
		((ListControl)cmbMonth).DisplayMember = "Key";
		((ListControl)cmbMonth).ValueMember = "Value";
		((ListControl)cmbMonth).SelectedIndex = month - 1;
		((Control)cmbMonth).Enabled = true;
		List<YearItem> list = new List<YearItem>();
		int year = DateTime.Now.Year;
		for (int i = 2000; i < 2099; i++)
		{
			list.Add(new YearItem
			{
				DisplayText = i + "年",
				Value = i
			});
		}
		cmbYear.DataSource = list;
		((ListControl)cmbYear).DisplayMember = "DisplayText";
		((ListControl)cmbYear).ValueMember = "Value";
		((ListControl)cmbYear).SelectedValue = year;
		((Control)btn_YD_AcctGet).Enabled = true;
	}

	public void Get_3206()
	{
		string text = ((ListControl)cmbYear).SelectedValue.ToString();
		string text2 = ((ListControl)cmbMonth).SelectedValue.ToString();
		string text3 = "01";
		string text4 = DateTime.DaysInMonth(int.Parse(text), int.Parse(text2)).ToString();
		string text5 = text + "-" + text2 + "-" + text3;
		string 结束日期 = text + "-" + text2 + "-" + text4;
		if (!dbLocalHelper.异地对账数据查询_Time(((ListControl)cmbYear).SelectedValue.ToString() + ((ListControl)cmbMonth).SelectedValue.ToString()))
		{
			LogHelper.WriteLog("异地对账数据查询_Time", dbLocalHelper.ErrorMsg);
			return;
		}
		DataSet dataSet = dbLocalHelper.dsReturn.Copy();
		if (!dbLocalHelper.异地对账数据查询(dataSet.Tables[0].Rows[0]["结算时间"].ToString(), 结束日期, ((ListControl)cmbYear).SelectedValue.ToString() + ((ListControl)cmbMonth).SelectedValue.ToString()))
		{
			LogHelper.WriteLog("异地对账数据查询", dbLocalHelper.ErrorMsg);
			return;
		}
		异地对账数据 = dbLocalHelper.dsReturn.Copy();
		if (异地对账数据.Tables != null)
		{
			((CollectionBase)(object)((ColumnView)Grid_AcctZXYD.advGridView).Columns).Clear();
			Grid_AcctZXYD.BoundToDataSet(异地对账数据, 异地对账数据.Tables[0].TableName);
			Grid_AcctZXYD.advGridView.BestFitColumns();
			ArrayList arrayList = new ArrayList();
			arrayList.Add("中心端总费用");
			arrayList.Add("本地总费用");
			arrayList.Add("统筹基金支付");
			arrayList.Add("个人账户支付");
			arrayList.Add("经办机构支付总额");
			SetSummaryItem(Grid_AcctZXYD, arrayList);
			((Control)btn_YD_AcctConfirm).Enabled = true;
		}
	}

	private void Btn_YD_AcctGet_Click(object sender, EventArgs e)
	{
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		string 总行数 = "0";
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		DataSet dataSet = new DataSet();
		int num2 = 0;
		do
		{
			if (!ClientYB.提取异地清分明细_3260(((ListControl)cmbYear).SelectedValue.ToString(), ((ListControl)cmbMonth).SelectedValue.ToString(), ((Control)txt_startrow).Text, ref 总行数))
			{
				stringBuilder.AppendLine("开始序号：" + num2 + " 结束序号：" + (num2 + 100) + " 接口调用错误信息：" + ClientYB.ErrorMsg);
			}
			if (总行数 == "0")
			{
				break;
			}
			dataSet = ClientYB.dsReturn.Copy();
			if (dataSet.Tables.Count > 0 && !dbLocalHelper.异地对账数据保存(dataSet.Tables[0], num2.ToString(), (num2 + 100).ToString(), ((ListControl)cmbYear).SelectedValue.ToString() + ((ListControl)cmbMonth).SelectedValue.ToString()))
			{
				stringBuilder.AppendLine("开始序号：" + num2 + " 结束序号：" + (num2 + 100) + " 数据保存错误信息：" + dbLocalHelper.ErrorMsg);
			}
			num2 += 100;
			num++;
			((Control)txt_startrow).Text = num.ToString();
		}
		while (num.ToString() == 总行数);
		if (stringBuilder.ToString() != "")
		{
			MessageBox.Show("本月如果已确认完成，请无视下方报错\r\n" + stringBuilder.ToString());
		}
		Get_3206();
	}

	private void Btn_YD_AcctConfirm_Click(object sender, EventArgs e)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DataRow row in 异地对账数据.Tables[0].Rows)
		{
			if (row["本地单据对账结果"].ToString() != "对账成功")
			{
				stringBuilder.AppendLine("结算ID:" + row["结算流水号"].ToString() + "：对账不平");
			}
			if (row["本地金额对账结果"].ToString() != "金额平")
			{
				stringBuilder.AppendLine("结算ID:" + row["结算流水号"].ToString() + "：金额不平");
			}
			if (row["确认标志"].ToString() == "1")
			{
				stringBuilder.AppendLine("结算ID:" + row["结算流水号"].ToString() + "：已确认，无法二次确认");
			}
		}
		if (stringBuilder.ToString() != "")
		{
			MessageBox.Show(stringBuilder.ToString() + "\r\n已拦截确认，详细原因看上方提示信息");
		}
		else if (!ClientYB.异地清分结果确认_3261(((ListControl)cmbYear).SelectedValue.ToString(), ((ListControl)cmbMonth).SelectedValue.ToString(), 异地对账数据.Tables[0].Rows.Count.ToString(), 异地对账数据.Tables[0]))
		{
			MessageBox.Show("异地清分结果确认" + ClientYB.ErrorMsg);
			LogHelper.WriteLog("异地清分结果确认", ClientYB.ErrorMsg);
		}
		else if (!dbLocalHelper.异地对账数据确认修改("1", 异地对账数据.Tables[0], ((ListControl)cmbYear).SelectedValue.ToString() + ((ListControl)cmbMonth).SelectedValue.ToString()))
		{
			MessageBox.Show("异地清分结果确认" + dbLocalHelper.ErrorMsg);
			LogHelper.WriteLog("异地对账数据查询", dbLocalHelper.ErrorMsg);
		}
		else
		{
			MessageBox.Show("确认成功");
			Get_3206();
		}
	}

	private void Btn_YD_AcctCancel_Click(object sender, EventArgs e)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (!ClientYB.异地清分结果确认回退_3262(((ListControl)cmbYear).SelectedValue.ToString(), ((ListControl)cmbMonth).SelectedValue.ToString(), "0"))
		{
			MessageBox.Show("异地清分结果撤销" + ClientYB.ErrorMsg);
			LogHelper.WriteLog("异地清分结果确认", ClientYB.ErrorMsg);
		}
		else if (!dbLocalHelper.异地对账数据确认修改_ALL("0", ((ListControl)cmbYear).SelectedValue.ToString() + ((ListControl)cmbMonth).SelectedValue.ToString()))
		{
			MessageBox.Show("异地清分结果撤销" + dbLocalHelper.ErrorMsg);
			LogHelper.WriteLog("异地清分结果撤销", dbLocalHelper.ErrorMsg);
		}
		else
		{
			MessageBox.Show("回退成功");
			Get_3206();
		}
	}

	private void SetSummaryItem(BrowGrid browGrid, ArrayList arrList)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		browGrid.advGridView.OptionsView.ShowFooter = true;
		foreach (string arr in arrList)
		{
			if (((ColumnView)browGrid.advGridView).Columns.Contains(((ColumnView)browGrid.advGridView).Columns[arr]))
			{
				((CollectionBase)(object)((ColumnView)browGrid.advGridView).Columns[arr].Summary).Clear();
				((GridSummaryItemCollection)((ColumnView)browGrid.advGridView).Columns[arr].Summary).AddRange(new GridSummaryItem[1] { (GridSummaryItem)new GridColumnSummaryItem((SummaryItemType)0) });
			}
		}
	}

	private bool CreateObject()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		MedCode = "YBKGDSSZ";
		MedName = "基线版医保";
		MainFactory = ObjectFactory.GetInstance();
		MainApp = MainFactory.CreateMainAppFactory(MedCode, MedName, base.facadeURL, base.linkType);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (!MainFactory.InitPara(MedCode, MedName, (IAppCommon)(object)MainApp, ParaItemCheck: true))
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper = MainFactory.CreatePOSAccesser(MedCode, MedName, (IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		dbHelper.LoadOpenSQL();
		dbLocalHelper = MainFactory.CreateLocalAccesser((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		WebClientYB = MainFactory.CreateInsureClient((IAppCommon)(object)MainApp);
		if (MainFactory.HasError)
		{
			MessageBox.Show(MainFactory.ErrorMsg, "系统提示");
			return false;
		}
		if (!FYearPeriodUtils.Load((IAppCommon)(object)MainApp, ClientYB))
		{
			MessageBox.Show(FYearPeriodUtils.ErrorMsg, "业务周期号加载");
			return false;
		}
		ClientYB.InitSignNo();
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((FormBase)this).Dispose(disposing);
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
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected Obj, but got Unknown
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Expected Obj, but got Unknown
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Expected Obj, but got Unknown
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Expected Obj, but got Unknown
		panel1 = new Panel();
		cmbYear = new ComboBox();
		btn_YD_AcctCancel = new Button();
		btn_YD_AcctConfirm = new Button();
		label2 = new Label();
		cmbMonth = new ComboBox();
		label7 = new Label();
		label1 = new Label();
		txt_startrow = new TextBox();
		btn_YD_AcctGet = new Button();
		groupBox2 = new GroupBox();
		Grid_AcctZXYD = new BrowGrid();
		label12 = new Label();
		((Control)panel1).SuspendLayout();
		((Control)groupBox2).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)panel1).Controls.Add((Control)(object)label12);
		((Control)panel1).Controls.Add((Control)(object)cmbYear);
		((Control)panel1).Controls.Add((Control)(object)btn_YD_AcctCancel);
		((Control)panel1).Controls.Add((Control)(object)btn_YD_AcctConfirm);
		((Control)panel1).Controls.Add((Control)(object)label2);
		((Control)panel1).Controls.Add((Control)(object)cmbMonth);
		((Control)panel1).Controls.Add((Control)(object)label7);
		((Control)panel1).Controls.Add((Control)(object)label1);
		((Control)panel1).Controls.Add((Control)(object)txt_startrow);
		((Control)panel1).Controls.Add((Control)(object)btn_YD_AcctGet);
		((Control)panel1).Dock = (DockStyle)1;
		((Control)panel1).Location = new Point(0, 0);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(1092, 61);
		((Control)panel1).TabIndex = 1;
		((ListControl)cmbYear).FormattingEnabled = true;
		((Control)cmbYear).Location = new Point(44, 22);
		((Control)cmbYear).Name = "cmbYear";
		((Control)cmbYear).Size = new Size(63, 20);
		((Control)cmbYear).TabIndex = 102;
		((Control)btn_YD_AcctCancel).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_YD_AcctCancel).Location = new Point(651, 17);
		((Control)btn_YD_AcctCancel).Name = "btn_YD_AcctCancel";
		((Control)btn_YD_AcctCancel).Size = new Size(151, 30);
		((Control)btn_YD_AcctCancel).TabIndex = 68;
		((Control)btn_YD_AcctCancel).Text = "3-异地清分结果撤销";
		((ButtonBase)btn_YD_AcctCancel).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_YD_AcctCancel).UseVisualStyleBackColor = true;
		((Control)btn_YD_AcctConfirm).Enabled = false;
		((Control)btn_YD_AcctConfirm).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_YD_AcctConfirm).Location = new Point(494, 17);
		((Control)btn_YD_AcctConfirm).Name = "btn_YD_AcctConfirm";
		((Control)btn_YD_AcctConfirm).Size = new Size(151, 30);
		((Control)btn_YD_AcctConfirm).TabIndex = 67;
		((Control)btn_YD_AcctConfirm).Text = "2-异地清分结果确认";
		((ButtonBase)btn_YD_AcctConfirm).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_YD_AcctConfirm).UseVisualStyleBackColor = true;
		((Control)label2).Location = new Point(9, 21);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(36, 23);
		((Control)label2).TabIndex = 101;
		((Control)label2).Text = "年份:";
		label2.TextAlign = (ContentAlignment)16;
		((Control)cmbMonth).Enabled = false;
		((ListControl)cmbMonth).FormattingEnabled = true;
		((Control)cmbMonth).Location = new Point(150, 23);
		((Control)cmbMonth).Name = "cmbMonth";
		((Control)cmbMonth).Size = new Size(52, 20);
		((Control)cmbMonth).TabIndex = 100;
		((Control)label7).Location = new Point(113, 21);
		((Control)label7).Name = "label7";
		((Control)label7).Size = new Size(36, 23);
		((Control)label7).TabIndex = 99;
		((Control)label7).Text = "月份:";
		label7.TextAlign = (ContentAlignment)16;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(208, 26);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(41, 12);
		((Control)label1).TabIndex = 71;
		((Control)label1).Text = "页数：";
		((Control)txt_startrow).Location = new Point(253, 22);
		((Control)txt_startrow).Name = "txt_startrow";
		((Control)txt_startrow).Size = new Size(64, 21);
		((Control)txt_startrow).TabIndex = 70;
		((Control)btn_YD_AcctGet).Enabled = false;
		((Control)btn_YD_AcctGet).Font = new Font("宋体", 10.5f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_YD_AcctGet).Location = new Point(337, 17);
		((Control)btn_YD_AcctGet).Name = "btn_YD_AcctGet";
		((Control)btn_YD_AcctGet).Size = new Size(151, 30);
		((Control)btn_YD_AcctGet).TabIndex = 48;
		((Control)btn_YD_AcctGet).Text = "1-异地清算明细查询";
		((ButtonBase)btn_YD_AcctGet).TextAlign = (ContentAlignment)16;
		((ButtonBase)btn_YD_AcctGet).UseVisualStyleBackColor = true;
		((Control)groupBox2).Controls.Add((Control)(object)Grid_AcctZXYD);
		((Control)groupBox2).Dock = (DockStyle)5;
		((Control)groupBox2).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)groupBox2).ForeColor = Color.Red;
		((Control)groupBox2).Location = new Point(0, 61);
		((Control)groupBox2).Name = "groupBox2";
		((Control)groupBox2).Size = new Size(1092, 532);
		((Control)groupBox2).TabIndex = 90;
		groupBox2.TabStop = false;
		((Control)groupBox2).Text = "中心端异地结算数据";
		((ControlBase)Grid_AcctZXYD).CtrlObject = null;
		((Control)Grid_AcctZXYD).Dock = (DockStyle)5;
		((ControlBase)Grid_AcctZXYD).FacadeURL = "";
		Grid_AcctZXYD.IsAllowSelected = false;
		Grid_AcctZXYD.IsUseColumnColor = false;
		Grid_AcctZXYD.KeyField = "";
		((ControlBase)Grid_AcctZXYD).LinkType = (emLinkType)0;
		((Control)Grid_AcctZXYD).Location = new Point(3, 17);
		((Control)Grid_AcctZXYD).Margin = new Padding(2);
		((Control)Grid_AcctZXYD).Name = "Grid_AcctZXYD";
		((ControlBase)Grid_AcctZXYD).NetInfo = "";
		((ControlBase)Grid_AcctZXYD).RemoteDataType = "";
		((ControlBase)Grid_AcctZXYD).RemoteUserGuid = "";
		Grid_AcctZXYD.ShowCaption = false;
		((Control)Grid_AcctZXYD).Size = new Size(1086, 512);
		((ControlBase)Grid_AcctZXYD).SysDate = new DateTime(0L);
		((Control)Grid_AcctZXYD).TabIndex = 84;
		Grid_AcctZXYD.TipCaption = "";
		((Control)label12).AutoSize = true;
		((Control)label12).Font = new Font("宋体", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)label12).ForeColor = Color.Red;
		((Control)label12).Location = new Point(946, 42);
		((Control)label12).Name = "label12";
		((Control)label12).Size = new Size(140, 12);
		((Control)label12).TabIndex = 207;
		((Control)label12).Text = "版本日期：2026-06-12";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1092, 593);
		((Control)this).Controls.Add((Control)(object)groupBox2);
		((Control)this).Controls.Add((Control)(object)panel1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "异地日期范围总额对账";
		((Control)this).Text = "异地日期范围总额对账";
		((Control)panel1).ResumeLayout(false);
		((Control)panel1).PerformLayout();
		((Control)groupBox2).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
