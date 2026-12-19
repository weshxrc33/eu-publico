// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPresentSoundRepItem // TypeDefIndex: 14088
{

	// Fields
	public const int PROP_ID_SOUNDTYPE = -52000;
	public const int PROP_ID_FOLLOWTARGET = -52001;
	public const int PROP_ID_PLAYTIME = -52002;
	public const int PROP_ID_ISLOOP = -52003;
	public const int PROP_ID_VOLUME = -52004;
	public const int PROP_ID_PLAYDISTANCE = -52005;
	public const int PROP_ID_POSITION = -52006;
	public const int PROP_ID_IS3D = -52007;
	public const int PROP_ID_STATE = -52008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnSoundTypeChangeEvent; // 0x18
	public Action<string> OnFollowTargetChangeEvent; // 0x20
	public Action<int> OnPlayTimeChangeEvent; // 0x28
	public Action<bool> OnIsLoopChangeEvent; // 0x30
	public Action<int> OnVolumeChangeEvent; // 0x38
	public Action<float> OnPlayDistanceChangeEvent; // 0x40
	public Action<Vector3> OnPositionChangeEvent; // 0x48
	public Action<bool> OnIs3DChangeEvent; // 0x50
	public Action<int> OnStateChangeEvent; // 0x58
	[CompilerGenerated]
	private string <SoundType>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <PlayTime>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <IsLoop>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <Volume>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <PlayDistance>k__BackingField; // 0x7C
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x80
	[CompilerGenerated]
	private bool <Is3D>k__BackingField; // 0x8C
	[CompilerGenerated]
	private int <State>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public string SoundType { get; set; }
	public string FollowTarget { get; set; }
	public int PlayTime { get; set; }
	public bool IsLoop { get; set; }
	public int Volume { get; set; }
	public float PlayDistance { get; set; }
	public Vector3 Position { get; set; }
	public bool Is3D { get; set; }
	public int State { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77943E0 Offset: 0x77943E0 VA: 0x77943E0
	public string get_SoundType() { }

	[CompilerGenerated]
	// RVA: 0x77943E8 Offset: 0x77943E8 VA: 0x77943E8
	private void set_SoundType(string value) { }

	[CompilerGenerated]
	// RVA: 0x77943F0 Offset: 0x77943F0 VA: 0x77943F0
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x77943F8 Offset: 0x77943F8 VA: 0x77943F8
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x7794400 Offset: 0x7794400 VA: 0x7794400
	public int get_PlayTime() { }

	[CompilerGenerated]
	// RVA: 0x7794408 Offset: 0x7794408 VA: 0x7794408
	private void set_PlayTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x7794410 Offset: 0x7794410 VA: 0x7794410
	public bool get_IsLoop() { }

	[CompilerGenerated]
	// RVA: 0x7794418 Offset: 0x7794418 VA: 0x7794418
	private void set_IsLoop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7794420 Offset: 0x7794420 VA: 0x7794420
	public int get_Volume() { }

	[CompilerGenerated]
	// RVA: 0x7794428 Offset: 0x7794428 VA: 0x7794428
	private void set_Volume(int value) { }

	[CompilerGenerated]
	// RVA: 0x7794430 Offset: 0x7794430 VA: 0x7794430
	public float get_PlayDistance() { }

	[CompilerGenerated]
	// RVA: 0x7794438 Offset: 0x7794438 VA: 0x7794438
	private void set_PlayDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x7794440 Offset: 0x7794440 VA: 0x7794440
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x779444C Offset: 0x779444C VA: 0x779444C
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7794458 Offset: 0x7794458 VA: 0x7794458
	public bool get_Is3D() { }

	[CompilerGenerated]
	// RVA: 0x7794460 Offset: 0x7794460 VA: 0x7794460
	private void set_Is3D(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7794468 Offset: 0x7794468 VA: 0x7794468
	public int get_State() { }

	[CompilerGenerated]
	// RVA: 0x7794470 Offset: 0x7794470 VA: 0x7794470
	private void set_State(int value) { }

	[CompilerGenerated]
	// RVA: 0x7794478 Offset: 0x7794478 VA: 0x7794478
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7794480 Offset: 0x7794480 VA: 0x7794480
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7794488 Offset: 0x7794488 VA: 0x7794488
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779472C Offset: 0x779472C VA: 0x779472C
	public void OnDestroy() { }

	// RVA: 0x77948A4 Offset: 0x77948A4 VA: 0x77948A4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
