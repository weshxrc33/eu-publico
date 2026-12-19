// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSubgameLobbyLWMatchResultController : UIBaseController // TypeDefIndex: 22091
{

	// Fields
	private UIHudReportNewController m_ReportWnd; // 0xB0
	private UIHudSubgameLobbyLWMatchResultView m_View; // 0xB8
	private AvatarManager m_WinnerAvatar; // 0xC0
	private AvatarManager m_LoserAvatar; // 0xC8
	private bool m_IsWin; // 0xD0
	private HMGPJFPFGNN m_OpponentPlayerID; // 0xD8
	private LobbyLWOpponentInfo m_OpponentInfo; // 0xF0
	private GameObject m_ShowBGRootGO; // 0xF8
	private Camera m_ResultBGCamera; // 0x100
	private bool m_HudAndLobbyWasVisible; // 0x108
	private Coroutine m_CountdownCoroutine; // 0x110
	private bool m_AddFriendSent; // 0x118
	private uint m_BGLoadTicket; // 0x11C
	private bool m_BGAsyncPending; // 0x120
	private uint m_BGRequestVersion; // 0x124
	private uint m_WinnerAvatarTicket; // 0x128
	private uint m_LoserAvatarTicket; // 0x12C
	private uint m_WinnerAvatarVersion; // 0x130
	private uint m_LoserAvatarVersion; // 0x134
	private uint LocalStreak; // 0x138
	private static readonly int OutLineWidthPropertyId; // 0x0
	private bool m_InviteTipRegistered; // 0x13C

	// Methods

	// RVA: 0x391A74C Offset: 0x391A74C VA: 0x391A74C
	public static ResourceID GetResourceID() { }

	// RVA: 0x391A800 Offset: 0x391A800 VA: 0x391A800 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x391AB3C Offset: 0x391AB3C VA: 0x391AB3C
	private void RegisterInviteTip() { }

	// RVA: 0x391AC88 Offset: 0x391AC88 VA: 0x391AC88
	private void UnregisterInviteTip() { }

	// RVA: 0x391ADDC Offset: 0x391ADDC VA: 0x391ADDC
	private void OnInviteTip(InviteTipContext ctx) { }

	// RVA: 0x391AEFC Offset: 0x391AEFC VA: 0x391AEFC
	public void ShowResult(bool isWin, HMGPJFPFGNN opponentPlayerID, LobbyLWOpponentInfo opponentInfo) { }

	// RVA: 0x391B710 Offset: 0x391B710 VA: 0x391B710
	private void CreateResultBG() { }

	// RVA: 0x391C194 Offset: 0x391C194 VA: 0x391C194
	private void OnBGPrefabLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x391C3D8 Offset: 0x391C3D8 VA: 0x391C3D8
	private void OnBGInstantiated(GameObject go, uint requestVersion) { }

	// RVA: 0x391C77C Offset: 0x391C77C VA: 0x391C77C
	private void DestroyResultBG() { }

	// RVA: 0x391B4A4 Offset: 0x391B4A4 VA: 0x391B4A4
	private void HideHud() { }

	// RVA: 0x391C8E0 Offset: 0x391C8E0 VA: 0x391C8E0
	private void RestoreHud() { }

	// RVA: 0x391B928 Offset: 0x391B928 VA: 0x391B928
	private void SetupAvatarCamera() { }

	// RVA: 0x391BA38 Offset: 0x391BA38 VA: 0x391BA38
	private void CreateAvatars() { }

	// RVA: 0x391CAF4 Offset: 0x391CAF4 VA: 0x391CAF4
	private void CreateResultAvatar(Transform parent, HMGPJFPFGNN playerID, bool isOpponent, bool isWinner) { }

	[IteratorStateMachine]
	// RVA: 0x391D2D8 Offset: 0x391D2D8 VA: 0x391D2D8
	private IEnumerator UpdateResultAvatar(AvatarManager avatar, EPPlayerInfo epInfo, AvatarManager.GPLKFKCPKLO avatarData, bool isOpponent, bool isWinner) { }

	[IteratorStateMachine]
	// RVA: 0x391D430 Offset: 0x391D430 VA: 0x391D430
	private IEnumerator LoopResultAnimation(AvatarManager avatar) { }

	// RVA: 0x391D528 Offset: 0x391D528 VA: 0x391D528
	private static void ClampResultAvatarToonOutline(AvatarManager avatar) { }

	// RVA: 0x391D858 Offset: 0x391D858 VA: 0x391D858
	private static bool IsResultAvatarToonOutlineMaterial(Material material) { }

	// RVA: 0x391D10C Offset: 0x391D10C VA: 0x391D10C
	private EPPlayerInfo BuildEPPlayerInfo(HMGPJFPFGNN playerID, AvatarManager.GPLKFKCPKLO avatarData) { }

	// RVA: 0x391CD88 Offset: 0x391CD88 VA: 0x391CD88
	private AvatarManager.GPLKFKCPKLO GetAvatarDataByPlayerID(HMGPJFPFGNN playerID) { }

	// RVA: 0x391D9EC Offset: 0x391D9EC VA: 0x391D9EC
	private static void SetLayerRecursivelyAll(GameObject obj, int layer) { }

	// RVA: 0x391DB28 Offset: 0x391DB28 VA: 0x391DB28
	private void PositionAddFriendAboveAvatar(AvatarManager avatar) { }

	// RVA: 0x391DBB0 Offset: 0x391DBB0 VA: 0x391DBB0
	private void PositionContainerAboveAvatar(GameObject container, AvatarManager avatar) { }

	// RVA: 0x391DE30 Offset: 0x391DE30 VA: 0x391DE30
	private void DestroyAvatars() { }

	// RVA: 0x391E058 Offset: 0x391E058 VA: 0x391E058
	private void DisableAvatarCamera() { }

	// RVA: 0x391BE98 Offset: 0x391BE98 VA: 0x391BE98
	private void StartCountdown() { }

	[IteratorStateMachine]
	// RVA: 0x391E144 Offset: 0x391E144 VA: 0x391E144
	private IEnumerator CountdownCoroutine() { }

	// RVA: 0x391E218 Offset: 0x391E218 VA: 0x391E218
	private void StopCountdown() { }

	// RVA: 0x391BF10 Offset: 0x391BF10 VA: 0x391BF10
	private void RefreshStreakContainers() { }

	// RVA: 0x391E298 Offset: 0x391E298 VA: 0x391E298
	private void RefreshStreakLabels() { }

	// RVA: 0x391BC98 Offset: 0x391BC98 VA: 0x391BC98
	private void RefreshAddFriendVisible() { }

	// RVA: 0x391E690 Offset: 0x391E690 VA: 0x391E690
	private bool TryGetOpponentSnapshot(out string nickName, out ulong userID, out string lockRegion) { }

	// RVA: 0x391E944 Offset: 0x391E944 VA: 0x391E944
	private void OnReportBtnClick() { }

	// RVA: 0x391EBB0 Offset: 0x391EBB0 VA: 0x391EBB0
	private void CloseReportPopup() { }

	// RVA: 0x391ECA0 Offset: 0x391ECA0 VA: 0x391ECA0
	private void OnReportConfirmed() { }

	// RVA: 0x391ED9C Offset: 0x391ED9C VA: 0x391ED9C
	private void OnClickAddFriend() { }

	// RVA: 0x391EF70 Offset: 0x391EF70 VA: 0x391EF70
	private void OnClickBack() { }

	// RVA: 0x391F0EC Offset: 0x391F0EC VA: 0x391F0EC
	private void OnClickKeep() { }

	// RVA: 0x391F270 Offset: 0x391F270 VA: 0x391F270 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x391F3B0 Offset: 0x391F3B0 VA: 0x391F3B0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x391F4E8 Offset: 0x391F4E8 VA: 0x391F4E8
	public void .ctor() { }

	// RVA: 0x391F570 Offset: 0x391F570 VA: 0x391F570
	private static void .cctor() { }

	// RVA: 0x391F5E4 Offset: 0x391F5E4 VA: 0x391F5E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x391F5EC Offset: 0x391F5EC VA: 0x391F5EC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x391F5F4 Offset: 0x391F5F4 VA: 0x391F5F4
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 22085
{

	// Fields
	public UIHudSubgameLobbyLWMatchResultController <>4__this; // 0x10
	public uint capturedVersion; // 0x18

	// Methods

	// RVA: 0x391C3D0 Offset: 0x391C3D0 VA: 0x391C3D0
	public void .ctor() { }

	// RVA: 0x391F5FC Offset: 0x391F5FC VA: 0x391F5FC
	internal void <OnBGPrefabLoaded>b__0(GameObject go) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 22086
{

	// Fields
	public bool isWinner; // 0x10
	public UIHudSubgameLobbyLWMatchResultController <>4__this; // 0x18
	public uint capturedVersion; // 0x20
	public Transform parent; // 0x28
	public EPPlayerInfo epInfo; // 0x30
	public AvatarManager.GPLKFKCPKLO avatarData; // 0x38
	public bool isOpponent; // 0x40

	// Methods

	// RVA: 0x391CD80 Offset: 0x391CD80 VA: 0x391CD80
	public void .ctor() { }

	// RVA: 0x391F61C Offset: 0x391F61C VA: 0x391F61C
	internal void <CreateResultAvatar>b__0(AvatarManager avatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 22087
{

	// Fields
	public UIHudSubgameLobbyLWMatchResultController <>4__this; // 0x10
	public AvatarManager avatar; // 0x18

	// Methods

	// RVA: 0x391F9A0 Offset: 0x391F9A0 VA: 0x391F9A0
	public void .ctor() { }

	// RVA: 0x391F9A8 Offset: 0x391F9A8 VA: 0x391F9A8
	internal void <UpdateResultAvatar>b__0(UMAData umaData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CountdownCoroutine>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22088
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSubgameLobbyLWMatchResultController <>4__this; // 0x20
	private int <remaining>5__2; // 0x28
	private string <str>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x391E1EC Offset: 0x391E1EC VA: 0x391E1EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x391FBA0 Offset: 0x391FBA0 VA: 0x391FBA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x391FBA4 Offset: 0x391FBA4 VA: 0x391FBA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x391FE5C Offset: 0x391FE5C VA: 0x391FE5C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x391FE64 Offset: 0x391FE64 VA: 0x391FE64 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x391FEA4 Offset: 0x391FEA4 VA: 0x391FEA4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoopResultAnimation>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22089
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AvatarManager avatar; // 0x20
	public UIHudSubgameLobbyLWMatchResultController <>4__this; // 0x28
	private Animator <anim>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x391D4FC Offset: 0x391D4FC VA: 0x391D4FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x391FEAC Offset: 0x391FEAC VA: 0x391FEAC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x391FEB0 Offset: 0x391FEB0 VA: 0x391FEB0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x392015C Offset: 0x392015C VA: 0x392015C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3920164 Offset: 0x3920164 VA: 0x3920164 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39201A4 Offset: 0x39201A4 VA: 0x39201A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateResultAvatar>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22090
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSubgameLobbyLWMatchResultController <>4__this; // 0x20
	public AvatarManager avatar; // 0x28
	private UIHudSubgameLobbyLWMatchResultController.<>c__DisplayClass37_0 <>8__1; // 0x30
	public EPPlayerInfo epInfo; // 0x38
	public bool isWinner; // 0x40
	public AvatarManager.GPLKFKCPKLO avatarData; // 0x48
	public bool isOpponent; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x391D404 Offset: 0x391D404 VA: 0x391D404
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39201AC Offset: 0x39201AC VA: 0x39201AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39201B0 Offset: 0x39201B0 VA: 0x39201B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39206D8 Offset: 0x39206D8 VA: 0x39206D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39206E0 Offset: 0x39206E0 VA: 0x39206E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3920720 Offset: 0x3920720 VA: 0x3920720 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
