// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public static class StringUtils // TypeDefIndex: 43081
{

	// Fields
	public static readonly string PLATFORM_DEFAULT_ENCODING; // 0x0
	public static readonly Encoding PLATFORM_DEFAULT_ENCODING_T; // 0x8
	public static readonly Encoding SHIFT_JIS_ENCODING; // 0x10
	public static readonly Encoding GB2312_ENCODING; // 0x18
	public static readonly Encoding EUC_JP_ENCODING; // 0x20
	public static readonly Encoding ISO88591_ENCODING; // 0x28
	private static readonly bool ASSUME_SHIFT_JIS; // 0x30
	public static readonly bool JIS_IS_SUPPORTED; // 0x31
	public static readonly bool EUC_JP_IS_SUPPORTED; // 0x32

	// Methods

	// RVA: 0x8EE8F18 Offset: 0x8EE8F18 VA: 0x8EE8F18
	private static void .cctor() { }

	// RVA: 0x8EE9288 Offset: 0x8EE9288 VA: 0x8EE9288
	public static Encoding guessCharset(byte[] bytes, IDictionary<DecodeHintType, object> hints) { }
}
