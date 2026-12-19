// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[IgnoreOnPlayableTrack]
[Serializable]
public abstract class TrackAsset : PlayableAsset, ISerializationCallbackReceiver, IPropertyPreview, ICurvesOwner // TypeDefIndex: 43612
{

	// Fields
	private const int k_LatestVersion = 3;
	[HideInInspector]
	[SerializeField]
	private int m_Version; // 0x18
	[SerializeField]
	[FormerlySerializedAs("m_animClip")]
	[HideInInspector]
	[Obsolete("Please use m_InfiniteClip (on AnimationTrack) instead.", false)]
	internal AnimationClip m_AnimClip; // 0x20
	private static TrackAsset.TransientBuildData s_BuildData; // 0x0
	internal const string kDefaultCurvesName = "Track Parameters";
	[CompilerGenerated]
	private static Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate; // 0x18
	[CompilerGenerated]
	private static Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate; // 0x20
	[HideInInspector]
	[SerializeField]
	private bool m_Locked; // 0x28
	[SerializeField]
	[HideInInspector]
	private bool m_Muted; // 0x29
	[SerializeField]
	[HideInInspector]
	private string m_CustomPlayableFullTypename; // 0x30
	[HideInInspector]
	[SerializeField]
	private AnimationClip m_Curves; // 0x38
	[SerializeField]
	[HideInInspector]
	private PlayableAsset m_Parent; // 0x40
	[SerializeField]
	[HideInInspector]
	private List<ScriptableObject> m_Children; // 0x48
	private int m_ItemsHash; // 0x50
	private TimelineClip[] m_ClipsCache; // 0x58
	private DiscreteTime m_Start; // 0x60
	private DiscreteTime m_End; // 0x68
	private bool m_CacheSorted; // 0x70
	private Nullable<bool> m_SupportsNotifications; // 0x71
	private static TrackAsset[] s_EmptyCache; // 0x28
	private IEnumerable<TrackAsset> m_ChildTrackCache; // 0x78
	private static Dictionary<Type, TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache; // 0x30
	[SerializeField]
	[HideInInspector]
	protected internal List<TimelineClip> m_Clips; // 0x80
	[HideInInspector]
	[SerializeField]
	private MarkerList m_Markers; // 0x88

