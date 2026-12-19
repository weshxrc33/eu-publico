// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[NotKeyable]
[Serializable]
public class ControlPlayableAsset : PlayableAsset, IPropertyPreview, ITimelineClipAsset // TypeDefIndex: 43624
{

	// Fields
	private const int k_MaxRandInt = 10000;
	private static readonly List<PlayableDirector> k_EmptyDirectorsList; // 0x0
	private static readonly List<ParticleSystem> k_EmptyParticlesList; // 0x8
	private static readonly HashSet<ParticleSystem> s_SubEmitterCollector; // 0x10
	[SerializeField]
	public ExposedReference<GameObject> sourceGameObject; // 0x18
	[SerializeField]
	public GameObject prefabGameObject; // 0x28
	[SerializeField]
	public bool updateParticle; // 0x30
	[SerializeField]
	public uint particleRandomSeed; // 0x34
	[SerializeField]
	public bool updateDirector; // 0x38
	[SerializeField]
	public bool updateITimeControl; // 0x39
	[SerializeField]
	public bool searchHierarchy; // 0x3A
	[SerializeField]
	public bool active; // 0x3B
	[SerializeField]
	public ActivationControlPlayable.PostPlaybackState postPlayback; // 0x3C
	private PlayableAsset m_ControlDirectorAsset; // 0x40
	private double m_Duration; // 0x48
	private bool m_SupportLoop; // 0x50
	private static HashSet<PlayableDirector> s_ProcessedDirectors; // 0x18
	private static HashSet<GameObject> s_CreatedPrefabs; // 0x20
	[CompilerGenerated]
	private bool <controllingDirectors>k__BackingField; // 0x51
	[CompilerGenerated]
	private bool <controllingParticles>k__BackingField; // 0x52

