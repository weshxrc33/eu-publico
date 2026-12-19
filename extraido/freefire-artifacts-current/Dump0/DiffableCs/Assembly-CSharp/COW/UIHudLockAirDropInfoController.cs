// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLockAirDropInfoController : UIBaseController // TypeDefIndex: 21620
{

	// Fields
	private const uint VISIBILITY_STATE_DETECTIVE_SCAN_WARNING = 67108864;
	private UIHudLockAirDropInfoView m_View; // 0xB0
	private bool m_PlayerIn; // 0xB8
	private float m_AppetizerUnlockProgress; // 0xBC
	private uint m_AppetizerMainRewardID; // 0xC0
	private uint m_MainRewardID; // 0xC4
	private float m_FillAmount; // 0xC8
	private uint m_BindId; // 0xCC
	private InteractiveState m_CurrentState; // 0xD0
	private GKECLCBKHEJ m_Type; // 0xD4
	private InteractiveStep m_CurrentStep; // 0xD8
	private int m_Step1Value; // 0xDC
	private int m_Step2Value; // 0xE0
	private int m_Step3Value; // 0xE4
	private bool m_HasShowGameplayAffixNotify; // 0xE8
	private static Color NORMALFILLBGCOLOR; // 0x0
	private static Color LOTUSLAMPFILLBGCOLOR; // 0x10
	private static Color FIGHTINGCOLOR; // 0x20
	private static Color NORMALCOLOR; // 0x30
	private static Color ENERGYDEVICE_ICON_GRADIENT_TOP; // 0x40
	private static Color ENERGYDEVICE_ICON_GRADIENT_BOTTOM; // 0x50
	private static Color ENERGYDEVICE_ICONBG_GRADIENT_TOP; // 0x60
	private static Color ENERGYDEVICE_ICONBG_GRADIENT_BOTTOM; // 0x70
	private Color m_IconBgSingleDefaultColor; // 0xEC
	private int SpeedUpMaxWidth; // 0xFC
	private ulong m_InTriggerPlayerBit; // 0x100
	private bool m_AppetizerUnlockShown; // 0x108
	private bool m_IsFighting; // 0x109
	private int m_Time; // 0x10C
	private VisualInstanceHolder m_AppetizerUnlockUIFXHolder; // 0x110
	private VisualInstanceHolder m_BTBubbleVFXHolder; // 0x118
	private VisualInstanceHolder m_EnergyDeviceVFXHolder; // 0x120

	// Methods

	// RVA: 0x36C6CBC Offset: 0x36C6CBC VA: 0x36C6CBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x36C6D68 Offset: 0x36C6D68 VA: 0x36C6D68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36C7590 Offset: 0x36C7590 VA: 0x36C7590
	private void OnDetectiveScanWarningStateChanged(bool showing) { }

	// RVA: 0x36C7740 Offset: 0x36C7740 VA: 0x36C7740
	private void UpdateBasicStep() { }

	// RVA: 0x36C7948 Offset: 0x36C7948 VA: 0x36C7948
	private void UpdateView() { }

	// RVA: 0x36C7604 Offset: 0x36C7604 VA: 0x36C7604
	private void InitLotusLampSprite() { }

	// RVA: 0x36C7660 Offset: 0x36C7660 VA: 0x36C7660
	private void InitUpgradeGemSprite() { }

	// RVA: 0x36C7BFC Offset: 0x36C7BFC VA: 0x36C7BFC Slot: 56
	protected virtual float GetStep1Value() { }

	// RVA: 0x36C7CA0 Offset: 0x36C7CA0 VA: 0x36C7CA0 Slot: 57
	protected virtual float GetStep2Value() { }

	// RVA: 0x36C7D44 Offset: 0x36C7D44 VA: 0x36C7D44 Slot: 58
	protected virtual float GetStep3Value() { }

	// RVA: 0x36C7DE8 Offset: 0x36C7DE8 VA: 0x36C7DE8
	private void OnStepChanged(uint id, int stepValue) { }

	// RVA: 0x36C7E84 Offset: 0x36C7E84 VA: 0x36C7E84
	private void ChangeStep(InteractiveStep step) { }

	// RVA: 0x36C844C Offset: 0x36C844C VA: 0x36C844C
	private void OnTimeChanged(uint id, int time) { }

	// RVA: 0x36C7F40 Offset: 0x36C7F40 VA: 0x36C7F40
	private void SetTime(int time) { }

	// RVA: 0x36C84F8 Offset: 0x36C84F8 VA: 0x36C84F8
	private void UpdateTeamInfo(int time) { }

	// RVA: 0x36C8920 Offset: 0x36C8920 VA: 0x36C8920
	private float GetProgressPosX(int time) { }

	// RVA: 0x36C8B0C Offset: 0x36C8B0C VA: 0x36C8B0C
	private void OnPlayerActiveChanged(uint id, bool flag1) { }

	// RVA: 0x36C8CBC Offset: 0x36C8CBC VA: 0x36C8CBC
	private void UpdateEnergyDeviceReviveIcon() { }

	// RVA: 0x36C8C28 Offset: 0x36C8C28 VA: 0x36C8C28
	private bool CanShowTeamInfo() { }

	// RVA: 0x36C8DD0 Offset: 0x36C8DD0 VA: 0x36C8DD0
	private void OnPlayerCountChanged(uint id, int value) { }

	// RVA: 0x36C8E6C Offset: 0x36C8E6C VA: 0x36C8E6C
	private void PlayerCountChange(int value) { }

	// RVA: 0x36C9778 Offset: 0x36C9778 VA: 0x36C9778
	private void OnStateChanged(uint id, int stateValue) { }

	// RVA: 0x36C9C74 Offset: 0x36C9C74 VA: 0x36C9C74
	private void SetEnergyDeviceIcon() { }

	// RVA: 0x36C9F40 Offset: 0x36C9F40 VA: 0x36C9F40
	private void UpdateIconGradient() { }

	// RVA: 0x36C9E9C Offset: 0x36C9E9C VA: 0x36C9E9C
	private bool IsBREventUltraAirdrop() { }

	// RVA: 0x36CA17C Offset: 0x36CA17C VA: 0x36CA17C
	private void UpdateBREventTips() { }

	// RVA: 0x36CA21C Offset: 0x36CA21C VA: 0x36CA21C
	private void SetBTBubbleIcon() { }

	// RVA: 0x36CA400 Offset: 0x36CA400 VA: 0x36CA400
	private void SetTechAirDropIcon() { }

	// RVA: 0x36CA908 Offset: 0x36CA908 VA: 0x36CA908
	private void OnVisibleChanged(GEvent param) { }

	// RVA: 0x36CB470 Offset: 0x36CB470 VA: 0x36CB470
	private void SetAppetizerView() { }

	// RVA: 0x36C74C8 Offset: 0x36C74C8 VA: 0x36C74C8
	private void RetsetProcess() { }

	// RVA: 0x36C85DC Offset: 0x36C85DC VA: 0x36C85DC
	private void UpdateSpeedUpVFX(int time) { }

	// RVA: 0x36CB900 Offset: 0x36CB900 VA: 0x36CB900
	private void OnBTBubbleAccelerate(uint levelID) { }

	// RVA: 0x36C8784 Offset: 0x36C8784 VA: 0x36C8784
	private void UpdateEnergyDeviceVFX(int time) { }

	// RVA: 0x36CBBD0 Offset: 0x36CBBD0 VA: 0x36CBBD0
	private void OnEnergyDeviceCrystalBroken(uint id) { }

	// RVA: 0x36CBD60 Offset: 0x36CBD60 VA: 0x36CBD60
	private void OnPlayerBitChanged(ulong data) { }

	// RVA: 0x36C91D0 Offset: 0x36C91D0 VA: 0x36C91D0
	private bool HasTeammateWithSpeedUpBuffInTrigger(ulong inTriggerPlayerBit) { }

	// RVA: 0x36CBDC8 Offset: 0x36CBDC8 VA: 0x36CBDC8
	private bool HasEnemyInTrigger() { }

	// RVA: 0x36C9928 Offset: 0x36C9928 VA: 0x36C9928
	private void UpdateTechFightingState() { }

	// RVA: 0x36C9500 Offset: 0x36C9500 VA: 0x36C9500
	private void UpdateLockFightingState() { }

	// RVA: 0x36C9AA4 Offset: 0x36C9AA4 VA: 0x36C9AA4
	private void UpdateEnergyDeviceFightingState() { }

	// RVA: 0x36CC0F4 Offset: 0x36CC0F4 VA: 0x36CC0F4
	public void .ctor() { }

	// RVA: 0x36CC188 Offset: 0x36CC188 VA: 0x36CC188
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x36CC2B0 Offset: 0x36CC2B0 VA: 0x36CC2B0
	private void <SetTime>b__42_0(GameObject instance) { }

	// RVA: 0x36CC2B8 Offset: 0x36CC2B8 VA: 0x36CC2B8
	public void <>iFixBaseProxy_OnUIInit() { }
}
