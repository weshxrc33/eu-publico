// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHealRobotController : UIBaseController // TypeDefIndex: 17381
{

	// Fields
	private UIHudHealRobotView m_View; // 0xB0
	private List<Player> m_TmpPendingPlayers; // 0xB8
	private HMGPJFPFGNN m_TargetRescueID; // 0xC0
	private HMGPJFPFGNN m_LockedRescueID; // 0xD8
	private bool m_IsRescuringVisile; // 0xF0
	private KJPJKBKFCCM m_HealRobot; // 0xF8
	private bool m_IsHudActive; // 0x100

	// Methods

	// RVA: 0x222B254 Offset: 0x222B254 VA: 0x222B254
	public static ResourceID GetResourceID() { }

	// RVA: 0x222B308 Offset: 0x222B308 VA: 0x222B308 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x222B484 Offset: 0x222B484 VA: 0x222B484 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x222B678 Offset: 0x222B678 VA: 0x222B678 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x222B90C Offset: 0x222B90C VA: 0x222B90C
	private void UpdateHealRobotLockPlayer(bool isActive) { }

	// RVA: 0x222BE14 Offset: 0x222BE14 VA: 0x222BE14
	private void Update() { }

	// RVA: 0x222C5CC Offset: 0x222C5CC VA: 0x222C5CC
	private void InternalCollectPendingPlayers(Player localPlayer, List<Player> pendingPlayers) { }

	// RVA: 0x222C8C0 Offset: 0x222C8C0 VA: 0x222C8C0
	private void OnCanRescureChanged(bool flag) { }

	// RVA: 0x222C928 Offset: 0x222C928 VA: 0x222C928
	private void OnRescureBtnClicked() { }

	// RVA: 0x222CA48 Offset: 0x222CA48 VA: 0x222CA48
	public void .ctor() { }

	// RVA: 0x222CB74 Offset: 0x222CB74 VA: 0x222CB74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x222CB7C Offset: 0x222CB7C VA: 0x222CB7C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x222CB84 Offset: 0x222CB84 VA: 0x222CB84
	public void <>iFixBaseProxy_OnUIDestory() { }
}
