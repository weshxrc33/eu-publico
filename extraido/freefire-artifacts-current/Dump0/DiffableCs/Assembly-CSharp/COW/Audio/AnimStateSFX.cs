// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public class AnimStateSFX : StateMachineBehaviour // TypeDefIndex: 32670
{

	// Fields
	public string enterSoundID; // 0x18
	public string exitSoundID; // 0x20
	public string staySoundID; // 0x28
	public string audioSourceID; // 0x30
	public bool asyncPlay; // 0x38
	public bool stopStaySoundOnExit; // 0x39
	public EAudioEngineType engineType; // 0x3C
	public int audioMixerGroup; // 0x40
	private AudioPlaybackParams m_PlaybackParams; // 0x48
	private ResourceID m_EnterSound; // 0x50
	private ResourceID m_ExitSound; // 0x54
	private ResourceID m_StaySound; // 0x58
	private uint m_StaySoundPlayingID; // 0x5C
	private int m_LastLoopIndex; // 0x60

	// Methods

	// RVA: 0x56D1970 Offset: 0x56D1970 VA: 0x56D1970
	private void Awake() { }

	// RVA: 0x56D1BB0 Offset: 0x56D1BB0 VA: 0x56D1BB0 Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x56D1D58 Offset: 0x56D1D58 VA: 0x56D1D58 Slot: 5
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x56D1EEC Offset: 0x56D1EEC VA: 0x56D1EEC Slot: 6
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x56D2054 Offset: 0x56D2054 VA: 0x56D2054
	public void .ctor() { }

	// RVA: 0x56D20C8 Offset: 0x56D20C8 VA: 0x56D20C8
	public void <>iFixBaseProxy_OnStateEnter(Animator P0, AnimatorStateInfo P1, int P2) { }

	// RVA: 0x56D20FC Offset: 0x56D20FC VA: 0x56D20FC
	public void <>iFixBaseProxy_OnStateUpdate(Animator P0, AnimatorStateInfo P1, int P2) { }

	// RVA: 0x56D2130 Offset: 0x56D2130 VA: 0x56D2130
	public void <>iFixBaseProxy_OnStateExit(Animator P0, AnimatorStateInfo P1, int P2) { }
}
