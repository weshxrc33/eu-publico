// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCardShopWndController : UIBaseController, IUIModelDataChangeObserver, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14854
{

	// Fields
	private UIBigEvent_CustomCardShopWndView m_View; // 0xB0
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xB8
	private uint m_CurrentSelectedCardId; // 0xC0
	private List<CustomCard_CardData> cards; // 0xC8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xD0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x176E4B0 Offset: 0x176E4B0 VA: 0x176E4B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x176E55C Offset: 0x176E55C VA: 0x176E55C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x176E7A0 Offset: 0x176E7A0 VA: 0x176E7A0 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x176E9C4 Offset: 0x176E9C4 VA: 0x176E9C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x176EA20 Offset: 0x176EA20 VA: 0x176EA20
	private void InitTokenOwnedShowState() { }

	// RVA: 0x176EBBC Offset: 0x176EBBC VA: 0x176EBBC
	private void RefershTokenInfo() { }

	// RVA: 0x176ECBC Offset: 0x176ECBC VA: 0x176ECBC
	private void RefershCardList() { }

	// RVA: 0x176EE3C Offset: 0x176EE3C VA: 0x176EE3C
	private int GetRealSelectedCardIndex() { }

	// RVA: 0x176EF3C Offset: 0x176EF3C VA: 0x176EF3C
	private int ShopCardCompareTo(CustomCard_CardData left, CustomCard_CardData right) { }

	// RVA: 0x176F05C Offset: 0x176F05C VA: 0x176F05C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x176F15C Offset: 0x176F15C VA: 0x176F15C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x176F210 Offset: 0x176F210 VA: 0x176F210 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x176F2E8 Offset: 0x176F2E8 VA: 0x176F2E8 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x176F350 Offset: 0x176F350 VA: 0x176F350
	private void OnShopPruchageCallback(uint id) { }

	// RVA: 0x176F3B0 Offset: 0x176F3B0 VA: 0x176F3B0 Slot: 63
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x176F408 Offset: 0x176F408 VA: 0x176F408 Slot: 60
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x176F410 Offset: 0x176F410 VA: 0x176F410
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x176E8C4 Offset: 0x176E8C4 VA: 0x176E8C4 Slot: 62
	public void OnTemplateUIInit() { }

	// RVA: 0x176F418 Offset: 0x176F418 VA: 0x176F418
	public void .ctor() { }

	// RVA: 0x176F4A0 Offset: 0x176F4A0 VA: 0x176F4A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x176F4A8 Offset: 0x176F4A8 VA: 0x176F4A8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x176F4B0 Offset: 0x176F4B0 VA: 0x176F4B0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
