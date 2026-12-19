// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIClientData : CSVBaseData // TypeDefIndex: 11227
{

	// Fields
	public int ID; // 0x10
	public ResourceID InGameModel; // 0x14
	public float BaseWalkSpeed; // 0x18
	public float BaseRunSpeed; // 0x1C
	public ResourceID[] TransformLevelModels; // 0x20
	public string AIName; // 0x28

	// Methods

	// RVA: 0x43E1328 Offset: 0x43E1328 VA: 0x43E1328 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E1384 Offset: 0x43E1384 VA: 0x43E1384 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43E1624 Offset: 0x43E1624 VA: 0x43E1624
	public void .ctor() { }

	// RVA: 0x43E16AC Offset: 0x43E16AC VA: 0x43E16AC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E16F8 Offset: 0x43E16F8 VA: 0x43E16F8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
