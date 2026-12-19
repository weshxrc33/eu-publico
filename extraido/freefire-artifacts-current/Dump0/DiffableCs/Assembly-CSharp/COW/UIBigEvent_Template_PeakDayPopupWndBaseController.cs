// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_Template_PeakDayPopupWndBaseController : UIPopupWindowController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14814
{

	// Fields
	protected UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xF0
	protected UIModelActivity m_UIModelActivity; // 0xF8
	protected UIButton BtnClaim; // 0x100
	protected UIButton BtnClose; // 0x108
	protected UINetworkTexture TextureBg; // 0x110
	protected UINetworkTexture TextureTitle; // 0x118
	protected UILabel LabelTitle; // 0x120
	protected UILabel LabelDesc; // 0x128
	protected UIGrid GridAwardContainer; // 0x130
	protected UISprite SpriteBtnClose; // 0x138
	protected GameObject LabelCantClaim; // 0x140
	protected GameObject GoClaimed; // 0x148
	protected GameObject GoExpired; // 0x150
	protected GameObject GoClaim; // 0x158
	private uint m_ActivityId; // 0x160
	private bool m_IsAutoOpen; // 0x164
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x168

	// Properties
	protected virtual UICommonRewardWndController.WndStyleEnum WndStyle { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1743390 Offset: 0x1743390 VA: 0x1743390 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x174D398 Offset: 0x174D398 VA: 0x174D398 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x174D70C Offset: 0x174D70C VA: 0x174D70C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x174D768 Offset: 0x174D768 VA: 0x174D768 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1744340 Offset: 0x1744340 VA: 0x1744340 Slot: 83
	protected virtual UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x1743A30 Offset: 0x1743A30 VA: 0x1743A30 Slot: 84
	protected virtual void RefreshView() { }

	// RVA: 0x174D7EC Offset: 0x174D7EC VA: 0x174D7EC
	private void SetErrorView() { }

	// RVA: 0x174D9EC Offset: 0x174D9EC VA: 0x174D9EC
	private void OnBtnClaimClick() { }

	// RVA: 0x174DAFC Offset: 0x174DAFC VA: 0x174DAFC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x174DB80 Offset: 0x174DB80 VA: 0x174DB80 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x174DC48 Offset: 0x174DC48 VA: 0x174DC48 Slot: 85
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x174DC9C Offset: 0x174DC9C VA: 0x174DC9C Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x174DCA4 Offset: 0x174DCA4 VA: 0x174DCA4
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x174D4B0 Offset: 0x174D4B0 VA: 0x174D4B0 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x17441A4 Offset: 0x17441A4 VA: 0x17441A4
	public void .ctor() { }

	// RVA: 0x174DCAC Offset: 0x174DCAC VA: 0x174DCAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x174DCB4 Offset: 0x174DCB4 VA: 0x174DCB4
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x174DCBC Offset: 0x174DCBC VA: 0x174DCBC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x174DCC4 Offset: 0x174DCC4 VA: 0x174DCC4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
