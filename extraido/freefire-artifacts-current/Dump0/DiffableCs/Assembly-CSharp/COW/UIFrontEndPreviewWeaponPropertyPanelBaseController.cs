// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewWeaponPropertyPanelBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewWeaponPropertyPanelBaseView> // TypeDefIndex: 24310
{

	// Fields
	protected List<UIFrontEndPreviewWeaponPropertyItemController> m_pvpPropertyItems; // 0xD8
	protected List<UIFrontEndPreviewWeaponPVePropertyItemController> m_pvePropertyItems; // 0xE0
	protected List<WeaponScoreName> m_DetailInfoList; // 0xE8
	private Coroutine m_changeCoroutine; // 0xF0
	private uint m_SkillItemID; // 0xF8
	protected bool m_hasPvp; // 0xFC
	protected bool m_hasPve; // 0xFD
	protected WeaponPropertyPanelMaxFrom m_WeaponPropertyPanelMaxFrom; // 0x100
	protected uint m_WeaponID; // 0x104
	protected uint m_ItemID; // 0x108
	protected uint m_UniqueID; // 0x10C
	protected uint m_PropertyID; // 0x110
	private const int WEAPONBG_WIDTH = 156;
	private const int WEPONBG_WIDTH_SMALL = 116;
	private const int WEPONBG_WIDTH_MINI = 40;

	// Properties
	protected uint SkillItemID { get; set; }

	// Methods

	// RVA: 0x4339B20 Offset: 0x4339B20 VA: 0x4339B20
	protected uint get_SkillItemID() { }

	// RVA: 0x4339B8C Offset: 0x4339B8C VA: 0x4339B8C
	protected void set_SkillItemID(uint value) { }

	// RVA: 0x4339BEC Offset: 0x4339BEC VA: 0x4339BEC Slot: 57
	protected override void InitView() { }

	// RVA: 0x4339E38 Offset: 0x4339E38 VA: 0x4339E38 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x4339F54 Offset: 0x4339F54 VA: 0x4339F54
	private void OnDragChange(bool obj) { }

	// RVA: 0x433A038 Offset: 0x433A038 VA: 0x433A038
	private void StopChangeCoroutine() { }

	// RVA: 0x433A0C4 Offset: 0x433A0C4 VA: 0x433A0C4
	private void OnCenterChange(GameObject centeredobject) { }

	// RVA: 0x433A408 Offset: 0x433A408 VA: 0x433A408 Slot: 62
	protected virtual void InitPvpItems() { }

	// RVA: 0x433A7C8 Offset: 0x433A7C8 VA: 0x433A7C8
	private void OnWeaponSkillClick() { }

	// RVA: 0x433AA1C Offset: 0x433AA1C VA: 0x433AA1C
	public void OnCloseUIExceptMagn() { }

	// RVA: 0x433AA9C Offset: 0x433AA9C VA: 0x433AA9C
	public void OnCloseAllUI() { }

	// RVA: 0x433AB14 Offset: 0x433AB14 VA: 0x433AB14
	public void OnSetOrigin() { }

	// RVA: 0x433AB8C Offset: 0x433AB8C VA: 0x433AB8C
	public void OnDisVisbleIconTableInfo() { }

	// RVA: 0x433AC04 Offset: 0x433AC04 VA: 0x433AC04
	public void DisplayWeaponPropertyScore(bool show) { }

	// RVA: 0x433AC8C Offset: 0x433AC8C VA: 0x433AC8C Slot: 63
	public virtual void OnRefreshWeaponPropertyScore(uint itemID, uint weaponID, WeaponPropertyPanelMaxFrom from = 0, uint uniqueId = 0, uint propertyId = 0) { }

	// RVA: 0x433AFF4 Offset: 0x433AFF4 VA: 0x433AFF4
	protected void RefreshWeaponIcon() { }

	// RVA: 0x433B490 Offset: 0x433B490 VA: 0x433B490
	protected void RefreshPveWeaponIcon() { }

	// RVA: 0x433B904 Offset: 0x433B904 VA: 0x433B904
	protected void RefreshNormalBtn() { }

	// RVA: 0x433BB2C Offset: 0x433BB2C VA: 0x433BB2C
	protected void RefreshPveNormalBtn() { }

	// RVA: 0x433BCB8 Offset: 0x433BCB8 VA: 0x433BCB8 Slot: 64
	protected virtual bool OnRefreshPVP(uint itemID, uint weaponID) { }

	// RVA: 0x433C6EC Offset: 0x433C6EC VA: 0x433C6EC
	public static int CompareWeaponScores(SortableWeaponScoreName a, SortableWeaponScoreName b) { }

	// RVA: 0x433C75C Offset: 0x433C75C VA: 0x433C75C
	public void SetSkillItemID(uint skillItemID) { }

	// RVA: 0x433C7DC Offset: 0x433C7DC VA: 0x433C7DC Slot: 65
	protected virtual void InitPveItems() { }

	// RVA: 0x433CBA8 Offset: 0x433CBA8 VA: 0x433CBA8 Slot: 66
	protected virtual bool OnRefreshPVE(uint itemID) { }

	// RVA: 0x433D31C Offset: 0x433D31C VA: 0x433D31C
	private void OnPveDetailBtnClicked() { }

	// RVA: 0x433D634 Offset: 0x433D634 VA: 0x433D634 Slot: 67
	protected virtual void RefreshCustomizeStyle() { }

	// RVA: 0x433D688 Offset: 0x433D688 VA: 0x433D688
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x433D7D8 Offset: 0x433D7D8 VA: 0x433D7D8
	private bool <RefreshWeaponIcon>b__31_0(WeaponSkinBaseInfo x) { }

	[CompilerGenerated]
	// RVA: 0x433D7FC Offset: 0x433D7FC VA: 0x433D7FC
	private bool <RefreshPveWeaponIcon>b__32_0(WeaponSkinBaseInfo x) { }

	// RVA: 0x433D820 Offset: 0x433D820 VA: 0x433D820
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x433D824 Offset: 0x433D824 VA: 0x433D824
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
