// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class PoolManager // TypeDefIndex: 39238
{

	// Fields
	private static Dictionary<ResourceID, SpawnPool> m_ResPool; // 0x0
	private static Dictionary<ResourceID, SpawnPool> m_IteratingResPool; // 0x8
	private static GameObject m_Parent; // 0x10
	private static FTimer m_FrameTimer; // 0x18
	private static bool m_EnablePoolManagerTiled; // 0x20
	public const uint InvalidTicket = 0;
	private static bool m_Iterating; // 0x21
	private static int m_IdleDestroyFrame; // 0x24
	private static int m_IdleDestroyed; // 0x28
	private static readonly List<SpawnPool> m_IdlePolicyPools; // 0x30

	// Properties
	public static bool Iterating { get; }

	// Methods

	// RVA: 0x729862C Offset: 0x729862C VA: 0x729862C
	public static void SetCallBackTime(uint milliSeconds) { }

	// RVA: 0x7298730 Offset: 0x7298730 VA: 0x7298730
	public static void SetEnbalePoolManagerTiled(bool enablePoolManagerTiled) { }

	// RVA: 0x72987BC Offset: 0x72987BC VA: 0x72987BC
	public static void InitRes(ResourceID resID, int num, uint maxSize = 0, uint recyleSize = 0, bool isPreload = false, ResourceManager.LoadPriority loadPriority = 0) { }

	// RVA: 0x7298C40 Offset: 0x7298C40 VA: 0x7298C40
	public static void SetResMaxNum(ResourceID resID, uint maxSize) { }

	// RVA: 0x7298D1C Offset: 0x7298D1C VA: 0x7298D1C
	public static bool ContainsRes(ResourceID resID) { }

	// RVA: 0x7298DF4 Offset: 0x7298DF4 VA: 0x7298DF4
	public static Object GetRes(ResourceID resID, Transform parentTrans) { }

	// RVA: 0x72992B0 Offset: 0x72992B0 VA: 0x72992B0
	public static Object GetRes(ResourceID resID, Transform parentTrans, bool enableHighResFallback) { }

	// RVA: 0x7298E60 Offset: 0x7298E60 VA: 0x7298E60
	private static Object GetResInternal(ResourceID resID, Transform parentTrans, bool enableHighResFallback) { }

	// RVA: 0x7299328 Offset: 0x7299328 VA: 0x7299328
	public static uint GetRes(ResourceID resID, Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority = 1) { }

	// RVA: 0x729980C Offset: 0x729980C VA: 0x729980C
	public static uint GetRes(ResourceID resID, Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority, bool enableHighResFallback) { }

	// RVA: 0x729989C Offset: 0x729989C VA: 0x729989C
	public static uint GetResAsyncInstantiate(ResourceID resID, Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority = 1) { }

	// RVA: 0x7299DB8 Offset: 0x7299DB8 VA: 0x7299DB8
	public static uint GetResAsyncInstantiate(ResourceID resID, Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority, bool enableHighResFallback, PoolCreationScheduler creationScheduler, Func<bool> requestValidity, Func<float> creationDeadline) { }

	// RVA: 0x72993AC Offset: 0x72993AC VA: 0x72993AC
	private static uint GetResInternal(ResourceID resID, Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority, bool enableHighResFallback) { }

	// RVA: 0x7299938 Offset: 0x7299938 VA: 0x7299938
	private static uint GetResAsyncInstantiateInternal(ResourceID resID, Action<uint, bool, Object> callback, Transform parentTrans, ResourceManager.LoadPriority loadPriority, bool enableHighResFallback, PoolCreationScheduler creationScheduler, Func<bool> requestValidity, Func<float> creationDeadline) { }

	// RVA: 0x7299E68 Offset: 0x7299E68 VA: 0x7299E68
	public static bool get_Iterating() { }

	// RVA: 0x7299EE4 Offset: 0x7299EE4 VA: 0x7299EE4
	public static void UpdateCachedAsyncRequests() { }

	// RVA: 0x729A77C Offset: 0x729A77C VA: 0x729A77C
	public static void CancelGetResAsync(ResourceID resID, uint ticket) { }

	// RVA: 0x729A854 Offset: 0x729A854 VA: 0x729A854
	public static void CancelAllResAsyncByResID(ResourceID resID) { }

	// RVA: 0x729A924 Offset: 0x729A924 VA: 0x729A924
	public static bool RecyleRes(ResourceID resID, Object obj, bool worldPositionStays = true) { }

	// RVA: 0x729AAC8 Offset: 0x729AAC8 VA: 0x729AAC8
	public static bool RemoveActiveResAndDestroy(ResourceID resID, Object obj) { }

	// RVA: 0x729AC78 Offset: 0x729AC78 VA: 0x729AC78
	public static void SetIdleRetention(ResourceID resID, float seconds, int keep, int maxDestroyPerFrame = 260013824) { }

	// RVA: 0x729AF34 Offset: 0x729AF34 VA: 0x729AF34
	public static void SetIdleCapacity(ResourceID resID, uint capacity, int maxDestroyPerFrame = 259981312) { }

	// RVA: 0x729A634 Offset: 0x729A634 VA: 0x729A634
	private static int IdleDestroyBudget(int maxDestroyPerFrame) { }

	// RVA: 0x729B264 Offset: 0x729B264 VA: 0x729B264
	public static int TrimIdle(ResourceID resID, int keep, int maxDestroy = -251658241) { }

	// RVA: 0x729B3C4 Offset: 0x729B3C4 VA: 0x729B3C4
	public static bool CleanPool(ResourceID resID) { }

	// RVA: 0x729B49C Offset: 0x729B49C VA: 0x729B49C
	public static void CancelAllAsyncLoading() { }

	// RVA: 0x729B71C Offset: 0x729B71C VA: 0x729B71C
	public static void ClearPool() { }

	// RVA: 0x729B8B4 Offset: 0x729B8B4 VA: 0x729B8B4
	public static void ClearAll() { }

	// RVA: 0x729BE24 Offset: 0x729BE24 VA: 0x729BE24
	private static void .cctor() { }
}
