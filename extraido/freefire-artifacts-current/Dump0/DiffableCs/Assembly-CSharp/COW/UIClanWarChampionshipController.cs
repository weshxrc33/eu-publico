// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarChampionshipController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20105
{

	// Fields
	private UIClanWarChampionshipView m_View; // 0xB0
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xB8
	private UIModelClanWarV2 m_ModelClanWar; // 0xC0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xC8
	private UIClanWarChampionshipInfoController m_InfoController; // 0xD0
	private List<UIClanWarChampionshipProcessItemController> m_ProcessItemCtrls; // 0xD8
	private ClanWarChampionshipStage m_Stage; // 0xE0
	private const uint WEB_VIEW_CONFIG_SUBTYPE = 1;

	// Methods

	// RVA: 0x2F3723C Offset: 0x2F3723C VA: 0x2F3723C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F372E8 Offset: 0x2F372E8 VA: 0x2F372E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F3774C Offset: 0x2F3774C VA: 0x2F3774C
	public void RefreshView() { }

	// RVA: 0x2F37838 Offset: 0x2F37838 VA: 0x2F37838
	private void RefreshTitle() { }

	// RVA: 0x2F37C98 Offset: 0x2F37C98 VA: 0x2F37C98
	private void RefreshLeftStages() { }

	// RVA: 0x2F37B44 Offset: 0x2F37B44 VA: 0x2F37B44
	private void RefreshMatchHistoryBtn() { }

	// RVA: 0x2F385A4 Offset: 0x2F385A4 VA: 0x2F385A4
	private void CheckMatchStateReddot() { }

	// RVA: 0x2F37AC4 Offset: 0x2F37AC4 VA: 0x2F37AC4
	private void RefreshRighiInfo() { }

	// RVA: 0x2F386DC Offset: 0x2F386DC VA: 0x2F386DC
	private void OpenRightInfo() { }

	// RVA: 0x2F389D0 Offset: 0x2F389D0 VA: 0x2F389D0
	private void OnMatchStateBtnClick() { }

	// RVA: 0x2F38BD4 Offset: 0x2F38BD4 VA: 0x2F38BD4
	private void OnShareBtnClick() { }

	// RVA: 0x2F38D30 Offset: 0x2F38D30 VA: 0x2F38D30 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2F38EA4 Offset: 0x2F38EA4 VA: 0x2F38EA4 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2F39008 Offset: 0x2F39008 VA: 0x2F39008
	private void ShowTipsWeb() { }

	// RVA: 0x2F39110 Offset: 0x2F39110 VA: 0x2F39110 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F39174 Offset: 0x2F39174 VA: 0x2F39174 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F39338 Offset: 0x2F39338 VA: 0x2F39338 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F393F4 Offset: 0x2F393F4 VA: 0x2F393F4
	public void .ctor() { }

	// RVA: 0x2F394AC Offset: 0x2F394AC VA: 0x2F394AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F394B4 Offset: 0x2F394B4 VA: 0x2F394B4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2F394BC Offset: 0x2F394BC VA: 0x2F394BC
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x2F394C4 Offset: 0x2F394C4 VA: 0x2F394C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
