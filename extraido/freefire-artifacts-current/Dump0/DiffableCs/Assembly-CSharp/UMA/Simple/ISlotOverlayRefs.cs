// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public interface ISlotOverlayRefs // TypeDefIndex: 1185
{

	// Methods

	//  Slot: 0
	public abstract bool HasRefs();

	//  Slot: 1
	public abstract void ClearRefs();

	//  Slot: 2
	public abstract short AddRefCount(bool isSlot, Object asset, short deltaCount);

	//  Slot: 3
	public abstract void GetRefedAssets(ICollection<SlotDataAsset> slots, ICollection<OverlayDataAsset> overlays);
}
