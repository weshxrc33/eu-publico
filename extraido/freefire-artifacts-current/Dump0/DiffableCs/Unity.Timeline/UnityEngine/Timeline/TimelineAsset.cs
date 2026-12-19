// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[ExcludeFromPreset]
[Serializable]
public class TimelineAsset : PlayableAsset, ISerializationCallbackReceiver, ITimelineClipAsset, IPropertyPreview // TypeDefIndex: 43606
{

	// Fields
	private const int k_LatestVersion = 0;
	[SerializeField]
	[HideInInspector]
	private int m_Version; // 0x18
	[HideInInspector]
	[SerializeField]
	private List<ScriptableObject> m_Tracks; // 0x20
	[HideInInspector]
	[SerializeField]
	private double m_FixedDuration; // 0x28
	[HideInInspector]
	private TrackAsset[] m_CacheOutputTracks; // 0x30
	[HideInInspector]
	private List<TrackAsset> m_CacheRootTracks; // 0x38
	[HideInInspector]
	private TrackAsset[] m_CacheFlattenedTracks; // 0x40
	[SerializeField]
	[HideInInspector]
	private TimelineAsset.EditorSettings m_EditorSettings; // 0x48
	[SerializeField]
	private TimelineAsset.DurationMode m_DurationMode; // 0x50
	[SerializeField]
	[HideInInspector]
	private MarkerTrack m_MarkerTrack; // 0x58

	// Properties
	public TimelineAsset.EditorSettings editorSettings { get; }
	public override double duration { get; }
	public double fixedDuration { get; set; }
	public TimelineAsset.DurationMode durationMode { get; set; }
	public override IEnumerable<PlayableBinding> outputs { get; }
	public ClipCaps clipCaps { get; }
	public int outputTrackCount { get; }
	public int rootTrackCount { get; }
	internal TrackAsset[] flattenedTracks { get; }
	public MarkerTrack markerTrack { get; }
	internal List<ScriptableObject> trackObjects { get; }

	// Methods

	// RVA: 0x8CE4F18 Offset: 0x8CE4F18 VA: 0x8CE4F18
	private void UpgradeToLatestVersion() { }

	// RVA: 0x8CE4F1C Offset: 0x8CE4F1C VA: 0x8CE4F1C
	public TimelineAsset.EditorSettings get_editorSettings() { }

	// RVA: 0x8CE4F24 Offset: 0x8CE4F24 VA: 0x8CE4F24 Slot: 7
	public override double get_duration() { }

	// RVA: 0x8CE559C Offset: 0x8CE559C VA: 0x8CE559C
	public double get_fixedDuration() { }

	// RVA: 0x8CE5764 Offset: 0x8CE5764 VA: 0x8CE5764
	public void set_fixedDuration(double value) { }

	// RVA: 0x8CE57E0 Offset: 0x8CE57E0 VA: 0x8CE57E0
	public TimelineAsset.DurationMode get_durationMode() { }

	// RVA: 0x8CE57E8 Offset: 0x8CE57E8 VA: 0x8CE57E8
	public void set_durationMode(TimelineAsset.DurationMode value) { }

	[IteratorStateMachine]
	// RVA: 0x8CE57F0 Offset: 0x8CE57F0 VA: 0x8CE57F0 Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x8CE58B0 Offset: 0x8CE58B0 VA: 0x8CE58B0 Slot: 11
	public ClipCaps get_clipCaps() { }

	// RVA: 0x8CE5D14 Offset: 0x8CE5D14 VA: 0x8CE5D14
	public int get_outputTrackCount() { }

	// RVA: 0x8CE6084 Offset: 0x8CE6084 VA: 0x8CE6084
	public int get_rootTrackCount() { }

	// RVA: 0x8CE64D8 Offset: 0x8CE64D8 VA: 0x8CE64D8
	private void OnValidate() { }

	// RVA: 0x8CE6608 Offset: 0x8CE6608 VA: 0x8CE6608
	public TrackAsset GetRootTrack(int index) { }

	// RVA: 0x8CE5CF0 Offset: 0x8CE5CF0 VA: 0x8CE5CF0
	public IEnumerable<TrackAsset> GetRootTracks() { }

	// RVA: 0x8CE6674 Offset: 0x8CE6674 VA: 0x8CE6674
	public TrackAsset GetOutputTrack(int index) { }

	// RVA: 0x8CE66BC Offset: 0x8CE66BC VA: 0x8CE66BC
	public IEnumerable<TrackAsset> GetOutputTracks() { }

	// RVA: 0x8CE650C Offset: 0x8CE650C VA: 0x8CE650C
	private static double GetValidFrameRate(double frameRate) { }

	// RVA: 0x8CE60D8 Offset: 0x8CE60D8 VA: 0x8CE60D8
	private void UpdateRootTrackCache() { }

