// Dll : mscorlib.dll
// Namespace: System.Reflection
[Flags]
public enum PortableExecutableKinds // TypeDefIndex: 41024
{

	// Fields
	public int value__; // 0x0
	public const PortableExecutableKinds NotAPortableExecutableImage = 0;
	public const PortableExecutableKinds ILOnly = 1;
	public const PortableExecutableKinds Required32Bit = 2;
	public const PortableExecutableKinds PE32Plus = 4;
	public const PortableExecutableKinds Unmanaged32Bit = 8;
	public const PortableExecutableKinds Preferred32Bit = 16;
}
