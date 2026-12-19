// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AudioResWithCallBackBase : ObjectPoolCallbackBase // TypeDefIndex: 38647
{

	// Fields
	public ResourceID AudioID; // 0x14
	public float TargetVolume; // 0x18
	public AudioEndInternalCallBack EndCallBack; // 0x20
	private bool m_IsFromStop; // 0x28

	// Methods

	// RVA: 0x71065D0 Offset: 0x71065D0 VA: 0x71065D0 Slot: 8
	public override void OnCollected() { }

	// RVA: 0x71066A4 Offset: 0x71066A4 VA: 0x71066A4 Slot: 10
	protected virtual void OnOnCollected() { }

	// RVA: 0x71066A8 Offset: 0x71066A8 VA: 0x71066A8
	public void MarkIsFromStop() { }

	// RVA: 0x71066B4 Offset: 0x71066B4 VA: 0x71066B4 Slot: 11
	public virtual void ReturnToPool() { }

	// RVA: 0x71066B8 Offset: 0x71066B8 VA: 0x71066B8
	public void .ctor() { }
}
