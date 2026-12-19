// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal class AttributeHelperEngine // TypeDefIndex: 42409
{

	// Fields
	public static DisallowMultipleComponent[] _disallowMultipleComponentArray; // 0x0
	public static ExecuteInEditMode[] _executeInEditModeArray; // 0x8
	public static RequireComponent[] _requireComponentArray; // 0x10

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D98BF0 Offset: 0x8D98BF0 VA: 0x8D98BF0
	private static Type GetParentTypeDisallowingMultipleInclusion(Type type) { }

	[RequiredByNativeCode]
	// RVA: 0x8D98D3C Offset: 0x8D98D3C VA: 0x8D98D3C
	private static Type[] GetRequiredComponents(Type klass) { }

	// RVA: 0x8D99318 Offset: 0x8D99318 VA: 0x8D99318
	private static int GetExecuteMode(Type klass) { }

	[RequiredByNativeCode]
	// RVA: 0x8D99478 Offset: 0x8D99478 VA: 0x8D99478
	private static int CheckIsEditorScript(Type klass) { }

	[RequiredByNativeCode]
	// RVA: 0x8D995D0 Offset: 0x8D995D0 VA: 0x8D995D0
	private static int GetDefaultExecutionOrderFor(Type klass) { }

	// RVA: -1 Offset: -1
	private static T GetCustomAttributeOfType<T>(Type klass) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D0304 Offset: 0x78D0304 VA: 0x78D0304
	|-AttributeHelperEngine.GetCustomAttributeOfType<object>
	*/

	// RVA: 0x8D99684 Offset: 0x8D99684 VA: 0x8D99684
	private static void .cctor() { }
}
