// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombController : UIHudButtonBaseController // TypeDefIndex: 21159
{

	// Fields
	private UIHudBombView m_View; // 0xB8
	private string PlantBombIcon; // 0xC0
	private string RemoveBombIcon; // 0xC8
	private string PlantBombHintLocTxt; // 0xD0
	private string RemoveBombHintLocTxt; // 0xD8
	private bool m_NeedShow; // 0xE0
	private bool m_MustHide; // 0xE1

	// Methods

	// RVA: 0x3415920 Offset: 0x3415920 VA: 0x3415920
	public static ResourceID GetResourceID() { }

	// RVA: 0x34159CC Offset: 0x34159CC VA: 0x34159CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34160A4 Offset: 0x34160A4 VA: 0x34160A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3416624 Offset: 0x3416624 VA: 0x3416624 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x34166AC Offset: 0x34166AC VA: 0x34166AC
	public void SetBombButtonStatus(bool isAttackSide) { }

	// RVA: 0x34167D8 Offset: 0x34167D8 VA: 0x34167D8
	public void OnEnterBombArea(int value, bool isEnter) { }

	// RVA: 0x3416AEC Offset: 0x3416AEC VA: 0x3416AEC
	public void OnEnterBombLevelObject(uint objectID, bool isEnter) { }

	// RVA: 0x3416DC8 Offset: 0x3416DC8 VA: 0x3416DC8
	public void OnPreparationStart() { }

	// RVA: 0x3416E3C Offset: 0x3416E3C VA: 0x3416E3C
	public void OnPreparationCancel() { }

	// RVA: 0x341702C Offset: 0x341702C VA: 0x341702C
	public void OnPreparationEnd(bool flag) { }

	// RVA: 0x34170AC Offset: 0x34170AC VA: 0x34170AC
	private void OnPlayerInvBombCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x341728C Offset: 0x341728C VA: 0x341728C
	public void OnRoundChange(byte data) { }

	// RVA: 0x3417310 Offset: 0x3417310 VA: 0x3417310
	public void OnMustHideBombButton() { }

	// RVA: 0x3417390 Offset: 0x3417390 VA: 0x3417390
	public void OnPlayerDead() { }

	// RVA: 0x341740C Offset: 0x341740C VA: 0x341740C
	public void OnStartNewPhase(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x34174FC Offset: 0x34174FC VA: 0x34174FC
	public void .ctor() { }

	// RVA: 0x34175D4 Offset: 0x34175D4 VA: 0x34175D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34175DC Offset: 0x34175DC VA: 0x34175DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
