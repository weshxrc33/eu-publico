// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFrontEndPreviewCommonController : UIBaseController // TypeDefIndex: 24219
{

	// Fields
	private UIFrontEndPreviewCommonView m_View; // 0xB0
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xB8
	private FrontEndPreviewUIConfigData m_FrontEndPreviewUIConfigData; // 0xC0
	private FrontEndPreviewConfigData m_FrontEndPreviewConfigData; // 0xC8
	private bool m_NeedAutoCheckPreviewBorder; // 0xD0
	private UIWidget m_AutoCheckCachedPreviewBorder; // 0xD8
	private Vector3 m_OriginalHotFixPos; // 0xE0
	private bool m_IsDragItemDirty; // 0xEC
	private GameObject m_CachedPreview3DItem; // 0xF0
	private Transform m_CachedPreview3DItemTrans; // 0xF8
	private Coroutine m_DragCorotine; // 0x100
	private const float DRAG_ROTATE_RATE = 0.5;

	// Methods

	// RVA: 0x4318DE4 Offset: 0x4318DE4 VA: 0x4318DE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x4318E90 Offset: 0x4318E90 VA: 0x4318E90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4319370 Offset: 0x4319370 VA: 0x4319370 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x43194A4 Offset: 0x43194A4 VA: 0x43194A4
	public void SetPreviewBorder(UIWidget previewBorder) { }

	// RVA: 0x43195F8 Offset: 0x43195F8 VA: 0x43195F8
	public void SetViewData(FrontEndPreviewComponent comp) { }

	// RVA: 0x43196A8 Offset: 0x43196A8 VA: 0x43196A8
	public void ClearCache() { }

	// RVA: 0x4319A28 Offset: 0x4319A28 VA: 0x4319A28
	public void OnClosePreview() { }

	// RVA: 0x4319AF0 Offset: 0x4319AF0 VA: 0x4319AF0
	private void CloseAutoCheckPreviewBorder() { }

	// RVA: 0x4319B48 Offset: 0x4319B48 VA: 0x4319B48
	public void SetAutoCheckPreviewBorder(UIWidget widget) { }

	// RVA: 0x4319C70 Offset: 0x4319C70 VA: 0x4319C70
	private bool CheckDirty(UIWidget widget) { }

	// RVA: 0x431A04C Offset: 0x431A04C VA: 0x431A04C
	private void UpdateCachedPreviewBorder() { }

	// RVA: 0x431A1C4 Offset: 0x431A1C4 VA: 0x431A1C4
	private void Update() { }

	// RVA: 0x431A224 Offset: 0x431A224 VA: 0x431A224 Slot: 56
	public virtual UIFrontEndPreview2DItemController GetFrontEndPreview2DItemCtrl() { }

	// RVA: 0x431A380 Offset: 0x431A380 VA: 0x431A380 Slot: 57
	public virtual UIFrontEndPreviewHotFixDownloadBaseController GetHotFixDownloadBaseController() { }

	// RVA: 0x431A85C Offset: 0x431A85C VA: 0x431A85C
	public bool CheckAbReadyWhenClick() { }

	// RVA: 0x4319424 Offset: 0x4319424 VA: 0x4319424
	private void ClearDragCorotinue() { }

	// RVA: 0x431A8C4 Offset: 0x431A8C4 VA: 0x431A8C4
	private void OnDraging(GameObject go, Vector2 delta) { }

	// RVA: 0x431AB6C Offset: 0x431AB6C VA: 0x431AB6C
	private void OnDragStart(GameObject go) { }

	// RVA: 0x431ACD8 Offset: 0x431ACD8 VA: 0x431ACD8
	private void OnDragEnd(GameObject go) { }

	[IteratorStateMachine]
	// RVA: 0x431ADB4 Offset: 0x431ADB4 VA: 0x431ADB4
	private IEnumerator RecoverPreview3DItemRotation() { }

	// RVA: 0x431992C Offset: 0x431992C VA: 0x431992C
	public void SetDragEventListenerVisible(bool isVisible) { }

	// RVA: 0x431AE90 Offset: 0x431AE90 VA: 0x431AE90
	public void SetDragEventListenerEnable(bool enable) { }

	// RVA: 0x431AF8C Offset: 0x431AF8C VA: 0x431AF8C
	public void SetDragItemDirty(bool isDirty) { }

	// RVA: 0x431AFEC Offset: 0x431AFEC VA: 0x431AFEC
	private void OnRefreshDragEvnetListener(bool flag, bool flag1) { }

	// RVA: 0x431B1B0 Offset: 0x431B1B0 VA: 0x431B1B0
	private void OnShowEmoteBtnClick() { }

	// RVA: 0x4319738 Offset: 0x4319738 VA: 0x4319738
	public void SetShowEmoteBtnVisible(bool isVisible) { }

	// RVA: 0x431B4F4 Offset: 0x431B4F4 VA: 0x431B4F4 Slot: 58
	public virtual UIFrontEndPreviewVideoPlayerController GetVideoPlayerController() { }

	// RVA: 0x431B6BC Offset: 0x431B6BC VA: 0x431B6BC
	public void .ctor() { }

	// RVA: 0x431B754 Offset: 0x431B754 VA: 0x431B754
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x431B75C Offset: 0x431B75C VA: 0x431B75C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RecoverPreview3DItemRotation>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24218
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFrontEndPreviewCommonController <>4__this; // 0x20
	private GameObject <curgo>5__2; // 0x28
	private Transform <trans>5__3; // 0x30
	private Quaternion <lerproate>5__4; // 0x38
	private float <time>5__5; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x431AE64 Offset: 0x431AE64 VA: 0x431AE64
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x431B764 Offset: 0x431B764 VA: 0x431B764 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x431B768 Offset: 0x431B768 VA: 0x431B768 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x431BA24 Offset: 0x431BA24 VA: 0x431BA24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x431BA2C Offset: 0x431BA2C VA: 0x431BA2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x431BA6C Offset: 0x431BA6C VA: 0x431BA6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
