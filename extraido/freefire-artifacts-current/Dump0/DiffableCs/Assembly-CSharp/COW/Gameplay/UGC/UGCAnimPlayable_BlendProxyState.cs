// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimPlayable_BlendProxyState : UGCAnimPlayable_State // TypeDefIndex: 32883
{

	// Fields
	private PlayableGraph m_graph; // 0xE0
	private AnimationMixerPlayable m_blendMixer; // 0xF0
	private readonly List<UGCAnimPlayable_BlendProxyState.Leaf> m_leaves; // 0x100
	private readonly Dictionary<string, int> m_originalNameToLeaf; // 0x108
	private float[] m_leafWeights; // 0x110
	private float m_representativeLen; // 0x118
	private Animator m_ffAnimator; // 0x120
	private int m_ffLayerIndex; // 0x128
	private readonly List<AnimatorClipInfoEx> m_clipInfoBuf; // 0x130

	// Properties
	public override Playable RootPlayable { get; }
	public override float remainingTime { get; }
	public override float duration { get; set; }

	// Methods

	// RVA: 0x5785F80 Offset: 0x5785F80 VA: 0x5785F80 Slot: 4
	public override Playable get_RootPlayable() { }

	// RVA: 0x578603C Offset: 0x578603C VA: 0x578603C Slot: 5
	public override bool HasValidRoot() { }

	// RVA: 0x57860C8 Offset: 0x57860C8 VA: 0x57860C8 Slot: 16
	public override float get_remainingTime() { }

	// RVA: 0x578612C Offset: 0x578612C VA: 0x578612C Slot: 8
	public override float get_duration() { }

	// RVA: 0x578618C Offset: 0x578618C VA: 0x578618C Slot: 9
	public override void set_duration(float value) { }

	// RVA: 0x57861FC Offset: 0x57861FC VA: 0x57861FC
	public void Build(string stateName, PlayableGraph graph, IList<string> originalNames, IList<AnimationClip> ugcClips, Animator ffAnimator, int ffLayerIndex, int mask = 0) { }

	// RVA: 0x5786A88 Offset: 0x5786A88 VA: 0x5786A88 Slot: 14
	public override void StateUpdate(double animationDeltaTime) { }

	// RVA: 0x5786B3C Offset: 0x5786B3C VA: 0x5786B3C
	private void SampleAndApply() { }

	// RVA: 0x5786FB0 Offset: 0x5786FB0 VA: 0x5786FB0
	private float AccumulateWeights(List<AnimatorClipInfoEx> buf) { }

	// RVA: 0x5787230 Offset: 0x5787230 VA: 0x5787230 Slot: 6
	public override void PlayRoot() { }

	// RVA: 0x5787370 Offset: 0x5787370 VA: 0x5787370 Slot: 11
	public override void PausePlayback() { }

	// RVA: 0x57874BC Offset: 0x57874BC VA: 0x57874BC Slot: 12
	public override void ResumePlayback() { }

	// RVA: 0x5787608 Offset: 0x5787608 VA: 0x5787608 Slot: 15
	public override void Rewind(bool callPlay, bool resetLogicTime = true) { }

	// RVA: 0x57877B8 Offset: 0x57877B8 VA: 0x57877B8 Slot: 13
	public override void ResetToStart(bool keepPaused) { }

	// RVA: 0x5787A28 Offset: 0x5787A28 VA: 0x5787A28 Slot: 7
	public override void DestroyPlayables() { }

	// RVA: 0x5787C18 Offset: 0x5787C18 VA: 0x5787C18 Slot: 10
	public override void ResotreWithGraphChanged(PlayableGraph graph) { }

	// RVA: 0x5787F38 Offset: 0x5787F38 VA: 0x5787F38 Slot: 18
	public override void CaptureStateSnap(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x5787FB8 Offset: 0x5787FB8 VA: 0x5787FB8 Slot: 19
	public override void ApplySnap(UGCAnimPlayableSnapClip clipSnap) { }

	// RVA: 0x5788028 Offset: 0x5788028 VA: 0x5788028 Slot: 17
	public override UGCAnimPlayable_State CloneState() { }

	// RVA: 0x57883E0 Offset: 0x57883E0 VA: 0x57883E0
	public void .ctor() { }

	// RVA: 0x5788520 Offset: 0x5788520 VA: 0x5788520
	public Playable <>iFixBaseProxy_get_RootPlayable() { }

	// RVA: 0x5788528 Offset: 0x5788528 VA: 0x5788528
	public bool <>iFixBaseProxy_HasValidRoot() { }

	// RVA: 0x5788530 Offset: 0x5788530 VA: 0x5788530
	public float <>iFixBaseProxy_get_remainingTime() { }

	// RVA: 0x5788538 Offset: 0x5788538 VA: 0x5788538
	public float <>iFixBaseProxy_get_duration() { }

	// RVA: 0x5788540 Offset: 0x5788540 VA: 0x5788540
	public void <>iFixBaseProxy_set_duration(float P0) { }

	// RVA: 0x5788548 Offset: 0x5788548 VA: 0x5788548
	public void <>iFixBaseProxy_StateUpdate(double P0) { }

	// RVA: 0x5788550 Offset: 0x5788550 VA: 0x5788550
	public void <>iFixBaseProxy_PlayRoot() { }

	// RVA: 0x5788558 Offset: 0x5788558 VA: 0x5788558
	public void <>iFixBaseProxy_PausePlayback() { }

	// RVA: 0x5788560 Offset: 0x5788560 VA: 0x5788560
	public void <>iFixBaseProxy_ResumePlayback() { }

	// RVA: 0x5788568 Offset: 0x5788568 VA: 0x5788568
	public void <>iFixBaseProxy_Rewind(bool P0, bool P1) { }

	// RVA: 0x5788570 Offset: 0x5788570 VA: 0x5788570
	public void <>iFixBaseProxy_ResetToStart(bool P0) { }

	// RVA: 0x5788578 Offset: 0x5788578 VA: 0x5788578
	public void <>iFixBaseProxy_DestroyPlayables() { }

	// RVA: 0x5788580 Offset: 0x5788580 VA: 0x5788580
	public void <>iFixBaseProxy_ResotreWithGraphChanged(PlayableGraph P0) { }

	// RVA: 0x5788588 Offset: 0x5788588 VA: 0x5788588
	public void <>iFixBaseProxy_CaptureStateSnap(UGCAnimPlayableSnapClip P0) { }

	// RVA: 0x5788590 Offset: 0x5788590 VA: 0x5788590
	public void <>iFixBaseProxy_ApplySnap(UGCAnimPlayableSnapClip P0) { }

	// RVA: 0x5788598 Offset: 0x5788598 VA: 0x5788598
	public UGCAnimPlayable_State <>iFixBaseProxy_CloneState() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Leaf // TypeDefIndex: 32882
{

	// Fields
	public string originalName; // 0x10
	public AnimationClip clip; // 0x18
	public AnimationClipPlayable playable; // 0x20
	public float length; // 0x30

	// Methods

	// RVA: 0x5786A80 Offset: 0x5786A80 VA: 0x5786A80
	public void .ctor() { }
}
