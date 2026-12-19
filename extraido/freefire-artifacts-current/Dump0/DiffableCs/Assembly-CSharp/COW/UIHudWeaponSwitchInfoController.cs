// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudWeaponSwitchInfoController : UIBaseController // TypeDefIndex: 22287
{

	// Fields
	public UIHudWeaponSwitchInfoView m_View; // 0xB0
	private PBJFPNMNEIK m_EquipSlot; // 0xB8
	private int m_LastAmmoCapacity; // 0xBC
	private int m_LastAmmoLeft; // 0xC0
	private int m_LastAmmoLeftInClip; // 0xC4
	private int m_LastAmmoLeftInBag; // 0xC8
	private bool m_LastInfiniteReserveAmmo; // 0xCC
	private bool m_LastComine; // 0xCD
	private LGDPEFPFOBK m_LastWeaponItem; // 0xD0
	private bool m_LastCombined; // 0xD8
	private float m_LastUpgradeProgress; // 0xDC
	private string m_LastUGCSlotIcon; // 0xE0
	private string m_LastRequestedUGCSlotIcon; // 0xE8
	private float m_QTEEndTime; // 0xF0
	private UILabel m_MaxAmmo; // 0xF8
	private UISprite m_InfiniteAmmo; // 0x100
	private UIProgressBar m_AmmonStatusBar; // 0x108
	private StringBuilder m_Sb; // 0x110
	private GameObject m_FXLevelUpGold; // 0x118
	private float m_FXLevelUpOrDownLastTime; // 0x120
	private float m_FXLevelUpEndTime; // 0x124
	private float m_FXLevelDownEndTime; // 0x128
	private CommonParticleEffect m_FXLevelUp; // 0x130
	private CommonParticleEffect m_FXLevelDown; // 0x138
	private uint m_FXLevelUpLoadTicket; // 0x140
	private const string m_CombineIcon = "UI_Icon_Double_Weapon_Dissolve_mini";
	private const string m_CombineIconHighLight = "UI_Icon_Double_Weapon_mini";
	private Quaternion NormalPrimaryIconRot; // 0x144
	private Quaternion CombinedPrimaryIconRot; // 0x154
	private Color m_MeleeIconInitColor; // 0x164
	public static Color COLOR_GREY; // 0x0
	private int m_LastShieldHP; // 0x174
	public bool ShowEighthInfiniteEffect; // 0x178
	private bool m_ShowAwakeIcon; // 0x179
	private bool m_ShowTermIcon; // 0x17A
	private bool m_ShowSpecialWeponIcon; // 0x17B
	private uint m_CloseCombineSpriteDelayCall; // 0x17C
	private bool m_CombineStateChanged; // 0x180
	private bool m_CanCombine; // 0x181
	private bool m_CanThisWeaponCombine; // 0x182
	private bool m_CombineMachineEffectiveTrigger; // 0x183
	public Action<PBJFPNMNEIK> OnPinMarkCallBack; // 0x188
	private int m_LastShowLevel; // 0x190
	private ResourceID m_LastShowLevelResID; // 0x194
	private List<UISprite> m_CustomLevelList; // 0x198
	private uint m_ReinforceAnimEffectHideDelayID; // 0x1A0

	// Properties
	public PBJFPNMNEIK EquipSlot { get; set; }

	// Methods

	// RVA: 0x3A10708 Offset: 0x3A10708 VA: 0x3A10708
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A107B4 Offset: 0x3A107B4 VA: 0x3A107B4
	public PBJFPNMNEIK get_EquipSlot() { }

	// RVA: 0x3A0D680 Offset: 0x3A0D680 VA: 0x3A0D680
	public void set_EquipSlot(PBJFPNMNEIK value) { }

	// RVA: 0x3A10814 Offset: 0x3A10814 VA: 0x3A10814
	private void Start() { }

	// RVA: 0x3A10AFC Offset: 0x3A10AFC VA: 0x3A10AFC Slot: 14
	protected override void Awake() { }

	// RVA: 0x3A10B60 Offset: 0x3A10B60 VA: 0x3A10B60
	private void SetGameObjectActive(VFXCreateHelper go, bool flag) { }

	// RVA: 0x3A10C1C Offset: 0x3A10C1C VA: 0x3A10C1C
	private void ClearAwakeWeaponIconMaterials() { }

	// RVA: 0x3A10CF8 Offset: 0x3A10CF8 VA: 0x3A10CF8
	private void RefreshAwakeWeaponIconMaterials(UISprite showIcon, bool showAwakeMaterial) { }

	// RVA: 0x3A10F08 Offset: 0x3A10F08 VA: 0x3A10F08 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3A10F68 Offset: 0x3A10F68 VA: 0x3A10F68
	public static bool DontDestroy() { }

	// RVA: 0x3A10FB4 Offset: 0x3A10FB4 VA: 0x3A10FB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A11130 Offset: 0x3A11130 VA: 0x3A11130 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3A11E2C Offset: 0x3A11E2C VA: 0x3A11E2C
	private string OnBotAgentGetRunTimeData() { }

	// RVA: 0x3A11F10 Offset: 0x3A11F10 VA: 0x3A11F10
	private void ShowLevelUpGoldFX(bool show) { }

	// RVA: 0x3A12150 Offset: 0x3A12150 VA: 0x3A12150 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3A0ECEC Offset: 0x3A0ECEC VA: 0x3A0ECEC
	public LLKBKJNHFAO GetCurrentWeapon() { }

	// RVA: 0x3A156D4 Offset: 0x3A156D4 VA: 0x3A156D4
	private void OnMsgReplacerRes(int value) { }

	// RVA: 0x3A0EE88 Offset: 0x3A0EE88 VA: 0x3A0EE88
	public void ResetUI() { }

	// RVA: 0x3A15D10 Offset: 0x3A15D10 VA: 0x3A15D10
	private void SetLevelEffect(LLKBKJNHFAO weapon) { }

	// RVA: 0x3A15F8C Offset: 0x3A15F8C VA: 0x3A15F8C
	private void OnWeaponSpecializationChanged() { }

	// RVA: 0x3A161A4 Offset: 0x3A161A4 VA: 0x3A161A4
	private void RefreshCombineSprite(Player player, LLKBKJNHFAO weapon) { }

	// RVA: 0x3A15738 Offset: 0x3A15738 VA: 0x3A15738
	private void SetTermIcon(LLKBKJNHFAO curWeapon) { }

	// RVA: 0x3A1655C Offset: 0x3A1655C VA: 0x3A1655C
	private void Update() { }

	// RVA: 0x3A12520 Offset: 0x3A12520 VA: 0x3A12520
	private void UpdateInterval() { }

	// RVA: 0x3A16FAC Offset: 0x3A16FAC VA: 0x3A16FAC
	private static bool IsEquipBloodBatActivityAttachment(LLKBKJNHFAO weapon) { }

	// RVA: 0x3A1642C Offset: 0x3A1642C VA: 0x3A1642C
	private static bool HasActivityMechanismIcon(LLKBKJNHFAO weapon) { }

	// RVA: 0x3A100B8 Offset: 0x3A100B8 VA: 0x3A100B8
	public UIButton GetTutorialBtn() { }

	// RVA: 0x3A10180 Offset: 0x3A10180 VA: 0x3A10180
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x3A0E574 Offset: 0x3A0E574 VA: 0x3A0E574
	public void ShowGoldLevelup() { }

	// RVA: 0x3A0E5F8 Offset: 0x3A0E5F8 VA: 0x3A0E5F8
	public void ShowLevelUp() { }

	// RVA: 0x3A0E67C Offset: 0x3A0E67C VA: 0x3A0E67C
	public void ShowLevelDown() { }

	// RVA: 0x3A172A8 Offset: 0x3A172A8 VA: 0x3A172A8
	private CommonParticleEffect InitLevelUpOrDownEffect(GameObject go) { }

	// RVA: 0x3A17494 Offset: 0x3A17494 VA: 0x3A17494
	private void LoadLevelUpEffectAsync() { }

	// RVA: 0x3A175EC Offset: 0x3A175EC VA: 0x3A175EC
	private void CancelLevelUpEffectAsync() { }

	// RVA: 0x3A176E0 Offset: 0x3A176E0 VA: 0x3A176E0
	private void OnLevelUpEffectLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x3A12208 Offset: 0x3A12208 VA: 0x3A12208
	private void ShowLevelUpOrDownEffect(bool isUp, bool show) { }

	// RVA: 0x3A16644 Offset: 0x3A16644 VA: 0x3A16644
	private void UpdateLevelUpOrDownEffectHiding() { }

	// RVA: 0x3A10894 Offset: 0x3A10894 VA: 0x3A10894
	private void SetDefaultIcon() { }

	// RVA: 0x3A1798C Offset: 0x3A1798C VA: 0x3A1798C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A183D8 Offset: 0x3A183D8 VA: 0x3A183D8
	private void OnCombineMachineChange(bool param) { }

	// RVA: 0x3A18628 Offset: 0x3A18628 VA: 0x3A18628
	private void CloseCombineSpriteEffect() { }

	// RVA: 0x3A1869C Offset: 0x3A1869C VA: 0x3A1869C
	private void OnCanCombineChanged(bool flag, bool flag1) { }

	// RVA: 0x3A189C4 Offset: 0x3A189C4 VA: 0x3A189C4
	private void OnCombineMachineEffective() { }

	// RVA: 0x3A18A48 Offset: 0x3A18A48 VA: 0x3A18A48
	private void OnSwitchWeaponClick() { }

	// RVA: 0x3A18C68 Offset: 0x3A18C68 VA: 0x3A18C68
	public void SwitchWeapon() { }

	// RVA: 0x3A0D6E8 Offset: 0x3A0D6E8 VA: 0x3A0D6E8
	public void RegisterWeaponSlotHighlight(bool register) { }

	// RVA: 0x3A18CC4 Offset: 0x3A18CC4 VA: 0x3A18CC4
	private BGFENGKFIAD GetHighlightTypeForSlot() { }

	// RVA: 0x3A18D48 Offset: 0x3A18D48 VA: 0x3A18D48
	private void OnPinMark() { }

	// RVA: 0x3A168C0 Offset: 0x3A168C0 VA: 0x3A168C0
	private void RefreshWeaponCustomLevel(int showLevel, ResourceID showResID) { }

	// RVA: 0x3A1820C Offset: 0x3A1820C VA: 0x3A1820C
	private void ClearCustomLevel() { }

	// RVA: 0x3A18DC8 Offset: 0x3A18DC8 VA: 0x3A18DC8
	private void OnEighthShowInfiniteItemRewardFlyEnd(uint type, bool show) { }

	// RVA: 0x3A170AC Offset: 0x3A170AC VA: 0x3A170AC
	private void RefreshEighthBg() { }

	// RVA: 0x3A11C4C Offset: 0x3A11C4C VA: 0x3A11C4C
	public void InitEighthBg(bool clearFlag = true) { }

	// RVA: 0x3A11CF0 Offset: 0x3A11CF0 VA: 0x3A11CF0
	private void RefreshShowEighthInfiniteEffect() { }

	// RVA: 0x3A18E60 Offset: 0x3A18E60 VA: 0x3A18E60
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3A18F68 Offset: 0x3A18F68 VA: 0x3A18F68
	private void OnWeaponReinforced(uint uniqueID) { }

	// RVA: 0x3A1909C Offset: 0x3A1909C VA: 0x3A1909C
	private void OnWeaponReinforcedEffect(uint uniqueID) { }

	// RVA: 0x3A167B0 Offset: 0x3A167B0 VA: 0x3A167B0
	private void TryStopAndHideReinforceAnimEffect() { }

	// RVA: 0x3A19218 Offset: 0x3A19218 VA: 0x3A19218
	private void OnLocalPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x3A19458 Offset: 0x3A19458 VA: 0x3A19458
	public void .ctor() { }

	// RVA: 0x3A1958C Offset: 0x3A1958C VA: 0x3A1958C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3A195EC Offset: 0x3A195EC VA: 0x3A195EC
	private string <UpdateInterval>b__60_0() { }

	[CompilerGenerated]
	// RVA: 0x3A196A8 Offset: 0x3A196A8 VA: 0x3A196A8
	private void <OnWeaponReinforcedEffect>b__103_0() { }

	// RVA: 0x3A19720 Offset: 0x3A19720 VA: 0x3A19720
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x3A19728 Offset: 0x3A19728 VA: 0x3A19728
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3A19730 Offset: 0x3A19730 VA: 0x3A19730
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A19738 Offset: 0x3A19738 VA: 0x3A19738
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3A19740 Offset: 0x3A19740 VA: 0x3A19740
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3A19748 Offset: 0x3A19748 VA: 0x3A19748
	public void <>iFixBaseProxy_OnUIDestory() { }
}
