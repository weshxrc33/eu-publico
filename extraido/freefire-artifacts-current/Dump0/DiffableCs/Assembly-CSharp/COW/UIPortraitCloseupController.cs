// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPortraitCloseupController : UITakePhotoGroupBaseController, IEasyList, IUIModelDataChangeObserver, ITakePhotoSettingObserver // TypeDefIndex: 23004
{

	// Fields
	private bool IsFirstNavigationShow; // 0x2E0
	private UIHudPetAnimLobbyController m_PetAnimController; // 0x2E8
	private UIModelTakePhoto m_ModelTakePhoto; // 0x2F0
	private UITakePhotoSettingController m_SettingWnd; // 0x2F8
	public bool ShowBackpack; // 0x300
	public bool ShowWeapon; // 0x301
	public bool ShowPet; // 0x302
	private Vector3 Vertical3DCameraLocalPos; // 0x304
	private Vector3 Vertical3DCameraDefaultWorldPos; // 0x310
	private bool Vertical3DCameraDefaultWorldPosIsCalc; // 0x31C
	private GameObject Vertical3DCameraGo; // 0x320
	private uint GroupPhotoTemplateId; // 0x328
	private UITakePhotoGroupTemplateVerticalController m_PhotoTemplateCtrl; // 0x330
	private UIEmoteShowPanelController m_EmotePanelController; // 0x338
	private UIPortraitCloseupView m_View; // 0x340
	private UIAnchor[] m_UIAnchors; // 0x348
	private Coroutine m_RefreshAnchorsCoroutine; // 0x350
	private bool m_IsZoomIn; // 0x358
	private bool m_IsMoving; // 0x359
	private AvatarCameraMoveComp m_AvatarMoveComp; // 0x360
	private Vector3 m_ProfilePageCamPos; // 0x368
	private float m_ProfilePageBGSize; // 0x374
	private float m_ZoomInBgSize; // 0x378
	private float m_ZoomOutBgSize; // 0x37C
	private Vector3 m_ZoomInCamPos; // 0x380
	private Vector3 m_ZoomOutCamPos; // 0x38C
	private const string ZOOMINICON = "UI_Icon_zoomin";
	private const string ZOOMOUTICON = "UI_Icon_zoomout";
	private const float MOVE_DURATION = 0.8;
	private bool IsGroupState; // 0x398
	private UIHudCameraOperationBtnOutInGameController m_CameraOpCtrl; // 0x3A0

	// Methods

	// RVA: 0x3D68CE8 Offset: 0x3D68CE8 VA: 0x3D68CE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D68D94 Offset: 0x3D68D94 VA: 0x3D68D94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D6A6A0 Offset: 0x3D6A6A0 VA: 0x3D6A6A0 Slot: 83
	protected override void InitView() { }

	// RVA: 0x3D6A9FC Offset: 0x3D6A9FC VA: 0x3D6A9FC
	public bool GetIsGroupState() { }

	// RVA: 0x3D6AA5C Offset: 0x3D6AA5C VA: 0x3D6AA5C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D6AAC0 Offset: 0x3D6AAC0 VA: 0x3D6AAC0 Slot: 73
	public override List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3D6AC18 Offset: 0x3D6AC18 VA: 0x3D6AC18 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3D6B6F0 Offset: 0x3D6B6F0 VA: 0x3D6B6F0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3D6B9B0 Offset: 0x3D6B9B0 VA: 0x3D6B9B0
	private void OnFilterBtnClick() { }

	// RVA: 0x3D6BB7C Offset: 0x3D6BB7C VA: 0x3D6BB7C Slot: 91
	protected override void ShowFilterWnd() { }

	// RVA: 0x3D6BF88 Offset: 0x3D6BF88 VA: 0x3D6BF88 Slot: 92
	public override void HideFilterIsOpen() { }

	// RVA: 0x3D6C058 Offset: 0x3D6C058 VA: 0x3D6C058
	private void OnSettingBtnClick() { }

	// RVA: 0x3D6C484 Offset: 0x3D6C484 VA: 0x3D6C484
	private void OnExitBtnClick() { }

	// RVA: 0x3D6C56C Offset: 0x3D6C56C VA: 0x3D6C56C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3D6C698 Offset: 0x3D6C698 VA: 0x3D6C698 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3D6B4B8 Offset: 0x3D6B4B8 VA: 0x3D6B4B8
	private GameObject GetBgObj() { }

	// RVA: 0x3D6B604 Offset: 0x3D6B604 VA: 0x3D6B604
	private GameObject GetCamObj() { }

	// RVA: 0x3D6C7C4 Offset: 0x3D6C7C4 VA: 0x3D6C7C4
	private void OnShowAvatarEmotePanel() { }

	// RVA: 0x3D6CB18 Offset: 0x3D6CB18 VA: 0x3D6CB18
	private void OnGroupBtnClick() { }

	// RVA: 0x3D69BEC Offset: 0x3D69BEC VA: 0x3D69BEC
	private void RefreshState() { }

	// RVA: 0x3D6CC7C Offset: 0x3D6CC7C VA: 0x3D6CC7C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D6CDC8 Offset: 0x3D6CDC8 VA: 0x3D6CDC8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3D6D030 Offset: 0x3D6D030 VA: 0x3D6D030 Slot: 85
	public override void OnSelectTemplate(GroupPhotoTemplateData templateData) { }

	// RVA: 0x3D6D0F8 Offset: 0x3D6D0F8 VA: 0x3D6D0F8 Slot: 93
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3D6D2C0 Offset: 0x3D6D2C0 VA: 0x3D6D2C0 Slot: 94
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D6D3AC Offset: 0x3D6D3AC VA: 0x3D6D3AC Slot: 80
	protected override string GetExpandFriendAnim(bool isIn) { }

	// RVA: 0x3D6D474 Offset: 0x3D6D474 VA: 0x3D6D474 Slot: 95
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D6D604 Offset: 0x3D6D604 VA: 0x3D6D604 Slot: 96
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D6D6C0 Offset: 0x3D6D6C0 VA: 0x3D6D6C0 Slot: 77
	protected override void OnTakePhotoBtnClick() { }

	// RVA: 0x3D6D91C Offset: 0x3D6D91C VA: 0x3D6D91C
	public bool IsTakePhotoState() { }

	// RVA: 0x3D6D97C Offset: 0x3D6D97C VA: 0x3D6D97C Slot: 101
	public void OnPetSettingBtn() { }

	// RVA: 0x3D6DB94 Offset: 0x3D6DB94 VA: 0x3D6DB94 Slot: 97
	public void OnPlayerNameSettingBtn() { }

	// RVA: 0x3D6DBF0 Offset: 0x3D6DBF0 VA: 0x3D6DBF0 Slot: 98
	public void OnTeammateSettingBtn() { }

	// RVA: 0x3D6DC4C Offset: 0x3D6DC4C VA: 0x3D6DC4C Slot: 99
	public void OnWeaponSettingBtn() { }

	// RVA: 0x3D6DE78 Offset: 0x3D6DE78 VA: 0x3D6DE78 Slot: 100
	public void OnBackpakSettingBtn() { }

	// RVA: 0x3D6E0A4 Offset: 0x3D6E0A4 VA: 0x3D6E0A4 Slot: 103
	public void HideSettingIsOpen() { }

	// RVA: 0x3D6E154 Offset: 0x3D6E154 VA: 0x3D6E154 Slot: 104
	public bool IsShowTeammate() { }

	// RVA: 0x3D6E1B0 Offset: 0x3D6E1B0 VA: 0x3D6E1B0 Slot: 105
	public bool IsShowPlayerName() { }

	// RVA: 0x3D6E20C Offset: 0x3D6E20C VA: 0x3D6E20C Slot: 106
	public bool IsShowBackpack() { }

	// RVA: 0x3D6E26C Offset: 0x3D6E26C VA: 0x3D6E26C Slot: 107
	public bool IsShowWeapon() { }

	// RVA: 0x3D6E2CC Offset: 0x3D6E2CC VA: 0x3D6E2CC Slot: 108
	public bool IsShowPet() { }

	// RVA: 0x3D6E32C Offset: 0x3D6E32C VA: 0x3D6E32C
	public Camera GetVerticalCamera() { }

	// RVA: 0x3D6E39C Offset: 0x3D6E39C VA: 0x3D6E39C
	public float GetVerticalCameraDefaultX() { }

	// RVA: 0x3D6E3FC Offset: 0x3D6E3FC VA: 0x3D6E3FC
	private void OnPetShowActionClick(UiPetAnimationShowContext data) { }

	// RVA: 0x3D6E7C8 Offset: 0x3D6E7C8 VA: 0x3D6E7C8
	private void OnPetHideActionPanel() { }

	// RVA: 0x3D6E958 Offset: 0x3D6E958 VA: 0x3D6E958
	private void OnScreenResizeRefreshAnchors() { }

	[IteratorStateMachine]
	// RVA: 0x3D6EB70 Offset: 0x3D6EB70 VA: 0x3D6EB70
	private IEnumerator DelayRefreshAnchors() { }

	// RVA: 0x3D6EC4C Offset: 0x3D6EC4C VA: 0x3D6EC4C Slot: 102
	public void OnSparkPetSettingBtn() { }

	// RVA: 0x3D6ECA8 Offset: 0x3D6ECA8 VA: 0x3D6ECA8 Slot: 109
	public bool IsShowSparkPet() { }

	// RVA: 0x3D6ED04 Offset: 0x3D6ED04 VA: 0x3D6ED04
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D6ED54 Offset: 0x3D6ED54 VA: 0x3D6ED54
	private void <OnUIInit>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x3D6EE54 Offset: 0x3D6EE54 VA: 0x3D6EE54
	private void <OnUIInit>b__32_1() { }

	// RVA: 0x3D6EF98 Offset: 0x3D6EF98 VA: 0x3D6EF98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D6EFA0 Offset: 0x3D6EFA0 VA: 0x3D6EFA0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D6EFA8 Offset: 0x3D6EFA8 VA: 0x3D6EFA8
	public List<string> <>iFixBaseProxy_GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3D6EFB0 Offset: 0x3D6EFB0 VA: 0x3D6EFB0
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3D6EFB8 Offset: 0x3D6EFB8 VA: 0x3D6EFB8
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3D6EFC0 Offset: 0x3D6EFC0 VA: 0x3D6EFC0
	public void <>iFixBaseProxy_ShowFilterWnd() { }

	// RVA: 0x3D6EFC8 Offset: 0x3D6EFC8 VA: 0x3D6EFC8
	public void <>iFixBaseProxy_HideFilterIsOpen() { }

	// RVA: 0x3D6EFD0 Offset: 0x3D6EFD0 VA: 0x3D6EFD0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3D6EFD8 Offset: 0x3D6EFD8 VA: 0x3D6EFD8
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3D6EFE0 Offset: 0x3D6EFE0 VA: 0x3D6EFE0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D6EFE8 Offset: 0x3D6EFE8 VA: 0x3D6EFE8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3D6EFF0 Offset: 0x3D6EFF0 VA: 0x3D6EFF0
	public void <>iFixBaseProxy_OnSelectTemplate(GroupPhotoTemplateData P0) { }

	// RVA: 0x3D6EFF8 Offset: 0x3D6EFF8 VA: 0x3D6EFF8
	public void <>iFixBaseProxy_OnTakePhotoBtnClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshAnchors>d__77 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23003
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPortraitCloseupController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D6EC20 Offset: 0x3D6EC20 VA: 0x3D6EC20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D6F000 Offset: 0x3D6F000 VA: 0x3D6F000 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D6F004 Offset: 0x3D6F004 VA: 0x3D6F004 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D6F164 Offset: 0x3D6F164 VA: 0x3D6F164 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D6F16C Offset: 0x3D6F16C VA: 0x3D6F16C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D6F1AC Offset: 0x3D6F1AC VA: 0x3D6F1AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
