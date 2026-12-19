// Dll : Assembly-CSharp.dll
// Namespace: 
public class SlotLibrary : SlotLibraryBase // TypeDefIndex: 660
{

	// Fields
	[SerializeField]
	protected SlotDataAsset[] slotElementList; // 0x20
	private Dictionary<int, SlotDataAsset> slotDictionary; // 0x28

	// Methods

	// RVA: 0x62B3ACC Offset: 0x62B3ACC VA: 0x62B3ACC
	private void Awake() { }

	// RVA: 0x62B3B00 Offset: 0x62B3B00 VA: 0x62B3B00 Slot: 13
	public override void UpdateDictionary() { }

	// RVA: 0x62B3C94 Offset: 0x62B3C94 VA: 0x62B3C94 Slot: 14
	public override void ValidateDictionary() { }

	// RVA: 0x62B3D4C Offset: 0x62B3D4C VA: 0x62B3D4C Slot: 4
	public override void AddSlotAsset(SlotDataAsset slot) { }

	// RVA: 0x62B3F94 Offset: 0x62B3F94 VA: 0x62B3F94 Slot: 10
	public override bool HasSlot(string name) { }

	// RVA: 0x62B4024 Offset: 0x62B4024 VA: 0x62B4024 Slot: 11
	public override bool HasSlot(int nameHash) { }

	// RVA: 0x62A99FC Offset: 0x62A99FC VA: 0x62A99FC Slot: 6
	public override SlotData InstantiateSlot(string name) { }

	// RVA: 0x62A9958 Offset: 0x62A9958 VA: 0x62A9958 Slot: 7
	public override SlotData InstantiateSlot(int nameHash) { }

	// RVA: 0x62B4188 Offset: 0x62B4188 VA: 0x62B4188 Slot: 8
	public override SlotData InstantiateSlot(string name, List<OverlayData> overlayList) { }

	// RVA: 0x62B4250 Offset: 0x62B4250 VA: 0x62B4250 Slot: 9
	public override SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList) { }

	// RVA: 0x62B40A4 Offset: 0x62B40A4 VA: 0x62B40A4
	private SlotData Internal_InstantiateSlot(int nameHash) { }

	// RVA: 0x62B4310 Offset: 0x62B4310 VA: 0x62B4310 Slot: 5
	public override SlotDataAsset[] GetAllSlotAssets() { }

	// RVA: 0x62A9648 Offset: 0x62A9648 VA: 0x62A9648 Slot: 12
	public override SlotDataAsset GetSlotDataAsset(string name) { }

	// RVA: 0x62AA5A0 Offset: 0x62AA5A0 VA: 0x62AA5A0
	public void .ctor() { }
}
