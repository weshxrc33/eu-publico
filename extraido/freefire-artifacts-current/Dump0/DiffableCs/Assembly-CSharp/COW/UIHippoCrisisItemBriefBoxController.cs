// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisItemBriefBoxController : UIPopupWindowController // TypeDefIndex: 16933
{

	// Fields
	private UIHippoCrisisItemBriefBoxView m_View; // 0xF0
	private EHCPageType m_CurPageType; // 0xF8
	private EHCItemSourceType m_CurItemSource; // 0xFC
	private HippoCrisisOutGameItemUIData m_CurOutGameUIData; // 0x100
	private IHippoCrisisBackPackItemUIData m_CurData; // 0x108
	private HippoCrisisStoreItemData m_CurStoreData; // 0x110
	private uint m_CurItemID; // 0x118
	private uint m_TotalPrice; // 0x11C
	private uint m_TotalWeight; // 0x120
	private MLCCIBBAOAN m_ItemType; // 0x124
	private List<IHippoCrisisBackPackItemUIData> m_Attachments; // 0x128
	private Vector2 m_BigBGSize; // 0x130
	private Vector2 m_SmallBGSize; // 0x138
	private float m_BigBGBtnContainerY; // 0x140
	private float m_SmallBGBtnContainerY; // 0x144
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x148
	private HippoCrisisDragSourceInfo m_CurSourceInfo; // 0x150
	private UIClickMask m_ClickMask; // 0x180
	private List<uint> m_DisplayProperty; // 0x188
	private List<uint> m_MainWeaponAttachmentList; // 0x190
	private Dictionary<int, List<string>> EmptySlotsDescDic; // 0x198
	private List<UIHippoCrisisItemBriefBoxInteractionBtnController> m_BtnCtrlList; // 0x1A0
	private List<UIHippoCrisisWeaponPropertyItemController> m_WeaponPropertyItemCtrlList; // 0x1A8
	private UIHippoCrisisInventoryItemSmallController m_ItemCtrl; // 0x1B0
	private List<UIHippoCrisisInventoryItemSmallController> m_AttachmentItemCtrlList; // 0x1B8
	private CHJDJHMPOJG m_ItemData; // 0x1C0

	// Methods

	// RVA: 0x1FC3200 Offset: 0x1FC3200 VA: 0x1FC3200
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FC32AC Offset: 0x1FC32AC VA: 0x1FC32AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FC34A4 Offset: 0x1FC34A4 VA: 0x1FC34A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FC35F4 Offset: 0x1FC35F4 VA: 0x1FC35F4 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x1FC36A8 Offset: 0x1FC36A8 VA: 0x1FC36A8 Slot: 36
	protected override void OnVisibilityChanged() { }

	[IDTag(2)]
	// RVA: 0x1FC37F8 Offset: 0x1FC37F8 VA: 0x1FC37F8
	public void SetViewData(HippoCrisisOutGameItemUIData item, EHCPageType pageType, EHCItemSourceType itemSourceType, HippoCrisisDragSourceInfo sourceInfo) { }

	[IDTag(1)]
	// RVA: 0x1FC38E0 Offset: 0x1FC38E0 VA: 0x1FC38E0
	public void SetViewData(IHippoCrisisBackPackItemUIData item, EHCPageType pageType, EHCItemSourceType itemSourceType, HippoCrisisDragSourceInfo sourceInfo) { }

	[IDTag(0)]
	// RVA: 0x1FC4EA4 Offset: 0x1FC4EA4 VA: 0x1FC4EA4
	public void SetViewData(HippoCrisisStoreItemData item, EHCPageType pageType, EHCItemSourceType itemSourceType, HippoCrisisDragSourceInfo sourceInfo) { }

	// RVA: 0x1FC4CCC Offset: 0x1FC4CCC VA: 0x1FC4CCC
	private void SetScrollViewWidget() { }

	// RVA: 0x1FC551C Offset: 0x1FC551C VA: 0x1FC551C
	public void StartGuide(UIWidget widget, UIButton button) { }

	// RVA: 0x1FC4B10 Offset: 0x1FC4B10 VA: 0x1FC4B10
	private bool CheckIsConsumable(MLCCIBBAOAN type) { }

	// RVA: 0x1FC4E24 Offset: 0x1FC4E24 VA: 0x1FC4E24
	private void ResetDragScrollView() { }

	// RVA: 0x1FC5408 Offset: 0x1FC5408 VA: 0x1FC5408
	public void AddClickMask() { }

	// RVA: 0x1FC3570 Offset: 0x1FC3570 VA: 0x1FC3570
	public void ClearClickMask() { }

	// RVA: 0x1FC46C4 Offset: 0x1FC46C4 VA: 0x1FC46C4
	private void RefreshItemView() { }

	// RVA: 0x1FC41E4 Offset: 0x1FC41E4 VA: 0x1FC41E4
	private bool CheckAndShowEmptySlotView(HippoCrisisDragSourceInfo sourceInfo) { }

	// RVA: 0x1FC4868 Offset: 0x1FC4868 VA: 0x1FC4868
	private void RefreshItemDetailInfoView() { }

	// RVA: 0x1FC57E8 Offset: 0x1FC57E8 VA: 0x1FC57E8
	private void RefeshAttachment() { }

	// RVA: 0x1FC6204 Offset: 0x1FC6204 VA: 0x1FC6204
	private void RefreshWeaponProperty(bool show) { }

	// RVA: 0x1FC5760 Offset: 0x1FC5760 VA: 0x1FC5760
	private bool CheckNeedShowWeaponProperty(LLKBKJNHFAO.EFGFICOOHDK weaponType) { }

	// RVA: 0x1FC4BDC Offset: 0x1FC4BDC VA: 0x1FC4BDC
	private void RefreshBottomBtnsView(bool isConsumables) { }

	// RVA: 0x1FC73B4 Offset: 0x1FC73B4 VA: 0x1FC73B4
	private void RefreshBlackMarketPageBtnsView() { }

	// RVA: 0x1FC6670 Offset: 0x1FC6670 VA: 0x1FC6670
	private void RefreshInventoryPageBtnsView(bool isConsumables) { }

	// RVA: 0x1FC6DD4 Offset: 0x1FC6DD4 VA: 0x1FC6DD4
	private void RefreshPreStartPageBtnsView(bool isConsumables) { }

	// RVA: 0x1FC791C Offset: 0x1FC791C VA: 0x1FC791C
	private void RefreshMatchResultPageBtnsView() { }

	// RVA: 0x1FC7474 Offset: 0x1FC7474 VA: 0x1FC7474
	private void RefreshInGamePageBtnsView(bool isConsumables) { }

	// RVA: 0x1FC799C Offset: 0x1FC799C VA: 0x1FC799C
	private void RefreshBtnsView(List<HippoCrisisItemBriefBoxBtnData> dataList) { }

	// RVA: 0x1FC8AD0 Offset: 0x1FC8AD0 VA: 0x1FC8AD0
	public HippoCrisisStoreItemData GetCurStoreData() { }

	// RVA: 0x1FC8B30 Offset: 0x1FC8B30 VA: 0x1FC8B30
	public HippoCrisisOutGameItemUIData GetCurOutGameItemUIData() { }

	// RVA: 0x1FC8B90 Offset: 0x1FC8B90 VA: 0x1FC8B90
	public HippoCrisisDragSourceInfo GetCurSourceInfo() { }

	// RVA: 0x1FC8C04 Offset: 0x1FC8C04 VA: 0x1FC8C04
	public EHCPageType GetPageType() { }

	// RVA: 0x1FC8C64 Offset: 0x1FC8C64 VA: 0x1FC8C64
	public void .ctor() { }

	// RVA: 0x1FC9E8C Offset: 0x1FC9E8C VA: 0x1FC9E8C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FC9E94 Offset: 0x1FC9E94 VA: 0x1FC9E94
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1FC9E9C Offset: 0x1FC9E9C VA: 0x1FC9E9C
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x1FC9EA4 Offset: 0x1FC9EA4 VA: 0x1FC9EA4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
