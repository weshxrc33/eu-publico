// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudVehicleChipDeviceItem : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 22247
{

	// Fields
	private UIHudVehicleChipDeviceItemView m_View; // 0xB0
	protected UIItem m_Item; // 0xB8
	private bool m_CurUseState; // 0xC0
	private float m_LastClickTime; // 0xC4
	private bool m_BtnMaskEnable; // 0xC8
	private uint m_AsyncLoadUIAtlasTicket; // 0xCC

	// Methods

	// RVA: 0x39D52A4 Offset: 0x39D52A4 VA: 0x39D52A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x39D5350 Offset: 0x39D5350 VA: 0x39D5350
	public static bool KillCamDontDestroy() { }

	// RVA: 0x39D539C Offset: 0x39D539C VA: 0x39D539C Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x39D53FC Offset: 0x39D53FC VA: 0x39D53FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39D5578 Offset: 0x39D5578 VA: 0x39D5578 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x39D5730 Offset: 0x39D5730 VA: 0x39D5730 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39D580C Offset: 0x39D580C VA: 0x39D580C
	private void OnClickUseBtn() { }

	// RVA: 0x39D5DA0 Offset: 0x39D5DA0 VA: 0x39D5DA0
	private void Update() { }

	// RVA: 0x39D5F84 Offset: 0x39D5F84 VA: 0x39D5F84
	private void OnClickCloseBtn() { }

	// RVA: 0x39D5A0C Offset: 0x39D5A0C VA: 0x39D5A0C
	private void SendVehicleChipEnableChangeMsg() { }

	// RVA: 0x39D6180 Offset: 0x39D6180 VA: 0x39D6180
	private void OnItemToggleChanged() { }

	// RVA: 0x39D6364 Offset: 0x39D6364 VA: 0x39D6364
	public void SetUIData(UIItem item) { }

	// RVA: 0x39D5B90 Offset: 0x39D5B90 VA: 0x39D5B90
	private void RefreshStateShow() { }

	// RVA: 0x39D6578 Offset: 0x39D6578 VA: 0x39D6578
	private void ChangeSprite(ResourceID resIcon) { }

	// RVA: 0x39D68E4 Offset: 0x39D68E4 VA: 0x39D68E4 Slot: 59
	public virtual LGDPEFPFOBK GetItem() { }

	// RVA: 0x39D695C Offset: 0x39D695C VA: 0x39D695C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x39D69F4 Offset: 0x39D69F4 VA: 0x39D69F4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x39D6AEC Offset: 0x39D6AEC VA: 0x39D6AEC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x39D6B5C Offset: 0x39D6B5C VA: 0x39D6B5C
	public void .ctor() { }

	// RVA: 0x39D6BF4 Offset: 0x39D6BF4 VA: 0x39D6BF4
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x39D6BFC Offset: 0x39D6BFC VA: 0x39D6BFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39D6C04 Offset: 0x39D6C04 VA: 0x39D6C04
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x39D6C0C Offset: 0x39D6C0C VA: 0x39D6C0C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
