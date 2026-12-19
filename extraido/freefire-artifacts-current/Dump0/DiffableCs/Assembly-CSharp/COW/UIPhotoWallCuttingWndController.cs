// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("PhotoWallCuttingWndController")]
public class UIPhotoWallCuttingWndController : UIPopupWindowController // TypeDefIndex: 18204
{

	// Fields
	private UIPhotoWallCuttingWndView m_View; // 0xF0
	public UITexture capturePreviewTexture; // 0xF8
	private Material m_CropMaskMat; // 0x100
	public bool resizePreviewToCaptureSize; // 0x108
	public bool enableTargetFrameDrag; // 0x109
	public bool keepTargetFrameInsideBackground; // 0x10A
	public bool enableBackgroundPinchZoom; // 0x10B
	private float minBackgroundScale; // 0x10C
	private float maxBackgroundScale; // 0x110
	public Texture defaultBackgroundTexture; // 0x118
	public bool captureOnStart; // 0x120
	public bool hideTargetFrameDuringCapture; // 0x121
	public string outputFilePath; // 0x128
	private Texture2D m_LastCapturedTexture; // 0x130
	private AlbumPhotoInfo m_LastSavedAlbumPhotoInfo; // 0x138
	private Texture2D m_RuntimeBackgroundTexture; // 0x140
	private PhotoWallDraggableFrame m_BackgroundDrag; // 0x148
	private PhotoWallDraggableFrame m_TargetFrameDrag; // 0x150
	private LeanTouch m_RuntimeLeanTouch; // 0x158
	private Camera m_ResolvedUICamera; // 0x160
	private Vector4 m_CropMaskCenter; // 0x168
	private Vector4 m_CropMaskRadius; // 0x178
	private Vector3 m_DefaultBackgroundLocalPosition; // 0x188
	private Vector3 m_DefaultBackgroundLocalScale; // 0x194
	private Quaternion m_DefaultBackgroundLocalRotation; // 0x1A0
	private Vector3 m_InitialBackgroundLocalPosition; // 0x1B0
	private Vector3 m_InitialBackgroundLocalScale; // 0x1BC
	private Quaternion m_InitialBackgroundLocalRotation; // 0x1C8
	private Vector3 m_DefaultTargetFrameLocalPosition; // 0x1D8
	private Vector3 m_DefaultTargetFrameLocalScale; // 0x1E4
	private Quaternion m_DefaultTargetFrameLocalRotation; // 0x1F0
	private Vector3 m_InitialTargetFrameLocalPosition; // 0x200
	private Vector3 m_InitialTargetFrameLocalScale; // 0x20C
	private Quaternion m_InitialTargetFrameLocalRotation; // 0x218
	private int m_DefaultTargetFrameWidth; // 0x228
	private int m_DefaultTargetFrameHeight; // 0x22C
	private int m_InitialTargetFrameWidth; // 0x230
	private int m_InitialTargetFrameHeight; // 0x234
	private bool m_IsInitialized; // 0x238
	private bool m_IsCaptureButtonBound; // 0x239
	private bool m_IsGestureRegistered; // 0x23A
	private bool m_HasInitialLayoutState; // 0x23B
	public Action<AlbumPhotoInfo> OnCapturedPhotoSavedToAlbum; // 0x240

	// Properties
	public Texture2D LastCapturedTexture { get; }
	public AlbumPhotoInfo LastSavedAlbumPhotoInfo { get; }
	public long LastSavedAlbumTimeTicks { get; }
	public string LastSavedAlbumFilePath { get; }
	public string LastSavedAlbumThumbnailPath { get; }

	// Methods

	// RVA: 0x2686FE8 Offset: 0x2686FE8 VA: 0x2686FE8
	public Texture2D get_LastCapturedTexture() { }

	// RVA: 0x2687048 Offset: 0x2687048 VA: 0x2687048
	public AlbumPhotoInfo get_LastSavedAlbumPhotoInfo() { }

	// RVA: 0x26870A8 Offset: 0x26870A8 VA: 0x26870A8
	public long get_LastSavedAlbumTimeTicks() { }

	// RVA: 0x2687120 Offset: 0x2687120 VA: 0x2687120
	public string get_LastSavedAlbumFilePath() { }

	// RVA: 0x26871C8 Offset: 0x26871C8 VA: 0x26871C8
	public string get_LastSavedAlbumThumbnailPath() { }

