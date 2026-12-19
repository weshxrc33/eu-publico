// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentMemberShipController : UIPaymentController.PaymentTabContentController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22937
{

	// Fields
	private UIPaymentMemberShipView m_View; // 0xB0
	private UIModelMemberShip m_ModelMemberShip; // 0xB8
	private UIMemberShipDescController m_CardItemController; // 0xC0
	private UIMemberShipTabItemController m_MiniWeekCardTabItemController; // 0xC8
	private UIMemberShipTabItemController m_WeekCardTabItemController; // 0xD0
	private UIMemberShipTabItemController m_MonthCardTabItemController; // 0xD8
	private UIMemberShipNewVerAdPopupWindowController m_NewVerAdPopupWindowController; // 0xE0
	private const uint m_CheckInListLength = 29;
	private const string ChangeMemberShipVersionNoticeKey = "CHANGE_MEMBERSHIP_VER_NOTICE_KEY_{0}";
	private bool m_IsFirstOpenPage; // 0xE8
	private bool m_SkipReissuedItem; // 0xE9
	private int m_LastDayOffset; // 0xEC
	private bool m_IsCheckInListActive; // 0xF0
	private EVipCard.VipCardType m_CurSelectCard; // 0xF4
	private List<UIPaymentMemberShipController.CheckInData> m_CheckInDataList; // 0xF8

	// Properties
	public EVipCard.VipCardType CurSelectCard { get; set; }

	// Methods

	// RVA: 0x3D356F8 Offset: 0x3D356F8 VA: 0x3D356F8
	public EVipCard.VipCardType get_CurSelectCard() { }

	// RVA: 0x3D35758 Offset: 0x3D35758 VA: 0x3D35758
	public void set_CurSelectCard(EVipCard.VipCardType value) { }

	// RVA: 0x3D357C0 Offset: 0x3D357C0 VA: 0x3D357C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D3586C Offset: 0x3D3586C VA: 0x3D3586C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D35BC8 Offset: 0x3D35BC8 VA: 0x3D35BC8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D35CFC Offset: 0x3D35CFC VA: 0x3D35CFC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D35DB0 Offset: 0x3D35DB0 VA: 0x3D35DB0 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x3D360B0 Offset: 0x3D360B0 VA: 0x3D360B0
	private void UpdateRebateCardItem() { }

	// RVA: 0x3D36438 Offset: 0x3D36438 VA: 0x3D36438
	private void UpdateCheckInList() { }

	// RVA: 0x3D36F38 Offset: 0x3D36F38 VA: 0x3D36F38
	private void UpdateRefreshTimeLabel() { }

	// RVA: 0x3D37134 Offset: 0x3D37134 VA: 0x3D37134
	public void ShowContentUI(EVipCard.VipCardType vipCardType) { }

	// RVA: 0x3D372BC Offset: 0x3D372BC VA: 0x3D372BC
	private void OnSelectCardTypeEvent(int cardType) { }

	// RVA: 0x3D37328 Offset: 0x3D37328 VA: 0x3D37328
	private void SelectTabByCardType(EVipCard.VipCardType vipCardType) { }

	// RVA: 0x3D374E0 Offset: 0x3D374E0 VA: 0x3D374E0
	public void UnSelectAllMemberShipTabItems() { }

	// RVA: 0x3D37680 Offset: 0x3D37680 VA: 0x3D37680
	public void PlayDescTitleClampInVFX() { }

	// RVA: 0x3D37758 Offset: 0x3D37758 VA: 0x3D37758
	public void SelectCertainTabItem() { }

	// RVA: 0x3D37930 Offset: 0x3D37930 VA: 0x3D37930 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D379BC Offset: 0x3D379BC VA: 0x3D379BC Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D37CD8 Offset: 0x3D37CD8 VA: 0x3D37CD8 Slot: 61
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3D37DD4 Offset: 0x3D37DD4 VA: 0x3D37DD4 Slot: 62
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D37B90 Offset: 0x3D37B90 VA: 0x3D37B90
	private void ChangeMemberShipVersionNotice() { }

	// RVA: 0x3D37E44 Offset: 0x3D37E44 VA: 0x3D37E44
	public void .ctor() { }

	// RVA: 0x3D37F3C Offset: 0x3D37F3C VA: 0x3D37F3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D37F44 Offset: 0x3D37F44 VA: 0x3D37F44
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3D37F4C Offset: 0x3D37F4C VA: 0x3D37F4C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D37F54 Offset: 0x3D37F54 VA: 0x3D37F54
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECheckInType // TypeDefIndex: 22934
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentMemberShipController.ECheckInType Reissue = 0;
	public const UIPaymentMemberShipController.ECheckInType CheckIn = 1;
	public const UIPaymentMemberShipController.ECheckInType MoreRewards = 2;
	public const UIPaymentMemberShipController.ECheckInType Locked = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CheckInData // TypeDefIndex: 22935
{

	// Fields
	public UIPaymentMemberShipController.ECheckInType CheckInType; // 0x10
	public ClientReissueItemData ItemData; // 0x18
	public bool HasOwnVipCard; // 0x20
	public bool MiniLastDay; // 0x21
	public bool WeeklyLastDay; // 0x22
	public bool MonthlyLastDay; // 0x23
	public bool HasWarned; // 0x24

	// Methods

	// RVA: 0x3D37FB0 Offset: 0x3D37FB0 VA: 0x3D37FB0
	public void .ctor(UIPaymentMemberShipController.ECheckInType type, bool hasOwnVipCard, ClientReissueItemData itemData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 22936
{

	// Fields
	public DateTime loginDayRefreshDateTime; // 0x10

	// Methods

	// RVA: 0x3D37FFC Offset: 0x3D37FFC VA: 0x3D37FFC
	public void .ctor() { }

	// RVA: 0x3D38004 Offset: 0x3D38004 VA: 0x3D38004
	internal bool <RefreshContent>b__0(UIPaymentMemberShipController.CheckInData data) { }
}
