// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class SpawnPool // TypeDefIndex: 39237
{

	// Fields
	private Queue<Object> m_FreeList; // 0x10
	private GameObject m_Parent; // 0x18
	private ResourceID m_resID; // 0x20
	private Vector3 m_ResourceOrgScale; // 0x24
	private List<Object> m_ActiveList; // 0x30
	private uint m_LimitMaxPoolSize; // 0x38
	private uint m_LimitRecyleSize; // 0x3C
	private bool m_HasIdleCapacity; // 0x40
	private uint m_IdleCapacity; // 0x44
	[CompilerGenerated]
	private int <IdleDestroyLimit>k__BackingField; // 0x48
	private bool m_RestartEffect; // 0x4C
	private Action<uint, bool, Object> m_CachedHandleNewObject; // 0x50
	private Action<uint, bool, Object> m_CachedHandleAsyncInstantiateResourceLoaded; // 0x58
	private float m_IdleSeconds; // 0x60
	private int m_IdleKeep; // 0x64
	private float m_LastUse; // 0x68
	private int m_PhysicalInstantiations; // 0x6C
	private bool m_WasIdleBusy; // 0x70
	private Dictionary<int, Object> m_IdleLeases; // 0x78
	private List<int> m_ExpiredIdleLeases; // 0x80
	public const uint InvalidTicket = 0;
	private static uint ticketGen; // 0x0
	public static bool OptAsyncGc; // 0x4
	private Dictionary<uint, SpawnPool.AsyncRequest> mAsyncPreloadRequestDict; // 0x88
	private List<SpawnPool.AsyncRequest> mAsyncPreloadRequestDictToRemove; // 0x90
	private Dictionary<uint, SpawnPool.AsyncRequest> mAsyncRequestDict; // 0x98
	private Dictionary<uint, SpawnPool.AsyncRequest> mAsyncRequestDictCached; // 0xA0
	private Dictionary<uint, SpawnPool.AsyncRequest> mAsyncRequestDictCachedToRemove; // 0xA8
	private Dictionary<uint, SpawnPool.AsyncRequest> mAsyncInstantiateRequestDict; // 0xB0
	private List<uint> mAsyncInstantiateLoadedTickets; // 0xB8
	private uint mCurAsyncResLoadTicket; // 0xC0
	private uint mCurAsyncInstantiateResLoadTicket; // 0xC4
	private ResourceManager.LoadPriority mLoadPriority; // 0xC8
	private ResourceManager.LoadPriority mAsyncInstantiateLoadPriority; // 0xCC
	private static readonly List<SpawnPool.AsyncRequest> s_AsyncRequestPool; // 0x8
	private static readonly List<Dictionary<uint, SpawnPool.AsyncRequest>> s_AsyncDicPool; // 0x10
	internal static int s_PendingAsyncRequestCount; // 0x18

	// Properties
	public uint IdleCapacity { get; }
	public int IdleDestroyLimit { get; set; }
	public static uint NewTicket { get; }

	// Methods

	// RVA: 0x72912E4 Offset: 0x72912E4 VA: 0x72912E4
	public uint get_IdleCapacity() { }

	[CompilerGenerated]
	// RVA: 0x7291300 Offset: 0x7291300 VA: 0x7291300
	public int get_IdleDestroyLimit() { }

	[CompilerGenerated]
	// RVA: 0x7291308 Offset: 0x7291308 VA: 0x7291308
	private void set_IdleDestroyLimit(int value) { }

	// RVA: 0x7291310 Offset: 0x7291310 VA: 0x7291310
	public void SetIdleCapacity(uint capacity, int destroyLimit) { }

	// RVA: 0x7291320 Offset: 0x7291320 VA: 0x7291320
	public int TrimIdle(int keep, int maxDestroy) { }

	// RVA: 0x729140C Offset: 0x729140C VA: 0x729140C
	public void SetIdleRetention(float seconds, int keep) { }

	// RVA: 0x7291524 Offset: 0x7291524 VA: 0x7291524
	public int UpdateIdleRetention(int maxDestroy) { }

	// RVA: 0x7291AB4 Offset: 0x7291AB4 VA: 0x7291AB4
	public void .ctor(GameObject parent, ResourceID id) { }

	// RVA: 0x7291DF4 Offset: 0x7291DF4 VA: 0x7291DF4
	public void InitPool(int num, uint maxSize = 0, uint recyleSize = 0) { }

	// RVA: 0x7292534 Offset: 0x7292534 VA: 0x7292534
	public Object GetRes(Transform parentTrans, bool enableHighResFallback = false) { }

	// RVA: 0x729292C Offset: 0x729292C VA: 0x729292C
	private void HandleObject(bool isNew, Object obj, Transform parentTrans) { }

	// RVA: 0x7292D2C Offset: 0x7292D2C VA: 0x7292D2C
	public static void ResetTicketGen() { }

	// RVA: 0x7292DB0 Offset: 0x7292DB0 VA: 0x7292DB0
	public static uint get_NewTicket() { }

	// RVA: 0x7292E14 Offset: 0x7292E14 VA: 0x7292E14
	public static void ClearStatics() { }

	// RVA: 0x7292F10 Offset: 0x7292F10 VA: 0x7292F10
	private static void RecycleRequest(SpawnPool.AsyncRequest request) { }

	// RVA: 0x72930A0 Offset: 0x72930A0 VA: 0x72930A0
	private static SpawnPool.AsyncRequest GetAsyncRequest() { }

	// RVA: 0x7293214 Offset: 0x7293214 VA: 0x7293214
	private static Dictionary<uint, SpawnPool.AsyncRequest> GetAsyncDic() { }

	// RVA: 0x72933A0 Offset: 0x72933A0 VA: 0x72933A0
	private static void RecycleAsyncDic(ref Dictionary<uint, SpawnPool.AsyncRequest> dic) { }

	// RVA: 0x72934EC Offset: 0x72934EC VA: 0x72934EC
	public bool InitPoolAsync(int num, uint maxSize = 0, uint recyleSize = 0, bool isPreload = false, ResourceManager.LoadPriority loadPriority = 0) { }

	// RVA: 0x7293858 Offset: 0x7293858 VA: 0x7293858
	public void SetLimitMaxPoolSize(uint maxSize, bool restart = true) { }

	// RVA: 0x7292840 Offset: 0x7292840 VA: 0x7292840
	private bool UseActiveList() { }

	// RVA: 0x7293864 Offset: 0x7293864 VA: 0x7293864
	public uint GetResAsync(Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority = 1, bool enableHighResFallback = false) { }

	// RVA: 0x7293CBC Offset: 0x7293CBC VA: 0x7293CBC
	public uint GetResAsyncInstantiate(Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority = 1, bool enableHighResFallback = false, PoolCreationScheduler creationScheduler, Func<bool> requestValidity, Func<float> creationDeadline) { }

	// RVA: 0x7294184 Offset: 0x7294184 VA: 0x7294184
	private bool HasAsyncInstantiateRequestForResourceTicket(uint resourceTicket) { }

	// RVA: 0x729430C Offset: 0x729430C VA: 0x729430C
	private void HandleAsyncInstantiateResourceLoaded(uint resourceTicket, bool succeeded, Object resObj) { }

	// RVA: 0x7294310 Offset: 0x7294310 VA: 0x7294310
	private void HandleAsyncInstantiateLoadedRequests(uint resourceTicket, bool succeeded, Object resObj) { }

	// RVA: 0x7294C2C Offset: 0x7294C2C VA: 0x7294C2C
	private void StartPhysicalInstantiation(GameObject prefab, Transform parent, uint ticket, Action finished) { }

	// RVA: 0x7294EB8 Offset: 0x7294EB8 VA: 0x7294EB8
	private void OnAsyncInstantiateCompleted(uint ticket, GameObject go) { }

	// RVA: 0x729512C Offset: 0x729512C VA: 0x729512C
	public void UpdateCachedAsyncRequests(FTimer m_FrameTimer) { }

	// RVA: 0x7296710 Offset: 0x7296710 VA: 0x7296710
	public void CancelResAsyncLoading(uint ticket) { }

	// RVA: 0x7296D1C Offset: 0x7296D1C VA: 0x7296D1C
	public void CancelAllResAsyncLoading() { }

	// RVA: 0x7296134 Offset: 0x7296134 VA: 0x7296134
	private void ProcessReq(SpawnPool.AsyncRequest req, FTimer frameTimer) { }

	// RVA: 0x7297604 Offset: 0x7297604 VA: 0x7297604
	private void HandleNewObject(uint ticket, bool succeeded, Object resObj) { }

	// RVA: 0x7296AF8 Offset: 0x7296AF8 VA: 0x7296AF8
	public void RecycleRes(Object obj, bool worldPositionStays = true) { }

	// RVA: 0x7297E38 Offset: 0x7297E38 VA: 0x7297E38
	public void RemoveActiveAndDestroy(Object obj) { }

	// RVA: 0x7292120 Offset: 0x7292120 VA: 0x7292120
	public void HandleResEnqueue(Object obj) { }

	// RVA: 0x7297FF4 Offset: 0x7297FF4 VA: 0x7297FF4
	public void Clear() { }

	// RVA: 0x7298230 Offset: 0x7298230 VA: 0x7298230
	public void Destroy() { }

	// RVA: 0x7298234 Offset: 0x7298234 VA: 0x7298234
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AsyncRequest // TypeDefIndex: 39232
{

	// Fields
	public bool Completed; // 0x10
	public bool Successed; // 0x11
	public Object ResObj; // 0x18
	public uint Ticket; // 0x20
	public Transform Parent; // 0x28
	public int Count; // 0x30
	public bool IsForInit; // 0x34
	public Object CachedObject; // 0x38
	public Action<uint, bool, Object> Callback; // 0x40
	public bool IsInPool; // 0x48
	public uint ResourceLoadTicket; // 0x4C
	public PoolCreationScheduler CreationScheduler; // 0x50
	public Func<bool> RequestValidity; // 0x58
	public int CreationPriority; // 0x60
	public Func<float> CreationDeadline; // 0x68

	// Methods

	// RVA: 0x7293204 Offset: 0x7293204 VA: 0x7293204
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 39233
{

	// Fields
	public SpawnPool <>4__this; // 0x10
	public GameObject prefab; // 0x18

	// Methods

	// RVA: 0x7294C1C Offset: 0x7294C1C VA: 0x7294C1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_1 // TypeDefIndex: 39234
{

	// Fields
	public Transform parent; // 0x10
	public uint ticket; // 0x18
	public SpawnPool.<>c__DisplayClass66_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x7294C24 Offset: 0x7294C24 VA: 0x7294C24
	public void .ctor() { }

	// RVA: 0x7298344 Offset: 0x7298344 VA: 0x7298344
	internal void <HandleAsyncInstantiateLoadedRequests>b__0(Action finished) { }

	// RVA: 0x729837C Offset: 0x729837C VA: 0x729837C
	internal void <HandleAsyncInstantiateLoadedRequests>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_2 // TypeDefIndex: 39235
{

	// Fields
	public Func<bool> valid; // 0x10
	public SpawnPool.<>c__DisplayClass66_1 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x7294EA8 Offset: 0x7294EA8 VA: 0x7294EA8
	public void .ctor() { }

	// RVA: 0x72983A8 Offset: 0x72983A8 VA: 0x72983A8
	internal bool <HandleAsyncInstantiateLoadedRequests>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 39236
{

	// Fields
	public bool completed; // 0x10
	public bool trackIdle; // 0x11
	public SpawnPool <>4__this; // 0x18
	public Action finished; // 0x20
	public uint ticket; // 0x28
	public Action complete; // 0x30

	// Methods

	// RVA: 0x7294EB0 Offset: 0x7294EB0 VA: 0x7294EB0
	public void .ctor() { }

	// RVA: 0x7298480 Offset: 0x7298480 VA: 0x7298480
	internal void <StartPhysicalInstantiation>b__0() { }

	// RVA: 0x7298514 Offset: 0x7298514 VA: 0x7298514
	internal void <StartPhysicalInstantiation>b__1(GameObject go) { }
}
