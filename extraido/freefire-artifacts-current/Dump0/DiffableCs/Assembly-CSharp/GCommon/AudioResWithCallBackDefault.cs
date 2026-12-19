// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AudioResWithCallBackDefault : AudioResWithCallBackBase // TypeDefIndex: 38648
{

	// Fields
	public AudioSource Audio; // 0x30
	public bool IsNeedUnloadAudioData; // 0x38
	public ObjectPool<AudioResWithCallBackDefault> OwnedPool; // 0x40

	// Methods

	// RVA: 0x71066C8 Offset: 0x71066C8 VA: 0x71066C8 Slot: 10
	protected override void OnOnCollected() { }

	// RVA: 0x71066DC Offset: 0x71066DC VA: 0x71066DC
	public void UnloadAudioData() { }

	// RVA: 0x71068C0 Offset: 0x71068C0 VA: 0x71068C0 Slot: 11
	public override void ReturnToPool() { }

	// RVA: 0x7106920 Offset: 0x7106920 VA: 0x7106920
	public void .ctor() { }
}
