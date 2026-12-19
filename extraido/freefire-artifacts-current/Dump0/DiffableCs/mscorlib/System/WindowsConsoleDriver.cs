// Dll : mscorlib.dll
// Namespace: System
internal class WindowsConsoleDriver : IConsoleDriver // TypeDefIndex: 40236
{

	// Fields
	private IntPtr inputHandle; // 0x10
	private IntPtr outputHandle; // 0x18
	private short defaultAttribute; // 0x20

	// Methods

	// RVA: 0x8BDBADC Offset: 0x8BDBADC VA: 0x8BDBADC
	public void .ctor() { }

	// RVA: 0x8BDBD7C Offset: 0x8BDBD7C VA: 0x8BDBD7C Slot: 4
	public ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x8BDC054 Offset: 0x8BDC054 VA: 0x8BDC054
	private static bool IsModifierKey(short virtualKeyCode) { }

	// RVA: 0x8BDBC54 Offset: 0x8BDBC54 VA: 0x8BDBC54
	private static extern IntPtr GetStdHandle(Handles handle) { }

	// RVA: 0x8BDBCDC Offset: 0x8BDBCDC VA: 0x8BDBCDC
	private static extern bool GetConsoleScreenBufferInfo(IntPtr handle, out ConsoleScreenBufferInfo info) { }

	// RVA: 0x8BDBF40 Offset: 0x8BDBF40 VA: 0x8BDBF40
	private static extern bool ReadConsoleInput(IntPtr handle, out InputRecord record, int length, out int nread) { }
}
