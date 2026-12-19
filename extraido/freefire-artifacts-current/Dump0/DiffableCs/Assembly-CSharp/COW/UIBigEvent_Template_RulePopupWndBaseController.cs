// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_Template_RulePopupWndBaseController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14817
{

	// Fields
	protected UIButton BtnClose; // 0xF0
	protected UILabel LabelTitle; // 0xF8
	protected UINetworkTexture TextureBg; // 0x100
	protected UISprite SpriteBtnClose; // 0x108
	protected UILabel LabelDesc; // 0x110
	protected UINetworkTexture TextureBtnClose; // 0x118
	protected UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x120
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x128

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17445C4 Offset: 0x17445C4 VA: 0x17445C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1750254 Offset: 0x1750254 VA: 0x1750254 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1750358 Offset: 0x1750358 VA: 0x1750358
	public void RefreshView(uint useType, EBigEventTemplateRulePopupWndType rulePopupWndType) { }

	// RVA: 0x1750754 Offset: 0x1750754 VA: 0x1750754
	private void OnClickBtnClose() { }

	// RVA: 0x17507B0 Offset: 0x17507B0 VA: 0x17507B0 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1750804 Offset: 0x1750804 VA: 0x1750804 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x175080C Offset: 0x175080C VA: 0x175080C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1750814 Offset: 0x1750814 VA: 0x1750814 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x174481C Offset: 0x174481C VA: 0x174481C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1750890 Offset: 0x1750890 VA: 0x1750890
	private void <RefreshView>b__9_0() { }

	// RVA: 0x1750928 Offset: 0x1750928 VA: 0x1750928
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1750930 Offset: 0x1750930 VA: 0x1750930
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
