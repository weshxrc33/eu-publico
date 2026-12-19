// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResourceRefCache // TypeDefIndex: 39272
{

	// Fields
	public bool ClearOnQualityChange; // 0x10
	private GIEBCJDKJJF m_CurrentQuality; // 0x14
	private Dictionary<ResourceID, Object> m_LoadedResources; // 0x18
	private Dictionary<string, List<ResourceID>> m_LoadedABPathToUrls; // 0x20
	private HashSet<uint> m_AsyncLoadTickets; // 0x28

	// Properties
	public int LoadedResourcesCount { get; }

	// Methods

	// RVA: 0x72A1750 Offset: 0x72A1750 VA: 0x72A1750
	public int get_LoadedResourcesCount() { }

	// RVA: 0x72A17A4 Offset: 0x72A17A4 VA: 0x72A17A4
	public bool IsLoaded(ResourceID id) { }

	// RVA: 0x72A1808 Offset: 0x72A1808 VA: 0x72A1808
	public List<ResourceID> GetLoadedResourceIDs() { }

	// RVA: 0x72A1878 Offset: 0x72A1878 VA: 0x72A1878
	public Object GetResource(ResourceID id, bool notUsingABForcefully = false, Type type, bool record_ab_name = false) { }

	// RVA: 0x72A1CAC Offset: 0x72A1CAC VA: 0x72A1CAC
	public uint GetResourceAsync(uint ticket, ResourceID id, bool notUsingABForcefully = false, Type type, bool record_ab_name = false, Action<uint, bool, Object> callback, ResourceManager.LoadPriority loadPriority = 1) { }

	// RVA: 0x72A1F8C Offset: 0x72A1F8C VA: 0x72A1F8C
	public void ClearResourcesByABPath(string ab_path, ResourceRefCache.ResourceClearCallback clear_callBack) { }

	// RVA: 0x72A2128 Offset: 0x72A2128 VA: 0x72A2128
	public void ClearResource(ResourceID id, ResourceRefCache.ResourceClearCallback clear_callBack) { }

	// RVA: 0x72A2248 Offset: 0x72A2248 VA: 0x72A2248
	public void Clear(ResourceRefCache.ResourceClearCallback clear_callBack) { }

	// RVA: 0x72A2464 Offset: 0x72A2464 VA: 0x72A2464
	public void OnClearResource(ResourceID id) { }

	// RVA: 0x72A1C34 Offset: 0x72A1C34 VA: 0x72A1C34
	public void Clear() { }

	// RVA: 0x72A24C8 Offset: 0x72A24C8 VA: 0x72A24C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ResourceClearCallback : MulticastDelegate // TypeDefIndex: 39270
{

	// Methods

	// RVA: 0x72A2690 Offset: 0x72A2690 VA: 0x72A2690
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72A2734 Offset: 0x72A2734 VA: 0x72A2734 Slot: 13
	public virtual void Invoke(ResourceID res_id, Object obj);

	// RVA: 0x72A274C Offset: 0x72A274C VA: 0x72A274C Slot: 14
	public virtual IAsyncResult BeginInvoke(ResourceID res_id, Object obj, AsyncCallback callback, object object);

	// RVA: 0x72A280C Offset: 0x72A280C VA: 0x72A280C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 39271
{

	// Fields
	public ResourceRefCache <>4__this; // 0x10
	public Action<uint, bool, Object> callback; // 0x18
	public ResourceID id; // 0x20
	public bool record_ab_name; // 0x24

	// Methods

	// RVA: 0x72A1F84 Offset: 0x72A1F84 VA: 0x72A1F84
	public void .ctor() { }

	// RVA: 0x72A2818 Offset: 0x72A2818 VA: 0x72A2818
	internal void <GetResourceAsync>b__0(uint tk, bool succeeded, Object res) { }
}
