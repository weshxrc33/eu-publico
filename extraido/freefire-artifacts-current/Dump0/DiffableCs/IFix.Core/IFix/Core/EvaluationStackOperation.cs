// Dll : IFix.Core.dll
// Namespace: IFix.Core
internal static class EvaluationStackOperation // TypeDefIndex: 43935
{

	// Methods

	// RVA: 0x87EC018 Offset: 0x87EC018 VA: 0x87EC018
	internal static void UnboxPrimitive(Value* evaluationStackPointer, object obj, Type type) { }

	// RVA: 0x87EC62C Offset: 0x87EC62C VA: 0x87EC62C
	internal static object mGet(bool isArray, object root, int layer, int[] fieldIdList, FieldInfo[] fieldInfos, Dictionary<int, NewFieldInfo> newFieldInfos) { }

	// RVA: 0x87ECA44 Offset: 0x87ECA44 VA: 0x87ECA44
	internal static void mSet(bool isArray, object root, object val, int layer, int[] fieldIdList, FieldInfo[] fieldInfos, Dictionary<int, NewFieldInfo> newFieldInfos) { }

	// RVA: 0x87E8260 Offset: 0x87E8260 VA: 0x87E8260
	internal static object ToObject(Value* evaluationStackBase, Value* evaluationStackPointer, object[] managedStack, Type type, VirtualMachine virtualMachine, bool valueTypeClone = true) { }

	// RVA: 0x87E8F7C Offset: 0x87E8F7C VA: 0x87E8F7C
	public static void PushObject(Value* evaluationStackBase, Value* evaluationStackPointer, object[] managedStack, object obj, Type type) { }

	// RVA: 0x87ED1F0 Offset: 0x87ED1F0 VA: 0x87ED1F0
	public static void UpdateReference(Value* evaluationStackBase, Value* evaluationStackPointer, object[] managedStack, object obj, VirtualMachine virtualMachine, Type type) { }
}
