// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LegendClothData : CsvDataIndexedReading, IGetId // TypeDefIndex: 11263
{

	// Fields
	public uint SetId; // 0x10
	public uint LegentType; // 0x14
	public uint Level; // 0x18
	public ResourceID ParachuteEffectMale; // 0x1C
	public ResourceID ParachuteEffectFemale; // 0x20
	public Color ColorVal; // 0x24
	public ResourceID ColorIcon; // 0x34
	public ResourceID ParachuteEffectIcon; // 0x38
	public ResourceID TeamEffectIcon; // 0x3C
	public string Title; // 0x40
	public string Story; // 0x48
	public ResourceID IPTag; // 0x50
	public List<ResourceID> OtherTags; // 0x58
	public uint ArriveAnimId; // 0x60
	public ResourceID FootHaloMale; // 0x64
	public ResourceID FootHaloFemale; // 0x68
	public ResourceID FootHaloIcon; // 0x6C
	public uint BundleId; // 0x70
	public ResourceID BgVFX; // 0x74
	public uint CustomizedBackgroundType; // 0x78

	// Methods

	// RVA: 0x43EF124 Offset: 0x43EF124 VA: 0x43EF124 Slot: 14
	public uint GetId() { }

	// RVA: 0x43EF17C Offset: 0x43EF17C VA: 0x43EF17C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43EF1D8 Offset: 0x43EF1D8 VA: 0x43EF1D8 Slot: 10
	public override string[] GetHeadColNames() { }

	// RVA: 0x43EF678 Offset: 0x43EF678 VA: 0x43EF678 Slot: 11
	public override void ParseData(IIndexString ss, int[] index) { }

	// RVA: 0x43F05EC Offset: 0x43F05EC VA: 0x43F05EC
	public void .ctor() { }

	// RVA: 0x43F05F4 Offset: 0x43F05F4 VA: 0x43F05F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F0640 Offset: 0x43F0640 VA: 0x43F0640
	public string[] <>iFixBaseProxy_GetHeadColNames() { }

	// RVA: 0x43F0648 Offset: 0x43F0648 VA: 0x43F0648
	public void <>iFixBaseProxy_ParseData(IIndexString P0, int[] P1) { }
}
