// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMilestone_MissionPopupSpecItemController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14994
{

	// Fields
	private UIMilestone_MissionPopupSpecItemView m_View; // 0xC8
	private UIModelBigEvent_Milestone m_UIModelMilestone; // 0xD0
	private MilestoneMissionData m_MissionData; // 0xD8
	private List<UIMilestone_MissionPopupSpecSubItemController> subItems; // 0xE0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1804678 Offset: 0x1804678 VA: 0x1804678
	public static ResourceID GetResourceID() { }

	// RVA: 0x1804724 Offset: 0x1804724 VA: 0x1804724 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18048F0 Offset: 0x18048F0 VA: 0x18048F0 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1804B04 Offset: 0x1804B04 VA: 0x1804B04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1804B60 Offset: 0x1804B60 VA: 0x1804B60
	private UIMilestone_MissionPopupSpecSubItemController GetSubItemController(int index) { }

	// RVA: 0x1804D44 Offset: 0x1804D44 VA: 0x1804D44 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1804F8C Offset: 0x1804F8C VA: 0x1804F8C Slot: 65
	public EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1804FE4 Offset: 0x1804FE4 VA: 0x1804FE4 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1804FEC Offset: 0x1804FEC VA: 0x1804FEC
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1804A14 Offset: 0x1804A14 VA: 0x1804A14 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x1804FF4 Offset: 0x1804FF4 VA: 0x1804FF4
	public void .ctor() { }

	// RVA: 0x1804FFC Offset: 0x1804FFC VA: 0x1804FFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1805004 Offset: 0x1805004 VA: 0x1805004
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x180500C Offset: 0x180500C VA: 0x180500C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
