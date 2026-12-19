// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetBuddyBindItemController : UIEasyListItemController // TypeDefIndex: 19173
{

	// Fields
	private FriendAccountInfo m_info; // 0xC8
	private UISparkPetBuddyBindItemView m_View; // 0xD0
	private UIBaseProfileInfoController m_ProfileCtrl; // 0xD8
	private UIModelSparkPet m_ModelSparkPet; // 0xE0
	private UISparkPetBuddyBindWndController m_WndController; // 0xE8
	private Action<UISparkPetBuddyBindItemController> m_OnClick; // 0xF0

	// Properties
	internal FriendAccountInfo FriendInfo { get; }

	// Methods

	// RVA: 0x2A81ACC Offset: 0x2A81ACC VA: 0x2A81ACC
	internal FriendAccountInfo get_FriendInfo() { }

	// RVA: 0x2A81B2C Offset: 0x2A81B2C VA: 0x2A81B2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A81BE0 Offset: 0x2A81BE0 VA: 0x2A81BE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A81F04 Offset: 0x2A81F04 VA: 0x2A81F04
	public void SetOnClick(Action<UISparkPetBuddyBindItemController> onClick) { }

	// RVA: 0x2A8205C Offset: 0x2A8205C VA: 0x2A8205C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2A82788 Offset: 0x2A82788 VA: 0x2A82788
	private void OnSelectClick() { }

	// RVA: 0x2A8244C Offset: 0x2A8244C VA: 0x2A8244C
	public void RefreshModeAndSelection() { }

	// RVA: 0x2A82810 Offset: 0x2A82810 VA: 0x2A82810
	private UISparkPetBuddyBindWndController GetWndController() { }

	// RVA: 0x2A821B8 Offset: 0x2A821B8 VA: 0x2A821B8
	private void RefreshIntimacyValue() { }

	// RVA: 0x2A822EC Offset: 0x2A822EC VA: 0x2A822EC
	private void RefreshFriendStatus() { }

	// RVA: 0x2A82B3C Offset: 0x2A82B3C VA: 0x2A82B3C
	public void .ctor() { }

	// RVA: 0x2A82B44 Offset: 0x2A82B44 VA: 0x2A82B44
	public void <>iFixBaseProxy_OnUIInit() { }
}
