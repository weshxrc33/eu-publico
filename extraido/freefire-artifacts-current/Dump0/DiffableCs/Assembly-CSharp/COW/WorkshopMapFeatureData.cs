// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopMapFeatureData : CSVBaseData, IGetId // TypeDefIndex: 12106
{

	// Fields
	public uint FeatureID; // 0x10
	public uint ParamID; // 0x14
	public string ParamName; // 0x18
	public string FeatureValue; // 0x20
	public bool IsOpened; // 0x28
	private static Dictionary<uint, UGCRoomParamsItem> m_UGCRoomParams; // 0x0

	// Properties
	public DCJIINBALOC ValueType { get; }

	// Methods

	// RVA: 0x5339230 Offset: 0x5339230 VA: 0x5339230
	public DCJIINBALOC get_ValueType() { }

	// RVA: 0x5339330 Offset: 0x5339330 VA: 0x5339330 Slot: 14
	public uint GetId() { }

	// RVA: 0x5339388 Offset: 0x5339388 VA: 0x5339388 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x53393E4 Offset: 0x53393E4 VA: 0x53393E4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x53395BC Offset: 0x53395BC VA: 0x53395BC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x53396D0 Offset: 0x53396D0 VA: 0x53396D0
	public bool IsEqual(ModeVariable variable) { }

	// RVA: 0x5339914 Offset: 0x5339914 VA: 0x5339914
	public void .ctor() { }

	// RVA: 0x533999C Offset: 0x533999C VA: 0x533999C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x53399E8 Offset: 0x53399E8 VA: 0x53399E8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x53399F0 Offset: 0x53399F0 VA: 0x53399F0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
