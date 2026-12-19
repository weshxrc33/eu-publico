// Dll : Assembly-CSharp.dll
// Namespace: UMA
public abstract class UMAGeneratorBuiltin : UMAGeneratorBase // TypeDefIndex: 1139
{

	// Fields
	protected UMAData umaData; // 0x38
	protected List<UMAData> umaDirtyList; // 0x40
	private LinkedList<UMAData> cleanUmas; // 0x48
	private LinkedList<UMAData> dirtyUmas; // 0x50
	private UMAGeneratorCoroutine activeGeneratorCoroutine; // 0x58
	private UMAGeneratorCoroutine reusedGeneratorCoroutine; // 0x60
	public Transform textureMergePrefab; // 0x68
	public UMAMeshCombiner meshCombiner; // 0x70
	private static bool s_EnableUMAHandleDirtyUpdateDelay; // 0x0
	private static int s_EnableUMAHandleDirtyUpdateDelayFrame; // 0x4
	private const int UMAHandleDirtyUpdateDelayValidFrameCount = 1;
	private Dictionary<string, Transform> tmpTransforms; // 0x78
	private static List<Transform> s_reusedChildrenList; // 0x8
	public static bool EnableFixWorkSyncRemoveData; // 0x10
	public static bool OptGc; // 0x11
	[Tooltip("Increase scale factor to decrease texture usage. A value of 1 means the textures will not be downsampled. Values greater than 1 will result in texture savings. The size of the texture is divided by this value.")]
	public int InitialScaleFactor; // 0x80
	[Tooltip("Set Fast Generation to true to have the UMA Avatar generated in a single update. Otherwise, generation can span multiple frames.")]
	public bool fastGeneration; // 0x84
	public static bool EnableGC; // 0x12
	private int forceGarbageCollect; // 0x88
	[Tooltip("Number of character updates before triggering garbage collection.")]
	public int garbageCollectionRate; // 0x8C
	private int garbageCollectionRateNew; // 0x90
	private Stopwatch stopWatch; // 0x98
	public static int lastExceptionFrame; // 0x14
	public static int logExceptionInterval; // 0x18
	public long ElapsedTicks; // 0xA0
	public long DnaChanged; // 0xA8
	public long TextureChanged; // 0xB0
	public long SlotsChanged; // 0xB8
	public bool ReuseDynamicBone; // 0xC0
	private bool ReuseMaterial; // 0xC1
	private Dictionary<int, List<Material>> recycledMaterials; // 0xC8
	private List<UMAMaterial> recyclingUmaMaterials; // 0xD0
	private List<Material> recyclingMaterials; // 0xD8
	private const int RecycleMaterialMaxCntEach = 5;
	private List<DynamicBone> dbBones; // 0xE0
	private List<HangCollider> hangColliders; // 0xE8
	private List<HangPivot> hangPivots; // 0xF0
	private static bool s_SetupFluxCoroutineFinish; // 0x1C
	private WaitUntil waitUntilFluxSetupEnd; // 0xF8

	// Methods

	// RVA: 0x1ABA98C Offset: 0x1ABA98C VA: 0x1ABA98C
	public static void SetEnableUMAHandleDirtyUpdateDelay(bool enable) { }

	// RVA: 0x1ABAA60 Offset: 0x1ABAA60 VA: 0x1ABAA60
	private static bool IsUMAHandleDirtyUpdateDelay() { }

	// RVA: 0x1ABAC10 Offset: 0x1ABAC10 VA: 0x1ABAC10
	public void RemoveFromCleanList(UMAData data) { }

	// RVA: 0x1ABAF98 Offset: 0x1ABAF98 VA: 0x1ABAF98
	public int GetInitialScaleFactor(UMAData data) { }

	// RVA: 0x1ABAFB8 Offset: 0x1ABAFB8 VA: 0x1ABAFB8 Slot: 13
	public virtual void OnEnable() { }

	// RVA: 0x1ABAFBC Offset: 0x1ABAFBC VA: 0x1ABAFBC Slot: 14
	public virtual void Awake() { }

	// RVA: 0x1ABB2D0 Offset: 0x1ABB2D0 VA: 0x1ABB2D0 Slot: 11
	public override void OnDestroy() { }

