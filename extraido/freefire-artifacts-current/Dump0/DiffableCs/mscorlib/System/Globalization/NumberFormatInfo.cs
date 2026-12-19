// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public sealed class NumberFormatInfo : ICloneable, IFormatProvider // TypeDefIndex: 41257
{

	// Fields
	private static NumberFormatInfo invariantInfo; // 0x0
	internal int[] numberGroupSizes; // 0x10
	internal int[] currencyGroupSizes; // 0x18
	internal int[] percentGroupSizes; // 0x20
	internal string positiveSign; // 0x28
	internal string negativeSign; // 0x30
	internal string numberDecimalSeparator; // 0x38
	internal string numberGroupSeparator; // 0x40
	internal string currencyGroupSeparator; // 0x48
	internal string currencyDecimalSeparator; // 0x50
	internal string currencySymbol; // 0x58
	internal string ansiCurrencySymbol; // 0x60
	internal string nanSymbol; // 0x68
	internal string positiveInfinitySymbol; // 0x70
	internal string negativeInfinitySymbol; // 0x78
	internal string percentDecimalSeparator; // 0x80
	internal string percentGroupSeparator; // 0x88
	internal string percentSymbol; // 0x90
	internal string perMilleSymbol; // 0x98
	[OptionalField(VersionAdded = 2)]
	internal string[] nativeDigits; // 0xA0
	[OptionalField(VersionAdded = 1)]
	internal int m_dataItem; // 0xA8
	internal int numberDecimalDigits; // 0xAC
	internal int currencyDecimalDigits; // 0xB0
	internal int currencyPositivePattern; // 0xB4
	internal int currencyNegativePattern; // 0xB8
	internal int numberNegativePattern; // 0xBC
	internal int percentPositivePattern; // 0xC0
	internal int percentNegativePattern; // 0xC4
	internal int percentDecimalDigits; // 0xC8
	[OptionalField(VersionAdded = 2)]
	internal int digitSubstitution; // 0xCC
	internal bool isReadOnly; // 0xD0
	[OptionalField(VersionAdded = 1)]
	internal bool m_useUserOverride; // 0xD1
	[OptionalField(VersionAdded = 2)]
	internal bool m_isInvariant; // 0xD2
	[OptionalField(VersionAdded = 1)]
	internal bool validForParseAsNumber; // 0xD3
	[OptionalField(VersionAdded = 1)]
	internal bool validForParseAsCurrency; // 0xD4
	private const NumberStyles InvalidNumberStyles = -1024;

	// Properties
	public static NumberFormatInfo InvariantInfo { get; }
	public int CurrencyDecimalDigits { get; }
	public string CurrencyDecimalSeparator { get; }
	public bool IsReadOnly { get; }
	public int[] NumberGroupSizes { set; }
	public string CurrencyGroupSeparator { get; }
	public string CurrencySymbol { get; }
	public static NumberFormatInfo CurrentInfo { get; }
	public string NaNSymbol { get; set; }
	public int CurrencyNegativePattern { get; }
	public int NumberNegativePattern { get; }
	public int PercentPositivePattern { get; }
	public int PercentNegativePattern { get; }
	public string NegativeInfinitySymbol { get; }
	public string NegativeSign { get; }
	public int NumberDecimalDigits { get; }
	public string NumberDecimalSeparator { get; }
	public string NumberGroupSeparator { get; }
	public int CurrencyPositivePattern { get; }
	public string PositiveInfinitySymbol { get; }
	public string PositiveSign { get; }
	public int PercentDecimalDigits { get; }
	public string PercentDecimalSeparator { get; }
	public string PercentGroupSeparator { get; }
	public string PercentSymbol { get; }
	public string PerMilleSymbol { get; }

	// Methods

	// RVA: 0x8B0DC3C Offset: 0x8B0DC3C VA: 0x8B0DC3C
	public void .ctor() { }

	[OnSerializing]
	// RVA: 0x8B0E218 Offset: 0x8B0E218 VA: 0x8B0E218
	private void OnSerializing(StreamingContext ctx) { }

	[OnDeserializing]
	// RVA: 0x8B0E2AC Offset: 0x8B0E2AC VA: 0x8B0E2AC
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserialized]
	// RVA: 0x8B0E2B0 Offset: 0x8B0E2B0 VA: 0x8B0E2B0
	private void OnDeserialized(StreamingContext ctx) { }

	// RVA: 0x8B0DC44 Offset: 0x8B0DC44 VA: 0x8B0DC44
	internal void .ctor(CultureData cultureData) { }

	// RVA: 0x8B0E6BC Offset: 0x8B0E6BC VA: 0x8B0E6BC
	private void VerifyWritable() { }

	// RVA: 0x8B0E728 Offset: 0x8B0E728 VA: 0x8B0E728
	public static NumberFormatInfo get_InvariantInfo() { }

	// RVA: 0x8B0E8A4 Offset: 0x8B0E8A4 VA: 0x8B0E8A4
	public static NumberFormatInfo GetInstance(IFormatProvider formatProvider) { }

	// RVA: 0x8B0EBAC Offset: 0x8B0EBAC VA: 0x8B0EBAC Slot: 4
	public object Clone() { }

	// RVA: 0x8B0EC20 Offset: 0x8B0EC20 VA: 0x8B0EC20
	public int get_CurrencyDecimalDigits() { }

	// RVA: 0x8B0EC28 Offset: 0x8B0EC28 VA: 0x8B0EC28
	public string get_CurrencyDecimalSeparator() { }

	// RVA: 0x8B0EC30 Offset: 0x8B0EC30 VA: 0x8B0EC30
	public bool get_IsReadOnly() { }

	// RVA: 0x8B0EC38 Offset: 0x8B0EC38 VA: 0x8B0EC38
	internal static void CheckGroupSize(string propName, int[] groupSize) { }

	// RVA: 0x8B0ECF8 Offset: 0x8B0ECF8 VA: 0x8B0ECF8
	public void set_NumberGroupSizes(int[] value) { }

	// RVA: 0x8B0EE70 Offset: 0x8B0EE70 VA: 0x8B0EE70
	public string get_CurrencyGroupSeparator() { }

	// RVA: 0x8B0EE78 Offset: 0x8B0EE78 VA: 0x8B0EE78
	public string get_CurrencySymbol() { }

	// RVA: 0x8B0EAB0 Offset: 0x8B0EAB0 VA: 0x8B0EAB0
	public static NumberFormatInfo get_CurrentInfo() { }

	// RVA: 0x8B0EE80 Offset: 0x8B0EE80 VA: 0x8B0EE80
	public string get_NaNSymbol() { }

	// RVA: 0x8B0EE88 Offset: 0x8B0EE88 VA: 0x8B0EE88
	public void set_NaNSymbol(string value) { }

	// RVA: 0x8B0EF68 Offset: 0x8B0EF68 VA: 0x8B0EF68
	public int get_CurrencyNegativePattern() { }

	// RVA: 0x8B0EF70 Offset: 0x8B0EF70 VA: 0x8B0EF70
	public int get_NumberNegativePattern() { }

	// RVA: 0x8B0EF78 Offset: 0x8B0EF78 VA: 0x8B0EF78
	public int get_PercentPositivePattern() { }

	// RVA: 0x8B0EF80 Offset: 0x8B0EF80 VA: 0x8B0EF80
	public int get_PercentNegativePattern() { }

	// RVA: 0x8B0EF88 Offset: 0x8B0EF88 VA: 0x8B0EF88
	public string get_NegativeInfinitySymbol() { }

	// RVA: 0x8B0EF90 Offset: 0x8B0EF90 VA: 0x8B0EF90
	public string get_NegativeSign() { }

	// RVA: 0x8B0EF98 Offset: 0x8B0EF98 VA: 0x8B0EF98
	public int get_NumberDecimalDigits() { }

	// RVA: 0x8B0EFA0 Offset: 0x8B0EFA0 VA: 0x8B0EFA0
	public string get_NumberDecimalSeparator() { }

	// RVA: 0x8B0EFA8 Offset: 0x8B0EFA8 VA: 0x8B0EFA8
	public string get_NumberGroupSeparator() { }

	// RVA: 0x8B0EFB0 Offset: 0x8B0EFB0 VA: 0x8B0EFB0
	public int get_CurrencyPositivePattern() { }

	// RVA: 0x8B0EFB8 Offset: 0x8B0EFB8 VA: 0x8B0EFB8
	public string get_PositiveInfinitySymbol() { }

	// RVA: 0x8B0EFC0 Offset: 0x8B0EFC0 VA: 0x8B0EFC0
	public string get_PositiveSign() { }

	// RVA: 0x8B0EFC8 Offset: 0x8B0EFC8 VA: 0x8B0EFC8
	public int get_PercentDecimalDigits() { }

	// RVA: 0x8B0EFD0 Offset: 0x8B0EFD0 VA: 0x8B0EFD0
	public string get_PercentDecimalSeparator() { }

	// RVA: 0x8B0EFD8 Offset: 0x8B0EFD8 VA: 0x8B0EFD8
	public string get_PercentGroupSeparator() { }

	// RVA: 0x8B0EFE0 Offset: 0x8B0EFE0 VA: 0x8B0EFE0
	public string get_PercentSymbol() { }

	// RVA: 0x8B0EFE8 Offset: 0x8B0EFE8 VA: 0x8B0EFE8
	public string get_PerMilleSymbol() { }

	// RVA: 0x8B0EFF0 Offset: 0x8B0EFF0 VA: 0x8B0EFF0 Slot: 5
	public object GetFormat(Type formatType) { }

	// RVA: 0x8B0E7D8 Offset: 0x8B0E7D8 VA: 0x8B0E7D8
	public static NumberFormatInfo ReadOnly(NumberFormatInfo nfi) { }

	// RVA: 0x8B0F094 Offset: 0x8B0F094 VA: 0x8B0F094
	internal static void ValidateParseStyleInteger(NumberStyles style) { }

	// RVA: 0x8B0F178 Offset: 0x8B0F178 VA: 0x8B0F178
	internal static void ValidateParseStyleFloatingPoint(NumberStyles style) { }
}
