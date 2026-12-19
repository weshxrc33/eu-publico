// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
public class PlayerRoundSpawnPoints : MonoBehaviour // TypeDefIndex: 152
{

	// Fields
	[Header("***in huntingground means levelID")]
	public int RoundId; // 0x20
	public int TeamIndex; // 0x24
	public BoxCollider SpawnAreaTrigger; // 0x28
	public List<BoxCollider> SpawnAreaTriggerList; // 0x30
	public BoxCollider ReviveSpawnAreaTrigger; // 0x38
	public List<PlayerSpawnPoint> RoundSpawnPoints; // 0x40
	public List<PlayerSpawnPoint> ReviveSpawnPoints; // 0x48
	public PlayerRoundSpawnPoints.EPlayerSpawnType PlayerSpawnType; // 0x50

	// Methods

	// RVA: 0x15554F8 Offset: 0x15554F8 VA: 0x15554F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPlayerSpawnType // TypeDefIndex: 151
{

	// Fields
	public int value__; // 0x0
	public const PlayerRoundSpawnPoints.EPlayerSpawnType SpawnTypePVE = 0;
	public const PlayerRoundSpawnPoints.EPlayerSpawnType SpawnTypeCS = 1;
	public const PlayerRoundSpawnPoints.EPlayerSpawnType SpawnTypeTDM = 2;
	public const PlayerRoundSpawnPoints.EPlayerSpawnType SpawnTypeAR = 3;
	public const PlayerRoundSpawnPoints.EPlayerSpawnType SpawnTypeNone = 4;
}
