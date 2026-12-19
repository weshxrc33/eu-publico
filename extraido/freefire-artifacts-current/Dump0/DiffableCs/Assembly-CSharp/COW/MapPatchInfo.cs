// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapPatchInfo // TypeDefIndex: 14383
{

	// Fields
	public int Version; // 0x10
	[CompilerGenerated]
	private int <StreamPatchLightmapNum>k__BackingField; // 0x14
	[CompilerGenerated]
	private int <NotInStreamerLightmapNum>k__BackingField; // 0x18
	[CompilerGenerated]
	private NotInStreamerLightmaps <NotInStreamerLm>k__BackingField; // 0x20
	[CompilerGenerated]
	private List<NotInStreamerData> <NotInStreamerObjToModify>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<NonstreamData> <AddedNonstreamObj>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<string> <RemovedNonstreamObj>k__BackingField; // 0x38

	// Properties
	public int StreamPatchLightmapNum { get; set; }
	public int NotInStreamerLightmapNum { get; set; }
	public NotInStreamerLightmaps NotInStreamerLm { get; set; }
	public List<NotInStreamerData> NotInStreamerObjToModify { get; set; }
	public List<NonstreamData> AddedNonstreamObj { get; set; }
	public List<string> RemovedNonstreamObj { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x15C9ECC Offset: 0x15C9ECC VA: 0x15C9ECC
	public int get_StreamPatchLightmapNum() { }

	[CompilerGenerated]
	// RVA: 0x15C9ED4 Offset: 0x15C9ED4 VA: 0x15C9ED4
	private void set_StreamPatchLightmapNum(int value) { }

	[CompilerGenerated]
	// RVA: 0x15C9EDC Offset: 0x15C9EDC VA: 0x15C9EDC
	public int get_NotInStreamerLightmapNum() { }

	[CompilerGenerated]
	// RVA: 0x15C9EE4 Offset: 0x15C9EE4 VA: 0x15C9EE4
	private void set_NotInStreamerLightmapNum(int value) { }

	[CompilerGenerated]
	// RVA: 0x15C9EEC Offset: 0x15C9EEC VA: 0x15C9EEC
	public NotInStreamerLightmaps get_NotInStreamerLm() { }

	[CompilerGenerated]
	// RVA: 0x15C9EF4 Offset: 0x15C9EF4 VA: 0x15C9EF4
	private void set_NotInStreamerLm(NotInStreamerLightmaps value) { }

	[CompilerGenerated]
	// RVA: 0x15C9EFC Offset: 0x15C9EFC VA: 0x15C9EFC
	public List<NotInStreamerData> get_NotInStreamerObjToModify() { }

	[CompilerGenerated]
	// RVA: 0x15C9F04 Offset: 0x15C9F04 VA: 0x15C9F04
	private void set_NotInStreamerObjToModify(List<NotInStreamerData> value) { }

	[CompilerGenerated]
	// RVA: 0x15C9F0C Offset: 0x15C9F0C VA: 0x15C9F0C
	public List<NonstreamData> get_AddedNonstreamObj() { }

	[CompilerGenerated]
	// RVA: 0x15C9F14 Offset: 0x15C9F14 VA: 0x15C9F14
	private void set_AddedNonstreamObj(List<NonstreamData> value) { }

	[CompilerGenerated]
	// RVA: 0x15C9F1C Offset: 0x15C9F1C VA: 0x15C9F1C
	public List<string> get_RemovedNonstreamObj() { }

	[CompilerGenerated]
	// RVA: 0x15C9F24 Offset: 0x15C9F24 VA: 0x15C9F24
	private void set_RemovedNonstreamObj(List<string> value) { }

	// RVA: 0x15C9F2C Offset: 0x15C9F2C VA: 0x15C9F2C
	public void Deserialize(string bytePath, AssetBundle abScene) { }

	// RVA: 0x15CAF68 Offset: 0x15CAF68 VA: 0x15CAF68
	public void .ctor() { }
}
