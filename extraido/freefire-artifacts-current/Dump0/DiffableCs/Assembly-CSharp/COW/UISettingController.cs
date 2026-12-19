// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISettingController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23472
{

	// Fields
	private UISettingView m_View; // 0xF0
	private List<UISettingTabButton> m_TabButtons; // 0xF8
	private bool isInGame; // 0x100
	public bool m_WeaponPowerLeaderBoardPrivacyHide; // 0x101
	public bool m_DisableFriendSpectate; // 0x102
	public ulong m_StartShowTime; // 0x108
	private UIModelLogin m_LoginModel; // 0x110
	private UIModelSetting m_ModelSetting; // 0x118
	private UIModelOTP m_ModelOTP; // 0x120
	private EventLogger.EventAutoPickUpSettingChangeLog m_AutoPickUpLog; // 0x128
	private UIInGameSettingController m_InGameCtrl; // 0x130
	private UIDebugInfoController m_debuginfoController; // 0x138
	private UIBasicSettingController m_BasicSettingController; // 0x140
	private UISoundSettingController m_SoundSettingController; // 0x148
	private UINotificationSettingController m_NotificationSettingController; // 0x150
	private UIGraphicSettingController m_GraphicSettingController; // 0x158
	private UIUGCSettingController m_UGCSettingController; // 0x160
	private UIReplayKitSettingController m_ReplayKitSettingController; // 0x168
	private UIFPPSettingController m_FPPSettingController; // 0x170
	private SettingPageType m_PreSettingType; // 0x178
	private UINewKeyActionSettingController m_KeyActionSettingController; // 0x180
	private UISettingContentBase m_CurrentShowContent; // 0x188
	private string m_SettingMD5; // 0x190
	private bool m_RecommendBindOTP; // 0x198
	private uint m_SettingDelayCallId; // 0x19C

	// Properties
	public string SettingMD5 { get; }

	// Methods

	// RVA: 0x3FD27E8 Offset: 0x3FD27E8 VA: 0x3FD27E8
	public string get_SettingMD5() { }

	// RVA: 0x3FD2848 Offset: 0x3FD2848 VA: 0x3FD2848
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FD28F4 Offset: 0x3FD28F4 VA: 0x3FD28F4
	public static bool DontDestroy() { }

	// RVA: 0x3FD29A8 Offset: 0x3FD29A8 VA: 0x3FD29A8 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3FD2B40 Offset: 0x3FD2B40 VA: 0x3FD2B40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FD2CBC Offset: 0x3FD2CBC VA: 0x3FD2CBC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3FD4310 Offset: 0x3FD4310 VA: 0x3FD4310 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3FD4408 Offset: 0x3FD4408 VA: 0x3FD4408
	private void CancelSettingDelayCall() { }

	// RVA: 0x3FD2D44 Offset: 0x3FD2D44 VA: 0x3FD2D44
	private void ResetSettingState() { }

	// RVA: 0x3FD44C4 Offset: 0x3FD44C4 VA: 0x3FD44C4
	private void ResetRuntimeToggledViewState() { }

	// RVA: 0x3FD469C Offset: 0x3FD469C VA: 0x3FD469C
	private void ResetTabButtonSelection() { }

	// RVA: 0x3FD4A68 Offset: 0x3FD4A68 VA: 0x3FD4A68 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x3FD301C Offset: 0x3FD301C VA: 0x3FD301C
	private void DoSettingInit() { }

	[IteratorStateMachine]
	// RVA: 0x3FD5670 Offset: 0x3FD5670 VA: 0x3FD5670
	private IEnumerator SettingDelayCoroutine() { }

	// RVA: 0x3FD53A0 Offset: 0x3FD53A0 VA: 0x3FD53A0
	private void InitNotifications() { }

	// RVA: 0x3FD574C Offset: 0x3FD574C VA: 0x3FD574C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FD5A44 Offset: 0x3FD5A44 VA: 0x3FD5A44
	private void OnCloseSetting() { }

	// RVA: 0x3FD5AA0 Offset: 0x3FD5AA0 VA: 0x3FD5AA0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3FD5B00 Offset: 0x3FD5B00 VA: 0x3FD5B00
	private void OnCloseClick() { }

	// RVA: 0x3FD5B64 Offset: 0x3FD5B64 VA: 0x3FD5B64
	private void OnQuitButtonClick() { }

	// RVA: 0x3FD5D54 Offset: 0x3FD5D54 VA: 0x3FD5D54
	private void OnLogoutButtonClick() { }

	// RVA: 0x3FD65F8 Offset: 0x3FD65F8 VA: 0x3FD65F8
	private void OnLogoutAllDeviceBtnClick() { }

	// RVA: 0x3FD687C Offset: 0x3FD687C VA: 0x3FD687C
	private void OnLogoutCurDeviceBtnClick() { }

	// RVA: 0x3FD650C Offset: 0x3FD650C VA: 0x3FD650C
	private bool IsNeedShowLogOutAllDevice() { }

	// RVA: 0x3FD6940 Offset: 0x3FD6940 VA: 0x3FD6940 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FD4AD8 Offset: 0x3FD4AD8 VA: 0x3FD4AD8
	private void RunOnCloseSideEffects(bool fromRecyle) { }

	// RVA: 0x3FD69B0 Offset: 0x3FD69B0 VA: 0x3FD69B0
	private UISettingContentBase GetContent(SettingPageType settingType) { }

	// RVA: 0x3FD7030 Offset: 0x3FD7030 VA: 0x3FD7030
	private void OnTopTabClick(SettingPageType settingType) { }

	// RVA: 0x3FD7284 Offset: 0x3FD7284 VA: 0x3FD7284 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3FD7728 Offset: 0x3FD7728 VA: 0x3FD7728 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3FD77E4 Offset: 0x3FD77E4 VA: 0x3FD77E4 Slot: 67
	public override bool NeedSetLobbyObjectVisibleState() { }

	// RVA: 0x3FD7844 Offset: 0x3FD7844 VA: 0x3FD7844
	public void SetInGameShow(bool isIngame, int jumpIndex = -1, int jumpSubIndex = -1) { }

	// RVA: 0x3FD7BF4 Offset: 0x3FD7BF4 VA: 0x3FD7BF4
	private void SetShownSetting(SettingPageType typeIndex, int jumpSubIndex = -1) { }

	// RVA: 0x3FD7FE4 Offset: 0x3FD7FE4 VA: 0x3FD7FE4
	public void ShowNetworkSetting() { }

	// RVA: 0x3FD8064 Offset: 0x3FD8064 VA: 0x3FD8064
	public void ScrollToNetworkSetting() { }

	// RVA: 0x3FD8154 Offset: 0x3FD8154 VA: 0x3FD8154
	public void ShowGraphicSetting() { }

	// RVA: 0x3FD81D4 Offset: 0x3FD81D4 VA: 0x3FD81D4
	public void SoundSettingScrollLastPos() { }

	// RVA: 0x3FD829C Offset: 0x3FD829C VA: 0x3FD829C
	public void ShowRecommendLowGraphic() { }

	// RVA: 0x3FD837C Offset: 0x3FD837C VA: 0x3FD837C Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x3FD55A4 Offset: 0x3FD55A4 VA: 0x3FD55A4
	private void InitSoundSettingRedTips() { }

	// RVA: 0x3FD8574 Offset: 0x3FD8574 VA: 0x3FD8574
	private void RefreshSoundSettingRedTips() { }

	// RVA: 0x3FD8694 Offset: 0x3FD8694 VA: 0x3FD8694 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x3FD8788 Offset: 0x3FD8788 VA: 0x3FD8788
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3FD88B0 Offset: 0x3FD88B0 VA: 0x3FD88B0
	private void <DoSettingInit>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x3FD8960 Offset: 0x3FD8960 VA: 0x3FD8960
	private void <DoSettingInit>b__38_1() { }

	[CompilerGenerated]
	// RVA: 0x3FD8990 Offset: 0x3FD8990 VA: 0x3FD8990
	private void <OnLogoutAllDeviceBtnClick>b__47_0() { }

	// RVA: 0x3FD8A2C Offset: 0x3FD8A2C VA: 0x3FD8A2C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3FD8A34 Offset: 0x3FD8A34 VA: 0x3FD8A34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FD8A3C Offset: 0x3FD8A3C VA: 0x3FD8A3C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3FD8A44 Offset: 0x3FD8A44 VA: 0x3FD8A44
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3FD8A4C Offset: 0x3FD8A4C VA: 0x3FD8A4C
	public void <>iFixBaseProxy_OnRecyle() { }

	// RVA: 0x3FD8A54 Offset: 0x3FD8A54 VA: 0x3FD8A54
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3FD8A5C Offset: 0x3FD8A5C VA: 0x3FD8A5C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3FD8A64 Offset: 0x3FD8A64 VA: 0x3FD8A64
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3FD8A6C Offset: 0x3FD8A6C VA: 0x3FD8A6C
	public bool <>iFixBaseProxy_NeedSetLobbyObjectVisibleState() { }

	// RVA: 0x3FD8A74 Offset: 0x3FD8A74 VA: 0x3FD8A74
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23470
{

	// Fields
	public static readonly UISettingController.<>c <>9; // 0x0
	public static Action <>9__46_0; // 0x8
	public static Action <>9__64_0; // 0x10
	public static Action <>9__64_1; // 0x18

	// Methods

	// RVA: 0x3FD8A7C Offset: 0x3FD8A7C VA: 0x3FD8A7C
	private static void .cctor() { }

	// RVA: 0x3FD8AE0 Offset: 0x3FD8AE0 VA: 0x3FD8AE0
	public void .ctor() { }

	// RVA: 0x3FD8AE8 Offset: 0x3FD8AE8 VA: 0x3FD8AE8
	internal void <OnLogoutButtonClick>b__46_0() { }

	// RVA: 0x3FD8B6C Offset: 0x3FD8B6C VA: 0x3FD8B6C
	internal void <SetControllerCursorEvent>b__64_0() { }

	// RVA: 0x3FD8BC4 Offset: 0x3FD8BC4 VA: 0x3FD8BC4
	internal void <SetControllerCursorEvent>b__64_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SettingDelayCoroutine>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23471
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3FD5720 Offset: 0x3FD5720 VA: 0x3FD5720
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FD8C1C Offset: 0x3FD8C1C VA: 0x3FD8C1C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FD8C20 Offset: 0x3FD8C20 VA: 0x3FD8C20 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FD8E84 Offset: 0x3FD8E84 VA: 0x3FD8E84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FD8E8C Offset: 0x3FD8E8C VA: 0x3FD8E8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FD8ECC Offset: 0x3FD8ECC VA: 0x3FD8ECC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
