// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHeroicMarkDetailWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 21040
{

	// Fields
	private UIHeroicMarkDetailWndView m_View; // 0xF0
	private UIModelProfile m_Model; // 0xF8
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x100
	private string m_Tab; // 0x108
	private ulong m_CacheAccountID; // 0x110
	private bool isDataReady; // 0x118
	private bool hasInitInfo; // 0x119
	private bool m_IsUserSelf; // 0x11A
	private List<UIHeroicMarkItemCtrl> m_MarkItems; // 0x120
	private uint cellCntPerLine; // 0x128

	// Methods

	// RVA: 0x3399920 Offset: 0x3399920 VA: 0x3399920 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x339A11C Offset: 0x339A11C VA: 0x339A11C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x339A27C Offset: 0x339A27C VA: 0x339A27C
	public static ResourceID GetResourceID() { }

	// RVA: 0x339A328 Offset: 0x339A328 VA: 0x339A328
	private void OnMoreDetailClick() { }

	// RVA: 0x339A384 Offset: 0x339A384 VA: 0x339A384
	private void OnShareBtnClick() { }

	// RVA: 0x339A56C Offset: 0x339A56C VA: 0x339A56C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x339A5F8 Offset: 0x339A5F8 VA: 0x339A5F8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x339A6E4 Offset: 0x339A6E4 VA: 0x339A6E4
	private void OnSelectRule(UiSelectRuleContext ctx) { }

	// RVA: 0x339AF78 Offset: 0x339AF78 VA: 0x339AF78
	private void GotoTab() { }

	// RVA: 0x339A7B8 Offset: 0x339A7B8 VA: 0x339A7B8
	private void RefreshInfo() { }

	// RVA: 0x3399E4C Offset: 0x3399E4C VA: 0x3399E4C
	private void CreateTab() { }

	// RVA: 0x339B218 Offset: 0x339B218 VA: 0x339B218
	public void Init(ulong account_id, string tab) { }

	// RVA: 0x339B08C Offset: 0x339B08C VA: 0x339B08C
	private void UpdateDesc(string tabType) { }

	// RVA: 0x339B394 Offset: 0x339B394 VA: 0x339B394 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x339B474 Offset: 0x339B474 VA: 0x339B474 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x339B4E4 Offset: 0x339B4E4 VA: 0x339B4E4 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x339B638 Offset: 0x339B638 VA: 0x339B638 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x339B6C4 Offset: 0x339B6C4 VA: 0x339B6C4
	public void .ctor() { }

	// RVA: 0x339B78C Offset: 0x339B78C VA: 0x339B78C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x339B794 Offset: 0x339B794 VA: 0x339B794
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x339B79C Offset: 0x339B79C VA: 0x339B79C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x339B7A4 Offset: 0x339B7A4 VA: 0x339B7A4
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TabType // TypeDefIndex: 21039
{

	// Fields
	public int value__; // 0x0
	public const UIHeroicMarkDetailWndController.TabType BR = 0;
	public const UIHeroicMarkDetailWndController.TabType CS = 1;
	public const UIHeroicMarkDetailWndController.TabType CSPEAKTOURNAMENT = 2;
}
