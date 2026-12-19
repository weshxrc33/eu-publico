// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetConfig : CSVBaseData, IGetId // TypeDefIndex: 11908
{

	// Fields
	public string PreviewCDN; // 0x10
	public string PreviewLockedCDN; // 0x18
	public ResourceID SparkAnimator; // 0x20
	public ResourceID ShareIdle; // 0x24
	public ResourceID CasualIdle; // 0x28
	public ResourceID NormalIdle; // 0x2C
	public ResourceID SpecialAction; // 0x30
	public ResourceID DeadAction; // 0x34
	public ResourceID SleepAction; // 0x38
	public ResourceID BuddyBeSummoned; // 0x3C
	public ResourceID BuddySummon; // 0x40
	public ResourceID BuddyAction_3p; // 0x44
	public ResourceID BuddyAction_1p; // 0x48
	public ResourceID WalkAction; // 0x4C
	public ResourceID ActiveAction; // 0x50
	public uint ID; // 0x54
	public ResourceID SparkModel; // 0x58
	public uint StageID; // 0x5C
	public uint SparkPetID; // 0x60

	// Methods

	// RVA: 0x501B4BC Offset: 0x501B4BC VA: 0x501B4BC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501B518 Offset: 0x501B518 VA: 0x501B518 Slot: 14
	public uint GetId() { }

	// RVA: 0x501B570 Offset: 0x501B570 VA: 0x501B570 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501B5C8 Offset: 0x501B5C8 VA: 0x501B5C8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501B620 Offset: 0x501B620 VA: 0x501B620 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501B950 Offset: 0x501B950 VA: 0x501B950
	public void .ctor() { }

	// RVA: 0x501B9D8 Offset: 0x501B9D8 VA: 0x501B9D8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501BA24 Offset: 0x501BA24 VA: 0x501BA24
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501BA2C Offset: 0x501BA2C VA: 0x501BA2C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501BA34 Offset: 0x501BA34 VA: 0x501BA34
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
