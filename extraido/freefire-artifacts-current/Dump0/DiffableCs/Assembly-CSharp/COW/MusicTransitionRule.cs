// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MusicTransitionRule : CSVBaseData // TypeDefIndex: 11696
{

	// Fields
	public string SourceCategory; // 0x10
	public string ExitPosition; // 0x18
	public string EnterPosition; // 0x20
	public string TargetCategory; // 0x28
	public float FadeInTime; // 0x30
	public float FadeOutTime; // 0x34
	public ResourceID Segment; // 0x38
	public uint ID; // 0x3C
	public ResourceID TargetMusicID; // 0x40
	public ResourceID SourceMusicID; // 0x44
	public float ExitOffset; // 0x48
	public float EnterOffset; // 0x4C

	// Methods

	// RVA: 0x4DDBB20 Offset: 0x4DDBB20 VA: 0x4DDBB20 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDBB7C Offset: 0x4DDBB7C VA: 0x4DDBB7C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDBDE8 Offset: 0x4DDBDE8 VA: 0x4DDBDE8
	public void .ctor() { }

	// RVA: 0x4DDBE70 Offset: 0x4DDBE70 VA: 0x4DDBE70
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDBEBC Offset: 0x4DDBEBC VA: 0x4DDBEBC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
