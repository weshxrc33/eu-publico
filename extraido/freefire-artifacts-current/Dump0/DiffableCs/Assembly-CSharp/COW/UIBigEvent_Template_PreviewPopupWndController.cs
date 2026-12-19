// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIBigEvent_Template_PreviewPopupWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14815
{

	// Fields
	protected List<UIStandardItemMiniController> m_rewardCtrlList; // 0xF0
	protected UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xF8
	protected UILabel RewardGetRequestLabel; // 0x100
	protected UIGrid RewardGridContainer; // 0x108
	protected UINetworkTexture CdnBg; // 0x110
	protected UIButton CloseBtn; // 0x118
	protected UISprite CloseBtnSpriteIcon; // 0x120
	protected UILabel TitleLabel; // 0x128
	protected UINetworkTexture CloseBtnTextureIcon; // 0x130
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x138

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x174DCCC Offset: 0x174DCCC VA: 0x174DCCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x174DE68 Offset: 0x174DE68 VA: 0x174DE68 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x174E040 Offset: 0x174E040 VA: 0x174E040
	private void OnCloseBtnClick() { }

	// RVA: 0x174E09C Offset: 0x174E09C VA: 0x174E09C
	private void InitCDN() { }

	// RVA: 0x174E278 Offset: 0x174E278 VA: 0x174E278
	public void SetData(List<BaseItemInfo> show_rewardList, string strTitle, Color titleColor, string strContent, Color contentColor, bool isReceived) { }

	// RVA: 0x174E720 Offset: 0x174E720 VA: 0x174E720 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x174E778 Offset: 0x174E778 VA: 0x174E778 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x174E780 Offset: 0x174E780 VA: 0x174E780
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x174DF80 Offset: 0x174DF80 VA: 0x174DF80 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x174E788 Offset: 0x174E788 VA: 0x174E788
	protected void .ctor() { }

	// RVA: 0x174E790 Offset: 0x174E790 VA: 0x174E790
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x174E798 Offset: 0x174E798 VA: 0x174E798
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
