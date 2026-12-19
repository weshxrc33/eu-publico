// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_DamageLabelController : UIBaseController // TypeDefIndex: 19579
{

	// Fields
	private UIHUDUGC_DamageLabelView m_View; // 0xB0
	private UITweener[] m_Tweeners; // 0xB8
	private TweenPosition m_TweenPosition; // 0xC0
	private TweenScale m_TweenScale; // 0xC8
	private Camera m_GameCamera; // 0xD0
	private Camera m_UICamera; // 0xD8
	private Vector3 m_Position; // 0xE0
	private Vector3 m_RandomOffset; // 0xEC
	private bool m_DoTween; // 0xF8
	private bool m_IsInited; // 0xF9
	private bool m_CanUpdate; // 0xFA

	// Methods

	// RVA: 0x2C497C4 Offset: 0x2C497C4 VA: 0x2C497C4
	public static UIHUDUGC_DamageLabelController Create(string value, int fontSize, int color, int timeOfStay, UGCLogicEntity target, Vector3 offset, Vector2 randomRange, bool doTween) { }

	// RVA: 0x2C4A260 Offset: 0x2C4A260 VA: 0x2C4A260
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C4A30C Offset: 0x2C4A30C VA: 0x2C4A30C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C4A58C Offset: 0x2C4A58C VA: 0x2C4A58C
	private void InitCameras() { }

	// RVA: 0x2C49E04 Offset: 0x2C49E04 VA: 0x2C49E04
	public void SetViewData(string value, int fontSize, int color, int timeOfStay, UGCLogicEntity target, Vector3 offset, Vector2 randomRange, bool doTween) { }

	// RVA: 0x2C4A70C Offset: 0x2C4A70C VA: 0x2C4A70C
	private Vector2 GetPosition(Vector3 postion) { }

	// RVA: 0x2C4AC4C Offset: 0x2C4AC4C VA: 0x2C4AC4C
	private void LateUpdate() { }

	// RVA: 0x2C4A8C8 Offset: 0x2C4A8C8 VA: 0x2C4A8C8
	private void SnapToScreenPixel(Transform target) { }

	[IteratorStateMachine]
	// RVA: 0x2C4AB84 Offset: 0x2C4AB84 VA: 0x2C4AB84
	private IEnumerator DelayStay(float delay) { }

	// RVA: 0x2C49A7C Offset: 0x2C49A7C VA: 0x2C49A7C
	public void ResetUI() { }

	// RVA: 0x2C4ADB4 Offset: 0x2C4ADB4 VA: 0x2C4ADB4
	public void .ctor() { }

	// RVA: 0x2C4AE3C Offset: 0x2C4AE3C VA: 0x2C4AE3C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayStay>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19578
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UIHUDUGC_DamageLabelController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2C4AD88 Offset: 0x2C4AD88 VA: 0x2C4AD88
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2C4AE44 Offset: 0x2C4AE44 VA: 0x2C4AE44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2C4AE48 Offset: 0x2C4AE48 VA: 0x2C4AE48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2C4B034 Offset: 0x2C4B034 VA: 0x2C4B034 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2C4B03C Offset: 0x2C4B03C VA: 0x2C4B03C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2C4B07C Offset: 0x2C4B07C VA: 0x2C4B07C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
