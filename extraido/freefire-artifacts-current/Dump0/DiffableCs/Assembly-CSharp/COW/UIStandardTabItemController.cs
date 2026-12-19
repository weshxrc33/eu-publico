// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardTabItemController : UIEasyListItemController // TypeDefIndex: 19245
{

	// Fields
	public const string CLICK_ANIM_NAME = "UIStandardTabItemRemake_Click";
	public const string ENTER_ANIM_NAME = "UIStandardTabItemRemake_In";
	protected UIStandardTabItemView m_View; // 0xC8
	protected StandardTabItemViewData m_Data; // 0xD0
	protected List<UIStandardSubTabItemController> subTabList; // 0xD8
	protected int curSubTabIndex; // 0xE0
	protected int m_MainTabIndex; // 0xE4
	public bool isDrawerOpen; // 0xE8
	public bool isLastUpdateAnim; // 0xE9
	private bool m_NeedToPlayAnim; // 0xEA
	private GameObject m_Selected; // 0xF0
	private GameObject m_UnSelected; // 0xF8
	protected Color unselectArrowColor; // 0x100
	protected Color selectAndFoldedArrowColor; // 0x110
	protected Color selectAndUnfoldedArrowColor; // 0x120
	private List<StandardSubTabItemViewData> m_SubTabDatas; // 0x130
	private Transform m_Container; // 0x138
	private Action m_OnSubTabCreated; // 0x140
	private bool isSelected; // 0x148
	protected bool m_IsAlwaysShowSubItemTab; // 0x149

	// Methods

	// RVA: 0x2B03A4C Offset: 0x2B03A4C VA: 0x2B03A4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B03AF8 Offset: 0x2B03AF8 VA: 0x2B03AF8
	public void SetLastUpdateAnimFlag(bool flag) { }

	// RVA: 0x2B03B58 Offset: 0x2B03B58 VA: 0x2B03B58
	private void Update() { }

	// RVA: 0x2B03CF4 Offset: 0x2B03CF4 VA: 0x2B03CF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B03FDC Offset: 0x2B03FDC VA: 0x2B03FDC
	private void OnButtonClick() { }

	// RVA: 0x2B04060 Offset: 0x2B04060 VA: 0x2B04060 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2B04468 Offset: 0x2B04468 VA: 0x2B04468
	public void SetFixRectState(bool value) { }

	// RVA: 0x2B044DC Offset: 0x2B044DC VA: 0x2B044DC Slot: 64
	public virtual void CheckTagState() { }

	// RVA: 0x2B043B8 Offset: 0x2B043B8 VA: 0x2B043B8
	protected void UpdateArrowState(bool value) { }

	// RVA: 0x2B04750 Offset: 0x2B04750 VA: 0x2B04750
	public void SetSubTabData(List<StandardSubTabItemViewData> subTabDatas, Transform container) { }

	// RVA: 0x2B04800 Offset: 0x2B04800 VA: 0x2B04800
	public void CreateSubTabByDataList() { }

	// RVA: 0x2B05174 Offset: 0x2B05174 VA: 0x2B05174 Slot: 65
	protected virtual UIStandardSubTabItemController CreateSubTabItem(Transform container, bool isLastSubTab) { }

	// RVA: 0x2B04B28 Offset: 0x2B04B28 VA: 0x2B04B28
	private void UpdateSubTabState(bool value) { }

	// RVA: 0x2B04E88 Offset: 0x2B04E88 VA: 0x2B04E88
	private void InitAlwaysShowSubItemView() { }

	// RVA: 0x2B05294 Offset: 0x2B05294 VA: 0x2B05294 Slot: 66
	protected virtual void UpdateExtraSubTabView(bool value) { }

	// RVA: 0x2B00C0C Offset: 0x2B00C0C VA: 0x2B00C0C
	public void SelectSubTabByIndex(int index) { }

	// RVA: 0x2B052F0 Offset: 0x2B052F0 VA: 0x2B052F0
	public void SetSubTabLockState(int index, bool isLock) { }

	// RVA: 0x2B0562C Offset: 0x2B0562C VA: 0x2B0562C
	public bool GetSubTabItemController(int index, ref UIStandardSubTabItemController ret) { }

	// RVA: 0x2B0558C Offset: 0x2B0558C VA: 0x2B0558C
	public bool NeedCreateSubTab() { }

	// RVA: 0x2B05734 Offset: 0x2B05734 VA: 0x2B05734 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2B059B4 Offset: 0x2B059B4 VA: 0x2B059B4 Slot: 67
	public virtual void CheckTipButton() { }

	// RVA: 0x2B05A9C Offset: 0x2B05A9C VA: 0x2B05A9C
	public void CheckSubTabTipsButton(int subTabIndex) { }

	// RVA: 0x2B05D44 Offset: 0x2B05D44 VA: 0x2B05D44 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2B05DF4 Offset: 0x2B05DF4 VA: 0x2B05DF4
	public UIButton GetButtonForGuide() { }

	// RVA: 0x2B05E5C Offset: 0x2B05E5C VA: 0x2B05E5C Slot: 68
	protected virtual void PlayDoubleExpAnim() { }

	// RVA: 0x2B05EB0 Offset: 0x2B05EB0 VA: 0x2B05EB0
	public UIWidget GetWidgetForGuide() { }

	// RVA: 0x2B05F18 Offset: 0x2B05F18 VA: 0x2B05F18
	public void InitDrawerTabItem() { }

	// RVA: 0x2B060B8 Offset: 0x2B060B8 VA: 0x2B060B8
	public void ClickGuideToInvokeButton() { }

	// RVA: 0x2B061BC Offset: 0x2B061BC VA: 0x2B061BC Slot: 69
	public virtual void UpdateSelectState(bool isSelect, bool needUpdateSubTabState = true) { }

	// RVA: 0x2B00B00 Offset: 0x2B00B00 VA: 0x2B00B00
	public bool CanClick() { }

	// RVA: 0x2B06408 Offset: 0x2B06408 VA: 0x2B06408
	public void ExecuteBtnTabItemClick() { }

	// RVA: 0x2B06518 Offset: 0x2B06518 VA: 0x2B06518
	private bool CheckCurSubTabCanClick() { }

	// RVA: 0x2B06634 Offset: 0x2B06634 VA: 0x2B06634
	public int GetFirstCanClickTab() { }

	// RVA: 0x2B06134 Offset: 0x2B06134 VA: 0x2B06134
	private void SelectCurSubTabItem() { }

	// RVA: 0x2B067B0 Offset: 0x2B067B0 VA: 0x2B067B0 Slot: 70
	protected virtual void OnDrawerTabItemSelect() { }

	// RVA: 0x2B00DC4 Offset: 0x2B00DC4 VA: 0x2B00DC4
	public void SelectCurTabItemWhenSelectSubTab() { }

	// RVA: 0x2B06884 Offset: 0x2B06884 VA: 0x2B06884
	public bool IsNoSubTabItem() { }

	// RVA: 0x2B068EC Offset: 0x2B068EC VA: 0x2B068EC
	public int GetTabCount() { }

	// RVA: 0x2B06A00 Offset: 0x2B06A00 VA: 0x2B06A00
	public void UpdateLabelText(string text) { }

	// RVA: 0x2B06AB4 Offset: 0x2B06AB4 VA: 0x2B06AB4 Slot: 71
	protected virtual void PlayTabItemClickAnimation() { }

	// RVA: 0x2B06BAC Offset: 0x2B06BAC VA: 0x2B06BAC Slot: 72
	protected virtual bool HasClickAnim() { }

	// RVA: 0x2B06C04 Offset: 0x2B06C04 VA: 0x2B06C04
	public int GetCurSubTabIndex() { }

	// RVA: 0x2B06C64 Offset: 0x2B06C64 VA: 0x2B06C64
	public object GetItemExtrapara() { }

	// RVA: 0x2B06CC4 Offset: 0x2B06CC4 VA: 0x2B06CC4 Slot: 73
	public virtual void SetCountDownContainer() { }

	// RVA: 0x2B06D20 Offset: 0x2B06D20 VA: 0x2B06D20
	public void StopClickAnimation() { }

	// RVA: 0x2B06E04 Offset: 0x2B06E04 VA: 0x2B06E04 Slot: 74
	protected virtual string GetClickAniName() { }

	// RVA: 0x2B06E84 Offset: 0x2B06E84 VA: 0x2B06E84
	public bool IsSelected() { }

	// RVA: 0x2B06EE4 Offset: 0x2B06EE4 VA: 0x2B06EE4
	public void .ctor() { }

	// RVA: 0x2B06F04 Offset: 0x2B06F04 VA: 0x2B06F04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B06F0C Offset: 0x2B06F0C VA: 0x2B06F0C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2B06F14 Offset: 0x2B06F14 VA: 0x2B06F14
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 19243
{

	// Fields
	public UIStandardTabItemController <>4__this; // 0x10
	public int index; // 0x18
	public bool isLock; // 0x1C

	// Methods

	// RVA: 0x2B05584 Offset: 0x2B05584 VA: 0x2B05584
	public void .ctor() { }

	// RVA: 0x2B06F1C Offset: 0x2B06F1C VA: 0x2B06F1C
	internal void <SetSubTabLockState>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 19244
{

	// Fields
	public UIStandardTabItemController <>4__this; // 0x10
	public int subTabIndex; // 0x18

	// Methods

	// RVA: 0x2B05D3C Offset: 0x2B05D3C VA: 0x2B05D3C
	public void .ctor() { }

	// RVA: 0x2B06FEC Offset: 0x2B06FEC VA: 0x2B06FEC
	internal void <CheckSubTabTipsButton>b__0() { }
}
