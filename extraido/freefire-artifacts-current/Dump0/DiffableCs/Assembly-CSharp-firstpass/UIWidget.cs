// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Widget")]
public class UIWidget : UIRect // TypeDefIndex: 41507
{

	// Fields
	public static bool EnableOptTransformPoint; // 0x0
	public static bool OptMemForUIGeometry; // 0x1
	public static bool OptMemForUIGeometrySameCols; // 0x2
	public const bool EnableNGUIResumeRefreshByGameEntry = true;
	private static readonly int s_MatPropIDMainTex; // 0x4
	private Matrix4x4 mLocalToPanel; // 0x90
	[HideInInspector]
	[SerializeField]
	protected Color mColor; // 0xD0
	private Vector3 mOldV0; // 0xE0
	private Vector3 mOldV1; // 0xEC
	public UIPanel panel; // 0xF8
	public UIGeometry geometry; // 0x100
	public UIDrawCall drawCall; // 0x108
	protected Vector3[] mCorners; // 0x110
	private Vector3[] mLazyWorldCorners; // 0x118
	[HideInInspector]
	[SerializeField]
	protected UIWidget.Pivot mPivot; // 0x120
	[HideInInspector]
	[SerializeField]
	protected int mWidth; // 0x124
	[HideInInspector]
	[SerializeField]
	protected int mHeight; // 0x128
	[HideInInspector]
	[SerializeField]
	protected int mDepth; // 0x12C
	private int mAlphaFrameID; // 0x130
	private float mLastAlpha; // 0x134
	private float mAnimationAlphaCache; // 0x138
	public UIWidget.AspectRatioSource keepAspectRatio; // 0x13C
	public float aspectRatio; // 0x140
	private float mCacheAlpha; // 0x144
	private int mLastLazyWorldCornersFrame; // 0x148
	private int mMatrixFrame; // 0x14C
	public bool fillGeometry; // 0x150
	protected bool mPlayMode; // 0x151
	private bool mIsVisibleByAlpha; // 0x152
	private bool mIsVisibleByPanel; // 0x153
	private bool mIsVisibleByScale; // 0x154
	private bool mIsInFront; // 0x155
	private bool mMoved; // 0x156
	private bool mSkipPanelUpdate; // 0x157
	public bool skipAABBTest; // 0x158
	public bool autoResizeBoxCollider; // 0x159
	public bool hideIfOffScreen; // 0x15A
	public bool needOptimizeVisible; // 0x15B
	protected bool GeometryHasChanged; // 0x15C
	protected byte CurrentUpdateFrameNumber; // 0x15D
	public bool ignoreBounds; // 0x15E
	public bool ignoreBoundsInculdeSelf; // 0x15F
	public bool mInPanelWidgetList; // 0x160
	public bool needPostUpdateWidget; // 0x161
	public bool needPostCreatePanel; // 0x162
	public bool needPostInvokeOnChange; // 0x163
	public bool needPostApplyTransform; // 0x164
	public bool needPostProcessText; // 0x165
	public bool needForceApplyTransform; // 0x166
	[SerializeField]
	protected bool mEnableSupportAnchorRotation; // 0x167
	public static bool NeedOptimizeAlpha; // 0x8
	public static bool OptimzeVisible; // 0x9
	private static Vector3[] sWorldCornersShared; // 0x10
	public static byte MaxUpdateFrameCount; // 0x18
	private static Vector3[] sV3Array; // 0x20
	private static List<Vector3[]> sV3ArrayPool; // 0x28

	// Properties
	protected Vector4 mDrawRegion { get; set; }
	public UIWidget.OnDimensionsChanged onChange { get; set; }
	public UIWidget.OnPostFillCallback onPostFill { get; set; }
	public UIDrawCall.OnRenderCallback mOnRender { get; set; }
	public UIDrawCall.OnRenderCallback onRender { get; set; }
	public UIWidget.HitCheck hitCheck { get; set; }
	public bool skipPanelUpdate { get; }
	public Vector4 drawRegion { get; set; }
	public Vector2 pivotOffset { get; }
	public int width { get; set; }
	public int height { get; set; }
	public Color color { get; set; }
	public override float alpha { get; set; }
	public bool isVisible { get; }
	public virtual bool hasVertices { get; }
	public UIWidget.Pivot rawPivot { get; set; }
	public UIWidget.Pivot pivot { get; set; }
	public int depth { get; set; }
	public int raycastDepth { get; }
	public override Vector3[] localCorners { get; }
	public virtual Vector2 localSize { get; }
	public Vector3 localCenter { get; }
	public override Vector3[] worldCorners { get; }
	public Vector3[] lazyWorldCorners { get; }
	public Vector3 worldCenter { get; }
	public virtual Vector4 drawingDimensions { get; }
	public virtual Material material { get; set; }
	public virtual Texture mainTexture { get; set; }
	public virtual Shader shader { get; set; }
	[Obsolete("There is no relative scale anymore. Widgets now have width and height instead")]
	public Vector2 relativeSize { get; }
	public bool hasBoxCollider { get; }
	public virtual int minWidth { get; }
	public virtual int minHeight { get; }
	public virtual Vector4 border { get; set; }