	// RVA: 0x8CE5D44 Offset: 0x8CE5D44 VA: 0x8CE5D44
	private void UpdateOutputTrackCache() { }

	// RVA: 0x8CE6720 Offset: 0x8CE6720 VA: 0x8CE6720
	internal TrackAsset[] get_flattenedTracks() { }

	// RVA: 0x8CE6C24 Offset: 0x8CE6C24 VA: 0x8CE6C24
	public MarkerTrack get_markerTrack() { }

	// RVA: 0x8CE6C2C Offset: 0x8CE6C2C VA: 0x8CE6C2C
	internal List<ScriptableObject> get_trackObjects() { }

	// RVA: 0x8CE6C34 Offset: 0x8CE6C34 VA: 0x8CE6C34
	internal void AddTrackInternal(TrackAsset track) { }

	// RVA: 0x8CE6D80 Offset: 0x8CE6D80 VA: 0x8CE6D80
	internal void RemoveTrack(TrackAsset track) { }

	// RVA: 0x8CE6FC4 Offset: 0x8CE6FC4 VA: 0x8CE6FC4 Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x8CE7198 Offset: 0x8CE7198 VA: 0x8CE7198 Slot: 9
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x8CE71A0 Offset: 0x8CE71A0 VA: 0x8CE71A0 Slot: 10
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x8CE71E4 Offset: 0x8CE71E4 VA: 0x8CE71E4
	private void __internalAwake() { }

	// RVA: 0x8CE7388 Offset: 0x8CE7388 VA: 0x8CE7388 Slot: 12
	public void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x8CE76D4 Offset: 0x8CE76D4 VA: 0x8CE76D4
	public void CreateMarkerTrack() { }

	// RVA: 0x8CE6D3C Offset: 0x8CE6D3C VA: 0x8CE6D3C
	internal void Invalidate() { }

	// RVA: 0x8CE782C Offset: 0x8CE782C VA: 0x8CE782C
	internal void UpdateFixedDurationWithItemsDuration() { }

	// RVA: 0x8CE50CC Offset: 0x8CE50CC VA: 0x8CE50CC
	private DiscreteTime CalculateItemsDuration() { }

	// RVA: 0x8CE68A8 Offset: 0x8CE68A8 VA: 0x8CE68A8
	private static void AddSubTracksRecursive(TrackAsset track, ref List<TrackAsset> allTracks) { }

	// RVA: 0x8CE7AC0 Offset: 0x8CE7AC0 VA: 0x8CE7AC0
	public TrackAsset CreateTrack(Type type, TrackAsset parent, string name) { }

