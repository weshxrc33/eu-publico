// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIUGCCommonInGameScene : UIInGameScene // TypeDefIndex: 27755
{

	// Fields
	private UIUGCBridgingGameScene m_UGCBridgingGameScene; // 0x1160
	private uint m_HideCSShopDelayCallID; // 0x1168
	private IUGCModuleArchTypeMgr m_ArchTypeMgr; // 0x1170
	private UIHudUGCPremiumCenterController m_UIPremiumCenter; // 0x1178
	private UIUGCHudInternalPurchaseController m_UIInternalPurchase; // 0x1180
	public UIHudUGCDebuggerController UGCDebugHudUI; // 0x1188

	// Methods

	// RVA: 0x4F4C448 Offset: 0x4F4C448 VA: 0x4F4C448
	public void .ctor() { }

	// RVA: 0x4F4C4E8 Offset: 0x4F4C4E8 VA: 0x4F4C4E8 Slot: 18
	public override UIUGCBridgingGameScene GetUIUGCScene() { }

	// RVA: 0x4F4C548 Offset: 0x4F4C548 VA: 0x4F4C548 Slot: 35
	protected override Type GetMatchResultType() { }

	[IteratorStateMachine]
	// RVA: 0x4F4C898 Offset: 0x4F4C898 VA: 0x4F4C898 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F4C94C Offset: 0x4F4C94C VA: 0x4F4C94C Slot: 29
	protected override bool IsObserverEnabled() { }

	// RVA: 0x4F4CADC Offset: 0x4F4CADC VA: 0x4F4CADC Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F4CFB0 Offset: 0x4F4CFB0 VA: 0x4F4CFB0 Slot: 4
	public override void Destory() { }

	// RVA: 0x4F4D434 Offset: 0x4F4D434 VA: 0x4F4D434
	public IUIHUDBaseController FindInternalHudByType(Type type) { }

	// RVA: 0x4F4D49C Offset: 0x4F4D49C VA: 0x4F4D49C
	private void OnStartNewPhase(int value, float phaseEndTime) { }

	// RVA: 0x4F4D588 Offset: 0x4F4D588 VA: 0x4F4D588
	private void OnStartNewRound(uint id, uint id1) { }

	// RVA: 0x4F4D600 Offset: 0x4F4D600 VA: 0x4F4D600
	private void OnShowShopBuyRes(uint id) { }

	// RVA: 0x4F4D7C4 Offset: 0x4F4D7C4 VA: 0x4F4D7C4
	private void OnUGCPremiumCenterState(bool state) { }

	// RVA: 0x4F4DA28 Offset: 0x4F4DA28 VA: 0x4F4DA28
	private void OnUGCCommerceIAPState(bool state) { }

	// RVA: 0x4F4DC98 Offset: 0x4F4DC98 VA: 0x4F4DC98
	private void OnShowDownloadPopup(UiShowDownloadPopupwindowContext ctx) { }

	// RVA: 0x4F4E664 Offset: 0x4F4E664 VA: 0x4F4E664
	private void DispatchOptionalDownloadPopupEvent(EventID eventID, UGCSimpleDownloadTask ugcDownloadTask) { }

	// RVA: 0x4F4E888 Offset: 0x4F4E888 VA: 0x4F4E888
	private void StartUGCDownloadTaskInGame(UGCSimpleDownloadTask ugcDownloadTask) { }

	// RVA: 0x4F4E974 Offset: 0x4F4E974 VA: 0x4F4E974
	private void OnMatchEndShowResult() { }

	// RVA: 0x4F4EA18 Offset: 0x4F4EA18 VA: 0x4F4EA18 Slot: 60
	protected override bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x4F4EA74 Offset: 0x4F4EA74 VA: 0x4F4EA74 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4F4EAD0 Offset: 0x4F4EAD0 VA: 0x4F4EAD0
	public void ClearAllCustomHud() { }

	// RVA: 0x4F4EB34 Offset: 0x4F4EB34 VA: 0x4F4EB34
	public void ShowInviteFriendInfoByUGC(ulong user_id) { }

	// RVA: 0x4F4F244 Offset: 0x4F4F244 VA: 0x4F4F244
	private void ShowInviteFriendMessage(ulong user_id) { }

	// RVA: 0x4F4F514 Offset: 0x4F4F514 VA: 0x4F4F514
	private void OnAddFriendAcceptInvite(UIHUDUGC_CommonChooseBoxController ctrl) { }

	// RVA: 0x4F4F758 Offset: 0x4F4F758 VA: 0x4F4F758
	private void OnAddFriendDisAgreeInvite(UIHUDUGC_CommonChooseBoxController ctrl) { }

	// RVA: 0x4F4F960 Offset: 0x4F4F960 VA: 0x4F4F960
	private void OnAddFriendToggleChange(UIHUDUGC_CommonChooseBoxController ctrl) { }

	// RVA: 0x4F4FB54 Offset: 0x4F4FB54 VA: 0x4F4FB54 Slot: 75
	protected override void OnGameVoiceHudCreated() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F4FBC4 Offset: 0x4F4FBC4 VA: 0x4F4FBC4
	private IEnumerator <>n__0() { }

	// RVA: 0x4F4FBCC Offset: 0x4F4FBCC VA: 0x4F4FBCC
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F4FBD4 Offset: 0x4F4FBD4 VA: 0x4F4FBD4
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F4FBDC Offset: 0x4F4FBDC VA: 0x4F4FBDC
	public UIUGCBridgingGameScene <>iFixBaseProxy_GetUIUGCScene() { }

	// RVA: 0x4F4FBE4 Offset: 0x4F4FBE4 VA: 0x4F4FBE4
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4F4FBEC Offset: 0x4F4FBEC VA: 0x4F4FBEC
	public bool <>iFixBaseProxy_IsObserverEnabled() { }

	// RVA: 0x4F4FBF4 Offset: 0x4F4FBF4 VA: 0x4F4FBF4
	public void <>iFixBaseProxy_Destory() { }

	// RVA: 0x4F4FBFC Offset: 0x4F4FBFC VA: 0x4F4FBFC
	public bool <>iFixBaseProxy_IsNeedSafeZoneInfoController() { }

	// RVA: 0x4F4FC04 Offset: 0x4F4FC04 VA: 0x4F4FC04
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4F4FC0C Offset: 0x4F4FC0C VA: 0x4F4FC0C
	public void <>iFixBaseProxy_OnGameVoiceHudCreated() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27750
{

	// Fields
	public static readonly UIUGCCommonInGameScene.<>c <>9; // 0x0
	public static Action <>9__19_1; // 0x8

	// Methods

	// RVA: 0x4F4FC14 Offset: 0x4F4FC14 VA: 0x4F4FC14
	private static void .cctor() { }

	// RVA: 0x4F4FC78 Offset: 0x4F4FC78 VA: 0x4F4FC78
	public void .ctor() { }

	// RVA: 0x4F4FC80 Offset: 0x4F4FC80 VA: 0x4F4FC80
	internal void <OnShowDownloadPopup>b__19_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 27751
{

	// Fields
	public UIUGCCommonInGameScene <>4__this; // 0x10
	public UGCSimpleDownloadTask ugcDownloadTask; // 0x18
	public UIModelOptionalDownload modelOptionalDwonload; // 0x20
	public List<ResourceID> target_id; // 0x28
	public bool downloadAllResOfGameMode; // 0x30
	public UiShowDownloadPopupwindowContext ctx; // 0x38
	public Action <>9__6; // 0x40
	public EventDelegate.Callback <>9__7; // 0x48

	// Methods

	// RVA: 0x4F4E654 Offset: 0x4F4E654 VA: 0x4F4E654
	public void .ctor() { }

	// RVA: 0x4F4FD18 Offset: 0x4F4FD18 VA: 0x4F4FD18
	internal void <OnShowDownloadPopup>b__2() { }

	// RVA: 0x4F4FD3C Offset: 0x4F4FD3C VA: 0x4F4FD3C
	internal void <OnShowDownloadPopup>b__3() { }

	// RVA: 0x4F4FD60 Offset: 0x4F4FD60 VA: 0x4F4FD60
	internal void <OnShowDownloadPopup>b__6() { }

	// RVA: 0x4F4FD84 Offset: 0x4F4FD84 VA: 0x4F4FD84
	internal void <OnShowDownloadPopup>b__7() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_1 // TypeDefIndex: 27752
{

	// Fields
	public ResDownloadType resType; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18
	public UIModelMapOpeningInfo modelMap; // 0x20
	public UIUGCCommonInGameScene.<>c__DisplayClass19_0 CS$<>8__locals1; // 0x28
	public Action <>9__5; // 0x30

	// Methods

	// RVA: 0x4F4E65C Offset: 0x4F4E65C VA: 0x4F4E65C
	public void .ctor() { }

	// RVA: 0x4F4FDA8 Offset: 0x4F4FDA8 VA: 0x4F4FDA8
	internal void <OnShowDownloadPopup>b__0() { }

	// RVA: 0x4F4FDE4 Offset: 0x4F4FDE4 VA: 0x4F4FDE4
	internal void <OnShowDownloadPopup>b__4() { }

	// RVA: 0x4F507A8 Offset: 0x4F507A8 VA: 0x4F507A8
	internal void <OnShowDownloadPopup>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 27753
{

	// Fields
	public UIUGCCommonInGameScene <>4__this; // 0x10
	public ulong user_id; // 0x18

	// Methods

	// RVA: 0x4F50C78 Offset: 0x4F50C78 VA: 0x4F50C78
	public void .ctor() { }

	// RVA: 0x4F50C80 Offset: 0x4F50C80 VA: 0x4F50C80
	internal void <ShowInviteFriendInfoByUGC>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27754
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCCommonInGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F50CA4 Offset: 0x4F50CA4 VA: 0x4F50CA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F50CD0 Offset: 0x4F50CD0 VA: 0x4F50CD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F50CD4 Offset: 0x4F50CD4 VA: 0x4F50CD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F510F8 Offset: 0x4F510F8 VA: 0x4F510F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F51100 Offset: 0x4F51100 VA: 0x4F51100 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F51140 Offset: 0x4F51140 VA: 0x4F51140 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
