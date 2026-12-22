using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class Pur_Sell_Balance_DBUtils
{
	public static string ErrorMsg = "";

	public static DataTable GetUpLoadType(emUpLoadType UpLoadType, IDBAccesser objAccesser, ref bool RetValue)
	{
		bool flag = false;
		string text = "YBRomens广东省医保-数据上传类型";
		try
		{
			ErrorMsg = "";
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Clear();
			stringBuilder.AppendLine("select DataType,DataTypeName, Code,Name, Code ValueMember,Name DisplayMember,Notes");
			stringBuilder.AppendLine("from YBMedComDataItem");
			stringBuilder.AppendLine("Where YBCode='YBKGDSSZ'  and DataType In ('3501','3502','3503','3504','3505','3506','3507')  ");
			stringBuilder.AppendLine("order by DataType,Code");
			hashtable = objAccesser.OpenSQL(text, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			DataSet dataSet = objAccesser.GetDataSet(text2);
			DataSet dataSet2 = null;
			switch (UpLoadType)
			{
			case emUpLoadType.商品盘存:
				dataSet2 = DBUtils.GetDataItemMX("3501", dataSet);
				break;
			case emUpLoadType.商品库存变更:
				dataSet2 = DBUtils.GetDataItemMX("3502", dataSet);
				break;
			case emUpLoadType.商品信息删除:
				dataSet2 = DBUtils.GetDataItemMX("3507", dataSet);
				break;
			case emUpLoadType.单据上传:
			{
				dataSet2 = dataSet.Copy();
				dataSet2.Tables[0].Rows.Clear();
				DataRow[] array = dataSet.Tables[0].Select("DataType In ('3503','3504','3505','3506')", "ValueMember ASC");
				DataRow[] array2 = array;
				foreach (DataRow row in array2)
				{
					dataSet2.Tables[0].ImportRow(row);
				}
				break;
			}
			}
			RetValue = true;
			return dataSet2.Tables[0];
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet GetCommonData(string UpLoadName, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, string OpenSQLName, string DefaultDataSQL, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = UpLoadName + "【门店编号," + 门店编号 + "】【起始日期," + 起始日期 + "】【结束日期," + 结束日期 + "】上传数据";
		string text2 = "";
		try
		{
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			hashtable = objAccesser.OpenSQL(OpenSQLName, DefaultDataSQL);
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", 门店编号);
			text2 = text2.Replace("[门店编号]", 门店编号);
			text2 = text2.Replace("[门店编码]", 门店编号);
			text2 = text2.Replace("[起始日期]", 起始日期);
			text2 = text2.Replace("[结束日期]", 结束日期);
			DBUtils.Replace_MDataKey(MKey, ref text2);
			LogHelper.WriteLog(OpenSQLName, text2);
			DataSet dataSet = objAccesser.GetDataSet(text2);
			RetValue = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品盘存_期初库存(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品盘存_期初库存(3501-01)";
		string openSQLName = "YBRomens广东省医保-商品盘存_期初库存(3501-01)";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select    '3501-01^-QCKC-'+A.SubBH+'-'+A.HH+'-'+A.PH+'-'+A.DH as Guid,");
				stringBuilder.AppendLine("A.SubBH as 门店编号,B.Name as 门店名称,'3501-01' as 单据类型,'3501-01商品盘存(期初)' as 单据类型名称,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,C.HH as 定点医药机构目录编号,C.PM as 定点医药机构目录名称,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("CONVERT(varchar(10), GETDATE(), 126) 盘存日期,A.SL as 库存数量,A.PH as 生产批号,");
				stringBuilder.AppendLine("Case When isnull(t0.PCLSH,' ')=' ' then  A.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by a.hh,a.ph,a.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t0.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(A.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(A.XQ,'1900-01-01'), 126) 有效期止,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.HH+'-'+A.PH+'-'+A.DH+'-3501-01商品盘存(期初)' as 备注,");
				stringBuilder.AppendLine("CONVERT(varchar(10), A.YHRQ, 126) 入库时间,datediff(day,A.YHRQ,GetDate()) 在库天数,C.TM as 商品条码");
				stringBuilder.AppendLine("from SubPHK A Inner Join  Organization B on A.SubBH=B.Code");
				stringBuilder.AppendLine("Left Join Organization B0 on B0.Code=A.SenderOrgCode");
				stringBuilder.AppendLine("Inner Join YW_KCK  C on C.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t0 on t0.SubBH=A.SubBH  and t0.DataType='3501-01' ");
				stringBuilder.AppendLine("and t0.BillGuid='3501-01^-QCKC-'+A.SubBH+'-'+A.HH+'-'+A.PH+'-'+A.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=a.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and isnull(A.SL,0)>0 and isnull(C.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(A.PH,' ')<>' ' and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t0.SubBH,' ')=' ' or isnull(t0.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("order by A.SubBH,A.HH,A.PH,A.DH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select    '3501-01^-QCKC-'||A.SubBH||'-'||A.HH||'-'||A.PH||'-'||A.DH as Guid,");
				stringBuilder.AppendLine("A.SubBH as 门店编号,B.Name as 门店名称,'3501-01' as 单据类型,'3501-01商品盘存(期初)' as 单据类型名称,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,C.HH as 定点医药机构目录编号,C.PM as 定点医药机构目录名称,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(sysdate,'yyyy-MM-dd')  盘存日期,A.SL as 库存数量,A.PH as 生产批号,");
				stringBuilder.AppendLine("Case When nvl(t0.PCLSH,' ')=' ' then  A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by a.hh,a.ph,a.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t0.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("to_char(A.SCRQ,'yyyy-MM-dd')  生产日期,to_char(A.XQ,'yyyy-MM-dd') 有效期止,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.HH||'-'||A.PH||'-'||A.DH||'-3501-01商品盘存(期初)' as 备注,");
				stringBuilder.AppendLine("to_char(A.YHRQ,'yyyy-MM-dd') 入库时间,ceil(sysdate-A.YHRQ) 在库天数,C.TM as 商品条码");
				stringBuilder.AppendLine("from SubPHK A Inner Join  Organization B on A.SubBH=B.Code");
				stringBuilder.AppendLine("Left Join Organization B0 on B0.Code=A.SenderOrgCode");
				stringBuilder.AppendLine("Inner Join YW_KCK  C on C.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t0 on t0.SubBH=A.SubBH  and t0.DataType='3501-01' ");
				stringBuilder.AppendLine("and t0.BillGuid='3501-01^-QCKC-'||A.SubBH||'-'||A.HH||'-'||A.PH||'-'||A.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=a.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and nvl(A.SL,0)>0 and nvl(C.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(A.PH,' ')<>' ' and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t0.SubBH,' ')=' ' or nvl(t0.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("order by A.SubBH,A.HH,A.PH,A.DH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品盘存_即时库存(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品盘存_即时库存(3501-02)";
		string openSQLName = "YBRomens广东省医保-商品盘存_即时库存(3501-02)";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select    '3501-02^'+dbo.GetFDateValue('yyyyMMdd')+'-'+A.SubBH+'-'+A.HH+'-'+A.PH+'-'+A.DH as Guid,");
				stringBuilder.AppendLine("A.SubBH as 门店编号,B.Name as 门店名称,'3501-02' as 单据类型,'3501-02商品盘存(即时库存)' as 单据类型名称,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,C.HH as 定点医药机构目录编号,C.PM as 定点医药机构目录名称,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("CONVERT(varchar(10), GETDATE(), 126) 盘存日期,A.SL as 库存数量,A.PH as 生产批号,");
				stringBuilder.AppendLine("Case When isnull(t0.PCLSH,' ')=' ' then  A.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by a.hh,a.ph,a.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t0.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(A.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(A.XQ,'1900-01-01'), 126) 有效期止,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.HH+'-'+A.PH+'-'+A.DH+'-3501-02商品盘存(即时库存)' as 备注,");
				stringBuilder.AppendLine("CONVERT(varchar(10), A.YHRQ, 126) 入库时间,datediff(day,A.YHRQ,GetDate()) 在库天数,C.TM as 商品条码");
				stringBuilder.AppendLine("from SubPHK A Inner Join  Organization B on A.SubBH=B.Code");
				stringBuilder.AppendLine("Left Join Organization B0 on B0.Code=A.SenderOrgCode");
				stringBuilder.AppendLine("Inner Join YW_KCK  C on C.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t0 on t0.SubBH=A.SubBH  and t0.DataType='3501-02' ");
				stringBuilder.AppendLine("and t0.BillGuid='3501-02^'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.SubBH+'-'+A.HH+'-'+A.PH+'-'+A.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=a.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and isnull(A.SL,0)>0 and isnull(C.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(A.PH,' ')<>' ' and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t0.SubBH,' ')=' ' or isnull(t0.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("order by A.SubBH,A.HH,A.PH,A.DH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select    '3501-02^'||to_char(sysdate,'yyyyMMdd')||'-'||A.SubBH||'-'||A.HH||'-'||A.PH||'-'||A.DH as Guid,");
				stringBuilder.AppendLine("A.SubBH as 门店编号,B.Name as 门店名称,'3501-02' as 单据类型,'3501-02商品盘存(即时库存)' as 单据类型名称,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,C.HH as 定点医药机构目录编号,C.PM as 定点医药机构目录名称,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(sysdate,'yyyyMMdd') 盘存日期,A.SL as 库存数量,A.PH as 生产批号,");
				stringBuilder.AppendLine("Case When nvl(t0.PCLSH,' ')=' ' then  A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by a.hh,a.ph,a.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t0.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("to_char(A.SCRQ,'yyyy-MM-dd')  生产日期,to_char(A.XQ,'yyyy-MM-dd') 有效期止,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.HH||'-'||A.PH||'-'||A.DH||'-3501-02商品盘存(即时库存)' as 备注,");
				stringBuilder.AppendLine("to_char(A.YHRQ,'yyyy-MM-dd') 入库时间,ceil(sysdate-A.YHRQ)  在库天数,C.TM as 商品条码");
				stringBuilder.AppendLine("from SubPHK A Inner Join  Organization B on A.SubBH=B.Code");
				stringBuilder.AppendLine("Left Join Organization B0 on B0.Code=A.SenderOrgCode");
				stringBuilder.AppendLine("Inner Join YW_KCK  C on C.HH=A.HH");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t0 on t0.SubBH=A.SubBH  and t0.DataType='3501-02' ");
				stringBuilder.AppendLine("and t0.BillGuid='3501-02^'||to_char(sysdate,'yyyyMMdd')||'-'||A.SubBH||'-'||A.HH||'-'||A.PH||'-'||A.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=a.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and nvl(A.SL,0)>0 and nvl(C.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(A.PH,' ')<>' ' and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t0.SubBH,' ')=' ' or nvl(t0.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("order by A.SubBH,A.HH,A.PH,A.DH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_调拨入库_3502_101(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_调拨入库_3502_101";
		string openSQLName = "YBRomens广东省医保-商品库存变更_调拨入库_3502_101";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-101^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-101' as 单据类型, '3502-101商品库存变更(调拨入库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'101' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-101商品库存变更(调拨入库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-101' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-101^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1  and isnull(A.Tag,' ')='+' and isnull(A.DJLX,' ')='3' and isnull(A.FType,' ')='3' and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("and 1=2 ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-101^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-101' as 单据类型, '3502-101商品库存变更(调拨入库)' as 单据类型名称, A.BillNo as 单据编号,to_date(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'101' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_date(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-101商品库存变更(调拨入库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-101' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-101^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and 1=2  and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1  and nvl(A.Tag,' ')='||' and nvl(A.DJLX,' ')='3' and nvl(A.FType,' ')='3' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_调拨出库_3502_102(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_调拨出库_3502_102";
		string openSQLName = "YBRomens广东省医保-商品库存变更_调拨出库_3502_102";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-102^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-102' as 单据类型, '3502-102商品库存变更(调拨出库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'102' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-102商品库存变更(调拨出库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-102' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-102^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')='4' and isnull(A.FType,' ')='4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("and 1=2");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-102^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-102' as 单据类型, '3502-102商品库存变更(调拨出库)' as 单据类型名称, A.BillNo as 单据编号,to_date(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'102' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_date(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-102商品库存变更(调拨出库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-102' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-102^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where 1=2 and   A.SubBH='[门店编号]' and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')  ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-' and nvl(A.DJLX,' ')='4' and nvl(A.FType,' ')='4'  and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_盘盈_3502_103(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_盘盈_3502_103";
		string openSQLName = "YBRomens广东省医保-商品库存变更_盘盈_3502_103";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-103^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-103' as 单据类型, '3502-103商品库存变更(盘盈)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'103' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-103商品库存变更(盘盈)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-103' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-103^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1  and isnull(A.Tag,' ')='+' and isnull(A.DJLX,' ')='3' and isnull(A.FType,' ')='3' and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-103^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-103' as 单据类型, '3502-103商品库存变更(盘盈)' as 单据类型名称, A.BillNo as 单据编号,to_char(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'103' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-103商品库存变更(盘盈)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-103' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-103^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1  and nvl(A.Tag,' ')='||' and nvl(A.DJLX,' ')='3' and nvl(A.FType,' ')='3' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_盘损_3502_104(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_盘损_3502_104";
		string openSQLName = "YBRomens广东省医保-商品库存变更_盘损_3502_104";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-104^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-104' as 单据类型, '3502-104商品库存变更(盘损)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'104' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-104商品库存变更(盘损)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-104' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-104^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')='4' and isnull(A.FType,' ')='4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-104^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-104' as 单据类型, '3502-104商品库存变更(盘损)' as 单据类型名称, A.BillNo as 单据编号,to_char(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'104' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-104商品库存变更(盘损)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-104' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-104^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')  ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-' and nvl(A.DJLX,' ')='4' and nvl(A.FType,' ')='4'  and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_销毁_3502_105(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_销毁_3502_105";
		string openSQLName = "YBRomens广东省医保-商品库存变更_销毁_3502_105";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-105^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-105' as 单据类型, '3502-105商品库存变更(销毁)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'105' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-105商品库存变更(销毁)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-105' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-105^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]' ");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')='4' and isnull(A.FType,' ')='4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("and 1=2 ");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-105^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-105' as 单据类型, '3502-105商品库存变更(销毁)' as 单据类型名称, A.BillNo as 单据编号,to_char(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'105' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-105商品库存变更(销毁)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-105' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-105^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and 1=2 and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')  ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-' and nvl(A.DJLX,' ')='4' and nvl(A.FType,' ')='4'  and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_其他入库_3502_106(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_其他入库_3502_106";
		string openSQLName = "YBRomens广东省医保-商品库存变更_其他入库_3502_106";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-106^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-106' as 单据类型, '3502-106商品库存变更(其他入库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'106' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-106商品库存变更(其他入库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-106' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-106^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='+' and isnull(A.DJLX,' ')<>'3' and isnull(A.FType,' ')<>'3' and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-106^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-106' as 单据类型, '3502-106商品库存变更(其他入库)' as 单据类型名称, A.BillNo as 单据编号,to_char(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'106' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-106商品库存变更(其他入库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-106' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-106^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='||' and nvl(A.DJLX,' ')<>'3' and nvl(A.FType,' ')<>'3' and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 商品库存变更_其他出库_3502_107(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "商品库存变更_其他出库_3502_107";
		string openSQLName = "YBRomens广东省医保-商品库存变更_其他出库_3502_107";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-107^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-107' as 单据类型, '3502-107商品库存变更(其他出库)' as 单据类型名称, A.BillNo as 单据编号,Convert(varchar(10),A.BillDate,126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'107' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t3.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("convert(varchar(10), A.BillDate,126) as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.BillNo+'-'+B.BillNum+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3502-107商品库存变更(其他出库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("CONVERT(varchar(10), isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-107' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-107^'+A.SubBH+'-'+A.BillNo+'-'+B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and isnull(A.ISACCOUNTING,0)=1   and isnull(A.Tag,' ')='-' and isnull(A.DJLX,' ')<>'4' and isnull(A.FType,' ')<>'4'  and isnull(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' ' and (isnull(t3.SubBH,' ')=' ' or isnull(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("select  '3502-107^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum  AS Guid,");
				stringBuilder.AppendLine("a0.code as 门店编号,a0.Name as 门店名称, '3502-107' as 单据类型, '3502-107商品库存变更(其他出库)' as 单据类型名称, A.BillNo as 单据编号,to_char(A.BillDate,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,'107' 库存变更类型,M0.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t3.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t3.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("0  as 单价, abs(B.Quantity) 数量,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.BillDate,'yyyy-MM-dd') as 库存变更时间,t2.Name as 库存变更经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.BillNo||'-'||B.BillNum||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3502-107商品库存变更(其他出库)' as 备注 ,0 as 拆零标志,");
				stringBuilder.AppendLine("t1.jx as 剂型,t1.gg 规格,t1.cd 产地,t1.scdw as  生产厂家, C.PH as 生产批号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止");
				stringBuilder.AppendLine("From OtherBill A Inner Join OtherBillDetail B On A.Guid=B.OtherBillGuid");
				stringBuilder.AppendLine("Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=B.MaterielCode and C.PH=B.BatchNo and C.DH=B.BatchNumber");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Inner Join Operators t2 on t2.Guid=A.OPERATORGUID");
				stringBuilder.AppendLine("Inner Join Organization a0 on a0.code=c.subbh");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t3 on t3.SubBH=C.SubBH  and t3.DataType='3502-107' ");
				stringBuilder.AppendLine("and t3.BillGuid='3502-107^'||A.SubBH||'-'||A.BillNo||'-'||B.BillNum");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("Where  A.SubBH='[门店编号]' and  A.BillDate  Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and nvl(A.ISACCOUNTING,0)=1   and nvl(A.Tag,' ')='-' and nvl(A.DJLX,' ')<>'4' and nvl(A.FType,' ')<>'4'  and nvl(t1.FOnlyMoney,0)=0 ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' ' and (nvl(t3.SubBH,' ')=' ' or nvl(t3.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.BillDate,A.BillNo,B.BillNum");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 单据上传_采购入库_3503(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "单据上传_采购入库_3503";
		string openSQLName = "YBRomens广东省医保-单据上传_采购入库_3503";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select   '3503^'+A.SubBH+'-'+A.RKDH  AS Guid,");
				stringBuilder.AppendLine("t2.code as 门店编号,t2.Name as 门店名称, '3503' as 单据类型, '3503商品采购' as 单据类型名称, A.LSH as 单据编号,CONVERT(varchar(10), A.KDRQ, 126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,'' as 随货单号,");
				stringBuilder.AppendLine("Case When isnull(t4.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t4.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("isnull(t3.Code,'00') 供应商编码,isnull(t3.Name,'总部') 供应商名称,'' as 供应商许可证号,isnull(C.PH,'无') 生产批号,");
				stringBuilder.AppendLine("isnull(t1.SCDW,'无') as 生产厂家名称,isnull(t1.PZWH ,'无') as  批准文号,");
				stringBuilder.AppendLine("convert(varchar(10),isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止,");
				stringBuilder.AppendLine("0 as 最终成交单价,abs(a.sssL) 采购退货数量,'' as 采购发票编码,'' as 采购发票号,isnull(M0.CFFL,0) AS 处方药标志,CONVERT(varchar(10), A.KDRQ, 126)  采购退货入库时间,");
				stringBuilder.AppendLine("A.CZRY 采购退货经办人姓名,0 as 商品赠送标志,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.LSH+'-'+A.RKDH+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3503商品采购' 备注");
				stringBuilder.AppendLine("From SubRKD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.RKDH");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3503'");
				stringBuilder.AppendLine("and t4.BillGuid='3503^'+A.SubBH+'-'+A.RKDH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and  isnull(A.SSSL,0)>0 and isnull(A.FSFCJ,0)=0 and isnull(CDBZ,0)=0  and isnull(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' '  and (isnull(t4.SubBH,' ')=' ' or isnull(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.RKDH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select   '3503^'||A.SubBH||'-'||A.RKDH  AS Guid,");
				stringBuilder.AppendLine("t2.code as 门店编号,t2.Name as 门店名称, '3503' as 单据类型, '3503商品采购' as 单据类型名称, A.LSH as 单据编号,to_char(A.KDRQ,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,'' as 随货单号,");
				stringBuilder.AppendLine("Case When nvl(t4.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t4.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("nvl(t3.Code,'00') 供应商编码,nvl(t3.Name,'总部') 供应商名称,'' as 供应商许可证号,nvl(C.PH,'无') 生产批号,");
				stringBuilder.AppendLine("nvl(t1.SCDW,'无') as 生产厂家名称,nvl(t1.PZWH ,'无') as  批准文号,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止,");
				stringBuilder.AppendLine("0 as 最终成交单价,abs(a.sssL) 采购退货数量,'' as 采购发票编码,'' as 采购发票号,nvl(M0.CFFL,0) AS 处方药标志,to_char(A.KDRQ,'yyyy-MM-dd')  采购退货入库时间,");
				stringBuilder.AppendLine("A.CZRY 采购退货经办人姓名,0 as 商品赠送标志,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.LSH||'-'||A.RKDH||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3503商品采购' 备注");
				stringBuilder.AppendLine("From SubRKD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.RKDH");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3503'");
				stringBuilder.AppendLine("and t4.BillGuid='3503^'||A.SubBH||'-'||A.RKDH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss') ");
				stringBuilder.AppendLine("and  nvl(A.SSSL,0)>0 and nvl(A.FSFCJ,0)=0 and nvl(CDBZ,0)=0  and nvl(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' '  and (nvl(t4.SubBH,' ')=' ' or nvl(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.RKDH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 单据上传_采购退回_3504(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "单据上传_采购退回_3504";
		string openSQLName = "YBRomens广东省医保-单据上传_采购退回_3504";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select   '3504^'+A.SubBH+'-'+A.RKDH  AS Guid,");
				stringBuilder.AppendLine("t2.code as 门店编号,t2.Name as 门店名称, '3504' as 单据类型, '3504商品采购退货' as 单据类型名称, A.LSH as 单据编号,CONVERT(varchar(10), A.KDRQ, 126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When isnull(t4.PCLSH,' ')=' ' then  C.SubBH+'-'+dbo.GetFDateValue('yyyyMMddHHmmss')+'-'+cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t4.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("isnull(t3.Code,'00') 供应商编码,isnull(t3.Name,'总部') 供应商名称,'' 供应商许可证号 ,");
				stringBuilder.AppendLine("convert(varchar(10),isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止,");
				stringBuilder.AppendLine("0 最终成交单价,abs(a.sssL) 采购退货数量,A.RKDH as 采购发票编码 , A.RKDH as  采购发票号 ,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("CONVERT(varchar(10), A.KDRQ, 126) 采购退货入库时间,A.CZRY 采购退货经办人姓名,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.LSH+'-'+A.RKDH+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3504商品采购退货' 备注,'' 商品采购流水号, ");
				stringBuilder.AppendLine("isnull(C.PH,'无') 生产批号,isnull(t1.PZWH ,'无' ) 批准文号,t1.TM as 商品条码 ,");
				stringBuilder.AppendLine("t1.CD as 产地,'总部仓库' as 采购退回收货地址 ,A.CZRY 采购退回出库复核人");
				stringBuilder.AppendLine("From SubRKD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.PH3");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3504' ");
				stringBuilder.AppendLine("and t4.BillGuid='3504^'+A.SubBH+'-'+A.RKDH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and  isnull(A.SSSL,0)<0 and isnull(A.FSFCJ,0)=0 and isnull(CDBZ,0)=0  and isnull(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' '  and (isnull(t4.SubBH,' ')=' ' or isnull(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.RKDH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select   '3504^'||A.SubBH||'-'||A.RKDH  AS Guid,");
				stringBuilder.AppendLine("t2.code as 门店编号,t2.Name as 门店名称, '3504' as 单据类型, '3504商品采购退货' as 单据类型名称, A.LSH as 单据编号,to_char(A.KDRQ,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as 定点医药机构目录编号,t1.PM as 定点医药机构目录名称,");
				stringBuilder.AppendLine("Case When nvl(t4.PCLSH,' ')=' ' then  C.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||cast( row_number() over (order by C.hh,C.ph,C.dh)  as varchar(10))");
				stringBuilder.AppendLine("Else t4.PCLSH  End as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("nvl(t3.Code,'00') 供应商编码,nvl(t3.Name,'总部') 供应商名称,'' 供应商许可证号 ,");
				stringBuilder.AppendLine("to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止,");
				stringBuilder.AppendLine("0 最终成交单价,abs(a.sssL) 采购退货数量,A.RKDH as 采购发票编码 , A.RKDH 采购发票号 ,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("to_char(A.KDRQ,'yyyy-MM-dd') 采购退货入库时间,A.CZRY 采购退货经办人姓名,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.LSH||'-'||A.RKDH||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3504商品采购退货' 备注,'' 商品采购流水号, ");
				stringBuilder.AppendLine("nvl(C.PH,'无') 生产批号,nvl(t1.PZWH ,'无' ) 批准文号,t1.TM as 商品条码 ,");
				stringBuilder.AppendLine("t1.CD as 产地,'总部仓库' as 采购退回收货地址 ,A.CZRY 采购退回出库复核人");
				stringBuilder.AppendLine("From SubRKD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.PH3");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3504' ");
				stringBuilder.AppendLine("and t4.BillGuid='3504^'||A.SubBH||'-'||A.RKDH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')");
				stringBuilder.AppendLine("and  nvl(A.SSSL,0)<0 and nvl(A.FSFCJ,0)=0 and nvl(CDBZ,0)=0  and nvl(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' '  and (nvl(t4.SubBH,' ')=' ' or nvl(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.RKDH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 单据上传_销售出库_3505(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "单据上传_销售出库_3505";
		string openSQLName = "YBRomens广东省医保-单据上传_销售出库_3505";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select '3505^'+A.SubBH+'-'+A.DH  AS Guid,");
				stringBuilder.AppendLine("t2.code as 门店编号,t2.Name as 门店名称, '3505' as 单据类型, '3505商品销售' as 单据类型名称, A.LSH as 单据编号,CONVERT(varchar(10), A.KDRQ, 126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as  定点医药机构目录编号,t1.PM as  定点医药机构目录名称,");
				stringBuilder.AppendLine("A.DH as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("'' 开方医师证件类型 ,'' 开方医师证件号码 ,A.CZRY 开方医师姓名,");
				stringBuilder.AppendLine("'' 药师证件类型  ,'' 药师证件号码  ,t2.Name 药师姓名 ,A.SubBH  药师执业资格证号 ,");
				stringBuilder.AppendLine("'' 医保费用结算类型 ,'' 结算ID  ,A.DH 就医流水号  ,");
				stringBuilder.AppendLine("''人员编号  ,''人员证件类型  ,''证件号码  ,''人员姓名  ,");
				stringBuilder.AppendLine("isnull(C.PH,'无') 生产批号 ,convert(varchar(10),isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止,");
				stringBuilder.AppendLine("0 拆零标志 ,isnull(M0.CFFL,0) AS 处方药标志,0 最终成交单价  ,'' 处方号  ,'' 外购处方标志  ,A.LSH 零售单据号  ,A.DH 销售出库单据号  ,A.PCDH 批次号  ,'' 药品追溯码  ,T1.TM 药品条形码 ,");
				stringBuilder.AppendLine("'' 货架位  ,ABS(A.SL)  销售退货数量 , CONVERT(varchar(10), A.KDRQ, 126) 销售退货时间  ,A.CZRY 销售退货经办人姓名 ,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.LSH+'-'+A.DH+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-3505商品销售' 备注");
				stringBuilder.AppendLine("From SubFHD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.PCDH");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3505' ");
				stringBuilder.AppendLine("and t4.BillGuid='3505^'+A.SubBH+'-'+A.DH ");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on  m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and  isnull(A.SL,0)>0 and isnull(A.FSFCJ,0)=0 and isnull(CDBZ,0)=0  and isnull(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' '  and (isnull(t4.SubBH,' ')=' ' or isnull(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.DH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select '3505^'||A.SubBH||'-'||A.DH  AS Guid,");
				stringBuilder.AppendLine("t2.code as 门店编号,t2.Name as 门店名称, '3505' as 单据类型, '3505商品销售' as 单据类型名称, A.LSH as 单据编号,to_char(A.KDRQ,'yyyy-MM-dd')  as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as  定点医药机构目录编号,t1.PM as  定点医药机构目录名称,");
				stringBuilder.AppendLine("A.DH as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("'' 开方医师证件类型 ,'' 开方医师证件号码 ,A.CZRY 开方医师姓名,");
				stringBuilder.AppendLine("'' 药师证件类型  ,'' 药师证件号码  ,t2.Name 药师姓名 ,A.SubBH  药师执业资格证号 ,");
				stringBuilder.AppendLine("'' 医保费用结算类型 ,'' 结算ID  ,A.DH 就医流水号  ,");
				stringBuilder.AppendLine("''人员编号  ,''人员证件类型  ,''证件号码  ,''人员姓名  ,");
				stringBuilder.AppendLine("nvl(C.PH,'无') 生产批号 ,to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止 ,");
				stringBuilder.AppendLine("0 拆零标志 ,nvl(M0.CFFL,0) AS 处方药标志,0 最终成交单价  ,'' 处方号  ,'' 外购处方标志  ,A.LSH 零售单据号  ,A.DH 销售出库单据号  ,A.PCDH 批次号  ,'' 药品追溯码  ,T1.TM 药品条形码 ,");
				stringBuilder.AppendLine("'' 货架位  ,ABS(A.SL)  销售退货数量 , to_char(A.KDRQ,'yyyy-MM-dd') 销售退货时间  ,A.CZRY 销售退货经办人姓名 ,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.LSH||'-'||A.DH||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-3505商品销售' 备注");
				stringBuilder.AppendLine("From SubFHD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.PCDH");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3505' ");
				stringBuilder.AppendLine("and t4.BillGuid='3505^'||A.SubBH||'-'||A.DH ");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')");
				stringBuilder.AppendLine("and  nvl(A.SL,0)>0 and nvl(A.FSFCJ,0)=0 and nvl(CDBZ,0)=0  and nvl(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' '  and (nvl(t4.SubBH,' ')=' ' or nvl(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.DH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 单据上传_销售退回_3506(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "单据上传_销售退回_3506";
		string openSQLName = "YBRomens广东省医保-单据上传_销售退回_3506";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select '3506^'+A.SubBH+'-'+A.DH  AS Guid,t2.code as 门店编号,t2.Name as 门店名称, '3506' as 单据类型, '3506商品销售退货' as 单据类型名称, A.LSH as 单据编号,CONVERT(varchar(10), A.KDRQ, 126) as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as  定点医药机构目录编号,t1.PM as  定点医药机构目录名称 ,");
				stringBuilder.AppendLine("Replace(A.DH,'_TH','') as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("A.LSH 就医流水号  ,''结算ID  ,''人员编号  ,''人员证件类型  ,''证件号码  ,''人员姓名  ,");
				stringBuilder.AppendLine("isnull(C.PH,'无') 生产批号 ,convert(varchar(10),isnull(C.SCRQ,'1900-01-01'), 126) 生产日期,CONVERT(varchar(10), isnull(C.XQ,'1900-01-01'), 126) 有效期止,isnull(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("0 拆零标志 ,0 最终成交单价  ,ABS(A.SL)  销售退货数量 , CONVERT(varchar(10), A.KDRQ, 126) 销售退货时间  ,A.CZRY 销售退货经办人姓名  ,");
				stringBuilder.AppendLine("A.SubBH+'-'+CONVERT(varchar(100), GETDATE(), 112)+'-'+A.LSH+'-'+A.DH+'-'+C.HH+'-'+C.PH+'-'+C.DH+'-商品销售退货-3506' 备注,A.LSH as 商品销售流水号");
				stringBuilder.AppendLine("From SubFHD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.PCDH");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3506' ");
				stringBuilder.AppendLine("and t4.BillGuid='3506^'+A.SubBH+'-'+A.DH ");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between '[起始日期]' and '[结束日期]'");
				stringBuilder.AppendLine("and  isnull(A.SL,0)<0 and isnull(A.FSFCJ,0)=0 and isnull(CDBZ,0)=0  and isnull(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and isnull(m0.C_YBBH,' ')<>' '  and (isnull(t4.SubBH,' ')=' ' or isnull(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.DH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select '3506^'||A.SubBH||'-'||A.DH  AS Guid,t2.code as 门店编号,t2.Name as 门店名称, '3506' as 单据类型, '3506商品销售退货' as 单据类型名称,");
				stringBuilder.AppendLine(" A.LSH as 单据编号,to_char(A.KDRQ,'yyyy-MM-dd') as 单据日期,");
				stringBuilder.AppendLine("m0.C_YBBH as 医疗目录编码,t1.HH as  定点医药机构目录编号,t1.PM as  定点医药机构目录名称 ,");
				stringBuilder.AppendLine("Replace(A.DH,'_TH','') as 定点医药机构批次流水号,");
				stringBuilder.AppendLine("A.LSH 就医流水号  ,''结算ID  ,''人员编号  ,''人员证件类型  ,''证件号码  ,''人员姓名  ,");
				stringBuilder.AppendLine("nvl(C.PH,'无') 生产批号 ,to_char(C.SCRQ,'yyyy-MM-dd')  生产日期,to_char(C.XQ,'yyyy-MM-dd') 有效期止,nvl(M0.CFFL,0) AS 处方药标志,");
				stringBuilder.AppendLine("0 拆零标志 ,0 最终成交单价  ,ABS(A.SL)  销售退货数量 , to_char(A.KDRQ,'yyyy-MM-dd') 销售退货时间  ,A.CZRY 销售退货经办人姓名  ,");
				stringBuilder.AppendLine("A.SubBH||'-'||to_char(sysdate,'yyyyMMddhh24miss')||'-'||A.LSH||'-'||A.DH||'-'||C.HH||'-'||C.PH||'-'||C.DH||'-商品销售退货-3506' 备注,A.LSH as 商品销售流水号");
				stringBuilder.AppendLine("From SubFHD A Inner Join SubPHK C ON C.SubBH=A.SubBH and C.HH=A.HH and A.PH1=C.PH and C.DH=A.PCDH");
				stringBuilder.AppendLine("Inner Join YW_KCK  t1 on t1.HH=C.HH");
				stringBuilder.AppendLine("Left Join Organization t2 on t2.code=A.SubBH");
				stringBuilder.AppendLine("Left Join Organization t3 on t3.code=C.SenderOrgCode");
				stringBuilder.AppendLine("Left Join YBMedGDS_InOutRecord t4 on t4.SubBH=C.SubBH  and t4.DataType='3506' ");
				stringBuilder.AppendLine("and t4.BillGuid='3506^'||A.SubBH||'-'||A.DH ");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM m0 on   m0.HH=t1.HH and m0.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and  A.KDRQ Between to_date('[起始日期]','yyyy-MM-dd hh24:mi:ss')  AND  to_date('[结束日期]','yyyy-MM-dd hh24:mi:ss')");
				stringBuilder.AppendLine("and  nvl(A.SL,0)<0 and nvl(A.FSFCJ,0)=0 and nvl(CDBZ,0)=0  and nvl(t1.FOnlyMoney,0)=0  ");
				stringBuilder.AppendLine("and nvl(m0.C_YBBH,' ')<>' '  and (nvl(t4.SubBH,' ')=' ' or nvl(t4.UpLoadFlag,'0')='0')");
				stringBuilder.AppendLine("Order By A.SubBH,A.KDRQ,A.LSH,A.DH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 上传进销存数据删除_3507(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "上传进销存数据删除_3507";
		string openSQLName = "YBRomens广东省医保-上传进销存数据删除_3507";
		string text2 = "";
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select GUID ,SUBBH AS 门店编号,DATATYPE AS 单据类型,DATATYPENAME AS 单据类型名称,BILLGUID AS 单据内码,");
				stringBuilder.AppendLine("Case When isnull('[进销存数据类型]',' ')='1' and  charindex('3501',datatype)>0  then '1'       ");
				stringBuilder.AppendLine("     When isnull('[进销存数据类型]',' ')='2' and  charindex('3502',datatype)>0  then '2'  ");
				stringBuilder.AppendLine("     When isnull('[进销存数据类型]',' ')='3' and  (charindex('3503',datatype)>0  or charindex('3504',datatype)>0 ) then '3'    ");
				stringBuilder.AppendLine("     When isnull('[进销存数据类型]',' ')='4' and  (charindex('3505',datatype)>0  or charindex('3506',datatype)>0 ) then '4'   ");
				stringBuilder.AppendLine("     else '0'  End 进销存数据类型,");
				stringBuilder.AppendLine("PCLSH AS 定点医药机构批次流水号,");
				stringBuilder.AppendLine("UPLOADFLAG AS 上传标志,UPLOADDATE AS 上传日期,UPLOADGUID AS 上传人,ERRORMSG AS 错误信息");
				stringBuilder.AppendLine("From YBMedGDS_InOutRecord");
				stringBuilder.AppendLine("Where SubBH='[门店编号]' and  UpLoadDate Between '[起始日期]' and '[结束日期]' and ");
				stringBuilder.AppendLine("Case When isnull('[进销存数据类型]',' ')='1' and  charindex('3501',datatype)>0  then '1'       ");
				stringBuilder.AppendLine("     When isnull('[进销存数据类型]',' ')='2' and  charindex('3502',datatype)>0  then '1'  ");
				stringBuilder.AppendLine("     When isnull('[进销存数据类型]',' ')='3' and  (charindex('3503',datatype)>0  or charindex('3504',datatype)>0 ) then '1'    ");
				stringBuilder.AppendLine("     When isnull('[进销存数据类型]',' ')='4' and  (charindex('3505',datatype)>0  or charindex('3506',datatype)>0 ) then '1'   ");
				stringBuilder.AppendLine("     else '0'  End='1'");
				stringBuilder.AppendLine("Order by SUBBH,DATATYPE,UPLOADDATE,PCLSH");
			}
			else if (ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select GUID ,SUBBH AS 门店编号,DATATYPE AS 单据类型,DATATYPENAME AS 单据类型名称,BILLGUID AS 单据内码,");
				stringBuilder.AppendLine("Case When nvl('[进销存数据类型]',' ')='1' and  instr( datatype,'3501')>0  then '1'       ");
				stringBuilder.AppendLine("     When nvl('[进销存数据类型]',' ')='2' and  instr( datatype,'3502') >0  then '2'  ");
				stringBuilder.AppendLine("     When nvl('[进销存数据类型]',' ')='3' and   ( instr( datatype,'3503')>0  or  instr( datatype,'3504')>0 ) then '3'    ");
				stringBuilder.AppendLine("     When nvl('[进销存数据类型]',' ')='4' and  ( instr( datatype,'3505')>0  or  instr( datatype,'3506')>0 ) then '4'   ");
				stringBuilder.AppendLine("     else '0'  End 进销存数据类型,");
				stringBuilder.AppendLine("PCLSH AS 定点医药机构批次流水号,");
				stringBuilder.AppendLine("UPLOADFLAG AS 上传标志,UPLOADDATE AS 上传日期,UPLOADGUID AS 上传人,ERRORMSG AS 错误信息");
				stringBuilder.AppendLine("From YBMedGDS_InOutRecord");
				stringBuilder.AppendLine("Where SubBH='[门店编号]' and  UpLoadDate Between '[起始日期]' and '[结束日期]' and ");
				stringBuilder.AppendLine("Case When nvl('[进销存数据类型]',' ')='1' and  instr( datatype,'3501')>0  then '1'       ");
				stringBuilder.AppendLine("     When nvl('[进销存数据类型]',' ')='2' and  instr( datatype,'3502') >0   then '1'  ");
				stringBuilder.AppendLine("     When nvl('[进销存数据类型]',' ')='3' and  ( instr( datatype,'3503')>0  or  instr( datatype,'3504')>0 ) then '1'    ");
				stringBuilder.AppendLine("     When nvl('[进销存数据类型]',' ')='4' and  ( instr( datatype,'3505')>0  or  instr( datatype,'3506')>0 ) then '1'   ");
				stringBuilder.AppendLine("     else '0'  End='1'");
				stringBuilder.AppendLine("Order by SUBBH,DATATYPE,UPLOADDATE,PCLSH");
			}
			text2 = stringBuilder.ToString();
			return GetCommonData(text, 门店编号, 起始日期, 结束日期, MKey, openSQLName, text2, objAccesser, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet GetUpLoadData(string ClientDBType, string 门店编号, string 起始日期, string 结束日期, Dictionary<string, string> MKey, string UpLoadCode, string UpLoadName, IDBAccesser objAccesser, ref bool RetValue)
	{
		string text = "【" + UpLoadCode + "," + UpLoadName + "】上传数据获取";
		起始日期 = DateTime.Parse(起始日期).ToString("yyyy-MM-dd") + " 00:00:00";
		结束日期 = DateTime.Parse(结束日期).ToString("yyyy-MM-dd") + " 23:59:59";
		text = string.Concat(text, "【" + 起始日期 + "】");
		text = string.Concat(text, "【" + 结束日期 + "】");
		LogHelper.WriteLog(text, "开始");
		switch (UpLoadCode)
		{
		case "3501-01":
			return 商品盘存_期初库存(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3501-02":
			return 商品盘存_即时库存(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-101":
			return 商品库存变更_调拨入库_3502_101(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-102":
			return 商品库存变更_调拨出库_3502_102(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-103":
			return 商品库存变更_盘盈_3502_103(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-104":
			return 商品库存变更_盘损_3502_104(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-105":
			return 商品库存变更_销毁_3502_105(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-106":
			return 商品库存变更_其他入库_3502_106(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3502-107":
			return 商品库存变更_其他出库_3502_107(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3503":
			return 单据上传_采购入库_3503(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3504":
			return 单据上传_采购退回_3504(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3505":
			return 单据上传_销售出库_3505(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3506":
			return 单据上传_销售退回_3506(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		case "3507":
			return 上传进销存数据删除_3507(ClientDBType, 门店编号, 起始日期, 结束日期, MKey, objAccesser, ref RetValue);
		default:
			RetValue = false;
			ErrorMsg = text + "操作类型未定义，无效操作！";
			LogHelper.WriteLog(text, ErrorMsg);
			return null;
		}
	}

	public static bool InsertULoad(IDBAccesser objAccesser, string ClientDBType, string 门店编号, string 单据类型, string 单据类型名称, string 单据内码, string 批次流水号, string 上传标志, string 上传日期, string 上传人, string 错误信息)
	{
		string text = "";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "上传记录【门店编号：" + 门店编号 + "】【单据类型:" + 单据类型 + "】【单据类型名称:" + 单据类型名称 + "】【单据内码:" + 单据内码 + "】【批次流水号:" + 批次流水号 + "】";
		string text4 = "";
		string value = Guid.NewGuid().ToString();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ArrayList arrayList = new ArrayList();
		dictionary.Add("[内码]", value);
		dictionary.Add("[门店编号]", 门店编号);
		dictionary.Add("[单据类型]", 单据类型);
		dictionary.Add("[单据类型名称]", 单据类型名称);
		dictionary.Add("[单据内码]", 单据内码);
		dictionary.Add("[批次流水号]", 批次流水号);
		dictionary.Add("[上传标志]", 上传标志);
		dictionary.Add("[上传日期]", 上传日期);
		dictionary.Add("[上传人]", 上传人);
		dictionary.Add("[错误信息]", 错误信息);
		try
		{
			text4 = "YBRomens广东省医保-上传记录删除";
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete From YBMedGDS_InOutRecord ");
			stringBuilder.AppendLine("Where DataType='[单据类型]' and BillGuid='[单据内码]' ");
			hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			DBUtils.Replace_MDataKey(dictionary, ref text);
			arrayList.Add(text);
			text4 = "YBRomens广东省医保-上传记录新增";
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_InOutRecord");
			stringBuilder.AppendLine("(GUID,SUBBH,DATATYPE,DATATYPENAME,BILLGUID,PCLSH,");
			stringBuilder.AppendLine("UPLOADFLAG,UPLOADDATE,UPLOADGUID,ERRORMSG)");
			stringBuilder.AppendLine("Values ('[内码]','[门店编号]','[单据类型]','[单据类型名称]','[单据内码]','[批次流水号]',");
			stringBuilder.AppendLine("'[上传标志]','[上传日期]','[上传人]','[错误信息]')");
			hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			DBUtils.Replace_MDataKey(dictionary, ref text2);
			arrayList.Add(text2);
			if (!objAccesser.ExecArrayList(text3 + "删除插入", arrayList))
			{
				ErrorMsg = text3 + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text3, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text3 + " 异常：" + ex.Message;
			LogHelper.WriteLog(text3, ErrorMsg);
			return false;
		}
	}

	public static bool DeleteUpLoadRecord(IDBAccesser objAccesser, string ClientDBType, string 门店编号, string 单据类型, string 单据类型名称, string 单据内码, string 批次流水号, string OprName)
	{
		string text = "";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "更新记录【门店编号：" + 门店编号 + "】【单据类型:" + 单据类型 + "】【单据类型名称:" + 单据类型名称 + "】【单据内码:" + 单据内码 + "】【批次流水号:" + 批次流水号 + "】";
		string text4 = "";
		string text5 = Guid.NewGuid().ToString();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ArrayList arrayList = new ArrayList();
		dictionary.Add("[门店编号]", 门店编号);
		dictionary.Add("[单据类型]", 单据类型);
		dictionary.Add("[单据类型名称]", 单据类型名称);
		dictionary.Add("[单据内码]", 单据内码);
		dictionary.Add("[批次流水号]", 批次流水号);
		dictionary.Add("[上传标志]", "0");
		dictionary.Add("[上传日期]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		dictionary.Add("[上传人]", OprName);
		try
		{
			text4 = "YBRomens广东省医保-上传记录状态更新";
			stringBuilder.Clear();
			if (ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMedGDS_InOutRecord  Set UPLOADFLAG='[上传标志]', UPLOADDATE='[上传日期]' UPLOADGUID ='[上传人]', ERRORMSG='单据删除' ");
			stringBuilder.AppendLine("Where SubBH='[门店编号]' and  DataType='[单据类型]' and BillGuid='[单据内码]' and PCLSH='[批次流水号]'");
			hashtable = objAccesser.OpenSQL(text4, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			DBUtils.Replace_MDataKey(dictionary, ref text);
			arrayList.Add(text);
			if (!objAccesser.ExecArrayList(text3 + "标志位更新", arrayList))
			{
				ErrorMsg = text3 + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text3, ErrorMsg);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text3 + " 异常：" + ex.Message;
			LogHelper.WriteLog(text3, ErrorMsg);
			return false;
		}
	}
}
