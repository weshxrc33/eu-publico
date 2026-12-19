// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLobbySocialAreaCarryHitController : UIBaseController // TypeDefIndex: 17442
{

	// Fields
	private static readonly string[] s_HitSpriteNames; // 0x0
	private const float AUTO_HIDE_DURATION = 5;
	private UIHudLobbySocialAreaCarryHitView m_View; // 0xB0
	private uint m_HideDelayCallID; // 0xB8
	private uint m_IconLoadTicket; // 0xBC

	// Methods

	// RVA: 0x225C538 Offset: 0x225C538 VA: 0x225C538
	public static ResourceID GetResourceID() { }

	// RVA: 0x225C5EC Offset: 0x225C5EC VA: 0x225C5EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x225C790 Offset: 0x225C790 VA: 0x225C790 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x225C910 Offset: 0x225C910 VA: 0x225C910
	public void ShowHitResult(uint hitCount) { }

	// RVA: 0x225CBEC Offset: 0x225CBEC VA: 0x225CBEC
	private void ResetHideTimer() { }

	// RVA: 0x225C854 Offset: 0x225C854 VA: 0x225C854
	private void CancelHideDelay() { }

	// RVA: 0x225CD08 Offset: 0x225CD08 VA: 0x225CD08
	public void .ctor() { }

	// RVA: 0x225CD90 Offset: 0x225CD90 VA: 0x225CD90
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x225CF74 Offset: 0x225CF74 VA: 0x225CF74
	private void <ResetHideTimer>b__9_0() { }

	// RVA: 0x225CFAC Offset: 0x225CFAC VA: 0x225CFAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225CFB4 Offset: 0x225CFB4 VA: 0x225CFB4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
