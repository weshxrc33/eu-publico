// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
[Serializable]
public class AudioPlaybackParams_Unity : AudioPlaybackParams // TypeDefIndex: 39516
{

	// Fields
	public float Volume; // 0x18
	public float Pitch; // 0x1C
	public int Priority; // 0x20
	public bool Loop; // 0x24
	public int Bus; // 0x28
	public ResourceID AudioSourceID; // 0x2C
	public uint GroupID; // 0x30

	// Methods

	// RVA: 0x7320A9C Offset: 0x7320A9C VA: 0x7320A9C Slot: 4
	public override void Reset() { }

	// RVA: 0x7320B28 Offset: 0x7320B28 VA: 0x7320B28 Slot: 5
	public override void CopyFrom(AudioPlaybackParams source) { }

	// RVA: 0x731D6CC Offset: 0x731D6CC VA: 0x731D6CC
	public void .ctor() { }
}
