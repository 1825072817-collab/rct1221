using Drug.Insurance.Common;

namespace Drug.AppWin.Insurance;

public class DataSql_Config2 : DataSql_ConfigBase
{
	private static DataSql_Config2 instance;

	private static object lockResource = new object();

	private DataSql_Config2()
	{
	}

	public static DataSql_Config2 GetInstance()
	{
		if (instance == null)
		{
			lock (lockResource)
			{
				if (instance == null)
				{
					instance = new DataSql_Config2();
				}
			}
		}
		return instance;
	}
}
