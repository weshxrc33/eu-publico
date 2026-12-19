// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("UIPhotoWallShowController")]
public class UIPhotoWallShowController : UINavigationController // TypeDefIndex: 18210
{

	// Fields
	private UIPhotoWallShowView m_View; // 0x128
	private const string DefaultNavigationTitle = "Photo Wall";
	private ulong m_AccountId; // 0x130
	private AccountInfoBasic m_AccountInfoBasic; // 0x138
	private AccountPersonalShowInfo m_AccountPersonalShowInfo; // 0x140
	private Texture m_LocalSavedPhotoWallTexture; // 0x148
	private Texture2D m_RuntimePhotoWallTexture; // 0x150
	private Coroutine m_LoadPhotoWallCoroutine; // 0x158
	private uint m_PhotoWallLoadVersion; // 0x160

	// Methods

	// RVA: 0x26AEE94 Offset: 0x26AEE94 VA: 0x26AEE94
	public static ResourceID GetResourceID() { }

	// RVA: 0x26AEF48 Offset: 0x26AEF48 VA: 0x26AEF48 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x26AF72C Offset: 0x26AF72C VA: 0x26AF72C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26AFA94 Offset: 0x26AFA94 VA: 0x26AFA94 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26B016C Offset: 0x26B016C VA: 0x26B016C
	private void OnEditBtnClick() { }

	// RVA: 0x26AF31C Offset: 0x26AF31C VA: 0x26AF31C
	private void RefreshPhotoWallTexture() { }

	// RVA: 0x26B052C Offset: 0x26B052C VA: 0x26B052C
	private void OnPhotoWallSaveSuccessEvent(UiPhotoWallSaveSuccessContext ctx) { }

	// RVA: 0x26AFD1C Offset: 0x26AFD1C VA: 0x26AFD1C
	private void ReleaseLocalSavedPhotoWallTexture() { }

	// RVA: 0x26AFC88 Offset: 0x26AFC88 VA: 0x26AFC88
	private void CancelPhotoWallLoading() { }

	[IteratorStateMachine]
	// RVA: 0x26B044C Offset: 0x26B044C VA: 0x26B044C
	private IEnumerator LoadPhotoWallTexture(string photoWallUrl, uint loadVersion) { }

	// RVA: 0x26AFF3C Offset: 0x26AFF3C VA: 0x26AFF3C
	private void ReleaseRuntimePhotoWallTexture() { }

	// RVA: 0x26B0284 Offset: 0x26B0284 VA: 0x26B0284
	private string GetPhotoWallUrl() { }

	// RVA: 0x26AF618 Offset: 0x26AF618 VA: 0x26AF618
	private void RefreshBanTipState() { }

	// RVA: 0x26B07FC Offset: 0x26B07FC VA: 0x26B07FC
	private void RefreshBanCountDown(bool isBanned) { }

	// RVA: 0x26B09A0 Offset: 0x26B09A0 VA: 0x26B09A0
	private void OnShareBtnClick() { }

	// RVA: 0x26B0AFC Offset: 0x26B0AFC VA: 0x26B0AFC Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x26B0BF4 Offset: 0x26B0BF4 VA: 0x26B0BF4 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x26B0DA8 Offset: 0x26B0DA8 VA: 0x26B0DA8
	public void .ctor() { }

	// RVA: 0x26B0E30 Offset: 0x26B0E30 VA: 0x26B0E30
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x26B0E38 Offset: 0x26B0E38 VA: 0x26B0E38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26B0E40 Offset: 0x26B0E40 VA: 0x26B0E40
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x26B0E48 Offset: 0x26B0E48 VA: 0x26B0E48
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x26B0E50 Offset: 0x26B0E50 VA: 0x26B0E50
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadPhotoWallTexture>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18209
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string photoWallUrl; // 0x20
	public uint loadVersion; // 0x28
	public UIPhotoWallShowController <>4__this; // 0x30
	private UnityWebRequest <request>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26B07D0 Offset: 0x26B07D0 VA: 0x26B07D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26B0E58 Offset: 0x26B0E58 VA: 0x26B0E58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26B0F50 Offset: 0x26B0F50 VA: 0x26B0F50 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x26B15B4 Offset: 0x26B15B4 VA: 0x26B15B4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x26B16C8 Offset: 0x26B16C8 VA: 0x26B16C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26B16D0 Offset: 0x26B16D0 VA: 0x26B16D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26B1710 Offset: 0x26B1710 VA: 0x26B1710 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
