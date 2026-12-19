// Dll : Assembly-CSharp.dll
// Namespace: 
public class SeasonReplayDestinyWeaponData : CSVBaseData // TypeDefIndex: 28
{

	// Fields
	public uint WeaponType; // 0x10
	public Vector3 Position1; // 0x14
	public Vector3 Rotation1; // 0x20
	public Vector3 Scale1; // 0x2C
	public Vector3 Position2; // 0x38
	public Vector3 Rotation2; // 0x44
	public Vector3 Scale2; // 0x50
	public Vector3 Position3; // 0x5C
	public Vector3 Rotation3; // 0x68
	public Vector3 Scale3; // 0x74
	public const uint TypeOthers = 99;

	// Methods

	// RVA: 0x153BCC0 Offset: 0x153BCC0 VA: 0x153BCC0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153BCCC Offset: 0x153BCCC VA: 0x153BCCC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153BF28 Offset: 0x153BF28 VA: 0x153BF28
	private Vector3 GetVector3(string fieldName, string[] headers, string[] values, char InSplitChar = ';') { }

	// RVA: 0x153BFE0 Offset: 0x153BFE0 VA: 0x153BFE0
	public void .ctor() { }
}