	// Methods

	// RVA: 0x13BAFC8 Offset: 0x13BAFC8 VA: 0x13BAFC8
	public void UpdateGeometryStage1Thread(int frame) { }

	// RVA: 0x13BB758 Offset: 0x13BB758 VA: 0x13BB758
	public bool UpdateGeometryStage2MainThread(int frame) { }

	// RVA: 0x13BB4F4 Offset: 0x13BB4F4 VA: 0x13BB4F4
	public void ForceApplyTransform() { }

	// RVA: 0x13CB1EC Offset: 0x13CB1EC VA: 0x13CB1EC
	protected Vector4 get_mDrawRegion() { }

	// RVA: 0x13CB20C Offset: 0x13CB20C VA: 0x13CB20C
	protected void set_mDrawRegion(Vector4 value) { }

	// RVA: 0x13BB73C Offset: 0x13BB73C VA: 0x13BB73C
	public UIWidget.OnDimensionsChanged get_onChange() { }

	// RVA: 0x13CB254 Offset: 0x13CB254 VA: 0x13CB254
	public void set_onChange(UIWidget.OnDimensionsChanged value) { }

	// RVA: 0x13CB288 Offset: 0x13CB288 VA: 0x13CB288
	public UIWidget.OnPostFillCallback get_onPostFill() { }

	// RVA: 0x13CB2A4 Offset: 0x13CB2A4 VA: 0x13CB2A4
	public void set_onPostFill(UIWidget.OnPostFillCallback value) { }

	// RVA: 0x13C75D0 Offset: 0x13C75D0 VA: 0x13C75D0
	public UIDrawCall.OnRenderCallback get_mOnRender() { }

	// RVA: 0x13CB2D8 Offset: 0x13CB2D8 VA: 0x13CB2D8
	public void set_mOnRender(UIDrawCall.OnRenderCallback value) { }

	// RVA: 0x13CB30C Offset: 0x13CB30C VA: 0x13CB30C
	public UIDrawCall.OnRenderCallback get_onRender() { }

	// RVA: 0x13CB328 Offset: 0x13CB328 VA: 0x13CB328
	public void set_onRender(UIDrawCall.OnRenderCallback value) { }

	// RVA: 0x13CB51C Offset: 0x13CB51C VA: 0x13CB51C
	public UIWidget.HitCheck get_hitCheck() { }

	// RVA: 0x13CB538 Offset: 0x13CB538 VA: 0x13CB538
	public void set_hitCheck(UIWidget.HitCheck value) { }

	// RVA: 0x13CB56C Offset: 0x13CB56C VA: 0x13CB56C
	public bool get_skipPanelUpdate() { }

	// RVA: 0x13CB574 Offset: 0x13CB574 VA: 0x13CB574
	public void SetSkipPanelUpdate(bool skipUpdate) { }

	// RVA: 0x13CB660 Offset: 0x13CB660 VA: 0x13CB660
	protected void EnsureCorners() { }

	// RVA: 0x13C8F30 Offset: 0x13C8F30 VA: 0x13C8F30
	public void EnsureGeomtry() { }

	// RVA: 0x13CB6D0 Offset: 0x13CB6D0 VA: 0x13CB6D0
	public Vector4 get_drawRegion() { }

	// RVA: 0x13CB6F0 Offset: 0x13CB6F0 VA: 0x13CB6F0
	public void set_drawRegion(Vector4 value) { }

	// RVA: 0x13CB948 Offset: 0x13CB948 VA: 0x13CB948
	public Vector2 get_pivotOffset() { }

