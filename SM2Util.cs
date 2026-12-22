using System;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Encoders;

namespace Drug.AppWin.Insurance;

public class SM2Util
{
	public static string[] GenerateKeyPair()
	{
		return SM2.GenerateKeyPair();
	}

	public static string Sign(string data, string priKey)
	{
		SM2 sM = new SM2(priKey, null);
		return sM.Sign(data);
	}

	public static bool verifySign(string msg, string pubKey, string sign)
	{
		SM2 sM = new SM2(null, pubKey);
		return sM.verifySign(msg, sign);
	}

	public static string encryptBase64(string plainText, string pubKey)
	{
		SM2 sM = new SM2(null, pubKey);
		byte[] array = sM.encrypt(Encoding.UTF8.GetBytes(plainText));
		return Base64.ToBase64String(array);
	}

	public static string decryptBase64(string plainText, string priKey)
	{
		SM2 sM = new SM2(priKey, null);
		byte[] plainText2 = Base64.Decode(plainText);
		byte[] bytes = sM.deceypt(plainText2);
		return Encoding.UTF8.GetString(bytes);
	}

	public static string Encrypt4(string input, string skey)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] bytes2 = Encoding.UTF8.GetBytes(skey);
		KeyParameter val = ParameterUtilities.CreateKeyParameter("SM4", bytes2);
		IBufferedCipher cipher = CipherUtilities.GetCipher("SM4/ECB/PKCS7Padding");
		cipher.Init(true, (ICipherParameters)val);
		byte[] inArray = cipher.DoFinal(bytes);
		return Convert.ToBase64String(inArray);
	}

	public static string Decrypt4(string output, string skey)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		byte[] array = Convert.FromBase64String(output);
		byte[] bytes = Encoding.UTF8.GetBytes(skey);
		KeyParameter val = ParameterUtilities.CreateKeyParameter("SM4", bytes);
		IBufferedCipher cipher = CipherUtilities.GetCipher("SM4/ECB/PKCS7Padding");
		cipher.Init(false, (ICipherParameters)val);
		byte[] bytes2 = cipher.DoFinal(array);
		return Encoding.UTF8.GetString(bytes2);
	}
}
