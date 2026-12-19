// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMorphObjectRepItem // TypeDefIndex: 14056
{

	// Fields
	public const int PROP_ID_PLAYER = -101000;
	public const int PROP_ID_TARGETITEMID = -101001;
	public const int PROP_ID_TARGETROTATION = -101002;
	public const int PROP_ID_TARGETSCALE = -101003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnPlayerChangeEvent; // 0x18
	public Action<int> OnTargetItemIDChangeEvent; // 0x20
	public Action<Vector3> OnTargetRotationChangeEvent; // 0x28
	public Action<Vector3> OnTargetScaleChangeEvent; // 0x30
	[CompilerGenerated]
	private string <Player>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <TargetItemID>k__BackingField; // 0x40
	[CompilerGenerated]
	private Vector3 <TargetRotation>k__BackingField; // 0x44
	[CompilerGenerated]
	private Vector3 <TargetScale>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public string Player { get; set; }
	public int TargetItemID { get; set; }
	public Vector3 TargetRotation { get; set; }
	public Vector3 TargetScale { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7774B1C Offset: 0x7774B1C VA: 0x7774B1C
	public string get_Player() { }

	[CompilerGenerated]
	// RVA: 0x7774B24 Offset: 0x7774B24 VA: 0x7774B24
	private void set_Player(string value) { }

	[CompilerGenerated]
	// RVA: 0x7774B2C Offset: 0x7774B2C VA: 0x7774B2C
	public int get_TargetItemID() { }

	[CompilerGenerated]
	// RVA: 0x7774B34 Offset: 0x7774B34 VA: 0x7774B34
	private void set_TargetItemID(int value) { }

	[CompilerGenerated]
	// RVA: 0x7774B3C Offset: 0x7774B3C VA: 0x7774B3C
	public Vector3 get_TargetRotation() { }

	[CompilerGenerated]
	// RVA: 0x7774B48 Offset: 0x7774B48 VA: 0x7774B48
	private void set_TargetRotation(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7774B54 Offset: 0x7774B54 VA: 0x7774B54
	public Vector3 get_TargetScale() { }

	[CompilerGenerated]
	// RVA: 0x7774B60 Offset: 0x7774B60 VA: 0x7774B60
	private void set_TargetScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7774B6C Offset: 0x7774B6C VA: 0x7774B6C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7774B74 Offset: 0x7774B74 VA: 0x7774B74
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7774B7C Offset: 0x7774B7C VA: 0x7774B7C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7774D6C Offset: 0x7774D6C VA: 0x7774D6C
	public void OnDestroy() { }

	// RVA: 0x7774E94 Offset: 0x7774E94 VA: 0x7774E94
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
