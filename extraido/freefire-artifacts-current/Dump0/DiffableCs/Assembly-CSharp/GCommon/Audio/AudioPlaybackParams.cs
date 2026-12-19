// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
[Serializable]
public abstract class AudioPlaybackParams // TypeDefIndex: 39515
{

	// Fields
	public bool IsFromPool; // 0x10
	public ESoundOwner OwnerType; // 0x14

	// Methods

	// RVA: 0x7320A7C Offset: 0x7320A7C VA: 0x7320A7C Slot: 4
	public virtual void Reset() { }

	// RVA: 0x7320A84 Offset: 0x7320A84 VA: 0x7320A84 Slot: 5
	public virtual void CopyFrom(AudioPlaybackParams source) { }

	// RVA: 0x7320A94 Offset: 0x7320A94 VA: 0x7320A94
	protected void .ctor() { }
}
