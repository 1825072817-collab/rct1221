using System;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities.Encoders;

namespace Drug.AppWin.Insurance;

public class Sm3Crypto
{
	public static byte[] ToSM3byte(string data, string key)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		byte[] bytes = Encoding.Default.GetBytes(data);
		byte[] bytes2 = Encoding.Default.GetBytes(key);
		KeyParameter val = new KeyParameter(bytes2);
		SM3Digest val2 = new SM3Digest();
		HMac val3 = new HMac((IDigest)val2);
		val3.Init((ICipherParameters)val);
		val3.BlockUpdate(bytes, 0, bytes.Length);
		byte[] array = new byte[val3.GetMacSize()];
		val3.DoFinal(array, 0);
		return Hex.Encode(array);
	}

	public string ToSM3byte(string data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		byte[] bytes = Encoding.Default.GetBytes(data);
		SM3Digest val = new SM3Digest();
		((GeneralDigest)val).BlockUpdate(bytes, 0, bytes.Length);
		byte[] array = new byte[((GeneralDigest)val).GetDigestSize()];
		((GeneralDigest)val).DoFinal(array, 0);
		return Encoding.UTF8.GetString(Hex.Encode(array));
	}

	public byte[] ToHexByte(string data)
	{
		byte[] bytes = Encoding.Default.GetBytes(data);
		string text = BytesToHexString(bytes);
		byte[] array = new byte[text.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Convert.ToByte(text.Substring(i * 2, 2), 10);
		}
		return bytes;
	}

	public string BytesToHexString(byte[] input)
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		for (int i = 0; i < input.Length; i++)
		{
			stringBuilder.Append($"{input[i]:x2}");
		}
		return stringBuilder.ToString();
	}
}
