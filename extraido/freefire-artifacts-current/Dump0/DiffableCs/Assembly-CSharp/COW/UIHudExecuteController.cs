// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudExecuteController : UIBaseController // TypeDefIndex: 21361
{

	// Fields
	private UIHudExecuteView m_View; // 0xB0
	private HMGPJFPFGNN m_TargetExecuteID; // 0xB8
	private HMGPJFPFGNN m_LastTargetExecuteID; // 0xD0
	private Vector3 diffPos; // 0xE8
	private Vector3 currentPos; // 0xF4
	private Transform tr; // 0x100
	private bool m_IsExecuting; // 0x108
	private bool m_IsRescuringVisile; // 0x109
	private bool m_IsHealRobotVisible; // 0x10A
	private bool m_IsForceTutorialExecuteHighlightShown; // 0x10B
	private const string EXECUTE_ICON = "UI_Icon_Execution";
	private const string RESCURE_ICON = "help";
	private const TutorialEventEnum FORCE_TUTORIAL_EXECUTE_HIGHLIGHT = 290;
	private List<Player> m_TmpPendingPlayers; // 0x110

	// Methods

	// RVA: 0x34FA6FC Offset: 0x34FA6FC VA: 0x34FA6FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x34FA7A8 Offset: 0x34FA7A8 VA: 0x34FA7A8 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x34FA808 Offset: 0x34FA808 VA: 0x34FA808
	public static bool DontDestroy() { }

	// RVA: 0x34FA854 Offset: 0x34FA854 VA: 0x34FA854 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34FA9D0 Offset: 0x34FA9D0 VA: 0x34FA9D0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x34FAE80 Offset: 0x34FAE80 VA: 0x34FAE80 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34FB304 Offset: 0x34FB304 VA: 0x34FB304
	private void InternalCollectPendingEnemies(Player localPlayer, List<Player> pendingPlayers) { }

	// RVA: 0x34FB860 Offset: 0x34FB860 VA: 0x34FB860
	private void CheckExecutionSkillStatus() { }

	// RVA: 0x34FC52C Offset: 0x34FC52C VA: 0x34FC52C
	private void Update() { }

	// RVA: 0x34FCA74 Offset: 0x34FCA74 VA: 0x34FCA74
	public void ModifyRescurePos(Vector3 pos) { }

	// RVA: 0x34FCB2C Offset: 0x34FCB2C VA: 0x34FCB2C
	public void SetChangePos(Vector3 pos) { }

	// RVA: 0x34FCBB8 Offset: 0x34FCBB8 VA: 0x34FCBB8
	private void OnCancelExecuteBtnClicked() { }

	// RVA: 0x34FCE2C Offset: 0x34FCE2C VA: 0x34FCE2C
	private void OnRescureBtnClicked() { }

	// RVA: 0x34FD2C4 Offset: 0x34FD2C4 VA: 0x34FD2C4
	private void OnHudSettingChanged() { }

	// RVA: 0x34FD320 Offset: 0x34FD320 VA: 0x34FD320
	private void OnLocalFireBtnDown() { }

	// RVA: 0x34FD488 Offset: 0x34FD488 VA: 0x34FD488
	private void OnCanRescureChanged(bool flag) { }

	// RVA: 0x34FD58C Offset: 0x34FD58C VA: 0x34FD58C
	private void OnCanHealRobotChanged(bool flag) { }

	// RVA: 0x34FC3A4 Offset: 0x34FC3A4 VA: 0x34FC3A4
	private void TryShowForceTutorialExecuteHighlight() { }

	// RVA: 0x34FADCC Offset: 0x34FADCC VA: 0x34FADCC
	private void HideForceTutorialExecuteHighlight() { }

	// RVA: 0x34FD710 Offset: 0x34FD710 VA: 0x34FD710
	public void .ctor() { }

	// RVA: 0x34FD83C Offset: 0x34FD83C VA: 0x34FD83C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x34FD844 Offset: 0x34FD844 VA: 0x34FD844
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34FD84C Offset: 0x34FD84C VA: 0x34FD84C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x34FD854 Offset: 0x34FD854 VA: 0x34FD854
	public void <>iFixBaseProxy_OnUIDestory() { }
}
