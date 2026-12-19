// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IceWallSkinData : CSVBaseData // TypeDefIndex: 11538
{

	// Fields
	public uint skinid; // 0x10
	public ResourceID inGameRes; // 0x14
	public ResourceID previewgameRes; // 0x18
	public Vector3 HDLobbyPosition; // 0x1C
	public Vector3 HDLobbyScale; // 0x28
	public Vector3 HDLobbyAngle; // 0x34
	public Vector3 HDLobbyPreviewPosition; // 0x40
	public Vector3 HDLobbyPreviewScale; // 0x4C
	public Vector3 HDLobbyPreviewAngle; // 0x58

	// Methods

	// RVA: 0x49C2438 Offset: 0x49C2438 VA: 0x49C2438 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C2494 Offset: 0x49C2494 VA: 0x49C2494 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49C2BF8 Offset: 0x49C2BF8 VA: 0x49C2BF8
	public void .ctor() { }

	// RVA: 0x49C2DC0 Offset: 0x49C2DC0 VA: 0x49C2DC0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C2E0C Offset: 0x49C2E0C VA: 0x49C2E0C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
