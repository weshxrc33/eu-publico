// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/BaseClasses/BitField.h")]
[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeClass("BitField", "struct BitField;")]
public struct LayerMask // TypeDefIndex: 42436
{

	// Fields
	[NativeName("m_Bits")]
	private int m_Mask; // 0x0

	// Methods

	// RVA: 0x8D9D7B4 Offset: 0x8D9D7B4 VA: 0x8D9D7B4
	public static int op_Implicit(LayerMask mask) { }

	// RVA: 0x8D9D7B8 Offset: 0x8D9D7B8 VA: 0x8D9D7B8
	public static LayerMask op_Implicit(int intVal) { }

	[StaticAccessor("GetTagManager()")]
	[NativeMethod(IntermediateScriptingStructName = )]
	// RVA: 0x8D9D7BC Offset: 0x8D9D7BC VA: 0x8D9D7BC
	public static string LayerToName(int layer) { }

	[NativeMethod("StringToLayer")]
	[StaticAccessor("GetTagManager()")]
	// RVA: 0x8D9D80C Offset: 0x8D9D80C VA: 0x8D9D80C
	public static int NameToLayer(string layerName) { }

	// RVA: 0x8D9D85C Offset: 0x8D9D85C VA: 0x8D9D85C
	public static int GetMask(string[] layerNames) { }
}
