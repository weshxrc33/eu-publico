// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoGroupController : UITakePhotoGroupBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23541
{

	// Fields
	private UITakePhotoGroupView m_View; // 0x2E0
	private UITakePhotoGroupTemplateController m_PhotoTemplateCtrl; // 0x2E8
	private UIHudCameraOperationBtnOutInGameController m_PhotoBtnCtrl; // 0x2F0
	private Vector2 m_StickerRandomOffset; // 0x2F8
	private bool ShowSparkPet; // 0x300
	private const string TakePhotoGroupShowSparkPetPrefsKey = "TakePhotoGroupShowSparkPet_";
	private UILadderMatchRankMainController m_LadderMatchRankMainCtrl; // 0x308

	// Methods

	// RVA: 0x4019750 Offset: 0x4019750 VA: 0x4019750
	public static ResourceID GetResourceID() { }

	// RVA: 0x40197FC Offset: 0x40197FC VA: 0x40197FC Slot: 26
	protected override void OnUIInit() { }

	[IteratorStateMachine]
	// RVA: 0x4019ED4 Offset: 0x4019ED4 VA: 0x4019ED4
	private IEnumerator SetPanelSize() { }

	// RVA: 0x4019F88 Offset: 0x4019F88 VA: 0x4019F88 Slot: 83
	protected override void InitView() { }

	// RVA: 0x401A2E4 Offset: 0x401A2E4 VA: 0x401A2E4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x401AD88 Offset: 0x401AD88 VA: 0x401AD88 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x401AF58 Offset: 0x401AF58 VA: 0x401AF58 Slot: 86
	public override void OnSelectFriend(ulong account_id) { }

	// RVA: 0x401B0C0 Offset: 0x401B0C0 VA: 0x401B0C0 Slot: 93
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x401B240 Offset: 0x401B240 VA: 0x401B240 Slot: 94
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x401B348 Offset: 0x401B348 VA: 0x401B348 Slot: 95
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x401B620 Offset: 0x401B620 VA: 0x401B620 Slot: 96
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x401B70C Offset: 0x401B70C VA: 0x401B70C Slot: 85
	public override void OnSelectTemplate(GroupPhotoTemplateData templateData) { }

	// RVA: 0x401BE20 Offset: 0x401BE20 VA: 0x401BE20 Slot: 84
	public override void OnSelectBackGround(PhotoEditBackgroundData backGroundData) { }

	// RVA: 0x401BEE4 Offset: 0x401BEE4 VA: 0x401BEE4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x401C358 Offset: 0x401C358 VA: 0x401C358 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x401C620 Offset: 0x401C620 VA: 0x401C620 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x401C928 Offset: 0x401C928 VA: 0x401C928
	public void OnSparkPetUncheckClick() { }

	// RVA: 0x401A750 Offset: 0x401A750 VA: 0x401A750
	private void RefreshSparkPetAvailabilityAndVisibility() { }

	// RVA: 0x401CAC0 Offset: 0x401CAC0 VA: 0x401CAC0
	private bool HasGroupPhotoSparkPetSetting() { }

	// RVA: 0x401A5D0 Offset: 0x401A5D0 VA: 0x401A5D0
	private void InitSparkPetVisibilityOnEnter() { }

	// RVA: 0x401CB78 Offset: 0x401CB78 VA: 0x401CB78
	private void SaveSparkPetSetting() { }

	// RVA: 0x401CC38 Offset: 0x401CC38 VA: 0x401CC38
	private string GetTakePhotoGroupShowSparkPetPrefsKey() { }

	// RVA: 0x401C694 Offset: 0x401C694 VA: 0x401C694
	private void RefreshSparkPetVisibilityInGroupPhoto() { }

	// RVA: 0x401CD00 Offset: 0x401CD00 VA: 0x401CD00
	public bool IsShowSparkPetInGroupPhoto() { }

	// RVA: 0x401CD7C Offset: 0x401CD7C VA: 0x401CD7C Slot: 78
	protected override int GetPyroSettingTypeForLog() { }

	// RVA: 0x401CE48 Offset: 0x401CE48 VA: 0x401CE48
	private void OnCloseBtn() { }

	// RVA: 0x401CF08 Offset: 0x401CF08 VA: 0x401CF08 Slot: 80
	protected override string GetExpandFriendAnim(bool isIn) { }

	// RVA: 0x401CFD0 Offset: 0x401CFD0 VA: 0x401CFD0 Slot: 79
	public override void OnExpandBtn() { }

	// RVA: 0x401D1BC Offset: 0x401D1BC VA: 0x401D1BC Slot: 81
	protected override void ShowFriendList() { }

	// RVA: 0x401D298 Offset: 0x401D298 VA: 0x401D298 Slot: 82
	protected override void HideFriendList() { }

	// RVA: 0x401D374 Offset: 0x401D374 VA: 0x401D374
	public void ForceHideFriendList() { }

	// RVA: 0x401A894 Offset: 0x401A894 VA: 0x401A894
	private void ApplyLadderMatchPhotoView() { }

	// RVA: 0x401AC00 Offset: 0x401AC00 VA: 0x401AC00
	private void RestoreStandardPhotoView() { }

	// RVA: 0x401AA64 Offset: 0x401AA64 VA: 0x401AA64
	private void ShowLadderMatchPhotoInfo() { }

	// RVA: 0x401D3D0 Offset: 0x401D3D0 VA: 0x401D3D0 Slot: 97
	protected virtual void CreateEditableBackGround(UiImageshareCreateStickerContext data) { }

	// RVA: 0x401DEF4 Offset: 0x401DEF4 VA: 0x401DEF4 Slot: 98
	protected virtual void DeleteEditableBackGround(uint groupID, int hashCode) { }

	// RVA: 0x401E0CC Offset: 0x401E0CC VA: 0x401E0CC
	public UIEditableIconBaseController GetEditableBackGroundById(uint id) { }

	// RVA: 0x401D938 Offset: 0x401D938 VA: 0x401D938
	private bool CheckOneEditBackgroundIsNumLimit(PhotoDecoretonsConfigDesc photoDecoretonsConfigDesc) { }

	// RVA: 0x401E1EC Offset: 0x401E1EC VA: 0x401E1EC
	public bool CheckAllEditBackgroundIsNumLimit() { }

	// RVA: 0x401C1AC Offset: 0x401C1AC VA: 0x401C1AC
	public void UnselectAllCurBackGround() { }

	// RVA: 0x401E2B0 Offset: 0x401E2B0 VA: 0x401E2B0
	public void SetBackGroundUnSelectBtn(bool enable) { }

	// RVA: 0x401DAB8 Offset: 0x401DAB8 VA: 0x401DAB8
	private void CheckDepthLimitAndResetDepth() { }

	// RVA: 0x401DC90 Offset: 0x401DC90 VA: 0x401DC90
	private Vector3 GetWorldPosByDefaultShow(float[] defaultShowPos) { }

	// RVA: 0x401DBF4 Offset: 0x401DBF4 VA: 0x401DBF4
	private Vector3 GetRandomCreatePosition() { }

	// RVA: 0x401E3AC Offset: 0x401E3AC VA: 0x401E3AC
	private Vector3 TransDefaultShowPosToWorldPos(Vector2 defaultPos) { }

	// RVA: 0x401E520 Offset: 0x401E520 VA: 0x401E520
	public void RefreshBtnTable(bool isSelectEditBackground) { }

	// RVA: 0x401BB0C Offset: 0x401BB0C VA: 0x401BB0C
	private void ClearAllEditBackgrounds() { }

	// RVA: 0x401B7F4 Offset: 0x401B7F4 VA: 0x401B7F4
	public void ShowNotOwnedTemplateWithDefaultFemaleAvatars(GroupPhotoTemplateData templateData) { }

	// RVA: 0x401B96C Offset: 0x401B96C VA: 0x401B96C
	public void ResetNormalOwnedPreview() { }

	// RVA: 0x401E744 Offset: 0x401E744 VA: 0x401E744
	public void SetEditBackgroundToMaxDepth(int hashCode) { }

	// RVA: 0x401EAFC Offset: 0x401EAFC VA: 0x401EAFC
	public ECGroupPhotoGoposFrom GetFrom() { }

	// RVA: 0x401EB6C Offset: 0x401EB6C VA: 0x401EB6C Slot: 88
	public override void OnSelectBigEventBackGround(PhotoBackGroundData backGroundData) { }

	// RVA: 0x401B528 Offset: 0x401B528 VA: 0x401B528
	public void RefreshPhotoBgTab() { }

	// RVA: 0x4018E38 Offset: 0x4018E38 VA: 0x4018E38
	public void ShowBigEventBackGroundGoto(PhotoBackGroundData bigEventBackGroundData) { }

	// RVA: 0x401EC28 Offset: 0x401EC28 VA: 0x401EC28 Slot: 87
	protected override void RefreshPhotoBackgroundForeground(PhotoBackGroundData backgroundData) { }

	// RVA: 0x4018F88 Offset: 0x4018F88 VA: 0x4018F88
	public void ShowBigEventBackGroundPreview(PhotoBackGroundData bigEventBackGroundData) { }

	// RVA: 0x401ED20 Offset: 0x401ED20 VA: 0x401ED20
	public void .ctor() { }

	// RVA: 0x401ED84 Offset: 0x401ED84 VA: 0x401ED84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x401ED88 Offset: 0x401ED88 VA: 0x401ED88
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x401ED8C Offset: 0x401ED8C VA: 0x401ED8C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x401ED90 Offset: 0x401ED90 VA: 0x401ED90
	public void <>iFixBaseProxy_OnSelectFriend(ulong P0) { }

	// RVA: 0x401ED94 Offset: 0x401ED94 VA: 0x401ED94
	public void <>iFixBaseProxy_OnSelectTemplate(GroupPhotoTemplateData P0) { }

	// RVA: 0x401ED98 Offset: 0x401ED98 VA: 0x401ED98
	public void <>iFixBaseProxy_OnSelectBackGround(PhotoEditBackgroundData P0) { }

	// RVA: 0x401EDFC Offset: 0x401EDFC VA: 0x401EDFC
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x401EE00 Offset: 0x401EE00 VA: 0x401EE00
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x401EE04 Offset: 0x401EE04 VA: 0x401EE04
	public void <>iFixBaseProxy_AfterSharePreview() { }

	// RVA: 0x401EE0C Offset: 0x401EE0C VA: 0x401EE0C
	public int <>iFixBaseProxy_GetPyroSettingTypeForLog() { }

	// RVA: 0x401EE68 Offset: 0x401EE68 VA: 0x401EE68
	public void <>iFixBaseProxy_OnExpandBtn() { }

	// RVA: 0x401EEE8 Offset: 0x401EEE8 VA: 0x401EEE8
	public void <>iFixBaseProxy_ShowFriendList() { }

	// RVA: 0x401EEEC Offset: 0x401EEEC VA: 0x401EEEC
	public void <>iFixBaseProxy_HideFriendList() { }

	// RVA: 0x401EEF0 Offset: 0x401EEF0 VA: 0x401EEF0
	public void <>iFixBaseProxy_OnSelectBigEventBackGround(PhotoBackGroundData P0) { }

	// RVA: 0x401EF54 Offset: 0x401EF54 VA: 0x401EF54
	public void <>iFixBaseProxy_RefreshPhotoBackgroundForeground(PhotoBackGroundData P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 23537
{

	// Fields
	public int hashCode; // 0x10

	// Methods

	// RVA: 0x401EFB8 Offset: 0x401EFB8 VA: 0x401EFB8
	public void .ctor() { }

	// RVA: 0x401EFC0 Offset: 0x401EFC0 VA: 0x401EFC0
	internal bool <DeleteEditableBackGround>b__0(UIEditableIconBaseController e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 23538
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x401EFE4 Offset: 0x401EFE4 VA: 0x401EFE4
	public void .ctor() { }

	// RVA: 0x401EFEC Offset: 0x401EFEC VA: 0x401EFEC
	internal bool <GetEditableBackGroundById>b__0(UIEditableIconBaseController e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 23539
{

	// Fields
	public PhotoDecoretonsConfigDesc photoDecoretonsConfigDesc; // 0x10

	// Methods

	// RVA: 0x401F028 Offset: 0x401F028 VA: 0x401F028
	public void .ctor() { }

	// RVA: 0x401F030 Offset: 0x401F030 VA: 0x401F030
	internal bool <CheckOneEditBackgroundIsNumLimit>b__0(UIEditableIconBaseController e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPanelSize>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23540
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITakePhotoGroupController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x401F074 Offset: 0x401F074 VA: 0x401F074
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x401F0A0 Offset: 0x401F0A0 VA: 0x401F0A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x401F0A4 Offset: 0x401F0A4 VA: 0x401F0A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x401F2E8 Offset: 0x401F2E8 VA: 0x401F2E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x401F2F0 Offset: 0x401F2F0 VA: 0x401F2F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x401F330 Offset: 0x401F330 VA: 0x401F330 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
