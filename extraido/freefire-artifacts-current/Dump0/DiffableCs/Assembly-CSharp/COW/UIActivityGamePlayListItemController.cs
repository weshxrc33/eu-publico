// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlayListItemController : UIBaseController // TypeDefIndex: 15341
{

	// Fields
	protected UILabel m_DescLabel; // 0xB0
	protected UILabel m_TitleLabel; // 0xB8
	protected UISprite m_ListIconSprite; // 0xC0
	protected UINetworkTexture m_PreViewCdnTexture; // 0xC8
	protected UIButton m_TutorialBtn; // 0xD0
	protected GameObject m_Tag1Container; // 0xD8
	protected UISprite m_Tag1BgSprite; // 0xE0
	protected UILabel m_Tag1DescLabel; // 0xE8
	protected GameObject m_Tag2Container; // 0xF0
	protected UISprite m_Tag2BgSprite; // 0xF8
	protected UILabel m_Tag2DescLabel; // 0x100
	protected GameObject m_Tag3Container; // 0x108
	protected UISprite m_Tag3BgSprite; // 0x110
	protected UILabel m_Tag3DescLabel; // 0x118
	protected GameObject m_Tag4Container; // 0x120
	protected UISprite m_Tag4BgSprite; // 0x128
	protected UILabel m_Tag4DescLabel; // 0x130
	protected BigEventGameplayTipsSettingDesc m_Desc; // 0x138
	protected IActivityGamePlayContext m_Context; // 0x140
	protected UIButton m_ClickBtn; // 0x148

	// Methods

	// RVA: 0x194B37C Offset: 0x194B37C VA: 0x194B37C
	public static ResourceID GetResourceID() { }

	//  Slot: 56
	protected abstract void InitComponents();

	//  Slot: 57
	protected abstract bool EnableIconClick();

	// RVA: 0x194B420 Offset: 0x194B420 VA: 0x194B420 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x194AA4C Offset: 0x194AA4C VA: 0x194AA4C
	public void SetViewData(BigEventGameplayTipsSettingDesc desc, IActivityGamePlayContext context) { }

	// RVA: 0x194B6B4 Offset: 0x194B6B4 VA: 0x194B6B4
	private void SetTag(GameObject container, UISprite bgSprite, UILabel label, string key, string bgColor) { }

	// RVA: 0x194B918 Offset: 0x194B918 VA: 0x194B918
	private bool TryParseTagBgColor(string bgColor, out Color color) { }

	// RVA: 0x194BC34 Offset: 0x194BC34 VA: 0x194BC34
	private void OnClickTutorial() { }

	// RVA: 0x194BD44 Offset: 0x194BD44 VA: 0x194BD44
	private void OnClickItem() { }

	// RVA: 0x194BEC4 Offset: 0x194BEC4 VA: 0x194BEC4
	protected void .ctor() { }

	// RVA: 0x194BF4C Offset: 0x194BF4C VA: 0x194BF4C
	public void <>iFixBaseProxy_OnUIInit() { }
}
