// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameMissionPlayerRangeObject // TypeDefIndex: 24373
{

	// Fields
	private GameMissionPlayerRangeView m_View; // 0x10
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x18
	private uint m_GameMissionID; // 0x20
	private HMGPJFPFGNN m_WantedPlayerID; // 0x28
	private Vector3 m_WantedDeltaPosition; // 0x40
	private bool m_Recycled; // 0x4C
	private float m_CountDown; // 0x50
	private float m_RefreshCD; // 0x54
	private PBOCCFHCAPB m_Mission; // 0x58

	// Properties
	public uint WantedGameMissionID { get; }

	// Methods

	// RVA: 0x4383F34 Offset: 0x4383F34 VA: 0x4383F34
	public uint get_WantedGameMissionID() { }

	// RVA: 0x4383F94 Offset: 0x4383F94 VA: 0x4383F94
	public void OnUIInit(GameMissionPlayerRangeView view, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43841D4 Offset: 0x43841D4 VA: 0x43841D4
	public void OnUIDestroy() { }

	// RVA: 0x4384434 Offset: 0x4384434 VA: 0x4384434
	public void SetIconScale(Vector3 mapIconScale) { }

	// RVA: 0x438458C Offset: 0x438458C VA: 0x438458C
	public void SetRotation(Quaternion rotation) { }

	// RVA: 0x4384644 Offset: 0x4384644 VA: 0x4384644
	public void StartMission(uint missionID, HMGPJFPFGNN playerID, Vector3 deltaPos, float refreshCD, uint realMissionID, Vector3 mapIconScale) { }

	// RVA: 0x4384A68 Offset: 0x4384A68 VA: 0x4384A68
	public void UpdateMissionWantedPlayerPosition(float deltaTime) { }

	// RVA: 0x4384800 Offset: 0x4384800 VA: 0x4384800
	private void UpdateProgress() { }

	// RVA: 0x4384D8C Offset: 0x4384D8C VA: 0x4384D8C
	private void OnNeedWantedRangeChange(uint missionID, float scale) { }

	// RVA: 0x4384E40 Offset: 0x4384E40 VA: 0x4384E40
	private void OnPlayerIDChange(uint missionID, uint id1) { }

	// RVA: 0x4384F28 Offset: 0x4384F28 VA: 0x4384F28
	private void OnMissionEnd(uint missionID) { }

	// RVA: 0x4385150 Offset: 0x4385150 VA: 0x4385150
	public bool IsRecycled() { }

	// RVA: 0x43851B0 Offset: 0x43851B0 VA: 0x43851B0
	public void .ctor() { }
}
