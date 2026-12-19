// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FinalShotInfo : CollectionBaseInfo, IComparable<FinalShotInfo> // TypeDefIndex: 25672
{

	// Fields
	public FinalShotData finalshot_data; // 0x30

	// Methods

	// RVA: 0x477FC60 Offset: 0x477FC60 VA: 0x477FC60
	public void .ctor() { }

	// RVA: 0x477FC68 Offset: 0x477FC68 VA: 0x477FC68
	public void .ctor(uint itemid) { }

	[IDTag(1)]
	// RVA: 0x477FE8C Offset: 0x477FE8C VA: 0x477FE8C
	public static FinalShotInfo op_Implicit(Item it) { }

	[IDTag(0)]
	// RVA: 0x477FF28 Offset: 0x477FF28 VA: 0x477FF28
	public static FinalShotInfo op_Implicit(FinalShotData data) { }

	// RVA: 0x477FFC4 Offset: 0x477FFC4 VA: 0x477FFC4 Slot: 6
	public int CompareTo(FinalShotInfo other) { }
}
