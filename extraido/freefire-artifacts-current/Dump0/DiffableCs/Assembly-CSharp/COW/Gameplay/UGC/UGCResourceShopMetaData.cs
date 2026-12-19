// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceShopMetaData // TypeDefIndex: 32952
{

	// Fields
	private UGCRSP_ResourceData m_RawData; // 0x10
	public ulong ResourceId; // 0x18
	public EShopStatus Status; // 0x20
	public string UUID; // 0x28
	public int Version; // 0x30
	public string Url; // 0x38
	public string ResourceCode; // 0x40
	public int UpdateTime; // 0x48
	public int Public; // 0x4C
	public int Recreation; // 0x50
	public ulong BuyCount; // 0x58
	public uint Cost; // 0x60
	private string m_LocalUrl; // 0x68
	private string m_UUIDWithVersion; // 0x70
	public string ResourceName; // 0x78
	public string ResourceDesc; // 0x80
	public string CoverUrl; // 0x88
	public EShopResourceType ResourceType; // 0x90
	public int MainCategory; // 0x94
	public int SubCategory; // 0x98
	public bool IsOwned; // 0x9C
	public ulong AccountId; // 0xA0
	public string CreatorRegion; // 0xA8
	public int EditorType; // 0xB0
	public ulong LikeCount; // 0xB8
	public string BuildInPackageId; // 0xC0

	// Properties
	public UGCRSP_ResourceData RawData { get; set; }
	public bool IsRefValid { get; }
	public string LocalUrl { get; }
	public string UUIDWithVersion { get; }
	public bool IsDownload { get; }

	// Methods

	// RVA: 0x57B448C Offset: 0x57B448C VA: 0x57B448C
	public UGCRSP_ResourceData get_RawData() { }

	// RVA: 0x57B44EC Offset: 0x57B44EC VA: 0x57B44EC
	public void set_RawData(UGCRSP_ResourceData value) { }

	// RVA: 0x57B482C Offset: 0x57B482C VA: 0x57B482C
	public bool get_IsRefValid() { }

	// RVA: 0x57B48BC Offset: 0x57B48BC VA: 0x57B48BC
	public CEEBJMKHNKP ToPackageRefInfo() { }

	// RVA: 0x57AD40C Offset: 0x57AD40C VA: 0x57AD40C
	public string get_LocalUrl() { }

	// RVA: 0x57ACCD8 Offset: 0x57ACCD8 VA: 0x57ACCD8
	public string get_UUIDWithVersion() { }

	// RVA: 0x57B4998 Offset: 0x57B4998 VA: 0x57B4998
	public bool get_IsDownload() { }

	// RVA: 0x57B49F8 Offset: 0x57B49F8 VA: 0x57B49F8
	public void .ctor() { }
}
