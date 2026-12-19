// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI Panel")]
[ExecuteInEditMode]
public class UIPanel : UIRect // TypeDefIndex: 41498
{

	// Fields
	public static bool EnableUIPanelThread; // 0x0
	public static bool InUIPanelThread; // 0x1
	private static UIPanel.UIPanelThreadState m_UIPanelThreadState; // 0x8
	private static List<UIPanel> m_LastUIPanelList; // 0x10
	public static List<UIPanel> list; // 0x18
	public static bool removeRigidbody; // 0x20
	public static bool ImmediateRemoveUIRigidbody; // 0x21
	private static ushort s_ApplicationResumeGeneration; // 0x22
	private int m_SortedWidgetsCnt; // 0x90
	public static bool OptUIPanel; // 0x24
	public static bool ClearInvalidAABBMesh; // 0x25
	public static bool BetterListPoolClearBuffer; // 0x26
	public static bool BetterListUsePool; // 0x27
	public static bool UIGroupSwitchUsePos; // 0x28
	public static bool IsRenderUIToMainCam; // 0x29
	public static bool IsLateUpdateToPreCull; // 0x2A
	public static int GlobalIntervalFrame; // 0x2C
	public static bool EnablePanelUpdateSelfInterval; // 0x30
	public static bool FontChangeForceUpdate; // 0x31
	public static bool SuspendEnabled; // 0x32
	public static bool DisableUpdateSuspendUI; // 0x33
	public static bool OptCheckWidgetAlpha; // 0x34
	public static bool OptCheckWidgetAlphaDirtyFlag; // 0x35
	public static bool EnableSkipUpdateDrawCalls; // 0x36
	public static bool ForceSkip; // 0x37
	public UIPanel.OnGeometryUpdated onGeometryUpdated; // 0x98
	public bool showInPanelTool; // 0xA0
	public bool generateNormals; // 0xA1
	public bool widgetsAreStatic; // 0xA2
	public bool cullWhileDragging; // 0xA3
	[SerializeField]
	private bool alwaysOnScreen; // 0xA4
	public bool anchorOffset; // 0xA5
	public bool softBorderPadding; // 0xA6
	[SerializeField]
	private UIPanel.RenderQueue renderQueue; // 0xA8
	[SerializeField]
	private int startingRenderQueue; // 0xAC
	public BetterList<UIWidget> widgets; // 0xB0
	public List<UIPanel> childPanels; // 0xB8
	public List<ICustomRenderQueueWidget> customRenderQueueWidgets; // 0xC0
	public int effectQueueOffset; // 0xC8
	private List<UISuspendable> suspendables; // 0xD0
	public List<UIDrawCall> drawCalls; // 0xD8
	public Matrix4x4 worldToLocal; // 0xE0
	public Vector4 drawCallClipRange; // 0x120
	public bool enableWidgetsPreAABBTest; // 0x130
	public bool enableWidgetsPreAABBTestLazyWorldCorners; // 0x131
	public UIPanel.OnClippingMoved onClipMove; // 0x138
	[HideInInspector]
	[SerializeField]
	private Texture2D mClipTexture; // 0x140
	[HideInInspector]
	[SerializeField]
	private float mAlpha; // 0x148
	private float mCacheAlpha; // 0x14C
	[HideInInspector]
	[SerializeField]
	private UIDrawCall.Clipping mClipping; // 0x150
	[HideInInspector]
	[SerializeField]
	private Vector4 mClipRange; // 0x154
	[HideInInspector]
	[SerializeField]
	private Vector2 mClipSoftness; // 0x164
	[SerializeField]
	[HideInInspector]
	private int mDepth; // 0x16C
	[SerializeField]
	[HideInInspector]
	private int mSortingOrder; // 0x170
	[HideInInspector]
	[SerializeField]
	private string mSortingLayerName; // 0x178
	private bool mRebuild; // 0x180
	private bool mResized; // 0x181
	private bool mSuspend; // 0x182
	[SerializeField]
	private Vector2 mClipOffset; // 0x184
	public int clipChangeFrame; // 0x18C
	private int mMatrixFrame; // 0x190
	private int mAlphaFrameID; // 0x194
	private int mLayer; // 0x198
	private static float[] mTemp; // 0x38
	private Vector2 mMin; // 0x19C
	private Vector2 mMax; // 0x1A4
	private bool mHalfPixelOffset; // 0x1AC
	private bool mSortWidgets; // 0x1AD
	private bool mUpdateScroll; // 0x1AE
	public bool isUGCMode; // 0x1AF
	public int SelfIntervalFrame; // 0x1B0
	private UIPanel mParentPanel; // 0x1B8
	private static Vector3[] mCorners; // 0x40
	private int m_WidgetAlphaDirty; // 0x1C0
	private static int mUpdateFrame; // 0x48
	[CompilerGenerated]
	private static int <UpdateFrameEnd>k__BackingField; // 0x4C
	public static bool RefreshAllNGUIPanelFlag; // 0x50
	public static bool RefreshNGUIPanelLateUpateFlag; // 0x51
	private bool mCanUpdateByLossyScale; // 0x1C4
	private bool mCanUpdateWidgetByLossyScale; // 0x1C5
	private Vector3 mLastLossyScale; // 0x1C8
	private bool mHasMoved; // 0x1D4
	private bool mDrawCallsDirty; // 0x1D5
	protected bool m_IsUpdatingSelf; // 0x1D6
	private List<UIPanel.NativeDrawCallRange> mNativeDrawCallRanges; // 0x1D8
	private UIDrawCall.OnRenderCallback mOnRender; // 0x1E0
	private bool mForced; // 0x1E8

