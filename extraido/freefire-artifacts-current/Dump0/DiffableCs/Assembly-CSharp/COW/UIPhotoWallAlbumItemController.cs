// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPhotoWallAlbumItemController : UIEasyListItemController // TypeDefIndex: 18201
{

	// Fields
	private UIPhotoWallAlbumItemView m_View; // 0xC8
	private UIModelTakePhoto m_Model; // 0xD0
	private AlbumPhotoInfo m_AlbumPhotoInfo; // 0xD8
	private int m_TexInitialWidth; // 0xE0
	private int m_TexInitialHeight; // 0xE4
	private bool m_IsDragging; // 0xE8
	private bool m_IgnoreAlbumDragThisGesture; // 0xE9

	// Properties
	public AlbumPhotoInfo AlbumPhotoInfo { get; }
	public UIPhotoWallWndController PhotoWallParent { get; }

	// Methods

	// RVA: 0x2685688 Offset: 0x2685688 VA: 0x2685688
	public AlbumPhotoInfo get_AlbumPhotoInfo() { }

	// RVA: 0x26856E8 Offset: 0x26856E8 VA: 0x26856E8
	public UIPhotoWallWndController get_PhotoWallParent() { }

	// RVA: 0x26857B0 Offset: 0x26857B0 VA: 0x26857B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2685864 Offset: 0x2685864 VA: 0x2685864 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2685CE4 Offset: 0x2685CE4 VA: 0x2685CE4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2686534 Offset: 0x2686534 VA: 0x2686534
	private void OnItemDragStart(GameObject go) { }

	// RVA: 0x2686864 Offset: 0x2686864 VA: 0x2686864
	private void OnItemDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x2686AC4 Offset: 0x2686AC4 VA: 0x2686AC4
	private void OnItemDragEnd(GameObject go) { }

	// RVA: 0x2686D2C Offset: 0x2686D2C VA: 0x2686D2C
	private void OnItemClick(GameObject go) { }

	// RVA: 0x2686F6C Offset: 0x2686F6C VA: 0x2686F6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2686FD0 Offset: 0x2686FD0 VA: 0x2686FD0
	public void .ctor() { }

	// RVA: 0x2686FD8 Offset: 0x2686FD8 VA: 0x2686FD8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2686FE0 Offset: 0x2686FE0 VA: 0x2686FE0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
