// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("UIPhotoWallFriendShowController")]
public class UIPhotoWallFriendShowController : UINavigationController // TypeDefIndex: 18208
{

	// Fields
	private UIPhotoWallFriendShowView m_View; // 0x128
	private const string DefaultNavigationTitle = "Photo Wall";
	private const string DefaultResourceName = "UIPhotoWallFriendShow";
	private ulong m_AccountId; // 0x130
	private BaseProfileInfo m_ProfileInfo; // 0x138
	private SocialBasicInfo m_SocialBasicInfo; // 0x140
	private AccountInfoBasic m_AccountInfoBasic; // 0x148
	private Texture2D m_RuntimePhotoWallTexture; // 0x150
	private Coroutine m_LoadPhotoWallCoroutine; // 0x158
	private uint m_PhotoWallLoadVersion; // 0x160

	// Methods

	// RVA: 0x26ACC78 Offset: 0x26ACC78 VA: 0x26ACC78
	public static ResourceID GetResourceID() { }

	// RVA: 0x26ACD2C Offset: 0x26ACD2C VA: 0x26ACD2C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x26AD8C0 Offset: 0x26AD8C0 VA: 0x26AD8C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26ADAF4 Offset: 0x26ADAF4 VA: 0x26ADAF4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26ADED8 Offset: 0x26ADED8 VA: 0x26ADED8
	private void OnReportBtnClick() { }

	// RVA: 0x26AD4A4 Offset: 0x26AD4A4 VA: 0x26AD4A4
	private void RefreshPhotoWallTexture() { }

	// RVA: 0x26AD798 Offset: 0x26AD798 VA: 0x26AD798
	private void RefreshBanTipState() { }

	// RVA: 0x26AE270 Offset: 0x26AE270 VA: 0x26AE270
	private string GetPhotoWallUrl() { }

	// RVA: 0x26ADC14 Offset: 0x26ADC14 VA: 0x26ADC14
	private void CancelPhotoWallLoading() { }

	[IteratorStateMachine]
	// RVA: 0x26AE428 Offset: 0x26AE428 VA: 0x26AE428
	private IEnumerator LoadPhotoWallTexture(string photoWallUrl, uint loadVersion) { }

	// RVA: 0x26ADCA8 Offset: 0x26ADCA8 VA: 0x26ADCA8
	private void ReleaseRuntimePhotoWallTexture() { }

	// RVA: 0x26AE534 Offset: 0x26AE534 VA: 0x26AE534
	public void .ctor() { }

	// RVA: 0x26AE5BC Offset: 0x26AE5BC VA: 0x26AE5BC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x26AE5C4 Offset: 0x26AE5C4 VA: 0x26AE5C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26AE5CC Offset: 0x26AE5CC VA: 0x26AE5CC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadPhotoWallTexture>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18207
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string photoWallUrl; // 0x20
	public uint loadVersion; // 0x28
	public UIPhotoWallFriendShowController <>4__this; // 0x30
	private UnityWebRequest <request>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26AE508 Offset: 0x26AE508 VA: 0x26AE508
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26AE5D4 Offset: 0x26AE5D4 VA: 0x26AE5D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26AE6CC Offset: 0x26AE6CC VA: 0x26AE6CC Slot: 6
	private bool MoveNext() { }

	// RVA: 0x26AED30 Offset: 0x26AED30 VA: 0x26AED30
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x26AEE44 Offset: 0x26AEE44 VA: 0x26AEE44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26AEE4C Offset: 0x26AEE4C VA: 0x26AEE4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26AEE8C Offset: 0x26AEE8C VA: 0x26AEE8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
