// Dll : mscorlib.dll
// Namespace: System.Security
[ComVisible(true)]
[Serializable]
public sealed class SecurityElement // TypeDefIndex: 40458
{

	// Fields
	private string text; // 0x10
	private string tag; // 0x18
	private ArrayList attributes; // 0x20
	private ArrayList children; // 0x28
	private static readonly char[] invalid_tag_chars; // 0x0
	private static readonly char[] invalid_text_chars; // 0x8
	private static readonly char[] invalid_attr_name_chars; // 0x10
	private static readonly char[] invalid_attr_value_chars; // 0x18
	private static readonly char[] invalid_chars; // 0x20

	// Properties
	public string Text { set; }

	// Methods

	// RVA: 0x89CBC6C Offset: 0x89CBC6C VA: 0x89CBC6C
	public void .ctor(string tag) { }

	// RVA: 0x89CC37C Offset: 0x89CC37C VA: 0x89CC37C
	public void .ctor(string tag, string text) { }

	// RVA: 0x89CC5C0 Offset: 0x89CC5C0 VA: 0x89CC5C0
	public void set_Text(string value) { }

	// RVA: 0x89CBC74 Offset: 0x89CBC74 VA: 0x89CBC74
	public void AddAttribute(string name, string value) { }

	// RVA: 0x89CBE2C Offset: 0x89CBE2C VA: 0x89CBE2C
	public void AddChild(SecurityElement child) { }

	// RVA: 0x89CCF10 Offset: 0x89CCF10 VA: 0x89CCF10
	public static string Escape(string str) { }

	// RVA: 0x89CC7B0 Offset: 0x89CC7B0 VA: 0x89CC7B0
	private static string Unescape(string str) { }

	// RVA: 0x89CD15C Offset: 0x89CD15C VA: 0x89CD15C
	public static bool IsValidAttributeName(string name) { }

	// RVA: 0x89CD1E4 Offset: 0x89CD1E4 VA: 0x89CD1E4
	public static bool IsValidAttributeValue(string value) { }

	// RVA: 0x89CC538 Offset: 0x89CC538 VA: 0x89CC538
	public static bool IsValidTag(string tag) { }

	// RVA: 0x89CC728 Offset: 0x89CC728 VA: 0x89CC728
	public static bool IsValidText(string text) { }

	// RVA: 0x89CD26C Offset: 0x89CD26C VA: 0x89CD26C Slot: 3
	public override string ToString() { }

	// RVA: 0x89CD304 Offset: 0x89CD304 VA: 0x89CD304
	private void ToXml(ref StringBuilder s, int level) { }

	// RVA: 0x89CC998 Offset: 0x89CC998 VA: 0x89CC998
	internal SecurityElement.SecurityAttribute GetAttribute(string name) { }

	// RVA: 0x89CD9BC Offset: 0x89CD9BC VA: 0x89CD9BC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class SecurityAttribute // TypeDefIndex: 40457
{

	// Fields
	private string _name; // 0x10
	private string _value; // 0x18

	// Properties
	public string Name { get; }
	public string Value { get; }

	// Methods

	// RVA: 0x89CCCC4 Offset: 0x89CCCC4 VA: 0x89CCCC4
	public void .ctor(string name, string value) { }

	// RVA: 0x89CDB64 Offset: 0x89CDB64 VA: 0x89CDB64
	public string get_Name() { }

	// RVA: 0x89CDB6C Offset: 0x89CDB6C VA: 0x89CDB6C
	public string get_Value() { }
}
