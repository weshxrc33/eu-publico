// Dll : System.dll
// Namespace: System.IO.Compression
public class GZipStream : Stream // TypeDefIndex: 43317
{

	// Fields
	private DeflateStream _deflateStream; // 0x28

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x8CB9878 Offset: 0x8CB9878 VA: 0x8CB9878
	public void .ctor(Stream stream, CompressionMode mode) { }

	// RVA: 0x8CB9880 Offset: 0x8CB9880 VA: 0x8CB9880
	public void .ctor(Stream stream, CompressionMode mode, bool leaveOpen) { }

	// RVA: 0x8CB9944 Offset: 0x8CB9944 VA: 0x8CB9944 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x8CB9988 Offset: 0x8CB9988 VA: 0x8CB9988 Slot: 10
	public override bool get_CanWrite() { }

	// RVA: 0x8CB99CC Offset: 0x8CB99CC VA: 0x8CB99CC Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x8CB9A10 Offset: 0x8CB9A10 VA: 0x8CB9A10 Slot: 11
	public override long get_Length() { }

	// RVA: 0x8CB9A64 Offset: 0x8CB9A64 VA: 0x8CB9A64 Slot: 12
	public override long get_Position() { }

	// RVA: 0x8CB9AB8 Offset: 0x8CB9AB8 VA: 0x8CB9AB8 Slot: 13
	public override void set_Position(long value) { }

	// RVA: 0x8CB9B0C Offset: 0x8CB9B0C VA: 0x8CB9B0C Slot: 16
	public override void Flush() { }

	// RVA: 0x8CB9B60 Offset: 0x8CB9B60 VA: 0x8CB9B60 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x8CB9BB4 Offset: 0x8CB9BB4 VA: 0x8CB9BB4 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x8CB9C08 Offset: 0x8CB9C08 VA: 0x8CB9C08 Slot: 30
	public override int ReadByte() { }

	// RVA: 0x8CB9C44 Offset: 0x8CB9C44 VA: 0x8CB9C44 Slot: 18
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x8CB9D08 Offset: 0x8CB9D08 VA: 0x8CB9D08 Slot: 19
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x8CB9D5C Offset: 0x8CB9D5C VA: 0x8CB9D5C Slot: 28
	public override int Read(byte[] array, int offset, int count) { }

	// RVA: 0x8CB9DB8 Offset: 0x8CB9DB8 VA: 0x8CB9DB8 Slot: 29
	public override int Read(Span<byte> buffer) { }

	// RVA: 0x8CBA004 Offset: 0x8CBA004 VA: 0x8CBA004 Slot: 22
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	// RVA: 0x8CBA0C8 Offset: 0x8CBA0C8 VA: 0x8CBA0C8 Slot: 23
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x8CBA0D4 Offset: 0x8CBA0D4 VA: 0x8CBA0D4 Slot: 31
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x8CBA130 Offset: 0x8CBA130 VA: 0x8CBA130 Slot: 32
	public override void Write(ReadOnlySpan<byte> buffer) { }

	// RVA: 0x8CBA334 Offset: 0x8CBA334 VA: 0x8CBA334 Slot: 15
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8CBA3F8 Offset: 0x8CBA3F8 VA: 0x8CBA3F8 Slot: 20
	public override Task<int> ReadAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8CBA464 Offset: 0x8CBA464 VA: 0x8CBA464 Slot: 21
	public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8CBA550 Offset: 0x8CBA550 VA: 0x8CBA550 Slot: 24
	public override Task WriteAsync(byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x8CBA5BC Offset: 0x8CBA5BC VA: 0x8CBA5BC Slot: 25
	public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) { }

	// RVA: 0x8CBA6A8 Offset: 0x8CBA6A8 VA: 0x8CBA6A8 Slot: 17
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x8CB9B48 Offset: 0x8CB9B48 VA: 0x8CB9B48
	private void CheckDeflateStream() { }

	// RVA: 0x8CBA6EC Offset: 0x8CBA6EC VA: 0x8CBA6EC
	private static void ThrowStreamClosedException() { }
}
