// Dll : Assembly-CSharp.dll
// Namespace: 
public class CSGameZoneAirDrop : MonoBehaviour // TypeDefIndex: 300
{

	// Fields
	public bool IsMultiple; // 0x20
	public static readonly Color AirDropGizmosColor; // 0x0
	public static readonly Color TechAirDropGizmosColor; // 0x10
	public CSGameZoneAirDrop.EAirDropType type; // 0x24
	public List<Transform> SpawnPointList; // 0x28
	public List<bool> NormalAirdropCustomizedSpawnPosList; // 0x30

	// Methods

	// RVA: 0x1FDAA30 Offset: 0x1FDAA30 VA: 0x1FDAA30
	public void .ctor() { }

	// RVA: 0x1FDAB10 Offset: 0x1FDAB10 VA: 0x1FDAB10
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAirDropType // TypeDefIndex: 299
{

	// Fields
	public int value__; // 0x0
	public const CSGameZoneAirDrop.EAirDropType NormalAirdrop = 0;
	public const CSGameZoneAirDrop.EAirDropType TechAirdrop = 1;
}