	// Properties
	public double start { get; }
	public double end { get; }
	public sealed override double duration { get; }
	public bool muted { get; set; }
	public bool mutedInHierarchy { get; }
	public TimelineAsset timelineAsset { get; }
	public PlayableAsset parent { get; set; }
	internal TimelineClip[] clips { get; }
	public virtual bool isEmpty { get; }
	public bool hasClips { get; }
	public bool hasCurves { get; }
	public bool isSubTrack { get; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	internal string customPlayableTypename { get; set; }
	public AnimationClip curves { get; set; }
	private string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName { get; }
	private Object UnityEngine.Timeline.ICurvesOwner.asset { get; }
	private Object UnityEngine.Timeline.ICurvesOwner.assetOwner { get; }
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack { get; }
	internal List<ScriptableObject> subTracksObjects { get; }
	public bool locked { get; set; }
	public bool lockedInHierarchy { get; }
	public bool supportsNotifications { get; }

	// Methods

	// RVA: 0x8CEA1DC Offset: 0x8CEA1DC VA: 0x8CEA1DC Slot: 20
	protected virtual void OnBeforeTrackSerialize() { }

	// RVA: 0x8CEA1E0 Offset: 0x8CEA1E0 VA: 0x8CEA1E0 Slot: 21
	protected virtual void OnAfterTrackDeserialize() { }

	// RVA: 0x8CEA1E4 Offset: 0x8CEA1E4 VA: 0x8CEA1E4 Slot: 22
	internal virtual void OnUpgradeFromVersion(int oldVersion) { }

	// RVA: 0x8CEA1E8 Offset: 0x8CEA1E8 VA: 0x8CEA1E8 Slot: 9
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x8CEA394 Offset: 0x8CEA394 VA: 0x8CEA394 Slot: 10
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x8CEA868 Offset: 0x8CEA868 VA: 0x8CEA868
	private void UpgradeToLatestVersion() { }

	[CompilerGenerated]
	// RVA: 0x8CEA894 Offset: 0x8CEA894 VA: 0x8CEA894
	internal static void add_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[CompilerGenerated]
	// RVA: 0x8CEA9A8 Offset: 0x8CEA9A8 VA: 0x8CEA9A8
	internal static void remove_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[CompilerGenerated]
	// RVA: 0x8CEAABC Offset: 0x8CEAABC VA: 0x8CEAABC
	internal static void add_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	[CompilerGenerated]
	// RVA: 0x8CEABD0 Offset: 0x8CEABD0 VA: 0x8CEABD0
	internal static void remove_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	// RVA: 0x8CEACE4 Offset: 0x8CEACE4 VA: 0x8CEACE4
	public double get_start() { }

	// RVA: 0x8CE7978 Offset: 0x8CE7978 VA: 0x8CE7978
	public double get_end() { }

	// RVA: 0x8CEAEE8 Offset: 0x8CEAEE8 VA: 0x8CEAEE8 Slot: 7
	public sealed override double get_duration() { }

	// RVA: 0x8CEAFD0 Offset: 0x8CEAFD0 VA: 0x8CEAFD0
	public bool get_muted() { }

	// RVA: 0x8CEAFD8 Offset: 0x8CEAFD8 VA: 0x8CEAFD8
	public void set_muted(bool value) { }

	// RVA: 0x8CE76CC Offset: 0x8CE76CC VA: 0x8CE76CC
	public bool get_mutedInHierarchy() { }

	// RVA: 0x8CE7E24 Offset: 0x8CE7E24 VA: 0x8CE7E24
	public TimelineAsset get_timelineAsset() { }

	// RVA: 0x8CEAFE0 Offset: 0x8CEAFE0 VA: 0x8CEAFE0
	public PlayableAsset get_parent() { }

	// RVA: 0x8CEAFE8 Offset: 0x8CEAFE8 VA: 0x8CEAFE8
	internal void set_parent(PlayableAsset value) { }

	// RVA: 0x8CE1C1C Offset: 0x8CE1C1C VA: 0x8CE1C1C
	public IEnumerable<TimelineClip> GetClips() { }

	// RVA: 0x8CDD4D8 Offset: 0x8CDD4D8 VA: 0x8CDD4D8
	internal TimelineClip[] get_clips() { }

	// RVA: 0x8CEAFF0 Offset: 0x8CEAFF0 VA: 0x8CEAFF0 Slot: 23
	public virtual bool get_isEmpty() { }

	// RVA: 0x8CDAA44 Offset: 0x8CDAA44 VA: 0x8CDAA44
	public bool get_hasClips() { }

	// RVA: 0x8CEB124 Offset: 0x8CEB124 VA: 0x8CEB124 Slot: 13
	public bool get_hasCurves() { }

	// RVA: 0x8CDE07C Offset: 0x8CDE07C VA: 0x8CDE07C
	public bool get_isSubTrack() { }

	[IteratorStateMachine]
	// RVA: 0x8CEB238 Offset: 0x8CEB238 VA: 0x8CEB238 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CE0108 Offset: 0x8CE0108 VA: 0x8CE0108
	public IEnumerable<TrackAsset> GetChildTracks() { }

	// RVA: 0x8CEB60C Offset: 0x8CEB60C VA: 0x8CEB60C
	internal string get_customPlayableTypename() { }

	// RVA: 0x8CEB614 Offset: 0x8CEB614 VA: 0x8CEB614
	internal void set_customPlayableTypename(string value) { }

	// RVA: 0x8CEB61C Offset: 0x8CEB61C VA: 0x8CEB61C Slot: 12
	public AnimationClip get_curves() { }

	// RVA: 0x8CEB624 Offset: 0x8CEB624 VA: 0x8CEB624
	internal void set_curves(AnimationClip value) { }

	// RVA: 0x8CEB62C Offset: 0x8CEB62C VA: 0x8CEB62C Slot: 16
	private string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	// RVA: 0x8CEB670 Offset: 0x8CEB670 VA: 0x8CEB670 Slot: 17
	private Object UnityEngine.Timeline.ICurvesOwner.get_asset() { }

	// RVA: 0x8CEB674 Offset: 0x8CEB674 VA: 0x8CEB674 Slot: 18
	private Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	// RVA: 0x8CEB678 Offset: 0x8CEB678 VA: 0x8CEB678 Slot: 19
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	// RVA: 0x8CEB67C Offset: 0x8CEB67C VA: 0x8CEB67C
	internal List<ScriptableObject> get_subTracksObjects() { }

	// RVA: 0x8CEB684 Offset: 0x8CEB684 VA: 0x8CEB684
	public bool get_locked() { }

	// RVA: 0x8CEB68C Offset: 0x8CEB68C VA: 0x8CEB68C
	public void set_locked(bool value) { }

	// RVA: 0x8CEB694 Offset: 0x8CEB694 VA: 0x8CEB694
	public bool get_lockedInHierarchy() { }

	// RVA: 0x8CEB848 Offset: 0x8CEB848 VA: 0x8CEB848
	public bool get_supportsNotifications() { }

	// RVA: 0x8CEB904 Offset: 0x8CEB904 VA: 0x8CEB904
	private void __internalAwake() { }

	// RVA: 0x8CEBA28 Offset: 0x8CEBA28 VA: 0x8CEBA28 Slot: 15
	public void CreateCurves(string curvesClipName) { }

	// RVA: 0x8CEBB30 Offset: 0x8CEBB30 VA: 0x8CEBB30 Slot: 24
	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x8CEBBAC Offset: 0x8CEBBAC VA: 0x8CEBBAC Slot: 6
	public sealed override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x8CEBC1C Offset: 0x8CEBC1C VA: 0x8CEBC1C
	public TimelineClip CreateDefaultClip() { }

	// RVA: -1 Offset: -1
	public TimelineClip CreateClip<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC4A8 Offset: 0x79BC4A8 VA: 0x79BC4A8
	|-TrackAsset.CreateClip<object>
	*/

	// RVA: 0x8CEBF88 Offset: 0x8CEBF88 VA: 0x8CEBF88
	public bool DeleteClip(TimelineClip clip) { }

	// RVA: 0x8CEC0B4 Offset: 0x8CEC0B4 VA: 0x8CEC0B4
	public IMarker CreateMarker(Type type, double time) { }

	// RVA: -1 Offset: -1
	public T CreateMarker<T>(double time) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC548 Offset: 0x79BC548 VA: 0x79BC548
	|-TrackAsset.CreateMarker<object>
	*/

	// RVA: 0x8CEC444 Offset: 0x8CEC444 VA: 0x8CEC444
	public bool DeleteMarker(IMarker marker) { }

	// RVA: 0x8CEA86C Offset: 0x8CEA86C VA: 0x8CEA86C
	public IEnumerable<IMarker> GetMarkers() { }

	// RVA: 0x8CEB1E4 Offset: 0x8CEB1E4 VA: 0x8CEB1E4
	public int GetMarkerCount() { }

	// RVA: 0x8CEC6D4 Offset: 0x8CEC6D4 VA: 0x8CEC6D4
	public IMarker GetMarker(int idx) { }

	// RVA: 0x8CEC7AC Offset: 0x8CEC7AC VA: 0x8CEC7AC
	internal TimelineClip CreateClip(Type requestedType) { }

	// RVA: 0x8CEBF54 Offset: 0x8CEBF54 VA: 0x8CEBF54
	internal TimelineClip CreateAndAddNewClipOfType(Type requestedType) { }

	// RVA: 0x8CECB94 Offset: 0x8CECB94 VA: 0x8CECB94
	internal TimelineClip CreateClipOfType(Type requestedType) { }

	// RVA: 0x8CED034 Offset: 0x8CED034 VA: 0x8CED034
	internal TimelineClip CreateClipFromPlayableAsset(IPlayableAsset asset) { }

	// RVA: 0x8CECD70 Offset: 0x8CECD70 VA: 0x8CECD70
	private TimelineClip CreateClipFromAsset(ScriptableObject playableAsset) { }

	// RVA: 0x8CED520 Offset: 0x8CED520 VA: 0x8CED520
	internal IEnumerable<ScriptableObject> GetMarkersRaw() { }

	// RVA: 0x8CED528 Offset: 0x8CED528 VA: 0x8CED528
	internal void ClearMarkers() { }

	// RVA: 0x8CED610 Offset: 0x8CED610 VA: 0x8CED610
	internal void AddMarker(ScriptableObject e) { }

	// RVA: 0x8CED764 Offset: 0x8CED764 VA: 0x8CED764
	internal bool DeleteMarkerRaw(ScriptableObject marker) { }

	// RVA: 0x8CED860 Offset: 0x8CED860 VA: 0x8CED860
	private int GetTimeRangeHash() { }

	// RVA: 0x8CE2F78 Offset: 0x8CE2F78 VA: 0x8CE2F78
	internal void AddClip(TimelineClip newClip) { }

	// RVA: 0x8CEDC00 Offset: 0x8CEDC00 VA: 0x8CEDC00
	private Playable CreateNotificationsPlayable(PlayableGraph graph, Playable mixerPlayable, GameObject go, Playable timelinePlayable) { }

	// RVA: 0x8CEE2CC Offset: 0x8CEE2CC VA: 0x8CEE2CC
	internal Playable CreatePlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable) { }

