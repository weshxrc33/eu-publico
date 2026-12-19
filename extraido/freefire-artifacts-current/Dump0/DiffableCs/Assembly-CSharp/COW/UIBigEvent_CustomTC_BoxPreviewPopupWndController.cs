// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_BoxPreviewPopupWndController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14886
{

	// Fields
	private UIBigEvent_CustomTC_BoxPreviewPopupWndView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_ShowRewardItemLIst; // 0xF8
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x100
	private UIModelStoreBox m_ModelStoreBox; // 0x108
	private bool m_ShowTexture; // 0x110
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x114

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x178A8FC Offset: 0x178A8FC VA: 0x178A8FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x178A9A0 Offset: 0x178A9A0 VA: 0x178A9A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x178ACC8 Offset: 0x178ACC8 VA: 0x178ACC8 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x178AE68 Offset: 0x178AE68 VA: 0x178AE68
	private void OnClickClose() { }

	// RVA: 0x178AEC4 Offset: 0x178AEC4 VA: 0x178AEC4
	private void InitRewardRepeatWndBg() { }

	// RVA: 0x178B0BC Offset: 0x178B0BC VA: 0x178B0BC
	public void SetViewData(BaseItemInfo rewardInfo, Vector3 pos) { }

	// RVA: 0x178B668 Offset: 0x178B668 VA: 0x178B668 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x178B75C Offset: 0x178B75C VA: 0x178B75C Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x178B7C4 Offset: 0x178B7C4 VA: 0x178B7C4 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x178B81C Offset: 0x178B81C VA: 0x178B81C Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x178B824 Offset: 0x178B824 VA: 0x178B824
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x178ADE0 Offset: 0x178ADE0 VA: 0x178ADE0 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x178B82C Offset: 0x178B82C VA: 0x178B82C
	public void .ctor() { }

	// RVA: 0x178B834 Offset: 0x178B834 VA: 0x178B834
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x178B83C Offset: 0x178B83C VA: 0x178B83C
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14885
{

	// Fields
	public static readonly UIBigEvent_CustomTC_BoxPreviewPopupWndController.<>c <>9; // 0x0
	public static Converter<BundleShowData, BaseItemInfo> <>9__10_0; // 0x8
	public static Converter<OptionalBundleShowData, BaseItemInfo> <>9__10_1; // 0x10
	public static Converter<TreasureBoxShowData, BaseItemInfo> <>9__10_2; // 0x18

	// Methods

	// RVA: 0x178B844 Offset: 0x178B844 VA: 0x178B844
	private static void .cctor() { }

	// RVA: 0x178B8A8 Offset: 0x178B8A8 VA: 0x178B8A8
	public void .ctor() { }

	// RVA: 0x178B8B0 Offset: 0x178B8B0 VA: 0x178B8B0
	internal BaseItemInfo <SetViewData>b__10_0(BundleShowData temp) { }

	// RVA: 0x178B938 Offset: 0x178B938 VA: 0x178B938
	internal BaseItemInfo <SetViewData>b__10_1(OptionalBundleShowData temp) { }

	// RVA: 0x178B9C0 Offset: 0x178B9C0 VA: 0x178B9C0
	internal BaseItemInfo <SetViewData>b__10_2(TreasureBoxShowData temp) { }
}
