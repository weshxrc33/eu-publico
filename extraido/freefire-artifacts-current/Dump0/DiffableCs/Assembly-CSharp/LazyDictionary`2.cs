// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
public class LazyDictionary<TKey, TValue> // TypeDefIndex: 735
{

	// Fields
	private static readonly Dictionary.Enumerator<TKey, TValue> s_EmptyEnumerator; // 0x0
	private Dictionary<TKey, TValue> m_InnerDic; // 0x0

	// Properties
	public int Count { get; }
	public TValue Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C164 Offset: 0x820C164 VA: 0x820C164
	|-LazyDictionary<HMGPJFPFGNN, int>..ctor
	|
	|-RVA: 0x820CAF8 Offset: 0x820CAF8 VA: 0x820CAF8
	|-LazyDictionary<short, object>..ctor
	|
	|-RVA: 0x820D384 Offset: 0x820D384 VA: 0x820D384
	|-LazyDictionary<int, bool>..ctor
	|
	|-RVA: 0x820DBFC Offset: 0x820DBFC VA: 0x820DBFC
	|-LazyDictionary<int, Color>..ctor
	|
	|-RVA: 0x820E4D8 Offset: 0x820E4D8 VA: 0x820E4D8
	|-LazyDictionary<int, object>..ctor
	|
	|-RVA: 0x820ED64 Offset: 0x820ED64 VA: 0x820ED64
	|-LazyDictionary<int, float>..ctor
	|
	|-RVA: 0x820F5EC Offset: 0x820F5EC VA: 0x820F5EC
	|-LazyDictionary<object, object>..ctor
	|
	|-RVA: 0x820FE78 Offset: 0x820FE78 VA: 0x820FE78
	|-LazyDictionary<ResourceID, object>..ctor
	|
	|-RVA: 0x8210710 Offset: 0x8210710 VA: 0x8210710
	|-LazyDictionary<uint, bool>..ctor
	|
	|-RVA: 0x8210F88 Offset: 0x8210F88 VA: 0x8210F88
	|-LazyDictionary<uint, object>..ctor
	|
	|-RVA: 0x8211814 Offset: 0x8211814 VA: 0x8211814
	|-LazyDictionary<uint, float>..ctor
	|
	|-RVA: 0x821209C Offset: 0x821209C VA: 0x821209C
	|-LazyDictionary<uint, uint>..ctor
	|
	|-RVA: 0x8212914 Offset: 0x8212914 VA: 0x8212914
	|-LazyDictionary<uint, Vector3>..ctor
	|
	|-RVA: 0x82131E4 Offset: 0x82131E4 VA: 0x82131E4
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C2B4 Offset: 0x820C2B4 VA: 0x820C2B4
	|-LazyDictionary<HMGPJFPFGNN, int>.get_Count
	|
	|-RVA: 0x820CC48 Offset: 0x820CC48 VA: 0x820CC48
	|-LazyDictionary<short, object>.get_Count
	|
	|-RVA: 0x820D4D4 Offset: 0x820D4D4 VA: 0x820D4D4
	|-LazyDictionary<int, bool>.get_Count
	|
	|-RVA: 0x820DD4C Offset: 0x820DD4C VA: 0x820DD4C
	|-LazyDictionary<int, Color>.get_Count
	|
	|-RVA: 0x820E628 Offset: 0x820E628 VA: 0x820E628
	|-LazyDictionary<int, object>.get_Count
	|
	|-RVA: 0x820EEB4 Offset: 0x820EEB4 VA: 0x820EEB4
	|-LazyDictionary<int, float>.get_Count
	|
	|-RVA: 0x820F73C Offset: 0x820F73C VA: 0x820F73C
	|-LazyDictionary<object, object>.get_Count
	|
	|-RVA: 0x820FFC8 Offset: 0x820FFC8 VA: 0x820FFC8
	|-LazyDictionary<ResourceID, object>.get_Count
	|
	|-RVA: 0x8210860 Offset: 0x8210860 VA: 0x8210860
	|-LazyDictionary<uint, bool>.get_Count
	|
	|-RVA: 0x82110D8 Offset: 0x82110D8 VA: 0x82110D8
	|-LazyDictionary<uint, object>.get_Count
	|
	|-RVA: 0x8211964 Offset: 0x8211964 VA: 0x8211964
	|-LazyDictionary<uint, float>.get_Count
	|
	|-RVA: 0x82121EC Offset: 0x82121EC VA: 0x82121EC
	|-LazyDictionary<uint, uint>.get_Count
	|
	|-RVA: 0x8212A64 Offset: 0x8212A64 VA: 0x8212A64
	|-LazyDictionary<uint, Vector3>.get_Count
	|
	|-RVA: 0x821335C Offset: 0x821335C VA: 0x821335C
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C304 Offset: 0x820C304 VA: 0x820C304
	|-LazyDictionary<HMGPJFPFGNN, int>.get_Item
	|
	|-RVA: 0x820CC98 Offset: 0x820CC98 VA: 0x820CC98
	|-LazyDictionary<short, object>.get_Item
	|
	|-RVA: 0x820D524 Offset: 0x820D524 VA: 0x820D524
	|-LazyDictionary<int, bool>.get_Item
	|
	|-RVA: 0x820DD9C Offset: 0x820DD9C VA: 0x820DD9C
	|-LazyDictionary<int, Color>.get_Item
	|
	|-RVA: 0x820E678 Offset: 0x820E678 VA: 0x820E678
	|-LazyDictionary<int, object>.get_Item
	|
	|-RVA: 0x820EF04 Offset: 0x820EF04 VA: 0x820EF04
	|-LazyDictionary<int, float>.get_Item
	|
	|-RVA: 0x820F78C Offset: 0x820F78C VA: 0x820F78C
	|-LazyDictionary<object, object>.get_Item
	|
	|-RVA: 0x8210018 Offset: 0x8210018 VA: 0x8210018
	|-LazyDictionary<ResourceID, object>.get_Item
	|
	|-RVA: 0x82108B0 Offset: 0x82108B0 VA: 0x82108B0
	|-LazyDictionary<uint, bool>.get_Item
	|
	|-RVA: 0x8211128 Offset: 0x8211128 VA: 0x8211128
	|-LazyDictionary<uint, object>.get_Item
	|
	|-RVA: 0x82119B4 Offset: 0x82119B4 VA: 0x82119B4
	|-LazyDictionary<uint, float>.get_Item
	|
	|-RVA: 0x821223C Offset: 0x821223C VA: 0x821223C
	|-LazyDictionary<uint, uint>.get_Item
	|
	|-RVA: 0x8212AB4 Offset: 0x8212AB4 VA: 0x8212AB4
	|-LazyDictionary<uint, Vector3>.get_Item
	|
	|-RVA: 0x82133F0 Offset: 0x82133F0 VA: 0x82133F0
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C3B4 Offset: 0x820C3B4 VA: 0x820C3B4
	|-LazyDictionary<HMGPJFPFGNN, int>.set_Item
	|
	|-RVA: 0x820CD20 Offset: 0x820CD20 VA: 0x820CD20
	|-LazyDictionary<short, object>.set_Item
	|
	|-RVA: 0x820D5AC Offset: 0x820D5AC VA: 0x820D5AC
	|-LazyDictionary<int, bool>.set_Item
	|
	|-RVA: 0x820DE24 Offset: 0x820DE24 VA: 0x820DE24
	|-LazyDictionary<int, Color>.set_Item
	|
	|-RVA: 0x820E700 Offset: 0x820E700 VA: 0x820E700
	|-LazyDictionary<int, object>.set_Item
	|
	|-RVA: 0x820EF8C Offset: 0x820EF8C VA: 0x820EF8C
	|-LazyDictionary<int, float>.set_Item
	|
	|-RVA: 0x820F814 Offset: 0x820F814 VA: 0x820F814
	|-LazyDictionary<object, object>.set_Item
	|
	|-RVA: 0x82100A0 Offset: 0x82100A0 VA: 0x82100A0
	|-LazyDictionary<ResourceID, object>.set_Item
	|
	|-RVA: 0x8210938 Offset: 0x8210938 VA: 0x8210938
	|-LazyDictionary<uint, bool>.set_Item
	|
	|-RVA: 0x82111B0 Offset: 0x82111B0 VA: 0x82111B0
	|-LazyDictionary<uint, object>.set_Item
	|
	|-RVA: 0x8211A3C Offset: 0x8211A3C VA: 0x8211A3C
	|-LazyDictionary<uint, float>.set_Item
	|
	|-RVA: 0x82122C4 Offset: 0x82122C4 VA: 0x82122C4
	|-LazyDictionary<uint, uint>.set_Item
	|
	|-RVA: 0x8212B3C Offset: 0x8212B3C VA: 0x8212B3C
	|-LazyDictionary<uint, Vector3>.set_Item
	|
	|-RVA: 0x8213614 Offset: 0x8213614 VA: 0x8213614
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C468 Offset: 0x820C468 VA: 0x820C468
	|-LazyDictionary<HMGPJFPFGNN, int>.Add
	|
	|-RVA: 0x820CDA8 Offset: 0x820CDA8 VA: 0x820CDA8
	|-LazyDictionary<short, object>.Add
	|
	|-RVA: 0x820D634 Offset: 0x820D634 VA: 0x820D634
	|-LazyDictionary<int, bool>.Add
	|
	|-RVA: 0x820DED4 Offset: 0x820DED4 VA: 0x820DED4
	|-LazyDictionary<int, Color>.Add
	|
	|-RVA: 0x820E788 Offset: 0x820E788 VA: 0x820E788
	|-LazyDictionary<int, object>.Add
	|
	|-RVA: 0x820F01C Offset: 0x820F01C VA: 0x820F01C
	|-LazyDictionary<int, float>.Add
	|
	|-RVA: 0x820F89C Offset: 0x820F89C VA: 0x820F89C
	|-LazyDictionary<object, object>.Add
	|
	|-RVA: 0x8210128 Offset: 0x8210128 VA: 0x8210128
	|-LazyDictionary<ResourceID, object>.Add
	|
	|-RVA: 0x82109C0 Offset: 0x82109C0 VA: 0x82109C0
	|-LazyDictionary<uint, bool>.Add
	|
	|-RVA: 0x8211238 Offset: 0x8211238 VA: 0x8211238
	|-LazyDictionary<uint, object>.Add
	|
	|-RVA: 0x8211ACC Offset: 0x8211ACC VA: 0x8211ACC
	|-LazyDictionary<uint, float>.Add
	|
	|-RVA: 0x821234C Offset: 0x821234C VA: 0x821234C
	|-LazyDictionary<uint, uint>.Add
	|
	|-RVA: 0x8212BE4 Offset: 0x8212BE4 VA: 0x8212BE4
	|-LazyDictionary<uint, Vector3>.Add
	|
	|-RVA: 0x82138A8 Offset: 0x82138A8 VA: 0x82138A8
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C51C Offset: 0x820C51C VA: 0x820C51C
	|-LazyDictionary<HMGPJFPFGNN, int>.Clear
	|
	|-RVA: 0x820CE30 Offset: 0x820CE30 VA: 0x820CE30
	|-LazyDictionary<short, object>.Clear
	|
	|-RVA: 0x820D6BC Offset: 0x820D6BC VA: 0x820D6BC
	|-LazyDictionary<int, bool>.Clear
	|
	|-RVA: 0x820DF84 Offset: 0x820DF84 VA: 0x820DF84
	|-LazyDictionary<int, Color>.Clear
	|
	|-RVA: 0x820E810 Offset: 0x820E810 VA: 0x820E810
	|-LazyDictionary<int, object>.Clear
	|
	|-RVA: 0x820F0AC Offset: 0x820F0AC VA: 0x820F0AC
	|-LazyDictionary<int, float>.Clear
	|
	|-RVA: 0x820F924 Offset: 0x820F924 VA: 0x820F924
	|-LazyDictionary<object, object>.Clear
	|
	|-RVA: 0x82101B0 Offset: 0x82101B0 VA: 0x82101B0
	|-LazyDictionary<ResourceID, object>.Clear
	|
	|-RVA: 0x8210A48 Offset: 0x8210A48 VA: 0x8210A48
	|-LazyDictionary<uint, bool>.Clear
	|
	|-RVA: 0x82112C0 Offset: 0x82112C0 VA: 0x82112C0
	|-LazyDictionary<uint, object>.Clear
	|
	|-RVA: 0x8211B5C Offset: 0x8211B5C VA: 0x8211B5C
	|-LazyDictionary<uint, float>.Clear
	|
	|-RVA: 0x82123D4 Offset: 0x82123D4 VA: 0x82123D4
	|-LazyDictionary<uint, uint>.Clear
	|
	|-RVA: 0x8212C8C Offset: 0x8212C8C VA: 0x8212C8C
	|-LazyDictionary<uint, Vector3>.Clear
	|
	|-RVA: 0x8213B3C Offset: 0x8213B3C VA: 0x8213B3C
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C568 Offset: 0x820C568 VA: 0x820C568
	|-LazyDictionary<HMGPJFPFGNN, int>.ContainsKey
	|
	|-RVA: 0x820CE7C Offset: 0x820CE7C VA: 0x820CE7C
	|-LazyDictionary<short, object>.ContainsKey
	|
	|-RVA: 0x820D708 Offset: 0x820D708 VA: 0x820D708
	|-LazyDictionary<int, bool>.ContainsKey
	|
	|-RVA: 0x820DFD0 Offset: 0x820DFD0 VA: 0x820DFD0
	|-LazyDictionary<int, Color>.ContainsKey
	|
	|-RVA: 0x820E85C Offset: 0x820E85C VA: 0x820E85C
	|-LazyDictionary<int, object>.ContainsKey
	|
	|-RVA: 0x820F0F8 Offset: 0x820F0F8 VA: 0x820F0F8
	|-LazyDictionary<int, float>.ContainsKey
	|
	|-RVA: 0x820F970 Offset: 0x820F970 VA: 0x820F970
	|-LazyDictionary<object, object>.ContainsKey
	|
	|-RVA: 0x82101FC Offset: 0x82101FC VA: 0x82101FC
	|-LazyDictionary<ResourceID, object>.ContainsKey
	|
	|-RVA: 0x8210A94 Offset: 0x8210A94 VA: 0x8210A94
	|-LazyDictionary<uint, bool>.ContainsKey
	|
	|-RVA: 0x821130C Offset: 0x821130C VA: 0x821130C
	|-LazyDictionary<uint, object>.ContainsKey
	|
	|-RVA: 0x8211BA8 Offset: 0x8211BA8 VA: 0x8211BA8
	|-LazyDictionary<uint, float>.ContainsKey
	|
	|-RVA: 0x8212420 Offset: 0x8212420 VA: 0x8212420
	|-LazyDictionary<uint, uint>.ContainsKey
	|
	|-RVA: 0x8212CD8 Offset: 0x8212CD8 VA: 0x8212CD8
	|-LazyDictionary<uint, Vector3>.ContainsKey
	|
	|-RVA: 0x8213BCC Offset: 0x8213BCC VA: 0x8213BCC
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C5EC Offset: 0x820C5EC VA: 0x820C5EC
	|-LazyDictionary<HMGPJFPFGNN, int>.TryGetValue
	|
	|-RVA: 0x820CED4 Offset: 0x820CED4 VA: 0x820CED4
	|-LazyDictionary<short, object>.TryGetValue
	|
	|-RVA: 0x820D760 Offset: 0x820D760 VA: 0x820D760
	|-LazyDictionary<int, bool>.TryGetValue
	|
	|-RVA: 0x820E028 Offset: 0x820E028 VA: 0x820E028
	|-LazyDictionary<int, Color>.TryGetValue
	|
	|-RVA: 0x820E8B4 Offset: 0x820E8B4 VA: 0x820E8B4
	|-LazyDictionary<int, object>.TryGetValue
	|
	|-RVA: 0x820F150 Offset: 0x820F150 VA: 0x820F150
	|-LazyDictionary<int, float>.TryGetValue
	|
	|-RVA: 0x820F9C8 Offset: 0x820F9C8 VA: 0x820F9C8
	|-LazyDictionary<object, object>.TryGetValue
	|
	|-RVA: 0x8210258 Offset: 0x8210258 VA: 0x8210258
	|-LazyDictionary<ResourceID, object>.TryGetValue
	|
	|-RVA: 0x8210AEC Offset: 0x8210AEC VA: 0x8210AEC
	|-LazyDictionary<uint, bool>.TryGetValue
	|
	|-RVA: 0x8211364 Offset: 0x8211364 VA: 0x8211364
	|-LazyDictionary<uint, object>.TryGetValue
	|
	|-RVA: 0x8211C00 Offset: 0x8211C00 VA: 0x8211C00
	|-LazyDictionary<uint, float>.TryGetValue
	|
	|-RVA: 0x8212478 Offset: 0x8212478 VA: 0x8212478
	|-LazyDictionary<uint, uint>.TryGetValue
	|
	|-RVA: 0x8212D30 Offset: 0x8212D30 VA: 0x8212D30
	|-LazyDictionary<uint, Vector3>.TryGetValue
	|
	|-RVA: 0x8213D68 Offset: 0x8213D68 VA: 0x8213D68
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C67C Offset: 0x820C67C VA: 0x820C67C
	|-LazyDictionary<HMGPJFPFGNN, int>.Remove
	|
	|-RVA: 0x820CF44 Offset: 0x820CF44 VA: 0x820CF44
	|-LazyDictionary<short, object>.Remove
	|
	|-RVA: 0x820D7D0 Offset: 0x820D7D0 VA: 0x820D7D0
	|-LazyDictionary<int, bool>.Remove
	|
	|-RVA: 0x820E098 Offset: 0x820E098 VA: 0x820E098
	|-LazyDictionary<int, Color>.Remove
	|
	|-RVA: 0x820E924 Offset: 0x820E924 VA: 0x820E924
	|-LazyDictionary<int, object>.Remove
	|
	|-RVA: 0x820F1C0 Offset: 0x820F1C0 VA: 0x820F1C0
	|-LazyDictionary<int, float>.Remove
	|
	|-RVA: 0x820FA38 Offset: 0x820FA38 VA: 0x820FA38
	|-LazyDictionary<object, object>.Remove
	|
	|-RVA: 0x82102CC Offset: 0x82102CC VA: 0x82102CC
	|-LazyDictionary<ResourceID, object>.Remove
	|
	|-RVA: 0x8210B5C Offset: 0x8210B5C VA: 0x8210B5C
	|-LazyDictionary<uint, bool>.Remove
	|
	|-RVA: 0x82113D4 Offset: 0x82113D4 VA: 0x82113D4
	|-LazyDictionary<uint, object>.Remove
	|
	|-RVA: 0x8211C70 Offset: 0x8211C70 VA: 0x8211C70
	|-LazyDictionary<uint, float>.Remove
	|
	|-RVA: 0x82124E8 Offset: 0x82124E8 VA: 0x82124E8
	|-LazyDictionary<uint, uint>.Remove
	|
	|-RVA: 0x8212DA4 Offset: 0x8212DA4 VA: 0x8212DA4
	|-LazyDictionary<uint, Vector3>.Remove
	|
	|-RVA: 0x8213F3C Offset: 0x8213F3C VA: 0x8213F3C
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	private void EnsureCreated() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C700 Offset: 0x820C700 VA: 0x820C700
	|-LazyDictionary<HMGPJFPFGNN, int>.EnsureCreated
	|
	|-RVA: 0x820CF9C Offset: 0x820CF9C VA: 0x820CF9C
	|-LazyDictionary<short, object>.EnsureCreated
	|
	|-RVA: 0x820D828 Offset: 0x820D828 VA: 0x820D828
	|-LazyDictionary<int, bool>.EnsureCreated
	|
	|-RVA: 0x820E0F0 Offset: 0x820E0F0 VA: 0x820E0F0
	|-LazyDictionary<int, Color>.EnsureCreated
	|
	|-RVA: 0x820E97C Offset: 0x820E97C VA: 0x820E97C
	|-LazyDictionary<int, object>.EnsureCreated
	|
	|-RVA: 0x820F218 Offset: 0x820F218 VA: 0x820F218
	|-LazyDictionary<int, float>.EnsureCreated
	|
	|-RVA: 0x820FA90 Offset: 0x820FA90 VA: 0x820FA90
	|-LazyDictionary<object, object>.EnsureCreated
	|
	|-RVA: 0x8210328 Offset: 0x8210328 VA: 0x8210328
	|-LazyDictionary<ResourceID, object>.EnsureCreated
	|
	|-RVA: 0x8210BB4 Offset: 0x8210BB4 VA: 0x8210BB4
	|-LazyDictionary<uint, bool>.EnsureCreated
	|
	|-RVA: 0x821142C Offset: 0x821142C VA: 0x821142C
	|-LazyDictionary<uint, object>.EnsureCreated
	|
	|-RVA: 0x8211CC8 Offset: 0x8211CC8 VA: 0x8211CC8
	|-LazyDictionary<uint, float>.EnsureCreated
	|
	|-RVA: 0x8212540 Offset: 0x8212540 VA: 0x8212540
	|-LazyDictionary<uint, uint>.EnsureCreated
	|
	|-RVA: 0x8212DFC Offset: 0x8212DFC VA: 0x8212DFC
	|-LazyDictionary<uint, Vector3>.EnsureCreated
	|
	|-RVA: 0x82140D8 Offset: 0x82140D8 VA: 0x82140D8
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EnsureCreated
	*/

	// RVA: -1 Offset: -1
	public Dictionary.Enumerator<TKey, TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C7D0 Offset: 0x820C7D0 VA: 0x820C7D0
	|-LazyDictionary<HMGPJFPFGNN, int>.GetEnumerator
	|
	|-RVA: 0x820D06C Offset: 0x820D06C VA: 0x820D06C
	|-LazyDictionary<short, object>.GetEnumerator
	|
	|-RVA: 0x820D8F8 Offset: 0x820D8F8 VA: 0x820D8F8
	|-LazyDictionary<int, bool>.GetEnumerator
	|
	|-RVA: 0x820E1C0 Offset: 0x820E1C0 VA: 0x820E1C0
	|-LazyDictionary<int, Color>.GetEnumerator
	|
	|-RVA: 0x820EA4C Offset: 0x820EA4C VA: 0x820EA4C
	|-LazyDictionary<int, object>.GetEnumerator
	|
	|-RVA: 0x820F2E8 Offset: 0x820F2E8 VA: 0x820F2E8
	|-LazyDictionary<int, float>.GetEnumerator
	|
	|-RVA: 0x820FB60 Offset: 0x820FB60 VA: 0x820FB60
	|-LazyDictionary<object, object>.GetEnumerator
	|
	|-RVA: 0x82103F8 Offset: 0x82103F8 VA: 0x82103F8
	|-LazyDictionary<ResourceID, object>.GetEnumerator
	|
	|-RVA: 0x8210C84 Offset: 0x8210C84 VA: 0x8210C84
	|-LazyDictionary<uint, bool>.GetEnumerator
	|
	|-RVA: 0x82114FC Offset: 0x82114FC VA: 0x82114FC
	|-LazyDictionary<uint, object>.GetEnumerator
	|
	|-RVA: 0x8211D98 Offset: 0x8211D98 VA: 0x8211D98
	|-LazyDictionary<uint, float>.GetEnumerator
	|
	|-RVA: 0x8212610 Offset: 0x8212610 VA: 0x8212610
	|-LazyDictionary<uint, uint>.GetEnumerator
	|
	|-RVA: 0x8212ECC Offset: 0x8212ECC VA: 0x8212ECC
	|-LazyDictionary<uint, Vector3>.GetEnumerator
	|
	|-RVA: 0x82141D0 Offset: 0x82141D0 VA: 0x82141D0
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820C8EC Offset: 0x820C8EC VA: 0x820C8EC
	|-LazyDictionary<HMGPJFPFGNN, int>..cctor
	|
	|-RVA: 0x820D180 Offset: 0x820D180 VA: 0x820D180
	|-LazyDictionary<short, object>..cctor
	|
	|-RVA: 0x820DA04 Offset: 0x820DA04 VA: 0x820DA04
	|-LazyDictionary<int, bool>..cctor
	|
	|-RVA: 0x820E2D4 Offset: 0x820E2D4 VA: 0x820E2D4
	|-LazyDictionary<int, Color>..cctor
	|
	|-RVA: 0x820EB60 Offset: 0x820EB60 VA: 0x820EB60
	|-LazyDictionary<int, object>..cctor
	|
	|-RVA: 0x820F3F4 Offset: 0x820F3F4 VA: 0x820F3F4
	|-LazyDictionary<int, float>..cctor
	|
	|-RVA: 0x820FC74 Offset: 0x820FC74 VA: 0x820FC74
	|-LazyDictionary<object, object>..cctor
	|
	|-RVA: 0x821050C Offset: 0x821050C VA: 0x821050C
	|-LazyDictionary<ResourceID, object>..cctor
	|
	|-RVA: 0x8210D90 Offset: 0x8210D90 VA: 0x8210D90
	|-LazyDictionary<uint, bool>..cctor
	|
	|-RVA: 0x8211610 Offset: 0x8211610 VA: 0x8211610
	|-LazyDictionary<uint, object>..cctor
	|
	|-RVA: 0x8211EA4 Offset: 0x8211EA4 VA: 0x8211EA4
	|-LazyDictionary<uint, float>..cctor
	|
	|-RVA: 0x821271C Offset: 0x821271C VA: 0x821271C
	|-LazyDictionary<uint, uint>..cctor
	|
	|-RVA: 0x8212FE0 Offset: 0x8212FE0 VA: 0x8212FE0
	|-LazyDictionary<uint, Vector3>..cctor
	|
	|-RVA: 0x82143B8 Offset: 0x82143B8 VA: 0x82143B8
	|-LazyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..cctor
	*/
}
