// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVeteranReturnBarrageController : UIBarrageItemBaseController // TypeDefIndex: 23967
{

	// Fields
	private UIVeteranReturnBarrageView m_View; // 0xB0
	private BarrageData m_barrageData; // 0xB8
	private UILeaderBoardTitleSingleController m_LeaderBoardTitleSingleCtrl; // 0xC0
	private UIModelVeteran m_ModelVeteran; // 0xC8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xD0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xD8
	private UIBRRankIconController m_BRRankIconController; // 0xE0
	private UICSRankIconController m_CSRankIconController; // 0xE8

	// Methods

	// RVA: 0x4209384 Offset: 0x4209384 VA: 0x4209384
	public static ResourceID GetResourceID() { }

	// RVA: 0x4209430 Offset: 0x4209430 VA: 0x4209430 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x420969C Offset: 0x420969C VA: 0x420969C Slot: 56
	public override bool SetBarrageData(BarrageData data) { }

	// RVA: 0x42098D4 Offset: 0x42098D4 VA: 0x42098D4
	private void SetFriendOnlineStyle(VetBarrageInfo vetBarrageInfo) { }

	// RVA: 0x4209BAC Offset: 0x4209BAC VA: 0x4209BAC
	private void SetRankAndStreakStyle(VetBarrageInfo vetBarrageInfo, EAttendance.VeteranBarrageType type) { }

	// RVA: 0x420A084 Offset: 0x420A084 VA: 0x420A084
	private void SetWeaponPowerAndGMRankStyle(VetBarrageInfo vetBarrageInfo, EAttendance.VeteranBarrageType type) { }

	// RVA: 0x420A80C Offset: 0x420A80C VA: 0x420A80C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x420A870 Offset: 0x420A870 VA: 0x420A870
	public void .ctor() { }

	// RVA: 0x420A878 Offset: 0x420A878 VA: 0x420A878
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x420A880 Offset: 0x420A880 VA: 0x420A880
	public void <>iFixBaseProxy_OnUIDestory() { }
}
