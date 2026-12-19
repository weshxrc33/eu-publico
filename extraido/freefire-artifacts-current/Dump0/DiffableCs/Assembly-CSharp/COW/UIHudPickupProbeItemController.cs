// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPickupProbeItemController : UIHudPickupListItemControllerV2 // TypeDefIndex: 21776
{

	// Fields
	private PickupProbeItemViewData m_Data; // 0x118
	private uint m_ProbeID; // 0x120
	private bool m_PickupEnabled; // 0x124

	// Properties
	protected override bool SupportsPinMark { get; }

	// Methods

	// RVA: 0x37A233C Offset: 0x37A233C VA: 0x37A233C Slot: 64
	protected override bool get_SupportsPinMark() { }

	// RVA: 0x37A2398 Offset: 0x37A2398 VA: 0x37A2398
	public static ResourceID GetResourceID() { }

	// RVA: 0x37A1764 Offset: 0x37A1764 VA: 0x37A1764
	public void SetData(uint probeID, PickupProbeItemViewData data, bool pickupEnabled) { }

	// RVA: 0x37A2444 Offset: 0x37A2444 VA: 0x37A2444 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37A24BC Offset: 0x37A24BC VA: 0x37A24BC Slot: 65
	public override void OnPickUpItemAction(bool isAutoPickUp, bool isToSafeBox = false, bool equipImmediately = true) { }

	// RVA: 0x37A26A4 Offset: 0x37A26A4 VA: 0x37A26A4
	public void .ctor() { }

	// RVA: 0x37A2718 Offset: 0x37A2718 VA: 0x37A2718
	public bool <>iFixBaseProxy_get_SupportsPinMark() { }

	// RVA: 0x37A2778 Offset: 0x37A2778 VA: 0x37A2778
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37A277C Offset: 0x37A277C VA: 0x37A277C
	public void <>iFixBaseProxy_OnPickUpItemAction(bool P0, bool P1, bool P2) { }
}
