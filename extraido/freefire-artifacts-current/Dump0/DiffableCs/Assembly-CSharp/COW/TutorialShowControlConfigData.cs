// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialShowControlConfigData : CSVBaseData, IGetId // TypeDefIndex: 11952
{

	// Fields
	public string PlayerHP; // 0x10
	public string BotDamage; // 0x18
	public uint[] VoiceID; // 0x20
	public string TargetKey; // 0x28
	public int GroupId; // 0x30
	public uint StepID; // 0x34
	public bool IsGroupSkip; // 0x38

	// Methods

	// RVA: 0x50D69A0 Offset: 0x50D69A0 VA: 0x50D69A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D69FC Offset: 0x50D69FC VA: 0x50D69FC Slot: 14
	public uint GetId() { }

	// RVA: 0x50D6A54 Offset: 0x50D6A54 VA: 0x50D6A54 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D6AAC Offset: 0x50D6AAC VA: 0x50D6AAC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D6B04 Offset: 0x50D6B04 VA: 0x50D6B04 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D6C60 Offset: 0x50D6C60 VA: 0x50D6C60
	public void .ctor() { }

	// RVA: 0x50D6CE8 Offset: 0x50D6CE8 VA: 0x50D6CE8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D6D34 Offset: 0x50D6D34 VA: 0x50D6D34
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D6D3C Offset: 0x50D6D3C VA: 0x50D6D3C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D6D44 Offset: 0x50D6D44 VA: 0x50D6D44
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
