// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEVOGunCustomizeController : UIBaseController // TypeDefIndex: 16626
{

	// Fields
	private UIEVOGunCustomizeView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_Model; // 0xB8
	private SkinOwnAndOpenInfo m_DisplayInfo; // 0xC0
	private SkinOwnAndOpenInfo m_OwnedInfo; // 0xC8
	private SkinOwnAndOpenInfo m_PreviousInfo; // 0xD0
	private WeaponSetData m_WeaponSet; // 0xD8
	private readonly List<UICollectionScoreItemController> m_PreviousScores; // 0xE0
	private readonly List<UICollectionScoreItemController> m_CurrentScores; // 0xE8
	private uint m_PowerSkinId; // 0xF0
	private uint m_SkillSkinId; // 0xF4
	private bool m_SpecialSound; // 0xF8
	private bool m_AttributeUnlocked; // 0xF9
	private bool m_AbilityUnlocked; // 0xFA
	private bool m_SoundUnlocked; // 0xFB
	private bool m_PreviousAttributeUnlocked; // 0xFC
	private bool m_PreviousAbilityUnlocked; // 0xFD
	private bool m_Interactable; // 0xFE
	private bool m_Refreshing; // 0xFF
	private uint m_GoPos; // 0x100
	private string m_SubGoPos; // 0x108
	private GameObject m_SoundSource; // 0x110
	private const string NotOwnedKey = "T_39_HQ_EVOGUN2_SPLACK";
	private const string SwitchLockedKey = "T_39_HQ_EVOGUN2_SWITCHLOCK";
	private const string UpgradeLockedKey = "T_39_HQ_EVOGUN2_UPLOCK";
	[CompilerGenerated]
	private Action<WeaponSkinStat> SelectionChanged; // 0x118

	// Properties
	public uint WeaponSetId { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1E622B4 Offset: 0x1E622B4 VA: 0x1E622B4
	public void add_SelectionChanged(Action<WeaponSkinStat> value) { }

	[CompilerGenerated]
	// RVA: 0x1E62368 Offset: 0x1E62368 VA: 0x1E62368
	public void remove_SelectionChanged(Action<WeaponSkinStat> value) { }

	// RVA: 0x1E6241C Offset: 0x1E6241C VA: 0x1E6241C
	public uint get_WeaponSetId() { }

	// RVA: 0x1E6249C Offset: 0x1E6249C VA: 0x1E6249C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E62548 Offset: 0x1E62548 VA: 0x1E62548 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E62A18 Offset: 0x1E62A18 VA: 0x1E62A18
	public void SetViewData(SkinOwnAndOpenInfo displayInfo, SkinOwnAndOpenInfo ownedInfo) { }

	// RVA: 0x1E630F0 Offset: 0x1E630F0 VA: 0x1E630F0
	private static bool HasFeature(SkinOwnAndOpenInfo info, WeaponSkinFeature feature) { }

	// RVA: 0x1E63350 Offset: 0x1E63350 VA: 0x1E63350
	private void RefreshHeadings() { }

	// RVA: 0x1E637AC Offset: 0x1E637AC VA: 0x1E637AC
	private void RefreshPreviousOptions() { }

	// RVA: 0x1E640E0 Offset: 0x1E640E0 VA: 0x1E640E0
	private void SetRowState(GameObject locked, GameObject unlocked, UILabel label, bool available, WeaponSkinFeature feature) { }

	// RVA: 0x1E648F8 Offset: 0x1E648F8 VA: 0x1E648F8
	private static string GetLevelLockText(uint level) { }

	// RVA: 0x1E64618 Offset: 0x1E64618 VA: 0x1E64618
	private uint GetRequiredLevel(uint setId, WeaponSkinFeature feature) { }

	// RVA: 0x1E631BC Offset: 0x1E631BC VA: 0x1E631BC
	private static void HideScores(List<UICollectionScoreItemController> items) { }

	// RVA: 0x1E63C3C Offset: 0x1E63C3C VA: 0x1E63C3C
	private void SetPropertyData(SkinOwnAndOpenInfo info, UIGrid grid, List<UICollectionScoreItemController> items) { }

	// RVA: 0x1E63FD8 Offset: 0x1E63FD8 VA: 0x1E63FD8
	private static string GetSkillDescription(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E64264 Offset: 0x1E64264 VA: 0x1E64264
	public void RefreshSelection(WeaponSkinStat stat) { }

	// RVA: 0x1E64C1C Offset: 0x1E64C1C VA: 0x1E64C1C
	private bool IsPreviousSelection(uint skinId) { }

	// RVA: 0x1E64A60 Offset: 0x1E64A60 VA: 0x1E64A60
	private void RenderSelection() { }

	// RVA: 0x1E64360 Offset: 0x1E64360 VA: 0x1E64360
	public void SetInteractable(bool enabled) { }

	// RVA: 0x1E64CCC Offset: 0x1E64CCC VA: 0x1E64CCC
	private void SelectAttribute(bool previous) { }

	// RVA: 0x1E64E50 Offset: 0x1E64E50 VA: 0x1E64E50
	private void SelectAbility(bool previous) { }

	// RVA: 0x1E64F4C Offset: 0x1E64F4C VA: 0x1E64F4C
	private void OnSoundChanged() { }

	// RVA: 0x1E65298 Offset: 0x1E65298 VA: 0x1E65298
	private WeaponSkinStat CreateSelectionSnapshot() { }

	// RVA: 0x1E64DC8 Offset: 0x1E64DC8 VA: 0x1E64DC8
	private void NotifySelectionChanged() { }

	// RVA: 0x1E6554C Offset: 0x1E6554C VA: 0x1E6554C
	private void OnObtainPrevious() { }

	// RVA: 0x1E6510C Offset: 0x1E6510C VA: 0x1E6510C
	private void PlaySound() { }

	// RVA: 0x1E62FD8 Offset: 0x1E62FD8 VA: 0x1E62FD8
	public void StopSound() { }

	// RVA: 0x1E65640 Offset: 0x1E65640 VA: 0x1E65640
	private void OnDisable() { }

	// RVA: 0x1E656A0 Offset: 0x1E656A0 VA: 0x1E656A0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E6571C Offset: 0x1E6571C VA: 0x1E6571C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E657F8 Offset: 0x1E657F8 VA: 0x1E657F8
	private void <OnUIInit>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x1E65800 Offset: 0x1E65800 VA: 0x1E65800
	private void <OnUIInit>b__30_1() { }

	[CompilerGenerated]
	// RVA: 0x1E65808 Offset: 0x1E65808 VA: 0x1E65808
	private void <OnUIInit>b__30_2() { }

	[CompilerGenerated]
	// RVA: 0x1E65810 Offset: 0x1E65810 VA: 0x1E65810
	private void <OnUIInit>b__30_3() { }

	// RVA: 0x1E65818 Offset: 0x1E65818 VA: 0x1E65818
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E65820 Offset: 0x1E65820 VA: 0x1E65820
	public void <>iFixBaseProxy_OnUIClose() { }
}
