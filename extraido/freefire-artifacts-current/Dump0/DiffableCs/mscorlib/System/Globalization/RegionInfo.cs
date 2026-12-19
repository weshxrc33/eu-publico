// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class RegionInfo // TypeDefIndex: 41279
{

	// Fields
	private static RegionInfo currentRegion; // 0x0
	private int regionId; // 0x10
	private string iso2Name; // 0x18
	private string iso3Name; // 0x20
	private string win3Name; // 0x28
	private string englishName; // 0x30
	private string nativeName; // 0x38
	private string currencySymbol; // 0x40
	private string isoCurrencySymbol; // 0x48
	private string currencyEnglishName; // 0x50
	private string currencyNativeName; // 0x58

	// Properties
	public static RegionInfo CurrentRegion { get; }
	[ComVisible(false)]
	public virtual string CurrencyEnglishName { get; }
	public virtual string CurrencySymbol { get; }
	[MonoTODO("DisplayName currently only returns the EnglishName")]
	public virtual string DisplayName { get; }
	public virtual string EnglishName { get; }
	[ComVisible(false)]
	public virtual int GeoId { get; }
	public virtual bool IsMetric { get; }
	public virtual string ISOCurrencySymbol { get; }
	[ComVisible(false)]
	public virtual string NativeName { get; }
	[ComVisible(false)]
	public virtual string CurrencyNativeName { get; }
	public virtual string Name { get; }
	public virtual string ThreeLetterISORegionName { get; }
	public virtual string ThreeLetterWindowsRegionName { get; }
	public virtual string TwoLetterISORegionName { get; }

	// Methods

	// RVA: 0x8B27C28 Offset: 0x8B27C28 VA: 0x8B27C28
	public static RegionInfo get_CurrentRegion() { }

	// RVA: 0x8B27F3C Offset: 0x8B27F3C VA: 0x8B27F3C
	public void .ctor(int culture) { }

	// RVA: 0x8B28130 Offset: 0x8B28130 VA: 0x8B28130
	public void .ctor(string name) { }

	// RVA: 0x8B27D34 Offset: 0x8B27D34 VA: 0x8B27D34
	private void .ctor(CultureInfo ci) { }

	// RVA: 0x8B2807C Offset: 0x8B2807C VA: 0x8B2807C
	private bool GetByTerritory(CultureInfo ci) { }

	// RVA: 0x8B28270 Offset: 0x8B28270 VA: 0x8B28270
	private bool construct_internal_region_from_name(string name) { }

	// RVA: 0x8B28274 Offset: 0x8B28274 VA: 0x8B28274 Slot: 4
	public virtual string get_CurrencyEnglishName() { }

	// RVA: 0x8B2827C Offset: 0x8B2827C VA: 0x8B2827C Slot: 5
	public virtual string get_CurrencySymbol() { }

	// RVA: 0x8B28284 Offset: 0x8B28284 VA: 0x8B28284 Slot: 6
	public virtual string get_DisplayName() { }

	// RVA: 0x8B2828C Offset: 0x8B2828C VA: 0x8B2828C Slot: 7
	public virtual string get_EnglishName() { }

	// RVA: 0x8B28294 Offset: 0x8B28294 VA: 0x8B28294 Slot: 8
	public virtual int get_GeoId() { }

	// RVA: 0x8B2829C Offset: 0x8B2829C VA: 0x8B2829C Slot: 9
	public virtual bool get_IsMetric() { }

	// RVA: 0x8B2833C Offset: 0x8B2833C VA: 0x8B2833C Slot: 10
	public virtual string get_ISOCurrencySymbol() { }

	// RVA: 0x8B28344 Offset: 0x8B28344 VA: 0x8B28344 Slot: 11
	public virtual string get_NativeName() { }

	// RVA: 0x8B2834C Offset: 0x8B2834C VA: 0x8B2834C Slot: 12
	public virtual string get_CurrencyNativeName() { }

	// RVA: 0x8B28354 Offset: 0x8B28354 VA: 0x8B28354 Slot: 13
	public virtual string get_Name() { }

	// RVA: 0x8B2835C Offset: 0x8B2835C VA: 0x8B2835C Slot: 14
	public virtual string get_ThreeLetterISORegionName() { }

	// RVA: 0x8B28364 Offset: 0x8B28364 VA: 0x8B28364 Slot: 15
	public virtual string get_ThreeLetterWindowsRegionName() { }

	// RVA: 0x8B2836C Offset: 0x8B2836C VA: 0x8B2836C Slot: 16
	public virtual string get_TwoLetterISORegionName() { }

	// RVA: 0x8B28374 Offset: 0x8B28374 VA: 0x8B28374 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8B28450 Offset: 0x8B28450 VA: 0x8B28450 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B284AC Offset: 0x8B284AC VA: 0x8B284AC Slot: 3
	public override string ToString() { }

	// RVA: 0x8B284E0 Offset: 0x8B284E0 VA: 0x8B284E0
	internal static void ClearCachedData() { }
}
