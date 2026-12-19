// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudWhiteScreenController : UIBaseController // TypeDefIndex: 32246
{

	// Fields
	private const bool ReleaseTexOnHide = true;
	private const bool TmpRenderTex = false;
	private UIHudWhiteScreenView m_View; // 0xB0
	private TweenAlpha m_TweenAlpha; // 0xB8
	private TweenAlpha m_TweenScreenAlpha; // 0xC0
	private IEnumerator m_Coroutine; // 0xC8
	private EventDelegate m_Delegate; // 0xD0
	private float m_EndTime; // 0xD8
	private AudioResource m_AudioRes; // 0xE0
	private RenderTexture m_RenderTexture; // 0xE8
	private Camera m_RenderCam; // 0xF0

	// Methods

	// RVA: 0x55AB7B4 Offset: 0x55AB7B4 VA: 0x55AB7B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x55AB860 Offset: 0x55AB860 VA: 0x55AB860 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55ABBB0 Offset: 0x55ABBB0 VA: 0x55ABBB0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x55AC25C Offset: 0x55AC25C VA: 0x55AC25C
	public void ShowWhiteScreen(float secs) { }

	// RVA: 0x55AC3D8 Offset: 0x55AC3D8 VA: 0x55AC3D8
	private float CalcEndTime(float secs) { }

	// RVA: 0x55ABF00 Offset: 0x55ABF00 VA: 0x55ABF00
	private void StopUnfinishedCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x55AC48C Offset: 0x55AC48C VA: 0x55AC48C
	private IEnumerator DoShowWhiteScreen(float whiteSecs, float fadeSecs) { }

	// RVA: 0x55ABE2C Offset: 0x55ABE2C VA: 0x55ABE2C
	private void StopWhiteScreenSound() { }

	// RVA: 0x55AC580 Offset: 0x55AC580 VA: 0x55AC580
	private void Fade(ref TweenAlpha tween, GameObject go, float secs) { }

	// RVA: 0x55AC6B8 Offset: 0x55AC6B8 VA: 0x55AC6B8
	private void CaptureScreenTexture(bool colored = false) { }

	// RVA: 0x55ACA58 Offset: 0x55ACA58 VA: 0x55ACA58
	private void CreateRenderTexInNeed() { }

	// RVA: 0x55AC0D8 Offset: 0x55AC0D8 VA: 0x55AC0D8
	private void ReleaseRenderTexInNeed() { }

	// RVA: 0x55ACC08 Offset: 0x55ACC08 VA: 0x55ACC08
	private void DoHide() { }

	[IDTag(0)]
	// RVA: 0x55ACC7C Offset: 0x55ACC7C VA: 0x55ACC7C
	private void OnObserverChange() { }

	[IDTag(1)]
	// RVA: 0x55ACD20 Offset: 0x55ACD20 VA: 0x55ACD20
	private void OnObserverChange(ObserverSwitchContext ctx) { }

	// RVA: 0x55ACD88 Offset: 0x55ACD88 VA: 0x55ACD88
	public void .ctor() { }

	// RVA: 0x55ACE10 Offset: 0x55ACE10 VA: 0x55ACE10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55ACE18 Offset: 0x55ACE18 VA: 0x55ACE18
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DoShowWhiteScreen>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32245
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudWhiteScreenController <>4__this; // 0x20
	public float whiteSecs; // 0x28
	public float fadeSecs; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55AC554 Offset: 0x55AC554 VA: 0x55AC554
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55ACE20 Offset: 0x55ACE20 VA: 0x55ACE20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55ACE24 Offset: 0x55ACE24 VA: 0x55ACE24 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55AD2D4 Offset: 0x55AD2D4 VA: 0x55AD2D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55AD2DC Offset: 0x55AD2DC VA: 0x55AD2DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55AD31C Offset: 0x55AD31C VA: 0x55AD31C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
