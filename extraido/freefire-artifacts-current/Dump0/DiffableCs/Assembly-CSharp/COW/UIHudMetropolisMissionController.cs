// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMissionController : UIBaseController, IEasyList // TypeDefIndex: 17973
{

	// Fields
	private UIHudMetropolisMissionView m_View; // 0xB0
	private IJMOAKEGACF m_CurSelectedFactionID; // 0xB8
	private bool m_IsNeedToRefreshMission; // 0xBC

	// Methods

	// RVA: 0x2535128 Offset: 0x2535128 VA: 0x2535128
	public static ResourceID GetResourceID() { }

	// RVA: 0x25351D4 Offset: 0x25351D4 VA: 0x25351D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2535D7C Offset: 0x2535D7C VA: 0x2535D7C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2536030 Offset: 0x2536030 VA: 0x2536030 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2536190 Offset: 0x2536190 VA: 0x2536190 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2536200 Offset: 0x2536200 VA: 0x2536200
	private void OnMetropolisAreaTrack() { }

	// RVA: 0x2535E18 Offset: 0x2535E18 VA: 0x2535E18
	private void RefreshMissionListByFactionId(IJMOAKEGACF factionID = 0) { }

	// RVA: 0x2536274 Offset: 0x2536274 VA: 0x2536274
	private void OnClickPoliceBtn() { }

	// RVA: 0x25362D8 Offset: 0x25362D8 VA: 0x25362D8
	private void OnClickCriminalBtn() { }

	// RVA: 0x253633C Offset: 0x253633C VA: 0x253633C
	private void OnClickPrisonerBtn() { }

	// RVA: 0x25363A0 Offset: 0x25363A0 VA: 0x25363A0
	private void OnRefreshMissionList() { }

	// RVA: 0x2536570 Offset: 0x2536570 VA: 0x2536570
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x25365D8 Offset: 0x25365D8 VA: 0x25365D8
	private void OnUpdateBonus() { }

	// RVA: 0x2535908 Offset: 0x2535908 VA: 0x2535908
	private void RefreshBonusInfo() { }

	// RVA: 0x2536638 Offset: 0x2536638 VA: 0x2536638
	private void OnClickCloseBtn() { }

	// RVA: 0x25356C8 Offset: 0x25356C8 VA: 0x25356C8
	private void RefreshTabInfo(IJMOAKEGACF faction) { }

	// RVA: 0x25366AC Offset: 0x25366AC VA: 0x25366AC
	public void .ctor() { }

	// RVA: 0x2536734 Offset: 0x2536734 VA: 0x2536734
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x253673C Offset: 0x253673C VA: 0x253673C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
