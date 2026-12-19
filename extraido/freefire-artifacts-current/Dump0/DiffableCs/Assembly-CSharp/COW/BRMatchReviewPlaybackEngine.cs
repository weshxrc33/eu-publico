// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRMatchReviewPlaybackEngine // TypeDefIndex: 16063
{

	// Fields
	private const float DEFAULT_SPEED_FAST = 20;
	private const float DEFAULT_SPEED_SLOW = 2;
	private const float DEFAULT_EVENT_RANGE_SEC = 5;
	private const float DEFAULT_TRANSITION_SEC = 3;
	private float m_AutoSpeedFast; // 0x10
	private float m_AutoSpeedSlow; // 0x14
	private long m_AutoSpeedEventRangeMs; // 0x18
	private long m_AutoSpeedTransitionMs; // 0x20
	private float m_CurrentTimeMs; // 0x28
	private float m_TotalTimeMs; // 0x2C
	private float m_PlaybackSpeed; // 0x30
	private EPlaybackState m_PlaybackState; // 0x34
	private bool m_IsAutoPlay; // 0x38
	private List<long> m_SortedEventTimesMs; // 0x40

	// Methods

	// RVA: 0x1BFE258 Offset: 0x1BFE258 VA: 0x1BFE258
	public float GetCurrentTimeMs() { }

	// RVA: 0x1BFE2B0 Offset: 0x1BFE2B0 VA: 0x1BFE2B0
	public float GetTotalTimeMs() { }

	// RVA: 0x1BFE308 Offset: 0x1BFE308 VA: 0x1BFE308
	public EPlaybackState GetPlaybackState() { }

	// RVA: 0x1BFE360 Offset: 0x1BFE360 VA: 0x1BFE360
	public float GetPlaybackSpeed() { }

	// RVA: 0x1BFE3B8 Offset: 0x1BFE3B8 VA: 0x1BFE3B8
	public bool GetIsAutoPlay() { }

	// RVA: 0x1BFE410 Offset: 0x1BFE410 VA: 0x1BFE410
	public void InitPlaybackData(float totalDurationMs, List<long> eventTimesMs) { }

	// RVA: 0x1BFE738 Offset: 0x1BFE738 VA: 0x1BFE738
	public void SetPlaybackTime(float timeMs) { }

	// RVA: 0x1BFE7BC Offset: 0x1BFE7BC VA: 0x1BFE7BC
	public void SeekPlaybackTime(float timeMs) { }

	// RVA: 0x1BFE840 Offset: 0x1BFE840 VA: 0x1BFE840
	public void SetPlaybackState(EPlaybackState state) { }

	// RVA: 0x1BFE8A0 Offset: 0x1BFE8A0 VA: 0x1BFE8A0
	public void SetAutoPlay(bool autoPlay) { }

	// RVA: 0x1BFE900 Offset: 0x1BFE900 VA: 0x1BFE900
	public float EvaluateAutoSpeed(float currentTimeMs) { }

	// RVA: 0x1BFEC44 Offset: 0x1BFEC44 VA: 0x1BFEC44
	public void Reset() { }

	// RVA: 0x1BFE60C Offset: 0x1BFE60C VA: 0x1BFE60C
	private void LoadConfigSpeedParams() { }

	// RVA: 0x1BFEACC Offset: 0x1BFEACC VA: 0x1BFEACC
	private int FindClosest(List<long> sortedList, long target) { }

	// RVA: 0x1BFECC8 Offset: 0x1BFECC8 VA: 0x1BFECC8
	public void .ctor() { }
}
