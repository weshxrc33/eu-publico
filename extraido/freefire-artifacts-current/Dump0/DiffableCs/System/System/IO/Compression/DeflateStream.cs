// Dll : System.dll
// Namespace: System.IO.Compression
public class DeflateStream : Stream // TypeDefIndex: 43320
{

	// Fields
	private Stream base_stream; // 0x28
	private CompressionMode mode; // 0x30
	private bool leaveOpen; // 0x34
	private bool disposed; // 0x35
	private DeflateStreamNative native; // 0x38

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x8CB993C Offset: 0x8CB993C VA: 0x8CB993C
	internal void .ctor(Stream stream, CompressionMode mode, bool leaveOpen, int windowsBits) { }

	// RVA: 0x8CBA744 Offset: 0x8CBA744 VA: 0x8CBA744
	internal void .ctor(Stream compressedStream, CompressionMode mode, bool leaveOpen, bool gzip) { }

	// RVA: 0x8CBAB90 Offset: 0x8CBAB90 VA: 0x8CBAB90 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8CBAC40 Offset: 0x8CBAC40 VA: 0x8CBAC40 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8CBAE7C Offset: 0x8CBAE7C VA: 0x8CBAE7C
	private int ReadInternal(byte[] array, int offset, int count) { }

	// RVA: 0x8CBA548 Offset: 0x8CBA548 VA: 0x8CBA548
	internal ValueTask<int> ReadAsyncMemory(Memory<byte> destination, CancellationToken cancellationToken) { }

	// RVA: 0x8CB9EA4 Offset: 0x8CB9EA4 VA: 0x8CB9EA4
	internal int ReadCore(Span<byte> destination) { }

	// RVA: 0x8CBAF9C Offset: 0x8CBAF9C VA: 0x8CBAF9C Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x8CBB1C8 Offset: 0x8CBB1C8 VA: 0x8CBB1C8
	private void WriteInternal(byte[] array, int offset, int count) { }

	// RVA: 0x8CBA6A0 Offset: 0x8CBA6A0 VA: 0x8CBA6A0
	internal ValueTask WriteAsyncMemory(ReadOnlyMemory<byte> source, CancellationToken cancellationToken) { }

	// RVA: 0x8CBA294 Offset: 0x8CBA294 VA: 0x8CBA294
	internal void WriteCore(ReadOnlySpan<byte> source) { }

	// RVA: 0x8CBB2E0 Offset: 0x8CBB2E0 VA: 0x8CBB2E0 Slot: 31
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x8CBB528 Offset: 0x8CBB528 VA: 0x8CBB528 Slot: 16
	public override void Flush() { }

	// RVA: 0x8CBB698 Offset: 0x8CBB698 VA: 0x8CBB698 Slot: 18
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x8CBBBC4 Offset: 0x8CBBBC4 VA: 0x8CBBBC4 Slot: 22
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x8CBC0F0 Offset: 0x8CBC0F0 VA: 0x8CBC0F0 Slot: 19
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8CBC290 Offset: 0x8CBC290 VA: 0x8CBC290 Slot: 23
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x8CBC3FC Offset: 0x8CBC3FC VA: 0x8CBC3FC Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x8CBC43C Offset: 0x8CBC43C VA: 0x8CBC43C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x8CBC47C Offset: 0x8CBC47C VA: 0x8CBC47C Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8CBC4D4 Offset: 0x8CBC4D4 VA: 0x8CBC4D4 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8CBC4DC Offset: 0x8CBC4DC VA: 0x8CBC4DC Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8CBC538 Offset: 0x8CBC538 VA: 0x8CBC538 Slot: 11
	public override long get_Length() { }

	// RVA: 0x8CBC578 Offset: 0x8CBC578 VA: 0x8CBC578 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8CBC5B8 Offset: 0x8CBC5B8 VA: 0x8CBC5B8 Slot: 13
	public override void set_Position(long value) { }
}

// Dll : System.dll
// Namespace: 
private sealed class ReadMethod : MulticastDelegate // TypeDefIndex: 43318
{

	// Methods

	// RVA: 0x8CBBA34 Offset: 0x8CBBA34 VA: 0x8CBBA34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8CBC6D8 Offset: 0x8CBC6D8 VA: 0x8CBC6D8 Slot: 13
	public virtual int Invoke(byte[] array, int offset, int count);

	// RVA: 0x8CBBAF0 Offset: 0x8CBBAF0 VA: 0x8CBBAF0 Slot: 14
	public virtual IAsyncResult BeginInvoke(byte[] array, int offset, int count, AsyncCallback callback, object object);

	// RVA: 0x8CBC264 Offset: 0x8CBC264 VA: 0x8CBC264 Slot: 15
	public virtual int EndInvoke(IAsyncResult result);
}

// Dll : System.dll
// Namespace: 
private sealed class WriteMethod : MulticastDelegate // TypeDefIndex: 43319
{

	// Methods

	// RVA: 0x8CBBF60 Offset: 0x8CBBF60 VA: 0x8CBBF60
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8CBC7B4 Offset: 0x8CBC7B4 VA: 0x8CBC7B4 Slot: 13
	public virtual void Invoke(byte[] array, int offset, int count);

	// RVA: 0x8CBC01C Offset: 0x8CBC01C VA: 0x8CBC01C Slot: 14
	public virtual IAsyncResult BeginInvoke(byte[] array, int offset, int count, AsyncCallback callback, object object);

	// RVA: 0x8CBC3F0 Offset: 0x8CBC3F0 VA: 0x8CBC3F0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
