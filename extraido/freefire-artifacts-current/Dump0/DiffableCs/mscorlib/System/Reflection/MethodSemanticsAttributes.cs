// Dll : mscorlib.dll
// Namespace: System.Reflection
[Flags]
[Serializable]
internal enum MethodSemanticsAttributes // TypeDefIndex: 41067
{

	// Fields
	public int value__; // 0x0
	public const MethodSemanticsAttributes Setter = 1;
	public const MethodSemanticsAttributes Getter = 2;
	public const MethodSemanticsAttributes Other = 4;
	public const MethodSemanticsAttributes AddOn = 8;
	public const MethodSemanticsAttributes RemoveOn = 16;
	public const MethodSemanticsAttributes Fire = 32;
}
