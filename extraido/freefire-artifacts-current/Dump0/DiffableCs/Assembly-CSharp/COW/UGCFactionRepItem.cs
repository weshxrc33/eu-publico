// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFactionRepItem // TypeDefIndex: 13977
{

	// Fields
	public const int PROP_ID_ISACE = -118000;
	public const int PROP_ID_ALLPLAYERS = -118001;
	public const int PROP_ID_FRIENDLYFACTIONS = -118002;
	public const int PROP_ID_HOSTILEFACTIONS = -118003;
	public const int PROP_ID_ISSHOWHUDNAME = -118004;
	public const int PROP_ID_ISSHOWMAPINFO = -118005;
	public const int PROP_ID_ISSHOWTAG = -118006;
	public const int PROP_ID_ISSHOWSCAN = -118007;
	public const int PROP_ID_ALLMEMBERS = -118008;
	public const int PROP_ID_ISSHOWQUICKMESSAGE = -118009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<List<object>> OnFriendlyFactionsChangeEvent; // 0x18
	public Action<List<object>> OnHostileFactionsChangeEvent; // 0x20
	public Action<bool> OnIsShowHudNameChangeEvent; // 0x28
	public Action<bool> OnIsShowMapInfoChangeEvent; // 0x30
	public Action<bool> OnIsShowTagChangeEvent; // 0x38
	public Action<bool> OnIsShowScanChangeEvent; // 0x40
	public Action<List<object>> OnAllMembersChangeEvent; // 0x48
	public Action<bool> OnIsShowQuickMessageChangeEvent; // 0x50
	[CompilerGenerated]
	private List<object> <FriendlyFactions>k__BackingField; // 0x58
	[CompilerGenerated]
	private List<object> <HostileFactions>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <IsShowHudName>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <IsShowMapInfo>k__BackingField; // 0x69
	[CompilerGenerated]
	private bool <IsShowTag>k__BackingField; // 0x6A
	[CompilerGenerated]
	private bool <IsShowScan>k__BackingField; // 0x6B
	[CompilerGenerated]
	private List<object> <AllMembers>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <IsShowQuickMessage>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x80

	// Properties
	public List<object> FriendlyFactions { get; set; }
	public List<object> HostileFactions { get; set; }
	public bool IsShowHudName { get; set; }
	public bool IsShowMapInfo { get; set; }
	public bool IsShowTag { get; set; }
	public bool IsShowScan { get; set; }
	public List<object> AllMembers { get; set; }
	public bool IsShowQuickMessage { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCC678 Offset: 0x6FCC678 VA: 0x6FCC678
	public List<object> get_FriendlyFactions() { }

	[CompilerGenerated]
	// RVA: 0x6FCC680 Offset: 0x6FCC680 VA: 0x6FCC680
	private void set_FriendlyFactions(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC688 Offset: 0x6FCC688 VA: 0x6FCC688
	public List<object> get_HostileFactions() { }

	[CompilerGenerated]
	// RVA: 0x6FCC690 Offset: 0x6FCC690 VA: 0x6FCC690
	private void set_HostileFactions(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC698 Offset: 0x6FCC698 VA: 0x6FCC698
	public bool get_IsShowHudName() { }

	[CompilerGenerated]
	// RVA: 0x6FCC6A0 Offset: 0x6FCC6A0 VA: 0x6FCC6A0
	private void set_IsShowHudName(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC6A8 Offset: 0x6FCC6A8 VA: 0x6FCC6A8
	public bool get_IsShowMapInfo() { }

	[CompilerGenerated]
	// RVA: 0x6FCC6B0 Offset: 0x6FCC6B0 VA: 0x6FCC6B0
	private void set_IsShowMapInfo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC6B8 Offset: 0x6FCC6B8 VA: 0x6FCC6B8
	public bool get_IsShowTag() { }

	[CompilerGenerated]
	// RVA: 0x6FCC6C0 Offset: 0x6FCC6C0 VA: 0x6FCC6C0
	private void set_IsShowTag(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC6C8 Offset: 0x6FCC6C8 VA: 0x6FCC6C8
	public bool get_IsShowScan() { }

	[CompilerGenerated]
	// RVA: 0x6FCC6D0 Offset: 0x6FCC6D0 VA: 0x6FCC6D0
	private void set_IsShowScan(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC6D8 Offset: 0x6FCC6D8 VA: 0x6FCC6D8
	public List<object> get_AllMembers() { }

	[CompilerGenerated]
	// RVA: 0x6FCC6E0 Offset: 0x6FCC6E0 VA: 0x6FCC6E0
	private void set_AllMembers(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC6E8 Offset: 0x6FCC6E8 VA: 0x6FCC6E8
	public bool get_IsShowQuickMessage() { }

	[CompilerGenerated]
	// RVA: 0x6FCC6F0 Offset: 0x6FCC6F0 VA: 0x6FCC6F0
	private void set_IsShowQuickMessage(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCC6F8 Offset: 0x6FCC6F8 VA: 0x6FCC6F8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCC700 Offset: 0x6FCC700 VA: 0x6FCC700
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCC708 Offset: 0x6FCC708 VA: 0x6FCC708
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCC9A0 Offset: 0x6FCC9A0 VA: 0x6FCC9A0
	public void OnDestroy() { }

	// RVA: 0x6FCCB08 Offset: 0x6FCCB08 VA: 0x6FCCB08
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
