// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AchievementData : CSVBaseData // TypeDefIndex: 11210
{

	// Fields
	public int ID; // 0x10
	private string m_Description; // 0x18
	public ResourceID PictureRes; // 0x20
	public int Priority; // 0x24
	public int Param; // 0x28

	// Properties
	public string Description { get; }

	// Methods

	// RVA: 0x42E30A8 Offset: 0x42E30A8 VA: 0x42E30A8
	public string get_Description() { }

	// RVA: 0x42E3288 Offset: 0x42E3288 VA: 0x42E3288 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E32E4 Offset: 0x42E32E4 VA: 0x42E32E4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x42E35C0 Offset: 0x42E35C0 VA: 0x42E35C0
	public void .ctor() { }

	// RVA: 0x42E3648 Offset: 0x42E3648 VA: 0x42E3648
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E3694 Offset: 0x42E3694 VA: 0x42E3694
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
