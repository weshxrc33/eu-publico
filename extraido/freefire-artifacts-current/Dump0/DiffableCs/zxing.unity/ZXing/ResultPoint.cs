// Dll : zxing.unity.dll
// Namespace: ZXing
public class ResultPoint // TypeDefIndex: 42882
{

	// Fields
	private readonly float x; // 0x10
	private readonly float y; // 0x14
	private readonly byte[] bytesX; // 0x18
	private readonly byte[] bytesY; // 0x20
	private string toString; // 0x28

	// Properties
	public virtual float X { get; }
	public virtual float Y { get; }

	// Methods

	// RVA: 0x8E52AEC Offset: 0x8E52AEC VA: 0x8E52AEC
	public void .ctor(float x, float y) { }

	// RVA: 0x8E52B58 Offset: 0x8E52B58 VA: 0x8E52B58 Slot: 4
	public virtual float get_X() { }

	// RVA: 0x8E52B60 Offset: 0x8E52B60 VA: 0x8E52B60 Slot: 5
	public virtual float get_Y() { }

	// RVA: 0x8E52B68 Offset: 0x8E52B68 VA: 0x8E52B68 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8E52C1C Offset: 0x8E52C1C VA: 0x8E52C1C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8E52CCC Offset: 0x8E52CCC VA: 0x8E52CCC Slot: 3
	public override string ToString() { }

	// RVA: 0x8E52EC4 Offset: 0x8E52EC4 VA: 0x8E52EC4
	public static void orderBestPatterns(ResultPoint[] patterns) { }

	// RVA: 0x8E53114 Offset: 0x8E53114 VA: 0x8E53114
	public static float distance(ResultPoint pattern1, ResultPoint pattern2) { }

	// RVA: 0x8E5313C Offset: 0x8E5313C VA: 0x8E5313C
	private static float crossProductZ(ResultPoint pointA, ResultPoint pointB, ResultPoint pointC) { }
}
