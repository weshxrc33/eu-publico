// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoginController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22642
{

	// Fields
	public const string ACCOUNTREGION = "ACCOUNTREGION_{0}";
	private UILoginView m_View; // 0xB0
	private UIVersionController m_UIVersion; // 0xB8
	private bool m_platfromLogined; // 0xC0
	private UIPopupMessageBoxController m_MaintenanceMessageCtrl; // 0xC8
	private GameObject m_SpineBG; // 0xD0
	private UIWidget m_SpineBGFirstFrameWidget; // 0xD8
	private Camera m_SpineBGFirstFrameCamera; // 0xE0
	private ResourceID m_CurrentSpineBGResID; // 0xE8
	private bool m_GotoLobbyed; // 0xEC
	private UIModelLogin m_ModelLogin; // 0xF0
	private UIModelOTP m_ModelOTP; // 0xF8
	private UIModelAntiAddiction m_ModelAntiAddiction; // 0x100
	private UIRegisterController m_CtrlRegister; // 0x108
	private UILoginTrialInfoController m_TrialInfoCtrl; // 0x110
	private UILoginDebugController m_DebugCtrl; // 0x118
	private UILoginRegionInfoController m_RegionInfoController; // 0x120
	private UILoginSuccessInfoController m_LoginSuccessInfoCtrl; // 0x128
	private UILoginOptionalDownloadTipsController m_OptionalDownloadTipsCtrl; // 0x130
	private UILoginAgeTOSController m_AgeTOSCtrl; // 0x138
	private UIAntiAddictionBRLoginAgeTOSController m_BRAgeTOSCtrl; // 0x140
	private UILoginAccountRetrievalController m_AccountRetrievalCtrl; // 0x148
	private UILoginOfflinePlayController m_OfflinePlayCtrl; // 0x150
	private List<UILoginButton> m_LoginButtons; // 0x158
	private bool _RetriedGuestRestore; // 0x160
	private UILoginController.RegFormObserverVN _RegFormObserverVN; // 0x168
	private UIWaitingForRequestController m_WaitingController; // 0x170

	// Methods

	// RVA: 0x3BD62DC Offset: 0x3BD62DC VA: 0x3BD62DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BD6388 Offset: 0x3BD6388 VA: 0x3BD6388 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BD854C Offset: 0x3BD854C VA: 0x3BD854C
	private void WatchScreenshot() { }

	// RVA: 0x3BD8680 Offset: 0x3BD8680 VA: 0x3BD8680 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3BD885C Offset: 0x3BD885C VA: 0x3BD885C
	private void CheckCSVException() { }

	[IteratorStateMachine]
	// RVA: 0x3BD87AC Offset: 0x3BD87AC VA: 0x3BD87AC
	private IEnumerator DelayCreateUI() { }

	// RVA: 0x3BD8A14 Offset: 0x3BD8A14 VA: 0x3BD8A14
	public List<UILoginButton.LoginButtionData> InitLoginButtonDatas() { }

	// RVA: 0x3BD790C Offset: 0x3BD790C VA: 0x3BD790C
	public void CreateLoginButtions() { }

	// RVA: 0x3BD9700 Offset: 0x3BD9700 VA: 0x3BD9700
	public bool NeedShowVK() { }

	// RVA: 0x3BD9694 Offset: 0x3BD9694 VA: 0x3BD9694
	public bool NeedShowFB() { }

	// RVA: 0x3BD9628 Offset: 0x3BD9628 VA: 0x3BD9628
	public bool NeedShowTwitter() { }

	// RVA: 0x3BD976C Offset: 0x3BD976C VA: 0x3BD976C
	public bool NeedShowHW() { }

	// RVA: 0x3BD97D8 Offset: 0x3BD97D8 VA: 0x3BD97D8
	public void CreataAge18UI() { }

	// RVA: 0x3BD9A90 Offset: 0x3BD9A90 VA: 0x3BD9A90
	private void ShowStartGameLabel() { }

	// RVA: 0x3BD5930 Offset: 0x3BD5930 VA: 0x3BD5930
	public void OnToggleTOSChange(bool tosToggle) { }

	// RVA: 0x3BD75D8 Offset: 0x3BD75D8 VA: 0x3BD75D8
	private void RestorePlatformLogin() { }

	// RVA: 0x3BD9DCC Offset: 0x3BD9DCC VA: 0x3BD9DCC
	private void _RestorePlatformLogin() { }

	// RVA: 0x3BDA198 Offset: 0x3BDA198 VA: 0x3BDA198
	private bool TryAutoLoginFromPGS() { }

	// RVA: 0x3BDA0C8 Offset: 0x3BDA0C8 VA: 0x3BDA0C8
	private void AutoLogin(PlatformType platformType) { }

	// RVA: 0x3BDA268 Offset: 0x3BDA268 VA: 0x3BDA268
	private void ManualLogin(PlatformType platformType) { }

	// RVA: 0x3BDA6AC Offset: 0x3BDA6AC VA: 0x3BDA6AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BDAA5C Offset: 0x3BDAA5C VA: 0x3BDAA5C
	private void OnBtnGuestLogin() { }

	// RVA: 0x3BDAB6C Offset: 0x3BDAB6C VA: 0x3BDAB6C
	private void ProcessGuestRestore() { }

	// RVA: 0x3BDB030 Offset: 0x3BDB030 VA: 0x3BDB030
	private void OnMigrateGuestResult(SDKLogin.SAFGuestResult safResult) { }

	// RVA: 0x3BDB8D0 Offset: 0x3BDB8D0 VA: 0x3BDB8D0
	private void OnGuestRestorePrompted() { }

	// RVA: 0x3BDB5E4 Offset: 0x3BDB5E4 VA: 0x3BDB5E4
	private void GuestRestoreTryAgain() { }

	// RVA: 0x3BDAF3C Offset: 0x3BDAF3C VA: 0x3BDAF3C
	private void GuestLogin() { }

	// RVA: 0x3BDBB04 Offset: 0x3BDBB04 VA: 0x3BDBB04
	private void OnBtnLoginVKClick() { }

	// RVA: 0x3BDBB68 Offset: 0x3BDBB68 VA: 0x3BDBB68
	private void OnBtnFacebookClick() { }

	// RVA: 0x3BDBBCC Offset: 0x3BDBBCC VA: 0x3BDBBCC
	private void OnBtnTwitterClick() { }

	// RVA: 0x3BDBC30 Offset: 0x3BDBC30 VA: 0x3BDBC30
	private void OnBtnAppleClick() { }

	// RVA: 0x3BDBC94 Offset: 0x3BDBC94 VA: 0x3BDBC94
	private void OnBtnHuaweiClick() { }

	// RVA: 0x3BDBD4C Offset: 0x3BDBD4C VA: 0x3BDBD4C
	private void OnBtnGarenaClick() { }

	// RVA: 0x3BDBDB0 Offset: 0x3BDBDB0 VA: 0x3BDBDB0
	private void OnBtnVKClick() { }

	// RVA: 0x3BDBE14 Offset: 0x3BDBE14 VA: 0x3BDBE14
	private void OnBtnGoogleClick() { }

	// RVA: 0x3BDBE78 Offset: 0x3BDBE78 VA: 0x3BDBE78
	private void OnBtnEmailClick() { }

	// RVA: 0x3BDBEDC Offset: 0x3BDBEDC VA: 0x3BDBEDC
	private void OnMoreChannelClick() { }

	// RVA: 0x3BDC594 Offset: 0x3BDC594 VA: 0x3BDC594
	private void VerifyAgeForAntiAddiction() { }

	// RVA: 0x3BDCAF0 Offset: 0x3BDCAF0 VA: 0x3BDCAF0
	private void CheckAgeCtrlByStoreUS() { }

	// RVA: 0x3BDCBB8 Offset: 0x3BDCBB8 VA: 0x3BDCBB8
	private void OnCheckedAgeCtrlByStoreUS() { }

	// RVA: 0x3BDCC78 Offset: 0x3BDCC78 VA: 0x3BDCC78
	private void CheckMsdkRegFormVN() { }

	// RVA: 0x3BDCD90 Offset: 0x3BDCD90 VA: 0x3BDCD90
	private bool _CheckMsdkRegFormVN() { }

	// RVA: 0x3BDD724 Offset: 0x3BDD724 VA: 0x3BDD724
	private void _OnCheckedMsdkRegFormVN(RegFormCallback.Result ret) { }

	// RVA: 0x3BDC9E8 Offset: 0x3BDC9E8 VA: 0x3BDC9E8
	private void GotoLobby() { }

	// RVA: 0x3BDDEB0 Offset: 0x3BDDEB0 VA: 0x3BDDEB0
	private void ContinueGotoLobby() { }

	// RVA: 0x3BDDBE8 Offset: 0x3BDDBE8 VA: 0x3BDDBE8
	private bool IsVNLockRegionAndIP() { }

	// RVA: 0x3BDDCF4 Offset: 0x3BDDCF4 VA: 0x3BDDCF4
	private bool TryShowVNForceBindAccount() { }

	// RVA: 0x3BDE63C Offset: 0x3BDE63C VA: 0x3BDE63C
	private bool ShowVNForceBindAccount(bool bindSecondaryPlatform) { }

	// RVA: 0x3BDE990 Offset: 0x3BDE990 VA: 0x3BDE990
	private static bool HasSecondaryPlatformBinding(SDKBind.PlatformBindingInfo info) { }

	// RVA: 0x3BDE5F4 Offset: 0x3BDE5F4 VA: 0x3BDE5F4
	private static bool IsVNForceBindAccountEnabled() { }

	// RVA: 0x3BDEAB8 Offset: 0x3BDEAB8 VA: 0x3BDEAB8
	private static bool IsFFOVNForceBindAccountEnabled() { }

	// RVA: 0x3BDEB4C Offset: 0x3BDEB4C VA: 0x3BDEB4C
	private static bool IsFFMVNForceBindAccountEnabled() { }

	// RVA: 0x3BDE078 Offset: 0x3BDE078 VA: 0x3BDE078
	private bool TryShowFFVNDownloadGuide() { }

	// RVA: 0x3BDEBE0 Offset: 0x3BDEBE0 VA: 0x3BDEBE0
	private static bool IsVNDownloadGuideEnabled() { }

	// RVA: 0x3BDEC28 Offset: 0x3BDEC28 VA: 0x3BDEC28
	private static bool IsFFOVNDownloadGuideEnabled() { }

	// RVA: 0x3BDECBC Offset: 0x3BDECBC VA: 0x3BDECBC
	private static bool IsFFMVNDownloadGuideEnabled() { }

	// RVA: 0x3BDED50 Offset: 0x3BDED50 VA: 0x3BDED50
	private void OpenFFVNStore() { }

	// RVA: 0x3BDE540 Offset: 0x3BDE540 VA: 0x3BDE540
	private void GotoLobbyInternal() { }

	// RVA: 0x3BDEE44 Offset: 0x3BDEE44 VA: 0x3BDEE44
	private bool IsWaitingAsyncPreloadFinished() { }

	[IteratorStateMachine]
	// RVA: 0x3BDE490 Offset: 0x3BDE490 VA: 0x3BDE490
	private IEnumerator WaitPreloadFinishGotoLobby() { }

	// RVA: 0x3BDEFC4 Offset: 0x3BDEFC4 VA: 0x3BDEFC4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BE1430 Offset: 0x3BE1430 VA: 0x3BE1430 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BD7048 Offset: 0x3BD7048 VA: 0x3BD7048
	private void SelectDefaultServer() { }

	// RVA: 0x3BDFABC Offset: 0x3BDFABC VA: 0x3BDFABC
	private void SetBtnStartGameActive(bool active, bool showLabel) { }

	// RVA: 0x3BE0B34 Offset: 0x3BE0B34 VA: 0x3BE0B34
	public void StartGame() { }

	// RVA: 0x3BE14F0 Offset: 0x3BE14F0 VA: 0x3BE14F0
	private void ProcessStartGame() { }

	// RVA: 0x3BE0240 Offset: 0x3BE0240 VA: 0x3BE0240
	private void OpenRegisterController() { }

	// RVA: 0x3BE1694 Offset: 0x3BE1694 VA: 0x3BE1694
	private bool IsFFIPackage() { }

	// RVA: 0x3BE1738 Offset: 0x3BE1738 VA: 0x3BE1738
	private bool IsFFVNPackage() { }

	// RVA: 0x3BE17DC Offset: 0x3BE17DC VA: 0x3BE17DC
	private bool IsAppleLogin() { }

	// RVA: 0x3BDFCB8 Offset: 0x3BDFCB8 VA: 0x3BDFCB8
	private bool ShouldShowAppleLoginHint() { }

	// RVA: 0x3BDFD3C Offset: 0x3BDFD3C VA: 0x3BDFD3C
	private void ShowAppleLoginHintPopup() { }

	// RVA: 0x3BE11D4 Offset: 0x3BE11D4 VA: 0x3BE11D4
	public void OnLogoutBtnClick() { }

	// RVA: 0x3BE196C Offset: 0x3BE196C VA: 0x3BE196C
	private void UpdateLoginButtons(bool showStartGameLabel = true) { }

	// RVA: 0x3BD8330 Offset: 0x3BD8330 VA: 0x3BD8330
	private void Refresh(bool showStartGameLabel = true) { }

	// RVA: 0x3BE13CC Offset: 0x3BE13CC VA: 0x3BE13CC
	private void RefreshPlayerInfo() { }

	// RVA: 0x3BE1EEC Offset: 0x3BE1EEC VA: 0x3BE1EEC
	private void RefreshLoginRegion() { }

	[IteratorStateMachine]
	// RVA: 0x3BDBA18 Offset: 0x3BDBA18 VA: 0x3BDBA18
	private IEnumerator SetButtonCoolDown(UIButton btn, float delayTime) { }

	// RVA: 0x3BD9D60 Offset: 0x3BD9D60 VA: 0x3BD9D60
	private bool CheckIfPolicyPopupNeeded(Action callback) { }

	// RVA: 0x3BE26E0 Offset: 0x3BE26E0 VA: 0x3BE26E0
	private bool CheckIfGDPRPopupNeeded(Action callback) { }

	// RVA: 0x3BE2368 Offset: 0x3BE2368 VA: 0x3BE2368
	private bool CheckIfDMAPopupNeeded(Action callback) { }

	// RVA: 0x3BE2C7C Offset: 0x3BE2C7C VA: 0x3BE2C7C
	private void OnEventCloseLogin() { }

	// RVA: 0x3BD7FA4 Offset: 0x3BD7FA4 VA: 0x3BD7FA4
	private void ShowMaintenanceMessage(string content) { }

	// RVA: 0x3BD8218 Offset: 0x3BD8218 VA: 0x3BD8218
	private void InitBG() { }

	// RVA: 0x3BE32C8 Offset: 0x3BE32C8 VA: 0x3BE32C8
	public void SetSpineBGActive(bool active) { }

	// RVA: 0x3BE2CE0 Offset: 0x3BE2CE0 VA: 0x3BE2CE0
	public void ShowSpineBG(ResourceID spineBGResID) { }

	// RVA: 0x3BE33BC Offset: 0x3BE33BC VA: 0x3BE33BC
	private void RefreshSpineBGOnFirstPreCull(Camera camera) { }

	// RVA: 0x3BDA8F8 Offset: 0x3BDA8F8 VA: 0x3BDA8F8
	private void CancelSpineBGFirstFrameRefresh() { }

	// RVA: 0x3BD83B8 Offset: 0x3BD83B8 VA: 0x3BD83B8
	public void TestInvalideClientVersion() { }

	// RVA: 0x3BE3598 Offset: 0x3BE3598 VA: 0x3BE3598
	public void SetTrialAccountID(string accounID) { }

	// RVA: 0x3BE37D8 Offset: 0x3BE37D8 VA: 0x3BE37D8
	private void CreateAccountRetrievalUI() { }

	// RVA: 0x3BE08CC Offset: 0x3BE08CC VA: 0x3BE08CC
	public void SetAccountRetrievalShow(bool show) { }

	// RVA: 0x3BE3A10 Offset: 0x3BE3A10 VA: 0x3BE3A10
	public void CreateDebugUI() { }

	// RVA: 0x3BE0398 Offset: 0x3BE0398 VA: 0x3BE0398
	private void CreateLoginSuccessUI() { }

	// RVA: 0x3BE05C4 Offset: 0x3BE05C4 VA: 0x3BE05C4
	public void SetLoginSuccessUIShow(bool show) { }

	// RVA: 0x3BE3C88 Offset: 0x3BE3C88 VA: 0x3BE3C88
	public void CreateRegionInfo() { }

	// RVA: 0x3BE3EB0 Offset: 0x3BE3EB0 VA: 0x3BE3EB0
	public void CreateOptionalDownloadandTips() { }

	// RVA: 0x3BE4160 Offset: 0x3BE4160 VA: 0x3BE4160
	public void CreateAgeTosUI() { }

	// RVA: 0x3BE06F8 Offset: 0x3BE06F8 VA: 0x3BE06F8
	public void SetAgeTosUIShow(bool show) { }

	// RVA: 0x3BE453C Offset: 0x3BE453C VA: 0x3BE453C
	private void CreateOfflinePlayUI() { }

	// RVA: 0x3BE0A00 Offset: 0x3BE0A00 VA: 0x3BE0A00
	public void SetOfflinePlayShow(bool show) { }

	// RVA: 0x3BE47AC Offset: 0x3BE47AC VA: 0x3BE47AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BE4864 Offset: 0x3BE4864 VA: 0x3BE4864
	private void <GuestRestoreTryAgain>b__50_0() { }

	[CompilerGenerated]
	// RVA: 0x3BE496C Offset: 0x3BE496C VA: 0x3BE496C
	private void <VerifyAgeForAntiAddiction>b__62_0() { }

	[CompilerGenerated]
	// RVA: 0x3BE4970 Offset: 0x3BE4970 VA: 0x3BE4970
	private void <TryShowVNForceBindAccount>b__73_0(SDKBind.PlatformBindingInfo info) { }

	// RVA: 0x3BE49D0 Offset: 0x3BE49D0 VA: 0x3BE49D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BE49D8 Offset: 0x3BE49D8 VA: 0x3BE49D8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3BE49E0 Offset: 0x3BE49E0 VA: 0x3BE49E0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RegFormObserverVN : RegFormCallback.IRegFormObserver // TypeDefIndex: 22634
{

	// Fields
	private UILoginController _Ctrl; // 0x10
	private bool _Shown; // 0x18
	private bool _Closed; // 0x19
	private bool _Completed; // 0x1A

	// Methods

	// RVA: 0x3BDD6F0 Offset: 0x3BDD6F0 VA: 0x3BDD6F0
	public void .ctor(UILoginController ctrl) { }

	// RVA: 0x3BE49E8 Offset: 0x3BE49E8 VA: 0x3BE49E8 Slot: 6
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnClosed(int closeType) { }

	// RVA: 0x3BE4DB0 Offset: 0x3BE4DB0 VA: 0x3BE4DB0 Slot: 4
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnCompleted(RegFormCallback.Result ret) { }

	// RVA: 0x3BE4E1C Offset: 0x3BE4E1C VA: 0x3BE4E1C
	private void HandleCompleted(RegFormCallback.Result ret) { }

	// RVA: 0x3BE4F7C Offset: 0x3BE4F7C VA: 0x3BE4F7C Slot: 5
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnShown() { }

	// RVA: 0x3BE5168 Offset: 0x3BE5168 VA: 0x3BE5168 Slot: 7
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnTimeoutBeforeShown(int elapsedMs) { }

	// RVA: 0x3BE51D4 Offset: 0x3BE51D4 VA: 0x3BE51D4 Slot: 8
	private void GarenaMSDK.RegFormCallback.IRegFormObserver.OnTimeoutAfterClosed(int elapsedMs) { }

	// RVA: 0x3BE5240 Offset: 0x3BE5240 VA: 0x3BE5240 Slot: 9
	public void OnGetUserVerificationInfo(RegFormCallback.VerificationInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 22633
{

	// Fields
	public UILoginController.RegFormObserverVN <>4__this; // 0x10
	public RegFormCallback.Result ret; // 0x18

	// Methods

	// RVA: 0x3BE4F74 Offset: 0x3BE4F74 VA: 0x3BE4F74
	public void .ctor() { }

	// RVA: 0x3BE52A4 Offset: 0x3BE52A4 VA: 0x3BE52A4
	internal void <HandleCompleted>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22635
{

	// Fields
	public static readonly UILoginController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__46_0; // 0x8
	public static Action <>9__66_0; // 0x10
	public static Action <>9__69_0; // 0x18
	public static Action <>9__116_0; // 0x20

	// Methods

	// RVA: 0x3BE55C8 Offset: 0x3BE55C8 VA: 0x3BE55C8
	private static void .cctor() { }

	// RVA: 0x3BE562C Offset: 0x3BE562C VA: 0x3BE562C
	public void .ctor() { }

	// RVA: 0x3BE5634 Offset: 0x3BE5634 VA: 0x3BE5634
	internal void <ProcessGuestRestore>b__46_0() { }

	// RVA: 0x3BE56B4 Offset: 0x3BE56B4 VA: 0x3BE56B4
	internal void <_CheckMsdkRegFormVN>b__66_0() { }

	// RVA: 0x3BE57A8 Offset: 0x3BE57A8 VA: 0x3BE57A8
	internal void <_OnCheckedMsdkRegFormVN>b__69_0() { }

	// RVA: 0x3BE5828 Offset: 0x3BE5828 VA: 0x3BE5828
	internal void <TestInvalideClientVersion>b__116_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 22636
{

	// Fields
	public Action callback; // 0x10

	// Methods

	// RVA: 0x3BE2C74 Offset: 0x3BE2C74 VA: 0x3BE2C74
	public void .ctor() { }

	// RVA: 0x3BE5880 Offset: 0x3BE5880 VA: 0x3BE5880
	internal void <CheckIfGDPRPopupNeeded>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 22637
{

	// Fields
	public UILoginController <>4__this; // 0x10
	public PlatformType platformType; // 0x18

	// Methods

	// RVA: 0x3BDA6A4 Offset: 0x3BDA6A4 VA: 0x3BDA6A4
	public void .ctor() { }

	// RVA: 0x3BE5990 Offset: 0x3BE5990 VA: 0x3BE5990
	internal void <ManualLogin>b__0() { }

	// RVA: 0x3BE59B0 Offset: 0x3BE59B0 VA: 0x3BE59B0
	internal void <ManualLogin>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 22638
{

	// Fields
	public UILoginController <>4__this; // 0x10
	public string customerServiceUrl; // 0x18

	// Methods

	// RVA: 0x3BE188C Offset: 0x3BE188C VA: 0x3BE188C
	public void .ctor() { }

	// RVA: 0x3BE5A38 Offset: 0x3BE5A38 VA: 0x3BE5A38
	internal void <ShowAppleLoginHintPopup>b__0() { }

	// RVA: 0x3BE5A50 Offset: 0x3BE5A50 VA: 0x3BE5A50
	internal void <ShowAppleLoginHintPopup>b__1() { }

	// RVA: 0x3BE5B00 Offset: 0x3BE5B00 VA: 0x3BE5B00
	internal void <ShowAppleLoginHintPopup>b__2() { }

	// RVA: 0x3BE5B18 Offset: 0x3BE5B18 VA: 0x3BE5B18
	internal void <ShowAppleLoginHintPopup>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCreateUI>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22639
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILoginController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3BD89E8 Offset: 0x3BD89E8 VA: 0x3BD89E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3BE5B30 Offset: 0x3BE5B30 VA: 0x3BE5B30 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3BE5B34 Offset: 0x3BE5B34 VA: 0x3BE5B34 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3BE5DC8 Offset: 0x3BE5DC8 VA: 0x3BE5DC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3BE5DD0 Offset: 0x3BE5DD0 VA: 0x3BE5DD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3BE5E10 Offset: 0x3BE5E10 VA: 0x3BE5E10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetButtonCoolDown>d__105 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22640
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UILoginController <>4__this; // 0x28
	public UIButton btn; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3BE233C Offset: 0x3BE233C VA: 0x3BE233C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3BE5E18 Offset: 0x3BE5E18 VA: 0x3BE5E18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3BE5E1C Offset: 0x3BE5E1C VA: 0x3BE5E1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3BE5EF8 Offset: 0x3BE5EF8 VA: 0x3BE5EF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3BE5F00 Offset: 0x3BE5F00 VA: 0x3BE5F00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3BE5F40 Offset: 0x3BE5F40 VA: 0x3BE5F40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitPreloadFinishGotoLobby>d__87 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22641
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILoginController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3BDEF98 Offset: 0x3BDEF98 VA: 0x3BDEF98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3BE5F48 Offset: 0x3BE5F48 VA: 0x3BE5F48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3BE5F4C Offset: 0x3BE5F4C VA: 0x3BE5F4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3BE6178 Offset: 0x3BE6178 VA: 0x3BE6178 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3BE6180 Offset: 0x3BE6180 VA: 0x3BE6180 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3BE61C0 Offset: 0x3BE61C0 VA: 0x3BE61C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
