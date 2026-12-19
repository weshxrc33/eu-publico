// Dll : Assembly-CSharp.dll
// Namespace: 
public class VirtualBrandLogoTouch : CSVBaseData, IGetId // TypeDefIndex: 32
{

	// Fields
	public uint BrandID; // 0x10
	public ResourceID BrandTouchVfxID; // 0x14
	public ResourceID BrandLogoVoiceID; // 0x18

	// Methods

	// RVA: 0x153CA50 Offset: 0x153CA50 VA: 0x153CA50 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153CBB8 Offset: 0x153CBB8 VA: 0x153CBB8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153CBC4 Offset: 0x153CBC4 VA: 0x153CBC4 Slot: 14
	public uint GetId() { }

	// RVA: 0x153CBCC Offset: 0x153CBCC VA: 0x153CBCC
	public void .ctor() { }
}
