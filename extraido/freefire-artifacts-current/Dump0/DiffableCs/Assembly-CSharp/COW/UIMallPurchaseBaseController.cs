// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallPurchaseBaseController : UIPopupWindowController, IVoucher // TypeDefIndex: 17654
{

	// Fields
	protected CSSharedItemData m_ItemData; // 0xF0
	protected int m_Count; // 0xF8
	protected int m_MaxCount; // 0xFC
	protected int m_MaxStoreCount; // 0x100
	protected VoucherData m_VoucherData; // 0x108
	protected UIVoucherController m_VoucherCtrl; // 0x110
	protected UIModelMall m_ModelMall; // 0x118
	protected UIMallPurchaseViewExt m_View; // 0x120
	protected uint m_CoinsPrice; // 0x128
	protected uint m_GemsPrice; // 0x12C
	protected uint m_UGCTokenPrice; // 0x130
	protected double m_IAPPurchasePrice; // 0x138
	protected bool m_InputExceedNotify; // 0x140
	private bool m_CanShowModifyContainer; // 0x141
	protected bool m_ShowSpecialConfirmCon; // 0x142
	protected bool m_ShowSpecialConfirmUGCTokenCon; // 0x143
	protected bool m_CanOverflow; // 0x144
	protected UIStandardItemMAXBController m_StandItem; // 0x148

	// Properties
	protected virtual int ItemCount { get; set; }

	// Methods

	// RVA: 0x23C72B0 Offset: 0x23C72B0 VA: 0x23C72B0 Slot: 81
	protected virtual int get_ItemCount() { }

	// RVA: 0x23C7308 Offset: 0x23C7308 VA: 0x23C7308 Slot: 82
	protected virtual void set_ItemCount(int value) { }

	// RVA: 0x23C74EC Offset: 0x23C74EC VA: 0x23C74EC
	protected void SetPriceLabelText() { }

	// RVA: 0x23C774C Offset: 0x23C774C VA: 0x23C774C
	protected void RefreshVoucherCtrlTotalPrice() { }

	// RVA: 0x23C787C Offset: 0x23C787C VA: 0x23C787C
	protected uint GetVoucherID() { }

	// RVA: 0x23C78F4 Offset: 0x23C78F4 VA: 0x23C78F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x23C79A0 Offset: 0x23C79A0 VA: 0x23C79A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23C83B4 Offset: 0x23C83B4 VA: 0x23C83B4
	protected void OnPlusBtnClick() { }

	// RVA: 0x23C8BB8 Offset: 0x23C8BB8 VA: 0x23C8BB8
	protected void OnMinsBtnClick() { }

	// RVA: 0x23C8C88 Offset: 0x23C8C88 VA: 0x23C8C88
	protected void OnMaxBtnClick() { }

	// RVA: 0x23C8D04 Offset: 0x23C8D04 VA: 0x23C8D04
	protected void OnPlusTenBtnClick() { }

	// RVA: 0x23C80DC Offset: 0x23C80DC VA: 0x23C80DC
	protected void SetMaxCount(int maxCount, int maxSotreCount = 0) { }

	// RVA: 0x23C8E0C Offset: 0x23C8E0C VA: 0x23C8E0C
	protected void SetMaxPurchaseCount(uint limited_purchase_times, uint purchase_times, int affordNum = 251658240) { }

	// RVA: 0x23C8F74 Offset: 0x23C8F74 VA: 0x23C8F74
	protected void ShowLimitedPurchase(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x23C91C0 Offset: 0x23C91C0 VA: 0x23C91C0
	protected void ShowModifyCountContainer() { }

	// RVA: 0x23C922C Offset: 0x23C922C VA: 0x23C922C
	protected void ShowVoucherContainer() { }

	// RVA: 0x23C93F4 Offset: 0x23C93F4 VA: 0x23C93F4 Slot: 78
	public UIVoucherController OpenVoucherController(Transform parent) { }

	// RVA: 0x23C9564 Offset: 0x23C9564 VA: 0x23C9564 Slot: 80
	public UIVoucherItemController OpenVoucherItemController(Transform parent) { }

	// RVA: 0x23C9644 Offset: 0x23C9644 VA: 0x23C9644 Slot: 79
	public void OnVoucherItemClick(object[] data) { }

	// RVA: 0x23C9980 Offset: 0x23C9980 VA: 0x23C9980
	protected bool CheckSpecialConfirmCon() { }

	// RVA: 0x23C9A04 Offset: 0x23C9A04 VA: 0x23C9A04
	protected void SetSpecialConfirmCon() { }

	// RVA: 0x23C8B04 Offset: 0x23C8B04 VA: 0x23C8B04
	protected void RefreshSpecialConfirmCon() { }

	// RVA: 0x23C85C0 Offset: 0x23C85C0 VA: 0x23C85C0
	private void SetBeforeVoucherLabel() { }

	// RVA: 0x23C9820 Offset: 0x23C9820 VA: 0x23C9820
	private void ShowVoucherEffect() { }

	// RVA: 0x23CA4D8 Offset: 0x23CA4D8 VA: 0x23CA4D8
	protected void InitItemInfo(BaseItemInfo baseItemInfo) { }

	// RVA: 0x23CA6DC Offset: 0x23CA6DC VA: 0x23CA6DC
	protected bool CanShowModifyCountContainer(uint awardTime, uint limited_purchase_times) { }

	// RVA: 0x23CA790 Offset: 0x23CA790 VA: 0x23CA790
	protected void EnableInput(bool enable) { }

	// RVA: 0x23CAA58 Offset: 0x23CAA58 VA: 0x23CAA58
	private void OnCountInputSubmit() { }

	// RVA: 0x23CACA4 Offset: 0x23CACA4 VA: 0x23CACA4
	private void RefreshCountInput() { }

	// RVA: 0x23CAD50 Offset: 0x23CAD50 VA: 0x23CAD50
	private void OnCountInputChanged() { }

	// RVA: 0x23CAF98 Offset: 0x23CAF98 VA: 0x23CAF98
	public void .ctor() { }

	// RVA: 0x23CAFA8 Offset: 0x23CAFA8 VA: 0x23CAFA8
	public void <>iFixBaseProxy_OnUIInit() { }
}
