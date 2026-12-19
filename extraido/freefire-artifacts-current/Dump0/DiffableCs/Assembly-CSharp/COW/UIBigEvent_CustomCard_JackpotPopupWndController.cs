// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_JackpotPopupWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14860
{

	// Fields
	private UIBigEvent_CustomCard_JackpotPopupWndView m_View; // 0xF0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	private List<BaseItemInfo> normalRewards; // 0x108
	private List<CustomCard_CardData> cardRewards; // 0x110
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x118

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x177181C Offset: 0x177181C VA: 0x177181C
	public static ResourceID GetResourceID() { }

	// RVA: 0x17718C8 Offset: 0x17718C8 VA: 0x17718C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1771B98 Offset: 0x1771B98 VA: 0x1771B98 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1771FEC Offset: 0x1771FEC VA: 0x1771FEC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1772048 Offset: 0x1772048 VA: 0x1772048
	private void InitCND() { }

	// RVA: 0x17723D8 Offset: 0x17723D8 VA: 0x17723D8
	private void OnClickCloseBtn() { }

	// RVA: 0x1772434 Offset: 0x1772434 VA: 0x1772434 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1772598 Offset: 0x1772598 VA: 0x1772598 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1772600 Offset: 0x1772600 VA: 0x1772600 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17727B0 Offset: 0x17727B0 VA: 0x17727B0 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1772834 Offset: 0x1772834 VA: 0x1772834 Slot: 85
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x177288C Offset: 0x177288C VA: 0x177288C Slot: 82
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1772894 Offset: 0x1772894 VA: 0x1772894
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1771CB0 Offset: 0x1771CB0 VA: 0x1771CB0 Slot: 84
	public void OnTemplateUIInit() { }

	// RVA: 0x177289C Offset: 0x177289C VA: 0x177289C
	public void .ctor() { }

	// RVA: 0x17728A4 Offset: 0x17728A4 VA: 0x17728A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17728AC Offset: 0x17728AC VA: 0x17728AC
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x17728B4 Offset: 0x17728B4 VA: 0x17728B4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
