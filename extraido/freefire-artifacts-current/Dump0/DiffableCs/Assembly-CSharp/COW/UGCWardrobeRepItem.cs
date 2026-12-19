// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCWardrobeRepItem // TypeDefIndex: 14166
{

	// Fields
	public const int PROP_ID_TRIGGERRADIUS = -100000;
	public const int PROP_ID_MODELSHOW = -100001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnTriggerRadiusChangeEvent; // 0x18
	public Action<bool> OnModelShowChangeEvent; // 0x20
	[CompilerGenerated]
	private float <TriggerRadius>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <ModelShow>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float TriggerRadius { get; set; }
	public bool ModelShow { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B3560 Offset: 0x77B3560 VA: 0x77B3560
	public float get_TriggerRadius() { }

	[CompilerGenerated]
	// RVA: 0x77B3568 Offset: 0x77B3568 VA: 0x77B3568
	private void set_TriggerRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B3570 Offset: 0x77B3570 VA: 0x77B3570
	public bool get_ModelShow() { }

	[CompilerGenerated]
	// RVA: 0x77B3578 Offset: 0x77B3578 VA: 0x77B3578
	private void set_ModelShow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B3580 Offset: 0x77B3580 VA: 0x77B3580
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B3588 Offset: 0x77B3588 VA: 0x77B3588
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B3590 Offset: 0x77B3590 VA: 0x77B3590
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B3720 Offset: 0x77B3720 VA: 0x77B3720
	public void OnDestroy() { }

	// RVA: 0x77B3828 Offset: 0x77B3828 VA: 0x77B3828
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