	// RVA: 0x2687270 Offset: 0x2687270 VA: 0x2687270
	public static ResourceID GetResourceID() { }

	// RVA: 0x2687324 Offset: 0x2687324 VA: 0x2687324 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2687948 Offset: 0x2687948 VA: 0x2687948
	private void Start() { }

	// RVA: 0x26879A8 Offset: 0x26879A8 VA: 0x26879A8
	private void OnEnable() { }

	// RVA: 0x2687BC0 Offset: 0x2687BC0 VA: 0x2687BC0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x26880BC Offset: 0x26880BC VA: 0x26880BC
	private void OnDisable() { }

	// RVA: 0x26874B4 Offset: 0x26874B4 VA: 0x26874B4
	private void InitializeController() { }

	// RVA: 0x2688E88 Offset: 0x2688E88 VA: 0x2688E88 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2688EF4 Offset: 0x2688EF4 VA: 0x2688EF4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2688F60 Offset: 0x2688F60 VA: 0x2688F60 Slot: 31
	protected override void OnUIClose() { }

	[IDTag(1)]
	// RVA: 0x2688FCC Offset: 0x2688FCC VA: 0x2688FCC
	public void SetViewData(string filePath, bool isVertical) { }

	[IDTag(0)]
	// RVA: 0x26841D4 Offset: 0x26841D4 VA: 0x26841D4
	public void SetViewData(AlbumPhotoInfo albumPhotoInfo) { }

	// RVA: 0x2689570 Offset: 0x2689570 VA: 0x2689570
	private void OnCloseButtonClick() { }

	// RVA: 0x26895D4 Offset: 0x26895D4 VA: 0x26895D4
	private void OnResetButtonClick() { }

	// RVA: 0x2687A08 Offset: 0x2687A08 VA: 0x2687A08
	private void RegisterRuntimeEvents() { }

	// RVA: 0x268811C Offset: 0x268811C VA: 0x268811C
	private void UnregisterRuntimeEvents() { }

	// RVA: 0x2687C2C Offset: 0x2687C2C VA: 0x2687C2C
	private void CleanupController() { }

	// RVA: 0x2689A2C Offset: 0x2689A2C VA: 0x2689A2C
	private void LateUpdate() { }

	[ContextMenu("Capture Target Frame Region")]
	// RVA: 0x2689930 Offset: 0x2689930 VA: 0x2689930
	public void CaptureTargetFrameRegion() { }

	// RVA: 0x2689D70 Offset: 0x2689D70 VA: 0x2689D70
	public void SetBackgroundTexture(Texture texture) { }

	// RVA: 0x26890CC Offset: 0x26890CC VA: 0x26890CC
	public bool SetBackgroundTextureFromFile(string filePath) { }

	// RVA: 0x2689EEC Offset: 0x2689EEC VA: 0x2689EEC
	private void RefreshBackgroundTextureSize(Texture texture) { }

	// RVA: 0x268A71C Offset: 0x268A71C VA: 0x268A71C
	private void ReplaceRuntimeBackgroundTexture(Texture2D texture) { }

	// RVA: 0x268A820 Offset: 0x268A820 VA: 0x268A820
	private static Texture2D DuplicateTexture(Texture2D source) { }

	// RVA: 0x268A9E4 Offset: 0x268A9E4 VA: 0x268A9E4
	public void SetTargetFrameSize(int width, int height) { }

	[IteratorStateMachine]
	// RVA: 0x2689CBC Offset: 0x2689CBC VA: 0x2689CBC
	private IEnumerator CaptureTargetFrameRegionCoroutine() { }

	// RVA: 0x268AB5C Offset: 0x268AB5C VA: 0x268AB5C
	private Camera ResolveUICamera() { }

	// RVA: 0x268AED0 Offset: 0x268AED0 VA: 0x268AED0
	private static Rect GetScreenRect(UIWidget widget, Camera captureCamera) { }

	// RVA: 0x268B050 Offset: 0x268B050 VA: 0x268B050
	private static Rect IntersectRects(Rect a, Rect b) { }

	// RVA: 0x268B168 Offset: 0x268B168 VA: 0x268B168
	private static Rect ClampRectToScreen(Rect rect) { }

	// RVA: 0x268B25C Offset: 0x268B25C VA: 0x268B25C
	private string GetOutputFilePath() { }

	// RVA: 0x268B324 Offset: 0x268B324 VA: 0x268B324
	private void SaveCapturedPhotoToAlbum(string filePath) { }

