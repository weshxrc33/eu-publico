// Dll : Assembly-CSharp.dll
// Namespace: 
public class MeteorEffectController : MonoBehaviour // TypeDefIndex: 342
{

	// Fields
	public GameObject meteorPrefab; // 0x20
	[Header("Daily Random Meteor")]
	public int meteorStartHour; // 0x28
	public int meteorEndHour; // 0x2C
	public int[] timeSegments; // 0x30
	private bool isDuringMeteorShower; // 0x38
	private int generalMeteorDuration; // 0x3C
	private GameObject instance; // 0x40
	private ParticleSystem[] particles; // 0x48
	public string meteorSpecificTime; // 0x50
	private int weatherNightEnd; // 0x58
	private int weatherNightStart; // 0x5C
	[CompilerGenerated]
	private Queue<MeteorEffectController.MeteorShowerTime> <pendingShowTime>k__BackingField; // 0x60

	// Properties
	public Queue<MeteorEffectController.MeteorShowerTime> pendingShowTime { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FEAD70 Offset: 0x1FEAD70 VA: 0x1FEAD70
	public Queue<MeteorEffectController.MeteorShowerTime> get_pendingShowTime() { }

	[CompilerGenerated]
	// RVA: 0x1FEAD78 Offset: 0x1FEAD78 VA: 0x1FEAD78
	private void set_pendingShowTime(Queue<MeteorEffectController.MeteorShowerTime> value) { }

	// RVA: 0x1FEAD80 Offset: 0x1FEAD80 VA: 0x1FEAD80
	private void Awake() { }

	// RVA: 0x1FEAF98 Offset: 0x1FEAF98 VA: 0x1FEAF98
	private void OnEnable() { }

	[SkipRename]
	// RVA: 0x1FEB588 Offset: 0x1FEB588 VA: 0x1FEB588
	private void TickMeteorShower() { }

	// RVA: 0x1FEBB28 Offset: 0x1FEBB28 VA: 0x1FEBB28
	private void OnDestroy() { }

	// RVA: 0x1FEBC74 Offset: 0x1FEBC74 VA: 0x1FEBC74
	private DateTime GetDayOfTheNight(DateTime time) { }

	// RVA: 0x1FEB638 Offset: 0x1FEB638 VA: 0x1FEB638
	private bool IsInMeteorShowerTime() { }

	// RVA: 0x1FEB830 Offset: 0x1FEB830 VA: 0x1FEB830
	private void StartMeteorShower() { }

	// RVA: 0x1FEBABC Offset: 0x1FEBABC VA: 0x1FEBABC
	private void StopMeteorShower() { }

	// RVA: 0x1FEBD6C Offset: 0x1FEBD6C VA: 0x1FEBD6C
	private void OnMeteorSpecificTimeUpdate(string newMeteorSpecificTime) { }

	// RVA: 0x1FEB028 Offset: 0x1FEB028 VA: 0x1FEB028
	private void UpdatePendingShowData() { }

	// RVA: 0x1FEBDCC Offset: 0x1FEBDCC VA: 0x1FEBDCC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct MeteorShowerTime // TypeDefIndex: 341
{

	// Fields
	public DateTime startTime; // 0x0
	public DateTime endTime; // 0x8
	public bool isRandom; // 0x10
}
