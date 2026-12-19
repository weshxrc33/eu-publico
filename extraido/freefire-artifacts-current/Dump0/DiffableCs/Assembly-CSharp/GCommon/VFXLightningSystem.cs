// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VFXLightningSystem : MonoBehaviour // TypeDefIndex: 38740
{

	// Fields
	private const int FRAME_LOOP = 1;
	private const int MAX_LINE_COUNT = 15;
	private const int MAX_LINE_SEGMENT = 7;
	private const int QUALITY_LOW_MAX_LINE_COUNT = 5;
	private const int QUALITY_LOW_MAX_LINE_SEGMENT = 5;
	private const int MAX_SPAWN_VFX = 26;
	private const int QUALITY_LOW_MAX_SPAWN_VFX = 10;
	private const string SPAWN_LINE_NAME = "VFXSpawnLine";
	public bool LowQuality; // 0x20
	[Header("Emitter")]
	public List<MeshFilter> EmitterMeshes; // 0x28
	public bool FollowEmitter; // 0x30
	public GameObject VFXEmitte; // 0x38
	[Header("Targets")]
	public List<MeshFilter> TargetsMeshes; // 0x40
	public bool FollowTarget; // 0x48
	public GameObject VFXTarget; // 0x50
	[Range(0, 15)]
	public int LineMaxCount; // 0x58
	[Range(0, 7)]
	public int LineQuality; // 0x5C
	public Material LineMat; // 0x60
	public float RateOverTime; // 0x68
	private float m_SpawnTimer; // 0x6C
	private float m_SpawnTime; // 0x70
	public Vector2 LifeTimeRange; // 0x74
	public Vector2 LineWidthRange; // 0x7C
	public Vector2 LineHeightRange; // 0x84
	[HideInInspector]
	public AnimationCurve WidthCurve; // 0x90
	[HideInInspector]
	public AnimationCurve WidthOverLife; // 0x98
	[HideInInspector]
	public AnimationCurve HeightCurve; // 0xA0
	public float HeightCurvePannerOverlife; // 0xA8
	public AnimationCurve HeightOverLife; // 0xB0
	public Gradient ColorOverLife; // 0xB8
	public Gradient LineColorGradient; // 0xC0
	[Range(0, 180)]
	[Header("Ignore On Emission")]
	public float IgnoreAngle; // 0xC8
	public Vector2 LimitRange; // 0xCC
	public bool UseHierarchyScale; // 0xD4
	private List<VFXLightningSystem.LineData> m_LineDatas; // 0xD8
	private Stack<VFXLightningSystem.LineData> m_LineHandlesPool; // 0xE0
	private Stack<GameObject> m_VFXStartPool; // 0xE8
	private Stack<GameObject> m_VFXEndPool; // 0xF0
	private List<GameObject> m_TempVFXList; // 0xF8
	private float m_UpdateTimer; // 0x100
	private float m_UpdateTimerTemp; // 0x104
	private float m_UpdateRate; // 0x108
	private float m_UpdateTime; // 0x10C
	private int m_FrameIndex; // 0x110
	private Transform m_LineRoot; // 0x118
	private Transform m_VFXRoot; // 0x120
	private GradientColorKey[] m_SharedLineColorKeys; // 0x128
	private GradientAlphaKey[] m_SharedLineColorAlphaKeys; // 0x130
	private float m_CachedIgnoreAngle; // 0x138
	private float m_IgnoreThreshold; // 0x13C
	private VFXLightningSystem.SampleMeta[] m_EmitterSampleMetas; // 0x140
	private VFXLightningSystem.SampleMeta[] m_TargetSampleMetas; // 0x148
	private Transform[] m_CachedEmitterTransforms; // 0x150
	private Transform[] m_CachedTargetTransforms; // 0x158
	private VFXSampleCachedPoints[] m_CachedEmitterSamplePoints; // 0x160
	private VFXSampleCachedPoints[] m_CachedTargetSamplePoints; // 0x168
	private int m_PointsEmitterLength; // 0x170
	private int m_PointsTargetLength; // 0x174
	private int m_LineLength; // 0x178
	private int m_MaxLineLimit; // 0x17C
	private int m_MaxLineSegmentLimit; // 0x180
	private bool m_bUseSpawnVFX; // 0x184
	private int m_MaxSpawnVFXNum; // 0x188
	private Vector2 m_ScaleLineRange; // 0x18C
	private float m_Scale; // 0x194
	private Vector3 startPos; // 0x198
	private Vector3 endPos; // 0x1A4
	private Vector3 startNormal; // 0x1B0
	private Vector3 endNormal; // 0x1BC
	public bool bBlendHistory; // 0x1C8

	// Properties
	private bool UseVFXStartEmitter { get; }
	private bool UseVFXEndEmitter { get; }
	private float IgnoreThreshold { get; }

	// Methods

	// RVA: 0x71373DC Offset: 0x71373DC VA: 0x71373DC
	private bool get_UseVFXStartEmitter() { }

	// RVA: 0x7137474 Offset: 0x7137474 VA: 0x7137474
	private bool get_UseVFXEndEmitter() { }

	// RVA: 0x713750C Offset: 0x713750C VA: 0x713750C
	private float get_IgnoreThreshold() { }

	// RVA: 0x713755C Offset: 0x713755C VA: 0x713755C
	private void PoolGC() { }

	// RVA: 0x7137944 Offset: 0x7137944 VA: 0x7137944
	private void BuildSamplePointsMeta() { }

	// RVA: 0x7137CC8 Offset: 0x7137CC8 VA: 0x7137CC8
	private void InheriteLayerSetting(GameObject go) { }

	// RVA: 0x7137D0C Offset: 0x7137D0C VA: 0x7137D0C
	private void Init() { }

	// RVA: 0x71387E4 Offset: 0x71387E4 VA: 0x71387E4
	private void OnDisable() { }

	// RVA: 0x71387E8 Offset: 0x71387E8 VA: 0x71387E8
	private void OnEnable() { }

	// RVA: 0x71387EC Offset: 0x71387EC VA: 0x71387EC
	private void UpdateLightSystemData() { }

	// RVA: 0x7138854 Offset: 0x7138854 VA: 0x7138854
	private void CheckSpawnLine(float deltaTime) { }

	// RVA: 0x7138904 Offset: 0x7138904 VA: 0x7138904
	private void SpawnLine() { }

	// RVA: 0x7138D74 Offset: 0x7138D74 VA: 0x7138D74
	private void SpawnVFX(ref VFXLightningSystem.LineData lineData) { }

	[IteratorStateMachine]
	// RVA: 0x713947C Offset: 0x713947C VA: 0x713947C
	private IEnumerator VFXGC(GameObject vfx, bool isStartVFX) { }

	// RVA: 0x7139544 Offset: 0x7139544 VA: 0x7139544
	private void UpdateLinePosition(ref VFXLightningSystem.LineData lineData, bool bInitialize = false) { }

	// RVA: 0x7139C94 Offset: 0x7139C94 VA: 0x7139C94
	private void UpdateLineOverLifetime(ref VFXLightningSystem.LineData lineData) { }

	// RVA: 0x713A388 Offset: 0x713A388 VA: 0x713A388
	private void UpdateLines(float deltaTime) { }

	// RVA: 0x7137864 Offset: 0x7137864 VA: 0x7137864
	private void KillLine(int i, ref VFXLightningSystem.LineData lineData) { }

	// RVA: 0x713A52C Offset: 0x713A52C VA: 0x713A52C
	private void Update() { }

	// RVA: 0x713A664 Offset: 0x713A664 VA: 0x713A664
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LineData // TypeDefIndex: 38736
{

	// Fields
	public LineRenderer Line; // 0x10
	public float LineTime; // 0x18
	public float LineTimer; // 0x1C
	public int StartMeshIndex; // 0x20
	public int startMeshSampleIndex; // 0x24
	public int EndMeshIndex; // 0x28
	public int EndMeshSampleIndex; // 0x2C
	public Vector3 StartNormal; // 0x30
	public Vector3 EndNormal; // 0x3C
	public Vector2 Random2; // 0x48
	public VFXLightningSystem.PointInfo[] Infos; // 0x50
	public GameObject VFXStart; // 0x58
	public GameObject VFXEnd; // 0x60
	public float Width; // 0x68
	public float Height; // 0x6C
	public GradientColorKey[] TempLineColorKeys; // 0x70
	public GradientAlphaKey[] TempLineColorAlphaKeys; // 0x78
	public Gradient TempColorGradient; // 0x80
	public Vector3[] CachedLinePosition; // 0x88
	public bool bUpdateGradient; // 0x90
	public Color CachedColorOverLifeTime; // 0x94
	public Vector3 CachedBendDir; // 0xA4
	public bool bIgnoreByAngleThresholdOrDistance; // 0xB0

	// Methods

	// RVA: 0x7138D6C Offset: 0x7138D6C VA: 0x7138D6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct PointInfo // TypeDefIndex: 38737
{

	// Fields
	public Vector3 Position; // 0x0
	public Vector3 Normal; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct SampleMeta // TypeDefIndex: 38738
{

	// Fields
	public SampleCachedPointsData CachedPointsData; // 0x0
	public int BaseIndex; // 0x8
	public int Num; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <VFXGC>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38739
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject vfx; // 0x20
	public VFXLightningSystem <>4__this; // 0x28
	public bool isStartVFX; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7139518 Offset: 0x7139518 VA: 0x7139518
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x713ABFC Offset: 0x713ABFC VA: 0x713ABFC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x713AC00 Offset: 0x713AC00 VA: 0x713AC00 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x713AD3C Offset: 0x713AD3C VA: 0x713AD3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x713AD44 Offset: 0x713AD44 VA: 0x713AD44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x713AD84 Offset: 0x713AD84 VA: 0x713AD84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