	// RVA: 0x13CB954 Offset: 0x13CB954 VA: 0x13CB954
	public int get_width() { }

	// RVA: 0x13CB95C Offset: 0x13CB95C VA: 0x13CB95C
	public void set_width(int value) { }

	// RVA: 0x13CBEC4 Offset: 0x13CBEC4 VA: 0x13CBEC4
	public int get_height() { }

	// RVA: 0x13CBECC Offset: 0x13CBECC VA: 0x13CBECC
	public void set_height(int value) { }

	// RVA: 0x13BA5B4 Offset: 0x13BA5B4 VA: 0x13BA5B4
	public void UpdateVisibilityByScale() { }

	// RVA: 0x13CC204 Offset: 0x13CC204 VA: 0x13CC204
	public Color get_color() { }

	// RVA: 0x13CC210 Offset: 0x13CC210 VA: 0x13CC210
	public void set_color(Color value) { }

	// RVA: 0x13CC404 Offset: 0x13CC404 VA: 0x13CC404 Slot: 11
	public override float get_alpha() { }

	// RVA: 0x13CC40C Offset: 0x13CC40C VA: 0x13CC40C Slot: 12
	public override void set_alpha(float value) { }

	// RVA: 0x13CC56C Offset: 0x13CC56C VA: 0x13CC56C Slot: 30
	protected virtual void OnDidApplyAnimationProperties() { }

	// RVA: 0x13BAEA8 Offset: 0x13BAEA8 VA: 0x13BAEA8
	public bool get_isVisible() { }

	// RVA: 0x13CC6EC Offset: 0x13CC6EC VA: 0x13CC6EC Slot: 31
	public virtual bool get_hasVertices() { }

	// RVA: 0x13CC700 Offset: 0x13CC700 VA: 0x13CC700
	public UIWidget.Pivot get_rawPivot() { }

	// RVA: 0x13CC708 Offset: 0x13CC708 VA: 0x13CC708
	public void set_rawPivot(UIWidget.Pivot value) { }

	// RVA: 0x13CC7FC Offset: 0x13CC7FC VA: 0x13CC7FC
	public UIWidget.Pivot get_pivot() { }

	// RVA: 0x13CC804 Offset: 0x13CC804 VA: 0x13CC804
	public void set_pivot(UIWidget.Pivot value) { }

	// RVA: 0x13CCEE4 Offset: 0x13CCEE4 VA: 0x13CCEE4 Slot: 32
	public int get_depth() { }

	// RVA: 0x13CCEEC Offset: 0x13CCEEC VA: 0x13CCEEC
	public void set_depth(int value) { }

	// RVA: 0x13CD058 Offset: 0x13CD058 VA: 0x13CD058
	public int get_raycastDepth() { }

	// RVA: 0x13CD174 Offset: 0x13CD174 VA: 0x13CD174 Slot: 14
	public override Vector3[] get_localCorners() { }

	// RVA: 0x13CD204 Offset: 0x13CD204 VA: 0x13CD204 Slot: 33
	public virtual void GetLocalCorners(Vector3[] dst) { }

	// RVA: 0x13CD29C Offset: 0x13CD29C VA: 0x13CD29C
	public Vector3[] PoolGetLocalCorners() { }

	// RVA: 0x13CD398 Offset: 0x13CD398 VA: 0x13CD398 Slot: 34
	public virtual Vector2 get_localSize() { }

	// RVA: 0x13CD448 Offset: 0x13CD448 VA: 0x13CD448
	public Vector3 get_localCenter() { }

	// RVA: 0x13CD530 Offset: 0x13CD530 VA: 0x13CD530 Slot: 15
	public override Vector3[] get_worldCorners() { }

	// RVA: 0x13CD5C0 Offset: 0x13CD5C0 VA: 0x13CD5C0 Slot: 35
	public virtual void GetWorldCorners(Vector3[] dst) { }

	// RVA: 0x13BA14C Offset: 0x13BA14C VA: 0x13BA14C
	internal Vector3[] GetWorldCornersInSharedArray() { }

	// RVA: 0x13CD8A4 Offset: 0x13CD8A4 VA: 0x13CD8A4
	public Vector3[] PoolGetWorldCorners() { }

	// RVA: 0x13C7C04 Offset: 0x13C7C04 VA: 0x13C7C04
	public Vector3[] get_lazyWorldCorners() { }

