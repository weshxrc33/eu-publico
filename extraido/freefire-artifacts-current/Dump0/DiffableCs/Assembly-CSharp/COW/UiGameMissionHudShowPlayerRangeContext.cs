// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiGameMissionHudShowPlayerRangeContext : IEventContext // TypeDefIndex: 12490
{

	// Fields
	public readonly uint WantedMissionID; // 0x10
	public readonly HMGPJFPFGNN WantedPlayerID; // 0x18
	public readonly Vector3 WantedDeltaPosition; // 0x30
	public readonly float RefreshCD; // 0x3C
	public readonly uint MissionID; // 0x40

	// Methods

	// RVA: 0x540AA2C Offset: 0x540AA2C VA: 0x540AA2C
	public void .ctor() { }

	// RVA: 0x540AA64 Offset: 0x540AA64 VA: 0x540AA64
	public void .ctor(uint wantedMissionID) { }

	// RVA: 0x540AAA0 Offset: 0x540AAA0 VA: 0x540AAA0
	public void .ctor(uint wantedMissionID, HMGPJFPFGNN wantedPlayerID) { }

	// RVA: 0x540AAF0 Offset: 0x540AAF0 VA: 0x540AAF0
	public void .ctor(uint wantedMissionID, HMGPJFPFGNN wantedPlayerID, Vector3 wantedDeltaPosition) { }

	// RVA: 0x540AB60 Offset: 0x540AB60 VA: 0x540AB60
	public void .ctor(uint wantedMissionID, HMGPJFPFGNN wantedPlayerID, Vector3 wantedDeltaPosition, float refreshCD) { }

	// RVA: 0x540ABD4 Offset: 0x540ABD4 VA: 0x540ABD4
	public void .ctor(uint wantedMissionID, HMGPJFPFGNN wantedPlayerID, Vector3 wantedDeltaPosition, float refreshCD, uint missionID) { }
}
