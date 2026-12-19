// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AgeVerifiedData : CsvDataIndexedReading // TypeDefIndex: 11224
{

	// Fields
	public string Country; // 0x10
	public uint Platform; // 0x18
	public uint Age; // 0x1C

	// Methods

	// RVA: 0x43E07D0 Offset: 0x43E07D0 VA: 0x43E07D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E0828 Offset: 0x43E0828 VA: 0x43E0828 Slot: 10
	public override string[] GetHeadColNames() { }

	// RVA: 0x43E0954 Offset: 0x43E0954 VA: 0x43E0954 Slot: 11
	public override void ParseData(IIndexString ss, int[] index) { }

	// RVA: 0x43E0BCC Offset: 0x43E0BCC VA: 0x43E0BCC
	public void .ctor() { }

	// RVA: 0x43E0BD4 Offset: 0x43E0BD4 VA: 0x43E0BD4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E0C20 Offset: 0x43E0C20 VA: 0x43E0C20
	public string[] <>iFixBaseProxy_GetHeadColNames() { }

	// RVA: 0x43E0C28 Offset: 0x43E0C28 VA: 0x43E0C28
	public void <>iFixBaseProxy_ParseData(IIndexString P0, int[] P1) { }
}
