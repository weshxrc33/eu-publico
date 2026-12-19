// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class IdleAnimationSwitcher : MonoBehaviour // TypeDefIndex: 32585
{

	// Fields
	[Header("Animation Clips")]
	[Tooltip("Normal idle animation (looping)")]
	public AnimationClip IdleClip; // 0x20
	[Tooltip("Special idle animation (plays once when triggered)")]
	public AnimationClip SpecialIdleClip; // 0x28
	[Header("State-dependent Objects")]
	[Tooltip("Objects enabled only during idle state")]
	public GameObject[] IdleStateObjects; // 0x30
	[Tooltip("Objects enabled only during special idle state")]
	public GameObject[] SpecialIdleStateObjects; // 0x38
	[Range(1, 120)]
	[Header("Timing Settings")]
	[Tooltip("Accumulated idle time before triggering special idle (seconds)")]
	public float TriggerInterval; // 0x40
	[Range(0, 30)]
	[Tooltip("Random variance added to interval (seconds)")]
	public float IntervalVariance; // 0x44
	[Tooltip("Round wait time to idle clip length multiples for seamless transition")]
	public bool AvoidBreakingIdleClip; // 0x48
	private Animation m_Animation; // 0x50
	private bool m_IsPlayingSpecial; // 0x58
	private float m_AccumulatedTime; // 0x5C
	private float m_CurrentThreshold; // 0x60
	private float m_IdleLength; // 0x64
	private float m_SpecialIdleLength; // 0x68

	// Properties
	public bool IsPlayingSpecialIdle { get; }

	// Methods

	// RVA: 0x566C6DC Offset: 0x566C6DC VA: 0x566C6DC
	private void Awake() { }

	// RVA: 0x566C838 Offset: 0x566C838 VA: 0x566C838
	private void OnEnable() { }

	// RVA: 0x566CF98 Offset: 0x566CF98 VA: 0x566CF98
	private void OnDisable() { }

	// RVA: 0x566CFFC Offset: 0x566CFFC VA: 0x566CFFC
	private void Update() { }

	// RVA: 0x566C970 Offset: 0x566C970 VA: 0x566C970
	private void SetupClips() { }

	// RVA: 0x566CBC8 Offset: 0x566CBC8 VA: 0x566CBC8
	private void CacheClipLengths() { }

	// RVA: 0x566CD30 Offset: 0x566CD30 VA: 0x566CD30
	private void ResetThreshold() { }

	// RVA: 0x566CE5C Offset: 0x566CE5C VA: 0x566CE5C
	private void PlayIdleInternal() { }

	// RVA: 0x566D1B0 Offset: 0x566D1B0 VA: 0x566D1B0
	private void PlaySpecialIdleInternal() { }

	// RVA: 0x566D2F4 Offset: 0x566D2F4 VA: 0x566D2F4
	private void SetObjectsActive(GameObject[] objects, bool active) { }

	// RVA: 0x566D434 Offset: 0x566D434 VA: 0x566D434
	public void TriggerSpecialIdle() { }

	// RVA: 0x566D50C Offset: 0x566D50C VA: 0x566D50C
	public void ForceReturnToIdle() { }

	// RVA: 0x566D58C Offset: 0x566D58C VA: 0x566D58C
	public bool get_IsPlayingSpecialIdle() { }

	// RVA: 0x566D5EC Offset: 0x566D5EC VA: 0x566D5EC
	public void .ctor() { }
}
