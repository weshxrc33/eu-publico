// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEVOGunCustomizePopupWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16627
{

	// Fields
	private UIEVOGunCustomizePopupWindowView m_View; // 0xF0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xF8
	private UIModelCollection m_ModelCollection; // 0x100
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0x108
	private SkinOwnAndOpenInfo m_PrevSkinOwnAndOpenInfo; // 0x110
	private WeaponSkinStat m_WeaponSkinStat; // 0x118
	private WeaponSetData m_WeaponSetData; // 0x120
	private WeaponSkinStat m_ConfirmWeaponSkinStat; // 0x128
	private bool m_HasCofirmed; // 0x130
	private List<UICollectionScoreItemController> m_CollectionScoreItemList; // 0x138
	private List<UICollectionScoreItemController> m_PrevCollectionScoreItemList; // 0x140
	private uint m_CurrentWeaponPowerId; // 0x148
	private uint m_CurrentWeaponSkillId; // 0x14C
	private bool m_CanUseSpecialSound; // 0x150
	private uint m_GoPos; // 0x154
	private string m_SubGoPos; // 0x158
	private bool m_IsAttributeLock; // 0x160
	private bool m_IsAbilityLock; // 0x161
	private bool m_IsSoundLock; // 0x162
	private bool m_HasEVOType1Attribute; // 0x163
	private bool m_HasEVOType1Ability; // 0x164
	private bool m_HasInitSound; // 0x165
	private readonly string CUSTOMIZE_POPUP_WINDOW_TIPS; // 0x168
	private readonly string CUSTOMIZE_POPUP_WINDOW_NOT_OWNED_GUN; // 0x170
	private readonly string CUSTOMIZE_POPUP_WINDOW_LUCK_RIGHT; // 0x178
	private readonly string CUSTOMIZE_POPUP_WINDOW_UPGRADE_LOCK; // 0x180

	// Methods

	// RVA: 0x1E65828 Offset: 0x1E65828 VA: 0x1E65828
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E658D4 Offset: 0x1E658D4 VA: 0x1E658D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E65F28 Offset: 0x1E65F28 VA: 0x1E65F28 Slot: 56
	public override string Rule() { }

	// RVA: 0x1E65F88 Offset: 0x1E65F88 VA: 0x1E65F88 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E66010 Offset: 0x1E66010 VA: 0x1E66010 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E66074 Offset: 0x1E66074 VA: 0x1E66074
	public void SetViewData(SkinOwnAndOpenInfo skinOwnAndOpenInfo) { }

	// RVA: 0x1E65B18 Offset: 0x1E65B18 VA: 0x1E65B18
	private void InitEvent() { }

	// RVA: 0x1E65E60 Offset: 0x1E65E60 VA: 0x1E65E60
	private void InitUI() { }

	// RVA: 0x1E661D4 Offset: 0x1E661D4 VA: 0x1E661D4
	private void InitView() { }

	// RVA: 0x1E6757C Offset: 0x1E6757C VA: 0x1E6757C
	private void SetPropertyData(SkinOwnAndOpenInfo skinOwnAndOpenInfo, UIGrid grid, EvoWeaponType type) { }

	// RVA: 0x1E67F94 Offset: 0x1E67F94 VA: 0x1E67F94
	private void RefreshWeaponSkillDesc(SkinOwnAndOpenInfo skinOwnAndOpenInfo, UILabel label) { }

	// RVA: 0x1E67460 Offset: 0x1E67460 VA: 0x1E67460
	private string GetLevelLockText(long level) { }

	// RVA: 0x1E67CB0 Offset: 0x1E67CB0 VA: 0x1E67CB0
	private uint GetMinLevelForFeature(WeaponSkinData wpData, WeaponSkinFeature feature) { }

	// RVA: 0x1E680A8 Offset: 0x1E680A8 VA: 0x1E680A8
	private int GetMinLevelForAbility(WeaponSkinData wpData) { }

	// RVA: 0x1E66FFC Offset: 0x1E66FFC VA: 0x1E66FFC
	private void InitItemSelection() { }

	// RVA: 0x1E6850C Offset: 0x1E6850C VA: 0x1E6850C
	private void OnBtnConfirmClick() { }

	// RVA: 0x1E68580 Offset: 0x1E68580 VA: 0x1E68580
	private void ChangeWeaponSkinStat() { }

	// RVA: 0x1E682EC Offset: 0x1E682EC VA: 0x1E682EC
	private void SelectWeaponSkinAttribute(int type) { }

	// RVA: 0x1E683FC Offset: 0x1E683FC VA: 0x1E683FC
	private void SelectWeaponSkinAbility(int type) { }

	// RVA: 0x1E67AF8 Offset: 0x1E67AF8 VA: 0x1E67AF8
	private void GetPrevEVOGunGotoParam() { }

	// RVA: 0x1E687FC Offset: 0x1E687FC VA: 0x1E687FC
	private void OnBtnPrevEVOGunGoto() { }

	// RVA: 0x1E688B0 Offset: 0x1E688B0 VA: 0x1E688B0
	private void OnBtnSoundPlaying() { }

	// RVA: 0x1E689D4 Offset: 0x1E689D4 VA: 0x1E689D4
	private void OnToggleSoundChanged() { }

	// RVA: 0x1E67154 Offset: 0x1E67154 VA: 0x1E67154
	private uint GetRequiredLevelForRights(WeaponSkinFeature feature) { }

	// RVA: 0x1E68BA8 Offset: 0x1E68BA8 VA: 0x1E68BA8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E68C88 Offset: 0x1E68C88 VA: 0x1E68C88 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E68D14 Offset: 0x1E68D14 VA: 0x1E68D14
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E68E64 Offset: 0x1E68E64 VA: 0x1E68E64
	private void <InitEvent>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x1E68E6C Offset: 0x1E68E6C VA: 0x1E68E6C
	private void <InitEvent>b__32_1() { }

	[CompilerGenerated]
	// RVA: 0x1E68E74 Offset: 0x1E68E74 VA: 0x1E68E74
	private void <InitEvent>b__32_2() { }

	[CompilerGenerated]
	// RVA: 0x1E68E7C Offset: 0x1E68E7C VA: 0x1E68E7C
	private void <InitEvent>b__32_3() { }

	// RVA: 0x1E68E84 Offset: 0x1E68E84 VA: 0x1E68E84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E68E8C Offset: 0x1E68E8C VA: 0x1E68E8C
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x1E68ED8 Offset: 0x1E68ED8 VA: 0x1E68ED8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1E68EE0 Offset: 0x1E68EE0 VA: 0x1E68EE0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
