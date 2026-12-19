// Dll : mscorlib.dll
// Namespace: System.Globalization
internal class Bootstring // TypeDefIndex: 41277
{

	// Fields
	private readonly char delimiter; // 0x10
	private readonly int base_num; // 0x14
	private readonly int tmin; // 0x18
	private readonly int tmax; // 0x1C
	private readonly int skew; // 0x20
	private readonly int damp; // 0x24
	private readonly int initial_bias; // 0x28
	private readonly int initial_n; // 0x2C

	// Methods

	// RVA: 0x8B27850 Offset: 0x8B27850 VA: 0x8B27850
	public void .ctor(char delimiter, int baseNum, int tmin, int tmax, int skew, int damp, int initialBias, int initialN) { }

	// RVA: 0x8B26C68 Offset: 0x8B26C68 VA: 0x8B26C68
	public string Encode(string s, int offset) { }

	// RVA: 0x8B278C8 Offset: 0x8B278C8 VA: 0x8B278C8
	private char EncodeDigit(int d) { }

	// RVA: 0x8B27968 Offset: 0x8B27968 VA: 0x8B27968
	private int DecodeDigit(char c) { }

	// RVA: 0x8B278E4 Offset: 0x8B278E4 VA: 0x8B278E4
	private int Adapt(int delta, int numPoints, bool firstTime) { }

	// RVA: 0x8B274CC Offset: 0x8B274CC VA: 0x8B274CC
	public string Decode(string s, int offset) { }
}
