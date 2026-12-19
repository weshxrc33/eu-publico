// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class FinderPattern : ResultPoint // TypeDefIndex: 42911
{

	// Fields
	private readonly float estimatedModuleSize; // 0x30
	private int count; // 0x34

	// Properties
	public float EstimatedModuleSize { get; }
	internal int Count { get; }

	// Methods

	// RVA: 0x8E66880 Offset: 0x8E66880 VA: 0x8E66880
	internal void .ctor(float posX, float posY, float estimatedModuleSize) { }

	// RVA: 0x8E668BC Offset: 0x8E668BC VA: 0x8E668BC
	internal void .ctor(float posX, float posY, float estimatedModuleSize, int count) { }

	// RVA: 0x8E668F8 Offset: 0x8E668F8 VA: 0x8E668F8
	public float get_EstimatedModuleSize() { }

	// RVA: 0x8E66900 Offset: 0x8E66900 VA: 0x8E66900
	internal int get_Count() { }

	// RVA: 0x8E66908 Offset: 0x8E66908 VA: 0x8E66908
	internal bool aboutEquals(float moduleSize, float i, float j) { }

	// RVA: 0x8E66A74 Offset: 0x8E66A74 VA: 0x8E66A74
	internal FinderPattern combineEstimate(float i, float j, float newModuleSize) { }
}
