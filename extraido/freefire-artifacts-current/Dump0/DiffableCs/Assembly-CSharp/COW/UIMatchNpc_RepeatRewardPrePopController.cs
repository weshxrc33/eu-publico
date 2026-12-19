// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchNpc_RepeatRewardPrePopController : UIPopupWindowController, IEasyList, IBigEventTemplateIdentifier // TypeDefIndex: 14943
{

	// Fields
	private UIMatchNpc_RepeatRewardPrePopView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_ShowRewardItemLIst; // 0xF8
	private UIModelBigEvent_MatchNPC m_ModelMatchNpc; // 0x100
	private UIModelStoreBox m_ModelStoreBox; // 0x108
	private bool m_ShowTexture; // 0x110
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x114

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17D906C Offset: 0x17D906C VA: 0x17D906C
	public static ResourceID GetResourceID() { }

	// RVA: 0x17D9118 Offset: 0x17D9118 VA: 0x17D9118 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17D9440 Offset: 0x17D9440 VA: 0x17D9440 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17D975C Offset: 0x17D975C VA: 0x17D975C
	private void OnClickClose() { }

	// RVA: 0x17D97B8 Offset: 0x17D97B8 VA: 0x17D97B8
	private void InitRewardRepeatWndBg() { }

	// RVA: 0x17D99B0 Offset: 0x17D99B0 VA: 0x17D99B0
	public void SetViewData(BaseItemInfo rewardInfo, Vector3 pos) { }

	// RVA: 0x17D9F5C Offset: 0x17D9F5C VA: 0x17D9F5C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x17DA050 Offset: 0x17DA050 VA: 0x17DA050 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x17DA0B8 Offset: 0x17DA0B8 VA: 0x17DA0B8 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17DA110 Offset: 0x17DA110 VA: 0x17DA110 Slot: 80
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17DA118 Offset: 0x17DA118 VA: 0x17DA118
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17D9558 Offset: 0x17D9558 VA: 0x17D9558 Slot: 82
	public void OnTemplateUIInit() { }

	// RVA: 0x17DA120 Offset: 0x17DA120 VA: 0x17DA120
	public void .ctor() { }

	// RVA: 0x17DA128 Offset: 0x17DA128 VA: 0x17DA128
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17DA130 Offset: 0x17DA130 VA: 0x17DA130
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14942
{

	// Fields
	public static readonly UIMatchNpc_RepeatRewardPrePopController.<>c <>9; // 0x0
	public static Converter<BundleShowData, BaseItemInfo> <>9__10_0; // 0x8
	public static Converter<OptionalBundleShowData, BaseItemInfo> <>9__10_1; // 0x10
	public static Converter<TreasureBoxShowData, BaseItemInfo> <>9__10_2; // 0x18

	// Methods

	// RVA: 0x17DA138 Offset: 0x17DA138 VA: 0x17DA138
	private static void .cctor() { }

	// RVA: 0x17DA19C Offset: 0x17DA19C VA: 0x17DA19C
	public void .ctor() { }

	// RVA: 0x17DA1A4 Offset: 0x17DA1A4 VA: 0x17DA1A4
	internal BaseItemInfo <SetViewData>b__10_0(BundleShowData temp) { }

	// RVA: 0x17DA22C Offset: 0x17DA22C VA: 0x17DA22C
	internal BaseItemInfo <SetViewData>b__10_1(OptionalBundleShowData temp) { }

	// RVA: 0x17DA2B4 Offset: 0x17DA2B4 VA: 0x17DA2B4
	internal BaseItemInfo <SetViewData>b__10_2(TreasureBoxShowData temp) { }
}
