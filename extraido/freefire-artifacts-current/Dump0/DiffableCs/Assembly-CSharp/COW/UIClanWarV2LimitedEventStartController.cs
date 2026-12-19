// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanWarV2LimitedEventStartController : UIPopupWindowController // TypeDefIndex: 20130
{

	// Fields
	private UIClanWarV2LimitedEventStartView m_View; // 0xF0
	private UIModelGroup m_ModelGroup; // 0xF8
	private ulong m_CurrentTimeStamp; // 0x100
	private ulong m_EndTimeStamp; // 0x108
	private uint m_DelayCall; // 0x110
	private GameObject m_BgVfx; // 0x118
	private ResourceID m_BgVfxRes; // 0x120
	private Coroutine m_Cor; // 0x128
	private UIModelClanWarV2 m_ModelWar; // 0x130
	private const string GO_TO_CLANWAR_MODE_PARAMS = "V2_Team_4_Match_13_Map_99_Game_1";
	private const string GO_TO_CLANWAR_CSMODE_PARAMS = "V2_Team_4_Match_13_Map_99_Game_15";
	private const int EFFECT_WIDGET_DEPTH = 1;
	private uint m_Season; // 0x138
	private uint m_Round; // 0x13C
	private bool m_IsReady; // 0x140

	// Methods

	// RVA: 0x2F537AC Offset: 0x2F537AC VA: 0x2F537AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F53858 Offset: 0x2F53858 VA: 0x2F53858 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F53BCC Offset: 0x2F53BCC VA: 0x2F53BCC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F53C84 Offset: 0x2F53C84 VA: 0x2F53C84
	public void SetViewData(uint season, uint round) { }

	[IteratorStateMachine]
	// RVA: 0x2F54198 Offset: 0x2F54198 VA: 0x2F54198
	private IEnumerator CreateBgVFX() { }

	// RVA: 0x2F543A0 Offset: 0x2F543A0 VA: 0x2F543A0
	private void OnJumpBtnClick() { }

	// RVA: 0x2F544B0 Offset: 0x2F544B0 VA: 0x2F544B0
	private void OnFunctionalBtnClick() { }

	// RVA: 0x2F547A8 Offset: 0x2F547A8 VA: 0x2F547A8
	private void OnCloseBtnClick() { }

	// RVA: 0x2F54240 Offset: 0x2F54240 VA: 0x2F54240
	private void CountDown() { }

	// RVA: 0x2F5480C Offset: 0x2F5480C VA: 0x2F5480C
	public void .ctor() { }

	// RVA: 0x2F54884 Offset: 0x2F54884 VA: 0x2F54884
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F5488C Offset: 0x2F5488C VA: 0x2F5488C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateBgVFX>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20129
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanWarV2LimitedEventStartController <>4__this; // 0x20
	private GameObject <res>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F54374 Offset: 0x2F54374 VA: 0x2F54374
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F54894 Offset: 0x2F54894 VA: 0x2F54894 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F54898 Offset: 0x2F54898 VA: 0x2F54898 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F54B7C Offset: 0x2F54B7C VA: 0x2F54B7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F54B84 Offset: 0x2F54B84 VA: 0x2F54B84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F54BC4 Offset: 0x2F54BC4 VA: 0x2F54BC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
