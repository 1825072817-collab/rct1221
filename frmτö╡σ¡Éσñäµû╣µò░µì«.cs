using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Drug.AppUtils;
using Romens.Common.Win;
using Romens.Common.Win.Controls;
using Romens.RCP.NET;

namespace Drug.AppWin.Insurance;

public class frm电子处方数据 : Form
{
	private DataSet dsMZ = new DataSet();

	private DataSet dsZD = new DataSet();

	private DataSet dsMX = new DataSet();

	private IContainer components = null;

	private RichTextBox txtRX_Main;

	private StatusStrip statusStrip1;

	private TabControl tabRX;

	private TabPage tabRX_Main;

	private BrowGrid GridMX;

	private BrowGrid GridZD;

	private BrowGrid GridMZ;

	public frm电子处方数据()
	{
		InitializeComponent();
	}

	public bool FormLoad(DataSet DataSource)
	{
		string text = "";
		string text2 = "";
		for (int i = 0; i < DataSource.Tables["主数据"].Columns.Count; i++)
		{
			text2 = ((i != 0) ? string.Concat(text2 + ",", DataSource.Tables["主数据"].Columns[i].ColumnName) : DataSource.Tables["主数据"].Columns[i].ColumnName);
		}
		text = DataTableUtils.GetRowCellAppendLine(text2, DataSource.Tables["主数据"].Rows[0]);
		((Control)txtRX_Main).Text = text;
		dsMZ.Tables.Add(DataSource.Tables["门诊信息"].Copy());
		dsZD.Tables.Add(DataSource.Tables["诊断信息"].Copy());
		dsMX.Tables.Add(DataSource.Tables["明细信息"].Copy());
		GridMZ.BoundToDataSet(dsMZ, dsMZ.Tables[0].TableName);
		GridMZ.advGridView.BestFitColumns();
		GridZD.BoundToDataSet(dsZD, dsZD.Tables[0].TableName);
		GridZD.advGridView.BestFitColumns();
		GridMX.BoundToDataSet(dsMX, dsMX.Tables[0].TableName);
		GridMX.advGridView.BestFitColumns();
		return true;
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
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Expected Obj, but got Unknown
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		tabRX = new TabControl();
		tabRX_Main = new TabPage();
		GridMX = new BrowGrid();
		txtRX_Main = new RichTextBox();
		statusStrip1 = new StatusStrip();
		GridMZ = new BrowGrid();
		GridZD = new BrowGrid();
		((Control)tabRX).SuspendLayout();
		((Control)tabRX_Main).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)tabRX).Controls.Add((Control)(object)tabRX_Main);
		((Control)tabRX).Dock = (DockStyle)5;
		((Control)tabRX).Location = new Point(0, 0);
		((Control)tabRX).Name = "tabRX";
		tabRX.SelectedIndex = 0;
		((Control)tabRX).Size = new Size(1110, 539);
		((Control)tabRX).TabIndex = 95;
		((Control)tabRX_Main).Controls.Add((Control)(object)GridMX);
		((Control)tabRX_Main).Controls.Add((Control)(object)GridZD);
		((Control)tabRX_Main).Controls.Add((Control)(object)GridMZ);
		((Control)tabRX_Main).Controls.Add((Control)(object)txtRX_Main);
		tabRX_Main.Location = new Point(4, 22);
		((Control)tabRX_Main).Name = "tabRX_Main";
		((Control)tabRX_Main).Padding = new Padding(3);
		((Control)tabRX_Main).Size = new Size(1102, 513);
		tabRX_Main.TabIndex = 0;
		((Control)tabRX_Main).Text = "处方主数据+门诊+诊断+明细信息";
		tabRX_Main.UseVisualStyleBackColor = true;
		((ControlBase)GridMX).CtrlObject = null;
		((Control)GridMX).Dock = (DockStyle)5;
		((ControlBase)GridMX).FacadeURL = "";
		GridMX.IsAllowSelected = false;
		GridMX.IsUseColumnColor = false;
		GridMX.KeyField = "";
		((ControlBase)GridMX).LinkType = (emLinkType)0;
		((Control)GridMX).Location = new Point(435, 220);
		((Control)GridMX).Margin = new Padding(2);
		((Control)GridMX).Name = "GridMX";
		((ControlBase)GridMX).NetInfo = "";
		((ControlBase)GridMX).RemoteDataType = "";
		((ControlBase)GridMX).RemoteUserGuid = "";
		GridMX.ShowCaption = false;
		((Control)GridMX).Size = new Size(664, 290);
		((ControlBase)GridMX).SysDate = new DateTime(0L);
		((Control)GridMX).TabIndex = 95;
		GridMX.TipCaption = "";
		((Control)txtRX_Main).Dock = (DockStyle)3;
		((Control)txtRX_Main).Font = new Font("宋体", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)134);
		((Control)txtRX_Main).ForeColor = Color.Red;
		((Control)txtRX_Main).Location = new Point(3, 3);
		((Control)txtRX_Main).Name = "txtRX_Main";
		((Control)txtRX_Main).Size = new Size(432, 507);
		((Control)txtRX_Main).TabIndex = 91;
		((Control)txtRX_Main).Text = "1\n2\n3\n4\n5\n6\n7\n8\n";
		((Control)statusStrip1).Location = new Point(0, 539);
		((Control)statusStrip1).Name = "statusStrip1";
		((Control)statusStrip1).Size = new Size(1110, 22);
		((Control)statusStrip1).TabIndex = 53;
		((Control)statusStrip1).Text = "statusStrip1";
		((ControlBase)GridMZ).CtrlObject = null;
		((Control)GridMZ).Dock = (DockStyle)1;
		((ControlBase)GridMZ).FacadeURL = "";
		GridMZ.IsAllowSelected = false;
		GridMZ.IsUseColumnColor = false;
		GridMZ.KeyField = "";
		((ControlBase)GridMZ).LinkType = (emLinkType)0;
		((Control)GridMZ).Location = new Point(435, 3);
		((Control)GridMZ).Margin = new Padding(2);
		((Control)GridMZ).Name = "GridMZ";
		((ControlBase)GridMZ).NetInfo = "";
		((ControlBase)GridMZ).RemoteDataType = "";
		((ControlBase)GridMZ).RemoteUserGuid = "";
		GridMZ.ShowCaption = false;
		((Control)GridMZ).Size = new Size(664, 108);
		((ControlBase)GridMZ).SysDate = new DateTime(0L);
		((Control)GridMZ).TabIndex = 96;
		GridMZ.TipCaption = "";
		((ControlBase)GridZD).CtrlObject = null;
		((Control)GridZD).Dock = (DockStyle)1;
		((ControlBase)GridZD).FacadeURL = "";
		GridZD.IsAllowSelected = false;
		GridZD.IsUseColumnColor = false;
		GridZD.KeyField = "";
		((ControlBase)GridZD).LinkType = (emLinkType)0;
		((Control)GridZD).Location = new Point(435, 111);
		((Control)GridZD).Margin = new Padding(2);
		((Control)GridZD).Name = "GridZD";
		((ControlBase)GridZD).NetInfo = "";
		((ControlBase)GridZD).RemoteDataType = "";
		((ControlBase)GridZD).RemoteUserGuid = "";
		GridZD.ShowCaption = false;
		((Control)GridZD).Size = new Size(664, 109);
		((ControlBase)GridZD).SysDate = new DateTime(0L);
		((Control)GridZD).TabIndex = 97;
		GridZD.TipCaption = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(1110, 561);
		((Control)this).Controls.Add((Control)(object)tabRX);
		((Control)this).Controls.Add((Control)(object)statusStrip1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frm电子处方数据";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "电子处方数据";
		((Control)tabRX).ResumeLayout(false);
		((Control)tabRX_Main).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
