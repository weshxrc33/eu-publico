// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIChatRoomRuleChangeItemController : UIBaseController // TypeDefIndex: 19996
{

	// Fields
	private UIChatRoomRuleChangeItemView m_View; // 0xB0
	private FastRoomRuleChangeMessage m_Data; // 0xB8
	private MessageInfo m_MessageInfo; // 0xC0
	private ulong m_RoomId; // 0xC8
	private readonly List<UIChatRoomRuleChangeItemController.CharacterPreview> m_Icons; // 0xD0

	// Methods

	// RVA: 0x2EA4C74 Offset: 0x2EA4C74 VA: 0x2EA4C74
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EA4D28 Offset: 0x2EA4D28 VA: 0x2EA4D28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EA4FAC Offset: 0x2EA4FAC VA: 0x2EA4FAC
	public void SetUIData(MessageInfo info) { }

	// RVA: 0x2EA5AB8 Offset: 0x2EA5AB8 VA: 0x2EA5AB8
	private void OnSkills() { }

	// RVA: 0x2EA6028 Offset: 0x2EA6028 VA: 0x2EA6028
	public void .ctor() { }

	// RVA: 0x2EA60E0 Offset: 0x2EA60E0 VA: 0x2EA60E0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CharacterPreview // TypeDefIndex: 19995
{

	// Fields
	public GameObject Root; // 0x10
	public UISprite AvatarIcon; // 0x18
	public UISprite SkillSprite; // 0x20

	// Methods

	// RVA: 0x2EA5AB0 Offset: 0x2EA5AB0 VA: 0x2EA5AB0
	public void .ctor() { }
}
