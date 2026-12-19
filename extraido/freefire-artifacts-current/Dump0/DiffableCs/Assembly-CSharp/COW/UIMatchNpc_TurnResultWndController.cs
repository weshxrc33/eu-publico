// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchNpc_TurnResultWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14950
{

	// Fields
	private UIMatchNpc_TurnResultWndView m_View; // 0xF0
	private UIModelBigEvent_MatchNPC m_ModelMatchNpc; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x108

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17DE9CC Offset: 0x17DE9CC VA: 0x17DE9CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x17DEA78 Offset: 0x17DEA78 VA: 0x17DEA78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17DEDD0 Offset: 0x17DEDD0 VA: 0x17DEDD0 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17DEF60 Offset: 0x17DEF60 VA: 0x17DEF60
	private void InitShowResult() { }

	// RVA: 0x17DF848 Offset: 0x17DF848 VA: 0x17DF848
	private void InitCloseBtnShowState() { }

	// RVA: 0x17DFA20 Offset: 0x17DFA20 VA: 0x17DFA20
	private void OnOkBtnClick() { }

	// RVA: 0x17DFAE4 Offset: 0x17DFAE4 VA: 0x17DFAE4
	private void OnInfoIconClick() { }

	// RVA: 0x17DFD08 Offset: 0x17DFD08 VA: 0x17DFD08 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x17DFD60 Offset: 0x17DFD60 VA: 0x17DFD60 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17DFDB8 Offset: 0x17DFDB8 VA: 0x17DFDB8 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17DFDC0 Offset: 0x17DFDC0 VA: 0x17DFDC0
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17DEF08 Offset: 0x17DEF08 VA: 0x17DEF08 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x17DFDC8 Offset: 0x17DFDC8 VA: 0x17DFDC8
	public void .ctor() { }

	// RVA: 0x17DFDD0 Offset: 0x17DFDD0 VA: 0x17DFDD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17DFDD8 Offset: 0x17DFDD8 VA: 0x17DFDD8
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x17DFDE0 Offset: 0x17DFDE0 VA: 0x17DFDE0
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
