// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCShareFriendItemController : UIEasyListItemController // TypeDefIndex: 18938
{

	// Fields
	private UIUGCShareFriendItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private UIBaseProfileInfoController m_BaseProfile; // 0xD8
	private UIModelFriends m_ModelFriend; // 0xE0
	private UIModelChat m_ModelChat; // 0xE8
	private ulong m_AccountId; // 0xF0
	private bool m_IsCoolingDown; // 0xF8
	public Action InviteCallback; // 0x100
	public Action<bool> ShareResultCallback; // 0x108
	public string ShareCode; // 0x110

	// Properties
	private bool IsCollingDown { set; }

	// Methods

	// RVA: 0x2966504 Offset: 0x2966504 VA: 0x2966504
	private void set_IsCollingDown(bool value) { }

	// RVA: 0x29665C0 Offset: 0x29665C0 VA: 0x29665C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x296666C Offset: 0x296666C VA: 0x296666C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2966A0C Offset: 0x2966A0C VA: 0x2966A0C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2966D00 Offset: 0x2966D00 VA: 0x2966D00
	private void OnBtnInviteClick() { }

	// RVA: 0x2967054 Offset: 0x2967054 VA: 0x2967054
	public void .ctor() { }

	// RVA: 0x2967064 Offset: 0x2967064 VA: 0x2967064
	public void <>iFixBaseProxy_OnUIInit() { }
}
