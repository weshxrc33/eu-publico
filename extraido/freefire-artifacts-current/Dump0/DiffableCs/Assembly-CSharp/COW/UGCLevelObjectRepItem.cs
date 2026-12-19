// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLevelObjectRepItem // TypeDefIndex: 14034
{

	// Fields
	public const int PROP_ID_NAME = -16000;
	public const int PROP_ID_ITEMID = -16001;
	public const int PROP_ID_ISNAVMESHSTATIC = -16002;
	public const int PROP_ID_ISDYNAMICOBSTACLE = -16003;
	public const int PROP_ID_ISASYNCLOAD = -16004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnNameChangeEvent; // 0x18
	public Action<int> OnItemIDChangeEvent; // 0x20
	public Action<bool> OnIsNavMeshStaticChangeEvent; // 0x28
	public Action<bool> OnIsDynamicObstacleChangeEvent; // 0x30
	public Action<bool> OnIsAsyncLoadChangeEvent; // 0x38
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <ItemID>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <IsNavMeshStatic>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <IsDynamicObstacle>k__BackingField; // 0x4D
	[CompilerGenerated]
	private bool <IsAsyncLoad>k__BackingField; // 0x4E
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string Name { get; set; }
	public int ItemID { get; set; }
	public bool IsNavMeshStatic { get; set; }
	public bool IsDynamicObstacle { get; set; }
	public bool IsAsyncLoad { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x725206C Offset: 0x725206C VA: 0x725206C
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x7252074 Offset: 0x7252074 VA: 0x7252074
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x725207C Offset: 0x725207C VA: 0x725207C
	public int get_ItemID() { }

	[CompilerGenerated]
	// RVA: 0x7252084 Offset: 0x7252084 VA: 0x7252084
	private void set_ItemID(int value) { }

	[CompilerGenerated]
	// RVA: 0x725208C Offset: 0x725208C VA: 0x725208C
	public bool get_IsNavMeshStatic() { }

	[CompilerGenerated]
	// RVA: 0x7252094 Offset: 0x7252094 VA: 0x7252094
	private void set_IsNavMeshStatic(bool value) { }

	[CompilerGenerated]
	// RVA: 0x725209C Offset: 0x725209C VA: 0x725209C
	public bool get_IsDynamicObstacle() { }

	[CompilerGenerated]
	// RVA: 0x72520A4 Offset: 0x72520A4 VA: 0x72520A4
	private void set_IsDynamicObstacle(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72520AC Offset: 0x72520AC VA: 0x72520AC
	public bool get_IsAsyncLoad() { }

	[CompilerGenerated]
	// RVA: 0x72520B4 Offset: 0x72520B4 VA: 0x72520B4
	private void set_IsAsyncLoad(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72520BC Offset: 0x72520BC VA: 0x72520BC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x72520C4 Offset: 0x72520C4 VA: 0x72520C4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x72520CC Offset: 0x72520CC VA: 0x72520CC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72522CC Offset: 0x72522CC VA: 0x72522CC
	public void OnDestroy() { }

	// RVA: 0x7252404 Offset: 0x7252404 VA: 0x7252404
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
