// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_WishBigCardController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14879
{

	// Fields
	private UIBigEvent_CustomCard_WishBigCardView m_View; // 0xC8
	private UIModelBigEvent_CustomCard.CardWishData m_Data; // 0xD0
	private CustomCard_CardData m_CardData; // 0xD8
	private uint m_OldCardId; // 0xE0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xE8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xF0
	private GameObject m_EffectGo; // 0xF8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x100

	// Properties
	public float Width { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x177D034 Offset: 0x177D034 VA: 0x177D034
	public static ResourceID GetResourceID() { }

	// RVA: 0x177D0E0 Offset: 0x177D0E0 VA: 0x177D0E0
	public Transform GetProfileInfoTrans() { }

	// RVA: 0x177D140 Offset: 0x177D140 VA: 0x177D140
	public float get_Width() { }

	// RVA: 0x177D298 Offset: 0x177D298 VA: 0x177D298 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x177D5B8 Offset: 0x177D5B8 VA: 0x177D5B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x177D6C4 Offset: 0x177D6C4 VA: 0x177D6C4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x177D934 Offset: 0x177D934 VA: 0x177D934
	private void OnClickReceiveBtn() { }

	// RVA: 0x177D9D8 Offset: 0x177D9D8 VA: 0x177D9D8
	private void OnClickCardBtn() { }

	// RVA: 0x177DAA0 Offset: 0x177DAA0 VA: 0x177DAA0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x177DDE4 Offset: 0x177DDE4 VA: 0x177DDE4
	private void PlayAddWishEffect() { }

	// RVA: 0x177DFC4 Offset: 0x177DFC4 VA: 0x177DFC4 Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x177E01C Offset: 0x177E01C VA: 0x177E01C Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x177E024 Offset: 0x177E024 VA: 0x177E024
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x177D7E8 Offset: 0x177D7E8 VA: 0x177D7E8 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x177E02C Offset: 0x177E02C VA: 0x177E02C
	public void .ctor() { }

	// RVA: 0x177E034 Offset: 0x177E034 VA: 0x177E034
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x177E03C Offset: 0x177E03C VA: 0x177E03C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x177E044 Offset: 0x177E044 VA: 0x177E044
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
