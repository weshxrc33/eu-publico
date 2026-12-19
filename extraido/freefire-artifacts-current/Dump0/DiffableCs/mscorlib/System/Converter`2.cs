// Dll : mscorlib.dll
// Namespace: System
public sealed class Converter<TInput, TOutput> : MulticastDelegate // TypeDefIndex: 39939
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8737AF4 Offset: 0x8737AF4 VA: 0x8737AF4
	|-Converter<KeyValuePair<int, int>, object>..ctor
	|
	|-RVA: 0x8737C30 Offset: 0x8737C30 VA: 0x8737C30
	|-Converter<KeyValuePair<object, bool>, object>..ctor
	|
	|-RVA: 0x8737D6C Offset: 0x8737D6C VA: 0x8737D6C
	|-Converter<KeyValuePair<object, object>, object>..ctor
	|
	|-RVA: 0x8737E9C Offset: 0x8737E9C VA: 0x8737E9C
	|-Converter<KeyValuePair<uint, uint>, uint>..ctor
	|
	|-RVA: 0x8737FCC Offset: 0x8737FCC VA: 0x8737FCC
	|-Converter<byte, object>..ctor
	|
	|-RVA: 0x87380F8 Offset: 0x87380F8 VA: 0x87380F8
	|-Converter<double, float>..ctor
	|
	|-RVA: 0x8738228 Offset: 0x8738228 VA: 0x8738228
	|-Converter<int, object>..ctor
	|
	|-RVA: 0x8738358 Offset: 0x8738358 VA: 0x8738358
	|-Converter<Int32Enum, uint>..ctor
	|
	|-RVA: 0x8738488 Offset: 0x8738488 VA: 0x8738488
	|-Converter<long, int>..ctor
	|
	|-RVA: 0x87385B8 Offset: 0x87385B8 VA: 0x87385B8
	|-Converter<long, object>..ctor
	|
	|-RVA: 0x87388FC Offset: 0x87388FC VA: 0x87388FC
	|-Converter<object, byte>..ctor
	|
	|-RVA: 0x8738CC0 Offset: 0x8738CC0 VA: 0x8738CC0
	|-Converter<object, int>..ctor
	|
	|-RVA: 0x8739084 Offset: 0x8739084 VA: 0x8739084
	|-Converter<object, long>..ctor
	|
	|-RVA: 0x8739448 Offset: 0x8739448 VA: 0x8739448
	|-Converter<object, object>..ctor
	|
	|-RVA: 0x873980C Offset: 0x873980C VA: 0x873980C
	|-Converter<object, uint>..ctor
	|
	|-RVA: 0x8739BD0 Offset: 0x8739BD0 VA: 0x8739BD0
	|-Converter<object, ulong>..ctor
	|
	|-RVA: 0x8739F98 Offset: 0x8739F98 VA: 0x8739F98
	|-Converter<object, Vector2>..ctor
	|
	|-RVA: 0x873A364 Offset: 0x873A364 VA: 0x873A364
	|-Converter<object, Vector3>..ctor
	|
	|-RVA: 0x873A510 Offset: 0x873A510 VA: 0x873A510
	|-Converter<float, object>..ctor
	|
	|-RVA: 0x873A640 Offset: 0x873A640 VA: 0x873A640
	|-Converter<uint, int>..ctor
	|
	|-RVA: 0x873A770 Offset: 0x873A770 VA: 0x873A770
	|-Converter<uint, Int32Enum>..ctor
	|
	|-RVA: 0x873A8A0 Offset: 0x873A8A0 VA: 0x873A8A0
	|-Converter<uint, object>..ctor
	|
	|-RVA: 0x873A9D0 Offset: 0x873A9D0 VA: 0x873A9D0
	|-Converter<ulong, object>..ctor
	|
	|-RVA: 0x873AB0C Offset: 0x873AB0C VA: 0x873AB0C
	|-Converter<Vector2, Vector3>..ctor
	|
	|-RVA: 0x873B0F8 Offset: 0x873B0F8 VA: 0x873B0F8
	|-Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TOutput Invoke(TInput input);
	/* GenericInstMethod :
	|
	|-RVA: 0x8737B98 Offset: 0x8737B98 VA: 0x8737B98
	|-Converter<KeyValuePair<int, int>, object>.Invoke
	|
	|-RVA: 0x8737CD4 Offset: 0x8737CD4 VA: 0x8737CD4
	|-Converter<KeyValuePair<object, bool>, object>.Invoke
	|
	|-RVA: 0x8737E10 Offset: 0x8737E10 VA: 0x8737E10
	|-Converter<KeyValuePair<object, object>, object>.Invoke
	|
	|-RVA: 0x8737F40 Offset: 0x8737F40 VA: 0x8737F40
	|-Converter<KeyValuePair<uint, uint>, uint>.Invoke
	|
	|-RVA: 0x8738070 Offset: 0x8738070 VA: 0x8738070
	|-Converter<byte, object>.Invoke
	|
	|-RVA: 0x873819C Offset: 0x873819C VA: 0x873819C
	|-Converter<double, float>.Invoke
	|
	|-RVA: 0x87382CC Offset: 0x87382CC VA: 0x87382CC
	|-Converter<int, object>.Invoke
	|
	|-RVA: 0x87383FC Offset: 0x87383FC VA: 0x87383FC
	|-Converter<Int32Enum, uint>.Invoke
	|
	|-RVA: 0x873852C Offset: 0x873852C VA: 0x873852C
	|-Converter<long, int>.Invoke
	|
	|-RVA: 0x873865C Offset: 0x873865C VA: 0x873865C
	|-Converter<long, object>.Invoke
	|
	|-RVA: 0x8738A20 Offset: 0x8738A20 VA: 0x8738A20
	|-Converter<object, byte>.Invoke
	|
	|-RVA: 0x8738DE4 Offset: 0x8738DE4 VA: 0x8738DE4
	|-Converter<object, int>.Invoke
	|
	|-RVA: 0x87391A8 Offset: 0x87391A8 VA: 0x87391A8
	|-Converter<object, long>.Invoke
	|
	|-RVA: 0x873956C Offset: 0x873956C VA: 0x873956C
	|-Converter<object, object>.Invoke
	|
	|-RVA: 0x8739930 Offset: 0x8739930 VA: 0x8739930
	|-Converter<object, uint>.Invoke
	|
	|-RVA: 0x8739CF4 Offset: 0x8739CF4 VA: 0x8739CF4
	|-Converter<object, ulong>.Invoke
	|
	|-RVA: 0x873A0BC Offset: 0x873A0BC VA: 0x873A0BC
	|-Converter<object, Vector2>.Invoke
	|
	|-RVA: 0x873A488 Offset: 0x873A488 VA: 0x873A488
	|-Converter<object, Vector3>.Invoke
	|
	|-RVA: 0x873A5B4 Offset: 0x873A5B4 VA: 0x873A5B4
	|-Converter<float, object>.Invoke
	|
	|-RVA: 0x873A6E4 Offset: 0x873A6E4 VA: 0x873A6E4
	|-Converter<uint, int>.Invoke
	|
	|-RVA: 0x873A814 Offset: 0x873A814 VA: 0x873A814
	|-Converter<uint, Int32Enum>.Invoke
	|
	|-RVA: 0x873A944 Offset: 0x873A944 VA: 0x873A944
	|-Converter<uint, object>.Invoke
	|
	|-RVA: 0x873AA74 Offset: 0x873AA74 VA: 0x873AA74
	|-Converter<ulong, object>.Invoke
	|
	|-RVA: 0x873ABB0 Offset: 0x873ABB0 VA: 0x873ABB0
	|-Converter<Vector2, Vector3>.Invoke
	|
	|-RVA: 0x873B20C Offset: 0x873B20C VA: 0x873B20C
	|-Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}
