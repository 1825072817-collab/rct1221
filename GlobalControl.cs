using Drug.AppUtils;

namespace Drug.AppWin.Insurance;

public class GlobalControl
{
	public static bool StdVersion = true;

	public static string LimitDate = "2028-9-20";

	public static bool InOutFlag = true;

	public static bool QCImportFlag = true;

	public static bool MLUpLoadFlag = false;

	public static bool RXFlag = true;

	public static bool JSListFlag = true;

	public static bool NegFlag = false;

	public static bool 医执人员信息查询_5102 = false;

	public static bool 单笔结算查询 = false;

	public static bool YXQ_Check()
	{
		if (!StdVersion && !RomensLicense.CheckYXQ("1", LimitDate))
		{
			return false;
		}
		return true;
	}
}
