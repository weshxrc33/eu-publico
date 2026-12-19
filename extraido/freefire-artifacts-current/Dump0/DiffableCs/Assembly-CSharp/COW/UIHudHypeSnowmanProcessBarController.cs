// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHypeSnowmanProcessBarController : UIBaseController // TypeDefIndex: 21495
{

	// Fields
	private UIHudHypeSnowmanProcessBarView m_View; // 0xB0
	private ushort m_MaxHypeValue; // 0xB8
	private ushort m_MaxHypeLevel; // 0xBA
	private ushort m_CurrentHypeLevel; // 0xBC
	private ushort m_CurrentHypeValue; // 0xBE
	private bool m_IsFootball; // 0xC0
	private bool m_IsTeamateSpeedUp; // 0xC1
	private bool m_IsTipsOpen; // 0xC2
	private float rotateEndTime; // 0xC4
	private uint EffectTipsCloseDelayCall; // 0xC8
	private UIClickMask m_TipsClickMask; // 0xD0

	// Methods

	// RVA: 0x35DD650 Offset: 0x35DD650 VA: 0x35DD650
	public static ResourceID GetResourceID() { }

	// RVA: 0x35DD6FC Offset: 0x35DD6FC VA: 0x35DD6FC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x35DDE94 Offset: 0x35DDE94 VA: 0x35DDE94
	private void Update() { }

	// RVA: 0x35DE298 Offset: 0x35DE298 VA: 0x35DE298 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x35DE3A8 Offset: 0x35DE3A8 VA: 0x35DE3A8
	private void OnHypeValueChange(ushort value_, ushort value1) { }

	// RVA: 0x35DE484 Offset: 0x35DE484 VA: 0x35DE484
	private void OnHypeLevelChange(ushort newLevel, bool isLevelUp) { }

	// RVA: 0x35DE674 Offset: 0x35DE674 VA: 0x35DE674
	private void ShowLevelUpEffect() { }

	// RVA: 0x35DE7E4 Offset: 0x35DE7E4 VA: 0x35DE7E4
	private void OnMaxHypeValueChange(ushort value) { }

	// RVA: 0x35DE84C Offset: 0x35DE84C VA: 0x35DE84C
	private void OnMaxHypeLevelChange(ushort value) { }

	// RVA: 0x35DE8B4 Offset: 0x35DE8B4 VA: 0x35DE8B4
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x35DE930 Offset: 0x35DE930 VA: 0x35DE930
	private void OnFootBallStatusChange(bool flag) { }

	// RVA: 0x35DE080 Offset: 0x35DE080 VA: 0x35DE080
	private void OnFootBallRadiusChange(float radius) { }

	// RVA: 0x35DEA04 Offset: 0x35DEA04 VA: 0x35DEA04
	private void OnSnowBallSpeedUpChange(bool flag) { }

	// RVA: 0x35DEA9C Offset: 0x35DEA9C VA: 0x35DEA9C
	private void OnHyperTipsBtnClick() { }

	// RVA: 0x35DDCE8 Offset: 0x35DDCE8 VA: 0x35DDCE8
	private string[] GetHypeDescParam() { }

	// RVA: 0x35DEBFC Offset: 0x35DEBFC VA: 0x35DEBFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x35DEC84 Offset: 0x35DEC84 VA: 0x35DEC84
	private void <ShowLevelUpEffect>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x35DECF4 Offset: 0x35DECF4 VA: 0x35DECF4
	private void <OnHyperTipsBtnClick>b__24_0() { }

	// RVA: 0x35DED4C Offset: 0x35DED4C VA: 0x35DED4C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x35DED54 Offset: 0x35DED54 VA: 0x35DED54
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
