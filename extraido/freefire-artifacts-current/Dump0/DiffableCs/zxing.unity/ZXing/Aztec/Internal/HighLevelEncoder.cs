// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
public sealed class HighLevelEncoder // TypeDefIndex: 43101
{

	// Fields
	internal static string[] MODE_NAMES; // 0x0
	internal static readonly int[][] LATCH_TABLE; // 0x8
	internal static readonly int[][] CHAR_MAP; // 0x10
	internal static readonly int[][] SHIFT_TABLE; // 0x18
	private readonly byte[] text; // 0x10
	private readonly Encoding encoding; // 0x18
	private readonly bool disableEci; // 0x20

	// Methods

	// RVA: 0x8EF876C Offset: 0x8EF876C VA: 0x8EF876C
	private static void .cctor() { }

	// RVA: 0x8EF72F8 Offset: 0x8EF72F8 VA: 0x8EF72F8
	public void .ctor(byte[] text, Encoding encoding, bool disableEci) { }

	// RVA: 0x8EF7354 Offset: 0x8EF7354 VA: 0x8EF7354
	public BitArray encode() { }

	// RVA: 0x8EF9B74 Offset: 0x8EF9B74 VA: 0x8EF9B74
	private ICollection<State> updateStateListForChar(IEnumerable<State> states, int index) { }

	// RVA: 0x8EFA0B0 Offset: 0x8EFA0B0 VA: 0x8EFA0B0
	private void updateStateForChar(State state, int index, ICollection<State> result) { }

	// RVA: 0x8EF97F8 Offset: 0x8EF97F8 VA: 0x8EF97F8
	private static ICollection<State> updateStateListForPair(IEnumerable<State> states, int index, int pairCode) { }

	// RVA: 0x8EFBC40 Offset: 0x8EFBC40 VA: 0x8EFBC40
	private static void updateStateForPair(State state, int index, int pairCode, ICollection<State> result) { }

	// RVA: 0x8EFA9D4 Offset: 0x8EFA9D4 VA: 0x8EFA9D4
	private static ICollection<State> simplifyStates(IEnumerable<State> states) { }
}
