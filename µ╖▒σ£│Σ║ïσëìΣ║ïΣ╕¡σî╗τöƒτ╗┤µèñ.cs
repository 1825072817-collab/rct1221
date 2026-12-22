using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance.ERPPOS_接口调用;

public class 深圳事前事中医生维护 : Form
{
	public DataSet YSRecord = new DataSet();

	private MedPOSAccesser dbHelper = null;

	private IContainer components = null;

	private BrowGrid GridData;

	private Button btn_添加;

	private Button btn_删除;

	private Button btn_退出;

	private Label label1;

	private TextBox txt_编码;

	private Label label2;

	private TextBox txt_名称;

	public 深圳事前事中医生维护(MedPOSAccesser dbHelper)
	{
		InitializeComponent();
		this.dbHelper = dbHelper;
		((Form)this).Load += 深圳事前事中医生维护_Load;
		((Control)btn_添加).Click += Btn_添加_Click;
		((Control)btn_删除).Click += Btn_删除_Click;
		((Control)btn_退出).Click += Btn_退出_Click;
	}

	private void Btn_退出_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Btn_删除_Click(object sender, EventArgs e)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (!GridUtils.CheckSelectedRows("清单上传", GridData.advGridView))
		{
			return;
		}
		DataTable dataTable = GridUtils.ImportSelectedRows(GridData.advGridView);
		foreach (DataRow row in dataTable.Rows)
		{
			if (!dbHelper.DelDoctor_RX(row["编码"].ToString()))
			{
				MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
				return;
			}
		}
		深圳事前事中医生维护_Load(null, null);
	}

	private void Btn_添加_Click(object sender, EventArgs e)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)txt_编码).Text == "" || ((Control)txt_名称).Text == "")
		{
			MessageBox.Show("医生编码、名称不能为空");
		}
		else if (!dbHelper.InsertDoctor_RX(((Control)txt_编码).Text, ((Control)txt_名称).Text))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
		}
		else
		{
			深圳事前事中医生维护_Load(null, null);
		}
	}

	private void 深圳事前事中医生维护_Load(object sender, EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!dbHelper.GetDoctor_RX("YBRomens广东省医保-医师选择处方"))
		{
			MessageBox.Show(dbHelper.ErrorMsg, "系统提示");
			return;
		}
		YSRecord = (DataSet)dbHelper.ReturnHash["Data"];
		((CollectionBase)(object)((ColumnView)GridData.advGridView).Columns).Clear();
		GridData.BoundToDataSet(YSRecord, YSRecord.Tables[0].TableName);
		GridData.advGridView.BestFitColumns();
		((Control)GridData).Visible = true;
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
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		GridData = new BrowGrid();
		btn_添加 = new Button();
		btn_删除 = new Button();
		btn_退出 = new Button();
		label1 = new Label();
		txt_编码 = new TextBox();
		label2 = new Label();
		txt_名称 = new TextBox();
		((Control)this).SuspendLayout();
		((ControlBase)GridData).CtrlObject = null;
		((Control)GridData).Dock = (DockStyle)2;
		((ControlBase)GridData).FacadeURL = "";
		GridData.IsAllowSelected = true;
		GridData.IsUseColumnColor = false;
		GridData.KeyField = "";
		((ControlBase)GridData).LinkType = (emLinkType)0;
		((Control)GridData).Location = new Point(0, 89);
		((Control)GridData).Margin = new Padding(2);
		((Control)GridData).Name = "GridData";
		((ControlBase)GridData).NetInfo = "";
		((ControlBase)GridData).RemoteDataType = "";
		((ControlBase)GridData).RemoteUserGuid = "";
		GridData.ShowCaption = false;
		((Control)GridData).Size = new Size(487, 197);
		((ControlBase)GridData).SysDate = new DateTime(0L);
		((Control)GridData).TabIndex = 93;
		GridData.TipCaption = "";
		((Control)GridData).Visible = false;
		((Control)btn_添加).Location = new Point(237, 12);
		((Control)btn_添加).Name = "btn_添加";
		((Control)btn_添加).Size = new Size(75, 33);
		((Control)btn_添加).TabIndex = 94;
		((Control)btn_添加).Text = "数据添加";
		((ButtonBase)btn_添加).UseVisualStyleBackColor = true;
		((Control)btn_删除).Location = new Point(318, 12);
		((Control)btn_删除).Name = "btn_删除";
		((Control)btn_删除).Size = new Size(75, 33);
		((Control)btn_删除).TabIndex = 95;
		((Control)btn_删除).Text = "数据删除";
		((ButtonBase)btn_删除).UseVisualStyleBackColor = true;
		((Control)btn_退出).Location = new Point(399, 12);
		((Control)btn_退出).Name = "btn_退出";
		((Control)btn_退出).Size = new Size(75, 33);
		((Control)btn_退出).TabIndex = 96;
		((Control)btn_退出).Text = "退出";
		((ButtonBase)btn_退出).UseVisualStyleBackColor = true;
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(17, 22);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(53, 12);
		((Control)label1).TabIndex = 97;
		((Control)label1).Text = "医生编码";
		((Control)txt_编码).Location = new Point(76, 19);
		((Control)txt_编码).Name = "txt_编码";
		((Control)txt_编码).Size = new Size(146, 21);
		((Control)txt_编码).TabIndex = 98;
		((Control)label2).AutoSize = true;
		((Control)label2).Location = new Point(17, 56);
		((Control)label2).Name = "label2";
		((Control)label2).Size = new Size(53, 12);
		((Control)label2).TabIndex = 99;
		((Control)label2).Text = "医生名称";
		((Control)txt_名称).Location = new Point(76, 53);
		((Control)txt_名称).Name = "txt_名称";
		((Control)txt_名称).Size = new Size(146, 21);
		((Control)txt_名称).TabIndex = 100;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(487, 286);
		((Control)this).Controls.Add((Control)(object)txt_名称);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)txt_编码);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)btn_退出);
		((Control)this).Controls.Add((Control)(object)btn_删除);
		((Control)this).Controls.Add((Control)(object)btn_添加);
		((Control)this).Controls.Add((Control)(object)GridData);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "深圳事前事中医生维护";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "深圳事前事中医生维护";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
