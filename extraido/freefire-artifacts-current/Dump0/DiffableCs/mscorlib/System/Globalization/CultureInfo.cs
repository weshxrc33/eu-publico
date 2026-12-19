// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class CultureInfo : ICloneable, IFormatProvider // TypeDefIndex: 41275
{

	// Fields
	private static CultureInfo invariant_culture_info; // 0x0
	private static object shared_table_lock; // 0x8
	private static CultureInfo default_current_culture; // 0x10
	private bool m_isReadOnly; // 0x10
	private int cultureID; // 0x14
	private int parent_lcid; // 0x18
	private int datetime_index; // 0x1C
	private int number_index; // 0x20
	private int default_calendar_type; // 0x24
	private bool m_useUserOverride; // 0x28
	internal NumberFormatInfo numInfo; // 0x30
	internal DateTimeFormatInfo dateTimeInfo; // 0x38
	private TextInfo textInfo; // 0x40
	internal string m_name; // 0x48
	private string englishname; // 0x50
	private string nativename; // 0x58
	private string iso3lang; // 0x60
	private string iso2lang; // 0x68
	private string win3lang; // 0x70
	private string territory; // 0x78
	private string[] native_calendar_names; // 0x80
	private CompareInfo compareInfo; // 0x88
	private readonly void* textinfo_data; // 0x90
	private int m_dataItem; // 0x98
	private Calendar calendar; // 0xA0
	private CultureInfo parent_culture; // 0xA8
	private bool constructed; // 0xB0
	internal byte[] cached_serialized_form; // 0xB8
	internal CultureData m_cultureData; // 0xC0
	internal bool m_isInherited; // 0xC8
	internal const int InvariantCultureId = 127;
	private const int CalendarTypeBits = 8;
	internal const int LOCALE_INVARIANT = 127;
	private const string MSG_READONLY = "This instance is read only";
	private static CultureInfo s_DefaultThreadCurrentUICulture; // 0x18
	private static CultureInfo s_DefaultThreadCurrentCulture; // 0x20
	private static Dictionary<int, CultureInfo> shared_by_number; // 0x28
	private static Dictionary<string, CultureInfo> shared_by_name; // 0x30
	private static CultureInfo s_UserPreferredCultureInfoInAppX; // 0x38
	internal static readonly bool IsTaiwanSku; // 0x40

	// Properties
	internal CultureData _cultureData { get; }
	internal bool _isInherited { get; }
	public static CultureInfo InvariantCulture { get; }
	public static CultureInfo CurrentCulture { get; }
	public static CultureInfo CurrentUICulture { get; }
	internal string Territory { get; }
	internal string _name { get; }
	public virtual int LCID { get; }
	public virtual string Name { get; }
	public virtual Calendar Calendar { get; }
	public virtual CultureInfo Parent { get; }
	public virtual TextInfo TextInfo { get; }
	public virtual CompareInfo CompareInfo { get; }
	public virtual bool IsNeutralCulture { get; }
	public virtual NumberFormatInfo NumberFormat { get; set; }
	public virtual DateTimeFormatInfo DateTimeFormat { get; set; }
	public virtual string EnglishName { get; }
	internal int CalendarType { get; }
	public static CultureInfo DefaultThreadCurrentCulture { get; }
	public static CultureInfo DefaultThreadCurrentUICulture { get; }
	internal string SortName { get; }
	internal static CultureInfo UserDefaultUICulture { get; }
	internal static CultureInfo UserDefaultCulture { get; }

	// Methods

	// RVA: 0x8B203E0 Offset: 0x8B203E0 VA: 0x8B203E0
	internal CultureData get__cultureData() { }

	// RVA: 0x8B203E8 Offset: 0x8B203E8 VA: 0x8B203E8
	internal bool get__isInherited() { }

	// RVA: 0x8B203F0 Offset: 0x8B203F0 VA: 0x8B203F0
	public static CultureInfo get_InvariantCulture() { }

	// RVA: 0x8B20454 Offset: 0x8B20454 VA: 0x8B20454
	public static CultureInfo get_CurrentCulture() { }

	// RVA: 0x8B20478 Offset: 0x8B20478 VA: 0x8B20478
	public static CultureInfo get_CurrentUICulture() { }

	// RVA: 0x8B2049C Offset: 0x8B2049C VA: 0x8B2049C
	internal static CultureInfo ConstructCurrentCulture() { }

	// RVA: 0x8B20AE8 Offset: 0x8B20AE8 VA: 0x8B20AE8
	internal static CultureInfo ConstructCurrentUICulture() { }

	// RVA: 0x8B20B50 Offset: 0x8B20B50 VA: 0x8B20B50
	internal string get_Territory() { }

	// RVA: 0x8B20B58 Offset: 0x8B20B58 VA: 0x8B20B58
	internal string get__name() { }

	// RVA: 0x8B20B60 Offset: 0x8B20B60 VA: 0x8B20B60 Slot: 6
	public virtual int get_LCID() { }

	// RVA: 0x8B20B68 Offset: 0x8B20B68 VA: 0x8B20B68 Slot: 7
	public virtual string get_Name() { }

	// RVA: 0x8B20B70 Offset: 0x8B20B70 VA: 0x8B20B70 Slot: 8
	public virtual Calendar get_Calendar() { }

	// RVA: 0x8B20E9C Offset: 0x8B20E9C VA: 0x8B20E9C Slot: 9
	public virtual CultureInfo get_Parent() { }

	// RVA: 0x8B211C4 Offset: 0x8B211C4 VA: 0x8B211C4 Slot: 10
	public virtual TextInfo get_TextInfo() { }

	// RVA: 0x8B213D0 Offset: 0x8B213D0 VA: 0x8B213D0 Slot: 11
	public virtual object Clone() { }

	// RVA: 0x8B215D0 Offset: 0x8B215D0 VA: 0x8B215D0 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8B21680 Offset: 0x8B21680 VA: 0x8B21680
	private CultureInfo.Data GetTextInfoData() { }

	// RVA: 0x8B21698 Offset: 0x8B21698 VA: 0x8B21698 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B216A4 Offset: 0x8B216A4 VA: 0x8B216A4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B216AC Offset: 0x8B216AC VA: 0x8B216AC Slot: 12
	public virtual CompareInfo get_CompareInfo() { }

	// RVA: 0x8B21824 Offset: 0x8B21824 VA: 0x8B21824 Slot: 13
	public virtual bool get_IsNeutralCulture() { }

	// RVA: 0x8B21878 Offset: 0x8B21878 VA: 0x8B21878
	private void CheckNeutral() { }

	// RVA: 0x8B2187C Offset: 0x8B2187C VA: 0x8B2187C Slot: 14
	public virtual NumberFormatInfo get_NumberFormat() { }

	// RVA: 0x8B21924 Offset: 0x8B21924 VA: 0x8B21924 Slot: 15
	public virtual void set_NumberFormat(NumberFormatInfo value) { }

	// RVA: 0x8B21A10 Offset: 0x8B21A10 VA: 0x8B21A10 Slot: 16
	public virtual DateTimeFormatInfo get_DateTimeFormat() { }

	// RVA: 0x8B21BC8 Offset: 0x8B21BC8 VA: 0x8B21BC8 Slot: 17
	public virtual void set_DateTimeFormat(DateTimeFormatInfo value) { }

	// RVA: 0x8B21CB4 Offset: 0x8B21CB4 VA: 0x8B21CB4 Slot: 18
	public virtual string get_EnglishName() { }

	// RVA: 0x8B21CF0 Offset: 0x8B21CF0 VA: 0x8B21CF0 Slot: 19
	public virtual object GetFormat(Type formatType) { }

	// RVA: 0x8B20C24 Offset: 0x8B20C24 VA: 0x8B20C24
	private void Construct() { }

	// RVA: 0x8B21E1C Offset: 0x8B21E1C VA: 0x8B21E1C
	private bool construct_internal_locale_from_lcid(int lcid) { }

	// RVA: 0x8B21E20 Offset: 0x8B21E20 VA: 0x8B21E20
	private bool construct_internal_locale_from_name(string name) { }

	// RVA: 0x8B207D8 Offset: 0x8B207D8 VA: 0x8B207D8
	private static string get_current_locale_name() { }

	// RVA: 0x8B21E24 Offset: 0x8B21E24 VA: 0x8B21E24
	private void ConstructInvariant(bool read_only) { }

	// RVA: 0x8B21354 Offset: 0x8B21354 VA: 0x8B21354
	private TextInfo CreateTextInfo(bool readOnly) { }

	// RVA: 0x8B211B8 Offset: 0x8B211B8 VA: 0x8B211B8
	public void .ctor(int culture) { }

	// RVA: 0x8B21FF0 Offset: 0x8B21FF0 VA: 0x8B21FF0
	public void .ctor(int culture, bool useUserOverride) { }

	// RVA: 0x8B21FF8 Offset: 0x8B21FF8 VA: 0x8B21FF8
	private void .ctor(int culture, bool useUserOverride, bool read_only) { }

	// RVA: 0x8B211AC Offset: 0x8B211AC VA: 0x8B211AC
	public void .ctor(string name) { }

	// RVA: 0x8B22328 Offset: 0x8B22328 VA: 0x8B22328
	public void .ctor(string name, bool useUserOverride) { }

	// RVA: 0x8B22330 Offset: 0x8B22330 VA: 0x8B22330
	private void .ctor(string name, bool useUserOverride, bool read_only) { }

	// RVA: 0x8B2278C Offset: 0x8B2278C VA: 0x8B2278C
	private void .ctor() { }

	// RVA: 0x8B227B8 Offset: 0x8B227B8 VA: 0x8B227B8
	private static void insert_into_shared_tables(CultureInfo c) { }

	// RVA: 0x8B22978 Offset: 0x8B22978 VA: 0x8B22978
	public static CultureInfo GetCultureInfo(int culture) { }

	// RVA: 0x8B22BC4 Offset: 0x8B22BC4 VA: 0x8B22BC4
	public static CultureInfo GetCultureInfo(string name) { }

	// RVA: 0x8B22DF8 Offset: 0x8B22DF8 VA: 0x8B22DF8
	internal static CultureInfo CreateCulture(string name, bool reference) { }

	// RVA: 0x8B207DC Offset: 0x8B207DC VA: 0x8B207DC
	public static CultureInfo CreateSpecificCulture(string name) { }

	// RVA: 0x8B22608 Offset: 0x8B22608 VA: 0x8B22608
	private bool ConstructLocaleFromName(string name) { }

	// RVA: 0x8B22E78 Offset: 0x8B22E78 VA: 0x8B22E78
	private static CultureInfo CreateSpecificCultureFromNeutral(string name) { }

	// RVA: 0x8B222B0 Offset: 0x8B222B0 VA: 0x8B222B0
	internal int get_CalendarType() { }

	// RVA: 0x8B20C50 Offset: 0x8B20C50 VA: 0x8B20C50
	private static Calendar CreateCalendar(int calendarType) { }

	// RVA: 0x8B226C4 Offset: 0x8B226C4 VA: 0x8B226C4
	private static Exception CreateNotFoundException(string name) { }

	// RVA: 0x8B256C8 Offset: 0x8B256C8 VA: 0x8B256C8
	public static CultureInfo get_DefaultThreadCurrentCulture() { }

	// RVA: 0x8B2572C Offset: 0x8B2572C VA: 0x8B2572C
	public static CultureInfo get_DefaultThreadCurrentUICulture() { }

	// RVA: 0x8B25790 Offset: 0x8B25790 VA: 0x8B25790
	internal string get_SortName() { }

	// RVA: 0x8B25798 Offset: 0x8B25798 VA: 0x8B25798
	internal static CultureInfo get_UserDefaultUICulture() { }

	// RVA: 0x8B25848 Offset: 0x8B25848 VA: 0x8B25848
	internal static CultureInfo get_UserDefaultCulture() { }

	// RVA: 0x8B258B0 Offset: 0x8B258B0 VA: 0x8B258B0
	private static extern void InitializeUserPreferredCultureInfoInAppX(CultureInfo.OnCultureInfoChangedDelegate onCultureInfoChangedInAppX) { }

	// RVA: 0x8B258C4 Offset: 0x8B258C4 VA: 0x8B258C4
	private static extern void SetUserPreferredCultureInfoInAppX(string name) { }

	[MonoPInvokeCallback]
	// RVA: 0x8B20344 Offset: 0x8B20344 VA: 0x8B20344
	private static void OnCultureInfoChangedInAppX(string language) { }

	// RVA: 0x8B258D4 Offset: 0x8B258D4 VA: 0x8B258D4
	internal static CultureInfo GetCultureInfoForUserPreferredLanguageInAppX() { }

	// RVA: 0x8B25B34 Offset: 0x8B25B34 VA: 0x8B25B34
	internal static void SetCultureInfoForUserPreferredLanguageInAppX(CultureInfo cultureInfo) { }

	// RVA: 0x8B25D18 Offset: 0x8B25D18 VA: 0x8B25D18
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct Data // TypeDefIndex: 41273
{

	// Fields
	public int ansi; // 0x0
	public int ebcdic; // 0x4
	public int mac; // 0x8
	public int oem; // 0xC
	public bool right_to_left; // 0x10
	public byte list_sep; // 0x11
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class OnCultureInfoChangedDelegate : MulticastDelegate // TypeDefIndex: 41274
{

	// Methods

	// RVA: 0x8B25A80 Offset: 0x8B25A80 VA: 0x8B25A80
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8B25EF8 Offset: 0x8B25EF8 VA: 0x8B25EF8 Slot: 13
	public virtual void Invoke(string language);
}