	// RVA: 0x268B7F0 Offset: 0x268B7F0 VA: 0x268B7F0
	private static AlbumPhotoInfo FindNewAlbumPhotoInfo(List<AlbumPhotoInfo> beforeInfos, List<AlbumPhotoInfo> afterInfos) { }

	// RVA: 0x268874C Offset: 0x268874C VA: 0x268874C
	private void SetupTargetFrameInteraction() { }

	// RVA: 0x2688490 Offset: 0x2688490 VA: 0x2688490
	private void SetupBackgroundInteraction() { }

	// RVA: 0x2688BF0 Offset: 0x2688BF0 VA: 0x2688BF0
	private void CacheDefaultLayoutState() { }

	// RVA: 0x26896D0 Offset: 0x26896D0 VA: 0x26896D0
	private void ResetLayoutToDefault() { }

	// RVA: 0x268B9EC Offset: 0x268B9EC VA: 0x268B9EC
	private void RestoreInitializationBaseline() { }

	// RVA: 0x26894F0 Offset: 0x26894F0 VA: 0x26894F0
	private void InitializeLayoutForCurrentBackground(bool isVertical) { }

	// RVA: 0x268BE7C Offset: 0x268BE7C VA: 0x268BE7C
	private void FitBackgroundToBounds(bool updateDefaultLayout) { }

	// RVA: 0x268C96C Offset: 0x268C96C VA: 0x268C96C
	private void UpdateDefaultBackgroundLayoutState() { }

	// RVA: 0x268C5EC Offset: 0x268C5EC VA: 0x268C5EC
	private void FitTargetFrameWithinBackground(bool updateDefaultLayout) { }

	// RVA: 0x268CAA8 Offset: 0x268CAA8 VA: 0x268CAA8
	private void UpdateDefaultTargetFrameLayoutState() { }

	// RVA: 0x268BC4C Offset: 0x268BC4C VA: 0x268BC4C
	private void ApplyBackgroundOrientation(bool isVertical) { }

	// RVA: 0x268D57C Offset: 0x268D57C VA: 0x268D57C
	private static bool AreWidgetAxesSwapped(Transform widgetTransform, Transform relativeTo) { }

	// RVA: 0x268D05C Offset: 0x268D05C VA: 0x268D05C
	private static void CenterWidgetToRect(Transform widgetTransform, Transform relativeTo, Vector2 targetCenter) { }

	// RVA: 0x268C3C8 Offset: 0x268C3C8 VA: 0x268C3C8
	private static void AlignWidgetVerticallyToRect(Transform widgetTransform, Transform relativeTo, float targetCenterY) { }

	// RVA: 0x268CE2C Offset: 0x268CE2C VA: 0x268CE2C
	private static void SetWidgetSizeFromVisualRect(UIWidget widget, Transform relativeTo, float desiredVisualWidth, float desiredVisualHeight) { }

	// RVA: 0x2689A8C Offset: 0x2689A8C VA: 0x2689A8C
	private void UpdateCropMask() { }

	// RVA: 0x268A400 Offset: 0x268A400 VA: 0x268A400
	private void RefreshTargetFrameInteraction() { }

	// RVA: 0x268A280 Offset: 0x268A280 VA: 0x268A280
	private void RefreshBackgroundInteraction() { }

	// RVA: 0x268B96C Offset: 0x268B96C VA: 0x268B96C
	private void OnBackgroundTransformChanged() { }

	// RVA: 0x268D9D4 Offset: 0x268D9D4 VA: 0x268D9D4
	private void OnTargetFrameTransformChanged() { }

	// RVA: 0x26882A8 Offset: 0x26882A8 VA: 0x26882A8
	private void EnsureLeanTouch() { }

	// RVA: 0x268A08C Offset: 0x268A08C VA: 0x268A08C
	private void SyncCropMaskTransform() { }

	// RVA: 0x268DA34 Offset: 0x268DA34 VA: 0x268DA34
	private void OnCropMaskRender(Material mat) { }

	// RVA: 0x268DB7C Offset: 0x268DB7C VA: 0x268DB7C
	private void OnBackgroundGesture(List<LeanFinger> fingers) { }

	// RVA: 0x268E608 Offset: 0x268E608 VA: 0x268E608
	private bool TryGetGestureWorldPoint(Camera targetCamera, Transform planeTransform, List<LeanFinger> fingers, out Vector3 worldPoint) { }

