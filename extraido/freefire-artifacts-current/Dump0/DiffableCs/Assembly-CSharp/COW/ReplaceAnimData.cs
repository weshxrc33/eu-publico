// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReplaceAnimData // TypeDefIndex: 15947
{

	// Fields
	public bool Enabled; // 0x10
	public bool Replaced; // 0x11
	public bool Dirty; // 0x12
	public AnimationClip DefaultAnim; // 0x18
	public ResourceID OverrideAnimID; // 0x20
	public ResourceID EffectID; // 0x24
	public string OverrideSlotName; // 0x28

	// Properties
	public bool HasOverrideAnim { get; }
	public bool EnableAndReplaced { get; }

	// Methods

	// RVA: 0x1B7C5A0 Offset: 0x1B7C5A0 VA: 0x1B7C5A0
	public bool get_HasOverrideAnim() { }

	// RVA: 0x1B7C644 Offset: 0x1B7C644 VA: 0x1B7C644
	public void ResetDefaultAnim() { }

	// RVA: 0x1B7C6BC Offset: 0x1B7C6BC VA: 0x1B7C6BC
	public void ResetOverrideAnim() { }

	// RVA: 0x1B7C7D0 Offset: 0x1B7C7D0 VA: 0x1B7C7D0
	public void SetOverrideAnim(ResourceID id) { }

	// RVA: 0x1B7C838 Offset: 0x1B7C838 VA: 0x1B7C838
	public void SetEffect(ResourceID id) { }

	// RVA: 0x1B7C8A0 Offset: 0x1B7C8A0 VA: 0x1B7C8A0
	public bool get_EnableAndReplaced() { }

	// RVA: 0x1B7C91C Offset: 0x1B7C91C VA: 0x1B7C91C
	public void .ctor() { }
}
