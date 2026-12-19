// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class ReplaykitMainController : UIBaseController // TypeDefIndex: 18432
{

	// Fields
	private ReplaykitMainView m_View; // 0xB0
	private const string REPLAYKIT_BUTTON_KEY = "ReplayKit_Button_Position";
	private const string ANIM_STAND = "UIFX_ReplayKitNormal";
	private const string ANIM_LEFT_OPEN = "UIFX_ReplayKitLeftOpen";
	private const string ANIM_RIGHT_OPEN = "UIFX_ReplayKitRightOpen";
	private const string ANIM_LEFT_OPEN_INGAME = "UIFX_ReplayKitLeftOpen_1";
	private const string ANIM_RIGHT_OPEN_INGAME = "UIFX_ReplayKitRightOpen_1";
	private const string FIRST_OPEN_CONTROLLER = "First_Open_ReplaykitMainController";
	private Vector2 minBound; // 0xB8
	private Vector2 maxBound; // 0xC0
	private Vector2 bound; // 0xC8
	private float ratio; // 0xD0
	private bool mbReplayKitInitialise; // 0xD4
	private Coroutine record_enumerator; // 0xD8
	private bool mbShowGuideView; // 0xE0
	private uint iDelayHideGuideKey; // 0xE4
	public bool isEmpty; // 0xE8
	private bool needNoticeHighlightRecord; // 0xE9

	// Methods

	// RVA: 0x27748DC Offset: 0x27748DC VA: 0x27748DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2774988 Offset: 0x2774988 VA: 0x2774988 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27753EC Offset: 0x27753EC VA: 0x27753EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2775774 Offset: 0x2775774 VA: 0x2775774 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2775B64 Offset: 0x2775B64 VA: 0x2775B64
	private string VectorToString(Vector3 v3) { }

	// RVA: 0x2775CDC Offset: 0x2775CDC VA: 0x2775CDC
	private Vector3 StringToVector3(string str) { }

	// RVA: 0x2775E88 Offset: 0x2775E88 VA: 0x2775E88
	private Vector3 LimitBound(Vector3 position) { }

	// RVA: 0x27757E0 Offset: 0x27757E0 VA: 0x27757E0
	private void InitReplayKit() { }

	// RVA: 0x2775F48 Offset: 0x2775F48 VA: 0x2775F48
	private void OnClickArrowBtn() { }

	// RVA: 0x2775FE4 Offset: 0x2775FE4 VA: 0x2775FE4
	private void OnClickRecordBtn() { }

	// RVA: 0x2776184 Offset: 0x2776184 VA: 0x2776184
	private void OnClickVideoBtn() { }

	// RVA: 0x27765B0 Offset: 0x27765B0 VA: 0x27765B0
	private void OnClickCloseBtn() { }

	// RVA: 0x277671C Offset: 0x277671C VA: 0x277671C
	private void OnClickReplayKit(GameObject gameObject) { }

	// RVA: 0x2776CE0 Offset: 0x2776CE0 VA: 0x2776CE0
	private void OnStartDragReplayKit(GameObject gameObject) { }

	// RVA: 0x2776E28 Offset: 0x2776E28 VA: 0x2776E28
	private void OnDragReplayKit(GameObject gameObject, Vector2 delta) { }

	// RVA: 0x2776F88 Offset: 0x2776F88 VA: 0x2776F88
	private void OnEndDragReplayKit(GameObject gameObject) { }

	// RVA: 0x2775378 Offset: 0x2775378 VA: 0x2775378
	private void OnCameraModeChanged(bool isOpen) { }

	// RVA: 0x2777078 Offset: 0x2777078 VA: 0x2777078
	private void OnHudClickRecord(bool delayRecordHighlight) { }

	// RVA: 0x27771C4 Offset: 0x27771C4 VA: 0x27771C4
	private void RefershContentLabel() { }

	// RVA: 0x277767C Offset: 0x277767C VA: 0x277767C Slot: 36
	protected override void OnVisibilityChanged() { }

	[IteratorStateMachine]
	// RVA: 0x27775CC Offset: 0x27775CC VA: 0x27775CC
	private IEnumerator UpdateRecordTime() { }

	// RVA: 0x2777768 Offset: 0x2777768 VA: 0x2777768
	private void OnInitialiseCallback(ReplayKitInitialisationState state, string message) { }

	// RVA: 0x2777890 Offset: 0x2777890 VA: 0x2777890
	private void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x277790C Offset: 0x277790C VA: 0x277790C
	private void OnStopRecordCallback(bool result, string message) { }

	// RVA: 0x2777988 Offset: 0x2777988 VA: 0x2777988
	private void OnRecordAvailableCallback(bool result, string message) { }

	// RVA: 0x2777A04 Offset: 0x2777A04 VA: 0x2777A04
	private void OnSaveRecordCallback(bool result, string message) { }

	// RVA: 0x2777B18 Offset: 0x2777B18 VA: 0x2777B18
	private void OnVideoMuxerActionCallback(int result, int progress) { }

	// RVA: 0x2777C20 Offset: 0x2777C20 VA: 0x2777C20
	private void OnAudioEncodeProgressCallback(int progress) { }

	// RVA: 0x2777D84 Offset: 0x2777D84 VA: 0x2777D84
	public void SetContainerVisable(bool isShow) { }

	// RVA: 0x2777E5C Offset: 0x2777E5C VA: 0x2777E5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2777EF4 Offset: 0x2777EF4 VA: 0x2777EF4
	private void <InitReplayKit>b__25_0() { }

	// RVA: 0x2777FAC Offset: 0x2777FAC VA: 0x2777FAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2777FB4 Offset: 0x2777FB4 VA: 0x2777FB4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2777FBC Offset: 0x2777FBC VA: 0x2777FBC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2777FC4 Offset: 0x2777FC4 VA: 0x2777FC4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UpdateRecordTime>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18431
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ReplaykitMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x277773C Offset: 0x277773C VA: 0x277773C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2777FCC Offset: 0x2777FCC VA: 0x2777FCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2777FD0 Offset: 0x2777FD0 VA: 0x2777FD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x27781E8 Offset: 0x27781E8 VA: 0x27781E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x27781F0 Offset: 0x27781F0 VA: 0x27781F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2778230 Offset: 0x2778230 VA: 0x2778230 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
