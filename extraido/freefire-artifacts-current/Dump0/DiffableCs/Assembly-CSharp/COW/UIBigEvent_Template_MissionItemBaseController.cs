// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_Template_MissionItemBaseController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14811
{

	// Fields
	protected UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC8
	protected List<UIStandardItemMiniController> m_ListRewardItemCtrl; // 0xD0
	protected ClientActivityDesc m_ActivityDesc; // 0xD8
	protected EActivity.State m_ActivityState; // 0xE0
	protected int MAXTASKNUM; // 0xE4
	protected UILabel LabelDescription; // 0xE8
	protected GameObject LabelReceived; // 0xF0
	protected UIButton BtnReceive; // 0xF8
	protected GameObject GoAwarded; // 0x100
	protected UINetworkTexture TextureBg; // 0x108
	protected UILabel LabelProcess; // 0x110
	protected UIGrid GridAwards; // 0x118
	protected GameObject GotoBtnGo; // 0x120
	protected UIButton GotoBtn; // 0x128
	protected UINavigationUtil.UINavigationFrom From; // 0x130
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x134

	// Properties
	protected virtual UICommonRewardWndController.WndStyleEnum WndStyle { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x173E564 Offset: 0x173E564 VA: 0x173E564 Slot: 67
	protected virtual UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x173D054 Offset: 0x173D054 VA: 0x173D054 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x173D588 Offset: 0x173D588 VA: 0x173D588 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x173E5C4 Offset: 0x173E5C4 VA: 0x173E5C4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x174B058 Offset: 0x174B058 VA: 0x174B058 Slot: 68
	protected virtual string GetMissionItemBGUrl() { }

	// RVA: 0x174B0BC Offset: 0x174B0BC VA: 0x174B0BC Slot: 69
	protected virtual EActivity.State GetActivityState(ActivityClientInfo info) { }

	// RVA: 0x174B130 Offset: 0x174B130 VA: 0x174B130 Slot: 70
	protected virtual Color GetMissionDescColor() { }

	// RVA: 0x173E7E8 Offset: 0x173E7E8 VA: 0x173E7E8 Slot: 71
	protected virtual bool RefreshView() { }

	// RVA: 0x173F014 Offset: 0x173F014 VA: 0x173F014 Slot: 72
	protected virtual void RefreshAward() { }

	// RVA: 0x174B194 Offset: 0x174B194 VA: 0x174B194
	private void OnClickBtnReceive() { }

	// RVA: 0x174B4B4 Offset: 0x174B4B4 VA: 0x174B4B4 Slot: 73
	protected virtual void OnClickGotoBtn() { }

	// RVA: 0x174B8D4 Offset: 0x174B8D4 VA: 0x174B8D4 Slot: 74
	protected virtual void ShowOrHideFinishEffect(bool result) { }

	// RVA: 0x174B930 Offset: 0x174B930 VA: 0x174B930 Slot: 75
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x174B984 Offset: 0x174B984 VA: 0x174B984 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x174B98C Offset: 0x174B98C VA: 0x174B98C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x174AF1C Offset: 0x174AF1C VA: 0x174AF1C Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x173E500 Offset: 0x173E500 VA: 0x173E500
	public void .ctor() { }

	// RVA: 0x174B994 Offset: 0x174B994 VA: 0x174B994
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x174B99C Offset: 0x174B99C VA: 0x174B99C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
