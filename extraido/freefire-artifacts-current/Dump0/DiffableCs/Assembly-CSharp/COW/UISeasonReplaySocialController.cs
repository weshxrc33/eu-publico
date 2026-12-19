// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonReplaySocialController : UIBaseController, IUISeasonReplayItem, IUIModelDataChangeObserver // TypeDefIndex: 23433
{

	// Fields
	private UISeasonReplaySocialView m_View; // 0xB0
	private UIModelSeasonReplay m_ModelSeasonReplay; // 0xB8
	private UIModelProfile m_ModelProfile; // 0xC0
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0xC8
	private List<UISeasonReplaySocialItemController> m_FriendList; // 0xD0
	private List<SeasonReplayFriendData> m_FriendListData; // 0xD8
	private List<UISeasonReplaySocialSocialTabController> m_SocialTabCtrlList; // 0xE0
	private List<UISeasonReplaySocialSocialTagController> m_SocialTagCtrlList; // 0xE8
	private UINewDownloadInfoController m_DownloadInfoController; // 0xF0
	private OrderedDictionary<uint, List<List<SeasonReplayFriendData>>> m_RelationToFriendShowDataDic; // 0xF8
	private Dictionary<ulong, SeasonReplaySocialGroupPhotoAvatar> m_AccountIDToAvatarDic; // 0x100
	private List<UIMaleAvatar> m_CreatedAvatar; // 0x108
	private ESeasonReplaySocialRelationTag m_SeasonReplaySocialRelationTag; // 0x110
	private GroupPhotoTemplateData m_PhotoTemplateData; // 0x118
	private static List<string> LayerMaskList; // 0x0
	public const uint MaxShowCount = 3;
	public const uint SocialDuoPhotoTemplateId = 284048208;
	public const uint SocialDuoNegativePhotoTemplateId = 284310352;
	public const uint SocialTriplePhotoTemplateId = 284113744;
	public const uint SocialSquadPhotoTemplateId = 284244816;
	public const uint SocialSquadWorshipPhotoTemplateId = 284441424;
	public bool m_IsV2; // 0x120
	private bool m_PoseReady; // 0x121
	private bool m_AvatarProfileReady; // 0x122
	private GameObject m_PoseCamera; // 0x128
	private bool m_IsBR; // 0x130
	private bool m_IsLoneWolf; // 0x131
	private bool m_BrrimOn; // 0x132
	private Color CenterBGSelectedColor; // 0x134
	private Color CenterBGUnSelectedColor; // 0x144
	private const string OutAnimStr = "UIFX_UISeasonReplaySocial_NormalContainer_Out";
	private const string V2OutAnimStr = "UIFX_UISeasonReplaySocial_NormalV2Container_Out";
	private const string InAnimStr = "UIFX_UISeasonReplaySocial_NormalContainer_In";
	private const string V2InAnimStr = "UIFX_UISeasonReplaySocial_NormalV2Container_In";
	private const string ClickAnimStr = "UIFX_UISeasonReplaySocial_NormalContainer_Click";
	private const string LonelyOutAnimStr = "UIFX_UISeasonReplaySocial_LoneWolfContainer_Out";
	private const string LoneLyInAnimStr = "UIFX_UISeasonReplaySocial_LoneWolfContainer_In";
	private const string SeasonReplayTakePhotoBubbleKey = "SeasonReplayTakePhotoBubbleKey";
	public const string SeasonReplayTakePhotoHudBubbleKey = "SeasonReplayTakePhotoHudBubbleKey";
	private uint m_Ticket_SEASONREPLAYSOCIALNORMAL_UIFX; // 0x154
	private uint m_Ticket_SEASONREPLAYSOCIALLONEWOLF_UIFX; // 0x158
	private int m_CurrentSelectIdx; // 0x15C
	private int m_PreSelectIdx; // 0x160
	private UICSRankIconController m_CSRankIconController; // 0x168
	private UIBRRankIconController m_BRRankIconController; // 0x170
	private Color PositiveLabelTopCol; // 0x178
	private Color PositiveLabelBottomCol; // 0x188
	private Color PositiveLabelLineCol; // 0x198
	private Color NegativeLabelTopCol; // 0x1A8
	private Color NegativeLabelBottomCol; // 0x1B8
	private Color NegativeLabelLineCol; // 0x1C8
	private Color PositiveLine12Col; // 0x1D8
	private Color PositiveLine34Col; // 0x1E8
	private Color PositiveBgCol; // 0x1F8
	private Color NegativeLine12Col; // 0x208
	private Color NegativeLine34Col; // 0x218
	private Color NegativeBgCol; // 0x228
	private List<UISprite> m_ViewBgList; // 0x238
	private Vector2 DragStartPos; // 0x240
	private UISprite[] m_CenterBGArray; // 0x248

	// Properties
	private UISeasonReplayController Parent { get; }

	// Methods

	// RVA: 0x3F7F6DC Offset: 0x3F7F6DC VA: 0x3F7F6DC
	private UISeasonReplayController get_Parent() { }

	// RVA: 0x3F7F7A4 Offset: 0x3F7F7A4 VA: 0x3F7F7A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F7F850 Offset: 0x3F7F850 VA: 0x3F7F850 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F80468 Offset: 0x3F80468 VA: 0x3F80468 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F8059C Offset: 0x3F8059C VA: 0x3F8059C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F80608 Offset: 0x3F80608 VA: 0x3F80608
	public void EnableBRRIMON() { }

	// RVA: 0x3F804D4 Offset: 0x3F804D4 VA: 0x3F804D4
	public void ResetBRRIMON() { }

	// RVA: 0x3F806A4 Offset: 0x3F806A4 VA: 0x3F806A4
	private void SocialGuidelShow(string data) { }

	// RVA: 0x3F80854 Offset: 0x3F80854 VA: 0x3F80854
	private void OnScorllBtnDragStart(GameObject go) { }

	// RVA: 0x3F80ACC Offset: 0x3F80ACC VA: 0x3F80ACC
	private void OnScorllBtnButtonEnd(GameObject go) { }

	// RVA: 0x3F80F9C Offset: 0x3F80F9C VA: 0x3F80F9C
	private void OnScorllBtnClick(GameObject go) { }

	// RVA: 0x3F81600 Offset: 0x3F81600 VA: 0x3F81600
	private void OnAsyncLoadResFinished(uint ticket, bool success, Object obj) { }

	// RVA: 0x3F817B4 Offset: 0x3F817B4 VA: 0x3F817B4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F81AB4 Offset: 0x3F81AB4 VA: 0x3F81AB4
	private void RefreshLike(SeasonReplayFriendData data) { }

	// RVA: 0x3F81CA8 Offset: 0x3F81CA8 VA: 0x3F81CA8 Slot: 56
	public void Selected(bool isFirstEnter) { }

	[IteratorStateMachine]
	// RVA: 0x3F8300C Offset: 0x3F8300C VA: 0x3F8300C
	private IEnumerator PlayInAnim(bool isFirstEnter) { }

	// RVA: 0x3F81DB8 Offset: 0x3F81DB8 VA: 0x3F81DB8
	public void ShowPose() { }

	// RVA: 0x3F830D8 Offset: 0x3F830D8 VA: 0x3F830D8
	public void HidePose() { }

	// RVA: 0x3F832E0 Offset: 0x3F832E0 VA: 0x3F832E0 Slot: 57
	public void UnSelected() { }

	// RVA: 0x3F834E0 Offset: 0x3F834E0 VA: 0x3F834E0
	public void OnSocialTabClick(ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x3F84DDC Offset: 0x3F84DDC VA: 0x3F84DDC
	private void RefreshSocialTags() { }

	// RVA: 0x3F83BE0 Offset: 0x3F83BE0 VA: 0x3F83BE0
	private void RefreshCamera() { }

	// RVA: 0x3F81F58 Offset: 0x3F81F58 VA: 0x3F81F58
	private void RefreshPoseDownloading() { }

	// RVA: 0x3F840A4 Offset: 0x3F840A4 VA: 0x3F840A4
	private void RefreshAllAvatar() { }

	// RVA: 0x3F85388 Offset: 0x3F85388 VA: 0x3F85388
	private void RefreshAvatarClothes(ulong accountId) { }

	// RVA: 0x3F854EC Offset: 0x3F854EC VA: 0x3F854EC Slot: 61
	public void HideView() { }

	// RVA: 0x3F85560 Offset: 0x3F85560 VA: 0x3F85560 Slot: 59
	public void HidePreview() { }

	// RVA: 0x3F855BC Offset: 0x3F855BC VA: 0x3F855BC Slot: 60
	public void RecoverPreview() { }

	// RVA: 0x3F8233C Offset: 0x3F8233C VA: 0x3F8233C
	public void RefreshDataView() { }

	// RVA: 0x3F85B40 Offset: 0x3F85B40 VA: 0x3F85B40
	private bool IsPositive(EFriend.SeasonReplayFriendTag tag) { }

	// RVA: 0x3F85618 Offset: 0x3F85618 VA: 0x3F85618
	private void RefreshPositiveNegativeView(EFriend.SeasonReplayFriendTag tag) { }

	// RVA: 0x3F85BB0 Offset: 0x3F85BB0 VA: 0x3F85BB0
	public void OnLikeBtnClick() { }

	// RVA: 0x3F85EEC Offset: 0x3F85EEC VA: 0x3F85EEC
	private void OnSummaryBtnClick() { }

	// RVA: 0x3F86018 Offset: 0x3F86018 VA: 0x3F86018
	private void OnTakePhotoBtnClick() { }

	// RVA: 0x3F86B0C Offset: 0x3F86B0C VA: 0x3F86B0C
	private void ProcessFriendListData(ESeasonReplaySocialRelationTag tag) { }

	// RVA: 0x3F86BFC Offset: 0x3F86BFC VA: 0x3F86BFC Slot: 58
	public void Init(bool isBR) { }

	// RVA: 0x3F80770 Offset: 0x3F80770 VA: 0x3F80770
	private void ShowGuide() { }

	// RVA: 0x3F87E88 Offset: 0x3F87E88 VA: 0x3F87E88 Slot: 62
	public CombineScreenshotData BeforeCombineShare() { }

	// RVA: 0x3F87F04 Offset: 0x3F87F04 VA: 0x3F87F04 Slot: 63
	public void AfterCombineShare() { }

	// RVA: 0x3F88158 Offset: 0x3F88158 VA: 0x3F88158 Slot: 64
	public void PrepareControllerBeforeScreenshot() { }

	// RVA: 0x3F88228 Offset: 0x3F88228 VA: 0x3F88228 Slot: 66
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F882E4 Offset: 0x3F882E4 VA: 0x3F882E4 Slot: 65
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F88674 Offset: 0x3F88674 VA: 0x3F88674
	public void .ctor() { }

	// RVA: 0x3F888C4 Offset: 0x3F888C4 VA: 0x3F888C4
	private static void .cctor() { }

	// RVA: 0x3F88B84 Offset: 0x3F88B84 VA: 0x3F88B84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F88B8C Offset: 0x3F88B8C VA: 0x3F88B8C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3F88B94 Offset: 0x3F88B94 VA: 0x3F88B94
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3F88B9C Offset: 0x3F88B9C VA: 0x3F88B9C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23430
{

	// Fields
	public static readonly UISeasonReplaySocialController.<>c <>9; // 0x0
	public static Action <>9__82_0; // 0x8

	// Methods

	// RVA: 0x3F88BA4 Offset: 0x3F88BA4 VA: 0x3F88BA4
	private static void .cctor() { }

	// RVA: 0x3F88C08 Offset: 0x3F88C08 VA: 0x3F88C08
	public void .ctor() { }

	// RVA: 0x3F88C10 Offset: 0x3F88C10 VA: 0x3F88C10
	internal void <RefreshPoseDownloading>b__82_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 23431
{

	// Fields
	public SeasonReplayFriendData data; // 0x10

	// Methods

	// RVA: 0x3F88C14 Offset: 0x3F88C14 VA: 0x3F88C14
	public void .ctor() { }

	// RVA: 0x3F88C1C Offset: 0x3F88C1C VA: 0x3F88C1C
	internal bool <RefreshLike>b__0(ulong id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayInAnim>d__75 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23432
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplaySocialController <>4__this; // 0x20
	public bool isFirstEnter; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F88C40 Offset: 0x3F88C40 VA: 0x3F88C40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F88C6C Offset: 0x3F88C6C VA: 0x3F88C6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F88C70 Offset: 0x3F88C70 VA: 0x3F88C70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F88FFC Offset: 0x3F88FFC VA: 0x3F88FFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F89004 Offset: 0x3F89004 VA: 0x3F89004 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F89044 Offset: 0x3F89044 VA: 0x3F89044 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
