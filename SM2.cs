using System;
using System.Text;
using Org.BouncyCastle.Asn1.GM;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Encoders;

namespace Drug.AppWin.Insurance;

public class SM2
{
	private class SM2Param
	{
		public static string[] ecc_param = new string[6] { "FFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF00000000FFFFFFFFFFFFFFFF", "FFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF00000000FFFFFFFFFFFFFFFC", "28E9FA9E9D9F5E344D5A9E4BCF6509A7F39789F515AB8F92DDBCBD414D940E93", "FFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFF7203DF6B21C6052B53BBF40939D54123", "32C4AE2C1F1981195F9904466A39C9948FE30BBFF2660BE1715A4589334C74C7", "BC3736A2F4F6779C59BDCEE36B692153D0A9877CC62A474002DF32E52139F0A0" };

		public BigInteger ecc_p;

		public BigInteger ecc_a;

		public BigInteger ecc_b;

		public BigInteger ecc_n;

		public BigInteger ecc_gx;

		public BigInteger ecc_gy;

		public ECCurve ecc_curve;

		public ECDomainParameters ecc_bc_spec;

		public SM2Param()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected Obj, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected Obj, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected Obj, but got Unknown
			ecc_p = new BigInteger(ecc_param[0], 16);
			ecc_a = new BigInteger(ecc_param[1], 16);
			ecc_b = new BigInteger(ecc_param[2], 16);
			ecc_n = new BigInteger(ecc_param[3], 16);
			ecc_gx = new BigInteger(ecc_param[4], 16);
			ecc_gy = new BigInteger(ecc_param[5], 16);
			ecc_curve = (ECCurve)new FpCurve(ecc_p, ecc_a, ecc_b, ecc_n, BigInteger.One);
			ecc_bc_spec = new ECDomainParameters(ecc_curve, ecc_curve.CreatePoint(ecc_gx, ecc_gy), ecc_n);
		}
	}

	private ECPrivateKeyParameters privateKeyParameters;

	private ECPublicKeyParameters publicKeyParameters;

	private SM2Param sm2Param;

	private static X9ECParameters x9ECParameters = GMNamedCurves.GetByName("sm2p256v1");

	public SM2(string priKey, string pubKey)
	{
		byte[] priKey2 = null;
		byte[] pubKey2 = null;
		if (priKey != null)
		{
			priKey2 = Convert.FromBase64String(priKey);
		}
		init(priKey2, pubKey2);
	}

	private void init(byte[] priKey, byte[] pubKey)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		sm2Param = new SM2Param();
		if (priKey != null && privateKeyParameters == null)
		{
			privateKeyParameters = new ECPrivateKeyParameters(new BigInteger(1, priKey), sm2Param.ecc_bc_spec);
		}
	}

	public string Sign(string data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		SM2Signer val = new SM2Signer();
		val.Init(true, (ICipherParameters)privateKeyParameters);
		val.BlockUpdate(bytes, 0, bytes.Length);
		return Convert.ToBase64String(val.GenerateSignature());
	}

	public bool verifySign(string data, string sign)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		byte[] array = Convert.FromBase64String(sign);
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		SM2Signer val = new SM2Signer();
		val.Init(false, (ICipherParameters)publicKeyParameters);
		val.BlockUpdate(bytes, 0, bytes.Length);
		return val.VerifySignature(array);
	}

	public byte[] encrypt(byte[] plainText)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		SM2Engine val = new SM2Engine();
		val.Init(true, (ICipherParameters)new ParametersWithRandom((ICipherParameters)publicKeyParameters));
		return ChangeC1C2C3ToC1C3C2(val.ProcessBlock(plainText, 0, plainText.Length));
	}

	private static byte[] ChangeC1C2C3ToC1C3C2(byte[] c1c2c3)
	{
		int num = (x9ECParameters.Curve.FieldSize + 7) / 8 * 2 + 1;
		byte[] array = new byte[c1c2c3.Length];
		Buffer.BlockCopy(c1c2c3, 0, array, 0, num);
		Buffer.BlockCopy(c1c2c3, c1c2c3.Length - 32, array, num, 32);
		Buffer.BlockCopy(c1c2c3, num, array, num + 32, c1c2c3.Length - num - 32);
		return array;
	}

	public byte[] deceypt(byte[] plainText)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		byte[] array = ChangeC1C3C2ToC1C2C3(plainText);
		SM2Engine val = new SM2Engine();
		val.Init(false, (ICipherParameters)privateKeyParameters);
		return val.ProcessBlock(array, 0, array.Length);
	}

	private static byte[] ChangeC1C3C2ToC1C2C3(byte[] c1c3c2)
	{
		int num = (x9ECParameters.Curve.FieldSize + 7) / 8 * 2 + 1;
		byte[] array = new byte[c1c3c2.Length];
		Buffer.BlockCopy(c1c3c2, 0, array, 0, num);
		Buffer.BlockCopy(c1c3c2, num + 32, array, num, c1c3c2.Length - num - 32);
		Buffer.BlockCopy(c1c3c2, num, array, c1c3c2.Length - 32, 32);
		return array;
	}

	public static string[] GenerateKeyPair()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		AsymmetricCipherKeyPair val = genCipherKeyPair();
		ECPrivateKeyParameters val2 = (ECPrivateKeyParameters)val.Private;
		ECPublicKeyParameters val3 = (ECPublicKeyParameters)val.Public;
		BigInteger d = val2.D;
		ECPoint q = val3.Q;
		byte[] array = d.ToByteArray();
		byte[] encoded = q.GetEncoded(false);
		if (array.Length == 33)
		{
			byte[] array2 = new byte[32];
			Array.Copy(array, 1, array2, 0, 32);
			array = array2;
		}
		return new string[2]
		{
			Hex.ToHexString(encoded),
			Hex.ToHexString(array)
		};
	}

	private static AsymmetricCipherKeyPair genCipherKeyPair()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		SM2Param sM2Param = new SM2Param();
		ECDomainParameters ecc_bc_spec = sM2Param.ecc_bc_spec;
		ECKeyGenerationParameters val = new ECKeyGenerationParameters(ecc_bc_spec, new SecureRandom());
		ECKeyPairGenerator val2 = new ECKeyPairGenerator();
		val2.Init((KeyGenerationParameters)val);
		return val2.GenerateKeyPair();
	}
}
