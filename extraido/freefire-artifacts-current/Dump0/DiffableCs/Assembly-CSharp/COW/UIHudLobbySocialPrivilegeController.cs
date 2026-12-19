// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudLobbySocialPrivilegeController : UIBaseController // TypeDefIndex: 17426
{

	// Fields
	public const int SubSlotCount = 15;
	public const int SocialLobbyExpireProgressThresholdSec = 120;
	public const int SocialLobbyExpireCountdownThresholdSec = 10;
	public const uint VISIBILITY_STATE_CARRY = 134217728;
	private const int OpenBgHeightExtraPadding = 20;
	private const float PrivilegeVfxShowDuration = 3;
	private const float PrivilegeAcquireVfxCooldown = 1;
	private const string PrivilegeViewInAnimName = "UIFX_Ninth_SYS_UIHudLobbySocialPrivilege_In";
	private const string PrivilegeViewOutAnimName = "UIFX_Ninth_SYS_UIHudLobbySocialPrivilege_Out";
	private const string SelectedTypePrefsKeySegment = "SocialLobbyPrivilegeSelectedType";
	private static readonly Color MainEntryUsageIconColor; // 0x0
	protected UIHudLobbySocialPrivilegeView m_View; // 0xB0
	private List<UIHudLobbySocialPrivilegeSubBtnController> m_SubBtns; // 0xB8
	private bool m_SubListOpen; // 0xC0
	private LobbySocialPropType m_SelectedType; // 0xC4
	private bool m_InMainUsageState; // 0xC8
	private Color m_MainEntryNormalIconColor; // 0xCC
	private UIHudLobbySocialPrivilegeManager m_PrivilegePropMgr; // 0xE0
	private bool m_MainEntryRemainTimeHeartbeatActive; // 0xE8
	private ulong m_MainEntryRemainTimeHeartbeatEndUnix; // 0xF0
	private uint m_MainEntryRemainTimeHeartbeatDelayCallId; // 0xF8
	private uint m_SendExpiredPrivilegeItemsDelayCallId; // 0xFC
	private List<uint> m_PendingExpiredPrivilegeItemIds; // 0x100
	private uint m_FirstPrivilegeVfxDelayCallId; // 0x108
	private uint m_SwitchPrivilegeVfxDelayCallId; // 0x10C
	private uint m_SubListCloseDelayCallId; // 0x110
	private uint m_DelayedPrivilegeSwitchDelayCallId; // 0x114
	private LobbySocialPropType m_DelayedPrivilegeSwitchType; // 0x118
	private Dictionary<uint, int> m_LastAvailablePrivilegeItemCounts; // 0x120
	private bool m_hasSyncPrivilegeItemTable; // 0x128
	private float m_LastPrivilegeAcquireVfxTime; // 0x12C
	public const uint VISIBILITY_STATE_DANCEPOOL = 268435456;
	public const uint VISIBILITY_STATE_CHANGE = 268435456;
	private UIClickMask m_ClickMask; // 0x130
	private bool m_isWaitingVisible; // 0x138
	private readonly string GuideKey; // 0x140
	private readonly float GuideDuration; // 0x148
	private uint m_GuideDelayCallKey; // 0x14C
	private string m_GuideKey; // 0x150

	// Methods

	// RVA: 0x2246B94 Offset: 0x2246B94 VA: 0x2246B94
	public static ResourceID GetResourceID() { }

	// RVA: 0x2246C48 Offset: 0x2246C48 VA: 0x2246C48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2246E60 Offset: 0x2246E60 VA: 0x2246E60 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x2248BF8 Offset: 0x2248BF8 VA: 0x2248BF8
	private void TryAddClickMask() { }

	// RVA: 0x2248D78 Offset: 0x2248D78 VA: 0x2248D78
	private void TryCloseClickMask() { }

	// RVA: 0x2248DF4 Offset: 0x2248DF4 VA: 0x2248DF4
	private void ResetClickMask() { }

	// RVA: 0x2248EF0 Offset: 0x2248EF0 VA: 0x2248EF0
	private void OnCloseSubListPanel() { }

	// RVA: 0x2248F54 Offset: 0x2248F54 VA: 0x2248F54
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x2249200 Offset: 0x2249200 VA: 0x2249200 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2249298 Offset: 0x2249298 VA: 0x2249298
	private void OnCarryStateChanged() { }

	// RVA: 0x22489D4 Offset: 0x22489D4 VA: 0x22489D4
	private void RefreshCarryStateVisibility() { }

	// RVA: 0x22499B4 Offset: 0x22499B4 VA: 0x22499B4
	private bool IsPrivilegeUsageBlockedByCarry() { }

	// RVA: 0x2249AF0 Offset: 0x2249AF0 VA: 0x2249AF0 Slot: 40
	public override void Hide() { }

	// RVA: 0x2247E58 Offset: 0x2247E58 VA: 0x2247E58
	private void CreateSubGridView() { }

	// RVA: 0x2249B7C Offset: 0x2249B7C VA: 0x2249B7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x224A9A8 Offset: 0x224A9A8 VA: 0x224A9A8
	private void OnAddLocalPlayer() { }

	// RVA: 0x224AA98 Offset: 0x224AA98 VA: 0x224AA98
	private void OnPlayerAliveStateChanged(uint playerID) { }

	// RVA: 0x224AC3C Offset: 0x224AC3C VA: 0x224AC3C
	private void OnInventoryOrPlayerChanged(LGDPEFPFOBK item) { }

	// RVA: 0x224AEB8 Offset: 0x224AEB8 VA: 0x224AEB8
	private void OnInventoryItemCountChangedByDataId(uint dataId) { }

	// RVA: 0x224B0A8 Offset: 0x224B0A8 VA: 0x224B0A8
	private void OnPrivilegeItemExchange() { }

	// RVA: 0x224B13C Offset: 0x224B13C VA: 0x224B13C
	private void OnNewItemOnHandExitPrivilege(UiNewitemOnHandContext ctx) { }

	// RVA: 0x224B4D0 Offset: 0x224B4D0 VA: 0x224B4D0
	public bool SlotSupportsResetBtnUI(LobbySocialPropType slot) { }

	// RVA: 0x224B540 Offset: 0x224B540 VA: 0x224B540
	public bool ShouldEquipToHandWhenMainEntryUse(LobbySocialPropType slot) { }

	// RVA: 0x224B3F0 Offset: 0x224B3F0 VA: 0x224B3F0
	private void OnExitSelectionRequested(UiLobbySocialPrivilegeExitSelectionContext ctx) { }

	// RVA: 0x224B5B0 Offset: 0x224B5B0 VA: 0x224B5B0
	private void OnDeformResetEvent() { }

	// RVA: 0x224B690 Offset: 0x224B690 VA: 0x224B690
	private void OnDeformAppliedEvent() { }

	// RVA: 0x224B704 Offset: 0x224B704 VA: 0x224B704
	private void OnSlotClickEvent(int v) { }

	// RVA: 0x224BC90 Offset: 0x224BC90 VA: 0x224BC90
	private void OnArrowClick() { }

	// RVA: 0x224BEDC Offset: 0x224BEDC VA: 0x224BEDC
	private void OpenSubListPanel() { }

	// RVA: 0x2248458 Offset: 0x2248458 VA: 0x2248458
	private void CloseSubListPanel(bool playAnimation = true) { }

	// RVA: 0x224C9AC Offset: 0x224C9AC VA: 0x224C9AC
	private void HideSubListPanelNodes() { }

	// RVA: 0x2249010 Offset: 0x2249010 VA: 0x2249010
	private void CancelSubListCloseDelayCall() { }

	// RVA: 0x224C708 Offset: 0x224C708 VA: 0x224C708
	private void PlayPrivilegeViewAnimation(string animName) { }

	// RVA: 0x224C860 Offset: 0x224C860 VA: 0x224C860
	private float GetPrivilegeViewAnimationLength(string animName) { }

	// RVA: 0x2248288 Offset: 0x2248288 VA: 0x2248288
	public void RefreshAllSlots() { }

	// RVA: 0x224C5D0 Offset: 0x224C5D0 VA: 0x224C5D0
	private void ForceRefreshSubListLayout() { }

	// RVA: 0x224D67C Offset: 0x224D67C VA: 0x224D67C
	private void StopSubListSpringPositions(UIGrid grid) { }

	// RVA: 0x224D37C Offset: 0x224D37C VA: 0x224D37C
	private void ApplySocialLobbyEntranceAndArrowVisibility(int visibleCount) { }

	// RVA: 0x224D9CC Offset: 0x224D9CC VA: 0x224D9CC
	private void GetAvailablePrivilegeItemCounts(Dictionary<uint, int> itemCounts) { }

	// RVA: 0x2247DE4 Offset: 0x2247DE4 VA: 0x2247DE4
	private void RefreshAvailablePrivilegeItemCountCache() { }

	// RVA: 0x224CFD8 Offset: 0x224CFD8 VA: 0x224CFD8
	private void CheckAndPlayPrivilegeAcquireVfx() { }

	// RVA: 0x224E12C Offset: 0x224E12C VA: 0x224E12C
	private void CheckFirstPrivilegeVfx(Action onAction) { }

	// RVA: 0x224DEA4 Offset: 0x224DEA4 VA: 0x224DEA4
	private void PlayFirstPrivilegeVfx(Action onAction) { }

	// RVA: 0x224E1E4 Offset: 0x224E1E4 VA: 0x224E1E4
	private void PlaySwitchPrivilegeVfx() { }

	[IDTag(1)]
	// RVA: 0x2247924 Offset: 0x2247924 VA: 0x2247924
	private void HidePrivilegeVfx(bool cancelDelayCall) { }

	[IDTag(0)]
	// RVA: 0x224E438 Offset: 0x224E438 VA: 0x224E438
	private void HidePrivilegeVfx(GameObject vfx, ref uint delayCallId, bool cancelDelayCall) { }

	// RVA: 0x224CBA0 Offset: 0x224CBA0 VA: 0x224CBA0
	private bool RefreshSubSlotAtIndex(LobbySocialPropType slotIndex) { }

	// RVA: 0x224CE18 Offset: 0x224CE18 VA: 0x224CE18
	private void RefreshOpenBgHeightByVisibleCount(int visibleCount) { }

	// RVA: 0x224ED38 Offset: 0x224ED38 VA: 0x224ED38
	private LobbySocialPropType ResolveSavedSlotTypeItemInBag(LobbySocialPropType saved) { }

	// RVA: 0x224C150 Offset: 0x224C150 VA: 0x224C150
	private void CheckAndSendExpiredPrivilegeItems() { }

	// RVA: 0x224F1B0 Offset: 0x224F1B0 VA: 0x224F1B0
	private void AddExpiredPrivilegeItem(uint dataId, List<uint> expiredItemIds) { }

	// RVA: 0x224F610 Offset: 0x224F610 VA: 0x224F610
	private void OnPrivilegeItemCountdownFinished() { }

	// RVA: 0x224F450 Offset: 0x224F450 VA: 0x224F450
	private void DelaySendPrivilegeItemExpired(List<uint> expiredItemIds) { }

	// RVA: 0x224F698 Offset: 0x224F698 VA: 0x224F698
	private void ScheduleSendPendingExpiredPrivilegeItems() { }

	// RVA: 0x224F7C4 Offset: 0x224F7C4 VA: 0x224F7C4
	private void SendPendingExpiredPrivilegeItems() { }

	// RVA: 0x224F2F4 Offset: 0x224F2F4 VA: 0x224F2F4
	private void ClearExpiredPrivilegeItemCallbacks(List<uint> expiredItemIds) { }

	// RVA: 0x224A89C Offset: 0x224A89C VA: 0x224A89C
	private void ClearDelayedExpiredPrivilegeItems() { }

	// RVA: 0x224A6C8 Offset: 0x224A6C8 VA: 0x224A6C8
	private void ClearMainEntryRemainTimeCountdown() { }

	// RVA: 0x2247AAC Offset: 0x2247AAC VA: 0x2247AAC
	private void SetMainEntryProgressActive(bool active) { }

	// RVA: 0x224FAFC Offset: 0x224FAFC VA: 0x224FAFC
	private void StartMainEntryRemainTimeHeartbeat(ulong endUnix) { }

	// RVA: 0x224FA04 Offset: 0x224FA04 VA: 0x224FA04
	private void StopMainEntryRemainTimeHeartbeat() { }

	// RVA: 0x224FCF4 Offset: 0x224FCF4 VA: 0x224FCF4
	private void ScheduleMainEntryRemainTimeHeartbeat() { }

	// RVA: 0x224FE78 Offset: 0x224FE78 VA: 0x224FE78
	private void OnMainEntryRemainTimeHeartbeatTick() { }

	// RVA: 0x224FB74 Offset: 0x224FB74 VA: 0x224FB74
	private void UpdateMainEntryRemainTimeProgressFill() { }

	// RVA: 0x224FF08 Offset: 0x224FF08 VA: 0x224FF08
	private void ApplyMainEntryRemainTimeCountdown(uint dataId) { }

	// RVA: 0x2249868 Offset: 0x2249868 VA: 0x2249868
	private void NotifyRemainTimeView(bool visible, ulong endUnix, uint dataId) { }

	// RVA: 0x225058C Offset: 0x225058C VA: 0x225058C
	private bool SelectAvailablePrivilegeToMainEntryView() { }

	// RVA: 0x22492F8 Offset: 0x22492F8 VA: 0x22492F8
	private void RefreshMainEntryView() { }

	// RVA: 0x224BB6C Offset: 0x224BB6C VA: 0x224BB6C
	private void OnSlotSelected(LobbySocialPropType slot) { }

	// RVA: 0x2250D10 Offset: 0x2250D10 VA: 0x2250D10
	private string GetSelectedTypePrefsKey() { }

	// RVA: 0x22480CC Offset: 0x22480CC VA: 0x22480CC
	private void LoadSavedSelectedType() { }

	// RVA: 0x2250E28 Offset: 0x2250E28 VA: 0x2250E28
	private static bool IsValidSavedPropType(int propType) { }

	// RVA: 0x2250BBC Offset: 0x2250BBC VA: 0x2250BBC
	private void SaveSelectedType(LobbySocialPropType propType) { }

	// RVA: 0x2250A88 Offset: 0x2250A88 VA: 0x2250A88
	private void ApplyMainButtonIcon(LobbySocialPropType propType) { }

	// RVA: 0x2248884 Offset: 0x2248884 VA: 0x2248884
	private void ApplyMainButtonIconColor() { }

	// RVA: 0x2250E90 Offset: 0x2250E90 VA: 0x2250E90
	private bool TryEquipSlotItemToHand(LobbySocialPropType propType, Func<bool> canSwapToHand, Action<bool> onEquipFinished, bool unequipCurrentPrivilegeBeforeSwitch = true) { }

	// RVA: 0x2251290 Offset: 0x2251290 VA: 0x2251290
	private PBJFPNMNEIK ResolveEquipSlotForPrivilegeItem(AACOHFNEAJJ inventoryManager, LGDPEFPFOBK slotItem) { }

	// RVA: 0x2251338 Offset: 0x2251338 VA: 0x2251338
	private bool TryUnequipCurrentPrivilegeItemBeforeSwitch(AACOHFNEAJJ inv, LGDPEFPFOBK targetPrivilegeItem) { }

	// RVA: 0x224B84C Offset: 0x224B84C VA: 0x224B84C
	private bool TryScheduleDelayedPrivilegeSwitchAfterUnequip(LobbySocialPropType targetType) { }

	// RVA: 0x2251764 Offset: 0x2251764 VA: 0x2251764
	private void OnDelayedPrivilegeSwitchTick() { }

	// RVA: 0x2249100 Offset: 0x2249100 VA: 0x2249100
	private void CancelDelayedPrivilegeSwitch() { }

	// RVA: 0x224BC28 Offset: 0x224BC28 VA: 0x224BC28
	private void TryEnterCurrentPrivilegeReleaseState() { }

	// RVA: 0x2251860 Offset: 0x2251860 VA: 0x2251860
	private void TryEnterPrivilegeReleaseState(LobbySocialPropType propType, bool unequipCurrentPrivilegeBeforeSwitch = true) { }

	// RVA: 0x2251A08 Offset: 0x2251A08 VA: 0x2251A08
	private void OnPrivilegeEquipFinishedForReleaseState(LobbySocialPropType propType, bool equipSuccess) { }

	// RVA: 0x2251C30 Offset: 0x2251C30 VA: 0x2251C30
	private void ShowPrivilegeEquipTips(LobbySocialPropType propType) { }

	// RVA: 0x2251AB4 Offset: 0x2251AB4 VA: 0x2251AB4
	private bool CanEnterPrivilegeReleaseState(LobbySocialPropType propType) { }

	// RVA: 0x2251E90 Offset: 0x2251E90 VA: 0x2251E90
	private void EnterCurrentPrivilegeReleaseState() { }

	// RVA: 0x2249624 Offset: 0x2249624 VA: 0x2249624
	private void ExitMainEntryUsageState(bool clearLocalPlayerState = false, bool unequipPrivilegeItem = true, bool restoreFireHud = true) { }

	// RVA: 0x22497E0 Offset: 0x22497E0 VA: 0x22497E0
	private void SetMainEntryUsageState(bool inUsageState) { }

	// RVA: 0x2251FFC Offset: 0x2251FFC VA: 0x2251FFC
	private void TryUnequipCurrentPrivilegeItem() { }

	// RVA: 0x22514E8 Offset: 0x22514E8 VA: 0x22514E8
	private bool TryGetCurrentEquippedPrivilegeItem(AACOHFNEAJJ inv, out LGDPEFPFOBK privilegeItem) { }

	// RVA: 0x22522F0 Offset: 0x22522F0 VA: 0x22522F0
	private bool TryGetEquippedPrivilegeItem(LobbySocialPropType propType, AACOHFNEAJJ inv, out LGDPEFPFOBK privilegeItem) { }

	// RVA: 0x2252164 Offset: 0x2252164 VA: 0x2252164
	private void TryCancelEquippedPrivilegeItem(AACOHFNEAJJ inv, LGDPEFPFOBK privilegeItem) { }

	// RVA: 0x2252414 Offset: 0x2252414 VA: 0x2252414
	private void OnMainBtnClick() { }

	// RVA: 0x224A470 Offset: 0x224A470 VA: 0x224A470
	public void ClearSocialLobbyLocalPlayerState() { }

	// RVA: 0x224BD80 Offset: 0x224BD80 VA: 0x224BD80
	public void LogClick(string posfix) { }

	// RVA: 0x22477D4 Offset: 0x22477D4 VA: 0x22477D4
	private void InitGuideKey() { }

	// RVA: 0x2252564 Offset: 0x2252564 VA: 0x2252564
	private void SaveGuideKey() { }

	// RVA: 0x224D824 Offset: 0x224D824 VA: 0x224D824
	private void CheckGuide() { }

	// RVA: 0x2252664 Offset: 0x2252664 VA: 0x2252664
	private void OnNinthTokenVFXFlyFinishedCallback() { }

	// RVA: 0x225272C Offset: 0x225272C VA: 0x225272C
	private void PlayTokenVFXFlyEffect() { }

	// RVA: 0x224A5E8 Offset: 0x224A5E8 VA: 0x224A5E8
	private void ClearGuide() { }

	// RVA: 0x2252954 Offset: 0x2252954 VA: 0x2252954
	public void .ctor() { }

	// RVA: 0x2252C28 Offset: 0x2252C28 VA: 0x2252C28
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2252C7C Offset: 0x2252C7C VA: 0x2252C7C
	private void <CheckGuide>b__137_0() { }

	[CompilerGenerated]
	// RVA: 0x2252CAC Offset: 0x2252CAC VA: 0x2252CAC
	private void <OnNinthTokenVFXFlyFinishedCallback>b__138_0() { }

	[CompilerGenerated]
	// RVA: 0x2252CB0 Offset: 0x2252CB0 VA: 0x2252CB0
	private void <PlayTokenVFXFlyEffect>b__139_0() { }

	// RVA: 0x2252CE0 Offset: 0x2252CE0 VA: 0x2252CE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2252CE8 Offset: 0x2252CE8 VA: 0x2252CE8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x2252CF0 Offset: 0x2252CF0 VA: 0x2252CF0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2252CF8 Offset: 0x2252CF8 VA: 0x2252CF8
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2252D00 Offset: 0x2252D00 VA: 0x2252D00
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 17421
{

	// Fields
	public bool waitForTargetEquip; // 0x10
	public LGDPEFPFOBK slotItem; // 0x18
	public Func<bool> canSwapToHand; // 0x20
	public Player localPlayer; // 0x28
	public PBJFPNMNEIK targetSlot; // 0x30
	public UIHudLobbySocialPrivilegeController <>4__this; // 0x38
	public AACOHFNEAJJ inventoryManager; // 0x40
	public Action<bool> onEquipFinished; // 0x48

	// Methods

	// RVA: 0x2251288 Offset: 0x2251288 VA: 0x2251288
	public void .ctor() { }

	// RVA: 0x2252D08 Offset: 0x2252D08 VA: 0x2252D08
	internal bool <TryEquipSlotItemToHand>b__0(LGDPEFPFOBK equipedItem) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 17422
{

	// Fields
	public UIHudLobbySocialPrivilegeController <>4__this; // 0x10
	public LobbySocialPropType propType; // 0x18

	// Methods

	// RVA: 0x2251A00 Offset: 0x2251A00 VA: 0x2251A00
	public void .ctor() { }

	// RVA: 0x2252E20 Offset: 0x2252E20 VA: 0x2252E20
	internal bool <TryEnterPrivilegeReleaseState>b__0() { }

	// RVA: 0x2252E40 Offset: 0x2252E40 VA: 0x2252E40
	internal void <TryEnterPrivilegeReleaseState>b__1(bool equipSuccess) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 17423
{

	// Fields
	public UIHudLobbySocialPrivilegeController <>4__this; // 0x10
	public GameObject vfx; // 0x18
	public Action onAction; // 0x20

	// Methods

	// RVA: 0x224E1DC Offset: 0x224E1DC VA: 0x224E1DC
	public void .ctor() { }

	// RVA: 0x2252E64 Offset: 0x2252E64 VA: 0x2252E64
	internal void <PlayFirstPrivilegeVfx>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 17424
{

	// Fields
	public UIHudLobbySocialPrivilegeController <>4__this; // 0x10
	public GameObject vfx; // 0x18

	// Methods

	// RVA: 0x224E430 Offset: 0x224E430 VA: 0x224E430
	public void .ctor() { }

	// RVA: 0x2252F14 Offset: 0x2252F14 VA: 0x2252F14
	internal void <PlaySwitchPrivilegeVfx>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 17425
{

	// Fields
	public UIHudLobbySocialPrivilegeController <>4__this; // 0x10
	public uint dataId; // 0x18
	public ulong endUnix; // 0x20

	// Methods

	// RVA: 0x2250430 Offset: 0x2250430 VA: 0x2250430
	public void .ctor() { }

	// RVA: 0x2252FA0 Offset: 0x2252FA0 VA: 0x2252FA0
	internal void <ApplyMainEntryRemainTimeCountdown>b__0() { }

	// RVA: 0x225320C Offset: 0x225320C VA: 0x225320C
	internal void <ApplyMainEntryRemainTimeCountdown>b__1() { }
}
