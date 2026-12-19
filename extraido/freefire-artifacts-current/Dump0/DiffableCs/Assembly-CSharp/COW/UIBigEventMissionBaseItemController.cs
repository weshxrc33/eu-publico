// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIBigEventMissionBaseItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 14767
{

	// Fields
	protected UILabel LabelDescription; // 0xB0
	protected GameObject UnClaimableGo; // 0xB8
	protected UIButton ClaimableBtn; // 0xC0
	protected GameObject ClaimedGo; // 0xC8
	protected UILabel LabelProcess; // 0xD0
	protected GameObject GotoBtnGo; // 0xD8
	protected UIButton GotoBtn; // 0xE0
	protected UITable BtnGrounp; // 0xE8
	protected UIGrid ItemGrid; // 0xF0
	protected int MAXTASKNUM; // 0xF8
	protected BigEventMissionData m_MissionData; // 0x100
	protected List<UIStandardItemMiniController> m_ListRewardItemCtrl; // 0x108

	// Methods

	// RVA: 0x1712604 Offset: 0x1712604 VA: 0x1712604
	public static ResourceID GetResourceID() { }

	//  Slot: 59
	protected abstract UICommonRewardWndController.WndStyleEnum GetRewardWndStyle();

	//  Slot: 60
	protected abstract ELimitedEvent.EventID GetBigEventID();

	// RVA: 0x17126A8 Offset: 0x17126A8 VA: 0x17126A8 Slot: 61
	protected virtual UIModelBigEvent.EBigEventEntranceID GetEntranceID() { }

	// RVA: 0x1712700 Offset: 0x1712700 VA: 0x1712700 Slot: 62
	protected virtual string GetReceiveLogKey() { }

	// RVA: 0x1712780 Offset: 0x1712780 VA: 0x1712780 Slot: 63
	protected virtual string GetGotoLogKey() { }

	// RVA: 0x1712800 Offset: 0x1712800 VA: 0x1712800 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1712A10 Offset: 0x1712A10 VA: 0x1712A10 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1712B9C Offset: 0x1712B9C VA: 0x1712B9C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1712C2C Offset: 0x1712C2C VA: 0x1712C2C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1712CBC Offset: 0x1712CBC VA: 0x1712CBC Slot: 64
	protected virtual void RefreshView() { }

	// RVA: 0x1713554 Offset: 0x1713554 VA: 0x1713554 Slot: 65
	protected virtual void RefreshAward() { }

	// RVA: 0x1713A88 Offset: 0x1713A88 VA: 0x1713A88 Slot: 66
	protected virtual UIStandardItemMiniController OpenRewardItemController(Transform parent) { }

	// RVA: 0x1713B60 Offset: 0x1713B60 VA: 0x1713B60 Slot: 67
	protected virtual void LogClick(string posfix) { }

	// RVA: 0x1713D38 Offset: 0x1713D38 VA: 0x1713D38 Slot: 68
	protected virtual void OnClickBtnReceive() { }

	// RVA: 0x1713F38 Offset: 0x1713F38 VA: 0x1713F38 Slot: 69
	protected virtual void OnClickGotoBtn() { }

	// RVA: 0x1714078 Offset: 0x1714078 VA: 0x1714078
	protected void .ctor() { }

	// RVA: 0x1714110 Offset: 0x1714110 VA: 0x1714110
	public void <>iFixBaseProxy_OnUIInit() { }
}
