// Dll : mscorlib.dll
// Namespace: System.Buffers
[EventSource(Guid = "0866B2B8-5CEF-5DB9-2612-0C0FFD814A44", Name = "System.Buffers.ArrayPoolEventSource")]
internal sealed class ArrayPoolEventSource : EventSource // TypeDefIndex: 41413
{

	// Fields
	internal static readonly ArrayPoolEventSource Log; // 0x0

	// Methods

	// RVA: 0x8B36168 Offset: 0x8B36168 VA: 0x8B36168
	private void .ctor() { }

	[Event(1, )]
	// RVA: 0x8B3620C Offset: 0x8B3620C VA: 0x8B3620C
	internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId) { }

	[Event(2, )]
	// RVA: 0x8B36320 Offset: 0x8B36320 VA: 0x8B36320
	internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, ArrayPoolEventSource.BufferAllocatedReason reason) { }

	[Event(3, )]
	// RVA: 0x8B36450 Offset: 0x8B36450 VA: 0x8B36450
	internal void BufferReturned(int bufferId, int bufferSize, int poolId) { }

	[Event(4, )]
	// RVA: 0x8B36468 Offset: 0x8B36468 VA: 0x8B36468
	internal void BufferTrimmed(int bufferId, int bufferSize, int poolId) { }

	[Event(5, )]
	// RVA: 0x8B36480 Offset: 0x8B36480 VA: 0x8B36480
	internal void BufferTrimPoll(int milliseconds, int pressure) { }

	// RVA: 0x8B36494 Offset: 0x8B36494 VA: 0x8B36494
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum BufferAllocatedReason // TypeDefIndex: 41412
{

	// Fields
	public int value__; // 0x0
	public const ArrayPoolEventSource.BufferAllocatedReason Pooled = 0;
	public const ArrayPoolEventSource.BufferAllocatedReason OverMaximumSize = 1;
	public const ArrayPoolEventSource.BufferAllocatedReason PoolExhausted = 2;
}
