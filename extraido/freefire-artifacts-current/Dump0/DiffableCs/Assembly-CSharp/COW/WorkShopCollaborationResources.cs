// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopCollaborationResources : CSVBaseData // TypeDefIndex: 12074
{

	// Fields
	public uint ActivityId; // 0x10
	public uint ItemID; // 0x14
	public uint ResType; // 0x18
	public string ResID; // 0x20
	public string ItemsDescKey; // 0x28
	public string ResourcesPopupKey; // 0x30
	public uint TriggerType; // 0x38

	// Methods

	// RVA: 0x51A8584 Offset: 0x51A8584 VA: 0x51A8584 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A86E8 Offset: 0x51A86E8 VA: 0x51A86E8
	public void .ctor() { }

	// RVA: 0x51A8770 Offset: 0x51A8770 VA: 0x51A8770
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETriggerType // TypeDefIndex: 12072
{

	// Fields
	public int value__; // 0x0
	public const WorkShopCollaborationResources.ETriggerType Lobby = 1;
	public const WorkShopCollaborationResources.ETriggerType UGCCenter = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECollaborationResType // TypeDefIndex: 12073
{

	// Fields
	public int value__; // 0x0
	public const WorkShopCollaborationResources.ECollaborationResType Object = 1;
	public const WorkShopCollaborationResources.ECollaborationResType SkyEnvBox = 2;
}
