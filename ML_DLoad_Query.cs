using System;
using System.Collections;
using System.Data;
using System.Text;
using Drug.AppInterface;
using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class ML_DLoad_Query
{
	public static string ErrorMsg = "";

	public static DataTable 目录下载查询类型()
	{
		DataTable dataTable = DataTableUtils.CreateDT("目录查询类型", "DisplayMember,ValueMember");
		DataTableUtils.AddRow(dataTable, "西药中成药目录_1301", "1301");
		DataTableUtils.AddRow(dataTable, "中药饮片目录_1302", "1302");
		DataTableUtils.AddRow(dataTable, "制剂目录_1303", "1303");
		DataTableUtils.AddRow(dataTable, "民族药品目录_1304", "1304");
		DataTableUtils.AddRow(dataTable, "服务项目目录_1305", "1305");
		DataTableUtils.AddRow(dataTable, "耗材目录_1306", "1306");
		DataTableUtils.AddRow(dataTable, "疾病与诊断目录_1307", "1307");
		DataTableUtils.AddRow(dataTable, "慢特病种目录_1309", "1309");
		DataTableUtils.AddRow(dataTable, "病种付费病种目录_1310", "1310");
		DataTableUtils.AddRow(dataTable, "医保目录(中心)_1312", "1312");
		DataTableUtils.AddRow(dataTable, "中医疾病目录_1314", "1314");
		DataTableUtils.AddRow(dataTable, "中医症候目录_1315", "1315");
		DataTableUtils.AddRow(dataTable, "医疗目录与医保目录匹配_1316", "1316");
		DataTableUtils.AddRow(dataTable, "目录匹配(ERP与国家码)_1317", "1317");
		DataTableUtils.AddRow(dataTable, "目录限价信息_1318", "1318");
		DataTableUtils.AddRow(dataTable, "目录先自付比例_1319", "1319");
		return dataTable;
	}

	private static DataSet GetMLRecord(string FOprName, IDBAccesser objAccesser, string DataSQL, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		DataSQL = DataSQL.Replace("[起始序号]", 起始序号);
		DataSQL = DataSQL.Replace("[开始序号]", 起始序号);
		DataSQL = DataSQL.Replace("[结束序号]", 结束序号);
		DataSQL = DataSQL.Replace("[查询条件]", 查询条件);
		try
		{
			DataSet dataSet = objAccesser.GetDataSet(DataSQL);
			RetValue = true;
			return dataSet;
		}
		catch (Exception ex)
		{
			ErrorMsg = FOprName + "异常：" + ex.Message;
			LogHelper.WriteLog(FOprName, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 西药中成药目录_1301(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "西药中成药目录_1301查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-西药中成药目录_1301查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select YLMLBM AS 医疗目录编码,YPSPM AS 药品商品名,TYMBH AS 通用名编号,YPTYM AS 药品通用名,HXMC AS 化学名称,BM AS 别名,YWMC AS 英文名称,");
			stringBuilder.AppendLine("ZCMC AS 注册名称,YJBWM AS 药监本位码,YPJX AS 药品剂型,YPJXMC AS 药品剂型名称,YPLB AS 药品类别,YPGG AS 药品规格,");
			stringBuilder.AppendLine("ZCJX AS 注册剂型,ZCGG AS 注册规格,MCYL AS 每次用量,SYPC AS 使用频次,");
			stringBuilder.AppendLine("GJYPBH AS 国家药品编号,YF AS 用法,ZCYBZ AS 中成药标志,SCDLB AS 生产地类别,SCDLBMC AS 生产地类别名称,");
			stringBuilder.AppendLine("JJDWLX AS 计价单位类型,FCFYBZ AS 非处方药标志,FCFYBZMC AS 非处方药标志名称,BZCZ AS 包装材质,BZGG AS 包装规格,BZSL AS 包装数量,");
			stringBuilder.AppendLine("GYTJ AS 给药途径,KSRQ AS 开始日期,JSRQ AS 结束日期,ZXSYDW AS 最小使用单位");
			stringBuilder.AppendLine(",ZXXSDW AS 最小销售单位,ZXJLDW AS 最小计量单位,ZXBZSL AS 最小包装数量,ZXBZDW AS 最小包装单位,ZXZJDW AS 最小制剂单位,");
			stringBuilder.AppendLine("ZXBZDWMC AS 最小包装单位名称,ZXZJDWMC AS 最小制剂单位名称,ZHB AS 转换比");
			stringBuilder.AppendLine(",YPYXQ AS 药品有效期,ZXJJDW AS 最小计价单位,WBZJM AS 五笔助记码,PYZJM AS 拼音助记码,FBZCJ AS 分包装厂家,");
			stringBuilder.AppendLine("SCQYBH AS 生产企业编号,SCQYMC AS 生产企业名称,TSXJYPBZ AS 特殊限价药品标志");
			stringBuilder.AppendLine(",TSYPBZ AS 特殊药品标志,XZSYFW AS 限制使用范围,XZSYBZ AS 限制使用标志,");
			stringBuilder.AppendLine("YPZCZH AS 药品注册证号,YPZCZHKSRQ AS 药品注册证号开始日期,YPZCZHJSRQ AS 药品注册证号结束日期,PZWH AS 批准文号,PZWHKSRQ AS 批准文号开始日期");
			stringBuilder.AppendLine(",PZWHJSRQ AS 批准文号结束日期,JBYWBZMC AS 基本药物标志名称,JBYWBZ AS 基本药物标志");
			stringBuilder.AppendLine(",ZZSDZYPBZ AS 增值税调整药品标志,ZZSDZYPMC AS 增值税调整药品名称,");
			stringBuilder.AppendLine("YBTPYPBZ AS 医保谈判药品标志,YBTPYPMC AS 医保谈判药品名称,WJWYPBM AS 卫健委药品编码,BZ AS 备注,YXBZ AS 有效标志");
			stringBuilder.AppendLine(",WYJLH AS 唯一记录号,SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号,BBMC AS 版本名称,");
			stringBuilder.AppendLine("ETYY AS 儿童用药,GSMC AS 公司名称,JXQY AS 经销企业,JXQYLXR AS 经销企业联系人,");
			stringBuilder.AppendLine("GJYBYPMLJX AS 国家医保药品目录剂型,GJYBYPMLJYLBS AS 国家医保药品目录甲乙类标识");
			stringBuilder.AppendLine("From YBMedGDS_XYZCYML  Inner Join (Select Row_Number ()Over ( Order By YLMLBM ) RN, YLMLBM as Code From YBMedGDS_XYZCYML  ) B ");
			stringBuilder.AppendLine("on YLMLBM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by YLMLBM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 中药饮片目录_1302(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "中药饮片目录_1302查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-中药饮片目录_1302查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select  YLMLBM AS 医疗目录编码,DWYMC AS 单味药名称,YCMC AS 药材名称,DFFBZ AS 单复方标志,");
			stringBuilder.AppendLine("KSRQ AS 开始日期,JSRQ AS 结束日期,YXBZ AS 有效标志,WYJLH AS 唯一记录号,SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_ZYYPML Inner Join (Select Row_Number ()Over ( Order By YLMLBM ) RN, YLMLBM as Code From YBMedGDS_ZYYPML  ) B ");
			stringBuilder.AppendLine("on YLMLBM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by YLMLBM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 制剂目录_1303(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "制剂目录_1303查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-制剂目录_1303查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select YLMLBM AS 医疗目录编码,YPSPM AS 药品商品名,BM AS 别名,YWMC AS 英文名称,JX AS 剂型,JXMC AS 剂型名称,ZCJX AS 注册剂型");
			stringBuilder.AppendLine(",YPGG AS 药品规格,YPGGDM AS 药品规格代码,ZCGG AS 注册规格,ZCGGDM AS 注册规格代码,YPLB AS 药品类别,YPLBMC AS 药品类别名称,FCFYBZ AS 非处方药标志,FCFYBZMC AS 非处方药标志名称,");
			stringBuilder.AppendLine("BZCZMC AS 包装材质名称,BZGG AS 包装规格,BZSL AS 包装数量,ZXSYDW AS 最小使用单位,ZXXSDW AS 最小销售单位,ZXJLDW AS 最小计量单位,ZXBZSL AS 最小包装数量");
			stringBuilder.AppendLine(",ZXBZDW AS 最小包装单位,ZXZJDW AS 最小制剂单位,ZXZJDWMC AS 最小制剂单位名称,YPYXQ AS 药品有效期,ZXJJDW AS 最小计价单位,");
			stringBuilder.AppendLine("SCQYBH AS 生产企业编号,SCQYMC AS 生产企业名称,SCQYDZ AS 生产企业地址,TSXJYPBZ AS 特殊限价药品标志,PZWH AS 批准文号,PZWHKSRQ AS 批准文号开始日期,PZWHJSRQ AS 批准文号结束日期,YPZCZH AS 药品注册证号");
			stringBuilder.AppendLine(",YPZCZHKSRQ AS 药品注册证号开始日期,YPZCZHJSRQ AS 药品注册证号结束日期,ZHB AS 转换比,ZXBZDWMC AS 最小包装单位名称,ZCMC AS 注册名称,");
			stringBuilder.AppendLine("GJYBYPMLBH AS 国家医保药品目录编号,ZZSDZYPBZ AS 增值税调整药品标志,YXBZ AS 有效标志,KSSJ AS 开始时间,JSSJ AS 结束时间,WYJLH AS 唯一记录号,SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号");
			stringBuilder.AppendLine(",BBMC AS 版本名称,ZZJXKZH AS 自制剂许可证号,ETYY AS 儿童用药,LNHZYY AS 老年患者用药,YLJGLXRXM AS 医疗机构联系人姓名,YLJGLXRDH AS 医疗机构联系人电话");
			stringBuilder.AppendLine("From YBMedGDS_ZJML  Inner Join (Select Row_Number ()Over ( Order By YLMLBM ) RN, YLMLBM as Code From YBMedGDS_ZJML  ) B ");
			stringBuilder.AppendLine("on YLMLBM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by YLMLBM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 民族药品目录_1304(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "民族药品目录_1304查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-民族药品目录_1304查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select MED_LIST_CODG AS 医疗目录编码,DRUG_PRODNAME AS 药品商品名,GENNAME_CODG AS 通用名编号,DRUG_GENNAME AS 药品通用名,ETHDRUG_TYPE AS 民族药种类,CHEMNAME AS 化学名称,ALIS AS 别名");
			stringBuilder.AppendLine(",ENG_NAME AS 英文名称,DOSFORM AS 剂型,EACH_DOS AS 每次用量,USED_FRQU AS 使用频次,NAT_DRUG_NO AS 国家药品编号,USED_MTD AS 用法,ING AS 成分,CHRT AS 性状");
			stringBuilder.AppendLine(",DEFS AS 不良反应,TABO AS 禁忌,MNAN AS 注意事项,STOG AS 贮藏,DRUG_SPEC AS 药品规格,PRCUNT_TYPE AS 计价单位类型,OTC_FLAG AS 非处方药标志,PACMATL AS 包装材质");
			stringBuilder.AppendLine(",PACSPEC AS 包装规格,MIN_USEUNT AS 最小使用单位,MIN_SALUNT AS 最小销售单位,MANL AS 说明书,RUTE AS 给药途径,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,PHAM_TYPE AS 药理分类");
			stringBuilder.AppendLine(",MEMO AS 备注,PAC_CNT AS 包装数量,MIN_UNT AS 最小计量单位,MIN_PAC_CNT AS 最小包装数量,MIN_PACUNT AS 最小包装单位,MIN_PREPUNT AS 最小制剂单位,DRUG_EXPY AS 药品有效期,EFCC_ATD AS 功能主治");
			stringBuilder.AppendLine(",MIN_PRCUNT AS 最小计价单位,WUBI AS 五笔助记码,PINYIN AS 拼音助记码,VALI_FLAG AS 有效标志,RID AS 唯一记录号,CRTE_TIME AS 数据创建时间,UPDT_TIME AS 数据更新时间,CRTER_ID AS 创建人");
			stringBuilder.AppendLine(",CRTER_NAME AS 创建人姓名,CRTE_OPTINS_NO AS 创建经办机构,OPTER_ID AS 经办人,OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,VER AS 版本号");
			stringBuilder.AppendLine("From YBMedGDS_MZYPML  Inner Join (Select Row_Number ()Over ( Order By MED_LIST_CODG ) RN, MED_LIST_CODG as Code From YBMedGDS_MZYPML  ) B ");
			stringBuilder.AppendLine("on MED_LIST_CODG =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
			stringBuilder.AppendLine("Order by MED_LIST_CODG");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 服务项目目录_1305(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "服务项目目录_1305查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-服务项目目录_1305查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select FWXMLB AS 服务项目类别, YLMLBM AS 医疗目录编码,YLFWXMMC AS 医疗服务项目名称,JJDW AS 计价单位,JJDWMC AS 计价单位名称,YXBZ AS 有效标志,");
			stringBuilder.AppendLine("KSRQ AS 开始日期,JSRQ AS 结束日期,");
			stringBuilder.AppendLine("WYJLH AS 唯一记录号,BBH AS 版本号,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_FWXMML Inner Join (Select Row_Number ()Over ( Order By YLMLBM ) RN, YLMLBM as Code From YBMedGDS_FWXMML  ) B ");
			stringBuilder.AppendLine("on YLMLBM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by YLMLBM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 耗材目录_1306(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "耗材目录_1306查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-耗材目录_1306查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select YLMLBM AS 医疗目录编码,HCMC AS 耗材名称,YLQXWYBSM AS 医疗器械唯一标识码,YBTYMDM AS 医保通用名代码,YBTYM AS 医保通用名,CPXH AS 产品型号,GGDM AS 规格代码");
			stringBuilder.AppendLine(",GG AS 规格,HCFL AS 耗材分类,GGXH AS 规格型号,CZDM AS 材质代码,HCCZ AS 耗材材质,BZGG AS 包装规格,BZSL AS 包装数量,CPBZCZ AS 产品包装材质");
			stringBuilder.AppendLine(",BZDW AS 包装单位,CPZHB AS 产品转换比,ZXSYDW AS 最小使用单位,SCDLB AS 生产地类别,SCDLBMC AS 生产地类别名称,CPBZ AS 产品标准,CPYXQ AS 产品有效期,XNJGYZC AS 性能结构与组成");
			stringBuilder.AppendLine(",SYFW AS 适用范围,CPSYFF AS 产品使用方法,CPTPBH AS 产品图片编号,CPZLBZ AS 产品质量标准,SMS AS 说明书,QTZMCL AS 其他证明材料,ZJZYBZ AS 专机专用标志,ZJMC AS 专机名称");
			stringBuilder.AppendLine(",ZTMC AS 组套名称,JTBZ AS 机套标志,XZSYBZ AS 限制使用标志,YBXYFW AS 医保限用范围,ZXXSDW AS 最小销售单位,GZHCBZ AS 高值耗材标志,YYCLFLDM AS 医用材料分类代码,ZRCLHRTQGBZ AS 植入材料和人体器官标志");
			stringBuilder.AppendLine(",MJBZ AS 灭菌标志,MJBZMC AS 灭菌标志名称,ZRHJRLBZ AS 植入或介入类标志,ZRHJRLMC AS 植入或介入类名称,YCXSYBZ AS 一次性使用标志,YCXSYBZMC AS 一次性使用标志名称,ZCBARMC AS 注册备案人名称,KSRQ AS 开始日期");
			stringBuilder.AppendLine(",JSRQ AS 结束日期,YLQXGLLB AS 医疗器械管理类别,YLQXGLLBMC AS 医疗器械管理类别名称,ZCBAH AS 注册备案号,ZCBACPMC AS 注册备案产品名称,JGJZC AS 结构及组成,QTNR AS 其他内容,PZRQ AS 批准日期");
			stringBuilder.AppendLine(",ZCBARZS AS 注册备案人住所,ZCZYXQKSSJ AS 注册证有效期开始时间,ZCZYXQJSSJ AS 注册证有效期结束时间,SCQYBH AS 生产企业编号,SCQYMC AS 生产企业名称,SCDZ AS 生产地址,DLRQY AS 代理人企业,DLRQYDZ AS 代理人企业地址");
			stringBuilder.AppendLine(",SCGHDQ AS 生产国或地区,SHFWJG AS 售后服务机构,ZCHBAZDZDA AS 注册或备案证电子档案,CPYX AS 产品影像,YXBZ AS 有效标志,WYJLH AS 唯一记录号,BBH AS 版本号,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_HCML Inner Join (Select Row_Number ()Over ( Order By YLMLBM ) RN, YLMLBM as Code From YBMedGDS_HCML  ) B ");
			stringBuilder.AppendLine("on YLMLBM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by YLMLBM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 疾病与诊断目录_1307(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "疾病与诊断目录_1307查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-疾病与诊断目录_1307查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select XYJBZDID AS 西医疾病诊断ID,Z AS 章,ZDMFW AS 章代码范围,ZMC AS 章名称,JDMFW AS 节代码范围,JMC AS 节名称,LMDM AS 类目代码");
			stringBuilder.AppendLine(",LMMC AS 类目名称,YMDM AS 亚目代码,YMMC AS 亚目名称,ZDDM AS 诊断代码,ZDMC AS 诊断名称,SYBJ AS 使用标记,GBBZDDM AS 国标版诊断代码,GBBZDMC AS 国标版诊断名称");
			stringBuilder.AppendLine(",LCBZDDM AS 临床版诊断代码,LCBZDMC AS 临床版诊断名称,BZ AS 备注,YXBZ AS 有效标志,WYJLH AS 唯一记录号,SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号");
			stringBuilder.AppendLine(",BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_JBZDML Inner Join (Select Row_Number ()Over ( Order By ZDDM ) RN, ZDDM as Code From YBMedGDS_JBZDML  ) B ");
			stringBuilder.AppendLine("on ZDDM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by ZDDM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 慢特病种目录_1309(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "慢特病种目录_1309查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-慢特病种目录_1309查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select MMMTBZDLDM AS 门慢门特病种大类代码,MTBZDLMC AS 慢特病种大类名称,MTBZXFLMC AS 慢特病种细分类名称,");
			stringBuilder.AppendLine("MTBZMLDM AS 慢特病种目录代码,MMMTBZMC AS 门慢门特病种名称,");
			stringBuilder.AppendLine("YBQH AS 医保区划,BZ AS 备注,YXBZ AS 有效标志,WYJLH AS 唯一记录号,");
			stringBuilder.AppendLine("SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_MTBZML Inner Join (Select Row_Number ()Over ( Order By MTBZMLDM ) RN, MTBZMLDM as Code From YBMedGDS_MTBZML  ) B ");
			stringBuilder.AppendLine("on MTBZMLDM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by MTBZMLDM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 病种付费病种目录_1310(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "病种付费病种目录_1310查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-病种付费病种目录_1310查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select BZJSMLID AS 病种结算目录ID,ABZJSBZMLDM AS 按病种结算病种目录代码,ABZJSBZMC AS 按病种结算病种名称,");
			stringBuilder.AppendLine("XDSSCZDM AS 限定手术操作代码,XDSSCZMC AS 限定手术操作名称,YXBZ AS 有效标志,WYJLH AS 唯一记录号");
			stringBuilder.AppendLine(",SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号,BZNH AS 病种内涵,BZ AS 备注,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_BZFFBZML Inner Join (Select Row_Number ()Over ( Order By ABZJSBZMLDM ) RN, ABZJSBZMLDM as Code From YBMedGDS_BZFFBZML  ) B ");
			stringBuilder.AppendLine("on ABZJSBZMLDM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by ABZJSBZMLDM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 医保目录中心_1312(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "医保目录中心_1312查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-医保目录中心_1312查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select HILIST_CODE AS 医保目录编码,HILIST_NAME AS 医保目录名称,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,MED_CHRGITM_TYPE AS 医疗收费项目类别,CHRGITM_LV AS 收费项目等级");
			stringBuilder.AppendLine(",LMT_USED_FLAG AS 限制使用标志,LIST_TYPE AS 目录类别,MED_USE_FLAG AS 医疗使用标志,MATN_USED_FLAG AS 生育使用标志,HILIST_USE_TYPE AS 医保目录使用类别,LMT_CPND_TYPE AS 限复方使用类型,WUBI AS 五笔助记码,PINYIN AS 拼音助记码");
			stringBuilder.AppendLine(",MEMO AS 备注,VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构");
			stringBuilder.AppendLine(",OPTER_ID AS 经办人,OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,POOLAREA_NO AS 统筹区");
			stringBuilder.AppendLine("From YBMedGDS_YBML  Inner Join (Select Row_Number ()Over ( Order By HILIST_CODE ) RN, HILIST_CODE as Code From YBMedGDS_YBML  ) B ");
			stringBuilder.AppendLine("on HILIST_CODE =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by HILIST_CODE");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 中医疾病目录_1314(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "中医疾病目录_1314查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-中医疾病目录_1314查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select ZYJBZDID AS 中医疾病诊断ID,KBLMDM AS 科别类目代码,KBLMMC AS 科别类目名称,ZKXTFLMDM AS 专科系统分类目代码,ZKXTFLMMC AS 专科系统分类目名称,");
			stringBuilder.AppendLine("JBFLDM AS 疾病分类代码,JBFLMC AS 疾病分类名称,BZ AS 备注,YXBZ AS 有效标志,WYJLH AS 唯一记录号,SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,");
			stringBuilder.AppendLine("BBH AS 版本号,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_ZYJBML  Inner Join (Select Row_Number ()Over ( Order By JBFLDM ) RN, JBFLDM as Code From YBMedGDS_ZYJBML  ) B ");
			stringBuilder.AppendLine("on JBFLDM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by JBFLDM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 中医症候目录_1315(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "中医症候目录_1315查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-中医症候目录_1315查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase) || objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
			}
			stringBuilder.AppendLine("Select ZYZHID AS 中医证候ID,ZHLMDM AS 证候类目代码,ZHLMMC AS 证候类目名称,ZHSXDM AS 证候属性代码,ZHSX AS 证候属性,ZHFLDM AS 证候分类代码,ZHFLMC AS 证候分类名称");
			stringBuilder.AppendLine(",BZ AS 备注,YXBZ AS 有效标志,WYJLH AS 唯一记录号,SJCJSJ AS 数据创建时间,SJGXSJ AS 数据更新时间,BBH AS 版本号,BBMC AS 版本名称");
			stringBuilder.AppendLine("From YBMedGDS_ZYZHML Inner Join (Select Row_Number ()Over ( Order By ZHFLDM ) RN, ZHFLDM as Code From YBMedGDS_ZYZHML  ) B ");
			stringBuilder.AppendLine("on ZHFLDM =B.Code");
			stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] Order by ZHFLDM");
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 医疗目录与医保目录匹配_1316(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "医疗目录与医保目录匹配_1316查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-医疗目录与医保目录匹配_1316查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select   MED_LIST_CODG AS 医疗目录编码,HILIST_CODE AS 医保目录编码,LIST_TYPE AS 目录类别,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,MEMO AS 备注");
				stringBuilder.AppendLine(",VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构,OPTER_ID AS 经办人");
				stringBuilder.AppendLine(",OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLPP Inner Join (Select Row_Number ()Over ( Order By MED_LIST_CODG,HILIST_CODE ) RN, MED_LIST_CODG+'_'+HILIST_CODE  as Code From YBMedGDS_MLPP  ) B ");
				stringBuilder.AppendLine("on MED_LIST_CODG+'_'+HILIST_CODE =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by MED_LIST_CODG,HILIST_CODE,INSU_ADMDVS");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select   MED_LIST_CODG AS 医疗目录编码,HILIST_CODE AS 医保目录编码,LIST_TYPE AS 目录类别,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,MEMO AS 备注");
				stringBuilder.AppendLine(",VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构,OPTER_ID AS 经办人");
				stringBuilder.AppendLine(",OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLPP Inner Join (Select Row_Number ()Over ( Order By MED_LIST_CODG,HILIST_CODE ) RN, MED_LIST_CODG||'_'||HILIST_CODE  as Code From YBMedGDS_MLPP  ) B ");
				stringBuilder.AppendLine("on MED_LIST_CODG||'_'||HILIST_CODE =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by MED_LIST_CODG,HILIST_CODE,INSU_ADMDVS");
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 目录匹配ERP与国家码_1317(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "目录匹配ERP与国家码_1317查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-目录匹配ERP与国家码_1317查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select FIXMEDINS_CODE AS 定点医药机构编号,MEDINS_LIST_CODG AS 定点医药机构目录编号,MEDINS_LIST_NAME AS 定点医药机构目录名称,INSU_ADMDVS AS 参保机构医保区划,LIST_TYPE AS 目录类别,MED_LIST_CODG AS 医疗目录编码,BEGNDATE AS 开始日期");
				stringBuilder.AppendLine(",ENDDATE AS 结束日期,APRVNO AS 批准文号,DOSFORM AS 剂型,EXCT_CONT AS 除外内容,ITEM_CONT AS 项目内涵,PRCUNT AS 计价单位,SPEC AS 规格,PACSPEC AS 包装规格");
				stringBuilder.AppendLine(",MEMO AS 备注,VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构");
				stringBuilder.AppendLine(",OPTER_ID AS 经办人,OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLPPCX  Inner Join (Select Row_Number ()Over ( Order By FIXMEDINS_CODE,MEDINS_LIST_CODG ) RN, FIXMEDINS_CODE+'_'+MEDINS_LIST_CODG  as Code From YBMedGDS_MLPPCX  ) B ");
				stringBuilder.AppendLine("on FIXMEDINS_CODE+'_'+MEDINS_LIST_CODG =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by FIXMEDINS_CODE,MEDINS_LIST_CODG");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select FIXMEDINS_CODE AS 定点医药机构编号,MEDINS_LIST_CODG AS 定点医药机构目录编号,MEDINS_LIST_NAME AS 定点医药机构目录名称,INSU_ADMDVS AS 参保机构医保区划,LIST_TYPE AS 目录类别,MED_LIST_CODG AS 医疗目录编码,BEGNDATE AS 开始日期");
				stringBuilder.AppendLine(",ENDDATE AS 结束日期,APRVNO AS 批准文号,DOSFORM AS 剂型,EXCT_CONT AS 除外内容,ITEM_CONT AS 项目内涵,PRCUNT AS 计价单位,SPEC AS 规格,PACSPEC AS 包装规格");
				stringBuilder.AppendLine(",MEMO AS 备注,VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构");
				stringBuilder.AppendLine(",OPTER_ID AS 经办人,OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLPPCX  Inner Join (Select Row_Number ()Over ( Order By FIXMEDINS_CODE,MEDINS_LIST_CODG ) RN, FIXMEDINS_CODE||'_'||MEDINS_LIST_CODG  as Code From YBMedGDS_MLPPCX  ) B ");
				stringBuilder.AppendLine("on FIXMEDINS_CODE||'_'||MEDINS_LIST_CODG =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by FIXMEDINS_CODE,MEDINS_LIST_CODG");
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 目录限价信息_1318(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "目录限价信息_1318查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-目录限价信息_1318查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select HILIST_CODE AS 医保目录编码,HILIST_LMTPRIC_TYPE AS 医保目录限价类型,OVERLMT_DSPO_WAY AS 医保目录超限处理方式,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,HILIST_PRIC_UPLMT_AMT AS 医保目录定价上限金额");
				stringBuilder.AppendLine(",VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构,OPTER_ID AS 经办人");
				stringBuilder.AppendLine(",OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,TABNAME AS 表名,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLXJXX Inner Join (Select Row_Number ()Over ( Order By HILIST_CODE ) RN, HILIST_CODE  as Code From YBMedGDS_MLXJXX  ) B ");
				stringBuilder.AppendLine("on HILIST_CODE =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by HILIST_CODE");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select HILIST_CODE AS 医保目录编码,HILIST_LMTPRIC_TYPE AS 医保目录限价类型,OVERLMT_DSPO_WAY AS 医保目录超限处理方式,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,HILIST_PRIC_UPLMT_AMT AS 医保目录定价上限金额");
				stringBuilder.AppendLine(",VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构,OPTER_ID AS 经办人");
				stringBuilder.AppendLine(",OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,TABNAME AS 表名,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLXJXX Inner Join (Select Row_Number ()Over ( Order By HILIST_CODE ) RN, HILIST_CODE  as Code From YBMedGDS_MLXJXX  ) B ");
				stringBuilder.AppendLine("on HILIST_CODE =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by HILIST_CODE");
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	private static DataSet 目录先自付比例_1319(IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		string text = "目录先自付比例_1319查询";
		string text2 = "";
		Hashtable hashtable = new Hashtable();
		StringBuilder stringBuilder = new StringBuilder();
		string text3 = "";
		try
		{
			text3 = "YBRomens广东省医保-目录先自付比例_1319查询";
			stringBuilder.Clear();
			if (objSystemProfile.ClientDBType.Equals("SqlServer", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select HILIST_CODE AS 医保目录编码,SELFPAY_PROP_PSN_TYPE AS 医保目录自付比例人员类别,SELFPAY_PROP_TYPE AS 目录自付比例类别,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,SELFPAY_PROP AS 自付比例");
				stringBuilder.AppendLine(",VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构,OPTER_ID AS 经办人");
				stringBuilder.AppendLine(",OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,TABNAME AS 表名,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLXZFBL Inner Join (Select Row_Number ()Over ( Order By HILIST_CODE ) RN, HILIST_CODE  as Code From YBMedGDS_MLXZFBL  ) B ");
				stringBuilder.AppendLine("on HILIST_CODE =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by HILIST_CODE");
			}
			else if (objSystemProfile.ClientDBType.Equals("Oracle", StringComparison.InvariantCultureIgnoreCase))
			{
				stringBuilder.AppendLine("Select HILIST_CODE AS 医保目录编码,SELFPAY_PROP_PSN_TYPE AS 医保目录自付比例人员类别,SELFPAY_PROP_TYPE AS 目录自付比例类别,INSU_ADMDVS AS 参保机构医保区划,BEGNDATE AS 开始日期,ENDDATE AS 结束日期,SELFPAY_PROP AS 自付比例");
				stringBuilder.AppendLine(",VALI_FLAG AS 有效标志,RID AS 唯一记录号,UPDT_TIME AS 更新时间,CRTER_ID AS 创建人,CRTER_NAME AS 创建人姓名,CRTE_TIME AS 创建时间,CRTE_OPTINS_NO AS 创建机构,OPTER_ID AS 经办人");
				stringBuilder.AppendLine(",OPTER_NAME AS 经办人姓名,OPT_TIME AS 经办时间,OPTINS_NO AS 经办机构,TABNAME AS 表名,POOLAREA_NO AS 统筹区");
				stringBuilder.AppendLine("From YBMedGDS_MLXZFBL Inner Join (Select Row_Number ()Over ( Order By HILIST_CODE ) RN, HILIST_CODE  as Code From YBMedGDS_MLXZFBL  ) B ");
				stringBuilder.AppendLine("on HILIST_CODE =B.Code");
				stringBuilder.AppendLine("Where B.RN between  [开始序号] and [结束序号] ");
				stringBuilder.AppendLine("Order by HILIST_CODE");
			}
			hashtable = objAccesser.OpenSQL(text3, stringBuilder.ToString());
			text2 = hashtable["SelectSQL"].ToString();
			text2 = text2.Replace("[组织机构内码]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编号]", objLogInfo.OrgCode);
			text2 = text2.Replace("[门店编码]", objLogInfo.OrgCode);
			return GetMLRecord(text3, objAccesser, text2, 起始序号, 结束序号, 查询条件, ref RetValue);
		}
		catch (Exception ex)
		{
			ErrorMsg = text + " 异常：" + ex.Message;
			LogHelper.WriteLog(text, ErrorMsg);
			RetValue = false;
			return null;
		}
	}

	public static DataSet 中心目录查询(string QueryCode, string QueryName, IDBAccesser objAccesser, ISystemProfile objSystemProfile, ILogInfo objLogInfo, string 起始序号, string 结束序号, string 查询条件, ref bool RetValue)
	{
		switch (QueryCode)
		{
		case "1301":
			return 西药中成药目录_1301(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1302":
			return 中药饮片目录_1302(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1303":
			return 制剂目录_1303(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1304":
			return 民族药品目录_1304(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1305":
			return 服务项目目录_1305(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1306":
			return 耗材目录_1306(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1307":
			return 疾病与诊断目录_1307(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1309":
			return 慢特病种目录_1309(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1310":
			return 病种付费病种目录_1310(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1312":
			return 医保目录中心_1312(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1314":
			return 中医疾病目录_1314(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1315":
			return 中医症候目录_1315(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1316":
			return 医疗目录与医保目录匹配_1316(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1317":
			return 目录匹配ERP与国家码_1317(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1318":
			return 目录限价信息_1318(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		case "1319":
			return 目录先自付比例_1319(objAccesser, objSystemProfile, objLogInfo, 起始序号, 结束序号, 查询条件, ref RetValue);
		default:
			RetValue = false;
			return null;
		}
	}
}
