// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFriendCallbackItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 20480
{

	// Fields
	private UIFriendCallbackItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private UIDragScrollView m_DragComponent; // 0xD8
	private BoxCollider m_ItemCollider; // 0xE0
	private bool m_NeedShowOnline; // 0xE8

	// Properties
	public UIDragScrollView DragComponent { get; }
	public Vector2 ItemViewSize { get; }

	// Methods

	// RVA: 0x30BABC4 Offset: 0x30BABC4 VA: 0x30BABC4
	public UIDragScrollView get_DragComponent() { }

	// RVA: 0x30BACDC Offset: 0x30BACDC VA: 0x30BACDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x30BAD88 Offset: 0x30BAD88 VA: 0x30BAD88
	public Vector2 get_ItemViewSize() { }

	// RVA: 0x30BAF54 Offset: 0x30BAF54 VA: 0x30BAF54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30BB220 Offset: 0x30BB220 VA: 0x30BB220 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30BB2E4 Offset: 0x30BB2E4 VA: 0x30BB2E4
	public void SetData(FriendAccountInfo accountInfo) { }

	// RVA: 0x30BB7A8 Offset: 0x30BB7A8 VA: 0x30BB7A8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x30BB890 Offset: 0x30BB890 VA: 0x30BB890
	public void SetBigEventBg() { }

	// RVA: 0x30BB930 Offset: 0x30BB930 VA: 0x30BB930 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30BB9B0 Offset: 0x30BB9B0 VA: 0x30BB9B0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30BBA3C Offset: 0x30BBA3C VA: 0x30BBA3C
	public void SetNeedShowOnlineFlag() { }

	// RVA: 0x30BBAA0 Offset: 0x30BBAA0 VA: 0x30BBAA0
	public void .ctor() { }

	// RVA: 0x30BBAA8 Offset: 0x30BBAA8 VA: 0x30BBAA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30BBAB0 Offset: 0x30BBAB0 VA: 0x30BBAB0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
