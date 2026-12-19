// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCVendingMachineRepItem // TypeDefIndex: 14161
{

	// Fields
	public const int PROP_ID_BINDSHOP = -61000;
	public const int PROP_ID_TRIGGERRADIUS = -61001;
	public const int PROP_ID_MODELSHOW = -61002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnBindShopChangeEvent; // 0x18
	public Action<float> OnTriggerRadiusChangeEvent; // 0x20
	public Action<bool> OnModelShowChangeEvent; // 0x28
	[CompilerGenerated]
	private string <BindShop>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <TriggerRadius>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <ModelShow>k__BackingField; // 0x3C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public string BindShop { get; set; }
	public float TriggerRadius { get; set; }
	public bool ModelShow { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B1F00 Offset: 0x77B1F00 VA: 0x77B1F00
	public string get_BindShop() { }

	[CompilerGenerated]
	// RVA: 0x77B1F08 Offset: 0x77B1F08 VA: 0x77B1F08
	private void set_BindShop(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B1F10 Offset: 0x77B1F10 VA: 0x77B1F10
	public float get_TriggerRadius() { }

	[CompilerGenerated]
	// RVA: 0x77B1F18 Offset: 0x77B1F18 VA: 0x77B1F18
	private void set_TriggerRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x77B1F20 Offset: 0x77B1F20 VA: 0x77B1F20
	public bool get_ModelShow() { }

	[CompilerGenerated]
	// RVA: 0x77B1F28 Offset: 0x77B1F28 VA: 0x77B1F28
	private void set_ModelShow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B1F30 Offset: 0x77B1F30 VA: 0x77B1F30
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B1F38 Offset: 0x77B1F38 VA: 0x77B1F38
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B1F40 Offset: 0x77B1F40 VA: 0x77B1F40
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B20F8 Offset: 0x77B20F8 VA: 0x77B20F8
	public void OnDestroy() { }

	// RVA: 0x77B2210 Offset: 0x77B2210 VA: 0x77B2210
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
