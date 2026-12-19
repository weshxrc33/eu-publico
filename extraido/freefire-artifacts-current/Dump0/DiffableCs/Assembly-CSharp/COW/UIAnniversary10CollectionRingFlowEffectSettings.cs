// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class UIAnniversary10CollectionRingFlowEffectSettings // TypeDefIndex: 15881
{

	// Fields
	[Tooltip("Renderer name inside the ring loop effect, e.g. UIFX_huan06 (4).")]
	public string RendererName; // 0x10
	[Tooltip("Lowest flow multiplier while the ring is rotating.")]
	[Min(1)]
	public float MinMultiplier; // 0x18
	[Tooltip("Highest flow multiplier, reached at fast rotation.")]
	[Min(1)]
	public float MaxMultiplier; // 0x1C
	[Min(0)]
	[Tooltip("Flow multiplier added per slot per second of ring rotation, before clamping to Min/Max.")]
	public float SpeedScale; // 0x20

	// Methods

	// RVA: 0x1B2C69C Offset: 0x1B2C69C VA: 0x1B2C69C
	public void .ctor() { }

	// RVA: 0x1B2C6B8 Offset: 0x1B2C6B8 VA: 0x1B2C6B8
	public void .ctor(string rendererName) { }
}
