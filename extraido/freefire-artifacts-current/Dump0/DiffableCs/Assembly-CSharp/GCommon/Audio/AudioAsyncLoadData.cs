// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public abstract class AudioAsyncLoadData // TypeDefIndex: 39507
{

	// Fields
	public uint Ticket; // 0x10
	public uint PlayingID; // 0x14
	public ResourceID Sound; // 0x18
	public GameObject Emitter; // 0x20
	public Vector3 WorldPos; // 0x28
	public float StartLoadTime; // 0x34
	public PlayOnAudioAsyncLoaded PlayFunction; // 0x38
	public AudioManager.AudioEndCallBack EndCallback; // 0x40

	// Methods

	// RVA: 0x731D484 Offset: 0x731D484 VA: 0x731D484 Slot: 4
	public virtual void Reset() { }

	// RVA: 0x731D564 Offset: 0x731D564 VA: 0x731D564
	protected void .ctor() { }
}
