// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCardGiveWndController : UIBaseController, IUIModelDataChangeObserver, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14848
{

	// Fields
	private UIBigEvent_CustomCardGiveWndView m_View; // 0xB0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xB8
	private UIModelFriends m_UIModelFriends; // 0xC0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xC8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1769358 Offset: 0x1769358 VA: 0x1769358
	public static ResourceID GetResourceID() { }

	// RVA: 0x1769404 Offset: 0x1769404 VA: 0x1769404 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17696E0 Offset: 0x17696E0 VA: 0x17696E0 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17699A4 Offset: 0x17699A4 VA: 0x17699A4
	private void RefershTips(UIBigEvent_CustomCardGiveWndController.TipsEm tips) { }

	// RVA: 0x1769BA4 Offset: 0x1769BA4 VA: 0x1769BA4
	private void RefershCardList() { }

	// RVA: 0x1769F0C Offset: 0x1769F0C VA: 0x1769F0C
	private int ComparaTo(CSCustomCardReleaseListRes.releaseCardInfo left, CSCustomCardReleaseListRes.releaseCardInfo right) { }

	// RVA: 0x176A120 Offset: 0x176A120 VA: 0x176A120 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x176A17C Offset: 0x176A17C VA: 0x176A17C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x176A278 Offset: 0x176A278 VA: 0x176A278 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x176A32C Offset: 0x176A32C VA: 0x176A32C Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x176A404 Offset: 0x176A404 VA: 0x176A404 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x176A46C Offset: 0x176A46C VA: 0x176A46C
	private void OnClickAddFriendBtn() { }

	// RVA: 0x176A544 Offset: 0x176A544 VA: 0x176A544 Slot: 63
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x176A59C Offset: 0x176A59C VA: 0x176A59C Slot: 60
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x176A5A4 Offset: 0x176A5A4 VA: 0x176A5A4
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1769804 Offset: 0x1769804 VA: 0x1769804 Slot: 62
	public void OnTemplateUIInit() { }

	// RVA: 0x176A5AC Offset: 0x176A5AC VA: 0x176A5AC
	public void .ctor() { }

	// RVA: 0x176A634 Offset: 0x176A634 VA: 0x176A634
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x176A63C Offset: 0x176A63C VA: 0x176A63C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x176A644 Offset: 0x176A644 VA: 0x176A644
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TipsEm // TypeDefIndex: 14847
{

	// Fields
	public int value__; // 0x0
	public const UIBigEvent_CustomCardGiveWndController.TipsEm Friend_Empty = 0;
	public const UIBigEvent_CustomCardGiveWndController.TipsEm Card_Empty = 1;
	public const UIBigEvent_CustomCardGiveWndController.TipsEm Normal = 2;
}
