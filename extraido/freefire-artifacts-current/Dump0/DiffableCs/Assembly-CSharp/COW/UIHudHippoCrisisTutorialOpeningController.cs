// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisTutorialOpeningController : UIBaseController // TypeDefIndex: 16992
{

	// Fields
	private UIHudHippoCrisisTutorialOpeningView m_View; // 0xB0
	private List<int> m_GuideTypeLst; // 0xB8
	private UINetworkTexture m_CDNTxture; // 0xC0
	private int mCurGuideIdx; // 0xC8
	private List<ResourceID> m_VoiceRes; // 0xD0
	private const string VOICE_PREFIX = "SOUND_HIPPOCRISIS_TIP{0}_F_{1}";

	// Methods

	// RVA: 0x20408DC Offset: 0x20408DC VA: 0x20408DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2040988 Offset: 0x2040988 VA: 0x2040988 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2041040 Offset: 0x2041040 VA: 0x2041040 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2040D10 Offset: 0x2040D10 VA: 0x2040D10
	private void InitVoiceRes() { }

	// RVA: 0x204111C Offset: 0x204111C VA: 0x204111C
	public void StartGuide() { }

	[IteratorStateMachine]
	// RVA: 0x204118C Offset: 0x204118C VA: 0x204118C
	private IEnumerator CoStartGuide() { }

	// RVA: 0x2041268 Offset: 0x2041268 VA: 0x2041268
	private void UpdateCDN() { }

	// RVA: 0x2041478 Offset: 0x2041478 VA: 0x2041478
	private void OnNextGuide() { }

	// RVA: 0x20415D8 Offset: 0x20415D8 VA: 0x20415D8
	private void PlayVoice() { }

	// RVA: 0x20417B4 Offset: 0x20417B4 VA: 0x20417B4
	public void .ctor() { }

	// RVA: 0x20418C0 Offset: 0x20418C0 VA: 0x20418C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20418C8 Offset: 0x20418C8 VA: 0x20418C8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 16990
{

	// Fields
	public UIHudHippoCrisisTutorialOpeningController <>4__this; // 0x10
	public Vector2 fitSize; // 0x18

	// Methods

	// RVA: 0x2041470 Offset: 0x2041470 VA: 0x2041470
	public void .ctor() { }

	// RVA: 0x20418D0 Offset: 0x20418D0 VA: 0x20418D0
	internal void <UpdateCDN>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoStartGuide>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16991
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudHippoCrisisTutorialOpeningController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x204123C Offset: 0x204123C VA: 0x204123C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2041AD8 Offset: 0x2041AD8 VA: 0x2041AD8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2041ADC Offset: 0x2041ADC VA: 0x2041ADC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2041C54 Offset: 0x2041C54 VA: 0x2041C54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2041C5C Offset: 0x2041C5C VA: 0x2041C5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2041C9C Offset: 0x2041C9C VA: 0x2041C9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
