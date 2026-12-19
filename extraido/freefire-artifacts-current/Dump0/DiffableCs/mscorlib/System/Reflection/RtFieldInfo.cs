// Dll : mscorlib.dll
// Namespace: System.Reflection
internal abstract class RtFieldInfo : FieldInfo // TypeDefIndex: 41083
{

	// Methods

	//  Slot: 57
	internal abstract object UnsafeGetValue(object obj);

	//  Slot: 58
	internal abstract void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

	//  Slot: 59
	internal abstract void CheckConsistency(object target);

	// RVA: 0x8A83EB0 Offset: 0x8A83EB0 VA: 0x8A83EB0
	protected void .ctor() { }
}
