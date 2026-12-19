// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicCombiner
public class DynamicCombinerMgr : MonoSingleton<DynamicCombinerMgr> // TypeDefIndex: 33726
{

	// Fields
	private static readonly int s_BlockSize; // 0x0
	private static readonly int s_LoadingRange; // 0x4
	private static readonly int s_LoadingRangeY; // 0x8
	internal Allocator Allocator; // 0x20
	private Dictionary<int, List<int>> m_InstanceID2Childs; // 0x28
	private Dictionary<int, MeshFilter> m_InstanceID2MeshFilter; // 0x30
	private Dictionary<int, MeshRenderer> m_InstanceID2MeshRenderer; // 0x38
	private Dictionary<int, MaterialPropertyBlock> m_InstanceID2MaterialPropertyBlock; // 0x40
	private Dictionary<int, KeyValuePair<int, int>> m_InstanceID2BatchFinder; // 0x48
	private Dictionary<int, List<Batch>> m_BatchID2Batches; // 0x50
	private Dictionary<int, List<Batch>> m_BatchID2StaticBatches; // 0x58
	private Dictionary<int, List<GameObject>> m_BatchIDGos; // 0x60
	private HashSet<int> m_StaticInstanceID; // 0x68
	private Dictionary<int, HashSet<int>> m_LODGroupsDic; // 0x70
	private Dictionary<int, LODInfo> m_CurrentLODDic; // 0x78
	private Dictionary<int, Texture> m_TempProperty2Texture; // 0x80
	private Queue<Batch> m_BatchCache; // 0x88
	private Queue<GameObject> m_GoCache; // 0x90
	private List<Task> m_TaskCache; // 0x98
	private List<Batch> m_RunningBatchCache; // 0xA0
	private Dictionary<int, HashSet<int>> m_RequestActionCache; // 0xA8
	private Dictionary<string, IShaderConverter> m_Name2ShaderConverter; // 0xB0
	private Dictionary<ResourceID, Shader> m_ShaderCache; // 0xB8
	private int m_StaticHashCode; // 0xC0
	private int m_RefreshBoundsFrameInternal; // 0xC4
	private bool m_IsStaticCleared; // 0xC8
	private bool m_UseMultiThread; // 0xC9
	private int m_LODRefreshFrameCounter; // 0xCC
	private bool m_IsValid; // 0xD0
	private bool m_IsInited; // 0xD1

	// Methods

	// RVA: 0x5A43618 Offset: 0x5A43618 VA: 0x5A43618
	public void InitData() { }

	// RVA: 0x5A444A8 Offset: 0x5A444A8 VA: 0x5A444A8
	public void Clear(bool needDestroyBatchGO = true) { }

	// RVA: 0x5A44B68 Offset: 0x5A44B68 VA: 0x5A44B68
	public bool GetValid() { }

	// RVA: 0x5A44C4C Offset: 0x5A44C4C VA: 0x5A44C4C Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x5A44CE4 Offset: 0x5A44CE4 VA: 0x5A44CE4
	public bool TryAdd(GameObject go) { }

	// RVA: 0x5A45554 Offset: 0x5A45554 VA: 0x5A45554
	public void ChangeParent(GameObject go) { }

	// RVA: 0x5A458D8 Offset: 0x5A458D8 VA: 0x5A458D8
	public void Remove(GameObject go) { }

	// RVA: 0x5A45FA8 Offset: 0x5A45FA8 VA: 0x5A45FA8
	public void ChangeTransform(GameObject go) { }

	// RVA: 0x5A46264 Offset: 0x5A46264 VA: 0x5A46264
	public MaterialPropertyBlock GetMaterialPropertyBlock(GameObject go) { }

	// RVA: 0x5A463A0 Offset: 0x5A463A0 VA: 0x5A463A0
	public void ChangeMaterial(GameObject go) { }

	// RVA: 0x5A464F4 Offset: 0x5A464F4 VA: 0x5A464F4
	public void ChangeTexture(GameObject go) { }

	// RVA: 0x5A46648 Offset: 0x5A46648 VA: 0x5A46648
	public void ChangeMesh(GameObject go) { }

	// RVA: 0x5A46794 Offset: 0x5A46794 VA: 0x5A46794
	public void CleanAllStatic(float delayTime = 0) { }

	// RVA: 0x5A468F0 Offset: 0x5A468F0 VA: 0x5A468F0
	public int GetDynamicCount() { }

	// RVA: 0x5A46998 Offset: 0x5A46998 VA: 0x5A46998
	public int GetStaticCount() { }

	// RVA: 0x5A46A2C Offset: 0x5A46A2C VA: 0x5A46A2C
	public bool Contains(GameObject go) { }

	// RVA: 0x5A46B8C Offset: 0x5A46B8C VA: 0x5A46B8C
	private void Update() { }

	[IteratorStateMachine]
	// RVA: 0x5A46830 Offset: 0x5A46830 VA: 0x5A46830
	private IEnumerator IECleanAllStatic(float delayTime) { }

	// RVA: 0x5A44E04 Offset: 0x5A44E04 VA: 0x5A44E04
	private bool InternalAdd(int instanceID, GameObject go) { }

	// RVA: 0x5A492B0 Offset: 0x5A492B0 VA: 0x5A492B0
	private void AddLODGroup(int instanceID, GameObject go, LODGroup lodGroup) { }

	// RVA: 0x5A49AD4 Offset: 0x5A49AD4 VA: 0x5A49AD4
	private void RemoveLODGroup(int instanceID) { }

	// RVA: 0x5A47C5C Offset: 0x5A47C5C VA: 0x5A47C5C
	private void UpdateCurrentLOD() { }

