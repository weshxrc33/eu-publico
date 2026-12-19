// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_CustomCardBaseItemController : UIEasyListItemController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14841
{

	// Fields
	protected UIBigEvent_CustomCardItemView m_View; // 0xC8
	protected UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xD0
	protected UIModelProfile m_UIModelProfile; // 0xD8
	private UIBaseProfileInfoController m_BaseProfile; // 0xE0
	protected uint m_Serial; // 0xE8
	protected uint m_CardId; // 0xEC
	protected ulong m_AccountId; // 0xF0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xF8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1762C00 Offset: 0x1762C00 VA: 0x1762C00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1762F50 Offset: 0x1762F50 VA: 0x1762F50 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1763134 Offset: 0x1763134 VA: 0x1763134 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17631A0 Offset: 0x17631A0 VA: 0x17631A0
	protected CustomCard_CardData SetData(uint serial, uint card_id, ulong account_id) { }

	// RVA: 0x17633C8 Offset: 0x17633C8 VA: 0x17633C8 Slot: 69
	protected virtual string GetCdnUrl(CustomCard_CardData card_data) { }

	// RVA: 0x17634DC Offset: 0x17634DC VA: 0x17634DC Slot: 70
	protected virtual void OnClickComfirmBtn() { }

	// RVA: 0x1763530 Offset: 0x1763530 VA: 0x1763530 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x17635A0 Offset: 0x17635A0 VA: 0x17635A0 Slot: 71
	protected virtual void OnPlayerOnlineStateCallback(BaseProfileInfo account_info) { }

	// RVA: 0x17635FC Offset: 0x17635FC VA: 0x17635FC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17637B0 Offset: 0x17637B0 VA: 0x17637B0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1763834 Offset: 0x1763834 VA: 0x1763834 Slot: 72
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x176388C Offset: 0x176388C VA: 0x176388C Slot: 66
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1763894 Offset: 0x1763894 VA: 0x1763894
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1763074 Offset: 0x1763074 VA: 0x1763074 Slot: 68
	public void OnTemplateUIInit() { }

	// RVA: 0x176389C Offset: 0x176389C VA: 0x176389C
	public void .ctor() { }

	// RVA: 0x17638A4 Offset: 0x17638A4 VA: 0x17638A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17638AC Offset: 0x17638AC VA: 0x17638AC
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x17638B4 Offset: 0x17638B4 VA: 0x17638B4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
