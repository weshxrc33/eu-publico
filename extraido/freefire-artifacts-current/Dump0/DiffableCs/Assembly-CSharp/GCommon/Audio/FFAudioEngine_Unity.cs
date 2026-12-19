// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class FFAudioEngine_Unity // TypeDefIndex: 39528
{

	// Fields
	private AudioResourceManager_Unity m_ResManager; // 0x10
	private float m_SoundVolume; // 0x18
	private Dictionary<int, AudioResource> m_RunningAudioResource; // 0x20
	private const int ForcePositive = 251658240;
	private bool m_IsSoundMuted; // 0x28

	// Properties
	public AudioResourceManager_Unity ResManager { get; }

	// Methods

	// RVA: 0x73264CC Offset: 0x73264CC VA: 0x73264CC
	public AudioResourceManager_Unity get_ResManager() { }

	// RVA: 0x7326670 Offset: 0x7326670 VA: 0x7326670
	public void StopSoundEffect(int ticket) { }

	// RVA: 0x732681C Offset: 0x732681C VA: 0x732681C
	public void PlaySoundEffect(ResourceID resourceID, int audioMixerGroup = 5, bool skipAudioMixer = false) { }

	// RVA: 0x7326DB8 Offset: 0x7326DB8 VA: 0x7326DB8
	public int PlaySoundEffectTicket(ResourceID resourceID, int audioMixerGroup = 5) { }

	// RVA: 0x7327008 Offset: 0x7327008 VA: 0x7327008
	public int PlayCharacterVoice(ResourceID resourceID, Action endCallback, bool isQuickMsg = true) { }

	// RVA: 0x732725C Offset: 0x732725C VA: 0x732725C
	public bool StopCharacterVoice(int ticket) { }

	// RVA: 0x73274D4 Offset: 0x73274D4 VA: 0x73274D4
	public bool IsCharacterVoicePlaying(int ticket) { }

	// RVA: 0x7327658 Offset: 0x7327658 VA: 0x7327658
	public int Start2DLoop(ResourceID resourceID) { }

	// RVA: 0x7327BB0 Offset: 0x7327BB0 VA: 0x7327BB0
	public bool End2DLoop(int ticket) { }

	// RVA: 0x7328154 Offset: 0x7328154 VA: 0x7328154
	public void SetSoundVolume(float vol) { }

	// RVA: 0x7328224 Offset: 0x7328224 VA: 0x7328224
	public void SetSoundOn(bool isOn) { }

	// RVA: 0x7328230 Offset: 0x7328230 VA: 0x7328230
	public void Pause() { }

	// RVA: 0x73283C8 Offset: 0x73283C8 VA: 0x73283C8
	public void Resume() { }

	// RVA: 0x7328520 Offset: 0x7328520 VA: 0x7328520
	public void .ctor() { }
}