	// RVA: -1 Offset: -1
	public T CreateTrack<T>(TrackAsset parent, string trackName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC364 Offset: 0x79BC364 VA: 0x79BC364
	|-TimelineAsset.CreateTrack<object>
	*/

	// RVA: -1 Offset: -1
	public T CreateTrack<T>(string trackName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC230 Offset: 0x79BC230 VA: 0x79BC230
	|-TimelineAsset.CreateTrack<object>
	*/

	// RVA: -1 Offset: -1
	public T CreateTrack<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BC100 Offset: 0x79BC100 VA: 0x79BC100
	|-TimelineAsset.CreateTrack<object>
	*/

	// RVA: 0x8CE827C Offset: 0x8CE827C VA: 0x8CE827C
	public bool DeleteClip(TimelineClip clip) { }

	// RVA: 0x8CE86CC Offset: 0x8CE86CC VA: 0x8CE86CC
	public bool DeleteTrack(TrackAsset track) { }

	// RVA: 0x8CE8DF8 Offset: 0x8CE8DF8 VA: 0x8CE8DF8
	internal void MoveLastTrackBefore(TrackAsset asset) { }

	// RVA: 0x8CE7FA8 Offset: 0x8CE7FA8 VA: 0x8CE7FA8
	private TrackAsset AllocateTrack(TrackAsset trackAssetParent, string trackName, Type trackType) { }

	// RVA: 0x8CE8C10 Offset: 0x8CE8C10 VA: 0x8CE8C10
	private void DeleteRecordedAnimation(TrackAsset track) { }

	// RVA: 0x8CE8514 Offset: 0x8CE8514 VA: 0x8CE8514
	private void DeleteRecordedAnimation(TimelineClip clip) { }

	// RVA: 0x8CE9170 Offset: 0x8CE9170 VA: 0x8CE9170
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
private enum Versions // TypeDefIndex: 43600
{

	// Fields
	public int value__; // 0x0
	public const TimelineAsset.Versions Initial = 0;
}

// Dll : Unity.Timeline.dll
// Namespace: 
private static class TimelineAssetUpgrade // TypeDefIndex: 43601
{
}

// Dll : Unity.Timeline.dll
// Namespace: 
[Obsolete("MediaType has been deprecated. It is no longer required, and will be removed in a future release.", false)]
public enum MediaType // TypeDefIndex: 43602
{

	// Fields
	public int value__; // 0x0
	public const TimelineAsset.MediaType Animation = 0;
	public const TimelineAsset.MediaType Audio = 1;
	public const TimelineAsset.MediaType Texture = 2;
	[Obsolete("Use Texture MediaType instead. (UnityUpgradable) -> UnityEngine.Timeline.TimelineAsset/MediaType.Texture", false)]
	public const TimelineAsset.MediaType Video = 2;
	public const TimelineAsset.MediaType Script = 3;
	public const TimelineAsset.MediaType Hybrid = 4;
	public const TimelineAsset.MediaType Group = 5;
}

// Dll : Unity.Timeline.dll
// Namespace: 
public enum DurationMode // TypeDefIndex: 43603
{

	// Fields
	public int value__; // 0x0
	public const TimelineAsset.DurationMode BasedOnClips = 0;
	public const TimelineAsset.DurationMode FixedLength = 1;
}

// Dll : Unity.Timeline.dll
// Namespace: 
[Serializable]
public class EditorSettings // TypeDefIndex: 43604
{

	// Fields
	internal static readonly double kMinFrameRate; // 0x0
	internal static readonly double kMaxFrameRate; // 0x8
	internal static readonly double kDefaultFrameRate; // 0x10
	[FrameRateField]
	[HideInInspector]
	[SerializeField]
	private double m_Framerate; // 0x10
	[HideInInspector]
	[SerializeField]
	private bool m_ScenePreview; // 0x18

	// Properties
	[Obsolete("EditorSettings.fps has been deprecated. Use editorSettings.frameRate instead.", false)]
	public float fps { get; set; }
	public double frameRate { get; set; }
	public bool scenePreview { get; set; }

	// Methods

	// RVA: 0x8CE92D8 Offset: 0x8CE92D8 VA: 0x8CE92D8
	public float get_fps() { }

	// RVA: 0x8CE92E4 Offset: 0x8CE92E4 VA: 0x8CE92E4
	public void set_fps(float value) { }

	// RVA: 0x8CE9378 Offset: 0x8CE9378 VA: 0x8CE9378
	public double get_frameRate() { }

	// RVA: 0x8CE65E4 Offset: 0x8CE65E4 VA: 0x8CE65E4
	public void set_frameRate(double value) { }

	// RVA: 0x8CE9380 Offset: 0x8CE9380 VA: 0x8CE9380
	public void SetStandardFrameRate(StandardFrameRates enumValue) { }

	// RVA: 0x8CE94C8 Offset: 0x8CE94C8 VA: 0x8CE94C8
	public bool get_scenePreview() { }

	// RVA: 0x8CE94D0 Offset: 0x8CE94D0 VA: 0x8CE94D0
	public void set_scenePreview(bool value) { }

	// RVA: 0x8CE925C Offset: 0x8CE925C VA: 0x8CE925C
	public void .ctor() { }

	// RVA: 0x8CE94D8 Offset: 0x8CE94D8 VA: 0x8CE94D8
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_outputs>d__27 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable // TypeDefIndex: 43605
{

	// Fields
	private int <>1__state; // 0x10
	private PlayableBinding <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x38
	public TimelineAsset <>4__this; // 0x40
	private IEnumerator<TrackAsset> <>7__wrap1; // 0x48
	private IEnumerator<PlayableBinding> <>7__wrap2; // 0x50

	// Properties
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CE5878 Offset: 0x8CE5878 VA: 0x8CE5878
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CE9560 Offset: 0x8CE9560 VA: 0x8CE9560 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CE983C Offset: 0x8CE983C VA: 0x8CE983C Slot: 8
	private bool MoveNext() { }

	// RVA: 0x8CE9F54 Offset: 0x8CE9F54 VA: 0x8CE9F54
	private void <>m__Finally1() { }

	// RVA: 0x8CE9E74 Offset: 0x8CE9E74 VA: 0x8CE9E74
	private void <>m__Finally2() { }

	[DebuggerHidden]
	// RVA: 0x8CEA068 Offset: 0x8CEA068 VA: 0x8CEA068 Slot: 6
	private PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CEA078 Offset: 0x8CEA078 VA: 0x8CEA078 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CEA0B8 Offset: 0x8CEA0B8 VA: 0x8CEA0B8 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CEA124 Offset: 0x8CEA124 VA: 0x8CEA124 Slot: 4
	private IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CEA1D8 Offset: 0x8CEA1D8 VA: 0x8CEA1D8 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
