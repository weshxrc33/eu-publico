// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal class TaskExceptionHolder // TypeDefIndex: 40380
{

	// Fields
	private static readonly bool s_failFastOnUnobservedException; // 0x0
	private readonly Task m_task; // 0x10
	private LowLevelListWithIList<ExceptionDispatchInfo> m_faultExceptions; // 0x18
	private ExceptionDispatchInfo m_cancellationException; // 0x20
	private bool m_isHandled; // 0x28

	// Properties
	internal bool ContainsFaultList { get; }

	// Methods

	// RVA: 0x8C01190 Offset: 0x8C01190 VA: 0x8C01190
	internal void .ctor(Task task) { }

	// RVA: 0x8C0A4CC Offset: 0x8C0A4CC VA: 0x8C0A4CC
	private static bool ShouldFailFastOnUnobservedException() { }

	// RVA: 0x8C0A4D4 Offset: 0x8C0A4D4 VA: 0x8C0A4D4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8C00B64 Offset: 0x8C00B64 VA: 0x8C00B64
	internal bool get_ContainsFaultList() { }

	// RVA: 0x8C011C4 Offset: 0x8C011C4 VA: 0x8C011C4
	internal void Add(object exceptionObject, bool representsCancellation) { }

	// RVA: 0x8C0A918 Offset: 0x8C0A918 VA: 0x8C0A918
	private void SetCancellationException(object exceptionObject) { }

	// RVA: 0x8C0AA7C Offset: 0x8C0AA7C VA: 0x8C0AA7C
	private void AddFaultException(object exceptionObject) { }

	// RVA: 0x8C0B010 Offset: 0x8C0B010 VA: 0x8C0B010
	private void MarkAsUnhandled() { }

	// RVA: 0x8C00E64 Offset: 0x8C00E64 VA: 0x8C00E64
	internal void MarkAsHandled(bool calledFromFinalizer) { }

	// RVA: 0x8C011D0 Offset: 0x8C011D0 VA: 0x8C011D0
	internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException) { }

	// RVA: 0x8C01530 Offset: 0x8C01530 VA: 0x8C01530
	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos() { }

	// RVA: 0x8C0B0A4 Offset: 0x8C0B0A4 VA: 0x8C0B0A4
	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo() { }

	// RVA: 0x8C0B0AC Offset: 0x8C0B0AC VA: 0x8C0B0AC
	private static void .cctor() { }
}
