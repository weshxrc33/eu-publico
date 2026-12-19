// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
[Serializable]
public class GranularityDatum // TypeDefIndex: 963
{

	// Fields
	[SerializeField]
	public int Granularity; // 0x10
	[SerializeField]
	public float[] DistanceByQuality; // 0x18
	[SerializeField]
	public float GridSize; // 0x20
	[SerializeField]
	public bool Enabled; // 0x24
	[SerializeField]
	public bool[] CellExistances; // 0x28
	public int[] CellsNeedUpdate; // 0x30
	public List<Vector2Int> VisibleCells; // 0x38
	public byte[][] CellVisibleCorners; // 0x40
	public Vector2Int CellsXZ; // 0x48
	public Vector2 CameraLeft; // 0x50
	public Vector2 CameraRight; // 0x58

	// Methods

	// RVA: 0x16C2DA4 Offset: 0x16C2DA4 VA: 0x16C2DA4
	public void .ctor(int granularity, float size, float[] distanceByQuality) { }

	// RVA: 0x16C0EA4 Offset: 0x16C0EA4 VA: 0x16C0EA4
	public static int DistanceIndexForQuality(GIEBCJDKJJF quality) { }

	// RVA: 0x16C0C28 Offset: 0x16C0C28 VA: 0x16C0C28
	public void Load(Rect terrainRect) { }
}
