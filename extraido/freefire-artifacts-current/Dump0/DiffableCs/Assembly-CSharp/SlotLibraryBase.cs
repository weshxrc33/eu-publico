// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class SlotLibraryBase : MonoBehaviour // TypeDefIndex: 671
{

	// Methods

	// RVA: 0x62B54DC Offset: 0x62B54DC VA: 0x62B54DC Slot: 4
	public virtual void AddSlotAsset(SlotDataAsset slot) { }

	// RVA: 0x62B551C Offset: 0x62B551C VA: 0x62B551C Slot: 5
	public virtual SlotDataAsset[] GetAllSlotAssets() { }

	//  Slot: 6
	public abstract SlotData InstantiateSlot(string name);

	//  Slot: 7
	public abstract SlotData InstantiateSlot(int nameHash);

	//  Slot: 8
	public abstract SlotData InstantiateSlot(string name, List<OverlayData> overlayList);

	//  Slot: 9
	public abstract SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList);

	// RVA: 0x62B555C Offset: 0x62B555C VA: 0x62B555C Slot: 10
	public virtual bool HasSlot(string name) { }

	// RVA: 0x62B559C Offset: 0x62B559C VA: 0x62B559C Slot: 11
	public virtual bool HasSlot(int nameHash) { }

	// RVA: 0x62B55DC Offset: 0x62B55DC VA: 0x62B55DC Slot: 12
	public virtual SlotDataAsset GetSlotDataAsset(string name) { }

	//  Slot: 13
	public abstract void UpdateDictionary();

	//  Slot: 14
	public abstract void ValidateDictionary();

	// RVA: 0x62B4318 Offset: 0x62B4318 VA: 0x62B4318
	protected void .ctor() { }
}
