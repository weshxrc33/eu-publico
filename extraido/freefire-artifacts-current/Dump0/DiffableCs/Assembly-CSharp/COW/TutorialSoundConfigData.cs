// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TutorialSoundConfigData : CSVBaseData, IGetId // TypeDefIndex: 11953
{

	// Fields
	public uint ID; // 0x10
	public string VoiceResource; // 0x18
	public string[] UseENVoiceLang; // 0x20

	// Methods

	// RVA: 0x50D6D4C Offset: 0x50D6D4C VA: 0x50D6D4C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D6DA8 Offset: 0x50D6DA8 VA: 0x50D6DA8 Slot: 14
	public uint GetId() { }

	// RVA: 0x50D6E00 Offset: 0x50D6E00 VA: 0x50D6E00 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D6E58 Offset: 0x50D6E58 VA: 0x50D6E58 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D6EB0 Offset: 0x50D6EB0 VA: 0x50D6EB0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D6F78 Offset: 0x50D6F78 VA: 0x50D6F78
	public void .ctor() { }

	// RVA: 0x50D7000 Offset: 0x50D7000 VA: 0x50D7000
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D704C Offset: 0x50D704C VA: 0x50D704C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D7054 Offset: 0x50D7054 VA: 0x50D7054
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D705C Offset: 0x50D705C VA: 0x50D705C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
