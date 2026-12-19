// Dll : Assembly-CSharp.dll
// Namespace: COW
public class OptionalDownloadLogSettingData : CSVBaseData // TypeDefIndex: 11722
{

	// Fields
	public uint ID; // 0x10
	public EResconfOptionalAbDataType Type; // 0x14
	public string Content; // 0x18

	// Methods

	// RVA: 0x4DE39BC Offset: 0x4DE39BC VA: 0x4DE39BC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DE3A18 Offset: 0x4DE3A18 VA: 0x4DE3A18 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DE3B9C Offset: 0x4DE3B9C VA: 0x4DE3B9C
	private EResconfOptionalAbDataType ReadResconfOptionalAbDataType(string fieldName, string[] headers, string[] values, int defaultValue = 0) { }

	// RVA: 0x4DE3C84 Offset: 0x4DE3C84 VA: 0x4DE3C84
	public void .ctor() { }

	// RVA: 0x4DE3D0C Offset: 0x4DE3D0C VA: 0x4DE3D0C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE3D58 Offset: 0x4DE3D58 VA: 0x4DE3D58
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
