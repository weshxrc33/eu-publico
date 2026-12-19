// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarSkillVoiceData : CSVBaseData, IGetId // TypeDefIndex: 11258
{

	// Fields
	public uint SkillID; // 0x10
	public float VolumeDecayEnemy; // 0x14
	public float VolumeDecaySelf; // 0x18
	public float VolumeDecayTeammate; // 0x1C
	public ResourceID AudioSource; // 0x20
	public ResourceID FemaleVoice; // 0x24
	public ResourceID MaleVoice; // 0x28
	public ResourceID FemaleVoiceDefault; // 0x2C
	public ResourceID MaleVoiceDefault; // 0x30
	public uint PlayStage; // 0x34
	public bool IsInTeam2DSfx; // 0x38

	// Methods

	// RVA: 0x43ED720 Offset: 0x43ED720 VA: 0x43ED720 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43ED77C Offset: 0x43ED77C VA: 0x43ED77C Slot: 14
	public uint GetId() { }

	// RVA: 0x43ED7D4 Offset: 0x43ED7D4 VA: 0x43ED7D4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43ED82C Offset: 0x43ED82C VA: 0x43ED82C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43ED884 Offset: 0x43ED884 VA: 0x43ED884 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43EDA9C Offset: 0x43EDA9C VA: 0x43EDA9C
	public void .ctor() { }

	// RVA: 0x43EDB24 Offset: 0x43EDB24 VA: 0x43EDB24
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43EDB70 Offset: 0x43EDB70 VA: 0x43EDB70
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43EDB78 Offset: 0x43EDB78 VA: 0x43EDB78
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43EDB80 Offset: 0x43EDB80 VA: 0x43EDB80
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
