// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayAssetCache // TypeDefIndex: 1177
{

	// Fields
	internal Dictionary<int, SlotDataAsset> m_SlotCache; // 0x10
	internal Dictionary<int, OverlayDataAsset> m_OverlayCache; // 0x18
	protected Action<uint, Object, AsyncLoadReq> m_CallbackOnAssetLoaded; // 0x20
	protected Dictionary<uint, AsyncLoadReq> m_LoadingReqs; // 0x28
	protected AsyncLoadReqPool m_ReqPool; // 0x30

	// Properties
	public int CachedSlotCount { get; }
	public int CachedOverlayCount { get; }

	// Methods

	// RVA: 0x1BC4C3C Offset: 0x1BC4C3C VA: 0x1BC4C3C
	public int get_CachedSlotCount() { }

	// RVA: 0x1BC4C9C Offset: 0x1BC4C9C VA: 0x1BC4C9C
	public int get_CachedOverlayCount() { }

	// RVA: 0x1BC4CFC Offset: 0x1BC4CFC VA: 0x1BC4CFC Slot: 4
	protected virtual void Init() { }

	// RVA: 0x1BC4D94 Offset: 0x1BC4D94 VA: 0x1BC4D94
	public void InitCaches() { }

	// RVA: 0x1BC4EFC Offset: 0x1BC4EFC VA: 0x1BC4EFC Slot: 5
	public virtual void Clear() { }

	// RVA: 0x1BC5098 Offset: 0x1BC5098 VA: 0x1BC5098
	protected void ClearCaches() { }

	// RVA: 0x1BC4E68 Offset: 0x1BC4E68 VA: 0x1BC4E68
	protected void InitAsyncAndLogSamples() { }

	// RVA: 0x1BC5004 Offset: 0x1BC5004 VA: 0x1BC5004
	protected void ClearAsyncAndLogSamples() { }

	// RVA: 0x1BC5528 Offset: 0x1BC5528 VA: 0x1BC5528
	public SlotDataAsset GetSlotDataAsset(string name, bool cache) { }

	// RVA: 0x1BC55CC Offset: 0x1BC55CC VA: 0x1BC55CC
	public SlotDataAsset GetSlotDataAsset(int hash, bool cache) { }

	// RVA: 0x1BC5670 Offset: 0x1BC5670 VA: 0x1BC5670
	public OverlayDataAsset GetOverlayDataAsset(string name, bool cache) { }

	// RVA: 0x1BC5714 Offset: 0x1BC5714 VA: 0x1BC5714
	public OverlayDataAsset GetOverlayDataAsset(int hash, bool cache) { }

	// RVA: -1 Offset: -1 Slot: 6
	protected virtual T GetAsset<T>(string name, bool isSlot, Dictionary<int, T> dic, bool preload = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79ABE34 Offset: 0x79ABE34 VA: 0x79ABE34
	|-SlotOverlayAssetCache.GetAsset<object>
	*/

	// RVA: -1 Offset: -1 Slot: 7
	protected virtual T GetAsset<T>(int nameHash, bool isSlot, Dictionary<int, T> dic, bool preload = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79ABB5C Offset: 0x79ABB5C VA: 0x79ABB5C
	|-SlotOverlayAssetCache.GetAsset<object>
	*/

	// RVA: -1 Offset: -1
	protected T GetAssetImp<T>(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AC130 Offset: 0x79AC130 VA: 0x79AC130
	|-SlotOverlayAssetCache.GetAssetImp<object>
	*/

	// RVA: -1 Offset: -1
	protected T GetAssetImp<T>(int nameHash, bool preload) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AC1D8 Offset: 0x79AC1D8 VA: 0x79AC1D8
	|-SlotOverlayAssetCache.GetAssetImp<object>
	*/

	// RVA: 0x1BC57B8 Offset: 0x1BC57B8 VA: 0x1BC57B8
	private UmaRecipeSimple GetRecipeForPreload(int recipe) { }

	// RVA: 0x1BC5924 Offset: 0x1BC5924 VA: 0x1BC5924
	public void PreloadRecipe(int recipe) { }

	// RVA: 0x1BC5BD4 Offset: 0x1BC5BD4 VA: 0x1BC5BD4
	public void PreloadRecipe(int recipe, out bool anyThingLoadedInCall) { }

	// RVA: 0x1BC59E0 Offset: 0x1BC59E0 VA: 0x1BC59E0
	public void PreloadRecipe(UmaRecipeSimple recipe) { }

	// RVA: 0x1BC6118 Offset: 0x1BC6118 VA: 0x1BC6118
	public bool PreloadAsset(string name, bool isSlot, bool cache) { }

	// RVA: 0x1BC5F7C Offset: 0x1BC5F7C VA: 0x1BC5F7C
	public bool PreloadAsset(int hash, bool isSlot, bool cache) { }

	// RVA: 0x1BC6274 Offset: 0x1BC6274 VA: 0x1BC6274
	public bool IsSlotContainsOverlay(string slotName, string overlayName, bool cache) { }

	// RVA: 0x1BC63F0 Offset: 0x1BC63F0 VA: 0x1BC63F0
	public bool IsSlotContainsOverlay(int slotHash, int overlayHash, bool cache) { }

	// RVA: 0x1BC6570 Offset: 0x1BC6570 VA: 0x1BC6570
	public void PreloadRecipeAsync(int recipe, HashSet<int> preloaded) { }

	// RVA: -1 Offset: -1 Slot: 8
	protected virtual void SaveToCacheChecked<T>(int nameHash, bool isSlot, Dictionary<int, T> dic, T asset, bool alreadyInCache = false, bool preload = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AC2E0 Offset: 0x79AC2E0 VA: 0x79AC2E0
	|-SlotOverlayAssetCache.SaveToCacheChecked<object>
	*/

	// RVA: 0x1BC6CC8 Offset: 0x1BC6CC8 VA: 0x1BC6CC8
	public bool IsAssetCached(int hash, bool isSlot) { }

	// RVA: 0x1BC6D64 Offset: 0x1BC6D64 VA: 0x1BC6D64
	public Object GetAssetFromCache(int hash, bool isSlot) { }

	// RVA: 0x1BC6E18 Offset: 0x1BC6E18 VA: 0x1BC6E18
	public bool RemoveSlotDataAsset(int hash) { }

	// RVA: 0x1BC6E7C Offset: 0x1BC6E7C VA: 0x1BC6E7C
	public bool RemoveOverlayDataAsset(int hash) { }

	// RVA: 0x1BC511C Offset: 0x1BC511C VA: 0x1BC511C
	protected void InitAsyncLoading() { }

	// RVA: 0x1BC6EE0 Offset: 0x1BC6EE0 VA: 0x1BC6EE0
	public uint GetAssetAsync(string name, Action<Object, uint> callback, bool isSlot, bool cache) { }

	// RVA: 0x1BC6B48 Offset: 0x1BC6B48 VA: 0x1BC6B48
	public uint GetAssetAsync(int hash, Action<Object, uint> callback, bool isSlot, bool cache) { }

	// RVA: 0x1BC6F30 Offset: 0x1BC6F30 VA: 0x1BC6F30
	public uint GetAssetAsync(int hash, Action<Object, uint, int> callback, int param, bool isSlot, bool cache) { }

	// RVA: 0x1BC7074 Offset: 0x1BC7074 VA: 0x1BC7074 Slot: 9
	protected virtual uint GetAssetAsync(AsyncLoadReq req) { }

	// RVA: 0x1BC71AC Offset: 0x1BC71AC VA: 0x1BC71AC
	protected uint GetAssetAsyncImp(AsyncLoadReq req) { }

	// RVA: 0x1BC74D8 Offset: 0x1BC74D8 VA: 0x1BC74D8
	internal void OnAssetLoaded(uint ticket, Object asset, AsyncLoadReq req) { }

	// RVA: 0x1BC787C Offset: 0x1BC787C VA: 0x1BC787C
	protected void SaveToCacheChecked(AsyncLoadReq req, Object asset, bool alreadyInCache) { }

	// RVA: 0x1BC7B1C Offset: 0x1BC7B1C VA: 0x1BC7B1C
	public void CancelAsyncLoad(uint ticket) { }

	// RVA: 0x1BC5208 Offset: 0x1BC5208 VA: 0x1BC5208
	public void CancelAllAsyncLoad() { }

	// RVA: 0x1BC7F58 Offset: 0x1BC7F58 VA: 0x1BC7F58 Slot: 3
	public override string ToString() { }

	// RVA: 0x1BC8094 Offset: 0x1BC8094 VA: 0x1BC8094 Slot: 10
	protected virtual void Log(string s) { }

	// RVA: 0x1BC8218 Offset: 0x1BC8218 VA: 0x1BC8218 Slot: 11
	protected virtual void LogError(string s) { }

	// RVA: 0x1BC839C Offset: 0x1BC839C VA: 0x1BC839C
	public void .ctor() { }
}
