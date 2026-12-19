// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class ActiveSkillData : CSVBaseData // TypeDefIndex: 11220
{

	// Fields
	[CompilerGenerated]
	private uint <SkillID>k__BackingField; // 0x10
	[CompilerGenerated]
	private float <CastingTime>k__BackingField; // 0x14
	private float[] m_KeepingTimes; // 0x18
	[CompilerGenerated]
	private float <PreStopTime>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <CanInterrupt>k__BackingField; // 0x24
	[CompilerGenerated]
	private string <ConflictSkillTypes>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <KeepAlways>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <CancelSkillDelayTime>k__BackingField; // 0x34
	[CompilerGenerated]
	private float <DragButton>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <ContinuousCDtime>k__BackingField; // 0x3C
	[CompilerGenerated]
	private uint <MaxRetriggerTimes>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <AreaIndicatorRadius>k__BackingField; // 0x44
	[CompilerGenerated]
	private float <AreaIndicatorXAngle>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <SkillHUDButtonHint>k__BackingField; // 0x50
	[CompilerGenerated]
	private uint <CallObjectDataID>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <CDTime>k__BackingField; // 0x5C
	public float RefreshCdConditionTimeLimit; // 0x60
	public float AutoStartCdDuration; // 0x64
	private List<float> m_RetriggerCD; // 0x68
	public ResourceID CastAnimMaleResID; // 0x70
	public ResourceID CastAnimFemaleResID; // 0x74
	public ResourceID CastCameraAnimResID; // 0x78
	private ActiveSkillJsonData m_JsonData; // 0x80
	private ActiveSkillData.AfterParseDataContext context; // 0x88

	// Properties
	public uint SkillID { get; set; }
	public float CastingTime { get; set; }
	public float PreStopTime { get; set; }
	public int PhaseCount { get; }
	public bool CanInterrupt { get; set; }
	public string ConflictSkillTypes { get; set; }
	public bool KeepAlways { get; set; }
	public float CancelSkillDelayTime { get; set; }
	public float DragButton { get; set; }
	public float ContinuousCDtime { get; set; }
	public uint MaxRetriggerTimes { get; set; }
	public float AreaIndicatorRadius { get; set; }
	public float AreaIndicatorXAngle { get; set; }
	public string SkillHUDButtonHint { get; set; }
	public uint CallObjectDataID { get; set; }
	public float CDTime { get; set; }
	public ActiveSkillJsonData JsonData { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x42E3FAC Offset: 0x42E3FAC VA: 0x42E3FAC
	public uint get_SkillID() { }

	[CompilerGenerated]
	// RVA: 0x42E3FB4 Offset: 0x42E3FB4 VA: 0x42E3FB4
	private void set_SkillID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x42E3FBC Offset: 0x42E3FBC VA: 0x42E3FBC
	public float get_CastingTime() { }

	[CompilerGenerated]
	// RVA: 0x42E3FC4 Offset: 0x42E3FC4 VA: 0x42E3FC4
	private void set_CastingTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x42E3FCC Offset: 0x42E3FCC VA: 0x42E3FCC
	public float get_PreStopTime() { }

	[CompilerGenerated]
	// RVA: 0x42E3FD4 Offset: 0x42E3FD4 VA: 0x42E3FD4
	private void set_PreStopTime(float value) { }

	// RVA: 0x42E3FDC Offset: 0x42E3FDC VA: 0x42E3FDC
	public int get_PhaseCount() { }

	[CompilerGenerated]
	// RVA: 0x42E403C Offset: 0x42E403C VA: 0x42E403C
	public bool get_CanInterrupt() { }

	[CompilerGenerated]
	// RVA: 0x42E4044 Offset: 0x42E4044 VA: 0x42E4044
	private void set_CanInterrupt(bool value) { }

	[CompilerGenerated]
	// RVA: 0x42E404C Offset: 0x42E404C VA: 0x42E404C
	public string get_ConflictSkillTypes() { }

	[CompilerGenerated]
	// RVA: 0x42E4054 Offset: 0x42E4054 VA: 0x42E4054
	private void set_ConflictSkillTypes(string value) { }

	[CompilerGenerated]
	// RVA: 0x42E405C Offset: 0x42E405C VA: 0x42E405C
	public bool get_KeepAlways() { }

	[CompilerGenerated]
	// RVA: 0x42E4064 Offset: 0x42E4064 VA: 0x42E4064
	private void set_KeepAlways(bool value) { }

	[CompilerGenerated]
	// RVA: 0x42E406C Offset: 0x42E406C VA: 0x42E406C
	public float get_CancelSkillDelayTime() { }

	[CompilerGenerated]
	// RVA: 0x42E4074 Offset: 0x42E4074 VA: 0x42E4074
	private void set_CancelSkillDelayTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x42E407C Offset: 0x42E407C VA: 0x42E407C
	public float get_DragButton() { }

	[CompilerGenerated]
	// RVA: 0x42E4084 Offset: 0x42E4084 VA: 0x42E4084
	private void set_DragButton(float value) { }

	[CompilerGenerated]
	// RVA: 0x42E408C Offset: 0x42E408C VA: 0x42E408C
	public float get_ContinuousCDtime() { }

	[CompilerGenerated]
	// RVA: 0x42E4094 Offset: 0x42E4094 VA: 0x42E4094
	public void set_ContinuousCDtime(float value) { }

	[CompilerGenerated]
	// RVA: 0x42E409C Offset: 0x42E409C VA: 0x42E409C
	public void set_MaxRetriggerTimes(uint value) { }

	[CompilerGenerated]
	// RVA: 0x42E40A4 Offset: 0x42E40A4 VA: 0x42E40A4
	public uint get_MaxRetriggerTimes() { }

	[CompilerGenerated]
	// RVA: 0x42E40AC Offset: 0x42E40AC VA: 0x42E40AC
	public float get_AreaIndicatorRadius() { }

	[CompilerGenerated]
	// RVA: 0x42E40B4 Offset: 0x42E40B4 VA: 0x42E40B4
	public void set_AreaIndicatorRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x42E40BC Offset: 0x42E40BC VA: 0x42E40BC
	public float get_AreaIndicatorXAngle() { }

	[CompilerGenerated]
	// RVA: 0x42E40C4 Offset: 0x42E40C4 VA: 0x42E40C4
	public void set_AreaIndicatorXAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x42E40CC Offset: 0x42E40CC VA: 0x42E40CC
	public string get_SkillHUDButtonHint() { }

	[CompilerGenerated]
	// RVA: 0x42E40D4 Offset: 0x42E40D4 VA: 0x42E40D4
	public void set_SkillHUDButtonHint(string value) { }

	[CompilerGenerated]
	// RVA: 0x42E40DC Offset: 0x42E40DC VA: 0x42E40DC
	public uint get_CallObjectDataID() { }

	[CompilerGenerated]
	// RVA: 0x42E40E4 Offset: 0x42E40E4 VA: 0x42E40E4
	public void set_CallObjectDataID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x42E40EC Offset: 0x42E40EC VA: 0x42E40EC
	public float get_CDTime() { }

	[CompilerGenerated]
	// RVA: 0x42E40F4 Offset: 0x42E40F4 VA: 0x42E40F4
	public void set_CDTime(float value) { }

	// RVA: 0x42E40FC Offset: 0x42E40FC VA: 0x42E40FC
	public float GetRetriggerCD(int retriggerTimes) { }

	// RVA: 0x42E41CC Offset: 0x42E41CC VA: 0x42E41CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E4240 Offset: 0x42E4240 VA: 0x42E4240
	public float GetKeepingTime(int phase) { }

	// RVA: 0x42E42C0 Offset: 0x42E42C0 VA: 0x42E42C0
	public float GetMaxKeepingTime() { }

	// RVA: 0x42E4348 Offset: 0x42E4348 VA: 0x42E4348
	public float GetTotalKeepingTime() { }

	// RVA: 0x42E4440 Offset: 0x42E4440 VA: 0x42E4440
	public ActiveSkillJsonData get_JsonData() { }

	// RVA: 0x42E4498 Offset: 0x42E4498 VA: 0x42E4498 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x42E455C Offset: 0x42E455C VA: 0x42E455C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x42E4CE4 Offset: 0x42E4CE4 VA: 0x42E4CE4
	public ActiveSkillData DeepClone() { }

	// RVA: 0x42E4F6C Offset: 0x42E4F6C VA: 0x42E4F6C
	public void .ctor() { }

	// RVA: 0x42E5024 Offset: 0x42E5024 VA: 0x42E5024
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E5070 Offset: 0x42E5070 VA: 0x42E5070
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x42E5078 Offset: 0x42E5078 VA: 0x42E5078
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AfterParseDataContext // TypeDefIndex: 11219
{

	// Fields
	public string[] ActiveSkillTableHeader; // 0x10

	// Methods

	// RVA: 0x42E4CDC Offset: 0x42E4CDC VA: 0x42E4CDC
	public void .ctor() { }
}
