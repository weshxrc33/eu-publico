// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_WishSmallCardController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14880
{

	// Fields
	private UIBigEvent_CustomCard_WishSmallCardView m_View; // 0xC8
	private CustomCard_CardData m_CardData; // 0xD0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xD8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xE0
	private UICommonGuideController m_GuideController; // 0xE8
	private bool m_IsGuiding; // 0xF0
	private string m_strWishKey; // 0xF8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x100

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x177E04C Offset: 0x177E04C VA: 0x177E04C
	public static ResourceID GetResourceID() { }

	// RVA: 0x177E0F8 Offset: 0x177E0F8 VA: 0x177E0F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x177E3DC Offset: 0x177E3DC VA: 0x177E3DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x177E438 Offset: 0x177E438 VA: 0x177E438 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x177E730 Offset: 0x177E730 VA: 0x177E730 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x177E84C Offset: 0x177E84C VA: 0x177E84C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x177ED3C Offset: 0x177ED3C VA: 0x177ED3C
	public bool SetWishGuide(int depth) { }

	// RVA: 0x177EFFC Offset: 0x177EFFC VA: 0x177EFFC
	private void OnGuideFinishCallback() { }

	// RVA: 0x177F0B8 Offset: 0x177F0B8 VA: 0x177F0B8 Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x177F110 Offset: 0x177F110 VA: 0x177F110 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x177F118 Offset: 0x177F118 VA: 0x177F118
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x177E55C Offset: 0x177E55C VA: 0x177E55C Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x177F120 Offset: 0x177F120 VA: 0x177F120
	public void .ctor() { }

	// RVA: 0x177F128 Offset: 0x177F128 VA: 0x177F128
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x177F130 Offset: 0x177F130 VA: 0x177F130
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x177F138 Offset: 0x177F138 VA: 0x177F138
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x177F140 Offset: 0x177F140 VA: 0x177F140
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
