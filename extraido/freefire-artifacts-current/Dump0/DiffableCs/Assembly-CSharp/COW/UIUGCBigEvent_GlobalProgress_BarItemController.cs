// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCBigEvent_GlobalProgress_BarItemController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14821
{

	// Fields
	private UIUGCBigEvent_GlobalProgress_BarItemView m_View; // 0xB0
	public CustomEventProcessSettingDesc Data; // 0xB8
	private UIUGCModelBigEvent_GlobalProgress m_UIModelBigEvent_GlobalProgress; // 0xC0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC8
	private UIStandardItemMiniController m_StandardItemCtrl; // 0xD0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xD8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1754A18 Offset: 0x1754A18 VA: 0x1754A18
	public static ResourceID GetResourceID() { }

	// RVA: 0x1754ABC Offset: 0x1754ABC VA: 0x1754ABC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1754D00 Offset: 0x1754D00 VA: 0x1754D00 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1754E10 Offset: 0x1754E10 VA: 0x1754E10 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1754E80 Offset: 0x1754E80 VA: 0x1754E80 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1754EF8 Offset: 0x1754EF8 VA: 0x1754EF8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1753FB8 Offset: 0x1753FB8 VA: 0x1753FB8
	public void SetData(CustomEventProcessSettingDesc data) { }

	// RVA: 0x1754F54 Offset: 0x1754F54 VA: 0x1754F54
	private void RefreshView() { }

	// RVA: 0x1755548 Offset: 0x1755548 VA: 0x1755548
	private void RefreshTextureRewardBg() { }

	// RVA: 0x17556E4 Offset: 0x17556E4 VA: 0x17556E4
	private void ShowRewardItemInfo() { }

	// RVA: 0x175584C Offset: 0x175584C VA: 0x175584C
	private void OnClickBtnAward() { }

	// RVA: 0x17554A0 Offset: 0x17554A0 VA: 0x17554A0
	private EActivity.State GetRewardState() { }

	// RVA: 0x17559B0 Offset: 0x17559B0 VA: 0x17559B0 Slot: 61
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1755A08 Offset: 0x1755A08 VA: 0x1755A08 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1755A10 Offset: 0x1755A10 VA: 0x1755A10
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1755A18 Offset: 0x1755A18 VA: 0x1755A18 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x1755A94 Offset: 0x1755A94 VA: 0x1755A94
	public void .ctor() { }

	// RVA: 0x1755B1C Offset: 0x1755B1C VA: 0x1755B1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1755B24 Offset: 0x1755B24 VA: 0x1755B24
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1755B2C Offset: 0x1755B2C VA: 0x1755B2C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
