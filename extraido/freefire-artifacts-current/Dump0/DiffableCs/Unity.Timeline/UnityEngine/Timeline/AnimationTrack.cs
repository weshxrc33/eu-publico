// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[ExcludeFromPreset]
[TrackBindingType]
[TrackClipType]
[Serializable]
public class AnimationTrack : TrackAsset, ILayerable // TypeDefIndex: 43593
{

	// Fields
	private const string k_DefaultInfiniteClipName = "Recorded";
	private const string k_DefaultRecordableClipName = "Recorded";
	[SerializeField]
	[FormerlySerializedAs("m_OpenClipPreExtrapolation")]
	private TimelineClip.ClipExtrapolation m_InfiniteClipPreExtrapolation; // 0xA0
	[SerializeField]
	[FormerlySerializedAs("m_OpenClipPostExtrapolation")]
	private TimelineClip.ClipExtrapolation m_InfiniteClipPostExtrapolation; // 0xA4
	[SerializeField]
	private Vector3 m_OpenClipOffsetPosition; // 0xA8
	[SerializeField]
	private Vector3 m_OpenClipOffsetEulerAngles; // 0xB4
	[FormerlySerializedAs("m_OpenClipTimeOffset")]
	[SerializeField]
	private double m_InfiniteClipTimeOffset; // 0xC0
	[SerializeField]
	[FormerlySerializedAs("m_OpenClipRemoveOffset")]
	private bool m_InfiniteClipRemoveOffset; // 0xC8
	[SerializeField]
	private bool m_InfiniteClipApplyFootIK; // 0xC9
	[HideInInspector]
	[SerializeField]
	private AnimationPlayableAsset.LoopMode mInfiniteClipLoop; // 0xCC
	[SerializeField]
	private MatchTargetFields m_MatchTargetFields; // 0xD0
	[SerializeField]
	private Vector3 m_Position; // 0xD4
	[SerializeField]
	private Vector3 m_EulerAngles; // 0xE0
	[SerializeField]
	private AvatarMask m_AvatarMask; // 0xF0
	[SerializeField]
	private bool m_ApplyAvatarMask; // 0xF8
	[SerializeField]
	private TrackOffset m_TrackOffset; // 0xFC
	[SerializeField]
	[HideInInspector]
	private AnimationClip m_InfiniteClip; // 0x100
	private static readonly Queue<Transform> s_CachedQueue; // 0x0
	[Obsolete("Use m_InfiniteClipOffsetEulerAngles Instead", false)]
	[HideInInspector]
	[SerializeField]
	private Quaternion m_OpenClipOffsetRotation; // 0x108
	[SerializeField]
	[Obsolete("Use m_RotationEuler Instead", false)]
	[HideInInspector]
	private Quaternion m_Rotation; // 0x118
	[SerializeField]
	[Obsolete("Use m_RootTransformOffsetMode", false)]
	[HideInInspector]
	private bool m_ApplyOffsets; // 0x128

