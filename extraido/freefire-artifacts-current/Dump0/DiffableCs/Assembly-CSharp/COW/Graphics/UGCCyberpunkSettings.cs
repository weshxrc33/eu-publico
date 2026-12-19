// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[Serializable]
public class UGCCyberpunkSettings // TypeDefIndex: 32535
{

	// Fields
	[Range(0, 3)]
	public float edgeIntensity; // 0x10
	[Range(0, 0.01)]
	public float edgeSize; // 0x14
	[Range(0, 5)]
	public float edgeSensitivity; // 0x18
	[Range(0.5, 10)]
	public float glitchInterval; // 0x1C
	[Range(0.01, 1)]
	public float glitchDuration; // 0x20
	[ColorUsage(false, true)]
	public Color edgeColor1; // 0x24
	[ColorUsage(false, true)]
	public Color edgeColor2; // 0x34
	public Texture2D edgeNoiseTex; // 0x48

	// Methods

	// RVA: 0x5633218 Offset: 0x5633218 VA: 0x5633218
	public void .ctor() { }
}
