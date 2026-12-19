// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayAssetCacheWithRefsDic : SlotOverlayAssetCacheWithRefs // TypeDefIndex: 1180
{

	// Fields
	[CompilerGenerated]
	private SlotOverlayRefsDic <RefsDic>k__BackingField; // 0x58

	// Properties
	public SlotOverlayRefsDic RefsDic { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1BC8B14 Offset: 0x1BC8B14 VA: 0x1BC8B14
	public SlotOverlayRefsDic get_RefsDic() { }

	[CompilerGenerated]
	// RVA: 0x1BC8B1C Offset: 0x1BC8B1C VA: 0x1BC8B1C
	protected void set_RefsDic(SlotOverlayRefsDic value) { }

	// RVA: 0x1BC8B24 Offset: 0x1BC8B24 VA: 0x1BC8B24 Slot: 12
	protected override void InitRefs() { }

	// RVA: 0x1BC8C80 Offset: 0x1BC8C80 VA: 0x1BC8C80
	public SlotOverlayAssetCacheData GetCaches() { }

	// RVA: 0x1BC8D2C Offset: 0x1BC8D2C VA: 0x1BC8D2C
	public bool HasLoadingReqs() { }

	// RVA: 0x1BC8D88 Offset: 0x1BC8D88 VA: 0x1BC8D88 Slot: 14
	protected override void AddRefCountChecked(int nameHash, bool isSlot, Object asset, bool alreadyInCache, bool preload) { }

	// RVA: 0x1BC9038 Offset: 0x1BC9038 VA: 0x1BC9038
	public void TouchRefCount(bool isSlot, Object asset) { }

	// RVA: 0x1BC9110 Offset: 0x1BC9110 VA: 0x1BC9110
	public bool DecreaseRefCount(bool isSlot, Object asset, bool removeOnZero) { }

	// RVA: 0x1BC9480 Offset: 0x1BC9480 VA: 0x1BC9480
	public void .ctor() { }
}
