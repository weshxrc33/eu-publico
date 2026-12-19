// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KeyValueData : CSVBaseData // TypeDefIndex: 11611
{

	// Fields
	public string Name; // 0x10
	public object Value; // 0x18
	public static string[] Header; // 0x0

	// Methods

	// RVA: 0x4CA81F4 Offset: 0x4CA81F4 VA: 0x4CA81F4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CA8264 Offset: 0x4CA8264 VA: 0x4CA8264 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CA8744 Offset: 0x4CA8744 VA: 0x4CA8744
	protected void ParseValue(string varType, string varValueStr, out object varValue) { }

	// RVA: 0x4CA8D28 Offset: 0x4CA8D28 VA: 0x4CA8D28
	public void .ctor() { }

	// RVA: 0x4CA8DB0 Offset: 0x4CA8DB0 VA: 0x4CA8DB0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CA8DFC Offset: 0x4CA8DFC VA: 0x4CA8DFC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
