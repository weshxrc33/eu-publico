// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGrenadeFrozenRepItem // TypeDefIndex: 13988
{

	// Fields
	public const int PROP_ID_ZONERADIUS = -175000;
	public const int PROP_ID_ZONEDURATION = -175001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnZoneRadiusChangeEvent; // 0x18
	public Action<float> OnZoneDurationChangeEvent; // 0x20
	[CompilerGenerated]
	private float <ZoneRadius>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <ZoneDuration>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float ZoneRadius { get; set; }
	public float ZoneDuration { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7127048 Offset: 0x7127048 VA: 0x7127048
	public float get_ZoneRadius() { }

	[CompilerGenerated]
	// RVA: 0x7127050 Offset: 0x7127050 VA: 0x7127050
	private void set_ZoneRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127058 Offset: 0x7127058 VA: 0x7127058
	public float get_ZoneDuration() { }

	[CompilerGenerated]
	// RVA: 0x7127060 Offset: 0x7127060 VA: 0x7127060
	private void set_ZoneDuration(float value) { }

	[CompilerGenerated]
	// RVA: 0x7127068 Offset: 0x7127068 VA: 0x7127068
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7127070 Offset: 0x7127070 VA: 0x7127070
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7127078 Offset: 0x7127078 VA: 0x7127078
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7127208 Offset: 0x7127208 VA: 0x7127208
	public void OnDestroy() { }

	// RVA: 0x7127310 Offset: 0x7127310 VA: 0x7127310
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
