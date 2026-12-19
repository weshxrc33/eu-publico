// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public sealed class CharacterSetECI : ECI // TypeDefIndex: 43064
{

	// Fields
	internal static readonly IDictionary<int, CharacterSetECI> VALUE_TO_ECI; // 0x0
	internal static readonly IDictionary<string, CharacterSetECI> NAME_TO_ECI; // 0x8
	private readonly string encodingName; // 0x18
	private Encoding encoding; // 0x20

	// Properties
	public string EncodingName { get; }

	// Methods

	// RVA: 0x8EDF8EC Offset: 0x8EDF8EC VA: 0x8EDF8EC
	public string get_EncodingName() { }

	// RVA: 0x8EDF8F4 Offset: 0x8EDF8F4 VA: 0x8EDF8F4
	private static void .cctor() { }

	// RVA: 0x8EE0E20 Offset: 0x8EE0E20 VA: 0x8EE0E20
	private void .ctor(int value, string encodingName) { }

	// RVA: 0x8EE0BA8 Offset: 0x8EE0BA8 VA: 0x8EE0BA8
	private static void addCharacterSet(int value, string encodingName) { }

	// RVA: 0x8EE08E4 Offset: 0x8EE08E4 VA: 0x8EE08E4
	private static void addCharacterSet(int value, string[] encodingNames) { }

	// RVA: 0x8EE0E90 Offset: 0x8EE0E90 VA: 0x8EE0E90
	public static CharacterSetECI getCharacterSetECIByValue(int value) { }

	// RVA: 0x8EE1054 Offset: 0x8EE1054 VA: 0x8EE1054
	public static CharacterSetECI getCharacterSetECIByName(string name) { }

	// RVA: 0x8EE1214 Offset: 0x8EE1214 VA: 0x8EE1214
	public static CharacterSetECI getCharacterSetECI(Encoding encoding) { }

	// RVA: 0x8EE13E8 Offset: 0x8EE13E8 VA: 0x8EE13E8
	public static Encoding getEncoding(CharacterSetECI charsetECI) { }

	// RVA: 0x8EE148C Offset: 0x8EE148C VA: 0x8EE148C
	public static Encoding getEncoding(string encodingName) { }
}
