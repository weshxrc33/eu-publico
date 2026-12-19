// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SoundIDData : CSVBaseData, IGetId // TypeDefIndex: 11903
{

	// Fields
	public ResourceID SoundID; // 0x10
	public float Volume; // 0x14
	public ESoundType Type; // 0x18
	public ResourceID ThreeDSetting; // 0x1C
	public int Bus; // 0x20
	public static readonly Dictionary<int, ResourceID> m_ThreeDSettingMappingDict; // 0x0
	public static readonly Dictionary<int, int> m_BusMappingDict; // 0x8

	// Methods

	// RVA: 0x5019998 Offset: 0x5019998 VA: 0x5019998 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x5019E8C Offset: 0x5019E8C VA: 0x5019E8C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5019D40 Offset: 0x5019D40 VA: 0x5019D40
	private int ReadBus(string fieldName, string[] headers, string[] values) { }

	// RVA: 0x5019BAC Offset: 0x5019BAC VA: 0x5019BAC
	private ResourceID ReadThreeDSetting(string fieldName, string[] headers, string[] values) { }

	// RVA: 0x5019F34 Offset: 0x5019F34 VA: 0x5019F34 Slot: 14
	public uint GetId() { }

	// RVA: 0x5019FD8 Offset: 0x5019FD8 VA: 0x5019FD8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501A07C Offset: 0x501A07C VA: 0x501A07C
	public void .ctor() { }

	// RVA: 0x501A104 Offset: 0x501A104 VA: 0x501A104
	private static void .cctor() { }

	// RVA: 0x501A5D4 Offset: 0x501A5D4 VA: 0x501A5D4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x501A5DC Offset: 0x501A5DC VA: 0x501A5DC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501A628 Offset: 0x501A628 VA: 0x501A628
	public uint <>iFixBaseProxy_GetUIntKey() { }
}
