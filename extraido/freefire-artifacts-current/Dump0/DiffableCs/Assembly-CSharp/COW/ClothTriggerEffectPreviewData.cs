// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothTriggerEffectPreviewData : CSVBaseData, IGetId // TypeDefIndex: 11326
{

	// Fields
	public uint ID; // 0x10
	public uint MultipleTriggerType; // 0x14
	public ResourceID PreviewAnimMale; // 0x18
	public ResourceID PreviewAnimFemale; // 0x1C
	public string Title; // 0x20
	public string Description; // 0x28
	public bool IsLoop; // 0x30
	public float IdleDuration; // 0x34
	public int RotationY; // 0x38
	public string EffectTriggerIconName; // 0x40
	public uint FeatureShowType; // 0x48

	// Methods

	// RVA: 0x451AD60 Offset: 0x451AD60 VA: 0x451AD60 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451ADBC Offset: 0x451ADBC VA: 0x451ADBC Slot: 14
	public uint GetId() { }

	// RVA: 0x451AE14 Offset: 0x451AE14 VA: 0x451AE14 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451B1AC Offset: 0x451B1AC VA: 0x451B1AC
	public void .ctor() { }

	// RVA: 0x451B234 Offset: 0x451B234 VA: 0x451B234
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451B280 Offset: 0x451B280 VA: 0x451B280
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
