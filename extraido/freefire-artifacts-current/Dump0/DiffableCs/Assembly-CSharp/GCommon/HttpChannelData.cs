// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class HttpChannelData : CSVBaseData, IGetId // TypeDefIndex: 38590
{

	// Fields
	public uint id; // 0x10
	public string cmd; // 0x18
	public HttpManager.EHttpChannel channel; // 0x20

	// Methods

	// RVA: 0x70E044C Offset: 0x70E044C VA: 0x70E044C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x70E0458 Offset: 0x70E0458 VA: 0x70E0458 Slot: 14
	public uint GetId() { }

	// RVA: 0x70E0460 Offset: 0x70E0460 VA: 0x70E0460 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x70E0468 Offset: 0x70E0468 VA: 0x70E0468 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x70E0470 Offset: 0x70E0470 VA: 0x70E0470 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x70E0504 Offset: 0x70E0504 VA: 0x70E0504
	public void .ctor() { }
}
