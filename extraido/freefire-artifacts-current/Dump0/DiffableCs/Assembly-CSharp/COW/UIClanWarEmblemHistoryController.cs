// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanWarEmblemHistoryController : UIPopupWindowController, IEasyList // TypeDefIndex: 20117
{

	// Fields
	private UIClanWarEmblemHistoryView m_View; // 0xF0
	private List<UIClanWarEmblemHistoryItemController> m_Items; // 0xF8
	private UIModelClan m_ModelClan; // 0x100
	private UIModelClanWarV2 m_ModelClanWar; // 0x108
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x110
	private UIClanWarEmblemHistoryItemController m_RegionGloryItem; // 0x118
	private UIClanWarEmblemHistoryItemController m_GlobalGloryItem; // 0x120
	private ulong m_ClanId; // 0x128
	private uint m_CurSelectTitleId; // 0x130
	private uint m_CurEquipTitleId; // 0x134

	// Methods

	// RVA: 0x2F468F0 Offset: 0x2F468F0 VA: 0x2F468F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F4699C Offset: 0x2F4699C VA: 0x2F4699C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F46E14 Offset: 0x2F46E14 VA: 0x2F46E14 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2F46EF4 Offset: 0x2F46EF4 VA: 0x2F46EF4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2F46F64 Offset: 0x2F46F64 VA: 0x2F46F64 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2F46FF0 Offset: 0x2F46FF0 VA: 0x2F46FF0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2F470FC Offset: 0x2F470FC VA: 0x2F470FC
	public void SetViewData(ulong clanId, bool showDesc = true) { }

	// RVA: 0x2F47E0C Offset: 0x2F47E0C VA: 0x2F47E0C
	private void OnClickShareBtn() { }

	// RVA: 0x2F47F68 Offset: 0x2F47F68 VA: 0x2F47F68
	private void OnItemSelect(uint titleId) { }

	// RVA: 0x2F47FD0 Offset: 0x2F47FD0 VA: 0x2F47FD0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F480D0 Offset: 0x2F480D0 VA: 0x2F480D0
	public void .ctor() { }

	// RVA: 0x2F4815C Offset: 0x2F4815C VA: 0x2F4815C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F48164 Offset: 0x2F48164 VA: 0x2F48164
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2F4816C Offset: 0x2F4816C VA: 0x2F4816C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x2F48174 Offset: 0x2F48174 VA: 0x2F48174
	public void <>iFixBaseProxy_OnUIClose() { }
}
