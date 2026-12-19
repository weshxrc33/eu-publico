// Dll : mscorlib.dll
// Namespace: System.Reflection
[Flags]
[Serializable]
internal enum MdSigCallingConvention // TypeDefIndex: 41065
{

	// Fields
	public byte value__; // 0x0
	public const MdSigCallingConvention CallConvMask = 15;
	public const MdSigCallingConvention Default = 0;
	public const MdSigCallingConvention C = 1;
	public const MdSigCallingConvention StdCall = 2;
	public const MdSigCallingConvention ThisCall = 3;
	public const MdSigCallingConvention FastCall = 4;
	public const MdSigCallingConvention Vararg = 5;
	public const MdSigCallingConvention Field = 6;
	public const MdSigCallingConvention LocalSig = 7;
	public const MdSigCallingConvention Property = 8;
	public const MdSigCallingConvention Unmgd = 9;
	public const MdSigCallingConvention GenericInst = 10;
	public const MdSigCallingConvention Generic = 16;
	public const MdSigCallingConvention HasThis = 32;
	public const MdSigCallingConvention ExplicitThis = 64;
}
