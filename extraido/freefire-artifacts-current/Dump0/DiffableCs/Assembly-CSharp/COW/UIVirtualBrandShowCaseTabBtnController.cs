// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandShowCaseTabBtnController : UIBaseController // TypeDefIndex: 24006
{

	// Fields
	private UIVirtualBrandShowCaseTabBtnView m_View; // 0xB0
	private const string TAB_ICON_SET = "FF_UI_VirtualBrand_TabIcon_Type01";
	private const string TAB_ICON_SINGLE_CLOTH = "FF_UI_VirtualBrand_TabIcon_Type02";
	private const string TAB_ICON_COLLECTION = "FF_UI_VirtualBrand_TabIcon_Type03";
	private const string TAB_ICON_WIDE = "FF_UI_VirtualBrand_TabIcon_Type04";
	private const uint MAX_COUNT = 99;
	private UIModelVirtualBrand m_Model; // 0xB8
	private uint m_BrandID; // 0xC0
	private BrandShowCaseTabType m_TabType; // 0xC4
	private bool m_IsSelected; // 0xC8
	private Action<BrandShowCaseTabType> m_ClickCallback; // 0xD0

	// Properties
	public BrandShowCaseTabType TabType { get; set; }

	// Methods

	// RVA: 0x4229E04 Offset: 0x4229E04 VA: 0x4229E04
	public static ResourceID GetResourceID() { }

	// RVA: 0x4226650 Offset: 0x4226650 VA: 0x4226650
	public void set_TabType(BrandShowCaseTabType value) { }

	// RVA: 0x4226728 Offset: 0x4226728 VA: 0x4226728
	public BrandShowCaseTabType get_TabType() { }

	// RVA: 0x4229EB0 Offset: 0x4229EB0 VA: 0x4229EB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4226788 Offset: 0x4226788 VA: 0x4226788
	public void SetViewData(uint brandID, BrandShowCaseTabType tabType) { }

	// RVA: 0x422A148 Offset: 0x422A148 VA: 0x422A148
	private void SetSprites() { }

	// RVA: 0x422A3A4 Offset: 0x422A3A4 VA: 0x422A3A4
	private void SetSelected(bool isSelected) { }

	// RVA: 0x422A288 Offset: 0x422A288 VA: 0x422A288
	private void SetCount() { }

	// RVA: 0x422681C Offset: 0x422681C VA: 0x422681C
	public void SetLine(bool value) { }

	// RVA: 0x42266B8 Offset: 0x42266B8 VA: 0x42266B8
	public void SetClickCallback(Action<BrandShowCaseTabType> func) { }

	// RVA: 0x42268D8 Offset: 0x42268D8 VA: 0x42268D8
	public void ExternClick() { }

	// RVA: 0x4226AF4 Offset: 0x4226AF4 VA: 0x4226AF4
	public void ExternExit() { }

	// RVA: 0x422A470 Offset: 0x422A470 VA: 0x422A470
	private void OnTabBtnClick() { }

	// RVA: 0x422A504 Offset: 0x422A504 VA: 0x422A504
	public void .ctor() { }

	// RVA: 0x422A58C Offset: 0x422A58C VA: 0x422A58C
	public void <>iFixBaseProxy_OnUIInit() { }
}
