// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPlayerArmorStatsController : UIBaseController // TypeDefIndex: 21783
{

	// Fields
	private const uint LEVEL5_HELMET_ITEM_ID = 2306;
	private const uint LEVEL5_VEST_ITEM_ID = 2309;
	private UIHudPlayerArmorStatsView m_View; // 0xB0
	private Player m_Player; // 0xB8
	private Player.ODCGCNANDBJ m_FoldingWingStatus; // 0xC0
	private bool m_IsSkateboarding; // 0xC4
	private int curHelmetLevel; // 0xC8
	private int curArmorLevel; // 0xCC
	private EDIJDIGLEJG m_LastHelmetEquipment; // 0xD0
	private EDIJDIGLEJG m_LastVestEquipment; // 0xD8
	private uint m_LastHelmetItemID; // 0xE0
	private uint m_LastVestItemID; // 0xE4
	private VisualInstanceHolder m_HelmetLevel5VfxHolder; // 0xE8
	private VisualInstanceHolder m_VestLevel5VfxHolder; // 0xF0
	private string FilledArmorIcon; // 0xF8
	private string FilledArmorIconBG; // 0x100
	private string FilledArmorIconExplode; // 0x108
	private string FilledArmorIconExplodeBG; // 0x110
	private string FilledHeadIcon; // 0x118
	private string FilledHeadIconBG; // 0x120
	private string FilledHeadIconProtect; // 0x128
	private string FilledHeadIconProtectBG; // 0x130
	private Color NormalColor; // 0x138
	private Color InRecoverColor; // 0x148
	private Color LockColor; // 0x158
	private uint m_HelmetVFXDelayCall; // 0x168
	private uint m_VestVFXDelayCall; // 0x16C
	private uint m_IceWallVFXDelayCall; // 0x170
	private uint m_VestUpgradeVFXDelayCall; // 0x174
	private uint m_HelmetUpgradeVFXDelayCall; // 0x178
	private UIHUDIceWallModuleTipPopOverController m_DetailTipPopoverCtrl; // 0x180
	private GameObject m_curIceWallVFX; // 0x188
	private bool m_PlayerStatsCanShow; // 0x190
	private bool m_UIGroupStatsCanShow; // 0x191
	private BitArrayBoolean m_IceWallModuleVisibility; // 0x198
	private const uint ABANDONLIFE_VISIBILITY_MODULE_OPEN = 1;
	private const uint ABANDONLIFE_VISIBILITY_UPGRADE_NOT_OPEN = 2;
	private Dictionary<int, VisualInstanceHolder> m_SpriteArmorVfxHolderDic; // 0x1A0
	private Dictionary<int, VisualInstanceHolder> m_SpriteArmorFullVfxHolderDic; // 0x1A8
	private UIHudCSAbilityPointPopPanelController m_CSAbilityPointPopPanel; // 0x1B0
	private const string DEFAULT_CS_ABILITY_POINT_ICON_NAME = "UI_CS_Grow_Icon_Crystal_01";
	private uint m_VestDistributeUIFXDelayCall; // 0x1B8
	private uint m_HelmetDistrubuteUIFXDelayCall; // 0x1BC
	private uint m_VFXVestDamagedDelayCall; // 0x1C0
	private uint m_VFXHelmetDamagedDelayCall; // 0x1C4
	private const float VFX_BREAK_BY_EXTRA_DAMAGE_DURATION = 3;
	private uint m_IcewallAudioDelayCall; // 0x1C8
	private uint m_IceWallModuleDelayCall; // 0x1CC
	private float m_icewallModuleCD; // 0x1D0
	private float m_StartTime; // 0x1D4
	private OB46IceWallModule m_Config; // 0x1D8
	private bool m_NeedShowGuide; // 0x1E0
	private List<UIHUDIceWallModuleRewardItem> m_RewardItems; // 0x1E8
	private Coroutine m_CreateClickMaskCoroutine; // 0x1F0
	private UIClickMask m_PopupClickMask; // 0x1F8
	private UIHudUpgradeLinePopOverController m_UpgradePopoverCtrl; // 0x200
	private UIHudUpgradeGemGetController m_UpgradeGemGetCtrl; // 0x208

	// Properties
	private bool CanDriverUse { get; }

	// Methods

	// RVA: 0x37A80D0 Offset: 0x37A80D0 VA: 0x37A80D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x37A817C Offset: 0x37A817C VA: 0x37A817C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37A8FA0 Offset: 0x37A8FA0 VA: 0x37A8FA0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x37A9C3C Offset: 0x37A9C3C VA: 0x37A9C3C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37AA484 Offset: 0x37AA484 VA: 0x37AA484
	private bool get_CanDriverUse() { }

	// RVA: 0x37AA530 Offset: 0x37AA530 VA: 0x37AA530
	private void OnBtnQuickUse() { }

	// RVA: 0x37AA828 Offset: 0x37AA828 VA: 0x37AA828
	private void OnClickCSAbilityPointBtn() { }

	// RVA: 0x37A8A70 Offset: 0x37A8A70 VA: 0x37A8A70
	private void RefreshCSAbilityPointUI() { }

	// RVA: 0x37AAA3C Offset: 0x37AAA3C VA: 0x37AAA3C
	private string GetCSAbilityPointIconName() { }

	// RVA: 0x37A8778 Offset: 0x37A8778 VA: 0x37A8778
	private void OnIceWallMakerActivate() { }

	// RVA: 0x37AAB14 Offset: 0x37AAB14 VA: 0x37AAB14
	private void OnSPChanged(GEvent data) { }

	// RVA: 0x37ABCC0 Offset: 0x37ABCC0 VA: 0x37ABCC0
	private void OnInventoryRepairArmorChanged(int value) { }

	// RVA: 0x37ABD28 Offset: 0x37ABD28 VA: 0x37ABD28
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x37AACD8 Offset: 0x37AACD8 VA: 0x37AACD8
	private void UpdatetVisibility() { }

	// RVA: 0x37ABE44 Offset: 0x37ABE44 VA: 0x37ABE44
	private void OnReadyToGlide(int data) { }

	// RVA: 0x37ABEB0 Offset: 0x37ABEB0 VA: 0x37ABEB0
	private void OnGetOnOffSkateboard(PlayerGetOnOrOffSkateboardContext data) { }

	// RVA: 0x37ABFBC Offset: 0x37ABFBC VA: 0x37ABFBC
	private void UpdateUseBtnStatust(GEvent InParams) { }

	// RVA: 0x37AC1A4 Offset: 0x37AC1A4 VA: 0x37AC1A4
	private void OnAttachmentChanged(InventoryAttachmentEquipStateChangedContext data) { }

	// RVA: 0x37AC3D8 Offset: 0x37AC3D8 VA: 0x37AC3D8
	private void OnShowHudOnceEffect(ShowHudOnceEffectContext ctx) { }

	// RVA: 0x37AC6E4 Offset: 0x37AC6E4 VA: 0x37AC6E4
	private void OnMaxDurabilityChanged(uint playerID) { }

	// RVA: 0x37AC868 Offset: 0x37AC868 VA: 0x37AC868
	private void OnUseArmorTool() { }

	// RVA: 0x37ACB84 Offset: 0x37ACB84 VA: 0x37ACB84
	private void HideVestUpgradeVFX() { }

	// RVA: 0x37ACC34 Offset: 0x37ACC34 VA: 0x37ACC34
	private void HideHelmetUpgradeVFX() { }

	// RVA: 0x37ACCE4 Offset: 0x37ACCE4 VA: 0x37ACCE4
	private void BindPlayer(Player p) { }

	// RVA: 0x37AD270 Offset: 0x37AD270 VA: 0x37AD270
	private void OnAddPlayer() { }

	// RVA: 0x37AD4F4 Offset: 0x37AD4F4 VA: 0x37AD4F4
	private void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x37ADA04 Offset: 0x37ADA04 VA: 0x37ADA04
	private void OnPlayerPostInit() { }

	// RVA: 0x37AAF20 Offset: 0x37AAF20 VA: 0x37AAF20
	private void RefreshEquipmentStats(PBJFPNMNEIK InSlot = -1) { }

	// RVA: 0x37ADF30 Offset: 0x37ADF30 VA: 0x37ADF30
	private void OnInventoryEquipmentMinDurabilityLockChanged() { }

	// RVA: 0x37ADBF8 Offset: 0x37ADBF8 VA: 0x37ADBF8
	private void RefreshDurabilityLockEffect() { }

	// RVA: 0x37AE0C4 Offset: 0x37AE0C4 VA: 0x37AE0C4
	private void OnEnquipmentEquipStateChanged(GEvent InParams) { }

	// RVA: 0x37ACF00 Offset: 0x37ACF00 VA: 0x37ACF00
	private void ResetLevel5EquipmentBaseline() { }

	// RVA: 0x37AE880 Offset: 0x37AE880 VA: 0x37AE880
	private static uint GetEquipmentItemID(EDIJDIGLEJG equipment, PBJFPNMNEIK slot) { }

	// RVA: 0x37AE2A0 Offset: 0x37AE2A0 VA: 0x37AE2A0
	private bool UpdateLevel5EquipmentState(PBJFPNMNEIK slot) { }

	// RVA: 0x37AE5E4 Offset: 0x37AE5E4 VA: 0x37AE5E4
	private void PlayLevel5VFX(PBJFPNMNEIK slot) { }

	[IDTag(1)]
	// RVA: 0x37ACDDC Offset: 0x37ACDDC VA: 0x37ACDDC
	private void ReleaseLevel5VFX() { }

	[IDTag(0)]
	// RVA: 0x37AE91C Offset: 0x37AE91C VA: 0x37AE91C
	private void ReleaseLevel5VFX(PBJFPNMNEIK slot) { }

	// RVA: 0x37AE9C8 Offset: 0x37AE9C8 VA: 0x37AE9C8
	public void RefreshStrengthenArmorUI() { }

	// RVA: 0x37AED00 Offset: 0x37AED00 VA: 0x37AED00
	private void OnIceWallMakerLevelChange(int value) { }

	// RVA: 0x37AD3A0 Offset: 0x37AD3A0 VA: 0x37AD3A0
	private void RefreshIceWallIcon() { }

	// RVA: 0x37AEF38 Offset: 0x37AEF38 VA: 0x37AEF38
	private void SetIceWallIcon(int level) { }

	// RVA: 0x37AF5EC Offset: 0x37AF5EC VA: 0x37AF5EC
	private void OnPersonaHit(GEvent evt) { }

	// RVA: 0x37AF944 Offset: 0x37AF944 VA: 0x37AF944
	private void OnPersonaBreak(GEvent evt) { }

	// RVA: 0x37AFCA8 Offset: 0x37AFCA8 VA: 0x37AFCA8
	private void OnGotGlooAirdropAward(uint num) { }

	// RVA: 0x37AF0F4 Offset: 0x37AF0F4 VA: 0x37AF0F4
	private void ShowIceWallModule(bool hasIceWallMaker) { }

	// RVA: 0x37AFDAC Offset: 0x37AFDAC VA: 0x37AFDAC
	private void TryShowGuide() { }

	// RVA: 0x37B05F4 Offset: 0x37B05F4 VA: 0x37B05F4
	private void OnOpeningEnd() { }

	// RVA: 0x37B02E0 Offset: 0x37B02E0 VA: 0x37B02E0
	private void ShowIceWallModuleGuide() { }

	// RVA: 0x37B0758 Offset: 0x37B0758 VA: 0x37B0758
	private void DelayShowGuide() { }

	// RVA: 0x37B04CC Offset: 0x37B04CC VA: 0x37B04CC
	private void ShowIceWallModuelStep() { }

	// RVA: 0x37B0270 Offset: 0x37B0270 VA: 0x37B0270
	private void OnRefreshByData(ulong newValue) { }

	// RVA: 0x37B0AD8 Offset: 0x37B0AD8 VA: 0x37B0AD8
	private void OnRefreshCD(uint startTime, uint cd) { }

	// RVA: 0x37B0E1C Offset: 0x37B0E1C VA: 0x37B0E1C
	private void Update() { }

	// RVA: 0x37B0CC8 Offset: 0x37B0CC8 VA: 0x37B0CC8
	private void UpdateCd() { }

	// RVA: 0x37B0F08 Offset: 0x37B0F08 VA: 0x37B0F08
	private void ShowIceWallGifts(UiHudIcewallRewardsContext ctx) { }

	// RVA: 0x37B1410 Offset: 0x37B1410 VA: 0x37B1410
	private ResourceID GetRewardEffectID(int level) { }

	// RVA: 0x37B152C Offset: 0x37B152C VA: 0x37B152C Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x37B171C Offset: 0x37B171C VA: 0x37B171C
	private void OnPlayerStatsVisibilityChanged(bool isVisible) { }

	// RVA: 0x37B166C Offset: 0x37B166C VA: 0x37B166C
	private void RefreshVisibility() { }

	// RVA: 0x37B1788 Offset: 0x37B1788 VA: 0x37B1788
	private void OnShowPlayerArmorStatsVFX(GEvent gEvent) { }

	// RVA: 0x37ADA78 Offset: 0x37ADA78 VA: 0x37ADA78
	private void SetActiveArmorStatsCustomVFX(PBJFPNMNEIK eSlot, bool isShow) { }

	// RVA: 0x37B18F8 Offset: 0x37B18F8 VA: 0x37B18F8
	private void LoadArmorStatsCustomVFX(ResourceID resID, PBJFPNMNEIK eSlot) { }

	// RVA: 0x37B1B30 Offset: 0x37B1B30 VA: 0x37B1B30
	private void LoadArmorStatsCustomFullVFX(ResourceID resID, PBJFPNMNEIK eSlot) { }

	// RVA: 0x37B1D68 Offset: 0x37B1D68 VA: 0x37B1D68
	private void ReleaseArmorStatsCustomVFX(PBJFPNMNEIK eSlot) { }

	// RVA: 0x37B1E80 Offset: 0x37B1E80 VA: 0x37B1E80
	private void ReleaseArmorStatsCustomFullVFX(PBJFPNMNEIK eSlot) { }

	// RVA: 0x37AD650 Offset: 0x37AD650 VA: 0x37AD650
	private void ReleaseAllArmorStatsCustomVFX() { }

	// RVA: 0x37B1FD8 Offset: 0x37B1FD8 VA: 0x37B1FD8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x37B2308 Offset: 0x37B2308 VA: 0x37B2308 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37B219C Offset: 0x37B219C VA: 0x37B219C
	private void TryDestroyClickMask() { }

	// RVA: 0x37B2220 Offset: 0x37B2220 VA: 0x37B2220
	private void TryCloseDetailTipPopover() { }

	// RVA: 0x37B2468 Offset: 0x37B2468 VA: 0x37B2468
	private void StartCreateClickMaskCoroutine() { }

	// RVA: 0x37B2114 Offset: 0x37B2114 VA: 0x37B2114
	private void TryStopCreateClickMaskCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x37B2544 Offset: 0x37B2544 VA: 0x37B2544
	private IEnumerator CreateClickMask() { }

	// RVA: 0x37B2620 Offset: 0x37B2620 VA: 0x37B2620
	private void OnClickIceWallModuleBtn() { }

	// RVA: 0x37B273C Offset: 0x37B273C VA: 0x37B273C
	private void ShowDetailTipPopoverWithClickMask() { }

	// RVA: 0x37B2A94 Offset: 0x37B2A94 VA: 0x37B2A94
	private void OnClickMaskTriggered() { }

	// RVA: 0x37B2AFC Offset: 0x37B2AFC VA: 0x37B2AFC
	private void OnClickUpgradeTipsBtn() { }

	// RVA: 0x37B2D18 Offset: 0x37B2D18 VA: 0x37B2D18
	private void OnUpgradeLevelChanged(int level) { }

	// RVA: 0x37AD918 Offset: 0x37AD918 VA: 0x37AD918
	private void HideUpgradePopover() { }

	// RVA: 0x37A8E3C Offset: 0x37A8E3C VA: 0x37A8E3C
	private void InitUpgradeGemGetCtrl() { }

	// RVA: 0x37B2DE8 Offset: 0x37B2DE8 VA: 0x37B2DE8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x37B307C Offset: 0x37B307C VA: 0x37B307C
	private void <OnAttachmentChanged>b__61_0() { }

	[CompilerGenerated]
	// RVA: 0x37B30B4 Offset: 0x37B30B4 VA: 0x37B30B4
	private void <OnAttachmentChanged>b__61_1() { }

	[CompilerGenerated]
	// RVA: 0x37B30EC Offset: 0x37B30EC VA: 0x37B30EC
	private void <OnShowHudOnceEffect>b__62_0() { }

	[CompilerGenerated]
	// RVA: 0x37B3118 Offset: 0x37B3118 VA: 0x37B3118
	private void <OnShowHudOnceEffect>b__62_1() { }

	[CompilerGenerated]
	// RVA: 0x37B3144 Offset: 0x37B3144 VA: 0x37B3144
	private void <OnIceWallMakerLevelChange>b__82_0() { }

	[CompilerGenerated]
	// RVA: 0x37B31B4 Offset: 0x37B31B4 VA: 0x37B31B4
	private void <OnPersonaHit>b__88_0() { }

	[CompilerGenerated]
	// RVA: 0x37B31F4 Offset: 0x37B31F4 VA: 0x37B31F4
	private void <OnPersonaHit>b__88_1() { }

	[CompilerGenerated]
	// RVA: 0x37B3234 Offset: 0x37B3234 VA: 0x37B3234
	private void <OnPersonaBreak>b__89_0() { }

	[CompilerGenerated]
	// RVA: 0x37B3274 Offset: 0x37B3274 VA: 0x37B3274
	private void <OnPersonaBreak>b__89_1() { }

	// RVA: 0x37B32B4 Offset: 0x37B32B4 VA: 0x37B32B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37B32BC Offset: 0x37B32BC VA: 0x37B32BC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x37B32C4 Offset: 0x37B32C4 VA: 0x37B32C4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37B32CC Offset: 0x37B32CC VA: 0x37B32CC
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x37B32D4 Offset: 0x37B32D4 VA: 0x37B32D4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x37B32DC Offset: 0x37B32DC VA: 0x37B32DC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21780
{

	// Fields
	public static readonly UIHudPlayerArmorStatsController.<>c <>9; // 0x0
	public static Action <>9__101_0; // 0x8

	// Methods

	// RVA: 0x37B32E4 Offset: 0x37B32E4 VA: 0x37B32E4
	private static void .cctor() { }

	// RVA: 0x37B3348 Offset: 0x37B3348 VA: 0x37B3348
	public void .ctor() { }

	// RVA: 0x37B3350 Offset: 0x37B3350 VA: 0x37B3350
	internal void <DelayShowGuide>b__101_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 21781
{

	// Fields
	public UIHudPlayerArmorStatsController <>4__this; // 0x10
	public Player player; // 0x18
	public bool helmet; // 0x20
	public VisualInstanceHolder holder; // 0x28

	// Methods

	// RVA: 0x37AE9C0 Offset: 0x37AE9C0 VA: 0x37AE9C0
	public void .ctor() { }

	// RVA: 0x37B3434 Offset: 0x37B3434 VA: 0x37B3434
	internal void <PlayLevel5VFX>b__0(GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateClickMask>d__128 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21782
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPlayerArmorStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x37B25F4 Offset: 0x37B25F4 VA: 0x37B25F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x37B3534 Offset: 0x37B3534 VA: 0x37B3534 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x37B3538 Offset: 0x37B3538 VA: 0x37B3538 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x37B37D4 Offset: 0x37B37D4 VA: 0x37B37D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x37B37DC Offset: 0x37B37DC VA: 0x37B37DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x37B381C Offset: 0x37B381C VA: 0x37B381C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
