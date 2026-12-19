// Dll : Assembly-CSharp.dll
// Namespace: 
public class UMAContextSimple : UMAContext // TypeDefIndex: 656
{

	// Fields
	public bool CacheSlotOverlay; // 0x40
	protected SlotOverlayAssetCache m_Cache; // 0x48
	private bool m_AsyncLoadAllCancled; // 0x50

	// Properties
	public SlotOverlayAssetCache Cache { get; }

	// Methods

	// RVA: 0x62B1DA4 Offset: 0x62B1DA4 VA: 0x62B1DA4
	public SlotOverlayAssetCache get_Cache() { }

	// RVA: 0x62B1DAC Offset: 0x62B1DAC VA: 0x62B1DAC Slot: 11
	protected virtual void Awake() { }

	// RVA: 0x62B1EE8 Offset: 0x62B1EE8 VA: 0x62B1EE8 Slot: 4
	public override void Start() { }

	// RVA: 0x62B2050 Offset: 0x62B2050 VA: 0x62B2050 Slot: 5
	public override void OnDestroy() { }

	// RVA: 0x62B1DB0 Offset: 0x62B1DB0 VA: 0x62B1DB0
	private void InitCacheAndManagers() { }

	// RVA: 0x62B2274 Offset: 0x62B2274 VA: 0x62B2274
	public static void ClearForRestart() { }

	// RVA: 0x62B230C Offset: 0x62B230C VA: 0x62B230C Slot: 12
	public virtual void SetCacheSlotOverlay(bool cache) { }

	// RVA: 0x62B2314 Offset: 0x62B2314 VA: 0x62B2314
	public SlotDataAsset GetSlotDataAsset(string name) { }

	// RVA: 0x62B2338 Offset: 0x62B2338 VA: 0x62B2338
	public SlotDataAsset GetSlotDataAsset(int hash) { }

	// RVA: 0x62B235C Offset: 0x62B235C VA: 0x62B235C
	public OverlayDataAsset GetOverlayDataAsset(string name) { }

	// RVA: 0x62B2380 Offset: 0x62B2380 VA: 0x62B2380
	public OverlayDataAsset GetOverlayDataAsset(int hash) { }

	// RVA: 0x62B23A4 Offset: 0x62B23A4 VA: 0x62B23A4 Slot: 7
	public override SlotData InstantiateSlot(string name) { }

	// RVA: 0x62B24A4 Offset: 0x62B24A4 VA: 0x62B24A4 Slot: 8
	public override SlotData InstantiateSlot(int hash) { }

	// RVA: 0x62B25A4 Offset: 0x62B25A4 VA: 0x62B25A4 Slot: 9
	public override OverlayData InstantiateOverlay(string name) { }

	// RVA: 0x62B26A4 Offset: 0x62B26A4 VA: 0x62B26A4 Slot: 10
	public override OverlayData InstantiateOverlay(int hash) { }

	// RVA: 0x62B27A4 Offset: 0x62B27A4 VA: 0x62B27A4
	public bool IsSlotDataAssetCached(int hash) { }

	// RVA: 0x62B27C4 Offset: 0x62B27C4 VA: 0x62B27C4
	public bool IsOverlayDataAssetCached(int hash) { }

	// RVA: 0x62B27E4 Offset: 0x62B27E4 VA: 0x62B27E4
	public bool PreloadSlotDataAsset(string name) { }

	// RVA: 0x62B280C Offset: 0x62B280C VA: 0x62B280C
	public bool PreloadSlotDataAsset(int hash) { }

	// RVA: 0x62B2834 Offset: 0x62B2834 VA: 0x62B2834
	public bool PreloadOverlayDataAsset(string name) { }

	// RVA: 0x62B285C Offset: 0x62B285C VA: 0x62B285C
	public bool PreloadOverlayDataAsset(int hash) { }

	// RVA: 0x62B2884 Offset: 0x62B2884 VA: 0x62B2884
	public bool IsSlotContainsOverlay(string slotName, string overlayName) { }

	// RVA: 0x62B28A8 Offset: 0x62B28A8 VA: 0x62B28A8
	public bool IsSlotContainsOverlay(int slotHash, int overlayHash) { }

	// RVA: 0x62B28CC Offset: 0x62B28CC VA: 0x62B28CC
	public uint LoadSlotOrOverlayDataAsset(string name, bool isSlot, Action<Object, uint> callback) { }

	// RVA: 0x62B28FC Offset: 0x62B28FC VA: 0x62B28FC
	public uint LoadSlotOrOverlayDataAsset(int hash, bool isSlot, Action<Object, uint, int> callback, int param) { }

	// RVA: 0x62B2930 Offset: 0x62B2930 VA: 0x62B2930
	public void CancelAsyncLoad(ICollection<uint> tickets, bool clear = true) { }

	// RVA: 0x62B2D5C Offset: 0x62B2D5C VA: 0x62B2D5C
	public void CancelAsyncLoad(uint ticket) { }

	// RVA: 0x62B2D84 Offset: 0x62B2D84 VA: 0x62B2D84
	public UMATextRecipe GetTextRecipe(int name) { }

	// RVA: 0x62B2ED4 Offset: 0x62B2ED4 VA: 0x62B2ED4
	public static UmaRecipeSimple GetSimpleRecipe(int hash) { }

	// RVA: 0x62B1D9C Offset: 0x62B1D9C VA: 0x62B1D9C
	public void .ctor() { }
}
