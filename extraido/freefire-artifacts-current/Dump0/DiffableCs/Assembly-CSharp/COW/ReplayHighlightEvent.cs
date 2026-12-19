// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class ReplayHighlightEvent : IEventContext // TypeDefIndex: 13582
{

	// Fields
	public const float INVALID_KILL_TIME = -1;
	public uint EventID; // 0x10
	public uint PlayerID; // 0x14
	public float StartTime; // 0x18
	public float EndTime; // 0x1C
	public int WeaponDataID; // 0x20
	public float TriggerPoint; // 0x24
	public uint Score; // 0x28
	public Vector3 Position; // 0x2C
	public uint HeadShotKillCnt; // 0x38
	public uint HeadShotKillCntNow; // 0x3C
	public uint ConsecutiveKillCnt; // 0x40
	public uint CSRound; // 0x44
	public uint FinalHighlightIndex; // 0x48
	public uint serial; // 0x4C
	public float FirstKillTriggerTime; // 0x50
	public float LastKillTriggerTime; // 0x54
	public List<ReplayHighlightEventPeriod> HighlightEventPeriods; // 0x58

	// Methods

	// RVA: 0x61A6230 Offset: 0x61A6230 VA: 0x61A6230
	public ReplayHighlightEvent Clone() { }

	// RVA: 0x61A6638 Offset: 0x61A6638 VA: 0x61A6638
	public float GetDelay(float point) { }

	// RVA: 0x61A6710 Offset: 0x61A6710 VA: 0x61A6710
	public List<float> GetDelays(float point) { }

	// RVA: 0x61A6A70 Offset: 0x61A6A70 VA: 0x61A6A70
	public string GetLogString() { }

	// RVA: 0x61A6538 Offset: 0x61A6538 VA: 0x61A6538
	public void .ctor() { }
}
