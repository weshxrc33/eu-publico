// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistantAudioData : CSVBaseData // TypeDefIndex: 11241
{

	// Fields
	public string VoiceIDName; // 0x10
	public string Line; // 0x18
	public string Langsuffix; // 0x20
	public uint CharacterID; // 0x28
	public int TriggerType; // 0x2C
	public ResourceID VoiceID; // 0x30

	// Methods

	// RVA: 0x43E467C Offset: 0x43E467C VA: 0x43E467C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E4730 Offset: 0x43E4730 VA: 0x43E4730 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E4998 Offset: 0x43E4998 VA: 0x43E4998
	public void .ctor() { }

	// RVA: 0x43E4A20 Offset: 0x43E4A20 VA: 0x43E4A20
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E4A6C Offset: 0x43E4A6C VA: 0x43E4A6C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
