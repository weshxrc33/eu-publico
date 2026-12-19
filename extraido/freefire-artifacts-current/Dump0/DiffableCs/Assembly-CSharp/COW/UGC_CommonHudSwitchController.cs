// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGC_CommonHudSwitchController // TypeDefIndex: 19536
{

	// Fields
	private Dictionary<int, List<UIBaseController>> m_CommonHuds; // 0x10
	private Dictionary<int, Action<UGC_CommonHudSwitchController.ESwitchValue>> m_CommonHudsFun; // 0x18
	private UGCCommonHudSwitchControllerRepItem m_LogicComponent; // 0x20

	// Methods

	// RVA: 0x2C1F7F4 Offset: 0x2C1F7F4 VA: 0x2C1F7F4
	public void SetEntityID(string entityID) { }

	// RVA: 0x2C204F0 Offset: 0x2C204F0 VA: 0x2C204F0
	public void RenewSpeakerBtnHUD() { }

	// RVA: 0x2C20878 Offset: 0x2C20878 VA: 0x2C20878
	public void RenewMicroPhoneBtnHUD() { }

	// RVA: 0x2C2046C Offset: 0x2C2046C VA: 0x2C2046C
	public void DestroyEntity() { }

	// RVA: 0x2C208E8 Offset: 0x2C208E8 VA: 0x2C208E8
	public void BindHud(UGC_CommonHudSwitchController.EPlayerHudSwitchType hudType, UIBaseController hud) { }

	// RVA: 0x2C20B10 Offset: 0x2C20B10 VA: 0x2C20B10
	public void BindHudFun(UGC_CommonHudSwitchController.EPlayerHudSwitchType hudType, Action<UGC_CommonHudSwitchController.ESwitchValue> hudFun) { }

	// RVA: 0x2C20BC4 Offset: 0x2C20BC4 VA: 0x2C20BC4
	public GameObject GetCommonHud(int target) { }

	// RVA: 0x2C20560 Offset: 0x2C20560 VA: 0x2C20560
	private void SetHudVisibility(UGC_CommonHudSwitchController.EPlayerHudSwitchType hudType, int switchValue) { }

	// RVA: 0x2C20CEC Offset: 0x2C20CEC VA: 0x2C20CEC
	private void OnCrouchSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C20D5C Offset: 0x2C20D5C VA: 0x2C20D5C
	private void OnCreepSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C20DCC Offset: 0x2C20DCC VA: 0x2C20DCC
	private void OnJumpSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C20E3C Offset: 0x2C20E3C VA: 0x2C20E3C
	private void OnFireSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C20EAC Offset: 0x2C20EAC VA: 0x2C20EAC
	private void OnMovingJoystickSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C21048 Offset: 0x2C21048 VA: 0x2C21048
	private void OnTeammatesInfoSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C210B8 Offset: 0x2C210B8 VA: 0x2C210B8
	private void OnAttackGrenadeSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C21128 Offset: 0x2C21128 VA: 0x2C21128
	private void OnDefenceGrenadeSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C21198 Offset: 0x2C21198 VA: 0x2C21198
	private void OnSpeedupSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C212DC Offset: 0x2C212DC VA: 0x2C212DC
	private void OnKillingTipsSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C2134C Offset: 0x2C2134C VA: 0x2C2134C
	private void OnWeaponHUDSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C213BC Offset: 0x2C213BC VA: 0x2C213BC
	private void OnMinMapHUDSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C2142C Offset: 0x2C2142C VA: 0x2C2142C
	private void OnBagHUDSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C2149C Offset: 0x2C2149C VA: 0x2C2149C
	private void OnMedicalPropsHUDSwitchChangeEvent(int switchValue) { }

	// RVA: 0x2C2150C Offset: 0x2C2150C VA: 0x2C2150C
	private void OnEmotionHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C2157C Offset: 0x2C2157C VA: 0x2C2157C
	private void OnQuickChatHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C215EC Offset: 0x2C215EC VA: 0x2C215EC
	private void OnPickupListHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C2165C Offset: 0x2C2165C VA: 0x2C2165C
	private void OnQuickChatShowHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C216CC Offset: 0x2C216CC VA: 0x2C216CC
	private void OnHPItemHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C2173C Offset: 0x2C2173C VA: 0x2C2173C
	private void OnEPItemHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C217AC Offset: 0x2C217AC VA: 0x2C217AC
	private void OnArmorHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C2181C Offset: 0x2C2181C VA: 0x2C2181C
	private void OnReloadBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C2188C Offset: 0x2C2188C VA: 0x2C2188C
	private void OnSweapWeaponQuickBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C218FC Offset: 0x2C218FC VA: 0x2C218FC
	private void OnSpeakerBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C2196C Offset: 0x2C2196C VA: 0x2C2196C
	private void OnMicroPhoneBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C219DC Offset: 0x2C219DC VA: 0x2C219DC
	private void OnMarkBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21A4C Offset: 0x2C21A4C VA: 0x2C21A4C
	private void OnSettingsBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21ABC Offset: 0x2C21ABC VA: 0x2C21ABC
	private void OnSignalIcoHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21B2C Offset: 0x2C21B2C VA: 0x2C21B2C
	private void OnActiveSkillBtnHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21B9C Offset: 0x2C21B9C VA: 0x2C21B9C
	private void OnCrosshairsHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21C0C Offset: 0x2C21C0C VA: 0x2C21C0C
	private void OnPassiveSkillHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21C7C Offset: 0x2C21C7C VA: 0x2C21C7C
	private void OnFPPInspectionHUDChangeEvent(int switchValue) { }

	// RVA: 0x2C21CEC Offset: 0x2C21CEC VA: 0x2C21CEC
	private void OnHelpUpHudChangeEvent(int switchValue) { }

	// RVA: 0x2C21D5C Offset: 0x2C21D5C VA: 0x2C21D5C
	private void OnRescureHudChangeEvent(int switchValue) { }

	// RVA: 0x2C21DCC Offset: 0x2C21DCC VA: 0x2C21DCC
	private void OnAttack2HudChangeEvent(int switchValue) { }

	// RVA: 0x2C21E3C Offset: 0x2C21E3C VA: 0x2C21E3C
	private void OnCombineWeaponHudChangeEvent(int switchValue) { }

	// RVA: 0x2C21EAC Offset: 0x2C21EAC VA: 0x2C21EAC
	private void OnSwimmingSurfHudChangeEvent(int switchValue) { }

	// RVA: 0x2C21F1C Offset: 0x2C21F1C VA: 0x2C21F1C
	private void OnActionHudChangeEvent(int switchValue) { }

	// RVA: 0x2C21F8C Offset: 0x2C21F8C VA: 0x2C21F8C
	private void OnTakePhotoHudChangeEvent(int switchValue) { }

	// RVA: 0x2C21FFC Offset: 0x2C21FFC VA: 0x2C21FFC
	private void OnPullThePinChangeEvent(int switchValue) { }

	// RVA: 0x2C2206C Offset: 0x2C2206C VA: 0x2C2206C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPlayerHudSwitchType // TypeDefIndex: 19534
{

	// Fields
	public int value__; // 0x0
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType MovementHUD = 0;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType SprintHUD = 1;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType AttackHUD = 2;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType JumpHUD = 3;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType KillingTipsHUD = 4;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType WeaponHUD = 5;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType MinMapHUD = 6;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType BagHUD = 7;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType MedicalPropsHUD = 8;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType CrouchHUD = 9;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType CreepHUD = 10;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType TeammatesInfoHUD = 11;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType AttackGrenadeHUD = 12;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType DefenceGrenadeHUD = 13;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType EmotionHUD = 14;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType QuickChatHUD = 15;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType PickupListHUD = 16;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType QuickChatShowHUD = 17;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType HPItemHUD = 18;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType EPItemHUD = 19;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType ArmorHUD = 20;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType ReloadBtnHUD = 21;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType SweapWeaponQuickBtnHUD = 22;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType SpeakerBtnHUD = 23;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType MicroPhoneBtnHUD = 24;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType MarkBtnHUD = 25;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType SettingsBtnHUD = 26;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType SignalIcoHUD = 27;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType ActiveSkillBtnHUD = 28;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType CrosshairsHUD = 29;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType PassiveSkillHUD = 30;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType FPPInspectionHUD = 31;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType HelpUpHud = 32;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType RescueHud = 33;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType Attack2Hud = 34;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType CombineWeaponHud = 35;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType SwimmingSurfHud = 36;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType ActionHud = 37;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType TakePhotoHud = 38;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType PullThePin = 39;
	public const UGC_CommonHudSwitchController.EPlayerHudSwitchType ScopeIn = 40;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESwitchValue // TypeDefIndex: 19535
{

	// Fields
	public int value__; // 0x0
	public const UGC_CommonHudSwitchController.ESwitchValue Original = -1;
	public const UGC_CommonHudSwitchController.ESwitchValue Close = 0;
	public const UGC_CommonHudSwitchController.ESwitchValue Show = 1;
}
