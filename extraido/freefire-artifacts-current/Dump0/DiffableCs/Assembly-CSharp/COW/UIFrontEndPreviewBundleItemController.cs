// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewBundleItemController : UIEasyListItemController // TypeDefIndex: 24205
{

	// Fields
	private UIFrontEndPreviewBundleItemView m_View; // 0xC8
	private CSSharedItemData m_itData; // 0xD0
	private UIModelInventory m_ModelInventory; // 0xD8
	private ShowBoostAvatarParams m_ShowBoostAvatarParmas; // 0xE0
	private BaseItemInfo m_Data; // 0xE8
	private uint m_Index; // 0xF0
	private UIStandardItemMini2Controller ctrl; // 0xF8
	private bool m_IsItemABReady; // 0x100
	private bool m_RefreshPreview; // 0x101
	private const uint m_itemClothFemaleMin = 203000578;
	private const uint m_itemClothFemaleMax = 203999999;
	private const uint m_itemClothMaleMin = 211000343;
	private const uint m_itemClothMaleMax = 211999999;
	private const string HIDDEN_PAGE_DESC_TITLE_KEY = "T_34_XY_HYPERBOOK_HIDDENTITLE";
	private const string HIDDEN_PAGE_DESC_CONTENT_KEY = "T_34_XY_HYPERBOOK_HIDDENDEC";
	private uint m_OriginalItemID; // 0x104
	private uint m_ClothesSetID; // 0x108
	private UISmallDetailTipsController m_CurrentTips; // 0x110
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x118

	// Methods

	// RVA: 0x42F3600 Offset: 0x42F3600 VA: 0x42F3600
	public static ResourceID GetResourceID() { }

	// RVA: 0x42F36AC Offset: 0x42F36AC VA: 0x42F36AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42F39AC Offset: 0x42F39AC VA: 0x42F39AC
	public void SetFrontEndPreviewComponent(FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x42F3A1C Offset: 0x42F3A1C VA: 0x42F3A1C
	public void SetRefreshPreviewState(bool flag) { }

	// RVA: 0x42F3A7C Offset: 0x42F3A7C VA: 0x42F3A7C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x42F4888 Offset: 0x42F4888 VA: 0x42F4888
	private void SetTreasureBoxProbabilityState() { }

	// RVA: 0x42F46F0 Offset: 0x42F46F0 VA: 0x42F46F0
	private void SetTreasureBoxProbabilityStateOnUnSelect() { }

	// RVA: 0x42F47E8 Offset: 0x42F47E8 VA: 0x42F47E8
	public bool CheckIDInvaild(uint itemid) { }

	// RVA: 0x42F49A4 Offset: 0x42F49A4 VA: 0x42F49A4 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x42F4A30 Offset: 0x42F4A30 VA: 0x42F4A30
	public void RefreshData() { }

	// RVA: 0x42F5258 Offset: 0x42F5258 VA: 0x42F5258
	public void SetOriginalItemID(uint id) { }

	// RVA: 0x42F52C0 Offset: 0x42F52C0 VA: 0x42F52C0
	public void SetClothesSetID(uint id) { }

	// RVA: 0x42F5328 Offset: 0x42F5328 VA: 0x42F5328 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x42F4F40 Offset: 0x42F4F40 VA: 0x42F4F40
	private void CheckItemABReady(uint itemID) { }

	// RVA: 0x42F5038 Offset: 0x42F5038 VA: 0x42F5038
	private bool CheckIsHyperBookHiddenPageItem(uint originalID, uint itemID) { }

	// RVA: 0x42F544C Offset: 0x42F544C VA: 0x42F544C
	public void .ctor() { }

	// RVA: 0x42F545C Offset: 0x42F545C VA: 0x42F545C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42F5464 Offset: 0x42F5464 VA: 0x42F5464
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x42F546C Offset: 0x42F546C VA: 0x42F546C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