	// Properties
	public static ushort ApplicationResumeGeneration { get; }
	public static bool DelaySortWidget { get; }
	public bool AlwaysOnScreen { get; set; }
	public UIPanel.RenderQueue RenderQueueMode { get; set; }
	public int StartingRenderQueue { get; set; }
	public string sortingLayerName { get; set; }
	public bool IsSuspended { get; }
	public int Layer { get; }
	public int nextUnusedDepth { get; }
	public override bool canBeAnchored { get; }
	public override float alpha { get; set; }
	public int depth { get; set; }
	public int sortingOrder { get; set; }
	public float width { get; }
	public float height { get; }
	public bool halfPixelOffset { get; }
	public bool usedForUI { get; }
	public Vector3 drawCallOffset { get; }
	public UIDrawCall.Clipping clipping { get; set; }
	public UIPanel parentPanel { get; }
	public int clipCount { get; }
	public bool hasClipping { get; }
	public bool hasCumulativeClipping { get; }
	[Obsolete("Use 'hasClipping' or 'hasCumulativeClipping' instead")]
	public bool clipsChildren { get; }
	public Vector2 clipOffset { get; set; }
	public Texture2D clipTexture { get; set; }
	[Obsolete("Use 'finalClipRegion' or 'baseClipRegion' instead")]
	public Vector4 clipRange { get; set; }
	public Vector4 baseClipRegion { get; set; }
	public Vector4 finalClipRegion { get; }
	public Vector2 clipSoftness { get; set; }
	public override Vector3[] localCorners { get; }
	public override Vector3[] worldCorners { get; }
	public static int UpdateFrameEnd { get; set; }
	private Vector3 LastLossyScale { get; set; }
	public bool IsUpdatingSelf { get; }

	// Methods

	// RVA: 0x13B7E00 Offset: 0x13B7E00 VA: 0x13B7E00
	public static void TriggerUIPanelThread() { }

	// RVA: 0x13B8250 Offset: 0x13B8250 VA: 0x13B8250
	public static void WaitUIPanelThread() { }

	// RVA: 0x13B8364 Offset: 0x13B8364 VA: 0x13B8364
	private static bool PrepareUIPanelThreadUpdate() { }

	// RVA: 0x13B844C Offset: 0x13B844C VA: 0x13B844C
	public static void StartUIPanelThread() { }

	// RVA: 0x13B892C Offset: 0x13B892C VA: 0x13B892C
	private static void RunUIPanelThread(UIPanel.UIPanelThreadState state) { }

	// RVA: 0x13B7F24 Offset: 0x13B7F24 VA: 0x13B7F24
	public static void StopUIPanelThread() { }

