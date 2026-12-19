// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
public class PVEAISpawnPoint : MonoBehaviour // TypeDefIndex: 155
{

	// Fields
	public int Id; // 0x20
	public ACPDBPDCAFM SpawnAIType; // 0x24
	public int SpecificPathGroupId; // 0x28
	public int AttackSafeDoorId; // 0x2C
	public bool isGroundPoint; // 0x30
	public bool isBossOnly; // 0x31
	public List<int> RoundsId; // 0x38
	public float SpawnIntervalTime; // 0x40
	public int SpawnNum; // 0x44

	// Methods

	// RVA: 0x15555C4 Offset: 0x15555C4 VA: 0x15555C4
	private void Awake() { }

	// RVA: 0x15556AC Offset: 0x15556AC VA: 0x15556AC
	public void .ctor() { }
}
