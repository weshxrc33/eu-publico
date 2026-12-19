// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCameraOperationBtnOutInGameController : UIHudCameraOperationBtnController, IUIModelDataChangeObserver // TypeDefIndex: 16116
{

	// Fields
	private const float VEDIO_REC_BTN_OFFEST_POS_Y = -0.37;
	private ECameraOperationBtnFrom OpenFrom; // 0x104
	private Camera TargetCamera; // 0x108
	private Vector3 CameraInitialPos; // 0x110
	private Quaternion CameraInitialRot; // 0x11C
	private bool m_IsGroupPhoto; // 0x12C
	private bool m_IsSeasonReplay; // 0x12D
	private bool m_IsSeasonReplayBR; // 0x12E
	private bool m_IsSquadTreasure; // 0x12F
	private float DefaultDist; // 0x130
	private bool CurIsInGroup; // 0x134
	private UIModelGroup m_ModelGroup; // 0x138
	private float m_PreZoom; // 0x140
	private float m_BeforeGroupJoinZoom; // 0x144
	private bool m_IsHasChangeScroll; // 0x148
	private UITakePhotoGroupBaseController GroupParent; // 0x150
	private float ZoomMax; // 0x158
	private Vector3 FocusPos; // 0x15C

	// Methods

	// RVA: 0x1C44340 Offset: 0x1C44340 VA: 0x1C44340
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C443E4 Offset: 0x1C443E4 VA: 0x1C443E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C445A4 Offset: 0x1C445A4 VA: 0x1C445A4 Slot: 68
	protected override void InitZoom() { }

	// RVA: 0x1C44624 Offset: 0x1C44624 VA: 0x1C44624
	public void OnGroupJoinSetAvatarPos() { }

	// RVA: 0x1C44828 Offset: 0x1C44828 VA: 0x1C44828
	public bool IsHasChangeScroll() { }

	// RVA: 0x1C44880 Offset: 0x1C44880 VA: 0x1C44880
	public void SetTargetCamera(Camera camera) { }

	// RVA: 0x1C449C0 Offset: 0x1C449C0 VA: 0x1C449C0
	public void SetPanelDepth(int dep) { }

	// RVA: 0x1C44ACC Offset: 0x1C44ACC VA: 0x1C44ACC
	private UIUtils.ScreenshotType GetScreenshotType() { }

	// RVA: 0x1C44BA4 Offset: 0x1C44BA4 VA: 0x1C44BA4 Slot: 58
	protected override void OnMainBtnClick() { }

	// RVA: 0x1C452D4 Offset: 0x1C452D4 VA: 0x1C452D4
	private bool StartRecord() { }

	// RVA: 0x1C45548 Offset: 0x1C45548 VA: 0x1C45548
	private void StopRecord() { }

	// RVA: 0x1C456E0 Offset: 0x1C456E0 VA: 0x1C456E0
	public void ResetMainBtnPos() { }

	// RVA: 0x1C45864 Offset: 0x1C45864 VA: 0x1C45864 Slot: 61
	protected override void RefreshMainBtn(UIHudCameraOperationBtnController.ECameraState CameraState) { }

	// RVA: 0x1C459F4 Offset: 0x1C459F4 VA: 0x1C459F4
	public void SetGroupPhoto(bool isGroupPhoto, UITakePhotoGroupBaseController groupParent) { }

	// RVA: 0x1C45AD4 Offset: 0x1C45AD4 VA: 0x1C45AD4
	public void SetSeasonReplay(bool isSeasonReplay, bool isBR) { }

	// RVA: 0x1C45C00 Offset: 0x1C45C00 VA: 0x1C45C00
	public void SetSquadTreasure(bool isSquadTreasure) { }

	// RVA: 0x1C45C60 Offset: 0x1C45C60 VA: 0x1C45C60
	public void SetFrom(ECameraOperationBtnFrom from) { }

	// RVA: 0x1C460CC Offset: 0x1C460CC VA: 0x1C460CC Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1C46168 Offset: 0x1C46168 VA: 0x1C46168 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1C46204 Offset: 0x1C46204 VA: 0x1C46204 Slot: 70
	protected override void OnZoomChanged(float newVal) { }

	// RVA: 0x1C466E4 Offset: 0x1C466E4 VA: 0x1C466E4
	public void RecoverZoomAfterGroupJoin() { }

	// RVA: 0x1C46764 Offset: 0x1C46764 VA: 0x1C46764 Slot: 60
	protected override void OnScrollContainerPress(GameObject go, bool isPressed) { }

	// RVA: 0x1C46980 Offset: 0x1C46980 VA: 0x1C46980 Slot: 72
	protected override float GetZoomMin() { }

	// RVA: 0x1C469EC Offset: 0x1C469EC VA: 0x1C469EC Slot: 71
	protected override float GetZoomBase() { }

	// RVA: 0x1C46A44 Offset: 0x1C46A44 VA: 0x1C46A44 Slot: 73
	protected override float GetZoomMax() { }

	// RVA: 0x1C463A0 Offset: 0x1C463A0 VA: 0x1C463A0
	private Vector3 GetFocusLocalDir(bool force = false) { }

	// RVA: 0x1C46BBC Offset: 0x1C46BBC VA: 0x1C46BBC
	public void Refresh() { }

	// RVA: 0x1C46C30 Offset: 0x1C46C30 VA: 0x1C46C30
	public void OnLobbyShow() { }

	// RVA: 0x1C46DC0 Offset: 0x1C46DC0 VA: 0x1C46DC0
	public void OnLobbyHide() { }

	// RVA: 0x1C46E50 Offset: 0x1C46E50 VA: 0x1C46E50
	private void ResetTargetCameraPos() { }

	// RVA: 0x1C47058 Offset: 0x1C47058 VA: 0x1C47058 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C47168 Offset: 0x1C47168 VA: 0x1C47168 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C446D0 Offset: 0x1C446D0 VA: 0x1C446D0
	private void ResetTargetCamera() { }

	// RVA: 0x1C471EC Offset: 0x1C471EC VA: 0x1C471EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C4745C Offset: 0x1C4745C VA: 0x1C4745C Slot: 62
	protected override void OnSideBtnClick() { }

	// RVA: 0x1C47570 Offset: 0x1C47570 VA: 0x1C47570 Slot: 63
	protected override void RefreshVedioBtnState() { }

	// RVA: 0x1C47704 Offset: 0x1C47704 VA: 0x1C47704 Slot: 64
	protected override void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x1C478BC Offset: 0x1C478BC VA: 0x1C478BC
	public UIWidget GetWidget() { }

	// RVA: 0x1C4791C Offset: 0x1C4791C VA: 0x1C4791C
	public void .ctor() { }

	// RVA: 0x1C47934 Offset: 0x1C47934 VA: 0x1C47934
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C4793C Offset: 0x1C4793C VA: 0x1C4793C
	public void <>iFixBaseProxy_InitZoom() { }

	// RVA: 0x1C47944 Offset: 0x1C47944 VA: 0x1C47944
	public void <>iFixBaseProxy_OnMainBtnClick() { }

	// RVA: 0x1C4794C Offset: 0x1C4794C VA: 0x1C4794C
	public void <>iFixBaseProxy_RefreshMainBtn(UIHudCameraOperationBtnController.ECameraState P0) { }

	// RVA: 0x1C47954 Offset: 0x1C47954 VA: 0x1C47954
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1C4795C Offset: 0x1C4795C VA: 0x1C4795C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1C47964 Offset: 0x1C47964 VA: 0x1C47964
	public void <>iFixBaseProxy_OnZoomChanged(float P0) { }

	// RVA: 0x1C4796C Offset: 0x1C4796C VA: 0x1C4796C
	public void <>iFixBaseProxy_OnScrollContainerPress(GameObject P0, bool P1) { }

	// RVA: 0x1C47974 Offset: 0x1C47974 VA: 0x1C47974
	public float <>iFixBaseProxy_GetZoomMin() { }

	// RVA: 0x1C4797C Offset: 0x1C4797C VA: 0x1C4797C
	public float <>iFixBaseProxy_GetZoomBase() { }

	// RVA: 0x1C47984 Offset: 0x1C47984 VA: 0x1C47984
	public float <>iFixBaseProxy_GetZoomMax() { }

	// RVA: 0x1C4798C Offset: 0x1C4798C VA: 0x1C4798C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C47994 Offset: 0x1C47994 VA: 0x1C47994
	public void <>iFixBaseProxy_OnSideBtnClick() { }

	// RVA: 0x1C4799C Offset: 0x1C4799C VA: 0x1C4799C
	public void <>iFixBaseProxy_RefreshVedioBtnState() { }

	// RVA: 0x1C479A4 Offset: 0x1C479A4 VA: 0x1C479A4
	public void <>iFixBaseProxy_OnSaveRecordCallback(bool P0, string P1) { }
}
