// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCustomCurvePathRepItem // TypeDefIndex: 13961
{

	// Fields
	public const int PROP_ID_PATHTYPE = -434000;
	public const int PROP_ID_LENGTH = -434001;
	public const int PROP_ID_CLOSEDLOOP = -434002;
	public const int PROP_ID_WAYPOINTS = -434003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnPathTypeChangeEvent; // 0x18
	public Action<float> OnLengthChangeEvent; // 0x20
	public Action<bool> OnClosedLoopChangeEvent; // 0x28
	public Action<List<object>> OnWayPointsChangeEvent; // 0x30
	[CompilerGenerated]
	private int <PathType>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Length>k__BackingField; // 0x3C
	[CompilerGenerated]
	private bool <ClosedLoop>k__BackingField; // 0x40
	[CompilerGenerated]
	private List<object> <WayPoints>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public int PathType { get; set; }
	public float Length { get; set; }
	public bool ClosedLoop { get; set; }
	public List<object> WayPoints { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC65C4 Offset: 0x6FC65C4 VA: 0x6FC65C4
	public int get_PathType() { }

	[CompilerGenerated]
	// RVA: 0x6FC65CC Offset: 0x6FC65CC VA: 0x6FC65CC
	private void set_PathType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC65D4 Offset: 0x6FC65D4 VA: 0x6FC65D4
	public float get_Length() { }

	[CompilerGenerated]
	// RVA: 0x6FC65DC Offset: 0x6FC65DC VA: 0x6FC65DC
	private void set_Length(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC65E4 Offset: 0x6FC65E4 VA: 0x6FC65E4
	public bool get_ClosedLoop() { }

	[CompilerGenerated]
	// RVA: 0x6FC65EC Offset: 0x6FC65EC VA: 0x6FC65EC
	private void set_ClosedLoop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC65F4 Offset: 0x6FC65F4 VA: 0x6FC65F4
	public List<object> get_WayPoints() { }

	[CompilerGenerated]
	// RVA: 0x6FC65FC Offset: 0x6FC65FC VA: 0x6FC65FC
	private void set_WayPoints(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6604 Offset: 0x6FC6604 VA: 0x6FC6604
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC660C Offset: 0x6FC660C VA: 0x6FC660C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC6614 Offset: 0x6FC6614 VA: 0x6FC6614
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC6808 Offset: 0x6FC6808 VA: 0x6FC6808
	public void OnDestroy() { }

	// RVA: 0x6FC6930 Offset: 0x6FC6930 VA: 0x6FC6930
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
