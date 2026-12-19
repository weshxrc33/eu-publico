// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimPlayable_LayerMirrorState : UGCAnimPlayable_State // TypeDefIndex: 32887
{

	// Fields
	public const string StateNamePrefix = "__FFLayerMirror_";
	private PlayableGraph m_graph; // 0xE0
	private AnimationMixerPlayable m_mixer; // 0xF0
	private readonly List<UGCAnimPlayable_LayerMirrorState.Leaf> m_leaves; // 0x100
	private readonly List<UGCAnimPlayable_LayerMirrorState.PoseSnap> m_lastPose; // 0x108
	private int m_lastPoseCount; // 0x110
	private Animator m_ffAnimator; // 0x118
	private int m_ffLayerIndex; // 0x120
	private int m_emptyClipFrames; // 0x124
	private readonly List<AnimatorClipInfo> m_clipInfoBuf; // 0x128

	// Properties
	public override Playable RootPlayable { get; }
	public override float remainingTime { get; }
	public override float duration { get; set; }

	// Methods

	// RVA: 0x57885A0 Offset: 0x57885A0 VA: 0x57885A0
	public static string MakeStateName(int ffLayerIndex) { }

	// RVA: 0x5788648 Offset: 0x5788648 VA: 0x5788648 Slot: 4
	public override Playable get_RootPlayable() { }

	// RVA: 0x5788704 Offset: 0x5788704 VA: 0x5788704 Slot: 5
	public override bool HasValidRoot() { }

	// RVA: 0x5788790 Offset: 0x5788790 VA: 0x5788790 Slot: 16
	public override float get_remainingTime() { }

	// RVA: 0x57887F4 Offset: 0x57887F4 VA: 0x57887F4 Slot: 8
	public override float get_duration() { }

	// RVA: 0x5788854 Offset: 0x5788854 VA: 0x5788854 Slot: 9
	public override void set_duration(float value) { }

	// RVA: 0x57888C4 Offset: 0x57888C4 VA: 0x57888C4
	public void Build(PlayableGraph graph, Animator ffAnimator, int ffLayerIndex, int mask = 0) { }

	// RVA: 0x57889FC Offset: 0x57889FC VA: 0x57889FC Slot: 14
	public override void StateUpdate(double animationDeltaTime) { }

	// RVA: 0x5788AB0 Offset: 0x5788AB0 VA: 0x5788AB0
	private void SampleAndApply() { }

	// RVA: 0x5788E2C Offset: 0x5788E2C VA: 0x5788E2C
	private int ApplyClipInfos(List<AnimatorClipInfo> buf, float normalizedTime, int used, ref float weightSum) { }

	// RVA: 0x5789238 Offset: 0x5789238 VA: 0x5789238
	private int FillLeftoverWithLastPose(int used, float leftover) { }

	// RVA: 0x578953C Offset: 0x578953C VA: 0x578953C
	private void CaptureLastPose(int used) { }

	// RVA: 0x5789A60 Offset: 0x5789A60 VA: 0x5789A60
	private UGCAnimPlayable_LayerMirrorState.PoseSnap RentPoseSnap(int index) { }

	// RVA: 0x5789144 Offset: 0x5789144 VA: 0x5789144
	private void ClearLastPose() { }

	// RVA: 0x57899FC Offset: 0x57899FC VA: 0x57899FC
	private static float Frac01(float normalizedTime) { }

	// RVA: 0x57897BC Offset: 0x57897BC VA: 0x57897BC
	private UGCAnimPlayable_LayerMirrorState.Leaf EnsureLeaf(int slot, AnimationClip clip) { }

	// RVA: 0x5789C04 Offset: 0x5789C04 VA: 0x5789C04
	private void RebuildLeaf(UGCAnimPlayable_LayerMirrorState.Leaf leaf, AnimationClip clip) { }

	// RVA: 0x5789FA4 Offset: 0x5789FA4 VA: 0x5789FA4 Slot: 6
	public override void PlayRoot() { }

	// RVA: 0x578A0E4 Offset: 0x578A0E4 VA: 0x578A0E4 Slot: 11
	public override void PausePlayback() { }

	// RVA: 0x578A230 Offset: 0x578A230 VA: 0x578A230 Slot: 12
	public override void ResumePlayback() { }

	// RVA: 0x578A37C Offset: 0x578A37C VA: 0x578A37C Slot: 15
	public override void Rewind(bool callPlay, bool resetLogicTime = true) { }

	// RVA: 0x578A570 Offset: 0x578A570 VA: 0x578A570
	private void ClearPlaybackCache() { }

	// RVA: 0x578A5D8 Offset: 0x578A5D8 VA: 0x578A5D8 Slot: 13
	public override void ResetToStart(bool keepPaused) { }

	// RVA: 0x578A88C Offset: 0x578A88C VA: 0x578A88C Slot: 7
	public override void DestroyPlayables() { }

	// RVA: 0x578AAFC Offset: 0x578AAFC VA: 0x578AAFC Slot: 10
	public override void ResotreWithGraphChanged(PlayableGraph graph) { }

	// RVA: 0x578AD8C Offset: 0x578AD8C VA: 0x578AD8C Slot: 18
	public override void CaptureStateSnap(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x578AE0C Offset: 0x578AE0C VA: 0x578AE0C Slot: 19
	public override void ApplySnap(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x578AED8 Offset: 0x578AED8 VA: 0x578AED8 Slot: 17
	public override UGCAnimPlayable_State CloneState() { }

	// RVA: 0x578B018 Offset: 0x578B018 VA: 0x578B018
	public void .ctor() { }

	// RVA: 0x578B154 Offset: 0x578B154 VA: 0x578B154
	public Playable <>iFixBaseProxy_get_RootPlayable() { }

	// RVA: 0x578B15C Offset: 0x578B15C VA: 0x578B15C
	public bool <>iFixBaseProxy_HasValidRoot() { }

	// RVA: 0x578B164 Offset: 0x578B164 VA: 0x578B164
	public float <>iFixBaseProxy_get_remainingTime() { }

	// RVA: 0x578B16C Offset: 0x578B16C VA: 0x578B16C
	public float <>iFixBaseProxy_get_duration() { }

	// RVA: 0x578B174 Offset: 0x578B174 VA: 0x578B174
	public void <>iFixBaseProxy_set_duration(float P0) { }

	// RVA: 0x578B17C Offset: 0x578B17C VA: 0x578B17C
	public void <>iFixBaseProxy_StateUpdate(double P0) { }

	// RVA: 0x578B184 Offset: 0x578B184 VA: 0x578B184
	public void <>iFixBaseProxy_PlayRoot() { }

	// RVA: 0x578B18C Offset: 0x578B18C VA: 0x578B18C
	public void <>iFixBaseProxy_PausePlayback() { }

	// RVA: 0x578B194 Offset: 0x578B194 VA: 0x578B194
	public void <>iFixBaseProxy_ResumePlayback() { }

	// RVA: 0x578B19C Offset: 0x578B19C VA: 0x578B19C
	public void <>iFixBaseProxy_Rewind(bool P0, bool P1) { }

	// RVA: 0x578B1A4 Offset: 0x578B1A4 VA: 0x578B1A4
	public void <>iFixBaseProxy_ResetToStart(bool P0) { }

	// RVA: 0x578B1AC Offset: 0x578B1AC VA: 0x578B1AC
	public void <>iFixBaseProxy_DestroyPlayables() { }

	// RVA: 0x578B1B4 Offset: 0x578B1B4 VA: 0x578B1B4
	public void <>iFixBaseProxy_ResotreWithGraphChanged(PlayableGraph P0) { }

	// RVA: 0x578B1BC Offset: 0x578B1BC VA: 0x578B1BC
	public void <>iFixBaseProxy_CaptureStateSnap(UGCAnimPlayableSnapClip P0) { }

	// RVA: 0x578B1C4 Offset: 0x578B1C4 VA: 0x578B1C4
	public void <>iFixBaseProxy_ApplySnap(UGCAnimPlayableSnapClip P0) { }

	// RVA: 0x578B1CC Offset: 0x578B1CC VA: 0x578B1CC
	public UGCAnimPlayable_State <>iFixBaseProxy_CloneState() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Leaf // TypeDefIndex: 32885
{

	// Fields
	public AnimationClip clip; // 0x10
	public AnimationClipPlayable playable; // 0x18
	public float length; // 0x28
	public int mixerIndex; // 0x2C

	// Methods

	// RVA: 0x5789BFC Offset: 0x5789BFC VA: 0x5789BFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PoseSnap // TypeDefIndex: 32886
{

	// Fields
	public AnimationClip clip; // 0x10
	public float time; // 0x18
	public float weight; // 0x1C

	// Methods

	// RVA: 0x5789BF4 Offset: 0x5789BF4 VA: 0x5789BF4
	public void .ctor() { }
}
