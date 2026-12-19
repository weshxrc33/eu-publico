// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CardProgressController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14838
{

	// Fields
	private UIBigEvent_CardProgressView m_View; // 0xB0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xB8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC0
	private List<UIBigEvent_CardProgressNodeController> mlist_nodeCtrl; // 0xC8
	private uint m_MaxFloor; // 0xD0
	private GameObject m_EffectVFXGO; // 0xD8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1760010 Offset: 0x1760010 VA: 0x1760010
	public Vector3 GetProgressThumbPosition() { }

	// RVA: 0x1760078 Offset: 0x1760078 VA: 0x1760078
	public static ResourceID GetResourceID() { }

	// RVA: 0x1760124 Offset: 0x1760124 VA: 0x1760124 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1760368 Offset: 0x1760368 VA: 0x1760368 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1760514 Offset: 0x1760514 VA: 0x1760514 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17605E4 Offset: 0x17605E4 VA: 0x17605E4
	private void CreateEffectVFX() { }

	// RVA: 0x1760888 Offset: 0x1760888 VA: 0x1760888
	private void InitCDN() { }

	// RVA: 0x1760AD4 Offset: 0x1760AD4 VA: 0x1760AD4
	private void RefershProgressNodeList() { }

	// RVA: 0x176140C Offset: 0x176140C VA: 0x176140C
	private void RefershProgressValue() { }

	// RVA: 0x176199C Offset: 0x176199C VA: 0x176199C
	private void RefershCardProgressBox() { }

	// RVA: 0x1761AEC Offset: 0x1761AEC VA: 0x1761AEC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1761BE8 Offset: 0x1761BE8 VA: 0x1761BE8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1761C6C Offset: 0x1761C6C VA: 0x1761C6C Slot: 61
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1761CC4 Offset: 0x1761CC4 VA: 0x1761CC4 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1761CCC Offset: 0x1761CCC VA: 0x1761CCC
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x176048C Offset: 0x176048C VA: 0x176048C Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x1761CD4 Offset: 0x1761CD4 VA: 0x1761CD4
	public void .ctor() { }

	// RVA: 0x1761D5C Offset: 0x1761D5C VA: 0x1761D5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1761D64 Offset: 0x1761D64 VA: 0x1761D64
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1761D6C Offset: 0x1761D6C VA: 0x1761D6C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
