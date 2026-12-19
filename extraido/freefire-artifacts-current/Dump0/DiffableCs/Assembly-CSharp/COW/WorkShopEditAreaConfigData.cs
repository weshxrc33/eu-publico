// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopEditAreaConfigData : CSVBaseData, IGetId // TypeDefIndex: 12092
{

	// Fields
	public uint AreaID; // 0x10
	public uint MapID; // 0x14
	public string AreaName; // 0x18
	public float[] AreaAxis; // 0x20
	public float BoundaryMaxX; // 0x28
	public float BoundaryMinX; // 0x2C
	public float BoundaryMaxY; // 0x30
	public float BoundaryMinY; // 0x34
	public float BoundaryMaxZ; // 0x38
	public float BoundaryMinZ; // 0x3C
	public float HeightLimit; // 0x40
	public float MoveStep; // 0x44
	public float[] PlayerTransPos; // 0x48
	public float[] PlayerTransRot; // 0x50
	public uint GridWidth; // 0x58
	public float CamDefaultHeight; // 0x5C
	public uint DynGridWidth; // 0x60
	public float FloorOffset; // 0x64
	public int AdjustFloorPlaneDefault; // 0x68
	public uint AdjustFloorPlaneStep; // 0x6C
	public int AdjustFloorPlaneMin; // 0x70
	public int AdjustFloorPlaneMax; // 0x74
	public int AllowObjectMaxHeight; // 0x78
	public int YMOVE_Max; // 0x7C
	public uint[] SelectAreaSize; // 0x80

	// Methods

	// RVA: 0x51AC908 Offset: 0x51AC908 VA: 0x51AC908
	public static WorkshopSceneData op_Implicit(WorkShopEditAreaConfigData data) { }

	// RVA: 0x51ACAF0 Offset: 0x51ACAF0 VA: 0x51ACAF0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51ACB4C Offset: 0x51ACB4C VA: 0x51ACB4C Slot: 14
	public uint GetId() { }

	// RVA: 0x51ACBA4 Offset: 0x51ACBA4 VA: 0x51ACBA4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51ACBFC Offset: 0x51ACBFC VA: 0x51ACBFC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51ACC54 Offset: 0x51ACC54 VA: 0x51ACC54 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51ACFDC Offset: 0x51ACFDC VA: 0x51ACFDC
	public void .ctor() { }

	// RVA: 0x51AD064 Offset: 0x51AD064 VA: 0x51AD064
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51AD0B0 Offset: 0x51AD0B0 VA: 0x51AD0B0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51AD0B8 Offset: 0x51AD0B8 VA: 0x51AD0B8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51AD0C0 Offset: 0x51AD0C0 VA: 0x51AD0C0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
