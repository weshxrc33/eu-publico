// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class TextInfo : ICloneable, IDeserializationCallback // TypeDefIndex: 41259
{

	// Fields
	[OptionalField(VersionAdded = 2)]
	private string m_listSeparator; // 0x10
	[OptionalField(VersionAdded = 2)]
	private bool m_isReadOnly; // 0x18
	[OptionalField(VersionAdded = 3)]
	private string m_cultureName; // 0x20
	private CultureData m_cultureData; // 0x28
	private string m_textInfoName; // 0x30
	private Nullable<bool> m_IsAsciiCasingSameAsInvariant; // 0x38
	internal static TextInfo s_Invariant; // 0x0
	[OptionalField(VersionAdded = 2)]
	private string customCultureName; // 0x40
	[OptionalField(VersionAdded = 1)]
	internal int m_nDataItem; // 0x48
	[OptionalField(VersionAdded = 1)]
	internal bool m_useUserOverride; // 0x4C
	[OptionalField(VersionAdded = 1)]
	internal int m_win32LangID; // 0x50
	private const int wordSeparatorMask = -134248573;

	// Properties
	internal static TextInfo Invariant { get; }
	public virtual int OEMCodePage { get; }
	[ComVisible(false)]
	public string CultureName { get; }
	private bool IsAsciiCasingSameAsInvariant { get; }

	// Methods

	// RVA: 0x8B0FE94 Offset: 0x8B0FE94 VA: 0x8B0FE94
	internal static TextInfo get_Invariant() { }

	// RVA: 0x8B10368 Offset: 0x8B10368 VA: 0x8B10368
	internal void .ctor(CultureData cultureData) { }

	[OnDeserializing]
	// RVA: 0x8B103E0 Offset: 0x8B103E0 VA: 0x8B103E0
	private void OnDeserializing(StreamingContext ctx) { }

	// RVA: 0x8B10414 Offset: 0x8B10414 VA: 0x8B10414
	private void OnDeserialized() { }

	[OnDeserialized]
	// RVA: 0x8B10570 Offset: 0x8B10570 VA: 0x8B10570
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializing]
	// RVA: 0x8B10574 Offset: 0x8B10574 VA: 0x8B10574
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x8B10620 Offset: 0x8B10620 VA: 0x8B10620 Slot: 6
	public virtual int get_OEMCodePage() { }

	// RVA: 0x8B1063C Offset: 0x8B1063C VA: 0x8B1063C
	public string get_CultureName() { }

	[ComVisible(false)]
	// RVA: 0x8B10644 Offset: 0x8B10644 VA: 0x8B10644 Slot: 7
	public virtual object Clone() { }

	// RVA: 0x8B106D4 Offset: 0x8B106D4 VA: 0x8B106D4
	internal void SetReadOnlyState(bool readOnly) { }

	// RVA: 0x8B106DC Offset: 0x8B106DC VA: 0x8B106DC Slot: 8
	public virtual char ToLower(char c) { }

	// RVA: 0x8B10DF8 Offset: 0x8B10DF8 VA: 0x8B10DF8 Slot: 9
	public virtual string ToLower(string str) { }

	// RVA: 0x8B1084C Offset: 0x8B1084C VA: 0x8B1084C
	private static char ToLowerAsciiInvariant(char c) { }

	// RVA: 0x8B10F5C Offset: 0x8B10F5C VA: 0x8B10F5C Slot: 10
	public virtual char ToUpper(char c) { }

	// RVA: 0x8B115B0 Offset: 0x8B115B0 VA: 0x8B115B0 Slot: 11
	public virtual string ToUpper(string str) { }

	// RVA: 0x8B10FBC Offset: 0x8B10FBC VA: 0x8B10FBC
	internal static char ToUpperAsciiInvariant(char c) { }

	// RVA: 0x8B10738 Offset: 0x8B10738 VA: 0x8B10738
	private static bool IsAscii(char c) { }

	// RVA: 0x8B10744 Offset: 0x8B10744 VA: 0x8B10744
	private bool get_IsAsciiCasingSameAsInvariant() { }

	// RVA: 0x8B11714 Offset: 0x8B11714 VA: 0x8B11714 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B117BC Offset: 0x8B117BC VA: 0x8B117BC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B117F4 Offset: 0x8B117F4 VA: 0x8B117F4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B11850 Offset: 0x8B11850 VA: 0x8B11850 Slot: 5
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8B1160C Offset: 0x8B1160C VA: 0x8B1160C
	private string ToUpperInternal(string str) { }

	// RVA: 0x8B10E54 Offset: 0x8B10E54 VA: 0x8B10E54
	private string ToLowerInternal(string str) { }

	// RVA: 0x8B10FD0 Offset: 0x8B10FD0 VA: 0x8B10FD0
	private char ToUpperInternal(char c) { }

	// RVA: 0x8B10860 Offset: 0x8B10860 VA: 0x8B10860
	private char ToLowerInternal(char c) { }

	// RVA: 0x8B11854 Offset: 0x8B11854 VA: 0x8B11854
	internal void ToUpperAsciiInvariant(ReadOnlySpan<char> source, Span<char> destination) { }

	// RVA: 0x8B11988 Offset: 0x8B11988 VA: 0x8B11988
	internal void ChangeCase(ReadOnlySpan<char> source, Span<char> destination, bool toUpper) { }

	// RVA: 0x8B11AE4 Offset: 0x8B11AE4 VA: 0x8B11AE4
	internal void .ctor() { }
}
