// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[Serializable]
public class UGCComicSettings // TypeDefIndex: 32530
{

	// Fields
	[Range(0, 1)]
	public float threshold; // 0x10
	[Range(0, 0.5)]
	public float range; // 0x14
	[Range(1, 30)]
	public float flashSpeed; // 0x18
	[Range(0, 5)]
	public float lineIntensity; // 0x1C
	[Range(0.1, 5)]
	public float lineSize; // 0x20
	[Range(0, 0.005)]
	public float pencilSize; // 0x24
	[Range(0, 5)]
	public float pencilCorrection; // 0x28
	public Color pencilColor; // 0x2C

	// Methods

	// RVA: 0x563317C Offset: 0x563317C VA: 0x563317C
	public void .ctor() { }
}
