// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
[Serializable]
public class PCTrailRendererData // TypeDefIndex: 39495
{

	// Fields
	public Material TrailMaterial; // 0x10
	public float Lifetime; // 0x18
	public bool UsingSimpleSize; // 0x1C
	public float SimpleSizeOverLifeStart; // 0x20
	public float SimpleSizeOverLifeEnd; // 0x24
	public AnimationCurve SizeOverLife; // 0x28
	public bool UsingSimpleColor; // 0x30
	public Color SimpleColorOverLifeStart; // 0x34
	public Color SimpleColorOverLifeEnd; // 0x44
	public Gradient ColorOverLife; // 0x58
	public bool StretchSizeToFit; // 0x60
	public bool StretchColorToFit; // 0x61
	public float MaterialTileLength; // 0x64
	public bool UseForwardOverride; // 0x68
	public Vector3 ForwardOverride; // 0x6C
	public bool ForwardOverrideRelative; // 0x78

	// Methods

	// RVA: 0x731B034 Offset: 0x731B034 VA: 0x731B034
	public void .ctor() { }
}
