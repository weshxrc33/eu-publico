// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCReusableEntityPoolManger : IDisposable // TypeDefIndex: 38549
{

	// Fields
	private OCFCHPGPLOO m_Bridge; // 0x10
	private UGCGameObjectManager m_GameObjectManager; // 0x18
	private Transform m_InactiveRoot; // 0x20
	private int m_DefaultCapacity; // 0x28
	private readonly Dictionary<string, UGCReusableEntityPoolContext> m_PrefabPools; // 0x30
	private readonly Dictionary<string, UGCReusableEntityPoolContext> m_AudioPools; // 0x38
	private readonly Dictionary<string, UGCReusableEntityPoolContext> m_BorrowedEntityContexts; // 0x40
	private readonly Dictionary<string, UGCReusableEntityPoolContext> m_ResourceReferenceContexts; // 0x48
	private readonly Dictionary<string, UGCReusableEntityPoolManger.PendingEntityCreation> m_PendingEntityCreations; // 0x50
	private bool m_Disposed; // 0x58

	// Methods

	// RVA: 0x7075070 Offset: 0x7075070 VA: 0x7075070
	private Dictionary<string, UGCReusableEntityPoolContext> GetPools(EUGCReusableEntityResourceKind resourceKind) { }

	// RVA: 0x70750FC Offset: 0x70750FC VA: 0x70750FC
	private UGCReusableEntityPoolContext FindContext(UGCReusableEntityPoolKey key) { }

	// RVA: 0x7075248 Offset: 0x7075248 VA: 0x7075248
	private bool IsContextAlive(UGCReusableEntityPoolContext context) { }

	// RVA: 0x70753B0 Offset: 0x70753B0 VA: 0x70753B0
	public UGCReusableEntityPoolManger Create(OCFCHPGPLOO bridge, int defaultCapacity = 4) { }

	// RVA: 0x7075594 Offset: 0x7075594 VA: 0x7075594
	public void Destroy() { }

	[IDTag(1)]
	// RVA: 0x7075954 Offset: 0x7075954 VA: 0x7075954
	public bool AcquireAsync(UGCReusableEntityPoolKey key, Action<string, GameObject> callback, int capacity = 0) { }

	[IDTag(0)]
	// RVA: 0x7075A00 Offset: 0x7075A00 VA: 0x7075A00
	public bool AcquireAsync(UGCReusableEntityPoolKey key, Func<UGCLogicEntity, GameObject, bool> prepare, Action<string, GameObject> callback, int capacity = 0) { }

	// RVA: 0x70761F0 Offset: 0x70761F0 VA: 0x70761F0
	public bool SetResourceReference(string referenceID, UGCReusableEntityPoolKey key, int capacity = 0) { }

	// RVA: 0x70764C4 Offset: 0x70764C4 VA: 0x70764C4
	public bool ClearResourceReference(string referenceID) { }

	// RVA: 0x7076600 Offset: 0x7076600 VA: 0x7076600
	public bool Release(UGCReusableEntityPoolKey key, string entityID) { }

	// RVA: 0x7076AF8 Offset: 0x7076AF8 VA: 0x7076AF8
	private void ParkInstance(string entityID, GameObject instance) { }

	// RVA: 0x7076FE0 Offset: 0x7076FE0 VA: 0x7076FE0
	private void ClearContext(UGCReusableEntityPoolContext context, bool removeBorrowedEntities = true) { }

	// RVA: 0x70755F4 Offset: 0x70755F4 VA: 0x70755F4 Slot: 4
	public void Dispose() { }

	// RVA: 0x7075B74 Offset: 0x7075B74 VA: 0x7075B74
	private UGCReusableEntityPoolContext GetOrCreateContext(UGCReusableEntityPoolKey key, int capacity) { }

	// RVA: 0x7075D54 Offset: 0x7075D54 VA: 0x7075D54
	private void DispatchReadyEntities(UGCReusableEntityPoolContext context) { }

	// RVA: 0x7077BA4 Offset: 0x7077BA4 VA: 0x7077BA4
	private void DispatchQueuedAcquisitions(UGCReusableEntityPoolContext context) { }

	// RVA: 0x7075E48 Offset: 0x7075E48 VA: 0x7075E48
	private void StartPendingCreates(UGCReusableEntityPoolContext context) { }

	// RVA: 0x7078AA8 Offset: 0x7078AA8 VA: 0x7078AA8
	private void OnEntityGameObjectCreated(string entityID, GameObject gameObject) { }

	// RVA: 0x70776D4 Offset: 0x70776D4 VA: 0x70776D4
	private void CancelPendingCreations(UGCReusableEntityPoolContext context) { }

	// RVA: 0x70787D8 Offset: 0x70787D8 VA: 0x70787D8
	private void FailNextCallback(UGCReusableEntityPoolContext context) { }

	// RVA: 0x70763B4 Offset: 0x70763B4 VA: 0x70763B4
	private void DecreaseResourceReference(UGCReusableEntityPoolContext context) { }

	// RVA: 0x7078CF8 Offset: 0x7078CF8 VA: 0x7078CF8
	private static int GetTotalEntityCount(UGCReusableEntityPoolContext context) { }

	// RVA: 0x7078D84 Offset: 0x7078D84 VA: 0x7078D84
	private static void AddEntity(UGCReusableEntityPoolContext context, string entityID) { }

	// RVA: 0x7078384 Offset: 0x7078384 VA: 0x7078384
	private static bool TryGetNextEntity(UGCReusableEntityPoolContext context, out string entityID, out bool reuseBorrowedEntity) { }

	// RVA: 0x7076D9C Offset: 0x7076D9C VA: 0x7076D9C
	private void RemoveEntity(string entityID) { }

	// RVA: 0x7078590 Offset: 0x7078590 VA: 0x7078590
	private string CreateEntityID(UGCReusableEntityPoolContext context) { }

	// RVA: 0x7078904 Offset: 0x7078904 VA: 0x7078904
	private bool InstantiateEntity(UGCReusableEntityPoolContext context, string entityID) { }

	// RVA: 0x7077ACC Offset: 0x7077ACC VA: 0x7077ACC
	private static void InvokeCallback(Action<string, GameObject> callback, string entityID, GameObject gameObject) { }

	// RVA: 0x7078F1C Offset: 0x7078F1C VA: 0x7078F1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class PendingEntityCreation // TypeDefIndex: 38547
{

	// Fields
	public UGCReusableEntityPoolContext Context; // 0x10
	public Action<GameObject> GameObjectCreatedHandler; // 0x18

	// Methods

	// RVA: 0x70788FC Offset: 0x70788FC VA: 0x70788FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 38548
{

	// Fields
	public string capturedEntityID; // 0x10
	public UGCReusableEntityPoolManger <>4__this; // 0x18

	// Methods

	// RVA: 0x7078588 Offset: 0x7078588 VA: 0x7078588
	public void .ctor() { }

	// RVA: 0x7079068 Offset: 0x7079068 VA: 0x7079068
	internal void <StartPendingCreates>b__0(GameObject gameObject) { }
}
