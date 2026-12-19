// Dll : mscorlib.dll
// Namespace: System
[DebuggerDisplay("Count = {InnerExceptionCount}")]
[Serializable]
public class AggregateException : Exception // TypeDefIndex: 39941
{

	// Fields
	private ReadOnlyCollection<Exception> m_innerExceptions; // 0x90

	// Properties
	public ReadOnlyCollection<Exception> InnerExceptions { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x8AD1E9C Offset: 0x8AD1E9C VA: 0x8AD1E9C
	public void .ctor() { }

	// RVA: 0x8AD1F90 Offset: 0x8AD1F90 VA: 0x8AD1F90
	public void .ctor(IEnumerable<Exception> innerExceptions) { }

	// RVA: 0x8AD20B8 Offset: 0x8AD20B8 VA: 0x8AD20B8
	public void .ctor(Exception[] innerExceptions) { }

	// RVA: 0x8AD1FF0 Offset: 0x8AD1FF0 VA: 0x8AD1FF0
	public void .ctor(string message, IEnumerable<Exception> innerExceptions) { }

	// RVA: 0x8AD2118 Offset: 0x8AD2118 VA: 0x8AD2118
	public void .ctor(string message, Exception[] innerExceptions) { }

	// RVA: 0x8AD211C Offset: 0x8AD211C VA: 0x8AD211C
	private void .ctor(string message, IList<Exception> innerExceptions) { }

	// RVA: 0x8AD25A0 Offset: 0x8AD25A0 VA: 0x8AD25A0
	internal void .ctor(IEnumerable<ExceptionDispatchInfo> innerExceptionInfos) { }

	// RVA: 0x8AD2600 Offset: 0x8AD2600 VA: 0x8AD2600
	internal void .ctor(string message, IEnumerable<ExceptionDispatchInfo> innerExceptionInfos) { }

	// RVA: 0x8AD26C8 Offset: 0x8AD26C8 VA: 0x8AD26C8
	private void .ctor(string message, IList<ExceptionDispatchInfo> innerExceptionInfos) { }

	// RVA: 0x8AD2BB4 Offset: 0x8AD2BB4 VA: 0x8AD2BB4
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD2DAC Offset: 0x8AD2DAC VA: 0x8AD2DAC Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD2EFC Offset: 0x8AD2EFC VA: 0x8AD2EFC Slot: 7
	public override Exception GetBaseException() { }

	// RVA: 0x8AD2FB4 Offset: 0x8AD2FB4 VA: 0x8AD2FB4
	public ReadOnlyCollection<Exception> get_InnerExceptions() { }

	// RVA: 0x8AD2FBC Offset: 0x8AD2FBC VA: 0x8AD2FBC
	public AggregateException Flatten() { }

	// RVA: 0x8AD3430 Offset: 0x8AD3430 VA: 0x8AD3430 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8AD35E0 Offset: 0x8AD35E0 VA: 0x8AD35E0 Slot: 3
	public override string ToString() { }
}
