// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[Serializable]
public class UGCDrawingSettings // TypeDefIndex: 32531
{

	// Fields
	[Range(0, 0.005)]
	public float pencilSize; // 0x10
	[Range(0, 5)]
	public float pencilCorrection; // 0x14
	public Color pencilColor; // 0x18
	public Color paperColor; // 0x28
	[Range(0, 2)]
	public float cornerLose; // 0x38
	public Texture2D paperTex; // 0x40

	// Methods

	// RVA: 0x56331A4 Offset: 0x56331A4 VA: 0x56331A4
	public void .ctor() { }
}
