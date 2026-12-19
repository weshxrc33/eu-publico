// Dll : Assembly-CSharp.dll
// Namespace: 
public class LevelPhotograph : MonoBehaviour // TypeDefIndex: 137
{

	// Fields
	public float moveSpeedScale; // 0x20
	public Vector2 XMoveRange; // 0x24
	public Vector2 YMoveRange; // 0x2C
	public float MAX_FOV; // 0x34
	public float MIN_FOV; // 0x38
	public string EventLogClickType; // 0x40
	public string SoundId; // 0x48
	public string EffectId; // 0x50
	public Transform EffectObject; // 0x58
	public float EffectShowTime; // 0x60
	public bool IsCoverDefaultSound; // 0x64
	private Camera PhotoCamera; // 0x68
	private float m_OrgFOV; // 0x70
	private bool m_IsPlayerInTrigger; // 0x74
	[HideInInspector]
	public ResourceID SoundResId; // 0x78
	private UIModelMatch m_ModelMatch; // 0x80
	private OMDOLGHHCIC m_AsyncLoadTickets; // 0x88
	public float BanTriggerMatchTime; // 0x90
	private bool m_IsTraingMode; // 0x94
	private bool m_IsInPhotogragphMode; // 0x95

	// Properties
	public bool IsPlayerInTrigger { get; }
	public bool IsInPhotographMode { get; }

	// Methods

	// RVA: 0x1552738 Offset: 0x1552738 VA: 0x1552738
	public bool get_IsPlayerInTrigger() { }

	// RVA: 0x1552740 Offset: 0x1552740 VA: 0x1552740
	public bool get_IsInPhotographMode() { }

	// RVA: 0x1552748 Offset: 0x1552748 VA: 0x1552748
	private void Start() { }

	// RVA: 0x1552AF8 Offset: 0x1552AF8 VA: 0x1552AF8
	private void OnDestroy() { }

	// RVA: 0x1552D70 Offset: 0x1552D70 VA: 0x1552D70
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x1552F50 Offset: 0x1552F50 VA: 0x1552F50
	public void OnTriggerExit(Collider other) { }

	// RVA: 0x1553244 Offset: 0x1553244 VA: 0x1553244
	private void FixedUpdate() { }

	// RVA: 0x15531B0 Offset: 0x15531B0 VA: 0x15531B0
	private void OnPlayerExit() { }

	// RVA: 0x155333C Offset: 0x155333C VA: 0x155333C
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x15534C8 Offset: 0x15534C8 VA: 0x15534C8
	private void EnterPhotographMode() { }

	// RVA: 0x1553818 Offset: 0x1553818 VA: 0x1553818
	private void ExitPhotographMode() { }

	// RVA: 0x1553BD0 Offset: 0x1553BD0 VA: 0x1553BD0
	public void TakePhoto() { }

	// RVA: 0x1553FF4 Offset: 0x1553FF4 VA: 0x1553FF4
	private void DelegateAsyncLoadVFX(uint ticket, bool succeeded, Object obj) { }

	[IteratorStateMachine]
	// RVA: 0x1553F7C Offset: 0x1553F7C VA: 0x1553F7C
	private IEnumerator ShowEffect() { }

	// RVA: 0x15542BC Offset: 0x15542BC VA: 0x15542BC
	private void Update() { }

	// RVA: 0x15546C4 Offset: 0x15546C4 VA: 0x15546C4
	private void AdjustCameraFOV(float fovScale) { }

	// RVA: 0x15545B0 Offset: 0x15545B0 VA: 0x15545B0
	private UserControlAxisData GetAxisData(int axisIndex) { }

	// RVA: 0x155470C Offset: 0x155470C VA: 0x155470C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowEffect>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 136
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LevelPhotograph <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1554290 Offset: 0x1554290 VA: 0x1554290
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1554808 Offset: 0x1554808 VA: 0x1554808 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x155480C Offset: 0x155480C VA: 0x155480C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1554910 Offset: 0x1554910 VA: 0x1554910 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1554918 Offset: 0x1554918 VA: 0x1554918 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1554958 Offset: 0x1554958 VA: 0x1554958 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
