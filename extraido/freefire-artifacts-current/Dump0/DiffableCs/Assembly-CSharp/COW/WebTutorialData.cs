// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WebTutorialData : CsvDataIndexedReading // TypeDefIndex: 12061
{

	// Fields
	public string Region; // 0x10
	public string WebLink; // 0x18
	public int Type; // 0x20
	public int SubType; // 0x24
	public int MatchType; // 0x28
	public int ShowInNewVersion; // 0x2C

	// Methods

	// RVA: 0x51A5F04 Offset: 0x51A5F04 VA: 0x51A5F04 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A5F84 Offset: 0x51A5F84 VA: 0x51A5F84 Slot: 10
	public override string[] GetHeadColNames() { }

	// RVA: 0x51A614C Offset: 0x51A614C VA: 0x51A614C Slot: 11
	public override void ParseData(IIndexString ss, int[] index) { }

	// RVA: 0x51A656C Offset: 0x51A656C VA: 0x51A656C
	public void .ctor() { }

	// RVA: 0x51A6574 Offset: 0x51A6574 VA: 0x51A6574
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A65C0 Offset: 0x51A65C0 VA: 0x51A65C0
	public string[] <>iFixBaseProxy_GetHeadColNames() { }

	// RVA: 0x51A65C8 Offset: 0x51A65C8 VA: 0x51A65C8
	public void <>iFixBaseProxy_ParseData(IIndexString P0, int[] P1) { }
}
