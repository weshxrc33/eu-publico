// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class UIAnniversary10CollectionRingFlowSettings // TypeDefIndex: 15882
{

	// Fields
	[Tooltip("Flow multiplier while a finger holds the ring, even when it is not rotating. 1 disables it.")]
	[Min(1)]
	public float DragMultiplier; // 0x10
	[Tooltip("Seconds for the flow to catch up when the ring speeds up.")]
	[Min(0)]
	public float FadeInDuration; // 0x14
	[Tooltip("Seconds for the flow to settle when the ring slows down or stops.")]
	[Min(0)]
	public float FadeOutDuration; // 0x18
	[Tooltip("Per renderer flow tuning; renderers without an entry keep the material speed.")]
	public List<UIAnniversary10CollectionRingFlowEffectSettings> Effects; // 0x20

	// Methods

	// RVA: 0x1B2C700 Offset: 0x1B2C700 VA: 0x1B2C700
	public void .ctor() { }
}
