// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatBottomLeftController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19968
{

	// Fields
	public const int BOTTOM_LEFT_PANEL_DEPTH_OFFSET = 2;
	private UIChatBottomLeftView m_View; // 0xB0
	private UIModelChat m_ModelChat; // 0xB8
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0xC0
	private UIModelGroup m_ModelGroup; // 0xC8
	protected UICountDownController m_MutedCDCtrl; // 0xD0
	private UIChatFastMessagePanelController m_FastMessagePanelCtrl; // 0xD8
	private UIChatStickerController m_StickerController; // 0xE0
	private Vector3 m_NewMessageNodeOrgPos; // 0xE8
	private const int NEW_MESSAGE_NODE_OFFSET_Y = 90;
	private Coroutine m_CheckHintScrollCo; // 0xF8
	private HashSet<string> m_SloganSet; // 0x100
	private List<string> m_SloganKeys; // 0x108
	private string m_SloganKey; // 0x110
	private UIBaseChatController m_ParentCtrl; // 0x118
	private bool m_HasFirstShowFastMessagePanel; // 0x120
	private bool m_IsCommsChatPermissionViewShown; // 0x121
	private ulong m_WhisperAntiAddictionSessionTargetId; // 0x128
	private ChatChannelInfo m_CurShowChannel; // 0x130
	private UICountDownController m_SlienceCDCtrl; // 0x138

	// Properties
	private UIBaseChatController ParentCtrl { get; }
	public ChatChannelInfo CurShowChannel { get; }

	// Methods

	// RVA: 0x2E7C4C8 Offset: 0x2E7C4C8 VA: 0x2E7C4C8
	private UIBaseChatController get_ParentCtrl() { }

	// RVA: 0x2E7C668 Offset: 0x2E7C668 VA: 0x2E7C668
	public ChatChannelInfo get_CurShowChannel() { }

	// RVA: 0x2E7C750 Offset: 0x2E7C750 VA: 0x2E7C750
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E7C7FC Offset: 0x2E7C7FC VA: 0x2E7C7FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E7CF8C Offset: 0x2E7CF8C VA: 0x2E7CF8C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x2E7DA64 Offset: 0x2E7DA64 VA: 0x2E7DA64 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E7DAD0 Offset: 0x2E7DAD0 VA: 0x2E7DAD0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E7D688 Offset: 0x2E7D688 VA: 0x2E7D688
	private void RefreshSilenceView() { }

	// RVA: 0x2E7DB5C Offset: 0x2E7DB5C VA: 0x2E7DB5C
	private void OnEnterBtnClick() { }

	// RVA: 0x2E7DE70 Offset: 0x2E7DE70 VA: 0x2E7DE70
	private void OnNewMessageBtnClick() { }

	// RVA: 0x2E7DF54 Offset: 0x2E7DF54 VA: 0x2E7DF54
	private void OnOpenStickerBtnClick() { }

	// RVA: 0x2E7E0F8 Offset: 0x2E7E0F8 VA: 0x2E7E0F8
	private void OnMutedHintBtnClick() { }

	// RVA: 0x2E7E300 Offset: 0x2E7E300 VA: 0x2E7E300
	private void OnSpeakerClick() { }

	// RVA: 0x2E7E7A4 Offset: 0x2E7E7A4 VA: 0x2E7E7A4
	private void OnFastMessageClick() { }

	// RVA: 0x2E7EAF8 Offset: 0x2E7EAF8 VA: 0x2E7EAF8
	private void OnSloganBubbleBtnClick() { }

	// RVA: 0x2E7EF7C Offset: 0x2E7EF7C VA: 0x2E7EF7C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E8018C Offset: 0x2E8018C VA: 0x2E8018C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E7F6E4 Offset: 0x2E7F6E4 VA: 0x2E7F6E4
	public void RefreshContentNode() { }

	// RVA: 0x2E8030C Offset: 0x2E8030C VA: 0x2E8030C
	private void RefreshWhisperAntiAddictionQuerySession() { }

	// RVA: 0x2E805FC Offset: 0x2E805FC VA: 0x2E805FC
	private void RefreshCommsChatPermissionView() { }

	// RVA: 0x2E803C8 Offset: 0x2E803C8 VA: 0x2E803C8
	private void RefreshCrossRegionPrivateChatInputState() { }

	// RVA: 0x2E80800 Offset: 0x2E80800 VA: 0x2E80800
	private void ShowChatInputForbidden(string message) { }

	// RVA: 0x2E7FDCC Offset: 0x2E7FDCC VA: 0x2E7FDCC
	private void RefreshAntiAddictionBRView() { }

	// RVA: 0x2E80F60 Offset: 0x2E80F60 VA: 0x2E80F60
	private void ShowAntiAddictionHint(string hintText) { }

	// RVA: 0x2E80CD0 Offset: 0x2E80CD0 VA: 0x2E80CD0
	private bool IsSelfChatRestricted() { }

	// RVA: 0x2E81680 Offset: 0x2E81680 VA: 0x2E81680
	private bool IsClanChannel() { }

	// RVA: 0x2E81480 Offset: 0x2E81480 VA: 0x2E81480
	private bool IsScopedPublicChannel() { }

	// RVA: 0x2E81510 Offset: 0x2E81510 VA: 0x2E81510
	private bool HasRestrictedPlayerInScopedChannel(ref ChatRestrictionReason restrictionReason, ref string restrictedNickname) { }

	// RVA: 0x2E81774 Offset: 0x2E81774 VA: 0x2E81774
	private bool HasRestrictedClanChatSender(ref ChatRestrictionReason restrictionReason, ref string restrictedNickname) { }

	// RVA: 0x2E819D4 Offset: 0x2E819D4 VA: 0x2E819D4
	private bool HasRestrictedRoomPlayer(ref ChatRestrictionReason restrictionReason, ref string restrictedNickname) { }

	// RVA: 0x2E815E8 Offset: 0x2E815E8 VA: 0x2E815E8
	private void DeferCheckHintLabelScroll() { }

	[IteratorStateMachine]
	// RVA: 0x2E81AC8 Offset: 0x2E81AC8 VA: 0x2E81AC8
	private IEnumerator CoCheckHintLabelScroll() { }

	// RVA: 0x2E8092C Offset: 0x2E8092C VA: 0x2E8092C
	private bool CheckCanChatWithWhisperTarget(ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	// RVA: 0x2E8106C Offset: 0x2E8106C VA: 0x2E8106C
	private bool CheckGroupMemberHasOneCannotChatWith(ref ChatRestrictionReason restrictionReason, ref ulong restrictedMemberAccountId) { }

	// RVA: 0x2E80A74 Offset: 0x2E80A74 VA: 0x2E80A74
	private string GetBRChatRestrictionText(ChatRestrictionReason reason, ulong otherAccountId) { }

	// RVA: 0x2E813F0 Offset: 0x2E813F0 VA: 0x2E813F0
	private string GetBRChatRestrictionHintText(ChatRestrictionReason reason, ulong otherAccountId) { }

	// RVA: 0x2E80D40 Offset: 0x2E80D40 VA: 0x2E80D40
	private string GetBRChatRestrictionHintTextByNickname(ChatRestrictionReason reason, string nickname) { }

	// RVA: 0x2E81B7C Offset: 0x2E81B7C VA: 0x2E81B7C
	private string GetWhisperTargetNickname(ulong accountId) { }

	// RVA: 0x2E81C98 Offset: 0x2E81C98 VA: 0x2E81C98
	private string GetGroupMemberNickname(ulong accountId) { }

	// RVA: 0x2E81E8C Offset: 0x2E81E8C VA: 0x2E81E8C
	private char OnInputValidate(string text, int charIndex, char addedChar) { }

	// RVA: 0x2E81F80 Offset: 0x2E81F80 VA: 0x2E81F80
	public void SetNewMessageBtnVisible(bool v) { }

	// RVA: 0x2E823D8 Offset: 0x2E823D8 VA: 0x2E823D8
	private void CheckAndHideNewMessageTip() { }

	// RVA: 0x2E7F284 Offset: 0x2E7F284 VA: 0x2E7F284
	private void SetIngameHintState() { }

	// RVA: 0x2E7D008 Offset: 0x2E7D008 VA: 0x2E7D008
	public void RefreshSpeakerNum() { }

	// RVA: 0x2E824EC Offset: 0x2E824EC VA: 0x2E824EC
	public void RefreshInputContainer(string input) { }

	// RVA: 0x2E82568 Offset: 0x2E82568 VA: 0x2E82568
	public void RefreshInputContainerDefaultText(string defaultText) { }

	// RVA: 0x2E7D274 Offset: 0x2E7D274 VA: 0x2E7D274
	private void SetSloganBubble() { }

	// RVA: 0x2E7EE94 Offset: 0x2E7EE94 VA: 0x2E7EE94
	private string RandomSlogan() { }

	// RVA: 0x2E7F3F8 Offset: 0x2E7F3F8 VA: 0x2E7F3F8
	private void RefreshSlogan() { }

	// RVA: 0x2E7F500 Offset: 0x2E7F500 VA: 0x2E7F500
	private void DisposeMessage() { }

	// RVA: 0x2E825E4 Offset: 0x2E825E4 VA: 0x2E825E4
	private bool CheckMessageInSlogan(string message) { }

	// RVA: 0x2E8269C Offset: 0x2E8269C VA: 0x2E8269C
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x2E82750 Offset: 0x2E82750 VA: 0x2E82750
	public void SetChannel(ChatChannelInfo chatChannelInfo) { }

	// RVA: 0x2E827C8 Offset: 0x2E827C8 VA: 0x2E827C8
	public void ShowFastMessage(bool resetFirstShow = false) { }

	// RVA: 0x2E7E8E0 Offset: 0x2E7E8E0 VA: 0x2E7E8E0
	private void OpenFastMessagePanel() { }

	// RVA: 0x2E829C0 Offset: 0x2E829C0 VA: 0x2E829C0
	private void LateUpdate() { }

	// RVA: 0x2E82A20 Offset: 0x2E82A20 VA: 0x2E82A20
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E82ADC Offset: 0x2E82ADC VA: 0x2E82ADC
	private void <RefreshSilenceView>b__29_0() { }

	[CompilerGenerated]
	// RVA: 0x2E82AE0 Offset: 0x2E82AE0 VA: 0x2E82AE0
	private void <RefreshContentNode>b__39_0() { }

	// RVA: 0x2E82BC4 Offset: 0x2E82BC4 VA: 0x2E82BC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E82BCC Offset: 0x2E82BCC VA: 0x2E82BCC
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x2E82BD4 Offset: 0x2E82BD4 VA: 0x2E82BD4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E82BDC Offset: 0x2E82BDC VA: 0x2E82BDC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCheckHintLabelScroll>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19967
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChatBottomLeftController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2E82BE4 Offset: 0x2E82BE4 VA: 0x2E82BE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2E82C10 Offset: 0x2E82C10 VA: 0x2E82C10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2E82C14 Offset: 0x2E82C14 VA: 0x2E82C14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2E82E78 Offset: 0x2E82E78 VA: 0x2E82E78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2E82E80 Offset: 0x2E82E80 VA: 0x2E82E80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2E82EC0 Offset: 0x2E82EC0 VA: 0x2E82EC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
