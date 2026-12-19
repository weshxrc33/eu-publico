// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopMatchmakingSuccessRateData : CSVBaseData, IGetId // TypeDefIndex: 12110
{

	// Fields
	public uint id; // 0x10
	public float MaxHotRatio; // 0x14
	public float MinHotRatio; // 0x18
	public uint SuccessRate; // 0x1C

	// Methods

	// RVA: 0x533A100 Offset: 0x533A100 VA: 0x533A100 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533A15C Offset: 0x533A15C VA: 0x533A15C Slot: 14
	public uint GetId() { }

	// RVA: 0x533A1B4 Offset: 0x533A1B4 VA: 0x533A1B4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x533A20C Offset: 0x533A20C VA: 0x533A20C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x533A264 Offset: 0x533A264 VA: 0x533A264 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x533A344 Offset: 0x533A344 VA: 0x533A344
	public void .ctor() { }

	// RVA: 0x533A3CC Offset: 0x533A3CC VA: 0x533A3CC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533A418 Offset: 0x533A418 VA: 0x533A418
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x533A420 Offset: 0x533A420 VA: 0x533A420
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x533A428 Offset: 0x533A428 VA: 0x533A428
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
