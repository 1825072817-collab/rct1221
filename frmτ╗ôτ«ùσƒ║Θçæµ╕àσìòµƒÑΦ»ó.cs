using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Base;
using Drug.AppInterface;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm结算基金清单查询 : Form
{
	private string ErrorMsg = "";

	private AuxAccesser dbHelper = null;

	public Dictionary<string, decimal> AcctList = new Dictionary<string, decimal>();

	private IDBAccesser objAccesser = null;

	private ISystemProfile objSystemProfile = null;

	private ILogInfo objLogInfo = null;

	private InsureClient ClientYB = null;

	private DataSet DicData = new DataSet();

	private DataSet dsJS = new DataSet();

	private DataSet dsSFXM = new DataSet();

	private DataSet dsFund = new DataSet();

	private DataSet dsZD = new DataSet();

	private DataSet dsUpLoad = new DataSet();

	private string jsID = "";

	private string psnno = "";

	private IContainer components = null;

	private GroupBox groupBox1;

	private StatusStrip statusStrip1;

	private BrowGrid GridJS;

	private TabControl tabList;

	private TabPage tabJS;

	private TabPage tabFund;

	private BrowGrid GridFund;

	private TabPage tabSFXM;

	private BrowGrid GridSFXM;

	private TabPage tabZD;

	private BrowGrid GridZD;

	private Button btnCancel;

	public bool FormLoad()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!ClientYB.医疗保障基金结算清单信息查询_4103(psnno, jsID))
		{
			MessageBox.Show("结算清单信息查询失败：" + ClientYB.ErrorMsg, "系统提示");
			return false;
		}
		dsJS = ClientYB.dsReturn.Copy();
		((CollectionBase)(object)((ColumnView)GridJS.advGridView).Columns).Clear();
		GridJS.BoundToDataSet(dsJS, dsJS.Tables[0].TableName);
		if (dsFund.Tables.Count <= 0)
		{
			dsFund.Tables.Add(dsJS.Tables["基金支付信息"].Copy());
			dsFund.Tables[0].Rows.Clear();
		}
		return true;
	}

	public frm结算基金清单查询(string 人员编号, string 结算ID, InsureClient ClientYB)
	{
		InitializeComponent();
		jsID = 结算ID;
		psnno = 人员编号;
		this.ClientYB = ClientYB;
		((Form)this).Load += frm结算基金清单查询_Load;
	}

	private void frm结算基金清单查询_Load(object sender, EventArgs e)
	{
		FormLoad();
	}

	private void AdvGridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
	{
		DataRow dataRow = ((ColumnView)GridJS.advGridView).GetDataRow(e.FocusedRowHandle);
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
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		groupBox1 = new GroupBox();
		btnCancel = new Button();
		statusStrip1 = new StatusStrip();
		GridJS = new BrowGrid();
		tabList = new TabControl();
		tabJS = new TabPage();
		tabFund = new TabPage();
		GridFund = new BrowGrid();
		tabSFXM = new TabPage();
		GridSFXM = new BrowGrid();
		tabZD = new TabPage();
		GridZD = new BrowGrid();
		((Control)groupBox1).SuspendLayout();
		((Control)tabList).SuspendLayout();
		((Control)tabJS).SuspendLayout();
		((Control)tabFund).SuspendLayout();
		((Control)tabSFXM).SuspendLayout();
		((Control)tabZD).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)groupBox1).Controls.Add((Control)(object)btnCancel);
		((Control)groupBox1).Dock = (DockStyle)1;
		((Control)groupBox1).Location = new Point(0, 0);
		((Control)groupBox1).Name = "groupBox1";
		((Control)groupBox1).Size = new Size(1087, 64);
		((Control)groupBox1).TabIndex = 50;
		groupBox1.TabStop = false;
		((Control)btnCancel).Location = new Point(10, 21);
		((Control)btnCancel).Name = "btnCancel";
		((Control)btnCancel).Size = new Size(75, 23);
		((Control)btnCancel).TabIndex = 49;
		((Control)btnCancel).Text = "退出";
		((ButtonBase)btnCancel).TextAlign = (ContentAlignment)16;
		((ButtonBase)btnCancel).UseVisualStyleBackColor = true;
		((Control)btnCancel).Click += btnCancel_Click;
		((ToolStrip)statusStrip1).ImageScalingSize = new Size(20, 20);
		((Control)statusStrip1).Location = new Point(0, 568);
		((Control)statusStrip1).Name = "statusStrip1";
		((Control)statusStrip1).Size = new Size(1087, 22);
		((Control)statusStrip1).TabIndex = 51;
		((Control)statusStrip1).Text = "statusStrip1";
		((ControlBase)GridJS).CtrlObject = null;
		((Control)GridJS).Dock = (DockStyle)5;
		((ControlBase)GridJS).FacadeURL = "";
		GridJS.IsAllowSelected = false;
		GridJS.IsUseColumnColor = false;
		GridJS.KeyField = "";
		((ControlBase)GridJS).LinkType = (emLinkType)0;
		((Control)GridJS).Location = new Point(3, 3);
		((Control)GridJS).Margin = new Padding(2, 2, 2, 2);
		((Control)GridJS).Name = "GridJS";
		((ControlBase)GridJS).NetInfo = "";
		((ControlBase)GridJS).RemoteDataType = "";
		((ControlBase)GridJS).RemoteUserGuid = "";
		GridJS.ShowCaption = false;
		((Control)GridJS).Size = new Size(1073, 472);
		((ControlBase)GridJS).SysDate = new DateTime(0L);
		((Control)GridJS).TabIndex = 86;
		GridJS.TipCaption = "";
		((Control)tabList).Controls.Add((Control)(object)tabJS);
		((Control)tabList).Controls.Add((Control)(object)tabFund);
		((Control)tabList).Controls.Add((Control)(object)tabSFXM);
		((Control)tabList).Controls.Add((Control)(object)tabZD);
		((Control)tabList).Dock = (DockStyle)5;
		((Control)tabList).Location = new Point(0, 64);
		((Control)tabList).Name = "tabList";
		tabList.SelectedIndex = 0;
		((Control)tabList).Size = new Size(1087, 504);
		((Control)tabList).TabIndex = 53;
		((Control)tabJS).Controls.Add((Control)(object)GridJS);
		tabJS.Location = new Point(4, 22);
		((Control)tabJS).Name = "tabJS";
		((Control)tabJS).Padding = new Padding(3, 3, 3, 3);
		((Control)tabJS).Size = new Size(1079, 478);
		tabJS.TabIndex = 0;
		((Control)tabJS).Text = "结算信息";
		tabJS.UseVisualStyleBackColor = true;
		((Control)tabFund).Controls.Add((Control)(object)GridFund);
		tabFund.Location = new Point(4, 22);
		((Control)tabFund).Name = "tabFund";
		((Control)tabFund).Padding = new Padding(3, 3, 3, 3);
		((Control)tabFund).Size = new Size(1079, 478);
		tabFund.TabIndex = 1;
		((Control)tabFund).Text = "基金信息";
		tabFund.UseVisualStyleBackColor = true;
		((ControlBase)GridFund).CtrlObject = null;
		((Control)GridFund).Dock = (DockStyle)5;
		((ControlBase)GridFund).FacadeURL = "";
		GridFund.IsAllowSelected = false;
		GridFund.IsUseColumnColor = false;
		GridFund.KeyField = "";
		((ControlBase)GridFund).LinkType = (emLinkType)0;
		((Control)GridFund).Location = new Point(3, 3);
		((Control)GridFund).Margin = new Padding(2, 2, 2, 2);
		((Control)GridFund).Name = "GridFund";
		((ControlBase)GridFund).NetInfo = "";
		((ControlBase)GridFund).RemoteDataType = "";
		((ControlBase)GridFund).RemoteUserGuid = "";
		GridFund.ShowCaption = false;
		((Control)GridFund).Size = new Size(1073, 472);
		((ControlBase)GridFund).SysDate = new DateTime(0L);
		((Control)GridFund).TabIndex = 88;
		GridFund.TipCaption = "";
		((Control)tabSFXM).Controls.Add((Control)(object)GridSFXM);
		tabSFXM.Location = new Point(4, 22);
		((Control)tabSFXM).Name = "tabSFXM";
		((Control)tabSFXM).Padding = new Padding(3, 3, 3, 3);
		((Control)tabSFXM).Size = new Size(1079, 483);
		tabSFXM.TabIndex = 2;
		((Control)tabSFXM).Text = "收费项目";
		tabSFXM.UseVisualStyleBackColor = true;
		((ControlBase)GridSFXM).CtrlObject = null;
		((Control)GridSFXM).Dock = (DockStyle)5;
		((ControlBase)GridSFXM).FacadeURL = "";
		GridSFXM.IsAllowSelected = false;
		GridSFXM.IsUseColumnColor = false;
		GridSFXM.KeyField = "";
		((ControlBase)GridSFXM).LinkType = (emLinkType)0;
		((Control)GridSFXM).Location = new Point(3, 3);
		((Control)GridSFXM).Margin = new Padding(2, 2, 2, 2);
		((Control)GridSFXM).Name = "GridSFXM";
		((ControlBase)GridSFXM).NetInfo = "";
		((ControlBase)GridSFXM).RemoteDataType = "";
		((ControlBase)GridSFXM).RemoteUserGuid = "";
		GridSFXM.ShowCaption = false;
		((Control)GridSFXM).Size = new Size(1073, 477);
		((ControlBase)GridSFXM).SysDate = new DateTime(0L);
		((Control)GridSFXM).TabIndex = 90;
		GridSFXM.TipCaption = "";
		((Control)GridSFXM).Visible = false;
		((Control)tabZD).Controls.Add((Control)(object)GridZD);
		tabZD.Location = new Point(4, 22);
		((Control)tabZD).Name = "tabZD";
		((Control)tabZD).Padding = new Padding(3, 3, 3, 3);
		((Control)tabZD).Size = new Size(1079, 483);
		tabZD.TabIndex = 3;
		((Control)tabZD).Text = "诊断信息";
		tabZD.UseVisualStyleBackColor = true;
		((ControlBase)GridZD).CtrlObject = null;
		((Control)GridZD).Dock = (DockStyle)5;
		((ControlBase)GridZD).FacadeURL = "";
		GridZD.IsAllowSelected = false;
		GridZD.IsUseColumnColor = false;
		GridZD.KeyField = "";
		((ControlBase)GridZD).LinkType = (emLinkType)0;
		((Control)GridZD).Location = new Point(3, 3);
		((Control)GridZD).Margin = new Padding(2, 2, 2, 2);
		((Control)GridZD).Name = "GridZD";
		((ControlBase)GridZD).NetInfo = "";
		((ControlBase)GridZD).RemoteDataType = "";
		((ControlBase)GridZD).RemoteUserGuid = "";
		GridZD.ShowCaption = false;
		((Control)GridZD).Size = new Size(1073, 477);
		((ControlBase)GridZD).SysDate = new DateTime(0L);
		((Control)GridZD).TabIndex = 89;
		GridZD.TipCaption = "";
		((Control)GridZD).Visible = false;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1087, 590);
		((Control)this).Controls.Add((Control)(object)tabList);
		((Control)this).Controls.Add((Control)(object)statusStrip1);
		((Control)this).Controls.Add((Control)(object)groupBox1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm结算基金清单查询";
		((Form)this).ShowIcon = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "结算基金清单上传";
		((Control)groupBox1).ResumeLayout(false);
		((Control)tabList).ResumeLayout(false);
		((Control)tabJS).ResumeLayout(false);
		((Control)tabFund).ResumeLayout(false);
		((Control)tabSFXM).ResumeLayout(false);
		((Control)tabZD).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
