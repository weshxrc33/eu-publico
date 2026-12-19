// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[Serializable]
public class Match : Group // TypeDefIndex: 43196
{

	// Fields
	internal GroupCollection _groupcoll; // 0x40
	internal Regex _regex; // 0x48
	internal int _textbeg; // 0x50
	internal int _textpos; // 0x54
	internal int _textend; // 0x58
	internal int _textstart; // 0x5C
	internal int[][] _matches; // 0x60
	internal int[] _matchcount; // 0x68
	internal bool _balancing; // 0x70
	[CompilerGenerated]
	private static readonly Match <Empty>k__BackingField; // 0x0

	// Properties
	public static Match Empty { get; }
	public virtual GroupCollection Groups { get; }

	// Methods

	// RVA: 0x8C8FBE4 Offset: 0x8C8FBE4 VA: 0x8C8FBE4
	internal void .ctor(Regex regex, int capcount, string text, int begpos, int len, int startpos) { }

	[CompilerGenerated]
	// RVA: 0x8C8FD98 Offset: 0x8C8FD98 VA: 0x8C8FD98
	public static Match get_Empty() { }

	// RVA: 0x8C8FE14 Offset: 0x8C8FE14 VA: 0x8C8FE14 Slot: 4
	internal virtual void Reset(Regex regex, string text, int textbeg, int textend, int textstart) { }

	// RVA: 0x8C8FE9C Offset: 0x8C8FE9C VA: 0x8C8FE9C Slot: 5
	public virtual GroupCollection get_Groups() { }

	// RVA: 0x8C8FF58 Offset: 0x8C8FF58 VA: 0x8C8FF58
	public Match NextMatch() { }

	// RVA: 0x8C90298 Offset: 0x8C90298 VA: 0x8C90298 Slot: 6
	internal virtual ReadOnlySpan<char> GroupToStringImpl(int groupnum) { }

	// RVA: 0x8C9043C Offset: 0x8C9043C VA: 0x8C9043C
	internal ReadOnlySpan<char> LastGroupToStringImpl() { }

	// RVA: 0x8C90488 Offset: 0x8C90488 VA: 0x8C90488 Slot: 7
	internal virtual void AddMatch(int cap, int start, int len) { }

	// RVA: 0x8C9067C Offset: 0x8C9067C VA: 0x8C9067C Slot: 8
	internal virtual void BalanceMatch(int cap) { }

	// RVA: 0x8C907AC Offset: 0x8C907AC VA: 0x8C907AC Slot: 9
	internal virtual void RemoveMatch(int cap) { }

	// RVA: 0x8C907E8 Offset: 0x8C907E8 VA: 0x8C907E8 Slot: 10
	internal virtual bool IsMatched(int cap) { }

	// RVA: 0x8C90880 Offset: 0x8C90880 VA: 0x8C90880 Slot: 11
	internal virtual int MatchIndex(int cap) { }

	// RVA: 0x8C90914 Offset: 0x8C90914 VA: 0x8C90914 Slot: 12
	internal virtual int MatchLength(int cap) { }

	// RVA: 0x8C909A8 Offset: 0x8C909A8 VA: 0x8C909A8 Slot: 13
	internal virtual void Tidy(int textpos) { }

	// RVA: 0x8C90B18 Offset: 0x8C90B18 VA: 0x8C90B18
	private static void .cctor() { }

	// RVA: 0x8C90BB8 Offset: 0x8C90BB8 VA: 0x8C90BB8
	internal void .ctor() { }
}
