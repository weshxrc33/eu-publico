// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopSceneData : CSVBaseData // TypeDefIndex: 12127
{

	// Fields
	public uint SceneID; // 0x10
	public float BoundaryMaxX; // 0x14
	public float BoundaryMinX; // 0x18
	public float BoundaryMaxY; // 0x1C
	public float BoundaryMinY; // 0x20
	public float BoundaryMaxZ; // 0x24
	public float BoundaryMinZ; // 0x28
	public float HeightLimit; // 0x2C
	public float MoveStep; // 0x30
	public ResourceID WorkShopMap; // 0x34
	public ResourceID WorkShopMiniMap; // 0x38
	public ResourceID FloorPlane; // 0x3C
	public float GridWidth; // 0x40
	public float FloorOffset; // 0x44
	public float[] PlayerTransPos; // 0x48
	public float[] PlayerTransRot; // 0x50
	public float CamDefaultHeight; // 0x58
	public float YPosAdjust; // 0x5C
	public uint DynGridWidth; // 0x60
	public float[] EditAreaCenter; // 0x68
	public uint AdjustFloorPlaneStep; // 0x70
	public int AdjustFloorPlaneMin; // 0x74
	public int AdjustFloorPlaneMax; // 0x78
	public int AdjustFloorPlaneDefault; // 0x7C
	public int AllowObjectMaxHeight; // 0x80
	public int YMOVE_Max; // 0x84
	public bool EnableAreaEdit; // 0x88

	// Methods

	// RVA: 0x533D0E8 Offset: 0x533D0E8 VA: 0x533D0E8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533D144 Offset: 0x533D144 VA: 0x533D144 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x533D7CC Offset: 0x533D7CC VA: 0x533D7CC
	public void .ctor() { }

	// RVA: 0x533D854 Offset: 0x533D854 VA: 0x533D854
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533D8A0 Offset: 0x533D8A0 VA: 0x533D8A0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
