// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine
[VisibleToOtherModules]
internal class WWWTranscoder // TypeDefIndex: 44282
{

	// Fields
	private static byte[] ucHexChars; // 0x0
	private static byte[] lcHexChars; // 0x8
	private static byte urlEscapeChar; // 0x10
	private static byte[] urlSpace; // 0x18
	private static byte[] dataSpace; // 0x20
	private static byte[] urlForbidden; // 0x28
	private static byte qpEscapeChar; // 0x30
	private static byte[] qpSpace; // 0x38
	private static byte[] qpForbidden; // 0x40

	// Methods

	// RVA: 0x8E381B8 Offset: 0x8E381B8 VA: 0x8E381B8
	private static byte Hex2Byte(byte[] b, int offset) { }

	// RVA: 0x8E37D60 Offset: 0x8E37D60 VA: 0x8E37D60
	public static byte[] URLDecode(byte[] toEncode) { }

	// RVA: 0x8E38718 Offset: 0x8E38718 VA: 0x8E38718
	private static bool ByteSubArrayEquals(byte[] array, int index, byte[] comperand) { }

	// RVA: 0x8E382A8 Offset: 0x8E382A8 VA: 0x8E382A8
	public static byte[] Decode(byte[] input, byte escapeChar, byte[] space) { }

	// RVA: 0x8E387A8 Offset: 0x8E387A8 VA: 0x8E387A8
	private static void .cctor() { }
}
