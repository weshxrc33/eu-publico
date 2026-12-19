// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudWeaponInfoController : UIBaseController // TypeDefIndex: 22279
{

	// Fields
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 268435456;
	protected UIHudWeaponInfoView m_View; // 0xB0
	private LLKBKJNHFAO m_LastWeaponInHand; // 0xB8
	private PBJFPNMNEIK m_EquipSlot; // 0xC0
	private PBJFPNMNEIK m_LastEquipSlot; // 0xC4
	private int m_LastAmmoLeft; // 0xC8
	private int m_LastAmmoCapacity; // 0xCC
	private int m_LastAmmoLeftInBag; // 0xD0
	private bool m_LastInfiniteReserveAmmo; // 0xD4
	private float m_UpgradeProgress; // 0xD8
	private bool m_lastCanUpgrade; // 0xDC
	private bool m_LastCombined; // 0xDD
	private bool m_LastSecondWeaponDataEffective; // 0xDE
	private bool m_LastHasGoldAttachment; // 0xDF
	private string m_LastUGCSlotIcon; // 0xE0
	private string m_LastRequestedUGCSlotIcon; // 0xE8
	private bool m_weaponChanged; // 0xF0
	private bool m_UpdateingVehicleWeapon; // 0xF1
	private bool m_ModeDriverCanFire; // 0xF2
	private int m_LastShieldHP; // 0xF4
	private ResourceID m_SkinChangeEffectID; // 0xF8
	private GameObject m_SkinChangeEffectObj; // 0x100
	private ResourceID m_GradeVFXResId; // 0x108
	private ResourceID m_GradeProgressMaxLoopResId; // 0x10C
	private const float GradeProgressBarRadius = 14;
	private const float GradeProgressBarStartAngleDeg = 90;
	private const float GradeProgressBarSweepSign = 1;
	private const float GradeProgressBarAngleOffset = 90;
	private const string m_CombineIcon = "UI_Icon_Double_Weapon_Dissolve_mini";
	private const string m_CombineIconHighLight = "UI_Icon_Double_Weapon_mini";
	private bool m_IsHudFourSelection; // 0x110
	private Color m_WeaponIconInitColor; // 0x114
	private Color m_GradeProgressInitColor; // 0x124
	private bool m_GradeProgressInitColorCached; // 0x134
	private static Material m_AwakeWeaponIconMaterial; // 0x0
	private static uint m_AwakeWeaponIconMaterialLoadTicket; // 0x8
	private static readonly Dictionary<int, UISprite> m_AwakeWeaponIconMaterialPendingSprites; // 0x10
	private static readonly Dictionary<int, Material> m_AwakeWeaponIconMaterialInstances; // 0x18
	private static readonly Dictionary<int, UIHudWeaponInfoController.AwakeWeaponIconMaterialState> m_AwakeWeaponIconMaterialAppliedStates; // 0x20
	private static Material m_BloodBatWeaponIconMaterial; // 0x28
	private static uint m_BloodBatWeaponIconMaterialLoadTicket; // 0x30
	private static readonly Dictionary<int, UISprite> m_BloodBatWeaponIconMaterialPendingSprites; // 0x38
	private static readonly Dictionary<int, Material> m_BloodBatWeaponIconMaterialInstances; // 0x40
	private static readonly Dictionary<int, UIHudWeaponInfoController.AwakeWeaponIconMaterialState> m_BloodBatWeaponIconMaterialAppliedStates; // 0x48
	public static Color COLOR_GREY; // 0x50
	private UIHudWeaponEighthInfiniteVFXController m_EighthInfiniteVFXController; // 0x138
	public static Color AmmoColorHigh; // 0x60
	public static Color AmmoColorMid; // 0x70
	public static Color AmmoColorLow; // 0x80
	public static Color HeatGunNormal; // 0x90
	public static Color HeatGunCooling; // 0xA0
	public static Color BRShopTokenHeatGunFull; // 0xB0
	public static Color BRShopTokenHeatGunFill; // 0xC0
	private GameObject m_FXLevelUpGold; // 0x140
	private UIHudEvoGunKillCountController m_EvoGunKillCntCtrl; // 0x148
	private uint m_DelayCallHideEvoGunKillCountID; // 0x150
	private float m_DelayCallTime; // 0x154
	private bool m_ObserverInfoListVisible; // 0x158
	private bool m_ObserverOnVehicle; // 0x159
	private bool m_ObserverInSky; // 0x15A
	public bool ShowEighthInfiniteEffect; // 0x15B
	private bool m_ShowAwakeIcon; // 0x15C
	private bool m_ShowTermIcon; // 0x15D
	private bool m_ShowSpecialWeponIcon; // 0x15E
	private int orignalDepth; // 0x160
	private MutableString m_maxWeaponString; // 0x168
	private uint m_uDelayHideKey; // 0x170
	private Color BloodBatGradeProgressBarColor; // 0x174
	private uint m_DelayCallEffectChangeWeaponSkin; // 0x184
	private bool m_PlaySwitchEffect; // 0x188
	private uint m_SwitchWeaponSkinID; // 0x18C
	private uint m_CloseCombineSpriteDelayCall; // 0x190
	private bool m_CombineMachineEffectiveTrigger; // 0x194
	private bool m_IsPlayerEffectForSwithWeaponMode; // 0x195
	private uint m_DelayCallEffectKord; // 0x198
	private Player m_currentPlayer; // 0x1A0
	private List<LLKBKJNHFAO> m_templist; // 0x1A8
	private bool m_IsVehicleWeapon; // 0x1B0
	private uint m_ReinforceAnimEffectHideDelayID; // 0x1B4
	private Coroutine m_KillCountCoroutine; // 0x1B8
	private int m_LastShowLevel; // 0x1C0
	private ResourceID m_LastShowLevelResID; // 0x1C4
	private List<UISprite> m_CustomLevelList; // 0x1C8

	// Properties
	private bool HideWeaponCtrl { get; }

	// Methods

	// RVA: 0x39E6810 Offset: 0x39E6810 VA: 0x39E6810
	internal static string GetUGCSlotIcon(LLKBKJNHFAO weapon) { }

	// RVA: 0x39E68C4 Offset: 0x39E68C4 VA: 0x39E68C4
	internal static void ApplyUGCSlotIcon(string slotIcon, UISprite weaponIcon, bool widthFixed, Func<string> getCurrentSlotIcon, UISprite linkedIcon) { }

	// RVA: 0x39E6A7C Offset: 0x39E6A7C VA: 0x39E6A7C
	private void RefreshUGCSlotIcon(LLKBKJNHFAO weapon) { }

	// RVA: 0x39E6C64 Offset: 0x39E6C64 VA: 0x39E6C64
	public static ResourceID GetResourceID() { }

	// RVA: 0x39E6D10 Offset: 0x39E6D10 VA: 0x39E6D10 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x39E6EEC Offset: 0x39E6EEC VA: 0x39E6EEC
	private bool get_HideWeaponCtrl() { }

	// RVA: 0x39E6F80 Offset: 0x39E6F80 VA: 0x39E6F80 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x39E6FE0 Offset: 0x39E6FE0 VA: 0x39E6FE0 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x39E7148 Offset: 0x39E7148 VA: 0x39E7148
	public static bool DontDestroy() { }

	// RVA: 0x39E7194 Offset: 0x39E7194 VA: 0x39E7194
	public static void SetAwakeWeaponIconMaterial(UISprite sprite, bool isAwake) { }

	// RVA: 0x39E768C Offset: 0x39E768C VA: 0x39E768C
	private static void ApplyAwakeWeaponIconMaterial(UISprite sprite, int spriteID) { }

	// RVA: 0x39E73CC Offset: 0x39E73CC VA: 0x39E73CC
	private static void ClearAwakeWeaponIconMaterial(UISprite sprite, bool releaseInstance) { }

	// RVA: 0x39E7D20 Offset: 0x39E7D20 VA: 0x39E7D20
	private static void ReleaseAwakeWeaponIconMaterialInstance(int spriteID) { }

	// RVA: 0x39E7B4C Offset: 0x39E7B4C VA: 0x39E7B4C
	private static Material GetOrCreateAwakeWeaponIconMaterialInstance(int spriteID) { }

	// RVA: 0x39E78F8 Offset: 0x39E78F8 VA: 0x39E78F8
	private static void LoadAwakeWeaponIconMaterialAsync() { }

	// RVA: 0x39E7E90 Offset: 0x39E7E90 VA: 0x39E7E90
	private static void TryCancelAwakeWeaponIconMaterialLoad() { }

	// RVA: 0x39E7FB8 Offset: 0x39E7FB8 VA: 0x39E7FB8
	private static void OnAwakeWeaponIconMaterialLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x39E8470 Offset: 0x39E8470 VA: 0x39E8470
	public static void SetBloodBatWeaponIconMaterial(UISprite sprite, bool isBloodBat) { }

	// RVA: 0x39E892C Offset: 0x39E892C VA: 0x39E892C
	private static void ApplyBloodBatWeaponIconMaterial(UISprite sprite, int spriteID) { }

	// RVA: 0x39E866C Offset: 0x39E866C VA: 0x39E866C
	private static void ClearBloodBatWeaponIconMaterial(UISprite sprite, bool releaseInstance) { }

	// RVA: 0x39E8FBC Offset: 0x39E8FBC VA: 0x39E8FBC
	private static void ReleaseBloodBatWeaponIconMaterialInstance(int spriteID) { }

	// RVA: 0x39E8DE8 Offset: 0x39E8DE8 VA: 0x39E8DE8
	private static Material GetOrCreateBloodBatWeaponIconMaterialInstance(int spriteID) { }

	// RVA: 0x39E8B98 Offset: 0x39E8B98 VA: 0x39E8B98
	private static void LoadBloodBatWeaponIconMaterialAsync() { }

	// RVA: 0x39E912C Offset: 0x39E912C VA: 0x39E912C
	private static void TryCancelBloodBatWeaponIconMaterialLoad() { }

	// RVA: 0x39E9254 Offset: 0x39E9254 VA: 0x39E9254
	private static void OnBloodBatWeaponIconMaterialLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x39E970C Offset: 0x39E970C VA: 0x39E970C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39E9924 Offset: 0x39E9924 VA: 0x39E9924 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x39EBDF0 Offset: 0x39EBDF0 VA: 0x39EBDF0
	private string OnBotAgentGetRunTimeData() { }

	// RVA: 0x39EBECC Offset: 0x39EBECC VA: 0x39EBECC
	private void OnShowSkillSwatGuyVfx() { }

	// RVA: 0x39EC088 Offset: 0x39EC088 VA: 0x39EC088
	private void OnWeaponProgressUpdate() { }

	// RVA: 0x39EB6B0 Offset: 0x39EB6B0 VA: 0x39EB6B0
	private void SetGradeVFXActive(bool active) { }

	// RVA: 0x39EC0F8 Offset: 0x39EC0F8 VA: 0x39EC0F8
	private void SetGradeProgressMaxLoopActive(bool active) { }

	// RVA: 0x39EC23C Offset: 0x39EC23C VA: 0x39EC23C
	private void RefreshGradeVFXResId(LLKBKJNHFAO weapon) { }

	// RVA: 0x39EC598 Offset: 0x39EC598 VA: 0x39EC598
	private ResourceID ResolveGradeVFXResId(LLKBKJNHFAO weapon) { }

	// RVA: 0x39EC6D4 Offset: 0x39EC6D4 VA: 0x39EC6D4
	private ResourceID ResolveGradeProgressMaxLoopResId(LLKBKJNHFAO weapon) { }

	// RVA: 0x39EC810 Offset: 0x39EC810 VA: 0x39EC810
	private Color ResolveGradeProgressBarColor(LLKBKJNHFAO weapon) { }

	// RVA: 0x39ECA04 Offset: 0x39ECA04 VA: 0x39ECA04
	private void RefreshGradeProgressBar(LLKBKJNHFAO weapon, float fillAmount, bool show) { }

	// RVA: 0x39EB7EC Offset: 0x39EB7EC VA: 0x39EB7EC
	private void HideGradeProgressBar() { }

	// RVA: 0x39ECB8C Offset: 0x39ECB8C VA: 0x39ECB8C
	private void UpdateGradeProgressBarTransform(float fillAmount) { }

	// RVA: 0x39EC904 Offset: 0x39EC904 VA: 0x39EC904
	private static bool IsEquipBloodBatActivityAttachment(LLKBKJNHFAO weapon) { }

	// RVA: 0x39ECD8C Offset: 0x39ECD8C VA: 0x39ECD8C
	private static bool HasActivityMechanismIcon(LLKBKJNHFAO weapon) { }

	// RVA: 0x39ECEB4 Offset: 0x39ECEB4 VA: 0x39ECEB4
	private void OnForceTutorialSwitchToWeapon(uint phaseID) { }

	// RVA: 0x39ECFE4 Offset: 0x39ECFE4 VA: 0x39ECFE4
	private void HideSkillSwatGuyVfx() { }

	// RVA: 0x39ED050 Offset: 0x39ED050 VA: 0x39ED050
	private void OnAddObserver(uint data) { }

	// RVA: 0x39ED49C Offset: 0x39ED49C VA: 0x39ED49C
	private void OnChangeDepth(uint data) { }

	// RVA: 0x39EB8D0 Offset: 0x39EB8D0 VA: 0x39EB8D0
	private void EnableClickMask(bool enable) { }

	// RVA: 0x39ED528 Offset: 0x39ED528 VA: 0x39ED528
	private void ShowLevelUpGoldFX(bool show) { }

	// RVA: 0x39ED760 Offset: 0x39ED760 VA: 0x39ED760
	private void OnEquipAttachment(InventoryAttachmentEquipStateChangedContext data) { }

	// RVA: 0x39EDBB8 Offset: 0x39EDBB8 VA: 0x39EDBB8
	protected void OnWeaponSkinChanged(UpdateSwitchWeaponSkinContext ctx) { }

	// RVA: 0x39EE230 Offset: 0x39EE230 VA: 0x39EE230
	protected void OnWeaponSkinSwitched(uint weaponSkinID) { }

	// RVA: 0x39EE2A0 Offset: 0x39EE2A0 VA: 0x39EE2A0
	private void OnReloadSpeedChangeAvailable(WeaponReloadSpeedChangeAvailableContext ctx) { }

	// RVA: 0x39EE368 Offset: 0x39EE368 VA: 0x39EE368
	private void OnWeaponReloadSpeedChanged(float value, bool isLocalPlayer) { }

	// RVA: 0x39EBAF8 Offset: 0x39EBAF8 VA: 0x39EBAF8
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x39EE454 Offset: 0x39EE454 VA: 0x39EE454
	private void OnWeaponReloadEnd() { }

	// RVA: 0x39EE518 Offset: 0x39EE518 VA: 0x39EE518
	protected void OnWeaponBuffActive(UiUpdateWeaponBuffActiveContext ctx) { }

	// RVA: 0x39EE7E4 Offset: 0x39EE7E4 VA: 0x39EE7E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39EFBC0 Offset: 0x39EFBC0 VA: 0x39EFBC0
	private void OnObserverInfoListVisibleChanged(bool flag) { }

	// RVA: 0x39EFCA8 Offset: 0x39EFCA8 VA: 0x39EFCA8
	private void OnAdminAbusePanelVisibleChanged(bool visible) { }

	// RVA: 0x39EFC44 Offset: 0x39EFC44 VA: 0x39EFC44
	private void RefreshObserverInfoListVisibility(bool visible) { }

	// RVA: 0x39EFECC Offset: 0x39EFECC VA: 0x39EFECC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39EFFE8 Offset: 0x39EFFE8 VA: 0x39EFFE8
	private void OnGrenadeSwitchClick() { }

	// RVA: 0x39F01D0 Offset: 0x39F01D0 VA: 0x39F01D0
	private void OnChange2LastEquipWeapon() { }

	// RVA: 0x39F0228 Offset: 0x39F0228 VA: 0x39F0228
	private void OnCombineMachineChange(bool param) { }

	// RVA: 0x39F0450 Offset: 0x39F0450 VA: 0x39F0450
	private void CloseCombineSpriteEffect() { }

	// RVA: 0x39F04BC Offset: 0x39F04BC VA: 0x39F04BC
	private void OnCombineMachineEffective() { }

	// RVA: 0x39F06F0 Offset: 0x39F06F0 VA: 0x39F06F0
	private void OnCanCombineChanged(bool m_CanCombine, bool m_IsCombineMachineEffective) { }

	// RVA: 0x39F09B4 Offset: 0x39F09B4 VA: 0x39F09B4
	private void OnMsgReplacerRes(int value) { }

	// RVA: 0x39F0C60 Offset: 0x39F0C60 VA: 0x39F0C60
	private void OnWeaponModeSwitched(bool flag) { }

	// RVA: 0x39EE034 Offset: 0x39EE034 VA: 0x39EE034
	private void OnSecondWeaponDataEffectiveChanged(bool effective) { }

	// RVA: 0x39F0CD4 Offset: 0x39F0CD4 VA: 0x39F0CD4
	private void OnHeavyWeaponDrop() { }

	// RVA: 0x39F0E80 Offset: 0x39F0E80 VA: 0x39F0E80
	private void OnHudSettingChanged() { }

	// RVA: 0x39F0F4C Offset: 0x39F0F4C VA: 0x39F0F4C
	private void RefreshHeavyWeapon(bool show) { }

	// RVA: 0x39F1100 Offset: 0x39F1100 VA: 0x39F1100
	private void SetLevelEffect() { }

	// RVA: 0x39EB5F4 Offset: 0x39EB5F4 VA: 0x39EB5F4
	private void SetGameObjectActive(VFXCreateHelper go, bool flag) { }

	// RVA: 0x39F126C Offset: 0x39F126C VA: 0x39F126C
	private void Update() { }

	// RVA: 0x39F9198 Offset: 0x39F9198 VA: 0x39F9198
	private void OnWeaponSpecializationChanged() { }

	// RVA: 0x39F7EF0 Offset: 0x39F7EF0 VA: 0x39F7EF0
	private void RefreshCombineSprite(Player player, LLKBKJNHFAO weapon) { }

	// RVA: 0x39F7918 Offset: 0x39F7918 VA: 0x39F7918
	private void SetTermIcon(LLKBKJNHFAO curWeapon) { }

	// RVA: 0x39F8178 Offset: 0x39F8178 VA: 0x39F8178
	private void UpdateRifleGirlIcon(Player player, LLKBKJNHFAO curWeapon) { }

	// RVA: 0x39F9354 Offset: 0x39F9354 VA: 0x39F9354
	private void OnCurPlayerSkillChanged(UiCurrentPlayerSkillChangedContext ctx) { }

	// RVA: 0x39F93BC Offset: 0x39F93BC VA: 0x39F93BC
	private void UpdateRifleGirlIconByLocalPlayer() { }

	// RVA: 0x39F77D4 Offset: 0x39F77D4 VA: 0x39F77D4
	private bool CheckWeaponUpgradeInfoEqual(LLKBKJNHFAO curWeapon) { }

	// RVA: 0x39F8C2C Offset: 0x39F8C2C VA: 0x39F8C2C
	private void UpdateWeaponShowTxt(int currentweapon, int maxweapon, LLKBKJNHFAO curWeapon) { }

	// RVA: 0x39F9538 Offset: 0x39F9538 VA: 0x39F9538
	private bool IsHeavyWeapon(LGDPEFPFOBK item) { }

	// RVA: 0x39F6EF0 Offset: 0x39F6EF0 VA: 0x39F6EF0
	private bool ShouldUpdateVehicleWeapon(out bool vehicleWeaponStateChanged) { }

	// RVA: 0x39F7048 Offset: 0x39F7048 VA: 0x39F7048
	private void UpdateVehicleWeapon(bool wasUpdating) { }

	// RVA: 0x39F9634 Offset: 0x39F9634 VA: 0x39F9634
	private void OnLastWeaponInit(PlayerNetwork ctx) { }

	// RVA: 0x39F99BC Offset: 0x39F99BC VA: 0x39F99BC
	private void OnInventoryItemChanged() { }

	// RVA: 0x39ED230 Offset: 0x39ED230 VA: 0x39ED230
	private void RefreshUIByWeaponOnHand(PBJFPNMNEIK WeaponEquipSlot) { }

	// RVA: 0x39F9B4C Offset: 0x39F9B4C VA: 0x39F9B4C
	private void OnPlayerDead() { }

	// RVA: 0x39F9C18 Offset: 0x39F9C18 VA: 0x39F9C18 Slot: 56
	protected virtual bool IsOnlyShowOneWeapon() { }

	// RVA: 0x39F9CF0 Offset: 0x39F9CF0 VA: 0x39F9CF0 Slot: 57
	protected virtual bool CheckSilderWeapon(LGDPEFPFOBK item) { }

	// RVA: 0x39F773C Offset: 0x39F773C VA: 0x39F773C
	private bool CheckHeaveyWeapon(LGDPEFPFOBK item) { }

	// RVA: 0x39F9DE0 Offset: 0x39F9DE0 VA: 0x39F9DE0 Slot: 58
	protected virtual bool IsCheckSilderWeapon() { }

	// RVA: 0x39F9E40 Offset: 0x39F9E40 VA: 0x39F9E40
	private void OnClickedGoldWeaponUpgrade() { }

	// RVA: 0x39FA10C Offset: 0x39FA10C VA: 0x39FA10C
	private void OnEnterFloatingLand() { }

	// RVA: 0x39EF854 Offset: 0x39EF854 VA: 0x39EF854
	private void OnLeaveFloatingLand() { }

	// RVA: 0x39FA2A4 Offset: 0x39FA2A4 VA: 0x39FA2A4
	private void OnWeaponReinforced(uint uniqueID) { }

	// RVA: 0x39FA398 Offset: 0x39FA398 VA: 0x39FA398
	private void OnWeaponReinforcedEffect(uint uniqueID) { }

	// RVA: 0x39EFAB8 Offset: 0x39EFAB8 VA: 0x39EFAB8
	private void TryStopAndHideReinforceAnimEffect() { }

	// RVA: 0x39F8A40 Offset: 0x39F8A40 VA: 0x39F8A40
	private void RefreshWeaponUpgradeBtnShow() { }

	// RVA: 0x39F8B54 Offset: 0x39F8B54 VA: 0x39F8B54
	private void ChangeReloadVisible(bool value) { }

	// RVA: 0x39FA514 Offset: 0x39FA514 VA: 0x39FA514
	private void OnPinMark() { }

	// RVA: 0x39FA578 Offset: 0x39FA578 VA: 0x39FA578
	private void OnWeaponPinMark(PBJFPNMNEIK equipSlot) { }

	// RVA: 0x39FA930 Offset: 0x39FA930 VA: 0x39FA930
	private bool IsEvoGunKillCountUpdateNeeded(HMGPJFPFGNN ownerPlayerID, uint weaponSkinID, int weaponID, uint updatedKillCount) { }

	// RVA: 0x39FAC24 Offset: 0x39FAC24 VA: 0x39FAC24
	private void OnEvoGunKillCountUpdate(GEvent data) { }

	// RVA: 0x39FAF2C Offset: 0x39FAF2C VA: 0x39FAF2C
	private void DelayCallHideEvoGunKillCountView() { }

	// RVA: 0x39ED330 Offset: 0x39ED330 VA: 0x39ED330
	private void HideEvoGunKillCountView() { }

	// RVA: 0x39FB094 Offset: 0x39FB094 VA: 0x39FB094
	private void OnSomeoneWeaponChange(uint data) { }

	[IteratorStateMachine]
	// RVA: 0x39FAE58 Offset: 0x39FAE58 VA: 0x39FAE58
	private IEnumerator SetKillCountView(uint weaponSkinID, uint killCount) { }

	// RVA: 0x39EFD34 Offset: 0x39EFD34 VA: 0x39EFD34
	private void RefreshCtrlVisibility() { }

	// RVA: 0x39FB288 Offset: 0x39FB288 VA: 0x39FB288
	private void OnObserverStatusChangeCallback(GEvent data) { }

	// RVA: 0x39EB944 Offset: 0x39EB944 VA: 0x39EB944
	private bool ObserverIsInSky() { }

	// RVA: 0x39FB2FC Offset: 0x39FB2FC VA: 0x39FB2FC
	private void OnObserverGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x39FB400 Offset: 0x39FB400 VA: 0x39FB400
	private void OnObserverGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x39FB500 Offset: 0x39FB500 VA: 0x39FB500
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x39FB89C Offset: 0x39FB89C VA: 0x39FB89C
	private void OnLocalPlayerRevive() { }

	// RVA: 0x39FB900 Offset: 0x39FB900 VA: 0x39FB900
	private void OnPlayerInVehicleStateChanged(GEvent evt) { }

	// RVA: 0x39FB688 Offset: 0x39FB688 VA: 0x39FB688
	private void TrySetExtraShowFlag() { }

	// RVA: 0x39F8354 Offset: 0x39F8354 VA: 0x39F8354
	private void RefreshWeaponCustomLevel(int showLevel, ResourceID showResID) { }

	// RVA: 0x39EF8F4 Offset: 0x39EF8F4 VA: 0x39EF8F4
	private void ClearCustomLevel() { }

	// RVA: 0x39FBBB0 Offset: 0x39FBBB0 VA: 0x39FBBB0
	private void OnEighthShowInfiniteItemRewardFlyEnd(uint type, bool show) { }

	// RVA: 0x39F8FA4 Offset: 0x39F8FA4 VA: 0x39F8FA4
	private void RefreshEighthBg() { }

	// RVA: 0x39EB558 Offset: 0x39EB558 VA: 0x39EB558
	public void InitEighthBg(bool clearFlag = true) { }

	// RVA: 0x39EBCB4 Offset: 0x39EBCB4 VA: 0x39EBCB4
	private void RefreshShowEighthInfiniteEffect() { }

	// RVA: 0x39FBD4C Offset: 0x39FBD4C VA: 0x39FBD4C
	private void OnShowWeaponAffixTip(ShowHudOnceEffectContext ctx) { }

	// RVA: 0x39FBF6C Offset: 0x39FBF6C VA: 0x39FBF6C
	private void OnArmsRaceLevelUpdate(int value) { }

	// RVA: 0x39FC1F4 Offset: 0x39FC1F4 VA: 0x39FC1F4
	public void .ctor() { }

	// RVA: 0x39FC324 Offset: 0x39FC324 VA: 0x39FC324
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x39FC5F0 Offset: 0x39FC5F0 VA: 0x39FC5F0
	private void <OnWeaponSkinChanged>b__119_0() { }

	[CompilerGenerated]
	// RVA: 0x39FC66C Offset: 0x39FC66C VA: 0x39FC66C
	private void <OnSecondWeaponDataEffectiveChanged>b__145_0() { }

	[CompilerGenerated]
	// RVA: 0x39FC69C Offset: 0x39FC69C VA: 0x39FC69C
	private void <OnWeaponReinforcedEffect>b__179_0() { }

	[CompilerGenerated]
	// RVA: 0x39FC714 Offset: 0x39FC714 VA: 0x39FC714
	private void <DelayCallHideEvoGunKillCountView>b__187_0() { }

	// RVA: 0x39FC7F8 Offset: 0x39FC7F8 VA: 0x39FC7F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39FC800 Offset: 0x39FC800 VA: 0x39FC800
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x39FC808 Offset: 0x39FC808 VA: 0x39FC808
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x39FC810 Offset: 0x39FC810 VA: 0x39FC810
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x39FC818 Offset: 0x39FC818 VA: 0x39FC818
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x39FC820 Offset: 0x39FC820 VA: 0x39FC820
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x39FC828 Offset: 0x39FC828 VA: 0x39FC828
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class AwakeWeaponIconMaterialState // TypeDefIndex: 22275
{

	// Fields
	private readonly UIAtlas m_Atlas; // 0x10
	private readonly string m_SpriteName; // 0x18

	// Methods

	// RVA: 0x3A05B64 Offset: 0x3A05B64 VA: 0x3A05B64
	public void .ctor(UISprite sprite) { }

	// RVA: 0x3A05CA0 Offset: 0x3A05CA0 VA: 0x3A05CA0
	public bool IsSameSprite(UISprite sprite) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 22276
{

	// Fields
	public UISprite weaponIcon; // 0x10
	public Func<string> getCurrentSlotIcon; // 0x18
	public string slotIcon; // 0x20
	public bool widthFixed; // 0x28
	public UISprite linkedIcon; // 0x30

	// Methods

	// RVA: 0x3A05DEC Offset: 0x3A05DEC VA: 0x3A05DEC
	public void .ctor() { }

	// RVA: 0x3A05DF4 Offset: 0x3A05DF4 VA: 0x3A05DF4
	internal void <ApplyUGCSlotIcon>b__0(UIAtlas atlas, string spriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 22277
{

	// Fields
	public UIHudWeaponInfoController <>4__this; // 0x10
	public string slotIcon; // 0x18

	// Methods

	// RVA: 0x3A06034 Offset: 0x3A06034 VA: 0x3A06034
	public void .ctor() { }

	// RVA: 0x3A0603C Offset: 0x3A0603C VA: 0x3A0603C
	internal void <RefreshUGCSlotIcon>b__0(UIAtlas atlas, string spriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetKillCountView>d__191 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22278
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudWeaponInfoController <>4__this; // 0x20
	public uint weaponSkinID; // 0x28
	public uint killCount; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A06254 Offset: 0x3A06254 VA: 0x3A06254
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A06280 Offset: 0x3A06280 VA: 0x3A06280 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A06284 Offset: 0x3A06284 VA: 0x3A06284 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A0645C Offset: 0x3A0645C VA: 0x3A0645C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A06464 Offset: 0x3A06464 VA: 0x3A06464 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A064A4 Offset: 0x3A064A4 VA: 0x3A064A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
