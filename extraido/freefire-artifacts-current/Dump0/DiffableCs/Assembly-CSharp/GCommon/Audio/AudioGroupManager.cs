// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioGroupManager // TypeDefIndex: 39514
{

	// Fields
	private readonly Dictionary<uint, AudioGroup> m_GroupIDInstanceMap; // 0x10
	private readonly Dictionary<ResourceID, SoundGroupAssignmentData> m_SoundIDGroupMap; // 0x18
	private readonly Dictionary<uint, SoundGroupDesignData> m_GroupIDDesignDataMap; // 0x20

	// Methods

	// RVA: 0x731FC98 Offset: 0x731FC98 VA: 0x731FC98
	public void .ctor() { }

	// RVA: 0x731FDD4 Offset: 0x731FDD4 VA: 0x731FDD4
	private void ReadCSVData() { }

	// RVA: 0x7320244 Offset: 0x7320244 VA: 0x7320244
	public void RunOneFrame() { }

	// RVA: 0x73203C4 Offset: 0x73203C4 VA: 0x73203C4
	public AudioGroup FindAudioGroup(ResourceID soundID) { }

	// RVA: 0x7320628 Offset: 0x7320628 VA: 0x7320628
	public AudioGroup FindAndApplyAudioGroupInfo(GameObject emitter, bool is3D, ResourceID soundID, ref AudioPlaybackParams_Unity playbackParams) { }

	// RVA: 0x7320404 Offset: 0x7320404 VA: 0x7320404
	private uint GetGroupID(ResourceID soundID) { }

	// RVA: 0x73207C8 Offset: 0x73207C8 VA: 0x73207C8
	public void ClearAudioGroupMap() { }

	// RVA: 0x7320940 Offset: 0x7320940 VA: 0x7320940
	public void CreateAudioGroup(uint groupID, int limitCount, int maxRange = 25) { }

	// RVA: 0x73204E4 Offset: 0x73204E4 VA: 0x73204E4
	private AudioGroup GetAudioGroupInfo(uint groupID) { }

	// RVA: 0x73209E4 Offset: 0x73209E4 VA: 0x73209E4
	private SoundGroupDesignData GetSoundGroupDesignData(uint groupID) { }
}
