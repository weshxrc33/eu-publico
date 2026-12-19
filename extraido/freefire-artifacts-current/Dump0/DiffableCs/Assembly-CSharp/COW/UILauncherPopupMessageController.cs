// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILauncherPopupMessageController : UIBaseController // TypeDefIndex: 22447
{

	// Fields
	private UILauncherPopupMessageView m_View; // 0xB0
	private UILauncherPopupMessageController.EButtonStyle m_ButtonStyle; // 0xB8
	private UILauncherPopupMessageController.ELauncherMessageType m_MessageType; // 0xBC
	private string m_Info; // 0xC0
	private string[] m_CDNUrlList; // 0xC8
	private string m_PatchNoteUrl; // 0xD0
	private string m_WebViewUrl; // 0xD8
	private WebView m_WebView; // 0xE0
	private string m_BGUrl; // 0xE8
	private bool m_HasMaxHint; // 0xF0
	private Action m_OnOK; // 0xF8
	private bool m_AllowCompatibleLogin; // 0x100
	private Action m_OnCompatibleLogin; // 0x108
	private Action m_OnRetry; // 0x110
	private int m_selectedIndex; // 0x118
	private List<UILobbyDotController> m_DotCtrls; // 0x120
	private List<UINetworkTexture> m_NetworkTextures; // 0x128
	private UICenterOnChild m_centerOnChild; // 0x130
	private UIOfflinePlayTipsController m_OfflinePlayTipsCtrl; // 0x138
	private static string defaultCDN; // 0x0
	private static string defaultBGCDN; // 0x8

	// Methods

	// RVA: 0x3AD0860 Offset: 0x3AD0860 VA: 0x3AD0860
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AD090C Offset: 0x3AD090C VA: 0x3AD090C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AD0E94 Offset: 0x3AD0E94 VA: 0x3AD0E94 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x3AD0F34 Offset: 0x3AD0F34 VA: 0x3AD0F34 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3AD1058 Offset: 0x3AD1058 VA: 0x3AD1058 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AD10D8 Offset: 0x3AD10D8 VA: 0x3AD10D8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3AD1198 Offset: 0x3AD1198 VA: 0x3AD1198
	public void ShowMessageBox(string info, UILauncherPopupMessageController.ELauncherMessageType mbType, Action onOK, UILauncherPopupMessageController.EButtonStyle buttonStyle = 1, string[] urlList, string patchNoteUrl, Action onRetry, string webViewUrl, string bgUrl, string maxUrl, bool allowCompatibleLogin = false, Action onCompatibleLogin) { }

	// RVA: 0x3AD2488 Offset: 0x3AD2488 VA: 0x3AD2488
	private void OnPatchNoteBtnClick() { }

	// RVA: 0x3AD2590 Offset: 0x3AD2590 VA: 0x3AD2590
	private void OnBtnOKClick() { }

	// RVA: 0x3AD2664 Offset: 0x3AD2664 VA: 0x3AD2664
	private void OnBtnCompatibleLoginClick() { }

	// RVA: 0x3AD26EC Offset: 0x3AD26EC VA: 0x3AD26EC
	private void OnBtnPlayOfflineClick() { }

	// RVA: 0x3AD1440 Offset: 0x3AD1440 VA: 0x3AD1440
	private void UpdateView() { }

	[IteratorStateMachine]
	// RVA: 0x3AD2D1C Offset: 0x3AD2D1C VA: 0x3AD2D1C
	private IEnumerator AutoScrollItem() { }

	// RVA: 0x3AD2DF8 Offset: 0x3AD2DF8 VA: 0x3AD2DF8
	private void OnAutoScrollAdItem() { }

	// RVA: 0x3AD2F3C Offset: 0x3AD2F3C VA: 0x3AD2F3C Slot: 39
	public override void Show() { }

	// RVA: 0x3AD2B2C Offset: 0x3AD2B2C VA: 0x3AD2B2C
	private UILobbyDotController CreateDot() { }

	// RVA: 0x3AD3064 Offset: 0x3AD3064 VA: 0x3AD3064
	private void GetCenterItem(GameObject centeredObject) { }

	// RVA: 0x3AD2AB0 Offset: 0x3AD2AB0 VA: 0x3AD2AB0
	public void SetOfflineTipsVisible(bool visible) { }

	// RVA: 0x3AD2840 Offset: 0x3AD2840 VA: 0x3AD2840
	public void OpenOfflinePlayTips() { }

	// RVA: 0x3AD321C Offset: 0x3AD321C VA: 0x3AD321C
	private UIBaseController CreateUI(Transform root, string path, Type classType) { }

	// RVA: 0x3AD3458 Offset: 0x3AD3458 VA: 0x3AD3458
	public void .ctor() { }

	// RVA: 0x3AD356C Offset: 0x3AD356C VA: 0x3AD356C
	private static void .cctor() { }

	// RVA: 0x3AD3600 Offset: 0x3AD3600 VA: 0x3AD3600
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AD3608 Offset: 0x3AD3608 VA: 0x3AD3608
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x3AD3610 Offset: 0x3AD3610 VA: 0x3AD3610
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3AD3618 Offset: 0x3AD3618 VA: 0x3AD3618
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3AD3620 Offset: 0x3AD3620 VA: 0x3AD3620
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3AD3628 Offset: 0x3AD3628 VA: 0x3AD3628
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EButtonStyle // TypeDefIndex: 22444
{

	// Fields
	public int value__; // 0x0
	public const UILauncherPopupMessageController.EButtonStyle None = 0;
	public const UILauncherPopupMessageController.EButtonStyle OK = 1;
	public const UILauncherPopupMessageController.EButtonStyle Update = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELauncherMessageType // TypeDefIndex: 22445
{

	// Fields
	public int value__; // 0x0
	public const UILauncherPopupMessageController.ELauncherMessageType SystemError = 0;
	public const UILauncherPopupMessageController.ELauncherMessageType Maintenance = 1;
	public const UILauncherPopupMessageController.ELauncherMessageType HotUpdate = 2;
	public const UILauncherPopupMessageController.ELauncherMessageType VersionUpdate = 3;
	public const UILauncherPopupMessageController.ELauncherMessageType DownloadRetry = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollItem>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22446
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILauncherPopupMessageController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AD2DCC Offset: 0x3AD2DCC VA: 0x3AD2DCC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AD3630 Offset: 0x3AD3630 VA: 0x3AD3630 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AD3634 Offset: 0x3AD3634 VA: 0x3AD3634 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AD3734 Offset: 0x3AD3734 VA: 0x3AD3734 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AD373C Offset: 0x3AD373C VA: 0x3AD373C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AD377C Offset: 0x3AD377C VA: 0x3AD377C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
