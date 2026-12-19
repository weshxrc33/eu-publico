// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMilestone_ShareTitleItemController : UIBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 15003
{

	// Fields
	private UIMilestone_ShareTitleItemView m_View; // 0xB0
	private UIModelBigEvent_Milestone m_ModelMilestone; // 0xB8
	private UIMilestone_SharePopupWndController m_ParentController; // 0xC0
	private Vector2 minBound; // 0xC8
	private Vector2 maxBound; // 0xD0
	private Vector2 bound; // 0xD8
	private float ratio; // 0xE0
	private Vector3 localPosition; // 0xE4
	[CompilerGenerated]
	private bool <isReady>k__BackingField; // 0xF0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xF4

	// Properties
	public bool isReady { get; set; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x180C584 Offset: 0x180C584 VA: 0x180C584
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x180C630 Offset: 0x180C630 VA: 0x180C630
	public bool get_isReady() { }

	[CompilerGenerated]
	// RVA: 0x180C638 Offset: 0x180C638 VA: 0x180C638
	private void set_isReady(bool value) { }

	// RVA: 0x180C640 Offset: 0x180C640 VA: 0x180C640 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x180CC38 Offset: 0x180CC38 VA: 0x180CC38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x180CCB4 Offset: 0x180CCB4 VA: 0x180CCB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x180CD48 Offset: 0x180CD48 VA: 0x180CD48 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x180CB80 Offset: 0x180CB80 VA: 0x180CB80
	private Vector3 LimitBound(Vector3 position) { }

	// RVA: 0x180D250 Offset: 0x180D250 VA: 0x180D250
	private void OnDragEvent(GameObject gameObject, Vector2 delta) { }

	// RVA: 0x180D394 Offset: 0x180D394 VA: 0x180D394
	private void OnEndDragEvent(GameObject gameObject) { }

	// RVA: 0x180BA1C Offset: 0x180BA1C VA: 0x180BA1C
	public void SetTitleCdn(uint cdn_id) { }

	// RVA: 0x180D514 Offset: 0x180D514 VA: 0x180D514
	public void OnNetworkTextureDown() { }

	// RVA: 0x180BD3C Offset: 0x180BD3C VA: 0x180BD3C
	public void OnScreenShotCallback(bool result) { }

	// RVA: 0x180D570 Offset: 0x180D570 VA: 0x180D570 Slot: 57
	public EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x180D5C8 Offset: 0x180D5C8 VA: 0x180D5C8 Slot: 56
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x180D5D0 Offset: 0x180D5D0 VA: 0x180D5D0
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x180CF3C Offset: 0x180CF3C VA: 0x180CF3C Slot: 58
	public void OnTemplateUIInit() { }

	// RVA: 0x180D5D8 Offset: 0x180D5D8 VA: 0x180D5D8
	public void .ctor() { }

	// RVA: 0x180D670 Offset: 0x180D670 VA: 0x180D670
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x180D678 Offset: 0x180D678 VA: 0x180D678
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x180D680 Offset: 0x180D680 VA: 0x180D680
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x180D688 Offset: 0x180D688 VA: 0x180D688
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