	// RVA: 0x8CEE9F8 Offset: 0x8CEE9F8 VA: 0x8CEE9F8 Slot: 25
	internal virtual Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	// RVA: 0x8CEF0F0 Offset: 0x8CEF0F0 VA: 0x8CEF0F0
	private void GatherCompilableTracks(IList<TrackAsset> tracks) { }

	// RVA: 0x8CEDF1C Offset: 0x8CEDF1C VA: 0x8CEDF1C
	private void GatherNotifications(List<IMarker> markers) { }

	// RVA: 0x8CEF53C Offset: 0x8CEF53C VA: 0x8CEF53C Slot: 26
	internal virtual Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	// RVA: 0x8CEEEE8 Offset: 0x8CEEEE8 VA: 0x8CEEEE8
	internal void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, GameObject go, Playable blend) { }

	// RVA: 0x8CEFB20 Offset: 0x8CEFB20 VA: 0x8CEFB20
	internal void SortClips() { }

	// RVA: 0x8CEFC88 Offset: 0x8CEFC88 VA: 0x8CEFC88
	internal void ClearClipsInternal() { }

	// RVA: 0x8CEFD18 Offset: 0x8CEFD18 VA: 0x8CEFD18
	internal void ClearSubTracksInternal() { }

	// RVA: 0x8CE2B30 Offset: 0x8CE2B30 VA: 0x8CE2B30
	internal void OnClipMove() { }

	// RVA: 0x8CED2D4 Offset: 0x8CED2D4 VA: 0x8CED2D4
	internal TimelineClip CreateNewClipContainerInternal() { }

	// RVA: 0x8CE9028 Offset: 0x8CE9028 VA: 0x8CE9028
	internal void AddChild(TrackAsset child) { }

	// RVA: 0x8CEFDA0 Offset: 0x8CEFDA0 VA: 0x8CEFDA0
	internal void MoveLastTrackBefore(TrackAsset asset) { }

	// RVA: 0x8CE6F34 Offset: 0x8CE6F34 VA: 0x8CE6F34
	internal bool RemoveSubTrack(TrackAsset child) { }

	// RVA: 0x8CE2F04 Offset: 0x8CE2F04 VA: 0x8CE2F04
	internal void RemoveClip(TimelineClip clip) { }

	// RVA: 0x8CE0E34 Offset: 0x8CE0E34 VA: 0x8CE0E34 Slot: 27
	internal virtual void GetEvaluationTime(out double outStart, out double outDuration) { }

	// RVA: 0x8CE11F4 Offset: 0x8CE11F4 VA: 0x8CE11F4 Slot: 28
	internal virtual void GetSequenceTime(out double outStart, out double outDuration) { }

	// RVA: 0x8CEFFF8 Offset: 0x8CEFFF8 VA: 0x8CEFFF8 Slot: 29
	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x8CDAEA8 Offset: 0x8CDAEA8 VA: 0x8CDAEA8
	internal GameObject GetGameObjectBinding(PlayableDirector director) { }

	// RVA: 0x8CEC8C0 Offset: 0x8CEC8C0 VA: 0x8CEC8C0
	internal bool ValidateClipType(Type clipType) { }

	// RVA: 0x8CDB0E8 Offset: 0x8CDB0E8 VA: 0x8CDB0E8 Slot: 30
	protected virtual void OnCreateClip(TimelineClip clip) { }

	// RVA: 0x8CEADC0 Offset: 0x8CEADC0 VA: 0x8CEADC0
	private void UpdateDuration() { }

	// RVA: 0x8CDE488 Offset: 0x8CDE488 VA: 0x8CDE488 Slot: 31
	protected internal virtual int CalculateItemsHash() { }

	// RVA: 0x8CF0A4C Offset: 0x8CF0A4C VA: 0x8CF0A4C Slot: 32
	protected virtual Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip) { }

	// RVA: 0x8CEA784 Offset: 0x8CEA784 VA: 0x8CEA784
	internal void Invalidate() { }

	// RVA: 0x8CE1240 Offset: 0x8CE1240 VA: 0x8CE1240
	internal double GetNotificationDuration() { }

	// RVA: 0x8CDAAA4 Offset: 0x8CDAAA4 VA: 0x8CDAAA4 Slot: 33
	internal virtual bool CanCompileClips() { }

	// RVA: 0x8CF0D24 Offset: 0x8CF0D24 VA: 0x8CF0D24 Slot: 34
	public virtual bool CanCreateTrackMixer() { }

	// RVA: 0x8CF0D58 Offset: 0x8CF0D58 VA: 0x8CF0D58
	internal bool IsCompilable() { }

	// RVA: 0x8CEB2F8 Offset: 0x8CEB2F8 VA: 0x8CEB2F8
	private void UpdateChildTrackCache() { }

	// RVA: 0x8CF1154 Offset: 0x8CF1154 VA: 0x8CF1154 Slot: 35
	internal virtual int Hash() { }

	// RVA: 0x8CF0840 Offset: 0x8CF0840 VA: 0x8CF0840
	private int GetClipsHash() { }

	// RVA: 0x8CDE350 Offset: 0x8CDE350 VA: 0x8CDE350
	protected static int GetAnimationClipHash(AnimationClip clip) { }

	// RVA: 0x8CEFFD0 Offset: 0x8CEFFD0 VA: 0x8CEFFD0
	private bool HasNotifications() { }

	// RVA: 0x8CEF4F4 Offset: 0x8CEF4F4 VA: 0x8CEF4F4
	private bool CanCompileNotifications() { }

	// RVA: 0x8CEE5CC Offset: 0x8CEE5CC VA: 0x8CEE5CC
	private bool CanCreateMixerRecursive() { }

	// RVA: 0x8CDB17C Offset: 0x8CDB17C VA: 0x8CDB17C
	protected void .ctor() { }

	// RVA: 0x8CF12DC Offset: 0x8CF12DC VA: 0x8CF12DC
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
internal enum Versions // TypeDefIndex: 43607
{

