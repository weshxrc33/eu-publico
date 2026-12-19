// Dll : mscorlib.dll
// Namespace: System.Security
[MonoTODO("work in progress - encryption is missing")]
public sealed class SecureString // TypeDefIndex: 40456
{

	// Fields
	private const int BlockSize = 16;
	private const int MaxSize = 65536;
	private int length; // 0x10
	private bool disposed; // 0x14
	private bool read_only; // 0x15
	private byte[] data; // 0x18
}
