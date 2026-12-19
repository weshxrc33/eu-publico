// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
public abstract class SafeHandle : CriticalFinalizerObject, IDisposable // TypeDefIndex: 40860
{

	// Fields
	protected IntPtr handle; // 0x10
	private int _state; // 0x18
	private bool _ownsHandle; // 0x1C
	private bool _fullyInitialized; // 0x1D
	private const int RefCount_Mask = -142376960;
	private const int RefCount_One = 4;

	// Properties
	public bool IsClosed { get; }
	public abstract bool IsInvalid { get; }

	// Methods

	[ReliabilityContract]
	// RVA: 0x8A59064 Offset: 0x8A59064 VA: 0x8A59064
	protected void .ctor(IntPtr invalidHandleValue, bool ownsHandle) { }

	// RVA: 0x8A59104 Offset: 0x8A59104 VA: 0x8A59104 Slot: 1
	protected override void Finalize() { }

	[ReliabilityContract]
	// RVA: 0x8A591B0 Offset: 0x8A591B0 VA: 0x8A591B0
	protected void SetHandle(IntPtr handle) { }

	[ReliabilityContract]
	// RVA: 0x8A591B8 Offset: 0x8A591B8 VA: 0x8A591B8
	public IntPtr DangerousGetHandle() { }

	[ReliabilityContract]
	// RVA: 0x8A591C0 Offset: 0x8A591C0 VA: 0x8A591C0
	public bool get_IsClosed() { }

	[ReliabilityContract]
	//  Slot: 5
	public abstract bool get_IsInvalid();

	[ReliabilityContract]
	// RVA: 0x8A591CC Offset: 0x8A591CC VA: 0x8A591CC
	public void Close() { }

	[ReliabilityContract]
	// RVA: 0x8A59200 Offset: 0x8A59200 VA: 0x8A59200 Slot: 4
	public void Dispose() { }

	[ReliabilityContract]
	// RVA: 0x8A59234 Offset: 0x8A59234 VA: 0x8A59234 Slot: 6
	protected virtual void Dispose(bool disposing) { }

	[ReliabilityContract]
	//  Slot: 7
	protected abstract bool ReleaseHandle();

	[ReliabilityContract]
	// RVA: 0x8A59324 Offset: 0x8A59324 VA: 0x8A59324
	public void SetHandleAsInvalid() { }

	[ReliabilityContract]
	// RVA: 0x8A58484 Offset: 0x8A58484 VA: 0x8A58484
	public void DangerousAddRef(ref bool success) { }

	[ReliabilityContract]
	// RVA: 0x8A58640 Offset: 0x8A58640 VA: 0x8A58640
	public void DangerousRelease() { }

	// RVA: 0x8A59254 Offset: 0x8A59254 VA: 0x8A59254
	private void InternalDispose() { }

	// RVA: 0x8A5930C Offset: 0x8A5930C VA: 0x8A5930C
	private void InternalFinalize() { }

	// RVA: 0x8A593C0 Offset: 0x8A593C0 VA: 0x8A593C0
	private void DangerousReleaseInternal(bool dispose) { }
}
