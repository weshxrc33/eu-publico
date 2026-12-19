// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventPeakDayWndBaseController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15464
{

	// Fields
	protected UIBigEventPeakDayWndBaseView m_View; // 0xF0
	protected UIModelActivity m_ModelActivity; // 0xF8
	protected ClientActivityDesc m_PeakDayDesc; // 0x100
	private List<UIStandardItemMiniController> itemList; // 0x108
	protected bool itemMiniTween; // 0x110
	public bool ShowFirstItemName; // 0x111

	// Methods

	// RVA: 0x19DE138 Offset: 0x19DE138 VA: 0x19DE138 Slot: 80
	public virtual ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x19DE18C Offset: 0x19DE18C VA: 0x19DE18C Slot: 81
	public virtual EActivity.SubType GetActivitySubType() { }

	// RVA: 0x19DE1E0 Offset: 0x19DE1E0 VA: 0x19DE1E0 Slot: 82
	public virtual UIStandardItemMiniController GetItemController() { }

	// RVA: 0x19DE2CC Offset: 0x19DE2CC VA: 0x19DE2CC Slot: 83
	public virtual string GetPeakDayLoginKey() { }

	// RVA: 0x19DE34C Offset: 0x19DE34C VA: 0x19DE34C Slot: 84
	public virtual string GetPeakDayExpiredKey() { }

	// RVA: 0x19DE3CC Offset: 0x19DE3CC VA: 0x19DE3CC Slot: 85
	public virtual string GetPeakDayTitleKey() { }

	// RVA: 0x19DE44C Offset: 0x19DE44C VA: 0x19DE44C Slot: 86
	public virtual UICommonRewardWndController.WndStyleEnum GetRewandWndStyle() { }

	// RVA: 0x19DE4A0 Offset: 0x19DE4A0 VA: 0x19DE4A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19DF708 Offset: 0x19DF708 VA: 0x19DF708 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19DF80C Offset: 0x19DF80C VA: 0x19DF80C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19DF87C Offset: 0x19DF87C VA: 0x19DF87C
	private void CloseAllItem() { }

	// RVA: 0x19DFA2C Offset: 0x19DFA2C VA: 0x19DFA2C Slot: 87
	public virtual void CloseUI() { }

	// RVA: 0x19DE65C Offset: 0x19DE65C VA: 0x19DE65C
	public void SetViewData() { }

	// RVA: 0x19DFA88 Offset: 0x19DFA88 VA: 0x19DFA88 Slot: 88
	protected virtual void OnBtnClaimClick() { }

	// RVA: 0x19DFBA8 Offset: 0x19DFBA8 VA: 0x19DFBA8 Slot: 89
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19DFC80 Offset: 0x19DFC80 VA: 0x19DFC80 Slot: 90
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19DFD04 Offset: 0x19DFD04 VA: 0x19DFD04
	public void .ctor() { }

	// RVA: 0x19DFD90 Offset: 0x19DFD90 VA: 0x19DFD90
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19DFD98 Offset: 0x19DFD98 VA: 0x19DFD98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19DFDA0 Offset: 0x19DFDA0 VA: 0x19DFDA0
	public void <>iFixBaseProxy_OnUIOpen() { }
}
