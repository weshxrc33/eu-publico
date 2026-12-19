// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchReviewParamData : CSVBaseData, IGetId // TypeDefIndex: 11684
{

	// Fields
	public uint UnlockRank; // 0x10
	public float GuideMaxTimePerDay; // 0x14
	public float GuideMinRankIngame; // 0x18
	public float GuideMinTime; // 0x1C
	public float KillNodeMergeTime; // 0x20
	public float KillNodeMergeRange; // 0x24
	public float PlaySpeed; // 0x28
	public float AutoScaleSwitchTime; // 0x2C
	public float MaxScaleRate; // 0x30
	public float AutoScaleStopThreshold; // 0x34
	public float AutoScaleThreshold; // 0x38
	public float AutoScaleSafeMargin; // 0x3C
	public float AutoScaleCheckTime; // 0x40
	public float GroupRadius; // 0x44
	public uint MinNeighborInRadius; // 0x48
	public uint LogIntegrateTime; // 0x4C
	public float SemiAIRandomRadius; // 0x50
	public float AIHideDistance; // 0x54
	public uint FullAIThreshold; // 0x58
	public float HeatMapPosTimeInterval; // 0x5C
	public float PrecisePosTimeInterval; // 0x60
	public float PrecisePosDistance; // 0x64
	public float PosCheckMinDistance; // 0x68
	public float PosCheckTimeInterval; // 0x6C
	public float PlaySlowSpeedTime; // 0x70
	public float SpeedSwitchTime; // 0x74
	public float PlaySlowSpeed; // 0x78
	public bool IsHiddenAfterDeath; // 0x7C
	public bool IsTeammatesKillShow; // 0x7D

	// Methods

	// RVA: 0x4DD9118 Offset: 0x4DD9118 VA: 0x4DD9118 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DD9174 Offset: 0x4DD9174 VA: 0x4DD9174 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DD91CC Offset: 0x4DD91CC VA: 0x4DD91CC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DD9224 Offset: 0x4DD9224 VA: 0x4DD9224 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DD927C Offset: 0x4DD927C VA: 0x4DD927C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DD9674 Offset: 0x4DD9674 VA: 0x4DD9674
	public void .ctor() { }

	// RVA: 0x4DD96FC Offset: 0x4DD96FC VA: 0x4DD96FC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DD9748 Offset: 0x4DD9748 VA: 0x4DD9748
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DD9750 Offset: 0x4DD9750 VA: 0x4DD9750
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DD9758 Offset: 0x4DD9758 VA: 0x4DD9758
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
