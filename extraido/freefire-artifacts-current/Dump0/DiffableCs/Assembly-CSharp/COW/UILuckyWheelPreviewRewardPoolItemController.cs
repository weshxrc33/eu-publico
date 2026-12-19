// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILuckyWheelPreviewRewardPoolItemController : UIEasyListItemController // TypeDefIndex: 22672
{

	// Fields
	private UILuckyWheelPreviewRewardPoolItemView m_View; // 0xC8
	private BaseItemInfo m_Data; // 0xD0
	private UIModelLuckyWheel m_Model; // 0xD8
	private UIModelGacha m_ModelGacha; // 0xE0

	// Methods

	// RVA: 0x3C0FEA4 Offset: 0x3C0FEA4 VA: 0x3C0FEA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C0FF50 Offset: 0x3C0FF50 VA: 0x3C0FF50 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x3BFED74 Offset: 0x3BFED74 VA: 0x3BFED74
	public void SetViewData(BaseItemInfo data) { }

	// RVA: 0x3BFF03C Offset: 0x3BFF03C VA: 0x3BFF03C
	public void SetHotFlag(bool flag) { }

	// RVA: 0x3BFF0B8 Offset: 0x3BFF0B8 VA: 0x3BFF0B8
	public void SetOwnedFlag(bool flag) { }

	// RVA: 0x3C10260 Offset: 0x3C10260 VA: 0x3C10260
	public void SetBuyedFlag(bool flag) { }

	// RVA: 0x3C10374 Offset: 0x3C10374 VA: 0x3C10374
	private void ShowFullScreenPreview() { }

	// RVA: 0x3C102DC Offset: 0x3C102DC VA: 0x3C102DC
	private void SetStandItemMiniData(BaseItemInfo data, bool hasTween = true) { }

	// RVA: 0x3C105BC Offset: 0x3C105BC VA: 0x3C105BC
	public void RefreshView() { }

	// RVA: 0x3C10AB4 Offset: 0x3C10AB4 VA: 0x3C10AB4
	public UIDragScrollView GetItemDragView() { }

	// RVA: 0x3C10B1C Offset: 0x3C10B1C VA: 0x3C10B1C
	public void UpdateQuantityLabel(string newCount) { }

	// RVA: 0x3C10BA0 Offset: 0x3C10BA0 VA: 0x3C10BA0
	public void SetFlowLightEnable(bool b) { }

	// RVA: 0x3C10630 Offset: 0x3C10630 VA: 0x3C10630
	public void RefreshBaseItemView(BaseItemInfo info) { }

	// RVA: 0x3C10C1C Offset: 0x3C10C1C VA: 0x3C10C1C
	public void SetCustomBtnClickEvent(EventDelegate.Callback action) { }

	// RVA: 0x3C10D20 Offset: 0x3C10D20 VA: 0x3C10D20
	public void EnableItemBtn() { }

	// RVA: 0x3C10D94 Offset: 0x3C10D94 VA: 0x3C10D94
	public void DisableItemBtn() { }

	// RVA: 0x3C104E8 Offset: 0x3C104E8 VA: 0x3C104E8
	private void ShowItemPreview() { }

	// RVA: 0x3C10E08 Offset: 0x3C10E08 VA: 0x3C10E08
	public void SetQuantityIgnoreOne(bool ignore) { }

	[IDTag(1)]
	// RVA: 0x3C10E80 Offset: 0x3C10E80 VA: 0x3C10E80 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3C106CC Offset: 0x3C106CC VA: 0x3C106CC
	private void SetQualityBg() { }

	// RVA: 0x3BFEE6C Offset: 0x3BFEE6C VA: 0x3BFEE6C
	public void SetDisountLabel(UIModelLuckyWheel.DiscountType discountType, uint discount) { }

	// RVA: 0x3BFF8BC Offset: 0x3BFF8BC VA: 0x3BFF8BC
	public void PlayAniamtion() { }

	// RVA: 0x3BFFA08 Offset: 0x3BFFA08 VA: 0x3BFFA08
	public void SkipAnimation() { }

	// RVA: 0x3C10944 Offset: 0x3C10944 VA: 0x3C10944
	private void SetIPTag() { }

	// RVA: 0x3C10FEC Offset: 0x3C10FEC VA: 0x3C10FEC
	public void .ctor() { }

	// RVA: 0x3C10FF4 Offset: 0x3C10FF4 VA: 0x3C10FF4
	public void <>iFixBaseProxy_OnUIInit() { }
}
