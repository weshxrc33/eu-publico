// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class NetworkCryptologyUtil // TypeDefIndex: 39070
{

	// Fields
	public static byte[] TestKey; // 0x0
	public static readonly int SALT_LEN; // 0x8
	public static readonly int ZERO_LEN; // 0xC
	private static readonly uint DELTA; // 0x10
	private static readonly int ROUNDS; // 0x14
	private static readonly int LOG_ROUNDS; // 0x18
	public const int XOR_NONCE_LEN = 4;
	public const int XOR_TAG_LEN = 4;
	public const int XOR_OVERHEAD = 8;
	public const uint XOR_NONCE_S2C_BIT = 268435456;
	private const ulong XOR_STATE_FALLBACK = 11400714819323198485;
	private const ulong XOR_STREAM_MUL = 2685821657736338717;
	private const ulong XOR_ENC_LABEL = 1480937027;
	private const ulong XOR_MAC_LABEL = 1481457987;

	// Methods

	// RVA: 0x71D9E60 Offset: 0x71D9E60 VA: 0x71D9E60
	public static bool TeaDecrypt(TeaDecTempBuffer decTempBuffer, byte[] pInBuf, int nInBufLen, byte[] pKey, byte[] pOutBuf, ref int pOutBufLen) { }

	// RVA: 0x71DAC88 Offset: 0x71DAC88 VA: 0x71DAC88
	private static int rand() { }

	// RVA: 0x71DAC90 Offset: 0x71DAC90 VA: 0x71DAC90
	public static int TeaEncrypt_Len(int nInBufLen) { }

	// RVA: 0x71DAD28 Offset: 0x71DAD28 VA: 0x71DAD28
	public static void TeaEncrypt(TeaEncTempBuffer encTempBuffer, byte[] pInBuf, int nInBufLen, byte[] pKey, byte[] pOutBuf, ref int pOutBufLen) { }

	// RVA: 0x71DBCF4 Offset: 0x71DBCF4 VA: 0x71DBCF4
	private static void TeaEncryptECB(TeaEncTempBuffer encTempBuffer, byte[] pInBuf, int inBufPos, byte[] pKey, byte[] pOutBuf, int outBufIndex) { }

	// RVA: 0x71DAA54 Offset: 0x71DAA54 VA: 0x71DAA54
	private static void TeaDecryptECB(TeaDecTempBuffer decTempBuffer, byte[] pInBuf, int inBufIndex, byte[] pKey, byte[] pOutBuf, int outBufIndex) { }

	// RVA: 0x71DBEF8 Offset: 0x71DBEF8 VA: 0x71DBEF8
	private static void IntToBytes(int value, byte[] array, int offset) { }

	// RVA: 0x71DBF28 Offset: 0x71DBF28 VA: 0x71DBF28
	private static uint ReadUInt32LE(byte[] p, int offset) { }

	// RVA: 0x71DBF94 Offset: 0x71DBF94 VA: 0x71DBF94
	private static void WriteUInt32LE(byte[] p, int offset, uint v) { }

	// RVA: 0x71DC00C Offset: 0x71DC00C VA: 0x71DC00C
	private static void LoadXorKey(XorKeyCache c, byte[] key) { }

	// RVA: 0x71DC7F4 Offset: 0x71DC7F4 VA: 0x71DC7F4
	private static ulong XorHead(uint nonce, ushort cmd, int n) { }

	// RVA: 0x71DC804 Offset: 0x71DC804 VA: 0x71DC804
	private static ulong XorSeed(XorKeyCache c, ulong head) { }

	// RVA: 0x71DC884 Offset: 0x71DC884 VA: 0x71DC884
	private static void XorStream(ulong seed, byte* src, byte* dst, int n) { }

	// RVA: 0x71DC95C Offset: 0x71DC95C VA: 0x71DC95C
	private static ulong RotL64(ulong x, int b) { }

	// RVA: 0x71DC968 Offset: 0x71DC968 VA: 0x71DC968
	private static void SipRound(ref ulong v0, ref ulong v1, ref ulong v2, ref ulong v3) { }

	// RVA: 0x71DC270 Offset: 0x71DC270 VA: 0x71DC270
	private static ulong SipHash24(ulong k0, ulong k1, ulong head, byte* msg, int n) { }

	// RVA: 0x71DCA60 Offset: 0x71DCA60 VA: 0x71DCA60
	private static ulong SipHash13(ulong k0, ulong k1, ulong head, byte* msg, int n) { }

	// RVA: 0x71DCE78 Offset: 0x71DCE78 VA: 0x71DCE78
	private static uint XorTag(XorKeyCache c, ulong head, byte* ct, int n) { }

	// RVA: 0x71DCF14 Offset: 0x71DCF14 VA: 0x71DCF14
	public static bool XorEncrypt(TeaEncTempBuffer encTempBuffer, byte[] pKey, uint nonce, ushort cmd, byte[] pInBuf, int n, byte[] pOutBuf, out int pOutBufLen) { }

	// RVA: 0x71DD09C Offset: 0x71DD09C VA: 0x71DD09C
	public static bool XorDecrypt(TeaDecTempBuffer decTempBuffer, byte[] pKey, ushort cmd, byte[] pInBuf, int nInBufLen, byte[] pOutBuf, out int pOutBufLen, out uint nonce) { }

	// RVA: 0x71DD254 Offset: 0x71DD254 VA: 0x71DD254
	private static void .cctor() { }
}