	// RVA: 0x1ABB710 Offset: 0x1ABB710 VA: 0x1ABB710
	public void SetGarbageCollectionRateNew(int rate, bool clearcount = false) { }

	// RVA: 0x1ABB720 Offset: 0x1ABB720 VA: 0x1ABB720
	private void Update() { }

	// RVA: 0x1ABB914 Offset: 0x1ABB914 VA: 0x1ABB914
	public void EnableReuseMaterial() { }

	// RVA: 0x1ABBA44 Offset: 0x1ABBA44 VA: 0x1ABBA44 Slot: 9
	public override void WorkSync(UMAData umaData) { }

	// RVA: 0x1ABBD00 Offset: 0x1ABBD00 VA: 0x1ABBD00 Slot: 10
	public override void RemoveData(UMAData data) { }

	// RVA: 0x1ABBE5C Offset: 0x1ABBE5C VA: 0x1ABBE5C Slot: 8
	public override void Work() { }

	// RVA: 0x1ABBF08 Offset: 0x1ABBF08 VA: 0x1ABBF08
	private TextureProcessBaseCoroutine CreateAndPrepareTextureProcess(UMAData data) { }

	// RVA: 0x1ABBF98 Offset: 0x1ABBF98 VA: 0x1ABBF98 Slot: 15
	public virtual bool HandleDirtyUpdate(UMAData data, bool fastGen) { }

	// RVA: 0x1ABC4CC Offset: 0x1ABC4CC VA: 0x1ABC4CC
	private void PrepareGeneratedMaterialsToRecycle(UMAData umaData) { }

	// RVA: 0x1ABC94C Offset: 0x1ABC94C VA: 0x1ABC94C
	private void RecycleGeneratedMaterials(SkinnedMeshRenderer renderer) { }

	// RVA: 0x1ABD104 Offset: 0x1ABD104 VA: 0x1ABD104
	protected void SetupDynamicBones(bool bforceDyanamic) { }

	// RVA: 0x1ABED64 Offset: 0x1ABED64 VA: 0x1ABED64
	private void InitFlux(Transform root, out GameObject Hang, out HangManager hangManager) { }

	// RVA: 0x1ABF07C Offset: 0x1ABF07C VA: 0x1ABF07C
	private void ClearFluxRes(GameObject root) { }

	// RVA: 0x1ABF7BC Offset: 0x1ABF7BC VA: 0x1ABF7BC
	private static bool IsHangStringValid(HangString.StringType stringSetting, HangString.StringType avatarStringSetting) { }

	// RVA: 0x1ABDB5C Offset: 0x1ABDB5C VA: 0x1ABDB5C
	protected void SetupFlux(UMAData data) { }

	[IteratorStateMachine]
	// RVA: 0x1ABDAD0 Offset: 0x1ABDAD0 VA: 0x1ABDAD0
	protected IEnumerator SetupFluxFramebyFrame(UMAData data) { }

	// RVA: 0x1ABE4A8 Offset: 0x1ABE4A8 VA: 0x1ABE4A8
	private DynamicBone GetAndRemoveDynamicBone(List<DynamicBone> list, GameObject go, bool net) { }

	// RVA: 0x1ABE6F0 Offset: 0x1ABE6F0 VA: 0x1ABE6F0
	protected void FilterDynamicBone(Transform tr, List<Transform> validDynamicBones) { }

	// RVA: 0x1ABE9F4 Offset: 0x1ABE9F4 VA: 0x1ABE9F4
	protected void AddColliderForDynamicBone(DynamicBone db, UMADynamicBoneColliderProperties[] dbcps) { }

	// RVA: 0x1ABE8CC Offset: 0x1ABE8CC VA: 0x1ABE8CC
	protected void AddAngleLimitForDynamicBone(DynamicBone db, Transform root, UMADynamicBoneAngleLimitProperties angleLimit) { }

	// RVA: 0x1ABE114 Offset: 0x1ABE114 VA: 0x1ABE114
	private Transform FindTransformByName(Transform root, string name) { }

	// RVA: 0x1ABF860 Offset: 0x1ABF860 VA: 0x1ABF860
	private void RemoveDirty() { }