	// RVA: 0x13C02D4 Offset: 0x13C02D4 VA: 0x13C02D4
	public Vector3 get_worldCenter() { }

	// RVA: 0x13CD9A0 Offset: 0x13CD9A0 VA: 0x13CD9A0 Slot: 36
	public virtual Vector4 get_drawingDimensions() { }

	// RVA: 0x13CDAEC Offset: 0x13CDAEC VA: 0x13CDAEC Slot: 37
	public virtual Material get_material() { }

	// RVA: 0x13CDAF4 Offset: 0x13CDAF4 VA: 0x13CDAF4 Slot: 38
	public virtual void set_material(Material value) { }

	// RVA: 0x13CDB8C Offset: 0x13CDB8C VA: 0x13CDB8C Slot: 39
	public virtual Texture get_mainTexture() { }

	// RVA: 0x13CDC84 Offset: 0x13CDC84 VA: 0x13CDC84 Slot: 40
	public virtual void set_mainTexture(Texture value) { }

	// RVA: 0x13CDD1C Offset: 0x13CDD1C VA: 0x13CDD1C Slot: 41
	public virtual Shader get_shader() { }

	// RVA: 0x13CDDE4 Offset: 0x13CDDE4 VA: 0x13CDDE4 Slot: 42
	public virtual void set_shader(Shader value) { }

	// RVA: 0x13CDE7C Offset: 0x13CDE7C VA: 0x13CDE7C
	public Vector2 get_relativeSize() { }

	// RVA: 0x13CDEC8 Offset: 0x13CDEC8 VA: 0x13CDEC8
	public bool get_hasBoxCollider() { }

	// RVA: 0x13CBB44 Offset: 0x13CBB44 VA: 0x13CBB44
	public void SetDimensions(int w, int h) { }

	// RVA: 0x13CE028 Offset: 0x13CE028 VA: 0x13CE028 Slot: 18
	public override Vector3[] GetSides(Transform relativeTo) { }

	// RVA: 0x13CE0C8 Offset: 0x13CE0C8 VA: 0x13CE0C8 Slot: 19
	public override void GetSides(Vector3[] dst, Transform relativeTo) { }

	// RVA: 0x13CE570 Offset: 0x13CE570 VA: 0x13CE570 Slot: 13
	public override float CalculateFinalAlpha(int frameID) { }

	// RVA: 0x13CE5B0 Offset: 0x13CE5B0 VA: 0x13CE5B0
	protected void UpdateFinalAlpha(int frameID) { }

	// RVA: 0x13CE6EC Offset: 0x13CE6EC VA: 0x13CE6EC Slot: 17
	public override void Invalidate(bool includeChildren) { }

	// RVA: 0x13CE8C0 Offset: 0x13CE8C0 VA: 0x13CE8C0 Slot: 16
	public override void InvalidateAlpha(bool includeChildren) { }

	// RVA: 0x13BAACC Offset: 0x13BAACC VA: 0x13BAACC
	public float CalculateCumulativeAlpha(int frameID) { }

	// RVA: 0x13CE8D0 Offset: 0x13CE8D0 VA: 0x13CE8D0 Slot: 26
	public override void SetRect(float x, float y, float width, float height) { }

