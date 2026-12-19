// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public struct ExactNumber : IEquatable<ExactNumber>, IFormattable // TypeDefIndex: 38356
{

	// Fields
	private long mantissa; // 0x0
	private int exp; // 0x8
	private const ulong Limit = 1000000000000000000;

	// Properties
	public long Mantissa { get; }
	public int Exponent { get; }

	// Methods

	// RVA: 0x6F839E4 Offset: 0x6F839E4 VA: 0x6F839E4
	public long get_Mantissa() { }

	// RVA: 0x6F83A94 Offset: 0x6F83A94 VA: 0x6F83A94
	public int get_Exponent() { }

	// RVA: 0x6F83B44 Offset: 0x6F83B44 VA: 0x6F83B44
	public static bool TryFromParts(long m, long e, out ExactNumber result) { }

	// RVA: 0x6F83C54 Offset: 0x6F83C54 VA: 0x6F83C54
	private static ulong Magnitude(long m) { }

	// RVA: 0x6F83CB0 Offset: 0x6F83CB0 VA: 0x6F83CB0
	private static int Digits(ulong m) { }

	// RVA: 0x6F83D30 Offset: 0x6F83D30 VA: 0x6F83D30
	private static ulong Pow10(int n) { }

	// RVA: 0x6F83DF8 Offset: 0x6F83DF8 VA: 0x6F83DF8
	private static bool Normalize(ExactNumber.Wide a, long e, bool negative, out ExactNumber result) { }

	// RVA: 0x6F84054 Offset: 0x6F84054 VA: 0x6F84054
	private static ExactNumber Require(bool ok, ExactNumber value) { }

	// RVA: 0x6F84144 Offset: 0x6F84144 VA: 0x6F84144
	public ExactNumber CreateByInt(long value) { }

	// RVA: 0x6F8421C Offset: 0x6F8421C VA: 0x6F8421C
	public ExactNumber Create(double value) { }

	// RVA: 0x6F84F14 Offset: 0x6F84F14 VA: 0x6F84F14
	public ExactNumber CreateByNumber(float value) { }

	// RVA: 0x6F84FD0 Offset: 0x6F84FD0 VA: 0x6F84FD0
	public ExactNumber SetByInt(long value) { }

	// RVA: 0x6F850A8 Offset: 0x6F850A8 VA: 0x6F850A8
	public ExactNumber SetByFloat(double value) { }

	// RVA: 0x6F8514C Offset: 0x6F8514C VA: 0x6F8514C
	public ExactNumber CreateByDecimal(Decimal value) { }

	// RVA: 0x6F85634 Offset: 0x6F85634 VA: 0x6F85634
	public ExactNumber CreateByString(string value) { }

	// RVA: 0x6F85A98 Offset: 0x6F85A98 VA: 0x6F85A98
	public ExactNumber Clone() { }

	// RVA: 0x6F856B0 Offset: 0x6F856B0 VA: 0x6F856B0
	public static bool TryParse(string s, int extraExponent, out ExactNumber result) { }

	// RVA: 0x6F85B50 Offset: 0x6F85B50 VA: 0x6F85B50
	public ExactNumber Abs() { }

	// RVA: 0x6F85C18 Offset: 0x6F85C18 VA: 0x6F85C18
	public ExactNumber Negate() { }

	// RVA: 0x6F85CD8 Offset: 0x6F85CD8 VA: 0x6F85CD8
	public static ExactNumberCmpType ExactNumberCmp(ExactNumber a, ExactNumber b) { }

	// RVA: 0x6F86104 Offset: 0x6F86104 VA: 0x6F86104
	public static bool TryAdd(ExactNumber a, ExactNumber b, out ExactNumber result) { }

	// RVA: 0x6F8661C Offset: 0x6F8661C VA: 0x6F8661C
	public static ExactNumber ExactNumberAdd(ExactNumber a, ExactNumber b) { }

	// RVA: 0x6F866C4 Offset: 0x6F866C4 VA: 0x6F866C4
	public static ExactNumber ExactNumberSub(ExactNumber a, ExactNumber b) { }

	// RVA: 0x6F86798 Offset: 0x6F86798 VA: 0x6F86798
	public static bool TryMultiply(ExactNumber a, ExactNumber b, out ExactNumber r) { }

	// RVA: 0x6F869D0 Offset: 0x6F869D0 VA: 0x6F869D0
	public static ExactNumber ExactNumberMul(ExactNumber a, ExactNumber b) { }

	// RVA: 0x6F86A78 Offset: 0x6F86A78 VA: 0x6F86A78
	public static bool TryDivide(ExactNumber a, ExactNumber b, out ExactNumber result) { }

	// RVA: 0x6F86E64 Offset: 0x6F86E64 VA: 0x6F86E64
	public static ExactNumber ExactNumberQuo(ExactNumber a, ExactNumber b) { }

	// RVA: 0x6F86F30 Offset: 0x6F86F30 VA: 0x6F86F30
	private ExactNumber Integer(int mode) { }

	// RVA: 0x6F8715C Offset: 0x6F8715C VA: 0x6F8715C
	public ExactNumber Floor() { }

	// RVA: 0x6F87214 Offset: 0x6F87214 VA: 0x6F87214
	public ExactNumber Ceil() { }

	// RVA: 0x6F872CC Offset: 0x6F872CC VA: 0x6F872CC
	public ExactNumber Round() { }

	// RVA: 0x6F87384 Offset: 0x6F87384 VA: 0x6F87384
	public int ToInt32() { }

	// RVA: 0x6F8763C Offset: 0x6F8763C VA: 0x6F8763C
	public double ToFloat64() { }

	// RVA: 0x6F8779C Offset: 0x6F8779C VA: 0x6F8779C
	public float ToFloat32() { }

	// RVA: 0x6F8786C Offset: 0x6F8786C VA: 0x6F8786C
	public static bool TryCreateFromNumber(object value, out ExactNumber result) { }

	// RVA: 0x6F87A84 Offset: 0x6F87A84 VA: 0x6F87A84
	public static ExactNumber Pow(ExactNumber a, ExactNumber b) { }

	// RVA: 0x6F87BCC Offset: 0x6F87BCC VA: 0x6F87BCC
	public static ExactNumber Log(ExactNumber a, ExactNumber b) { }

	[IDTag(0)]
	// RVA: 0x6F87D2C Offset: 0x6F87D2C VA: 0x6F87D2C Slot: 4
	public bool Equals(ExactNumber other) { }

	[IDTag(1)]
	// RVA: 0x6F87E74 Offset: 0x6F87E74 VA: 0x6F87E74 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x6F87FBC Offset: 0x6F87FBC VA: 0x6F87FBC Slot: 2
	public override int GetHashCode() { }

	[IDTag(1)]
	// RVA: 0x6F880AC Offset: 0x6F880AC VA: 0x6F880AC Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x6F88C24 Offset: 0x6F88C24 VA: 0x6F88C24
	public bool TryFormat(char[] buffer, int offset, out int written) { }

	[IDTag(0)]
	// RVA: 0x6F892C0 Offset: 0x6F892C0 VA: 0x6F892C0 Slot: 3
	public override string ToString() { }

	// RVA: 0x6F893C8 Offset: 0x6F893C8 VA: 0x6F893C8
	private static ulong DisplayRound(ulong m, long drop) { }

	// RVA: 0x6F894EC Offset: 0x6F894EC VA: 0x6F894EC
	private static string General(ulong m, long e, bool negative) { }

	// RVA: 0x6F881F0 Offset: 0x6F881F0 VA: 0x6F881F0
	public string ToFormatString(string format) { }

	// RVA: 0x6F84290 Offset: 0x6F84290 VA: 0x6F84290
	private static ExactNumber FromDouble(double value) { }

	// RVA: 0x6F8A16C Offset: 0x6F8A16C VA: 0x6F8A16C
	public string <>iFixBaseProxy_ToString() { }

	// RVA: 0x6F8A24C Offset: 0x6F8A24C VA: 0x6F8A24C
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x6F8A33C Offset: 0x6F8A33C VA: 0x6F8A33C
	public int <>iFixBaseProxy_GetHashCode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct Wide // TypeDefIndex: 38354
{

	// Fields
	public ulong Hi; // 0x0
	public ulong Lo; // 0x8

	// Methods

	// RVA: 0x6F8420C Offset: 0x6F8420C VA: 0x6F8420C
	public void .ctor(ulong lo) { }

	// RVA: 0x6F8693C Offset: 0x6F8693C VA: 0x6F8693C
	public static ExactNumber.Wide Mul(ulong a, ulong b) { }

	// RVA: 0x6F854B4 Offset: 0x6F854B4 VA: 0x6F854B4
	public ExactNumber.Wide Scale(int n) { }

	// RVA: 0x6F864EC Offset: 0x6F864EC VA: 0x6F864EC
	public int Compare(ExactNumber.Wide b) { }

	// RVA: 0x6F855AC Offset: 0x6F855AC VA: 0x6F855AC
	public ExactNumber.Wide Add(ExactNumber.Wide b) { }

	// RVA: 0x6F86594 Offset: 0x6F86594 VA: 0x6F86594
	public ExactNumber.Wide Sub(ExactNumber.Wide b) { }

	// RVA: 0x6F83F68 Offset: 0x6F83F68 VA: 0x6F83F68
	public ExactNumber.Wide Div(ulong d, out ulong remainder) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct BinaryBuffer // TypeDefIndex: 38355
{

	// Fields
	private ulong v0; // 0x0
	private ulong v1; // 0x8
	private ulong v2; // 0x10
	private ulong v3; // 0x18
	private ulong v4; // 0x20
	private ulong v5; // 0x28
	private ulong v6; // 0x30
	private ulong v7; // 0x38
	private ulong v8; // 0x40
	private ulong v9; // 0x48
	private ulong v10; // 0x50
	private ulong v11; // 0x58
	private ulong v12; // 0x60
	private ulong v13; // 0x68
	private ulong v14; // 0x70
	private ulong v15; // 0x78
	private ulong v16; // 0x80
	private ulong v17; // 0x88

	// Methods

	// RVA: 0x6F8A5E4 Offset: 0x6F8A5E4 VA: 0x6F8A5E4
	public ulong Get(int i) { }

	// RVA: 0x6F898CC Offset: 0x6F898CC VA: 0x6F898CC
	public void Set(int i, ulong value) { }

	// RVA: 0x6F89B30 Offset: 0x6F89B30 VA: 0x6F89B30
	public void Multiply(uint m) { }

	// RVA: 0x6F89AB8 Offset: 0x6F89AB8 VA: 0x6F89AB8
	public void Shift(int n) { }

	// RVA: 0x6F89C34 Offset: 0x6F89C34 VA: 0x6F89C34
	public int Compare(ExactNumber.BinaryBuffer b) { }

	// RVA: 0x6F89F78 Offset: 0x6F89F78 VA: 0x6F89F78
	public void Subtract(ExactNumber.BinaryBuffer b) { }

	// RVA: 0x6F8A074 Offset: 0x6F8A074 VA: 0x6F8A074
	public void Add(ExactNumber.BinaryBuffer b) { }
}
