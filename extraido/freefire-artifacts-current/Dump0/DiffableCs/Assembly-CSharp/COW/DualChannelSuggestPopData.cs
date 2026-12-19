// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DualChannelSuggestPopData : CSVBaseData // TypeDefIndex: 11441
{

	// Fields
	public string Region; // 0x10
	public bool CanOpen; // 0x18
	public int MaxPingTimes; // 0x1C
	public int AveragePing; // 0x20
	public int Duration; // 0x24

	// Methods

	// RVA: 0x48802B0 Offset: 0x48802B0 VA: 0x48802B0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4880320 Offset: 0x4880320 VA: 0x4880320 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x48804EC Offset: 0x48804EC VA: 0x48804EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x48805F4 Offset: 0x48805F4 VA: 0x48805F4
	public void .ctor() { }

	// RVA: 0x488067C Offset: 0x488067C VA: 0x488067C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x48806C8 Offset: 0x48806C8 VA: 0x48806C8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x48806D0 Offset: 0x48806D0 VA: 0x48806D0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
