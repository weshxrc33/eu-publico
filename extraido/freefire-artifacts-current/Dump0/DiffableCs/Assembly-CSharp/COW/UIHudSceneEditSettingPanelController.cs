// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditSettingPanelController : UIBaseController // TypeDefIndex: 18813
{

	// Fields
	private bool m_isShow; // 0xAA
	private UIModelUGCModeEdit m_Model; // 0xB0
	private BNOIPMIBMLF m_Game; // 0xB8
	private UISceneEditGameScene m_Scene; // 0xC0
	private UIHudSceneEditSettingPanelView m_View; // 0xC8
	private uint m_DelayCall; // 0xD0
	private uint m_CurrentSelectedModeWithTemplate; // 0xD4
	private List<UIBaseController> m_ModeSettingController; // 0xD8
	private Dictionary<int, UIRuleUnionSettingController> m_DictUnionCtrls; // 0xE0
	private SceneEditAgent m_Agent; // 0xE8
	private bool m_IsInAutoSaving; // 0xF0
	private UIHudAutoSavePopupController m_AutoSavePopupCtrl; // 0xF8
	private UIHudSceneEditUnionSettingController m_GridCtrl; // 0x100
	private UIPopMenuSmallControler m_EditGraphCtrl; // 0x108
	private List<PopMenuData> m_EditGraphDataList; // 0x110
	private Dictionary<string, string> m_GraphPopMap; // 0x118
	private string m_SelectedGraph; // 0x120
	private List<string> m_AutoSaveDropDownNames; // 0x128
	[AutoBindVariable]
	private UIVariable var_CurrentGridGranList; // 0x130
	[AutoBindVariable]
	private UIVariable var_CurrentGridGranID; // 0x138
	[AutoBindVariable]
	private UIVariable var_CurrentGridGranShow; // 0x140
	private List<float> m_CurrentGridGranIDList; // 0x148
	[AutoBindVariable]
	private UIVariable var_CurrentAutoSaveTimeList; // 0x150
	[AutoBindVariable]
	private UIVariable var_CurrentAutoSaveTimeID; // 0x158
	[AutoBindVariable]
	private UIVariable var_CurrentAutoSaveTimeShow; // 0x160
	private uint m_delayCallId; // 0x168
	private List<int> m_delayTimeList; // 0x170

	// Properties
	private SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x28F3390 Offset: 0x28F3390 VA: 0x28F3390
	private SceneEditAgent get_Agent() { }

	// RVA: 0x28F34A0 Offset: 0x28F34A0 VA: 0x28F34A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x28F354C Offset: 0x28F354C VA: 0x28F354C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28F48C8 Offset: 0x28F48C8 VA: 0x28F48C8
	private void InitUIGridSettings() { }

	// RVA: 0x28F5D84 Offset: 0x28F5D84 VA: 0x28F5D84
	private void RefreshCustomModeSetting() { }

	// RVA: 0x28F6050 Offset: 0x28F6050 VA: 0x28F6050
	private UIBaseController BuildChildComponent(Transform container, IModeEditComponentData data, int width, int index) { }

	// RVA: 0x28F672C Offset: 0x28F672C VA: 0x28F672C
	private void Reposition() { }

	// RVA: 0x28F67A0 Offset: 0x28F67A0 VA: 0x28F67A0
	private void SaveVariables() { }

	// RVA: 0x28F6974 Offset: 0x28F6974 VA: 0x28F6974
	private bool CheckFullCustomVariableValid() { }

	// RVA: 0x28F4544 Offset: 0x28F4544 VA: 0x28F4544
	private bool CheckShowWebTutorial() { }

	// RVA: 0x28F6D0C Offset: 0x28F6D0C VA: 0x28F6D0C
	private void ShowPointDragTips() { }

	// RVA: 0x28F6F0C Offset: 0x28F6F0C VA: 0x28F6F0C
	private void OnSliderDragFinished() { }

	// RVA: 0x28F6FF4 Offset: 0x28F6FF4 VA: 0x28F6FF4
	private void OnSliderDragStart() { }

	// RVA: 0x28F70DC Offset: 0x28F70DC VA: 0x28F70DC
	private void OnClickToHide(List<GameObject> hits) { }

	// RVA: 0x28F74B4 Offset: 0x28F74B4 VA: 0x28F74B4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x28F7630 Offset: 0x28F7630 VA: 0x28F7630 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x28F4638 Offset: 0x28F4638 VA: 0x28F4638
	public void InitPopMenu() { }

	// RVA: 0x28F7784 Offset: 0x28F7784 VA: 0x28F7784
	public void GenerateEditGraphList() { }

	// RVA: 0x28F7B44 Offset: 0x28F7B44 VA: 0x28F7B44
	private void Tutorial() { }

	// RVA: 0x28F7C30 Offset: 0x28F7C30 VA: 0x28F7C30
	private void OnGraphSelect(object obj) { }

	// RVA: 0x28F7D6C Offset: 0x28F7D6C VA: 0x28F7D6C
	public void OnGraphEditBtnClick() { }

	// RVA: 0x28F7FB4 Offset: 0x28F7FB4 VA: 0x28F7FB4
	private void OnShopEditBtnClick() { }

	// RVA: 0x28F80F0 Offset: 0x28F80F0 VA: 0x28F80F0
	private void OnBtnSwitchModeClick() { }

	// RVA: 0x28F8404 Offset: 0x28F8404 VA: 0x28F8404
	private void OnDirectSaveAsToEmptySlot(UIModelSceneEdit model) { }

	// RVA: 0x28F85A8 Offset: 0x28F85A8 VA: 0x28F85A8
	private void SwitchEditingToNewSlot(UIModelSceneEdit model, uint destSlotId) { }

	// RVA: 0x28F8750 Offset: 0x28F8750 VA: 0x28F8750
	private void OnBtnHudDescClick() { }

	// RVA: 0x28F89DC Offset: 0x28F89DC VA: 0x28F89DC
	private void OnBtnAIAssitClick() { }

	// RVA: 0x28F8B90 Offset: 0x28F8B90 VA: 0x28F8B90
	private void OnGridSettingChanged(bool isOn) { }

	// RVA: 0x28F8C7C Offset: 0x28F8C7C VA: 0x28F8C7C
	private void RefreshToggleGrid(bool isOn) { }

	// RVA: 0x28F8EA4 Offset: 0x28F8EA4 VA: 0x28F8EA4
	private void OnBtnGripSnapClick() { }

	// RVA: 0x28F8F3C Offset: 0x28F8F3C VA: 0x28F8F3C
	private void RefreshToggleGridSnap(bool isOn) { }

	// RVA: 0x28F90A4 Offset: 0x28F90A4 VA: 0x28F90A4
	private void OnBtnFriendGroupInvitationClick() { }

	// RVA: 0x28F91D4 Offset: 0x28F91D4 VA: 0x28F91D4
	private void OnBtnDepthMapModeClick() { }

	// RVA: 0x28F926C Offset: 0x28F926C VA: 0x28F926C
	private void RefreshBtnDepthMapMode(bool isOn) { }

	// RVA: 0x28F4BEC Offset: 0x28F4BEC VA: 0x28F4BEC
	private void ResetUIState() { }

	// RVA: 0x28F93E8 Offset: 0x28F93E8 VA: 0x28F93E8
	private void ShowPanel() { }

	// RVA: 0x28F7300 Offset: 0x28F7300 VA: 0x28F7300
	private void HidePanel() { }

	// RVA: 0x28F9788 Offset: 0x28F9788 VA: 0x28F9788
	private void ShowTip(string key) { }

	// RVA: 0x28F99B4 Offset: 0x28F99B4 VA: 0x28F99B4
	private void OnTemplateChange() { }

	// RVA: 0x28F9550 Offset: 0x28F9550 VA: 0x28F9550
	private void UpdateModeRelated() { }

	// RVA: 0x28F9A1C Offset: 0x28F9A1C VA: 0x28F9A1C
	private void OpenClearSceneWindow() { }

	// RVA: 0x28F9BF8 Offset: 0x28F9BF8 VA: 0x28F9BF8
	private void OpenClearSceneConfirmWindow() { }

	// RVA: 0x28FA010 Offset: 0x28FA010 VA: 0x28FA010
	private void OpenModeSettingWindow() { }

	// RVA: 0x28F88CC Offset: 0x28F88CC VA: 0x28F88CC
	private void PlayToggleAudio() { }

	// RVA: 0x28FA158 Offset: 0x28FA158 VA: 0x28FA158
	private void OnSliderChanged() { }

	// RVA: 0x28FA478 Offset: 0x28FA478 VA: 0x28FA478
	private void OnSliderInputSubmit() { }

	// RVA: 0x28FA6DC Offset: 0x28FA6DC VA: 0x28FA6DC
	private void OnToggleEditMode(UIToggleButton selectBtn) { }

	// RVA: 0x28FA838 Offset: 0x28FA838 VA: 0x28FA838
	private void OnToggleSetUp(UIToggleButton selectBtn) { }

	// RVA: 0x28FAA48 Offset: 0x28FAA48 VA: 0x28FAA48
	private void OnModeSettingVarCtrlJump(UGCSetParamData ctx) { }

	[IteratorStateMachine]
	// RVA: 0x28FAD0C Offset: 0x28FAD0C VA: 0x28FAD0C
	private IEnumerator Jump2TargetCtrl(GameObject targetObj, UIWidget targetWidget) { }

	// RVA: 0x28FAE24 Offset: 0x28FAE24 VA: 0x28FAE24
	private void OnEditValueModify(int id, string text1) { }

	[AutoBindEvent]
	// RVA: 0x28FB4F8 Offset: 0x28FB4F8 VA: 0x28FB4F8
	private void event_OnSelectGridGran(object[] args) { }

	// RVA: 0x28F52C0 Offset: 0x28F52C0 VA: 0x28F52C0
	private void RefreshGridGranList() { }

	[AutoBindEvent]
	// RVA: 0x28FB704 Offset: 0x28FB704 VA: 0x28FB704
	private void event_OnSelectAutoSaveTime(object[] args) { }

	// RVA: 0x28FB98C Offset: 0x28FB98C VA: 0x28FB98C
	private void StopAutoSave() { }

	// RVA: 0x28F5850 Offset: 0x28F5850 VA: 0x28F5850
	private void RefreshAutoSaveTimeList() { }

	// RVA: 0x28FBA48 Offset: 0x28FBA48 VA: 0x28FBA48
	private void ResetAutoSaveTimer() { }

	// RVA: 0x28FBC10 Offset: 0x28FBC10 VA: 0x28FBC10
	private void ExportAllDataAndSave() { }

	// RVA: 0x28FBE48 Offset: 0x28FBE48 VA: 0x28FBE48
	private void ShowAutoSavePopup() { }

	// RVA: 0x28FC0D8 Offset: 0x28FC0D8 VA: 0x28FC0D8
	private void HideAutoSavePopup() { }

	// RVA: 0x28FC1C4 Offset: 0x28FC1C4 VA: 0x28FC1C4
	private void OnReturnToLobby(ReturnToLobbyContext ctx) { }

	// RVA: 0x28FC2BC Offset: 0x28FC2BC VA: 0x28FC2BC
	private void OnManuallySave() { }

	// RVA: 0x28FC31C Offset: 0x28FC31C VA: 0x28FC31C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28FCA90 Offset: 0x28FCA90 VA: 0x28FCA90
	private void <OnUIInit>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x28FCAE8 Offset: 0x28FCAE8 VA: 0x28FCAE8
	private void <OnUIInit>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x28FCB40 Offset: 0x28FCB40 VA: 0x28FCB40
	private void <OnUIInit>b__21_2() { }

	[CompilerGenerated]
	// RVA: 0x28FCB44 Offset: 0x28FCB44 VA: 0x28FCB44
	private void <OnUIInit>b__21_3(UiHudSceneeditSceneRefreshContext args) { }

	[CompilerGenerated]
	// RVA: 0x28FCB48 Offset: 0x28FCB48 VA: 0x28FCB48
	private void <OnUIInit>b__21_4(UiHudUgcModeOrTemplateChangedContext ctx) { }

	[CompilerGenerated]
	// RVA: 0x28FCBB0 Offset: 0x28FCBB0 VA: 0x28FCBB0
	private void <ShowPanel>b__54_0() { }

	// RVA: 0x28FCC30 Offset: 0x28FCC30 VA: 0x28FCC30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28FCC38 Offset: 0x28FCC38 VA: 0x28FCC38
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x28FCC40 Offset: 0x28FCC40 VA: 0x28FCC40
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 18808
{

	// Fields
	public UIModelSceneEdit model; // 0x10
	public UIHudSceneEditSettingPanelController <>4__this; // 0x18

	// Methods

	// RVA: 0x28F83FC Offset: 0x28F83FC VA: 0x28F83FC
	public void .ctor() { }

	// RVA: 0x28FCC48 Offset: 0x28FCC48 VA: 0x28FCC48
	internal void <OnBtnSwitchModeClick>b__0(WorkshopCreateNewConfigData value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 18809
{

	// Fields
	public UIHudSceneEditSettingPanelController <>4__this; // 0x10
	public UIModelSceneEdit model; // 0x18

	// Methods

	// RVA: 0x28F85A0 Offset: 0x28F85A0 VA: 0x28F85A0
	public void .ctor() { }

	// RVA: 0x28FCD58 Offset: 0x28FCD58 VA: 0x28FCD58
	internal void <OnDirectSaveAsToEmptySlot>b__0(bool success, uint destSlotId) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 18810
{

	// Fields
	public BNOIPMIBMLF game; // 0x10
	public UIHudSceneEditSettingPanelController <>4__this; // 0x18

	// Methods

	// RVA: 0x28FA008 Offset: 0x28FA008 VA: 0x28FA008
	public void .ctor() { }

	// RVA: 0x28FCD80 Offset: 0x28FCD80 VA: 0x28FCD80
	internal void <OpenClearSceneConfirmWindow>b__0() { }

	// RVA: 0x28FCE70 Offset: 0x28FCE70 VA: 0x28FCE70
	internal void <OpenClearSceneConfirmWindow>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 18811
{

	// Fields
	public UIHudSceneEditSettingPanelController <>4__this; // 0x10
	public UIModelSceneEdit m_ModelSceneEdit; // 0x18

	// Methods

	// RVA: 0x28FBE40 Offset: 0x28FBE40 VA: 0x28FBE40
	public void .ctor() { }

	// RVA: 0x28FCEA4 Offset: 0x28FCEA4 VA: 0x28FCEA4
	internal void <ExportAllDataAndSave>b__0(bool result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Jump2TargetCtrl>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18812
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject targetObj; // 0x20
	public UIWidget targetWidget; // 0x28
	public UIHudSceneEditSettingPanelController <>4__this; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x28FADF8 Offset: 0x28FADF8 VA: 0x28FADF8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x28FD0A4 Offset: 0x28FD0A4 VA: 0x28FD0A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x28FD0A8 Offset: 0x28FD0A8 VA: 0x28FD0A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x28FD3D0 Offset: 0x28FD3D0 VA: 0x28FD3D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x28FD3D8 Offset: 0x28FD3D8 VA: 0x28FD3D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x28FD418 Offset: 0x28FD418 VA: 0x28FD418 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
