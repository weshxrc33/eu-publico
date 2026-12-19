// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VeteranSurvey : CSVBaseData, IGetId // TypeDefIndex: 12018
{

	// Fields
	public string SurveyLink; // 0x10
	public string Text; // 0x18
	public uint Day; // 0x20

	// Methods

	// RVA: 0x50E5100 Offset: 0x50E5100 VA: 0x50E5100 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50E515C Offset: 0x50E515C VA: 0x50E515C Slot: 14
	public uint GetId() { }

	// RVA: 0x50E51B4 Offset: 0x50E51B4 VA: 0x50E51B4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50E520C Offset: 0x50E520C VA: 0x50E520C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50E5264 Offset: 0x50E5264 VA: 0x50E5264 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50E5338 Offset: 0x50E5338 VA: 0x50E5338
	public void .ctor() { }

	// RVA: 0x50E53C0 Offset: 0x50E53C0 VA: 0x50E53C0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50E540C Offset: 0x50E540C VA: 0x50E540C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50E5414 Offset: 0x50E5414 VA: 0x50E5414
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50E541C Offset: 0x50E541C VA: 0x50E541C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