	// Properties
	internal bool controllingDirectors { get; set; }
	internal bool controllingParticles { get; set; }
	public override double duration { get; }
	public ClipCaps clipCaps { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8CF326C Offset: 0x8CF326C VA: 0x8CF326C
	internal bool get_controllingDirectors() { }

	[CompilerGenerated]
	// RVA: 0x8CF3274 Offset: 0x8CF3274 VA: 0x8CF3274
	private void set_controllingDirectors(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8CF327C Offset: 0x8CF327C VA: 0x8CF327C
	internal bool get_controllingParticles() { }

	[CompilerGenerated]
	// RVA: 0x8CF3284 Offset: 0x8CF3284 VA: 0x8CF3284
	private void set_controllingParticles(bool value) { }

	// RVA: 0x8CF328C Offset: 0x8CF328C VA: 0x8CF328C
	public void OnEnable() { }

	// RVA: 0x8CF32C8 Offset: 0x8CF32C8 VA: 0x8CF32C8 Slot: 7
	public override double get_duration() { }

	// RVA: 0x8CF32D0 Offset: 0x8CF32D0 VA: 0x8CF32D0 Slot: 10
	public ClipCaps get_clipCaps() { }

	// RVA: 0x8CF32DC Offset: 0x8CF32DC VA: 0x8CF32DC Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x8CF578C Offset: 0x8CF578C VA: 0x8CF578C
	private static Playable ConnectPlayablesToMixer(PlayableGraph graph, List<Playable> playables) { }

	// RVA: 0x8CF4844 Offset: 0x8CF4844 VA: 0x8CF4844
	private void CreateActivationPlayable(GameObject root, PlayableGraph graph, List<Playable> outplayables) { }

	// RVA: 0x8CF4E78 Offset: 0x8CF4E78 VA: 0x8CF4E78
	private void SearchHierarchyAndConnectParticleSystem(IEnumerable<ParticleSystem> particleSystems, PlayableGraph graph, List<Playable> outplayables) { }

	// RVA: 0x8CF49BC Offset: 0x8CF49BC VA: 0x8CF49BC
	private void SearchHierarchyAndConnectDirector(IEnumerable<PlayableDirector> directors, PlayableGraph graph, List<Playable> outplayables, bool disableSelfReferences) { }

	// RVA: 0x8CF534C Offset: 0x8CF534C VA: 0x8CF534C
	private static void SearchHierarchyAndConnectControlableScripts(IEnumerable<MonoBehaviour> controlableScripts, PlayableGraph graph, List<Playable> outplayables) { }

	// RVA: 0x8CF5978 Offset: 0x8CF5978 VA: 0x8CF5978
	private static void ConnectMixerAndPlayable(PlayableGraph graph, Playable mixer, Playable playable, int portIndex) { }

	// RVA: -1 Offset: -1
	internal IList<T> GetComponent<T>(GameObject gameObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F50B8 Offset: 0x78F50B8 VA: 0x78F50B8
	|-ControlPlayableAsset.GetComponent<object>
	|
	|-RVA: 0x78F5258 Offset: 0x78F5258 VA: 0x78F5258
	|-ControlPlayableAsset.GetComponent<__Il2CppFullySharedGenericType>
	*/

	[IteratorStateMachine]
	// RVA: 0x8CF52C4 Offset: 0x8CF52C4 VA: 0x8CF52C4
	internal static IEnumerable<MonoBehaviour> GetControlableScripts(GameObject root) { }

	// RVA: 0x8CF3E98 Offset: 0x8CF3E98 VA: 0x8CF3E98
	internal void UpdateDurationAndLoopFlag(IList<PlayableDirector> directors, IList<ParticleSystem> particleSystems) { }

	// RVA: 0x8CF3CF8 Offset: 0x8CF3CF8 VA: 0x8CF3CF8
	private IList<ParticleSystem> GetControllableParticleSystems(GameObject go) { }

	// RVA: 0x8CF5D38 Offset: 0x8CF5D38 VA: 0x8CF5D38
	private static void GetControllableParticleSystems(Transform t, ICollection<ParticleSystem> roots, HashSet<ParticleSystem> subEmitters) { }

	// RVA: 0x8CF5F3C Offset: 0x8CF5F3C VA: 0x8CF5F3C
	private static void CacheSubEmitters(ParticleSystem ps, HashSet<ParticleSystem> subEmitters) { }

	// RVA: 0x8CF60B0 Offset: 0x8CF60B0 VA: 0x8CF60B0 Slot: 9
	public void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x8CF644C Offset: 0x8CF644C VA: 0x8CF644C
	internal static void PreviewParticles(IPropertyCollector driver, IEnumerable<ParticleSystem> particles) { }

	// RVA: 0x8CF68CC Offset: 0x8CF68CC VA: 0x8CF68CC
	internal static void PreviewActivation(IPropertyCollector driver, IEnumerable<GameObject> objects) { }

	// RVA: 0x8CF6C64 Offset: 0x8CF6C64 VA: 0x8CF6C64
	internal static void PreviewTimeControl(IPropertyCollector driver, PlayableDirector director, IEnumerable<MonoBehaviour> scripts) { }

	// RVA: 0x8CF70B0 Offset: 0x8CF70B0 VA: 0x8CF70B0
	internal static void PreviewDirectors(IPropertyCollector driver, IEnumerable<PlayableDirector> directors) { }

	// RVA: 0x8CF74A0 Offset: 0x8CF74A0 VA: 0x8CF74A0
	public void .ctor() { }

	// RVA: 0x8CF7530 Offset: 0x8CF7530 VA: 0x8CF7530
	private static void .cctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetControlableScripts>d__39 : IEnumerable<MonoBehaviour>, IEnumerable, IEnumerator<MonoBehaviour>, IEnumerator, IDisposable // TypeDefIndex: 43623
{

	// Fields
	private int <>1__state; // 0x10
	private MonoBehaviour <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	private GameObject root; // 0x28
	public GameObject <>3__root; // 0x30
	private MonoBehaviour[] <>7__wrap1; // 0x38
	private int <>7__wrap2; // 0x40

	// Properties
	private MonoBehaviour System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x8CF5CF4 Offset: 0x8CF5CF4 VA: 0x8CF5CF4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x8CF7724 Offset: 0x8CF7724 VA: 0x8CF7724 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x8CF7728 Offset: 0x8CF7728 VA: 0x8CF7728 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8CF78B4 Offset: 0x8CF78B4 VA: 0x8CF78B4 Slot: 6
	private MonoBehaviour System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF78BC Offset: 0x8CF78BC VA: 0x8CF78BC Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x8CF78FC Offset: 0x8CF78FC VA: 0x8CF78FC Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x8CF7904 Offset: 0x8CF7904 VA: 0x8CF7904 Slot: 4
	private IEnumerator<MonoBehaviour> System.Collections.Generic.IEnumerable<UnityEngine.MonoBehaviour>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x8CF79AC Offset: 0x8CF79AC VA: 0x8CF79AC Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
