// Dll : mscorlib.dll
// Namespace: System.IO
[Serializable]
public abstract class TextReader : MarshalByRefObject, IDisposable // TypeDefIndex: 41146
{

	// Fields
	public static readonly TextReader Null; // 0x0

	// Methods

	// RVA: 0x8A9AECC Offset: 0x8A9AECC VA: 0x8A9AECC
	protected void .ctor() { }

	// RVA: 0x8A9EF1C Offset: 0x8A9EF1C VA: 0x8A9EF1C Slot: 7
	public virtual void Close() { }

	// RVA: 0x8A9EFB4 Offset: 0x8A9EFB4 VA: 0x8A9EFB4 Slot: 6
	public void Dispose() { }

	// RVA: 0x8A9F04C Offset: 0x8A9F04C VA: 0x8A9F04C Slot: 8
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8A9F050 Offset: 0x8A9F050 VA: 0x8A9F050 Slot: 9
	public virtual int Peek() { }

	// RVA: 0x8A9F058 Offset: 0x8A9F058 VA: 0x8A9F058 Slot: 10
	public virtual int Read() { }

	// RVA: 0x8A9F060 Offset: 0x8A9F060 VA: 0x8A9F060 Slot: 11
	public virtual int Read(char[] buffer, int index, int count) { }

	// RVA: 0x8A9F24C Offset: 0x8A9F24C VA: 0x8A9F24C Slot: 12
	public virtual string ReadToEnd() { }

	// RVA: 0x8A9F368 Offset: 0x8A9F368 VA: 0x8A9F368 Slot: 13
	public virtual string ReadLine() { }

	// RVA: 0x8A9F4BC Offset: 0x8A9F4BC VA: 0x8A9F4BC
	public static TextReader Synchronized(TextReader reader) { }

	// RVA: 0x8A9F654 Offset: 0x8A9F654 VA: 0x8A9F654
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class NullTextReader : TextReader // TypeDefIndex: 41144
{

	// Methods

	// RVA: 0x8A9F708 Offset: 0x8A9F708 VA: 0x8A9F708
	public void .ctor() { }

	// RVA: 0x8A9F790 Offset: 0x8A9F790 VA: 0x8A9F790 Slot: 11
	public override int Read(char[] buffer, int index, int count) { }

	// RVA: 0x8A9F798 Offset: 0x8A9F798 VA: 0x8A9F798 Slot: 13
	public override string ReadLine() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
internal sealed class SyncTextReader : TextReader // TypeDefIndex: 41145
{

	// Fields
	internal readonly TextReader _in; // 0x18

	// Methods

	// RVA: 0x8A9F5DC Offset: 0x8A9F5DC VA: 0x8A9F5DC
	internal void .ctor(TextReader t) { }

	// RVA: 0x8A9F7A0 Offset: 0x8A9F7A0 VA: 0x8A9F7A0 Slot: 7
	public override void Close() { }

	// RVA: 0x8A9F7D8 Offset: 0x8A9F7D8 VA: 0x8A9F7D8 Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8A9F8BC Offset: 0x8A9F8BC VA: 0x8A9F8BC Slot: 9
	public override int Peek() { }

	// RVA: 0x8A9F8F4 Offset: 0x8A9F8F4 VA: 0x8A9F8F4 Slot: 10
	public override int Read() { }

	// RVA: 0x8A9F92C Offset: 0x8A9F92C VA: 0x8A9F92C Slot: 11
	public override int Read(char[] buffer, int index, int count) { }

	// RVA: 0x8A9F984 Offset: 0x8A9F984 VA: 0x8A9F984 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x8A9F9C0 Offset: 0x8A9F9C0 VA: 0x8A9F9C0 Slot: 12
	public override string ReadToEnd() { }
}