	// RVA: 0x13CB870 Offset: 0x13CB870 VA: 0x13CB870
	public void ResizeCollider() { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x13CED34 Offset: 0x13CED34 VA: 0x13CED34
	public static int FullCompareFunc(UIWidget left, UIWidget right) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x13C8D58 Offset: 0x13C8D58 VA: 0x13C8D58
	public static int PanelCompareFunc(UIWidget left, UIWidget right) { }

	// RVA: 0x13CEE1C Offset: 0x13CEE1C VA: 0x13CEE1C
	public Bounds CalculateBounds() { }

	// RVA: 0x13CEE24 Offset: 0x13CEE24 VA: 0x13CEE24
	public Bounds CalculateBounds(Transform relativeParent) { }

	// RVA: 0x13CC0BC Offset: 0x13CC0BC VA: 0x13CC0BC
	public void SetDirty() { }

	// RVA: 0x13CF2C8 Offset: 0x13CF2C8 VA: 0x13CF2C8
	public void RemoveFromPanel() { }

	// RVA: 0x13CF3A8 Offset: 0x13CF3A8 VA: 0x13CF3A8 Slot: 43
	public virtual void MarkAsChanged() { }

	// RVA: 0x13BB550 Offset: 0x13BB550 VA: 0x13BB550
	public UIPanel CreatePanel() { }

	// RVA: 0x13CF50C Offset: 0x13CF50C VA: 0x13CF50C
	public void CheckLayer() { }

	// RVA: 0x13CF638 Offset: 0x13CF638 VA: 0x13CF638 Slot: 27
	public override void ParentHasChanged() { }

	// RVA: 0x13CF790 Offset: 0x13CF790 VA: 0x13CF790 Slot: 23
	protected override void Awake() { }

	// RVA: 0x13CF8A4 Offset: 0x13CF8A4 VA: 0x13CF8A4 Slot: 21
	protected override void OnInit() { }

	// RVA: 0x13CF9A0 Offset: 0x13CF9A0 VA: 0x13CF9A0 Slot: 44
	protected virtual void UpgradeFrom265() { }

	// RVA: 0x13CFCB0 Offset: 0x13CFCB0 VA: 0x13CFCB0 Slot: 28
	protected override void OnStart() { }

	// RVA: 0x13CFCB4 Offset: 0x13CFCB4 VA: 0x13CFCB4 Slot: 25
	protected override void OnAnchor() { }

	// RVA: 0x13D198C Offset: 0x13D198C VA: 0x13D198C Slot: 29
	protected override void OnUpdate() { }

	// RVA: 0x13D1A38 Offset: 0x13D1A38 VA: 0x13D1A38 Slot: 24
	public override bool NeedUpdate() { }

	// RVA: 0x13BA77C Offset: 0x13BA77C VA: 0x13BA77C
	public bool CanUpdate(bool moved) { }

	// RVA: 0x13BA62C Offset: 0x13BA62C VA: 0x13BA62C
	public bool CanUpdate(bool moved, Nullable<bool> cachedTransformHasChanged) { }

	// RVA: 0x13D1AD4 Offset: 0x13D1AD4 VA: 0x13D1AD4 Slot: 45
	public virtual void HandleApplicationResume() { }

	// RVA: 0x13BC300 Offset: 0x13BC300 VA: 0x13BC300
	public void HandleApplicationResumeIfNeeded(ushort generation) { }

	// RVA: 0x13D1B08 Offset: 0x13D1B08 VA: 0x13D1B08 Slot: 22
	protected override void OnDisable() { }

	// RVA: 0x13D1BB4 Offset: 0x13D1BB4 VA: 0x13D1BB4
	private void OnDestroy() { }

	// RVA: 0x13BA57C Offset: 0x13BA57C VA: 0x13BA57C
	public bool UpdateVisibility(bool visibleByAlpha, bool visibleByPanel) { }

	// RVA: 0x13BA784 Offset: 0x13BA784 VA: 0x13BA784
	public bool UpdateTransform(int frame) { }

	// RVA: 0x13D1BB8 Offset: 0x13D1BB8 VA: 0x13D1BB8 Slot: 20
	protected override void OnEnable() { }

	// RVA: 0x13C4B08 Offset: 0x13C4B08 VA: 0x13C4B08
	public void CheckAlphaUpdate() { }

	// RVA: 0x13D1BF4 Offset: 0x13D1BF4 VA: 0x13D1BF4
	public void SetUIActive(bool isActive) { }

	// RVA: 0x13C7C98 Offset: 0x13C7C98 VA: 0x13C7C98
	public bool UpdateGeometry(int frame) { }

	// RVA: 0x13C75B0 Offset: 0x13C75B0 VA: 0x13C75B0
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color> c, BetterList<Vector3> n, BetterList<Vector4> t, BetterList<Vector4> u2, BetterList<Vector4> u3) { }

	// RVA: 0x13C76B4 Offset: 0x13C76B4 VA: 0x13C76B4
	public bool CanWriteToNativeMesh() { }

	// RVA: 0x13D1CE8 Offset: 0x13D1CE8 VA: 0x13D1CE8
	public bool CanWriteToNativeMesh(UIDrawCall targetDrawCall) { }

	// RVA: 0x13D1DD4 Offset: 0x13D1DD4 VA: 0x13D1DD4
	public void WriteToNativeBuffersFast(ref UIDrawCall.NativeMeshWriter writer, int destOffset) { }

	// RVA: 0x13D1DF0 Offset: 0x13D1DF0 VA: 0x13D1DF0
	public void WriteToNativeBuffers(ref UIDrawCall.NativeMeshWriter writer, int destOffset, bool hasUV2, bool hasUV3, bool generateNormals) { }