	// RVA: 0x13B8064 Offset: 0x13B8064 VA: 0x13B8064
	public static void PreExecuteUIPanelThread() { }

	// RVA: 0x13B8D3C Offset: 0x13B8D3C VA: 0x13B8D3C
	public static void ExecuteUIPanelThread() { }

	// RVA: 0x13B99C4 Offset: 0x13B99C4 VA: 0x13B99C4
	private void UpdateWidgetsStage1Thread() { }

	// RVA: 0x13BB284 Offset: 0x13BB284 VA: 0x13BB284
	private void UpdateWidgetsStage2MainThread() { }

	// RVA: 0x13BBE70 Offset: 0x13BBE70 VA: 0x13BBE70
	public static ushort get_ApplicationResumeGeneration() { }

	// RVA: 0x13BBEEC Offset: 0x13BBEEC VA: 0x13BBEEC
	public static void HandleApplicationResumeForAllWidgets() { }

	// RVA: 0x13BC1FC Offset: 0x13BC1FC VA: 0x13BC1FC
	public static void HandleApplicationResumeForWidgetIfNeeded(UIWidget widget) { }

	// RVA: 0x13BC044 Offset: 0x13BC044 VA: 0x13BC044
	private void HandleApplicationResumeForCurrentGeneration() { }

	// RVA: 0x13BC34C Offset: 0x13BC34C VA: 0x13BC34C
	public static bool get_DelaySortWidget() { }

	// RVA: 0x13BC3C8 Offset: 0x13BC3C8 VA: 0x13BC3C8
	public bool get_AlwaysOnScreen() { }

	// RVA: 0x13BC3D0 Offset: 0x13BC3D0 VA: 0x13BC3D0
	public void set_AlwaysOnScreen(bool value) { }

	// RVA: 0x13BC3EC Offset: 0x13BC3EC VA: 0x13BC3EC
	public UIPanel.RenderQueue get_RenderQueueMode() { }

	// RVA: 0x13BC3F4 Offset: 0x13BC3F4 VA: 0x13BC3F4
	public void set_RenderQueueMode(UIPanel.RenderQueue value) { }

	// RVA: 0x13BC410 Offset: 0x13BC410 VA: 0x13BC410
	public int get_StartingRenderQueue() { }

	// RVA: 0x13BC418 Offset: 0x13BC418 VA: 0x13BC418
	public void set_StartingRenderQueue(int value) { }

	// RVA: 0x13BC434 Offset: 0x13BC434 VA: 0x13BC434
	public string get_sortingLayerName() { }

	// RVA: 0x13BC43C Offset: 0x13BC43C VA: 0x13BC43C
	public void set_sortingLayerName(string value) { }

	// RVA: 0x13BCE88 Offset: 0x13BCE88 VA: 0x13BCE88
	internal void RemoveNullWidgetAt(int index) { }

	// RVA: 0x13BCFA4 Offset: 0x13BCFA4 VA: 0x13BCFA4
	public bool get_IsSuspended() { }

	// RVA: 0x13BCFAC Offset: 0x13BCFAC VA: 0x13BCFAC
	public int get_Layer() { }

	// RVA: 0x13BCFB4 Offset: 0x13BCFB4 VA: 0x13BCFB4
	public int get_nextUnusedDepth() { }

	// RVA: 0x13BD120 Offset: 0x13BD120 VA: 0x13BD120
	private UIPanel GetParentPanel(Transform g) { }

	// RVA: 0x13BD264 Offset: 0x13BD264 VA: 0x13BD264 Slot: 10
	public override bool get_canBeAnchored() { }

	// RVA: 0x13BD274 Offset: 0x13BD274 VA: 0x13BD274 Slot: 11
	public override float get_alpha() { }

	// RVA: 0x13BD27C Offset: 0x13BD27C VA: 0x13BD27C Slot: 12
	public override void set_alpha(float value) { }

	// RVA: 0x13BD3C0 Offset: 0x13BD3C0 VA: 0x13BD3C0
	public int get_depth() { }

	// RVA: 0x13BD3C8 Offset: 0x13BD3C8 VA: 0x13BD3C8
	public void set_depth(int value) { }