	// Fields
	public int value__; // 0x0
	public const TrackAsset.Versions Initial = 0;
	public const TrackAsset.Versions RotationAsEuler = 1;
	public const TrackAsset.Versions RootMotionUpgrade = 2;
	public const TrackAsset.Versions AnimatedTrackProperties = 3;
}

// Dll : Unity.Timeline.dll
// Namespace: 
private static class TrackAssetUpgrade // TypeDefIndex: 43608
{
}

// Dll : Unity.Timeline.dll
// Namespace: 
private struct TransientBuildData // TypeDefIndex: 43609
{

	// Fields
	public List<TrackAsset> trackList; // 0x0
	public List<TimelineClip> clipList; // 0x8
	public List<IMarker> markerList; // 0x10

	// Methods

	// RVA: 0x8CF13E4 Offset: 0x8CF13E4 VA: 0x8CF13E4
	public static TrackAsset.TransientBuildData Create() { }

	// RVA: 0x8CEE914 Offset: 0x8CEE914 VA: 0x8CEE914
	public void Clear() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43610
{

	// Fields
	public static readonly TrackAsset.<>c <>9; // 0x0
	public static Comparison<TimelineClip> <>9__121_0; // 0x8

	// Methods

	// RVA: 0x8CF1580 Offset: 0x8CF1580 VA: 0x8CF1580
	private static void .cctor() { }

	// RVA: 0x8CF15E4 Offset: 0x8CF15E4 VA: 0x8CF15E4
	public void .ctor() { }

	// RVA: 0x8CF15EC Offset: 0x8CF15EC VA: 0x8CF15EC
	internal int <SortClips>b__121_0(TimelineClip clip1, TimelineClip clip2) { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_outputs>d__65 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable // TypeDefIndex: 43611
{

	// Fields
	private int <>1__state; // 0x10
	private PlayableBinding <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x38
	public TrackAsset <>4__this; // 0x40

	// Properties
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CEB2C0 Offset: 0x8CEB2C0 VA: 0x8CEB2C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CF1628 Offset: 0x8CF1628 VA: 0x8CF1628 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CF162C Offset: 0x8CF162C VA: 0x8CF162C Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8CF1878 Offset: 0x8CF1878 VA: 0x8CF1878 Slot: 6
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF1888 Offset: 0x8CF1888 VA: 0x8CF1888 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CF18C8 Offset: 0x8CF18C8 VA: 0x8CF18C8 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF1934 Offset: 0x8CF1934 VA: 0x8CF1934 Slot: 4
	private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CF19E8 Offset: 0x8CF19E8 VA: 0x8CF19E8 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
