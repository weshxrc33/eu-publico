// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
[ComVisible(true)]
[Serializable]
public enum ComInterfaceType // TypeDefIndex: 40839
{

	// Fields
	public int value__; // 0x0
	public const ComInterfaceType InterfaceIsDual = 0;
	public const ComInterfaceType InterfaceIsIUnknown = 1;
	public const ComInterfaceType InterfaceIsIDispatch = 2;
	[ComVisible(false)]
	public const ComInterfaceType InterfaceIsIInspectable = 3;
}