	// RVA: 0x13BD4CC Offset: 0x13BD4CC VA: 0x13BD4CC
	public int get_sortingOrder() { }

	// RVA: 0x13BD4D4 Offset: 0x13BD4D4 VA: 0x13BD4D4
	public void set_sortingOrder(int value) { }

	// RVA: 0x13BD4F4 Offset: 0x13BD4F4 VA: 0x13BD4F4
	public static int CompareFunc(UIPanel a, UIPanel b) { }

	// RVA: 0x13BD668 Offset: 0x13BD668 VA: 0x13BD668
	public float get_width() { }

	// RVA: 0x13BD77C Offset: 0x13BD77C VA: 0x13BD77C
	public float get_height() { }

	// RVA: 0x13BD80C Offset: 0x13BD80C VA: 0x13BD80C
	public bool get_halfPixelOffset() { }

	// RVA: 0x13BD814 Offset: 0x13BD814 VA: 0x13BD814
	public bool get_usedForUI() { }

	// RVA: 0x13BD8E0 Offset: 0x13BD8E0 VA: 0x13BD8E0
	public Vector3 get_drawCallOffset() { }

	// RVA: 0x13BDE54 Offset: 0x13BDE54 VA: 0x13BDE54
	public UIDrawCall.Clipping get_clipping() { }

	// RVA: 0x13BDE5C Offset: 0x13BDE5C VA: 0x13BDE5C
	public void set_clipping(UIDrawCall.Clipping value) { }

	// RVA: 0x13BDE88 Offset: 0x13BDE88 VA: 0x13BDE88
	public UIPanel get_parentPanel() { }

	// RVA: 0x13BDE90 Offset: 0x13BDE90 VA: 0x13BDE90
	public int get_clipCount() { }

	// RVA: 0x13BDF34 Offset: 0x13BDF34 VA: 0x13BDF34
	public bool get_hasClipping() { }

	// RVA: 0x13BA0A4 Offset: 0x13BA0A4 VA: 0x13BA0A4
	public bool get_hasCumulativeClipping() { }

	// RVA: 0x13BDF48 Offset: 0x13BDF48 VA: 0x13BDF48
	public bool get_clipsChildren() { }

	// RVA: 0x13BDFF0 Offset: 0x13BDFF0 VA: 0x13BDFF0
	public Vector2 get_clipOffset() { }

	// RVA: 0x13BDFFC Offset: 0x13BDFFC VA: 0x13BDFFC
	public void set_clipOffset(Vector2 value) { }

	// RVA: 0x13BE07C Offset: 0x13BE07C VA: 0x13BE07C
	private void InvalidateClipping() { }

	// RVA: 0x13BE224 Offset: 0x13BE224 VA: 0x13BE224
	public Texture2D get_clipTexture() { }

	// RVA: 0x13BE22C Offset: 0x13BE22C VA: 0x13BE22C
	public void set_clipTexture(Texture2D value) { }

	// RVA: 0x13BE2F0 Offset: 0x13BE2F0 VA: 0x13BE2F0
	public Vector4 get_clipRange() { }

	// RVA: 0x13BE304 Offset: 0x13BE304 VA: 0x13BE304
	public void set_clipRange(Vector4 value) { }

	// RVA: 0x13BE49C Offset: 0x13BE49C VA: 0x13BE49C
	public Vector4 get_baseClipRegion() { }

	// RVA: 0x13BE308 Offset: 0x13BE308 VA: 0x13BE308
	public void set_baseClipRegion(Vector4 value) { }

	// RVA: 0x13BE4B0 Offset: 0x13BE4B0 VA: 0x13BE4B0
	public Vector4 get_finalClipRegion() { }

	// RVA: 0x13BE574 Offset: 0x13BE574 VA: 0x13BE574
	public Vector2 get_clipSoftness() { }

	// RVA: 0x13BE580 Offset: 0x13BE580 VA: 0x13BE580
	public void set_clipSoftness(Vector2 value) { }

	// RVA: 0x13BE5CC Offset: 0x13BE5CC VA: 0x13BE5CC Slot: 14
	public override Vector3[] get_localCorners() { }