	// RVA: 0x268EC68 Offset: 0x268EC68 VA: 0x268EC68
	private static Vector2 GetGestureCenter(List<LeanFinger> fingers) { }

	// RVA: 0x268D738 Offset: 0x268D738 VA: 0x268D738
	private void ClampBackgroundWithinTargetFrame() { }

	// RVA: 0x268D28C Offset: 0x268D28C VA: 0x268D28C
	private void ClampTargetFrameWithinAllowedBounds() { }

	// RVA: 0x268CC00 Offset: 0x268CC00 VA: 0x268CC00
	private Rect GetAllowedTargetFrameRect(Transform relativeTo, Rect backgroundRect) { }

	// RVA: 0x268EDD8 Offset: 0x268EDD8 VA: 0x268EDD8
	private float GetMaxBackgroundScaleToStayInsideLimitRange(float currentScale, Vector3 pinchLocalPoint) { }

	// RVA: 0x268E90C Offset: 0x268E90C VA: 0x268E90C
	private float GetMinBackgroundScaleToContainTarget(float currentScale, Vector3 pinchLocalPoint) { }

	// RVA: 0x268E7FC Offset: 0x268E7FC VA: 0x268E7FC
	private float GetConfiguredMinBackgroundScale() { }

	// RVA: 0x268E884 Offset: 0x268E884 VA: 0x268E884
	private float GetConfiguredMaxBackgroundScale() { }

	// RVA: 0x268F580 Offset: 0x268F580 VA: 0x268F580
	private float GetDefaultBackgroundScaleBase() { }

	// RVA: 0x268F148 Offset: 0x268F148 VA: 0x268F148
	private static Vector2 GetAnchorPointInRelativeSpace(Transform bgTransform, Transform relativeTo, Vector3 pinchLocalPoint) { }

	// RVA: 0x268F3AC Offset: 0x268F3AC VA: 0x268F3AC
	private static float GetAbsoluteScaleLowerBound(float currentScale, Vector2 anchorPoint, Rect backgroundRect, Rect targetRect) { }

	// RVA: 0x268F20C Offset: 0x268F20C VA: 0x268F20C
	private static float GetAbsoluteScaleUpperBound(float currentScale, Vector2 anchorPoint, Rect backgroundRect, Rect limitRect) { }

	// RVA: 0x268C248 Offset: 0x268C248 VA: 0x268C248
	private static Rect GetRectInSpace(UIWidget widget, Transform relativeTo) { }

	// RVA: 0x268DF2C Offset: 0x268DF2C VA: 0x268DF2C
	private bool IsPinchBlockedByTargetFrame(List<LeanFinger> fingers) { }

	// RVA: 0x268E030 Offset: 0x268E030 VA: 0x268E030
	private bool IsAnyFingerInsideWidget(List<LeanFinger> fingers, UIWidget widget) { }

	// RVA: 0x268F6AC Offset: 0x268F6AC VA: 0x268F6AC
	public void .ctor() { }

	// RVA: 0x268FA6C Offset: 0x268FA6C VA: 0x268FA6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x268FA74 Offset: 0x268FA74 VA: 0x268FA74
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x268FA7C Offset: 0x268FA7C VA: 0x268FA7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x268FA84 Offset: 0x268FA84 VA: 0x268FA84
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x268FA8C Offset: 0x268FA8C VA: 0x268FA8C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 18202
{

	// Fields
	public AlbumPhotoInfo albumPhotoInfo; // 0x10
	public UIPhotoWallCuttingWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x2689568 Offset: 0x2689568 VA: 0x2689568
	public void .ctor() { }

	// RVA: 0x268FA94 Offset: 0x268FA94 VA: 0x268FA94
	internal void <SetViewData>b__0(bool success, MediaMgr.IAlbumImageTexture img, string failTipStr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureTargetFrameRegionCoroutine>d__78 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18203
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPhotoWallCuttingWndController <>4__this; // 0x20
	private Rect <captureRect>5__2; // 0x28
	private bool <shouldRestoreTarget>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26A8C1C Offset: 0x26A8C1C VA: 0x26A8C1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26A8C48 Offset: 0x26A8C48 VA: 0x26A8C48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26A8C4C Offset: 0x26A8C4C VA: 0x26A8C4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26A94A8 Offset: 0x26A94A8 VA: 0x26A94A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26A94B0 Offset: 0x26A94B0 VA: 0x26A94B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26A94F0 Offset: 0x26A94F0 VA: 0x26A94F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
