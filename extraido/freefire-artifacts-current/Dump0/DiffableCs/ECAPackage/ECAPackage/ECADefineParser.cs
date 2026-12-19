// Dll : ECAPackage.dll
// Namespace: ECAPackage
public class ECADefineParser // TypeDefIndex: 44030
{

	// Fields
	private ECADescriptionFile descriptionFile; // 0x10
	private char[] charsToTrim; // 0x18
	private static char[] splits; // 0x0

	// Methods

	// RVA: 0x78025A0 Offset: 0x78025A0 VA: 0x78025A0
	public void ParseWholeText(string text, ECADescriptionFile descriptionFile) { }

	[IteratorStateMachine]
	// RVA: 0x7803A9C Offset: 0x7803A9C VA: 0x7803A9C
	private IEnumerable<StringSlice> adaptMyString(IEnumerable<string> input) { }

	// RVA: 0x78026C8 Offset: 0x78026C8 VA: 0x78026C8
	private void _parseTexts(IEnumerable<StringSlice> texts, ECADescriptionFile descriptionFile) { }

	// RVA: 0x7804450 Offset: 0x7804450 VA: 0x7804450
	private void setRawLabel(ECADefineBase defineBase, StringSlice rawLabel) { }

	// RVA: 0x7805828 Offset: 0x7805828 VA: 0x7805828
	private string getLabelKey(StringSlice rawLabel) { }

	// RVA: 0x7803D5C Offset: 0x7803D5C VA: 0x7803D5C
	private void checkForwardType(ECADefineParser.LineStruct line) { }

	// RVA: 0x7804848 Offset: 0x7804848 VA: 0x7804848
	private void enterSubs(ECADefineBase parent, IEnumerator<StringSlice> enumerator) { }

	// RVA: 0x7803B64 Offset: 0x7803B64 VA: 0x7803B64
	private void readline(StringSlice text, ECADefineParser.LineStruct parserStruct) { }

	// RVA: 0x7805BEC Offset: 0x7805BEC VA: 0x7805BEC
	private StringSlice cleancomments(StringSlice text) { }

	// RVA: 0x7805D84 Offset: 0x7805D84 VA: 0x7805D84
	private StringSlice getRawLabel(StringSlice text, ECADefineParser.LineStruct line) { }

	// RVA: 0x780609C Offset: 0x780609C VA: 0x780609C
	private StringSlice getHasChildren(StringSlice text, ECADefineParser.LineStruct line) { }

	// RVA: 0x7806248 Offset: 0x7806248 VA: 0x7806248
	private StringSlice getValue(StringSlice text, ECADefineParser.LineStruct line) { }

	// RVA: 0x780650C Offset: 0x780650C VA: 0x780650C
	private StringSlice getType(StringSlice text, ECADefineParser.LineStruct line) { }

	// RVA: 0x78067D0 Offset: 0x78067D0 VA: 0x78067D0
	private void getMainAndName(StringSlice text, ECADefineParser.LineStruct line) { }

	[IteratorStateMachine]
	// RVA: 0x7802640 Offset: 0x7802640 VA: 0x7802640
	private IEnumerable<StringSlice> readLines(string text) { }

	// RVA: 0x7807118 Offset: 0x7807118 VA: 0x7807118
	public void .ctor() { }

	// RVA: 0x78071AC Offset: 0x78071AC VA: 0x78071AC
	private static void .cctor() { }
}

// Dll : ECAPackage.dll
// Namespace: 
private class LineStruct // TypeDefIndex: 44026
{

	// Fields
	public string main; // 0x10
	public string name; // 0x18
	public string type; // 0x20
	public string value; // 0x28
	public StringSlice rawLabel; // 0x30
	public bool hasChildren; // 0x40
	public bool IsAttribute; // 0x41

	// Methods

	// RVA: 0x7803B5C Offset: 0x7803B5C VA: 0x7803B5C
	public void .ctor() { }
}

// Dll : ECAPackage.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 44027
{

	// Fields
	public ECADefineBase it; // 0x10

	// Methods

	// RVA: 0x7804FB4 Offset: 0x7804FB4 VA: 0x7804FB4
	public void .ctor() { }

	// RVA: 0x7807248 Offset: 0x7807248 VA: 0x7807248
	internal bool <_parseTexts>b__0(ECADefineBase x) { }
}

// Dll : ECAPackage.dll
// Namespace: 
[CompilerGenerated]
private sealed class <adaptMyString>d__3 : IEnumerable<StringSlice>, IEnumerable, IEnumerator<StringSlice>, IEnumerator, IDisposable // TypeDefIndex: 44028
{

	// Fields
	private int <>1__state; // 0x10
	private StringSlice <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x28
	private IEnumerable<string> input; // 0x30
	public IEnumerable<string> <>3__input; // 0x38
	private IEnumerator<string> <>7__wrap1; // 0x40

	// Properties
	private StringSlice System.Collections.Generic.IEnumerator<ECAPackage.StringSlice>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7803B24 Offset: 0x7803B24 VA: 0x7803B24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7807274 Offset: 0x7807274 VA: 0x7807274 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x780736C Offset: 0x780736C VA: 0x780736C Slot: 8
	private bool MoveNext() { }

	// RVA: 0x78077FC Offset: 0x78077FC VA: 0x78077FC
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x7807910 Offset: 0x7807910 VA: 0x7807910 Slot: 6
	private StringSlice System.Collections.Generic.IEnumerator<ECAPackage.StringSlice>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x780791C Offset: 0x780791C VA: 0x780791C Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x780795C Offset: 0x780795C VA: 0x780795C Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x78079C4 Offset: 0x78079C4 VA: 0x78079C4 Slot: 4
	private IEnumerator<StringSlice> System.Collections.Generic.IEnumerable<ECAPackage.StringSlice>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x7807A6C Offset: 0x7807A6C VA: 0x7807A6C Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Dll : ECAPackage.dll
// Namespace: 
[CompilerGenerated]
private sealed class <readLines>d__18 : IEnumerable<StringSlice>, IEnumerable, IEnumerator<StringSlice>, IEnumerator, IDisposable // TypeDefIndex: 44029
{

	// Fields
	private int <>1__state; // 0x10
	private StringSlice <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x28
	private string text; // 0x30
	public string <>3__text; // 0x38
	private int <next>5__2; // 0x40

	// Properties
	private StringSlice System.Collections.Generic.IEnumerator<ECAPackage.StringSlice>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x78070E0 Offset: 0x78070E0 VA: 0x78070E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7807A70 Offset: 0x7807A70 VA: 0x7807A70 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7807A74 Offset: 0x7807A74 VA: 0x7807A74 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7807D7C Offset: 0x7807D7C VA: 0x7807D7C Slot: 6
	private StringSlice System.Collections.Generic.IEnumerator<ECAPackage.StringSlice>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7807D88 Offset: 0x7807D88 VA: 0x7807D88 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7807DC8 Offset: 0x7807DC8 VA: 0x7807DC8 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7807E30 Offset: 0x7807E30 VA: 0x7807E30 Slot: 4
	private IEnumerator<StringSlice> System.Collections.Generic.IEnumerable<ECAPackage.StringSlice>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x7807ED8 Offset: 0x7807ED8 VA: 0x7807ED8 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
