// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudNameBattleFlagController : UIHudNameBaseController // TypeDefIndex: 21708
{

	// Fields
	private LevelBattleFlag bindedLevelObject; // 0x108
	private BattleFlagConfigData m_ConfigData; // 0x110
	private UIHudNameBattleFlagView m_View; // 0x118
	private UIBRRankIconController m_BRRankIconController; // 0x120
	private UICSRankIconController m_CSRankIconController; // 0x128

	// Methods

	// RVA: 0x3727F24 Offset: 0x3727F24 VA: 0x3727F24
	public static ResourceID GetResourceID() { }

	// RVA: 0x3727FD0 Offset: 0x3727FD0 VA: 0x3727FD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3728174 Offset: 0x3728174 VA: 0x3728174
	public void BindLevelObject(LevelBattleFlag battle_flag) { }

	// RVA: 0x3728D94 Offset: 0x3728D94 VA: 0x3728D94
	public void ClearBind() { }

	// RVA: 0x37282F8 Offset: 0x37282F8 VA: 0x37282F8
	private void RefreshName() { }

	// RVA: 0x37283C8 Offset: 0x37283C8 VA: 0x37283C8
	private void RefreshClanName() { }

	// RVA: 0x372859C Offset: 0x372859C VA: 0x372859C
	private void RefreshBRRank() { }

	// RVA: 0x3728998 Offset: 0x3728998 VA: 0x3728998
	private void RefreshCSRank() { }

	// RVA: 0x3728F4C Offset: 0x3728F4C VA: 0x3728F4C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x37290BC Offset: 0x37290BC VA: 0x37290BC Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x372911C Offset: 0x372911C VA: 0x372911C Slot: 76
	protected override bool IsVisibleWithZoneType(int zonetype) { }

	// RVA: 0x3729188 Offset: 0x3729188 VA: 0x3729188
	public void .ctor() { }

	// RVA: 0x3729210 Offset: 0x3729210 VA: 0x3729210
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3729214 Offset: 0x3729214 VA: 0x3729214
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x37292A0 Offset: 0x37292A0 VA: 0x37292A0
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x37292F4 Offset: 0x37292F4 VA: 0x37292F4
	public bool <>iFixBaseProxy_IsVisibleWithZoneType(int P0) { }
}
