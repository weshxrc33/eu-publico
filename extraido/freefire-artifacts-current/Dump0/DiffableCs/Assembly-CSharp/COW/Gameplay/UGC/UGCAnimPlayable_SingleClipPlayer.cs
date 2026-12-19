// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[DefaultMember("Item")]
public class UGCAnimPlayable_SingleClipPlayer : UGCAnimPlayable_IClipPlayer // TypeDefIndex: 32891
{

	// Fields
	[CompilerGenerated]
	private string <name>k__BackingField; // 0x10
	private AnimationMixerPlayable m_Mixer; // 0x18
	public PlayableGraph m_graph; // 0x28
	private List<UGCAnimPlayable_State> m_allClipStates; // 0x38
	private bool m_isAllDone; // 0x40
	private List<UGCAnimPlayable_State> m_playingClipStates; // 0x48
	private int m_mixerInputCount; // 0x50
	private List<UGCAnimPlayable_State> m_queuedStates; // 0x58
	private bool[] m_tempSnapClipStatus; // 0x60
	private float m_remainTime; // 0x68
	private float m_userWeight; // 0x6C
	private float m_fadeWeight; // 0x70
	private bool m_isFading; // 0x74
	private float m_fadeTime; // 0x78
	private float m_fadeSpeed; // 0x7C
	private float m_targetFadeWeight; // 0x80
	private bool m_isWeightDirty; // 0x84
	private float m_defaultFadeDuration; // 0x88
	private int m_applySnapVisitID; // 0x8C

