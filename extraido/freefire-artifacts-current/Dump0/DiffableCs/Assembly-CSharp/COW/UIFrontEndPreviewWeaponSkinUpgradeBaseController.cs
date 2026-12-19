// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewWeaponSkinUpgradeBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewWeaponSkinUpgradeBaseView> // TypeDefIndex: 24313
{

	// Fields
	private List<UIToggleButton> m_WeaponUpgradeBtn; // 0xD8
	private const string PRIVILEGE_KEY = "WeaponSkinUpgradeNewPrivilege";
	private bool m_IsHasNewPrivilege; // 0xE0
	private uint m_CachedItemID; // 0xE4

	// Methods

	// RVA: 0x433DAD4 Offset: 0x433DAD4 VA: 0x433DAD4 Slot: 57
	protected override void InitView() { }

	// RVA: 0x433DC18 Offset: 0x433DC18 VA: 0x433DC18
	private void InitWeaponSkinUpgradeBtnList() { }

	// RVA: 0x433E030 Offset: 0x433E030 VA: 0x433E030
	private void OnGotoWeaponSkinUpgraderClick() { }

	// RVA: 0x433E2D0 Offset: 0x433E2D0 VA: 0x433E2D0
	public void OnSetWeaponSkinUpgradeLevel(bool isMaxLv) { }

	// RVA: 0x433E358 Offset: 0x433E358 VA: 0x433E358
	public void OnRefreshWeaponPropertyScore(int maxLevel) { }

	// RVA: 0x433E470 Offset: 0x433E470 VA: 0x433E470
	public void RefreshTipsContainer() { }

	[UnityMessage]
	// RVA: 0x433E780 Offset: 0x433E780 VA: 0x433E780
	public void RefreshWeaponSkinUpgradeItemByLv(ECollectionLevel collectionLevel) { }

	// RVA: 0x433EADC Offset: 0x433EADC VA: 0x433EADC
	protected void .ctor() { }

	// RVA: 0x433EB34 Offset: 0x433EB34 VA: 0x433EB34
	public void <>iFixBaseProxy_InitView() { }
}
