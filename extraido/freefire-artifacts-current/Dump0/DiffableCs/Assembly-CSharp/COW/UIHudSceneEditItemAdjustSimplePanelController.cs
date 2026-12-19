// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditItemAdjustSimplePanelController : UIHudUGCTutorialRestrictionBaseController // TypeDefIndex: 18723
{

	// Fields
	private UIHudSceneEditItemAdjustSimplePanelView m_View; // 0xB8
	private MutableString m_Str; // 0xC0
	private UIModelSceneEdit m_Model; // 0xC8
	private SceneEditAgent m_Agent; // 0xD0
	private BNOIPMIBMLF m_Game; // 0xD8
	private WorkshopSceneData m_WorkshopSceneData; // 0xE0
	private const int DROP_LIST_WIDTH = 172;
	private UIPopMenuSmallControler mMovePopMenuCtrl; // 0xE8
	private UIPopMenuSmallControler mScalePopMenuCtrl; // 0xF0
	private Dictionary<int, string> mScalePopMap; // 0xF8
	private UIPopMenuSmallControler mRotatePopMenuCtrl; // 0x100
	private Dictionary<int, string> mRotatePopMap; // 0x108
	private bool m_IsPreciseEdit; // 0x110
	private Vector3 m_PreciseData; // 0x114
	private Vector3 m_TempPreciseData; // 0x120
	private bool m_HasPreferredEulerAngles; // 0x12C
	private Vector3 m_PreferredEulerAngles; // 0x130
	private bool m_IsUpdatingTimelineKeyFrame; // 0x13C
	protected List<PopMenuData> mPopMenuDataList; // 0x140
	private Dictionary<int, UISprite> mModifyButtonIcons; // 0x148
	private List<GameObject> m_PreciseContainer; // 0x150
	private bool m_ForceHide; // 0x158
	private SceneEditObjectBase m_TargetObj; // 0x160
	protected Dictionary<ulong, UIButton> m_ButtonMaps; // 0x168
	private AdjustButtonStateHandlerBase m_buttonHandler; // 0x170

	// Properties
	private SceneEditAgent Agent { get; }
	private EAdjustType CurAdjustType { get; }
	private WorkshopSceneData WorkshopSceneData { get; }
	public AdjustButtonStateHandlerBase ButtonHandler { get; }

	// Methods

	// RVA: 0x288E07C Offset: 0x288E07C VA: 0x288E07C
	private SceneEditAgent get_Agent() { }

	// RVA: 0x288E18C Offset: 0x288E18C VA: 0x288E18C
	private EAdjustType get_CurAdjustType() { }

	// RVA: 0x288E220 Offset: 0x288E220 VA: 0x288E220
	private WorkshopSceneData get_WorkshopSceneData() { }

	// RVA: 0x288E2E8 Offset: 0x288E2E8 VA: 0x288E2E8
	public AdjustButtonStateHandlerBase get_ButtonHandler() { }

	// RVA: 0x288E594 Offset: 0x288E594 VA: 0x288E594
	public static ResourceID GetResourceID() { }

	// RVA: 0x288E640 Offset: 0x288E640 VA: 0x288E640 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x288FDAC Offset: 0x288FDAC VA: 0x288FDAC
	private void OnBtnDescChange() { }

	// RVA: 0x2890520 Offset: 0x2890520 VA: 0x2890520
	private void OnResModeChanged(bool flag, bool flag1) { }

	// RVA: 0x28906C8 Offset: 0x28906C8 VA: 0x28906C8
	public void OnSelectedObjChanged() { }

	// RVA: 0x2890EC8 Offset: 0x2890EC8 VA: 0x2890EC8
	private void OnSelectedTrackChanged() { }

	// RVA: 0x2891090 Offset: 0x2891090 VA: 0x2891090
	private void OnOperateChanged() { }

	// RVA: 0x2891328 Offset: 0x2891328 VA: 0x2891328
	private void OnModifyChanged() { }

	// RVA: 0x28917E0 Offset: 0x28917E0 VA: 0x28917E0
	public void OnAdjustTypeChange() { }

	// RVA: 0x2890A84 Offset: 0x2890A84 VA: 0x2890A84
	private void UpdatePopMenu() { }

	// RVA: 0x2891858 Offset: 0x2891858 VA: 0x2891858
	private void OnEntityGetter(UiUgcBeEntitygetterContext data) { }

	// RVA: 0x28919E0 Offset: 0x28919E0 VA: 0x28919E0
	private void OnCameraModeChange() { }

	// RVA: 0x2891B70 Offset: 0x2891B70 VA: 0x2891B70
	private void OnReposition() { }

	// RVA: 0x2891D60 Offset: 0x2891D60 VA: 0x2891D60
	private void OnClickAdjustBtn(EAdjustType type) { }

	// RVA: 0x28909FC Offset: 0x28909FC VA: 0x28909FC
	private void UpdateButtonStatus() { }

	// RVA: 0x2890DF0 Offset: 0x2890DF0 VA: 0x2890DF0
	public void UpdateCoordinate() { }

	// RVA: 0x2892794 Offset: 0x2892794 VA: 0x2892794
	private void OnUpdateCoordinateFromTimeline() { }

	// RVA: 0x28923B8 Offset: 0x28923B8 VA: 0x28923B8
	public void SetCoordinateLabel(EAdjustType adjustType) { }

	// RVA: 0x2892FA8 Offset: 0x2892FA8 VA: 0x2892FA8
	private void RefreshCoordinateLabelFromDataChange(EAdjustType adjustType) { }

	// RVA: 0x2892110 Offset: 0x2892110 VA: 0x2892110
	private void RefreshPreciseDataFromDataChange(EAdjustType adjustType) { }

	// RVA: 0x289360C Offset: 0x289360C VA: 0x289360C
	private void UpdatePreciseCoordinate() { }

	// RVA: 0x2892C5C Offset: 0x2892C5C VA: 0x2892C5C
	private string GetCoordinateString(Vector3 data) { }

	// RVA: 0x2891734 Offset: 0x2891734 VA: 0x2891734
	private void ResetPreferredEulerAngles() { }

	// RVA: 0x2891680 Offset: 0x2891680 VA: 0x2891680
	private void SetPreferredEulerAngles(Vector3 eulerAngles) { }

	// RVA: 0x2892B70 Offset: 0x2892B70 VA: 0x2892B70
	private Vector3 GetPreferredEulerAngles(Vector3 rawEulerAngles) { }

	// RVA: 0x2893120 Offset: 0x2893120 VA: 0x2893120
	private bool TryGetCoordinateValue(EAdjustType adjustType, out Vector3 value) { }

	// RVA: 0x2892814 Offset: 0x2892814 VA: 0x2892814
	private bool TryGetTimelineKeyFrameValue(EAdjustType adjustType, out Vector3 value) { }

	// RVA: 0x2893788 Offset: 0x2893788 VA: 0x2893788
	private bool TryGetTimelinePropID(EAdjustType adjustType, out int propID) { }

	// RVA: 0x2893888 Offset: 0x2893888 VA: 0x2893888
	private bool TryGetAdjustTypeByTimelinePropID(int propID, out EAdjustType adjustType) { }

	// RVA: 0x2893988 Offset: 0x2893988 VA: 0x2893988
	private bool TryGetAddKeyFrameAdjustType(out EAdjustType adjustType) { }

	// RVA: 0x2893BD4 Offset: 0x2893BD4 VA: 0x2893BD4
	private bool IsSameTimelineKeyFrameValue(EAdjustType adjustType, Vector3 value) { }

	// RVA: 0x28908FC Offset: 0x28908FC VA: 0x28908FC
	private void BindCoordinateTarget(SceneEditObjectBase target) { }

	// RVA: 0x2894240 Offset: 0x2894240 VA: 0x2894240
	private void UnbindCoordinateTarget() { }

	// RVA: 0x2893FF8 Offset: 0x2893FF8 VA: 0x2893FF8
	private void AttachCoordinateTargetDelegates() { }

	// RVA: 0x2893DB0 Offset: 0x2893DB0 VA: 0x2893DB0
	private void DetachCoordinateTargetDelegates() { }

	// RVA: 0x28942B0 Offset: 0x28942B0 VA: 0x28942B0
	private void OnTargetObjMoved() { }

	// RVA: 0x2894314 Offset: 0x2894314 VA: 0x2894314
	private void OnTargetObjRotated() { }

	// RVA: 0x2894378 Offset: 0x2894378 VA: 0x2894378
	private void OnTargetObjScaled() { }

	// RVA: 0x28943DC Offset: 0x28943DC VA: 0x28943DC
	private void OnTargetObjTangentMoved() { }

	// RVA: 0x289015C Offset: 0x289015C VA: 0x289015C
	private void InitPopMenu() { }

	// RVA: 0x2894440 Offset: 0x2894440 VA: 0x2894440
	private void GenerateRotateMenuData() { }

	// RVA: 0x2894808 Offset: 0x2894808 VA: 0x2894808
	private void OnRotateSelected(object obj) { }

	// RVA: 0x289498C Offset: 0x289498C VA: 0x289498C
	private void GenerateScaleMenuData() { }

	// RVA: 0x2894E88 Offset: 0x2894E88 VA: 0x2894E88
	private void OnScaleSelected(object obj) { }

	// RVA: 0x2890D60 Offset: 0x2890D60 VA: 0x2890D60
	private void ExitPreciseEdit() { }

	// RVA: 0x2894FD0 Offset: 0x2894FD0 VA: 0x2894FD0
	private void OnClickBtnPreciseEdit() { }

	// RVA: 0x2895654 Offset: 0x2895654 VA: 0x2895654
	private void SetModifyObjData(float target, Axis axis) { }

	// RVA: 0x2895AE4 Offset: 0x2895AE4 VA: 0x2895AE4
	private void SetPreciseStep(Axis axis, ref float step) { }

	// RVA: 0x2895D3C Offset: 0x2895D3C VA: 0x2895D3C
	private void OnClickBtnChange(Axis axis, bool bAdd) { }

	// RVA: 0x2895E28 Offset: 0x2895E28 VA: 0x2895E28
	private void OnSubmitInput(Axis axis) { }

	// RVA: 0x2895F78 Offset: 0x2895F78 VA: 0x2895F78
	private void OnBtnGroup() { }

	// RVA: 0x2896160 Offset: 0x2896160 VA: 0x2896160
	private void OnBtnUngroup() { }

	// RVA: 0x2896348 Offset: 0x2896348 VA: 0x2896348
	private void OnBtnDuplicate() { }

	// RVA: 0x2896494 Offset: 0x2896494 VA: 0x2896494
	private void OnBtnDelete() { }

	// RVA: 0x2896690 Offset: 0x2896690 VA: 0x2896690
	private void OnBtnSave() { }

	// RVA: 0x2896AB0 Offset: 0x2896AB0 VA: 0x2896AB0
	private void OnBtnFPV() { }

	// RVA: 0x2896BA4 Offset: 0x2896BA4 VA: 0x2896BA4 Slot: 39
	public override void Show() { }

	// RVA: 0x2896C38 Offset: 0x2896C38 VA: 0x2896C38
	private void OnAddSubTrackBtn() { }

	// RVA: 0x2896D2C Offset: 0x2896D2C VA: 0x2896D2C
	private void OnTimelineSettingBtn() { }

	// RVA: 0x2896E20 Offset: 0x2896E20 VA: 0x2896E20
	private void OnAddTrackBtn() { }

	// RVA: 0x2896F48 Offset: 0x2896F48 VA: 0x2896F48
	private void OnAddKeyFrameBtn() { }

	// RVA: 0x28970D0 Offset: 0x28970D0 VA: 0x28970D0
	private void OnDeleteTrackBtn() { }

	// RVA: 0x2897224 Offset: 0x2897224 VA: 0x2897224
	private void OnDeleteKeyFrameBtn() { }

	// RVA: 0x2897378 Offset: 0x2897378 VA: 0x2897378
	private void OnAddKeyClipBtn() { }

	// RVA: 0x2897464 Offset: 0x2897464 VA: 0x2897464
	private void OnDeleteKeyClipBtn() { }

	// RVA: 0x2893360 Offset: 0x2893360 VA: 0x2893360
	private void TimelineModeUpdateKeyFrame(EAdjustType type, Vector3 value) { }

	// RVA: 0x28975AC Offset: 0x28975AC VA: 0x28975AC
	public UIWidget GetTutorialAttributeButtonWidget() { }

	// RVA: 0x28976AC Offset: 0x28976AC VA: 0x28976AC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2897770 Offset: 0x2897770 VA: 0x2897770
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2897B50 Offset: 0x2897B50 VA: 0x2897B50
	private void <OnUIInit>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x2897B58 Offset: 0x2897B58 VA: 0x2897B58
	private void <OnUIInit>b__34_1() { }

	[CompilerGenerated]
	// RVA: 0x2897B60 Offset: 0x2897B60 VA: 0x2897B60
	private void <OnUIInit>b__34_2() { }

	[CompilerGenerated]
	// RVA: 0x2897B68 Offset: 0x2897B68 VA: 0x2897B68
	private void <OnUIInit>b__34_3() { }

	[CompilerGenerated]
	// RVA: 0x2897B70 Offset: 0x2897B70 VA: 0x2897B70
	private void <OnUIInit>b__34_4() { }

	[CompilerGenerated]
	// RVA: 0x2897B78 Offset: 0x2897B78 VA: 0x2897B78
	private void <OnUIInit>b__34_5() { }

	[CompilerGenerated]
	// RVA: 0x2897B84 Offset: 0x2897B84 VA: 0x2897B84
	private void <OnUIInit>b__34_6() { }

	[CompilerGenerated]
	// RVA: 0x2897B90 Offset: 0x2897B90 VA: 0x2897B90
	private void <OnUIInit>b__34_7() { }

	[CompilerGenerated]
	// RVA: 0x2897B9C Offset: 0x2897B9C VA: 0x2897B9C
	private void <OnUIInit>b__34_8() { }

	[CompilerGenerated]
	// RVA: 0x2897BA8 Offset: 0x2897BA8 VA: 0x2897BA8
	private void <OnUIInit>b__34_9() { }

	[CompilerGenerated]
	// RVA: 0x2897BB4 Offset: 0x2897BB4 VA: 0x2897BB4
	private void <OnUIInit>b__34_10() { }

	[CompilerGenerated]
	// RVA: 0x2897BC0 Offset: 0x2897BC0 VA: 0x2897BC0
	private void <OnUIInit>b__34_11() { }

	[CompilerGenerated]
	// RVA: 0x2897BC8 Offset: 0x2897BC8 VA: 0x2897BC8
	private void <OnUIInit>b__34_12() { }

	[CompilerGenerated]
	// RVA: 0x2897BD0 Offset: 0x2897BD0 VA: 0x2897BD0
	private void <OnUIInit>b__34_13() { }

	[CompilerGenerated]
	// RVA: 0x2897BD8 Offset: 0x2897BD8 VA: 0x2897BD8
	private void <OnAddKeyClipBtn>b__96_0(bool state) { }

	// RVA: 0x2897CE4 Offset: 0x2897CE4 VA: 0x2897CE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2897CEC Offset: 0x2897CEC VA: 0x2897CEC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2897CF4 Offset: 0x2897CF4 VA: 0x2897CF4
	public void <>iFixBaseProxy_OnUIClose() { }
}