	// RVA: 0x1ABF960 Offset: 0x1ABF960 VA: 0x1ABF960 Slot: 16
	public virtual void OnDirtyUpdate() { }

	// RVA: 0x1ABCFD0 Offset: 0x1ABCFD0 VA: 0x1ABCFD0
	private void UpdateUMAMesh(bool updatedAtlas) { }

	// RVA: 0x1ABFB78 Offset: 0x1ABFB78 VA: 0x1ABFB78 Slot: 4
	public override void addDirtyUMA(UMAData umaToAdd) { }

	// RVA: 0x1ABFBB4 Offset: 0x1ABFBB4 VA: 0x1ABFBB4 Slot: 5
	public override void addDirtyUMA(UMAData umaToAdd, bool highPriority) { }

	// RVA: 0x1ABFE34 Offset: 0x1ABFE34 VA: 0x1ABFE34
	private void AddDirtyUMAHighPriority(UMAData umaToAdd) { }

	// RVA: 0x1AC01A4 Offset: 0x1AC01A4 VA: 0x1AC01A4 Slot: 6
	public override bool IsIdle() { }

	// RVA: 0x1AC01F8 Offset: 0x1AC01F8 VA: 0x1AC01F8 Slot: 7
	public override int QueueSize() { }

	// RVA: 0x1AC0244 Offset: 0x1AC0244 VA: 0x1AC0244 Slot: 17
	public virtual bool UMAReady() { }

	// RVA: 0x1AC02F8 Offset: 0x1AC02F8 VA: 0x1AC02F8 Slot: 18
	public virtual void UpdateUMABody(UMAData umaData) { }

	// RVA: 0x1ABCE58 Offset: 0x1ABCE58 VA: 0x1ABCE58
	private void InitGeneratorCoroutine() { }

	// RVA: 0x1ABAE4C Offset: 0x1ABAE4C VA: 0x1ABAE4C
	private void ResetGeneratorCoroutine() { }

	// RVA: 0x1AC0558 Offset: 0x1AC0558 VA: 0x1AC0558
	protected void .ctor() { }

	// RVA: 0x1AC08CC Offset: 0x1AC08CC VA: 0x1AC08CC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 1136
{

	// Fields
	public static readonly UMAGeneratorBuiltin.<>c <>9; // 0x0
	public static Func<bool> <>9__79_0; // 0x8

	// Methods

	// RVA: 0x1AC0998 Offset: 0x1AC0998 VA: 0x1AC0998
	private static void .cctor() { }

	// RVA: 0x1AC09FC Offset: 0x1AC09FC VA: 0x1AC09FC
	public void .ctor() { }

	// RVA: 0x1AC0A04 Offset: 0x1AC0A04 VA: 0x1AC0A04
	internal bool <.ctor>b__79_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 1137
{

	// Fields
	public UMAData data; // 0x10

	// Methods

	// RVA: 0x1ABAE44 Offset: 0x1ABAE44 VA: 0x1ABAE44
	public void .ctor() { }

	// RVA: 0x1AC0A80 Offset: 0x1AC0A80 VA: 0x1AC0A80
	internal bool <RemoveFromCleanList>b__0(UMAData d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetupFluxFramebyFrame>d__61 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1138
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UMAGeneratorBuiltin <>4__this; // 0x20
	public UMAData data; // 0x28
	private bool <hasFlux>5__2; // 0x30
	private List<GameObject> <gameObjects>5__3; // 0x38
	private int <Count>5__4; // 0x40
	private int <i>5__5; // 0x44
	private List<HangStringProperty> <fluxassets>5__6; // 0x48
	private int <j>5__7; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1ABF7F4 Offset: 0x1ABF7F4 VA: 0x1ABF7F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AC0AF0 Offset: 0x1AC0AF0 VA: 0x1AC0AF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AC0B7C Offset: 0x1AC0B7C VA: 0x1AC0B7C Slot: 6
	private bool MoveNext() { }

	// RVA: 0x1AC17D4 Offset: 0x1AC17D4 VA: 0x1AC17D4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x1AC187C Offset: 0x1AC187C VA: 0x1AC187C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AC1884 Offset: 0x1AC1884 VA: 0x1AC1884 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AC18C4 Offset: 0x1AC18C4 VA: 0x1AC18C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
