// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimPlayableUnityWrap : PlayableBehaviour // TypeDefIndex: 32881
{

	// Fields
	public UGCAnimPlayable_Simple ImplPlayer; // 0x10
	public Playable SelfPlayable; // 0x18
	private bool m_isDestroyed; // 0x28
	private bool m_isOwnerGraph; // 0x29
	public AnimatorControllerPlayable OriginAnimatorController; // 0x30
	public AnimationPlayableOutput OriginAnimatorControllerOutput; // 0x40
	public AnimationPlayableOutput SelfOutput; // 0x50
	public bool hasOriginPlayableGraph; // 0x60

	// Properties
	public PlayableGraph Graph { get; }
	public bool IsDestroyed { get; }
	public bool IsOwnerGraph { get; }
	public static bool IsEnalbeUGCBlendFF { get; }
	public static bool IsEnableUGCBlendTreeProxy { get; }
	public static bool IsEnableUGCLayerMirror { get; }

	// Methods

	// RVA: 0x57846F8 Offset: 0x57846F8 VA: 0x57846F8
	public PlayableGraph get_Graph() { }

	// RVA: 0x5784DC4 Offset: 0x5784DC4 VA: 0x5784DC4
	public bool get_IsDestroyed() { }

	// RVA: 0x57850D4 Offset: 0x57850D4 VA: 0x57850D4
	public bool get_IsOwnerGraph() { }

	// RVA: 0x5785134 Offset: 0x5785134 VA: 0x5785134 Slot: 15
	public override void OnPlayableCreate(Playable playable) { }

	// RVA: 0x57851B0 Offset: 0x57851B0 VA: 0x57851B0 Slot: 13
	public override void OnGraphStart(Playable playable) { }

	// RVA: 0x578522C Offset: 0x578522C VA: 0x578522C Slot: 14
	public override void OnGraphStop(Playable playable) { }

	// RVA: 0x5785358 Offset: 0x5785358 VA: 0x5785358 Slot: 19
	public override void PrepareFrame(Playable owner, FrameData data) { }

	// RVA: 0x5784A64 Offset: 0x5784A64 VA: 0x5784A64
	public void RebuildGraphTree() { }

	// RVA: 0x578596C Offset: 0x578596C VA: 0x578596C
	public void FetchFromExistGraph(PlayableGraph graph) { }

	// RVA: 0x5785D40 Offset: 0x5785D40 VA: 0x5785D40
	public static bool get_IsEnalbeUGCBlendFF() { }

	// RVA: 0x5785DE4 Offset: 0x5785DE4 VA: 0x5785DE4
	public static bool get_IsEnableUGCBlendTreeProxy() { }

	// RVA: 0x5785E88 Offset: 0x5785E88 VA: 0x5785E88
	public static bool get_IsEnableUGCLayerMirror() { }

	// RVA: 0x5783FB8 Offset: 0x5783FB8 VA: 0x5783FB8
	public static UGCAnimPlayableUnityWrap Create(Animator anim) { }

	// RVA: 0x5784EC8 Offset: 0x5784EC8 VA: 0x5784EC8
	public void Destroy() { }

	// RVA: 0x5785F2C Offset: 0x5785F2C VA: 0x5785F2C
	public void .ctor() { }

	// RVA: 0x5785F34 Offset: 0x5785F34 VA: 0x5785F34
	public void <>iFixBaseProxy_OnPlayableCreate(Playable P0) { }

	// RVA: 0x5785F3C Offset: 0x5785F3C VA: 0x5785F3C
	public void <>iFixBaseProxy_OnGraphStart(Playable P0) { }

	// RVA: 0x5785F44 Offset: 0x5785F44 VA: 0x5785F44
	public void <>iFixBaseProxy_OnGraphStop(Playable P0) { }

	// RVA: 0x5785F4C Offset: 0x5785F4C VA: 0x5785F4C
	public void <>iFixBaseProxy_PrepareFrame(Playable P0, FrameData P1) { }
}
