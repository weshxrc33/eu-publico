// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudWeaponInfoUpgradeController : UIBaseController // TypeDefIndex: 22280
{

	// Fields
	public const uint VISIBILITY_STATE_FOLLOWDRIVER = 268435456;
	private UIHudWeaponInfoUpgradeView m_View; // 0xB0
	private uint m_CurAwakeningWeaponUID; // 0xB8
	private readonly Dictionary<uint, float> m_WeaponAwakenReadyTime; // 0xC0
	private readonly Dictionary<uint, float> m_WeaponUpgradeReadyTime; // 0xC8
	private readonly Dictionary<uint, float> m_WeaponDamageUpgradeReadyTime; // 0xD0
	private readonly Dictionary<uint, float> m_WeaponReplacerUpgradeReadyTime; // 0xD8
	private List<UIHudWeaponInfoAwakenTermSelectItem> m_AwakenTermSelectItems; // 0xE0
	private const string WEAPON_AWAKEN_SELECT_ANI_IN = "UIFX_UIHudWeaponInfoUpgrade_WeaponAwakenChooseState_In";
	private const string WEAPON_AWAKEN_SELECT_ANI_OUT = "UIFX_UIHudWeaponInfoUpgrade_WeaponAwakenChooseState_Out";
	private uint m_NinthVFXDelayCallID; // 0xE8
	private uint m_NinthFlyVFXDelayCallID; // 0xEC
	private ResourceID m_UpgradeBtnVFXResId; // 0xF0
	private ResourceID m_GradeProgressMaxOnceResId; // 0xF4
	private static readonly HashSet<uint> s_AliveWeaponUIDTmp; // 0x0
	private static readonly List<uint> s_DictPurgeTmp; // 0x8

	// Methods

	// RVA: 0x3A064AC Offset: 0x3A064AC VA: 0x3A064AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A06560 Offset: 0x3A06560 VA: 0x3A06560 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A0673C Offset: 0x3A0673C VA: 0x3A0673C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3A06B5C Offset: 0x3A06B5C VA: 0x3A06B5C
	private void RegisterEvents() { }

	// RVA: 0x3A0757C Offset: 0x3A0757C VA: 0x3A0757C
	private void RefreshCtrlVisibility(bool show) { }

	// RVA: 0x3A07680 Offset: 0x3A07680 VA: 0x3A07680
	private void OnInventoryItemChanged() { }

	// RVA: 0x3A07A3C Offset: 0x3A07A3C VA: 0x3A07A3C
	private void OnReplacerCountChange() { }

	[IDTag(0)]
	// RVA: 0x3A06F6C Offset: 0x3A06F6C VA: 0x3A06F6C
	private void RefreshWeaponUpgradeBtnShow() { }

	// RVA: 0x3A07F9C Offset: 0x3A07F9C VA: 0x3A07F9C
	private void RefreshUpgradeVFXResId(LLKBKJNHFAO weapon) { }

	// RVA: 0x3A0827C Offset: 0x3A0827C VA: 0x3A0827C
	private ResourceID ResolveUpgradeBtnVFXResId(LLKBKJNHFAO weapon) { }

	// RVA: 0x3A0837C Offset: 0x3A0837C VA: 0x3A0837C
	private ResourceID ResolveGradeProgressMaxOnceResId(LLKBKJNHFAO weapon) { }

	// RVA: 0x3A07B04 Offset: 0x3A07B04 VA: 0x3A07B04
	private void UpdateAllWeaponReadyTimes(AACOHFNEAJJ inventory) { }

	// RVA: 0x3A085D0 Offset: 0x3A085D0 VA: 0x3A085D0
	private void UpdateUpgradeReadyAggregate(uint weaponUID) { }

	// RVA: 0x3A08490 Offset: 0x3A08490 VA: 0x3A08490
	private static void UpdateReadyTime(Dictionary<uint, float> dict, uint weaponUID, bool ready, float now) { }

	// RVA: 0x3A08760 Offset: 0x3A08760 VA: 0x3A08760
	private static void PurgeDroppedFrom(Dictionary<uint, float> dict, HashSet<uint> aliveUIDs) { }

	// RVA: 0x3A073C0 Offset: 0x3A073C0 VA: 0x3A073C0
	private void OnFollowDriverStateChanged() { }

	// RVA: 0x3A08B4C Offset: 0x3A08B4C VA: 0x3A08B4C
	private void OnNinthFlyVFXEnd() { }

	// RVA: 0x3A08DC4 Offset: 0x3A08DC4 VA: 0x3A08DC4
	private void HideNinthFlyVFX() { }

	// RVA: 0x3A08D08 Offset: 0x3A08D08 VA: 0x3A08D08
	private void CancelHideNinthFlyVFXDelayCall() { }

	// RVA: 0x3A078B0 Offset: 0x3A078B0 VA: 0x3A078B0
	private void PlayAwakenBtnNinthVFX() { }

	// RVA: 0x3A08F44 Offset: 0x3A08F44 VA: 0x3A08F44
	private void HideAwakenBtnNinthVFX() { }

	// RVA: 0x3A08E88 Offset: 0x3A08E88 VA: 0x3A08E88
	private void CancelAwakenBtnNinthVFXDelayCall() { }

	// RVA: 0x3A09008 Offset: 0x3A09008 VA: 0x3A09008
	private void OnWeaponAwakenRandomTermsUpdate(uint weaponUID) { }

	// RVA: 0x3A09468 Offset: 0x3A09468 VA: 0x3A09468
	private void OnWeaponAwakenTermSelected(uint termId) { }

	// RVA: 0x3A09688 Offset: 0x3A09688 VA: 0x3A09688
	private void OnWeaponProgressMaxOnce() { }

	// RVA: 0x3A091A8 Offset: 0x3A091A8 VA: 0x3A091A8
	private void RefreshWeaponAwakenTermItems(List<uint> termIds) { }

	[IDTag(1)]
	// RVA: 0x3A0974C Offset: 0x3A0974C VA: 0x3A0974C
	private void RefreshWeaponUpgradeBtnShow(bool showUpgrade) { }

	// RVA: 0x3A097B4 Offset: 0x3A097B4 VA: 0x3A097B4
	private void OnClickGoldWeaponUpgrade() { }

	// RVA: 0x3A09874 Offset: 0x3A09874 VA: 0x3A09874
	private void OnClickWeaponAwaken() { }

	// RVA: 0x3A07E60 Offset: 0x3A07E60 VA: 0x3A07E60
	private void OnClickWeaponAwakenCancel() { }

	// RVA: 0x3A09A98 Offset: 0x3A09A98 VA: 0x3A09A98
	private void OnAddObserver(uint data) { }

	// RVA: 0x3A09B10 Offset: 0x3A09B10 VA: 0x3A09B10
	private void OnLocalPlayerRevive() { }

	// RVA: 0x3A09B70 Offset: 0x3A09B70 VA: 0x3A09B70
	private void OnPlayerDead() { }

	// RVA: 0x3A09C34 Offset: 0x3A09C34 VA: 0x3A09C34 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A09E50 Offset: 0x3A09E50 VA: 0x3A09E50
	public void .ctor() { }

	// RVA: 0x3A0A018 Offset: 0x3A0A018 VA: 0x3A0A018
	private static void .cctor() { }

	// RVA: 0x3A0A104 Offset: 0x3A0A104 VA: 0x3A0A104
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A0A10C Offset: 0x3A0A10C VA: 0x3A0A10C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3A0A114 Offset: 0x3A0A114 VA: 0x3A0A114
	public void <>iFixBaseProxy_OnUIDestory() { }
}
