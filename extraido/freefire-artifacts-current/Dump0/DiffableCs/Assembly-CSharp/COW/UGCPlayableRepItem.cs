// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayableRepItem // TypeDefIndex: 14076
{

	// Fields
	public const int PROP_ID_PLAYING = -197000;
	public const int PROP_ID_FLAG = -197001;
	public const int PROP_ID_AUTOPLAY = -197002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnPlayingChangeEvent; // 0x18
	public Action<int> OnFlagChangeEvent; // 0x20
	public Action<bool> OnAutoPlayChangeEvent; // 0x28
	[CompilerGenerated]
	private bool <Playing>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <Flag>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <AutoPlay>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public bool Playing { get; set; }
	public int Flag { get; set; }
	public bool AutoPlay { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777C060 Offset: 0x777C060 VA: 0x777C060
	public bool get_Playing() { }

	[CompilerGenerated]
	// RVA: 0x777C068 Offset: 0x777C068 VA: 0x777C068
	private void set_Playing(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777C070 Offset: 0x777C070 VA: 0x777C070
	public int get_Flag() { }

	[CompilerGenerated]
	// RVA: 0x777C078 Offset: 0x777C078 VA: 0x777C078
	private void set_Flag(int value) { }

	[CompilerGenerated]
	// RVA: 0x777C080 Offset: 0x777C080 VA: 0x777C080
	public bool get_AutoPlay() { }

	[CompilerGenerated]
	// RVA: 0x777C088 Offset: 0x777C088 VA: 0x777C088
	private void set_AutoPlay(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777C090 Offset: 0x777C090 VA: 0x777C090
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777C098 Offset: 0x777C098 VA: 0x777C098
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777C0A0 Offset: 0x777C0A0 VA: 0x777C0A0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777C254 Offset: 0x777C254 VA: 0x777C254
	public void OnDestroy() { }

	// RVA: 0x777C36C Offset: 0x777C36C VA: 0x777C36C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
