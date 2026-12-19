// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_MainPopupWndController : UIPopupWindowController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14866
{

	// Fields
	private UIBigEvent_CustomCard_MainPopupWndView m_View; // 0xF0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	private List<ICustomCardTabData> m_listTabDatas; // 0x108
	private List<UIBigEvent_CustomCardTabController> m_listTabCtrls; // 0x110
	private UIBaseController m_CurrentSubCtrl; // 0x118
	private EBigEventTemplateUseType m_TemplateUseType; // 0x120
	private int m_selected_index; // 0x124
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x128

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1774C04 Offset: 0x1774C04 VA: 0x1774C04
	public static ResourceID GetResourceID() { }

	// RVA: 0x1774CB0 Offset: 0x1774CB0 VA: 0x1774CB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1774F84 Offset: 0x1774F84 VA: 0x1774F84 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1775124 Offset: 0x1775124 VA: 0x1775124 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x17751E8 Offset: 0x17751E8 VA: 0x17751E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17754DC Offset: 0x17754DC VA: 0x17754DC
	private void InitCND() { }

	// RVA: 0x1775874 Offset: 0x1775874 VA: 0x1775874
	private void InitTab() { }

	// RVA: 0x17761B4 Offset: 0x17761B4 VA: 0x17761B4
	private void OnClickCloseBtn() { }

	// RVA: 0x1776210 Offset: 0x1776210 VA: 0x1776210
	private void OnSelectTabCallback(int index) { }

	// RVA: 0x176B468 Offset: 0x176B468 VA: 0x176B468
	public void SetTab(int tabIndex) { }

	// RVA: 0x17763E4 Offset: 0x17763E4 VA: 0x17763E4
	private void ResetTab() { }

	// RVA: 0x1776810 Offset: 0x1776810 VA: 0x1776810 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17768D4 Offset: 0x17768D4 VA: 0x17768D4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1776958 Offset: 0x1776958 VA: 0x1776958 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17769B0 Offset: 0x17769B0 VA: 0x17769B0 Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17769B8 Offset: 0x17769B8 VA: 0x17769B8
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17750C4 Offset: 0x17750C4 VA: 0x17750C4 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x17769C0 Offset: 0x17769C0 VA: 0x17769C0
	public void .ctor() { }

	// RVA: 0x17769C8 Offset: 0x17769C8 VA: 0x17769C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17769D0 Offset: 0x17769D0 VA: 0x17769D0
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x17769D8 Offset: 0x17769D8 VA: 0x17769D8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x17769E0 Offset: 0x17769E0 VA: 0x17769E0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
