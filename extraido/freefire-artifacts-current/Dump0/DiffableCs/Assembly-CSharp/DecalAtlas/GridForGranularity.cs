// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
[Serializable]
public class GridForGranularity // TypeDefIndex: 965
{

	// Fields
	[SerializeField]
	public int Granularity; // 0x10
	[SerializeField]
	public int NumberOfCells; // 0x14
	[SerializeField]
	private GridCell[] _PersistCells; // 0x18
	public GridCell[] RuntimeCells; // 0x20
	public Dictionary<int, int> IndexMap; // 0x28

	// Methods

	// RVA: 0x16C2F0C Offset: 0x16C2F0C VA: 0x16C2F0C
	public void Load() { }

	// RVA: 0x16C3094 Offset: 0x16C3094 VA: 0x16C3094
	public void .ctor() { }
}
