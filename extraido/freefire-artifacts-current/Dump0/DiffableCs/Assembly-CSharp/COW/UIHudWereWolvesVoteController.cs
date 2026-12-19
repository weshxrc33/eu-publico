// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWereWolvesVoteController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 22304
{

	// Fields
	private UIHudWereWolvesVoteView m_View; // 0xB0
	private List<KLOGKIJHFAL> m_VoteList; // 0xB8
	private List<HMGPJFPFGNN> m_SkippedList; // 0xC0
	private List<UIHudWereWolvesVoteIndexController> m_SkippedChildController; // 0xC8
	private UITimeLabelHelper m_TimeHelper; // 0xD0
	private float m_CountDownTime; // 0xD8
	private UIHudWereWolvesVoteIndexController m_SponsorIndex; // 0xE0
	private WereWolvesChatEasyListCallBack m_ChatEasyListCallback; // 0xE8
	private WereWolvesHistroyListCallBack m_HistroyEasyListCallback; // 0xF0
	private UIHudWereWolvesQuickChatScrollController m_QuickChatNode; // 0xF8
	private UIHudWereWolvesSpeakerController m_SpeakerController; // 0x100
	private uint m_LastQuickPlayerId; // 0x108
	private Dictionary<int, List<HistroyPlayerInfo>> m_HistroyInfoDic; // 0x110
	private int m_CurHistroyTab; // 0x118
	private TutorialEventEnum m_CurVoteTutorialType; // 0x11C
	private bool m_IsMapOpen; // 0x120
	private bool m_IsChatPanleShowing; // 0x121
	private float lastLeftTimeS; // 0x124

	// Methods

	// RVA: 0x3A22C9C Offset: 0x3A22C9C VA: 0x3A22C9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A22D48 Offset: 0x3A22D48 VA: 0x3A22D48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A23DFC Offset: 0x3A23DFC VA: 0x3A23DFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A244F8 Offset: 0x3A244F8 VA: 0x3A244F8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3A24ED0 Offset: 0x3A24ED0 VA: 0x3A24ED0
	private void RefreshDescription() { }

	// RVA: 0x3A250A4 Offset: 0x3A250A4 VA: 0x3A250A4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3A25490 Offset: 0x3A25490 VA: 0x3A25490
	private void OnQuickChatItemClick(UiWerewolvesVoteQuickchatClickContext ctx) { }

	// RVA: 0x3A24CE0 Offset: 0x3A24CE0 VA: 0x3A24CE0
	private void OnRefreshChatInfo() { }

	// RVA: 0x3A255F4 Offset: 0x3A255F4 VA: 0x3A255F4
	private void OnRefreshSponsor() { }

	// RVA: 0x3A25938 Offset: 0x3A25938 VA: 0x3A25938
	private void OnVotePlayer() { }

	// RVA: 0x3A25C08 Offset: 0x3A25C08 VA: 0x3A25C08
	private void OnSkipVote() { }

	// RVA: 0x3A25154 Offset: 0x3A25154 VA: 0x3A25154
	public void OnRefreshVoteList() { }

	// RVA: 0x3A25D14 Offset: 0x3A25D14 VA: 0x3A25D14
	private void RefreshSkippedList() { }

	// RVA: 0x3A2622C Offset: 0x3A2622C VA: 0x3A2622C
	private void RefreshChatNode() { }

	// RVA: 0x3A264F0 Offset: 0x3A264F0 VA: 0x3A264F0
	public void OnNewPhase(uint id) { }

	// RVA: 0x3A2673C Offset: 0x3A2673C VA: 0x3A2673C
	public void OnEndTimeCome(float phaseEndTime) { }

	// RVA: 0x3A26928 Offset: 0x3A26928 VA: 0x3A26928
	private void Update() { }

	// RVA: 0x3A26B7C Offset: 0x3A26B7C VA: 0x3A26B7C
	private void OnMap() { }

	// RVA: 0x3A26DB8 Offset: 0x3A26DB8 VA: 0x3A26DB8
	private void OnSendChat() { }

	// RVA: 0x3A2704C Offset: 0x3A2704C VA: 0x3A2704C
	private void OnQuickChat() { }

	// RVA: 0x3A27144 Offset: 0x3A27144 VA: 0x3A27144
	private void OnMic() { }

	// RVA: 0x3A27404 Offset: 0x3A27404 VA: 0x3A27404
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x3A2746C Offset: 0x3A2746C VA: 0x3A2746C
	private void OnSpeaker() { }

	// RVA: 0x3A24B3C Offset: 0x3A24B3C VA: 0x3A24B3C
	private void RefreshVoteButtonState() { }

	// RVA: 0x3A27C18 Offset: 0x3A27C18 VA: 0x3A27C18
	private void OnVoiceChange() { }

	// RVA: 0x3A24670 Offset: 0x3A24670 VA: 0x3A24670
	public void RefreshButtonState() { }

	// RVA: 0x3A27C78 Offset: 0x3A27C78 VA: 0x3A27C78
	private int Cmp(KLOGKIJHFAL infoA, KLOGKIJHFAL infoB) { }

	// RVA: 0x3A27D10 Offset: 0x3A27D10 VA: 0x3A27D10 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3A27E0C Offset: 0x3A27E0C VA: 0x3A27E0C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3A228B0 Offset: 0x3A228B0 VA: 0x3A228B0
	public UIEasyListItemController GetChildController(Transform parent) { }

	// RVA: 0x3A22AC0 Offset: 0x3A22AC0 VA: 0x3A22AC0
	public UIEasyListItemController GetHistroyChildController(Transform parent) { }

	// RVA: 0x3A27E7C Offset: 0x3A27E7C VA: 0x3A27E7C
	public void HideSpeakerNode() { }

	// RVA: 0x3A27F2C Offset: 0x3A27F2C VA: 0x3A27F2C
	private void OnRefreshHistroyInfo(UiWereWolvesRefreshHistroyContext ctx) { }

	// RVA: 0x3A28A78 Offset: 0x3A28A78 VA: 0x3A28A78
	private void OnShowChatPanel() { }

	// RVA: 0x3A28B24 Offset: 0x3A28B24 VA: 0x3A28B24
	private void OnShowHistroyPanel() { }

	// RVA: 0x3A28C40 Offset: 0x3A28C40 VA: 0x3A28C40
	private void OnShowHistroyOne() { }

	// RVA: 0x3A28E44 Offset: 0x3A28E44 VA: 0x3A28E44
	private void OnShowHistroyTwo() { }

	// RVA: 0x3A28EAC Offset: 0x3A28EAC VA: 0x3A28EAC
	private void OnShowHistroyThree() { }

	// RVA: 0x3A28CA4 Offset: 0x3A28CA4 VA: 0x3A28CA4
	private void RefreshHistroyList() { }

	// RVA: 0x3A28F14 Offset: 0x3A28F14 VA: 0x3A28F14
	public void OnStartVote() { }

	// RVA: 0x3A29110 Offset: 0x3A29110 VA: 0x3A29110
	private void OnOpenMapTutorial() { }

	// RVA: 0x3A29204 Offset: 0x3A29204 VA: 0x3A29204
	private void OnChatTutorial() { }

	// RVA: 0x3A292F8 Offset: 0x3A292F8 VA: 0x3A292F8
	private void OnMicTutorial() { }

	// RVA: 0x3A293EC Offset: 0x3A293EC VA: 0x3A293EC
	private void OnQuickChatTutorial() { }

	// RVA: 0x3A296EC Offset: 0x3A296EC VA: 0x3A296EC
	private void OnVoteOrSkipTutorial() { }

	// RVA: 0x3A253B0 Offset: 0x3A253B0 VA: 0x3A253B0
	private void OnShowContinueTutorial() { }

	// RVA: 0x3A297E0 Offset: 0x3A297E0 VA: 0x3A297E0 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3A29948 Offset: 0x3A29948 VA: 0x3A29948 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3A299D4 Offset: 0x3A299D4 VA: 0x3A299D4
	public void .ctor() { }

	// RVA: 0x3A29AEC Offset: 0x3A29AEC VA: 0x3A29AEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A29AF4 Offset: 0x3A29AF4 VA: 0x3A29AF4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A29AFC Offset: 0x3A29AFC VA: 0x3A29AFC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3A29B04 Offset: 0x3A29B04 VA: 0x3A29B04
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22303
{

	// Fields
	public static readonly UIHudWereWolvesVoteController.<>c <>9; // 0x0
	public static Comparison<HistroyPlayerInfo> <>9__50_0; // 0x8

	// Methods

	// RVA: 0x3A29B0C Offset: 0x3A29B0C VA: 0x3A29B0C
	private static void .cctor() { }

	// RVA: 0x3A29B70 Offset: 0x3A29B70 VA: 0x3A29B70
	public void .ctor() { }

	// RVA: 0x3A29B78 Offset: 0x3A29B78 VA: 0x3A29B78
	internal int <OnRefreshHistroyInfo>b__50_0(HistroyPlayerInfo a, HistroyPlayerInfo b) { }
}
