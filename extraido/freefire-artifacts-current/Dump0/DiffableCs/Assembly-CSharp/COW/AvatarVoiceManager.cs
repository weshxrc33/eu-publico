// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarVoiceManager : SingletonModule<AvatarVoiceManager> // TypeDefIndex: 14640
{

	// Fields
	private IAvatarVoice m_AvatarVoice; // 0x18

	// Methods

	// RVA: 0x1677470 Offset: 0x1677470 VA: 0x1677470 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x1677614 Offset: 0x1677614 VA: 0x1677614 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1677784 Offset: 0x1677784 VA: 0x1677784
	public bool PlayAvatarVoiceShot(uint avatarID, AvatarVoice_Trigger_Type triggerType, string language = "", bool random = false, Action audioEndCB) { }

	// RVA: 0x167766C Offset: 0x167766C VA: 0x167766C
	public void StopAvatarVoiceShot() { }

	// RVA: 0x16778E4 Offset: 0x16778E4 VA: 0x16778E4
	public bool AudioABIsReady(ResourceID resourceID) { }

	// RVA: 0x1677990 Offset: 0x1677990 VA: 0x1677990
	public void .ctor() { }
}
