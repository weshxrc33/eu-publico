// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class DataChangedHanlder<T> : MulticastDelegate // TypeDefIndex: 39109
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873B654 Offset: 0x873B654 VA: 0x873B654
	|-DataChangedHanlder<bool>..ctor
	|
	|-RVA: 0x873B858 Offset: 0x873B858 VA: 0x873B858
	|-DataChangedHanlder<byte>..ctor
	|
	|-RVA: 0x873BA5C Offset: 0x873BA5C VA: 0x873BA5C
	|-DataChangedHanlder<short>..ctor
	|
	|-RVA: 0x873BC60 Offset: 0x873BC60 VA: 0x873BC60
	|-DataChangedHanlder<int>..ctor
	|
	|-RVA: 0x873BE60 Offset: 0x873BE60 VA: 0x873BE60
	|-DataChangedHanlder<long>..ctor
	|
	|-RVA: 0x873C060 Offset: 0x873C060 VA: 0x873C060
	|-DataChangedHanlder<sbyte>..ctor
	|
	|-RVA: 0x873C25C Offset: 0x873C25C VA: 0x873C25C
	|-DataChangedHanlder<float>..ctor
	|
	|-RVA: 0x873C45C Offset: 0x873C45C VA: 0x873C45C
	|-DataChangedHanlder<ushort>..ctor
	|
	|-RVA: 0x873C660 Offset: 0x873C660 VA: 0x873C660
	|-DataChangedHanlder<uint>..ctor
	|
	|-RVA: 0x873C860 Offset: 0x873C860 VA: 0x873C860
	|-DataChangedHanlder<ulong>..ctor
	|
	|-RVA: 0x873CF24 Offset: 0x873CF24 VA: 0x873CF24
	|-DataChangedHanlder<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T oldValue, T newValue);
	/* GenericInstMethod :
	|
	|-RVA: 0x873B6F8 Offset: 0x873B6F8 VA: 0x873B6F8
	|-DataChangedHanlder<bool>.Invoke
	|
	|-RVA: 0x873B8FC Offset: 0x873B8FC VA: 0x873B8FC
	|-DataChangedHanlder<byte>.Invoke
	|
	|-RVA: 0x873BB00 Offset: 0x873BB00 VA: 0x873BB00
	|-DataChangedHanlder<short>.Invoke
	|
	|-RVA: 0x873BD04 Offset: 0x873BD04 VA: 0x873BD04
	|-DataChangedHanlder<int>.Invoke
	|
	|-RVA: 0x873BF04 Offset: 0x873BF04 VA: 0x873BF04
	|-DataChangedHanlder<long>.Invoke
	|
	|-RVA: 0x873C104 Offset: 0x873C104 VA: 0x873C104
	|-DataChangedHanlder<sbyte>.Invoke
	|
	|-RVA: 0x873C300 Offset: 0x873C300 VA: 0x873C300
	|-DataChangedHanlder<float>.Invoke
	|
	|-RVA: 0x873C500 Offset: 0x873C500 VA: 0x873C500
	|-DataChangedHanlder<ushort>.Invoke
	|
	|-RVA: 0x873C704 Offset: 0x873C704 VA: 0x873C704
	|-DataChangedHanlder<uint>.Invoke
	|
	|-RVA: 0x873C904 Offset: 0x873C904 VA: 0x873C904
	|-DataChangedHanlder<ulong>.Invoke
	|
	|-RVA: 0x873D03C Offset: 0x873D03C VA: 0x873D03C
	|-DataChangedHanlder<__Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T oldValue, T newValue, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x873B70C Offset: 0x873B70C VA: 0x873B70C
	|-DataChangedHanlder<bool>.BeginInvoke
	|
	|-RVA: 0x873B910 Offset: 0x873B910 VA: 0x873B910
	|-DataChangedHanlder<byte>.BeginInvoke
	|
	|-RVA: 0x873BB14 Offset: 0x873BB14 VA: 0x873BB14
	|-DataChangedHanlder<short>.BeginInvoke
	|
	|-RVA: 0x873BD18 Offset: 0x873BD18 VA: 0x873BD18
	|-DataChangedHanlder<int>.BeginInvoke
	|
	|-RVA: 0x873BF18 Offset: 0x873BF18 VA: 0x873BF18
	|-DataChangedHanlder<long>.BeginInvoke
	|
	|-RVA: 0x873C118 Offset: 0x873C118 VA: 0x873C118
	|-DataChangedHanlder<sbyte>.BeginInvoke
	|
	|-RVA: 0x873C314 Offset: 0x873C314 VA: 0x873C314
	|-DataChangedHanlder<float>.BeginInvoke
	|
	|-RVA: 0x873C514 Offset: 0x873C514 VA: 0x873C514
	|-DataChangedHanlder<ushort>.BeginInvoke
	|
	|-RVA: 0x873C718 Offset: 0x873C718 VA: 0x873C718
	|-DataChangedHanlder<uint>.BeginInvoke
	|
	|-RVA: 0x873C918 Offset: 0x873C918 VA: 0x873C918
	|-DataChangedHanlder<ulong>.BeginInvoke
	|
	|-RVA: 0x873D050 Offset: 0x873D050 VA: 0x873D050
	|-DataChangedHanlder<__Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x873B7DC Offset: 0x873B7DC VA: 0x873B7DC
	|-DataChangedHanlder<bool>.EndInvoke
	|
	|-RVA: 0x873B9E0 Offset: 0x873B9E0 VA: 0x873B9E0
	|-DataChangedHanlder<byte>.EndInvoke
	|
	|-RVA: 0x873BBE4 Offset: 0x873BBE4 VA: 0x873BBE4
	|-DataChangedHanlder<short>.EndInvoke
	|
	|-RVA: 0x873BDE4 Offset: 0x873BDE4 VA: 0x873BDE4
	|-DataChangedHanlder<int>.EndInvoke
	|
	|-RVA: 0x873BFE4 Offset: 0x873BFE4 VA: 0x873BFE4
	|-DataChangedHanlder<long>.EndInvoke
	|
	|-RVA: 0x873C1E8 Offset: 0x873C1E8 VA: 0x873C1E8
	|-DataChangedHanlder<sbyte>.EndInvoke
	|
	|-RVA: 0x873C3E0 Offset: 0x873C3E0 VA: 0x873C3E0
	|-DataChangedHanlder<float>.EndInvoke
	|
	|-RVA: 0x873C5E4 Offset: 0x873C5E4 VA: 0x873C5E4
	|-DataChangedHanlder<ushort>.EndInvoke
	|
	|-RVA: 0x873C7E4 Offset: 0x873C7E4 VA: 0x873C7E4
	|-DataChangedHanlder<uint>.EndInvoke
	|
	|-RVA: 0x873C9E4 Offset: 0x873C9E4 VA: 0x873C9E4
	|-DataChangedHanlder<ulong>.EndInvoke
	|
	|-RVA: 0x873D148 Offset: 0x873D148 VA: 0x873D148
	|-DataChangedHanlder<__Il2CppFullySharedGenericType>.EndInvoke
	*/
}
