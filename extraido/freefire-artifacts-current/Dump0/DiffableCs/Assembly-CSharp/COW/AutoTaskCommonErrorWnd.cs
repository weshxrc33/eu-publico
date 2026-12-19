// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskCommonErrorWnd : AutoPopupTask // TypeDefIndex: 14544
{

	// Fields
	private UICommonErrorWndController m_UIController; // 0x10
	[CompilerGenerated]
	private string <Message>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <Title>k__BackingField; // 0x20
	[CompilerGenerated]
	private Action <Callback>k__BackingField; // 0x28

	// Properties
	public string Message { get; set; }
	public string Title { get; set; }
	public Action Callback { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x16500F4 Offset: 0x16500F4 VA: 0x16500F4
	public string get_Message() { }

	[CompilerGenerated]
	// RVA: 0x16500FC Offset: 0x16500FC VA: 0x16500FC
	public void set_Message(string value) { }

	[CompilerGenerated]
	// RVA: 0x1650104 Offset: 0x1650104 VA: 0x1650104
	public string get_Title() { }

	[CompilerGenerated]
	// RVA: 0x165010C Offset: 0x165010C VA: 0x165010C
	public void set_Title(string value) { }

	[CompilerGenerated]
	// RVA: 0x1650114 Offset: 0x1650114 VA: 0x1650114
	public Action get_Callback() { }

	[CompilerGenerated]
	// RVA: 0x165011C Offset: 0x165011C VA: 0x165011C
	public void set_Callback(Action value) { }

	// RVA: 0x1650124 Offset: 0x1650124 VA: 0x1650124 Slot: 5
	public override bool Do() { }

	// RVA: 0x165031C Offset: 0x165031C VA: 0x165031C Slot: 6
	public override bool IsDone() { }

	// RVA: 0x16503F8 Offset: 0x16503F8 VA: 0x16503F8 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x1650450 Offset: 0x1650450 VA: 0x1650450
	public void .ctor() { }
}
