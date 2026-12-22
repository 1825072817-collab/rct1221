using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace Drug.AppWin.Insurance;

public class FileZipHelper
{
	public static bool UnZipFile(string UnZipFileName, string FileDirName, ref string FullFileName, ref string ErrorMsg)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		try
		{
			ZipInputStream val = new ZipInputStream((Stream)File.OpenRead(UnZipFileName));
			ZipEntry nextEntry;
			while ((nextEntry = val.GetNextEntry()) != null)
			{
				string fileName = Path.GetFileName(nextEntry.Name);
				if (!Directory.Exists(FileDirName))
				{
					Directory.CreateDirectory(FileDirName);
				}
				FullFileName = FileDirName + Path.GetFileNameWithoutExtension(UnZipFileName);
				if (fileName == "")
				{
					ErrorMsg = "解压文件" + UnZipFileName + "【" + fileName + "】不存在!";
					return false;
				}
				int num = 2048;
				byte[] array = new byte[2048];
				using FileStream fileStream = File.Create(FullFileName);
				while (true)
				{
					num = ((Stream)(object)val).Read(array, 0, array.Length);
					if (num > 0)
					{
						fileStream.Write(array, 0, num);
						continue;
					}
					break;
				}
				fileStream.Close();
			}
			((Stream)(object)val).Close();
			return true;
		}
		catch (Exception ex)
		{
			ErrorMsg = "解压文件" + UnZipFileName + "异常：" + ex.Message;
			return false;
		}
	}

	public static void ZipFile(string SourceFile, string TargetFile)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		using FileStream fileStream = new FileStream(SourceFile, FileMode.Open, FileAccess.Read);
		using FileStream fileStream2 = new FileStream(TargetFile, FileMode.Create, FileAccess.Write);
		ZipOutputStream val = new ZipOutputStream((Stream)fileStream2);
		try
		{
			byte[] array = new byte[1024];
			ZipEntry val2 = new ZipEntry(Path.GetFileName(SourceFile));
			val.PutNextEntry(val2);
			int num;
			do
			{
				num = fileStream.Read(array, 0, array.Length);
				((Stream)(object)val).Write(array, 0, num);
			}
			while (num > 0);
			((Stream)(object)val).Flush();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
