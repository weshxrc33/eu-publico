// Dll : mscorlib.dll
// Namespace: System.Globalization
internal static class EncodingTable // TypeDefIndex: 41268
{

	// Fields
	internal static InternalEncodingDataItem[] encodingDataPtr; // 0x0
	internal static InternalCodePageDataItem[] codePageDataPtr; // 0x8
	private static int lastEncodingItem; // 0x10
	private static Dictionary<string, int> hashByName; // 0x18
	private static Dictionary<int, CodePageDataItem> hashByCodePage; // 0x20

	// Methods

	// RVA: 0x8B15A70 Offset: 0x8B15A70 VA: 0x8B15A70
	private static int GetNumEncodingItems() { }

	// RVA: 0x8B15AF0 Offset: 0x8B15AF0 VA: 0x8B15AF0
	private static InternalEncodingDataItem ENC(string name, ushort cp) { }

	// RVA: 0x8B15B2C Offset: 0x8B15B2C VA: 0x8B15B2C
	private static InternalCodePageDataItem MapCodePageDataItem(ushort cp, ushort fcp, string names, uint flags) { }

	// RVA: 0x8B15B68 Offset: 0x8B15B68 VA: 0x8B15B68
	private static void .cctor() { }

	// RVA: 0x8B1F28C Offset: 0x8B1F28C VA: 0x8B1F28C
	private static int internalGetCodePageFromName(string name) { }

	// RVA: 0x8B1F4F4 Offset: 0x8B1F4F4 VA: 0x8B1F4F4
	internal static int GetCodePageFromName(string name) { }

	// RVA: 0x8B1F7AC Offset: 0x8B1F7AC VA: 0x8B1F7AC
	internal static CodePageDataItem GetCodePageDataItem(int codepage) { }
}
