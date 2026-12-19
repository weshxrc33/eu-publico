// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbyContainerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21610
{

	// Fields
	private UIHudLobbyContainerView m_View; // 0xB0
	private UILobbyV2StartGameController m_StartGameController; // 0xB8
	private UILobbyV2InviteGroupBoxController m_InviteGroupBox; // 0xC0
	private UIGameModeMainController m_GameModeMainController; // 0xC8
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xD0
	private UIModelGroup m_ModelGroup; // 0xD8
	private UIClickMask m_ClickMask; // 0xE0
	private UIBriefBoxController m_BriefBoxCtrl; // 0xE8
	private float MovingSpeed; // 0xF0
	private int StartGamePanelDepth; // 0xF4
	public UIPopupMessageBoxController m_MessageBox; // 0xF8

	// Methods

	// RVA: 0x36B2890 Offset: 0x36B2890 VA: 0x36B2890
	public static ResourceID GetResourceID() { }

	// RVA: 0x36B293C Offset: 0x36B293C VA: 0x36B293C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36B2AD8 Offset: 0x36B2AD8 VA: 0x36B2AD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36B2B3C Offset: 0x36B2B3C VA: 0x36B2B3C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x36B36A0 Offset: 0x36B36A0 VA: 0x36B36A0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x36B3558 Offset: 0x36B3558 VA: 0x36B3558
	private void OnChangeGroupId() { }

	// RVA: 0x36B3730 Offset: 0x36B3730 VA: 0x36B3730
	private void OnRefuseNtf(GroupRefuseNtfContext ctx) { }

	// RVA: 0x36B3C18 Offset: 0x36B3C18 VA: 0x36B3C18
	private void OnDismissNtf(GroupDismissNtfContext ctx) { }

	// RVA: 0x36B3F90 Offset: 0x36B3F90 VA: 0x36B3F90
	private void ShowGroupMessageBox(string details = "", string title = "", Action cb) { }

	// RVA: 0x36B432C Offset: 0x36B432C VA: 0x36B432C
	private void OnLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x36B4734 Offset: 0x36B4734 VA: 0x36B4734
	private void OnAcceptJoinNtf(object[] data) { }

	// RVA: 0x36B48BC Offset: 0x36B48BC VA: 0x36B48BC
	private void OnClickClickMask() { }

	// RVA: 0x36B495C Offset: 0x36B495C VA: 0x36B495C
	private void OnOpenBriefBox(UiOpenBriefBoxContext data) { }

	// RVA: 0x36B4BD8 Offset: 0x36B4BD8 VA: 0x36B4BD8
	private void OnOpenMapPanel(UiOpenmappanelContext ctx) { }

	// RVA: 0x36B510C Offset: 0x36B510C VA: 0x36B510C
	private void OnOpenGroup(UiOpengroupContext ctx) { }

	// RVA: 0x36B58B8 Offset: 0x36B58B8 VA: 0x36B58B8
	private void OnShowTagDownloadPopup(UiShowTagDownloadPopupwindowContext ctx) { }

	// RVA: 0x36B5F94 Offset: 0x36B5F94 VA: 0x36B5F94
	private void OnCancelDownload() { }

	// RVA: 0x36B6050 Offset: 0x36B6050 VA: 0x36B6050
	private void OnShowDownloadPopup(UiShowDownloadPopupwindowContext ctx) { }

	// RVA: 0x36B69C8 Offset: 0x36B69C8 VA: 0x36B69C8
	private void OnGroupErr() { }

	// RVA: 0x36B336C Offset: 0x36B336C VA: 0x36B336C
	private void OpenInviteGroupBox(GroupInviteMemberType defaultInviteType = 0) { }

	// RVA: 0x36B6AD0 Offset: 0x36B6AD0 VA: 0x36B6AD0
	private void ShowContainer() { }

	// RVA: 0x36B6DE4 Offset: 0x36B6DE4 VA: 0x36B6DE4
	private void HideContainer() { }

	// RVA: 0x36B6D20 Offset: 0x36B6D20 VA: 0x36B6D20
	private void SetControllerState(UIBaseController ctrl, bool state) { }

	// RVA: 0x36B34E0 Offset: 0x36B34E0 VA: 0x36B34E0
	public void SetState(bool state) { }

	// RVA: 0x36B6FC4 Offset: 0x36B6FC4 VA: 0x36B6FC4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x36B7114 Offset: 0x36B7114 VA: 0x36B7114 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x36B71A0 Offset: 0x36B71A0 VA: 0x36B71A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36B7240 Offset: 0x36B7240 VA: 0x36B7240
	private void <OnUIOpen>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x36B72A4 Offset: 0x36B72A4 VA: 0x36B72A4
	private void <ShowContainer>b__31_0() { }

	// RVA: 0x36B7308 Offset: 0x36B7308 VA: 0x36B7308
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36B7310 Offset: 0x36B7310 VA: 0x36B7310
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36B7318 Offset: 0x36B7318 VA: 0x36B7318
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x36B7320 Offset: 0x36B7320 VA: 0x36B7320
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21606
{

	// Fields
	public static readonly UIHudLobbyContainerController.<>c <>9; // 0x0
	public static Converter<MapModeData, uint> <>9__25_0; // 0x8
	public static Action <>9__28_0; // 0x10
	public static Action <>9__28_1; // 0x18
	public static EventDelegate.Callback <>9__28_2; // 0x20
	public static Action <>9__28_5; // 0x28
	public static EventDelegate.Callback <>9__28_6; // 0x30

	// Methods

	// RVA: 0x36B7328 Offset: 0x36B7328 VA: 0x36B7328
	private static void .cctor() { }

	// RVA: 0x36B738C Offset: 0x36B738C VA: 0x36B738C
	public void .ctor() { }

	// RVA: 0x36B7394 Offset: 0x36B7394 VA: 0x36B7394
	internal uint <OnOpenGroup>b__25_0(MapModeData x) { }

	// RVA: 0x36B73AC Offset: 0x36B73AC VA: 0x36B73AC
	internal void <OnShowDownloadPopup>b__28_0() { }

	// RVA: 0x36B7444 Offset: 0x36B7444 VA: 0x36B7444
	internal void <OnShowDownloadPopup>b__28_1() { }

	// RVA: 0x36B755C Offset: 0x36B755C VA: 0x36B755C
	internal void <OnShowDownloadPopup>b__28_2() { }

	// RVA: 0x36B7674 Offset: 0x36B7674 VA: 0x36B7674
	internal void <OnShowDownloadPopup>b__28_5() { }

	// RVA: 0x36B778C Offset: 0x36B778C VA: 0x36B778C
	internal void <OnShowDownloadPopup>b__28_6() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 21607
{

	// Fields
	public Action cb; // 0x10

	// Methods

	// RVA: 0x36B78A4 Offset: 0x36B78A4 VA: 0x36B78A4
	public void .ctor() { }

	// RVA: 0x36B78AC Offset: 0x36B78AC VA: 0x36B78AC
	internal void <ShowGroupMessageBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 21608
{

	// Fields
	public UIModelOptionalDownload model; // 0x10
	public List<uint> tagList; // 0x18
	public UiShowTagDownloadPopupwindowContext ctx; // 0x20
	public ResDownloadType resType; // 0x28
	public EventLogger.ClickType clickType; // 0x2C
	public string clickString; // 0x30

	// Methods

	// RVA: 0x36B78C8 Offset: 0x36B78C8 VA: 0x36B78C8
	public void .ctor() { }

	// RVA: 0x36B78D0 Offset: 0x36B78D0 VA: 0x36B78D0
	internal void <OnShowTagDownloadPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 21609
{

	// Fields
	public UIModelOptionalDownload modelOptionalDwonload; // 0x10
	public List<ResourceID> target_id; // 0x18
	public UGCSimpleDownloadTask ugcDownloadTask; // 0x20
	public bool downloadAllResOfGameMode; // 0x28
	public UiShowDownloadPopupwindowContext ctx; // 0x30
	public ResDownloadType resType; // 0x38
	public UIModelMapOpeningInfo modelMap; // 0x40
	public Action <>9__4; // 0x48

	// Methods

	// RVA: 0x36B7E7C Offset: 0x36B7E7C VA: 0x36B7E7C
	public void .ctor() { }

	// RVA: 0x36B7E84 Offset: 0x36B7E84 VA: 0x36B7E84
	internal void <OnShowDownloadPopup>b__3() { }

	// RVA: 0x36B86E0 Offset: 0x36B86E0 VA: 0x36B86E0
	internal void <OnShowDownloadPopup>b__4() { }
}
