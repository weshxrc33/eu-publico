// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayRefsSet : ISlotOverlayRefs // TypeDefIndex: 1186
{

	// Fields
	internal readonly HashSet<SlotDataAsset> m_SlotRefs; // 0x10
	internal readonly HashSet<OverlayDataAsset> m_OverlayRefs; // 0x18

	// Methods

	// RVA: 0x1BCE388 Offset: 0x1BCE388 VA: 0x1BCE388 Slot: 4
	public bool HasRefs() { }

	// RVA: 0x1BCE40C Offset: 0x1BCE40C VA: 0x1BCE40C Slot: 5
	public void ClearRefs() { }

	// RVA: 0x1BC9BA0 Offset: 0x1BC9BA0 VA: 0x1BC9BA0
	public bool AddRefCount(SlotDataAsset asset) { }

	// RVA: 0x1BC9C04 Offset: 0x1BC9C04 VA: 0x1BC9C04
	public bool AddRefCount(OverlayDataAsset asset) { }

	// RVA: 0x1BCE484 Offset: 0x1BCE484 VA: 0x1BCE484 Slot: 6
	public short AddRefCount(bool isSlot, Object asset, short deltaCount) { }

	// RVA: 0x1BCE4C4 Offset: 0x1BCE4C4 VA: 0x1BCE4C4 Slot: 7
	public void GetRefedAssets(ICollection<SlotDataAsset> slots, ICollection<OverlayDataAsset> overlays) { }

	// RVA: 0x1BC96D8 Offset: 0x1BC96D8 VA: 0x1BC96D8
	public void .ctor() { }
}
