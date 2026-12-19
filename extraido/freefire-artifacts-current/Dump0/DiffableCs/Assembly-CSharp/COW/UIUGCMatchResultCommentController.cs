// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCMatchResultCommentController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23724
{

	// Fields
	private const string FeedbackGuideClickedKey = "UGCMatchResultFeedbackGuideClicked_Account{0}";
	private UIUGCMatchResultCommentView m_View; // 0xF0
	private SceneEditSlotInfo m_SlotInfo; // 0xF8
	private WorkshopMatchResultData m_CreatorInfo; // 0x100
	private UIModelSceneEdit m_ModelSceneEdit; // 0x108
	private UIModelGroup m_ModelGroup; // 0x110
	private UIModelMapOpeningInfo m_ModelOpeningInfo; // 0x118
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0x120
	private UIModelRole m_ModelRole; // 0x128
	private UIModelWorkshopAchievement m_ModelWorkshopAchievement; // 0x130
	private UIUGCAchievementTipsBoxController m_AchievementTipsBoxController; // 0x138
	private uint m_PrivilegeRole; // 0x140
	private EUGCScene m_Src; // 0x144
	private bool m_CanBeSub; // 0x148
	private bool m_Subscribed; // 0x149
	private UIUGCMatchResultCommentController.ELikeState m_LikeState; // 0x14C
	private ulong m_LikeCount; // 0x150
	private ulong m_SubCount; // 0x158
	private uint m_ExpSpeed; // 0x160
	private uint m_PreExp; // 0x164
	private uint m_PreLevel; // 0x168
	private uint m_PreMaxExp; // 0x16C
	private WorkShopLevelExp m_PreData; // 0x170
	private uint m_NewExp; // 0x178
	private uint m_NewLevel; // 0x17C
	private uint m_NewMaxExp; // 0x180
	private WorkShopLevelExp m_NewData; // 0x188
	private string m_SurveyUrl; // 0x190
	private uint m_SurveyClickNum; // 0x198
	private ulong m_GroupID; // 0x1A0
	private bool m_IsSubsBefore; // 0x1A8
	private UIUGCMatchResultCommentController.ESubsAction m_SubsAction; // 0x1AC
	private bool m_IsClickMapComment; // 0x1B0
	private bool m_IsClickMoreMaps; // 0x1B1
	private bool m_IsClickNewGame; // 0x1B2
	public Action onCloseAction; // 0x1B8

	// Properties
	public UIUGCMatchResultCommentController.ELikeState LikeState { get; }
	public UIUGCMatchResultCommentController.ESubsAction SubscribeAction { get; }

	// Methods

	// RVA: 0x40BB94C Offset: 0x40BB94C VA: 0x40BB94C
	public UIUGCMatchResultCommentController.ELikeState get_LikeState() { }

	// RVA: 0x40BB9A4 Offset: 0x40BB9A4 VA: 0x40BB9A4
	public UIUGCMatchResultCommentController.ESubsAction get_SubscribeAction() { }

	// RVA: 0x40BB9FC Offset: 0x40BB9FC VA: 0x40BB9FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x40BBAA8 Offset: 0x40BBAA8 VA: 0x40BBAA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40BC57C Offset: 0x40BC57C VA: 0x40BC57C
	private string GetFeedbackGuideClickedKey() { }

	// RVA: 0x40BC444 Offset: 0x40BC444 VA: 0x40BC444
	private void RefreshFeedbackGuide() { }

	// RVA: 0x40BC684 Offset: 0x40BC684 VA: 0x40BC684
	private void MarkFeedbackGuideClicked() { }

	// RVA: 0x40BC754 Offset: 0x40BC754 VA: 0x40BC754 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x40BC900 Offset: 0x40BC900 VA: 0x40BC900 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x40BCC18 Offset: 0x40BCC18 VA: 0x40BCC18 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x40BCC78 Offset: 0x40BCC78 VA: 0x40BCC78
	public void SetViewData(SceneEditSlotInfo slotInfo, WorkshopMatchResultData creatorInfo) { }

	// RVA: 0x40BDD5C Offset: 0x40BDD5C VA: 0x40BDD5C
	private void RefreshAchievementTips() { }

	// RVA: 0x40BF228 Offset: 0x40BF228 VA: 0x40BF228 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40BFB30 Offset: 0x40BFB30 VA: 0x40BFB30
	private void OnCreatorHeadClick() { }

	// RVA: 0x40BFE20 Offset: 0x40BFE20 VA: 0x40BFE20
	private void OnClickExpButton() { }

	// RVA: 0x40BFEE0 Offset: 0x40BFEE0 VA: 0x40BFEE0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40BE4A8 Offset: 0x40BE4A8 VA: 0x40BE4A8
	private void RefreshCDNMapIcon(SceneEditSlotInfo info) { }

	// RVA: 0x40BFFEC Offset: 0x40BFFEC VA: 0x40BFFEC
	private void ReSizeMapSize() { }

	// RVA: 0x40BE9D4 Offset: 0x40BE9D4 VA: 0x40BE9D4
	private void RefreshIcon() { }

	// RVA: 0x40BEA7C Offset: 0x40BEA7C VA: 0x40BEA7C
	private void InitSubscribeState() { }

	// RVA: 0x40BF468 Offset: 0x40BF468 VA: 0x40BF468
	private void UpdateSubscribeState() { }

	// RVA: 0x40BE1F4 Offset: 0x40BE1F4 VA: 0x40BE1F4
	private void RefreshMapCreatorInfo() { }

	// RVA: 0x40BF8D0 Offset: 0x40BF8D0 VA: 0x40BF8D0
	private void RefreshFollowBtn() { }

	// RVA: 0x40BF6C8 Offset: 0x40BF6C8 VA: 0x40BF6C8
	private void RefreshFollowerCount() { }

	// RVA: 0x40C0388 Offset: 0x40C0388 VA: 0x40C0388
	private bool TryGetAuthorFollowerCount(out ulong followerCount) { }

	// RVA: 0x40BE35C Offset: 0x40BE35C VA: 0x40BE35C
	private void RequestAuthorFollowerCount() { }

	// RVA: 0x40C02B0 Offset: 0x40C02B0 VA: 0x40C02B0
	private void ShowDefaultCreatorHead() { }

	// RVA: 0x40C0518 Offset: 0x40C0518 VA: 0x40C0518
	private void OnRequestCreatorAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x40C0838 Offset: 0x40C0838 VA: 0x40C0838
	private void OnPrivilegeBtnClick() { }

	// RVA: 0x40C0A0C Offset: 0x40C0A0C VA: 0x40C0A0C
	private void OnFollowBtnClick() { }

	// RVA: 0x40BEC20 Offset: 0x40BEC20 VA: 0x40BEC20
	private void RefreshCreatorExpInfo() { }

	[IteratorStateMachine]
	// RVA: 0x40C0C58 Offset: 0x40C0C58 VA: 0x40C0C58
	private IEnumerator ExpUp(float CurExp, float NewExp, float MaxExp) { }

	[IteratorStateMachine]
	// RVA: 0x40C0D38 Offset: 0x40C0D38 VA: 0x40C0D38
	private IEnumerator PlayCreatorLevelUpAni() { }

	// RVA: 0x40C0E38 Offset: 0x40C0E38 VA: 0x40C0E38
	private void OnCloseMaskClick() { }

	// RVA: 0x40C0E9C Offset: 0x40C0E9C VA: 0x40C0E9C
	private void OnBtnShareClick() { }

	// RVA: 0x40C10F4 Offset: 0x40C10F4 VA: 0x40C10F4
	private void OnBtnFeedbackClick() { }

	// RVA: 0x40C144C Offset: 0x40C144C VA: 0x40C144C
	private void OnBtnSubscribeClick() { }

	// RVA: 0x40C1678 Offset: 0x40C1678 VA: 0x40C1678
	private void ShowConfirmWindow() { }

	// RVA: 0x40C1934 Offset: 0x40C1934 VA: 0x40C1934
	private void OnOkBtnClick() { }

	// RVA: 0x40C1A6C Offset: 0x40C1A6C VA: 0x40C1A6C
	private void OnCancelBtnClick() { }

	// RVA: 0x40C1C0C Offset: 0x40C1C0C VA: 0x40C1C0C
	public void OnMapBtnClick() { }

	// RVA: 0x40C1CE8 Offset: 0x40C1CE8 VA: 0x40C1CE8
	private void OnBtnLikeClick() { }

	// RVA: 0x40C1FB4 Offset: 0x40C1FB4 VA: 0x40C1FB4
	private void OnBtnDisLikeClick() { }

	// RVA: 0x40C21F4 Offset: 0x40C21F4 VA: 0x40C21F4
	private void OnBtnGameClick() { }

	// RVA: 0x40C2A64 Offset: 0x40C2A64 VA: 0x40C2A64
	private void OnPlayAgainConfirmBtnClick() { }

	// RVA: 0x40C2D18 Offset: 0x40C2D18 VA: 0x40C2D18
	private void PlayAgain() { }

	// RVA: 0x40C2F5C Offset: 0x40C2F5C VA: 0x40C2F5C
	private void OnGoToCraftlandConfirmBtnClick() { }

	// RVA: 0x40C31D8 Offset: 0x40C31D8 VA: 0x40C31D8
	private void OnSurveyBtnClick() { }

	// RVA: 0x40C32D8 Offset: 0x40C32D8 VA: 0x40C32D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40C32F8 Offset: 0x40C32F8 VA: 0x40C32F8
	private void <RefreshCDNMapIcon>b__56_0() { }

	[CompilerGenerated]
	// RVA: 0x40C33EC Offset: 0x40C33EC VA: 0x40C33EC
	private void <RefreshCDNMapIcon>b__56_1() { }

	[CompilerGenerated]
	// RVA: 0x40C34E0 Offset: 0x40C34E0 VA: 0x40C34E0
	private void <OnBtnGameClick>b__83_0() { }

	// RVA: 0x40C34E4 Offset: 0x40C34E4 VA: 0x40C34E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40C34EC Offset: 0x40C34EC VA: 0x40C34EC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x40C34F4 Offset: 0x40C34F4 VA: 0x40C34F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x40C34FC Offset: 0x40C34FC VA: 0x40C34FC
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELikeState // TypeDefIndex: 23718
{

	// Fields
	public int value__; // 0x0
	public const UIUGCMatchResultCommentController.ELikeState None = 0;
	public const UIUGCMatchResultCommentController.ELikeState Like = 1;
	public const UIUGCMatchResultCommentController.ELikeState DisLike = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESubsAction // TypeDefIndex: 23719
{

	// Fields
	public int value__; // 0x0
	public const UIUGCMatchResultCommentController.ESubsAction Cancel = 0;
	public const UIUGCMatchResultCommentController.ESubsAction None = 1;
	public const UIUGCMatchResultCommentController.ESubsAction Add = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 23720
{

	// Fields
	public UGCCreatorLabelConfig authorLabelConfig; // 0x10

	// Methods

	// RVA: 0x40BDD54 Offset: 0x40BDD54 VA: 0x40BDD54
	public void .ctor() { }

	// RVA: 0x40C3504 Offset: 0x40C3504 VA: 0x40C3504
	internal void <SetViewData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 23721
{

	// Fields
	public UIPopupMessageBoxController quitDialog; // 0x10

	// Methods

	// RVA: 0x40C2A5C Offset: 0x40C2A5C VA: 0x40C2A5C
	public void .ctor() { }

	// RVA: 0x40C36EC Offset: 0x40C36EC VA: 0x40C36EC
	internal void <OnBtnGameClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ExpUp>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23722
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCMatchResultCommentController <>4__this; // 0x20
	public float CurExp; // 0x28
	public float MaxExp; // 0x2C
	public float NewExp; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40C0DE0 Offset: 0x40C0DE0 VA: 0x40C0DE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40C36F8 Offset: 0x40C36F8 VA: 0x40C36F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40C36FC Offset: 0x40C36FC VA: 0x40C36FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40C3BD8 Offset: 0x40C3BD8 VA: 0x40C3BD8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40C3BE0 Offset: 0x40C3BE0 VA: 0x40C3BE0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40C3C20 Offset: 0x40C3C20 VA: 0x40C3C20 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayCreatorLevelUpAni>d__72 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23723
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCMatchResultCommentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40C0E0C Offset: 0x40C0E0C VA: 0x40C0E0C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40C3C28 Offset: 0x40C3C28 VA: 0x40C3C28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40C3C2C Offset: 0x40C3C2C VA: 0x40C3C2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40C408C Offset: 0x40C408C VA: 0x40C408C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40C4094 Offset: 0x40C4094 VA: 0x40C4094 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40C40D4 Offset: 0x40C40D4 VA: 0x40C40D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
