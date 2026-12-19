// Dll : Assembly-CSharp.dll
// Namespace: 
public class VirtualBrandBannerData : CSVBaseData, IGetId // TypeDefIndex: 30
{

	// Fields
	public uint BrandID; // 0x10
	public ResourceID BrandKeyart; // 0x14
	public ResourceID BrandPose; // 0x18
	public string BrandIntroduce; // 0x20
	public string BrandSlogan; // 0x28
	public Color32 LogoColor; // 0x30
	public Color32 ValueColor; // 0x34
	public ResourceID ValueIcon; // 0x38
	public ResourceID ValueBackground; // 0x3C
	public ResourceID BgVfx; // 0x40
	public ResourceID FrontVfx; // 0x44
	public ResourceID BigValueIcon; // 0x48

	// Methods

	// RVA: 0x153C320 Offset: 0x153C320 VA: 0x153C320 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153C6B0 Offset: 0x153C6B0 VA: 0x153C6B0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153C6BC Offset: 0x153C6BC VA: 0x153C6BC Slot: 14
	public uint GetId() { }

	// RVA: 0x153C6C4 Offset: 0x153C6C4 VA: 0x153C6C4
	public void .ctor() { }
}
