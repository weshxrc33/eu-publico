// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[DefaultMember("Item")]
public class BetterList<T> // TypeDefIndex: 41607
{

	// Fields
	public T[] buffer; // 0x0
	public int size; // 0x0
	private bool expandDouble; // 0x0
	private bool mbUsePool; // 0x0

	// Properties
	public bool ExpandDouble { get; set; }
	[DebuggerHidden]
	public T Item { get; set; }
	public int Count { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(bool inbUsePool = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC3C0 Offset: 0x81AC3C0 VA: 0x81AC3C0
	|-BetterList<Color>..ctor
	|
	|-RVA: 0x81ADBE0 Offset: 0x81ADBE0 VA: 0x81ADBE0
	|-BetterList<int>..ctor
	|
	|-RVA: 0x81AF1B8 Offset: 0x81AF1B8 VA: 0x81AF1B8
	|-BetterList<object>..ctor
	|
	|-RVA: 0x81B07B4 Offset: 0x81B07B4 VA: 0x81B07B4
	|-BetterList<float>..ctor
	|
	|-RVA: 0x81B1E78 Offset: 0x81B1E78 VA: 0x81B1E78
	|-BetterList<Vector2>..ctor
	|
	|-RVA: 0x81B36C8 Offset: 0x81B36C8 VA: 0x81B36C8
	|-BetterList<Vector3>..ctor
	|
	|-RVA: 0x81B5090 Offset: 0x81B5090 VA: 0x81B5090
	|-BetterList<Vector4>..ctor
	|
	|-RVA: 0x81B6A20 Offset: 0x81B6A20 VA: 0x81B6A20
	|-BetterList<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x81B9710 Offset: 0x81B9710 VA: 0x81B9710
	|-BetterList<TypewriterEffect.FadeEntry>..ctor
	|
	|-RVA: 0x8346180 Offset: 0x8346180 VA: 0x8346180
	|-BetterList<UICamera.DepthEntry>..ctor
	|
	|-RVA: 0x8347B4C Offset: 0x8347B4C VA: 0x8347B4C
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool get_ExpandDouble() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC3EC Offset: 0x81AC3EC VA: 0x81AC3EC
	|-BetterList<Color>.get_ExpandDouble
	|
	|-RVA: 0x81ADC0C Offset: 0x81ADC0C VA: 0x81ADC0C
	|-BetterList<int>.get_ExpandDouble
	|
	|-RVA: 0x81AF1E4 Offset: 0x81AF1E4 VA: 0x81AF1E4
	|-BetterList<object>.get_ExpandDouble
	|
	|-RVA: 0x81B07E0 Offset: 0x81B07E0 VA: 0x81B07E0
	|-BetterList<float>.get_ExpandDouble
	|
	|-RVA: 0x81B1EA4 Offset: 0x81B1EA4 VA: 0x81B1EA4
	|-BetterList<Vector2>.get_ExpandDouble
	|
	|-RVA: 0x81B36F4 Offset: 0x81B36F4 VA: 0x81B36F4
	|-BetterList<Vector3>.get_ExpandDouble
	|
	|-RVA: 0x81B50BC Offset: 0x81B50BC VA: 0x81B50BC
	|-BetterList<Vector4>.get_ExpandDouble
	|
	|-RVA: 0x81B6A4C Offset: 0x81B6A4C VA: 0x81B6A4C
	|-BetterList<__Il2CppFullySharedGenericType>.get_ExpandDouble
	|
	|-RVA: 0x81B973C Offset: 0x81B973C VA: 0x81B973C
	|-BetterList<TypewriterEffect.FadeEntry>.get_ExpandDouble
	|
	|-RVA: 0x83461AC Offset: 0x83461AC VA: 0x83461AC
	|-BetterList<UICamera.DepthEntry>.get_ExpandDouble
	|
	|-RVA: 0x8347B78 Offset: 0x8347B78 VA: 0x8347B78
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.get_ExpandDouble
	*/

	// RVA: -1 Offset: -1
	public void set_ExpandDouble(bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC3F4 Offset: 0x81AC3F4 VA: 0x81AC3F4
	|-BetterList<Color>.set_ExpandDouble
	|
	|-RVA: 0x81ADC14 Offset: 0x81ADC14 VA: 0x81ADC14
	|-BetterList<int>.set_ExpandDouble
	|
	|-RVA: 0x81AF1EC Offset: 0x81AF1EC VA: 0x81AF1EC
	|-BetterList<object>.set_ExpandDouble
	|
	|-RVA: 0x81B07E8 Offset: 0x81B07E8 VA: 0x81B07E8
	|-BetterList<float>.set_ExpandDouble
	|
	|-RVA: 0x81B1EAC Offset: 0x81B1EAC VA: 0x81B1EAC
	|-BetterList<Vector2>.set_ExpandDouble
	|
	|-RVA: 0x81B36FC Offset: 0x81B36FC VA: 0x81B36FC
	|-BetterList<Vector3>.set_ExpandDouble
	|
	|-RVA: 0x81B50C4 Offset: 0x81B50C4 VA: 0x81B50C4
	|-BetterList<Vector4>.set_ExpandDouble
	|
	|-RVA: 0x81B6A54 Offset: 0x81B6A54 VA: 0x81B6A54
	|-BetterList<__Il2CppFullySharedGenericType>.set_ExpandDouble
	|
	|-RVA: 0x81B9744 Offset: 0x81B9744 VA: 0x81B9744
	|-BetterList<TypewriterEffect.FadeEntry>.set_ExpandDouble
	|
	|-RVA: 0x83461B4 Offset: 0x83461B4 VA: 0x83461B4
	|-BetterList<UICamera.DepthEntry>.set_ExpandDouble
	|
	|-RVA: 0x8347B80 Offset: 0x8347B80 VA: 0x8347B80
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.set_ExpandDouble
	*/

	[IteratorStateMachine]
	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC3FC Offset: 0x81AC3FC VA: 0x81AC3FC
	|-BetterList<Color>.GetEnumerator
	|
	|-RVA: 0x81ADC1C Offset: 0x81ADC1C VA: 0x81ADC1C
	|-BetterList<int>.GetEnumerator
	|
	|-RVA: 0x81AF1F4 Offset: 0x81AF1F4 VA: 0x81AF1F4
	|-BetterList<object>.GetEnumerator
	|
	|-RVA: 0x81B07F0 Offset: 0x81B07F0 VA: 0x81B07F0
	|-BetterList<float>.GetEnumerator
	|
	|-RVA: 0x81B1EB4 Offset: 0x81B1EB4 VA: 0x81B1EB4
	|-BetterList<Vector2>.GetEnumerator
	|
	|-RVA: 0x81B3704 Offset: 0x81B3704 VA: 0x81B3704
	|-BetterList<Vector3>.GetEnumerator
	|
	|-RVA: 0x81B50CC Offset: 0x81B50CC VA: 0x81B50CC
	|-BetterList<Vector4>.GetEnumerator
	|
	|-RVA: 0x81B6A5C Offset: 0x81B6A5C VA: 0x81B6A5C
	|-BetterList<__Il2CppFullySharedGenericType>.GetEnumerator
	|
	|-RVA: 0x81B974C Offset: 0x81B974C VA: 0x81B974C
	|-BetterList<TypewriterEffect.FadeEntry>.GetEnumerator
	|
	|-RVA: 0x83461BC Offset: 0x83461BC VA: 0x83461BC
	|-BetterList<UICamera.DepthEntry>.GetEnumerator
	|
	|-RVA: 0x8347B88 Offset: 0x8347B88 VA: 0x8347B88
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int i) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC4D4 Offset: 0x81AC4D4 VA: 0x81AC4D4
	|-BetterList<Color>.get_Item
	|
	|-RVA: 0x81ADCF4 Offset: 0x81ADCF4 VA: 0x81ADCF4
	|-BetterList<int>.get_Item
	|
	|-RVA: 0x81AF2CC Offset: 0x81AF2CC VA: 0x81AF2CC
	|-BetterList<object>.get_Item
	|
	|-RVA: 0x81B08C8 Offset: 0x81B08C8 VA: 0x81B08C8
	|-BetterList<float>.get_Item
	|
	|-RVA: 0x81B1F8C Offset: 0x81B1F8C VA: 0x81B1F8C
	|-BetterList<Vector2>.get_Item
	|
	|-RVA: 0x81B37DC Offset: 0x81B37DC VA: 0x81B37DC
	|-BetterList<Vector3>.get_Item
	|
	|-RVA: 0x81B51A4 Offset: 0x81B51A4 VA: 0x81B51A4
	|-BetterList<Vector4>.get_Item
	|
	|-RVA: 0x81B6B90 Offset: 0x81B6B90 VA: 0x81B6B90
	|-BetterList<__Il2CppFullySharedGenericType>.get_Item
	|
	|-RVA: 0x81B9824 Offset: 0x81B9824 VA: 0x81B9824
	|-BetterList<TypewriterEffect.FadeEntry>.get_Item
	|
	|-RVA: 0x8346294 Offset: 0x8346294 VA: 0x8346294
	|-BetterList<UICamera.DepthEntry>.get_Item
	|
	|-RVA: 0x8347C60 Offset: 0x8347C60 VA: 0x8347C60
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(int i, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC50C Offset: 0x81AC50C VA: 0x81AC50C
	|-BetterList<Color>.set_Item
	|
	|-RVA: 0x81ADD28 Offset: 0x81ADD28 VA: 0x81ADD28
	|-BetterList<int>.set_Item
	|
	|-RVA: 0x81AF300 Offset: 0x81AF300 VA: 0x81AF300
	|-BetterList<object>.set_Item
	|
	|-RVA: 0x81B08FC Offset: 0x81B08FC VA: 0x81B08FC
	|-BetterList<float>.set_Item
	|
	|-RVA: 0x81B1FC0 Offset: 0x81B1FC0 VA: 0x81B1FC0
	|-BetterList<Vector2>.set_Item
	|
	|-RVA: 0x81B3818 Offset: 0x81B3818 VA: 0x81B3818
	|-BetterList<Vector3>.set_Item
	|
	|-RVA: 0x81B51DC Offset: 0x81B51DC VA: 0x81B51DC
	|-BetterList<Vector4>.set_Item
	|
	|-RVA: 0x81B6C14 Offset: 0x81B6C14 VA: 0x81B6C14
	|-BetterList<__Il2CppFullySharedGenericType>.set_Item
	|
	|-RVA: 0x81B9868 Offset: 0x81B9868 VA: 0x81B9868
	|-BetterList<TypewriterEffect.FadeEntry>.set_Item
	|
	|-RVA: 0x83462E0 Offset: 0x83462E0 VA: 0x83462E0
	|-BetterList<UICamera.DepthEntry>.set_Item
	|
	|-RVA: 0x8347CAC Offset: 0x8347CAC VA: 0x8347CAC
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.set_Item
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC544 Offset: 0x81AC544 VA: 0x81AC544
	|-BetterList<Color>.get_Count
	|
	|-RVA: 0x81ADD5C Offset: 0x81ADD5C VA: 0x81ADD5C
	|-BetterList<int>.get_Count
	|
	|-RVA: 0x81AF338 Offset: 0x81AF338 VA: 0x81AF338
	|-BetterList<object>.get_Count
	|
	|-RVA: 0x81B0930 Offset: 0x81B0930 VA: 0x81B0930
	|-BetterList<float>.get_Count
	|
	|-RVA: 0x81B1FF4 Offset: 0x81B1FF4 VA: 0x81B1FF4
	|-BetterList<Vector2>.get_Count
	|
	|-RVA: 0x81B3854 Offset: 0x81B3854 VA: 0x81B3854
	|-BetterList<Vector3>.get_Count
	|
	|-RVA: 0x81B5214 Offset: 0x81B5214 VA: 0x81B5214
	|-BetterList<Vector4>.get_Count
	|
	|-RVA: 0x81B6DC8 Offset: 0x81B6DC8 VA: 0x81B6DC8
	|-BetterList<__Il2CppFullySharedGenericType>.get_Count
	|
	|-RVA: 0x81B98B4 Offset: 0x81B98B4 VA: 0x81B98B4
	|-BetterList<TypewriterEffect.FadeEntry>.get_Count
	|
	|-RVA: 0x8346334 Offset: 0x8346334 VA: 0x8346334
	|-BetterList<UICamera.DepthEntry>.get_Count
	|
	|-RVA: 0x8347D00 Offset: 0x8347D00 VA: 0x8347D00
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.get_Count
	*/

	// RVA: -1 Offset: -1
	public void InitSize(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC54C Offset: 0x81AC54C VA: 0x81AC54C
	|-BetterList<Color>.InitSize
	|
	|-RVA: 0x81ADD64 Offset: 0x81ADD64 VA: 0x81ADD64
	|-BetterList<int>.InitSize
	|
	|-RVA: 0x81AF340 Offset: 0x81AF340 VA: 0x81AF340
	|-BetterList<object>.InitSize
	|
	|-RVA: 0x81B0938 Offset: 0x81B0938 VA: 0x81B0938
	|-BetterList<float>.InitSize
	|
	|-RVA: 0x81B1FFC Offset: 0x81B1FFC VA: 0x81B1FFC
	|-BetterList<Vector2>.InitSize
	|
	|-RVA: 0x81B385C Offset: 0x81B385C VA: 0x81B385C
	|-BetterList<Vector3>.InitSize
	|
	|-RVA: 0x81B521C Offset: 0x81B521C VA: 0x81B521C
	|-BetterList<Vector4>.InitSize
	|
	|-RVA: 0x81B6DD0 Offset: 0x81B6DD0 VA: 0x81B6DD0
	|-BetterList<__Il2CppFullySharedGenericType>.InitSize
	|
	|-RVA: 0x81B98BC Offset: 0x81B98BC VA: 0x81B98BC
	|-BetterList<TypewriterEffect.FadeEntry>.InitSize
	|
	|-RVA: 0x834633C Offset: 0x834633C VA: 0x834633C
	|-BetterList<UICamera.DepthEntry>.InitSize
	|
	|-RVA: 0x8347D08 Offset: 0x8347D08 VA: 0x8347D08
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.InitSize
	*/

	// RVA: -1 Offset: -1
	public void InitSizeIfNull(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC64C Offset: 0x81AC64C VA: 0x81AC64C
	|-BetterList<Color>.InitSizeIfNull
	|
	|-RVA: 0x81ADE64 Offset: 0x81ADE64 VA: 0x81ADE64
	|-BetterList<int>.InitSizeIfNull
	|
	|-RVA: 0x81AF440 Offset: 0x81AF440 VA: 0x81AF440
	|-BetterList<object>.InitSizeIfNull
	|
	|-RVA: 0x81B0A38 Offset: 0x81B0A38 VA: 0x81B0A38
	|-BetterList<float>.InitSizeIfNull
	|
	|-RVA: 0x81B20FC Offset: 0x81B20FC VA: 0x81B20FC
	|-BetterList<Vector2>.InitSizeIfNull
	|
	|-RVA: 0x81B395C Offset: 0x81B395C VA: 0x81B395C
	|-BetterList<Vector3>.InitSizeIfNull
	|
	|-RVA: 0x81B531C Offset: 0x81B531C VA: 0x81B531C
	|-BetterList<Vector4>.InitSizeIfNull
	|
	|-RVA: 0x81B6F24 Offset: 0x81B6F24 VA: 0x81B6F24
	|-BetterList<__Il2CppFullySharedGenericType>.InitSizeIfNull
	|
	|-RVA: 0x81B99BC Offset: 0x81B99BC VA: 0x81B99BC
	|-BetterList<TypewriterEffect.FadeEntry>.InitSizeIfNull
	|
	|-RVA: 0x834643C Offset: 0x834643C VA: 0x834643C
	|-BetterList<UICamera.DepthEntry>.InitSizeIfNull
	|
	|-RVA: 0x8347E08 Offset: 0x8347E08 VA: 0x8347E08
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.InitSizeIfNull
	*/

	// RVA: -1 Offset: -1
	private void AllocateMore() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC738 Offset: 0x81AC738 VA: 0x81AC738
	|-BetterList<Color>.AllocateMore
	|
	|-RVA: 0x81ADF50 Offset: 0x81ADF50 VA: 0x81ADF50
	|-BetterList<int>.AllocateMore
	|
	|-RVA: 0x81AF52C Offset: 0x81AF52C VA: 0x81AF52C
	|-BetterList<object>.AllocateMore
	|
	|-RVA: 0x81B0B24 Offset: 0x81B0B24 VA: 0x81B0B24
	|-BetterList<float>.AllocateMore
	|
	|-RVA: 0x81B21E8 Offset: 0x81B21E8 VA: 0x81B21E8
	|-BetterList<Vector2>.AllocateMore
	|
	|-RVA: 0x81B3A48 Offset: 0x81B3A48 VA: 0x81B3A48
	|-BetterList<Vector3>.AllocateMore
	|
	|-RVA: 0x81B5408 Offset: 0x81B5408 VA: 0x81B5408
	|-BetterList<Vector4>.AllocateMore
	|
	|-RVA: 0x81B7038 Offset: 0x81B7038 VA: 0x81B7038
	|-BetterList<__Il2CppFullySharedGenericType>.AllocateMore
	|
	|-RVA: 0x81B9AA8 Offset: 0x81B9AA8 VA: 0x81B9AA8
	|-BetterList<TypewriterEffect.FadeEntry>.AllocateMore
	|
	|-RVA: 0x8346528 Offset: 0x8346528 VA: 0x8346528
	|-BetterList<UICamera.DepthEntry>.AllocateMore
	|
	|-RVA: 0x8347EF4 Offset: 0x8347EF4 VA: 0x8347EF4
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.AllocateMore
	*/

	// RVA: -1 Offset: -1
	public void ReserveMore(int inCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AC90C Offset: 0x81AC90C VA: 0x81AC90C
	|-BetterList<Color>.ReserveMore
	|
	|-RVA: 0x81AE124 Offset: 0x81AE124 VA: 0x81AE124
	|-BetterList<int>.ReserveMore
	|
	|-RVA: 0x81AF700 Offset: 0x81AF700 VA: 0x81AF700
	|-BetterList<object>.ReserveMore
	|
	|-RVA: 0x81B0CF8 Offset: 0x81B0CF8 VA: 0x81B0CF8
	|-BetterList<float>.ReserveMore
	|
	|-RVA: 0x81B23BC Offset: 0x81B23BC VA: 0x81B23BC
	|-BetterList<Vector2>.ReserveMore
	|
	|-RVA: 0x81B3C1C Offset: 0x81B3C1C VA: 0x81B3C1C
	|-BetterList<Vector3>.ReserveMore
	|
	|-RVA: 0x81B55DC Offset: 0x81B55DC VA: 0x81B55DC
	|-BetterList<Vector4>.ReserveMore
	|
	|-RVA: 0x81B7244 Offset: 0x81B7244 VA: 0x81B7244
	|-BetterList<__Il2CppFullySharedGenericType>.ReserveMore
	|
	|-RVA: 0x81B9C7C Offset: 0x81B9C7C VA: 0x81B9C7C
	|-BetterList<TypewriterEffect.FadeEntry>.ReserveMore
	|
	|-RVA: 0x83466FC Offset: 0x83466FC VA: 0x83466FC
	|-BetterList<UICamera.DepthEntry>.ReserveMore
	|
	|-RVA: 0x83480C8 Offset: 0x83480C8 VA: 0x83480C8
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.ReserveMore
	*/

	// RVA: -1 Offset: -1
	private void Trim() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ACAFC Offset: 0x81ACAFC VA: 0x81ACAFC
	|-BetterList<Color>.Trim
	|
	|-RVA: 0x81AE314 Offset: 0x81AE314 VA: 0x81AE314
	|-BetterList<int>.Trim
	|
	|-RVA: 0x81AF8F0 Offset: 0x81AF8F0 VA: 0x81AF8F0
	|-BetterList<object>.Trim
	|
	|-RVA: 0x81B0EE8 Offset: 0x81B0EE8 VA: 0x81B0EE8
	|-BetterList<float>.Trim
	|
	|-RVA: 0x81B25AC Offset: 0x81B25AC VA: 0x81B25AC
	|-BetterList<Vector2>.Trim
	|
	|-RVA: 0x81B3E0C Offset: 0x81B3E0C VA: 0x81B3E0C
	|-BetterList<Vector3>.Trim
	|
	|-RVA: 0x81B57CC Offset: 0x81B57CC VA: 0x81B57CC
	|-BetterList<Vector4>.Trim
	|
	|-RVA: 0x81B746C Offset: 0x81B746C VA: 0x81B746C
	|-BetterList<__Il2CppFullySharedGenericType>.Trim
	|
	|-RVA: 0x81B9E6C Offset: 0x81B9E6C VA: 0x81B9E6C
	|-BetterList<TypewriterEffect.FadeEntry>.Trim
	|
	|-RVA: 0x83468EC Offset: 0x83468EC VA: 0x83468EC
	|-BetterList<UICamera.DepthEntry>.Trim
	|
	|-RVA: 0x83482B8 Offset: 0x83482B8 VA: 0x83482B8
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Trim
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ACCE4 Offset: 0x81ACCE4 VA: 0x81ACCE4
	|-BetterList<Color>.Clear
	|
	|-RVA: 0x81AE4FC Offset: 0x81AE4FC VA: 0x81AE4FC
	|-BetterList<int>.Clear
	|
	|-RVA: 0x81AFAD8 Offset: 0x81AFAD8 VA: 0x81AFAD8
	|-BetterList<object>.Clear
	|
	|-RVA: 0x81B10D0 Offset: 0x81B10D0 VA: 0x81B10D0
	|-BetterList<float>.Clear
	|
	|-RVA: 0x81B2794 Offset: 0x81B2794 VA: 0x81B2794
	|-BetterList<Vector2>.Clear
	|
	|-RVA: 0x81B3FF4 Offset: 0x81B3FF4 VA: 0x81B3FF4
	|-BetterList<Vector3>.Clear
	|
	|-RVA: 0x81B59B4 Offset: 0x81B59B4 VA: 0x81B59B4
	|-BetterList<Vector4>.Clear
	|
	|-RVA: 0x81B76E8 Offset: 0x81B76E8 VA: 0x81B76E8
	|-BetterList<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x81BA054 Offset: 0x81BA054 VA: 0x81BA054
	|-BetterList<TypewriterEffect.FadeEntry>.Clear
	|
	|-RVA: 0x8346AD4 Offset: 0x8346AD4 VA: 0x8346AD4
	|-BetterList<UICamera.DepthEntry>.Clear
	|
	|-RVA: 0x83484A0 Offset: 0x83484A0 VA: 0x83484A0
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Clear
	*/

	// RVA: -1 Offset: -1
	public void ClearBufferAndRefs() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ACCEC Offset: 0x81ACCEC VA: 0x81ACCEC
	|-BetterList<Color>.ClearBufferAndRefs
	|
	|-RVA: 0x81AE504 Offset: 0x81AE504 VA: 0x81AE504
	|-BetterList<int>.ClearBufferAndRefs
	|
	|-RVA: 0x81AFAE0 Offset: 0x81AFAE0 VA: 0x81AFAE0
	|-BetterList<object>.ClearBufferAndRefs
	|
	|-RVA: 0x81B10D8 Offset: 0x81B10D8 VA: 0x81B10D8
	|-BetterList<float>.ClearBufferAndRefs
	|
	|-RVA: 0x81B279C Offset: 0x81B279C VA: 0x81B279C
	|-BetterList<Vector2>.ClearBufferAndRefs
	|
	|-RVA: 0x81B3FFC Offset: 0x81B3FFC VA: 0x81B3FFC
	|-BetterList<Vector3>.ClearBufferAndRefs
	|
	|-RVA: 0x81B59BC Offset: 0x81B59BC VA: 0x81B59BC
	|-BetterList<Vector4>.ClearBufferAndRefs
	|
	|-RVA: 0x81B76F0 Offset: 0x81B76F0 VA: 0x81B76F0
	|-BetterList<__Il2CppFullySharedGenericType>.ClearBufferAndRefs
	|
	|-RVA: 0x81BA05C Offset: 0x81BA05C VA: 0x81BA05C
	|-BetterList<TypewriterEffect.FadeEntry>.ClearBufferAndRefs
	|
	|-RVA: 0x8346ADC Offset: 0x8346ADC VA: 0x8346ADC
	|-BetterList<UICamera.DepthEntry>.ClearBufferAndRefs
	|
	|-RVA: 0x83484A8 Offset: 0x83484A8 VA: 0x83484A8
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.ClearBufferAndRefs
	*/

	// RVA: -1 Offset: -1
	public void Release() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ACD2C Offset: 0x81ACD2C VA: 0x81ACD2C
	|-BetterList<Color>.Release
	|
	|-RVA: 0x81AE544 Offset: 0x81AE544 VA: 0x81AE544
	|-BetterList<int>.Release
	|
	|-RVA: 0x81AFB20 Offset: 0x81AFB20 VA: 0x81AFB20
	|-BetterList<object>.Release
	|
	|-RVA: 0x81B1118 Offset: 0x81B1118 VA: 0x81B1118
	|-BetterList<float>.Release
	|
	|-RVA: 0x81B27DC Offset: 0x81B27DC VA: 0x81B27DC
	|-BetterList<Vector2>.Release
	|
	|-RVA: 0x81B403C Offset: 0x81B403C VA: 0x81B403C
	|-BetterList<Vector3>.Release
	|
	|-RVA: 0x81B59FC Offset: 0x81B59FC VA: 0x81B59FC
	|-BetterList<Vector4>.Release
	|
	|-RVA: 0x81B7730 Offset: 0x81B7730 VA: 0x81B7730
	|-BetterList<__Il2CppFullySharedGenericType>.Release
	|
	|-RVA: 0x81BA09C Offset: 0x81BA09C VA: 0x81BA09C
	|-BetterList<TypewriterEffect.FadeEntry>.Release
	|
	|-RVA: 0x8346B1C Offset: 0x8346B1C VA: 0x8346B1C
	|-BetterList<UICamera.DepthEntry>.Release
	|
	|-RVA: 0x83484E8 Offset: 0x83484E8 VA: 0x83484E8
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Release
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ACDF8 Offset: 0x81ACDF8 VA: 0x81ACDF8
	|-BetterList<Color>.Add
	|
	|-RVA: 0x81AE610 Offset: 0x81AE610 VA: 0x81AE610
	|-BetterList<int>.Add
	|
	|-RVA: 0x81AFBEC Offset: 0x81AFBEC VA: 0x81AFBEC
	|-BetterList<object>.Add
	|
	|-RVA: 0x81B11E4 Offset: 0x81B11E4 VA: 0x81B11E4
	|-BetterList<float>.Add
	|
	|-RVA: 0x81B28A8 Offset: 0x81B28A8 VA: 0x81B28A8
	|-BetterList<Vector2>.Add
	|
	|-RVA: 0x81B4108 Offset: 0x81B4108 VA: 0x81B4108
	|-BetterList<Vector3>.Add
	|
	|-RVA: 0x81B5AC8 Offset: 0x81B5AC8 VA: 0x81B5AC8
	|-BetterList<Vector4>.Add
	|
	|-RVA: 0x81B7820 Offset: 0x81B7820 VA: 0x81B7820
	|-BetterList<__Il2CppFullySharedGenericType>.Add
	|
	|-RVA: 0x81BA168 Offset: 0x81BA168 VA: 0x81BA168
	|-BetterList<TypewriterEffect.FadeEntry>.Add
	|
	|-RVA: 0x8346BE8 Offset: 0x8346BE8 VA: 0x8346BE8
	|-BetterList<UICamera.DepthEntry>.Add
	|
	|-RVA: 0x83485B4 Offset: 0x83485B4 VA: 0x83485B4
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Add
	*/

	// RVA: -1 Offset: -1
	public void EnsureAdditionalSize(int additionalSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ACEB8 Offset: 0x81ACEB8 VA: 0x81ACEB8
	|-BetterList<Color>.EnsureAdditionalSize
	|
	|-RVA: 0x81AE6B0 Offset: 0x81AE6B0 VA: 0x81AE6B0
	|-BetterList<int>.EnsureAdditionalSize
	|
	|-RVA: 0x81AFC9C Offset: 0x81AFC9C VA: 0x81AFC9C
	|-BetterList<object>.EnsureAdditionalSize
	|
	|-RVA: 0x81B128C Offset: 0x81B128C VA: 0x81B128C
	|-BetterList<float>.EnsureAdditionalSize
	|
	|-RVA: 0x81B2954 Offset: 0x81B2954 VA: 0x81B2954
	|-BetterList<Vector2>.EnsureAdditionalSize
	|
	|-RVA: 0x81B41C8 Offset: 0x81B41C8 VA: 0x81B41C8
	|-BetterList<Vector3>.EnsureAdditionalSize
	|
	|-RVA: 0x81B5B88 Offset: 0x81B5B88 VA: 0x81B5B88
	|-BetterList<Vector4>.EnsureAdditionalSize
	|
	|-RVA: 0x81B7A24 Offset: 0x81B7A24 VA: 0x81B7A24
	|-BetterList<__Il2CppFullySharedGenericType>.EnsureAdditionalSize
	|
	|-RVA: 0x81BA248 Offset: 0x81BA248 VA: 0x81BA248
	|-BetterList<TypewriterEffect.FadeEntry>.EnsureAdditionalSize
	|
	|-RVA: 0x8346CDC Offset: 0x8346CDC VA: 0x8346CDC
	|-BetterList<UICamera.DepthEntry>.EnsureAdditionalSize
	|
	|-RVA: 0x83486A8 Offset: 0x83486A8 VA: 0x83486A8
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.EnsureAdditionalSize
	*/

	// RVA: -1 Offset: -1
	public void AddNoCheck(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD154 Offset: 0x81AD154 VA: 0x81AD154
	|-BetterList<Color>.AddNoCheck
	|
	|-RVA: 0x81AE94C Offset: 0x81AE94C VA: 0x81AE94C
	|-BetterList<int>.AddNoCheck
	|
	|-RVA: 0x81AFF38 Offset: 0x81AFF38 VA: 0x81AFF38
	|-BetterList<object>.AddNoCheck
	|
	|-RVA: 0x81B1528 Offset: 0x81B1528 VA: 0x81B1528
	|-BetterList<float>.AddNoCheck
	|
	|-RVA: 0x81B2BF0 Offset: 0x81B2BF0 VA: 0x81B2BF0
	|-BetterList<Vector2>.AddNoCheck
	|
	|-RVA: 0x81B4464 Offset: 0x81B4464 VA: 0x81B4464
	|-BetterList<Vector3>.AddNoCheck
	|
	|-RVA: 0x81B5E24 Offset: 0x81B5E24 VA: 0x81B5E24
	|-BetterList<Vector4>.AddNoCheck
	|
	|-RVA: 0x81B7D3C Offset: 0x81B7D3C VA: 0x81B7D3C
	|-BetterList<__Il2CppFullySharedGenericType>.AddNoCheck
	|
	|-RVA: 0x81BA4E4 Offset: 0x81BA4E4 VA: 0x81BA4E4
	|-BetterList<TypewriterEffect.FadeEntry>.AddNoCheck
	|
	|-RVA: 0x8346F78 Offset: 0x8346F78 VA: 0x8346F78
	|-BetterList<UICamera.DepthEntry>.AddNoCheck
	|
	|-RVA: 0x8348944 Offset: 0x8348944 VA: 0x8348944
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.AddNoCheck
	*/

	// RVA: -1 Offset: -1
	public void CopyNoCheck(T[] array, int start, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD198 Offset: 0x81AD198 VA: 0x81AD198
	|-BetterList<Color>.CopyNoCheck
	|
	|-RVA: 0x81AE98C Offset: 0x81AE98C VA: 0x81AE98C
	|-BetterList<int>.CopyNoCheck
	|
	|-RVA: 0x81AFF78 Offset: 0x81AFF78 VA: 0x81AFF78
	|-BetterList<object>.CopyNoCheck
	|
	|-RVA: 0x81B1568 Offset: 0x81B1568 VA: 0x81B1568
	|-BetterList<float>.CopyNoCheck
	|
	|-RVA: 0x81B2C30 Offset: 0x81B2C30 VA: 0x81B2C30
	|-BetterList<Vector2>.CopyNoCheck
	|
	|-RVA: 0x81B44AC Offset: 0x81B44AC VA: 0x81B44AC
	|-BetterList<Vector3>.CopyNoCheck
	|
	|-RVA: 0x81B5E68 Offset: 0x81B5E68 VA: 0x81B5E68
	|-BetterList<Vector4>.CopyNoCheck
	|
	|-RVA: 0x81B7ED4 Offset: 0x81B7ED4 VA: 0x81B7ED4
	|-BetterList<__Il2CppFullySharedGenericType>.CopyNoCheck
	|
	|-RVA: 0x81BA53C Offset: 0x81BA53C VA: 0x81BA53C
	|-BetterList<TypewriterEffect.FadeEntry>.CopyNoCheck
	|
	|-RVA: 0x8346FD4 Offset: 0x8346FD4 VA: 0x8346FD4
	|-BetterList<UICamera.DepthEntry>.CopyNoCheck
	|
	|-RVA: 0x83489A0 Offset: 0x83489A0 VA: 0x83489A0
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.CopyNoCheck
	*/

	// RVA: -1 Offset: -1
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD1E4 Offset: 0x81AD1E4 VA: 0x81AD1E4
	|-BetterList<Color>.Insert
	|
	|-RVA: 0x81AE9D8 Offset: 0x81AE9D8 VA: 0x81AE9D8
	|-BetterList<int>.Insert
	|
	|-RVA: 0x81AFFC4 Offset: 0x81AFFC4 VA: 0x81AFFC4
	|-BetterList<object>.Insert
	|
	|-RVA: 0x81B15B4 Offset: 0x81B15B4 VA: 0x81B15B4
	|-BetterList<float>.Insert
	|
	|-RVA: 0x81B2C7C Offset: 0x81B2C7C VA: 0x81B2C7C
	|-BetterList<Vector2>.Insert
	|
	|-RVA: 0x81B44F8 Offset: 0x81B44F8 VA: 0x81B44F8
	|-BetterList<Vector3>.Insert
	|
	|-RVA: 0x81B5EB4 Offset: 0x81B5EB4 VA: 0x81B5EB4
	|-BetterList<Vector4>.Insert
	|
	|-RVA: 0x81B7F20 Offset: 0x81B7F20 VA: 0x81B7F20
	|-BetterList<__Il2CppFullySharedGenericType>.Insert
	|
	|-RVA: 0x81BA588 Offset: 0x81BA588 VA: 0x81BA588
	|-BetterList<TypewriterEffect.FadeEntry>.Insert
	|
	|-RVA: 0x8347020 Offset: 0x8347020 VA: 0x8347020
	|-BetterList<UICamera.DepthEntry>.Insert
	|
	|-RVA: 0x83489EC Offset: 0x83489EC VA: 0x83489EC
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Insert
	*/

	// RVA: -1 Offset: -1
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD39C Offset: 0x81AD39C VA: 0x81AD39C
	|-BetterList<Color>.Contains
	|
	|-RVA: 0x81AEB60 Offset: 0x81AEB60 VA: 0x81AEB60
	|-BetterList<int>.Contains
	|
	|-RVA: 0x81B0108 Offset: 0x81B0108 VA: 0x81B0108
	|-BetterList<object>.Contains
	|
	|-RVA: 0x81B1748 Offset: 0x81B1748 VA: 0x81B1748
	|-BetterList<float>.Contains
	|
	|-RVA: 0x81B2E18 Offset: 0x81B2E18 VA: 0x81B2E18
	|-BetterList<Vector2>.Contains
	|
	|-RVA: 0x81B46C0 Offset: 0x81B46C0 VA: 0x81B46C0
	|-BetterList<Vector3>.Contains
	|
	|-RVA: 0x81B606C Offset: 0x81B606C VA: 0x81B606C
	|-BetterList<Vector4>.Contains
	|
	|-RVA: 0x81B8300 Offset: 0x81B8300 VA: 0x81B8300
	|-BetterList<__Il2CppFullySharedGenericType>.Contains
	|
	|-RVA: 0x81BA70C Offset: 0x81BA70C VA: 0x81BA70C
	|-BetterList<TypewriterEffect.FadeEntry>.Contains
	|
	|-RVA: 0x83471B8 Offset: 0x83471B8 VA: 0x83471B8
	|-BetterList<UICamera.DepthEntry>.Contains
	|
	|-RVA: 0x8348B84 Offset: 0x8348B84 VA: 0x8348B84
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Contains
	*/

	// RVA: -1 Offset: -1
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD4A8 Offset: 0x81AD4A8 VA: 0x81AD4A8
	|-BetterList<Color>.IndexOf
	|
	|-RVA: 0x81AEC54 Offset: 0x81AEC54 VA: 0x81AEC54
	|-BetterList<int>.IndexOf
	|
	|-RVA: 0x81B01B4 Offset: 0x81B01B4 VA: 0x81B01B4
	|-BetterList<object>.IndexOf
	|
	|-RVA: 0x81B183C Offset: 0x81B183C VA: 0x81B183C
	|-BetterList<float>.IndexOf
	|
	|-RVA: 0x81B2FA4 Offset: 0x81B2FA4 VA: 0x81B2FA4
	|-BetterList<Vector2>.IndexOf
	|
	|-RVA: 0x81B486C Offset: 0x81B486C VA: 0x81B486C
	|-BetterList<Vector3>.IndexOf
	|
	|-RVA: 0x81B6230 Offset: 0x81B6230 VA: 0x81B6230
	|-BetterList<Vector4>.IndexOf
	|
	|-RVA: 0x81B856C Offset: 0x81B856C VA: 0x81B856C
	|-BetterList<__Il2CppFullySharedGenericType>.IndexOf
	|
	|-RVA: 0x81BA868 Offset: 0x81BA868 VA: 0x81BA868
	|-BetterList<TypewriterEffect.FadeEntry>.IndexOf
	|
	|-RVA: 0x834732C Offset: 0x834732C VA: 0x834732C
	|-BetterList<UICamera.DepthEntry>.IndexOf
	|
	|-RVA: 0x8348CF8 Offset: 0x8348CF8 VA: 0x8348CF8
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.IndexOf
	*/

	// RVA: -1 Offset: -1
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD5B4 Offset: 0x81AD5B4 VA: 0x81AD5B4
	|-BetterList<Color>.Remove
	|
	|-RVA: 0x81AED48 Offset: 0x81AED48 VA: 0x81AED48
	|-BetterList<int>.Remove
	|
	|-RVA: 0x81B0254 Offset: 0x81B0254 VA: 0x81B0254
	|-BetterList<object>.Remove
	|
	|-RVA: 0x81B1930 Offset: 0x81B1930 VA: 0x81B1930
	|-BetterList<float>.Remove
	|
	|-RVA: 0x81B3130 Offset: 0x81B3130 VA: 0x81B3130
	|-BetterList<Vector2>.Remove
	|
	|-RVA: 0x81B4A18 Offset: 0x81B4A18 VA: 0x81B4A18
	|-BetterList<Vector3>.Remove
	|
	|-RVA: 0x81B63F4 Offset: 0x81B63F4 VA: 0x81B63F4
	|-BetterList<Vector4>.Remove
	|
	|-RVA: 0x81B87DC Offset: 0x81B87DC VA: 0x81B87DC
	|-BetterList<__Il2CppFullySharedGenericType>.Remove
	|
	|-RVA: 0x81BA9C4 Offset: 0x81BA9C4 VA: 0x81BA9C4
	|-BetterList<TypewriterEffect.FadeEntry>.Remove
	|
	|-RVA: 0x83474A0 Offset: 0x83474A0 VA: 0x83474A0
	|-BetterList<UICamera.DepthEntry>.Remove
	|
	|-RVA: 0x8348E6C Offset: 0x8348E6C VA: 0x8348E6C
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Remove
	*/

	// RVA: -1 Offset: -1
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD850 Offset: 0x81AD850 VA: 0x81AD850
	|-BetterList<Color>.RemoveAt
	|
	|-RVA: 0x81AEEAC Offset: 0x81AEEAC VA: 0x81AEEAC
	|-BetterList<int>.RemoveAt
	|
	|-RVA: 0x81B03EC Offset: 0x81B03EC VA: 0x81B03EC
	|-BetterList<object>.RemoveAt
	|
	|-RVA: 0x81B1B1C Offset: 0x81B1B1C VA: 0x81B1B1C
	|-BetterList<float>.RemoveAt
	|
	|-RVA: 0x81B336C Offset: 0x81B336C VA: 0x81B336C
	|-BetterList<Vector2>.RemoveAt
	|
	|-RVA: 0x81B4CC4 Offset: 0x81B4CC4 VA: 0x81B4CC4
	|-BetterList<Vector3>.RemoveAt
	|
	|-RVA: 0x81B6690 Offset: 0x81B6690 VA: 0x81B6690
	|-BetterList<Vector4>.RemoveAt
	|
	|-RVA: 0x81B8CDC Offset: 0x81B8CDC VA: 0x81B8CDC
	|-BetterList<__Il2CppFullySharedGenericType>.RemoveAt
	|
	|-RVA: 0x81BABC8 Offset: 0x81BABC8 VA: 0x81BABC8
	|-BetterList<TypewriterEffect.FadeEntry>.RemoveAt
	|
	|-RVA: 0x83476D4 Offset: 0x83476D4 VA: 0x83476D4
	|-BetterList<UICamera.DepthEntry>.RemoveAt
	|
	|-RVA: 0x83490A0 Offset: 0x83490A0 VA: 0x83490A0
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD958 Offset: 0x81AD958 VA: 0x81AD958
	|-BetterList<Color>.Pop
	|
	|-RVA: 0x81AEF44 Offset: 0x81AEF44 VA: 0x81AEF44
	|-BetterList<int>.Pop
	|
	|-RVA: 0x81B04DC Offset: 0x81B04DC VA: 0x81B04DC
	|-BetterList<object>.Pop
	|
	|-RVA: 0x81B1C18 Offset: 0x81B1C18 VA: 0x81B1C18
	|-BetterList<float>.Pop
	|
	|-RVA: 0x81B347C Offset: 0x81B347C VA: 0x81B347C
	|-BetterList<Vector2>.Pop
	|
	|-RVA: 0x81B4E00 Offset: 0x81B4E00 VA: 0x81B4E00
	|-BetterList<Vector3>.Pop
	|
	|-RVA: 0x81B6798 Offset: 0x81B6798 VA: 0x81B6798
	|-BetterList<Vector4>.Pop
	|
	|-RVA: 0x81B8FDC Offset: 0x81B8FDC VA: 0x81B8FDC
	|-BetterList<__Il2CppFullySharedGenericType>.Pop
	|
	|-RVA: 0x81BACE4 Offset: 0x81BACE4 VA: 0x81BACE4
	|-BetterList<TypewriterEffect.FadeEntry>.Pop
	|
	|-RVA: 0x8347804 Offset: 0x8347804 VA: 0x8347804
	|-BetterList<UICamera.DepthEntry>.Pop
	|
	|-RVA: 0x83491D0 Offset: 0x83491D0 VA: 0x83491D0
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Pop
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AD9BC Offset: 0x81AD9BC VA: 0x81AD9BC
	|-BetterList<Color>.ToArray
	|
	|-RVA: 0x81AEF8C Offset: 0x81AEF8C VA: 0x81AEF8C
	|-BetterList<int>.ToArray
	|
	|-RVA: 0x81B0548 Offset: 0x81B0548 VA: 0x81B0548
	|-BetterList<object>.ToArray
	|
	|-RVA: 0x81B1C5C Offset: 0x81B1C5C VA: 0x81B1C5C
	|-BetterList<float>.ToArray
	|
	|-RVA: 0x81B34CC Offset: 0x81B34CC VA: 0x81B34CC
	|-BetterList<Vector2>.ToArray
	|
	|-RVA: 0x81B4E64 Offset: 0x81B4E64 VA: 0x81B4E64
	|-BetterList<Vector3>.ToArray
	|
	|-RVA: 0x81B67FC Offset: 0x81B67FC VA: 0x81B67FC
	|-BetterList<Vector4>.ToArray
	|
	|-RVA: 0x81B91B4 Offset: 0x81B91B4 VA: 0x81B91B4
	|-BetterList<__Il2CppFullySharedGenericType>.ToArray
	|
	|-RVA: 0x81BAD4C Offset: 0x81BAD4C VA: 0x81BAD4C
	|-BetterList<TypewriterEffect.FadeEntry>.ToArray
	|
	|-RVA: 0x8347880 Offset: 0x8347880 VA: 0x8347880
	|-BetterList<UICamera.DepthEntry>.ToArray
	|
	|-RVA: 0x834924C Offset: 0x834924C VA: 0x834924C
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.ToArray
	*/

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: -1 Offset: -1
	public void Sort(BetterList.CompareFunc<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81ADA00 Offset: 0x81ADA00 VA: 0x81ADA00
	|-BetterList<Color>.Sort
	|
	|-RVA: 0x81AEFD0 Offset: 0x81AEFD0 VA: 0x81AEFD0
	|-BetterList<int>.Sort
	|
	|-RVA: 0x81B058C Offset: 0x81B058C VA: 0x81B058C
	|-BetterList<object>.Sort
	|
	|-RVA: 0x81B1CA0 Offset: 0x81B1CA0 VA: 0x81B1CA0
	|-BetterList<float>.Sort
	|
	|-RVA: 0x81B3510 Offset: 0x81B3510 VA: 0x81B3510
	|-BetterList<Vector2>.Sort
	|
	|-RVA: 0x81B4EA8 Offset: 0x81B4EA8 VA: 0x81B4EA8
	|-BetterList<Vector3>.Sort
	|
	|-RVA: 0x81B6840 Offset: 0x81B6840 VA: 0x81B6840
	|-BetterList<Vector4>.Sort
	|
	|-RVA: 0x81B9228 Offset: 0x81B9228 VA: 0x81B9228
	|-BetterList<__Il2CppFullySharedGenericType>.Sort
	|
	|-RVA: 0x81BAD90 Offset: 0x81BAD90 VA: 0x81BAD90
	|-BetterList<TypewriterEffect.FadeEntry>.Sort
	|
	|-RVA: 0x83478C4 Offset: 0x83478C4 VA: 0x83478C4
	|-BetterList<UICamera.DepthEntry>.Sort
	|
	|-RVA: 0x8349290 Offset: 0x8349290 VA: 0x8349290
	|-BetterList<UIUnBlockOtherHudScript.DepthEntry>.Sort
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class CompareFunc<T> : MulticastDelegate // TypeDefIndex: 41605
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8377CE4 Offset: 0x8377CE4 VA: 0x8377CE4
	|-BetterList.CompareFunc<Color>..ctor
	|
	|-RVA: 0x8377F24 Offset: 0x8377F24 VA: 0x8377F24
	|-BetterList.CompareFunc<int>..ctor
	|
	|-RVA: 0x8378394 Offset: 0x8378394 VA: 0x8378394
	|-BetterList.CompareFunc<object>..ctor
	|
	|-RVA: 0x83785C0 Offset: 0x83785C0 VA: 0x83785C0
	|-BetterList.CompareFunc<float>..ctor
	|
	|-RVA: 0x8378808 Offset: 0x8378808 VA: 0x8378808
	|-BetterList.CompareFunc<Vector2>..ctor
	|
	|-RVA: 0x8378A70 Offset: 0x8378A70 VA: 0x8378A70
	|-BetterList.CompareFunc<Vector3>..ctor
	|
	|-RVA: 0x8378CE4 Offset: 0x8378CE4 VA: 0x8378CE4
	|-BetterList.CompareFunc<Vector4>..ctor
	|
	|-RVA: 0x8379410 Offset: 0x8379410 VA: 0x8379410
	|-BetterList.CompareFunc<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x851397C Offset: 0x851397C VA: 0x851397C
	|-BetterList.CompareFunc<TypewriterEffect.FadeEntry>..ctor
	|
	|-RVA: 0x8513C80 Offset: 0x8513C80 VA: 0x8513C80
	|-BetterList.CompareFunc<UICamera.DepthEntry>..ctor
	|
	|-RVA: 0x8513F94 Offset: 0x8513F94 VA: 0x8513F94
	|-BetterList.CompareFunc<UIUnBlockOtherHudScript.DepthEntry>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual int Invoke(T left, T right);
	/* GenericInstMethod :
	|
	|-RVA: 0x8377D88 Offset: 0x8377D88 VA: 0x8377D88
	|-BetterList.CompareFunc<Color>.Invoke
	|
	|-RVA: 0x8377FC8 Offset: 0x8377FC8 VA: 0x8377FC8
	|-BetterList.CompareFunc<int>.Invoke
	|
	|-RVA: 0x83784A8 Offset: 0x83784A8 VA: 0x83784A8
	|-BetterList.CompareFunc<object>.Invoke
	|
	|-RVA: 0x8378664 Offset: 0x8378664 VA: 0x8378664
	|-BetterList.CompareFunc<float>.Invoke
	|
	|-RVA: 0x83788AC Offset: 0x83788AC VA: 0x83788AC
	|-BetterList.CompareFunc<Vector2>.Invoke
	|
	|-RVA: 0x8378B14 Offset: 0x8378B14 VA: 0x8378B14
	|-BetterList.CompareFunc<Vector3>.Invoke
	|
	|-RVA: 0x8378D88 Offset: 0x8378D88 VA: 0x8378D88
	|-BetterList.CompareFunc<Vector4>.Invoke
	|
	|-RVA: 0x8379528 Offset: 0x8379528 VA: 0x8379528
	|-BetterList.CompareFunc<__Il2CppFullySharedGenericType>.Invoke
	|
	|-RVA: 0x8513A20 Offset: 0x8513A20 VA: 0x8513A20
	|-BetterList.CompareFunc<TypewriterEffect.FadeEntry>.Invoke
	|
	|-RVA: 0x8513D24 Offset: 0x8513D24 VA: 0x8513D24
	|-BetterList.CompareFunc<UICamera.DepthEntry>.Invoke
	|
	|-RVA: 0x8514038 Offset: 0x8514038 VA: 0x8514038
	|-BetterList.CompareFunc<UIUnBlockOtherHudScript.DepthEntry>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T left, T right, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x8377D9C Offset: 0x8377D9C VA: 0x8377D9C
	|-BetterList.CompareFunc<Color>.BeginInvoke
	|
	|-RVA: 0x8377FDC Offset: 0x8377FDC VA: 0x8377FDC
	|-BetterList.CompareFunc<int>.BeginInvoke
	|
	|-RVA: 0x83784BC Offset: 0x83784BC VA: 0x83784BC
	|-BetterList.CompareFunc<object>.BeginInvoke
	|
	|-RVA: 0x8378678 Offset: 0x8378678 VA: 0x8378678
	|-BetterList.CompareFunc<float>.BeginInvoke
	|
	|-RVA: 0x83788C0 Offset: 0x83788C0 VA: 0x83788C0
	|-BetterList.CompareFunc<Vector2>.BeginInvoke
	|
	|-RVA: 0x8378B28 Offset: 0x8378B28 VA: 0x8378B28
	|-BetterList.CompareFunc<Vector3>.BeginInvoke
	|
	|-RVA: 0x8378D9C Offset: 0x8378D9C VA: 0x8378D9C
	|-BetterList.CompareFunc<Vector4>.BeginInvoke
	|
	|-RVA: 0x837953C Offset: 0x837953C VA: 0x837953C
	|-BetterList.CompareFunc<__Il2CppFullySharedGenericType>.BeginInvoke
	|
	|-RVA: 0x8513A74 Offset: 0x8513A74 VA: 0x8513A74
	|-BetterList.CompareFunc<TypewriterEffect.FadeEntry>.BeginInvoke
	|
	|-RVA: 0x8513D88 Offset: 0x8513D88 VA: 0x8513D88
	|-BetterList.CompareFunc<UICamera.DepthEntry>.BeginInvoke
	|
	|-RVA: 0x851409C Offset: 0x851409C VA: 0x851409C
	|-BetterList.CompareFunc<UIUnBlockOtherHudScript.DepthEntry>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual int EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x8377E74 Offset: 0x8377E74 VA: 0x8377E74
	|-BetterList.CompareFunc<Color>.EndInvoke
	|
	|-RVA: 0x83780A8 Offset: 0x83780A8 VA: 0x83780A8
	|-BetterList.CompareFunc<int>.EndInvoke
	|
	|-RVA: 0x8378518 Offset: 0x8378518 VA: 0x8378518
	|-BetterList.CompareFunc<object>.EndInvoke
	|
	|-RVA: 0x8378744 Offset: 0x8378744 VA: 0x8378744
	|-BetterList.CompareFunc<float>.EndInvoke
	|
	|-RVA: 0x8378990 Offset: 0x8378990 VA: 0x8378990
	|-BetterList.CompareFunc<Vector2>.EndInvoke
	|
	|-RVA: 0x8378C00 Offset: 0x8378C00 VA: 0x8378C00
	|-BetterList.CompareFunc<Vector3>.EndInvoke
	|
	|-RVA: 0x8378E74 Offset: 0x8378E74 VA: 0x8378E74
	|-BetterList.CompareFunc<Vector4>.EndInvoke
	|
	|-RVA: 0x8379634 Offset: 0x8379634 VA: 0x8379634
	|-BetterList.CompareFunc<__Il2CppFullySharedGenericType>.EndInvoke
	|
	|-RVA: 0x8513B4C Offset: 0x8513B4C VA: 0x8513B4C
	|-BetterList.CompareFunc<TypewriterEffect.FadeEntry>.EndInvoke
	|
	|-RVA: 0x8513E60 Offset: 0x8513E60 VA: 0x8513E60
	|-BetterList.CompareFunc<UICamera.DepthEntry>.EndInvoke
	|
	|-RVA: 0x8514174 Offset: 0x8514174 VA: 0x8514174
	|-BetterList.CompareFunc<UIUnBlockOtherHudScript.DepthEntry>.EndInvoke
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetEnumerator>d__7<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 41606
{

	// Fields
	private int <>1__state; // 0x0
	private T <>2__current; // 0x0
	public BetterList<T> <>4__this; // 0x0
	private int <i>5__2; // 0x0

	// Properties
	private T System.Collections.Generic.IEnumerator<T>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4EEAC Offset: 0x7B4EEAC VA: 0x7B4EEAC
	|-BetterList.<GetEnumerator>d__7<Color>..ctor
	|
	|-RVA: 0x7B4F018 Offset: 0x7B4F018 VA: 0x7B4F018
	|-BetterList.<GetEnumerator>d__7<int>..ctor
	|
	|-RVA: 0x7B4F17C Offset: 0x7B4F17C VA: 0x7B4F17C
	|-BetterList.<GetEnumerator>d__7<object>..ctor
	|
	|-RVA: 0x7B4F2AC Offset: 0x7B4F2AC VA: 0x7B4F2AC
	|-BetterList.<GetEnumerator>d__7<float>..ctor
	|
	|-RVA: 0x7B4F414 Offset: 0x7B4F414 VA: 0x7B4F414
	|-BetterList.<GetEnumerator>d__7<Vector2>..ctor
	|
	|-RVA: 0x7B4F57C Offset: 0x7B4F57C VA: 0x7B4F57C
	|-BetterList.<GetEnumerator>d__7<Vector3>..ctor
	|
	|-RVA: 0x7B4F6FC Offset: 0x7B4F6FC VA: 0x7B4F6FC
	|-BetterList.<GetEnumerator>d__7<Vector4>..ctor
	|
	|-RVA: 0x7B4F868 Offset: 0x7B4F868 VA: 0x7B4F868
	|-BetterList.<GetEnumerator>d__7<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x7B4FE64 Offset: 0x7B4FE64 VA: 0x7B4FE64
	|-BetterList.<GetEnumerator>d__7<TypewriterEffect.FadeEntry>..ctor
	|
	|-RVA: 0x7B50004 Offset: 0x7B50004 VA: 0x7B50004
	|-BetterList.<GetEnumerator>d__7<UICamera.DepthEntry>..ctor
	|
	|-RVA: 0x7B501C4 Offset: 0x7B501C4 VA: 0x7B501C4
	|-BetterList.<GetEnumerator>d__7<UIUnBlockOtherHudScript.DepthEntry>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4EED8 Offset: 0x7B4EED8 VA: 0x7B4EED8
	|-BetterList.<GetEnumerator>d__7<Color>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F044 Offset: 0x7B4F044 VA: 0x7B4F044
	|-BetterList.<GetEnumerator>d__7<int>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F1A8 Offset: 0x7B4F1A8 VA: 0x7B4F1A8
	|-BetterList.<GetEnumerator>d__7<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F2D8 Offset: 0x7B4F2D8 VA: 0x7B4F2D8
	|-BetterList.<GetEnumerator>d__7<float>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F440 Offset: 0x7B4F440 VA: 0x7B4F440
	|-BetterList.<GetEnumerator>d__7<Vector2>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F5A8 Offset: 0x7B4F5A8 VA: 0x7B4F5A8
	|-BetterList.<GetEnumerator>d__7<Vector3>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F728 Offset: 0x7B4F728 VA: 0x7B4F728
	|-BetterList.<GetEnumerator>d__7<Vector4>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4F8E8 Offset: 0x7B4F8E8 VA: 0x7B4F8E8
	|-BetterList.<GetEnumerator>d__7<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4FE90 Offset: 0x7B4FE90 VA: 0x7B4FE90
	|-BetterList.<GetEnumerator>d__7<TypewriterEffect.FadeEntry>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B50030 Offset: 0x7B50030 VA: 0x7B50030
	|-BetterList.<GetEnumerator>d__7<UICamera.DepthEntry>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B501F0 Offset: 0x7B501F0 VA: 0x7B501F0
	|-BetterList.<GetEnumerator>d__7<UIUnBlockOtherHudScript.DepthEntry>.System.IDisposable.Dispose
	*/

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4EEDC Offset: 0x7B4EEDC VA: 0x7B4EEDC
	|-BetterList.<GetEnumerator>d__7<Color>.MoveNext
	|
	|-RVA: 0x7B4F048 Offset: 0x7B4F048 VA: 0x7B4F048
	|-BetterList.<GetEnumerator>d__7<int>.MoveNext
	|
	|-RVA: 0x7B4F1AC Offset: 0x7B4F1AC VA: 0x7B4F1AC
	|-BetterList.<GetEnumerator>d__7<object>.MoveNext
	|
	|-RVA: 0x7B4F2DC Offset: 0x7B4F2DC VA: 0x7B4F2DC
	|-BetterList.<GetEnumerator>d__7<float>.MoveNext
	|
	|-RVA: 0x7B4F444 Offset: 0x7B4F444 VA: 0x7B4F444
	|-BetterList.<GetEnumerator>d__7<Vector2>.MoveNext
	|
	|-RVA: 0x7B4F5AC Offset: 0x7B4F5AC VA: 0x7B4F5AC
	|-BetterList.<GetEnumerator>d__7<Vector3>.MoveNext
	|
	|-RVA: 0x7B4F72C Offset: 0x7B4F72C VA: 0x7B4F72C
	|-BetterList.<GetEnumerator>d__7<Vector4>.MoveNext
	|
	|-RVA: 0x7B4F8EC Offset: 0x7B4F8EC VA: 0x7B4F8EC
	|-BetterList.<GetEnumerator>d__7<__Il2CppFullySharedGenericType>.MoveNext
	|
	|-RVA: 0x7B4FE94 Offset: 0x7B4FE94 VA: 0x7B4FE94
	|-BetterList.<GetEnumerator>d__7<TypewriterEffect.FadeEntry>.MoveNext
	|
	|-RVA: 0x7B50034 Offset: 0x7B50034 VA: 0x7B50034
	|-BetterList.<GetEnumerator>d__7<UICamera.DepthEntry>.MoveNext
	|
	|-RVA: 0x7B501F4 Offset: 0x7B501F4 VA: 0x7B501F4
	|-BetterList.<GetEnumerator>d__7<UIUnBlockOtherHudScript.DepthEntry>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IEnumerator<T>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4EF84 Offset: 0x7B4EF84 VA: 0x7B4EF84
	|-BetterList.<GetEnumerator>d__7<Color>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4F0EC Offset: 0x7B4F0EC VA: 0x7B4F0EC
	|-BetterList.<GetEnumerator>d__7<int>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4F264 Offset: 0x7B4F264 VA: 0x7B4F264
	|-BetterList.<GetEnumerator>d__7<object>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4F384 Offset: 0x7B4F384 VA: 0x7B4F384
	|-BetterList.<GetEnumerator>d__7<float>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4F4EC Offset: 0x7B4F4EC VA: 0x7B4F4EC
	|-BetterList.<GetEnumerator>d__7<Vector2>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4F660 Offset: 0x7B4F660 VA: 0x7B4F660
	|-BetterList.<GetEnumerator>d__7<Vector3>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4F7D4 Offset: 0x7B4F7D4 VA: 0x7B4F7D4
	|-BetterList.<GetEnumerator>d__7<Vector4>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4FC9C Offset: 0x7B4FC9C VA: 0x7B4FC9C
	|-BetterList.<GetEnumerator>d__7<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4FF60 Offset: 0x7B4FF60 VA: 0x7B4FF60
	|-BetterList.<GetEnumerator>d__7<TypewriterEffect.FadeEntry>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B50100 Offset: 0x7B50100 VA: 0x7B50100
	|-BetterList.<GetEnumerator>d__7<UICamera.DepthEntry>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B502C0 Offset: 0x7B502C0 VA: 0x7B502C0
	|-BetterList.<GetEnumerator>d__7<UIUnBlockOtherHudScript.DepthEntry>.System.Collections.Generic.IEnumerator<T>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4EF90 Offset: 0x7B4EF90 VA: 0x7B4EF90
	|-BetterList.<GetEnumerator>d__7<Color>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4F0F4 Offset: 0x7B4F0F4 VA: 0x7B4F0F4
	|-BetterList.<GetEnumerator>d__7<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4F26C Offset: 0x7B4F26C VA: 0x7B4F26C
	|-BetterList.<GetEnumerator>d__7<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4F38C Offset: 0x7B4F38C VA: 0x7B4F38C
	|-BetterList.<GetEnumerator>d__7<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4F4F4 Offset: 0x7B4F4F4 VA: 0x7B4F4F4
	|-BetterList.<GetEnumerator>d__7<Vector2>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4F66C Offset: 0x7B4F66C VA: 0x7B4F66C
	|-BetterList.<GetEnumerator>d__7<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4F7E0 Offset: 0x7B4F7E0 VA: 0x7B4F7E0
	|-BetterList.<GetEnumerator>d__7<Vector4>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4FD28 Offset: 0x7B4FD28 VA: 0x7B4FD28
	|-BetterList.<GetEnumerator>d__7<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4FF74 Offset: 0x7B4FF74 VA: 0x7B4FF74
	|-BetterList.<GetEnumerator>d__7<TypewriterEffect.FadeEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B50124 Offset: 0x7B50124 VA: 0x7B50124
	|-BetterList.<GetEnumerator>d__7<UICamera.DepthEntry>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B502E4 Offset: 0x7B502E4 VA: 0x7B502E4
	|-BetterList.<GetEnumerator>d__7<UIUnBlockOtherHudScript.DepthEntry>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4EFC8 Offset: 0x7B4EFC8 VA: 0x7B4EFC8
	|-BetterList.<GetEnumerator>d__7<Color>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4F12C Offset: 0x7B4F12C VA: 0x7B4F12C
	|-BetterList.<GetEnumerator>d__7<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4F2A4 Offset: 0x7B4F2A4 VA: 0x7B4F2A4
	|-BetterList.<GetEnumerator>d__7<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4F3C4 Offset: 0x7B4F3C4 VA: 0x7B4F3C4
	|-BetterList.<GetEnumerator>d__7<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4F52C Offset: 0x7B4F52C VA: 0x7B4F52C
	|-BetterList.<GetEnumerator>d__7<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4F6A4 Offset: 0x7B4F6A4 VA: 0x7B4F6A4
	|-BetterList.<GetEnumerator>d__7<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4F818 Offset: 0x7B4F818 VA: 0x7B4F818
	|-BetterList.<GetEnumerator>d__7<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4FD60 Offset: 0x7B4FD60 VA: 0x7B4FD60
	|-BetterList.<GetEnumerator>d__7<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4FFAC Offset: 0x7B4FFAC VA: 0x7B4FFAC
	|-BetterList.<GetEnumerator>d__7<TypewriterEffect.FadeEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5015C Offset: 0x7B5015C VA: 0x7B5015C
	|-BetterList.<GetEnumerator>d__7<UICamera.DepthEntry>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B5031C Offset: 0x7B5031C VA: 0x7B5031C
	|-BetterList.<GetEnumerator>d__7<UIUnBlockOtherHudScript.DepthEntry>.System.Collections.IEnumerator.get_Current
	*/
}