	// Properties
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	public Vector3 eulerAngles { get; set; }
	[Obsolete("applyOffset is deprecated. Use trackOffset instead", true)]
	public bool applyOffsets { get; set; }
	public TrackOffset trackOffset { get; set; }
	public MatchTargetFields matchTargetFields { get; set; }
	public AnimationClip infiniteClip { get; set; }
	internal bool infiniteClipRemoveOffset { get; set; }
	public AvatarMask avatarMask { get; set; }
	public bool applyAvatarMask { get; set; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public bool inClipMode { get; }
	public Vector3 infiniteClipOffsetPosition { get; set; }
	public Quaternion infiniteClipOffsetRotation { get; set; }
	public Vector3 infiniteClipOffsetEulerAngles { get; set; }
	internal bool infiniteClipApplyFootIK { get; set; }
	internal double infiniteClipTimeOffset { get; set; }
	public TimelineClip.ClipExtrapolation infiniteClipPreExtrapolation { get; set; }
	public TimelineClip.ClipExtrapolation infiniteClipPostExtrapolation { get; set; }
	internal AnimationPlayableAsset.LoopMode infiniteClipLoop { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , ItemMaterialNode1 = 28783, IsConstructedGenericType = , IsGenericTypeParameter = )]
	public Vector3 openClipOffsetPosition { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , ItemMaterialNode1 = 28783, IsConstructedGenericType = , IsGenericTypeParameter = )]
	public Quaternion openClipOffsetRotation { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , , IsGenericParameter = , IsConstructedGenericType = )]
	public Vector3 openClipOffsetEulerAngles { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , , IsGenericParameter = , IsConstructedGenericType = )]
	public TimelineClip.ClipExtrapolation openClipPreExtrapolation { get; set; }
	[Obsolete("openClipPostExtrapolation has been deprecated. Use infiniteClipPostExtrapolation instead. (UnityUpgradable) -> infiniteClipPostExtrapolation", true)]
	[EditorBrowsable]
	public TimelineClip.ClipExtrapolation openClipPostExtrapolation { get; set; }

	// Methods

	// RVA: 0x8CDD188 Offset: 0x8CDD188 VA: 0x8CDD188
	public Vector3 get_position() { }

	// RVA: 0x8CDD194 Offset: 0x8CDD194 VA: 0x8CDD194
	public void set_position(Vector3 value) { }

	// RVA: 0x8CDD1A0 Offset: 0x8CDD1A0 VA: 0x8CDD1A0
	public Quaternion get_rotation() { }

	// RVA: 0x8CDD1CC Offset: 0x8CDD1CC VA: 0x8CDD1CC
	public void set_rotation(Quaternion value) { }

	// RVA: 0x8CDD218 Offset: 0x8CDD218 VA: 0x8CDD218
	public Vector3 get_eulerAngles() { }

	// RVA: 0x8CDD224 Offset: 0x8CDD224 VA: 0x8CDD224
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x8CDD230 Offset: 0x8CDD230 VA: 0x8CDD230
	public bool get_applyOffsets() { }

	// RVA: 0x8CDD238 Offset: 0x8CDD238 VA: 0x8CDD238
	public void set_applyOffsets(bool value) { }

	// RVA: 0x8CDD23C Offset: 0x8CDD23C VA: 0x8CDD23C
	public TrackOffset get_trackOffset() { }

	// RVA: 0x8CDD244 Offset: 0x8CDD244 VA: 0x8CDD244
	public void set_trackOffset(TrackOffset value) { }

	// RVA: 0x8CDD24C Offset: 0x8CDD24C VA: 0x8CDD24C
	public MatchTargetFields get_matchTargetFields() { }

	// RVA: 0x8CDD254 Offset: 0x8CDD254 VA: 0x8CDD254
	public void set_matchTargetFields(MatchTargetFields value) { }

	// RVA: 0x8CDD2C8 Offset: 0x8CDD2C8 VA: 0x8CDD2C8
	public AnimationClip get_infiniteClip() { }

	// RVA: 0x8CDD2D0 Offset: 0x8CDD2D0 VA: 0x8CDD2D0
	internal void set_infiniteClip(AnimationClip value) { }

	// RVA: 0x8CDD2DC Offset: 0x8CDD2DC VA: 0x8CDD2DC
	internal bool get_infiniteClipRemoveOffset() { }

	// RVA: 0x8CDD2E4 Offset: 0x8CDD2E4 VA: 0x8CDD2E4
	internal void set_infiniteClipRemoveOffset(bool value) { }

	// RVA: 0x8CDD2EC Offset: 0x8CDD2EC VA: 0x8CDD2EC
	public AvatarMask get_avatarMask() { }

	// RVA: 0x8CDD2F4 Offset: 0x8CDD2F4 VA: 0x8CDD2F4
	public void set_avatarMask(AvatarMask value) { }

	// RVA: 0x8CDD2FC Offset: 0x8CDD2FC VA: 0x8CDD2FC
	public bool get_applyAvatarMask() { }

	// RVA: 0x8CDD304 Offset: 0x8CDD304 VA: 0x8CDD304
	public void set_applyAvatarMask(bool value) { }

	// RVA: 0x8CDD30C Offset: 0x8CDD30C VA: 0x8CDD30C Slot: 33
	internal override bool CanCompileClips() { }

	[IteratorStateMachine]
	// RVA: 0x8CDD3D8 Offset: 0x8CDD3D8 VA: 0x8CDD3D8 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CDD498 Offset: 0x8CDD498 VA: 0x8CDD498
	public bool get_inClipMode() { }

	// RVA: 0x8CDD5DC Offset: 0x8CDD5DC VA: 0x8CDD5DC
	public Vector3 get_infiniteClipOffsetPosition() { }

	// RVA: 0x8CDD5E8 Offset: 0x8CDD5E8 VA: 0x8CDD5E8
	public void set_infiniteClipOffsetPosition(Vector3 value) { }

	// RVA: 0x8CDD5F4 Offset: 0x8CDD5F4 VA: 0x8CDD5F4
	public Quaternion get_infiniteClipOffsetRotation() { }

	// RVA: 0x8CDD620 Offset: 0x8CDD620 VA: 0x8CDD620
	public void set_infiniteClipOffsetRotation(Quaternion value) { }

	// RVA: 0x8CDD66C Offset: 0x8CDD66C VA: 0x8CDD66C
	public Vector3 get_infiniteClipOffsetEulerAngles() { }

	// RVA: 0x8CDD678 Offset: 0x8CDD678 VA: 0x8CDD678
	public void set_infiniteClipOffsetEulerAngles(Vector3 value) { }

	// RVA: 0x8CDD684 Offset: 0x8CDD684 VA: 0x8CDD684
	internal bool get_infiniteClipApplyFootIK() { }

	// RVA: 0x8CDD68C Offset: 0x8CDD68C VA: 0x8CDD68C
	internal void set_infiniteClipApplyFootIK(bool value) { }

	// RVA: 0x8CDD694 Offset: 0x8CDD694 VA: 0x8CDD694
	internal double get_infiniteClipTimeOffset() { }

	// RVA: 0x8CDD69C Offset: 0x8CDD69C VA: 0x8CDD69C
	internal void set_infiniteClipTimeOffset(double value) { }

	// RVA: 0x8CDD6A4 Offset: 0x8CDD6A4 VA: 0x8CDD6A4
	public TimelineClip.ClipExtrapolation get_infiniteClipPreExtrapolation() { }

	// RVA: 0x8CDD6AC Offset: 0x8CDD6AC VA: 0x8CDD6AC
	public void set_infiniteClipPreExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x8CDD6B4 Offset: 0x8CDD6B4 VA: 0x8CDD6B4
	public TimelineClip.ClipExtrapolation get_infiniteClipPostExtrapolation() { }

	// RVA: 0x8CDD6BC Offset: 0x8CDD6BC VA: 0x8CDD6BC
	public void set_infiniteClipPostExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x8CDD6C4 Offset: 0x8CDD6C4 VA: 0x8CDD6C4
	internal AnimationPlayableAsset.LoopMode get_infiniteClipLoop() { }

	// RVA: 0x8CDD6CC Offset: 0x8CDD6CC VA: 0x8CDD6CC
	internal void set_infiniteClipLoop(AnimationPlayableAsset.LoopMode value) { }

	[ContextMenu("Reset Offsets")]
	// RVA: 0x8CDD6D4 Offset: 0x8CDD6D4 VA: 0x8CDD6D4
	private void ResetOffsets() { }

	// RVA: 0x8CDD768 Offset: 0x8CDD768 VA: 0x8CDD768
	public TimelineClip CreateClip(AnimationClip clip) { }

	// RVA: 0x8CDDA94 Offset: 0x8CDDA94 VA: 0x8CDDA94
	public void CreateInfiniteClip(string infiniteClipName) { }

	// RVA: 0x8CDDBEC Offset: 0x8CDDBEC VA: 0x8CDDBEC
	public TimelineClip CreateRecordableClip(string animClipName) { }

	// RVA: 0x8CDE030 Offset: 0x8CDE030 VA: 0x8CDE030 Slot: 30
	protected override void OnCreateClip(TimelineClip clip) { }

	// RVA: 0x8CDE23C Offset: 0x8CDE23C VA: 0x8CDE23C Slot: 31
	protected internal override int CalculateItemsHash() { }

	// RVA: 0x8CDD764 Offset: 0x8CDD764 VA: 0x8CDD764
	internal void UpdateClipOffsets() { }

	// RVA: 0x8CDE518 Offset: 0x8CDE518 VA: 0x8CDE518
	private Playable CompileTrackPlayable(PlayableGraph graph, AnimationTrack track, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode) { }

	// RVA: 0x8CDF048 Offset: 0x8CDF048 VA: 0x8CDF048 Slot: 36
	private Playable UnityEngine.Timeline.ILayerable.CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x8CDF0B8 Offset: 0x8CDF0B8 VA: 0x8CDF0B8 Slot: 26
	internal override Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	// RVA: 0x8CE0248 Offset: 0x8CE0248 VA: 0x8CE0248
	private int GetDefaultBlendCount() { }

	// RVA: 0x8CE07CC Offset: 0x8CE07CC VA: 0x8CE07CC
	private void AttachDefaultBlend(PlayableGraph graph, AnimationLayerMixerPlayable mixer, bool requireOffset) { }

	// RVA: 0x8CE07E0 Offset: 0x8CE07E0 VA: 0x8CE07E0
	private Playable AttachOffsetPlayable(PlayableGraph graph, Playable playable, Vector3 pos, Quaternion rot) { }

	// RVA: 0x8CE067C Offset: 0x8CE067C VA: 0x8CE067C
	private bool RequiresMotionXPlayable(AppliedOffsetMode mode, GameObject gameObject) { }

	// RVA: 0x8CE07D0 Offset: 0x8CE07D0 VA: 0x8CE07D0
	private static bool UsesAbsoluteMotion(AppliedOffsetMode mode) { }

	// RVA: 0x8CE0BD4 Offset: 0x8CE0BD4 VA: 0x8CE0BD4
	private bool HasController(GameObject gameObject) { }

	// RVA: 0x8CE0944 Offset: 0x8CE0944 VA: 0x8CE0944
	internal Animator GetBinding(PlayableDirector director) { }

	// RVA: 0x8CE0250 Offset: 0x8CE0250 VA: 0x8CE0250
	private static AnimationLayerMixerPlayable CreateGroupMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x8CE02D0 Offset: 0x8CE02D0 VA: 0x8CE02D0
	private Playable CreateInfiniteTrackPlayable(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode) { }

	// RVA: 0x8CDEE80 Offset: 0x8CDEE80 VA: 0x8CDEE80
	private Playable ApplyTrackOffset(PlayableGraph graph, Playable root, GameObject go, AppliedOffsetMode mode) { }

	// RVA: 0x8CE0D7C Offset: 0x8CE0D7C VA: 0x8CE0D7C Slot: 27
	internal override void GetEvaluationTime(out double outStart, out double outDuration) { }

	// RVA: 0x8CE10C8 Offset: 0x8CE10C8 VA: 0x8CE10C8 Slot: 28
	internal override void GetSequenceTime(out double outStart, out double outDuration) { }

	// RVA: 0x8CDD818 Offset: 0x8CDD818 VA: 0x8CDD818
	private void AssignAnimationClip(TimelineClip clip, AnimationClip animClip) { }

	// RVA: 0x8CE1420 Offset: 0x8CE1420 VA: 0x8CE1420 Slot: 29
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x8CE1424 Offset: 0x8CE1424 VA: 0x8CE1424
	private void GetAnimationClips(List<AnimationClip> animClips) { }

	// RVA: 0x8CE012C Offset: 0x8CE012C VA: 0x8CE012C
	private AppliedOffsetMode GetOffsetMode(GameObject go, bool animatesRootTransform) { }

	// RVA: 0x8CDFE24 Offset: 0x8CDFE24 VA: 0x8CDFE24
	private bool IsRootTransformDisabledByMask(GameObject gameObject, Transform genericRootNode) { }

	// RVA: 0x8CDFBA0 Offset: 0x8CDFBA0 VA: 0x8CDFBA0
	private Transform GetGenericRootNode(GameObject gameObject) { }

	// RVA: 0x8CDEA54 Offset: 0x8CDEA54 VA: 0x8CDEA54
	internal bool AnimatesRootTransform() { }

	// RVA: 0x8CE1A20 Offset: 0x8CE1A20 VA: 0x8CE1A20
	private static Transform FindInHierarchyBreadthFirst(Transform t, string name) { }

	// RVA: 0x8CE1C20 Offset: 0x8CE1C20 VA: 0x8CE1C20
	public Vector3 get_openClipOffsetPosition() { }

	// RVA: 0x8CE1C2C Offset: 0x8CE1C2C VA: 0x8CE1C2C
	public void set_openClipOffsetPosition(Vector3 value) { }

	// RVA: 0x8CE1C38 Offset: 0x8CE1C38 VA: 0x8CE1C38
	public Quaternion get_openClipOffsetRotation() { }

	// RVA: 0x8CE1C64 Offset: 0x8CE1C64 VA: 0x8CE1C64
	public void set_openClipOffsetRotation(Quaternion value) { }

	// RVA: 0x8CE1CB0 Offset: 0x8CE1CB0 VA: 0x8CE1CB0
	public Vector3 get_openClipOffsetEulerAngles() { }

	// RVA: 0x8CE1CBC Offset: 0x8CE1CBC VA: 0x8CE1CBC
	public void set_openClipOffsetEulerAngles(Vector3 value) { }

	// RVA: 0x8CE1CC8 Offset: 0x8CE1CC8 VA: 0x8CE1CC8
	public TimelineClip.ClipExtrapolation get_openClipPreExtrapolation() { }

	// RVA: 0x8CE1CD0 Offset: 0x8CE1CD0 VA: 0x8CE1CD0
	public void set_openClipPreExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x8CE1CD8 Offset: 0x8CE1CD8 VA: 0x8CE1CD8
	public TimelineClip.ClipExtrapolation get_openClipPostExtrapolation() { }

	// RVA: 0x8CE1CE0 Offset: 0x8CE1CE0 VA: 0x8CE1CE0
	public void set_openClipPostExtrapolation(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x8CE1CE8 Offset: 0x8CE1CE8 VA: 0x8CE1CE8 Slot: 22
	internal override void OnUpgradeFromVersion(int oldVersion) { }

	// RVA: 0x8CE1F50 Offset: 0x8CE1F50 VA: 0x8CE1F50
	public void .ctor() { }

	// RVA: 0x8CE2148 Offset: 0x8CE2148 VA: 0x8CE2148
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
private static class AnimationTrackUpgrade // TypeDefIndex: 43591
{

	// Methods

	// RVA: 0x8CE1DC8 Offset: 0x8CE1DC8 VA: 0x8CE1DC8
	public static void ConvertRotationsToEuler(AnimationTrack track) { }

	// RVA: 0x8CE1E68 Offset: 0x8CE1E68 VA: 0x8CE1E68
	public static void ConvertRootMotion(AnimationTrack track) { }

	// RVA: 0x8CE1F10 Offset: 0x8CE1F10 VA: 0x8CE1F10
	public static void ConvertInfiniteTrack(AnimationTrack track) { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_outputs>d__49 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable // TypeDefIndex: 43592
{

	// Fields
	private int <>1__state; // 0x10
	private PlayableBinding <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x38
	public AnimationTrack <>4__this; // 0x40

	// Properties
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CDD460 Offset: 0x8CDD460 VA: 0x8CDD460
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CE21E0 Offset: 0x8CE21E0 VA: 0x8CE21E0 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CE21E4 Offset: 0x8CE21E4 VA: 0x8CE21E4 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8CE2284 Offset: 0x8CE2284 VA: 0x8CE2284 Slot: 6
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CE2294 Offset: 0x8CE2294 VA: 0x8CE2294 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CE22D4 Offset: 0x8CE22D4 VA: 0x8CE22D4 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CE2340 Offset: 0x8CE2340 VA: 0x8CE2340 Slot: 4
	private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CE23F4 Offset: 0x8CE23F4 VA: 0x8CE23F4 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
