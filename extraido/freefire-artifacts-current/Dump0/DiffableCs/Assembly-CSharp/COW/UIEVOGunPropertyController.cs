// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEVOGunPropertyController : UIBaseController // TypeDefIndex: 16670
{

	// Fields
	private UIEVOGunPropertyView m_View; // 0xB0
	private List<UICollectionScoreItemController> m_CollectionScoreItemList; // 0xB8
	private EVOGunPropertyType m_EVOGunPropertyType; // 0xC0
	private uint m_PropertySkinID; // 0xC4
	private uint m_SkillSkinID; // 0xC8
	private uint m_CurSkinID; // 0xCC
	private EvoWeaponType m_CurSkinWeaponType; // 0xD0
	private List<WeaponScoreName> m_WpScoreNotZeroNameList; // 0xD8
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xE0

	// Methods

	// RVA: 0x1EA80B0 Offset: 0x1EA80B0 VA: 0x1EA80B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EA815C Offset: 0x1EA815C VA: 0x1EA815C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EA85CC Offset: 0x1EA85CC VA: 0x1EA85CC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EA8364 Offset: 0x1EA8364 VA: 0x1EA8364
	private void SetupDefaultState() { }

	// RVA: 0x1EA84C8 Offset: 0x1EA84C8 VA: 0x1EA84C8
	private void RegisterDelegate() { }

	// RVA: 0x1EA8630 Offset: 0x1EA8630 VA: 0x1EA8630
	private void SetPropertyData() { }

	// RVA: 0x1EA8C10 Offset: 0x1EA8C10 VA: 0x1EA8C10
	private void SetWpSkillData() { }

	// RVA: 0x1EA8E18 Offset: 0x1EA8E18 VA: 0x1EA8E18
	private void OnChangeFeatureClick() { }

	// RVA: 0x1EA8F44 Offset: 0x1EA8F44 VA: 0x1EA8F44
	public void SetViewData(SkinOwnAndOpenInfo curSkinAndOwnInfo, uint propertySkinID = 0, uint skillSkinID = 0, List<WeaponScoreName> wpScoreNotZeroNameList, bool isClick = false) { }

	// RVA: 0x1EA92F0 Offset: 0x1EA92F0 VA: 0x1EA92F0
	private void RefreshChangedIconSorite(uint prevWeaponSetID) { }

	// RVA: 0x1EA9498 Offset: 0x1EA9498 VA: 0x1EA9498
	public void .ctor() { }

	// RVA: 0x1EA9550 Offset: 0x1EA9550 VA: 0x1EA9550
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EA9558 Offset: 0x1EA9558 VA: 0x1EA9558
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
