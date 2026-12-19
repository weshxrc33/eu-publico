// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDArmsRaceTeamMatchInfoController : UIBaseController // TypeDefIndex: 15895
{

	// Fields
	private UIHUDArmsRaceTeamMatchInfoView m_View; // 0xB0
	private int m_SelfArmLevel; // 0xB8
	private int m_OpponentArmLevel; // 0xBC
	private uint m_GameEndTimeMS; // 0xC0
	private uint mSeconds; // 0xC4
	private StringBuilder m_Timer; // 0xC8

	// Methods

	// RVA: 0x1B36E38 Offset: 0x1B36E38 VA: 0x1B36E38
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B36EDC Offset: 0x1B36EDC VA: 0x1B36EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B37350 Offset: 0x1B37350 VA: 0x1B37350 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1B37648 Offset: 0x1B37648 VA: 0x1B37648
	private void OnGameArmsListCome() { }

	// RVA: 0x1B37B88 Offset: 0x1B37B88 VA: 0x1B37B88
	private void UpdateMaxLevel() { }

	// RVA: 0x1B37DA0 Offset: 0x1B37DA0 VA: 0x1B37DA0
	private void OnBattleTimeCome(uint id) { }

	// RVA: 0x1B37E08 Offset: 0x1B37E08 VA: 0x1B37E08
	private void OnSelfArmLevelCome(int value) { }

	// RVA: 0x1B37E6C Offset: 0x1B37E6C VA: 0x1B37E6C
	private void OnOpponentArmLevelCome(int value) { }

	// RVA: 0x1B376B0 Offset: 0x1B376B0 VA: 0x1B376B0
	private void UpdateSelfArmInfo() { }

	// RVA: 0x1B3791C Offset: 0x1B3791C VA: 0x1B3791C
	private void UpdateOpponentArmInfo() { }

	// RVA: 0x1B37ED0 Offset: 0x1B37ED0 VA: 0x1B37ED0
	private void SetWeaponIcon(uint weaponID, UISprite uiSprite) { }

	// RVA: 0x1B38000 Offset: 0x1B38000 VA: 0x1B38000
	private void Update() { }

	// RVA: 0x1B3821C Offset: 0x1B3821C VA: 0x1B3821C
	private void OpenScoreBoard() { }

	// RVA: 0x1B38314 Offset: 0x1B38314 VA: 0x1B38314
	public void .ctor() { }

	// RVA: 0x1B3839C Offset: 0x1B3839C VA: 0x1B3839C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B383A4 Offset: 0x1B383A4 VA: 0x1B383A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
