// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTutorialSniperScopeTypeController : UIPopupWindowController // TypeDefIndex: 22174
{

	// Fields
	private UIHudTutorialSniperScopeTypeView m_View; // 0xF0
	private Action m_HideAction; // 0xF8
	private float m_Time; // 0x100
	private int m_Second; // 0x104
	private bool m_PressFireScope; // 0x108
	private uint m_DelayCallPauseType2Video; // 0x10C
	private RenderTexture m_RenderTexture1; // 0x110
	private RenderTexture m_RenderTexture2; // 0x118

	// Methods

	// RVA: 0x39921D0 Offset: 0x39921D0 VA: 0x39921D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x399227C Offset: 0x399227C VA: 0x399227C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x399293C Offset: 0x399293C VA: 0x399293C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39929A0 Offset: 0x39929A0 VA: 0x39929A0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3992A04 Offset: 0x3992A04 VA: 0x3992A04 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3992ACC Offset: 0x3992ACC VA: 0x3992ACC
	private void Update() { }

	// RVA: 0x3992C98 Offset: 0x3992C98 VA: 0x3992C98
	private void OnClickConfirmBtn() { }

	// RVA: 0x3992D5C Offset: 0x3992D5C VA: 0x3992D5C
	private void OnPressFireScopeBtn() { }

	// RVA: 0x3992E60 Offset: 0x3992E60 VA: 0x3992E60
	private void OnClickScopeBtn() { }

	// RVA: 0x3992F60 Offset: 0x3992F60 VA: 0x3992F60
	public void SetHideAction(Action hideAction) { }

	// RVA: 0x3992654 Offset: 0x3992654 VA: 0x3992654
	private void PrepareAllVideo() { }

	// RVA: 0x3992FD0 Offset: 0x3992FD0 VA: 0x3992FD0
	private void PrepareVideo(ResourceID videoResID, VideoPlayer videoPlayer, Action videoPrepareAction, Action<RenderTexture> cacheRenderTexture, Action videoStartAction) { }

	// RVA: 0x3993620 Offset: 0x3993620 VA: 0x3993620
	private void OnVideoPreparedType1() { }

	// RVA: 0x3993878 Offset: 0x3993878 VA: 0x3993878
	private void OnVideoPreparedType2() { }

	// RVA: 0x3993900 Offset: 0x3993900 VA: 0x3993900
	private void OnVideoStartedType2() { }

	// RVA: 0x39936A8 Offset: 0x39936A8 VA: 0x39936A8
	public void SetRenderer(UITexture videoTexture, VideoPlayer videoPLayer, RenderTexture renderTexture) { }

	// RVA: 0x399398C Offset: 0x399398C VA: 0x399398C
	private void CacheRenderTexture1(RenderTexture renderTexture) { }

	// RVA: 0x39939FC Offset: 0x39939FC VA: 0x39939FC
	private void CacheRenderTexture2(RenderTexture renderTexture) { }

	// RVA: 0x3993A6C Offset: 0x3993A6C VA: 0x3993A6C
	public void .ctor() { }

	// RVA: 0x3993A88 Offset: 0x3993A88 VA: 0x3993A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3993A90 Offset: 0x3993A90 VA: 0x3993A90
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3993A98 Offset: 0x3993A98 VA: 0x3993A98
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3993AA0 Offset: 0x3993AA0 VA: 0x3993AA0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 22173
{

	// Fields
	public Action videoPrepareAction; // 0x10
	public Action videoStartAction; // 0x18

	// Methods

	// RVA: 0x3993618 Offset: 0x3993618 VA: 0x3993618
	public void .ctor() { }

	// RVA: 0x3993AA8 Offset: 0x3993AA8 VA: 0x3993AA8
	internal void <PrepareVideo>b__0(VideoPlayer source) { }

	// RVA: 0x3993ACC Offset: 0x3993ACC VA: 0x3993ACC
	internal void <PrepareVideo>b__1(VideoPlayer source, long frameIdx) { }
}
