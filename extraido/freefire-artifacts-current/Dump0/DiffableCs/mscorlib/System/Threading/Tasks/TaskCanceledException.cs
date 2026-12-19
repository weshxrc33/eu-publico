// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[Serializable]
public class TaskCanceledException : OperationCanceledException // TypeDefIndex: 40337
{

	// Fields
	private readonly Task _canceledTask; // 0x98

	// Methods

	// RVA: 0x8BFC738 Offset: 0x8BFC738 VA: 0x8BFC738
	public void .ctor() { }

	// RVA: 0x8BFC794 Offset: 0x8BFC794 VA: 0x8BFC794
	public void .ctor(Task task) { }

	// RVA: 0x8BFC858 Offset: 0x8BFC858 VA: 0x8BFC858
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
}
