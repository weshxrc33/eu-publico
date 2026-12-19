// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public abstract class UIRect : MonoBehaviour, ISerializationCallbackReceiver // TypeDefIndex: 41662
{

	// Fields
	public static bool LazyCreateWidgetCorners; // 0x0
	protected static Vector3[] sSidesInternalUsedOnly; // 0x8
	[SerializeField]
	internal UIRect.AnchorPoint leftAnchor; // 0x20
	[SerializeField]
	internal UIRect.AnchorPoint rightAnchor; // 0x28
	[SerializeField]
	internal UIRect.AnchorPoint bottomAnchor; // 0x30
	[SerializeField]
	internal UIRect.AnchorPoint topAnchor; // 0x38
	public UIRect.AnchorUpdate updateAnchors; // 0x40
	private UIRect.AnchorUpdate runtimeUpdateAnchors; // 0x44
	protected GameObject mGo; // 0x48
	protected Transform mTrans; // 0x50
	protected Camera mCam; // 0x58
	private UIRect mParent; // 0x60
	protected UIRectCOWData _cow; // 0x68
	public UIRect nextUpdateRect; // 0x70
	public UIRect prevUpdateRect; // 0x78
	public float finalAlpha; // 0x80
	protected int mUpdateFrame; // 0x84
	protected ushort mLastApplicationResumeGeneration; // 0x88
	protected bool mChanged; // 0x8A
	protected bool mParentFound; // 0x8B
	private bool mUpdateAnchors; // 0x8C
	private bool mAnchorsCached; // 0x8D
	protected bool mStarted; // 0x8E
	protected bool mEnabled; // 0x8F
	protected static Vector3[] mSides; // 0x10

	// Properties
	public UIRect.AnchorPoint LeftAnchor { get; set; }
	public UIRect.AnchorPoint RightAnchor { get; set; }
	public UIRect.AnchorPoint BottomAnchor { get; set; }
	public UIRect.AnchorPoint TopAnchor { get; set; }
	public GameObject cachedGameObject { get; }
	public Transform cachedTransform { get; }
	public Camera anchorCamera { get; }
	public bool isFullyAnchored { get; }
	public virtual bool isAnchoredHorizontally { get; }
	public virtual bool isAnchoredVertically { get; }
	public virtual bool canBeAnchored { get; }
	public UIRect parent { get; }
	public UIRoot root { get; }
	public bool isAnchored { get; }
	public abstract float alpha { get; set; }
	public abstract Vector3[] localCorners { get; }
	public abstract Vector3[] worldCorners { get; }
	protected float cameraRayDistance { get; }

	// Methods

	// RVA: 0x14DC998 Offset: 0x14DC998 VA: 0x14DC998
	public void set_LeftAnchor(UIRect.AnchorPoint value) { }

	// RVA: 0x14DC9A0 Offset: 0x14DC9A0 VA: 0x14DC9A0
	public UIRect.AnchorPoint get_LeftAnchor() { }

	// RVA: 0x14DCA60 Offset: 0x14DCA60 VA: 0x14DCA60
	public void set_RightAnchor(UIRect.AnchorPoint value) { }

	// RVA: 0x14DCA68 Offset: 0x14DCA68 VA: 0x14DCA68
	public UIRect.AnchorPoint get_RightAnchor() { }

	// RVA: 0x14DCAF8 Offset: 0x14DCAF8 VA: 0x14DCAF8
	public void set_BottomAnchor(UIRect.AnchorPoint value) { }

	// RVA: 0x14DCB00 Offset: 0x14DCB00 VA: 0x14DCB00
	public UIRect.AnchorPoint get_BottomAnchor() { }

	// RVA: 0x14DCB8C Offset: 0x14DCB8C VA: 0x14DCB8C
	public void set_TopAnchor(UIRect.AnchorPoint value) { }

	// RVA: 0x14DCB94 Offset: 0x14DCB94 VA: 0x14DCB94
	public UIRect.AnchorPoint get_TopAnchor() { }

	// RVA: 0x14DCC24 Offset: 0x14DCC24 VA: 0x14DCC24 Slot: 6
	public virtual void OnBeforeSerialize() { }

	// RVA: 0x14DCC28 Offset: 0x14DCC28 VA: 0x14DCC28 Slot: 7
	public virtual void OnAfterDeserialize() { }

	// RVA: 0x14DCDE8 Offset: 0x14DCDE8 VA: 0x14DCDE8
	protected UIRect.RotateByZ GetRelativeRotateByZ(Transform relativeTo) { }

	// RVA: 0x14DCF30 Offset: 0x14DCF30 VA: 0x14DCF30
	protected static UIRect.RotateByZ GetRelativeRotateByZ(Vector3 relativeRot) { }

	// RVA: 0x14DCFD8 Offset: 0x14DCFD8 VA: 0x14DCFD8
	protected UIRectCOWData CowForWrite() { }

	// RVA: 0x14DD154 Offset: 0x14DD154 VA: 0x14DD154
	public GameObject get_cachedGameObject() { }

	// RVA: 0x14DB5DC Offset: 0x14DB5DC VA: 0x14DB5DC
	public Transform get_cachedTransform() { }

	// RVA: 0x14DD228 Offset: 0x14DD228 VA: 0x14DD228
	public Camera get_anchorCamera() { }

	// RVA: 0x14DD5C0 Offset: 0x14DD5C0 VA: 0x14DD5C0
	public bool get_isFullyAnchored() { }

	// RVA: 0x14DD6F0 Offset: 0x14DD6F0 VA: 0x14DD6F0 Slot: 8
	public virtual bool get_isAnchoredHorizontally() { }

	// RVA: 0x14DD7DC Offset: 0x14DD7DC VA: 0x14DD7DC Slot: 9
	public virtual bool get_isAnchoredVertically() { }

	// RVA: 0x14DD8C8 Offset: 0x14DD8C8 VA: 0x14DD8C8 Slot: 10
	public virtual bool get_canBeAnchored() { }

	// RVA: 0x14DD8D0 Offset: 0x14DD8D0 VA: 0x14DD8D0
	public UIRect get_parent() { }

	// RVA: 0x14DD9AC Offset: 0x14DD9AC VA: 0x14DD9AC
	public UIRoot get_root() { }

	// RVA: 0x14DDB1C Offset: 0x14DDB1C VA: 0x14DDB1C
	public bool get_isAnchored() { }

	//  Slot: 11
	public abstract float get_alpha();

	//  Slot: 12
	public abstract void set_alpha(float value);

	//  Slot: 13
	public abstract float CalculateFinalAlpha(int frameID);

	//  Slot: 14
	public abstract Vector3[] get_localCorners();

	//  Slot: 15
	public abstract Vector3[] get_worldCorners();

	// RVA: 0x14DDC8C Offset: 0x14DDC8C VA: 0x14DDC8C
	protected float get_cameraRayDistance() { }

	// RVA: 0x14DE160 Offset: 0x14DE160 VA: 0x14DE160 Slot: 16
	public virtual void InvalidateAlpha(bool includeChildren) { }

	// RVA: 0x14DE224 Offset: 0x14DE224 VA: 0x14DE224 Slot: 17
	public virtual void Invalidate(bool includeChildren) { }

	// RVA: 0x14DE2C8 Offset: 0x14DE2C8 VA: 0x14DE2C8 Slot: 18
	public virtual Vector3[] GetSides(Transform relativeTo) { }

	// RVA: 0x14DE728 Offset: 0x14DE728 VA: 0x14DE728 Slot: 19
	public virtual void GetSides(Vector3[] dst, Transform relativeTo) { }

	// RVA: 0x14DE958 Offset: 0x14DE958 VA: 0x14DE958
	protected Vector3[] GetSidesInternal(Transform relativeTo) { }

	// RVA: 0x14DEA54 Offset: 0x14DEA54 VA: 0x14DEA54
	protected Vector3 GetLocalPos(UIRect.AnchorPoint ac, Transform trans) { }

	// RVA: 0x14DEC98 Offset: 0x14DEC98 VA: 0x14DEC98 Slot: 20
	protected virtual void OnEnable() { }

	// RVA: 0x14DED80 Offset: 0x14DED80 VA: 0x14DED80 Slot: 21
	protected virtual void OnInit() { }

	// RVA: 0x14DEF88 Offset: 0x14DEF88 VA: 0x14DEF88 Slot: 22
	protected virtual void OnDisable() { }

	// RVA: 0x14DEE54 Offset: 0x14DEE54 VA: 0x14DEE54
	private void AddChild(UIRect r) { }

	// RVA: 0x14DF0F0 Offset: 0x14DF0F0 VA: 0x14DF0F0
	private void RemoveChild(UIRect r) { }

	// RVA: 0x14DF1D4 Offset: 0x14DF1D4 VA: 0x14DF1D4
	public int GetChildrenCount() { }

	// RVA: 0x14DF200 Offset: 0x14DF200 VA: 0x14DF200 Slot: 23
	protected virtual void Awake() { }

	// RVA: 0x14DF2B4 Offset: 0x14DF2B4 VA: 0x14DF2B4
	protected void Start() { }

	// RVA: 0x14DF354 Offset: 0x14DF354 VA: 0x14DF354
	protected void OnDestroy() { }

	// RVA: 0x14DF3BC Offset: 0x14DF3BC VA: 0x14DF3BC
	public void DoUpdate() { }

	// RVA: 0x14DF94C Offset: 0x14DF94C VA: 0x14DF94C Slot: 24
	public virtual bool NeedUpdate() { }

	// RVA: 0x14DF97C Offset: 0x14DF97C VA: 0x14DF97C
	protected void CheckAndAddForUpdate() { }

	// RVA: 0x14DED4C Offset: 0x14DED4C VA: 0x14DED4C
	protected void AddForUpdate() { }

	// RVA: 0x14DF1A0 Offset: 0x14DF1A0 VA: 0x14DF1A0
	public void RemoveFromUpdate() { }

	// RVA: 0x14DF9E0 Offset: 0x14DF9E0 VA: 0x14DF9E0
	protected void AddToIntrusiveUpdateLink() { }

	// RVA: 0x14DF388 Offset: 0x14DF388 VA: 0x14DF388
	public void RemoveFromIntrusiveUpdateLink() { }

	// RVA: 0x14DF444 Offset: 0x14DF444 VA: 0x14DF444
	protected void UpdateAnchorsInternal(int frame) { }

	// RVA: 0x14DFF3C Offset: 0x14DFF3C VA: 0x14DFF3C
	public void UpdateAnchors() { }

	//  Slot: 25
	protected abstract void OnAnchor();

	// RVA: 0x14DFF8C Offset: 0x14DFF8C VA: 0x14DFF8C
	public void SetAnchor(Transform t) { }

	// RVA: 0x14E01B8 Offset: 0x14E01B8 VA: 0x14E01B8
	public void SetAnchor(GameObject go) { }

	// RVA: 0x14E0458 Offset: 0x14E0458 VA: 0x14E0458
	public void SetAnchor(GameObject go, int left, int bottom, int right, int top) { }

	// RVA: 0x14E0764 Offset: 0x14E0764 VA: 0x14E0764
	public void SetAnchor(GameObject go, float left, float bottom, float right, float top) { }

	// RVA: 0x14E0A6C Offset: 0x14E0A6C VA: 0x14E0A6C
	public void SetAnchor(GameObject go, float left, int leftOffset, float bottom, int bottomOffset, float right, int rightOffset, float top, int topOffset) { }

	// RVA: 0x14E0DA0 Offset: 0x14E0DA0 VA: 0x14E0DA0
	public void SetAnchor(float left, int leftOffset, float bottom, int bottomOffset, float right, int rightOffset, float top, int topOffset) { }

	// RVA: 0x14E108C Offset: 0x14E108C VA: 0x14E108C
	public void SetScreenRect(int left, int top, int width, int height) { }

	// RVA: 0x14DD258 Offset: 0x14DD258 VA: 0x14DD258
	public void ResetAnchors() { }

	// RVA: 0x14E120C Offset: 0x14E120C VA: 0x14E120C
	public void ResetAndUpdateAnchors() { }

	//  Slot: 26
	public abstract void SetRect(float x, float y, float width, float height);

	// RVA: 0x14E10B0 Offset: 0x14E10B0 VA: 0x14E10B0
	private void FindCameraFor(UIRect.AnchorPoint ap) { }

	// RVA: 0x14E1264 Offset: 0x14E1264 VA: 0x14E1264 Slot: 27
	public virtual void ParentHasChanged() { }

	//  Slot: 28
	protected abstract void OnStart();

	// RVA: 0x14E14A8 Offset: 0x14E14A8 VA: 0x14E14A8 Slot: 29
	protected virtual void OnUpdate() { }

	// RVA: 0x14E14AC Offset: 0x14E14AC VA: 0x14E14AC
	protected void .ctor() { }

	// RVA: 0x14E1544 Offset: 0x14E1544 VA: 0x14E1544
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class AnchorPoint // TypeDefIndex: 41659
{

	// Fields
	public Transform target; // 0x10
	public float relative; // 0x18
	public int absolute; // 0x1C
	public UIRect rect; // 0x20
	public Camera targetCam; // 0x28

	// Methods

	// RVA: 0x14E15E8 Offset: 0x14E15E8 VA: 0x14E15E8
	public void .ctor() { }

	// RVA: 0x14DCA2C Offset: 0x14DCA2C VA: 0x14DCA2C
	public void .ctor(float relative) { }

	// RVA: 0x14E15F0 Offset: 0x14E15F0 VA: 0x14E15F0
	public void Set(float relative, float absolute) { }

	// RVA: 0x14E1684 Offset: 0x14E1684 VA: 0x14E1684
	public void Set(Transform target, float relative, float absolute) { }

	// RVA: 0x14E172C Offset: 0x14E172C VA: 0x14E172C
	public void SetToNearest(float abs0, float abs1, float abs2) { }

	// RVA: 0x14E1748 Offset: 0x14E1748 VA: 0x14E1748
	public void SetToNearest(float rel0, float rel1, float rel2, float abs0, float abs1, float abs2) { }

	// RVA: 0x14E189C Offset: 0x14E189C VA: 0x14E189C
	public void SetHorizontal(Transform parent, float localPos) { }

	// RVA: 0x14E1AC0 Offset: 0x14E1AC0 VA: 0x14E1AC0
	public void SetVertical(Transform parent, float localPos) { }

	// RVA: 0x14E1CE0 Offset: 0x14E1CE0 VA: 0x14E1CE0
	public Vector3[] GetSides(Transform relativeTo) { }

	// RVA: 0x14E1E98 Offset: 0x14E1E98 VA: 0x14E1E98
	public Vector3[] GetSides(Vector3[] dst, Transform relativeTo) { }

	// RVA: 0x14E2080 Offset: 0x14E2080 VA: 0x14E2080
	internal Vector3[] GetSidesInternal(Transform relativeTo) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum RotateByZ // TypeDefIndex: 41660
{

	// Fields
	public int value__; // 0x0
	public const UIRect.RotateByZ DEGREE_0 = 0;
	public const UIRect.RotateByZ DEGREE_90 = 1;
	public const UIRect.RotateByZ DEGREE_180 = 2;
	public const UIRect.RotateByZ DEGREE_270 = 3;
	public const UIRect.RotateByZ INVALID = 4;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum AnchorUpdate // TypeDefIndex: 41661
{

	// Fields
	public int value__; // 0x0
	public const UIRect.AnchorUpdate OnEnable = 0;
	public const UIRect.AnchorUpdate OnUpdate = 1;
	public const UIRect.AnchorUpdate OnStart = 2;
}
