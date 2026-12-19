// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGrenadeDeIceWallRepItem // TypeDefIndex: 13986
{

	// Fields
	public const int PROP_ID_ZONERADIUS = -313000;
	public const int PROP_ID_ZONEDURATION = -313001;
	public const int PROP_ID_ZONEDAMAGE = -313002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnZoneRadiusChangeEvent; // 0x18
	public Action<float> OnZoneDurationChangeEvent; // 0x20
	public Action<int> OnZoneDamageChangeEvent; // 0x28
	[CompilerGenerated]
	private float <ZoneRadius>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <ZoneDuration>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <ZoneDamage>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public float ZoneRadius { get; set; }
	public float ZoneDuration { get; set; }
	public int ZoneDamage { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FD0200 Offset: 0x6FD0200 VA: 0x6FD0200
	public float get_ZoneRadius() { }

	[CompilerGenerated]
	// RVA: 0x6FD0208 Offset: 0x6FD0208 VA: 0x6FD0208
	private void set_ZoneRadius(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FD0210 Offset: 0x6FD0210 VA: 0x6FD0210
	public float get_ZoneDuration() { }

	[CompilerGenerated]
	// RVA: 0x6FD0218 Offset: 0x6FD0218 VA: 0x6FD0218
	private void set_ZoneDuration(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FD0220 Offset: 0x6FD0220 VA: 0x6FD0220
	public int get_ZoneDamage() { }

	[CompilerGenerated]
	// RVA: 0x6FD0228 Offset: 0x6FD0228 VA: 0x6FD0228
	private void set_ZoneDamage(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FD0230 Offset: 0x6FD0230 VA: 0x6FD0230
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FD0238 Offset: 0x6FD0238 VA: 0x6FD0238
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FD0240 Offset: 0x6FD0240 VA: 0x6FD0240
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FD03F4 Offset: 0x6FD03F4 VA: 0x6FD03F4
	public void OnDestroy() { }

	// RVA: 0x6FD050C Offset: 0x6FD050C VA: 0x6FD050C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
