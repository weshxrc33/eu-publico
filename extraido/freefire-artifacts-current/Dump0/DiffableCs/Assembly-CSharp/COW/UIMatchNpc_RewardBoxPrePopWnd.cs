// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchNpc_RewardBoxPrePopWnd : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14946
{

	// Fields
	private UIMatchNpc_RewardBoxPrePopWndView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_rewardCtrlList; // 0xF8
	private UIModelBigEvent_MatchNPC m_ModelMatchNpc; // 0x100
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x108
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17DC60C Offset: 0x17DC60C VA: 0x17DC60C
	public static ResourceID GetResourceID() { }

	// RVA: 0x17DC6B8 Offset: 0x17DC6B8 VA: 0x17DC6B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17DC994 Offset: 0x17DC994 VA: 0x17DC994 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17DCB34 Offset: 0x17DCB34 VA: 0x17DCB34
	private void RefreshCloseBtnShowState() { }

	// RVA: 0x17DCD3C Offset: 0x17DCD3C VA: 0x17DCD3C
	private void OnCloseBtnClick() { }

	// RVA: 0x17DCD98 Offset: 0x17DCD98 VA: 0x17DCD98
	private void InitRewardBoxPreShow() { }

	// RVA: 0x17DB054 Offset: 0x17DB054 VA: 0x17DB054
	public void SetViewData(uint num_need, List<BaseItemInfo> show_rewardList) { }

	// RVA: 0x17DCEEC Offset: 0x17DCEEC VA: 0x17DCEEC Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17DCF44 Offset: 0x17DCF44 VA: 0x17DCF44 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17DCF4C Offset: 0x17DCF4C VA: 0x17DCF4C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17DCAD4 Offset: 0x17DCAD4 VA: 0x17DCAD4 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x17DCF54 Offset: 0x17DCF54 VA: 0x17DCF54
	public void .ctor() { }

	// RVA: 0x17DCF5C Offset: 0x17DCF5C VA: 0x17DCF5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17DCF64 Offset: 0x17DCF64 VA: 0x17DCF64
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
