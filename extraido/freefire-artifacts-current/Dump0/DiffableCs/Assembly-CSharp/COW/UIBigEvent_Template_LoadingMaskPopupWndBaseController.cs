// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_Template_LoadingMaskPopupWndBaseController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14808
{

	// Fields
	private UIBigEvent_Template_LoadingMaskPopupWndView m_View; // 0xF0
	protected List<int> m_ListNeedDownloadCdnConfigKey; // 0xF8
	protected int m_NeedDownloadCdnCount; // 0x100
	protected int m_HaveDownloadedCdnCount; // 0x104
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x108

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17484B4 Offset: 0x17484B4 VA: 0x17484B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x174877C Offset: 0x174877C VA: 0x174877C Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1748948 Offset: 0x1748948 VA: 0x1748948 Slot: 81
	protected virtual void SetInfoBeforeRefreshView() { }

	// RVA: 0x174899C Offset: 0x174899C VA: 0x174899C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1748AA8 Offset: 0x1748AA8 VA: 0x1748AA8
	private void Update() { }

	// RVA: 0x1748B88 Offset: 0x1748B88 VA: 0x1748B88
	protected void RefreshView() { }

	// RVA: 0x1748BE0 Offset: 0x1748BE0 VA: 0x1748BE0
	private void RefreshProgressBar() { }

	// RVA: 0x1748D10 Offset: 0x1748D10 VA: 0x1748D10
	private void OnCdnDownloadCallback() { }

	// RVA: 0x1748D94 Offset: 0x1748D94 VA: 0x1748D94
	private void OnClickBtnClose() { }

	// RVA: 0x1748E58 Offset: 0x1748E58 VA: 0x1748E58 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x1748EB0 Offset: 0x1748EB0 VA: 0x1748EB0 Slot: 82
	protected virtual void RefreshLoadingMaskNeedDownloadCdn() { }

	// RVA: 0x1748F44 Offset: 0x1748F44 VA: 0x1748F44 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1748F98 Offset: 0x1748F98 VA: 0x1748F98 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1748FA0 Offset: 0x1748FA0 VA: 0x1748FA0
	protected void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1748894 Offset: 0x1748894 VA: 0x1748894 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x1748FA8 Offset: 0x1748FA8 VA: 0x1748FA8
	public void .ctor() { }

	// RVA: 0x1748FB0 Offset: 0x1748FB0 VA: 0x1748FB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1748FB8 Offset: 0x1748FB8 VA: 0x1748FB8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1748FC0 Offset: 0x1748FC0 VA: 0x1748FC0
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x1748FC8 Offset: 0x1748FC8 VA: 0x1748FC8
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
