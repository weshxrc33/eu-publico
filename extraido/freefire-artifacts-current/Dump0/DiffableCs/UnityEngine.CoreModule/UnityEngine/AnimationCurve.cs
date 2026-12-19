// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
[NativeHeader("Runtime/Math/AnimationCurve.bindings.h")]
[DefaultMember("Item")]
public class AnimationCurve : IEquatable<AnimationCurve> // TypeDefIndex: 42209
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public Keyframe[] keys { get; set; }
	public Keyframe Item { get; }
	public int length { get; }
	public WrapMode preWrapMode { get; set; }
	public WrapMode postWrapMode { get; set; }

	// Methods

	[FreeFunction("AnimationCurveBindings::Internal_Destroy", IsThreadSafe = true)]
	// RVA: 0x8D3EB54 Offset: 0x8D3EB54 VA: 0x8D3EB54
	private static void Internal_Destroy(IntPtr ptr) { }

	[FreeFunction("AnimationCurveBindings::Internal_Create", IsThreadSafe = true)]
	// RVA: 0x8D3EBA4 Offset: 0x8D3EBA4 VA: 0x8D3EBA4
	private static IntPtr Internal_Create(Keyframe[] keys) { }

	[FreeFunction("AnimationCurveBindings::Internal_Equals", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3EBF4 Offset: 0x8D3EBF4 VA: 0x8D3EBF4
	private bool Internal_Equals(IntPtr other) { }

	// RVA: 0x8D3EC58 Offset: 0x8D3EC58 VA: 0x8D3EC58 Slot: 1
	protected override void Finalize() { }

	[ThreadSafe]
	// RVA: 0x8D3ED10 Offset: 0x8D3ED10 VA: 0x8D3ED10
	public float Evaluate(float time) { }

	// RVA: 0x8D3ED74 Offset: 0x8D3ED74 VA: 0x8D3ED74
	public Keyframe[] get_keys() { }

	// RVA: 0x8D3EE14 Offset: 0x8D3EE14 VA: 0x8D3EE14
	public void set_keys(Keyframe[] value) { }

	// RVA: 0x8D3EEDC Offset: 0x8D3EEDC VA: 0x8D3EEDC
	public int AddKey(Keyframe key) { }

	[NativeMethod("AddKey", IsThreadSafe = true)]
	// RVA: 0x8D3EF58 Offset: 0x8D3EF58 VA: 0x8D3EF58
	private int AddKey_Internal(Keyframe key) { }

	[NativeThrows]
	[FreeFunction("AnimationCurveBindings::MoveKey", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3F020 Offset: 0x8D3F020 VA: 0x8D3F020
	public int MoveKey(int index, Keyframe key) { }

	[FreeFunction("AnimationCurveBindings::RemoveKey", HasExplicitThis = true, IsThreadSafe = true)]
	[NativeThrows]
	// RVA: 0x8D3F0F8 Offset: 0x8D3F0F8 VA: 0x8D3F0F8
	public void RemoveKey(int index) { }

	// RVA: 0x8D3F15C Offset: 0x8D3F15C VA: 0x8D3F15C
	public Keyframe get_Item(int index) { }

	[NativeMethod("GetKeyCount", IsThreadSafe = true)]
	// RVA: 0x8D3F274 Offset: 0x8D3F274 VA: 0x8D3F274
	public int get_length() { }

	[FreeFunction("AnimationCurveBindings::SetKeys", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3EE78 Offset: 0x8D3EE78 VA: 0x8D3EE78
	private void SetKeys(Keyframe[] keys) { }

	[NativeThrows]
	[FreeFunction("AnimationCurveBindings::GetKey", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3F1F0 Offset: 0x8D3F1F0 VA: 0x8D3F1F0
	private Keyframe GetKey(int index) { }

	[FreeFunction("AnimationCurveBindings::GetKeys", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3EDC4 Offset: 0x8D3EDC4 VA: 0x8D3EDC4
	private Keyframe[] GetKeys() { }

	[FreeFunction("AnimationCurveBindings::GetHashCode", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3F330 Offset: 0x8D3F330 VA: 0x8D3F330 Slot: 2
	public override int GetHashCode() { }

	[NativeThrows]
	[FreeFunction("AnimationCurveBindings::SmoothTangents", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8D3F380 Offset: 0x8D3F380 VA: 0x8D3F380
	public void SmoothTangents(int index, float weight) { }

	// RVA: 0x8D3F3F8 Offset: 0x8D3F3F8 VA: 0x8D3F3F8
	public static AnimationCurve Constant(float timeStart, float timeEnd, float value) { }

	// RVA: 0x8D3F408 Offset: 0x8D3F408 VA: 0x8D3F408
	public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	// RVA: 0x8D3F5B0 Offset: 0x8D3F5B0 VA: 0x8D3F5B0
	public static AnimationCurve EaseInOut(float timeStart, float valueStart, float timeEnd, float valueEnd) { }

	[NativeMethod("GetPreInfinity", IsThreadSafe = true)]
	// RVA: 0x8D3F6E8 Offset: 0x8D3F6E8 VA: 0x8D3F6E8
	public WrapMode get_preWrapMode() { }

	[NativeMethod("SetPreInfinity", IsThreadSafe = true)]
	// RVA: 0x8D3F738 Offset: 0x8D3F738 VA: 0x8D3F738
	public void set_preWrapMode(WrapMode value) { }

	[NativeMethod("GetPostInfinity", IsThreadSafe = true)]
	// RVA: 0x8D3F79C Offset: 0x8D3F79C VA: 0x8D3F79C
	public WrapMode get_postWrapMode() { }

	[NativeMethod("SetPostInfinity", IsThreadSafe = true)]
	// RVA: 0x8D3F7EC Offset: 0x8D3F7EC VA: 0x8D3F7EC
	public void set_postWrapMode(WrapMode value) { }

	// RVA: 0x8D3F554 Offset: 0x8D3F554 VA: 0x8D3F554
	public void .ctor(Keyframe[] keys) { }

	[RequiredByNativeCode]
	// RVA: 0x8D3F850 Offset: 0x8D3F850 VA: 0x8D3F850
	public void .ctor() { }

	// RVA: 0x8D3F8B8 Offset: 0x8D3F8B8 VA: 0x8D3F8B8 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8D3FA80 Offset: 0x8D3FA80 VA: 0x8D3FA80 Slot: 4
	public bool Equals(AnimationCurve other) { }

	// RVA: 0x8D3EFBC Offset: 0x8D3EFBC VA: 0x8D3EFBC
	private int AddKey_Internal_Injected(ref Keyframe key) { }

	// RVA: 0x8D3F08C Offset: 0x8D3F08C VA: 0x8D3F08C
	private int MoveKey_Injected(int index, ref Keyframe key) { }

	// RVA: 0x8D3F2C4 Offset: 0x8D3F2C4 VA: 0x8D3F2C4
	private void GetKey_Injected(int index, out Keyframe ret) { }
}
