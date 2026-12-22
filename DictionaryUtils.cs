using System.Data;

namespace Drug.AppWin.Insurance;

public class DictionaryUtils
{
	public static DataTable ZYDictionary(DataTable DataSource, string ZYCaption, string ZYField, DataSet DicData)
	{
		DataRow[] array = null;
		DataTable dataTable = DataSource.Copy();
		string[] array2 = ZYCaption.Split(new char[1] { ',' });
		string[] array3 = ZYField.Split(new char[1] { ',' });
		string text = "";
		string text2 = "";
		DataSet dataSet = null;
		for (int i = 0; i < array2.Length; i++)
		{
			text = array2[i];
			text2 = array3[i];
			foreach (DataRow row in dataTable.Rows)
			{
				dataSet = DBUtils.GetDataItemMX(text2, DicData);
				array = dataSet.Tables[0].Select("Code='" + row[text].ToString() + "'", "");
				if (array.Length >= 1)
				{
					row[text] = array[0]["Name"].ToString();
				}
			}
		}
		return dataTable;
	}
}
