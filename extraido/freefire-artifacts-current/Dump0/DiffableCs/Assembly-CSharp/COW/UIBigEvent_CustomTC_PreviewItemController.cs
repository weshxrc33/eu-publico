// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_PreviewItemController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14905
{

	// Fields
	private UIBigEvent_CustomTC_PreviewItemView m_View; // 0xC8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xD0
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0xD8
	private List<UIStandardItemMiniController> m_RewardItemCtrlList; // 0xE0
	private CustomTCPieceInfo m_PieceInfo; // 0xE8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xF0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x179DB04 Offset: 0x179DB04 VA: 0x179DB04
	public static ResourceID GetResourceID() { }

	// RVA: 0x179DBA8 Offset: 0x179DBA8 VA: 0x179DBA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x179DDD4 Offset: 0x179DDD4 VA: 0x179DDD4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x179E414 Offset: 0x179E414 VA: 0x179E414 Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x179E46C Offset: 0x179E46C VA: 0x179E46C Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x179E474 Offset: 0x179E474 VA: 0x179E474
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x179E47C Offset: 0x179E47C VA: 0x179E47C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x179E5A0 Offset: 0x179E5A0 VA: 0x179E5A0 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x179E6D0 Offset: 0x179E6D0 VA: 0x179E6D0
	public void .ctor() { }

	// RVA: 0x179E6D8 Offset: 0x179E6D8 VA: 0x179E6D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x179E6E0 Offset: 0x179E6E0 VA: 0x179E6E0
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
