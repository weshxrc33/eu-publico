// Dll : Assembly-CSharp.dll
// Namespace: 
public class CabinWaiting : MonoBehaviour // TypeDefIndex: 101
{

	// Fields
	public Transform leftDoor; // 0x20
	public Transform rightDoor; // 0x28
	public List<GameObject> lightList; // 0x30
	public Transform cloudEffectParent; // 0x38
	public Transform openDoorPos; // 0x40
	public Transform effectParent; // 0x48
	public GameObject doorLightGreen; // 0x50
	public GameObject doorLightRed; // 0x58
	public GameObject doorLightRedAlarm; // 0x60
	public string StrTrainResID; // 0x68
	public Vector3 CabinPostion; // 0x70
	public Vector3 TargetFlyPostion; // 0x7C
	public Transform SuperEmotePosition1; // 0x88
	public Transform SuperEmotePosition2; // 0x90
	public bool IsSpecialCabin; // 0x98
	private bool hasOpenDoor; // 0x99
	private bool[] lightOpenFlag; // 0xA0
	private uint windEffectAsyncID; // 0xA8
	private EntityVisualEffectManager m_EntityVisualEffectManager; // 0xB0
	private ResourceID m_TrainResID; // 0xB8
	private uint trainAsyncID; // 0xBC

	// Methods

	// RVA: 0x154A82C Offset: 0x154A82C VA: 0x154A82C
	private EntityVisualEffectManager GetVisualEffectManager() { }

	// RVA: 0x154A87C Offset: 0x154A87C VA: 0x154A87C
	private void Start() { }

	// RVA: 0x154AD94 Offset: 0x154AD94 VA: 0x154AD94
	private void OnDestroy() { }

	// RVA: 0x154AE44 Offset: 0x154AE44 VA: 0x154AE44
	public void SetRemainTime(int secTime) { }

	// RVA: 0x154AF2C Offset: 0x154AF2C VA: 0x154AF2C
	public void PlayDoorAnim() { }

	// RVA: 0x154B3A0 Offset: 0x154B3A0 VA: 0x154B3A0
	private void LoadCloudEffect() { }

	[IteratorStateMachine]
	// RVA: 0x154B758 Offset: 0x154B758 VA: 0x154B758
	private IEnumerator DoorOpen(Transform door, Vector3 startPos, Vector3 endPos, float totalTime, bool needOpenDoorOverEffect) { }

	// RVA: 0x154B2D8 Offset: 0x154B2D8 VA: 0x154B2D8
	public void PlayLightAnim(int remainTimeIndex) { }

	// RVA: 0x154AB04 Offset: 0x154AB04 VA: 0x154AB04
	private void SwitchDoorLight(CabinWaiting.DoorLightType t) { }

	// RVA: 0x154B600 Offset: 0x154B600 VA: 0x154B600
	private void LoadWindEffect() { }

	// RVA: 0x154AC90 Offset: 0x154AC90 VA: 0x154AC90
	private void LoadTrain() { }

	// RVA: 0x154B86C Offset: 0x154B86C VA: 0x154B86C
	private void OnTrainLoaded(uint uniqueid, ResourceID vfxresid, GameObject go) { }

	// RVA: 0x154BB00 Offset: 0x154BB00 VA: 0x154BB00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DoorLightType // TypeDefIndex: 99
{

	// Fields
	public int value__; // 0x0
	public const CabinWaiting.DoorLightType Green = 0;
	public const CabinWaiting.DoorLightType RedAlarm = 1;
	public const CabinWaiting.DoorLightType Red = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DoorOpen>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 100
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Transform door; // 0x20
	public Vector3 startPos; // 0x28
	public Vector3 endPos; // 0x34
	public float totalTime; // 0x40
	public bool needOpenDoorOverEffect; // 0x44
	public CabinWaiting <>4__this; // 0x48
	private float <time>5__2; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x154B840 Offset: 0x154B840 VA: 0x154B840
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x154BC4C Offset: 0x154BC4C VA: 0x154BC4C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x154BC50 Offset: 0x154BC50 VA: 0x154BC50 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x154BDAC Offset: 0x154BDAC VA: 0x154BDAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x154BDB4 Offset: 0x154BDB4 VA: 0x154BDB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x154BDF4 Offset: 0x154BDF4 VA: 0x154BDF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
