// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
internal class CodePageDataItem // TypeDefIndex: 41267
{

	// Fields
	internal int m_dataIndex; // 0x10
	internal int m_uiFamilyCodePage; // 0x14
	internal string m_webName; // 0x18
	internal string m_headerName; // 0x20
	internal string m_bodyName; // 0x28
	internal uint m_flags; // 0x30
	private static readonly char[] sep; // 0x0

	// Properties
	public string WebName { get; }

	// Methods

	// RVA: 0x8B15794 Offset: 0x8B15794 VA: 0x8B15794
	internal void .ctor(int dataIndex) { }

	// RVA: 0x8B1583C Offset: 0x8B1583C VA: 0x8B1583C
	internal static string CreateString(string pStrings, uint index) { }

	// RVA: 0x8B158F8 Offset: 0x8B158F8 VA: 0x8B158F8
	public string get_WebName() { }

	// RVA: 0x8B159E4 Offset: 0x8B159E4 VA: 0x8B159E4
	private static void .cctor() { }
}
