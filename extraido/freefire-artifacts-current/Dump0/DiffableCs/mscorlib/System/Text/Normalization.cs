// Dll : mscorlib.dll
// Namespace: System.Text
internal class Normalization // TypeDefIndex: 40448
{

	// Fields
	private static byte* props; // 0x0
	private static int* mappedChars; // 0x8
	private static short* charMapIndex; // 0x10
	private static short* helperIndex; // 0x18
	private static ushort* mapIdxToComposite; // 0x20
	private static byte* combiningClass; // 0x28
	private static object forLock; // 0x30
	public static readonly bool isReady; // 0x38

	// Methods

	// RVA: 0x89C8DF8 Offset: 0x89C8DF8 VA: 0x89C8DF8
	private static uint PropValue(int cp) { }

	// RVA: 0x89C8EC0 Offset: 0x89C8EC0 VA: 0x89C8EC0
	private static int CharMapIdx(int cp) { }

	// RVA: 0x89C8F88 Offset: 0x89C8F88 VA: 0x89C8F88
	private static byte GetCombiningClass(int c) { }

	// RVA: 0x89C906C Offset: 0x89C906C VA: 0x89C906C
	private static int GetPrimaryCompositeFromMapIndex(int src) { }

	// RVA: 0x89C9150 Offset: 0x89C9150 VA: 0x89C9150
	private static int GetPrimaryCompositeHelperIndex(int cp) { }

	// RVA: 0x89C9234 Offset: 0x89C9234 VA: 0x89C9234
	private static string Compose(string source, int checkType) { }

	// RVA: 0x89C94A0 Offset: 0x89C94A0 VA: 0x89C94A0
	private static StringBuilder Combine(string source, int start, int checkType) { }

	// RVA: 0x89C95F4 Offset: 0x89C95F4 VA: 0x89C95F4
	private static void Combine(StringBuilder sb, int i, int checkType) { }

	// RVA: 0x89C9B24 Offset: 0x89C9B24 VA: 0x89C9B24
	private static int CombineHangul(StringBuilder sb, string s, int current) { }

	// RVA: 0x89CA108 Offset: 0x89CA108 VA: 0x89CA108
	private static int Fetch(StringBuilder sb, string s, int i) { }

	// RVA: 0x89C9D7C Offset: 0x89C9D7C VA: 0x89C9D7C
	private static int TryComposeWithPreviousStarter(StringBuilder sb, string s, int current) { }

	// RVA: 0x89CA148 Offset: 0x89CA148 VA: 0x89CA148
	private static int TryCompose(int i, int starter, int candidate) { }

	// RVA: 0x89CA378 Offset: 0x89CA378 VA: 0x89CA378
	private static string Decompose(string source, int checkType) { }

	// RVA: 0x89C934C Offset: 0x89C934C VA: 0x89C934C
	private static void Decompose(string source, ref StringBuilder sb, int checkType) { }

	// RVA: 0x89CA680 Offset: 0x89CA680 VA: 0x89CA680
	private static void ReorderCanonical(string src, ref StringBuilder sb, int start) { }

	// RVA: 0x89CA448 Offset: 0x89CA448 VA: 0x89CA448
	private static void DecomposeChar(ref StringBuilder sb, ref int[] buf, string s, int i, int checkType, ref int start) { }

	// RVA: 0x89C9760 Offset: 0x89C9760 VA: 0x89C9760
	public static NormalizationCheck QuickCheck(char c, int type) { }

	// RVA: 0x89CAC68 Offset: 0x89CAC68 VA: 0x89CAC68
	private static int GetCanonicalHangul(int s, int[] buf, int bufIdx) { }

	// RVA: 0x89CA968 Offset: 0x89CA968 VA: 0x89CA968
	private static int GetCanonical(int c, int[] buf, int bufIdx, int checkType) { }

	// RVA: 0x89CAD44 Offset: 0x89CAD44 VA: 0x89CAD44
	public static string Normalize(string source, NormalizationForm normalizationForm) { }

	// RVA: 0x89CAEFC Offset: 0x89CAEFC VA: 0x89CAEFC
	public static string Normalize(string source, int type) { }

	// RVA: 0x89CB040 Offset: 0x89CB040 VA: 0x89CB040
	private static void load_normalization_resource(out IntPtr props, out IntPtr mappedChars, out IntPtr charMapIndex, out IntPtr helperIndex, out IntPtr mapIdxToComposite, out IntPtr combiningClass) { }

	// RVA: 0x89CB044 Offset: 0x89CB044 VA: 0x89CB044
	private static void .cctor() { }
}
