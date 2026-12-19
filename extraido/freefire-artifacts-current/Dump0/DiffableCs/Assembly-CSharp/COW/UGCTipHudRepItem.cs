// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTipHudRepItem // TypeDefIndex: 14137
{

	// Fields
	public const int PROP_ID_BACKGROUND = -259000;
	public const int PROP_ID_TEXT = -259001;
	public const int PROP_ID_NORMALIZEDPOSITION = -259002;
	public const int PROP_ID_LOCSWITCH = -259003;
	public const int PROP_ID_TEXTCOLOR = -259004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnBackgroundChangeEvent; // 0x18
	public Action<string> OnTextChangeEvent; // 0x20
	public Action<Vector3> OnNormalizedPositionChangeEvent; // 0x28
	public Action<bool> OnLocSwitchChangeEvent; // 0x30
	public Action<int> OnTextColorChangeEvent; // 0x38
	[CompilerGenerated]
	private string <Background>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <Text>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <NormalizedPosition>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <TextColor>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string Background { get; set; }
	public string Text { get; set; }
	public Vector3 NormalizedPosition { get; set; }
	public bool LocSwitch { get; set; }
	public int TextColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A77E4 Offset: 0x77A77E4 VA: 0x77A77E4
	public string get_Background() { }

	[CompilerGenerated]
	// RVA: 0x77A77EC Offset: 0x77A77EC VA: 0x77A77EC
	private void set_Background(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A77F4 Offset: 0x77A77F4 VA: 0x77A77F4
	public string get_Text() { }

	[CompilerGenerated]
	// RVA: 0x77A77FC Offset: 0x77A77FC VA: 0x77A77FC
	private void set_Text(string value) { }

	[CompilerGenerated]
	// RVA: 0x77A7804 Offset: 0x77A7804 VA: 0x77A7804
	public Vector3 get_NormalizedPosition() { }

	[CompilerGenerated]
	// RVA: 0x77A7810 Offset: 0x77A7810 VA: 0x77A7810
	private void set_NormalizedPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77A781C Offset: 0x77A781C VA: 0x77A781C
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x77A7824 Offset: 0x77A7824 VA: 0x77A7824
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A782C Offset: 0x77A782C VA: 0x77A782C
	public int get_TextColor() { }

	[CompilerGenerated]
	// RVA: 0x77A7834 Offset: 0x77A7834 VA: 0x77A7834
	private void set_TextColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A783C Offset: 0x77A783C VA: 0x77A783C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A7844 Offset: 0x77A7844 VA: 0x77A7844
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A784C Offset: 0x77A784C VA: 0x77A784C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A7A6C Offset: 0x77A7A6C VA: 0x77A7A6C
	public void OnDestroy() { }

	// RVA: 0x77A7BA4 Offset: 0x77A7BA4 VA: 0x77A7BA4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
