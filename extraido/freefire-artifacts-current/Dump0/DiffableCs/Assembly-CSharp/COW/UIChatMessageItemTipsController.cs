// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatMessageItemTipsController : UIBaseController // TypeDefIndex: 19983
{

	// Fields
	private UIChatMessageItemTipsView m_View; // 0xB0
	private MessageInfo m_Data; // 0xB8
	private UILabel m_ChatTipsLabel; // 0xC0
	private string m_DefaultChatTipsText; // 0xC8
	private GameObject m_SystemMessageContainer; // 0xD0
	private UILabel m_SystemMessageLabel; // 0xD8

	// Methods

	// RVA: 0x2E8EFAC Offset: 0x2E8EFAC VA: 0x2E8EFAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E8F058 Offset: 0x2E8F058 VA: 0x2E8F058 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(1)]
	// RVA: 0x2E8F414 Offset: 0x2E8F414 VA: 0x2E8F414
	public void SetUIData(MessageInfo info) { }

	[IDTag(0)]
	// RVA: 0x2E8FB94 Offset: 0x2E8FB94 VA: 0x2E8FB94
	public void SetUIData(ClientInGameChatMessage info) { }

	// RVA: 0x2E8F78C Offset: 0x2E8F78C VA: 0x2E8F78C
	private void SetChatTipsContent(bool isSystemMessage, string content) { }

	// RVA: 0x2E8FCD8 Offset: 0x2E8FCD8 VA: 0x2E8FCD8
	private void OnQuickAddFriendBtnClick() { }

	// RVA: 0x2E8FF40 Offset: 0x2E8FF40 VA: 0x2E8FF40
	private void OnInteractionBtnClick() { }

	// RVA: 0x2E900E0 Offset: 0x2E900E0 VA: 0x2E900E0
	public void .ctor() { }

	// RVA: 0x2E90168 Offset: 0x2E90168 VA: 0x2E90168
	public void <>iFixBaseProxy_OnUIInit() { }
}
