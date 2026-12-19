// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class HudClickCollectionInfo // TypeDefIndex: 24344
{

	// Fields
	public string Name; // 0x10
	public Vector2 ScreenPosition; // 0x18
	public Vector2 Scale; // 0x20
	public float OriginalWidth; // 0x28
	public float ScreenPixelRadius; // 0x2C
	public float NoiseThresholdMultiplier; // 0x30

	// Methods

	// RVA: 0x436EF58 Offset: 0x436EF58 VA: 0x436EF58
	public void .ctor() { }

	// RVA: 0x436F020 Offset: 0x436F020 VA: 0x436F020
	public void .ctor(string name, float noiseMultiplier = 1.2) { }

	// RVA: 0x436F0B8 Offset: 0x436F0B8 VA: 0x436F0B8
	public bool IsPointValid(Vector2 point) { }

	// RVA: 0x436F1D4 Offset: 0x436F1D4 VA: 0x436F1D4
	public float GetNoiseThreshold() { }
}
