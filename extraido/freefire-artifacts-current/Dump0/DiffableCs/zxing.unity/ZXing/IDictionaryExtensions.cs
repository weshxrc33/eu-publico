// Dll : zxing.unity.dll
// Namespace: ZXing
internal static class IDictionaryExtensions // TypeDefIndex: 42872
{

	// Methods

	// RVA: 0x8E4E418 Offset: 0x8E4E418 VA: 0x8E4E418
	public static bool IsBooleanFlagSet(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType) { }

	// RVA: 0x8E4E420 Offset: 0x8E4E420 VA: 0x8E4E420
	public static bool IsBooleanFlagSet(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, bool defaultIfNotContained) { }

	// RVA: 0x8E4E674 Offset: 0x8E4E674 VA: 0x8E4E674
	public static int GetIntValue(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, int defaultIfNotContained) { }

	// RVA: 0x8E4E8C8 Offset: 0x8E4E8C8 VA: 0x8E4E8C8
	public static float GetFloatValue(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, float defaultIfNotContained) { }

	// RVA: 0x8E4EB04 Offset: 0x8E4EB04 VA: 0x8E4EB04
	public static int GetEnumValue(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, Type enumType, int defaultIfNotContained) { }

	// RVA: -1 Offset: -1
	public static TEnum GetEnumValue<TEnum>(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, TEnum defaultIfNotContained) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795D230 Offset: 0x795D230 VA: 0x795D230
	|-IDictionaryExtensions.GetEnumValue<Int32Enum>
	|
	|-RVA: 0x795D598 Offset: 0x795D598 VA: 0x795D598
	|-IDictionaryExtensions.GetEnumValue<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T GetValue<T>(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795D9BC Offset: 0x795D9BC VA: 0x795D9BC
	|-IDictionaryExtensions.GetValue<object>
	*/

	// RVA: -1 Offset: -1
	public static T GetValue<T>(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, T defaultIfNotContained) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795DA28 Offset: 0x795DA28 VA: 0x795DA28
	|-IDictionaryExtensions.GetValue<object>
	*/

	// RVA: 0x8E4ED5C Offset: 0x8E4ED5C VA: 0x8E4ED5C
	public static Encoding GetEncoding(IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8E4EF44 Offset: 0x8E4EF44 VA: 0x8E4EF44
	public static Encoding GetEncoding(IDictionary<EncodeHintType, object> hints, Encoding defaultIfNotContained) { }

	// RVA: 0x8E4ED68 Offset: 0x8E4ED68 VA: 0x8E4ED68
	public static Encoding GetEncoding(IDictionary<EncodeHintType, object> hints, EncodeHintType encodeHintType, Encoding defaultIfNotContained) { }
}
