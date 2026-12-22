using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class MedPOSAccesser : POSAccesserCommon
{
	private string OperationType = "";

	private Hashtable hashKey = new Hashtable();

	public DataSet RetRecord = new DataSet();

	public DataSet dsReturn = new DataSet();

	public override bool InitChild()
	{
		return true;
	}

	public bool LoadOpenSQL()
	{
		OpenQuery = DBUtils.GetOpenSQL("YBRomens广东省医保", objAccesser);
		return true;
	}

	public bool GetBZ()
	{
		string text = "获取病种信息";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-病种诊断信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select MMMTBZMC as DisplayMember, MTBZMLDM  as ValueMember, MTBZMLDM AS 慢特病种目录代码,MMMTBZMC AS 门慢门特病种名称,MMMTBZDLDM AS 门慢门特病种大类代码,MTBZDLMC AS 慢特病种大类名称,");
			stringBuilder.AppendLine("MTBZXFLMC AS 慢特病种细分类名称,YBQH AS 医保区划");
			stringBuilder.AppendLine("From YBMedGDS_MTBZML");
			stringBuilder.AppendLine("order  by MMMTBZMC");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool GetRXBZ(string 医保处方编号)
	{
		string text = "处方病种信息";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-处方病种信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select DISE_CODG AS ValueMember,DISE_NAME AS DisplayMember,");
			stringBuilder.AppendLine(" HI_RXNO AS 医保处方编号,MDTRT_ID AS 就诊ID,MED_TYPE AS 医疗类别,IPT_OP_NO AS 住院门诊号,PSN_NO AS 人员编号,PATN_NAME AS 患者姓名,AGE AS 年龄");
			stringBuilder.AppendLine(",PATN_HT AS 患者身高,PATN_WT AS 患者体重,GEND AS 性别,GESO_VAL AS 妊娠孕周,NWB_FLAG AS 新生儿标志,NWB_AGE AS 新生儿日月龄,SUCK_PRD_FLAG AS 哺乳期标志,ALGS_HIS AS 过敏史");
			stringBuilder.AppendLine(",INSUPLC_ADMDVS AS 参保地医保区划,PSN_CERT_TYPE AS 人员证件类型,CERTNO AS 证件号码,INSUTYPE AS 险种类型,PRSC_DEPT_NAME AS 开方科室名称,PRSC_DEPT_CODE AS 开方科室编号,PRSC_DR_NAME AS 开方医师姓名,PHAR_NAME AS 药师姓名");
			stringBuilder.AppendLine(",PHAR_CHK_TIME AS 医疗机构药师审方时间,MDTRT_TIME AS 就诊时间,DISE_CODG AS 病种编码,DISE_NAME AS 病种名称,SP_DISE_FLAG AS 是否特殊病种,DIAG_CODE AS 主诊断代码,DIAG_NAME AS 主诊断名称,DISE_COND_DSCR AS 疾病病情描述");
			stringBuilder.AppendLine(",FSTDIAG AS 是否初诊,MSGID AS 消息ID,FYEARPERIOD AS 业务周期号");
			stringBuilder.AppendLine("From YBMedGDS_RXDLoadMZ");
			stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[医保处方编号]", 医保处方编号);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方查询7202(DataSet DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string RetDataSQL = "";
		string RetDataSQL2 = "";
		string text = "";
		MDataKey.Clear();
		text = "YBRomens广东省医保-电子处方查询7202删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_RXQuery Where AUTH_RXNO = '[医保处方授权编号]'  ");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		text = "YBRomens广东省医保-电子处方查询7202新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_RXQuery ");
		stringBuilder.AppendLine("(CARD_SN,PSN_NO,PSN_CERT_TYPE,CERTNO,PSN_NAME,AUTH_RXNO,DIAG_NAME,FIXMEDINS_CODE,");
		stringBuilder.AppendLine("FIXMEDINS_NAME,PRSC_TIME,DEPT_NAME,VALID_END_TIME,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[卡识别码]','[人员编号]','[人员证件类型]','[证件号码]','[人员姓名]','[医保处方授权编号]','[主诊断名称]','[定点医疗机构编号]',");
		stringBuilder.AppendLine("'[定点医疗机构名称]','[开方时间]','[科室名称]','[有效截止时间]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL2);
		Replace_MDataKey(ref RetDataSQL2);
		text = "电子处方查询7202删除新增";
		if (!DBUtils.LarTabSave(text, objAccesser, objLogInfo, objSystemProfile, DataSource.Tables[0], RetDataSQL, RetDataSQL2))
		{
			ErrorMsg = text + "失败：" + DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 电子处方下载7203(string RXNo, DataSet DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string RetDataSQL = "";
		string RetDataSQL2 = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[医保处方编号]", RXNo);
		text2 = "YBRomens广东省医保-电子处方下载7203主数据删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_RXDLoad ");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-电子处方下载7203门诊信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_RXDLoadMZ ");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-电子处方下载7203诊断信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_RXDLoadZD  ");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-电子处方下载7203明细信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_RXDLoadMX  ");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "电子处方下载7203删除";
		if (!DBUtils.ExecMsql(objAccesser, text2, arrayList))
		{
			ErrorMsg = text2 + "失败：" + DBUtils.ErrorMsg;
			return false;
		}
		arrayList.Clear();
		text2 = "YBRomens广东省医保-电子处方下载7203主数据新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_RXDLoad ");
		stringBuilder.AppendLine("(AUTH_RXNO,EPC_TOKEN,HI_RXNO,FIXMEDINS_CODE,FIXMEDINS_NAME,PRSC_TIME,RX_DRUG_NUMS,RX_WAY_CODG,");
		stringBuilder.AppendLine("RX_WAY_NAME,RX_FREQ_CODG,RX_FREQ_NAME,RX_DOSUNT,RX_DOSCNT,RX_DRORD_DSCR,VALID_DAYS,VALID_END_TIME,");
		stringBuilder.AppendLine("REPT_FLAG,MAX_REPT_CNT,REPTD_CNT,MIN_INRV_DAYS,RX_FILE,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[医保处方授权编号]','[电子处方令牌]','[医保处方编号]','[定点医疗机构编号]','[定点医疗机构名称]','[开方时间]','[药品数量剂数]','[处方整剂用法编号]',");
		stringBuilder.AppendLine("'[处方整剂用法名称]','[处方整剂频次编号]','[处方整剂频次名称]','[处方整剂剂量单位]','[处方整剂单次剂量数]','[处方整剂医嘱说明]','[处方有效天数]','[有效截止时间]',");
		stringBuilder.AppendLine("'[复用多次使用标志]','[最大复用次数]','[已复用次数]','[使用最小间隔天数]','[处方原件]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL2);
		Replace_MDataKey(ref RetDataSQL2);
		foreach (DataRow row in DataSource.Tables["主数据"].Rows)
		{
			text = RetDataSQL2;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-电子处方下载7203门诊信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_RXDLoadMZ ");
		stringBuilder.AppendLine("(HI_RXNO,MDTRT_ID,MED_TYPE,IPT_OP_NO,PSN_NO,PATN_NAME,AGE,PATN_HT,");
		stringBuilder.AppendLine("PATN_WT,GEND,GESO_VAL,NWB_FLAG,NWB_AGE,SUCK_PRD_FLAG,ALGS_HIS,INSUPLC_ADMDVS,");
		stringBuilder.AppendLine("PSN_CERT_TYPE,CERTNO,INSUTYPE,PRSC_DEPT_NAME,PRSC_DEPT_CODE,PRSC_DR_NAME,PHAR_NAME,PHAR_CHK_TIME,");
		stringBuilder.AppendLine("MDTRT_TIME,DISE_CODG,DISE_NAME,SP_DISE_FLAG,DIAG_CODE,DIAG_NAME,DISE_COND_DSCR,FSTDIAG,");
		stringBuilder.AppendLine("MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[医保处方编号]','[就诊ID]','[医疗类别]','[住院门诊号]','[人员编号]','[患者姓名]','[年龄]','[患者身高]',");
		stringBuilder.AppendLine("'[患者体重]','[性别]','[妊娠孕周]','[新生儿标志]','[新生儿日月龄]','[哺乳期标志]','[过敏史]','[参保地医保区划]',");
		stringBuilder.AppendLine("'[人员证件类型]','[证件号码]','[险种类型]','[开方科室名称]','[开方科室编号]','[开方医师姓名]','[药师姓名]','[医疗机构药师审方时间]',");
		stringBuilder.AppendLine("'[就诊时间]','[病种编码]','[病种名称]','[是否特殊病种]','[主诊断代码]','[主诊断名称]','[疾病病情描述]','[是否初诊]',");
		stringBuilder.AppendLine("'[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL2);
		Replace_MDataKey(ref RetDataSQL2);
		foreach (DataRow row2 in DataSource.Tables["门诊信息"].Rows)
		{
			text = RetDataSQL2;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-电子处方下载7203诊断信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_RXDLoadZD ");
		stringBuilder.AppendLine("(HI_RXNO,DIAG_TYPE,MAINDIAG_FLAG,DIAG_SRT_NO,DIAG_CODE,DIAG_NAME,DIAG_DEPT,DISE_DOR_NO,");
		stringBuilder.AppendLine("DISE_DOR_NAME,DIAG_TIME,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[医保处方编号]','[诊断类别]','[主诊断标志]','[诊断排序号]','[诊断代码]','[诊断名称]','[诊断科室]','[诊断医生编码]',");
		stringBuilder.AppendLine("'[诊断医生姓名]','[诊断时间]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL2);
		Replace_MDataKey(ref RetDataSQL2);
		foreach (DataRow row3 in DataSource.Tables["诊断信息"].Rows)
		{
			text = RetDataSQL2;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row3);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-电子处方下载7203明细信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_RXDLoadMX ");
		stringBuilder.AppendLine("(HI_RXNO,MED_LIST_CODG,FIXMEDINS_HILIST_ID,HOSP_PREP_FLAG,RX_ITEM_TYPE_CODE,RX_ITEM_TYPE_NAME,TCMDRUG_TYPE_NAME,TCMDRUG_TYPE_CODE,");
		stringBuilder.AppendLine("TCMHERB_FOOTE,MEDN_TYPE_CODE,MEDN_TYPE_NAME,MAIN_MEDC_FLAG,URGT_FLAG,BAS_MEDN_FLAG,IMP_DRUG_FLAG,PROD_BARC,");
		stringBuilder.AppendLine("DRUG_PRODNAME,GENNAME_CODG,DRUG_GENNAME,CHEMNAME,DRUGSTDCODE,DRUG_DOSFORM,DRUG_SPEC,PRDR_NAME,");
		stringBuilder.AppendLine("DRUG_PRIC,DRUG_CNT,DRUG_CNT_UNIT,DRUG_SUMAMT,MEDC_WAY_CODG,MEDC_WAY_DSCR,MEDC_STARTTIME,MEDC_ENDTIME,");
		stringBuilder.AppendLine("MEDC_DAYS,DRUG_DOSUNT,SIN_DOSCNT,SIN_DOSUNT,USED_FRQU_CODG,USED_FRQU_NAME,DRUG_TOTLNT,DRUG_TOTLNT_EMP,");
		stringBuilder.AppendLine("DISE_CODG,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[医保处方编号]','[医疗目录编码]','[定点医药机构目录编号]','[院内制剂标志]','[处方项目分类代码]','[处方项目分类名称]','[中药类别名称]','[中药类别代码]',");
		stringBuilder.AppendLine("'[草药脚注]','[药物类型代码]','[药物类型]','[主要用药标志]','[加急标志]','[基本药物标志]','[是否进口药品]','[药品条形编码]',");
		stringBuilder.AppendLine("'[药品商品名]','[通用名编码]','[药品通用名]','[化学名称]','[药品本位码]','[药品剂型]','[药品规格]','[生厂厂家]',");
		stringBuilder.AppendLine("'[药品单价]','[药品数量]','[药品数量单位]','[药品总金额]','[用药途径代码]','[用药途径描述]','[用药开始时间]','[用药结束时间]',");
		stringBuilder.AppendLine("'[用药天数]','[药品剂量单位]','[单次用量]','[单次剂量单位]','[使用频次编码]','[使用频次名称]','[用药总量]','[用药总量单位]',");
		stringBuilder.AppendLine("'[病种编码]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL2);
		Replace_MDataKey(ref RetDataSQL2);
		foreach (DataRow row4 in DataSource.Tables["明细信息"].Rows)
		{
			text = RetDataSQL2;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row4);
			arrayList.Add(text);
		}
		text2 = "电子处方下载7203新增";
		if (!DBUtils.ExecMsql(objAccesser, text2, arrayList))
		{
			ErrorMsg = text2 + "失败：" + DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	private DataSet GetDataBySQL(string FOprName, string OpenGuid, string DefaultDataSQL, ref bool RetValue)
	{
		string RetDataSQL = "";
		try
		{
			GetOpenSQL(OpenGuid, DefaultDataSQL, ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			DataSet dataSet = objAccesser.GetDataSet(RetDataSQL);
			RetValue = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + "获取数据异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public bool 电子处方下载7203_自定义(string RXNo)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string text = "";
		string text2 = "";
		DataSet dataSet = new DataSet();
		bool RetValue = false;
		MDataKey.Clear();
		MDataKey.Add("[医保处方编号]", RXNo);
		RetRecord = new DataSet();
		text2 = "YBRomens广东省医保-电子处方下载7203主数据";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Select AUTH_RXNO AS 医保处方授权编号,EPC_TOKEN AS 电子处方令牌,HI_RXNO AS 医保处方编号,FIXMEDINS_CODE AS 定点医疗机构编号,");
		stringBuilder.AppendLine("FIXMEDINS_NAME AS 定点医疗机构名称,PRSC_TIME AS 开方时间,VALID_DAYS AS 处方有效天数,VALID_END_TIME AS 有效截止时间,");
		stringBuilder.AppendLine("RX_DRUG_NUMS AS 药品数量剂数,RX_WAY_NAME AS 处方整剂用法名称,RX_FREQ_NAME AS 处方整剂频次名称,");
		stringBuilder.AppendLine("RX_DOSUNT AS 处方整剂剂量单位,RX_DOSCNT AS 处方整剂单次剂量数,RX_DRORD_DSCR AS 处方整剂医嘱说明,");
		stringBuilder.AppendLine("REPT_FLAG AS 复用多次使用标志,MAX_REPT_CNT AS 最大复用次数,REPTD_CNT AS 已复用次数,");
		stringBuilder.AppendLine("MIN_INRV_DAYS AS 使用最小间隔天数,FYEARPERIOD AS 业务周期号");
		stringBuilder.AppendLine("From YBMedGDS_RXDLoad");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		stringBuilder.AppendLine("Order by HI_RXNO");
		dataSet = GetDataBySQL(text2, text2, stringBuilder.ToString(), ref RetValue);
		if (!RetValue)
		{
			return false;
		}
		dataSet.Tables[0].TableName = "主数据";
		RetRecord.Tables.Add(dataSet.Tables[0].Copy());
		text2 = "YBRomens广东省医保-电子处方下载7203门诊信息";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Select HI_RXNO AS 医保处方编号,MDTRT_ID AS 就诊ID,MED_TYPE AS 医疗类别,IPT_OP_NO AS 住院门诊号,");
		stringBuilder.AppendLine("PHAR_CHK_TIME AS 医疗机构药师审方时间,MDTRT_TIME AS 就诊时间,");
		stringBuilder.AppendLine("PSN_NO AS 人员编号,PATN_NAME AS 患者姓名,AGE AS 年龄,PATN_HT AS 患者身高,PATN_WT AS 患者体重,GEND AS 性别,");
		stringBuilder.AppendLine("INSUPLC_ADMDVS AS 参保地医保区划,PSN_CERT_TYPE AS 人员证件类型,CERTNO AS 证件号码,INSUTYPE AS 险种类型,");
		stringBuilder.AppendLine("DISE_CODG AS 病种编码,DISE_NAME AS 病种名称,SP_DISE_FLAG AS 是否特殊病种,");
		stringBuilder.AppendLine("DIAG_CODE AS 主诊断代码,DIAG_NAME AS 主诊断名称,DISE_COND_DSCR AS 疾病病情描述,");
		stringBuilder.AppendLine("PRSC_DEPT_NAME AS 开方科室名称,PRSC_DEPT_CODE AS 开方科室编号,PRSC_DR_NAME AS 开方医师姓名,PHAR_NAME AS 药师姓名,");
		stringBuilder.AppendLine("FSTDIAG AS 是否初诊,FYEARPERIOD AS 业务周期号");
		stringBuilder.AppendLine("From YBMedGDS_RXDLoadMZ");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		stringBuilder.AppendLine("Order by IPT_OP_NO");
		dataSet = GetDataBySQL(text2, text2, stringBuilder.ToString(), ref RetValue);
		if (!RetValue)
		{
			return false;
		}
		dataSet.Tables[0].TableName = "门诊信息";
		RetRecord.Tables.Add(dataSet.Tables[0].Copy());
		text2 = "YBRomens广东省医保-电子处方下载7203诊断信息";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Select HI_RXNO AS 医保处方编号,DIAG_TIME AS 诊断时间,DIAG_TYPE AS 诊断类别,MAINDIAG_FLAG AS 主诊断标志,");
		stringBuilder.AppendLine("DIAG_SRT_NO AS 诊断排序号,DIAG_CODE AS 诊断代码,DIAG_NAME AS 诊断名称,");
		stringBuilder.AppendLine("DIAG_DEPT AS 诊断科室,DISE_DOR_NO AS 诊断医生编码,DISE_DOR_NAME AS 诊断医生姓名,FYEARPERIOD AS 业务周期号");
		stringBuilder.AppendLine("From YBMedGDS_RXDLoadZD");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'");
		stringBuilder.AppendLine("Order by DIAG_TYPE");
		dataSet = GetDataBySQL(text2, text2, stringBuilder.ToString(), ref RetValue);
		if (!RetValue)
		{
			return false;
		}
		dataSet.Tables[0].TableName = "诊断信息";
		RetRecord.Tables.Add(dataSet.Tables[0].Copy());
		text2 = "YBRomens广东省医保-电子处方下载7203明细信息";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Select HI_RXNO AS 医保处方编号,MED_LIST_CODG AS 医疗目录编码,FIXMEDINS_HILIST_ID AS 定点医药机构目录编号,");
		stringBuilder.AppendLine("DRUG_PRODNAME AS 药品商品名,GENNAME_CODG AS 通用名编码,DRUG_GENNAME AS 药品通用名,");
		stringBuilder.AppendLine("BAS_MEDN_FLAG AS 基本药物标志,IMP_DRUG_FLAG AS 是否进口药品,CHEMNAME AS 化学名称,");
		stringBuilder.AppendLine("DRUGSTDCODE AS 药品本位码,DRUG_DOSFORM AS 药品剂型,DRUG_SPEC AS 药品规格,PRDR_NAME AS 生厂厂家,DRUG_CNT_UNIT AS 药品数量单位,");
		stringBuilder.AppendLine("RX_ITEM_TYPE_NAME AS 处方项目分类名称,TCMDRUG_TYPE_NAME AS 中药类别名称,");
		stringBuilder.AppendLine("DRUG_PRIC AS 药品单价,DRUG_CNT AS 药品数量,DRUG_SUMAMT AS 药品总金额,");
		stringBuilder.AppendLine("MEDN_TYPE_NAME AS 药物类型,MAIN_MEDC_FLAG AS 主要用药标志,URGT_FLAG AS 加急标志,");
		stringBuilder.AppendLine("MEDC_WAY_DSCR AS 用药途径描述,MEDC_STARTTIME AS 用药开始时间,MEDC_ENDTIME AS 用药结束时间,MEDC_DAYS AS 用药天数,");
		stringBuilder.AppendLine("DRUG_DOSUNT AS 药品剂量单位,SIN_DOSCNT AS 单次用量,SIN_DOSUNT AS 单次剂量单位,USED_FRQU_NAME AS 使用频次名称,DRUG_TOTLNT AS 用药总量,");
		stringBuilder.AppendLine("DRUG_TOTLNT_EMP AS 用药总量单位,DISE_CODG AS 病种编码,FYEARPERIOD AS 业务周期号,");
		stringBuilder.AppendLine("HOSP_PREP_FLAG AS 院内制剂标志,RX_ITEM_TYPE_CODE AS 处方项目分类代码,TCMDRUG_TYPE_CODE AS 中药类别代码,USED_FRQU_CODG AS 使用频次编码,");
		stringBuilder.AppendLine("TCMHERB_FOOTE AS 草药脚注,MEDN_TYPE_CODE AS 药物类型代码,PROD_BARC AS 药品条形编码,");
		stringBuilder.AppendLine("MEDC_WAY_CODG AS 用药途径代码,MSGID AS 消息ID");
		stringBuilder.AppendLine("From YBMedGDS_RXDLoadMX");
		stringBuilder.AppendLine("Where HI_RXNO='[医保处方编号]'  ");
		stringBuilder.AppendLine("Order by FIXMEDINS_HILIST_ID");
		dataSet = GetDataBySQL(text2, text2, stringBuilder.ToString(), ref RetValue);
		if (!RetValue)
		{
			return false;
		}
		dataSet.Tables[0].TableName = "明细信息";
		RetRecord.Tables.Add(dataSet.Tables[0].Copy());
		return true;
	}

	public bool 电子处方审核_7204药师()
	{
		string text = "电子处方审核_7204药师";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方审核_7204药师";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select Name as DisplayMember,Code as ValueMember");
			stringBuilder.AppendLine("From YBMedComDoctor");
			stringBuilder.AppendLine("Where OrgGuid='[门店编号]' and RXAuditFlag='1'");
			stringBuilder.AppendLine("Order by Code");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方审核_7204复核药师()
	{
		string text = "电子处方审核_7204复核药师";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方审核_7204复核药师";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select Name as DisplayMember,Code as ValueMember");
			stringBuilder.AppendLine("From YBMedComDoctor");
			stringBuilder.AppendLine("Where OrgGuid='[门店编号]' and RXConfirmFlag='1'");
			stringBuilder.AppendLine("Order by Code");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方核销_7206配药人()
	{
		string text = "电子处方核销_7206配药人";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方核销_7206配药人";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select Name as DisplayMember,Code as ValueMember");
			stringBuilder.AppendLine("From YBMedComDoctor");
			stringBuilder.AppendLine("Where OrgGuid='[门店编号]' and RXOutFlag='1'");
			stringBuilder.AppendLine("Order by Code");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方核销_7206核对人()
	{
		string text = "电子处方核销_7206核对人";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方核销_7206核对人";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select Name as DisplayMember,Code as ValueMember");
			stringBuilder.AppendLine("From YBMedComDoctor");
			stringBuilder.AppendLine("Where OrgGuid='[门店编号]' and RXCheckFlag='1'");
			stringBuilder.AppendLine("Order by Code");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方审核复核保存(string BillNo, string BillType, string 审核药师编号, string 复核药师编号, string 审核意见, string 审核状态, string 出库人编号, string 核对人编号)
	{
		string text = "电子处方审核复核保存【单据编号：" + BillNo + ",单据类型：" + BillType + "】";
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[审核药师编号]", 审核药师编号);
		MDataKey.Add("[复核药师编号]", 复核药师编号);
		MDataKey.Add("[审核意见]", 审核意见);
		MDataKey.Add("[审核状态]", 审核状态);
		MDataKey.Add("[出库人编号]", 出库人编号);
		MDataKey.Add("[核对人编号]", 核对人编号);
		try
		{
			stringBuilder.Clear();
			text = "YBRomens广东省医保-电子处方审核复核保存";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMedGDS_ICBaseInfo Set  RXAuditCode='[审核药师编号]',RXConfirmCode='[复核药师编号]',RXAuditIdea='[审核意见]',RXAuditStatus='[审核状态]',");
			stringBuilder.AppendLine("RXOutCode='[出库人编号]',RXCheckCode='[核对人编号]'");
			stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'");
			GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
			if (!ExecMsql(text, arrayList))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方审核_7204(string BillNo)
	{
		string text = "电子处方审核_7204";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方审核_7204";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.RXNo 医保处方编号,B.CertType as 药师证件类型,B.CertNo as 药师证件号码,B.PharmacyName 药师姓名,B.PharmacyCertNo 药师执业资格证号,");
				stringBuilder.AppendLine("'' as 执业药师签名,C.CertType 复核药师证件类型,C.CertNo 复核药师证件编号,");
				stringBuilder.AppendLine("C.PharmacyName 复核药师姓名, A.RXAuditIdea 处方审核意见,A.RXAuditStatus 处方审核状态代码, Convert(varchar(10),D.BillDate,126)+' 00:00:00'  处方审核时间,'' as  审方附件");
				stringBuilder.AppendLine("From YBMedGDS_ICBaseInfo A Inner Join YBMedComDoctor B On B.YBCode='YBKGDSSZ' and  A.SubBH=B.OrgGuid and A.RXAuditCode=B.Code  and isnull(B.RXAuditFlag,0)='1'");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor C On C.YBCode='YBKGDSSZ' and A.SubBH=C.OrgGuid and A.RXConfirmCode=C.Code  and isnull(C.RXConfirmFlag,0)='1'");
				stringBuilder.AppendLine("Inner Join POSSellOut D On A.SubBH=D.BranchGuid and A.BillNo=D.BillNo and A.BillType='5'");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]' and A.BillType='5'");
				stringBuilder.AppendLine("and isnull(A.RXNo,' ')<>' '");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.RXNo 医保处方编号,B.CertType as 药师证件类型,B.CertNo as 药师证件号码,B.PharmacyName 药师姓名,B.PharmacyCertNo 药师执业资格证号,");
				stringBuilder.AppendLine("'' as 执业药师签名,C.CertType 复核药师证件类型,C.CertNo 复核药师证件编号,");
				stringBuilder.AppendLine("C.PharmacyName 复核药师姓名, A.RXAuditIdea 处方审核意见,A.RXAuditStatus 处方审核状态代码, to_char(D.BillDate,'yyyy-MM-dd hh24:mi:ss')  处方审核时间,'' as  审方附件");
				stringBuilder.AppendLine("From YBMedGDS_ICBaseInfo A Inner Join YBMedComDoctor B  On B.YBCode='YBKGDSSZ' and  A.SubBH=B.OrgGuid and A.RXAuditCode=B.Code  and nvl(B.RXAuditFlag,0)='1'");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor C On C.YBCode='YBKGDSSZ' and A.SubBH=C.OrgGuid and A.RXConfirmCode=C.Code  and nvl(C.RXConfirmFlag,0)='1'");
				stringBuilder.AppendLine("Inner Join POSSellOut D On A.SubBH=D.BranchGuid and A.BillNo=D.BillNo and A.BillType='5'");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]' and A.BillType='5'");
				stringBuilder.AppendLine("and nvl(A.RXNo,' ')<>' '");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方审核_7204更新(string BillNo)
	{
		string text = "电子处方审核_7204更新";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方审核_7204更新";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update  YBMedGDS_ICBaseInfo set RXAuditFlag='1',RXAuditGuid='[操作人]',RXAuditDate='[操作日期]'");
			stringBuilder.AppendLine("where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='5'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			text2 = text2.Replace("[操作日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[操作人]", objLogInfo.UserCode + "-" + objLogInfo.UserName);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!ExecMsql(text, arrayList))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 配送信息上传_7205(string BillNo)
	{
		string text = "配送信息上传_7205";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-配送信息上传_7205";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select SUBBH AS 门店编号,BILLNO AS 单据编号,BILLTYPE AS 单据类型,HI_RXNO AS 医保处方编号,DELV_NO AS 配送业务编号,DELV_ADDR AS 配送地址,DELV_DIST AS 配送距离");
			stringBuilder.AppendLine(",DELV_ENTP_NO AS 配送企业编码,DELV_ENTP_NAME AS 配送企业名称,DELVER_CERT_TYPE AS 配送员证件类型,DELVER CERTNO AS 配送员证件编号,DELVER_NAME AS 配送员姓名,DELVER_TEL AS 配送员电话,DELV_STAS_CODG AS 状态编码,DELV_STAS_NAME AS 状态名称");
			stringBuilder.AppendLine(",DELV_STAS_DSCR AS 状态描述,DELV_STAS_TIME AS 状态描述变更时间,DELVER_LNG AS 配送员当前经度,DELVER_LAT AS 配送员当前维度,DELVER_GEO_TYPE AS 配送员经纬度编码类型");
			stringBuilder.AppendLine("From YBMedGDS_RXDelivery");
			stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='5'");
			stringBuilder.AppendLine("Order by SUBBH,BILLNO,BILLTYPE");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方核销_7206(string BillNo)
	{
		string text = "电子处方核销_7206";
		try
		{
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			DataSet dataSet3 = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方核销_7206主表";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C.RXNo as 医保处方编号,E.CertType 审核药师证件类型,E.CertNo 审核药师证件号码,E.PharmacyName 审核药师姓名,E.PharmacyCertNo 审核药师执业资格证号,");
				stringBuilder.AppendLine("t0.CertType 配药人证件类型,t0.CertNo 配药人证件编号,t0.PharmacyName 配药人姓名,");
				stringBuilder.AppendLine("t1.CertType 核对发药人证件类型,t1.CertNo 核对发药人证件编码,t1.PharmacyName 核对发药人姓名,");
				stringBuilder.AppendLine("1 as  医保费用结算类型, D.setl_id 结算ID,D.setl_time 销售时间,A.SubBH+'_'+A.BillNo 备注,C.AuthorRXNo 下载处方时识别码,");
				stringBuilder.AppendLine("1 as 支付方式,D.fund_pay_sumamt as  基金支付总额,D.psn_part_amt 个人负担总金额,D.acct_pay 个人账户支出,D.psn_cash_pay 个人现金支出,D.setl_time 结算时间");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]' and isnull(C.RXCheckFlag,'0')='0' ");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C.RXNo as 医保处方编号,E.CertType 审核药师证件类型,E.CertNo 审核药师证件号码,E.PharmacyName 审核药师姓名,E.PharmacyCertNo 审核药师执业资格证号,");
				stringBuilder.AppendLine("t0.CertType 配药人证件类型,t0.CertNo 配药人证件编号,t0.PharmacyName 配药人姓名,");
				stringBuilder.AppendLine("t1.CertType 核对发药人证件类型,t1.CertNo 核对发药人证件编码,t1.PharmacyName 核对发药人姓名,");
				stringBuilder.AppendLine("1 as  医保费用结算类型, D.setl_id 结算ID,D.setl_time 销售时间,A.SubBH||'_'||A.BillNo 备注,C.AuthorRXNo 下载处方时识别码,");
				stringBuilder.AppendLine("1 as 支付方式,D.fund_pay_sumamt as  基金支付总额,D.psn_part_amt 个人负担总金额,D.acct_pay 个人账户支出,D.psn_cash_pay 个人现金支出,D.setl_time 结算时间");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]' and nvl(C.RXCheckFlag,'0')='0' ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet2 = objAccesser.GetDataSet(text2);
			dataSet2.Tables[0].TableName = "主表";
			OperationType = "YBRomens广东省医保-电子处方核销_7206子表";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B3.C_YBBH as 医疗目录编码,B1.HH 定点医药机构目录编号,B1.PM as 定点医药机构目录名称,B1.PM as 通用名,B1.PM 药品商品名,B1.JX 剂型,B1.GG 规格,B1.PZWH 批准文号,");
				stringBuilder.AppendLine("B2.PH as  生产批号,B1.SCDW as  生厂厂家,CONVERT(varchar(10), isnull(B2.SCRQ,'1900-01-01'), 126)  生产日期,CONVERT(varchar(10), isnull(B2.XQ,'1900-01-01'), 126)有效期止,");
				stringBuilder.AppendLine("isnull(B3.CFFL,0) 处方药标志,0 as 拆零标志,B0.UnitPriceTax as 最终成交单价,B2.DH as 批次号,");
				stringBuilder.AppendLine("'' 药品追溯码, B1.TM 药品条形码,A.SubBH as 货架位,B0.AuxQuantity 销售数量,B1.PDW as  药品数量单位,B0.AmountTax 合计金额,B3.ItemDetailType as 目录类别,Mx.GENNAME_CODG as 通用名编码 ");
				stringBuilder.AppendLine("From YBMedComBalance A Inner Join POSSellOut B On A.SubBH=B.BranchGuid and A.BillNo=B.BillNo");
				stringBuilder.AppendLine("Inner Join POSSellOutDetail B0 On B0.SellOutGuid=B.Guid ");
				stringBuilder.AppendLine("Inner Join YW_KCK B1 on B1.HH=B0.MaterielGuid");
				stringBuilder.AppendLine("Inner Join SubPHK B2 on B2.SubBH=B.BranchGuid and B0.MaterielGuid=B2.HH and B0.BatchNo=B2.PH and B0.BatchNumber=B2.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM B3 on A.YBCode=B3.YBCode and B3.HH=B0.MaterielGuid  ");
				stringBuilder.AppendLine("Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType ");
				stringBuilder.AppendLine("Inner Join YBMedGDS_RXDLoadMX Mx on Mx.HI_RXNO = C.RXNo");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("Order By B0.DetailNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B3.C_YBBH as 医疗目录编码,B1.HH 定点医药机构目录编号,B1.PM as 定点医药机构目录名称,B1.PM as 通用名,B1.PM 药品商品名,B1.JX 剂型,B1.GG 规格,B1.PZWH 批准文号,");
				stringBuilder.AppendLine("B2.PH as  生产批号,B1.SCDW as  生厂厂家, to_char(B2.SCRQ,'yyyy-MM-dd') as   生产日期,  to_char(B2.XQ,'yyyy-MM-dd') 有效期止,");
				stringBuilder.AppendLine("isnull(B3.CFFL,0) 处方药标志,0 as 拆零标志,B0.UnitPriceTax as 最终成交单价,B2.DH as 批次号,");
				stringBuilder.AppendLine("'' 药品追溯码, B1.TM 药品条形码,A.SubBH as 货架位,B0.AuxQuantity 销售数量,B1.PDW as  药品数量单位,B0.AmountTax 合计金额,B3.ItemDetailType as 目录类别,Mx.GENNAME_CODG as 通用名编码 ");
				stringBuilder.AppendLine("From YBMedComBalance A Inner Join POSSellOut B On A.SubBH=B.BranchGuid and A.BillNo=B.BillNo");
				stringBuilder.AppendLine("Inner Join POSSellOutDetail B0 On B0.SellOutGuid=B.Guid ");
				stringBuilder.AppendLine("Inner Join YW_KCK B1 on B1.HH=B0.MaterielGuid");
				stringBuilder.AppendLine("Inner Join SubPHK B2 on B2.SubBH=B.BranchGuid and B0.MaterielGuid=B2.HH and B0.BatchNo=B2.PH and B0.BatchNumber=B2.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM B3 on A.YBCode=B3.YBCode and B3.HH=B0.MaterielGuid ");
				stringBuilder.AppendLine("Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType ");
				stringBuilder.AppendLine("Inner Join YBMedGDS_RXDLoadMX Mx on Mx.HI_RXNO = C.RXNo");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("Order By B0.DetailNo");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet3 = objAccesser.GetDataSet(text2);
			dataSet3.Tables[0].TableName = "子表";
			dataSet.Tables.Add(dataSet2.Tables[0].Copy());
			dataSet.Tables.Add(dataSet3.Tables[0].Copy());
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方核销_7206更新(string BillNo)
	{
		string text = "电子处方核销_72064更新";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方核销_72064更新";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update  YBMedGDS_ICBaseInfo set RXCheckFlag='1',RXCheckGuid='[操作人]',RXCheckDate='[操作日期]'");
			stringBuilder.AppendLine("where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='5'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			text2 = text2.Replace("[操作日期]", DateTime.Now.ToString("yyyy-MM-dd"));
			text2 = text2.Replace("[操作人]", objLogInfo.UserCode + "-" + objLogInfo.UserName);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!ExecMsql(text, arrayList))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 撤销处方核销_7207(string BillNo)
	{
		string text = "撤销处方核销_7207";
		try
		{
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			DataSet dataSet3 = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-撤销处方核销_7207";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C.RXNo as 医保处方编号,E.CertType 审核药师证件类型,E.CertNo 审核药师证件号码,E.PharmacyName 审核药师姓名,E.PharmacyCertNo 审核药师执业资格证号,");
				stringBuilder.AppendLine("t0.CertType 配药人证件类型,t0.CertNo 配药人证件编号,t0.PharmacyName 配药人姓名,");
				stringBuilder.AppendLine("t1.CertType 核对发药人证件类型,t1.CertNo 核对发药人证件编码,t1.PharmacyName 核对发药人姓名,");
				stringBuilder.AppendLine("1 as  医保费用结算类型, D.setl_id 结算ID,D.setl_time 销售时间,A.SubBH+'_'+A.BillNo 备注,C.AuthorRXNo 下载处方时识别码,");
				stringBuilder.AppendLine("1 as 支付方式,D.fund_pay_sumamt as  基金支付总额,D.psn_part_amt 个人负担总金额,D.acct_pay 个人账户支出,D.psn_cash_pay 个人现金支出,D.setl_time 结算时间");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]' ");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C.RXNo as 医保处方编号,E.CertType 审核药师证件类型,E.CertNo 审核药师证件号码,E.PharmacyName 审核药师姓名,E.PharmacyCertNo 审核药师执业资格证号,");
				stringBuilder.AppendLine("t0.CertType 配药人证件类型,t0.CertNo 配药人证件编号,t0.PharmacyName 配药人姓名,");
				stringBuilder.AppendLine("t1.CertType 核对发药人证件类型,t1.CertNo 核对发药人证件编码,t1.PharmacyName 核对发药人姓名,");
				stringBuilder.AppendLine("1 as  医保费用结算类型, D.setl_id 结算ID,D.setl_time 销售时间,A.SubBH||'_'||A.BillNo 备注,C.AuthorRXNo 下载处方时识别码,");
				stringBuilder.AppendLine("1 as 支付方式,D.fund_pay_sumamt as  基金支付总额,D.psn_part_amt 个人负担总金额,D.acct_pay 个人账户支出,D.psn_cash_pay 个人现金支出,D.setl_time 结算时间");
				stringBuilder.AppendLine("From YBMedComBalance A Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor E on A.YBCode=E.YBCode and  A.SubBH=E.OrgGuid and C.RXAuditCode=E.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor F on A.YBCode=F.YBCode and  A.SubBH=F.OrgGuid and C.RXConfirmCode=F.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t0 on A.YBCode=t0.YBCode and  A.SubBH=t0.OrgGuid and C.RXOutCode=t0.Code");
				stringBuilder.AppendLine("Inner Join YBMedComDoctor t1 on A.YBCode=t1.YBCode and  A.SubBH=t1.OrgGuid and C.RXCheckCode=t0.Code");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]'  ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet2 = objAccesser.GetDataSet(text2);
			dataSet2.Tables[0].TableName = "主表";
			OperationType = "YBRomens广东省医保-电子处方核销_7206子表";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B3.C_YBBH as 医疗目录编码,B1.HH 定点医药机构目录编号,B1.PM as 定点医药机构目录名称,B1.PM as 通用名,B1.PM 药品商品名,B1.JX 剂型,B1.GG 规格,B1.PZWH 批准文号,");
				stringBuilder.AppendLine("B2.PH as  生产批号,B1.SCDW as  生厂厂家,CONVERT(varchar(10), isnull(B2.SCRQ,'1900-01-01'), 126)  生产日期,CONVERT(varchar(10), isnull(B2.XQ,'1900-01-01'), 126)有效期止,");
				stringBuilder.AppendLine("isnull(B3.CFFL,0) 处方药标志,0 as 拆零标志,B0.UnitPriceTax as 最终成交单价,B2.DH as 批次号,");
				stringBuilder.AppendLine("'' 药品追溯码, B1.TM 药品条形码,A.SubBH as 货架位,B0.AuxQuantity 销售数量,B1.PDW as  药品数量单位,B0.AmountTax 合计金额,B3.ItemDetailType as 目录类别,Mx.GENNAME_CODG as 通用名编码 ");
				stringBuilder.AppendLine("From YBMedComBalance A Inner Join POSSellOut B On A.SubBH=B.BranchGuid and A.BillNo=B.BillNo");
				stringBuilder.AppendLine("Inner Join POSSellOutDetail B0 On B0.SellOutGuid=B.Guid ");
				stringBuilder.AppendLine("Inner Join YW_KCK B1 on B1.HH=B0.MaterielGuid");
				stringBuilder.AppendLine("Inner Join SubPHK B2 on B2.SubBH=B.BranchGuid and B0.MaterielGuid=B2.HH and B0.BatchNo=B2.PH and B0.BatchNumber=B2.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM B3 on A.YBCode=B3.YBCode and B3.HH=B0.MaterielGuid ");
				stringBuilder.AppendLine("Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType ");
				stringBuilder.AppendLine("Inner Join YBMedGDS_RXDLoadMX Mx on Mx.HI_RXNO = C.RXNo");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("Order By B0.DetailNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select B3.C_YBBH as 医疗目录编码,B1.HH 定点医药机构目录编号,B1.PM as 定点医药机构目录名称,B1.PM as 通用名,B1.PM 药品商品名,B1.JX 剂型,B1.GG 规格,B1.PZWH 批准文号,");
				stringBuilder.AppendLine("B2.PH as  生产批号,B1.SCDW as  生厂厂家, to_char(B2.SCRQ,'yyyy-MM-dd') as   生产日期,  to_char(B2.XQ,'yyyy-MM-dd') 有效期止,");
				stringBuilder.AppendLine("isnull(B3.CFFL,0) 处方药标志,0 as 拆零标志,B0.UnitPriceTax as 最终成交单价,B2.DH as 批次号,");
				stringBuilder.AppendLine("'' 药品追溯码, B1.TM 药品条形码,A.SubBH as 货架位,B0.AuxQuantity 销售数量,B1.PDW as  药品数量单位,B0.AmountTax 合计金额,B3.ItemDetailType as 目录类别,Mx.GENNAME_CODG as 通用名编码 ");
				stringBuilder.AppendLine("From YBMedComBalance A Inner Join POSSellOut B On A.SubBH=B.BranchGuid and A.BillNo=B.BillNo");
				stringBuilder.AppendLine("Inner Join POSSellOutDetail B0 On B0.SellOutGuid=B.Guid ");
				stringBuilder.AppendLine("Inner Join YW_KCK B1 on B1.HH=B0.MaterielGuid");
				stringBuilder.AppendLine("Inner Join SubPHK B2 on B2.SubBH=B.BranchGuid and B0.MaterielGuid=B2.HH and B0.BatchNo=B2.PH and B0.BatchNumber=B2.DH");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM B3 on A.YBCode=B3.YBCode and B3.HH=B0.MaterielGuid ");
				stringBuilder.AppendLine("Inner join YBMedGDS_ICBaseInfo C On A.SubBH=C.SubBH and A.BillNo=C.BillNo and A.BillType=C.BillType");
				stringBuilder.AppendLine("Inner Join YBMedGDS_Exp D On A.SubBH=D.SubBH and A.BillNo=D.BillNo and A.BillType=D.BillType ");
				stringBuilder.AppendLine("Inner Join YBMedGDS_RXDLoadMX Mx on Mx.HI_RXNO = C.RXNo");
				stringBuilder.AppendLine("Where A.SubBH='[门店编号]' and A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("Order By B0.DetailNo");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet3 = objAccesser.GetDataSet(text2);
			dataSet3.Tables[0].TableName = "子表";
			dataSet.Tables.Add(dataSet2.Tables[0].Copy());
			dataSet.Tables.Add(dataSet3.Tables[0].Copy());
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 撤销处方核销_7207更新(string 医保处方编号)
	{
		string text = "撤销处方核销_72074更新";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-撤销处方核销_72074更新";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("update  YBMedGDS_RXDLoad set IsReturn='1'");
			stringBuilder.AppendLine("where HI_RXNO='[医保处方编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[医保处方编号]", 医保处方编号);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(text2);
			if (!ExecMsql(text, arrayList))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool ReadCard_Save(Dictionary<string, string> ParaList, DataSet DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string RetDataSQL = "";
		string text = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[定点编号]", objSystemProfile.AppOrgID);
		string text2 = "";
		string text3 = "";
		foreach (KeyValuePair<string, string> Para in ParaList)
		{
			text2 = "[" + Para.Key.Replace(":", "") + "]";
			text3 = Para.Value;
			if (MDataKey.ContainsKey(text2))
			{
				MDataKey[text2] = text3;
			}
			else
			{
				MDataKey.Add(text2, text3);
			}
		}
		DataRow dataRow = DataSource.Tables["基本信息"].Rows[0];
		string text4 = "人员编号,证件号码,人员姓名";
		string[] array = text4.Split(new char[1] { ',' });
		string[] array2 = array;
		foreach (string text5 in array2)
		{
			text2 = "[" + text5 + "]";
			text3 = dataRow[text5].ToString();
			if (MDataKey.ContainsKey(text2))
			{
				MDataKey[text2] = text3;
			}
			else
			{
				MDataKey.Add(text2, text3);
			}
		}
		text = "YBRomens广东省医保-读卡1101基本信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_DKICBaseInfo ");
		stringBuilder.AppendLine("Where JKPOSGUID='[接口内码]'");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text = "YBRomens广东省医保-读卡1101参保信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_DKICInsureInfo ");
		stringBuilder.AppendLine("Where JKPOSGUID='[接口内码]'");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text = "YBRomens广东省医保-读卡1101身份信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_DKICIdentiInfo ");
		stringBuilder.AppendLine("Where JKPOSGUID='[接口内码]'");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		if (!ExecMsql("YBRomens广东省医保-读卡1101删除", arrayList))
		{
			return false;
		}
		arrayList.Clear();
		string text6 = "";
		text = "YBRomens广东省医保-读卡1101基本信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_DKICBaseInfo ");
		stringBuilder.AppendLine("(JKPOSGUID,SUBBH,MDTRT_CERT_TYPE,MDTRT_CERT_NO,CARD_SN,PSN_NO,PSN_CERT_TYPE,CERTNO,");
		stringBuilder.AppendLine("PSN_NAME,GEND,NATY,BRDY,AGE,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[接口内码]','[门店编号]','[就诊凭证类型]','[就诊凭证编号]','[卡识别码]','[人员编号]','[人员证件类型]','[证件号码]',");
		stringBuilder.AppendLine("'[人员姓名]','[性别]','[民族]','[出生日期]','[年龄]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in DataSource.Tables["基本信息"].Rows)
		{
			text6 = RetDataSQL;
			text6 = AccesserHelperUtils.ReplaceColumnNameSQL(text6, row);
			arrayList.Add(text6);
		}
		text = "YBRomens广东省医保-读卡1101参保信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_DKICInsureInfo ");
		stringBuilder.AppendLine("(JKPOSGUID,SUBBH,PSN_NO,CERTNO,PSN_NAME,BALC,INSUTYPE,PSN_TYPE,");
		stringBuilder.AppendLine("PSN_INSU_STAS,PSN_INSU_DATE,PAUS_INSU_DATE,CVLSERV_FLAG,INSUPLC_ADMDVS,EMP_NAME,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[接口内码]','[门店编号]','[人员编号]','[证件号码]','[人员姓名]','[余额]','[险种类型]','[人员类别]',");
		stringBuilder.AppendLine("'[人员参保状态]','[个人参保日期]','[暂停参保日期]','[公务员标志]','[参保地医保区划]','[单位名称]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		foreach (DataRow row2 in DataSource.Tables["参保信息"].Rows)
		{
			text6 = RetDataSQL;
			text6 = AccesserHelperUtils.ReplaceColumnNameSQL(text6, row2);
			Replace_MDataKey(ref text6);
			arrayList.Add(text6);
		}
		if (DataSource.Tables.Contains("身份信息"))
		{
			text = "YBRomens广东省医保-读卡1101身份信息新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert Into YBMedGDS_DKICIdentiInfo ");
			stringBuilder.AppendLine("(JKPOSGUID,SUBBH,PSN_NO,CERTNO,PSN_NAME,PSN_IDET_TYPE,PSN_TYPE_LV,MEMO,");
			stringBuilder.AppendLine("BEGNTIME,ENDTIME,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[接口内码]','[门店编号]','[人员编号]','[证件号码]','[人员姓名]','[人员身份类别]','[人员类别等级]','[备注]',");
			stringBuilder.AppendLine("'[开始时间]','[结束时间]','[消息号ID]','[业务周期号]')");
			GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			foreach (DataRow row3 in DataSource.Tables["身份信息"].Rows)
			{
				text6 = RetDataSQL;
				text6 = AccesserHelperUtils.ReplaceColumnNameSQL(text6, row3);
				arrayList.Add(text6);
			}
		}
		if (!ExecMsql("YBRomens广东省医保-读卡1101新增", arrayList))
		{
			return false;
		}
		return true;
	}

	public bool CardInfoSave(string JKPOSGuid, string BillNo, string BillType, string RecCode, string MedType, Dictionary<string, string> AddList, string 医保处方编号)
	{
		string text = "读卡信息保存【接口内码:" + JKPOSGuid + ",单据编号：" + BillNo + ",单据类型：" + BillType + ",就诊流水号：" + RecCode + ",就诊类型：" + MedType + "】";
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		foreach (KeyValuePair<string, string> Add in AddList)
		{
			MDataKey.Add("[" + Add.Key.Replace("[", "").Replace("]", "") + "]", Add.Value);
		}
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("JKPOSGuid", JKPOSGuid);
			dictionary.Add("SubBH", objLogInfo.OrgCode);
			dictionary.Add("BillNo", BillNo);
			dictionary.Add("BillType", BillType);
			if (!objAccesser.ExecListProcNo(text, "YBMEDGDSSZCardInfoSave", dictionary))
			{
				ErrorMsg = text + objAccesser.ErrorMsg;
				LogHelper.WriteLog(text, ErrorMsg);
				return false;
			}
			stringBuilder.Clear();
			arrayList.Clear();
			text = "YBRomens广东省医保-读卡附加信息更新-CS";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMedGDS_ICBaseInfo set diag_type='[诊断类别]',diag_code='[诊断代码]',diag_name='[诊断名称]',dise_codg='[病种编码]',dise_name='[病种名称]',AuthorRXNo='[授权医保处方号]',RXNo='[医保处方号]',PhoneNo ='[顾客联系电话]',insutype='[险种类型]',insuplc_admdvs='[参保地医保区划]',mdtrtarea_admvs='[就医地医保区划]',CBDCODE='[参保地医保区划]',JYDCODE='[就医地医保区划]',RXAuditCode='[医师代码]'");
			stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'");
			GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			RetDataSQL = RetDataSQL.Replace("[医保处方编号]", 医保处方编号);
			arrayList.Add(RetDataSQL);
			text += " 附加信息更新";
			if (!ExecMsql(text, arrayList))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public override void RecCodeRule(string AppValue, int MaxPlaceValue, int RecNo, ref string NewRecNo)
	{
		NewRecNo = DateTime.Now.ToString("yyyyMMddHHmmss") + RecNo.ToString().PadLeft(MaxPlaceValue.ToString().Length, '0');
	}

	public override bool SaveSaleMX(string BillNo, string RecCode, string ZBDeleteType, string ZBInsertType, string MainDelete, string MainInsert, string MXDeleteType, string MXInsertType, string DetailDelete, string DetailInsert)
	{
		return base.SaveSaleMX(BillNo, RecCode, ZBDeleteType, ZBInsertType, MainDelete, MainInsert, MXDeleteType, MXInsertType, DetailDelete, DetailInsert);
	}

	public bool GetRecCode(string BillNo, ref string NewRecCode)
	{
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", objLogInfo.OrgCode);
			dictionary.Add("BillGuid", BillNo);
			if (!objAccesser.ExecListProcNo("生成医保销售流水号", "YBMEDGDSSZCREATEBILLNO", dictionary))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				return false;
			}
			string text = "select RecCode from YBMedComBalance Where BillNo='" + BillNo + "' and SubBH='" + objLogInfo.OrgCode + "' ";
			DataSet dataSet = new DataSet();
			objAccesser.GetDataBySQL("获取生成医保销售流水号", new Hashtable(), text, ref dataSet);
			if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "生成医保销售流水号 失败!";
				return false;
			}
			if (dataSet.Tables[0].Rows[0]["RecCode"].ToString() == "")
			{
				ErrorMsg = "生成医保销售流水号 为空 失败!";
				return false;
			}
			NewRecCode = dataSet.Tables[0].Rows[0]["RecCode"].ToString();
			dictionary = new Dictionary<string, string>();
			dictionary.Add("SubBH", objLogInfo.OrgCode);
			dictionary.Add("BILLNO", BillNo);
			dictionary.Add("BILLTYPE", "5");
			if (!objAccesser.ExecListProcNo("生成医保POSSELLOUT及POSSELLOUTDETAL", "YBMED_SETTLEMX", dictionary))
			{
				ErrorMsg = objAccesser.ErrorMsg;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "生成医保销售流水号 异常：" + ex.Message;
			return false;
		}
	}

	public bool GetSellOutDetail(string BillNo)
	{
		string text = "销售记录-【" + BillNo + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-医保销售明细-追溯码";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.FEEDETL_SN AS 费用明细流水号,0 AS 外购处方标志,FORMAT(A.BillDate, 'yyyy-MM-dd HH:mm:ss') AS 费用发生时间,");
				stringBuilder.AppendLine("C.C_YBBH AS 医疗目录编码,E.PM AS 医疗目录名称,E.HH AS 医药机构目录编码,B.AMOUNTTAX_FT AS 明细项目费用总额,case when isnull(c1.LocalRXNO,' ')<>' ' and isnull(c1.LocalRXNO,' ')<>'[定点医疗机构处方编号]'  then  c1.LocalRXNO else 'OTC' end   处方号,");
				stringBuilder.AppendLine("C.ITEMTYPE AS 目录类别,B.CNT AS 数量,B.PRIC AS 单价,B.SN AS 追溯码节点信息,B.TRDN_FLAG AS 拆零标志,");
				stringBuilder.AppendLine("MINPACUNT_DRUG_TRAC_CNT AS 结算应上传追溯码数量,'' AS 单次剂量描述,'' AS 使用频次描述,'0' AS 周期天数,'' AS 用药途径描述,'' AS 开单医生编码,'' AS 开单医师姓名,'' AS 中药使用方式,'1' 医院审批标志,E.PDW AS 药品单位,E.GG AS 规格");
				stringBuilder.AppendLine("FROM YBMed_POSSellOut A  ");
				stringBuilder.AppendLine("INNER JOIN YBMed_POSSellOutDetail_JS B ON A.GUID=B.SELLOUTGUID");
				stringBuilder.AppendLine("INNER JOIN YBMedComSubSPXM C ON B.MATERIELGUID=C.HH AND C.YBCode='YBKGDSSZ'  ");
				stringBuilder.AppendLine("INNER JOIN OPERATORS D ON A.OPERATORGUID=D.GUID");
				stringBuilder.AppendLine("INNER JOIN YW_KCK E ON B.MATERIELGUID=E.HH");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=A.BRANCHGUID and c1.BILLNo=A.BILLNO and c1.BILLTYPE=A.BILLTYPE");
				stringBuilder.AppendLine("WHERE A.BILLNO='[单据编号]' AND A.BRANCHGUID='[门店编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.FEEDETL_SN AS 费用明细流水号,0 AS 外购处方标志,to_char(A.BillDate,'yyyy-MM-dd hh24:mi:ss') 费用发生时间,");
				stringBuilder.AppendLine("C.C_YBBH AS 医疗目录编码,E.PM AS 医疗目录名称,E.HH AS 医药机构目录编码,B.AMOUNTTAX_FT AS 明细项目费用总额,case when NVL(c1.LocalRXNO,' ')<>' ' and NVL(c1.LocalRXNO,' ')<>'[定点医疗机构处方编号]'  then  c1.LocalRXNO else 'OTC' end   处方号,");
				stringBuilder.AppendLine("C.ITEMTYPE AS 目录类别,B.CNT AS 数量,B.PRIC AS 单价,B.SN AS 追溯码节点信息,B.TRDN_FLAG AS 拆零标志,");
				stringBuilder.AppendLine("MINPACUNT_DRUG_TRAC_CNT AS 结算应上传追溯码数量,'' AS 单次剂量描述,'' AS 使用频次描述,'0' AS 周期天数,'' AS 用药途径描述,'' AS 开单医生编码,'' AS 开单医师姓名,'' AS 中药使用方式,'1' 医院审批标志,E.PDW AS 药品单位,E.GG AS 规格");
				stringBuilder.AppendLine("FROM YBMed_POSSellOut A  ");
				stringBuilder.AppendLine("INNER JOIN YBMed_POSSellOutDetail_JS B ON A.GUID=B.SELLOUTGUID");
				stringBuilder.AppendLine("INNER JOIN YBMedComSubSPXM C ON B.MATERIELGUID=C.HH AND C.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("INNER JOIN OPERATORS D ON A.OPERATORGUID=D.GUID");
				stringBuilder.AppendLine("INNER JOIN YW_KCK E ON B.MATERIELGUID=E.HH");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=A.BRANCHGUID and c1.BILLNo=A.BILLNO and c1.BILLTYPE=A.BILLTYPE");
				stringBuilder.AppendLine("WHERE A.BILLNO='[单据编号]' AND A.BRANCHGUID='[门店编号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取医保销售记录为NULL";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "医保目录未上传备案";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool RX_GetSellOutDetail(string BillNo)
	{
		string text = "销售记录-【" + BillNo + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-医保销售明细_处方_追溯码";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.FEEDETL_SN AS 费用明细流水号,0 AS 外购处方标志,FORMAT(A.BillDate, 'yyyy-MM-dd HH:mm:ss') AS 费用发生时间,");
				stringBuilder.AppendLine("C.C_YBBH AS 医疗目录编码,E.PM AS 医疗目录名称,E.HH AS 医药机构目录编码,B.AMOUNTTAX_FT AS 明细项目费用总额,case when isnull(c1.LocalRXNO,' ')<>' ' and isnull(c1.LocalRXNO,' ')<>'[定点医疗机构处方编号]'  then  c1.LocalRXNO else 'OTC' end   处方号,");
				stringBuilder.AppendLine("C.ITEMDETAILTYPE AS 目录类别,B.CNT AS 数量,B.PRIC AS 单价,B.SN AS 追溯码节点信息,B.TRDN_FLAG AS 拆零标志,");
				stringBuilder.AppendLine("MINPACUNT_DRUG_TRAC_CNT AS 结算应上传追溯码数量,'' AS 单次剂量描述,'' AS 使用频次描述,'0' AS 周期天数,'' AS 用药途径描述,'' AS 开单医生编码,'' AS 开单医师姓名,'' AS 中药使用方式,'1' 医院审批标志,E.PDW AS 药品单位");
				stringBuilder.AppendLine("FROM YBMed_POSSellOut A  ");
				stringBuilder.AppendLine("INNER JOIN YBMed_POSSellOutDetail_JS B ON A.GUID=B.SELLOUTGUID");
				stringBuilder.AppendLine("INNER JOIN YBMedComSubSPXM C ON B.MATERIELGUID=C.HH AND C.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("INNER JOIN OPERATORS D ON A.OPERATORGUID=D.GUID");
				stringBuilder.AppendLine("INNER JOIN YW_KCK E ON B.MATERIELGUID=E.HH");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=A.BRANCHGUID and c1.BILLNo=A.BILLNO and c1.BILLTYPE=A.BILLTYPE");
				stringBuilder.AppendLine("WHERE A.BILLNO='[单据编号]' AND A.BRANCHGUID='[门店编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT B.FEEDETL_SN AS 费用明细流水号,0 AS 外购处方标志,to_char(A.BillDate,'yyyy-MM-dd hh24:mi:ss') 费用发生时间,");
				stringBuilder.AppendLine("C.C_YBBH AS 医疗目录编码,E.PM AS 医疗目录名称,E.HH AS 医药机构目录编码,B.AMOUNTTAX_FT AS 明细项目费用总额,case when NVL(c1.LocalRXNO,' ')<>' ' and NVL(c1.LocalRXNO,' ')<>'[定点医疗机构处方编号]'  then  c1.LocalRXNO else 'OTC' end   处方号,");
				stringBuilder.AppendLine("C.ITEMDETAILTYPE AS 目录类别,B.CNT AS 数量,B.PRIC AS 单价,B.SN AS 追溯码节点信息,B.TRDN_FLAG AS 拆零标志,");
				stringBuilder.AppendLine("MINPACUNT_DRUG_TRAC_CNT AS 结算应上传追溯码数量,'' AS 单次剂量描述,'' AS 使用频次描述,'0' AS 周期天数,'' AS 用药途径描述,'' AS 开单医生编码,'' AS 开单医师姓名,'' AS 中药使用方式");
				stringBuilder.AppendLine("FROM YBMed_POSSellOut A  ");
				stringBuilder.AppendLine("INNER JOIN YBMed_POSSellOutDetail_JS B ON A.GUID=B.SELLOUTGUID");
				stringBuilder.AppendLine("INNER JOIN YBMedComSubSPXM C ON B.MATERIELGUID=C.HH AND C.YBCode='YBKGDSSZ'");
				stringBuilder.AppendLine("INNER JOIN OPERATORS D ON A.OPERATORGUID=D.GUID");
				stringBuilder.AppendLine("INNER JOIN YW_KCK E ON B.MATERIELGUID=E.HH");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=A.BRANCHGUID and c1.BILLNo=A.BILLNO and c1.BILLTYPE=A.BILLTYPE");
				stringBuilder.AppendLine("WHERE A.BILLNO='[单据编号]' AND A.BRANCHGUID='[门店编号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取医保销售记录为NULL";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "医保目录未上传备案";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool PreJSSave(string BillNo, string BillType, string RecCode, string BillCode, string CardType, DataSet JSData)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[门诊住院号]", RecCode);
		MDataKey.Add("[结算号]", BillCode);
		MDataKey.Add("[医疗类别]", CardType);
		text2 = "YBRomens广东省医保-预结算结算信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_PreExp  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-预结算基金分项删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_PreExpFund  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-预结算明细信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_PreExpMX  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-预结算结算信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("Insert Into YBMedGDS_PreExp ");
			stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("CLR_OPTINS,CLR_WAY,CLR_TYPE,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[结算ID]','[就诊ID]','[人员编号]','[人员姓名]','[人员证件类型]',");
			stringBuilder.AppendLine("'[证件号码]','[性别]','[民族]','[出生日期]','[年龄]','[险种类型]','[人员类别]','[公务员标志]',");
			stringBuilder.AppendLine("'[结算时间]','[就诊凭证类型]','[医疗类别]','[医疗费总额]',isnull(replace('[全自费金额]', ' ', null), 0),'[超限价自费费用]','[先行自付金额]','[符合政策范围金额]',");
			stringBuilder.AppendLine("'[实际支付起付线]','[基本医疗保险统筹基金支出]','[基本医疗保险统筹基金支付比例]','[公务员医疗补助资金支出]','[企业补充医疗保险基金支出]','[居民大病保险资金支出]','[职工大额医疗费用补助基金支出]','[医疗救助基金支出]',");
			stringBuilder.AppendLine("'[其他支出]','[基金支付总额]',isnull(replace('[个人负担总金额]', ' ', null), 0),'[个人账户支出]',isnull(replace('[个人现金支出]', ' ', null), 0),'[余额]','[个人账户共济支付金额]','[医药机构结算ID]',");
			stringBuilder.AppendLine("'[清算经办机构]','[清算方式]','[清算类别]','[消息号ID]','[业务周期号]')");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("Insert Into YBMedGDS_PreExp ");
			stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("CLR_OPTINS,CLR_WAY,CLR_TYPE,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[结算ID]','[就诊ID]','[人员编号]','[人员姓名]','[人员证件类型]',");
			stringBuilder.AppendLine("'[证件号码]','[性别]','[民族]','[出生日期]','[年龄]','[险种类型]','[人员类别]','[公务员标志]',");
			stringBuilder.AppendLine("'[结算时间]','[就诊凭证类型]','[医疗类别]','[医疗费总额]',nvl(replace('[全自费金额]', ' ', null), 0),'[超限价自费费用]','[先行自付金额]','[符合政策范围金额]',");
			stringBuilder.AppendLine("'[实际支付起付线]','[基本医疗保险统筹基金支出]','[基本医疗保险统筹基金支付比例]','[公务员医疗补助资金支出]','[企业补充医疗保险基金支出]','[居民大病保险资金支出]','[职工大额医疗费用补助基金支出]','[医疗救助基金支出]',");
			stringBuilder.AppendLine("'[其他支出]','[基金支付总额]',nvl(replace('[个人负担总金额]', ' ', null), 0),'[个人账户支出]',nvl(replace('[个人现金支出]', ' ', null), 0),'[余额]','[个人账户共济支付金额]','[医药机构结算ID]',");
			stringBuilder.AppendLine("'[清算经办机构]','[清算方式]','[清算类别]','[消息号ID]','[业务周期号]')");
		}
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in JSData.Tables["结算信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-预结算基金分项新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_PreExpFund ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,FUND_PAY_TYPE,INSCP_SCP_AMT,CRT_PAYB_LMT_AMT,FUND_PAYAMT,FUND_PAY_TYPE_NAME,");
		stringBuilder.AppendLine("SETL_PROC_INFO,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[基金支付类型]','[符合政策范围金额]','[本次可支付限额金额]','[基金支付金额]','[基金支付类型名称]',");
		stringBuilder.AppendLine("'[结算过程信息]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row2 in JSData.Tables["基金分项"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-预结算明细信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_PreExpMX ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,FEEDETL_SN,DET_ITEM_FEE_SUMAMT,CNT,PRIC,PRIC_UPLMT_AMT,");
		stringBuilder.AppendLine("SELFPAY_PROP,FULAMT_OWNPAY_AMT,OVERLMT_AMT,PRESELFPAY_AMT,INSCP_SCP_AMT,CHRGITM_LV,MED_CHRGITM_TYPE,BAS_MEDN_FLAG,");
		stringBuilder.AppendLine("HI_NEGO_DRUG_FLAG,CHLD_MEDC_FLAG,LIST_SP_ITEM_FLAG,DRT_REIM_FLAG,MEMO,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[费用明细流水号]','[明细项目费用总额]','[数量]','[单价]','[定价上限金额]',");
		stringBuilder.AppendLine("'[自付比例]','[全自费金额]','[超限价金额]','[先行自付金额]','[符合政策范围金额]','[收费项目等级]','[医疗收费项目类别]','[基本药物标志]',");
		stringBuilder.AppendLine("'[医保谈判药品标志]','[儿童用药标志]','[目录特项标志]','[直报标志]','[备注]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row3 in JSData.Tables["明细信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row3);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-预结算信息删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool JSSave(string BillNo, string BillType, string RecCode, string BillCode, string CardType, DataSet JSData)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[门诊住院号]", RecCode);
		MDataKey.Add("[结算号]", BillCode);
		MDataKey.Add("[医疗类别]", CardType);
		text2 = "YBRomens广东省医保-结算结算信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_Exp  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算基金分项删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_ExpFund  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算明细信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_ExpMX  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算结算信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("Insert Into YBMedGDS_Exp ");
			stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("CLR_OPTINS,CLR_WAY,CLR_TYPE,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[结算ID]','[就诊ID]','[人员编号]','[人员姓名]','[人员证件类型]',");
			stringBuilder.AppendLine("'[证件号码]','[性别]','[民族]','[出生日期]','[年龄]','[险种类型]','[人员类别]','[公务员标志]',");
			stringBuilder.AppendLine("'[结算时间]','[就诊凭证类型]','[医疗类别]','[医疗费总额]',isnull(replace('[全自费金额]', ' ', null), 0),'[超限价自费费用]','[先行自付金额]','[符合政策范围金额]',");
			stringBuilder.AppendLine("'[实际支付起付线]','[基本医疗保险统筹基金支出]','[基本医疗保险统筹基金支付比例]','[公务员医疗补助资金支出]','[企业补充医疗保险基金支出]','[居民大病保险资金支出]','[职工大额医疗费用补助基金支出]','[医疗救助基金支出]',");
			stringBuilder.AppendLine("'[其他支出]','[基金支付总额]',isnull(replace('[个人负担总金额]', ' ', null), 0),'[个人账户支出]',isnull(replace('[个人现金支出]', ' ', null), 0),'[余额]','[个人账户共济支付金额]','[医药机构结算ID]',");
			stringBuilder.AppendLine("'[清算经办机构]','[清算方式]','[清算类别]','[消息号ID]','[业务周期号]')");
		}
		else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
			stringBuilder.AppendLine("Insert Into YBMedGDS_Exp ");
			stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,");
			stringBuilder.AppendLine("CERTNO,GEND,NATY,BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,");
			stringBuilder.AppendLine("SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,");
			stringBuilder.AppendLine("ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,");
			stringBuilder.AppendLine("OTH_PAY,FUND_PAY_SUMAMT,PSN_PART_AMT,ACCT_PAY,PSN_CASH_PAY,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,");
			stringBuilder.AppendLine("CLR_OPTINS,CLR_WAY,CLR_TYPE,MsgID,FYearPeriod)");
			stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[结算ID]','[就诊ID]','[人员编号]','[人员姓名]','[人员证件类型]',");
			stringBuilder.AppendLine("'[证件号码]','[性别]','[民族]','[出生日期]','[年龄]','[险种类型]','[人员类别]','[公务员标志]',");
			stringBuilder.AppendLine("'[结算时间]','[就诊凭证类型]','[医疗类别]','[医疗费总额]',nvl(replace('[全自费金额]', ' ', null), 0),'[超限价自费费用]','[先行自付金额]','[符合政策范围金额]',");
			stringBuilder.AppendLine("'[实际支付起付线]','[基本医疗保险统筹基金支出]','[基本医疗保险统筹基金支付比例]','[公务员医疗补助资金支出]','[企业补充医疗保险基金支出]','[居民大病保险资金支出]','[职工大额医疗费用补助基金支出]','[医疗救助基金支出]',");
			stringBuilder.AppendLine("'[其他支出]','[基金支付总额]',nvl(replace('[个人负担总金额]', ' ', null), 0),'[个人账户支出]',nvl(replace('[个人现金支出]', ' ', null), 0),'[余额]','[个人账户共济支付金额]','[医药机构结算ID]',");
			stringBuilder.AppendLine("'[清算经办机构]','[清算方式]','[清算类别]','[消息号ID]','[业务周期号]')");
		}
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in JSData.Tables["结算信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算基金分项新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_ExpFund ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,FUND_PAY_TYPE,INSCP_SCP_AMT,CRT_PAYB_LMT_AMT,FUND_PAYAMT,FUND_PAY_TYPE_NAME,");
		stringBuilder.AppendLine("SETL_PROC_INFO,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[基金支付类型]','[符合政策范围金额]','[本次可支付限额金额]','[基金支付金额]','[基金支付类型名称]',");
		stringBuilder.AppendLine("'[结算过程信息]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row2 in JSData.Tables["基金分项"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算明细信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_ExpMX ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,FEEDETL_SN,DET_ITEM_FEE_SUMAMT,CNT,PRIC,PRIC_UPLMT_AMT,");
		stringBuilder.AppendLine("SELFPAY_PROP,FULAMT_OWNPAY_AMT,OVERLMT_AMT,PRESELFPAY_AMT,INSCP_SCP_AMT,CHRGITM_LV,MED_CHRGITM_TYPE,BAS_MEDN_FLAG,");
		stringBuilder.AppendLine("HI_NEGO_DRUG_FLAG,CHLD_MEDC_FLAG,LIST_SP_ITEM_FLAG,DRT_REIM_FLAG,MEMO,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[费用明细流水号]','[明细项目费用总额]','[数量]','[单价]','[定价上限金额]',");
		stringBuilder.AppendLine("'[自付比例]','[全自费金额]','[超限价金额]','[先行自付金额]','[符合政策范围金额]','[收费项目等级]','[医疗收费项目类别]','[基本药物标志]',");
		stringBuilder.AppendLine("'[医保谈判药品标志]','[儿童用药标志]','[目录特项标志]','[直报标志]','[备注]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row3 in JSData.Tables["明细信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row3);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算信息删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool UnJSSave(string BillNo, string BillType, string RecCode, string BillCode, string CardType, DataSet JSData)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[门诊住院号]", RecCode);
		MDataKey.Add("[结算号]", BillCode);
		MDataKey.Add("[医疗类别]", CardType);
		text2 = "YBRomens广东省医保-结算撤销结算信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_UnExp  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算撤销基金分项删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_UnExpFund  ");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='[单据类型]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算撤销结算信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_UnExp ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,MDTRT_ID,SETL_ID,CLR_OPTINS,MEDFEE_SUMAMT,SETL_TIME,");
		stringBuilder.AppendLine("FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,CVLSERV_PAY,");
		stringBuilder.AppendLine("HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,OTH_PAY,FUND_PAY_SUMAMT,PSN_PAY,ACCT_PAY,");
		stringBuilder.AppendLine("CASH_PAYAMT,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[就诊ID]','[结算ID]','[清算经办机构]','[医疗费总额]','[结算时间]',");
		stringBuilder.AppendLine("'[全自费金额]','[超限价自费费用]','[先行自付金额]','[符合政策范围金额]','[实际支付起付线]','[基本医疗保险统筹基金支出]','[基本医疗保险统筹基金支付比例]','[公务员医疗补助资金支出]',");
		stringBuilder.AppendLine("'[企业补充医疗保险基金支出]','[居民大病保险资金支出]','[职工大额医疗费用补助基金支出]','[医疗救助基金支出]','[其他支出]','[基金支付总额]','[个人支付金额]','[个人账户支出]',");
		stringBuilder.AppendLine("'[现金支付金额]','[余额]','[个人账户共济支付金额]','[医药机构结算ID]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in JSData.Tables["结算信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算撤销基金分项新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_UnExpFund ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,BILLTYPE,FUND_PAY_TYPE,INSCP_SCP_AMT,CRT_PAYB_LMT_AMT,FUND_PAYAMT,FUND_PAY_TYPE_NAME,");
		stringBuilder.AppendLine("SETL_PROC_INFO,MsgID,FYearPeriod)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[基金支付类型]','[符合政策范围金额]','[本次可支付限额金额]','[基金支付金额]','[基金支付类型名称]',");
		stringBuilder.AppendLine("'[结算过程信息]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row2 in JSData.Tables["基金分项"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算撤销删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 惠医保结算信息保存(string BillNo, string DataType, DataTable HYBDt)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[结算类别]", DataType);
		text2 = "YBRomens广东省医保-惠医保结算信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMED_HYB_FUND ");
		stringBuilder.AppendLine("Where SUBBH='[门店编号]' and BILLNO='[流水号]' and DATATYPE='[结算类别]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-惠医保结算信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMED_HYB_FUND ");
		stringBuilder.AppendLine("(BILLNO,SUBBH,BEGNDATE,ENDDATE,DATATYPE,PSN_AMT_CUM_ONE,PSN_AMT_ONE,REIM_PAY_CUM_ONE,");
		stringBuilder.AppendLine("REIM_PAY_ONE,PSN_AMT_CUM_TWO,PSN_AMT_TWO,REIM_PAY_CUM_TWO,REIM_PAY_TWO,PSN_AMT_CUM_THREE,PSN_AMT_THREE,REIM_PAY_CUM_THREE,");
		stringBuilder.AppendLine("REIM_PAY_THREE,PSN_AMT_CUM_FOUR,PSN_AMT_FOUR,REIM_PAY_CUM_FOUR,REIM_PAY_FOUR,PSN_AMT_CUM_FIVE,PSN_AMT_FIVE,REIM_PAY_CUM_FIVE,");
		stringBuilder.AppendLine("REIM_PAY_FIVE,HMB_INSU_FLAG)");
		stringBuilder.AppendLine("Values ('[流水号]','[门店编号]','[开始日期]','[结束日期]','[结算类别]','[本年度个人负担费用累计]','[本次个人负担费用]','[本年度累计报销费用]',");
		stringBuilder.AppendLine("'[本次报销]','[本年度个人负担费用累计]','[本次个人负担费用]','[本年度累计报销费用]','[本次报销]','[本年度个人负担费用累计]','[本次个人负担费用]','[本年度累计报销费用]',");
		stringBuilder.AppendLine("'[本次报销]','[本年度个人负担费用累计]','[本次个人负担费用]','[本年度累计报销费用]','[本次报销]','[本年度个人负担费用累计]','[本次个人负担费用]','[本年度累计报销费用]',");
		stringBuilder.AppendLine("'[本次报销]','[本次报销总计]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in HYBDt.Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-惠医保删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool GetExpData(string BillNo)
	{
		string text = "销售结算记录-【" + BillNo + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-医保结算信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select  SUBBH AS 门店编号,BILLNO AS 单据编号,BILLTYPE AS 单据类型,SETL_ID AS 结算ID,MDTRT_ID AS 就诊ID,PSN_NO AS 人员编号,PSN_NAME AS 人员姓名");
			stringBuilder.AppendLine(",PSN_CERT_TYPE AS 人员证件类型,CERTNO AS 证件号码,GEND AS 性别,NATY AS 民族,BRDY AS 出生日期,AGE AS 年龄,INSUTYPE AS 险种类型,PSN_TYPE AS 人员类别");
			stringBuilder.AppendLine(",CVLSERV_FLAG AS 公务员标志,SETL_TIME AS 结算时间,MDTRT_CERT_TYPE AS 就诊凭证类型,MED_TYPE AS 医疗类别,MEDFEE_SUMAMT AS 医疗费总额,FULAMT_OWNPAY_AMT AS 全自费金额,OVERLMT_SELFPAY AS 超限价自费费用,PRESELFPAY_AMT AS 先行自付金额");
			stringBuilder.AppendLine(",INSCP_SCP_AMT AS 符合政策范围金额,ACT_PAY_DEDC AS 实际支付起付线,HIFP_PAY AS 基本医疗保险统筹基金支出,POOL_PROP_SELFPAY AS 基本医疗保险统筹基金支付比例,CVLSERV_PAY AS 公务员医疗补助资金支出,HIFES_PAY AS 企业补充医疗保险基金支出,HIFMI_PAY AS 居民大病保险资金支出,HIFOB_PAY AS 职工大额医疗费用补助基金支出");
			stringBuilder.AppendLine(",MAF_PAY AS 医疗救助基金支出,OTH_PAY AS 其他支出,FUND_PAY_SUMAMT AS 基金支付总额,PSN_PART_AMT AS 个人负担总金额,ACCT_PAY AS 个人账户支出,PSN_CASH_PAY AS 个人现金支出,BALC AS 余额,ACCT_MULAID_PAY AS 个人账户共济支付金额");
			stringBuilder.AppendLine(",MEDINS_SETL_ID AS 医药机构结算ID,CLR_OPTINS AS 清算经办机构,CLR_WAY AS 清算方式,CLR_TYPE AS 清算类别");
			stringBuilder.AppendLine("From YBMedGDS_Exp");
			stringBuilder.AppendLine("Where  SubBH='[门店编号]' and BillNo='[单据编号]' and BillType='5'");
			stringBuilder.AppendLine("Order by SUBBH,BILLNO,BILLTYPE");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取医保结算记录为NULL";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "获取医保结算记录为0";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 诊断信息查询(string 就诊ID, DataSet DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[就诊ID]", 就诊ID);
		text2 = "YBRomens广东省医保-结算诊断信息删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_JSZDXX  ");
		stringBuilder.AppendLine("Where MDTRT_ID='[就诊ID]'  ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算诊断信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_JSZDXX ");
		stringBuilder.AppendLine("(DIAG_INFO_ID,MDTRT_ID,PSN_NO,INOUT_DIAG_TYPE,DIAG_TYPE,MAINDIAG_FLAG,DIAG_SRT_NO,DIAG_CODE,");
		stringBuilder.AppendLine("DIAG_NAME,ADM_COND,DIAG_DEPT,DISE_DOR_NO,DISE_DOR_NAME,DIAG_TIME,OPTER_ID,OPTER_NAME,");
		stringBuilder.AppendLine("OPT_TIME,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[诊断信息ID]','[就诊ID]','[人员编号]','[出入院诊断类别]','[诊断类别]','[主诊断标志]','[诊断排序号]','[诊断代码]',");
		stringBuilder.AppendLine("'[诊断名称]','[入院病情]','[诊断科室]','[诊断医生编码]','[诊断医生姓名]','[诊断时间]','[经办人ID]','[经办人姓名]',");
		stringBuilder.AppendLine("'[经办时间]','[消息ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in DataSource.Tables["结算诊断信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算诊断信息删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 结算信息查询(DataSet DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		DataRow dataRow = DataSource.Tables["结算信息"].Rows[0];
		MDataKey.Add("[结算ID]", dataRow["结算ID"].ToString());
		MDataKey.Add("[就诊ID]", dataRow["就诊ID"].ToString());
		text2 = "YBRomens广东省医保-结算信息查询主数据删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_JSMainInfo ");
		stringBuilder.AppendLine("Where SETL_ID='[结算ID]'  and MDTRT_ID='[就诊ID]' ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算信息查询基金分项删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_JSFundItem  ");
		stringBuilder.AppendLine("Where SETL_ID='[结算ID]' and MDTRT_ID='[就诊ID]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-结算信息查询主数据新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_JSMainInfo ");
		stringBuilder.AppendLine("(SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,CERTNO,GEND,NATY,");
		stringBuilder.AppendLine("BRDY,AGE,INSUTYPE,PSN_TYPE,CVLSERV_FLAG,FLXEMPE_FLAG,NWB_FLAG,INSU_OPTINS,");
		stringBuilder.AppendLine("EMP_NAME,PAY_LOC,FIXMEDINS_CODE,FIXMEDINS_NAME,HOSP_LV,FIXMEDINS_POOLAREA,LMTPRIC_HOSP_LV,DEDC_HOSP_LV,");
		stringBuilder.AppendLine("BEGNDATE,ENDDATE,SETL_TIME,MDTRT_CERT_TYPE,MED_TYPE,CLR_TYPE,CLR_WAY,CLR_OPTINS,");
		stringBuilder.AppendLine("MEDFEE_SUMAMT,FULAMT_OWNPAY_AMT,OVERLMT_SELFPAY,PRESELFPAY_AMT,INSCP_SCP_AMT,ACT_PAY_DEDC,HIFP_PAY,POOL_PROP_SELFPAY,");
		stringBuilder.AppendLine("CVLSERV_PAY,HIFES_PAY,HIFMI_PAY,HIFOB_PAY,MAF_PAY,OTH_PAY,FUND_PAY_SUMAMT,PSN_PAY,");
		stringBuilder.AppendLine("ACCT_PAY,CASH_PAYAMT,BALC,ACCT_MULAID_PAY,MEDINS_SETL_ID,REFD_SETL_FLAG,YEAR,DISE_CODG,");
		stringBuilder.AppendLine("DISE_NAME,INVONO,OPTER_ID,OPTER_NAME,OPT_TIME,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[结算ID]','[就诊ID]','[人员编号]','[人员姓名]','[人员证件类型]','[证件号码]','[性别]','[民族]',");
		stringBuilder.AppendLine("'[出生日期]','[年龄]','[险种类型]','[人员类别]','[公务员标志]','[灵活就业标志]','[新生儿标志]','[参保机构医保区划]',");
		stringBuilder.AppendLine("'[单位名称]','[支付地点类别]','[定点医药机构编号]','[定点医药机构名称]','[医院等级]','[定点归属机构]','[限价医院等级]','[起付线医院等级]',");
		stringBuilder.AppendLine("'[开始日期]','[结束日期]','[结算时间]','[就诊凭证类型]','[医疗类别]','[清算类别]','[清算方式]','[清算经办机构]',");
		stringBuilder.AppendLine("'[医疗费总额]','[全自费金额]','[超限价自费费用]','[先行自付金额]','[符合政策范围金额]','[实际支付起付线]','[基本医疗保险统筹基金支出]','[基本医疗保险统筹基金支付比例]',");
		stringBuilder.AppendLine("'[公务员医疗补助资金支出]','[企业补充医疗保险基金支出]','[居民大病保险资金支出]','[职工大额医疗费用补助基金支出]','[医疗救助基金支出]','[其他支出]','[基金支付总额]','[个人支付金额]',");
		stringBuilder.AppendLine("'[个人账户支出]','[现金支付金额]','[余额]','[个人账户共济支付金额]','[医药机构结算ID]','[退费结算标志]','[年度]','[病种编码]',");
		stringBuilder.AppendLine("'[病种名称]','[发票号]','[经办人ID]','[经办人姓名]','[经办时间]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in DataSource.Tables["结算信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算信息查询基金分项新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_JSFundItem ");
		stringBuilder.AppendLine("(SETL_ID,MDTRT_ID,PSN_NO,PSN_NAME,PSN_CERT_TYPE,CERTNO,FUND_PAY_TYPE,INSCP_SCP_AMT,");
		stringBuilder.AppendLine("CRT_PAYB_LMT_AMT,FUND_PAYAMT,FUND_PAY_TYPE_NAME,SETL_PROC_INFO,MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[结算ID]','[就诊ID]','[人员编号]','[人员姓名]','[人员证件类型]','[证件号码]','[基金支付类型]','[符合政策范围金额]',");
		stringBuilder.AppendLine("'[本次可支付限额金额]','[基金支付金额]','[基金支付类型名称]','[结算过程信息]','[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row2 in DataSource.Tables["结算基金分项"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-结算信息查询删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 费用明细信息查询(DataSet DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		DataRow dataRow = DataSource.Tables["结算明细信息"].Rows[0];
		MDataKey.Add("[结算ID]", dataRow["结算ID"].ToString());
		MDataKey.Add("[就诊ID]", dataRow["就诊ID"].ToString());
		text2 = "YBRomens广东省医保-费用明细信息查询删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMedGDS_JSDetailInfo ");
		stringBuilder.AppendLine("Where SETL_ID='[结算ID]' ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-费用明细信息查询新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMedGDS_JSDetailInfo ");
		stringBuilder.AppendLine("(MDTRT_ID,SETL_ID,FEEDETL_SN,RX_DRORD_NO,MED_TYPE,FEE_OCUR_TIME,CNT,PRIC,");
		stringBuilder.AppendLine("SIN_DOS_DSCR,USED_FRQU_DSCR,PRD_DAYS,MEDC_WAY_DSCR,DET_ITEM_FEE_SUMAMT,PRIC_UPLMT_AMT,SELFPAY_PROP,FULAMT_OWNPAY_AMT,");
		stringBuilder.AppendLine("OVERLMT_AMT,PRESELFPAY_AMT,INSCP_SCP_AMT,CHRGITM_LV,HILIST_CODE,HILIST_NAME,LIST_TYPE,MED_LIST_CODG,");
		stringBuilder.AppendLine("MEDINS_LIST_CODG,MEDINS_LIST_NAME,MED_CHRGITM_TYPE,PRODNAME,SPEC,DOSFORM_NAME,BILG_DEPT_CODG,BILG_DEPT_NAME,");
		stringBuilder.AppendLine("BILG_DR_CODG,BILG_DR_NAME,ACORD_DEPT_CODG,ACORD_DEPT_NAME,ORDERS_DR_CODE,ORDERS_DR_NAME,LMT_USED_FLAG,HOSP_PREP_FLAG,");
		stringBuilder.AppendLine("HOSP_APPR_FLAG,TCMDRUG_USED_WAY,PRODPLAC_TYPE,BAS_MEDN_FLAG,HI_NEGO_DRUG_FLAG,CHLD_MEDC_FLAG,ETIP_FLAG,ETIP_HOSP_CODE,");
		stringBuilder.AppendLine("DSCG_TKDRUG_FLAG,LIST_SP_ITEM_FLAG,MATN_FEE_FLAG,DRT_REIM_FLAG,MEMO,OPTER_ID,OPTER_NAME,OPT_TIME,");
		stringBuilder.AppendLine("MSGID,FYEARPERIOD)");
		stringBuilder.AppendLine("Values ('[就诊ID]','[结算ID]','[费用明细流水号]','[处方医嘱号]','[医疗类别]','[费用发生时间]','[数量]','[单价]',");
		stringBuilder.AppendLine("'[单次剂量描述]','[使用频次描述]','[周期天数]','[用药途径描述]','[明细项目费用总额]','[定价上限金额]','[自付比例]','[全自费金额]',");
		stringBuilder.AppendLine("'[超限价金额]','[先行自付金额]','[符合政策范围金额]','[收费项目等级]','[医保目录编码]','[医保目录名称]','[目录类别]','[医疗目录编码]',");
		stringBuilder.AppendLine("'[医药机构目录编码]','[医药机构目录名称]','[医疗收费项目类别]','[商品名]','[规格]','[剂型名称]','[开单科室编码]','[开单科室名称]',");
		stringBuilder.AppendLine("'[开单医生编码]','[开单医师姓名]','[受单科室编码]','[受单科室名称]','[受单医生编码]','[受单医生姓名]','[限制使用标志]','[医院制剂标志]',");
		stringBuilder.AppendLine("'[医院审批标志]','[中药使用方式]','[生产地类别]','[基本药物标志]','[医保谈判药品标志]','[儿童用药标志]','[外检标志]','[外检医院编码]',");
		stringBuilder.AppendLine("'[出院带药标志]','[目录特项标志]','[生育费用标志]','[直报标志]','[备注]','[经办人ID]','[经办人姓名]','[经办时间]',");
		stringBuilder.AppendLine("'[消息号ID]','[业务周期号]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in DataSource.Tables["结算明细信息"].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-费用明细信息查询删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 药品销售出库明细(string BillNo)
	{
		string text = "药品出库明细-【" + BillNo + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-药品出库明细";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C0.RecCode+'-'+ C.DetailNo as 零售单据号,A.BillNo 销售出库单据号,Convert(varchar(10),A.BillDate,126) 销售出库时间,");
				stringBuilder.AppendLine("D.C_YBBH as  医疗目录编码,D.HH 医药机构目录编码,");
				stringBuilder.AppendLine("F.PM 药品商品名,F.PM 药品通用名,F.JX 药品剂型,F.GG 药品规格,F.PZWH 批准文号,'' 批次号,'' 生产批号,F.SCDW 生产厂家,");
				stringBuilder.AppendLine("'' 药品本位码,'' 药品追溯码,'' 药品条形码,'' 货架位号,'1' 用药总量,F.GG 用药总量单位,C.AmountTax 药品金额");
				stringBuilder.AppendLine("From POSSellOut A  Inner Join (Select A.Guid,Round(SUM( Cast(Cast(B.UnitPriceTax as decimal(18,4))*Cast(B.AuxQuantity as decimal(18,2))  as decimal(18,4))),2) as XSAmount");
				stringBuilder.AppendLine("From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM C On C.HH=B.MaterielGuid and C.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join YW_KCK D On D.HH=B.MaterielGuid");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and isnull(D.FOnlyMoney,0)=0 and  isnull(B.AuxQuantity,0)>0 and isnull(B.AmountTax,0)>0                                ");
				stringBuilder.AppendLine("Group By A.Guid");
				stringBuilder.AppendLine(") B  on A.Guid=B.Guid");
				stringBuilder.AppendLine("Inner Join  POSSellOutDetail C On A.Guid=C.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComBalance C0 on C0.SubBH=A.BranchGuid and C0.BillType='5' and C0.BillNo=A.BillNo");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=c0.SUBBH and c1.BILLNo=c0.BILLNO and c1.BILLTYPE=c0.BILLTYPE");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM D On D.HH=C.MaterielGuid and D.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join Operators E on E.Guid=A.OperatorGuid");
				stringBuilder.AppendLine("Inner Join YW_KCK  F on F.HH=D.HH");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and isnull(F.FOnlyMoney,0)=0 and  isnull(C.AuxQuantity,0)>0 and isnull(C.AmountTax,0)>0 ");
				stringBuilder.AppendLine("and isnull(D.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("Order By C.DetailNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C0.RecCode||'-'|| C.DetailNo as 零售单据号,A.BillNo 销售出库单据号,to_char(A.BILLDATE,'yyyy-MM-dd HH:mm:ss') 销售出库时间,");
				stringBuilder.AppendLine("D.C_YBBH as  医疗目录编码,D.HH 医药机构目录编码,");
				stringBuilder.AppendLine("F.PM 药品商品名,F.PM 药品通用名,F.JX 药品剂型,F.GG 药品规格,F.PZWH 批准文号,'' 批次号,'' 生产批号,F.SCDW 生产厂家,");
				stringBuilder.AppendLine("'' 药品本位码,'' 药品追溯码,'' 药品条形码,'' 货架位号,'1' 用药总量,F.GG 用药总量单位,C.AmountTax 药品金额");
				stringBuilder.AppendLine("From POSSellOut A  ");
				stringBuilder.AppendLine("Inner Join (Select A.Guid,Round(SUM( Cast(Cast(B.UnitPriceTax as decimal(18,4))*Cast(B.AuxQuantity as decimal(18,2))  as decimal(18,4))),2) as XSAmount");
				stringBuilder.AppendLine("From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM C On C.HH=B.MaterielGuid and C.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join YW_KCK D On D.HH=B.MaterielGuid");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and nvl(D.FOnlyMoney,0)=0 and  nvl(B.AuxQuantity,0)>0 and nvl(B.AmountTax,0)>0                                ");
				stringBuilder.AppendLine("Group By A.Guid");
				stringBuilder.AppendLine(") B  on A.Guid=B.Guid");
				stringBuilder.AppendLine("Inner Join  POSSellOutDetail C On A.Guid=C.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComBalance C0 on C0.SubBH=A.BranchGuid and C0.BillType='5' and C0.BillNo=A.BillNo");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=c0.SUBBH and c1.BILLNo=c0.BILLNO and c1.BILLTYPE=c0.BILLTYPE");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM D On D.HH=C.MaterielGuid and D.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join Operators E on E.Guid=A.OperatorGuid");
				stringBuilder.AppendLine("Inner Join YW_KCK  F on F.HH=D.HH");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and nvl(F.FOnlyMoney,0)=0 and  nvl(C.AuxQuantity,0)>0 and nvl(C.AmountTax,0)>0 ");
				stringBuilder.AppendLine("and nvl(D.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("Order By C.DetailNo");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取上传记录为空";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "医保目录未上传备案";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品销售出库明细_移动支付(string BillNo, string 医保处方编号)
	{
		string text = "药品出库明细_移动支付-【" + BillNo + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-药品出库明细_移动支付";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C0.RecCode+'-'+ C.DetailNo as 零售单据号,A.BillNo 销售出库单据号,Convert(varchar(10),A.BillDate,126) 销售出库时间,");
				stringBuilder.AppendLine("D.C_YBBH as  医疗目录编码,D.HH 医药机构目录编码,");
				stringBuilder.AppendLine("F.PM 药品商品名,F.PM 药品通用名,F.JX 药品剂型,F.GG 药品规格,F.PZWH 批准文号,'' 批次号,'' 生产批号,F.SCDW 生产厂家,");
				stringBuilder.AppendLine("'' 药品本位码,'' 药品追溯码,'' 药品条形码,'' 货架位号,'1' 用药总量,F.GG 用药总量单位,C.AmountTax 药品金额");
				stringBuilder.AppendLine("From POSSellOut A  Inner Join (Select A.Guid,Round(SUM( Cast(Cast(B.UnitPriceTax as decimal(18,4))*Cast(B.AuxQuantity as decimal(18,2))  as decimal(18,4))),2) as XSAmount");
				stringBuilder.AppendLine("From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM C On C.HH=B.MaterielGuid and C.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join YW_KCK D On D.HH=B.MaterielGuid");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and isnull(D.FOnlyMoney,0)=0 and  isnull(B.AuxQuantity,0)>0 and isnull(B.AmountTax,0)>0                                ");
				stringBuilder.AppendLine("Group By A.Guid");
				stringBuilder.AppendLine(") B  on A.Guid=B.Guid");
				stringBuilder.AppendLine("Inner Join  POSSellOutDetail C On A.Guid=C.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComBalance C0 on C0.SubBH=A.BranchGuid and C0.BillType='5' and C0.BillNo=A.BillNo");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=c0.SUBBH and c1.BILLNo=c0.BILLNO and c1.BILLTYPE=c0.BILLTYPE");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM D On D.HH=C.MaterielGuid and D.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join Operators E on E.Guid=A.OperatorGuid");
				stringBuilder.AppendLine("Inner Join YW_KCK  F on F.HH=D.HH");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and isnull(F.FOnlyMoney,0)=0 and  isnull(C.AuxQuantity,0)>0 and isnull(C.AmountTax,0)>0 ");
				stringBuilder.AppendLine("and isnull(D.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("Order By C.DetailNo");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select C0.RecCode||'-'|| C.DetailNo as 零售单据号,A.BillNo 销售出库单据号,to_char(A.BILLDATE,'yyyy-MM-dd HH:mm:ss') 销售出库时间,");
				stringBuilder.AppendLine("D.C_YBBH as  医疗目录编码,D.HH 医药机构目录编码,");
				stringBuilder.AppendLine("F.PM 药品商品名,F.PM 药品通用名,F.JX 药品剂型,F.GG 药品规格,F.PZWH 批准文号,'' 批次号,'' 生产批号,F.SCDW 生产厂家,");
				stringBuilder.AppendLine("'' 药品本位码,'' 药品追溯码,'' 药品条形码,'' 货架位号,'1' 用药总量,F.GG 用药总量单位,C.AmountTax 药品金额,G.rxChkBizSn 处方审核业务流水号");
				stringBuilder.AppendLine("From POSSellOut A  ");
				stringBuilder.AppendLine("Inner Join (Select A.Guid,Round(SUM( Cast(Cast(B.UnitPriceTax as decimal(18,4))*Cast(B.AuxQuantity as decimal(18,2))  as decimal(18,4))),2) as XSAmount");
				stringBuilder.AppendLine("From POSSellOut A Inner Join POSSellOutDetail B On A.Guid=B.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM C On C.HH=B.MaterielGuid and C.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join YW_KCK D On D.HH=B.MaterielGuid");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and nvl(D.FOnlyMoney,0)=0 and  nvl(B.AuxQuantity,0)>0 and nvl(B.AmountTax,0)>0                                ");
				stringBuilder.AppendLine("Group By A.Guid");
				stringBuilder.AppendLine(") B  on A.Guid=B.Guid");
				stringBuilder.AppendLine("Inner Join  POSSellOutDetail C On A.Guid=C.SellOutGuid");
				stringBuilder.AppendLine("Inner Join YBMedComBalance C0 on C0.SubBH=A.BranchGuid and C0.BillType='5' and C0.BillNo=A.BillNo");
				stringBuilder.AppendLine("Inner Join YBMedGDS_ICBaseInfo c1 on c1.SUBBH=c0.SUBBH and c1.BILLNo=c0.BILLNO and c1.BILLTYPE=c0.BILLTYPE");
				stringBuilder.AppendLine("Inner Join YBMedComSubSPXM D On D.HH=C.MaterielGuid and D.YBCode='YBKGDSSZ' ");
				stringBuilder.AppendLine("Inner Join Operators E on E.Guid=A.OperatorGuid");
				stringBuilder.AppendLine("Inner Join YW_KCK  F on F.HH=D.HH");
				stringBuilder.AppendLine("inner join YBMed_RX_CheckUpLoad G ON HIRXNO ='[医保处方编号]'");
				stringBuilder.AppendLine("Where  A.BillNo='[单据编号]'");
				stringBuilder.AppendLine("and nvl(F.FOnlyMoney,0)=0 and  nvl(C.AuxQuantity,0)>0 and nvl(C.AmountTax,0)>0 ");
				stringBuilder.AppendLine("and nvl(D.C_YBBH,' ')<>' '");
				stringBuilder.AppendLine("Order By C.DetailNo");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[医保处方编号]", 医保处方编号);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取上传记录为空";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "医保目录未上传备案";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 药品销售出库撤销(string BillNo)
	{
		string text = "药品销售出库撤销-【" + BillNo + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-药品销售出库撤销";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.Append("SELECT HI_RXNO 医保处方编号,RX_CHK_BIZ_SN 处方审核业务流水号 FROM YBMEDGDS_YPXSCKSC where billno='[单据编号]'and subbh='[门店编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.Append("SELECT HI_RXNO 医保处方编号,RX_CHK_BIZ_SN 处方审核业务流水号 FROM YBMEDGDS_YPXSCKSC where billno='[单据编号]' and subbh='[门店编号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方信息保存(string BillNo, string BillType, string BillCode, string DataType, string GUID, DataSet JSData)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[医保类别]", BillCode);
		MDataKey.Add("[内码]", GUID);
		MDataKey.Add("[处方内码]", Guid.NewGuid().ToString());
		if (DataType == "处方信息下载")
		{
			text2 = "YBRomens广东省医保-职工处方信息删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete  YBMEDGDS_CFXX WHERE GUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
			text2 = "YBRomens广东省医保-职工处方明细删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Delete YBMEDGDS_CFMX WHERE CFXXGUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
			text2 = "YBRomens广东省医保-职工处方就诊删除";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("DELETE YBMEDGDS_CFJZ WHERE CFXXGUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
			text2 = "YBRomens广东省医保-职工处方信息新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert into YBMEDGDS_CFXX(GUID,BILLNO,BILLTYPE,BILLCODE,SUBBH,HI_RXNO,RX_TRACE_CODE,FIXMEDINS_CODE,");
			stringBuilder.AppendLine("FIXMEDINS_NAME,PRSC_TIME,PRSC_DEPT_NAME,VALI_END_TIME,RX_TYPE_CODE,RX_TYPE_NAME,RX_STAS_CODG,RX_STAS_NAME,");
			stringBuilder.AppendLine("LONG_RX_FLAG,FILE_SUFFIX) VALUES('[内码]','[单据编号]','[单据类型]','[医保类别]','[门店编号]','[医保处方编号]','[处方追溯码]','[定点医药机构编码]',");
			stringBuilder.AppendLine("'[定点医疗机构名称]','[开方时间]','[开方科室名称]','[有效截止时间]','[处方类别代码]','[处方类别名称]','[医保处方状态编码]','[医保处方状态名称]',");
			stringBuilder.AppendLine("'[长期处方标志]','[处方文件后缀]')");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			foreach (DataRow row in JSData.Tables["处方信息"].Rows)
			{
				text = RetDataSQL;
				text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
				arrayList.Add(text);
			}
			text2 = "YBRomens广东省医保-职工处方明细信息新增";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Insert into YBMEDGDS_CFMX(GUID,BILLNO,BILLTYPE,SUBBH,CFXXGUID,MED_LIST_CODG,FIXMEDINS_HILIST_ID,HOSP_PREP_FLAG,");
			stringBuilder.AppendLine("RX_ITEM_TYPE_CODE,RX_ITEM_TYPE_NAME,TCMDRUG_TYPE_NAME,TCMDRUG_TYPE_CODE,TCMHERB_FOOTE,MEDN_TYPE_CODE,MEDN_TYPE_NAME,MAIN_MEDC_FLAG,");
			stringBuilder.AppendLine("URGT_FLAG,BAS_MEDN_FLAG,IMP_DRUG_FLAG,DRUG_PRODNAME,DRUG_GENNAME,DRUG_DOSFORM,DRUG_SPEC,PRDR_NAME,");
			stringBuilder.AppendLine("MEDC_WAY_CODG,MEDC_WAY_DSCR,MEDC_BEGNTIME,MEDC_ENDTIME,MEDC_DAYS,DRUG_CNT,DRUG_DOSUNT,SIN_DOSCNT,");
			stringBuilder.AppendLine("SIN_DOSUNT,USED_FRQU_CODG,USED_FRQU_NAME,DRUG_TOTLCNT,DRUG_TOTLCNT_EMP,HOSP_APPR_FLAG)");
			stringBuilder.AppendLine("VALUES('[处方内码]','[单据编号]','[单据类型]','[门店编号]','[内码]','[医疗目录编码]','[定点医药机构目录编号]','[医疗机构制剂标志]',");
			stringBuilder.AppendLine("'[处方项目分类代码]','[处方项目分类名称]','[中药类别名称]','[中药类别代码]','[草药脚注]','[药物类型代码]','[药物类型]','[主要用药标志]',");
			stringBuilder.AppendLine("'[加急标志]','[基本药物标志]','[是否进口药品]','[药品商品名]','[药品通用名]','[药品剂型]','[药品规格]','[生厂厂家]',");
			stringBuilder.AppendLine("'[用药途径代码]','[用药途径描述]','[用药开始时间]','[用药结束时间]','[用药天数]','[药品发药数量]','[药品发药单位]','[单次用量]',");
			stringBuilder.AppendLine("'[单次剂量单位]','[使用频次编码]','[使用频次名称]','[用药总量]','[用药总量单位]','[医院审批标志]')");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			foreach (DataRow row2 in JSData.Tables["处方明细"].Rows)
			{
				text = RetDataSQL;
				text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
				arrayList.Add(text);
			}
			if (JSData.Tables.Contains("处方门诊"))
			{
				text2 = "YBRomens广东省医保-职工处方就诊信息新增";
				stringBuilder.Clear();
				if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
				{
				}
				stringBuilder.AppendLine("Insert into YBMEDGDS_CFJZ(GUID,BILLNO,BILLTYPE,SUBBH,CFXXGUID,MED_TYPE,OTP_IPT_FLAG,PATN_NAME,");
				stringBuilder.AppendLine("PATN_AGE,GEND,NWB_FLAG,NWB_AGE,SUCK_PRD_FLAG,ALGS_HIS,MAINDIAG_CODE,MAINDIAG_NAME,");
				stringBuilder.AppendLine("DISE_CODG,DISE_NAME,DISE_COND_DSCR) VALUES('[处方内码]','[单据编号]','[单据类型]','[门店编号]','[内码]','[医疗类别]','[门诊住院标识]','[姓名]',");
				stringBuilder.AppendLine("'[年龄]','[性别]','[新生儿标志]','[新生儿日]','[哺乳期标志]','[过敏史]','[主诊断代码]','[主诊断名称]',");
				stringBuilder.AppendLine("'[病种编码]','[病种名称]','[疾病病情描述]')");
				GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
				Replace_MDataKey(ref RetDataSQL);
				foreach (DataRow row3 in JSData.Tables["处方门诊"].Rows)
				{
					text = RetDataSQL;
					text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row3);
					arrayList.Add(text);
				}
			}
		}
		if (DataType == "处方下载信息调整")
		{
			text2 = "YBRomens广东省医保-职工处方下载信息调整";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDGDS_CFXX SET BILLNO='[单据编号]',BILLTYPE='[单据类型]',BILLCODE='[医保类别]',SUBBH='[门店编号]' WHERE GUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
			text2 = "YBRomens广东省医保-职工处方下载明细调整";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDGDS_CFMX SET BILLNO='[单据编号]',BILLTYPE='[单据类型]',SUBBH='[门店编号]' WHERE CFXXGUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
			text2 = "YBRomens广东省医保-职工处方下载就诊调整";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("UPDATE YBMEDGDS_CFJZ SET BILLNO='[单据编号]',BILLTYPE='[单据类型]',SUBBH='[门店编号]' WHERE CFXXGUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			arrayList.Add(RetDataSQL);
		}
		if (DataType == "处方信息核验")
		{
			text2 = "YBRomens广东省医保-职工处方信息核验";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.Append("Update YBMEDGDS_CFXX Set rx_sign_verify_sn='[处方签名验签流水号]' where GUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			foreach (DataRow row4 in JSData.Tables["处方核验"].Rows)
			{
				text = RetDataSQL;
				text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row4);
				arrayList.Add(text);
			}
		}
		if (DataType == "处方信息药师审核")
		{
			text2 = "YBRomens广东省医保-职工处方信息药师审核";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.Append("Update YBMEDGDS_CFXX Set rx_chk_stas_codg='[处方审核业务流水号]' where GUID='[内码]'");
			GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
			Replace_MDataKey(ref RetDataSQL);
			foreach (DataRow row5 in JSData.Tables["药师审核"].Rows)
			{
				text = RetDataSQL;
				text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row5);
				arrayList.Add(text);
			}
		}
		text2 = "YBRomens广东省医保-处方信息删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 电子处方配送信息查询(string EndTime, string BeginTime)
	{
		string text = "电子处方配送信息查询";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方配送信息查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("SELECT B.BILLNO AS 单据编号,B.BILLTYPE AS 单据类型,B.SUBBH AS 门店编号,A.HIRXNO AS 电子处方编号,A.RXTRACECODE AS 处方追溯码,");
			stringBuilder.AppendLine("B.PSN_NAME AS 人员姓名,B.CERTNO 证件号码,");
			stringBuilder.AppendLine("CASE WHEN D.DELVSTASNAME IS NULL THEN '未进行同步及配送' ELSE D.DELVSTASNAME END AS 配送状态,");
			stringBuilder.AppendLine("CASE WHEN D.BILLNO IS NULL THEN '移动支付' ELSE '线下支付' END AS 结算方式,");
			stringBuilder.AppendLine("CASE WHEN D.CHKWAYCODG IS NULL THEN '未签收' WHEN D.CHKWAYCODG='1' THEN '人脸识别' ");
			stringBuilder.AppendLine("WHEN D.CHKWAYCODG='2' THEN '电子凭证二维码' ELSE '其他' END AS 验收方式,");
			stringBuilder.AppendLine("D.DELVNO AS 配送单业务编号,D.DELVADDR AS 配送地址,D.DELVDTCE AS 配送距离,D.DELVENTPNO AS 配送企业编码");
			stringBuilder.AppendLine(",D.DELVENTPNAME AS 配送企业名称,D.DELVERCERTTYPE AS 配送员证件类型,D.DELVERCERTNO AS 配送员证件编号,D.DELVERNAME AS 配送员姓名,");
			stringBuilder.AppendLine("D.DELVERTEL AS 配送员电话,D.DELVSTASCODG AS 状态编码,D.DELVSTASNAME AS 状态名称,D.DELVSTASDSCR AS 状态描述,D.DELVSTASTIME AS 状态描述变更时间,");
			stringBuilder.AppendLine("D.DELVERLNG AS 配送员当前经度,D.DELVERLAT AS 配送员当前维度,D.DELVERGEOTYPE AS 配送员经纬度类型,D.DELVCONNER AS 收货人,D.DELVCONTEL AS 收货人联系电话");
			stringBuilder.AppendLine("FROM YBMed_RX_Main A ");
			stringBuilder.AppendLine("JOIN YBMedGDS_ICBaseInfo B ON A.HIRXNO=B.RXNO ");
			stringBuilder.AppendLine("LEFT JOIN YBMEDCOMBALANCE C ON B.BILLNO=C.BILLNO AND B.SUBBH=C.SUBBH");
			stringBuilder.AppendLine("LEFT JOIN YBMed_CF_RXDelvSync D ON B.BILLNO=D.BILLNO AND B.SUBBH=D.SUBBH ");
			stringBuilder.AppendLine("LEFT JOIN YBMEDGDS_EXP E ON B.BILLNO=E.BILLNO AND B.SUBBH=E.SUBBH");
			stringBuilder.AppendLine("WHERE  C.DATATYPE='[结算状态]' AND to_char(C.BILLDATE,'yyyy-MM-dd') between '[开始日期]' and '[结束日期]' and B.SUBBH='[门店编号]'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[结束日期]", EndTime);
			text2 = text2.Replace("[开始日期]", BeginTime);
			text2 = text2.Replace("[结算状态]", "初始化");
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方配送状态()
	{
		string text = "电子处方配送状态";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方配送状态";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.Append("SELECT Code ValueMember,Name DisplayMember FROM YBMedComDataItem where DataType='delv_stas_codg' and YBCODE='YBKGDSSZ'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方验收状态()
	{
		string text = "电子处方验收状态";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方验收状态";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.Append("SELECT Code ValueMember,Name DisplayMember FROM YBMedComDataItem where DataType='delv_conner' and YBCODE='YBKGDSSZ'");
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方配送信息保存(string 门店编号, string 单据编号, string 医保处方编号, string 配送单业务编号, string 配送地址, string 配送距离, string 配送企业编码, string 配送企业名称, string 配送员证件类型, string 配送员证件编号, string 配送员姓名, string 配送员电话, string 状态编码, string 状态名称, string 状态描述, string 状态描述变更时间, string 配送员当前经度, string 配送员当前维度, string 配送员经纬度类型, string 收货人, string 收货人联系电话, string 供药定点机构编号, string 供药定点机构名称, string 签收核验方式)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		text = "YBRomens广东省医保-处方配送删除";
		stringBuilder.AppendLine("Delete From YBMed_CF_RXDelvSync ");
		stringBuilder.AppendLine("Where SUBBH='[门店编号]' and BILLNO='[单据编号]' ");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		RetDataSQL = RetDataSQL.Replace("[门店编号]", 门店编号);
		RetDataSQL = RetDataSQL.Replace("[单据编号]", 单据编号);
		arrayList.Clear();
		arrayList.Add(RetDataSQL);
		if (!ExecMsql(text, arrayList))
		{
			return false;
		}
		text = "YBRomens广东省医保-处方配送新增";
		stringBuilder.AppendLine("Insert Into YBMed_CF_RXDelvSync ");
		stringBuilder.AppendLine("(SUBBH,BILLNO,HIRXNO,DELVNO,DELVADDR,DELVDTCE,DELVENTPNO,DELVENTPNAME,");
		stringBuilder.AppendLine("DELVERCERTTYPE,DELVERCERTNO,DELVERNAME,DELVERTEL,DELVSTASCODG,DELVSTASNAME,DELVSTASDSCR,DELVSTASTIME,");
		stringBuilder.AppendLine("DELVERLNG,DELVERLAT,DELVERGEOTYPE,DELVCONNER,DELVCONTEL,FIXMEDINSCODE,FIXMEDINSNAME,");
		stringBuilder.AppendLine("CHKWAYCODG)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[医保处方编号]','[配送单业务编号]','[配送地址]','[配送距离]','[配送企业编码]','[配送企业名称]',");
		stringBuilder.AppendLine("'[配送员证件类型]','[配送员证件编号]','[配送员姓名]','[配送员电话]','[状态编码]','[状态名称]','[状态描述]','[状态描述变更时间]',");
		stringBuilder.AppendLine("'[配送员当前经度]','[配送员当前维度]','[配送员经纬度类型]','[收货人]','[收货人联系电话]','[供药定点机构编号]','[供药定点机构名称]',");
		stringBuilder.AppendLine("'[签收核验方式]')");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		RetDataSQL = RetDataSQL.Replace("[门店编号]", 门店编号);
		RetDataSQL = RetDataSQL.Replace("[单据编号]", 单据编号);
		RetDataSQL = RetDataSQL.Replace("[单据编号]", 医保处方编号);
		RetDataSQL = RetDataSQL.Replace("[配送单业务编号]", 配送单业务编号);
		RetDataSQL = RetDataSQL.Replace("[配送地址]", 配送地址);
		RetDataSQL = RetDataSQL.Replace("[配送距离]", "");
		RetDataSQL = RetDataSQL.Replace("[配送企业编码]", "");
		RetDataSQL = RetDataSQL.Replace("[配送企业名称]", "");
		RetDataSQL = RetDataSQL.Replace("[配送员证件类型]", 配送员证件类型);
		RetDataSQL = RetDataSQL.Replace("[配送员证件编号]", 配送员证件编号);
		RetDataSQL = RetDataSQL.Replace("[配送员姓名]", 配送员姓名);
		RetDataSQL = RetDataSQL.Replace("[配送员电话]", 配送员电话);
		RetDataSQL = RetDataSQL.Replace("[状态编码]", 状态编码);
		RetDataSQL = RetDataSQL.Replace("[状态名称]", 状态名称);
		RetDataSQL = RetDataSQL.Replace("[状态描述]", 状态描述);
		RetDataSQL = RetDataSQL.Replace("[状态描述变更时间]", 状态描述变更时间);
		RetDataSQL = RetDataSQL.Replace("[配送员当前经度]", 配送员当前经度);
		RetDataSQL = RetDataSQL.Replace("[配送员当前维度]", 配送员当前维度);
		RetDataSQL = RetDataSQL.Replace("[配送员经纬度类型]", 配送员经纬度类型);
		RetDataSQL = RetDataSQL.Replace("[收货人]", 收货人);
		RetDataSQL = RetDataSQL.Replace("[收货人联系电话]", 收货人联系电话);
		RetDataSQL = RetDataSQL.Replace("[供药定点机构编号]", 供药定点机构编号);
		RetDataSQL = RetDataSQL.Replace("[签收核验方式]", "");
		arrayList.Clear();
		arrayList.Add(RetDataSQL);
		if (!ExecMsql(text, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 药品销售出库明细保存(string BillNo, string BillType, string BillCode, string 医保处方编号, string 处方审核业务流水号, string 复核药师证件类型, string 复核药师证件号码, string 复核药师名称, string 配药人证件类型, string 配药人证件号码, string 配药人姓名, string 医疗保险结算标志位, string 现金支付总费用, DataSet JSData)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[医保类别]", BillCode);
		MDataKey.Add("[内码]", Guid.NewGuid().ToString());
		MDataKey.Add("[明细内码]", Guid.NewGuid().ToString());
		text2 = "YBRomens广东省医保-药品销售出库删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMEDGDS_YPXSCKSC");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-药品销售出库明细删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMEDGDS_YPXSCKSCMX");
		stringBuilder.AppendLine("Where SubBH='[门店编号]' and BillNo='[单据编号]' ");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-药品出库信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.Append("INSERT INTO YBMEDGDS_YPXSCKSC(GUID,BILLNO,SUBBH,HI_RXNO,FIXMEDINS_CODE,FIXMEDINS_NAME,RX_CHK_BIZ_SN,RCHK_PHAR_CERT_TYPE,RCHK_PHAR_CERTNO,RCHK_PHAR_NAME,DSPEER_CERT_TYPE,DSPEER_CERT_NO,DSPEER_NAME,HI_FEESETL_FLAG,PSN_CASH_PAY)");
		stringBuilder.Append("VALUES('[内码]','[单据编号]','[门店编号]','[医保处方编号]','[定点医药机构编码]','[定点医药机构名称]','[处方审核业务流水号]','[复核药师证件类型]',");
		stringBuilder.Append("'[复核药师证件号码]','[复核药师名称]','[配药人证件类型]','[配药人证件号码]','[配药人姓名]','[医疗保险结算标志位]','[现金支付总费用]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		RetDataSQL = RetDataSQL.Replace("[医保处方编号]", 医保处方编号);
		RetDataSQL = RetDataSQL.Replace("[处方审核业务流水号]", 处方审核业务流水号);
		RetDataSQL = RetDataSQL.Replace("[复核药师证件类型]", 复核药师证件类型);
		RetDataSQL = RetDataSQL.Replace("[复核药师证件号码]", 复核药师证件号码);
		RetDataSQL = RetDataSQL.Replace("[复核药师名称]", 复核药师名称);
		RetDataSQL = RetDataSQL.Replace("[配药人证件类型]", 配药人证件类型);
		RetDataSQL = RetDataSQL.Replace("[配药人证件号码]", 配药人证件号码);
		RetDataSQL = RetDataSQL.Replace("[配药人姓名]", 配药人姓名);
		RetDataSQL = RetDataSQL.Replace("[医疗保险结算标志位]", 医疗保险结算标志位);
		RetDataSQL = RetDataSQL.Replace("[现金支付总费用]", 现金支付总费用);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row in JSData.Tables[0].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-药品销售出库明细信息新增";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.Append("INSERT INTO YBMEDGDS_YPXSCKSCMX(GUID,BILLNO,BILLTYPE,SUBBH,CKSCGUID,RTAL_DOCNO,STOOUT_NO,STOOUT_TIME,");
		stringBuilder.Append("MED_LIST_CODG,MEDINS_LIST_CODG,DRUG_PRODNAME,DRUG_GENNAME,DRUG_DOSFORM,DRUG_SPEC,APRVNO,BCHNO,");
		stringBuilder.Append("MANU_LOTNUM,PRDR_NAME,DRUGSTDCODE,DRUG_TRACE_CODG,DRUG_PROD_BARC,SHELF_LOC,DRUG_TOTLCNT,DRUG_TOTLCNT_EMP,DRUG_SUMAMT)");
		stringBuilder.Append("VALUES('[明细内码]','[单据编号]','[单据类型]','[门店编号]','[内码]','[零售单据号]','[销售出库单据号]','[销售出库时间]',");
		stringBuilder.Append("'[医疗目录编码]','[医药机构目录编码]','[药品商品名]','[药品通用名]','[药品剂型]','[药品规格]','[批准文号]','[批次号]',");
		stringBuilder.Append("'[生产批号]','[生产厂家]','[药品本位码]','[药品追溯码]','[药品条形码]','[货架位号]','[用药总量]','[用药总量单位]','[药品金额]')");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		foreach (DataRow row2 in JSData.Tables[0].Rows)
		{
			text = RetDataSQL;
			text = AccesserHelperUtils.ReplaceColumnNameSQL(text, row2);
			arrayList.Add(text);
		}
		text2 = "YBRomens广东省医保-药品销售出库删除新增";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 职工推荐药品信息查询(string GUID)
	{
		string text = "职工推荐药品信息查询-【" + GUID + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-职工推荐药品信息查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.Append("SELECT D.HH AS 货号,D.PM AS 品名,D.GG AS 规格,C.ZXCODE AS 中心编码,B.MED_LIST_CODG AS 处方中心编码,DRUG_GENNAME AS 处方中心名称,D.DWMC AS 生产单位,B.DRUG_TOTLCNT AS 药品数量,CASE WHEN D.HH is null THEN '提示：请通过医保商品信息管理功能进行【药品对码】' END AS 备注 FROM YBMEDGDS_CFXX A ");
				stringBuilder.Append(" LEFT JOIN YBMEDGDS_CFMX B ON A.GUID=B.CFXXGUID");
				stringBuilder.Append(" LEFT JOIN YBMEDCOMSUBSPXM C ON B.MED_LIST_CODG=C.C_YBBH");
				stringBuilder.Append(" LEFT JOIN YW_KCK D ON C.HH=D.HH");
				stringBuilder.Append(" WHERE A.GUID='[内码]' and A.SUBBH='[门店编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.Append("SELECT D.HH AS 货号,D.PM AS 品名,D.GG AS 规格,C.ZXCODE AS 中心编码,B.MED_LIST_CODG AS 处方中心编码,DRUG_GENNAME AS 处方中心名称,D.DWMC AS 生产单位,B.DRUG_TOTLCNT AS 药品数量,CASE WHEN D.HH is null THEN '提示：请通过医保商品信息管理功能进行【药品对码】' END AS 备注 FROM YBMEDGDS_CFXX A ");
				stringBuilder.Append(" LEFT JOIN YBMEDGDS_CFMX B ON A.GUID=B.CFXXGUID");
				stringBuilder.Append(" LEFT JOIN YBMEDCOMSUBSPXM C ON B.MED_LIST_CODG=C.C_YBBH");
				stringBuilder.Append(" LEFT JOIN YW_KCK D ON C.HH=D.HH");
				stringBuilder.Append(" WHERE A.GUID='[内码]' and A.SUBBH='[门店编号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[内码]", GUID);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 职工手机号字段调整(string BillNo, string BillType, string 手机号)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		string RetDataSQL = "";
		string text = "";
		string text2 = "";
		MDataKey.Clear();
		MDataKey.Add("[门店编号]", objLogInfo.OrgCode);
		MDataKey.Add("[单据编号]", BillNo);
		MDataKey.Add("[单据类型]", BillType);
		MDataKey.Add("[手机号]", 手机号);
		text2 = "YBRomens广东省医保_职工Balance结算主表调整";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.Append("Update YBMEDCOMBalance Set PHONE='[手机号]' where BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND BILLTYPE='[单据类型]'");
		GetOpenSQL(text2, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		arrayList.Add(RetDataSQL);
		text2 = "YBRomens广东省医保-职工Balance结算主表调整执行";
		if (!ExecMsql(text2, arrayList))
		{
			return false;
		}
		return true;
	}

	public bool 职工已有处方查询(string 处方号)
	{
		string text = "职工已有处方查询-【" + 处方号 + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-职工已有处方查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.Append(" SELECT GUID FROM YBMEDGDS_CFXX WHERE SUBBH = '[门店编号]' and HI_RXNO = '[处方号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.Append(" SELECT GUID FROM YBMEDGDS_CFXX WHERE SUBBH = '[门店编号]' and HI_RXNO = '[处方号]' ");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[处方号]", 处方号);
			dataSet = objAccesser.GetDataSet(text2);
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方选择获取(string Name)
	{
		string text = "电子处方选择获取-【" + Name + "】";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-电子处方选择获取";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HIRXNO AS 医保处方编号, B.PATNNAME AS 患者姓名, Case When B.GEND='1' Then '男'  When B.Gend='2' Then '女'  Else '其他' End AS 性别,B.PATNAGE AS 年龄,");
				stringBuilder.AppendLine(" A.PRSCTIME AS 开方时间,A.VALIENDTIME AS 有效截止时间, ");
				stringBuilder.AppendLine("A.FIXMEDINSNAME AS 定点医疗机构名称,B.MAINDIAGNAME AS 主诊断名称,A.RXTYPENAME AS 处方类别名称,A.LONGRXFLAG AS 长期处方标志,");
				stringBuilder.AppendLine("C.MEDLISTCODG AS 医疗目录编码,C.DRUGPRODNAME AS 药品商品名,C.DRUGGENNAME AS 药品通用名,C.DRUGDOSFORM AS 药品剂型,C.DRUGSPEC AS 药品规格,C.PRDRNAME AS 生厂厂家,");
				stringBuilder.AppendLine("C.FIXMEDINSHILISTID AS 定点医药机构目录编号,C.RXITEMTYPENAME AS 处方项目分类名称,C.TCMDRUGTYPENAME AS 中药类别名称,");
				stringBuilder.AppendLine("C.MEDNTYPENAME AS 药物类型,C.MAINMEDCFLAG AS 主要用药标志,C.URGTFLAG AS 加急标志,C.BASMEDNFLAG AS 基本药物标志,C.IMPDRUGFLAG AS 是否进口药品,");
				stringBuilder.AppendLine("C.MEDCWAYDSCR AS 用药途径描述,C.MEDCBEGNTIME AS 用药开始时间,C.MEDCENDTIME AS 用药结束时间,C.MEDCDAYS AS 用药天数,C.DRUGCNT AS 药品发药总量,");
				stringBuilder.AppendLine("C.DRUGDOSUNT AS 药品发药单位,C.SINDOSCNT AS 单次用量,C.SINDOSUNT AS 单次剂量单位,C.USEDFRQUNAME AS 使用频次名称,");
				stringBuilder.AppendLine("C.DRUGTOTLCNT AS 用药总量,C.DRUGTOTLCNTEMP AS 用药总量单位,C.HOSPAPPRFLAG AS 医院审批标志,");
				stringBuilder.AppendLine("B.MEDTYPE AS 医疗类别,B.OTPIPTFLAG AS 门诊住院标志,B.MAINDIAGCODE AS 主诊断代码,B.MAINDIAGNAME AS 主诊断名称,B.DISECODE AS 病种编码,B.DISENAME AS 病种名称,B.DISECONDDSCR AS 疾病病情描述,");
				stringBuilder.AppendLine("A.AUTHRXNO AS 医保处方授权编号,A.FIXMEDINSCODE AS 定点医疗机构编号,PRSCDEPTNAME AS 开方科室名称,");
				stringBuilder.AppendLine("C.HOSPPREPFLAG AS 院内制剂标志,C.RXITEMTYPECODE AS 处方项目分类代码,A.RXTYPECODE AS 处方类别编号,D.RXSIGNVERIFYSN as 处方签名验签流水号, D.RXCHKBIZSN 处方审核业务流水号 ");
				stringBuilder.AppendLine("From YBMed_RX_Main A  Inner Join YBMed_RX_JZXX B On A.HIRXNO=B.HIRXNO");
				stringBuilder.AppendLine("Inner Join YBMed_RX_Detail C On C.HIRXNO=A.HIRXNO");
				stringBuilder.AppendLine("Inner Join YBMed_RX_CheckUpLoad D On D.HIRXNO=A.HIRXNO");
				stringBuilder.AppendLine("Where   convert(varchar(10),getdate(),126)+ '' +convert(varchar(10),getdate(),24) Between  A.PRSCTIME   and A.VALIENDTIME  ");
				stringBuilder.AppendLine("and 1=1  and B.PATNNAME like '%[患者姓名]%'");
				stringBuilder.AppendLine("Order by A.PRSCTIME,B.PATNNAME");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select A.HIRXNO AS 医保处方编号, B.PATNNAME AS 患者姓名, Case When B.GEND='1' Then '男'  When B.Gend='2' Then '女'  Else '其他' End AS 性别,B.PATNAGE AS 年龄,");
				stringBuilder.AppendLine(" A.PRSCTIME AS 开方时间,A.VALIENDTIME AS 有效截止时间, ");
				stringBuilder.AppendLine("A.FIXMEDINSNAME AS 定点医疗机构名称,B.MAINDIAGNAME AS 主诊断名称,A.RXTYPENAME AS 处方类别名称,A.LONGRXFLAG AS 长期处方标志,");
				stringBuilder.AppendLine("C.MEDLISTCODG AS 医疗目录编码,C.DRUGPRODNAME AS 药品商品名,C.DRUGGENNAME AS 药品通用名,C.DRUGDOSFORM AS 药品剂型,C.DRUGSPEC AS 药品规格,C.PRDRNAME AS 生厂厂家,");
				stringBuilder.AppendLine("C.FIXMEDINSHILISTID AS 定点医药机构目录编号,C.RXITEMTYPENAME AS 处方项目分类名称,C.TCMDRUGTYPENAME AS 中药类别名称,");
				stringBuilder.AppendLine("C.MEDNTYPENAME AS 药物类型,C.MAINMEDCFLAG AS 主要用药标志,C.URGTFLAG AS 加急标志,C.BASMEDNFLAG AS 基本药物标志,C.IMPDRUGFLAG AS 是否进口药品,");
				stringBuilder.AppendLine("C.MEDCWAYDSCR AS 用药途径描述,C.MEDCBEGNTIME AS 用药开始时间,C.MEDCENDTIME AS 用药结束时间,C.MEDCDAYS AS 用药天数,C.DRUGCNT AS 药品发药总量,");
				stringBuilder.AppendLine("C.DRUGDOSUNT AS 药品发药单位,C.SINDOSCNT AS 单次用量,C.SINDOSUNT AS 单次剂量单位,C.USEDFRQUNAME AS 使用频次名称,");
				stringBuilder.AppendLine("C.DRUGTOTLCNT AS 用药总量,C.DRUGTOTLCNTEMP AS 用药总量单位,C.HOSPAPPRFLAG AS 医院审批标志,");
				stringBuilder.AppendLine("B.MEDTYPE AS 医疗类别,B.OTPIPTFLAG AS 门诊住院标志,B.MAINDIAGCODE AS 主诊断代码,B.MAINDIAGNAME AS 主诊断名称,B.DISECODE AS 病种编码,B.DISENAME AS 病种名称,B.DISECONDDSCR AS 疾病病情描述,");
				stringBuilder.AppendLine("A.AUTHRXNO AS 医保处方授权编号,A.FIXMEDINSCODE AS 定点医疗机构编号,PRSCDEPTNAME AS 开方科室名称,");
				stringBuilder.AppendLine("C.HOSPPREPFLAG AS 院内制剂标志,C.RXITEMTYPECODE AS 处方项目分类代码,A.RXTYPECODE AS 处方类别编号,D.RXSIGNVERIFYSN as 处方签名验签流水号, D.RXCHKBIZSN 处方审核业务流水号,B.MAINDIAGCODE AS 主诊断代码 ");
				stringBuilder.AppendLine("From YBMed_RX_Main A  Inner Join YBMed_RX_JZXX B On A.HIRXNO=B.HIRXNO");
				stringBuilder.AppendLine("Inner Join YBMed_RX_Detail C On C.HIRXNO=A.HIRXNO");
				stringBuilder.AppendLine("Inner Join YBMed_RX_CheckUpLoad D On D.HIRXNO=A.HIRXNO");
				stringBuilder.AppendLine("Where   to_char(sysdate,'yyyy-MM-dd hh24:mm:ss') Between  A.PRSCTIME   and A.VALIENDTIME  ");
				stringBuilder.AppendLine("and 1=1  and B.PATNNAME like '%[患者姓名]%'");
				stringBuilder.AppendLine("Order by A.PRSCTIME,B.PATNNAME");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[患者姓名]", Name);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取处方为空";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool 电子处方线下(string 人员姓名, string 身份证号)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		DataSet dataSet = new DataSet();
		Hashtable hashtable = new Hashtable();
		string text = "";
		string text2 = "";
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-线下处方人员信息获取";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.Append("SELECT HIRXNO AS 医保处方号 FROM YBMED_YYBPAYINFO WHERE PSNNAME='[人员姓名]' AND MDTRTCERTNO='[身份证号]'");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
			text = text.Replace("[人员姓名]", 人员姓名);
			text = text.Replace("[身份证号]", 身份证号);
			dataSet = objAccesser.GetDataSet(text);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				LogHelper.WriteLog(text3, ErrorMsg);
				return false;
			}
			MDataKey.Clear();
			MDataKey.Add("[医保处方号]", dataSet.Tables[0].Rows[0]["医保处方号"].ToString());
			MDataKey.Add("[人员姓名]", 人员姓名);
			MDataKey.Add("[身份证号]", 身份证号);
			text3 = "YBRomens广东省医保-处方就诊信息姓名修改";
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Update YBMed_RX_JZXX Set PSN_CERTNO = '[身份证号]', PATNNAME = '[人员姓名]'  WHERE HIRXNO = '[医保处方号]' ");
			GetOpenSQL(text3, stringBuilder.ToString(), ref text);
			Replace_MDataKey(ref text);
			arrayList.Add(text);
			text3 += " 附加信息更新";
			if (!ExecMsql(text3, arrayList))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text3 + "异常：" + ex.Message;
			LogHelper.WriteLog(text3, ErrorMsg);
			return false;
		}
	}

	public bool GetMTSelDetail(string 条件选择)
	{
		string text = "美团补单记录-【" + 条件选择 + "】";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东银联POS-获取美团补单记录";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE WHEN C.LSH='' THEN '当前流水号不存在SUBFDH中' ELSE '正常单据' END, A.BILLNO AS 流水号,A.SETL_ID AS 结算ID,A.MDTRT_ID AS 就诊ID,A.PSN_NAME AS 人员姓名");
				stringBuilder.AppendLine("FROM YBMEDGDS_EXP A ");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMBALANCE B ON A.BILLNO=B.BILLNO AND A.BILLTYPE=B.BILLTYPE ");
				stringBuilder.AppendLine("LEFT JOIN SUBFHD C ON A.BILLNO=C.LSH AND A.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("WHERE BILLNO IN([条件选择]) AND A.SUBBH='[门店编号]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE WHEN C.LSH='' THEN '当前流水号不存在SUBFDH中' ELSE '正常单据' END, A.BILLNO AS 流水号,A.SETL_ID AS 结算ID,A.MDTRT_ID AS 就诊ID,A.PSN_NAME AS 人员姓名");
				stringBuilder.AppendLine("FROM YBMEDGDS_EXP A ");
				stringBuilder.AppendLine("LEFT JOIN YBMEDCOMBALANCE B ON A.BILLNO=B.BILLNO AND A.BILLTYPE=B.BILLTYPE ");
				stringBuilder.AppendLine("LEFT JOIN SUBFHD C ON A.BILLNO=C.LSH AND A.BILLTYPE=B.BILLTYPE");
				stringBuilder.AppendLine("WHERE BILLNO IN([条件选择]) AND A.SUBBH='[门店编号]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[条件选择]", 条件选择);
			dsReturn = objAccesser.GetDataSet(text2);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool GetPosSelDetail_广州(string BillNo)
	{
		string text = "POS销售记录-【" + BillNo + "】";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东银联POS-获取POS结算明细";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE TransactionType WHEN '0' THEN '消费' WHEN '1' THEN '退费' END  AS 交易类型,CASE PosType WHEN '0' THEN '传统' WHEN '1' THEN '智能' END AS POS类型, Amount AS 金额, BILLNO AS 流水号, SUBBH AS 门店编号,CardId AS 卡号,SettlementTime AS 结算时间,");
				stringBuilder.AppendLine("ReferenceNo AS 参考号,VouncherNo AS 交易凭证号,PosBillno 收银机流水号, GUID AS 内码  FROM YBMEDGDS_POSEXP WHERE BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND TransactionType='0' AND GUID NOT IN ( SELECT GUID FROM YBMEDGDS_POSEXP WHERE BILLNO='[单据编号]' AND  TransactionType='1' AND BILLTYPE='7') ORDER BY SettlementTime");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE TransactionType WHEN '0' THEN '消费' WHEN '1' THEN '退费' END  AS 交易类型,CASE PosType WHEN '0' THEN '传统' WHEN '1' THEN '智能' END AS POS类型, Amount AS 金额, BILLNO AS 流水号, SUBBH AS 门店编号,CardId AS 卡号,SettlementTime AS 结算时间,");
				stringBuilder.AppendLine("ReferenceNo AS 参考号,VouncherNo AS 交易凭证号,PosBillno 收银机流水号, GUID AS 内码  FROM YBMEDGDS_POSEXP WHERE BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND TransactionType='0' AND GUID NOT IN ( SELECT GUID FROM YBMEDGDS_POSEXP WHERE BILLNO='[单据编号]' AND  TransactionType='1' AND BILLTYPE='7') ORDER BY SettlementTime");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dsReturn = objAccesser.GetDataSet(text2);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool GetPosSelDetail_广州明细(string BillNo)
	{
		string text = "POS退费记录-【" + BillNo + "】";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-获取广东银联消费记录信息";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE TransactionType WHEN '0' THEN '消费' WHEN '1' THEN '退费' END  AS 交易类型,CASE PosType WHEN '0' THEN '传统' WHEN '1' THEN '智能' END AS POS类型, Amount AS 金额, BILLNO AS 流水号, SUBBH AS 门店编号,CardId AS 卡号,SettlementTime AS 结算时间,");
				stringBuilder.AppendLine("ReferenceNo AS 参考号,VouncherNo AS 交易凭证号,PosBillno 收银机流水号, GUID AS 内码  FROM YBMEDGDS_POSEXP WHERE BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND TransactionType='0' ORDER BY SettlementTime");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT CASE TransactionType WHEN '0' THEN '消费' WHEN '1' THEN '退费' END  AS 交易类型,CASE PosType WHEN '0' THEN '传统' WHEN '1' THEN '智能' END AS POS类型, Amount AS 金额, BILLNO AS 流水号, SUBBH AS 门店编号,CardId AS 卡号,SettlementTime AS 结算时间,");
				stringBuilder.AppendLine("ReferenceNo AS 参考号,VouncherNo AS 交易凭证号,PosBillno 收银机流水号, GUID AS 内码  FROM YBMEDGDS_POSEXP WHERE BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND TransactionType='0' ORDER BY SettlementTime");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dsReturn = objAccesser.GetDataSet(text2);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool Get_POS_SaveConsumption_江门梅州(string Billno, ref DataSet PosSet)
	{
		string text = "YBRomens广东省医保-获取江门梅州银联消费记录信息";
		ReturnHash.Clear();
		DataSet dataSet = new DataSet();
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		hashtable["单据编号"] = Billno;
		hashtable["门店编号"] = objLogInfo.OrgGuid;
		stringBuilder.AppendLine("SELECT traceNo AS 交易凭证号, \"date\" AS 原交易日期,refNo AS  系统参考号,sMerOrderNo AS 商户订单号 FROM YBMedGDS_POSConsumption WHERE SUBBH='[门店编号]' AND BILLNO='[单据编号]'");
		Hashtable hashtable2 = objAccesser.OpenSQL(text, stringBuilder.ToString());
		string text2 = hashtable2["SelectSQL"].ToString();
		if (!objAccesser.GetDataBySQL(text, hashtable, text2, ref dataSet))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			return false;
		}
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			ErrorMsg = "POS银联机器消费记录 获取为NULL值，不允医保刷卡！";
			return false;
		}
		if (dataSet.Tables[0].Rows.Count <= 0)
		{
			ErrorMsg = "POS银联机器消费记录 获取为空值，不允销售下单记账！";
			return false;
		}
		PosSet = dataSet.Copy();
		return true;
	}

	public bool Get_POS_SaveConsumption_珠海(string BillNo)
	{
		string text = "POS退费记录-【" + BillNo + "】";
		try
		{
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东珠海POS-获取POS退费明细";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT TRACENO AS 凭证号 ,REFNO AS 系统参考号,REFDATE AS 结算交易日期  FROM YBMedGDS_POSConsumption_ZH WHERE BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND BILLTYPE='5'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT TRACENO AS 凭证号 ,REFNO AS 系统参考号,REFDATE AS 结算交易日期  FROM YBMedGDS_POSConsumption_ZH WHERE BILLNO='[单据编号]' AND SUBBH='[门店编号]' AND BILLTYPE='5'");
			}
			text2 = stringBuilder.ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[单据编号]", BillNo);
			dsReturn = objAccesser.GetDataSet(text2);
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}

	public bool POS_SaveConsumption_江门梅州(Dictionary<string, string> CFKeyList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "YBRomens广东省医保-江门梅州保存银联POS交易记录";
		stringBuilder.Clear();
		stringBuilder.AppendLine("Insert Into YBMedGDS_POSConsumption ");
		stringBuilder.AppendLine(" (SUBBH,BILLNO,BILLTYPE,resMsg,merchantNo,terminalNo,amt,traceNo,refNo,out_trade_no,\"date\",\"time\",channelName,paymentVoucherNo,transChnName,cPsamId,szYBCardNo,sMerOrderNo,dctAmount,devInfo,appName,transId)");
		stringBuilder.AppendLine("Values ('[门店编号]','[单据编号]','[单据类型]','[错误信息]','[商户号]','[终端号]','[交易金额]','[凭证号]','[系统参考号]','[商户单号]','[交易日期]','[交易时间]',");
		stringBuilder.AppendLine("'[交易分类]','[付款凭证号]','[交易类型]','[PSAM卡号]','[社保卡号]','[商户订单号]','[优惠金额]','[机身号]','[应用名称]','[交易类型transId]')");
		if (!OpenQuery.ContainsKey(text2))
		{
			hashtable = objAccesser.OpenSQL(text2, stringBuilder.ToString());
			text = hashtable["SelectSQL"].ToString();
		}
		else
		{
			text = OpenQuery[text2];
		}
		DBUtils.Replace_MDataKey(CFKeyList, ref text);
		arrayList.Add(text);
		if (!DBUtils.ExecMsql(objAccesser, text2, arrayList))
		{
			ErrorMsg = DBUtils.ErrorMsg;
			return false;
		}
		htResult["OK"] = "1";
		return true;
	}

	public bool POS_SaveConsumption_广州(Dictionary<string, string> SaveKey)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "YBRomens广东省医保-广州银联保存POS交易记录";
		stringBuilder.Clear();
		stringBuilder.AppendLine("INSERT INTO YBMEDGDS_POSEXP(GUID,SUBBH,BILLNO,BILLTYPE,POSTYPE,TransactionType,TerminalId,MerchantId,CardId");
		stringBuilder.AppendLine(",Amount,SettlementTime,ReferenceNo,VouncherNo,PosBillno)");
		stringBuilder.AppendLine("VALUES('[内码]','[门店编号]','[单据编号]','[单据类型]','[POS类型]','[交易类型]','[终端号]','[商户号]','[卡号]'");
		stringBuilder.AppendLine(",'[金额]','[结算时间]','[参考号]','[交易凭证号]','[收银机流水号]')");
		text = stringBuilder.ToString();
		foreach (KeyValuePair<string, string> item in SaveKey)
		{
			text = text.Replace(item.Key, item.Value);
		}
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList(text2, arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		return true;
	}

	public bool POS_SaveConsumption_珠海(Dictionary<string, string> SaveKey)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string text = "";
		string text2 = "YBRomens广东省医保-珠海银联保存POS交易记录_新";
		stringBuilder.Clear();
		stringBuilder.AppendLine("INSERT INTO YBMedGDS_POSConsumption_ZH(SUBBH,BILLNO,BILLTYPE,RESCODE,RESMSG,TRANSTYPE,MERCHANNO,AMT,TRACENO,REFNO,REFDATE,REFTIME)");
		stringBuilder.AppendLine("VALUES('[门店编号]','[单据编号]','[单据类型]','[返回值]','[返回信息]','[交易类型]','[商户号]'");
		stringBuilder.AppendLine(",'[交易金额]','[凭证号]','[系统参考号]','[交易日期]','[交易时间]')");
		text = stringBuilder.ToString();
		foreach (KeyValuePair<string, string> item in SaveKey)
		{
			text = text.Replace(item.Key, item.Value);
		}
		text = text.Replace("[门店编号]", objLogInfo.OrgCode);
		arrayList.Add(text);
		if (!objAccesser.ExecArrayList(text2, arrayList))
		{
			ErrorMsg = objAccesser.ErrorMsg;
			LogHelper.WriteLog(text2, ErrorMsg);
			return false;
		}
		return true;
	}

	public bool 广州美团数据保存(DataTable DataSource)
	{
		ErrorMsg = "";
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		string RetDataSQL = "";
		string RetDataSQL2 = "";
		string text = "";
		MDataKey.Clear();
		text = "YBRomens广东省医保-美团数据删除";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Delete From YBMED_MT_3505 Where MT_BILLNO = '[美团流水号]' AND SUBBH='[门店编号]' ");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL);
		Replace_MDataKey(ref RetDataSQL);
		text = "YBRomens广东省医保-美团数据新增_NEW1";
		stringBuilder.Clear();
		if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
		{
		}
		stringBuilder.AppendLine("Insert Into YBMED_MT_3505 ");
		stringBuilder.AppendLine("(MT_BILLNO,SETL_ID,MDTRT_SN,PSN_NAME,PSN_NO,PSN_CERT_TYPE,CERTNO,SUBBH)");
		stringBuilder.AppendLine("Values ('[美团流水号]','[结算ID]','[就诊ID]','[人员姓名]','[人员编号]','[人员证件类型]','[身份证号]','[门店编号]')");
		GetOpenSQL(text, stringBuilder.ToString(), ref RetDataSQL2);
		Replace_MDataKey(ref RetDataSQL2);
		text = "美团数据新增";
		if (!DBUtils.LarTabSave(text, objAccesser, objLogInfo, objSystemProfile, DataSource, RetDataSQL, RetDataSQL2))
		{
			ErrorMsg = text + "失败：" + DBUtils.ErrorMsg;
			return false;
		}
		return true;
	}

	public bool 广州美团数据OMS查询(string 开始日期, string 结束日期)
	{
		string text = "广州美团数据OMS查询";
		try
		{
			DataSet dataSet = new DataSet();
			string text2 = "";
			Hashtable hashtable = new Hashtable();
			StringBuilder stringBuilder = new StringBuilder();
			OperationType = "YBRomens广东省医保-广州美团数据OMS查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT A.SETTLEMENTID AS 结算ID, A.VISITID 就诊ID,A.INSUREDPERSONNO AS 医保人员编号,A.billno AS 订单编号");
				stringBuilder.AppendLine("FROM ONLINE_YBXX A  LEFT JOIN SUBFHD B ON A.BILLNO=B.LSH");
				stringBuilder.AppendLine("WHERE B.SUBBH='[门店编号]' AND CONVERT(VARCHAR, A.BILLDATE, '23')  BETWEEN '[开始日期]' AND '[结束日期]'");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("SELECT A.SETTLEMENTID AS 结算ID, A.VISITID 就诊ID,A.INSUREDPERSONNO AS 医保人员编号,A.billno AS 订单编号");
				stringBuilder.AppendLine("FROM ONLINE_YBXX A  LEFT JOIN SUBFHD B ON A.BILLNO=B.LSH");
				stringBuilder.AppendLine("WHERE B.SUBBH='[门店编号]' AND  TO_CHAR(A.BILLDATE, 'YYYY-MM-DD') BETWEEN '[开始日期]' AND '[结束日期]'");
			}
			hashtable = objAccesser.OpenSQL(OperationType, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[开始日期]", 开始日期);
			text2 = text2.Replace("[结束日期]", 结束日期);
			dataSet = objAccesser.GetDataSet(text2);
			if (dataSet == null || dataSet.Tables.Count <= 0)
			{
				ErrorMsg = text + "获取上传记录为空";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				ErrorMsg = "医保目录未上传备案";
				LogHelper.WriteLog(OperationType, ErrorMsg);
				return false;
			}
			ReturnHash["OK"] = "1";
			ReturnHash["Data"] = dataSet.Copy();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = text + "异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			return false;
		}
	}
}
