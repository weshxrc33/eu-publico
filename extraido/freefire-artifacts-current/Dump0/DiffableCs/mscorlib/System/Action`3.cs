// Dll : mscorlib.dll
// Namespace: System
public sealed class Action<T1, T2, T3> : MulticastDelegate // TypeDefIndex: 39929
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B72758 Offset: 0x7B72758 VA: 0x7B72758
	|-Action<bool, bool, object>..ctor
	|
	|-RVA: 0x7B72894 Offset: 0x7B72894 VA: 0x7B72894
	|-Action<bool, object, bool>..ctor
	|
	|-RVA: 0x7B729D0 Offset: 0x7B729D0 VA: 0x7B729D0
	|-Action<bool, object, long>..ctor
	|
	|-RVA: 0x7B72B0C Offset: 0x7B72B0C VA: 0x7B72B0C
	|-Action<bool, object, object>..ctor
	|
	|-RVA: 0x7B72C48 Offset: 0x7B72C48 VA: 0x7B72C48
	|-Action<bool, uint, object>..ctor
	|
	|-RVA: 0x7B72D94 Offset: 0x7B72D94 VA: 0x7B72D94
	|-Action<bool, Vector3Int, int>..ctor
	|
	|-RVA: 0x7B72ED4 Offset: 0x7B72ED4 VA: 0x7B72ED4
	|-Action<int, bool, bool>..ctor
	|
	|-RVA: 0x7B73010 Offset: 0x7B73010 VA: 0x7B73010
	|-Action<int, int, int>..ctor
	|
	|-RVA: 0x7B7314C Offset: 0x7B7314C VA: 0x7B7314C
	|-Action<int, Int32Enum, object>..ctor
	|
	|-RVA: 0x7B73288 Offset: 0x7B73288 VA: 0x7B73288
	|-Action<int, object, long>..ctor
	|
	|-RVA: 0x7B733C4 Offset: 0x7B733C4 VA: 0x7B733C4
	|-Action<int, object, object>..ctor
	|
	|-RVA: 0x7B73500 Offset: 0x7B73500 VA: 0x7B73500
	|-Action<Int32Enum, Int32Enum, Int32Enum>..ctor
	|
	|-RVA: 0x7B7363C Offset: 0x7B7363C VA: 0x7B7363C
	|-Action<Int32Enum, Int32Enum, object>..ctor
	|
	|-RVA: 0x7B73778 Offset: 0x7B73778 VA: 0x7B73778
	|-Action<Int32Enum, object, bool>..ctor
	|
	|-RVA: 0x7B738B4 Offset: 0x7B738B4 VA: 0x7B738B4
	|-Action<Int32Enum, object, int>..ctor
	|
	|-RVA: 0x7B73D0C Offset: 0x7B73D0C VA: 0x7B73D0C
	|-Action<object, bool, DebugScreenCapture>..ctor
	|
	|-RVA: 0x7B74144 Offset: 0x7B74144 VA: 0x7B74144
	|-Action<object, bool, object>..ctor
	|
	|-RVA: 0x7B74558 Offset: 0x7B74558 VA: 0x7B74558
	|-Action<object, int, int>..ctor
	|
	|-RVA: 0x7B7496C Offset: 0x7B7496C VA: 0x7B7496C
	|-Action<object, int, object>..ctor
	|
	|-RVA: 0x7B74D80 Offset: 0x7B74D80 VA: 0x7B74D80
	|-Action<object, Int32Enum, bool>..ctor
	|
	|-RVA: 0x7B75194 Offset: 0x7B75194 VA: 0x7B75194
	|-Action<object, Int32Enum, object>..ctor
	|
	|-RVA: 0x7B755A8 Offset: 0x7B755A8 VA: 0x7B755A8
	|-Action<object, object, int>..ctor
	|
	|-RVA: 0x7B759BC Offset: 0x7B759BC VA: 0x7B759BC
	|-Action<object, object, object>..ctor
	|
	|-RVA: 0x7B75E18 Offset: 0x7B75E18 VA: 0x7B75E18
	|-Action<object, object, Playable>..ctor
	|
	|-RVA: 0x7B7622C Offset: 0x7B7622C VA: 0x7B7622C
	|-Action<object, uint, int>..ctor
	|
	|-RVA: 0x7B763D8 Offset: 0x7B763D8 VA: 0x7B763D8
	|-Action<ResourceID, ResourceID, object>..ctor
	|
	|-RVA: 0x7B7651C Offset: 0x7B7651C VA: 0x7B7651C
	|-Action<uint, bool, object>..ctor
	|
	|-RVA: 0x7B76658 Offset: 0x7B76658 VA: 0x7B76658
	|-Action<uint, int, Int32Enum>..ctor
	|
	|-RVA: 0x7B76794 Offset: 0x7B76794 VA: 0x7B76794
	|-Action<uint, object, object>..ctor
	|
	|-RVA: 0x7B768D0 Offset: 0x7B768D0 VA: 0x7B768D0
	|-Action<uint, object, uint>..ctor
	|
	|-RVA: 0x7B76A0C Offset: 0x7B76A0C VA: 0x7B76A0C
	|-Action<uint, uint, bool>..ctor
	|
	|-RVA: 0x7B76B48 Offset: 0x7B76B48 VA: 0x7B76B48
	|-Action<UInt32Enum, object, uint>..ctor
	|
	|-RVA: 0x7B76C98 Offset: 0x7B76C98 VA: 0x7B76C98
	|-Action<Vector3, int, int>..ctor
	|
	|-RVA: 0x7B76DE8 Offset: 0x7B76DE8 VA: 0x7B76DE8
	|-Action<Vector3, object, uint>..ctor
	|
	|-RVA: 0x7B7740C Offset: 0x7B7740C VA: 0x7B7740C
	|-Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3);
	/* GenericInstMethod :
	|
	|-RVA: 0x7B727FC Offset: 0x7B727FC VA: 0x7B727FC
	|-Action<bool, bool, object>.Invoke
	|
	|-RVA: 0x7B72938 Offset: 0x7B72938 VA: 0x7B72938
	|-Action<bool, object, bool>.Invoke
	|
	|-RVA: 0x7B72A74 Offset: 0x7B72A74 VA: 0x7B72A74
	|-Action<bool, object, long>.Invoke
	|
	|-RVA: 0x7B72BB0 Offset: 0x7B72BB0 VA: 0x7B72BB0
	|-Action<bool, object, object>.Invoke
	|
	|-RVA: 0x7B72CEC Offset: 0x7B72CEC VA: 0x7B72CEC
	|-Action<bool, uint, object>.Invoke
	|
	|-RVA: 0x7B72E38 Offset: 0x7B72E38 VA: 0x7B72E38
	|-Action<bool, Vector3Int, int>.Invoke
	|
	|-RVA: 0x7B72F78 Offset: 0x7B72F78 VA: 0x7B72F78
	|-Action<int, bool, bool>.Invoke
	|
	|-RVA: 0x7B730B4 Offset: 0x7B730B4 VA: 0x7B730B4
	|-Action<int, int, int>.Invoke
	|
	|-RVA: 0x7B731F0 Offset: 0x7B731F0 VA: 0x7B731F0
	|-Action<int, Int32Enum, object>.Invoke
	|
	|-RVA: 0x7B7332C Offset: 0x7B7332C VA: 0x7B7332C
	|-Action<int, object, long>.Invoke
	|
	|-RVA: 0x7B73468 Offset: 0x7B73468 VA: 0x7B73468
	|-Action<int, object, object>.Invoke
	|
	|-RVA: 0x7B735A4 Offset: 0x7B735A4 VA: 0x7B735A4
	|-Action<Int32Enum, Int32Enum, Int32Enum>.Invoke
	|
	|-RVA: 0x7B736E0 Offset: 0x7B736E0 VA: 0x7B736E0
	|-Action<Int32Enum, Int32Enum, object>.Invoke
	|
	|-RVA: 0x7B7381C Offset: 0x7B7381C VA: 0x7B7381C
	|-Action<Int32Enum, object, bool>.Invoke
	|
	|-RVA: 0x7B73958 Offset: 0x7B73958 VA: 0x7B73958
	|-Action<Int32Enum, object, int>.Invoke
	|
	|-RVA: 0x7B73E20 Offset: 0x7B73E20 VA: 0x7B73E20
	|-Action<object, bool, DebugScreenCapture>.Invoke
	|
	|-RVA: 0x7B74258 Offset: 0x7B74258 VA: 0x7B74258
	|-Action<object, bool, object>.Invoke
	|
	|-RVA: 0x7B7466C Offset: 0x7B7466C VA: 0x7B7466C
	|-Action<object, int, int>.Invoke
	|
	|-RVA: 0x7B74A80 Offset: 0x7B74A80 VA: 0x7B74A80
	|-Action<object, int, object>.Invoke
	|
	|-RVA: 0x7B74E94 Offset: 0x7B74E94 VA: 0x7B74E94
	|-Action<object, Int32Enum, bool>.Invoke
	|
	|-RVA: 0x7B752A8 Offset: 0x7B752A8 VA: 0x7B752A8
	|-Action<object, Int32Enum, object>.Invoke
	|
	|-RVA: 0x7B756BC Offset: 0x7B756BC VA: 0x7B756BC
	|-Action<object, object, int>.Invoke
	|
	|-RVA: 0x7B75AD0 Offset: 0x7B75AD0 VA: 0x7B75AD0
	|-Action<object, object, object>.Invoke
	|
	|-RVA: 0x7B75F2C Offset: 0x7B75F2C VA: 0x7B75F2C
	|-Action<object, object, Playable>.Invoke
	|
	|-RVA: 0x7B76340 Offset: 0x7B76340 VA: 0x7B76340
	|-Action<object, uint, int>.Invoke
	|
	|-RVA: 0x7B7647C Offset: 0x7B7647C VA: 0x7B7647C
	|-Action<ResourceID, ResourceID, object>.Invoke
	|
	|-RVA: 0x7B765C0 Offset: 0x7B765C0 VA: 0x7B765C0
	|-Action<uint, bool, object>.Invoke
	|
	|-RVA: 0x7B766FC Offset: 0x7B766FC VA: 0x7B766FC
	|-Action<uint, int, Int32Enum>.Invoke
	|
	|-RVA: 0x7B76838 Offset: 0x7B76838 VA: 0x7B76838
	|-Action<uint, object, object>.Invoke
	|
	|-RVA: 0x7B76974 Offset: 0x7B76974 VA: 0x7B76974
	|-Action<uint, object, uint>.Invoke
	|
	|-RVA: 0x7B76AB0 Offset: 0x7B76AB0 VA: 0x7B76AB0
	|-Action<uint, uint, bool>.Invoke
	|
	|-RVA: 0x7B76BEC Offset: 0x7B76BEC VA: 0x7B76BEC
	|-Action<UInt32Enum, object, uint>.Invoke
	|
	|-RVA: 0x7B76D3C Offset: 0x7B76D3C VA: 0x7B76D3C
	|-Action<Vector3, int, int>.Invoke
	|
	|-RVA: 0x7B76E8C Offset: 0x7B76E8C VA: 0x7B76E8C
	|-Action<Vector3, object, uint>.Invoke
	|
	|-RVA: 0x7B77524 Offset: 0x7B77524 VA: 0x7B77524
	|-Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}
