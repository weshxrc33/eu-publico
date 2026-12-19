// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCIceWallMakerRepItem // TypeDefIndex: 14018
{

	// Fields
	public const int PROP_ID_EXPPERDAMAGE = -307000;
	public const int PROP_ID_EXPPERMOVEMILE = -307001;
	public const int PROP_ID_EXPPERSECOND = -307002;
	public const int PROP_ID_EXPCHIP = -307003;
	public const int PROP_ID_CHARGEMAX = -307004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnChargeMaxChangeEvent; // 0x18
	[CompilerGenerated]
	private float <ChargeMax>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public float ChargeMax { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724D68C Offset: 0x724D68C VA: 0x724D68C
	public float get_ChargeMax() { }

	[CompilerGenerated]
	// RVA: 0x724D694 Offset: 0x724D694 VA: 0x724D694
	private void set_ChargeMax(float value) { }

	[CompilerGenerated]
	// RVA: 0x724D69C Offset: 0x724D69C VA: 0x724D69C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724D6A4 Offset: 0x724D6A4 VA: 0x724D6A4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724D6AC Offset: 0x724D6AC VA: 0x724D6AC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724D80C Offset: 0x724D80C VA: 0x724D80C
	public void OnDestroy() { }

	// RVA: 0x724D904 Offset: 0x724D904 VA: 0x724D904
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
