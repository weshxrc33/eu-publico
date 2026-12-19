// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRepairArmorKitRepItem // TypeDefIndex: 14097
{

	// Fields
	public const int PROP_ID_HEALTH = -231000;
	public const int PROP_ID_PRETIME = -231001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnPreTimeChangeEvent; // 0x18
	[CompilerGenerated]
	private float <PreTime>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public float PreTime { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7798158 Offset: 0x7798158 VA: 0x7798158
	public float get_PreTime() { }

	[CompilerGenerated]
	// RVA: 0x7798160 Offset: 0x7798160 VA: 0x7798160
	private void set_PreTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x7798168 Offset: 0x7798168 VA: 0x7798168
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7798170 Offset: 0x7798170 VA: 0x7798170
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7798178 Offset: 0x7798178 VA: 0x7798178
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77982D8 Offset: 0x77982D8 VA: 0x77982D8
	public void OnDestroy() { }

	// RVA: 0x77983D0 Offset: 0x77983D0 VA: 0x77983D0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