	// RVA: 0x13BE7D0 Offset: 0x13BE7D0 VA: 0x13BE7D0 Slot: 15
	public override Vector3[] get_worldCorners() { }

	// RVA: 0x13BEDD0 Offset: 0x13BEDD0 VA: 0x13BEDD0 Slot: 18
	public override Vector3[] GetSides(Transform relativeTo) { }

	// RVA: 0x13BEF64 Offset: 0x13BEF64 VA: 0x13BEF64
	private void GetSidesClipped(Vector3[] dst, Transform relativeTo) { }

	// RVA: 0x13BF1E8 Offset: 0x13BF1E8 VA: 0x13BF1E8
	private void GetSidesCamera(Vector3[] sides, Transform relativeTo) { }

	// RVA: 0x13BF3F4 Offset: 0x13BF3F4 VA: 0x13BF3F4 Slot: 19
	public override void GetSides(Vector3[] dst, Transform relativeTo) { }

	// RVA: 0x13BF550 Offset: 0x13BF550 VA: 0x13BF550 Slot: 17
	public override void Invalidate(bool includeChildren) { }

	// RVA: 0x13BF560 Offset: 0x13BF560 VA: 0x13BF560 Slot: 13
	public override float CalculateFinalAlpha(int frameID) { }

	// RVA: 0x13B9728 Offset: 0x13B9728 VA: 0x13B9728
	public void CheckAlphaUpdate() { }

	// RVA: 0x13BF6A8 Offset: 0x13BF6A8 VA: 0x13BF6A8 Slot: 16
	public override void InvalidateAlpha(bool includeChildren) { }

	// RVA: 0x13BF868 Offset: 0x13BF868 VA: 0x13BF868
	public void MarkWidgetAlphaDirty() { }

	// RVA: 0x13BF910 Offset: 0x13BF910 VA: 0x13BF910 Slot: 26
	public override void SetRect(float x, float y, float width, float height) { }

