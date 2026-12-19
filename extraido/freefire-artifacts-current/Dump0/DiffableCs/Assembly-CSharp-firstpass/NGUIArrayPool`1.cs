// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class NGUIArrayPool<T> // TypeDefIndex: 41608
{

	// Fields
	private Dictionary<int, List<T[]>> mDict; // 0x0
	private static int maxLength; // 0x0
	private static NGUIArrayPool<T> msInstance; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static NGUIArrayPool<T> GetInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84266CC Offset: 0x84266CC VA: 0x84266CC
	|-NGUIArrayPool<Color>.GetInstance
	|
	|-RVA: 0x8427968 Offset: 0x8427968 VA: 0x8427968
	|-NGUIArrayPool<int>.GetInstance
	|
	|-RVA: 0x8428C04 Offset: 0x8428C04 VA: 0x8428C04
	|-NGUIArrayPool<object>.GetInstance
	|
	|-RVA: 0x8429EA0 Offset: 0x8429EA0 VA: 0x8429EA0
	|-NGUIArrayPool<float>.GetInstance
	|
	|-RVA: 0x842B13C Offset: 0x842B13C VA: 0x842B13C
	|-NGUIArrayPool<Vector2>.GetInstance
	|
	|-RVA: 0x842C3D8 Offset: 0x842C3D8 VA: 0x842C3D8
	|-NGUIArrayPool<Vector3>.GetInstance
	|
	|-RVA: 0x842D674 Offset: 0x842D674 VA: 0x842D674
	|-NGUIArrayPool<Vector4>.GetInstance
	|
	|-RVA: 0x842E910 Offset: 0x842E910 VA: 0x842E910
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>.GetInstance
	|
	|-RVA: 0x84301C8 Offset: 0x84301C8 VA: 0x84301C8
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>.GetInstance
	|
	|-RVA: 0x8431464 Offset: 0x8431464 VA: 0x8431464
	|-NGUIArrayPool<UICamera.DepthEntry>.GetInstance
	|
	|-RVA: 0x8432700 Offset: 0x8432700 VA: 0x8432700
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>.GetInstance
	*/

	// RVA: -1 Offset: -1
	private void Init() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8426BA4 Offset: 0x8426BA4 VA: 0x8426BA4
	|-NGUIArrayPool<Color>.Init
	|
	|-RVA: 0x8427E40 Offset: 0x8427E40 VA: 0x8427E40
	|-NGUIArrayPool<int>.Init
	|
	|-RVA: 0x84290DC Offset: 0x84290DC VA: 0x84290DC
	|-NGUIArrayPool<object>.Init
	|
	|-RVA: 0x842A378 Offset: 0x842A378 VA: 0x842A378
	|-NGUIArrayPool<float>.Init
	|
	|-RVA: 0x842B614 Offset: 0x842B614 VA: 0x842B614
	|-NGUIArrayPool<Vector2>.Init
	|
	|-RVA: 0x842C8B0 Offset: 0x842C8B0 VA: 0x842C8B0
	|-NGUIArrayPool<Vector3>.Init
	|
	|-RVA: 0x842DB4C Offset: 0x842DB4C VA: 0x842DB4C
	|-NGUIArrayPool<Vector4>.Init
	|
	|-RVA: 0x842EEAC Offset: 0x842EEAC VA: 0x842EEAC
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>.Init
	|
	|-RVA: 0x84306A0 Offset: 0x84306A0 VA: 0x84306A0
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>.Init
	|
	|-RVA: 0x843193C Offset: 0x843193C VA: 0x843193C
	|-NGUIArrayPool<UICamera.DepthEntry>.Init
	|
	|-RVA: 0x8432BD8 Offset: 0x8432BD8 VA: 0x8432BD8
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>.Init
	*/

	// RVA: -1 Offset: -1
	public static void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8426C78 Offset: 0x8426C78 VA: 0x8426C78
	|-NGUIArrayPool<Color>.Clear
	|
	|-RVA: 0x8427F14 Offset: 0x8427F14 VA: 0x8427F14
	|-NGUIArrayPool<int>.Clear
	|
	|-RVA: 0x84291B0 Offset: 0x84291B0 VA: 0x84291B0
	|-NGUIArrayPool<object>.Clear
	|
	|-RVA: 0x842A44C Offset: 0x842A44C VA: 0x842A44C
	|-NGUIArrayPool<float>.Clear
	|
	|-RVA: 0x842B6E8 Offset: 0x842B6E8 VA: 0x842B6E8
	|-NGUIArrayPool<Vector2>.Clear
	|
	|-RVA: 0x842C984 Offset: 0x842C984 VA: 0x842C984
	|-NGUIArrayPool<Vector3>.Clear
	|
	|-RVA: 0x842DC20 Offset: 0x842DC20 VA: 0x842DC20
	|-NGUIArrayPool<Vector4>.Clear
	|
	|-RVA: 0x842EFA8 Offset: 0x842EFA8 VA: 0x842EFA8
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x8430774 Offset: 0x8430774 VA: 0x8430774
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>.Clear
	|
	|-RVA: 0x8431A10 Offset: 0x8431A10 VA: 0x8431A10
	|-NGUIArrayPool<UICamera.DepthEntry>.Clear
	|
	|-RVA: 0x8432CAC Offset: 0x8432CAC VA: 0x8432CAC
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>.Clear
	*/

	// RVA: -1 Offset: -1
	public static T[] Get(int inLength, bool inbUsePool) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8426DB4 Offset: 0x8426DB4 VA: 0x8426DB4
	|-NGUIArrayPool<Color>.Get
	|
	|-RVA: 0x8428050 Offset: 0x8428050 VA: 0x8428050
	|-NGUIArrayPool<int>.Get
	|
	|-RVA: 0x84292EC Offset: 0x84292EC VA: 0x84292EC
	|-NGUIArrayPool<object>.Get
	|
	|-RVA: 0x842A588 Offset: 0x842A588 VA: 0x842A588
	|-NGUIArrayPool<float>.Get
	|
	|-RVA: 0x842B824 Offset: 0x842B824 VA: 0x842B824
	|-NGUIArrayPool<Vector2>.Get
	|
	|-RVA: 0x842CAC0 Offset: 0x842CAC0 VA: 0x842CAC0
	|-NGUIArrayPool<Vector3>.Get
	|
	|-RVA: 0x842DD5C Offset: 0x842DD5C VA: 0x842DD5C
	|-NGUIArrayPool<Vector4>.Get
	|
	|-RVA: 0x842F1A0 Offset: 0x842F1A0 VA: 0x842F1A0
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>.Get
	|
	|-RVA: 0x84308B0 Offset: 0x84308B0 VA: 0x84308B0
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>.Get
	|
	|-RVA: 0x8431B4C Offset: 0x8431B4C VA: 0x8431B4C
	|-NGUIArrayPool<UICamera.DepthEntry>.Get
	|
	|-RVA: 0x8432DE8 Offset: 0x8432DE8 VA: 0x8432DE8
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>.Get
	*/

	// RVA: -1 Offset: -1
	public static void Release(ref T[] inArray, bool inbUsePool) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84274D8 Offset: 0x84274D8 VA: 0x84274D8
	|-NGUIArrayPool<Color>.Release
	|
	|-RVA: 0x8428774 Offset: 0x8428774 VA: 0x8428774
	|-NGUIArrayPool<int>.Release
	|
	|-RVA: 0x8429A10 Offset: 0x8429A10 VA: 0x8429A10
	|-NGUIArrayPool<object>.Release
	|
	|-RVA: 0x842ACAC Offset: 0x842ACAC VA: 0x842ACAC
	|-NGUIArrayPool<float>.Release
	|
	|-RVA: 0x842BF48 Offset: 0x842BF48 VA: 0x842BF48
	|-NGUIArrayPool<Vector2>.Release
	|
	|-RVA: 0x842D1E4 Offset: 0x842D1E4 VA: 0x842D1E4
	|-NGUIArrayPool<Vector3>.Release
	|
	|-RVA: 0x842E480 Offset: 0x842E480 VA: 0x842E480
	|-NGUIArrayPool<Vector4>.Release
	|
	|-RVA: 0x842FC58 Offset: 0x842FC58 VA: 0x842FC58
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>.Release
	|
	|-RVA: 0x8430FD4 Offset: 0x8430FD4 VA: 0x8430FD4
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>.Release
	|
	|-RVA: 0x8432270 Offset: 0x8432270 VA: 0x8432270
	|-NGUIArrayPool<UICamera.DepthEntry>.Release
	|
	|-RVA: 0x843350C Offset: 0x843350C VA: 0x843350C
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>.Release
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84278CC Offset: 0x84278CC VA: 0x84278CC
	|-NGUIArrayPool<Color>..ctor
	|
	|-RVA: 0x8428B68 Offset: 0x8428B68 VA: 0x8428B68
	|-NGUIArrayPool<int>..ctor
	|
	|-RVA: 0x8429E04 Offset: 0x8429E04 VA: 0x8429E04
	|-NGUIArrayPool<object>..ctor
	|
	|-RVA: 0x842B0A0 Offset: 0x842B0A0 VA: 0x842B0A0
	|-NGUIArrayPool<float>..ctor
	|
	|-RVA: 0x842C33C Offset: 0x842C33C VA: 0x842C33C
	|-NGUIArrayPool<Vector2>..ctor
	|
	|-RVA: 0x842D5D8 Offset: 0x842D5D8 VA: 0x842D5D8
	|-NGUIArrayPool<Vector3>..ctor
	|
	|-RVA: 0x842E874 Offset: 0x842E874 VA: 0x842E874
	|-NGUIArrayPool<Vector4>..ctor
	|
	|-RVA: 0x843012C Offset: 0x843012C VA: 0x843012C
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x84313C8 Offset: 0x84313C8 VA: 0x84313C8
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>..ctor
	|
	|-RVA: 0x8432664 Offset: 0x8432664 VA: 0x8432664
	|-NGUIArrayPool<UICamera.DepthEntry>..ctor
	|
	|-RVA: 0x8433900 Offset: 0x8433900 VA: 0x8433900
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84278D4 Offset: 0x84278D4 VA: 0x84278D4
	|-NGUIArrayPool<Color>..cctor
	|
	|-RVA: 0x8428B70 Offset: 0x8428B70 VA: 0x8428B70
	|-NGUIArrayPool<int>..cctor
	|
	|-RVA: 0x8429E0C Offset: 0x8429E0C VA: 0x8429E0C
	|-NGUIArrayPool<object>..cctor
	|
	|-RVA: 0x842B0A8 Offset: 0x842B0A8 VA: 0x842B0A8
	|-NGUIArrayPool<float>..cctor
	|
	|-RVA: 0x842C344 Offset: 0x842C344 VA: 0x842C344
	|-NGUIArrayPool<Vector2>..cctor
	|
	|-RVA: 0x842D5E0 Offset: 0x842D5E0 VA: 0x842D5E0
	|-NGUIArrayPool<Vector3>..cctor
	|
	|-RVA: 0x842E87C Offset: 0x842E87C VA: 0x842E87C
	|-NGUIArrayPool<Vector4>..cctor
	|
	|-RVA: 0x8430134 Offset: 0x8430134 VA: 0x8430134
	|-NGUIArrayPool<__Il2CppFullySharedGenericType>..cctor
	|
	|-RVA: 0x84313D0 Offset: 0x84313D0 VA: 0x84313D0
	|-NGUIArrayPool<TypewriterEffect.FadeEntry>..cctor
	|
	|-RVA: 0x843266C Offset: 0x843266C VA: 0x843266C
	|-NGUIArrayPool<UICamera.DepthEntry>..cctor
	|
	|-RVA: 0x8433908 Offset: 0x8433908 VA: 0x8433908
	|-NGUIArrayPool<UIUnBlockOtherHudScript.DepthEntry>..cctor
	*/
}
