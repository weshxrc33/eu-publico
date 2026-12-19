// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioChannel // TypeDefIndex: 39511
{

	// Fields
	public bool IsSingle; // 0x10
	private List<AudioChannel.AudioInfo> m_CurPlayingAudiolist; // 0x18

	// Methods

	// RVA: 0x731D758 Offset: 0x731D758 VA: 0x731D758
	public void .ctor(bool isSingle) { }

	// RVA: 0x731D7F8 Offset: 0x731D7F8 VA: 0x731D7F8
	public void OnAudioEnd(AudioResWithCallBackBase audioResource) { }

	// RVA: 0x731DA08 Offset: 0x731DA08 VA: 0x731DA08
	public void PlayOneShot(ResourceID sound, AudioManager.AudioEndCallBack callBack, float volume = 1, EAudioEngineType targetEngine = 0) { }

	// RVA: 0x731DE88 Offset: 0x731DE88 VA: 0x731DE88
	public void StopChannelAudio() { }

	// RVA: 0x731DD60 Offset: 0x731DD60 VA: 0x731DD60
	private void StopAudioWithInfo(AudioChannel.AudioInfo info) { }

	// RVA: 0x731DFEC Offset: 0x731DFEC VA: 0x731DFEC
	public void Clean() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AudioInfo // TypeDefIndex: 39509
{

	// Fields
	public AudioChannel.EAudioType InfoType; // 0x10
	public AudioResWithCallBackBase OwnedResource; // 0x18
	public EAudioEngineType EngineType; // 0x20
	public ResourceID AudioID; // 0x24
	public AudioManager.AudioEndCallBack EndCallBack; // 0x28

	// Methods

	// RVA: 0x731DE14 Offset: 0x731DE14 VA: 0x731DE14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAudioType // TypeDefIndex: 39510
{

	// Fields
	public int value__; // 0x0
	public const AudioChannel.EAudioType eOneShot = 0;
	public const AudioChannel.EAudioType e2DLoop = 1;
	public const AudioChannel.EAudioType e3DLoop = 2;
}
