// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public abstract class SlotOverlayAssetCacheWithRefs : SlotOverlayAssetCache // TypeDefIndex: 1179
{

	// Fields
	public bool IsBot; // 0x38
	public ulong Id; // 0x40
	public bool DisableRefCount; // 0x48
	protected ISlotOverlayRefs m_Refs; // 0x50

	// Methods

	// RVA: 0x1BC83AC Offset: 0x1BC83AC VA: 0x1BC83AC Slot: 3
	public override string ToString() { }

	// RVA: 0x1BC8634 Offset: 0x1BC8634 VA: 0x1BC8634
	public void Init(bool isBot, ulong id, bool disableRefs) { }

	// RVA: 0x1BC8670 Offset: 0x1BC8670 VA: 0x1BC8670 Slot: 4
	protected override void Init() { }

	//  Slot: 12
	protected abstract void InitRefs();

	// RVA: 0x1BC8714 Offset: 0x1BC8714 VA: 0x1BC8714 Slot: 5
	public override void Clear() { }

	// RVA: 0x1BC874C Offset: 0x1BC874C VA: 0x1BC874C Slot: 13
	protected virtual void ClearRefs() { }

	// RVA: 0x1BC881C Offset: 0x1BC881C VA: 0x1BC881C Slot: 9
	protected override uint GetAssetAsync(AsyncLoadReq req) { }

	// RVA: -1 Offset: -1 Slot: 8
	protected override void SaveToCacheChecked<T>(int nameHash, bool isSlot, Dictionary<int, T> dic, T asset, bool alreadyInCache = false, bool preload = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AC3C8 Offset: 0x79AC3C8 VA: 0x79AC3C8
	|-SlotOverlayAssetCacheWithRefs.SaveToCacheChecked<object>
	*/

	//  Slot: 14
	protected abstract void AddRefCountChecked(int nameHash, bool isSlot, Object asset, bool alreadyInCache, bool preload);

	// RVA: 0x1BC895C Offset: 0x1BC895C VA: 0x1BC895C
	public short AddRefCount(bool isSlot, Object asset, short deltaCount) { }

	// RVA: 0x1BC8A38 Offset: 0x1BC8A38 VA: 0x1BC8A38
	public void GetRefedAssets(ICollection<SlotDataAsset> slots, ICollection<OverlayDataAsset> overlays) { }

	// RVA: 0x1BC8B0C Offset: 0x1BC8B0C VA: 0x1BC8B0C
	protected void .ctor() { }
}
