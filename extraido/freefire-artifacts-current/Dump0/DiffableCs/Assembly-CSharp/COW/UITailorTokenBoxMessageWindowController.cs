// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITailorTokenBoxMessageWindowController : UIPopupWindowController, IVoucher, IEasyList // TypeDefIndex: 19280
{

	// Fields
	protected UITailorTokenBoxMessageWindowView m_View; // 0xF0
	protected UICommonDiamondPurchaseBtnController m_BuyBtnCtrl; // 0xF8
	protected UIVoucherController m_VoucherCtrl; // 0x100
	protected VoucherData m_VoucherData; // 0x108
	protected List<CSSharedItemData> TemporaryData; // 0x110
	protected uint m_MaxCount; // 0x118
	protected uint m_Count; // 0x11C
	protected uint m_GemsPrice; // 0x120
	protected uint m_CoinsPrice; // 0x124
	protected bool m_CanShowModifyContainer; // 0x128
	protected CSSharedItemData m_ItemData; // 0x130
	protected bool m_IsOffer; // 0x138
	protected bool m_IsQuickPurchase; // 0x139
	protected bool m_InputExceedNotify; // 0x13A
	private EInventory.CurrencyType m_CurrencyType; // 0x13C
	protected List<TreasureBoxShowData> m_UniqueTreasureBoxData; // 0x140
	private UIModelMall m_ModelMall; // 0x148
	private uint m_TokenBoxItemID; // 0x150
	protected StoreDesc TokenBoxItem; // 0x158

	// Properties
	protected virtual uint ItemCount { get; set; }

	// Methods

	// RVA: 0x2B24964 Offset: 0x2B24964 VA: 0x2B24964 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2B249C4 Offset: 0x2B249C4 VA: 0x2B249C4 Slot: 83
	protected virtual uint get_ItemCount() { }

	// RVA: 0x2B24A24 Offset: 0x2B24A24 VA: 0x2B24A24 Slot: 84
	protected virtual void set_ItemCount(uint value) { }

	// RVA: 0x2B24F68 Offset: 0x2B24F68 VA: 0x2B24F68
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B25014 Offset: 0x2B25014 VA: 0x2B25014 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B25634 Offset: 0x2B25634 VA: 0x2B25634
	public void RefreshData(TailorSettingDesc tailorSettingDesc, bool showVoucherContainer = false, bool isOffer = false, bool enableInput = false, int maxCount = 0, int defaultValue = 1, bool inputExceedNotify = false, bool isQuickPurchase = false, bool forceShowMaxBtn = false) { }

	// RVA: 0x2B261AC Offset: 0x2B261AC VA: 0x2B261AC
	protected void OnPlusBtnClick() { }

	// RVA: 0x2B2638C Offset: 0x2B2638C VA: 0x2B2638C
	private void OnAddTenBtnClick() { }

	// RVA: 0x2B26548 Offset: 0x2B26548 VA: 0x2B26548
	private void OnMinusBtnClick() { }

	// RVA: 0x2B26610 Offset: 0x2B26610 VA: 0x2B26610
	private void OnMaxBtnClick() { }

	// RVA: 0x2B2668C Offset: 0x2B2668C VA: 0x2B2668C
	private void OnTokenBoxProbabilityBtnClick() { }

	// RVA: 0x2B26078 Offset: 0x2B26078 VA: 0x2B26078
	protected void RefreshModifyBtn(uint limited_purchase_times, bool forceMax = false) { }

	// RVA: 0x2B26810 Offset: 0x2B26810 VA: 0x2B26810
	private void ShowTreasureBoxProbabilityTips(CSGetTreasureBoxPRRes probability) { }

	// RVA: 0x2B24D68 Offset: 0x2B24D68 VA: 0x2B24D68
	private void SetBuyBtnPrice() { }

	// RVA: 0x2B26AAC Offset: 0x2B26AAC VA: 0x2B26AAC
	private void PurchaseTokenBox() { }

	// RVA: 0x2B25CD0 Offset: 0x2B25CD0 VA: 0x2B25CD0
	private void CreatShowList() { }

	// RVA: 0x2B25FD8 Offset: 0x2B25FD8 VA: 0x2B25FD8
	protected void ShowVoucherContainer() { }

	// RVA: 0x2B26CE4 Offset: 0x2B26CE4 VA: 0x2B26CE4 Slot: 78
	public UIVoucherController OpenVoucherController(Transform parent) { }

	// RVA: 0x2B26DF8 Offset: 0x2B26DF8 VA: 0x2B26DF8 Slot: 80
	public UIVoucherItemController OpenVoucherItemController(Transform parent) { }

	// RVA: 0x2B26ED8 Offset: 0x2B26ED8 VA: 0x2B26ED8 Slot: 79
	public void OnVoucherItemClick(object[] data) { }

	// RVA: 0x2B24C30 Offset: 0x2B24C30 VA: 0x2B24C30
	protected void RefreshVoucherCtrlTotalPrice() { }

	[IDTag(0)]
	// RVA: 0x2B255CC Offset: 0x2B255CC VA: 0x2B255CC
	protected void SetMaxCount(uint maxCount) { }

	// RVA: 0x2B26C6C Offset: 0x2B26C6C VA: 0x2B26C6C
	protected uint GetVoucherID() { }

	// RVA: 0x2B259F0 Offset: 0x2B259F0 VA: 0x2B259F0
	protected void EnableInput(bool enable) { }

	// RVA: 0x2B27078 Offset: 0x2B27078 VA: 0x2B27078
	private void OnCountInputSubmit() { }

	// RVA: 0x2B273A0 Offset: 0x2B273A0 VA: 0x2B273A0
	private void OnCountInputChanged() { }

	// RVA: 0x2B272B8 Offset: 0x2B272B8 VA: 0x2B272B8
	private void RefreshCountInput() { }

	// RVA: 0x2B275D8 Offset: 0x2B275D8 VA: 0x2B275D8 Slot: 81
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B276DC Offset: 0x2B276DC VA: 0x2B276DC Slot: 82
	public void CloseItemController(UIEasyListItemController itemController) { }

	[IDTag(1)]
	// RVA: 0x2B2774C Offset: 0x2B2774C VA: 0x2B2774C
	protected void SetMaxCount(int maxCount) { }

	// RVA: 0x2B25EF8 Offset: 0x2B25EF8 VA: 0x2B25EF8
	protected void SetMaxPurchaseCount(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x2B277B4 Offset: 0x2B277B4 VA: 0x2B277B4
	public void .ctor() { }

	// RVA: 0x2B27854 Offset: 0x2B27854 VA: 0x2B27854
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2B2785C Offset: 0x2B2785C VA: 0x2B2785C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19278
{

	// Fields
	public static readonly UITailorTokenBoxMessageWindowController.<>c <>9; // 0x0
	public static Converter<TreasureBoxShowData, BaseItemInfo> <>9__35_0; // 0x8

	// Methods

	// RVA: 0x2B27864 Offset: 0x2B27864 VA: 0x2B27864
	private static void .cctor() { }

	// RVA: 0x2B278C8 Offset: 0x2B278C8 VA: 0x2B278C8
	public void .ctor() { }

	// RVA: 0x2B278D0 Offset: 0x2B278D0 VA: 0x2B278D0
	internal BaseItemInfo <CreatShowList>b__35_0(TreasureBoxShowData d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 19279
{

	// Fields
	public CSGetTreasureBoxPRRes res; // 0x10
	public UITailorTokenBoxMessageWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x2B26808 Offset: 0x2B26808 VA: 0x2B26808
	public void .ctor() { }

	// RVA: 0x2B27958 Offset: 0x2B27958 VA: 0x2B27958
	internal void <OnTokenBoxProbabilityBtnClick>b__0() { }
}
