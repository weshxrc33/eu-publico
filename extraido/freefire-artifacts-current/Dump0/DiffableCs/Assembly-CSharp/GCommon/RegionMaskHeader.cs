// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Serializable]
public struct RegionMaskHeader // TypeDefIndex: 38962
{

	// Fields
	public const int MAGIC = 138694989;
	public const int VERSION = 3;
	public int magic; // 0x0
	public int version; // 0x4
	public float mapStartX; // 0x8
	public float mapStartZ; // 0xC
	public float mapWidth; // 0x10
	public float mapHeight; // 0x14
	public int resolution; // 0x18
	public int nodeCount; // 0x1C
	public int colorCount; // 0x20
	public int leafCount; // 0x24
	public int internalCount; // 0x28

	// Methods

	// RVA: 0x719A018 Offset: 0x719A018 VA: 0x719A018
	public static RegionMaskHeader Create(float startX, float startZ, float width, float height, int resolution) { }
}
