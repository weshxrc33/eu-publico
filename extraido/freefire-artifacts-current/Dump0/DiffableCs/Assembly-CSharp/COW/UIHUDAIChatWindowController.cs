// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDAIChatWindowController : UIBaseController, IAIChatDraggableItem, SpeechRecognition.ISpeechRecognitionObserver // TypeDefIndex: 15849
{

	// Fields
	private UIHUDAIChatWindowView m_View; // 0xB0
	private UIModelAIChat m_ModelAIChat; // 0xB8
	private uint m_DelayCallBuildMessageList; // 0xC0
	private UIChatBaseContainerController m_ContainerCtrl; // 0xC8
	private List<AIMessageInfo> m_MessageList; // 0xD0
	private bool m_RebuildMessageListTable2; // 0xD8
	private UIHUDAIChatParentController m_ParentCtrl; // 0xE0
	private GameObject ContentNode; // 0xE8
	private UIScrollView MessageList; // 0xF0
	private GameObject EmptyNode; // 0xF8
	private UITable2 MessageListTable2; // 0x100
	protected int lastItemIndex; // 0x108
	protected int firstItemIndex; // 0x10C
	protected const int ITEM_COUNT_PERPAGE = 10;
	protected UIHUDAIChatMessageItemController m_TempMessageItem; // 0x110
	protected int ScrollViewWidth; // 0x118
	protected UITable2.Margin MessageMargin; // 0x120
	private int BannerOffset; // 0x128
	private bool m_IsRecording; // 0x12C
	private const int INPUT_BG_LENGTH_NO_MICROPHONE = 276;
	private const int INPUT_BG_LENGTH_WITH_MICROPHONE = 222;
	private const int INPUT_BG_LENGTH_WITH_MICROPHONE_V2 = 272;
	private const int INPUT_LABEL_LENGTH_NO_MICROPHONE = 258;
	private const int INPUT_LABEL_LENGTH_WITH_MICROPHONE = 204;
	private const int INPUT_LABEL_LENGTH_WITH_MICROPHONE_V2 = 224;
	private Color TIME_NOT_ENOUGH_COLOR; // 0x130
	private Color TIME_NORMAL_COLOR; // 0x140
	private Coroutine m_WaitForBase64DataCoroutine; // 0x150
	private float m_CurrentRecordTimeLength; // 0x158
	private uint m_RecordingDelayCall; // 0x15C
	private uint m_WaitGameVoicePauseDelayCall; // 0x160
	private bool m_IsWaitingChannelPause; // 0x164
	private bool m_IsRecordingToShort; // 0x165
	private bool m_IsPermissionCheckFinish; // 0x166
	private float RECORDING_TIME_LENGTH; // 0x168
	private float VAILD_TIME_LENGTH; // 0x16C
	private Coroutine m_StartRecordingCor; // 0x170
	private string m_CurInputString; // 0x178
	private bool m_IsSpeechRecognitionFinal; // 0x180

	// Methods

	// RVA: 0x1B0DF6C Offset: 0x1B0DF6C VA: 0x1B0DF6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B0E010 Offset: 0x1B0E010 VA: 0x1B0E010 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B0EB24 Offset: 0x1B0EB24 VA: 0x1B0EB24 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1B0ECC0 Offset: 0x1B0ECC0 VA: 0x1B0ECC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1B0EF8C Offset: 0x1B0EF8C VA: 0x1B0EF8C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1B0BA38 Offset: 0x1B0BA38 VA: 0x1B0BA38
	public void UpdateMessageList(bool rebuild) { }

	// RVA: 0x1B0F3DC Offset: 0x1B0F3DC VA: 0x1B0F3DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1B0A250 Offset: 0x1B0A250 VA: 0x1B0A250 Slot: 56
	public void SetContainerWidgetPosition(Vector3 location) { }

	// RVA: 0x1B0A1D4 Offset: 0x1B0A1D4 VA: 0x1B0A1D4 Slot: 57
	public Vector2 GetContainerWidgetSize() { }

	// RVA: 0x1B0F8A0 Offset: 0x1B0F8A0 VA: 0x1B0F8A0 Slot: 58
	public Transform GetContainerWidgetTransform() { }

	// RVA: 0x1B092EC Offset: 0x1B092EC VA: 0x1B092EC Slot: 59
	public bool IsDragging() { }

	// RVA: 0x1B0F11C Offset: 0x1B0F11C VA: 0x1B0F11C Slot: 60
	public Vector2 GetBound() { }

	// RVA: 0x1B0F908 Offset: 0x1B0F908 VA: 0x1B0F908
	public void RefreshContentNode() { }

	// RVA: 0x1B0F1A8 Offset: 0x1B0F1A8 VA: 0x1B0F1A8
	public void RefreshContentNodeBaseView() { }

	// RVA: 0x1B0C234 Offset: 0x1B0C234 VA: 0x1B0C234
	public void RefreshLastMessage() { }

	// RVA: 0x1B10560 Offset: 0x1B10560 VA: 0x1B10560
	public void RefreshTargetMessage(int messageIndex, int error) { }

	// RVA: 0x1B0F260 Offset: 0x1B0F260 VA: 0x1B0F260
	public void RebuildMessageList() { }

	// RVA: 0x1B0F308 Offset: 0x1B0F308 VA: 0x1B0F308
	public void UpdateNewMessageList() { }

	// RVA: 0x1B10980 Offset: 0x1B10980 VA: 0x1B10980
	protected void RebuildMessageListTable2(int fromIndex, int toIndex, bool isRebuild) { }

	// RVA: 0x1B09378 Offset: 0x1B09378 VA: 0x1B09378
	public UIWidget GetMaskWidget() { }

	// RVA: 0x1B093D8 Offset: 0x1B093D8 VA: 0x1B093D8
	public void SetDepth(int depth) { }

	// RVA: 0x1B0B15C Offset: 0x1B0B15C VA: 0x1B0B15C
	public void RefreshChatBottomBtn(bool canChat) { }

	// RVA: 0x1B0FA50 Offset: 0x1B0FA50 VA: 0x1B0FA50
	private UIChatBaseContainerController GetOrCreateContainerCtrl() { }

	// RVA: 0x1B0FCB8 Offset: 0x1B0FCB8 VA: 0x1B0FCB8
	private void InitChatTemplate() { }

	// RVA: 0x1B0FF64 Offset: 0x1B0FF64 VA: 0x1B0FF64
	private void RefreshChatBottomLeft() { }

	// RVA: 0x1B11428 Offset: 0x1B11428 VA: 0x1B11428 Slot: 67
	public virtual void GetMessageList() { }

	// RVA: 0x1B10054 Offset: 0x1B10054 VA: 0x1B10054
	private void RefreshDefaultContent() { }

	// RVA: 0x1B101CC Offset: 0x1B101CC VA: 0x1B101CC
	private Vector2 GetItemSize(AIMessageInfo info) { }

	// RVA: 0x1B103DC Offset: 0x1B103DC VA: 0x1B103DC
	private void ScrollToBottom() { }

	// RVA: 0x1B11544 Offset: 0x1B11544 VA: 0x1B11544
	private void OnScrollToBottomBtnClick() { }

	// RVA: 0x1B115C4 Offset: 0x1B115C4 VA: 0x1B115C4
	private void OnHelpBtnClick() { }

	// RVA: 0x1B11A7C Offset: 0x1B11A7C VA: 0x1B11A7C
	private void OnStopMoving() { }

	// RVA: 0x1B11CE8 Offset: 0x1B11CE8 VA: 0x1B11CE8
	private bool NeedShowScrollBottomBtn() { }

	// RVA: 0x1B11B70 Offset: 0x1B11B70 VA: 0x1B11B70
	private bool IsAtTop() { }

	// RVA: 0x1B110CC Offset: 0x1B110CC VA: 0x1B110CC
	public bool IsAtBottom() { }

	// RVA: 0x1B0EC6C Offset: 0x1B0EC6C VA: 0x1B0EC6C
	private void ResetDefaultInputValue() { }

	// RVA: 0x1B11E78 Offset: 0x1B11E78 VA: 0x1B11E78
	public void OnAIChatFastChatClick(string fastChat) { }

	// RVA: 0x1B1226C Offset: 0x1B1226C VA: 0x1B1226C
	private void OnEnterBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x1B12AB8 Offset: 0x1B12AB8 VA: 0x1B12AB8
	private IEnumerator WaitForBase64Data(ConvertAudioReturnParams convertResult) { }

	// RVA: 0x1B12B88 Offset: 0x1B12B88 VA: 0x1B12B88
	private void OnCloseBtnClick() { }

	// RVA: 0x1B12C54 Offset: 0x1B12C54 VA: 0x1B12C54
	private void OnInputContainerChange() { }

	// RVA: 0x1B11338 Offset: 0x1B11338 VA: 0x1B11338
	private void RefreshSendDisableMask() { }

	// RVA: 0x1B12CAC Offset: 0x1B12CAC VA: 0x1B12CAC
	private void OnGameVoiceChannelPaused(bool flag) { }

	// RVA: 0x1B0C3B4 Offset: 0x1B0C3B4 VA: 0x1B0C3B4
	public void AddLoadingMessageToList(bool isSelf) { }

	// RVA: 0x1B12200 Offset: 0x1B12200 VA: 0x1B12200
	private void AddSendingMessageToList(string content) { }

	// RVA: 0x1B130E0 Offset: 0x1B130E0 VA: 0x1B130E0
	private void AddMessageToList(string content, bool isSelf, bool isLoading) { }

	// RVA: 0x1B133A0 Offset: 0x1B133A0 VA: 0x1B133A0
	private void OnMicrophoneBtnClick() { }

	// RVA: 0x1B11244 Offset: 0x1B11244 VA: 0x1B11244
	private void ForceReturnToInputState() { }

	// RVA: 0x1B13584 Offset: 0x1B13584 VA: 0x1B13584
	private void SendRecordingVoice(string base64Data) { }

	// RVA: 0x1B0F7D0 Offset: 0x1B0F7D0 VA: 0x1B0F7D0
	private void FinishRecording() { }

	// RVA: 0x1B0F6F8 Offset: 0x1B0F6F8 VA: 0x1B0F6F8
	private void CancelRecording() { }

	// RVA: 0x1B0E658 Offset: 0x1B0E658 VA: 0x1B0E658
	private void RefreshMicrophoneView() { }

	// RVA: 0x1B13718 Offset: 0x1B13718 VA: 0x1B13718
	private void InitMicrophoneView() { }

	// RVA: 0x1B137E0 Offset: 0x1B137E0 VA: 0x1B137E0
	private void OnApplicationPauseEvent(bool pause) { }

	// RVA: 0x1B12E5C Offset: 0x1B12E5C VA: 0x1B12E5C
	private void OnGameVoiceChannelPausedV1(bool isSuccess) { }

	// RVA: 0x1B12818 Offset: 0x1B12818 VA: 0x1B12818
	private void OnSpeechRecognitionV1BtnClick() { }

	// RVA: 0x1B13970 Offset: 0x1B13970 VA: 0x1B13970
	private void OnMicrophoneV2BtnClick() { }

	// RVA: 0x1B0FDE8 Offset: 0x1B0FDE8 VA: 0x1B0FDE8
	private void RefreshChatBottomLeftV2() { }

	// RVA: 0x1B0F584 Offset: 0x1B0F584 VA: 0x1B0F584
	private void ForceReturnToInputStateV2() { }

	// RVA: 0x1B12D58 Offset: 0x1B12D58 VA: 0x1B12D58
	private void OnGameVoiceChannelPausedV2(bool isSuccess) { }

	// RVA: 0x1B14254 Offset: 0x1B14254 VA: 0x1B14254
	private void InitSpeechRecognition_iOS() { }

	// RVA: 0x1B0E800 Offset: 0x1B0E800 VA: 0x1B0E800
	private void InitSpeechRecognitionV2() { }

	// RVA: 0x1B13C54 Offset: 0x1B13C54 VA: 0x1B13C54
	private void ContinueOnSpeechRecognition() { }

	// RVA: 0x1B146E4 Offset: 0x1B146E4 VA: 0x1B146E4
	private void InitSpeechRecognitionInputText() { }

	// RVA: 0x1B125B0 Offset: 0x1B125B0 VA: 0x1B125B0
	private void OnSpeechRecognitionV2BtnClick() { }

	// RVA: 0x1B147A4 Offset: 0x1B147A4 VA: 0x1B147A4
	private void OnInputContainerGetFocus() { }

	// RVA: 0x1B14880 Offset: 0x1B14880 VA: 0x1B14880 Slot: 66
	public void OnGetAvailableLanguages(string error, SpeechRecognition.LanguageStatus languageStatus) { }

	// RVA: 0x1B148F0 Offset: 0x1B148F0 VA: 0x1B148F0 Slot: 61
	private void GCommon.SpeechRecognition.ISpeechRecognitionObserver.OnAuthorizationResponse(Nullable<bool> result) { }

	// RVA: 0x1B14EE4 Offset: 0x1B14EE4 VA: 0x1B14EE4 Slot: 62
	private void GCommon.SpeechRecognition.ISpeechRecognitionObserver.OnRecordedAndRecognizedText(bool isFinal, string[] matches) { }

	// RVA: 0x1B151E4 Offset: 0x1B151E4 VA: 0x1B151E4 Slot: 63
	private void GCommon.SpeechRecognition.ISpeechRecognitionObserver.OnReadyToRecordAndRecognize() { }

	// RVA: 0x1B152F0 Offset: 0x1B152F0 VA: 0x1B152F0 Slot: 64
	private void GCommon.SpeechRecognition.ISpeechRecognitionObserver.OnDictationBreak() { }

	// RVA: 0x1B15418 Offset: 0x1B15418 VA: 0x1B15418 Slot: 65
	private void GCommon.SpeechRecognition.ISpeechRecognitionObserver.OnError(string error, bool shouldForceStop) { }

	// RVA: 0x1B15684 Offset: 0x1B15684 VA: 0x1B15684
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B1579C Offset: 0x1B1579C VA: 0x1B1579C
	private void <OnUIOpen>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x1B15840 Offset: 0x1B15840 VA: 0x1B15840
	private void <RefreshChatBottomBtn>b__49_0() { }

	[CompilerGenerated]
	// RVA: 0x1B15848 Offset: 0x1B15848 VA: 0x1B15848
	private UITable2.IUITable2Item <InitChatTemplate>b__51_0() { }

	[CompilerGenerated]
	// RVA: 0x1B158F4 Offset: 0x1B158F4 VA: 0x1B158F4
	private void <OnMicrophoneBtnClick>b__83_0() { }

	[CompilerGenerated]
	// RVA: 0x1B15A40 Offset: 0x1B15A40 VA: 0x1B15A40
	private void <OnMicrophoneBtnClick>b__83_1() { }

	[CompilerGenerated]
	// RVA: 0x1B15B28 Offset: 0x1B15B28 VA: 0x1B15B28
	private void <OnGameVoiceChannelPausedV1>b__91_0() { }

	[CompilerGenerated]
	// RVA: 0x1B15CE4 Offset: 0x1B15CE4 VA: 0x1B15CE4
	private void <OnGameVoiceChannelPausedV1>b__91_3() { }

	[CompilerGenerated]
	// RVA: 0x1B15E00 Offset: 0x1B15E00 VA: 0x1B15E00
	private void <OnGameVoiceChannelPausedV1>b__91_1() { }

	[CompilerGenerated]
	// RVA: 0x1B15F28 Offset: 0x1B15F28 VA: 0x1B15F28
	private void <OnGameVoiceChannelPausedV1>b__91_2() { }

	[CompilerGenerated]
	// RVA: 0x1B15F54 Offset: 0x1B15F54 VA: 0x1B15F54
	private void <OnMicrophoneV2BtnClick>b__95_0() { }

	[CompilerGenerated]
	// RVA: 0x1B160A0 Offset: 0x1B160A0 VA: 0x1B160A0
	private void <OnMicrophoneV2BtnClick>b__95_1() { }

	// RVA: 0x1B16188 Offset: 0x1B16188 VA: 0x1B16188
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B16190 Offset: 0x1B16190 VA: 0x1B16190
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1B16198 Offset: 0x1B16198 VA: 0x1B16198
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1B161A0 Offset: 0x1B161A0 VA: 0x1B161A0
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1B161A8 Offset: 0x1B161A8 VA: 0x1B161A8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForBase64Data>d__66 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15848
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ConvertAudioReturnParams convertResult; // 0x20
	public UIHUDAIChatWindowController <>4__this; // 0x28
	private float <elapsedTime>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B161B0 Offset: 0x1B161B0 VA: 0x1B161B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B161DC Offset: 0x1B161DC VA: 0x1B161DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B161E0 Offset: 0x1B161E0 VA: 0x1B161E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B164F4 Offset: 0x1B164F4 VA: 0x1B164F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B164FC Offset: 0x1B164FC VA: 0x1B164FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B1653C Offset: 0x1B1653C VA: 0x1B1653C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
