// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public class MusicTransitionData // TypeDefIndex: 32689
{

	// Fields
	private MusicTransitionRule m_TransitionRule; // 0x10
	public TransitionStatus ExitStatus; // 0x18
	public TransitionStatus EnterStatus; // 0x1C
	public readonly TransitionExitPosition ExitPosition; // 0x20
	public readonly TransitionEnterPosition EnterPosition; // 0x24
	private float m_BaseTimeStamp; // 0x28
	private float m_ExitTimeStamp; // 0x2C
	private float m_EnterTimeStamp; // 0x30
	public int EnterSample; // 0x34
	public float LastCheckTime; // 0x38

	// Properties
	public float ExitOffset { get; }
	public float EnterOffset { get; }
	public float FadeOutTime { get; }
	public float FadeInTime { get; }
	public float TimeUntilTransition { get; }
	public float TimeUntilExit { get; }
	public float TimeUntilEnter { get; }

	// Methods

	// RVA: 0x56D7A4C Offset: 0x56D7A4C VA: 0x56D7A4C
	public void .ctor(MusicTransitionRule transitionRule) { }

	// RVA: 0x56D924C Offset: 0x56D924C VA: 0x56D924C
	public float get_ExitOffset() { }

	// RVA: 0x56D8FF0 Offset: 0x56D8FF0 VA: 0x56D8FF0
	public float get_EnterOffset() { }

	// RVA: 0x56D8D04 Offset: 0x56D8D04 VA: 0x56D8D04
	public float get_FadeOutTime() { }

	// RVA: 0x56D8D7C Offset: 0x56D8D7C VA: 0x56D8D7C
	public float get_FadeInTime() { }

	// RVA: 0x56D92C4 Offset: 0x56D92C4 VA: 0x56D92C4
	public float get_TimeUntilTransition() { }

	// RVA: 0x56D85DC Offset: 0x56D85DC VA: 0x56D85DC
	public float get_TimeUntilExit() { }

	// RVA: 0x56D8914 Offset: 0x56D8914 VA: 0x56D8914
	public float get_TimeUntilEnter() { }

	// RVA: 0x56D830C Offset: 0x56D830C VA: 0x56D830C
	public void SetTimeStamps(float baseDelay, float preEntryTime) { }
}
