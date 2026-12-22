using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Drug.AppWin.Insurance.ERPPOS_接口调用;

public class Get_qrCode : Form
{
	public string qr_Code = "";

	private IContainer components = null;

	private Label label1;

	private TextBox txt_qrCode;

	private Button btn_确认;

	public Get_qrCode()
	{
		InitializeComponent();
		((Control)btn_确认).Click += Btn_确认_Click;
	}

	private void Btn_确认_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		qr_Code = ((Control)txt_qrCode).Text;
		if (qr_Code == "")
		{
			MessageBox.Show("请先在银联一体机进行扫码");
		}
		else
		{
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
		label1 = new Label();
		txt_qrCode = new TextBox();
		btn_确认 = new Button();
		((Control)this).SuspendLayout();
		((Control)label1).AutoSize = true;
		((Control)label1).Location = new Point(12, 31);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(53, 12);
		((Control)label1).TabIndex = 0;
		((Control)label1).Text = "二维码：";
		((Control)txt_qrCode).Location = new Point(66, 28);
		((Control)txt_qrCode).Name = "txt_qrCode";
		((Control)txt_qrCode).Size = new Size(260, 21);
		((Control)txt_qrCode).TabIndex = 1;
		((Control)btn_确认).Location = new Point(332, 28);
		((Control)btn_确认).Name = "btn_确认";
		((Control)btn_确认).Size = new Size(75, 23);
		((Control)btn_确认).TabIndex = 2;
		((Control)btn_确认).Text = "确认";
		((ButtonBase)btn_确认).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(427, 75);
		((Control)this).Controls.Add((Control)(object)btn_确认);
		((Control)this).Controls.Add((Control)(object)txt_qrCode);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "Get_qrCode";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Control)this).Text = "获取二维码";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
