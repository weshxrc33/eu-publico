// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSkillButtonHudRepItem // TypeDefIndex: 14116
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1045000;
	public const int PROP_ID_NAME = -1045001;
	public const int PROP_ID_ICONSPRITE = -1045002;
	public const int PROP_ID_ICONCOLOR = -1045003;
	public const int PROP_ID_SIZE = -1045004;
	public const int PROP_ID_LOCALPOSITION = -1045005;
	public const int PROP_ID_COUNT = -1045006;
	public const int PROP_ID_CDSTARTTIME = -1045007;
	public const int PROP_ID_CDDURATIONTIME = -1045008;
	public const int PROP_ID_GREY = -1045009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnNameChangeEvent; // 0x20
	public Action<string> OnIconSpriteChangeEvent; // 0x28
	public Action<int> OnIconColorChangeEvent; // 0x30
	public Action<int> OnSizeChangeEvent; // 0x38
	public Action<Vector3> OnLocalPositionChangeEvent; // 0x40
	public Action<int> OnCountChangeEvent; // 0x48
	public Action<int> OnCDStartTimeChangeEvent; // 0x50
	public Action<int> OnCDDurationTimeChangeEvent; // 0x58
	public Action<bool> OnGreyChangeEvent; // 0x60
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <IconSprite>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <IconColor>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <Size>k__BackingField; // 0x84
	[CompilerGenerated]
	private Vector3 <LocalPosition>k__BackingField; // 0x88
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <CDStartTime>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <CDDurationTime>k__BackingField; // 0x9C
	[CompilerGenerated]
	private bool <Grey>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xA8

	// Properties
	public bool OpenState { get; set; }
	public string Name { get; set; }
	public string IconSprite { get; set; }
	public int IconColor { get; set; }
	public int Size { get; set; }
	public Vector3 LocalPosition { get; set; }
	public int Count { get; set; }
	public int CDStartTime { get; set; }
	public int CDDurationTime { get; set; }
	public bool Grey { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779ED88 Offset: 0x779ED88 VA: 0x779ED88
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x779ED90 Offset: 0x779ED90 VA: 0x779ED90
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779ED98 Offset: 0x779ED98 VA: 0x779ED98
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x779EDA0 Offset: 0x779EDA0 VA: 0x779EDA0
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x779EDA8 Offset: 0x779EDA8 VA: 0x779EDA8
	public string get_IconSprite() { }

	[CompilerGenerated]
	// RVA: 0x779EDB0 Offset: 0x779EDB0 VA: 0x779EDB0
	private void set_IconSprite(string value) { }

	[CompilerGenerated]
	// RVA: 0x779EDB8 Offset: 0x779EDB8 VA: 0x779EDB8
	public int get_IconColor() { }

	[CompilerGenerated]
	// RVA: 0x779EDC0 Offset: 0x779EDC0 VA: 0x779EDC0
	private void set_IconColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x779EDC8 Offset: 0x779EDC8 VA: 0x779EDC8
	public int get_Size() { }

	[CompilerGenerated]
	// RVA: 0x779EDD0 Offset: 0x779EDD0 VA: 0x779EDD0
	private void set_Size(int value) { }

	[CompilerGenerated]
	// RVA: 0x779EDD8 Offset: 0x779EDD8 VA: 0x779EDD8
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	// RVA: 0x779EDE4 Offset: 0x779EDE4 VA: 0x779EDE4
	private void set_LocalPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x779EDF0 Offset: 0x779EDF0 VA: 0x779EDF0
	public int get_Count() { }

	[CompilerGenerated]
	// RVA: 0x779EDF8 Offset: 0x779EDF8 VA: 0x779EDF8
	private void set_Count(int value) { }

	[CompilerGenerated]
	// RVA: 0x779EE00 Offset: 0x779EE00 VA: 0x779EE00
	public int get_CDStartTime() { }

	[CompilerGenerated]
	// RVA: 0x779EE08 Offset: 0x779EE08 VA: 0x779EE08
	private void set_CDStartTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x779EE10 Offset: 0x779EE10 VA: 0x779EE10
	public int get_CDDurationTime() { }

	[CompilerGenerated]
	// RVA: 0x779EE18 Offset: 0x779EE18 VA: 0x779EE18
	private void set_CDDurationTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x779EE20 Offset: 0x779EE20 VA: 0x779EE20
	public bool get_Grey() { }

	[CompilerGenerated]
	// RVA: 0x779EE28 Offset: 0x779EE28 VA: 0x779EE28
	private void set_Grey(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779EE30 Offset: 0x779EE30 VA: 0x779EE30
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779EE38 Offset: 0x779EE38 VA: 0x779EE38
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779EE40 Offset: 0x779EE40 VA: 0x779EE40
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779F114 Offset: 0x779F114 VA: 0x779F114
	public void OnDestroy() { }

	// RVA: 0x779F29C Offset: 0x779F29C VA: 0x779F29C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
