// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCustomLevelObjectEditorManifest // TypeDefIndex: 32945
{

	// Methods

	// RVA: 0x57B0458 Offset: 0x57B0458 VA: 0x57B0458
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ManifestData : UGCCustomLevelObjectEditorManifest.ILibraryManifest, UGCCustomLevelObjectEditorManifest.IStoreInfoManifest // TypeDefIndex: 32926
{

	// Fields
	[CompilerGenerated]
	private string <UUID>k__BackingField; // 0x10
	[CompilerGenerated]
	private List<UGCCustomLevelObjectEditorManifest.ResPackage> <ResPackages>k__BackingField; // 0x18
	[CompilerGenerated]
	private List<UGCCustomLevelObjectEditorManifest.LibraryItem> <Children>k__BackingField; // 0x20
	public KMNIGEHBLMD GameDataDownloadDesc; // 0x28
	public Dictionary<string, UGCCustomLevelObjectEditorManifest.ItemBytesInfo> ItemBytesInfoMapping; // 0x30

	// Properties
	public string UUID { get; set; }
	public List<UGCCustomLevelObjectEditorManifest.ResPackage> ResPackages { get; set; }
	public List<UGCCustomLevelObjectEditorManifest.LibraryItem> Children { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B0460 Offset: 0x57B0460 VA: 0x57B0460 Slot: 8
	public string get_UUID() { }

	[CompilerGenerated]
	// RVA: 0x57B0468 Offset: 0x57B0468 VA: 0x57B0468 Slot: 9
	public void set_UUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0470 Offset: 0x57B0470 VA: 0x57B0470 Slot: 4
	public List<UGCCustomLevelObjectEditorManifest.ResPackage> get_ResPackages() { }

	[CompilerGenerated]
	// RVA: 0x57B0478 Offset: 0x57B0478 VA: 0x57B0478 Slot: 5
	public void set_ResPackages(List<UGCCustomLevelObjectEditorManifest.ResPackage> value) { }

	[CompilerGenerated]
	// RVA: 0x57B0480 Offset: 0x57B0480 VA: 0x57B0480 Slot: 6
	public List<UGCCustomLevelObjectEditorManifest.LibraryItem> get_Children() { }

	[CompilerGenerated]
	// RVA: 0x57B0488 Offset: 0x57B0488 VA: 0x57B0488 Slot: 7
	public void set_Children(List<UGCCustomLevelObjectEditorManifest.LibraryItem> value) { }

	// RVA: 0x57AFAB4 Offset: 0x57AFAB4 VA: 0x57AFAB4
	public bool FromJsonData() { }

	// RVA: 0x57B0490 Offset: 0x57B0490 VA: 0x57B0490
	private bool BuildDownloadDescList() { }

	// RVA: 0x57B0D70 Offset: 0x57B0D70 VA: 0x57B0D70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IStoreInfoManifest // TypeDefIndex: 32927
{

	// Properties
	public abstract string UUID { get; set; }

	// Methods

	//  Slot: 0
	public abstract string get_UUID();

	//  Slot: 1
	public abstract void set_UUID(string value);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface ILibraryManifest : UGCCustomLevelObjectEditorManifest.IStoreInfoManifest // TypeDefIndex: 32928
{

	// Properties
	public abstract List<UGCCustomLevelObjectEditorManifest.ResPackage> ResPackages { get; set; }
	public abstract List<UGCCustomLevelObjectEditorManifest.LibraryItem> Children { get; set; }

	// Methods

	//  Slot: 0
	public abstract List<UGCCustomLevelObjectEditorManifest.ResPackage> get_ResPackages();

	//  Slot: 1
	public abstract void set_ResPackages(List<UGCCustomLevelObjectEditorManifest.ResPackage> value);

	//  Slot: 2
	public abstract List<UGCCustomLevelObjectEditorManifest.LibraryItem> get_Children();

	//  Slot: 3
	public abstract void set_Children(List<UGCCustomLevelObjectEditorManifest.LibraryItem> value);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PlatformMask // TypeDefIndex: 32929
{

	// Fields
	public int value__; // 0x0
	public const UGCCustomLevelObjectEditorManifest.PlatformMask Android = 1;
	public const UGCCustomLevelObjectEditorManifest.PlatformMask Ios = 2;
	public const UGCCustomLevelObjectEditorManifest.PlatformMask Desktop = 4;
	public const UGCCustomLevelObjectEditorManifest.PlatformMask Server = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResPackage // TypeDefIndex: 32930
{

	// Fields
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <UUID>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <UseVersionMD5>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <WhoRequire>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<UGCCustomLevelObjectEditorManifest.ResFile> <FileList>k__BackingField; // 0x30

	// Properties
	public string Name { get; set; }
	public string UUID { get; set; }
	public string UseVersionMD5 { get; set; }
	public int WhoRequire { get; set; }
	public List<UGCCustomLevelObjectEditorManifest.ResFile> FileList { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B0DFC Offset: 0x57B0DFC VA: 0x57B0DFC
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x57B0E04 Offset: 0x57B0E04 VA: 0x57B0E04
	public void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E0C Offset: 0x57B0E0C VA: 0x57B0E0C
	public string get_UUID() { }

	[CompilerGenerated]
	// RVA: 0x57B0E14 Offset: 0x57B0E14 VA: 0x57B0E14
	public void set_UUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E1C Offset: 0x57B0E1C VA: 0x57B0E1C
	public string get_UseVersionMD5() { }

	[CompilerGenerated]
	// RVA: 0x57B0E24 Offset: 0x57B0E24 VA: 0x57B0E24
	public void set_UseVersionMD5(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E2C Offset: 0x57B0E2C VA: 0x57B0E2C
	public int get_WhoRequire() { }

	[CompilerGenerated]
	// RVA: 0x57B0E34 Offset: 0x57B0E34 VA: 0x57B0E34
	public void set_WhoRequire(int value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E3C Offset: 0x57B0E3C VA: 0x57B0E3C
	public List<UGCCustomLevelObjectEditorManifest.ResFile> get_FileList() { }

	[CompilerGenerated]
	// RVA: 0x57B0E44 Offset: 0x57B0E44 VA: 0x57B0E44
	public void set_FileList(List<UGCCustomLevelObjectEditorManifest.ResFile> value) { }

	// RVA: 0x57B0E4C Offset: 0x57B0E4C VA: 0x57B0E4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResFile // TypeDefIndex: 32931
{

	// Fields
	[CompilerGenerated]
	private string <SubFileID>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <SHA1>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <FileSize>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <URL>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <PlatformRequireMask>k__BackingField; // 0x30

	// Properties
	public string SubFileID { get; set; }
	public string SHA1 { get; set; }
	public int FileSize { get; set; }
	public string URL { get; set; }
	public int PlatformRequireMask { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B0E54 Offset: 0x57B0E54 VA: 0x57B0E54
	public string get_SubFileID() { }

	[CompilerGenerated]
	// RVA: 0x57B0E5C Offset: 0x57B0E5C VA: 0x57B0E5C
	public void set_SubFileID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E64 Offset: 0x57B0E64 VA: 0x57B0E64
	public string get_SHA1() { }

	[CompilerGenerated]
	// RVA: 0x57B0E6C Offset: 0x57B0E6C VA: 0x57B0E6C
	public void set_SHA1(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E74 Offset: 0x57B0E74 VA: 0x57B0E74
	public int get_FileSize() { }

	[CompilerGenerated]
	// RVA: 0x57B0E7C Offset: 0x57B0E7C VA: 0x57B0E7C
	public void set_FileSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E84 Offset: 0x57B0E84 VA: 0x57B0E84
	public string get_URL() { }

	[CompilerGenerated]
	// RVA: 0x57B0E8C Offset: 0x57B0E8C VA: 0x57B0E8C
	public void set_URL(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0E94 Offset: 0x57B0E94 VA: 0x57B0E94
	public int get_PlatformRequireMask() { }

	[CompilerGenerated]
	// RVA: 0x57B0E9C Offset: 0x57B0E9C VA: 0x57B0E9C
	public void set_PlatformRequireMask(int value) { }

	// RVA: 0x57B0EA4 Offset: 0x57B0EA4 VA: 0x57B0EA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LibraryItem // TypeDefIndex: 32932
{

	// Fields
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <UUID>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <Type>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <SubType>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <PackageUUID>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<string> <RelyOns>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <AtlasUUID>k__BackingField; // 0x40
	[CompilerGenerated]
	private UGCCustomLevelObjectEditorManifest.InfoHasItemBytes <Info>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <FileResource>k__BackingField; // 0x50
	[CompilerGenerated]
	private List<UGCCustomLevelObjectEditorManifest.LibraryItem> <Children>k__BackingField; // 0x58

	// Properties
	public string Name { get; set; }
	public string UUID { get; set; }
	public string Type { get; set; }
	public string SubType { get; set; }
	public string PackageUUID { get; set; }
	public List<string> RelyOns { get; set; }
	public string AtlasUUID { get; set; }
	public UGCCustomLevelObjectEditorManifest.InfoHasItemBytes Info { get; set; }
	public string FileResource { get; set; }
	public List<UGCCustomLevelObjectEditorManifest.LibraryItem> Children { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B0EAC Offset: 0x57B0EAC VA: 0x57B0EAC
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x57B0EB4 Offset: 0x57B0EB4 VA: 0x57B0EB4
	public void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0EBC Offset: 0x57B0EBC VA: 0x57B0EBC
	public string get_UUID() { }

	[CompilerGenerated]
	// RVA: 0x57B0EC4 Offset: 0x57B0EC4 VA: 0x57B0EC4
	public void set_UUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0ECC Offset: 0x57B0ECC VA: 0x57B0ECC
	public string get_Type() { }

	[CompilerGenerated]
	// RVA: 0x57B0ED4 Offset: 0x57B0ED4 VA: 0x57B0ED4
	public void set_Type(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0EDC Offset: 0x57B0EDC VA: 0x57B0EDC
	public string get_SubType() { }

	[CompilerGenerated]
	// RVA: 0x57B0EE4 Offset: 0x57B0EE4 VA: 0x57B0EE4
	public void set_SubType(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0EEC Offset: 0x57B0EEC VA: 0x57B0EEC
	public string get_PackageUUID() { }

	[CompilerGenerated]
	// RVA: 0x57B0EF4 Offset: 0x57B0EF4 VA: 0x57B0EF4
	public void set_PackageUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0EFC Offset: 0x57B0EFC VA: 0x57B0EFC
	public List<string> get_RelyOns() { }

	[CompilerGenerated]
	// RVA: 0x57B0F04 Offset: 0x57B0F04 VA: 0x57B0F04
	public void set_RelyOns(List<string> value) { }

	[CompilerGenerated]
	// RVA: 0x57B0F0C Offset: 0x57B0F0C VA: 0x57B0F0C
	public string get_AtlasUUID() { }

	[CompilerGenerated]
	// RVA: 0x57B0F14 Offset: 0x57B0F14 VA: 0x57B0F14
	public void set_AtlasUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0F1C Offset: 0x57B0F1C VA: 0x57B0F1C
	public UGCCustomLevelObjectEditorManifest.InfoHasItemBytes get_Info() { }

	[CompilerGenerated]
	// RVA: 0x57B0F24 Offset: 0x57B0F24 VA: 0x57B0F24
	public void set_Info(UGCCustomLevelObjectEditorManifest.InfoHasItemBytes value) { }

	[CompilerGenerated]
	// RVA: 0x57B0F2C Offset: 0x57B0F2C VA: 0x57B0F2C
	public string get_FileResource() { }

	[CompilerGenerated]
	// RVA: 0x57B0F34 Offset: 0x57B0F34 VA: 0x57B0F34
	public void set_FileResource(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B0F3C Offset: 0x57B0F3C VA: 0x57B0F3C
	public List<UGCCustomLevelObjectEditorManifest.LibraryItem> get_Children() { }

	[CompilerGenerated]
	// RVA: 0x57B0F44 Offset: 0x57B0F44 VA: 0x57B0F44
	public void set_Children(List<UGCCustomLevelObjectEditorManifest.LibraryItem> value) { }

	// RVA: 0x57B08C4 Offset: 0x57B08C4 VA: 0x57B08C4
	public bool FromJsonData(UGCCustomLevelObjectEditorManifest.ManifestData context) { }

	// RVA: 0x57B0FE8 Offset: 0x57B0FE8 VA: 0x57B0FE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InfoHasItemBytes // TypeDefIndex: 32933
{

	// Fields
	[CompilerGenerated]
	private UGCCustomLevelObjectEditorManifest.ItemBytesInfo <ItemByteInfo>k__BackingField; // 0x10
	public int width; // 0x18
	public int height; // 0x1C
	public double timelength; // 0x20

	// Properties
	public UGCCustomLevelObjectEditorManifest.ItemBytesInfo ItemByteInfo { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B0FF0 Offset: 0x57B0FF0 VA: 0x57B0FF0
	public UGCCustomLevelObjectEditorManifest.ItemBytesInfo get_ItemByteInfo() { }

	[CompilerGenerated]
	// RVA: 0x57B0FF8 Offset: 0x57B0FF8 VA: 0x57B0FF8
	public void set_ItemByteInfo(UGCCustomLevelObjectEditorManifest.ItemBytesInfo value) { }

	// RVA: 0x57B0F4C Offset: 0x57B0F4C VA: 0x57B0F4C
	public bool FromJsonData(UGCCustomLevelObjectEditorManifest.ManifestData context, string name) { }

	// RVA: 0x57B11A0 Offset: 0x57B11A0 VA: 0x57B11A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemBytesInfo // TypeDefIndex: 32934
{

	// Fields
	[CompilerGenerated]
	private string <BytesID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <static_type_id>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <UGCType>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCProps>k__BackingField; // 0x28
	[CompilerGenerated]
	private JsonData <RenderUnit>k__BackingField; // 0x30
	[CompilerGenerated]
	private JsonData <PropertyApplies>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <CameraUnit>k__BackingField; // 0x40
	private UGCCustomLevelObjectEditorManifest.RenderUnit m_RenderUnit; // 0x48
	private UGCCustomLevelObjectEditorManifest.PropertyApplies m_PropertyApplies; // 0x50
	private string m_PrefabName; // 0x58
	[CompilerGenerated]
	private int <EntityKeyword>k__BackingField; // 0x60

	// Properties
	public string BytesID { get; set; }
	public int static_type_id { get; set; }
	public string UGCType { get; set; }
	public string UGCProps { get; set; }
	public JsonData RenderUnit { get; set; }
	public JsonData PropertyApplies { get; set; }
	public string CameraUnit { get; set; }
	public int EntityKeyword { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B11A8 Offset: 0x57B11A8 VA: 0x57B11A8
	public string get_BytesID() { }

	[CompilerGenerated]
	// RVA: 0x57B11B0 Offset: 0x57B11B0 VA: 0x57B11B0
	public void set_BytesID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B11B8 Offset: 0x57B11B8 VA: 0x57B11B8
	public int get_static_type_id() { }

	[CompilerGenerated]
	// RVA: 0x57B11C0 Offset: 0x57B11C0 VA: 0x57B11C0
	public void set_static_type_id(int value) { }

	[CompilerGenerated]
	// RVA: 0x57B11C8 Offset: 0x57B11C8 VA: 0x57B11C8
	public string get_UGCType() { }

	[CompilerGenerated]
	// RVA: 0x57B11D0 Offset: 0x57B11D0 VA: 0x57B11D0
	public void set_UGCType(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B11D8 Offset: 0x57B11D8 VA: 0x57B11D8
	public string get_UGCProps() { }

	[CompilerGenerated]
	// RVA: 0x57B11E0 Offset: 0x57B11E0 VA: 0x57B11E0
	public void set_UGCProps(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B11E8 Offset: 0x57B11E8 VA: 0x57B11E8
	public JsonData get_RenderUnit() { }

	[CompilerGenerated]
	// RVA: 0x57B11F0 Offset: 0x57B11F0 VA: 0x57B11F0
	public void set_RenderUnit(JsonData value) { }

	[CompilerGenerated]
	// RVA: 0x57B11F8 Offset: 0x57B11F8 VA: 0x57B11F8
	public JsonData get_PropertyApplies() { }

	[CompilerGenerated]
	// RVA: 0x57B1200 Offset: 0x57B1200 VA: 0x57B1200
	public void set_PropertyApplies(JsonData value) { }

	[CompilerGenerated]
	// RVA: 0x57B1208 Offset: 0x57B1208 VA: 0x57B1208
	public string get_CameraUnit() { }

	[CompilerGenerated]
	// RVA: 0x57B1210 Offset: 0x57B1210 VA: 0x57B1210
	public void set_CameraUnit(string value) { }

	// RVA: 0x57B1218 Offset: 0x57B1218 VA: 0x57B1218
	public UGCCustomLevelObjectEditorManifest.RenderUnit GetRenderUnit() { }

	// RVA: 0x57B1278 Offset: 0x57B1278 VA: 0x57B1278
	public UGCCustomLevelObjectEditorManifest.PropertyApplies GetPropertyApplies() { }

	// RVA: 0x57B12D8 Offset: 0x57B12D8 VA: 0x57B12D8
	public string GetPrefabName() { }

	[CompilerGenerated]
	// RVA: 0x57B1338 Offset: 0x57B1338 VA: 0x57B1338
	public int get_EntityKeyword() { }

	[CompilerGenerated]
	// RVA: 0x57B1340 Offset: 0x57B1340 VA: 0x57B1340
	public void set_EntityKeyword(int value) { }

	// RVA: 0x57B1000 Offset: 0x57B1000 VA: 0x57B1000
	public bool FromJsonData(UGCCustomLevelObjectEditorManifest.ManifestData context, string name) { }

	// RVA: 0x57B2D84 Offset: 0x57B2D84 VA: 0x57B2D84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RenderUnit // TypeDefIndex: 32935
{

	// Fields
	[CompilerGenerated]
	private string <Type>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <ID>k__BackingField; // 0x18
	[CompilerGenerated]
	private Vector3Double <Position>k__BackingField; // 0x20
	[CompilerGenerated]
	private Vector3Double <Rotation>k__BackingField; // 0x28
	[CompilerGenerated]
	private Vector3Double <Scale>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<JsonData> <Children>k__BackingField; // 0x38
	[CompilerGenerated]
	private List<UGCCustomLevelObjectEditorManifest.RenderUnit> <ChildrenRenderUnit>k__BackingField; // 0x40

	// Properties
	public string Type { get; set; }
	public string ID { get; set; }
	public Vector3Double Position { get; set; }
	public Vector3Double Rotation { get; set; }
	public Vector3Double Scale { get; set; }
	public List<JsonData> Children { get; set; }
	public List<UGCCustomLevelObjectEditorManifest.RenderUnit> ChildrenRenderUnit { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B2DF0 Offset: 0x57B2DF0 VA: 0x57B2DF0
	public string get_Type() { }

	[CompilerGenerated]
	// RVA: 0x57B2DF8 Offset: 0x57B2DF8 VA: 0x57B2DF8
	public void set_Type(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B2E00 Offset: 0x57B2E00 VA: 0x57B2E00
	public string get_ID() { }

	[CompilerGenerated]
	// RVA: 0x57B2E08 Offset: 0x57B2E08 VA: 0x57B2E08
	public void set_ID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B2E10 Offset: 0x57B2E10 VA: 0x57B2E10
	public Vector3Double get_Position() { }

	[CompilerGenerated]
	// RVA: 0x57B2E18 Offset: 0x57B2E18 VA: 0x57B2E18
	public void set_Position(Vector3Double value) { }

	[CompilerGenerated]
	// RVA: 0x57B2E20 Offset: 0x57B2E20 VA: 0x57B2E20
	public Vector3Double get_Rotation() { }

	[CompilerGenerated]
	// RVA: 0x57B2E28 Offset: 0x57B2E28 VA: 0x57B2E28
	public void set_Rotation(Vector3Double value) { }

	[CompilerGenerated]
	// RVA: 0x57B2E30 Offset: 0x57B2E30 VA: 0x57B2E30
	public Vector3Double get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x57B2E38 Offset: 0x57B2E38 VA: 0x57B2E38
	public void set_Scale(Vector3Double value) { }

	[CompilerGenerated]
	// RVA: 0x57B2E40 Offset: 0x57B2E40 VA: 0x57B2E40
	public List<JsonData> get_Children() { }

	[CompilerGenerated]
	// RVA: 0x57B2E48 Offset: 0x57B2E48 VA: 0x57B2E48
	public void set_Children(List<JsonData> value) { }

	[CompilerGenerated]
	// RVA: 0x57B2E50 Offset: 0x57B2E50 VA: 0x57B2E50
	public List<UGCCustomLevelObjectEditorManifest.RenderUnit> get_ChildrenRenderUnit() { }

	[CompilerGenerated]
	// RVA: 0x57B2E58 Offset: 0x57B2E58 VA: 0x57B2E58
	public void set_ChildrenRenderUnit(List<UGCCustomLevelObjectEditorManifest.RenderUnit> value) { }

	// RVA: 0x57B2E60 Offset: 0x57B2E60 VA: 0x57B2E60 Slot: 4
	public virtual bool FromJsonData() { }

	// RVA: 0x57B1348 Offset: 0x57B1348 VA: 0x57B1348
	public static bool BuildRenderUnit(JsonData jsonData, out UGCCustomLevelObjectEditorManifest.RenderUnit renderUnit) { }

	// RVA: 0x57B3154 Offset: 0x57B3154 VA: 0x57B3154
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TreeRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32936
{

	// Methods

	// RVA: 0x57B315C Offset: 0x57B315C VA: 0x57B315C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MeshRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32937
{

	// Fields
	[CompilerGenerated]
	private string <MeshID>k__BackingField; // 0x48
	[CompilerGenerated]
	private List<string> <Materials>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <ColliderID>k__BackingField; // 0x58

	// Properties
	public string MeshID { get; set; }
	public List<string> Materials { get; set; }
	public string ColliderID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B3164 Offset: 0x57B3164 VA: 0x57B3164
	public string get_MeshID() { }

	[CompilerGenerated]
	// RVA: 0x57B316C Offset: 0x57B316C VA: 0x57B316C
	public void set_MeshID(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B3174 Offset: 0x57B3174 VA: 0x57B3174
	public List<string> get_Materials() { }

	[CompilerGenerated]
	// RVA: 0x57B317C Offset: 0x57B317C VA: 0x57B317C
	public void set_Materials(List<string> value) { }

	[CompilerGenerated]
	// RVA: 0x57B3184 Offset: 0x57B3184 VA: 0x57B3184
	public string get_ColliderID() { }

	[CompilerGenerated]
	// RVA: 0x57B318C Offset: 0x57B318C VA: 0x57B318C
	public void set_ColliderID(string value) { }

	// RVA: 0x57B3194 Offset: 0x57B3194 VA: 0x57B3194
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32938
{

	// Fields
	[CompilerGenerated]
	private string <UUID>k__BackingField; // 0x48

	// Properties
	public string UUID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B319C Offset: 0x57B319C VA: 0x57B319C
	public string get_UUID() { }

	[CompilerGenerated]
	// RVA: 0x57B31A4 Offset: 0x57B31A4 VA: 0x57B31A4
	public void set_UUID(string value) { }

	// RVA: 0x57B31AC Offset: 0x57B31AC VA: 0x57B31AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32939
{

	// Fields
	[CompilerGenerated]
	private string <ResourceID>k__BackingField; // 0x48

	// Properties
	public string ResourceID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B31B4 Offset: 0x57B31B4 VA: 0x57B31B4
	public string get_ResourceID() { }

	[CompilerGenerated]
	// RVA: 0x57B31BC Offset: 0x57B31BC VA: 0x57B31BC
	public void set_ResourceID(string value) { }

	// RVA: 0x57B31C4 Offset: 0x57B31C4 VA: 0x57B31C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32940
{

	// Fields
	[CompilerGenerated]
	private int <ItemID>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <SurfaceTex>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <BorderTex>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <SurfaceColor>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <BorderColor>k__BackingField; // 0x64

	// Properties
	public int ItemID { get; set; }
	public string SurfaceTex { get; set; }
	public string BorderTex { get; set; }
	public int SurfaceColor { get; set; }
	public int BorderColor { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B31CC Offset: 0x57B31CC VA: 0x57B31CC
	public int get_ItemID() { }

	[CompilerGenerated]
	// RVA: 0x57B31D4 Offset: 0x57B31D4 VA: 0x57B31D4
	public void set_ItemID(int value) { }

	[CompilerGenerated]
	// RVA: 0x57B31DC Offset: 0x57B31DC VA: 0x57B31DC
	public string get_SurfaceTex() { }

	[CompilerGenerated]
	// RVA: 0x57B31E4 Offset: 0x57B31E4 VA: 0x57B31E4
	public void set_SurfaceTex(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B31EC Offset: 0x57B31EC VA: 0x57B31EC
	public string get_BorderTex() { }

	[CompilerGenerated]
	// RVA: 0x57B31F4 Offset: 0x57B31F4 VA: 0x57B31F4
	public void set_BorderTex(string value) { }

	[CompilerGenerated]
	// RVA: 0x57B31FC Offset: 0x57B31FC VA: 0x57B31FC
	public int get_SurfaceColor() { }

	[CompilerGenerated]
	// RVA: 0x57B3204 Offset: 0x57B3204 VA: 0x57B3204
	public void set_SurfaceColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x57B320C Offset: 0x57B320C VA: 0x57B320C
	public int get_BorderColor() { }

	[CompilerGenerated]
	// RVA: 0x57B3214 Offset: 0x57B3214 VA: 0x57B3214
	public void set_BorderColor(int value) { }

	// RVA: 0x57B321C Offset: 0x57B321C VA: 0x57B321C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CameraRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32941
{

	// Fields
	[CompilerGenerated]
	private int <ProjectionMode>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <Fov>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <OrthoSize>k__BackingField; // 0x50

	// Properties
	public int ProjectionMode { get; set; }
	public float Fov { get; set; }
	public float OrthoSize { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B3224 Offset: 0x57B3224 VA: 0x57B3224
	public int get_ProjectionMode() { }

	[CompilerGenerated]
	// RVA: 0x57B322C Offset: 0x57B322C VA: 0x57B322C
	public void set_ProjectionMode(int value) { }

	[CompilerGenerated]
	// RVA: 0x57B3234 Offset: 0x57B3234 VA: 0x57B3234
	public float get_Fov() { }

	[CompilerGenerated]
	// RVA: 0x57B323C Offset: 0x57B323C VA: 0x57B323C
	public void set_Fov(float value) { }

	[CompilerGenerated]
	// RVA: 0x57B3244 Offset: 0x57B3244 VA: 0x57B3244
	public float get_OrthoSize() { }

	[CompilerGenerated]
	// RVA: 0x57B324C Offset: 0x57B324C VA: 0x57B324C
	public void set_OrthoSize(float value) { }

	// RVA: 0x57B3254 Offset: 0x57B3254 VA: 0x57B3254
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BatchCombineRenderUnit : UGCCustomLevelObjectEditorManifest.RenderUnit // TypeDefIndex: 32942
{

	// Fields
	[CompilerGenerated]
	private string <ResourceID>k__BackingField; // 0x48

	// Properties
	public string ResourceID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57B325C Offset: 0x57B325C VA: 0x57B325C
	public string get_ResourceID() { }

	[CompilerGenerated]
	// RVA: 0x57B3264 Offset: 0x57B3264 VA: 0x57B3264
	public void set_ResourceID(string value) { }

	// RVA: 0x57B326C Offset: 0x57B326C VA: 0x57B326C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PropertyApplies // TypeDefIndex: 32944
{

	// Fields
	public Dictionary<string, List<UGCCustomLevelObjectEditorManifest.PropertyApplies.ApplyTarget>> ApplyTargets; // 0x10

	// Methods

	// RVA: 0x57B1B04 Offset: 0x57B1B04 VA: 0x57B1B04
	public static bool BuildPropertyApplies(JsonData jsonData, out UGCCustomLevelObjectEditorManifest.PropertyApplies propertyApplies) { }

	// RVA: 0x57B3274 Offset: 0x57B3274 VA: 0x57B3274
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ApplyTarget // TypeDefIndex: 32943
{

	// Fields
	public string RenderUnitID; // 0x10
	public string RenderUnitPropertyReference; // 0x18
	public string EntityType; // 0x20
	public string EntityPropertyName; // 0x28

	// Methods

	// RVA: 0x57B327C Offset: 0x57B327C VA: 0x57B327C
	public void .ctor() { }
}