	// RVA: 0x13D1E0C Offset: 0x13D1E0C VA: 0x13D1E0C Slot: 46
	public virtual void MakePixelPerfect() { }

	// RVA: 0x13D2094 Offset: 0x13D2094 VA: 0x13D2094 Slot: 47
	public virtual int get_minWidth() { }

	// RVA: 0x13D209C Offset: 0x13D209C VA: 0x13D209C Slot: 48
	public virtual int get_minHeight() { }

	// RVA: 0x13D20A4 Offset: 0x13D20A4 VA: 0x13D20A4 Slot: 49
	public virtual Vector4 get_border() { }

	// RVA: 0x13D20F4 Offset: 0x13D20F4 VA: 0x13D20F4 Slot: 50
	public virtual void set_border(Vector4 value) { }

	// RVA: 0x13D20F8 Offset: 0x13D20F8 VA: 0x13D20F8 Slot: 51
	public virtual void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x13CCB94 Offset: 0x13CCB94 VA: 0x13CCB94
	public static Vector3[] PoolGetV3Array() { }

	// RVA: 0x13CCD34 Offset: 0x13CCD34 VA: 0x13CCD34
	public static void PoolReturnV3Array(Vector3[] val) { }

	// RVA: 0x13D20FC Offset: 0x13D20FC VA: 0x13D20FC
	protected void UnpackSameColsInNeed() { }

	// RVA: 0x13D22CC Offset: 0x13D22CC VA: 0x13D22CC
	public void .ctor() { }

	// RVA: 0x13D239C Offset: 0x13D239C VA: 0x13D239C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Pivot // TypeDefIndex: 41502
{

	// Fields
	public int value__; // 0x0
	public const UIWidget.Pivot TopLeft = 0;
	public const UIWidget.Pivot Top = 1;
	public const UIWidget.Pivot TopRight = 2;
	public const UIWidget.Pivot Left = 3;
	public const UIWidget.Pivot Center = 4;
	public const UIWidget.Pivot Right = 5;
	public const UIWidget.Pivot BottomLeft = 6;
	public const UIWidget.Pivot Bottom = 7;
	public const UIWidget.Pivot BottomRight = 8;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnDimensionsChanged : MulticastDelegate // TypeDefIndex: 41503
{

	// Methods

	// RVA: 0x13D2534 Offset: 0x13D2534 VA: 0x13D2534
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13D25D4 Offset: 0x13D25D4 VA: 0x13D25D4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x13D25E8 Offset: 0x13D25E8 VA: 0x13D25E8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x13D2640 Offset: 0x13D2640 VA: 0x13D2640 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnPostFillCallback : MulticastDelegate // TypeDefIndex: 41504
{

	// Methods

	// RVA: 0x13D29C0 Offset: 0x13D29C0 VA: 0x13D29C0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13D2AD4 Offset: 0x13D2AD4 VA: 0x13D2AD4 Slot: 13
	public virtual void Invoke(UIWidget widget, int bufferOffset, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols);

	// RVA: 0x13D2AE8 Offset: 0x13D2AE8 VA: 0x13D2AE8 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIWidget widget, int bufferOffset, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, AsyncCallback callback, object object);

	// RVA: 0x13D2BCC Offset: 0x13D2BCC VA: 0x13D2BCC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class HitCheck : MulticastDelegate // TypeDefIndex: 41505
{

	// Methods

	// RVA: 0x13D2C88 Offset: 0x13D2C88 VA: 0x13D2C88
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x13D2D2C Offset: 0x13D2D2C VA: 0x13D2D2C Slot: 13
	public virtual bool Invoke(Vector3 worldPos);

	// RVA: 0x13D2D40 Offset: 0x13D2D40 VA: 0x13D2D40 Slot: 14
	public virtual IAsyncResult BeginInvoke(Vector3 worldPos, AsyncCallback callback, object object);

	// RVA: 0x13D2E00 Offset: 0x13D2E00 VA: 0x13D2E00 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum AspectRatioSource // TypeDefIndex: 41506
{

	// Fields
	public int value__; // 0x0
	public const UIWidget.AspectRatioSource Free = 0;
	public const UIWidget.AspectRatioSource BasedOnWidth = 1;
	public const UIWidget.AspectRatioSource BasedOnHeight = 2;
}
