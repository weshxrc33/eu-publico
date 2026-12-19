// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCEntityRepItem // TypeDefIndex: 13973
{

	// Fields
	public const int PROP_ID_ENABLE = -10000;
	public const int PROP_ID_TAGSLIST = -10001;
	public const int PROP_ID_ACTIVESELF = -10002;
	public const int PROP_ID_ACTIVEPARENT = -10003;
	public const int PROP_ID_ACTIVEINHIERARCHY = -10004;
	public const int PROP_ID_ENABLELOGIC = -10005;
	public const int PROP_ID_ENTITYNAME = -10006;
	public const int PROP_ID_AOISETTING = -10007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnEnableChangeEvent; // 0x18
	public Action<List<object>> OnTagsListChangeEvent; // 0x20
	public Action<bool> OnActiveSelfChangeEvent; // 0x28
	public Action<bool> OnActiveParentChangeEvent; // 0x30
	public Action<bool> OnEnableLogicChangeEvent; // 0x38
	public Action<string> OnEntityNameChangeEvent; // 0x40
	public Action<int> OnAOISettingChangeEvent; // 0x48
	[CompilerGenerated]
	private bool <Enable>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<object> <TagsList>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <ActiveSelf>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <ActiveParent>k__BackingField; // 0x61
	[CompilerGenerated]
	private bool <EnableLogic>k__BackingField; // 0x62
	[CompilerGenerated]
	private string <EntityName>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <AOISetting>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool Enable { get; set; }
	public List<object> TagsList { get; set; }
	public bool ActiveSelf { get; set; }
	public bool ActiveParent { get; set; }
	public bool EnableLogic { get; set; }
	public string EntityName { get; set; }
	public int AOISetting { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCA988 Offset: 0x6FCA988 VA: 0x6FCA988
	public bool get_Enable() { }

	[CompilerGenerated]
	// RVA: 0x6FCA990 Offset: 0x6FCA990 VA: 0x6FCA990
	private void set_Enable(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA998 Offset: 0x6FCA998 VA: 0x6FCA998
	public List<object> get_TagsList() { }

	[CompilerGenerated]
	// RVA: 0x6FCA9A0 Offset: 0x6FCA9A0 VA: 0x6FCA9A0
	private void set_TagsList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA9A8 Offset: 0x6FCA9A8 VA: 0x6FCA9A8
	public bool get_ActiveSelf() { }

	[CompilerGenerated]
	// RVA: 0x6FCA9B0 Offset: 0x6FCA9B0 VA: 0x6FCA9B0
	private void set_ActiveSelf(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA9B8 Offset: 0x6FCA9B8 VA: 0x6FCA9B8
	public bool get_ActiveParent() { }

	[CompilerGenerated]
	// RVA: 0x6FCA9C0 Offset: 0x6FCA9C0 VA: 0x6FCA9C0
	private void set_ActiveParent(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA9C8 Offset: 0x6FCA9C8 VA: 0x6FCA9C8
	public bool get_EnableLogic() { }

	[CompilerGenerated]
	// RVA: 0x6FCA9D0 Offset: 0x6FCA9D0 VA: 0x6FCA9D0
	private void set_EnableLogic(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA9D8 Offset: 0x6FCA9D8 VA: 0x6FCA9D8
	public string get_EntityName() { }

	[CompilerGenerated]
	// RVA: 0x6FCA9E0 Offset: 0x6FCA9E0 VA: 0x6FCA9E0
	private void set_EntityName(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA9E8 Offset: 0x6FCA9E8 VA: 0x6FCA9E8
	public int get_AOISetting() { }

	[CompilerGenerated]
	// RVA: 0x6FCA9F0 Offset: 0x6FCA9F0 VA: 0x6FCA9F0
	private void set_AOISetting(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA9F8 Offset: 0x6FCA9F8 VA: 0x6FCA9F8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCAA00 Offset: 0x6FCAA00 VA: 0x6FCAA00
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCAA08 Offset: 0x6FCAA08 VA: 0x6FCAA08
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCAC60 Offset: 0x6FCAC60 VA: 0x6FCAC60
	public void OnDestroy() { }

	// RVA: 0x6FCADB8 Offset: 0x6FCADB8 VA: 0x6FCADB8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
