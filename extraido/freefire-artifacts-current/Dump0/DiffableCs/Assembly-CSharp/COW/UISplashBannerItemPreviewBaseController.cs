// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISplashBannerItemPreviewBaseController : UIPreviewPopUpWindowController // TypeDefIndex: 23509
{

	// Fields
	protected GameObject EventTrigger; // 0x118
	protected UISplashBannerItemCDNHelperUtil CDNHelperUtil; // 0x120
	protected UIButton NetworkTextureContentButton; // 0x128
	protected UIButton CDNSpecialButton; // 0x130
	protected UINetworkTexture NetworkTextureContent; // 0x138
	protected bool m_IsTodayNotShowBtnSelected; // 0x140
	protected bool m_IsSuccess; // 0x141
	protected SplashBannerInfo m_SplashBannerInfo; // 0x148
	protected bool m_LoadCdnTextureSuccess; // 0x150
	private string m_NeedLoadUrlStr; // 0x158
	private const float m_RotateRate = 0.5;
	private UIWishListBtnController m_WishListBtnCtrl; // 0x160
	private UIModelWishList ModelWishList; // 0x168
	protected Transform WishBtnContainer; // 0x170

	// Methods

	// RVA: 0x3FF0950 Offset: 0x3FF0950 VA: 0x3FF0950 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FF1AD4 Offset: 0x3FF1AD4 VA: 0x3FF1AD4 Slot: 113
	protected virtual SplashType GetSplashType() { }

	[IteratorStateMachine]
	// RVA: 0x3FF30D4 Offset: 0x3FF30D4 VA: 0x3FF30D4
	private IEnumerator StartCheckCdnTextureLoad() { }

	// RVA: 0x3FF1418 Offset: 0x3FF1418 VA: 0x3FF1418 Slot: 114
	public virtual void SetSplashData(SplashBannerInfo info) { }

	// RVA: 0x3FF37C8 Offset: 0x3FF37C8 VA: 0x3FF37C8
	private void SetWishListNodeActive(bool v) { }

	// RVA: 0x3FF3AB4 Offset: 0x3FF3AB4 VA: 0x3FF3AB4 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x3FF35B4 Offset: 0x3FF35B4 VA: 0x3FF35B4
	protected void InitCDNImageShow() { }

	// RVA: 0x3FF3DD8 Offset: 0x3FF3DD8 VA: 0x3FF3DD8
	protected void Ondraging(GameObject go, Vector2 delta) { }

	// RVA: 0x3FF40AC Offset: 0x3FF40AC VA: 0x3FF40AC Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x3FF187C Offset: 0x3FF187C VA: 0x3FF187C Slot: 115
	protected virtual void SuccessCallBack() { }

	// RVA: 0x3FF4190 Offset: 0x3FF4190 VA: 0x3FF4190
	protected void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x3FF1BB8 Offset: 0x3FF1BB8 VA: 0x3FF1BB8 Slot: 116
	public virtual string DontShowSplashBannnerCDNKey() { }

	// RVA: 0x3FF1E98 Offset: 0x3FF1E98 VA: 0x3FF1E98 Slot: 117
	protected virtual UILabel GetDontShowLabel() { }

	// RVA: 0x3FF0D14 Offset: 0x3FF0D14 VA: 0x3FF0D14 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FF3278 Offset: 0x3FF3278 VA: 0x3FF3278
	public void CreateWeaponInfoBySplashBannerInfo(bool refresh = false) { }

	// RVA: 0x3FF4458 Offset: 0x3FF4458 VA: 0x3FF4458
	private void ModifyWeaponModel() { }

	// RVA: 0x3FF31B0 Offset: 0x3FF31B0 VA: 0x3FF31B0
	protected bool IsShowDynamicImage() { }

	// RVA: 0x3FF471C Offset: 0x3FF471C VA: 0x3FF471C Slot: 118
	protected virtual void OnGotoNavigation() { }

	// RVA: 0x3FF1CC0 Offset: 0x3FF1CC0 VA: 0x3FF1CC0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3FF1DE0 Offset: 0x3FF1DE0 VA: 0x3FF1DE0 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3FF48C0 Offset: 0x3FF48C0 VA: 0x3FF48C0 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3FF34D4 Offset: 0x3FF34D4 VA: 0x3FF34D4
	private string GetModifyUrl(string url, bool useOrigin = false) { }

	// RVA: 0x3FF1A14 Offset: 0x3FF1A14 VA: 0x3FF1A14
	public void .ctor() { }

	// RVA: 0x3FF4920 Offset: 0x3FF4920 VA: 0x3FF4920
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FF4928 Offset: 0x3FF4928 VA: 0x3FF4928
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3FF4930 Offset: 0x3FF4930 VA: 0x3FF4930
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3FF4938 Offset: 0x3FF4938 VA: 0x3FF4938
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x3FF4940 Offset: 0x3FF4940 VA: 0x3FF4940
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartCheckCdnTextureLoad>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23508
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISplashBannerItemPreviewBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3FF3184 Offset: 0x3FF3184 VA: 0x3FF3184
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FF4948 Offset: 0x3FF4948 VA: 0x3FF4948 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FF494C Offset: 0x3FF494C VA: 0x3FF494C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FF4B9C Offset: 0x3FF4B9C VA: 0x3FF4B9C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FF4BA4 Offset: 0x3FF4BA4 VA: 0x3FF4BA4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FF4BE4 Offset: 0x3FF4BE4 VA: 0x3FF4BE4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
