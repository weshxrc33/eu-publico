// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexInterpreter : RegexRunner // TypeDefIndex: 43213
{

	// Fields
	private readonly RegexCode _code; // 0x80
	private readonly CultureInfo _culture; // 0x88
	private int _operator; // 0x90
	private int _codepos; // 0x94
	private bool _rightToLeft; // 0x98
	private bool _caseInsensitive; // 0x99

	// Methods

	// RVA: 0x8CA1730 Offset: 0x8CA1730 VA: 0x8CA1730
	public void .ctor(RegexCode code, CultureInfo culture) { }

	// RVA: 0x8CA1788 Offset: 0x8CA1788 VA: 0x8CA1788 Slot: 6
	protected override void InitTrackCount() { }

	// RVA: 0x8CA17A8 Offset: 0x8CA17A8 VA: 0x8CA17A8
	private void Advance(int i) { }

	// RVA: 0x8CA1830 Offset: 0x8CA1830 VA: 0x8CA1830
	private void Goto(int newpos) { }

	// RVA: 0x8CA192C Offset: 0x8CA192C VA: 0x8CA192C
	private void Textto(int newpos) { }

	// RVA: 0x8CA1934 Offset: 0x8CA1934 VA: 0x8CA1934
	private void Trackto(int newpos) { }

	// RVA: 0x8CA1958 Offset: 0x8CA1958 VA: 0x8CA1958
	private int Textstart() { }

	// RVA: 0x8CA1960 Offset: 0x8CA1960 VA: 0x8CA1960
	private int Textpos() { }

	// RVA: 0x8CA1968 Offset: 0x8CA1968 VA: 0x8CA1968
	private int Trackpos() { }

	// RVA: 0x8CA198C Offset: 0x8CA198C VA: 0x8CA198C
	private void TrackPush() { }

	// RVA: 0x8CA19D0 Offset: 0x8CA19D0 VA: 0x8CA19D0
	private void TrackPush(int I1) { }

	// RVA: 0x8CA1A2C Offset: 0x8CA1A2C VA: 0x8CA1A2C
	private void TrackPush(int I1, int I2) { }

	// RVA: 0x8CA1AA0 Offset: 0x8CA1AA0 VA: 0x8CA1AA0
	private void TrackPush(int I1, int I2, int I3) { }

	// RVA: 0x8CA1B2C Offset: 0x8CA1B2C VA: 0x8CA1B2C
	private void TrackPush2(int I1) { }

	// RVA: 0x8CA1B8C Offset: 0x8CA1B8C VA: 0x8CA1B8C
	private void TrackPush2(int I1, int I2) { }

	// RVA: 0x8CA1C04 Offset: 0x8CA1C04 VA: 0x8CA1C04
	private void Backtrack() { }

	// RVA: 0x8CA1810 Offset: 0x8CA1810 VA: 0x8CA1810
	private void SetOperator(int op) { }

	// RVA: 0x8CA1D18 Offset: 0x8CA1D18 VA: 0x8CA1D18
	private void TrackPop() { }

	// RVA: 0x8CA1D28 Offset: 0x8CA1D28 VA: 0x8CA1D28
	private void TrackPop(int framesize) { }

	// RVA: 0x8CA1D38 Offset: 0x8CA1D38 VA: 0x8CA1D38
	private int TrackPeek() { }

	// RVA: 0x8CA1D74 Offset: 0x8CA1D74 VA: 0x8CA1D74
	private int TrackPeek(int i) { }

	// RVA: 0x8CA1DB4 Offset: 0x8CA1DB4 VA: 0x8CA1DB4
	private void StackPush(int I1) { }

	// RVA: 0x8CA1DF4 Offset: 0x8CA1DF4 VA: 0x8CA1DF4
	private void StackPush(int I1, int I2) { }

	// RVA: 0x8CA1E4C Offset: 0x8CA1E4C VA: 0x8CA1E4C
	private void StackPop() { }

	// RVA: 0x8CA1E5C Offset: 0x8CA1E5C VA: 0x8CA1E5C
	private void StackPop(int framesize) { }

	// RVA: 0x8CA1E6C Offset: 0x8CA1E6C VA: 0x8CA1E6C
	private int StackPeek() { }

	// RVA: 0x8CA1EA8 Offset: 0x8CA1EA8 VA: 0x8CA1EA8
	private int StackPeek(int i) { }

	// RVA: 0x8CA1EE8 Offset: 0x8CA1EE8 VA: 0x8CA1EE8
	private int Operator() { }

	// RVA: 0x8CA1EF0 Offset: 0x8CA1EF0 VA: 0x8CA1EF0
	private int Operand(int i) { }

	// RVA: 0x8CA1F38 Offset: 0x8CA1F38 VA: 0x8CA1F38
	private int Leftchars() { }

	// RVA: 0x8CA1F48 Offset: 0x8CA1F48 VA: 0x8CA1F48
	private int Rightchars() { }

	// RVA: 0x8CA1F58 Offset: 0x8CA1F58 VA: 0x8CA1F58
	private int Bump() { }

	// RVA: 0x8CA1F6C Offset: 0x8CA1F6C VA: 0x8CA1F6C
	private int Forwardchars() { }

	// RVA: 0x8CA1F98 Offset: 0x8CA1F98 VA: 0x8CA1F98
	private char Forwardcharnext() { }

	// RVA: 0x8CA204C Offset: 0x8CA204C VA: 0x8CA204C
	private bool Stringmatch(string str) { }

	// RVA: 0x8CA21E4 Offset: 0x8CA21E4 VA: 0x8CA21E4
	private bool Refmatch(int index, int len) { }

	// RVA: 0x8CA23CC Offset: 0x8CA23CC VA: 0x8CA23CC
	private void Backwardnext() { }

	// RVA: 0x8CA23F8 Offset: 0x8CA23F8 VA: 0x8CA23F8
	private char CharAt(int j) { }

	// RVA: 0x8CA2414 Offset: 0x8CA2414 VA: 0x8CA2414 Slot: 5
	protected override bool FindFirstChar() { }

	// RVA: 0x8CA282C Offset: 0x8CA282C VA: 0x8CA282C Slot: 4
	protected override void Go() { }
}
