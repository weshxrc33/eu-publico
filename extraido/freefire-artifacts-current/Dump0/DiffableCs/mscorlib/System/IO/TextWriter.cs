// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public abstract class TextWriter : MarshalByRefObject, IDisposable // TypeDefIndex: 41149
{

	// Fields
	public static readonly TextWriter Null; // 0x0
	private static readonly char[] s_coreNewLine; // 0x8
	protected char[] CoreNewLine; // 0x18
	private string CoreNewLineStr; // 0x20
	private IFormatProvider _internalFormatProvider; // 0x28

	// Properties
	public virtual IFormatProvider FormatProvider { get; }
	public virtual string NewLine { get; }

	// Methods

	// RVA: 0x8A9DDB8 Offset: 0x8A9DDB8 VA: 0x8A9DDB8
	protected void .ctor() { }

	// RVA: 0x8A9D390 Offset: 0x8A9D390 VA: 0x8A9D390
	protected void .ctor(IFormatProvider formatProvider) { }

	// RVA: 0x8A9F9F8 Offset: 0x8A9F9F8 VA: 0x8A9F9F8 Slot: 7
	public virtual IFormatProvider get_FormatProvider() { }

	// RVA: 0x8A9FA74 Offset: 0x8A9FA74 VA: 0x8A9FA74 Slot: 8
	public virtual void Close() { }

	// RVA: 0x8A9FB0C Offset: 0x8A9FB0C VA: 0x8A9FB0C Slot: 9
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8A9FB10 Offset: 0x8A9FB10 VA: 0x8A9FB10 Slot: 6
	public void Dispose() { }

	// RVA: 0x8A9FBA8 Offset: 0x8A9FBA8 VA: 0x8A9FBA8 Slot: 10
	public virtual void Flush() { }

	// RVA: 0x8A9FBAC Offset: 0x8A9FBAC VA: 0x8A9FBAC Slot: 11
	public virtual string get_NewLine() { }

	// RVA: 0x8A9FBB4 Offset: 0x8A9FBB4 VA: 0x8A9FBB4 Slot: 12
	public virtual void Write(char value) { }

	// RVA: 0x8A9FBB8 Offset: 0x8A9FBB8 VA: 0x8A9FBB8 Slot: 13
	public virtual void Write(char[] buffer) { }

	// RVA: 0x8A9FC14 Offset: 0x8A9FC14 VA: 0x8A9FC14 Slot: 14
	public virtual void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8A9FDE4 Offset: 0x8A9FDE4 VA: 0x8A9FDE4 Slot: 15
	public virtual void Write(string value) { }

	// RVA: 0x8A9FE34 Offset: 0x8A9FE34 VA: 0x8A9FE34 Slot: 16
	public virtual void Write(object value) { }

	// RVA: 0x8A9FF7C Offset: 0x8A9FF7C VA: 0x8A9FF7C Slot: 17
	public virtual void WriteLine(string value) { }

	// RVA: 0x8A9FFE0 Offset: 0x8A9FFE0 VA: 0x8A9FFE0 Slot: 18
	public virtual void WriteLine(string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x8AA006C Offset: 0x8AA006C VA: 0x8AA006C Slot: 19
	public virtual void WriteLine(string format, object[] arg) { }

	// RVA: 0x8AA00E0 Offset: 0x8AA00E0 VA: 0x8AA00E0
	public static TextWriter Synchronized(TextWriter writer) { }

	// RVA: 0x8AA0230 Offset: 0x8AA0230 VA: 0x8AA0230
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class NullTextWriter : TextWriter // TypeDefIndex: 41147
{

	// Methods

	// RVA: 0x8AA0370 Offset: 0x8AA0370 VA: 0x8AA0370
	internal void .ctor() { }

	// RVA: 0x8AA0448 Offset: 0x8AA0448 VA: 0x8AA0448 Slot: 14
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8AA044C Offset: 0x8AA044C VA: 0x8AA044C Slot: 15
	public override void Write(string value) { }

	// RVA: 0x8AA0450 Offset: 0x8AA0450 VA: 0x8AA0450 Slot: 17
	public override void WriteLine(string value) { }

	// RVA: 0x8AA0454 Offset: 0x8AA0454 VA: 0x8AA0454 Slot: 12
	public override void Write(char value) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
internal sealed class SyncTextWriter : TextWriter, IDisposable // TypeDefIndex: 41148
{

	// Fields
	private readonly TextWriter _out; // 0x30

	// Properties
	public override IFormatProvider FormatProvider { get; }
	public override string NewLine { get; }

	// Methods

	// RVA: 0x8AA0198 Offset: 0x8AA0198 VA: 0x8AA0198
	internal void .ctor(TextWriter t) { }

	// RVA: 0x8AA0458 Offset: 0x8AA0458 VA: 0x8AA0458 Slot: 7
	public override IFormatProvider get_FormatProvider() { }

	// RVA: 0x8AA0490 Offset: 0x8AA0490 VA: 0x8AA0490 Slot: 11
	public override string get_NewLine() { }

	// RVA: 0x8AA04C8 Offset: 0x8AA04C8 VA: 0x8AA04C8 Slot: 8
	public override void Close() { }

	// RVA: 0x8AA0500 Offset: 0x8AA0500 VA: 0x8AA0500 Slot: 9
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8AA05E4 Offset: 0x8AA05E4 VA: 0x8AA05E4 Slot: 10
	public override void Flush() { }

	// RVA: 0x8AA061C Offset: 0x8AA061C VA: 0x8AA061C Slot: 12
	public override void Write(char value) { }

	// RVA: 0x8AA065C Offset: 0x8AA065C VA: 0x8AA065C Slot: 13
	public override void Write(char[] buffer) { }

	// RVA: 0x8AA06A0 Offset: 0x8AA06A0 VA: 0x8AA06A0 Slot: 14
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8AA06FC Offset: 0x8AA06FC VA: 0x8AA06FC Slot: 15
	public override void Write(string value) { }

	// RVA: 0x8AA0740 Offset: 0x8AA0740 VA: 0x8AA0740 Slot: 16
	public override void Write(object value) { }

	// RVA: 0x8AA0784 Offset: 0x8AA0784 VA: 0x8AA0784 Slot: 17
	public override void WriteLine(string value) { }

	// RVA: 0x8AA07C8 Offset: 0x8AA07C8 VA: 0x8AA07C8 Slot: 18
	public override void WriteLine(string format, object arg0, object arg1, object arg2) { }

	// RVA: 0x8AA0834 Offset: 0x8AA0834 VA: 0x8AA0834 Slot: 19
	public override void WriteLine(string format, object[] arg) { }
}
