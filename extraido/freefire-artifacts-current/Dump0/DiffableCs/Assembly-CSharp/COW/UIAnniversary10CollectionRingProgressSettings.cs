// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class UIAnniversary10CollectionRingProgressSettings // TypeDefIndex: 15880
{

	// Fields
	[Tooltip("Ring mesh U under the front orbit angle.")]
	public float FrontMaskU; // 0x10
	[Min(1)]
	[Tooltip("Orbit degrees covered by one unit of ring mesh U; the rest of 360 is the mesh gap at the back.")]
	public float DegreesPerMaskU; // 0x14
	[Tooltip("Enable when ring mesh U decreases as the orbit angle grows.")]
	public bool InvertDirection; // 0x18
	[Tooltip("Mask texture U range mapped onto the arc. Anything outside it fades past the arc ends, and that fade grows with the arc length.")]
	public Vector2 MaskPlateau; // 0x1C
	[Tooltip("Degrees the solid arc extends past the first and the last opened card.")]
	public float ArcPadding; // 0x24

	// Methods

	// RVA: 0x1B2C67C Offset: 0x1B2C67C VA: 0x1B2C67C
	public void .ctor() { }
}
