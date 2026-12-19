// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCIdentityNotifyHudRepItem // TypeDefIndex: 14022
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1041000;
	public const int PROP_ID_LOCSWITCH = -1041001;
	public const int PROP_ID_POSITION = -1041002;
	public const int PROP_ID_ICONSPRITE = -1041003;
	public const int PROP_ID_LABEL = -1041004;
	public const int PROP_ID_BGCOLOR = -1041005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnLocSwitchChangeEvent; // 0x20
	public Action<Vector3> OnPositionChangeEvent; // 0x28
	public Action<string> OnIconSpriteChangeEvent; // 0x30
	public Action<string> OnLabelChangeEvent; // 0x38
	public Action<int> OnBGColorChangeEvent; // 0x40
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <LocSwitch>k__BackingField; // 0x49
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x4C
	[CompilerGenerated]
	private string <IconSprite>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <Label>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <BGColor>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x70

	// Properties
	public bool OpenState { get; set; }
	public bool LocSwitch { get; set; }
	public Vector3 Position { get; set; }
	public string IconSprite { get; set; }
	public string Label { get; set; }
	public int BGColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724EC34 Offset: 0x724EC34 VA: 0x724EC34
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x724EC3C Offset: 0x724EC3C VA: 0x724EC3C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724EC44 Offset: 0x724EC44 VA: 0x724EC44
	public bool get_LocSwitch() { }

	[CompilerGenerated]
	// RVA: 0x724EC4C Offset: 0x724EC4C VA: 0x724EC4C
	private void set_LocSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724EC54 Offset: 0x724EC54 VA: 0x724EC54
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x724EC60 Offset: 0x724EC60 VA: 0x724EC60
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x724EC6C Offset: 0x724EC6C VA: 0x724EC6C
	public string get_IconSprite() { }

	[CompilerGenerated]
	// RVA: 0x724EC74 Offset: 0x724EC74 VA: 0x724EC74
	private void set_IconSprite(string value) { }

	[CompilerGenerated]
	// RVA: 0x724EC7C Offset: 0x724EC7C VA: 0x724EC7C
	public string get_Label() { }

	[CompilerGenerated]
	// RVA: 0x724EC84 Offset: 0x724EC84 VA: 0x724EC84
	private void set_Label(string value) { }

	[CompilerGenerated]
	// RVA: 0x724EC8C Offset: 0x724EC8C VA: 0x724EC8C
	public int get_BGColor() { }

	[CompilerGenerated]
	// RVA: 0x724EC94 Offset: 0x724EC94 VA: 0x724EC94
	private void set_BGColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x724EC9C Offset: 0x724EC9C VA: 0x724EC9C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724ECA4 Offset: 0x724ECA4 VA: 0x724ECA4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724ECAC Offset: 0x724ECAC VA: 0x724ECAC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724EEF0 Offset: 0x724EEF0 VA: 0x724EEF0
	public void OnDestroy() { }

	// RVA: 0x724F038 Offset: 0x724F038 VA: 0x724F038
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
