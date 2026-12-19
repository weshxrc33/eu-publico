// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MusicRhythmData : CSVBaseData // TypeDefIndex: 11695
{

	// Fields
	public string Category; // 0x10
	public ResourceID MusicID; // 0x18
	public float TailDuration; // 0x1C
	public float IntroDuration; // 0x20
	public int BeatsPerBar; // 0x24
	public float Tempo; // 0x28
	public float Volume; // 0x2C
	public bool Loop; // 0x30

	// Methods

	// RVA: 0x4DDB7D8 Offset: 0x4DDB7D8 VA: 0x4DDB7D8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDB880 Offset: 0x4DDB880 VA: 0x4DDB880 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDBA44 Offset: 0x4DDBA44 VA: 0x4DDBA44
	public void .ctor() { }

	// RVA: 0x4DDBACC Offset: 0x4DDBACC VA: 0x4DDBACC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDBB18 Offset: 0x4DDBB18 VA: 0x4DDBB18
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
