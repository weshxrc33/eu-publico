// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDArmsRaceMatchInfoController : UIBaseController // TypeDefIndex: 15891
{

	// Fields
	private UIHUDArmsRaceMatchInfoView m_View; // 0xB0
	private int m_SelfRank; // 0xB8
	private int m_SelfArmLevel; // 0xBC
	private int m_TopArmLevel; // 0xC0
	private uint m_GameEndTimeMS; // 0xC4
	private uint mSeconds; // 0xC8
	private StringBuilder m_Timer; // 0xD0

	// Methods

	// RVA: 0x1B34088 Offset: 0x1B34088 VA: 0x1B34088
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B3412C Offset: 0x1B3412C VA: 0x1B3412C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B34588 Offset: 0x1B34588 VA: 0x1B34588 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1B34858 Offset: 0x1B34858 VA: 0x1B34858
	private void OnGameArmsListCome() { }

	// RVA: 0x1B350F4 Offset: 0x1B350F4 VA: 0x1B350F4
	private void OnBattleTimeCome(uint id) { }

	// RVA: 0x1B3515C Offset: 0x1B3515C VA: 0x1B3515C
	private void OnSelfArmLevelCome(int value) { }

	// RVA: 0x1B351C0 Offset: 0x1B351C0 VA: 0x1B351C0
	private void OnSelfRankCome(int value) { }

	// RVA: 0x1B35224 Offset: 0x1B35224 VA: 0x1B35224
	private void OnTopPlayerArmLevelCome(int value) { }

	// RVA: 0x1B34EDC Offset: 0x1B34EDC VA: 0x1B34EDC
	private void UpdateMaxLevel() { }

	// RVA: 0x1B348C8 Offset: 0x1B348C8 VA: 0x1B348C8
	private void UpdateSelfArmInfo() { }

	// RVA: 0x1B34C70 Offset: 0x1B34C70 VA: 0x1B34C70
	private void UpdateTopArmInfo() { }

	// RVA: 0x1B34B34 Offset: 0x1B34B34 VA: 0x1B34B34
	private void UpdateSelfRank() { }

	// RVA: 0x1B35288 Offset: 0x1B35288 VA: 0x1B35288
	private void SetWeaponIcon(uint weaponID, UISprite uiSprite) { }

	// RVA: 0x1B353B8 Offset: 0x1B353B8 VA: 0x1B353B8
	private void Update() { }

	// RVA: 0x1B355D4 Offset: 0x1B355D4 VA: 0x1B355D4
	public void .ctor() { }

	// RVA: 0x1B3566C Offset: 0x1B3566C VA: 0x1B3566C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B35674 Offset: 0x1B35674 VA: 0x1B35674
	public void <>iFixBaseProxy_OnUIDestory() { }
}
