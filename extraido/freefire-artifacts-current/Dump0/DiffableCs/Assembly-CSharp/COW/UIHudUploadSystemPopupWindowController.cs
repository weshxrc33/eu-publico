// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUploadSystemPopupWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22237
{

	// Fields
	private UIHudUploadSystemPopupWindowView m_View; // 0xF0
	private List<string> m_HudNameList; // 0xF8
	private int m_CurrentSelectedToggleIdx; // 0x100
	private uint m_TotalToggleCount; // 0x104
	private Coroutine m_ShowPreviewCoroutine; // 0x108
	private UIModelCheckNameValid m_ModelCheckNameValid; // 0x110
	private UIModelSetting m_ModelSetting; // 0x118
	private UIModelKolHud m_ModelKolHud; // 0x120
	private List<HudUploadToggle> m_Toggles; // 0x128
	private bool m_HasDescEverGotFocus; // 0x130
	private UIHudSelectTagPopupController m_HudSelectTagPopupCtrl; // 0x138
	private List<UIHudUploadTagController> m_HudUploadTagControllerList; // 0x140
	private UIKolHudFastPreviewController m_SelectedPreviewCtrl; // 0x148
	private List<string> m_PublishDisableReasonKeyList; // 0x150
	private List<int> m_PublishDisableReasonList; // 0x158
	private UIHudUploadSystemPopupWindowController.EPublishSource m_PublishSource; // 0x160

	// Methods

	// RVA: 0x39C9188 Offset: 0x39C9188 VA: 0x39C9188
	public static ResourceID GetResourceID() { }

	// RVA: 0x39C923C Offset: 0x39C923C VA: 0x39C923C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39CA018 Offset: 0x39CA018 VA: 0x39CA018 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39CA188 Offset: 0x39CA188 VA: 0x39CA188 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x39CA1EC Offset: 0x39CA1EC VA: 0x39CA1EC
	public void SetViewData() { }

	// RVA: 0x39CA730 Offset: 0x39CA730 VA: 0x39CA730
	private void OnCloseBtnClick() { }

	// RVA: 0x39CAD34 Offset: 0x39CAD34 VA: 0x39CAD34
	private void OnCancelPublishBtnClick() { }

	// RVA: 0x39CA79C Offset: 0x39CA79C VA: 0x39CA79C
	private void SecondConfirm(bool isClose, int curToggleIdx, int targetToggleIdx = -1) { }

	// RVA: 0x39CA2CC Offset: 0x39CA2CC VA: 0x39CA2CC
	private void GenerateToggleData() { }

	// RVA: 0x39CAEC4 Offset: 0x39CAEC4 VA: 0x39CAEC4
	private void InitToggleLength() { }

	// RVA: 0x39CB0C4 Offset: 0x39CB0C4 VA: 0x39CB0C4
	private HudUploadToggle CreateToggleByIdx(int toggleIdx) { }

	// RVA: 0x39CB390 Offset: 0x39CB390 VA: 0x39CB390
	private void OnToggleClick(int toggleIdx) { }

	// RVA: 0x39CADA8 Offset: 0x39CADA8 VA: 0x39CADA8
	private void OnToggleSwitchSucc(int toggleIdx) { }

	// RVA: 0x39CB614 Offset: 0x39CB614 VA: 0x39CB614
	private void OnToggleSwitchCancel() { }

	[IteratorStateMachine]
	// RVA: 0x39CB2DC Offset: 0x39CB2DC VA: 0x39CB2DC
	private IEnumerator ShowDefaultPreview() { }

	// RVA: 0x39CB430 Offset: 0x39CB430 VA: 0x39CB430
	private void RefreshPanelData(int toggleIdx) { }

	// RVA: 0x39CC0FC Offset: 0x39CC0FC VA: 0x39CC0FC
	private void RefreshHudNameInput(int toggleIdx) { }

	// RVA: 0x39CC470 Offset: 0x39CC470 VA: 0x39CC470
	private void RefreshDescriptionInput(int toggleIdx) { }

	// RVA: 0x39CC550 Offset: 0x39CC550 VA: 0x39CC550
	private void RefreshLikeCntLabel(int toggleIdx) { }

	// RVA: 0x39CB6DC Offset: 0x39CB6DC VA: 0x39CB6DC
	private void RefreshSelectedPreview(int toggleIdx) { }

	// RVA: 0x39CB980 Offset: 0x39CB980 VA: 0x39CB980
	private void RefreshEditState(int toggleIdx) { }

	// RVA: 0x39CBDB8 Offset: 0x39CBDB8 VA: 0x39CBDB8
	private void RefreshNormalState(int toggleIdx) { }

	// RVA: 0x39CC644 Offset: 0x39CC644 VA: 0x39CC644
	private void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x39CCB08 Offset: 0x39CCB08 VA: 0x39CCB08
	private void OnTagSelectConfirm() { }

	// RVA: 0x39CC6F4 Offset: 0x39CC6F4 VA: 0x39CC6F4
	private void RefreshTag(int toggleIdx, bool isEditState = true) { }

	// RVA: 0x39CCC28 Offset: 0x39CCC28 VA: 0x39CCC28
	private void ClearHudUploadTagControllers() { }

	// RVA: 0x39CCEA0 Offset: 0x39CCEA0 VA: 0x39CCEA0
	private void OnClickSelectHudBtn() { }

	// RVA: 0x39CD004 Offset: 0x39CD004 VA: 0x39CD004
	private void OnSelectHudFinish(int hudIdx) { }

	// RVA: 0x39CD328 Offset: 0x39CD328 VA: 0x39CD328
	private void ShowPopupMessage(string message) { }

	// RVA: 0x39CD458 Offset: 0x39CD458 VA: 0x39CD458
	private void OnClickEditSensiBtn() { }

	// RVA: 0x39CD5FC Offset: 0x39CD5FC VA: 0x39CD5FC
	private void OnClickShowSensiBtn() { }

	// RVA: 0x39CD7A0 Offset: 0x39CD7A0 VA: 0x39CD7A0
	private void OnClickEditDescBtn() { }

	// RVA: 0x39CCB78 Offset: 0x39CCB78 VA: 0x39CCB78
	private void RefreshPublishBtnState() { }

	// RVA: 0x39CD814 Offset: 0x39CD814 VA: 0x39CD814
	private void OnDescriptionGetFocus() { }

	// RVA: 0x39CD880 Offset: 0x39CD880 VA: 0x39CD880
	private void OnDescriptionLostFocus() { }

	// RVA: 0x39CD978 Offset: 0x39CD978 VA: 0x39CD978
	private void OnClickEditNameButton() { }

	// RVA: 0x39CDAE0 Offset: 0x39CDAE0 VA: 0x39CDAE0
	private void OnClickDisablePublishBtn() { }

	// RVA: 0x39CDC1C Offset: 0x39CDC1C VA: 0x39CDC1C
	private void OnHudUploadEditNameConfirm() { }

	// RVA: 0x39CDC88 Offset: 0x39CDC88 VA: 0x39CDC88
	private void OnClickPublishBtn() { }

	// RVA: 0x39CDCF4 Offset: 0x39CDCF4 VA: 0x39CDCF4
	private void OnPublishSucc() { }

	// RVA: 0x39CDDC4 Offset: 0x39CDDC4 VA: 0x39CDDC4
	private void OnPublishFail() { }

	// RVA: 0x39CDE24 Offset: 0x39CDE24 VA: 0x39CDE24
	private void OnClickSelectHudTagBtn() { }

	// RVA: 0x39CE044 Offset: 0x39CE044 VA: 0x39CE044
	private void OnClickDeleteBtn() { }

	// RVA: 0x39CE370 Offset: 0x39CE370 VA: 0x39CE370
	private void OnClickEditHudBtn() { }

	// RVA: 0x39CE3FC Offset: 0x39CE3FC VA: 0x39CE3FC
	private void OnSetSensitivityFinish() { }

	// RVA: 0x39CE45C Offset: 0x39CE45C VA: 0x39CE45C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x39CE4E8 Offset: 0x39CE4E8 VA: 0x39CE4E8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x39CE650 Offset: 0x39CE650 VA: 0x39CE650
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39CE7E4 Offset: 0x39CE7E4 VA: 0x39CE7E4
	private void <OnClickDeleteBtn>b__59_1() { }

	// RVA: 0x39CE824 Offset: 0x39CE824 VA: 0x39CE824
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39CE82C Offset: 0x39CE82C VA: 0x39CE82C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x39CE834 Offset: 0x39CE834 VA: 0x39CE834
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPublishSource // TypeDefIndex: 22232
{

	// Fields
	public int value__; // 0x0
	public const UIHudUploadSystemPopupWindowController.EPublishSource FromUI = 0;
	public const UIHudUploadSystemPopupWindowController.EPublishSource FromClose = 1;
	public const UIHudUploadSystemPopupWindowController.EPublishSource FromSwitchToggle = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22233
{

	// Fields
	public static readonly UIHudUploadSystemPopupWindowController.<>c <>9; // 0x0
	public static Action <>9__59_0; // 0x8

	// Methods

	// RVA: 0x39CE83C Offset: 0x39CE83C VA: 0x39CE83C
	private static void .cctor() { }

	// RVA: 0x39CE8A0 Offset: 0x39CE8A0 VA: 0x39CE8A0
	public void .ctor() { }

	// RVA: 0x39CE8A8 Offset: 0x39CE8A8 VA: 0x39CE8A8
	internal void <OnClickDeleteBtn>b__59_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 22234
{

	// Fields
	public UIHudUploadSystemPopupWindowController <>4__this; // 0x10
	public bool isClose; // 0x18
	public int targetToggleIdx; // 0x1C

	// Methods

	// RVA: 0x39CAEBC Offset: 0x39CAEBC VA: 0x39CAEBC
	public void .ctor() { }

	// RVA: 0x39CE8AC Offset: 0x39CE8AC VA: 0x39CE8AC
	internal void <SecondConfirm>b__0() { }

	// RVA: 0x39CE910 Offset: 0x39CE910 VA: 0x39CE910
	internal void <SecondConfirm>b__1() { }

	// RVA: 0x39CE934 Offset: 0x39CE934 VA: 0x39CE934
	internal void <SecondConfirm>b__2() { }

	// RVA: 0x39CEA38 Offset: 0x39CEA38 VA: 0x39CEA38
	internal void <SecondConfirm>b__3() { }

	// RVA: 0x39CEA9C Offset: 0x39CEA9C VA: 0x39CEA9C
	internal void <SecondConfirm>b__4() { }

	// RVA: 0x39CEAC0 Offset: 0x39CEAC0 VA: 0x39CEAC0
	internal void <SecondConfirm>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 22235
{

	// Fields
	public UIHudUploadSystemPopupWindowController <>4__this; // 0x10
	public int toggleIdx; // 0x18

	// Methods

	// RVA: 0x39CEAE4 Offset: 0x39CEAE4 VA: 0x39CEAE4
	public void .ctor() { }

	// RVA: 0x39CEAEC Offset: 0x39CEAEC VA: 0x39CEAEC
	internal void <CreateToggleByIdx>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDefaultPreview>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22236
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUploadSystemPopupWindowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39CEB10 Offset: 0x39CEB10 VA: 0x39CEB10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39CEB3C Offset: 0x39CEB3C VA: 0x39CEB3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39CEB40 Offset: 0x39CEB40 VA: 0x39CEB40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39CEBC8 Offset: 0x39CEBC8 VA: 0x39CEBC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39CEBD0 Offset: 0x39CEBD0 VA: 0x39CEBD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39CEC10 Offset: 0x39CEC10 VA: 0x39CEC10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
