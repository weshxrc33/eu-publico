// Dll : mscorlib.dll
// Namespace: System
public struct HashCode // TypeDefIndex: 40005
{

	// Fields
	private static readonly uint s_seed; // 0x0
	private uint _v1; // 0x0
	private uint _v2; // 0x4
	private uint _v3; // 0x8
	private uint _v4; // 0xC
	private uint _queue1; // 0x10
	private uint _queue2; // 0x14
	private uint _queue3; // 0x18
	private uint _length; // 0x1C

	// Methods

	// RVA: 0x8B5D2AC Offset: 0x8B5D2AC VA: 0x8B5D2AC
	private static uint GenerateGlobalSeed() { }

	// RVA: -1 Offset: -1
	public static int Combine<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7957260 Offset: 0x7957260 VA: 0x7957260
	|-HashCode.Combine<object, AssemblyVersion, object, object>
	|
	|-RVA: 0x795757C Offset: 0x795757C VA: 0x795757C
	|-HashCode.Combine<ushort, ushort, ushort, ushort>
	|
	|-RVA: 0x7957908 Offset: 0x7957908 VA: 0x7957908
	|-HashCode.Combine<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8B5D2DC Offset: 0x8B5D2DC VA: 0x8B5D2DC
	private static uint Rol(uint value, int count) { }

	// RVA: 0x8B5D2E8 Offset: 0x8B5D2E8 VA: 0x8B5D2E8
	private static void Initialize(out uint v1, out uint v2, out uint v3, out uint v4) { }

	// RVA: 0x8B5D3A0 Offset: 0x8B5D3A0 VA: 0x8B5D3A0
	private static uint Round(uint hash, uint input) { }

	// RVA: 0x8B5D41C Offset: 0x8B5D41C VA: 0x8B5D41C
	private static uint MixState(uint v1, uint v2, uint v3, uint v4) { }

	// RVA: 0x8B5D4A8 Offset: 0x8B5D4A8 VA: 0x8B5D4A8
	private static uint MixFinal(uint hash) { }

	[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes. Use ToHashCode to retrieve the computed hash code.", true)]
	// RVA: 0x8B5D4D0 Offset: 0x8B5D4D0 VA: 0x8B5D4D0 Slot: 2
	public override int GetHashCode() { }

	[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes.", true)]
	// RVA: 0x8B5D5A0 Offset: 0x8B5D5A0 VA: 0x8B5D5A0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B5D640 Offset: 0x8B5D640 VA: 0x8B5D640
	private static void .cctor() { }
}
