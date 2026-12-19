// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_InGameFeedbackController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19604
{

	// Fields
	private UIHUDUGC_InGameFeedbackView m_View; // 0xB0
	private UGCFFPlatformModule m_Module; // 0xB8
	private UIModelSceneEdit m_SceneEditModel; // 0xC0
	private UIModelCraftlandProfile m_ProfileModel; // 0xC8
	private UIModelRole m_RoleModel; // 0xD0
	private SceneEditSlotInfo m_SlotInfo; // 0xD8
	private string m_ShareCode; // 0xE0
	private object m_GameContext; // 0xE8
	private int m_Generation; // 0xF0
	private UIBaseController m_OwnedPopup; // 0xF8
	private int m_AccountInfoRequestGeneration; // 0x100
	private string m_AccountInfoRequestShareCode; // 0x108
	private ulong m_AccountInfoRequestAuthorId; // 0x110
	private int m_AuthorInfoRequestGeneration; // 0x118
	private string m_AuthorInfoRequestShareCode; // 0x120
	private ulong m_AuthorInfoRequestAuthorId; // 0x128
	private UIClickMask m_ClickMask; // 0x130
	private int m_ClickMaskCreatedFrame; // 0x138
	private bool m_LastKnownSubscribed; // 0x13C
	private const ulong DebugAuthorId = 1;
	private bool m_DebugFollowing; // 0x13D
	private const int OwnedPopupDepthOffset = 100;

	// Methods

	// RVA: 0x2C60108 Offset: 0x2C60108 VA: 0x2C60108
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C601BC Offset: 0x2C601BC VA: 0x2C601BC
	public void Bind(UGCFFPlatformModule module, bool showContent) { }

	// RVA: 0x2C604CC Offset: 0x2C604CC VA: 0x2C604CC
	private bool IsDebugSimulation() { }

	// RVA: 0x2C60EF0 Offset: 0x2C60EF0 VA: 0x2C60EF0
	private void SetupDebugAuthorView() { }

	// RVA: 0x2C61018 Offset: 0x2C61018 VA: 0x2C61018 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C61560 Offset: 0x2C61560 VA: 0x2C61560 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2C6064C Offset: 0x2C6064C VA: 0x2C6064C
	public void ApplyState(int state) { }

	// RVA: 0x2C61934 Offset: 0x2C61934 VA: 0x2C61934
	private void CreateClickMask() { }

	// RVA: 0x2C618B8 Offset: 0x2C618B8 VA: 0x2C618B8
	private void DestroyClickMask() { }

	// RVA: 0x2C61B30 Offset: 0x2C61B30 VA: 0x2C61B30
	private void OnClickMaskTriggered() { }

	// RVA: 0x2C60774 Offset: 0x2C60774 VA: 0x2C60774
	public void RefreshState() { }

	// RVA: 0x2C61F7C Offset: 0x2C61F7C VA: 0x2C61F7C
	private void OnOpenClick() { }

	// RVA: 0x2C61BD0 Offset: 0x2C61BD0 VA: 0x2C61BD0
	private void OnCloseClick() { }

	// RVA: 0x2C61FE0 Offset: 0x2C61FE0 VA: 0x2C61FE0
	private void OnLikeClick() { }

	// RVA: 0x2C620D4 Offset: 0x2C620D4 VA: 0x2C620D4
	private void OnSubscribeClick() { }

	// RVA: 0x2C62380 Offset: 0x2C62380 VA: 0x2C62380
	private void OpenSubscriptionReplacementPopup() { }

	// RVA: 0x2C6262C Offset: 0x2C6262C VA: 0x2C6262C
	private void OpenSubscriptionAutoCoverConfirm() { }

	// RVA: 0x2C62BF0 Offset: 0x2C62BF0 VA: 0x2C62BF0
	private void OnSubscriptionAutoCoverConfirmed(UIBaseController popup) { }

	// RVA: 0x2C62D84 Offset: 0x2C62D84 VA: 0x2C62D84
	private void OnSubscriptionAutoCoverCanceled(UIBaseController popup) { }

	// RVA: 0x2C60D8C Offset: 0x2C60D8C VA: 0x2C60D8C
	private void RequestMapInfo() { }

	// RVA: 0x2C62E34 Offset: 0x2C62E34 VA: 0x2C62E34
	private void OnMapInfoLoaded(string requestedCode, int requestedGeneration, SceneEditSlotInfo info) { }

	// RVA: 0x2C632C0 Offset: 0x2C632C0 VA: 0x2C632C0
	private void OnAccountInfoLoaded(UiRequestAccountInfoFinishContext context) { }

	// RVA: 0x2C63690 Offset: 0x2C63690 VA: 0x2C63690
	private void OnCommentClick() { }

	// RVA: 0x2C638F8 Offset: 0x2C638F8 VA: 0x2C638F8
	private void OnFollowClick() { }

	// RVA: 0x2C63BBC Offset: 0x2C63BBC VA: 0x2C63BBC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C635E4 Offset: 0x2C635E4 VA: 0x2C635E4
	private void ShowDefaultCreatorHead() { }

	// RVA: 0x2C60AA0 Offset: 0x2C60AA0 VA: 0x2C60AA0
	private void ResetAuthorView() { }

	// RVA: 0x2C61C50 Offset: 0x2C61C50 VA: 0x2C61C50
	private void RefreshFollowerCount() { }

	// RVA: 0x2C63EC0 Offset: 0x2C63EC0 VA: 0x2C63EC0
	private bool TryGetAuthorFollowerCount(out ulong followerCount) { }

	// RVA: 0x2C63158 Offset: 0x2C63158 VA: 0x2C63158
	private void RequestAuthorFollowerCount() { }

	// RVA: 0x2C629FC Offset: 0x2C629FC VA: 0x2C629FC
	private void EnsureOwnedPopupDepth(UIPopupWindowController popup) { }

	// RVA: 0x2C64050 Offset: 0x2C64050 VA: 0x2C64050
	private int GetSelfPanelDepth() { }

	// RVA: 0x2C6414C Offset: 0x2C6414C VA: 0x2C6414C
	private bool HasOpenOwnedPopup() { }

	// RVA: 0x2C60C90 Offset: 0x2C60C90 VA: 0x2C60C90
	private void CloseOwnedPopup() { }

	// RVA: 0x2C6422C Offset: 0x2C6422C VA: 0x2C6422C
	private void OnOwnedPopupClosed(UIBaseController popup) { }

	// RVA: 0x2C60538 Offset: 0x2C60538 VA: 0x2C60538
	private bool IsCurrentContext() { }

	// RVA: 0x2C642D8 Offset: 0x2C642D8 VA: 0x2C642D8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C6436C Offset: 0x2C6436C VA: 0x2C6436C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C643F4 Offset: 0x2C643F4 VA: 0x2C643F4
	private bool <CreateClickMask>b__28_0() { }

	// RVA: 0x2C6443C Offset: 0x2C6443C VA: 0x2C6443C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C64444 Offset: 0x2C64444 VA: 0x2C64444
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 19601
{

	// Fields
	public UIHUDUGC_InGameFeedbackController <>4__this; // 0x10
	public UISceneEditSubscriptionV2Controller ctrl; // 0x18

	// Methods

	// RVA: 0x2C629F4 Offset: 0x2C629F4 VA: 0x2C629F4
	public void .ctor() { }

	// RVA: 0x2C6444C Offset: 0x2C6444C VA: 0x2C6444C
	internal void <OpenSubscriptionReplacementPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 19602
{

	// Fields
	public UIHUDUGC_InGameFeedbackController <>4__this; // 0x10
	public UISecondConfirmSmallContoller ctrl; // 0x18

	// Methods

	// RVA: 0x2C62BE8 Offset: 0x2C62BE8 VA: 0x2C62BE8
	public void .ctor() { }

	// RVA: 0x2C6446C Offset: 0x2C6446C VA: 0x2C6446C
	internal void <OpenSubscriptionAutoCoverConfirm>b__0() { }

	// RVA: 0x2C6448C Offset: 0x2C6448C VA: 0x2C6448C
	internal void <OpenSubscriptionAutoCoverConfirm>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 19603
{

	// Fields
	public UIHUDUGC_InGameFeedbackController <>4__this; // 0x10
	public string requestedCode; // 0x18
	public int requestedGeneration; // 0x20

	// Methods

	// RVA: 0x2C62E2C Offset: 0x2C62E2C VA: 0x2C62E2C
	public void .ctor() { }

	// RVA: 0x2C644AC Offset: 0x2C644AC VA: 0x2C644AC
	internal void <RequestMapInfo>b__0(SceneEditSlotInfo info) { }
}
