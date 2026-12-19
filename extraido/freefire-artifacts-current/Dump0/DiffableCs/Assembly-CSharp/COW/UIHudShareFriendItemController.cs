// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudShareFriendItemController : UIEasyListItemController // TypeDefIndex: 22019
{

	// Fields
	private UIHUDShareFriendItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private UIBaseProfileInfoController m_BaseProfile; // 0xD8
	private UIModelFriends m_ModelFriend; // 0xE0
	private UIModelChat m_ModelChat; // 0xE8
	private ulong m_AccountId; // 0xF0
	private bool m_IsCoolingDown; // 0xF8
	public string ShareCode; // 0x100
	private EHudShareChannelType m_ChannelType; // 0x108
	private const string LOG_TAG = "[UIHudShareFriendItemController]";

	// Properties
	private bool IsCoolingDown { set; }

	// Methods

	// RVA: 0x38CCCE0 Offset: 0x38CCCE0 VA: 0x38CCCE0
	private void set_IsCoolingDown(bool value) { }

	// RVA: 0x38CCD4C Offset: 0x38CCD4C VA: 0x38CCD4C
	private void RefreshButtonState() { }

	// RVA: 0x38CCE2C Offset: 0x38CCE2C VA: 0x38CCE2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38CCEE0 Offset: 0x38CCEE0 VA: 0x38CCEE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38CD280 Offset: 0x38CD280 VA: 0x38CD280 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x38CD834 Offset: 0x38CD834 VA: 0x38CD834
	private ulong GetChannelId() { }

	// RVA: 0x38CD8C8 Offset: 0x38CD8C8 VA: 0x38CD8C8
	private void OnBtnInviteClick() { }

	// RVA: 0x38CDFDC Offset: 0x38CDFDC VA: 0x38CDFDC
	public void .ctor() { }

	// RVA: 0x38CDFEC Offset: 0x38CDFEC VA: 0x38CDFEC
	public void <>iFixBaseProxy_OnUIInit() { }
}
