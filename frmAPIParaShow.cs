using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance;

public class frmAPIParaShow : Form
{
	public string APIParaFlag = "1";

	private IContainer components = null;

	private ImageList imageList1;

	private HelpProvider helpProvider1;

	private RichTextBox txtResult;

	public string DataString
	{
		get
		{
			return ((Control)txtResult).Text;
		}
		set
		{
			((Control)txtResult).Text = value;
		}
	}

	public frmAPIParaShow()
	{
		InitializeComponent();
	}

	public void FShow(bool InputFlag, string DataValue)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!(APIParaFlag.ToString().Trim() == "0"))
		{
			if (InputFlag)
			{
				((Control)this).Text = "参数输入";
				DataString = DataValue;
			}
			else
			{
				((Control)this).Text = "参数输出";
			}
			((Form)this).ShowDialog();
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		components = new Container();
		imageList1 = new ImageList(components);
		helpProvider1 = new HelpProvider();
		txtResult = new RichTextBox();
		((Control)this).SuspendLayout();
		imageList1.ColorDepth = (ColorDepth)8;
		imageList1.ImageSize = new Size(16, 16);
		imageList1.TransparentColor = Color.Transparent;
		((Control)txtResult).Dock = (DockStyle)5;
		((Control)txtResult).Location = new Point(0, 0);
		((Control)txtResult).Name = "txtResult";
		((Control)txtResult).Size = new Size(597, 381);
		((Control)txtResult).TabIndex = 0;
		((Control)txtResult).Text = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(597, 381);
		((Control)this).Controls.Add((Control)(object)txtResult);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "frmAPIDemo";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "输入/输出";
		((Control)this).ResumeLayout(false);
	}
}
