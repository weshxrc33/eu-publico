// Dll : mscorlib.dll
// Namespace: System.Threading
[Serializable]
public class AbandonedMutexException : SystemException // TypeDefIndex: 40245
{

	// Fields
	private int _mutexIndex; // 0x8C
	private Mutex _mutex; // 0x90

	// Methods

	// RVA: 0x8BE5718 Offset: 0x8BE5718 VA: 0x8BE5718
	public void .ctor() { }

	// RVA: 0x8BE5788 Offset: 0x8BE5788 VA: 0x8BE5788
	public void .ctor(int location, WaitHandle handle) { }

	// RVA: 0x8BE5904 Offset: 0x8BE5904 VA: 0x8BE5904
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BE5870 Offset: 0x8BE5870 VA: 0x8BE5870
	private void SetupException(int location, WaitHandle handle) { }
}
