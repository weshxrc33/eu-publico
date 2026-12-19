// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditPrefabConfigData : CSVBaseData // TypeDefIndex: 11860
{

	// Fields
	public uint ItemID; // 0x10
	public string UGCTypeName; // 0x18
	public ResourceID EditAttributeConfigResID; // 0x20
	public ResourceID FunctionAttributeConfigResID; // 0x24
	public string ItemTips; // 0x28
	public ResourceID PrefabResID; // 0x30
	public ResourceID IconResID; // 0x34
	public string IconResName; // 0x38
	public string Name; // 0x40
	public bool CanOverAll; // 0x48
	public uint[] CanOverAllExcept; // 0x50
	public bool CannotBeCovered; // 0x58
	public float BoundExpands; // 0x5C
	public uint[] Foundations; // 0x60
	public uint Cost; // 0x68
	public bool ShowTex; // 0x6C
	public ResourceID ShadowResID; // 0x70
	public ResourceID AOFieldsResID; // 0x74
	public bool HasSubItem; // 0x78
	public bool ShowGrass; // 0x79
	public uint HP; // 0x7C
	public bool IsPreciseAdjust; // 0x80
	public uint ItemType; // 0x84
	public bool ShowBitMap; // 0x88
	public uint NumLimit; // 0x8C
	public bool ShowIconMap; // 0x90
	public bool CanAdjustFloor; // 0x91
	public float GroupSelectedScale; // 0x94
	public int ItemShowControl; // 0x98
	public int ItemColor; // 0x9C
	public int GroupID; // 0xA0
	public uint[] ItemTex; // 0xA8
	public Vector3 BasePointOffset; // 0xB0
	public bool[] DisableRot; // 0xC0
	public uint ScaleMod; // 0xC8
	public bool[] DisableScale; // 0xD0
	public uint GeneratorGroupID; // 0xD8
	public bool CanFlyPut; // 0xDC
	public bool CanStack; // 0xDD
	public bool PhysicalLayerEditable; // 0xDE
	public string IconUrl; // 0xE0
	public bool FPVEnable; // 0xE8

	// Methods

	// RVA: 0x500CA94 Offset: 0x500CA94 VA: 0x500CA94 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x500CAF0 Offset: 0x500CAF0 VA: 0x500CAF0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x500DD50 Offset: 0x500DD50 VA: 0x500DD50
	public bool IsShowBitMap() { }

	// RVA: 0x500DDA8 Offset: 0x500DDA8 VA: 0x500DDA8
	public bool IsShowIconMap() { }

	// RVA: 0x500DE00 Offset: 0x500DE00 VA: 0x500DE00
	public SceneEditPrefabConfigData Clone() { }

	// RVA: 0x500DEC8 Offset: 0x500DEC8 VA: 0x500DEC8
	public void .ctor() { }

	// RVA: 0x500DFD8 Offset: 0x500DFD8 VA: 0x500DFD8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x500E024 Offset: 0x500E024 VA: 0x500E024
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ItemShowType // TypeDefIndex: 11859
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPrefabConfigData.ItemShowType AllPlatform = 0;
	public const SceneEditPrefabConfigData.ItemShowType CraftlandOnly = 1;
	public const SceneEditPrefabConfigData.ItemShowType FEOnly = 2;
}
