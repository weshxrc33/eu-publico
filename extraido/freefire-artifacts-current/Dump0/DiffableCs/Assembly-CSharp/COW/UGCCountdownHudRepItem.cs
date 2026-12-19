// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCountdownHudRepItem // TypeDefIndex: 13958
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1010000;
	public const int PROP_ID_DURATION = -1010001;
	public const int PROP_ID_BASETIME = -1010002;
	public const int PROP_ID_UPDATETYPE = -1010003;
	public const int PROP_ID_OFFSET = -1010004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnDurationChangeEvent; // 0x20
	public Action<int> OnBaseTimeChangeEvent; // 0x28
	public Action<int> OnUpdateTypeChangeEvent; // 0x30
	public Action<Vector3> OnOffsetChangeEvent; // 0x38
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <Duration>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <BaseTime>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <UpdateType>k__BackingField; // 0x4C
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public bool OpenState { get; set; }
	public int Duration { get; set; }
	public int BaseTime { get; set; }
	public int UpdateType { get; set; }
	public Vector3 Offset { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC5494 Offset: 0x6FC5494 VA: 0x6FC5494
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FC549C Offset: 0x6FC549C VA: 0x6FC549C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC54A4 Offset: 0x6FC54A4 VA: 0x6FC54A4
	public int get_Duration() { }

	[CompilerGenerated]
	// RVA: 0x6FC54AC Offset: 0x6FC54AC VA: 0x6FC54AC
	private void set_Duration(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC54B4 Offset: 0x6FC54B4 VA: 0x6FC54B4
	public int get_BaseTime() { }

	[CompilerGenerated]
	// RVA: 0x6FC54BC Offset: 0x6FC54BC VA: 0x6FC54BC
	private void set_BaseTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC54C4 Offset: 0x6FC54C4 VA: 0x6FC54C4
	public int get_UpdateType() { }

	[CompilerGenerated]
	// RVA: 0x6FC54CC Offset: 0x6FC54CC VA: 0x6FC54CC
	private void set_UpdateType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC54D4 Offset: 0x6FC54D4 VA: 0x6FC54D4
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x6FC54E0 Offset: 0x6FC54E0 VA: 0x6FC54E0
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC54EC Offset: 0x6FC54EC VA: 0x6FC54EC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC54F4 Offset: 0x6FC54F4 VA: 0x6FC54F4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC54FC Offset: 0x6FC54FC VA: 0x6FC54FC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC56FC Offset: 0x6FC56FC VA: 0x6FC56FC
	public void OnDestroy() { }

	// RVA: 0x6FC5834 Offset: 0x6FC5834 VA: 0x6FC5834
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
