// Dll : System.dll
// Namespace: System.Text.RegularExpressions
public class Capture // TypeDefIndex: 43189
{

	// Fields
	[CompilerGenerated]
	private int <Index>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Length>k__BackingField; // 0x14
	[CompilerGenerated]
	private string <Text>k__BackingField; // 0x18

	// Properties
	public int Index { get; set; }
	public int Length { get; set; }
	internal string Text { get; set; }
	public string Value { get; }

	// Methods

	// RVA: 0x8C8D400 Offset: 0x8C8D400 VA: 0x8C8D400
	internal void .ctor(string text, int index, int length) { }

	[CompilerGenerated]
	// RVA: 0x8C8D44C Offset: 0x8C8D44C VA: 0x8C8D44C
	public int get_Index() { }

	[CompilerGenerated]
	// RVA: 0x8C8D454 Offset: 0x8C8D454 VA: 0x8C8D454
	internal void set_Index(int value) { }

	[CompilerGenerated]
	// RVA: 0x8C8D45C Offset: 0x8C8D45C VA: 0x8C8D45C
	public int get_Length() { }

	[CompilerGenerated]
	// RVA: 0x8C8D464 Offset: 0x8C8D464 VA: 0x8C8D464
	internal void set_Length(int value) { }

	[CompilerGenerated]
	// RVA: 0x8C8D46C Offset: 0x8C8D46C VA: 0x8C8D46C
	internal string get_Text() { }

	[CompilerGenerated]
	// RVA: 0x8C8D474 Offset: 0x8C8D474 VA: 0x8C8D474
	internal void set_Text(string value) { }

	// RVA: 0x8C8D47C Offset: 0x8C8D47C VA: 0x8C8D47C
	public string get_Value() { }

	// RVA: 0x8C8D4A0 Offset: 0x8C8D4A0 VA: 0x8C8D4A0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8C8D4C4 Offset: 0x8C8D4C4 VA: 0x8C8D4C4
	internal ReadOnlySpan<char> GetLeftSubstring() { }

	// RVA: 0x8C8D564 Offset: 0x8C8D564 VA: 0x8C8D564
	internal ReadOnlySpan<char> GetRightSubstring() { }
}
