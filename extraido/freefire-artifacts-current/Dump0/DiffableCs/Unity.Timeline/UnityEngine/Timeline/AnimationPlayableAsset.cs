// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[NotKeyable]
[Serializable]
public class AnimationPlayableAsset : PlayableAsset, ITimelineClipAsset, IPropertyPreview, ISerializationCallbackReceiver // TypeDefIndex: 43585
{

	// Fields
	[SerializeField]
	private AnimationClip m_Clip; // 0x18
	[SerializeField]
	private Vector3 m_Position; // 0x20
	[SerializeField]
	private Vector3 m_EulerAngles; // 0x2C
	[SerializeField]
	private bool m_UseTrackMatchFields; // 0x38
	[SerializeField]
	private MatchTargetFields m_MatchTargetFields; // 0x3C
	[SerializeField]
	private bool m_RemoveStartOffset; // 0x40
	[SerializeField]
	private bool m_ApplyFootIK; // 0x41
	[SerializeField]
	private AnimationPlayableAsset.LoopMode m_Loop; // 0x44
	[CompilerGenerated]
	private AppliedOffsetMode <appliedOffsetMode>k__BackingField; // 0x48
	private static readonly int k_LatestVersion; // 0x0
	[HideInInspector]
	[SerializeField]
	private int m_Version; // 0x4C
	[SerializeField]
	[Obsolete("Use m_RotationEuler Instead", false)]
	[HideInInspector]
	private Quaternion m_Rotation; // 0x50

