// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudHippoCrisisHighLevelItemController : UIHUDFeedbackItemBaseController // TypeDefIndex: 16981
{

	// Fields
	private UIHudHippoCrisisHighLevelItemView m_View; // 0xC0
	private UIColor[] m_Color; // 0xC8
	private Dictionary<uint, GameObject> m_ItemLevelToVfx; // 0xD0
	private GameObject m_CurLevelVfx; // 0xD8
	private ResourceID m_VoiceRes; // 0xE0
	private const string VOICE_PREFIX = "SOUND_HIPPOCRISIS_CHEER";

	// Methods

	// RVA: 0x203A870 Offset: 0x203A870 VA: 0x203A870
	public static ResourceID GetResourceID() { }

	// RVA: 0x203A91C Offset: 0x203A91C VA: 0x203A91C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x203AC08 Offset: 0x203AC08 VA: 0x203AC08
	private void InitVoice() { }

	// RVA: 0x203AF58 Offset: 0x203AF58 VA: 0x203AF58
	public void SetViewData(NotificationData data) { }

	// RVA: 0x203B510 Offset: 0x203B510 VA: 0x203B510 Slot: 56
	public override void ShowIcon(NotificationData data) { }

	// RVA: 0x203B598 Offset: 0x203B598 VA: 0x203B598
	public void .ctor() { }

	// RVA: 0x203B60C Offset: 0x203B60C VA: 0x203B60C
	public void <>iFixBaseProxy_OnUIInit() { }
}
