// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSCombatLoseController : UIBaseController // TypeDefIndex: 15064
{

	// Fields
	private UINB2RESYSCombatLoseView m_View; // 0xB0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xB8
	private UIModelBigEvent m_ModelBigEvent; // 0xC0
	private UINB2RESYSSpine.RoleSpineHelper m_LoseSpine; // 0xC8
	private List<UIStandardItemMiniController> m_RewardItemCtrls; // 0xD0
	private const float RATE_ROLL_DURATION = 0.5;
	private uint m_RateBefore; // 0xD8
	private uint m_RateAfter; // 0xDC
	private float m_RateRollTimer; // 0xE0
	public Action OnLoseBgBtnClick; // 0xE8
	public Action OnCombatAgainBtnClick; // 0xF0
	public Action OnReplayBtnClick; // 0xF8

	// Methods

	// RVA: 0x183D4B0 Offset: 0x183D4B0 VA: 0x183D4B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x183D55C Offset: 0x183D55C VA: 0x183D55C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x183D924 Offset: 0x183D924 VA: 0x183D924 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1836D44 Offset: 0x1836D44 VA: 0x1836D44
	public void RefreshView(UIModelNB2RESYS.CombatResult combatData, int m_RandomVoiceIndex) { }

	// RVA: 0x18375F4 Offset: 0x18375F4 VA: 0x18375F4
	public void SetComeOnActive(bool active) { }

	// RVA: 0x183D9BC Offset: 0x183D9BC VA: 0x183D9BC
	private void RestartInAnim() { }

	// RVA: 0x183E270 Offset: 0x183E270 VA: 0x183E270
	private void OnAnimEvent(string eventName) { }

	// RVA: 0x183E394 Offset: 0x183E394 VA: 0x183E394
	private void Update() { }

	// RVA: 0x183DD14 Offset: 0x183DD14 VA: 0x183DD14
	private void SetRateLabel(uint rate) { }

	// RVA: 0x183E574 Offset: 0x183E574 VA: 0x183E574
	private void OnLoseBgBtn() { }

	// RVA: 0x183E5E8 Offset: 0x183E5E8 VA: 0x183E5E8
	private void OnCombatAgainBtn() { }

	// RVA: 0x183E65C Offset: 0x183E65C VA: 0x183E65C
	private void OnReplayBtn() { }

	// RVA: 0x183DAF8 Offset: 0x183DAF8 VA: 0x183DAF8
	private void LoadLoseSpine() { }

	// RVA: 0x183E6D0 Offset: 0x183E6D0 VA: 0x183E6D0
	private void ForceSyncLoseSpineAlpha() { }

	// RVA: 0x183DE04 Offset: 0x183DE04 VA: 0x183DE04
	private bool ShowRewards(ExchangeChangeData data) { }

	// RVA: 0x183E7F4 Offset: 0x183E7F4 VA: 0x183E7F4
	public void .ctor() { }

	// RVA: 0x183E88C Offset: 0x183E88C VA: 0x183E88C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x183E894 Offset: 0x183E894 VA: 0x183E894
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
