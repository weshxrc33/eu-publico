// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameTeamGoalManager : SingletonModule<InGameTeamGoalManager> // TypeDefIndex: 11584
{

	// Fields
	private string m_CurMapName; // 0x18
	private Dictionary<int, List<InGameTeamGoalManager.InGameTeamGoalPathConfigDataItem>> m_InGameTeamGoalPathConfigDataDict; // 0x20

	// Methods

	// RVA: 0x4B3F7EC Offset: 0x4B3F7EC VA: 0x4B3F7EC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4B3F8A4 Offset: 0x4B3F8A4 VA: 0x4B3F8A4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4B3F8F8 Offset: 0x4B3F8F8 VA: 0x4B3F8F8
	public bool CheckTeamGoalOpen(GKECLCBKHEJ type = 1) { }

	// RVA: 0x4B3FA24 Offset: 0x4B3FA24 VA: 0x4B3FA24
	public bool CheckEnemyMarkShow() { }

	// RVA: 0x4B3FAF4 Offset: 0x4B3FAF4 VA: 0x4B3FAF4
	private void InitInGameTeamGoalPathConfig(string mapName) { }

	// RVA: 0x4B40AB8 Offset: 0x4B40AB8 VA: 0x4B40AB8
	private Vector3 JsonData2Vector3(JsonData position) { }

	// RVA: 0x4B40F70 Offset: 0x4B40F70 VA: 0x4B40F70
	public List<Vector3> GetTeamGoalPathNodes(int zoneIndex, int teamIndex, Vector3 targetPos) { }

	// RVA: 0x4B414FC Offset: 0x4B414FC VA: 0x4B414FC
	public bool CheckIsShowCSTeamGoalPath(uint id) { }

	// RVA: 0x4B41910 Offset: 0x4B41910 VA: 0x4B41910
	private GKECLCBKHEJ CSTeamGoalPathType2AirdropInteractType(uint type) { }

	// RVA: 0x4B41994 Offset: 0x4B41994 VA: 0x4B41994
	public byte AirdropInteractType2CSTeamGoalPathType(GKECLCBKHEJ type) { }

	// RVA: 0x4B41A10 Offset: 0x4B41A10 VA: 0x4B41A10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InGameTeamGoalPathConfigDataItem // TypeDefIndex: 11583
{

	// Fields
	public int ZoneIndex; // 0x10
	public int TeamIndex; // 0x14
	public List<Vector3> Position; // 0x18

	// Methods

	// RVA: 0x4B40AB0 Offset: 0x4B40AB0 VA: 0x4B40AB0
	public void .ctor() { }
}