	// Properties
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	public Vector3 eulerAngles { get; set; }
	public bool useTrackMatchFields { get; set; }
	public MatchTargetFields matchTargetFields { get; set; }
	public bool removeStartOffset { get; set; }
	public bool applyFootIK { get; set; }
	public AnimationPlayableAsset.LoopMode loop { get; set; }
	internal bool hasRootTransforms { get; }
	internal AppliedOffsetMode appliedOffsetMode { get; set; }
	public AnimationClip clip { get; set; }
	public override double duration { get; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public ClipCaps clipCaps { get; }

	// Methods

	// RVA: 0x8CDB8C4 Offset: 0x8CDB8C4 VA: 0x8CDB8C4
	public Vector3 get_position() { }

	// RVA: 0x8CDB8D0 Offset: 0x8CDB8D0 VA: 0x8CDB8D0
	public void set_position(Vector3 value) { }

	// RVA: 0x8CDB8DC Offset: 0x8CDB8DC VA: 0x8CDB8DC
	public Quaternion get_rotation() { }

	// RVA: 0x8CDB908 Offset: 0x8CDB908 VA: 0x8CDB908
	public void set_rotation(Quaternion value) { }

	// RVA: 0x8CDB954 Offset: 0x8CDB954 VA: 0x8CDB954
	public Vector3 get_eulerAngles() { }

	// RVA: 0x8CDB960 Offset: 0x8CDB960 VA: 0x8CDB960
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x8CDB96C Offset: 0x8CDB96C VA: 0x8CDB96C
	public bool get_useTrackMatchFields() { }

	// RVA: 0x8CDB974 Offset: 0x8CDB974 VA: 0x8CDB974
	public void set_useTrackMatchFields(bool value) { }

	// RVA: 0x8CDB97C Offset: 0x8CDB97C VA: 0x8CDB97C
	public MatchTargetFields get_matchTargetFields() { }

	// RVA: 0x8CDB984 Offset: 0x8CDB984 VA: 0x8CDB984
	public void set_matchTargetFields(MatchTargetFields value) { }

	// RVA: 0x8CDB98C Offset: 0x8CDB98C VA: 0x8CDB98C
	public bool get_removeStartOffset() { }

	// RVA: 0x8CDB994 Offset: 0x8CDB994 VA: 0x8CDB994
	public void set_removeStartOffset(bool value) { }

	// RVA: 0x8CDB99C Offset: 0x8CDB99C VA: 0x8CDB99C
	public bool get_applyFootIK() { }

	// RVA: 0x8CDB9A4 Offset: 0x8CDB9A4 VA: 0x8CDB9A4
	public void set_applyFootIK(bool value) { }

	// RVA: 0x8CDB9AC Offset: 0x8CDB9AC VA: 0x8CDB9AC
	public AnimationPlayableAsset.LoopMode get_loop() { }

	// RVA: 0x8CDB9B4 Offset: 0x8CDB9B4 VA: 0x8CDB9B4
	public void set_loop(AnimationPlayableAsset.LoopMode value) { }

	// RVA: 0x8CDB9BC Offset: 0x8CDB9BC VA: 0x8CDB9BC
	internal bool get_hasRootTransforms() { }

	[CompilerGenerated]
	// RVA: 0x8CDBBC0 Offset: 0x8CDBBC0 VA: 0x8CDBBC0
	internal AppliedOffsetMode get_appliedOffsetMode() { }

	[CompilerGenerated]
	// RVA: 0x8CDBBC8 Offset: 0x8CDBBC8 VA: 0x8CDBBC8
	internal void set_appliedOffsetMode(AppliedOffsetMode value) { }

	// RVA: 0x8CDBBD0 Offset: 0x8CDBBD0 VA: 0x8CDBBD0
	public AnimationClip get_clip() { }

	// RVA: 0x8CDBBD8 Offset: 0x8CDBBD8 VA: 0x8CDBBD8
	public void set_clip(AnimationClip value) { }

	// RVA: 0x8CDBCC4 Offset: 0x8CDBCC4 VA: 0x8CDBCC4 Slot: 7
	public override double get_duration() { }

	[IteratorStateMachine]
	// RVA: 0x8CDBD58 Offset: 0x8CDBD58 VA: 0x8CDBD58 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CDBE18 Offset: 0x8CDBE18 VA: 0x8CDBE18 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x8CDBEF4 Offset: 0x8CDBEF4 VA: 0x8CDBEF4
	internal static Playable CreatePlayable(PlayableGraph graph, AnimationClip clip, Vector3 positionOffset, Vector3 eulerOffset, bool removeStartOffset, AppliedOffsetMode mode, bool applyFootIK, AnimationPlayableAsset.LoopMode loop) { }

	// RVA: 0x8CDC37C Offset: 0x8CDC37C VA: 0x8CDC37C
	private static bool ShouldApplyOffset(AppliedOffsetMode mode, AnimationClip clip) { }

	// RVA: 0x8CDC364 Offset: 0x8CDC364 VA: 0x8CDC364
	private static bool ShouldApplyScaleRemove(AppliedOffsetMode mode) { }

	// RVA: 0x8CDC414 Offset: 0x8CDC414 VA: 0x8CDC414 Slot: 9
	public ClipCaps get_clipCaps() { }

	// RVA: 0x8CDC560 Offset: 0x8CDC560 VA: 0x8CDC560
	public void ResetOffsets() { }

	// RVA: 0x8CDC5F0 Offset: 0x8CDC5F0 VA: 0x8CDC5F0 Slot: 10
	public void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x8CDBAA4 Offset: 0x8CDBAA4 VA: 0x8CDBAA4
	internal static bool HasRootTransforms(AnimationClip clip) { }

	// RVA: 0x8CDC6B4 Offset: 0x8CDC6B4 VA: 0x8CDC6B4 Slot: 11
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x8CDC720 Offset: 0x8CDC720 VA: 0x8CDC720 Slot: 12
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x8CDC808 Offset: 0x8CDC808 VA: 0x8CDC808
	private void OnUpgradeFromVersion(int oldVersion) { }

	// RVA: 0x8CDC8D4 Offset: 0x8CDC8D4 VA: 0x8CDC8D4
	public void .ctor() { }

	// RVA: 0x8CDC9FC Offset: 0x8CDC9FC VA: 0x8CDC9FC
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum LoopMode // TypeDefIndex: 43581
{

	// Fields
	public int value__; // 0x0
	[Tooltip("Use the loop time setting from the source AnimationClip.")]
	public const AnimationPlayableAsset.LoopMode UseSourceAsset = 0;
	[Tooltip("The source AnimationClip loops during playback.")]
	public const AnimationPlayableAsset.LoopMode On = 1;
	[Tooltip("The source AnimationClip does not loop during playback.")]
	public const AnimationPlayableAsset.LoopMode Off = 2;
}

// Dll : Unity.Timeline.dll
// Namespace: 
private enum Versions // TypeDefIndex: 43582
{

	// Fields
	public int value__; // 0x0
	public const AnimationPlayableAsset.Versions Initial = 0;
	public const AnimationPlayableAsset.Versions RotationAsEuler = 1;
}

// Dll : Unity.Timeline.dll
// Namespace: 
private static class AnimationPlayableAssetUpgrade // TypeDefIndex: 43583
{

	// Methods

	// RVA: 0x8CDC878 Offset: 0x8CDC878 VA: 0x8CDC878
	public static void ConvertRotationToEuler(AnimationPlayableAsset asset) { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_outputs>d__45 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable // TypeDefIndex: 43584
{

	// Fields
	private int <>1__state; // 0x10
	private PlayableBinding <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x38
	public AnimationPlayableAsset <>4__this; // 0x40

	// Properties
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CDBDE0 Offset: 0x8CDBDE0 VA: 0x8CDBDE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CDCA4C Offset: 0x8CDCA4C VA: 0x8CDCA4C Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CDCA50 Offset: 0x8CDCA50 VA: 0x8CDCA50 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8CDCAF0 Offset: 0x8CDCAF0 VA: 0x8CDCAF0 Slot: 6
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CDCB00 Offset: 0x8CDCB00 VA: 0x8CDCB00 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CDCB40 Offset: 0x8CDCB40 VA: 0x8CDCB40 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CDCBAC Offset: 0x8CDCBAC VA: 0x8CDCBAC Slot: 4
	private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CDCC60 Offset: 0x8CDCC60 VA: 0x8CDCC60 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
