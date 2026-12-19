// Dll : System.dll
// Namespace: System.Text.RegularExpressions
public abstract class RegexRunner // TypeDefIndex: 43220
{

	// Fields
	protected internal int runtextbeg; // 0x10
	protected internal int runtextend; // 0x14
	protected internal int runtextstart; // 0x18
	protected internal string runtext; // 0x20
	protected internal int runtextpos; // 0x28
	protected internal int[] runtrack; // 0x30
	protected internal int runtrackpos; // 0x38
	protected internal int[] runstack; // 0x40
	protected internal int runstackpos; // 0x48
	protected internal int[] runcrawl; // 0x50
	protected internal int runcrawlpos; // 0x58
	protected internal int runtrackcount; // 0x5C
	protected internal Match runmatch; // 0x60
	protected internal Regex runregex; // 0x68
	private int _timeout; // 0x70
	private bool _ignoreTimeout; // 0x74
	private int _timeoutOccursAt; // 0x78
	private const int TimeoutCheckFrequency = 1000;
	private int _timeoutChecksToSkip; // 0x7C

	// Methods

	// RVA: 0x8CA1780 Offset: 0x8CA1780 VA: 0x8CA1780
	protected internal void .ctor() { }

	// RVA: 0x8CAE7B8 Offset: 0x8CAE7B8 VA: 0x8CAE7B8
	protected internal Match Scan(Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick, TimeSpan timeout) { }

	// RVA: 0x8CAEB94 Offset: 0x8CAEB94 VA: 0x8CAEB94
	private void StartTimeoutWatch() { }

	// RVA: 0x8CA4890 Offset: 0x8CA4890 VA: 0x8CA4890
	protected void CheckTimeout() { }

	// RVA: 0x8CAEEAC Offset: 0x8CAEEAC VA: 0x8CAEEAC
	private void DoCheckTimeout() { }

	//  Slot: 4
	protected abstract void Go();

	//  Slot: 5
	protected abstract bool FindFirstChar();

	//  Slot: 6
	protected abstract void InitTrackCount();

	// RVA: 0x8CAEBD4 Offset: 0x8CAEBD4 VA: 0x8CAEBD4
	private void InitMatch() { }

	// RVA: 0x8CAEE38 Offset: 0x8CAEE38 VA: 0x8CAEE38
	private Match TidyMatch(bool quick) { }

	// RVA: 0x8CA18DC Offset: 0x8CA18DC VA: 0x8CA18DC
	protected void EnsureStorage() { }

	// RVA: 0x8CA4BC4 Offset: 0x8CA4BC4 VA: 0x8CA4BC4
	protected bool IsBoundary(int index, int startpos, int endpos) { }

	// RVA: 0x8CA4CD0 Offset: 0x8CA4CD0 VA: 0x8CA4CD0
	protected bool IsECMABoundary(int index, int startpos, int endpos) { }

	// RVA: 0x8CAF03C Offset: 0x8CAF03C VA: 0x8CAF03C
	protected void DoubleTrack() { }

	// RVA: 0x8CAEF88 Offset: 0x8CAEF88 VA: 0x8CAEF88
	protected void DoubleStack() { }

	// RVA: 0x8CAF0F0 Offset: 0x8CAF0F0 VA: 0x8CAF0F0
	protected void DoubleCrawl() { }

	// RVA: 0x8CAF1A4 Offset: 0x8CAF1A4 VA: 0x8CAF1A4
	protected void Crawl(int i) { }

	// RVA: 0x8CAF204 Offset: 0x8CAF204 VA: 0x8CAF204
	protected int Popcrawl() { }

	// RVA: 0x8CA4BA0 Offset: 0x8CA4BA0 VA: 0x8CA4BA0
	protected int Crawlpos() { }

	// RVA: 0x8CA4A88 Offset: 0x8CA4A88 VA: 0x8CA4A88
	protected void Capture(int capnum, int start, int end) { }

	// RVA: 0x8CA48E0 Offset: 0x8CA48E0 VA: 0x8CA48E0
	protected void TransferCapture(int capnum, int uncapnum, int start, int end) { }

	// RVA: 0x8CA4B38 Offset: 0x8CA4B38 VA: 0x8CA4B38
	protected void Uncapture() { }

	// RVA: 0x8CA48A0 Offset: 0x8CA48A0 VA: 0x8CA48A0
	protected bool IsMatched(int cap) { }

	// RVA: 0x8CA4DDC Offset: 0x8CA4DDC VA: 0x8CA4DDC
	protected int MatchIndex(int cap) { }

	// RVA: 0x8CA4E1C Offset: 0x8CA4E1C VA: 0x8CA4E1C
	protected int MatchLength(int cap) { }
}
