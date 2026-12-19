// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlayContentController : UIActivityGamePlaySubRuleController // TypeDefIndex: 15338
{

	// Fields
	protected GameObject m_TitleGo; // 0xC8
	protected UILabel m_TitleLabel; // 0xD0
	protected UILabel m_DescLabel; // 0xD8
	protected UIScrollView m_DescScrollView; // 0xE0
	protected UINetworkTexture m_CdnTexture; // 0xE8
	protected UIButton m_TutorialBtn; // 0xF0
	protected UIButton m_CsGoposBtn; // 0xF8
	protected UIButton m_BrGoposBtn; // 0x100
	protected UIGrid m_GoposGrid; // 0x108
	protected BigEventGameplayTipsSettingDesc m_Desc; // 0x110
	protected UIActivityGamePlayWndController.TabGroup m_Group; // 0x118
	protected IActivityGamePlayContext m_Context; // 0x120

	// Methods

	// RVA: 0x1948034 Offset: 0x1948034 VA: 0x1948034
	public static ResourceID GetResourceID() { }

	//  Slot: 56
	protected abstract void InitComponents();

	// RVA: 0x19480D8 Offset: 0x19480D8 VA: 0x19480D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19483B8 Offset: 0x19483B8 VA: 0x19483B8
	public void SetViewData(BigEventGameplayTipsSettingDesc desc, UIActivityGamePlayWndController.TabGroup group, IActivityGamePlayContext context) { }

	// RVA: 0x1948AB0 Offset: 0x1948AB0 VA: 0x1948AB0
	private void ResetDescScroll() { }

	// RVA: 0x1948B90 Offset: 0x1948B90 VA: 0x1948B90
	private void RefreshGoposButtons() { }

	// RVA: 0x1949008 Offset: 0x1949008 VA: 0x1949008
	private void OnClickTutorial() { }

	// RVA: 0x1949118 Offset: 0x1949118 VA: 0x1949118
	private void OnClickGopos() { }

	// RVA: 0x1949238 Offset: 0x1949238 VA: 0x1949238
	protected void .ctor() { }

	// RVA: 0x1949348 Offset: 0x1949348 VA: 0x1949348
	public void <>iFixBaseProxy_OnUIInit() { }
}
