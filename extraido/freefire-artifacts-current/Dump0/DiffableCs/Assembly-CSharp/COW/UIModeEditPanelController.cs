// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIModeEditPanelController : UIPopupWindowController, IEasyList // TypeDefIndex: 18553
{

	// Fields
	private UIModeEditPanelView m_View; // 0xF0
	private UIModelUGCModeEdit m_Model; // 0xF8
	private UIModelSceneEdit m_ModelSceneEdit; // 0x100
	private List<UIBaseController> m_Components; // 0x108
	private int m_CurrentComponentIndex; // 0x110
	private List<UIModeEditPanelController.TabData> m_TabData; // 0x118
	private float m_Width; // 0x120
	public CFullScreenWindow_VTabsPanelData Data; // 0x128
	public ModeVariables Variables; // 0x130
	private uint m_CurrentSelectedModeWithTemplate; // 0x138
	private bool m_IsFeedBackInCD; // 0x13C

	// Methods

	// RVA: 0x27F7388 Offset: 0x27F7388 VA: 0x27F7388
	public static ResourceID GetResourceID() { }

	// RVA: 0x27F7434 Offset: 0x27F7434 VA: 0x27F7434 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27F7E60 Offset: 0x27F7E60 VA: 0x27F7E60 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x27F7C10 Offset: 0x27F7C10 VA: 0x27F7C10
	private void CalCurrentSelectedModeWithTemplate() { }

	// RVA: 0x27F7F98 Offset: 0x27F7F98 VA: 0x27F7F98 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x27F6AA4 Offset: 0x27F6AA4 VA: 0x27F6AA4
	public void SetViewData(CFullScreenWindow_VTabsPanelData data, ModeVariables variables) { }

	// RVA: 0x27F85F0 Offset: 0x27F85F0 VA: 0x27F85F0 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x27F865C Offset: 0x27F865C VA: 0x27F865C
	public void ResetVariable() { }

	// RVA: 0x27F81D4 Offset: 0x27F81D4 VA: 0x27F81D4
	private void BuildChildComponent(Transform container, IModeEditComponentData data) { }

	// RVA: 0x27F8844 Offset: 0x27F8844 VA: 0x27F8844
	private void OnSelectTab(UiModeeditSelectTabContext param) { }

	// RVA: 0x27F8A60 Offset: 0x27F8A60 VA: 0x27F8A60
	private void OnItemIndexChanged() { }

	// RVA: 0x27F8C48 Offset: 0x27F8C48 VA: 0x27F8C48
	public void TrySelectTabByLocKey(string key) { }

	// RVA: 0x27F8DA8 Offset: 0x27F8DA8 VA: 0x27F8DA8
	public void Jump2TargetCtrl(int id) { }

	// RVA: 0x27F906C Offset: 0x27F906C VA: 0x27F906C
	public void Jump2TargetShop(string shopID) { }

	// RVA: 0x27F92C0 Offset: 0x27F92C0 VA: 0x27F92C0
	private void OnCloseBtnClick() { }

	// RVA: 0x27F86BC Offset: 0x27F86BC VA: 0x27F86BC
	private void OnBtnResetClick() { }

	// RVA: 0x27F9344 Offset: 0x27F9344 VA: 0x27F9344
	private void OnBtnHelpClick() { }

	// RVA: 0x27F9484 Offset: 0x27F9484 VA: 0x27F9484
	private void OnBtnSwitchModeClick() { }

	// RVA: 0x27F9718 Offset: 0x27F9718 VA: 0x27F9718
	private void OnDirectSaveAsToEmptySlot() { }

	// RVA: 0x27F985C Offset: 0x27F985C VA: 0x27F985C
	private void SwitchEditingToNewSlot(uint destSlotId) { }

	// RVA: 0x27F99C8 Offset: 0x27F99C8 VA: 0x27F99C8
	private void OnFeedBackBtnClick() { }

	// RVA: 0x27F7A08 Offset: 0x27F7A08 VA: 0x27F7A08
	public void RefreshFeedBackBtn() { }

	// RVA: 0x27F9E7C Offset: 0x27F9E7C VA: 0x27F9E7C
	private void OnBtnOKClick() { }

	// RVA: 0x27F9F8C Offset: 0x27F9F8C VA: 0x27F9F8C
	private bool CheckFullCustomVariableValid() { }

	// RVA: 0x27FA304 Offset: 0x27FA304 VA: 0x27FA304 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x27FA3E4 Offset: 0x27FA3E4 VA: 0x27FA3E4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x27FA454 Offset: 0x27FA454 VA: 0x27FA454 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x27FA4C0 Offset: 0x27FA4C0 VA: 0x27FA4C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27FA5A0 Offset: 0x27FA5A0 VA: 0x27FA5A0
	private void <OnBtnSwitchModeClick>b__29_0(WorkshopCreateNewConfigData value) { }

	[CompilerGenerated]
	// RVA: 0x27FA6A8 Offset: 0x27FA6A8 VA: 0x27FA6A8
	private void <OnDirectSaveAsToEmptySlot>b__30_0(bool success, uint destSlotId) { }

	// RVA: 0x27FA6B8 Offset: 0x27FA6B8 VA: 0x27FA6B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27FA6C0 Offset: 0x27FA6C0 VA: 0x27FA6C0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x27FA6C8 Offset: 0x27FA6C8 VA: 0x27FA6C8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27FA6D0 Offset: 0x27FA6D0 VA: 0x27FA6D0
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x27FA6D8 Offset: 0x27FA6D8 VA: 0x27FA6D8
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabData : IEventContext // TypeDefIndex: 18551
{

	// Fields
	public string Label; // 0x10
	public int Index; // 0x18
	public bool enabled; // 0x1C

	// Methods

	// RVA: 0x27FA6E0 Offset: 0x27FA6E0 VA: 0x27FA6E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 18552
{

	// Fields
	public string key; // 0x10

	// Methods

	// RVA: 0x27FA6E8 Offset: 0x27FA6E8 VA: 0x27FA6E8
	public void .ctor() { }

	// RVA: 0x27FA6F0 Offset: 0x27FA6F0 VA: 0x27FA6F0
	internal bool <TrySelectTabByLocKey>b__0(UIModeEditPanelController.TabData e) { }
}
