// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditInspectorCompController : UIBaseController // TypeDefIndex: 18506
{

	// Fields
	protected UIHudSceneEditInspectorCompView m_View; // 0xB0
	protected bool m_IsCollapse; // 0xB8
	protected Dictionary<string, UIBaseController> m_AttributeItemUI; // 0xC0
	protected List<UIBaseController> m_AttributeItemUIList; // 0xC8
	protected List<UIBaseController> m_AttributeFuncItemUI; // 0xD0
	protected List<HOCIJMPEOIB.BMEFCIDPBFG> m_SecondLevelAttrList; // 0xD8
	private UISceneEditItemFuncAttributeController m_SecondLevelAttributeUI; // 0xE0
	private List<UIHudSceneEditCustomAttributeEditItemController> m_AttributeCustomItemUIList; // 0xE8
	protected string m_EntityType; // 0xF0
	private bool m_HasConflict; // 0xF8
	private string m_Tips; // 0x100
	protected SceneEditObjectBase m_ModifyObject; // 0x108
	private SceneEditAgent m_Agent; // 0x110
	private bool m_AttrBtnActive; // 0x118
	private bool m_RemoveBtnActive; // 0x119
	private string m_ConflictInfo; // 0x120

	// Properties
	protected SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x27C5DBC Offset: 0x27C5DBC VA: 0x27C5DBC
	protected SceneEditAgent get_Agent() { }

	// RVA: 0x27C5ECC Offset: 0x27C5ECC VA: 0x27C5ECC
	public static ResourceID GetResourceID() { }

	// RVA: 0x27C5F80 Offset: 0x27C5F80 VA: 0x27C5F80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27C64BC Offset: 0x27C64BC VA: 0x27C64BC Slot: 56
	public virtual void SetViewData(string title, string entityType, SceneEditObjectBase objectBase, string tips) { }

	// RVA: 0x27C90C0 Offset: 0x27C90C0 VA: 0x27C90C0 Slot: 57
	public virtual bool IsEmptyInspectorComp() { }

	// RVA: 0x27C91D8 Offset: 0x27C91D8 VA: 0x27C91D8
	private void OnCollapseBtnClick() { }

	// RVA: 0x27C9554 Offset: 0x27C9554 VA: 0x27C9554
	private void OnMoreBtnClick() { }

	// RVA: 0x27C9630 Offset: 0x27C9630 VA: 0x27C9630
	private void OnCloseMoreBtnClick() { }

	// RVA: 0x27C96A4 Offset: 0x27C96A4 VA: 0x27C96A4
	private void OnAttributeBtnClick() { }

	// RVA: 0x27C9838 Offset: 0x27C9838 VA: 0x27C9838
	private void OnRemoveBtnClick() { }

	// RVA: 0x27C9A44 Offset: 0x27C9A44 VA: 0x27C9A44 Slot: 58
	protected virtual void TriggerRefreshAllAttributes() { }

	// RVA: 0x27C9C58 Offset: 0x27C9C58 VA: 0x27C9C58 Slot: 59
	protected virtual bool EnableExpand() { }

	// RVA: 0x27C6E90 Offset: 0x27C6E90 VA: 0x27C6E90
	public void CreateAttributeItemUI(ItemEditAttributeUIData_V2 uiData, int siblingIndex = -1) { }

	// RVA: 0x27C8634 Offset: 0x27C8634 VA: 0x27C8634
	private UISceneEditItemFuncAttributeController CreateFuncAttributeUI(ItemFunctionUIData uidata) { }

	// RVA: 0x27C8B64 Offset: 0x27C8B64 VA: 0x27C8B64
	private void CreateAttributeCustomItemUI(ODCPFJOCICM data, string entityID) { }

	// RVA: 0x27C8904 Offset: 0x27C8904 VA: 0x27C8904
	private void CreateSecondLevelFuncUI() { }

	// RVA: 0x27C9D88 Offset: 0x27C9D88 VA: 0x27C9D88
	private void RefreshFunAttriUI(UiHudSceneeditRefreshFunAttrContext ctx) { }

	// RVA: 0x27C9F84 Offset: 0x27C9F84 VA: 0x27C9F84
	private void OnShowSecondLevelAttributes() { }

	// RVA: 0x27CA0EC Offset: 0x27CA0EC VA: 0x27CA0EC Slot: 60
	public virtual void ReplaceUIByConfig(int startIndex, List<ItemEditAttributeUIData_V2> uidataList, List<HOCIJMPEOIB.BMEFCIDPBFG> secondLevelUIDataList) { }

	// RVA: 0x27CA618 Offset: 0x27CA618 VA: 0x27CA618 Slot: 61
	public virtual void RefreshSingleUIByConfig(ItemEditAttributeUIData_V2 uiData) { }

	// RVA: 0x27CA830 Offset: 0x27CA830 VA: 0x27CA830
	private void OnRefreshAttributeUI() { }

	// RVA: 0x27C92F0 Offset: 0x27C92F0 VA: 0x27C92F0
	private void RefreshAttributeUI(bool immediate = false) { }

	// RVA: 0x27C8DB0 Offset: 0x27C8DB0 VA: 0x27C8DB0
	private void AdjustMoreBtnsPosition() { }

	// RVA: 0x27CA894 Offset: 0x27CA894 VA: 0x27CA894
	public void SetBtnAttributeActive(bool active) { }

	// RVA: 0x27CAA84 Offset: 0x27CAA84 VA: 0x27CAA84
	public void SetBtnRemoveActive(bool active) { }

	// RVA: 0x27CA900 Offset: 0x27CA900 VA: 0x27CA900
	private void RefreshBtnState() { }

	// RVA: 0x27CAAF0 Offset: 0x27CAAF0 VA: 0x27CAAF0
	public void SetExpandState(bool expand) { }

	// RVA: 0x27CABE8 Offset: 0x27CABE8 VA: 0x27CABE8
	public void SetConflictTip(bool hasConflict, string conflictInfo) { }

	// RVA: 0x27CAD54 Offset: 0x27CAD54 VA: 0x27CAD54
	private void OnConflictTipClick() { }

	// RVA: 0x27CAF60 Offset: 0x27CAF60 VA: 0x27CAF60
	private void OnTipsQuestionMarkClick() { }

	// RVA: 0x27C6D74 Offset: 0x27C6D74 VA: 0x27C6D74
	private void RefreshTips() { }

	// RVA: 0x27CB16C Offset: 0x27CB16C VA: 0x27CB16C
	public void .ctor() { }

	// RVA: 0x27CB364 Offset: 0x27CB364 VA: 0x27CB364
	public void <>iFixBaseProxy_OnUIInit() { }
}
