// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UICSGameScene : UIInGameScene, ILvlObjHPRecycler // TypeDefIndex: 27640
{

	// Fields
	private Dictionary<ulong, UIBaseController> m_LvlObjHPControllers; // 0x1160
	private UIHudBuffIntroController m_BuffIntroCtrl; // 0x1168
	private UIHudCSRandomBuffEntryController randomBuffEntryController; // 0x1170
	public UIHudCSRandomBuffController randomBuffCtrl; // 0x1178
	protected UIHudCSChooseSkillConfirmController m_CSChooseSkillConfirmCtrl; // 0x1180

	// Methods

	// RVA: 0x4EB9A78 Offset: 0x4EB9A78 VA: 0x4EB9A78 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EB9B98 Offset: 0x4EB9B98 VA: 0x4EB9B98 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EB9EA4 Offset: 0x4EB9EA4 VA: 0x4EB9EA4 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EBA1B0 Offset: 0x4EBA1B0 VA: 0x4EBA1B0
	public void OnShowBuffIntro(UiHudShowBuffIntroContext ctx) { }

	// RVA: 0x4EBA430 Offset: 0x4EBA430 VA: 0x4EBA430
	private void ShowRandomBuff(bool show) { }

	// RVA: 0x4EBA4A8 Offset: 0x4EBA4A8 VA: 0x4EBA4A8
	private void ShowCSRandomBuffEntry(bool show) { }

	// RVA: 0x4EBA780 Offset: 0x4EBA780 VA: 0x4EBA780
	private void ShowCSRandomBuff(bool show) { }

	// RVA: 0x4EBAA90 Offset: 0x4EBAA90 VA: 0x4EBAA90 Slot: 61
	protected override bool IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x4EBAB70 Offset: 0x4EBAB70 VA: 0x4EBAB70 Slot: 85
	protected override bool IsGameModeNeedSkySurfing() { }

	// RVA: 0x4EBABCC Offset: 0x4EBABCC VA: 0x4EBABCC Slot: 86
	protected override bool IsGameModeNeedCannon() { }

	// RVA: 0x4EBAC28 Offset: 0x4EBAC28 VA: 0x4EBAC28
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4EBAF28 Offset: 0x4EBAF28 VA: 0x4EBAF28
	public Vector3 GetGlobalMissionPos() { }

	// RVA: 0x4EBB030 Offset: 0x4EBB030 VA: 0x4EBB030
	private void OnLvlObjHPChanged(LvlobjHpChangedContext ctx) { }

	// RVA: 0x4EBB254 Offset: 0x4EBB254 VA: 0x4EBB254 Slot: 89
	public void RecycleLvlObjHPHud(uint id, DJPPHMNBDGN lvlObjType) { }

	// RVA: 0x4EBB464 Offset: 0x4EBB464 VA: 0x4EBB464
	public void .ctor() { }

	// RVA: 0x4EBB520 Offset: 0x4EBB520 VA: 0x4EBB520
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4EBB528 Offset: 0x4EBB528 VA: 0x4EBB528
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EBB530 Offset: 0x4EBB530 VA: 0x4EBB530
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EBB538 Offset: 0x4EBB538 VA: 0x4EBB538
	public bool <>iFixBaseProxy_IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x4EBB540 Offset: 0x4EBB540 VA: 0x4EBB540
	public bool <>iFixBaseProxy_IsGameModeNeedSkySurfing() { }

	// RVA: 0x4EBB548 Offset: 0x4EBB548 VA: 0x4EBB548
	public bool <>iFixBaseProxy_IsGameModeNeedCannon() { }
}