	// Properties
	public string name { get; set; }
	public Playable RootPlayable { get; }
	public List<UGCAnimPlayable_State> AllClipStates { get; }
	public bool IsAllDone { get; }
	public int StateCount { get; }
	public UGCAnimPlayable_State Item { get; }
	public bool isPlaying { get; }
	public bool isEmpty { get; }
	public bool isQueueEmpty { get; }
	public float remainTime { get; }
	public UGCAnimPlayable_State Item { get; }
	public bool isWeightDirty { get; set; }
	public float weight { get; }
	public float userWeight { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x578E798 Offset: 0x578E798 VA: 0x578E798 Slot: 4
	public string get_name() { }

	[CompilerGenerated]
	// RVA: 0x578E7A0 Offset: 0x578E7A0 VA: 0x578E7A0 Slot: 5
	public void set_name(string value) { }

	// RVA: 0x578E7A8 Offset: 0x578E7A8 VA: 0x578E7A8 Slot: 26
	public Playable get_RootPlayable() { }

	// RVA: 0x578E864 Offset: 0x578E864 VA: 0x578E864
	public List<UGCAnimPlayable_State> get_AllClipStates() { }

	// RVA: 0x578CF9C Offset: 0x578CF9C VA: 0x578CF9C
	public void Create(PlayableGraph graph) { }

	// RVA: 0x578E8C4 Offset: 0x578E8C4 VA: 0x578E8C4 Slot: 40
	public void Clear(bool isDestroy, int maskState = 0) { }

	// RVA: 0x578EE2C Offset: 0x578EE2C VA: 0x578EE2C Slot: 41
	public void Resume() { }

	// RVA: 0x578EF48 Offset: 0x578EF48 VA: 0x578EF48 Slot: 33
	public void Pause() { }

	// RVA: 0x578F04C Offset: 0x578F04C VA: 0x578F04C Slot: 42
	public void ResetPlayingStates() { }

	// RVA: 0x578F16C Offset: 0x578F16C VA: 0x578F16C Slot: 30
	public void ResotreWithGraphChanged(PlayableGraph graph) { }

	// RVA: 0x578F3B0 Offset: 0x578F3B0 VA: 0x578F3B0 Slot: 27
	public bool get_IsAllDone() { }

	// RVA: 0x578F410 Offset: 0x578F410 VA: 0x578F410 Slot: 28
	public int get_StateCount() { }

	[IDTag(0)]
	// RVA: 0x578F498 Offset: 0x578F498 VA: 0x578F498 Slot: 29
	public UGCAnimPlayable_State get_Item(int index) { }

	// RVA: 0x578F570 Offset: 0x578F570 VA: 0x578F570 Slot: 6
	public int AddClip(string name, AnimationClip clip, int mask = 0) { }

	// RVA: 0x578F804 Offset: 0x578F804 VA: 0x578F804
	public int AddBlendProxy(string stateName, IList<string> originalNames, IList<AnimationClip> ugcClips, Animator ffAnimator, int ffLayerIndex, int mask = 0) { }

	// RVA: 0x578FAB4 Offset: 0x578FAB4 VA: 0x578FAB4 Slot: 7
	public int AddFFProxyState(Animator ffAnimator, int ffLayerIndex, int mask = 0) { }

	// RVA: 0x578FDA8 Offset: 0x578FDA8 VA: 0x578FDA8
	private void updateQueuedStateDelayTime(float deltaTime) { }

	// RVA: 0x578FEB0 Offset: 0x578FEB0 VA: 0x578FEB0 Slot: 25
	public float PlayerUpdate(double animationDeltaTime) { }

	// RVA: 0x5790ADC Offset: 0x5790ADC VA: 0x5790ADC
	private void normalizeConnectedWeights() { }

	// RVA: 0x5790C58 Offset: 0x5790C58 VA: 0x5790C58 Slot: 24
	public UGCAnimPlayable_State getStateByName(string stateName) { }

	[IDTag(0)]
	// RVA: 0x5790D78 Offset: 0x5790D78 VA: 0x5790D78
	public UGCAnimPlayable_State getUnusedState(int stateID) { }

	[IDTag(1)]
	// RVA: 0x5790EA8 Offset: 0x5790EA8 VA: 0x5790EA8
	public UGCAnimPlayable_State getUnusedState(string stateName) { }

	// RVA: 0x5790F58 Offset: 0x5790F58 VA: 0x5790F58
	private void clearQueue() { }

	// RVA: 0x579106C Offset: 0x579106C VA: 0x579106C Slot: 31
	public void Stop() { }

	// RVA: 0x57911E4 Offset: 0x57911E4 VA: 0x57911E4 Slot: 32
	public void StopState(string stateName) { }

	// RVA: 0x579136C Offset: 0x579136C VA: 0x579136C
	private bool fadeOutAllPlayingState(float fadeTime) { }

	// RVA: 0x5791488 Offset: 0x5791488 VA: 0x5791488
	private void onRequestPlay(UGCAnimPlayable_State state) { }

	[IDTag(0)]
	// RVA: 0x57916F4 Offset: 0x57916F4 VA: 0x57916F4 Slot: 8
	public UGCAnimPlayable_State Play(string stateName, float duration = -1) { }

	[IDTag(0)]
	// RVA: 0x5791800 Offset: 0x5791800 VA: 0x5791800 Slot: 9
	public UGCAnimPlayable_State CrossFade(string stateName, float fadeTime = 0.2, float duration = -1) { }

	// RVA: 0x57906F8 Offset: 0x57906F8 VA: 0x57906F8
	private void crossFadeState(UGCAnimPlayable_State state, float fadeTime, bool needClearQueue, float duration) { }

	[IDTag(0)]
	// RVA: 0x57918B0 Offset: 0x57918B0 VA: 0x57918B0 Slot: 10
	public UGCAnimPlayable_State PlayQueued(string stateName, float duration = -1) { }

	[IDTag(0)]
	// RVA: 0x5791938 Offset: 0x5791938 VA: 0x5791938 Slot: 11
	public UGCAnimPlayable_State CrossFadeQueued(string stateName, float fadeTime = 0.2, float duration = -1) { }

	[IDTag(1)]
	// RVA: 0x5791AE0 Offset: 0x5791AE0 VA: 0x5791AE0 Slot: 12
	public UGCAnimPlayable_State Play(int stateID, float duration = -1) { }

	[IDTag(1)]
	// RVA: 0x5791BF8 Offset: 0x5791BF8 VA: 0x5791BF8 Slot: 13
	public UGCAnimPlayable_State CrossFade(int stateID, float fadeTime = 0.2, float duration = -1) { }

	[IDTag(1)]
	// RVA: 0x5791CA8 Offset: 0x5791CA8 VA: 0x5791CA8 Slot: 14
	public UGCAnimPlayable_State PlayQueued(int stateID, float delayTime = 0, float duration = -1) { }

	[IDTag(1)]
	// RVA: 0x5791D3C Offset: 0x5791D3C VA: 0x5791D3C Slot: 15
	public UGCAnimPlayable_State CrossFadeQueued(int stateID, float fadeTime = 0.2, float delayTime = 0, float duration = -1) { }

	// RVA: 0x5791EE8 Offset: 0x5791EE8 VA: 0x5791EE8 Slot: 18
	public bool get_isPlaying() { }

	// RVA: 0x5791F98 Offset: 0x5791F98 VA: 0x5791F98 Slot: 19
	public bool get_isEmpty() { }

	// RVA: 0x5792044 Offset: 0x5792044 VA: 0x5792044 Slot: 20
	public bool get_isQueueEmpty() { }

	// RVA: 0x57920D4 Offset: 0x57920D4 VA: 0x57920D4 Slot: 21
	public float get_remainTime() { }

	// RVA: 0x5792134 Offset: 0x5792134 VA: 0x5792134 Slot: 22
	public bool IsPlaying(string stateName) { }

	[IDTag(1)]
	// RVA: 0x5792230 Offset: 0x5792230 VA: 0x5792230 Slot: 23
	public UGCAnimPlayable_State get_Item(string name) { }

	// RVA: 0x5790848 Offset: 0x5790848 VA: 0x5790848 Slot: 34
	public void FadeTo(float targetWeight, float inFadeTime) { }

	// RVA: 0x579229C Offset: 0x579229C VA: 0x579229C Slot: 35
	public bool get_isWeightDirty() { }

	// RVA: 0x57922FC Offset: 0x57922FC VA: 0x57922FC Slot: 36
	public void set_isWeightDirty(bool value) { }

	// RVA: 0x5792364 Offset: 0x5792364 VA: 0x5792364 Slot: 37
	public float get_weight() { }

	// RVA: 0x57923C8 Offset: 0x57923C8 VA: 0x57923C8 Slot: 38
	public float get_userWeight() { }

	// RVA: 0x5792428 Offset: 0x5792428 VA: 0x5792428 Slot: 39
	public void set_userWeight(float value) { }

	// RVA: 0x57904E4 Offset: 0x57904E4 VA: 0x57904E4
	private bool updateFade() { }

	// RVA: 0x57924A4 Offset: 0x57924A4 VA: 0x57924A4 Slot: 16
	public bool CaptureLayerSnap(UGCAnimPlayableSnapLayer snap) { }

	// RVA: 0x5792854 Offset: 0x5792854 VA: 0x5792854 Slot: 17
	public void ApplySnap(UGCAnimPlayableSnapLayer snap) { }

	// RVA: 0x578CEAC Offset: 0x578CEAC VA: 0x578CEAC
	public void .ctor() { }
}
