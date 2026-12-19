// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWebViewWindowController : UIWebViewWindowBaseController // TypeDefIndex: 23894
{

	// Fields
	private UIWebViewWindowView m_View; // 0x128
	private uint m_UpdateDelayCallId; // 0x130
	private float _LastProgress; // 0x134
	private float _NextProgress; // 0x138
	private long _LastProgressTicks; // 0x140
	private long _LastLoadTicks; // 0x148
	private long _BeginLoadTicks; // 0x150
	private long _TotalLoadingTime; // 0x158
	private long _BeginOpenTicks; // 0x160
	private long _TotalOpenTime; // 0x168
	private bool _Loading; // 0x170
	private bool _Loaded; // 0x171
	private uint _ReloadBtnClickedCnt; // 0x174
	private uint _CloseBtnClickedCnt; // 0x178
	private uint _ExternalBtnClickedCnt; // 0x17C
	private string _url; // 0x180

	// Properties
	private float ProgressAnimationDuration { get; }
	private float PromptReloadDuration { get; }

	// Methods

	// RVA: 0x418D530 Offset: 0x418D530 VA: 0x418D530
	public static ResourceID GetResourceID() { }

	// RVA: 0x418D5DC Offset: 0x418D5DC VA: 0x418D5DC
	private float get_ProgressAnimationDuration() { }

	// RVA: 0x418D6FC Offset: 0x418D6FC VA: 0x418D6FC
	private float get_PromptReloadDuration() { }

	// RVA: 0x418D81C Offset: 0x418D81C VA: 0x418D81C
	private void _UpdateProgress(float progress) { }

	// RVA: 0x418D948 Offset: 0x418D948 VA: 0x418D948
	private float _SmoothProgress() { }

	// RVA: 0x418DAF0 Offset: 0x418DAF0 VA: 0x418DAF0
	private void ToggleReturnButton(bool enabled) { }

	// RVA: 0x418DBA8 Offset: 0x418DBA8 VA: 0x418DBA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x418DFEC Offset: 0x418DFEC VA: 0x418DFEC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x418E04C Offset: 0x418E04C VA: 0x418E04C
	private void HandleURL(string url) { }

	// RVA: 0x418E150 Offset: 0x418E150 VA: 0x418E150
	public void SetData(string url) { }

	// RVA: 0x418E608 Offset: 0x418E608 VA: 0x418E608 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x418E668 Offset: 0x418E668 VA: 0x418E668 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x418E72C Offset: 0x418E72C VA: 0x418E72C
	private void OnCloseButtonClick() { }

	// RVA: 0x418EB6C Offset: 0x418EB6C VA: 0x418EB6C
	private void ResetEventTypeKellyRunWebPageLogInfo() { }

	// RVA: 0x418EBD8 Offset: 0x418EBD8 VA: 0x418EBD8
	private void OnReloadButtonClick() { }

	// RVA: 0x418ED90 Offset: 0x418ED90 VA: 0x418ED90
	private void OnExternalButtonClick() { }

	// RVA: 0x418EFB8 Offset: 0x418EFB8 VA: 0x418EFB8
	private void OnReturnButtonClick() { }

	// RVA: 0x418E814 Offset: 0x418E814 VA: 0x418E814
	private void SendEventTypeKellyRunWebPageLog() { }

	// RVA: 0x418F020 Offset: 0x418F020 VA: 0x418F020 Slot: 80
	protected override void OnWebViewErrorFallbackStatusChanging(WebView.FallbackStatus before, WebView.FallbackStatus after) { }

	// RVA: 0x418F240 Offset: 0x418F240 VA: 0x418F240
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x418F248 Offset: 0x418F248 VA: 0x418F248
	private void <OnUIInit>b__24_0() { }

	[CompilerGenerated]
	// RVA: 0x418FACC Offset: 0x418FACC VA: 0x418FACC
	private void <OnUIInit>b__24_1(int id, bool canGoBackward) { }

	// RVA: 0x418FAD4 Offset: 0x418FAD4 VA: 0x418FAD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x418FAD8 Offset: 0x418FAD8 VA: 0x418FAD8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x418FAE0 Offset: 0x418FAE0 VA: 0x418FAE0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x418FAE4 Offset: 0x418FAE4 VA: 0x418FAE4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x418FAE8 Offset: 0x418FAE8 VA: 0x418FAE8
	public void <>iFixBaseProxy_OnWebViewErrorFallbackStatusChanging(WebView.FallbackStatus P0, WebView.FallbackStatus P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23893
{

	// Fields
	public static readonly UIWebViewWindowController.<>c <>9; // 0x0
	public static Func<WebExternalBrowserLimit, string> <>9__27_0; // 0x8
	public static Action<int, string> <>9__33_0; // 0x10

	// Methods

	// RVA: 0x418FB60 Offset: 0x418FB60 VA: 0x418FB60
	private static void .cctor() { }

	// RVA: 0x418FBC4 Offset: 0x418FBC4 VA: 0x418FBC4
	public void .ctor() { }

	// RVA: 0x418FBCC Offset: 0x418FBCC VA: 0x418FBCC
	internal string <SetData>b__27_0(WebExternalBrowserLimit t) { }

	// RVA: 0x418FBE4 Offset: 0x418FBE4 VA: 0x418FBE4
	internal void <OnExternalButtonClick>b__33_0(int id, string url) { }
}
