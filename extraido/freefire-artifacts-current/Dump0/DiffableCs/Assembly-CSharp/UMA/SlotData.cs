// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class SlotData : IEquatable<SlotData>, ISerializationCallbackReceiver // TypeDefIndex: 1107
{

	// Fields
	public SlotDataAsset asset; // 0x10
	public float overlayScale; // 0x18
	public int overlayLimitSize; // 0x1C
	public bool dontSerialize; // 0x20
	public bool hasSharedVerts; // 0x21
	private List<OverlayData> overlayList; // 0x28
	private List<OverlayData> individualOverlayList; // 0x30
	public UMAMaterial overrideMaterial; // 0x38
	public Texture overrideDecalTexture; // 0x40
	public int overrideDecalTextureIndex; // 0x48
	public bool overrideDecalBindDirectly; // 0x4C

	// Properties
	public string slotName { get; }
	public int OverlayCount { get; }

	// Methods

	// RVA: 0x19A1D30 Offset: 0x19A1D30 VA: 0x19A1D30
	public string get_slotName() { }

	// RVA: 0x19A1D4C Offset: 0x19A1D4C VA: 0x19A1D4C
	public void .ctor(SlotDataAsset asset) { }

	// RVA: 0x19A1E5C Offset: 0x19A1E5C VA: 0x19A1E5C
	public void .ctor() { }

	// RVA: 0x19A1E24 Offset: 0x19A1E24 VA: 0x19A1E24
	public void SetAsset(SlotDataAsset asset) { }

	// RVA: 0x19A1F0C Offset: 0x19A1F0C VA: 0x19A1F0C
	public void Reset() { }

	// RVA: 0x19A1FD8 Offset: 0x19A1FD8 VA: 0x19A1FD8
	public SlotData Copy() { }

	// RVA: 0x19A21D0 Offset: 0x19A21D0 VA: 0x19A21D0
	public OverlayData GetOverlay(int index) { }

	// RVA: 0x19A2264 Offset: 0x19A2264 VA: 0x19A2264
	public OverlayData GetEquivalentUsedOverlay(OverlayData overlay) { }

	// RVA: 0x19A2408 Offset: 0x19A2408 VA: 0x19A2408
	public int get_OverlayCount() { }

	// RVA: 0x19A2454 Offset: 0x19A2454 VA: 0x19A2454
	public void SetOverlayList(List<OverlayData> overlayList) { }

	// RVA: 0x19A2508 Offset: 0x19A2508 VA: 0x19A2508
	private void CopyOverlayList(List<OverlayData> src) { }

	// RVA: 0x19A2860 Offset: 0x19A2860 VA: 0x19A2860
	public void AddOverlay(OverlayData overlayData) { }

	// RVA: 0x19A29B8 Offset: 0x19A29B8 VA: 0x19A29B8
	public List<OverlayData> GetOverlayList() { }

	// RVA: 0x19A29C0 Offset: 0x19A29C0 VA: 0x19A29C0
	public List<OverlayData> GetSharedOverlayList() { }

	// RVA: 0x19A2B00 Offset: 0x19A2B00 VA: 0x19A2B00
	internal bool Validate() { }

	// RVA: 0x19A3078 Offset: 0x19A3078 VA: 0x19A3078 Slot: 3
	public override string ToString() { }

	// RVA: 0x19A30D4 Offset: 0x19A30D4 VA: 0x19A30D4
	public static bool op_Implicit(SlotData obj) { }

	// RVA: 0x19A3164 Offset: 0x19A3164 VA: 0x19A3164 Slot: 4
	public bool Equals(SlotData other) { }

	// RVA: 0x19A32C8 Offset: 0x19A32C8 VA: 0x19A32C8 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x19A3168 Offset: 0x19A3168 VA: 0x19A3168
	public static bool op_Equality(SlotData slot, SlotData obj) { }

	// RVA: 0x19A3364 Offset: 0x19A3364 VA: 0x19A3364
	public static bool op_Inequality(SlotData slot, SlotData obj) { }

	// RVA: 0x19A34E0 Offset: 0x19A34E0 VA: 0x19A34E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x19A34E8 Offset: 0x19A34E8 VA: 0x19A34E8 Slot: 6
	public void OnAfterDeserialize() { }

	// RVA: 0x19A3574 Offset: 0x19A3574 VA: 0x19A3574 Slot: 5
	public void OnBeforeSerialize() { }
}
