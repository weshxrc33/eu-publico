// Dll : Assembly-CSharp.dll
// Namespace: 
public class BackgroundCacher // TypeDefIndex: 46
{

	// Fields
	public const int GlobalOwnerId = 268435455;
	private const int DefaultMaxSimuCachingCount = 4;
	private const int CacherPoolSize = 32;
	private List<CacherNode> m_CacherPool; // 0x10
	private int m_MaxSimuCachingCount; // 0x18
	private Dictionary<ResourceID, CacherNode> m_Caching; // 0x20
	private Dictionary<ResourceID, CacherNode> m_Pending; // 0x28
	private bool m_Paused; // 0x30
	private List<ResourceID> m_temp; // 0x38

	// Methods

	// RVA: 0x153F310 Offset: 0x153F310 VA: 0x153F310
	public void .ctor(int cap = 4) { }

	// RVA: 0x153F61C Offset: 0x153F61C VA: 0x153F61C
	public void DoCache(ICollection<ResourceID> resIds, int insId, ResourceManager.LoadPriority priority = 1, bool preload = false, int instCount = -1) { }

	// RVA: 0x153F9C4 Offset: 0x153F9C4 VA: 0x153F9C4
	public void DoCache(ResourceID rid, int insId, ResourceManager.LoadPriority priority = 1, bool preload = false, int instCount = -1) { }

	// RVA: 0x153FC90 Offset: 0x153FC90 VA: 0x153FC90
	public void UnCache(ICollection<ResourceID> resIds, int insId) { }

	// RVA: 0x1540018 Offset: 0x1540018 VA: 0x1540018
	public void UnCache(ResourceID rid, int insId) { }

	// RVA: 0x1540228 Offset: 0x1540228 VA: 0x1540228
	public void Tick() { }

	// RVA: 0x15406B0 Offset: 0x15406B0 VA: 0x15406B0
	private void StartNextWithPriority(ResourceManager.LoadPriority loadPriority) { }

	// RVA: 0x1540C74 Offset: 0x1540C74 VA: 0x1540C74
	private void OnResCached(uint ticket, bool ret, Object go) { }

	// RVA: 0x1540FB0 Offset: 0x1540FB0 VA: 0x1540FB0
	public void OnDestroy() { }

	// RVA: 0x153FBB8 Offset: 0x153FBB8 VA: 0x153FBB8
	private CacherNode PoolGetNode() { }

	// RVA: 0x153F4CC Offset: 0x153F4CC VA: 0x153F4CC
	private void PoolReturnNode(CacherNode node) { }
}