	// RVA: 0x5A4A5F4 Offset: 0x5A4A5F4 VA: 0x5A4A5F4
	private void CheckLODChange(int instanceID) { }

	// RVA: 0x5A45644 Offset: 0x5A45644 VA: 0x5A45644
	private void InternalChangeParent(int instanceID, GameObject go) { }

	// RVA: 0x5A459C4 Offset: 0x5A459C4 VA: 0x5A459C4
	private bool InternalRemove(int instanceID) { }

	// RVA: 0x5A480C4 Offset: 0x5A480C4 VA: 0x5A480C4
	private void ChangeTransformRequests(HashSet<int> args) { }

	// RVA: 0x5A48484 Offset: 0x5A48484 VA: 0x5A48484
	private void ChangeMaterialRequests(HashSet<int> args) { }

	// RVA: 0x5A488B8 Offset: 0x5A488B8 VA: 0x5A488B8
	private void ChangeTextureRequests(HashSet<int> args) { }

	// RVA: 0x5A48DC0 Offset: 0x5A48DC0 VA: 0x5A48DC0
	private void ChangeMeshRequests(HashSet<int> args) { }

	// RVA: 0x5A49E7C Offset: 0x5A49E7C VA: 0x5A49E7C
	private void BindBatchToGo(int batchID, Batch batch) { }

	// RVA: 0x5A4AEC4 Offset: 0x5A4AEC4 VA: 0x5A4AEC4
	private void UnBindBatchFromGo(int batchID, int i) { }

	// RVA: 0x5A49C88 Offset: 0x5A49C88 VA: 0x5A49C88
	private Dictionary<int, Texture> GetProperty2Texture(Material sharedMaterial, MaterialPropertyBlock materialPropertyBlock) { }

	// RVA: 0x5A4B494 Offset: 0x5A4B494 VA: 0x5A4B494
	private bool GetIsStatic(GameObject go) { }

	[IDTag(1)]
	// RVA: 0x5A4A81C Offset: 0x5A4A81C VA: 0x5A4A81C
	private int GetBlockID(Vector3 pos) { }

	[IDTag(0)]
	// RVA: 0x5A4AD00 Offset: 0x5A4AD00 VA: 0x5A4AD00
	private int GetBlockID(int x, int y, int z) { }

	// RVA: 0x5A4B17C Offset: 0x5A4B17C VA: 0x5A4B17C
	private int GetBatchID(Material sharedMaterial, MaterialPropertyBlock materialPropertyBlock, Vector3 pos) { }

	// RVA: 0x5A494CC Offset: 0x5A494CC VA: 0x5A494CC
	private bool CanDynamicCombine(int instanceID, GameObject go, out int batchID) { }

	// RVA: 0x5A4B5F8 Offset: 0x5A4B5F8 VA: 0x5A4B5F8
	private bool CheckMeshFilter(MeshFilter meshFilter) { }

	// RVA: 0x5A4B7D8 Offset: 0x5A4B7D8 VA: 0x5A4B7D8
	private bool CheckRenderer(Renderer renderer) { }

	// RVA: 0x5A3C5BC Offset: 0x5A3C5BC VA: 0x5A3C5BC
	internal Shader GetShader(ResourceID resID) { }

	// RVA: 0x5A4AD84 Offset: 0x5A4AD84 VA: 0x5A4AD84
	public int GetVisibleLOD(LODGroup lodGroup, LOD[] lods, Camera camera) { }

	// RVA: 0x5A4BA94 Offset: 0x5A4BA94 VA: 0x5A4BA94
	private float GetRelativeHeight(LODGroup lodGroup, Camera camera) { }

	// RVA: 0x5A4BD88 Offset: 0x5A4BD88 VA: 0x5A4BD88
	public float DistanceToRelativeHeight(Camera camera, float distance, float size) { }

	// RVA: 0x5A4BC8C Offset: 0x5A4BC8C VA: 0x5A4BC8C
	public float GetWorldSpaceSize(LODGroup lodGroup) { }

	// RVA: 0x5A4BE80 Offset: 0x5A4BE80 VA: 0x5A4BE80
	private float GetWorldSpaceScale(Transform t) { }

	// RVA: 0x5A4BC1C Offset: 0x5A4BC1C VA: 0x5A4BC1C
	public int GetMaxLOD(LODGroup lodGroup) { }

	// RVA: 0x5A4BF08 Offset: 0x5A4BF08 VA: 0x5A4BF08
	public void .ctor() { }

	// RVA: 0x5A4BF60 Offset: 0x5A4BF60 VA: 0x5A4BF60
	private static void .cctor() { }

	// RVA: 0x5A4BFBC Offset: 0x5A4BFBC VA: 0x5A4BFBC
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RequestActionType // TypeDefIndex: 33724
{

	// Fields
	public int value__; // 0x0
	public const DynamicCombinerMgr.RequestActionType ChangeTransfrom = 0;
	public const DynamicCombinerMgr.RequestActionType ChangeMaterial = 1;
	public const DynamicCombinerMgr.RequestActionType ChangeTexture = 2;
	public const DynamicCombinerMgr.RequestActionType ChangeMesh = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IECleanAllStatic>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33725
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public DynamicCombinerMgr <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5A49284 Offset: 0x5A49284 VA: 0x5A49284
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x5A4BFC0 Offset: 0x5A4BFC0 VA: 0x5A4BFC0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5A4BFC4 Offset: 0x5A4BFC4 VA: 0x5A4BFC4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5A4C9B0 Offset: 0x5A4C9B0 VA: 0x5A4C9B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5A4C9B8 Offset: 0x5A4C9B8 VA: 0x5A4C9B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5A4C9F8 Offset: 0x5A4C9F8 VA: 0x5A4C9F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
