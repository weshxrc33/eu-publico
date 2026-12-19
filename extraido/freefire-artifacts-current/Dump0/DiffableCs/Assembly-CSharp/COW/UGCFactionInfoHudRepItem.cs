// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFactionInfoHudRepItem // TypeDefIndex: 13976
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1028000;
	public const int PROP_ID_LEFTTEAMMATEALIVECOUNT = -1028001;
	public const int PROP_ID_RIGHTTEAMMATEALIVECOUNT = -1028002;
	public const int PROP_ID_LEFTBGCOLOR = -1028003;
	public const int PROP_ID_RIGHTBGCOLOR = -1028004;
	public const int PROP_ID_LEFTICONSPRITENAME = -1028005;
	public const int PROP_ID_RIGHTICONSPRITENAME = -1028006;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnLeftTeammateAliveCountChangeEvent; // 0x20
	public Action<int> OnRightTeammateAliveCountChangeEvent; // 0x28
	public Action<int> OnLeftBgColorChangeEvent; // 0x30
	public Action<int> OnRightBgColorChangeEvent; // 0x38
	public Action<string> OnLeftIconSpriteNameChangeEvent; // 0x40
	public Action<string> OnRightIconSpriteNameChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <LeftTeammateAliveCount>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <RightTeammateAliveCount>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <LeftBgColor>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <RightBgColor>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <LeftIconSpriteName>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <RightIconSpriteName>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool OpenState { get; set; }
	public int LeftTeammateAliveCount { get; set; }
	public int RightTeammateAliveCount { get; set; }
	public int LeftBgColor { get; set; }
	public int RightBgColor { get; set; }
	public string LeftIconSpriteName { get; set; }
	public string RightIconSpriteName { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCC004 Offset: 0x6FCC004 VA: 0x6FCC004
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FCC00C Offset: 0x6FCC00C VA: 0x6FCC00C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC014 Offset: 0x6FCC014 VA: 0x6FCC014
	public int get_LeftTeammateAliveCount() { }

	[CompilerGenerated]
	// RVA: 0x6FCC01C Offset: 0x6FCC01C VA: 0x6FCC01C
	private void set_LeftTeammateAliveCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC024 Offset: 0x6FCC024 VA: 0x6FCC024
	public int get_RightTeammateAliveCount() { }

	[CompilerGenerated]
	// RVA: 0x6FCC02C Offset: 0x6FCC02C VA: 0x6FCC02C
	private void set_RightTeammateAliveCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC034 Offset: 0x6FCC034 VA: 0x6FCC034
	public int get_LeftBgColor() { }

	[CompilerGenerated]
	// RVA: 0x6FCC03C Offset: 0x6FCC03C VA: 0x6FCC03C
	private void set_LeftBgColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC044 Offset: 0x6FCC044 VA: 0x6FCC044
	public int get_RightBgColor() { }

	[CompilerGenerated]
	// RVA: 0x6FCC04C Offset: 0x6FCC04C VA: 0x6FCC04C
	private void set_RightBgColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC054 Offset: 0x6FCC054 VA: 0x6FCC054
	public string get_LeftIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x6FCC05C Offset: 0x6FCC05C VA: 0x6FCC05C
	private void set_LeftIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC064 Offset: 0x6FCC064 VA: 0x6FCC064
	public string get_RightIconSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x6FCC06C Offset: 0x6FCC06C VA: 0x6FCC06C
	private void set_RightIconSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC074 Offset: 0x6FCC074 VA: 0x6FCC074
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCC07C Offset: 0x6FCC07C VA: 0x6FCC07C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCC084 Offset: 0x6FCC084 VA: 0x6FCC084
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCC2F4 Offset: 0x6FCC2F4 VA: 0x6FCC2F4
	public void OnDestroy() { }

	// RVA: 0x6FCC44C Offset: 0x6FCC44C VA: 0x6FCC44C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
