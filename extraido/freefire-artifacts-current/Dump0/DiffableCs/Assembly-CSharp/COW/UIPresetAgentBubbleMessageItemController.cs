// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPresetAgentBubbleMessageItemController : UIBaseController // TypeDefIndex: 18247
{

	// Fields
	private UIPresetAgentFastMessageItemView m_View; // 0xB0
	private PresetAgentECAData m_Data; // 0xB8
	private uint m_RecommendId; // 0xC0
	private uint m_FastMessageId; // 0xC4
	private uint m_AvatarId; // 0xC8
	private List<uint> m_FastChatIds; // 0xD0
	private EPresetAgentScene m_Scene; // 0xD8

	// Methods

	// RVA: 0x26C9DC0 Offset: 0x26C9DC0 VA: 0x26C9DC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x26C9E74 Offset: 0x26C9E74 VA: 0x26C9E74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26C93B8 Offset: 0x26C93B8 VA: 0x26C93B8
	public void SetViewData(PresetAgentECAData data, uint recommendId, uint fastMessageId, uint avatarId, List<uint> fastChatIds, EPresetAgentScene scene) { }

	// RVA: 0x26CA0A8 Offset: 0x26CA0A8 VA: 0x26CA0A8
	private void OnBubbleMessageButtonClick() { }

	// RVA: 0x26CA324 Offset: 0x26CA324 VA: 0x26CA324
	public void .ctor() { }

	// RVA: 0x26CA3AC Offset: 0x26CA3AC VA: 0x26CA3AC
	public void <>iFixBaseProxy_OnUIInit() { }
}
