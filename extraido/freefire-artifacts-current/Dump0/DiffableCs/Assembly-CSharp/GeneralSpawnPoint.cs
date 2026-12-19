// Dll : Assembly-CSharp.dll
// Namespace: 
public class GeneralSpawnPoint : MonoBehaviour // TypeDefIndex: 116
{

	// Fields
	[SerializeField]
	private uint GUID; // 0x20
	public int ID; // 0x24
	public LNFELHCKKOJ Type; // 0x28
	public uint TypeBasedConfigID; // 0x2C
	public string UserData; // 0x30
	public GeneralSpawnPoint[] ReferencedPoints; // 0x38
	public GeneralSpawnPointSphereRegion[] SphereRegions; // 0x40
	public GeneralSpawnPointBoxRegion[] BoxRegions; // 0x48

	// Properties
	public bool ExportDirection { get; }

	// Methods

	// RVA: 0x154E5C8 Offset: 0x154E5C8 VA: 0x154E5C8
	public bool get_ExportDirection() { }

	// RVA: 0x154E5D0 Offset: 0x154E5D0 VA: 0x154E5D0
	public string GetTypeNameNoPrefix() { }

	// RVA: 0x154E684 Offset: 0x154E684 VA: 0x154E684
	public string GetUniqueSpawnPointName() { }

	// RVA: 0x154E758 Offset: 0x154E758 VA: 0x154E758
	public bool IsUniversalIdentified() { }

	// RVA: 0x154E768 Offset: 0x154E768 VA: 0x154E768
	public bool IsUniqueIdentifiedAmongType() { }

	// RVA: 0x154E778 Offset: 0x154E778 VA: 0x154E778
	public void ResetIdentifier() { }

	// RVA: 0x154E780 Offset: 0x154E780 VA: 0x154E780
	public void ResetIdentifierAmongType() { }

	// RVA: 0x154E788 Offset: 0x154E788 VA: 0x154E788
	public void SetUniqueID(uint uniqueID) { }

	// RVA: 0x154E790 Offset: 0x154E790 VA: 0x154E790
	public void SetUniqueIDAmongType(int uniqueID) { }

	// RVA: 0x154E798 Offset: 0x154E798 VA: 0x154E798
	public uint GetUniqueID() { }

	// RVA: 0x154E7A0 Offset: 0x154E7A0 VA: 0x154E7A0
	public int GetUniqueIDAmongType() { }

	// RVA: 0x154E7A8 Offset: 0x154E7A8 VA: 0x154E7A8
	public static int SortAscend(GeneralSpawnPoint a, GeneralSpawnPoint b) { }

	// RVA: 0x154E89C Offset: 0x154E89C VA: 0x154E89C
	public void .ctor() { }
}
