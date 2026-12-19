// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatStickerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20003
{

	// Fields
	protected UIChatStickerView m_View; // 0xB0
	protected uint m_CurrentSelectSticker; // 0xB8
	private List<StickerSpriteView> m_StickerSpriteViewList; // 0xC0
	private List<StickerTabView> m_StickerTabViewList; // 0xC8
	private bool m_HasInitSticker; // 0xD0
	private UIModelChat m_ModelChat; // 0xD8
	private UIChatBottomLeftController m_ParentCtrl; // 0xE0

	// Properties
	protected virtual bool AllowPurchase { get; }
	protected virtual bool RequireOwnedForSelection { get; }
	private UIChatBottomLeftController ParentCtrl { get; }
	private ChatChannelInfo m_CurShowChannel { get; }
	protected virtual IList<StickerSpriteView> PresentedStickerViews { get; }
	protected virtual bool IsStickerTabsPresented { get; }

	// Methods

	// RVA: 0x2EA9554 Offset: 0x2EA9554 VA: 0x2EA9554 Slot: 58
	protected virtual bool get_AllowPurchase() { }

	// RVA: 0x2EA95AC Offset: 0x2EA95AC VA: 0x2EA95AC Slot: 59
	protected virtual bool get_RequireOwnedForSelection() { }

	// RVA: 0x2EA9600 Offset: 0x2EA9600 VA: 0x2EA9600 Slot: 60
	protected virtual bool TryHandleStickerSelection(ChatStickerData stickerData) { }

	// RVA: 0x2EA9664 Offset: 0x2EA9664 VA: 0x2EA9664 Slot: 61
	protected virtual void OnSelectionReset() { }

	// RVA: 0x2EA96B8 Offset: 0x2EA96B8 VA: 0x2EA96B8 Slot: 62
	protected virtual void OnMallPurchasePopupShown(UIMallPurchaseController popup) { }

	// RVA: 0x2EA971C Offset: 0x2EA971C VA: 0x2EA971C Slot: 63
	protected virtual bool TryHandleInsufficientCurrency(EInventory.CurrencyType currencyType) { }

	// RVA: 0x2EA9780 Offset: 0x2EA9780 VA: 0x2EA9780
	private UIChatBottomLeftController get_ParentCtrl() { }

	// RVA: 0x2EA990C Offset: 0x2EA990C VA: 0x2EA990C
	private ChatChannelInfo get_m_CurShowChannel() { }

	// RVA: 0x2EA9A24 Offset: 0x2EA9A24 VA: 0x2EA9A24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EA9AD0 Offset: 0x2EA9AD0 VA: 0x2EA9AD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EA9ED0 Offset: 0x2EA9ED0 VA: 0x2EA9ED0
	private void OnStickerTabClick(uint id) { }

	// RVA: 0x2EAA60C Offset: 0x2EAA60C VA: 0x2EAA60C
	private void OnStickerSpriteClick(UiChatStickerSpriteClickContext ctx) { }

	// RVA: 0x2EAA8FC Offset: 0x2EAA8FC VA: 0x2EAA8FC
	private void OnStickerPurchaseBtnClick() { }

	// RVA: 0x2EAAD48 Offset: 0x2EAAD48 VA: 0x2EAAD48
	private void PurchaseSticker() { }

	// RVA: 0x2EAA808 Offset: 0x2EAA808 VA: 0x2EAA808
	protected void OnCloseStickerBtnClick() { }

	// RVA: 0x2EAAE88 Offset: 0x2EAAE88 VA: 0x2EAAE88 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2EAAF00 Offset: 0x2EAAF00 VA: 0x2EAAF00 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2EAAF78 Offset: 0x2EAAF78 VA: 0x2EAAF78
	public void RefreshStickerView() { }

	// RVA: 0x2EAB198 Offset: 0x2EAB198 VA: 0x2EAB198 Slot: 64
	protected virtual void PresentStickerItems(List<ChatStickerData> list) { }

	// RVA: 0x2EAB500 Offset: 0x2EAB500 VA: 0x2EAB500 Slot: 65
	protected virtual void PresentStickerTabs(List<ChatStickerPrice> stickerGroupList) { }

	// RVA: 0x2EAB9BC Offset: 0x2EAB9BC VA: 0x2EAB9BC Slot: 66
	protected virtual IList<StickerSpriteView> get_PresentedStickerViews() { }

	// RVA: 0x2EABA14 Offset: 0x2EABA14 VA: 0x2EABA14 Slot: 67
	protected virtual bool get_IsStickerTabsPresented() { }

	// RVA: 0x2EAA144 Offset: 0x2EAA144 VA: 0x2EAA144
	protected void RefreshStickerOwnership() { }

	// RVA: 0x2EABA74 Offset: 0x2EABA74 VA: 0x2EABA74
	private void UpdateStickerList(uint itemid) { }

	// RVA: 0x2EABC88 Offset: 0x2EABC88 VA: 0x2EABC88
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x2EABD34 Offset: 0x2EABD34 VA: 0x2EABD34 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EABEF4 Offset: 0x2EABEF4 VA: 0x2EABEF4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EABFB0 Offset: 0x2EABFB0 VA: 0x2EABFB0
	public void .ctor() { }

	// RVA: 0x2EAC0BC Offset: 0x2EAC0BC VA: 0x2EAC0BC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2EAC0C4 Offset: 0x2EAC0C4 VA: 0x2EAC0C4
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2EAC0CC Offset: 0x2EAC0CC VA: 0x2EAC0CC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20002
{

	// Fields
	public static readonly UIChatStickerController.<>c <>9; // 0x0
	public static Comparison<ChatStickerPrice> <>9__28_0; // 0x8

	// Methods

	// RVA: 0x2EAC0D4 Offset: 0x2EAC0D4 VA: 0x2EAC0D4
	private static void .cctor() { }

	// RVA: 0x2EAC138 Offset: 0x2EAC138 VA: 0x2EAC138
	public void .ctor() { }

	// RVA: 0x2EAC140 Offset: 0x2EAC140 VA: 0x2EAC140
	internal int <RefreshStickerView>b__28_0(ChatStickerPrice a, ChatStickerPrice b) { }
}
