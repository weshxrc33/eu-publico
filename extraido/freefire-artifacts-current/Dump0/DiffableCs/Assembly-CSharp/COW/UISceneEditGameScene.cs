// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISceneEditGameScene : UIInGameScene // TypeDefIndex: 27731
{

	// Fields
	private UIHudSceneEditConfirmWndController uiSceneEditConfirmWnd; // 0x1160
	private BNOIPMIBMLF m_Game; // 0x1168
	private UIHudWorkshopPhotographModeController m_PhotoCtrl; // 0x1170
	private UIHudBtnWorkshopPhotographController m_PhotoBtnCtrl; // 0x1178
	public UIHudSceneEditCameraHeightController CameraHeightCtrl; // 0x1180
	public UIHudSceneEditAdjustFloorPlaneController FloorCtrl; // 0x1188
	public UIHudSceneEditMorePanelController MorePanelCtrl; // 0x1190
	private UIHudSceneEditFuncAttributeSettingController m_FuncAttributeSettingCtrl; // 0x1198
	private UIHudEntityGetterController m_EntityGetter; // 0x11A0
	private UISceneEditInstanceGroupSwitchController m_GroupSwitchCtrl; // 0x11A8
	private UIHudSceneEditItemAdjustSimplePanelController m_ItemAdjustSimplePanelCtrl; // 0x11B0
	public UIHudSceneEditTransformGizmoController m_TransformGizmoCtrl; // 0x11B8
	public UIHudSceneEditPaintPanelController PaintPanelCtrl; // 0x11C0
	public UIHudSceneEditPaintModeController PaintModePickCtrl; // 0x11C8
	public UIHudNewSceneEditItemPanelController ItemPanelCtrl; // 0x11D0
	public UIHudMovingJoystickController MovingJoystickController; // 0x11D8
	public UIHudSceneEditLeftOptionController SceneEditLeftOptionController; // 0x11E0
	public UIHudSceneEditFPVController SceneEditFPVController; // 0x11E8
	private UIHudResourceShopController m_ResourceShopController; // 0x11F0
	public UIHUDAIChatParentController AIChatParentController; // 0x11F8
	public UIHudSceneEditItemGenController ItemGenController; // 0x1200
	public UIHudSceneEditFrameController FrameController; // 0x1208
	private UIHudSceneEditInspectorController m_InspectorController; // 0x1210

	// Properties
	private SceneEditAgent m_Agent { get; }

	// Methods

	// RVA: 0x4F119F4 Offset: 0x4F119F4 VA: 0x4F119F4
	private SceneEditAgent get_m_Agent() { }

	[IteratorStateMachine]
	// RVA: 0x4F11A9C Offset: 0x4F11A9C VA: 0x4F11A9C Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F11B78 Offset: 0x4F11B78 VA: 0x4F11B78 Slot: 12
	protected override void OnInit() { }

	// RVA: 0x4F11D60 Offset: 0x4F11D60 VA: 0x4F11D60 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F12564 Offset: 0x4F12564 VA: 0x4F12564 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F12DBC Offset: 0x4F12DBC VA: 0x4F12DBC Slot: 16
	protected override bool OnCheckGroupNtf() { }

	// RVA: 0x4F12E18 Offset: 0x4F12E18 VA: 0x4F12E18
	private bool OnEscapeClick() { }

	// RVA: 0x4F12F48 Offset: 0x4F12F48 VA: 0x4F12F48
	private void OnHandleConfirmWnd(UiHudSceneeditConfirmWndContext ctx) { }

	// RVA: 0x4F13430 Offset: 0x4F13430 VA: 0x4F13430
	private void OnHandleHttpRequestError(string errorMessage) { }

	// RVA: 0x4F13570 Offset: 0x4F13570 VA: 0x4F13570
	private void OnTakingPhoto(bool bStart) { }

	// RVA: 0x4F13740 Offset: 0x4F13740 VA: 0x4F13740
	private void OnOpenTips(UiOpentipsContext ctx) { }

	// RVA: 0x4F139A0 Offset: 0x4F139A0 VA: 0x4F139A0
	private void ShowAttributeController(bool isShow) { }

	// RVA: 0x4F13A04 Offset: 0x4F13A04 VA: 0x4F13A04
	private void OnShowObjectAttribute() { }

	// RVA: 0x4F13DB4 Offset: 0x4F13DB4 VA: 0x4F13DB4
	private void OnShowFuncAttributeSettingUI(GBFOMOHMAED ctx) { }

	// RVA: 0x4F13F54 Offset: 0x4F13F54 VA: 0x4F13F54
	private void OnEntityGetter(UiUgcBeEntitygetterContext data) { }

	// RVA: 0x4F142A0 Offset: 0x4F142A0 VA: 0x4F142A0
	private void OnOpenResourceShop(UiHudSceneeditOpenResourceShopContext ctx) { }

	// RVA: 0x4F14588 Offset: 0x4F14588 VA: 0x4F14588
	private void OnCloseResourceShop() { }

	// RVA: 0x4F14660 Offset: 0x4F14660 VA: 0x4F14660
	private void OnShowDownloadPopup(UiShowDownloadPopupwindowContext ctx) { }

	// RVA: 0x4F14D38 Offset: 0x4F14D38 VA: 0x4F14D38
	public void .ctor() { }

	// RVA: 0x4F14DC0 Offset: 0x4F14DC0 VA: 0x4F14DC0
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F14DC8 Offset: 0x4F14DC8 VA: 0x4F14DC8
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4F14DD0 Offset: 0x4F14DD0 VA: 0x4F14DD0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F14DD8 Offset: 0x4F14DD8 VA: 0x4F14DD8
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F14DE0 Offset: 0x4F14DE0 VA: 0x4F14DE0
	public bool <>iFixBaseProxy_OnCheckGroupNtf() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 27729
{

	// Fields
	public UIModelOptionalDownload modelOptionalDownload; // 0x10
	public UGCSimpleDownloadTask ugcDownloadTask; // 0x18
	public List<ResourceID> resourceIds; // 0x20
	public bool downloadAllResOfGameMode; // 0x28
	public UiShowDownloadPopupwindowContext ctx; // 0x30
	public ResDownloadType resType; // 0x38
	public UIModelMapOpeningInfo modelMap; // 0x40

	// Methods

	// RVA: 0x4F14D30 Offset: 0x4F14D30 VA: 0x4F14D30
	public void .ctor() { }

	// RVA: 0x4F14DE8 Offset: 0x4F14DE8 VA: 0x4F14DE8
	internal void <OnShowDownloadPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27730
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISceneEditGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F11B4C Offset: 0x4F11B4C VA: 0x4F11B4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F1529C Offset: 0x4F1529C VA: 0x4F1529C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F152A0 Offset: 0x4F152A0 VA: 0x4F152A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F16C78 Offset: 0x4F16C78 VA: 0x4F16C78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F16C80 Offset: 0x4F16C80 VA: 0x4F16C80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F16CC0 Offset: 0x4F16CC0 VA: 0x4F16CC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
