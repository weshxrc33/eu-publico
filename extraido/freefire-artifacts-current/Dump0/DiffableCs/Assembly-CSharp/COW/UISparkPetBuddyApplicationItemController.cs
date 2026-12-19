// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetBuddyApplicationItemController : UIEasyListItemController // TypeDefIndex: 19171
{

	// Fields
	private FriendAccountInfo m_Info; // 0xC8
	private UISparkPetBuddyApplicationItemView m_View; // 0xD0
	private UIBaseProfileInfoController m_ProfileCtrl; // 0xD8
	private UISparkPetBuddyApplicationWndController m_WndController; // 0xE0
	private Action<UISparkPetBuddyApplicationItemController> m_OnClick; // 0xE8

	// Properties
	internal FriendAccountInfo FriendInfo { get; }

	// Methods

	// RVA: 0x2A7F560 Offset: 0x2A7F560 VA: 0x2A7F560
	internal FriendAccountInfo get_FriendInfo() { }

	// RVA: 0x2A7F5C0 Offset: 0x2A7F5C0 VA: 0x2A7F5C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A7F674 Offset: 0x2A7F674 VA: 0x2A7F674 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A7FA54 Offset: 0x2A7FA54 VA: 0x2A7FA54
	public void SetOnClick(Action<UISparkPetBuddyApplicationItemController> onClick) { }

	// RVA: 0x2A7FBAC Offset: 0x2A7FBAC VA: 0x2A7FBAC Slot: 56
	public override void SetViewData(object data, int dataIndex) { }

	// RVA: 0x2A80044 Offset: 0x2A80044 VA: 0x2A80044
	public void RefreshSelectedState() { }

	// RVA: 0x2A7F944 Offset: 0x2A7F944 VA: 0x2A7F944
	public void SetSelected(bool selected) { }

	// RVA: 0x2A801F0 Offset: 0x2A801F0 VA: 0x2A801F0
	private UISparkPetBuddyApplicationWndController GetWndController() { }

	// RVA: 0x2A803F4 Offset: 0x2A803F4 VA: 0x2A803F4
	private void OnItemClick() { }

	// RVA: 0x2A7FDB8 Offset: 0x2A7FDB8 VA: 0x2A7FDB8
	private void RefreshRankIcon() { }

	// RVA: 0x2A8047C Offset: 0x2A8047C VA: 0x2A8047C
	public void .ctor() { }

	// RVA: 0x2A80484 Offset: 0x2A80484 VA: 0x2A80484
	public void <>iFixBaseProxy_OnUIInit() { }
}
