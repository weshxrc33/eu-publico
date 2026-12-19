// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEditableImageController : UIBaseController // TypeDefIndex: 18197
{

	// Fields
	private UIEditableImageView m_View; // 0xB0
	private bool isSelect; // 0xB8
	private UIEditableImageDropItem moveDropItem; // 0xC0
	private UIEditableImageDropItem rotatingDropItem; // 0xC8
	private UIEditableImageDropItem scalingDropItem; // 0xD0
	private GameObject editContainer; // 0xD8
	private GameObject rotatingBtnContainer; // 0xE0
	private GameObject scalingBtnContainer; // 0xE8
	private GameObject deleteBtnContainer; // 0xF0
	private GameObject copyBtnContainer; // 0xF8
	private GameObject editBtnContainer; // 0x100
	private GameObject borderIcon; // 0x108
	private Transform targetTransform; // 0x110
	private UITexture targetTexture; // 0x118
	private TweenAlpha twinkleAnim; // 0x120
	private UIButton selectBtn; // 0x128
	private UIButton copyBtn; // 0x130
	private UIButton deleteBtn; // 0x138
	private UIButton editBtn; // 0x140
	private UISprite line01; // 0x148
	private UISprite line02; // 0x150
	private UISprite line03; // 0x158
	private UISprite line04; // 0x160
	private Texture curTexture; // 0x168
	private Texture curDisplayTexture; // 0x170
	private bool curIsVertical; // 0x178
	private Nullable<Bounds> curDragBounds; // 0x17C
	private AlbumPhotoInfo curPhotoInfo; // 0x198
	private const float BorderMargin = 8;
	private Vector3 m_EditBtnContainerInitialLocalPos; // 0x1A0
	private float m_EditBtnContainerPrefabHalfW; // 0x1AC
	private bool m_HasCachedEditBtnContainerInitial; // 0x1B0
	public int CurHashCode; // 0x1B4
	private bool canDrag; // 0x1B8

	// Properties
	public Transform TargetTransformRef { get; }
	public bool IsVertical { get; }

	// Methods

	// RVA: 0x26809CC Offset: 0x26809CC VA: 0x26809CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2680A80 Offset: 0x2680A80 VA: 0x2680A80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26811B8 Offset: 0x26811B8 VA: 0x26811B8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x268121C Offset: 0x268121C VA: 0x268121C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x268142C Offset: 0x268142C VA: 0x268142C
	public void PlayTwinkleAnim() { }

	// RVA: 0x2681508 Offset: 0x2681508 VA: 0x2681508
	public void SetSelectState(bool select, bool isManualSelect = false) { }

	// RVA: 0x268175C Offset: 0x268175C VA: 0x268175C
	public void SetViewData(UIWidget widgetBound, Texture texture, bool isVertical = false) { }

	// RVA: 0x268217C Offset: 0x268217C VA: 0x268217C
	public void SetAlbumPhotoInfo(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x26821EC Offset: 0x26821EC VA: 0x26821EC
	public AlbumPhotoInfo GetAlbumPhotoInfo() { }

	// RVA: 0x2681808 Offset: 0x2681808 VA: 0x2681808
	private void InitDropItems(UIWidget widgetBound) { }

	// RVA: 0x2681BBC Offset: 0x2681BBC VA: 0x2681BBC
	private void SetTextureData(Texture texture, bool isVertical) { }

	// RVA: 0x2681288 Offset: 0x2681288 VA: 0x2681288
	private void DestroyCurrentTexture() { }

	// RVA: 0x2682360 Offset: 0x2682360 VA: 0x2682360
	private static Texture2D RotateTexture90(Texture2D source) { }

	// RVA: 0x2683274 Offset: 0x2683274 VA: 0x2683274
	public Transform get_TargetTransformRef() { }

	// RVA: 0x26832D4 Offset: 0x26832D4 VA: 0x26832D4
	public void DisableResetWhenDrop() { }

	// RVA: 0x268346C Offset: 0x268346C VA: 0x268346C
	public void SetAllDropItemDragBounds(Bounds bounds) { }

	// RVA: 0x26836BC Offset: 0x26836BC VA: 0x26836BC
	public bool get_IsVertical() { }

	// RVA: 0x268371C Offset: 0x268371C VA: 0x268371C
	public void SetDepth(int depth) { }

	// RVA: 0x2683840 Offset: 0x2683840 VA: 0x2683840
	public int GetDepth() { }

	// RVA: 0x2683910 Offset: 0x2683910 VA: 0x2683910
	public void SetImageTransform(Vector3 position, Quaternion rotation, Vector3 localScale) { }

	// RVA: 0x2682778 Offset: 0x2682778 VA: 0x2682778
	private void SyncDropItemTransform() { }

	// RVA: 0x2682AA8 Offset: 0x2682AA8 VA: 0x2682AA8
	private void OnScaleDragMove() { }

	// RVA: 0x2683ACC Offset: 0x2683ACC VA: 0x2683ACC
	private void OnDragMove() { }

	// RVA: 0x2683B28 Offset: 0x2683B28 VA: 0x2683B28
	private void OnCopyBtnClick() { }

	// RVA: 0x2683E64 Offset: 0x2683E64 VA: 0x2683E64
	private void OnDeleteBtnClick() { }

	// RVA: 0x2683F44 Offset: 0x2683F44 VA: 0x2683F44
	private void OnEditBtnClick() { }

	// RVA: 0x268435C Offset: 0x268435C VA: 0x268435C
	private void OnCapturedPhotoSavedToAlbum(AlbumPhotoInfo albumPhotoInfo) { }

	// RVA: 0x26844EC Offset: 0x26844EC VA: 0x26844EC
	private static Texture2D DuplicateTexture(Texture2D source) { }

	// RVA: 0x26846B0 Offset: 0x26846B0 VA: 0x26846B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2684748 Offset: 0x2684748 VA: 0x2684748
	private void <OnUIInit>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x268475C Offset: 0x268475C VA: 0x268475C
	private void <InitDropItems>b__43_0() { }

	// RVA: 0x2684768 Offset: 0x2684768 VA: 0x2684768
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2684770 Offset: 0x2684770 VA: 0x2684770
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2684778 Offset: 0x2684778 VA: 0x2684778
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 18196
{

	// Fields
	public AlbumPhotoInfo albumPhotoInfo; // 0x10
	public UIEditableImageController <>4__this; // 0x18

	// Methods

	// RVA: 0x26844E4 Offset: 0x26844E4 VA: 0x26844E4
	public void .ctor() { }

	// RVA: 0x2684780 Offset: 0x2684780 VA: 0x2684780
	internal void <OnCapturedPhotoSavedToAlbum>b__0(bool success, MediaMgr.IAlbumImageTexture img, string failTipStr) { }
}
