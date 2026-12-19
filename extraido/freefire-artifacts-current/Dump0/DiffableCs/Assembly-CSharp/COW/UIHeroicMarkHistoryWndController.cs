// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public sealed class UIHeroicMarkHistoryWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 21043
{

	// Fields
	private UIHeroicMarkHistoryWndView m_View; // 0xF0
	private UIModelProfile m_Model; // 0xF8
	private HeroicMarkHistoryPresentation m_History; // 0x100
	private readonly RuleMapping m_BRRule; // 0x108
	private readonly RuleMapping m_CSRule; // 0x110
	private ulong m_AccountId; // 0x118
	private bool m_HasAccount; // 0x120
	private bool m_IsBR; // 0x121
	private bool m_IsUserSelf; // 0x122

	// Methods

	// RVA: 0x339E394 Offset: 0x339E394 VA: 0x339E394
	public static ResourceID GetResourceID() { }

	// RVA: 0x339E440 Offset: 0x339E440 VA: 0x339E440 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x339ED78 Offset: 0x339ED78 VA: 0x339ED78
	public void Init(ulong accountId, string tab) { }

	// RVA: 0x339F094 Offset: 0x339F094 VA: 0x339F094
	private void OnSelectRule(UiSelectRuleContext context) { }

	// RVA: 0x339EFF8 Offset: 0x339EFF8 VA: 0x339EFF8
	private void RefreshHistory() { }

	// RVA: 0x339FB9C Offset: 0x339FB9C VA: 0x339FB9C
	private void OnShareBtnClick() { }

	// RVA: 0x339EF18 Offset: 0x339EF18 VA: 0x339EF18
	private void UpdateShareVisibility() { }

	// RVA: 0x339FD84 Offset: 0x339FD84 VA: 0x339FD84 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x339FE10 Offset: 0x339FE10 VA: 0x339FE10 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x339FE7C Offset: 0x339FE7C VA: 0x339FE7C Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x339FFD0 Offset: 0x339FFD0 VA: 0x339FFD0 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x33A006C Offset: 0x33A006C VA: 0x33A006C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x33A014C Offset: 0x33A014C VA: 0x33A014C Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x33A01BC Offset: 0x33A01BC VA: 0x33A01BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33A0458 Offset: 0x33A0458 VA: 0x33A0458
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33A056C Offset: 0x33A056C VA: 0x33A056C
	private UIHeroicMarkHistorySeasonCardController <OnUIInit>b__10_0(Transform parent) { }

	// RVA: 0x33A0604 Offset: 0x33A0604 VA: 0x33A0604
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33A060C Offset: 0x33A060C VA: 0x33A060C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x33A0614 Offset: 0x33A0614 VA: 0x33A0614
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x33A061C Offset: 0x33A061C VA: 0x33A061C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
