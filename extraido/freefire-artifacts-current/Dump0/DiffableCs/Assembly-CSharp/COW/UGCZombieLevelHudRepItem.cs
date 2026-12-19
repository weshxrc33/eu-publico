// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCZombieLevelHudRepItem // TypeDefIndex: 14170
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1036000;
	public const int PROP_ID_TOTALLEVEL = -1036001;
	public const int PROP_ID_LEVEL = -1036002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnTotalLevelChangeEvent; // 0x20
	public Action<int> OnLevelChangeEvent; // 0x28
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <TotalLevel>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Level>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public bool OpenState { get; set; }
	public int TotalLevel { get; set; }
	public int Level { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B6314 Offset: 0x77B6314 VA: 0x77B6314
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77B631C Offset: 0x77B631C VA: 0x77B631C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B6324 Offset: 0x77B6324 VA: 0x77B6324
	public int get_TotalLevel() { }

	[CompilerGenerated]
	// RVA: 0x77B632C Offset: 0x77B632C VA: 0x77B632C
	private void set_TotalLevel(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B6334 Offset: 0x77B6334 VA: 0x77B6334
	public int get_Level() { }

	[CompilerGenerated]
	// RVA: 0x77B633C Offset: 0x77B633C VA: 0x77B633C
	private void set_Level(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B6344 Offset: 0x77B6344 VA: 0x77B6344
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B634C Offset: 0x77B634C VA: 0x77B634C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B6354 Offset: 0x77B6354 VA: 0x77B6354
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B6508 Offset: 0x77B6508 VA: 0x77B6508
	public void OnDestroy() { }

	// RVA: 0x77B6620 Offset: 0x77B6620 VA: 0x77B6620
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
