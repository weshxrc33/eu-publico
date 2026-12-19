// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class UGCVirtualButton // TypeDefIndex: 38798
{

	// Fields
	[CompilerGenerated]
	private string <name>k__BackingField; // 0x10
	private int frameCount; // 0x18
	private bool m_Pressed; // 0x1C
	private int m_LastPressedFrame; // 0x20
	private int m_ReleasedFrame; // 0x24
	private bool m_RealPressed; // 0x28

	// Properties
	public string name { get; set; }
	public bool GetButton { get; }
	public bool GetButtonDown { get; }
	public bool GetButtonUp { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x71565EC Offset: 0x71565EC VA: 0x71565EC
	public string get_name() { }

	[CompilerGenerated]
	// RVA: 0x71565F4 Offset: 0x71565F4 VA: 0x71565F4
	private void set_name(string value) { }

	// RVA: 0x71565FC Offset: 0x71565FC VA: 0x71565FC
	public void .ctor(string name) { }

	// RVA: 0x715663C Offset: 0x715663C VA: 0x715663C
	public bool Tick() { }

	// RVA: 0x7156688 Offset: 0x7156688 VA: 0x7156688
	public void Pressed() { }

	// RVA: 0x715669C Offset: 0x715669C VA: 0x715669C
	public void Released() { }

	// RVA: 0x71566A4 Offset: 0x71566A4 VA: 0x71566A4
	public bool get_GetButton() { }

	// RVA: 0x71566AC Offset: 0x71566AC VA: 0x71566AC
	public bool get_GetButtonDown() { }

	// RVA: 0x71566C4 Offset: 0x71566C4 VA: 0x71566C4
	public bool get_GetButtonUp() { }
}
