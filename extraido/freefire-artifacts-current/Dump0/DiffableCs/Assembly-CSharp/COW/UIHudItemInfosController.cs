// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudItemInfosController : UIBaseController // TypeDefIndex: 21555
{

	// Fields
	private const int SlotCount = 4;
	private readonly UIHudItemInfosController.SlotInventory[] m_Slots; // 0xB0
	private readonly Dictionary<uint, UIHudItemInfosController.MedkitIconPriority> m_MedkitPriorityDict; // 0xB8
	private bool m_TrackedIsFastRunning; // 0xC0
	private bool m_TrackedIsInhalering; // 0xC1
	private bool m_TrackedIsUsingPED; // 0xC2
	private uint m_LastSyncPid; // 0xC4
	private UIHudItemInfosView m_View; // 0xC8
	private Player m_CurrentTrackingPlayer; // 0xD0
	private List<CureGearSettingData> m_CureGearSettingData; // 0xD8
	private const string DefaultGrenadeSpriteName = "UI_icon_Grenade";
	private const string DefaultIceWallSpriteName = "UI_icon_GlooShield";
	private const string InfiniteCountText = "∞";
	private const int MaxIconSize = 46;

	// Methods

	// RVA: 0x363C798 Offset: 0x363C798 VA: 0x363C798
	public static ResourceID GetResourceID() { }

	// RVA: 0x363C84C Offset: 0x363C84C VA: 0x363C84C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x363D93C Offset: 0x363D93C VA: 0x363D93C Slot: 39
	public override void Show() { }

	// RVA: 0x363D700 Offset: 0x363D700 VA: 0x363D700
	private void InitTrackingItemStateFromModel() { }

	// RVA: 0x363D000 Offset: 0x363D000 VA: 0x363D000
	private void InitMedkitPriorityDict() { }

	// RVA: 0x363E030 Offset: 0x363E030 VA: 0x363E030
	private bool IsValidObserverTypeForShow() { }

	// RVA: 0x363D828 Offset: 0x363D828 VA: 0x363D828
	private void RefreshVisibleByObserverType() { }

	// RVA: 0x363E0DC Offset: 0x363E0DC VA: 0x363E0DC
	private void SyncTrackingPlayerFromObserver() { }

	// RVA: 0x363EB24 Offset: 0x363EB24 VA: 0x363EB24
	private void Update() { }

	// RVA: 0x363EE8C Offset: 0x363EE8C VA: 0x363EE8C
	private void PollTrackedPlayerStateForMedkit() { }

	// RVA: 0x363F06C Offset: 0x363F06C VA: 0x363F06C
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x363F22C Offset: 0x363F22C VA: 0x363F22C
	private void OnAddObserver(uint data) { }

	// RVA: 0x363F29C Offset: 0x363F29C VA: 0x363F29C
	private void OnLocalPlayerRevive() { }

	// RVA: 0x363F0DC Offset: 0x363F0DC VA: 0x363F0DC
	private void DiscardSlotsIfStale() { }

	// RVA: 0x363D9A8 Offset: 0x363D9A8 VA: 0x363D9A8
	private void OnTrackingItemStateChanged(UiObserverTrackingItemStateChangedContext data) { }

	// RVA: 0x363F86C Offset: 0x363F86C VA: 0x363F86C
	private void OnTrackingItemStateUpdate(UiObserverTrackingItemStateUpdateContext ctx) { }

	// RVA: 0x363FF78 Offset: 0x363FF78 VA: 0x363FF78
	private void OnNewItemOnHand(UiNewitemOnHandContext ctx) { }

	// RVA: 0x3640148 Offset: 0x3640148 VA: 0x3640148
	private void OnTrackedPlayerHPChanged(GEvent data) { }

	// RVA: 0x36402F0 Offset: 0x36402F0 VA: 0x36402F0
	private void OnTrackedPlayerEPChanged(GEvent data) { }

	// RVA: 0x3640498 Offset: 0x3640498 VA: 0x3640498
	private void OnInhalerOrPEDUseFinished() { }

	// RVA: 0x363F318 Offset: 0x363F318 VA: 0x363F318
	private void ClearAllSlots() { }

	// RVA: 0x363F3F8 Offset: 0x363F3F8 VA: 0x363F3F8
	private void ApplySingleItemState(KPMMIFEEIIO item, float nowSec, bool isFromUpdate) { }

	// RVA: 0x363F640 Offset: 0x363F640 VA: 0x363F640
	private void RecomputeCurrentDataID(JAKKMNNKFNF slotKind) { }

	// RVA: 0x36405B8 Offset: 0x36405B8 VA: 0x36405B8
	private static bool IsEntryUsable(uint dataID, UIHudItemInfosController.ItemEntry entry, bool isTechDeviceSlot) { }

	// RVA: 0x363E338 Offset: 0x363E338 VA: 0x363E338
	private void RecomputeMedkitCurrentDataID() { }

	// RVA: 0x36406D8 Offset: 0x36406D8 VA: 0x36406D8
	private uint GetMedkitDataIDForType(int medkitType) { }

	// RVA: 0x36407C0 Offset: 0x36407C0 VA: 0x36407C0
	private static bool TryStockedMedkitID(UIHudItemInfosController.SlotInventory slot, uint dataID) { }

	// RVA: 0x36408B8 Offset: 0x36408B8 VA: 0x36408B8
	private uint TryPromoteToSuperMedkit(Player p, UIHudItemInfosController.SlotInventory slot, uint medkitDataID) { }

	// RVA: 0x363EFD0 Offset: 0x363EFD0 VA: 0x363EFD0
	private void RecomputeMedkitAndRefresh() { }

	// RVA: 0x363E6DC Offset: 0x363E6DC VA: 0x363E6DC
	private void ApplyHandToCurrent() { }

	// RVA: 0x363E8E8 Offset: 0x363E8E8 VA: 0x363E8E8
	private void RefreshAll() { }

	// RVA: 0x363FEB0 Offset: 0x363FEB0 VA: 0x363FEB0
	private void RefreshSlot(JAKKMNNKFNF slot) { }

	// RVA: 0x36415FC Offset: 0x36415FC VA: 0x36415FC
	private uint CurrentDataIDOf(JAKKMNNKFNF slot) { }

	// RVA: 0x3641688 Offset: 0x3641688 VA: 0x3641688
	private uint CurrentCountOf(JAKKMNNKFNF slot) { }

	// RVA: 0x3641798 Offset: 0x3641798 VA: 0x3641798
	private UIHudItemInfosController.ItemEntry CurrentEntryOf(JAKKMNNKFNF slot) { }

	// RVA: 0x36418A4 Offset: 0x36418A4 VA: 0x36418A4
	private static bool ShouldHideGrenadeCount(uint dataID) { }

	// RVA: 0x3641E78 Offset: 0x3641E78 VA: 0x3641E78
	private static void SetCountLabelVisible(UILabel label, bool visible) { }

	// RVA: 0x3641920 Offset: 0x3641920 VA: 0x3641920
	private static UIHudGrenadeBtnController.ButtonType GetButtonTypeFromDataID(uint dataID) { }

	// RVA: 0x3641F98 Offset: 0x3641F98 VA: 0x3641F98
	private static void ClampIconSize(UISprite sprite) { }

	// RVA: 0x36422D8 Offset: 0x36422D8 VA: 0x36422D8
	private static void SetIconClamped(UISprite sprite, ResourceID resourceID) { }

	// RVA: 0x3642488 Offset: 0x3642488 VA: 0x3642488
	private static void SetIconClampedByName(UISprite sprite, string spriteName) { }

	// RVA: 0x364260C Offset: 0x364260C VA: 0x364260C
	private static ResourceID ResolveItemIcon(uint dataID) { }

	// RVA: 0x3640DA8 Offset: 0x3640DA8 VA: 0x3640DA8
	private void RefreshGrenade() { }

	// RVA: 0x3642704 Offset: 0x3642704 VA: 0x3642704
	private static string ResolveGrenadeSpriteName(uint dataID) { }

	// RVA: 0x364284C Offset: 0x364284C VA: 0x364284C
	private static bool IsIceWallFamily(UIHudGrenadeBtnController.ButtonType bt) { }

	// RVA: 0x3641080 Offset: 0x3641080 VA: 0x3641080
	private void RefreshIceWall() { }

	// RVA: 0x36428C0 Offset: 0x36428C0 VA: 0x36428C0
	private static string ResolveIceWallSpriteName(uint dataID) { }

	// RVA: 0x3640AE0 Offset: 0x3640AE0 VA: 0x3640AE0
	private void RefreshMedkit() { }

	// RVA: 0x3642974 Offset: 0x3642974 VA: 0x3642974
	private ResourceID ResolveMedkitIcon(uint dataID, out string iconSource) { }

	// RVA: 0x36412DC Offset: 0x36412DC VA: 0x36412DC
	private void RefreshTechDevice() { }

	// RVA: 0x3642C98 Offset: 0x3642C98 VA: 0x3642C98
	private static string ResolveDroneSpriteName(uint dataID) { }

	// RVA: 0x3642D0C Offset: 0x3642D0C VA: 0x3642D0C
	private static ResourceID ResolveTechDeviceIcon(CHJDJHMPOJG itemData) { }

	// RVA: 0x363EC1C Offset: 0x363EC1C VA: 0x363EC1C
	private void RefreshTechDeviceCD() { }

	// RVA: 0x363D580 Offset: 0x363D580 VA: 0x363D580
	private void SetTechDeviceVisible(bool visible) { }

	// RVA: 0x3642EB4 Offset: 0x3642EB4 VA: 0x3642EB4
	public void .ctor() { }

	// RVA: 0x3642F9C Offset: 0x3642F9C VA: 0x3642F9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3642FA4 Offset: 0x3642FA4 VA: 0x3642FA4
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ItemEntry // TypeDefIndex: 21551
{

	// Fields
	public uint UniqueId; // 0x10
	public uint Count; // 0x14
	public int CoolDownTimeMs; // 0x18
	public int CoolDownRemainTimeMs; // 0x1C
	public float CDSyncedServerTimeSec; // 0x20
	public int RemainCount; // 0x24

	// Methods

	// RVA: 0x36405B0 Offset: 0x36405B0 VA: 0x36405B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SlotInventory // TypeDefIndex: 21552
{

	// Fields
	public Dictionary<uint, UIHudItemInfosController.ItemEntry> Entries; // 0x10
	public List<uint> OrderedDataIDs; // 0x18
	public uint CurrentDataID; // 0x20

	// Methods

	// RVA: 0x36404F8 Offset: 0x36404F8 VA: 0x36404F8
	public void Clear() { }

	// RVA: 0x363CF20 Offset: 0x363CF20 VA: 0x363CF20
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MedkitIconPriority // TypeDefIndex: 21553
{

	// Fields
	public readonly List<int> ShowTypes; // 0x10

	// Methods

	// RVA: 0x363DFA4 Offset: 0x363DFA4 VA: 0x363DFA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 21554
{

	// Fields
	public UISprite sprite; // 0x10

	// Methods

	// RVA: 0x3642480 Offset: 0x3642480 VA: 0x3642480
	public void .ctor() { }

	// RVA: 0x3642FAC Offset: 0x3642FAC VA: 0x3642FAC
	internal void <SetIconClamped>b__0() { }
}
