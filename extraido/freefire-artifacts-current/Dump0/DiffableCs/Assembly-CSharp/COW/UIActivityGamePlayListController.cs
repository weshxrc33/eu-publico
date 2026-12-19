// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlayListController : UIBaseController // TypeDefIndex: 15340
{

	// Fields
	protected UILabel m_TitleLabel; // 0xB0
	protected UIScrollView m_ScrollContainer; // 0xB8
	protected UIGrid m_Grid; // 0xC0
	protected UIActivityGamePlayWndController.TabGroup m_Group; // 0xC8
	protected IActivityGamePlayContext m_Context; // 0xD0
	protected List<UIActivityGamePlayListItemController> m_Items; // 0xD8
	protected Func<Transform, UIActivityGamePlayListItemController> m_ItemFactory; // 0xE0
	protected UIButton m_SubGopos1Btn; // 0xE8
	protected UIButton m_SubGopos2Btn; // 0xF0
	protected BigEventGameplayTipsSettingDesc m_CsGoposDesc; // 0xF8
	protected BigEventGameplayTipsSettingDesc m_BrGoposDesc; // 0x100

	// Methods

	// RVA: 0x1949D64 Offset: 0x1949D64 VA: 0x1949D64
	public static ResourceID GetResourceID() { }

	//  Slot: 56
	protected abstract void InitComponents();

	// RVA: 0x1949E08 Offset: 0x1949E08 VA: 0x1949E08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x194A03C Offset: 0x194A03C VA: 0x194A03C
	public void SetListItemFactory(Func<Transform, UIActivityGamePlayListItemController> factory) { }

	// RVA: 0x194A0A4 Offset: 0x194A0A4 VA: 0x194A0A4
	public void SetViewData(UIActivityGamePlayWndController.TabGroup group, IActivityGamePlayContext context) { }

	// RVA: 0x194A798 Offset: 0x194A798 VA: 0x194A798
	private void RefreshGoposButtons() { }

	// RVA: 0x194B07C Offset: 0x194B07C VA: 0x194B07C
	private void OnClickGopos1() { }

	// RVA: 0x194B19C Offset: 0x194B19C VA: 0x194B19C
	private void OnClickGopos2() { }

	// RVA: 0x194A518 Offset: 0x194A518 VA: 0x194A518
	private string GetSlogan(UIActivityGamePlayWndController.TabGroup group) { }

	// RVA: 0x194A60C Offset: 0x194A60C VA: 0x194A60C
	private void ClearItems() { }

	// RVA: 0x194B2BC Offset: 0x194B2BC VA: 0x194B2BC
	protected void .ctor() { }

	// RVA: 0x194B374 Offset: 0x194B374 VA: 0x194B374
	public void <>iFixBaseProxy_OnUIInit() { }
}
