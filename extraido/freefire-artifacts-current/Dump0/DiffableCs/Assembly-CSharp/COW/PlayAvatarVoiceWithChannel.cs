// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayAvatarVoiceWithChannel : IAvatarVoice // TypeDefIndex: 14642
{

	// Fields
	private int m_VoiceTicket; // 0x10
	private uint m_LastAvatarId; // 0x14
	private Dictionary<uint, uint> m_RunningVoice; // 0x18

	// Methods

	// RVA: 0x16779E8 Offset: 0x16779E8 VA: 0x16779E8 Slot: 4
	public bool PlayAvatarVoiceShot(uint avatarID, AvatarVoice_Trigger_Type triggerType, string language = "", bool random = false, Action audioEndCB) { }

	// RVA: 0x1677F20 Offset: 0x1677F20 VA: 0x1677F20
	private bool CanPlayShot(uint avatarID) { }

	// RVA: 0x1678034 Offset: 0x1678034 VA: 0x1678034 Slot: 5
	public void StopAvatarVoiceShot() { }

	// RVA: 0x1677588 Offset: 0x1677588 VA: 0x1677588
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 14641
{

	// Fields
	public AvatarVoice_Trigger_Type triggerType; // 0x10

	// Methods

	// RVA: 0x1677F18 Offset: 0x1677F18 VA: 0x1677F18
	public void .ctor() { }

	// RVA: 0x16780CC Offset: 0x16780CC VA: 0x16780CC
	internal bool <PlayAvatarVoiceShot>b__0(AssistantAudioData a) { }
}
