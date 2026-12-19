// Dll : ECAPackage.dll
// Namespace: ECAPackage
[DefaultMember("Item")]
public struct StringSlice : IEquatable<StringSlice> // TypeDefIndex: 44066
{

	// Fields
	private string StringRef; // 0x0
	private int Offset; // 0x8
	private int length; // 0xC
	private static char[] trimchars; // 0x0
	private static char[] trimtemp; // 0x8

	// Properties
	public static StringSlice Empty { get; }
	public int Length { get; }
	public char Item { get; }
	public string Text { get; }

	// Methods

	// RVA: 0x78057C0 Offset: 0x78057C0 VA: 0x78057C0
	public static bool IsNullOrEmpty(StringSlice stringSlice) { }

	// RVA: 0x7806C9C Offset: 0x7806C9C VA: 0x7806C9C
	public static StringSlice get_Empty() { }

	// RVA: 0x7807718 Offset: 0x7807718 VA: 0x7807718
	public static StringSlice Build(string stringref, int Offset) { }

	// RVA: 0x7807CA4 Offset: 0x7807CA4 VA: 0x7807CA4
	public static StringSlice Build(string stringref, int Offset, int Length) { }

	// RVA: 0x7818920 Offset: 0x7818920 VA: 0x7818920
	public int get_Length() { }

	// RVA: 0x781233C Offset: 0x781233C VA: 0x781233C
	public char get_Item(int idx) { }

	// RVA: 0x7806BE4 Offset: 0x7806BE4 VA: 0x7806BE4
	public int IndexOf(string s) { }

	// RVA: 0x7806CF8 Offset: 0x7806CF8 VA: 0x7806CF8
	public int IndexOf(char s) { }

	// RVA: 0x780515C Offset: 0x780515C VA: 0x780515C
	public int LastIndexOf(char s) { }

	// RVA: 0x7805A7C Offset: 0x7805A7C VA: 0x7805A7C
	public int LastIndexOf(string s) { }

	// RVA: 0x7805244 Offset: 0x7805244 VA: 0x7805244
	public StringSlice Substring(int start, int length) { }

	// RVA: 0x7805740 Offset: 0x7805740 VA: 0x7805740
	public StringSlice Substring(int start) { }

	// RVA: 0x7818BD8 Offset: 0x7818BD8 VA: 0x7818BD8
	private static bool charasInclude(char[] chars, char c) { }

	// RVA: 0x7805050 Offset: 0x7805050 VA: 0x7805050
	public StringSlice Trim() { }

	// RVA: 0x78050BC Offset: 0x78050BC VA: 0x78050BC
	public StringSlice Trim(char c) { }

	// RVA: 0x7806DB0 Offset: 0x7806DB0 VA: 0x7806DB0
	public StringSlice Trim(char[] chars) { }

	// RVA: 0x7806FF4 Offset: 0x7806FF4 VA: 0x7806FF4
	public bool StartsWith(string s) { }

	// RVA: 0x7818D68 Offset: 0x7818D68 VA: 0x7818D68
	public string get_Text() { }

	// RVA: 0x78122A8 Offset: 0x78122A8 VA: 0x78122A8 Slot: 3
	public override string ToString() { }

	// RVA: 0x7818FF0 Offset: 0x7818FF0 VA: 0x7818FF0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x78191B8 Offset: 0x78191B8 VA: 0x78191B8 Slot: 4
	public bool Equals(StringSlice other) { }

	// RVA: 0x7819308 Offset: 0x7819308 VA: 0x7819308 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x7819434 Offset: 0x7819434 VA: 0x7819434
	public static bool op_Equality(StringSlice left, StringSlice right) { }

	// RVA: 0x78194B0 Offset: 0x78194B0 VA: 0x78194B0
	public static bool op_Inequality(StringSlice left, StringSlice right) { }

	// RVA: 0x7805B64 Offset: 0x7805B64 VA: 0x7805B64
	public static string op_Implicit(StringSlice stringSlice) { }

	// RVA: 0x781959C Offset: 0x781959C VA: 0x781959C
	private static void .cctor() { }
}
