// Dll : mscorlib.dll
// Namespace: System.Reflection
public abstract class Binder // TypeDefIndex: 40987
{

	// Methods

	// RVA: 0x8A66F9C Offset: 0x8A66F9C VA: 0x8A66F9C
	protected void .ctor() { }

	//  Slot: 4
	public abstract FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo culture);

	//  Slot: 5
	public abstract MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] names, out object state);

	//  Slot: 6
	public abstract object ChangeType(object value, Type type, CultureInfo culture);

	//  Slot: 7
	public abstract void ReorderArgumentArray(ref object[] args, object state);

	//  Slot: 8
	public abstract MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers);

	//  Slot: 9
	public abstract PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers);

	// RVA: 0x8A66FA4 Offset: 0x8A66FA4 VA: 0x8A66FA4 Slot: 10
	public virtual bool CanChangeType(object value, Type type, CultureInfo culture) { }
}
