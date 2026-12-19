// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAssetMetadata // TypeDefIndex: 33256
{

	// Fields
	public FileInfo FileInfo; // 0x10
	public UGCAssetRef Asset; // 0x18
	public string Path; // 0x20
	public UGCLocalizedName DisplayName; // 0x28
	public MFABJLNMPLP ResourceType; // 0x30
	public long SizeBytes; // 0x38
	public string OwnerPackage; // 0x40
	public List<string> Tags; // 0x48
	public IGADFDKGMEI TemplateData; // 0x50
	public long EstimatedMemoryUsageBytes; // 0x58
	public long PreviewMemoryUsageBytes; // 0x60
	public DateTime MemoryEstimationTime; // 0x68
	public DateTime CreatedAtUtc; // 0x70
	public DateTime LastModifiedUtc; // 0x78

	// Properties
	public EUGCAssetProviderType ProviderId { get; }
	public string AssetId { get; }

	// Methods

	// RVA: 0x58EDF94 Offset: 0x58EDF94 VA: 0x58EDF94
	public EUGCAssetProviderType get_ProviderId() { }

	// RVA: 0x58EE004 Offset: 0x58EE004 VA: 0x58EE004
	public string get_AssetId() { }

	// RVA: 0x58EE074 Offset: 0x58EE074 VA: 0x58EE074
	public bool HasTag(string tag) { }

	// RVA: 0x58EE124 Offset: 0x58EE124 VA: 0x58EE124
	public void .ctor() { }
}
