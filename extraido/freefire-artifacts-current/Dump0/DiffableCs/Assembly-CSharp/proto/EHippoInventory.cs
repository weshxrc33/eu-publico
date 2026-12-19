// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EHippoInventory // TypeDefIndex: 7342
{

	// Methods

	// RVA: 0x3A90AB0 Offset: 0x3A90AB0 VA: 0x3A90AB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EquipType // TypeDefIndex: 7339
{

	// Fields
	public int value__; // 0x0
	public const EHippoInventory.EquipType EquipTypeWarehouse = 0;
	public const EHippoInventory.EquipType EquipTypeSlot = 1;
	public const EHippoInventory.EquipType EquipTypeBag = 2;
	public const EHippoInventory.EquipType EquipTypeSafeBox = 3;
	public const EHippoInventory.EquipType EquipTypeMax = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VirtualParamType // TypeDefIndex: 7340
{

	// Fields
	public int value__; // 0x0
	public const EHippoInventory.VirtualParamType VirtualParamTypeNone = 0;
	public const EHippoInventory.VirtualParamType VirtualParamTypeRebirth = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TransReason // TypeDefIndex: 7341
{

	// Fields
	public int value__; // 0x0
	public const EHippoInventory.TransReason TransReasonNone = 0;
	public const EHippoInventory.TransReason TransReasonCheckInGS = 1;
	public const EHippoInventory.TransReason TransReasonPurchases = 2;
	public const EHippoInventory.TransReason TransReasonSell = 3;
	public const EHippoInventory.TransReason TransReasonWarehouseUpgrade = 4;
	public const EHippoInventory.TransReason TransReasonRepair = 5;
	public const EHippoInventory.TransReason TransReasonEquipMove = 6;
	public const EHippoInventory.TransReason TransReasonAttachmentEquip = 7;
	public const EHippoInventory.TransReason TransReasonAttachmentUnEquip = 8;
	public const EHippoInventory.TransReason TransReasonAttachmentMove = 9;
	public const EHippoInventory.TransReason TransReasonGiveReward = 10;
	public const EHippoInventory.TransReason TransReasonMailGiveReward = 11;
	public const EHippoInventory.TransReason TransReasonCheckGiveReward = 12;
	public const EHippoInventory.TransReason TransReasonMatchLeave = 13;
	public const EHippoInventory.TransReason TransReasonAdmin = 14;
	public const EHippoInventory.TransReason TransReasonMatchSuccess = 15;
	public const EHippoInventory.TransReason TransReasonQueryEquip = 16;
}
