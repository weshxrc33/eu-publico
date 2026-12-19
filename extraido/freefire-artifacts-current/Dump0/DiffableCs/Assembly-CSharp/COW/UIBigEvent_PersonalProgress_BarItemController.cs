// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_PersonalProgress_BarItemController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14776
{

	// Fields
	private UIBigEvent_PersonalProgress_BarItemView m_View; // 0xB0
	public CustomEventPersonalProgressDesc ProcessSetting; // 0xB8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC0
	private UIModelBigEvent_PersonalProgress m_UIModelBigEvent_PersonalProgress; // 0xC8
	private int m_CurTokenAmount; // 0xD0
	private UIStandardItemMiniController m_StandardItemCtrl; // 0xD8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x171D764 Offset: 0x171D764 VA: 0x171D764
	public static ResourceID GetResourceID() { }

	// RVA: 0x171D808 Offset: 0x171D808 VA: 0x171D808 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x171DA84 Offset: 0x171DA84 VA: 0x171DA84 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x171DD70 Offset: 0x171DD70 VA: 0x171DD70 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x171DE40 Offset: 0x171DE40 VA: 0x171DE40 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x171E5B0 Offset: 0x171E5B0 VA: 0x171E5B0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x171C000 Offset: 0x171C000 VA: 0x171C000
	public void SetData(CustomEventPersonalProgressDesc processSetting) { }

	// RVA: 0x171DF2C Offset: 0x171DF2C VA: 0x171DF2C
	private void RefreshView() { }

	// RVA: 0x171E740 Offset: 0x171E740 VA: 0x171E740
	private void RefreshTextureRewardBg() { }

	// RVA: 0x171E8DC Offset: 0x171E8DC VA: 0x171E8DC
	private void OnClickBtnAward() { }

	// RVA: 0x171EB44 Offset: 0x171EB44 VA: 0x171EB44
	private void ShowRewardItemInfo() { }

	// RVA: 0x171E664 Offset: 0x171E664 VA: 0x171E664
	private EActivity.State GetRewardState() { }

	// RVA: 0x171ECAC Offset: 0x171ECAC VA: 0x171ECAC Slot: 61
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x171ED04 Offset: 0x171ED04 VA: 0x171ED04 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x171ED0C Offset: 0x171ED0C VA: 0x171ED0C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x171DBA8 Offset: 0x171DBA8 VA: 0x171DBA8 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x171ED14 Offset: 0x171ED14 VA: 0x171ED14
	public void .ctor() { }

	// RVA: 0x171ED9C Offset: 0x171ED9C VA: 0x171ED9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x171EDA4 Offset: 0x171EDA4 VA: 0x171EDA4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x171EDAC Offset: 0x171EDAC VA: 0x171EDAC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
