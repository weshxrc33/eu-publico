// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPaymentShopController : UIPaymentController.PaymentTabContentController // TypeDefIndex: 22941
{

	// Fields
	private UIPaymentShopView m_View; // 0xB0
	private const uint MAXWAITFRAMECOUNT = 10;
	private WebView m_WebView; // 0xB8
	private WebView.Rect m_WebViewRect; // 0xC0
	private UIModelPayment m_PaymentModel; // 0xC8
	private float m_LastRectWidht; // 0xD0
	private Coroutine m_OpenWebViewCoroutine; // 0xD8
	private List<AdvertDesc> _Ads; // 0xE0

	// Methods

	// RVA: 0x3D39A60 Offset: 0x3D39A60 VA: 0x3D39A60
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D39B0C Offset: 0x3D39B0C VA: 0x3D39B0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D39DD8 Offset: 0x3D39DD8 VA: 0x3D39DD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D39FE8 Offset: 0x3D39FE8 VA: 0x3D39FE8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D3A104 Offset: 0x3D3A104 VA: 0x3D3A104 Slot: 39
	public override void Show() { }

	// RVA: 0x3D3A300 Offset: 0x3D3A300 VA: 0x3D3A300 Slot: 40
	public override void Hide() { }

	// RVA: 0x3D3A36C Offset: 0x3D3A36C VA: 0x3D3A36C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D3A448 Offset: 0x3D3A448 VA: 0x3D3A448 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x3D3AA10 Offset: 0x3D3AA10 VA: 0x3D3AA10
	private void OnButtonClick() { }

	// RVA: 0x3D3A978 Offset: 0x3D3A978 VA: 0x3D3A978
	private void ApplyCdnUrlToNetworkTexture(UINetworkTextureExt networkTexture, string url) { }

	[IteratorStateMachine]
	// RVA: 0x3D3A250 Offset: 0x3D3A250 VA: 0x3D3A250
	private IEnumerator OpenWebView() { }

	// RVA: 0x3D39F3C Offset: 0x3D39F3C VA: 0x3D39F3C
	private void CloseWebView() { }

	// RVA: 0x3D3AC24 Offset: 0x3D3AC24 VA: 0x3D3AC24 Slot: 58
	public override void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x3D3ACE0 Offset: 0x3D3ACE0 VA: 0x3D3ACE0
	public void .ctor() { }

	// RVA: 0x3D3ACE8 Offset: 0x3D3ACE8 VA: 0x3D3ACE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D3ACF0 Offset: 0x3D3ACF0 VA: 0x3D3ACF0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D3ACF8 Offset: 0x3D3ACF8 VA: 0x3D3ACF8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D3AD00 Offset: 0x3D3AD00 VA: 0x3D3AD00
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3D3AD08 Offset: 0x3D3AD08 VA: 0x3D3AD08
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3D3AD10 Offset: 0x3D3AD10 VA: 0x3D3AD10
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D3AD18 Offset: 0x3D3AD18 VA: 0x3D3AD18
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x3D3AD20 Offset: 0x3D3AD20 VA: 0x3D3AD20
	public void <>iFixBaseProxy_OnPopUpWindowListChange(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenWebView>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22940
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentShopController <>4__this; // 0x20
	private int <frameCount>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D3ABF8 Offset: 0x3D3ABF8 VA: 0x3D3ABF8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D3AD28 Offset: 0x3D3AD28 VA: 0x3D3AD28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D3AD2C Offset: 0x3D3AD2C VA: 0x3D3AD2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D3B1B4 Offset: 0x3D3B1B4 VA: 0x3D3B1B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D3B1BC Offset: 0x3D3B1BC VA: 0x3D3B1BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D3B1FC Offset: 0x3D3B1FC VA: 0x3D3B1FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
