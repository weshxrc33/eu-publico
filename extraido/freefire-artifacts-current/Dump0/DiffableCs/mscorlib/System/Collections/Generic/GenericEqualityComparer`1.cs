// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[Serializable]
internal class GenericEqualityComparer<T> : EqualityComparer<T> // TypeDefIndex: 41401
{

	// Methods

	// RVA: -1 Offset: -1 Slot: 8
	public override bool Equals(T x, T y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BE7B8 Offset: 0x80BE7B8 VA: 0x80BE7B8
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>.Equals
	|
	|-RVA: 0x80BEAF4 Offset: 0x80BEAF4 VA: 0x80BEAF4
	|-GenericEqualityComparer<Pair<uint, object>>.Equals
	|
	|-RVA: 0x80BEE58 Offset: 0x80BEE58 VA: 0x80BEE58
	|-GenericEqualityComparer<Pair<uint, uint>>.Equals
	|
	|-RVA: 0x80BF194 Offset: 0x80BF194 VA: 0x80BF194
	|-GenericEqualityComparer<ValueTuple<bool>>.Equals
	|
	|-RVA: 0x80BF4D4 Offset: 0x80BF4D4 VA: 0x80BF4D4
	|-GenericEqualityComparer<ValueTuple<object, object>>.Equals
	|
	|-RVA: 0x80BF838 Offset: 0x80BF838 VA: 0x80BF838
	|-GenericEqualityComparer<ValueTuple<object, object, float>>.Equals
	|
	|-RVA: 0x80BFBEC Offset: 0x80BFBEC VA: 0x80BFBEC
	|-GenericEqualityComparer<BoneWeight>.Equals
	|
	|-RVA: 0x80BFF50 Offset: 0x80BFF50 VA: 0x80BFF50
	|-GenericEqualityComparer<bool>.Equals
	|
	|-RVA: 0x80C0404 Offset: 0x80C0404 VA: 0x80C0404
	|-GenericEqualityComparer<Bounds>.Equals
	|
	|-RVA: 0x80C08FC Offset: 0x80C08FC VA: 0x80C08FC
	|-GenericEqualityComparer<byte>.Equals
	|
	|-RVA: 0x80C0C3C Offset: 0x80C0C3C VA: 0x80C0C3C
	|-GenericEqualityComparer<char>.Equals
	|
	|-RVA: 0x80C10EC Offset: 0x80C10EC VA: 0x80C10EC
	|-GenericEqualityComparer<Color>.Equals
	|
	|-RVA: 0x80C15C0 Offset: 0x80C15C0 VA: 0x80C15C0
	|-GenericEqualityComparer<double>.Equals
	|
	|-RVA: 0x80C191C Offset: 0x80C191C VA: 0x80C191C
	|-GenericEqualityComparer<FCoroutine>.Equals
	|
	|-RVA: 0x80C1CB8 Offset: 0x80C1CB8 VA: 0x80C1CB8
	|-GenericEqualityComparer<HMGPJFPFGNN>.Equals
	|
	|-RVA: 0x80C21C8 Offset: 0x80C21C8 VA: 0x80C21C8
	|-GenericEqualityComparer<short>.Equals
	|
	|-RVA: 0x80C2504 Offset: 0x80C2504 VA: 0x80C2504
	|-GenericEqualityComparer<int>.Equals
	|
	|-RVA: 0x80C2840 Offset: 0x80C2840 VA: 0x80C2840
	|-GenericEqualityComparer<long>.Equals
	|
	|-RVA: 0x80C2B7C Offset: 0x80C2B7C VA: 0x80C2B7C
	|-GenericEqualityComparer<IntPtr>.Equals
	|
	|-RVA: 0x80C2EB8 Offset: 0x80C2EB8 VA: 0x80C2EB8
	|-GenericEqualityComparer<Matrix4x4>.Equals
	|
	|-RVA: 0x80C3410 Offset: 0x80C3410 VA: 0x80C3410
	|-GenericEqualityComparer<object>.Equals
	|
	|-RVA: 0x80C3A18 Offset: 0x80C3A18 VA: 0x80C3A18
	|-GenericEqualityComparer<Playable>.Equals
	|
	|-RVA: 0x80C3EB4 Offset: 0x80C3EB4 VA: 0x80C3EB4
	|-GenericEqualityComparer<Quaternion>.Equals
	|
	|-RVA: 0x80C4368 Offset: 0x80C4368 VA: 0x80C4368
	|-GenericEqualityComparer<Rect>.Equals
	|
	|-RVA: 0x80C4838 Offset: 0x80C4838 VA: 0x80C4838
	|-GenericEqualityComparer<ResourceID>.Equals
	|
	|-RVA: 0x80C4CF0 Offset: 0x80C4CF0 VA: 0x80C4CF0
	|-GenericEqualityComparer<sbyte>.Equals
	|
	|-RVA: 0x80C5030 Offset: 0x80C5030 VA: 0x80C5030
	|-GenericEqualityComparer<float>.Equals
	|
	|-RVA: 0x80C537C Offset: 0x80C537C VA: 0x80C537C
	|-GenericEqualityComparer<SphericalHarmonicsL2>.Equals
	|
	|-RVA: 0x80C5730 Offset: 0x80C5730 VA: 0x80C5730
	|-GenericEqualityComparer<StringSlice>.Equals
	|
	|-RVA: 0x80C5C00 Offset: 0x80C5C00 VA: 0x80C5C00
	|-GenericEqualityComparer<ushort>.Equals
	|
	|-RVA: 0x80C5F3C Offset: 0x80C5F3C VA: 0x80C5F3C
	|-GenericEqualityComparer<uint>.Equals
	|
	|-RVA: 0x80C6278 Offset: 0x80C6278 VA: 0x80C6278
	|-GenericEqualityComparer<ulong>.Equals
	|
	|-RVA: 0x80C65B4 Offset: 0x80C65B4 VA: 0x80C65B4
	|-GenericEqualityComparer<Vector2>.Equals
	|
	|-RVA: 0x80C6948 Offset: 0x80C6948 VA: 0x80C6948
	|-GenericEqualityComparer<Vector2Int>.Equals
	|
	|-RVA: 0x80C6CD0 Offset: 0x80C6CD0 VA: 0x80C6CD0
	|-GenericEqualityComparer<Vector3>.Equals
	|
	|-RVA: 0x80C70EC Offset: 0x80C70EC VA: 0x80C70EC
	|-GenericEqualityComparer<Vector4>.Equals
	|
	|-RVA: 0x80C754C Offset: 0x80C754C VA: 0x80C754C
	|-GenericEqualityComparer<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x80C78B0 Offset: 0x80C78B0 VA: 0x80C78B0
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x80C8824 Offset: 0x80C8824 VA: 0x80C8824
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.Equals
	|
	|-RVA: 0x80C8C40 Offset: 0x80C8C40 VA: 0x80C8C40
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.Equals
	|
	|-RVA: 0x80C8FA4 Offset: 0x80C8FA4 VA: 0x80C8FA4
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public override int GetHashCode(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BE808 Offset: 0x80BE808 VA: 0x80BE808
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>.GetHashCode
	|
	|-RVA: 0x80BEB4C Offset: 0x80BEB4C VA: 0x80BEB4C
	|-GenericEqualityComparer<Pair<uint, object>>.GetHashCode
	|
	|-RVA: 0x80BEEA8 Offset: 0x80BEEA8 VA: 0x80BEEA8
	|-GenericEqualityComparer<Pair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x80BF1E4 Offset: 0x80BF1E4 VA: 0x80BF1E4
	|-GenericEqualityComparer<ValueTuple<bool>>.GetHashCode
	|
	|-RVA: 0x80BF52C Offset: 0x80BF52C VA: 0x80BF52C
	|-GenericEqualityComparer<ValueTuple<object, object>>.GetHashCode
	|
	|-RVA: 0x80BF8A4 Offset: 0x80BF8A4 VA: 0x80BF8A4
	|-GenericEqualityComparer<ValueTuple<object, object, float>>.GetHashCode
	|
	|-RVA: 0x80BFC40 Offset: 0x80BFC40 VA: 0x80BFC40
	|-GenericEqualityComparer<BoneWeight>.GetHashCode
	|
	|-RVA: 0x80C0004 Offset: 0x80C0004 VA: 0x80C0004
	|-GenericEqualityComparer<bool>.GetHashCode
	|
	|-RVA: 0x80C04B0 Offset: 0x80C04B0 VA: 0x80C04B0
	|-GenericEqualityComparer<Bounds>.GetHashCode
	|
	|-RVA: 0x80C094C Offset: 0x80C094C VA: 0x80C094C
	|-GenericEqualityComparer<byte>.GetHashCode
	|
	|-RVA: 0x80C0CF0 Offset: 0x80C0CF0 VA: 0x80C0CF0
	|-GenericEqualityComparer<char>.GetHashCode
	|
	|-RVA: 0x80C119C Offset: 0x80C119C VA: 0x80C119C
	|-GenericEqualityComparer<Color>.GetHashCode
	|
	|-RVA: 0x80C1610 Offset: 0x80C1610 VA: 0x80C1610
	|-GenericEqualityComparer<double>.GetHashCode
	|
	|-RVA: 0x80C1974 Offset: 0x80C1974 VA: 0x80C1974
	|-GenericEqualityComparer<FCoroutine>.GetHashCode
	|
	|-RVA: 0x80C1D74 Offset: 0x80C1D74 VA: 0x80C1D74
	|-GenericEqualityComparer<HMGPJFPFGNN>.GetHashCode
	|
	|-RVA: 0x80C2218 Offset: 0x80C2218 VA: 0x80C2218
	|-GenericEqualityComparer<short>.GetHashCode
	|
	|-RVA: 0x80C2554 Offset: 0x80C2554 VA: 0x80C2554
	|-GenericEqualityComparer<int>.GetHashCode
	|
	|-RVA: 0x80C2890 Offset: 0x80C2890 VA: 0x80C2890
	|-GenericEqualityComparer<long>.GetHashCode
	|
	|-RVA: 0x80C2BCC Offset: 0x80C2BCC VA: 0x80C2BCC
	|-GenericEqualityComparer<IntPtr>.GetHashCode
	|
	|-RVA: 0x80C2F14 Offset: 0x80C2F14 VA: 0x80C2F14
	|-GenericEqualityComparer<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x80C3518 Offset: 0x80C3518 VA: 0x80C3518
	|-GenericEqualityComparer<object>.GetHashCode
	|
	|-RVA: 0x80C3ADC Offset: 0x80C3ADC VA: 0x80C3ADC
	|-GenericEqualityComparer<Playable>.GetHashCode
	|
	|-RVA: 0x80C3F64 Offset: 0x80C3F64 VA: 0x80C3F64
	|-GenericEqualityComparer<Quaternion>.GetHashCode
	|
	|-RVA: 0x80C4434 Offset: 0x80C4434 VA: 0x80C4434
	|-GenericEqualityComparer<Rect>.GetHashCode
	|
	|-RVA: 0x80C48EC Offset: 0x80C48EC VA: 0x80C48EC
	|-GenericEqualityComparer<ResourceID>.GetHashCode
	|
	|-RVA: 0x80C4D40 Offset: 0x80C4D40 VA: 0x80C4D40
	|-GenericEqualityComparer<sbyte>.GetHashCode
	|
	|-RVA: 0x80C5080 Offset: 0x80C5080 VA: 0x80C5080
	|-GenericEqualityComparer<float>.GetHashCode
	|
	|-RVA: 0x80C53E8 Offset: 0x80C53E8 VA: 0x80C53E8
	|-GenericEqualityComparer<SphericalHarmonicsL2>.GetHashCode
	|
	|-RVA: 0x80C57F4 Offset: 0x80C57F4 VA: 0x80C57F4
	|-GenericEqualityComparer<StringSlice>.GetHashCode
	|
	|-RVA: 0x80C5C50 Offset: 0x80C5C50 VA: 0x80C5C50
	|-GenericEqualityComparer<ushort>.GetHashCode
	|
	|-RVA: 0x80C5F8C Offset: 0x80C5F8C VA: 0x80C5F8C
	|-GenericEqualityComparer<uint>.GetHashCode
	|
	|-RVA: 0x80C62C8 Offset: 0x80C62C8 VA: 0x80C62C8
	|-GenericEqualityComparer<ulong>.GetHashCode
	|
	|-RVA: 0x80C6608 Offset: 0x80C6608 VA: 0x80C6608
	|-GenericEqualityComparer<Vector2>.GetHashCode
	|
	|-RVA: 0x80C6988 Offset: 0x80C6988 VA: 0x80C6988
	|-GenericEqualityComparer<Vector2Int>.GetHashCode
	|
	|-RVA: 0x80C6D54 Offset: 0x80C6D54 VA: 0x80C6D54
	|-GenericEqualityComparer<Vector3>.GetHashCode
	|
	|-RVA: 0x80C7188 Offset: 0x80C7188 VA: 0x80C7188
	|-GenericEqualityComparer<Vector4>.GetHashCode
	|
	|-RVA: 0x80C75A4 Offset: 0x80C75A4 VA: 0x80C75A4
	|-GenericEqualityComparer<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x80C7C64 Offset: 0x80C7C64 VA: 0x80C7C64
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x80C88B0 Offset: 0x80C88B0 VA: 0x80C88B0
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.GetHashCode
	|
	|-RVA: 0x80C8C98 Offset: 0x80C8C98 VA: 0x80C8C98
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.GetHashCode
	|
	|-RVA: 0x80C9000 Offset: 0x80C9000 VA: 0x80C9000
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 10
	internal override int IndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BE848 Offset: 0x80BE848 VA: 0x80BE848
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>.IndexOf
	|
	|-RVA: 0x80BEB8C Offset: 0x80BEB8C VA: 0x80BEB8C
	|-GenericEqualityComparer<Pair<uint, object>>.IndexOf
	|
	|-RVA: 0x80BEEE8 Offset: 0x80BEEE8 VA: 0x80BEEE8
	|-GenericEqualityComparer<Pair<uint, uint>>.IndexOf
	|
	|-RVA: 0x80BF224 Offset: 0x80BF224 VA: 0x80BF224
	|-GenericEqualityComparer<ValueTuple<bool>>.IndexOf
	|
	|-RVA: 0x80BF56C Offset: 0x80BF56C VA: 0x80BF56C
	|-GenericEqualityComparer<ValueTuple<object, object>>.IndexOf
	|
	|-RVA: 0x80BF8E0 Offset: 0x80BF8E0 VA: 0x80BF8E0
	|-GenericEqualityComparer<ValueTuple<object, object, float>>.IndexOf
	|
	|-RVA: 0x80BFC7C Offset: 0x80BFC7C VA: 0x80BFC7C
	|-GenericEqualityComparer<BoneWeight>.IndexOf
	|
	|-RVA: 0x80C00B0 Offset: 0x80C00B0 VA: 0x80C00B0
	|-GenericEqualityComparer<bool>.IndexOf
	|
	|-RVA: 0x80C0594 Offset: 0x80C0594 VA: 0x80C0594
	|-GenericEqualityComparer<Bounds>.IndexOf
	|
	|-RVA: 0x80C098C Offset: 0x80C098C VA: 0x80C098C
	|-GenericEqualityComparer<byte>.IndexOf
	|
	|-RVA: 0x80C0D9C Offset: 0x80C0D9C VA: 0x80C0D9C
	|-GenericEqualityComparer<char>.IndexOf
	|
	|-RVA: 0x80C1250 Offset: 0x80C1250 VA: 0x80C1250
	|-GenericEqualityComparer<Color>.IndexOf
	|
	|-RVA: 0x80C1660 Offset: 0x80C1660 VA: 0x80C1660
	|-GenericEqualityComparer<double>.IndexOf
	|
	|-RVA: 0x80C19EC Offset: 0x80C19EC VA: 0x80C19EC
	|-GenericEqualityComparer<FCoroutine>.IndexOf
	|
	|-RVA: 0x80C1E24 Offset: 0x80C1E24 VA: 0x80C1E24
	|-GenericEqualityComparer<HMGPJFPFGNN>.IndexOf
	|
	|-RVA: 0x80C2258 Offset: 0x80C2258 VA: 0x80C2258
	|-GenericEqualityComparer<short>.IndexOf
	|
	|-RVA: 0x80C2594 Offset: 0x80C2594 VA: 0x80C2594
	|-GenericEqualityComparer<int>.IndexOf
	|
	|-RVA: 0x80C28D0 Offset: 0x80C28D0 VA: 0x80C28D0
	|-GenericEqualityComparer<long>.IndexOf
	|
	|-RVA: 0x80C2C0C Offset: 0x80C2C0C VA: 0x80C2C0C
	|-GenericEqualityComparer<IntPtr>.IndexOf
	|
	|-RVA: 0x80C312C Offset: 0x80C312C VA: 0x80C312C
	|-GenericEqualityComparer<Matrix4x4>.IndexOf
	|
	|-RVA: 0x80C3554 Offset: 0x80C3554 VA: 0x80C3554
	|-GenericEqualityComparer<object>.IndexOf
	|
	|-RVA: 0x80C3B54 Offset: 0x80C3B54 VA: 0x80C3B54
	|-GenericEqualityComparer<Playable>.IndexOf
	|
	|-RVA: 0x80C3FF8 Offset: 0x80C3FF8 VA: 0x80C3FF8
	|-GenericEqualityComparer<Quaternion>.IndexOf
	|
	|-RVA: 0x80C4478 Offset: 0x80C4478 VA: 0x80C4478
	|-GenericEqualityComparer<Rect>.IndexOf
	|
	|-RVA: 0x80C4998 Offset: 0x80C4998 VA: 0x80C4998
	|-GenericEqualityComparer<ResourceID>.IndexOf
	|
	|-RVA: 0x80C4D80 Offset: 0x80C4D80 VA: 0x80C4D80
	|-GenericEqualityComparer<sbyte>.IndexOf
	|
	|-RVA: 0x80C50C0 Offset: 0x80C50C0 VA: 0x80C50C0
	|-GenericEqualityComparer<float>.IndexOf
	|
	|-RVA: 0x80C5424 Offset: 0x80C5424 VA: 0x80C5424
	|-GenericEqualityComparer<SphericalHarmonicsL2>.IndexOf
	|
	|-RVA: 0x80C58A0 Offset: 0x80C58A0 VA: 0x80C58A0
	|-GenericEqualityComparer<StringSlice>.IndexOf
	|
	|-RVA: 0x80C5C90 Offset: 0x80C5C90 VA: 0x80C5C90
	|-GenericEqualityComparer<ushort>.IndexOf
	|
	|-RVA: 0x80C5FCC Offset: 0x80C5FCC VA: 0x80C5FCC
	|-GenericEqualityComparer<uint>.IndexOf
	|
	|-RVA: 0x80C6308 Offset: 0x80C6308 VA: 0x80C6308
	|-GenericEqualityComparer<ulong>.IndexOf
	|
	|-RVA: 0x80C6668 Offset: 0x80C6668 VA: 0x80C6668
	|-GenericEqualityComparer<Vector2>.IndexOf
	|
	|-RVA: 0x80C69F0 Offset: 0x80C69F0 VA: 0x80C69F0
	|-GenericEqualityComparer<Vector2Int>.IndexOf
	|
	|-RVA: 0x80C6DD4 Offset: 0x80C6DD4 VA: 0x80C6DD4
	|-GenericEqualityComparer<Vector3>.IndexOf
	|
	|-RVA: 0x80C721C Offset: 0x80C721C VA: 0x80C721C
	|-GenericEqualityComparer<Vector4>.IndexOf
	|
	|-RVA: 0x80C75E4 Offset: 0x80C75E4 VA: 0x80C75E4
	|-GenericEqualityComparer<VertexAttributeDescriptor>.IndexOf
	|
	|-RVA: 0x80C7EF4 Offset: 0x80C7EF4 VA: 0x80C7EF4
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>.IndexOf
	|
	|-RVA: 0x80C88EC Offset: 0x80C88EC VA: 0x80C88EC
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.IndexOf
	|
	|-RVA: 0x80C8CD8 Offset: 0x80C8CD8 VA: 0x80C8CD8
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.IndexOf
	|
	|-RVA: 0x80C903C Offset: 0x80C903C VA: 0x80C903C
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 11
	internal override int LastIndexOf(T[] array, T value, int startIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BE8F8 Offset: 0x80BE8F8 VA: 0x80BE8F8
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>.LastIndexOf
	|
	|-RVA: 0x80BEC4C Offset: 0x80BEC4C VA: 0x80BEC4C
	|-GenericEqualityComparer<Pair<uint, object>>.LastIndexOf
	|
	|-RVA: 0x80BEF98 Offset: 0x80BEF98 VA: 0x80BEF98
	|-GenericEqualityComparer<Pair<uint, uint>>.LastIndexOf
	|
	|-RVA: 0x80BF2D8 Offset: 0x80BF2D8 VA: 0x80BF2D8
	|-GenericEqualityComparer<ValueTuple<bool>>.LastIndexOf
	|
	|-RVA: 0x80BF62C Offset: 0x80BF62C VA: 0x80BF62C
	|-GenericEqualityComparer<ValueTuple<object, object>>.LastIndexOf
	|
	|-RVA: 0x80BF9BC Offset: 0x80BF9BC VA: 0x80BF9BC
	|-GenericEqualityComparer<ValueTuple<object, object, float>>.LastIndexOf
	|
	|-RVA: 0x80BFD40 Offset: 0x80BFD40 VA: 0x80BFD40
	|-GenericEqualityComparer<BoneWeight>.LastIndexOf
	|
	|-RVA: 0x80C01B4 Offset: 0x80C01B4 VA: 0x80C01B4
	|-GenericEqualityComparer<bool>.LastIndexOf
	|
	|-RVA: 0x80C069C Offset: 0x80C069C VA: 0x80C069C
	|-GenericEqualityComparer<Bounds>.LastIndexOf
	|
	|-RVA: 0x80C0A40 Offset: 0x80C0A40 VA: 0x80C0A40
	|-GenericEqualityComparer<byte>.LastIndexOf
	|
	|-RVA: 0x80C0E9C Offset: 0x80C0E9C VA: 0x80C0E9C
	|-GenericEqualityComparer<char>.LastIndexOf
	|
	|-RVA: 0x80C1360 Offset: 0x80C1360 VA: 0x80C1360
	|-GenericEqualityComparer<Color>.LastIndexOf
	|
	|-RVA: 0x80C1718 Offset: 0x80C1718 VA: 0x80C1718
	|-GenericEqualityComparer<double>.LastIndexOf
	|
	|-RVA: 0x80C1AAC Offset: 0x80C1AAC VA: 0x80C1AAC
	|-GenericEqualityComparer<FCoroutine>.LastIndexOf
	|
	|-RVA: 0x80C1F50 Offset: 0x80C1F50 VA: 0x80C1F50
	|-GenericEqualityComparer<HMGPJFPFGNN>.LastIndexOf
	|
	|-RVA: 0x80C2308 Offset: 0x80C2308 VA: 0x80C2308
	|-GenericEqualityComparer<short>.LastIndexOf
	|
	|-RVA: 0x80C2644 Offset: 0x80C2644 VA: 0x80C2644
	|-GenericEqualityComparer<int>.LastIndexOf
	|
	|-RVA: 0x80C2980 Offset: 0x80C2980 VA: 0x80C2980
	|-GenericEqualityComparer<long>.LastIndexOf
	|
	|-RVA: 0x80C2CBC Offset: 0x80C2CBC VA: 0x80C2CBC
	|-GenericEqualityComparer<IntPtr>.LastIndexOf
	|
	|-RVA: 0x80C31F8 Offset: 0x80C31F8 VA: 0x80C31F8
	|-GenericEqualityComparer<Matrix4x4>.LastIndexOf
	|
	|-RVA: 0x80C3714 Offset: 0x80C3714 VA: 0x80C3714
	|-GenericEqualityComparer<object>.LastIndexOf
	|
	|-RVA: 0x80C3C5C Offset: 0x80C3C5C VA: 0x80C3C5C
	|-GenericEqualityComparer<Playable>.LastIndexOf
	|
	|-RVA: 0x80C4108 Offset: 0x80C4108 VA: 0x80C4108
	|-GenericEqualityComparer<Quaternion>.LastIndexOf
	|
	|-RVA: 0x80C45B0 Offset: 0x80C45B0 VA: 0x80C45B0
	|-GenericEqualityComparer<Rect>.LastIndexOf
	|
	|-RVA: 0x80C4A9C Offset: 0x80C4A9C VA: 0x80C4A9C
	|-GenericEqualityComparer<ResourceID>.LastIndexOf
	|
	|-RVA: 0x80C4E34 Offset: 0x80C4E34 VA: 0x80C4E34
	|-GenericEqualityComparer<sbyte>.LastIndexOf
	|
	|-RVA: 0x80C5178 Offset: 0x80C5178 VA: 0x80C5178
	|-GenericEqualityComparer<float>.LastIndexOf
	|
	|-RVA: 0x80C5500 Offset: 0x80C5500 VA: 0x80C5500
	|-GenericEqualityComparer<SphericalHarmonicsL2>.LastIndexOf
	|
	|-RVA: 0x80C59A8 Offset: 0x80C59A8 VA: 0x80C59A8
	|-GenericEqualityComparer<StringSlice>.LastIndexOf
	|
	|-RVA: 0x80C5D40 Offset: 0x80C5D40 VA: 0x80C5D40
	|-GenericEqualityComparer<ushort>.LastIndexOf
	|
	|-RVA: 0x80C607C Offset: 0x80C607C VA: 0x80C607C
	|-GenericEqualityComparer<uint>.LastIndexOf
	|
	|-RVA: 0x80C63B8 Offset: 0x80C63B8 VA: 0x80C63B8
	|-GenericEqualityComparer<ulong>.LastIndexOf
	|
	|-RVA: 0x80C6730 Offset: 0x80C6730 VA: 0x80C6730
	|-GenericEqualityComparer<Vector2>.LastIndexOf
	|
	|-RVA: 0x80C6AB8 Offset: 0x80C6AB8 VA: 0x80C6AB8
	|-GenericEqualityComparer<Vector2Int>.LastIndexOf
	|
	|-RVA: 0x80C6EB8 Offset: 0x80C6EB8 VA: 0x80C6EB8
	|-GenericEqualityComparer<Vector3>.LastIndexOf
	|
	|-RVA: 0x80C730C Offset: 0x80C730C VA: 0x80C730C
	|-GenericEqualityComparer<Vector4>.LastIndexOf
	|
	|-RVA: 0x80C76A4 Offset: 0x80C76A4 VA: 0x80C76A4
	|-GenericEqualityComparer<VertexAttributeDescriptor>.LastIndexOf
	|
	|-RVA: 0x80C82AC Offset: 0x80C82AC VA: 0x80C82AC
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>.LastIndexOf
	|
	|-RVA: 0x80C89F0 Offset: 0x80C89F0 VA: 0x80C89F0
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.LastIndexOf
	|
	|-RVA: 0x80C8D98 Offset: 0x80C8D98 VA: 0x80C8D98
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.LastIndexOf
	|
	|-RVA: 0x80C9108 Offset: 0x80C9108 VA: 0x80C9108
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>.LastIndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BE99C Offset: 0x80BE99C VA: 0x80BE99C
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>.Equals
	|
	|-RVA: 0x80BED00 Offset: 0x80BED00 VA: 0x80BED00
	|-GenericEqualityComparer<Pair<uint, object>>.Equals
	|
	|-RVA: 0x80BF03C Offset: 0x80BF03C VA: 0x80BF03C
	|-GenericEqualityComparer<Pair<uint, uint>>.Equals
	|
	|-RVA: 0x80BF37C Offset: 0x80BF37C VA: 0x80BF37C
	|-GenericEqualityComparer<ValueTuple<bool>>.Equals
	|
	|-RVA: 0x80BF6E0 Offset: 0x80BF6E0 VA: 0x80BF6E0
	|-GenericEqualityComparer<ValueTuple<object, object>>.Equals
	|
	|-RVA: 0x80BFA94 Offset: 0x80BFA94 VA: 0x80BFA94
	|-GenericEqualityComparer<ValueTuple<object, object, float>>.Equals
	|
	|-RVA: 0x80BFDF8 Offset: 0x80BFDF8 VA: 0x80BFDF8
	|-GenericEqualityComparer<BoneWeight>.Equals
	|
	|-RVA: 0x80C02AC Offset: 0x80C02AC VA: 0x80C02AC
	|-GenericEqualityComparer<bool>.Equals
	|
	|-RVA: 0x80C07A4 Offset: 0x80C07A4 VA: 0x80C07A4
	|-GenericEqualityComparer<Bounds>.Equals
	|
	|-RVA: 0x80C0AE4 Offset: 0x80C0AE4 VA: 0x80C0AE4
	|-GenericEqualityComparer<byte>.Equals
	|
	|-RVA: 0x80C0F94 Offset: 0x80C0F94 VA: 0x80C0F94
	|-GenericEqualityComparer<char>.Equals
	|
	|-RVA: 0x80C1468 Offset: 0x80C1468 VA: 0x80C1468
	|-GenericEqualityComparer<Color>.Equals
	|
	|-RVA: 0x80C17C4 Offset: 0x80C17C4 VA: 0x80C17C4
	|-GenericEqualityComparer<double>.Equals
	|
	|-RVA: 0x80C1B60 Offset: 0x80C1B60 VA: 0x80C1B60
	|-GenericEqualityComparer<FCoroutine>.Equals
	|
	|-RVA: 0x80C2070 Offset: 0x80C2070 VA: 0x80C2070
	|-GenericEqualityComparer<HMGPJFPFGNN>.Equals
	|
	|-RVA: 0x80C23AC Offset: 0x80C23AC VA: 0x80C23AC
	|-GenericEqualityComparer<short>.Equals
	|
	|-RVA: 0x80C26E8 Offset: 0x80C26E8 VA: 0x80C26E8
	|-GenericEqualityComparer<int>.Equals
	|
	|-RVA: 0x80C2A24 Offset: 0x80C2A24 VA: 0x80C2A24
	|-GenericEqualityComparer<long>.Equals
	|
	|-RVA: 0x80C2D60 Offset: 0x80C2D60 VA: 0x80C2D60
	|-GenericEqualityComparer<IntPtr>.Equals
	|
	|-RVA: 0x80C32B8 Offset: 0x80C32B8 VA: 0x80C32B8
	|-GenericEqualityComparer<Matrix4x4>.Equals
	|
	|-RVA: 0x80C38C0 Offset: 0x80C38C0 VA: 0x80C38C0
	|-GenericEqualityComparer<object>.Equals
	|
	|-RVA: 0x80C3D5C Offset: 0x80C3D5C VA: 0x80C3D5C
	|-GenericEqualityComparer<Playable>.Equals
	|
	|-RVA: 0x80C4210 Offset: 0x80C4210 VA: 0x80C4210
	|-GenericEqualityComparer<Quaternion>.Equals
	|
	|-RVA: 0x80C46E0 Offset: 0x80C46E0 VA: 0x80C46E0
	|-GenericEqualityComparer<Rect>.Equals
	|
	|-RVA: 0x80C4B98 Offset: 0x80C4B98 VA: 0x80C4B98
	|-GenericEqualityComparer<ResourceID>.Equals
	|
	|-RVA: 0x80C4ED8 Offset: 0x80C4ED8 VA: 0x80C4ED8
	|-GenericEqualityComparer<sbyte>.Equals
	|
	|-RVA: 0x80C5224 Offset: 0x80C5224 VA: 0x80C5224
	|-GenericEqualityComparer<float>.Equals
	|
	|-RVA: 0x80C55D8 Offset: 0x80C55D8 VA: 0x80C55D8
	|-GenericEqualityComparer<SphericalHarmonicsL2>.Equals
	|
	|-RVA: 0x80C5AA8 Offset: 0x80C5AA8 VA: 0x80C5AA8
	|-GenericEqualityComparer<StringSlice>.Equals
	|
	|-RVA: 0x80C5DE4 Offset: 0x80C5DE4 VA: 0x80C5DE4
	|-GenericEqualityComparer<ushort>.Equals
	|
	|-RVA: 0x80C6120 Offset: 0x80C6120 VA: 0x80C6120
	|-GenericEqualityComparer<uint>.Equals
	|
	|-RVA: 0x80C645C Offset: 0x80C645C VA: 0x80C645C
	|-GenericEqualityComparer<ulong>.Equals
	|
	|-RVA: 0x80C67F0 Offset: 0x80C67F0 VA: 0x80C67F0
	|-GenericEqualityComparer<Vector2>.Equals
	|
	|-RVA: 0x80C6B78 Offset: 0x80C6B78 VA: 0x80C6B78
	|-GenericEqualityComparer<Vector2Int>.Equals
	|
	|-RVA: 0x80C6F94 Offset: 0x80C6F94 VA: 0x80C6F94
	|-GenericEqualityComparer<Vector3>.Equals
	|
	|-RVA: 0x80C73F4 Offset: 0x80C73F4 VA: 0x80C73F4
	|-GenericEqualityComparer<Vector4>.Equals
	|
	|-RVA: 0x80C7758 Offset: 0x80C7758 VA: 0x80C7758
	|-GenericEqualityComparer<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x80C8690 Offset: 0x80C8690 VA: 0x80C8690
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x80C8AE8 Offset: 0x80C8AE8 VA: 0x80C8AE8
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.Equals
	|
	|-RVA: 0x80C8E4C Offset: 0x80C8E4C VA: 0x80C8E4C
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.Equals
	|
	|-RVA: 0x80C91D0 Offset: 0x80C91D0 VA: 0x80C91D0
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BEA44 Offset: 0x80BEA44 VA: 0x80BEA44
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>.GetHashCode
	|
	|-RVA: 0x80BEDA8 Offset: 0x80BEDA8 VA: 0x80BEDA8
	|-GenericEqualityComparer<Pair<uint, object>>.GetHashCode
	|
	|-RVA: 0x80BF0E4 Offset: 0x80BF0E4 VA: 0x80BF0E4
	|-GenericEqualityComparer<Pair<uint, uint>>.GetHashCode
	|
	|-RVA: 0x80BF424 Offset: 0x80BF424 VA: 0x80BF424
	|-GenericEqualityComparer<ValueTuple<bool>>.GetHashCode
	|
	|-RVA: 0x80BF788 Offset: 0x80BF788 VA: 0x80BF788
	|-GenericEqualityComparer<ValueTuple<object, object>>.GetHashCode
	|
	|-RVA: 0x80BFB3C Offset: 0x80BFB3C VA: 0x80BFB3C
	|-GenericEqualityComparer<ValueTuple<object, object, float>>.GetHashCode
	|
	|-RVA: 0x80BFEA0 Offset: 0x80BFEA0 VA: 0x80BFEA0
	|-GenericEqualityComparer<BoneWeight>.GetHashCode
	|
	|-RVA: 0x80C0354 Offset: 0x80C0354 VA: 0x80C0354
	|-GenericEqualityComparer<bool>.GetHashCode
	|
	|-RVA: 0x80C084C Offset: 0x80C084C VA: 0x80C084C
	|-GenericEqualityComparer<Bounds>.GetHashCode
	|
	|-RVA: 0x80C0B8C Offset: 0x80C0B8C VA: 0x80C0B8C
	|-GenericEqualityComparer<byte>.GetHashCode
	|
	|-RVA: 0x80C103C Offset: 0x80C103C VA: 0x80C103C
	|-GenericEqualityComparer<char>.GetHashCode
	|
	|-RVA: 0x80C1510 Offset: 0x80C1510 VA: 0x80C1510
	|-GenericEqualityComparer<Color>.GetHashCode
	|
	|-RVA: 0x80C186C Offset: 0x80C186C VA: 0x80C186C
	|-GenericEqualityComparer<double>.GetHashCode
	|
	|-RVA: 0x80C1C08 Offset: 0x80C1C08 VA: 0x80C1C08
	|-GenericEqualityComparer<FCoroutine>.GetHashCode
	|
	|-RVA: 0x80C2118 Offset: 0x80C2118 VA: 0x80C2118
	|-GenericEqualityComparer<HMGPJFPFGNN>.GetHashCode
	|
	|-RVA: 0x80C2454 Offset: 0x80C2454 VA: 0x80C2454
	|-GenericEqualityComparer<short>.GetHashCode
	|
	|-RVA: 0x80C2790 Offset: 0x80C2790 VA: 0x80C2790
	|-GenericEqualityComparer<int>.GetHashCode
	|
	|-RVA: 0x80C2ACC Offset: 0x80C2ACC VA: 0x80C2ACC
	|-GenericEqualityComparer<long>.GetHashCode
	|
	|-RVA: 0x80C2E08 Offset: 0x80C2E08 VA: 0x80C2E08
	|-GenericEqualityComparer<IntPtr>.GetHashCode
	|
	|-RVA: 0x80C3360 Offset: 0x80C3360 VA: 0x80C3360
	|-GenericEqualityComparer<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x80C3968 Offset: 0x80C3968 VA: 0x80C3968
	|-GenericEqualityComparer<object>.GetHashCode
	|
	|-RVA: 0x80C3E04 Offset: 0x80C3E04 VA: 0x80C3E04
	|-GenericEqualityComparer<Playable>.GetHashCode
	|
	|-RVA: 0x80C42B8 Offset: 0x80C42B8 VA: 0x80C42B8
	|-GenericEqualityComparer<Quaternion>.GetHashCode
	|
	|-RVA: 0x80C4788 Offset: 0x80C4788 VA: 0x80C4788
	|-GenericEqualityComparer<Rect>.GetHashCode
	|
	|-RVA: 0x80C4C40 Offset: 0x80C4C40 VA: 0x80C4C40
	|-GenericEqualityComparer<ResourceID>.GetHashCode
	|
	|-RVA: 0x80C4F80 Offset: 0x80C4F80 VA: 0x80C4F80
	|-GenericEqualityComparer<sbyte>.GetHashCode
	|
	|-RVA: 0x80C52CC Offset: 0x80C52CC VA: 0x80C52CC
	|-GenericEqualityComparer<float>.GetHashCode
	|
	|-RVA: 0x80C5680 Offset: 0x80C5680 VA: 0x80C5680
	|-GenericEqualityComparer<SphericalHarmonicsL2>.GetHashCode
	|
	|-RVA: 0x80C5B50 Offset: 0x80C5B50 VA: 0x80C5B50
	|-GenericEqualityComparer<StringSlice>.GetHashCode
	|
	|-RVA: 0x80C5E8C Offset: 0x80C5E8C VA: 0x80C5E8C
	|-GenericEqualityComparer<ushort>.GetHashCode
	|
	|-RVA: 0x80C61C8 Offset: 0x80C61C8 VA: 0x80C61C8
	|-GenericEqualityComparer<uint>.GetHashCode
	|
	|-RVA: 0x80C6504 Offset: 0x80C6504 VA: 0x80C6504
	|-GenericEqualityComparer<ulong>.GetHashCode
	|
	|-RVA: 0x80C6898 Offset: 0x80C6898 VA: 0x80C6898
	|-GenericEqualityComparer<Vector2>.GetHashCode
	|
	|-RVA: 0x80C6C20 Offset: 0x80C6C20 VA: 0x80C6C20
	|-GenericEqualityComparer<Vector2Int>.GetHashCode
	|
	|-RVA: 0x80C703C Offset: 0x80C703C VA: 0x80C703C
	|-GenericEqualityComparer<Vector3>.GetHashCode
	|
	|-RVA: 0x80C749C Offset: 0x80C749C VA: 0x80C749C
	|-GenericEqualityComparer<Vector4>.GetHashCode
	|
	|-RVA: 0x80C7800 Offset: 0x80C7800 VA: 0x80C7800
	|-GenericEqualityComparer<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x80C8738 Offset: 0x80C8738 VA: 0x80C8738
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x80C8B90 Offset: 0x80C8B90 VA: 0x80C8B90
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>.GetHashCode
	|
	|-RVA: 0x80C8EF4 Offset: 0x80C8EF4 VA: 0x80C8EF4
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>.GetHashCode
	|
	|-RVA: 0x80C9278 Offset: 0x80C9278 VA: 0x80C9278
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BEAB4 Offset: 0x80BEAB4 VA: 0x80BEAB4
	|-GenericEqualityComparer<Pair<uint, Int32Enum>>..ctor
	|
	|-RVA: 0x80BEE18 Offset: 0x80BEE18 VA: 0x80BEE18
	|-GenericEqualityComparer<Pair<uint, object>>..ctor
	|
	|-RVA: 0x80BF154 Offset: 0x80BF154 VA: 0x80BF154
	|-GenericEqualityComparer<Pair<uint, uint>>..ctor
	|
	|-RVA: 0x80BF494 Offset: 0x80BF494 VA: 0x80BF494
	|-GenericEqualityComparer<ValueTuple<bool>>..ctor
	|
	|-RVA: 0x80BF7F8 Offset: 0x80BF7F8 VA: 0x80BF7F8
	|-GenericEqualityComparer<ValueTuple<object, object>>..ctor
	|
	|-RVA: 0x80BFBAC Offset: 0x80BFBAC VA: 0x80BFBAC
	|-GenericEqualityComparer<ValueTuple<object, object, float>>..ctor
	|
	|-RVA: 0x80BFF10 Offset: 0x80BFF10 VA: 0x80BFF10
	|-GenericEqualityComparer<BoneWeight>..ctor
	|
	|-RVA: 0x80C03C4 Offset: 0x80C03C4 VA: 0x80C03C4
	|-GenericEqualityComparer<bool>..ctor
	|
	|-RVA: 0x80C08BC Offset: 0x80C08BC VA: 0x80C08BC
	|-GenericEqualityComparer<Bounds>..ctor
	|
	|-RVA: 0x80C0BFC Offset: 0x80C0BFC VA: 0x80C0BFC
	|-GenericEqualityComparer<byte>..ctor
	|
	|-RVA: 0x80C10AC Offset: 0x80C10AC VA: 0x80C10AC
	|-GenericEqualityComparer<char>..ctor
	|
	|-RVA: 0x80C1580 Offset: 0x80C1580 VA: 0x80C1580
	|-GenericEqualityComparer<Color>..ctor
	|
	|-RVA: 0x80C18DC Offset: 0x80C18DC VA: 0x80C18DC
	|-GenericEqualityComparer<double>..ctor
	|
	|-RVA: 0x80C1C78 Offset: 0x80C1C78 VA: 0x80C1C78
	|-GenericEqualityComparer<FCoroutine>..ctor
	|
	|-RVA: 0x80C2188 Offset: 0x80C2188 VA: 0x80C2188
	|-GenericEqualityComparer<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x80C24C4 Offset: 0x80C24C4 VA: 0x80C24C4
	|-GenericEqualityComparer<short>..ctor
	|
	|-RVA: 0x80C2800 Offset: 0x80C2800 VA: 0x80C2800
	|-GenericEqualityComparer<int>..ctor
	|
	|-RVA: 0x80C2B3C Offset: 0x80C2B3C VA: 0x80C2B3C
	|-GenericEqualityComparer<long>..ctor
	|
	|-RVA: 0x80C2E78 Offset: 0x80C2E78 VA: 0x80C2E78
	|-GenericEqualityComparer<IntPtr>..ctor
	|
	|-RVA: 0x80C33D0 Offset: 0x80C33D0 VA: 0x80C33D0
	|-GenericEqualityComparer<Matrix4x4>..ctor
	|
	|-RVA: 0x80C39D8 Offset: 0x80C39D8 VA: 0x80C39D8
	|-GenericEqualityComparer<object>..ctor
	|
	|-RVA: 0x80C3E74 Offset: 0x80C3E74 VA: 0x80C3E74
	|-GenericEqualityComparer<Playable>..ctor
	|
	|-RVA: 0x80C4328 Offset: 0x80C4328 VA: 0x80C4328
	|-GenericEqualityComparer<Quaternion>..ctor
	|
	|-RVA: 0x80C47F8 Offset: 0x80C47F8 VA: 0x80C47F8
	|-GenericEqualityComparer<Rect>..ctor
	|
	|-RVA: 0x80C4CB0 Offset: 0x80C4CB0 VA: 0x80C4CB0
	|-GenericEqualityComparer<ResourceID>..ctor
	|
	|-RVA: 0x80C4FF0 Offset: 0x80C4FF0 VA: 0x80C4FF0
	|-GenericEqualityComparer<sbyte>..ctor
	|
	|-RVA: 0x80C533C Offset: 0x80C533C VA: 0x80C533C
	|-GenericEqualityComparer<float>..ctor
	|
	|-RVA: 0x80C56F0 Offset: 0x80C56F0 VA: 0x80C56F0
	|-GenericEqualityComparer<SphericalHarmonicsL2>..ctor
	|
	|-RVA: 0x80C5BC0 Offset: 0x80C5BC0 VA: 0x80C5BC0
	|-GenericEqualityComparer<StringSlice>..ctor
	|
	|-RVA: 0x80C5EFC Offset: 0x80C5EFC VA: 0x80C5EFC
	|-GenericEqualityComparer<ushort>..ctor
	|
	|-RVA: 0x80C6238 Offset: 0x80C6238 VA: 0x80C6238
	|-GenericEqualityComparer<uint>..ctor
	|
	|-RVA: 0x80C6574 Offset: 0x80C6574 VA: 0x80C6574
	|-GenericEqualityComparer<ulong>..ctor
	|
	|-RVA: 0x80C6908 Offset: 0x80C6908 VA: 0x80C6908
	|-GenericEqualityComparer<Vector2>..ctor
	|
	|-RVA: 0x80C6C90 Offset: 0x80C6C90 VA: 0x80C6C90
	|-GenericEqualityComparer<Vector2Int>..ctor
	|
	|-RVA: 0x80C70AC Offset: 0x80C70AC VA: 0x80C70AC
	|-GenericEqualityComparer<Vector3>..ctor
	|
	|-RVA: 0x80C750C Offset: 0x80C750C VA: 0x80C750C
	|-GenericEqualityComparer<Vector4>..ctor
	|
	|-RVA: 0x80C7870 Offset: 0x80C7870 VA: 0x80C7870
	|-GenericEqualityComparer<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x80C87A8 Offset: 0x80C87A8 VA: 0x80C87A8
	|-GenericEqualityComparer<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x80C8C00 Offset: 0x80C8C00 VA: 0x80C8C00
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.LayoutKey>..ctor
	|
	|-RVA: 0x80C8F64 Offset: 0x80C8F64 VA: 0x80C8F64
	|-GenericEqualityComparer<AdminAbuseChatHistoryFeed.StableKey>..ctor
	|
	|-RVA: 0x80C92E8 Offset: 0x80C92E8 VA: 0x80C92E8
	|-GenericEqualityComparer<Regex.CachedCodeEntryKey>..ctor
	*/
}
