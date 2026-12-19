// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgress_BarItemController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14786
{

	// Fields
	private UIBigEvent_GlobalProgress_BarItemView m_View; // 0xB0
	public CustomEventProcessSettingDesc Data; // 0xB8
	private UIModelBigEvent_GlobalProgress m_UIModelBigEvent_GlobalProgress; // 0xC0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC8
	private UIStandardItemMiniController m_StandardItemCtrl; // 0xD0
	private ResourceID m_GPItemNumberVFXResID; // 0xD8
	private GameObject m_GPItemNumberVFXGO; // 0xE0
	private uint m_GPItemNumberDelayCallID; // 0xE8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xEC

	// Properties
	protected UICommonRewardWndController.WndStyleEnum WndStyle { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17293C8 Offset: 0x17293C8 VA: 0x17293C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x172946C Offset: 0x172946C VA: 0x172946C
	protected UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x17294C4 Offset: 0x17294C4 VA: 0x17294C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1729708 Offset: 0x1729708 VA: 0x1729708 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17299FC Offset: 0x17299FC VA: 0x17299FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1729A6C Offset: 0x1729A6C VA: 0x1729A6C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1729AE4 Offset: 0x1729AE4 VA: 0x1729AE4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1729B40 Offset: 0x1729B40 VA: 0x1729B40
	public void SetData(CustomEventProcessSettingDesc data) { }

	// RVA: 0x1729BB0 Offset: 0x1729BB0 VA: 0x1729BB0
	private void RefreshView() { }

	// RVA: 0x172A32C Offset: 0x172A32C VA: 0x172A32C
	private bool LoadGPItemNumberVFX() { }

	// RVA: 0x172A728 Offset: 0x172A728 VA: 0x172A728
	private void RefreshTextureRewardBg() { }

	// RVA: 0x172A8C4 Offset: 0x172A8C4 VA: 0x172A8C4
	private void ShowRewardItemInfo() { }

	// RVA: 0x172AA2C Offset: 0x172AA2C VA: 0x172AA2C
	private void OnClickBtnAward() { }

	// RVA: 0x172A284 Offset: 0x172A284 VA: 0x172A284
	private EActivity.State GetRewardState() { }

	// RVA: 0x172ABE8 Offset: 0x172ABE8 VA: 0x172ABE8 Slot: 61
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x172AC40 Offset: 0x172AC40 VA: 0x172AC40 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x172AC48 Offset: 0x172AC48 VA: 0x172AC48
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x172982C Offset: 0x172982C VA: 0x172982C Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x172AC50 Offset: 0x172AC50 VA: 0x172AC50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x172AD2C Offset: 0x172AD2C VA: 0x172AD2C
	private void <LoadGPItemNumberVFX>b__18_0() { }

	// RVA: 0x172AE4C Offset: 0x172AE4C VA: 0x172AE4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x172AE54 Offset: 0x172AE54 VA: 0x172AE54
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x172AE5C Offset: 0x172AE5C VA: 0x172AE5C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
