// Dll : zxing.unity.dll
// Namespace: ZXing.Maxicode.Internal
internal static class DecodedBitStreamParser // TypeDefIndex: 43028
{

	// Fields
	private static byte[] COUNTRY_BYTES; // 0x0
	private static byte[] SERVICE_CLASS_BYTES; // 0x8
	private static byte[] POSTCODE_2_LENGTH_BYTES; // 0x10
	private static byte[] POSTCODE_2_BYTES; // 0x18
	private static byte[][] POSTCODE_3_BYTES; // 0x20
	private static string[] SETS; // 0x28

	// Methods

	// RVA: 0x8EC0CE4 Offset: 0x8EC0CE4 VA: 0x8EC0CE4
	private static void .cctor() { }

	// RVA: 0x8EC11E0 Offset: 0x8EC11E0 VA: 0x8EC11E0
	internal static DecoderResult decode(byte[] bytes, int mode) { }

	// RVA: 0x8EC1FB4 Offset: 0x8EC1FB4 VA: 0x8EC1FB4
	private static int getBit(int bit, byte[] bytes) { }

	// RVA: 0x8EC2018 Offset: 0x8EC2018 VA: 0x8EC2018
	private static int getInt(byte[] bytes, byte[] x) { }

	// RVA: 0x8EC1B88 Offset: 0x8EC1B88 VA: 0x8EC1B88
	private static int getCountry(byte[] bytes) { }

	// RVA: 0x8EC1BF4 Offset: 0x8EC1BF4 VA: 0x8EC1BF4
	private static int getServiceClass(byte[] bytes) { }

	// RVA: 0x8EC1950 Offset: 0x8EC1950 VA: 0x8EC1950
	private static int getPostCode2Length(byte[] bytes) { }

	// RVA: 0x8EC18E4 Offset: 0x8EC18E4 VA: 0x8EC18E4
	private static int getPostCode2(byte[] bytes) { }

	// RVA: 0x8EC19BC Offset: 0x8EC19BC VA: 0x8EC19BC
	private static string getPostCode3(byte[] bytes) { }

	// RVA: 0x8EC1C60 Offset: 0x8EC1C60 VA: 0x8EC1C60
	private static string getMessage(byte[] bytes, int start, int len) { }
}
