// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCardGive_BtnItemController : UIBaseController, IBigEventTemplateIdentifier, IUIModelDataChangeObserver // TypeDefIndex: 14849
{

	// Fields
	private UIBigEvent_CustomCardGive_BtnItemView m_View; // 0xB0
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xB8
	private UIModelBigEvent_CustomCard m_ModelCustomCard; // 0xC0
	private ResourceID m_EffectVFXResID; // 0xC8
	private GameObject m_EffectVFXGO; // 0xD0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xD8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x176A64C Offset: 0x176A64C VA: 0x176A64C
	public static ResourceID GetResourceID() { }

	// RVA: 0x176A6F8 Offset: 0x176A6F8 VA: 0x176A6F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x176A9F8 Offset: 0x176A9F8 VA: 0x176A9F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x176AB44 Offset: 0x176AB44 VA: 0x176AB44 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x176AE40 Offset: 0x176AE40 VA: 0x176AE40
	private void InitBtn() { }

	// RVA: 0x176B274 Offset: 0x176B274 VA: 0x176B274
	private void OnClickEntranceBtn() { }

	// RVA: 0x176B4E0 Offset: 0x176B4E0 VA: 0x176B4E0
	private void OnRedPointCallback() { }

	// RVA: 0x176B560 Offset: 0x176B560 VA: 0x176B560
	public bool GetGuide(out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x176B6E4 Offset: 0x176B6E4 VA: 0x176B6E4
	private void CalculateBubble() { }

	// RVA: 0x176BA1C Offset: 0x176BA1C VA: 0x176BA1C Slot: 61
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x176BA74 Offset: 0x176BA74 VA: 0x176BA74 Slot: 56
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x176BA7C Offset: 0x176BA7C VA: 0x176BA7C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x176AC88 Offset: 0x176AC88 VA: 0x176AC88 Slot: 58
	public void OnTemplateUIInit() { }

	// RVA: 0x176BA84 Offset: 0x176BA84 VA: 0x176BA84 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x176BB3C Offset: 0x176BB3C VA: 0x176BB3C Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x176BBC0 Offset: 0x176BBC0 VA: 0x176BBC0
	public void .ctor() { }

	// RVA: 0x176BC9C Offset: 0x176BC9C VA: 0x176BC9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x176BCA4 Offset: 0x176BCA4 VA: 0x176BCA4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x176BCAC Offset: 0x176BCAC VA: 0x176BCAC
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