	// RVA: 0x13BA254 Offset: 0x13BA254 VA: 0x13BA254
	public bool IsVisible(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { }

	// RVA: 0x13BFD08 Offset: 0x13BFD08 VA: 0x13BFD08
	public bool IsVisibleFully(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { }

	// RVA: 0x13C0084 Offset: 0x13C0084 VA: 0x13C0084
	public bool IsVisible(Vector3 worldPos) { }

	// RVA: 0x13BABC4 Offset: 0x13BABC4 VA: 0x13BABC4
	public bool IsVisible(UIWidget w) { }

	// RVA: 0x13C0158 Offset: 0x13C0158 VA: 0x13C0158
	public bool IsVisibleFully(UIWidget w) { }

	// RVA: 0x13BAD40 Offset: 0x13BAD40 VA: 0x13BAD40
	private bool IsVisibleCheckCenterFirst(UIWidget w) { }

	// RVA: 0x13C0314 Offset: 0x13C0314 VA: 0x13C0314
	public bool Affects(UIWidget w) { }

	[ContextMenu("Force Refresh")]
	// RVA: 0x13C04F8 Offset: 0x13C04F8 VA: 0x13C04F8
	public void RebuildAllDrawCalls() { }

	// RVA: 0x13C0504 Offset: 0x13C0504 VA: 0x13C0504
	public void SetDirty() { }

	// RVA: 0x13C05C8 Offset: 0x13C05C8 VA: 0x13C05C8 Slot: 23
	protected override void Awake() { }

	// RVA: 0x13C06F4 Offset: 0x13C06F4 VA: 0x13C06F4
	private void FindParent() { }

	// RVA: 0x13C0A78 Offset: 0x13C0A78 VA: 0x13C0A78 Slot: 27
	public override void ParentHasChanged() { }

	// RVA: 0x13C0BF0 Offset: 0x13C0BF0 VA: 0x13C0BF0 Slot: 28
	protected override void OnStart() { }

	// RVA: 0x13C0C28 Offset: 0x13C0C28 VA: 0x13C0C28 Slot: 20
	protected override void OnEnable() { }

	// RVA: 0x13C12C8 Offset: 0x13C12C8 VA: 0x13C12C8
	private bool NoValidDrawcalls() { }

	// RVA: 0x13C1704 Offset: 0x13C1704 VA: 0x13C1704
	public bool Suspend() { }

	// RVA: 0x13C17D8 Offset: 0x13C17D8 VA: 0x13C17D8
	private bool SuspendRecursively() { }

	// RVA: 0x13C0C98 Offset: 0x13C0C98 VA: 0x13C0C98
	public bool Resume() { }

	// RVA: 0x13C1F18 Offset: 0x13C1F18 VA: 0x13C1F18 Slot: 21
	protected override void OnInit() { }

	// RVA: 0x13C240C Offset: 0x13C240C VA: 0x13C240C Slot: 22
	protected override void OnDisable() { }

	// RVA: 0x13B962C Offset: 0x13B962C VA: 0x13B962C
	private void UpdateTransformMatrix() { }

	// RVA: 0x13C26DC Offset: 0x13C26DC VA: 0x13C26DC Slot: 25
	protected override void OnAnchor() { }

	[CompilerGenerated]
	// RVA: 0x13C2E54 Offset: 0x13C2E54 VA: 0x13C2E54
	public static int get_UpdateFrameEnd() { }

	[CompilerGenerated]
	// RVA: 0x13C2ED0 Offset: 0x13C2ED0 VA: 0x13C2ED0
	private static void set_UpdateFrameEnd(int value) { }

	// RVA: 0x13C2F5C Offset: 0x13C2F5C VA: 0x13C2F5C
	public static void SetUpdateFrame(int updateFrame) { }

	// RVA: 0x13C2FE8 Offset: 0x13C2FE8 VA: 0x13C2FE8
	private Vector3 get_LastLossyScale() { }

	// RVA: 0x13B9500 Offset: 0x13B9500 VA: 0x13B9500
	private void set_LastLossyScale(Vector3 value) { }

	// RVA: 0x13C2FF8 Offset: 0x13C2FF8 VA: 0x13C2FF8
	private void LateUpdate() { }

	// RVA: 0x13C3EB4 Offset: 0x13C3EB4 VA: 0x13C3EB4
	public static bool IsForceSkip() { }

	// RVA: 0x13C3F30 Offset: 0x13C3F30 VA: 0x13C3F30
	public bool SkipLayer(int cullingMask) { }

	// RVA: 0x13C3F44 Offset: 0x13C3F44 VA: 0x13C3F44
	private static void PanelUpdateSelf(UIPanel p, bool enableNGUIActiveByScale) { }

	// RVA: 0x13C4528 Offset: 0x13C4528 VA: 0x13C4528
	private static void PanelUpdateDrawCalls(UIPanel p, ref int rq) { }

	// RVA: 0x13B93AC Offset: 0x13B93AC VA: 0x13B93AC
	private bool IsSkipUpdate(bool forceupdate, bool bG) { }

	// RVA: 0x13C4634 Offset: 0x13C4634 VA: 0x13C4634
	public static void RefreshNGUIPanel_OnPreCull(int cullingMask) { }

	// RVA: 0x13C3298 Offset: 0x13C3298 VA: 0x13C3298
	public static void RefreshNGUIPanel_LateUpdate(int cullingMask) { }

	// RVA: 0x13C38B8 Offset: 0x13C38B8 VA: 0x13C38B8
	public static void RefreshAllNGUIPanel() { }

	// RVA: 0x13B977C Offset: 0x13B977C VA: 0x13B977C
	private void CheckWidgetAlpha() { }

	// RVA: 0x13C4BE0 Offset: 0x13C4BE0 VA: 0x13C4BE0
	public bool get_IsUpdatingSelf() { }

	// RVA: 0x13C4074 Offset: 0x13C4074 VA: 0x13C4074
	private void UpdateSelf() { }

	// RVA: 0x13C59B8 Offset: 0x13C59B8 VA: 0x13C59B8
	public void SortWidgets() { }

	// RVA: 0x13C55D0 Offset: 0x13C55D0 VA: 0x13C55D0
	private void FillAllDrawCalls() { }

	// RVA: 0x13C6850 Offset: 0x13C6850 VA: 0x13C6850
	private void FillAllDrawCallsLegacy() { }

	// RVA: 0x13C75EC Offset: 0x13C75EC VA: 0x13C75EC
	private List<UIPanel.NativeDrawCallRange> GetNativeDrawCallRanges() { }

	// RVA: 0x13C5B0C Offset: 0x13C5B0C VA: 0x13C5B0C
	private void FillAllDrawCallsNative() { }

	// RVA: 0x13C7438 Offset: 0x13C7438 VA: 0x13C7438
	private int FindDrawCall(int start, int end, Material mat, Texture tex, Shader shader) { }

	// RVA: 0x13C582C Offset: 0x13C582C VA: 0x13C582C
	public bool FillDrawCall(UIDrawCall dc) { }

	// RVA: 0x13C77D8 Offset: 0x13C77D8 VA: 0x13C77D8
	private bool FillDrawCallLegacy(UIDrawCall dc) { }

	// RVA: 0x13C7714 Offset: 0x13C7714 VA: 0x13C7714
	private bool FillDrawCallNative(UIDrawCall dc) { }

	// RVA: 0x13BC494 Offset: 0x13BC494 VA: 0x13BC494
	private void UpdateDrawCalls() { }

	// RVA: 0x13C4BE8 Offset: 0x13C4BE8 VA: 0x13C4BE8
	private void UpdateLayers() { }

	// RVA: 0x13C4DFC Offset: 0x13C4DFC VA: 0x13C4DFC
	private void UpdateWidgets() { }

	// RVA: 0x13BB990 Offset: 0x13BB990 VA: 0x13BB990
	public UIDrawCall FindDrawCall(UIWidget w) { }

	// RVA: 0x13C0884 Offset: 0x13C0884 VA: 0x13C0884
	public void AddPanel(UIPanel p) { }

	// RVA: 0x13C8008 Offset: 0x13C8008 VA: 0x13C8008
	public void RemovePanel(UIPanel p) { }

	// RVA: 0x13C0B38 Offset: 0x13C0B38 VA: 0x13C0B38
	public void RemoveFromParent() { }

	// RVA: 0x13C811C Offset: 0x13C811C VA: 0x13C811C
	private void CustomWidgetBeenAdded(ICustomRenderQueueWidget cw) { }

	// RVA: 0x13C828C Offset: 0x13C828C VA: 0x13C828C
	private void CustomWidgetBeenRemoved(ICustomRenderQueueWidget cw) { }

	// RVA: 0x13C83AC Offset: 0x13C83AC VA: 0x13C83AC
	public void AddSuspendable(UISuspendable susp) { }

	// RVA: 0x13C85D4 Offset: 0x13C85D4 VA: 0x13C85D4
	public void RemoveSuspendable(UISuspendable susp) { }

	// RVA: 0x13C8728 Offset: 0x13C8728 VA: 0x13C8728
	public void AddWidget(UIWidget w) { }

	// RVA: 0x13C56BC Offset: 0x13C56BC VA: 0x13C56BC
	private void EnsureWidgetsSorted() { }

	// RVA: 0x13C8FAC Offset: 0x13C8FAC VA: 0x13C8FAC
	private void StableSortWidgets(int start, int end, bool inverseOrder) { }

	// RVA: 0x13C9260 Offset: 0x13C9260 VA: 0x13C9260
	private int SearchInsertWidgetPos(UIWidget right, int low, int high) { }

	// RVA: 0x13C935C Offset: 0x13C935C VA: 0x13C935C
	private void MoveFrontWidget(UIWidget right, int insertPos, int i) { }

	// RVA: 0x13C9484 Offset: 0x13C9484 VA: 0x13C9484
	public void RemoveWidget(UIWidget w) { }

	// RVA: 0x13C9720 Offset: 0x13C9720 VA: 0x13C9720
	public void Refresh() { }

	// RVA: 0x13C9838 Offset: 0x13C9838 VA: 0x13C9838 Slot: 30
	public virtual Vector3 CalculateConstrainOffset(Vector2 min, Vector2 max, bool snapToTopOfGrid = false, UIWidget.Pivot contentPivot = 0) { }

	// RVA: 0x13C9A44 Offset: 0x13C9A44 VA: 0x13C9A44
	public bool ConstrainTargetToBounds(Transform target, ref Bounds targetBounds, bool immediate) { }

	// RVA: 0x13C9D20 Offset: 0x13C9D20 VA: 0x13C9D20
	public bool ConstrainTargetToBounds(Transform target, bool immediate) { }

	// RVA: 0x13C9D90 Offset: 0x13C9D90 VA: 0x13C9D90
	public static UIPanel Find(Transform trans) { }

	// RVA: 0x13C9F80 Offset: 0x13C9F80 VA: 0x13C9F80
	public static UIPanel Find(Transform trans, bool createIfMissing) { }

	// RVA: 0x13C9DF8 Offset: 0x13C9DF8 VA: 0x13C9DF8
	public static UIPanel Find(Transform trans, bool createIfMissing, int layer) { }

	// RVA: 0x13BDC64 Offset: 0x13BDC64 VA: 0x13BDC64
	public Vector2 GetWindowSize() { }

	// RVA: 0x13BD6F0 Offset: 0x13BD6F0 VA: 0x13BD6F0
	public Vector2 GetViewSize() { }

	// RVA: 0x13C9FEC Offset: 0x13C9FEC VA: 0x13C9FEC
	public static void ClearBetterListPool() { }

	// RVA: 0x13CA254 Offset: 0x13CA254 VA: 0x13CA254
	public void .ctor() { }

	// RVA: 0x13CA5D8 Offset: 0x13CA5D8 VA: 0x13CA5D8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private sealed class UIPanelThreadState // TypeDefIndex: 41492
{

	// Fields
	public readonly AutoResetEvent TriggerSignal; // 0x10
	public readonly AutoResetEvent CompleteSignal; // 0x18
	public readonly CancellationTokenSource Cancellation; // 0x20
	public Thread Thread; // 0x28
	public bool WaitFlag; // 0x30
	public int DispatchedFrame; // 0x34
	public int CompletedFrame; // 0x38
	public Exception Error; // 0x40

	// Methods

	// RVA: 0x13B8840 Offset: 0x13B8840 VA: 0x13B8840
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum RenderQueue // TypeDefIndex: 41493
{

	// Fields
	public int value__; // 0x0
	public const UIPanel.RenderQueue Automatic = 0;
	public const UIPanel.RenderQueue StartAt = 1;
	public const UIPanel.RenderQueue Explicit = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnGeometryUpdated : MulticastDelegate // TypeDefIndex: 41494
{

	// Methods

	// RVA: 0x13CA788 Offset: 0x13CA788 VA: 0x13CA788
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13CA828 Offset: 0x13CA828 VA: 0x13CA828 Slot: 13
	public virtual void Invoke();

	// RVA: 0x13CA83C Offset: 0x13CA83C VA: 0x13CA83C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x13CA894 Offset: 0x13CA894 VA: 0x13CA894 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnClippingMoved : MulticastDelegate // TypeDefIndex: 41495
{

	// Methods

	// RVA: 0x13CAB18 Offset: 0x13CAB18 VA: 0x13CAB18
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13CAC3C Offset: 0x13CAC3C VA: 0x13CAC3C Slot: 13
	public virtual void Invoke(UIPanel panel);

	// RVA: 0x13CAC50 Offset: 0x13CAC50 VA: 0x13CAC50 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIPanel panel, AsyncCallback callback, object object);

	// RVA: 0x13CACA0 Offset: 0x13CACA0 VA: 0x13CACA0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private struct NativeDrawCallRange // TypeDefIndex: 41496
{

	// Fields
	public UIDrawCall drawCall; // 0x0
	public int start; // 0x8
	public int end; // 0xC
	public int widgetCount; // 0x10
	public int vertexCount; // 0x14
	public UIDrawCall.OnRenderCallback onRender; // 0x18
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 41497
{

	// Fields
	public UIPanel.UIPanelThreadState state; // 0x10

	// Methods

	// RVA: 0x13B8838 Offset: 0x13B8838 VA: 0x13B8838
	public void .ctor() { }

	// RVA: 0x13CACE8 Offset: 0x13CACE8 VA: 0x13CACE8
	internal void <StartUIPanelThread>b__0() { }
}
