// Dll : System.dll
// Namespace: System.Net.Sockets
[Flags]
public enum TransmitFileOptions // TypeDefIndex: 43425
{

	// Fields
	public int value__; // 0x0
	public const TransmitFileOptions UseDefaultWorkerThread = 0;
	public const TransmitFileOptions Disconnect = 1;
	public const TransmitFileOptions ReuseSocket = 2;
	public const TransmitFileOptions WriteBehind = 4;
	public const TransmitFileOptions UseSystemThread = 16;
	public const TransmitFileOptions UseKernelApc = 32;
}
