// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public abstract class ParameterOverride // TypeDefIndex: 32518
{

	// Fields
	public bool overrideState; // 0x10

	// Methods

	//  Slot: 4
	internal abstract void Interp(ParameterOverride from, ParameterOverride to, float t);

	//  Slot: 5
	public abstract int GetHash();

	// RVA: -1 Offset: -1
	public T GetValue<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797AB24 Offset: 0x797AB24 VA: 0x797AB24
	|-ParameterOverride.GetValue<bool>
	|
	|-RVA: 0x797AC64 Offset: 0x797AC64 VA: 0x797AC64
	|-ParameterOverride.GetValue<Color>
	|
	|-RVA: 0x797ADA8 Offset: 0x797ADA8 VA: 0x797ADA8
	|-ParameterOverride.GetValue<int>
	|
	|-RVA: 0x797AEE8 Offset: 0x797AEE8 VA: 0x797AEE8
	|-ParameterOverride.GetValue<object>
	|
	|-RVA: 0x797B028 Offset: 0x797B028 VA: 0x797B028
	|-ParameterOverride.GetValue<float>
	|
	|-RVA: 0x797B168 Offset: 0x797B168 VA: 0x797B168
	|-ParameterOverride.GetValue<Vector2>
	|
	|-RVA: 0x797B2A8 Offset: 0x797B2A8 VA: 0x797B2A8
	|-ParameterOverride.GetValue<Vector3>
	|
	|-RVA: 0x797B3EC Offset: 0x797B3EC VA: 0x797B3EC
	|-ParameterOverride.GetValue<Vector4>
	|
	|-RVA: 0x797B530 Offset: 0x797B530 VA: 0x797B530
	|-ParameterOverride.GetValue<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5632618 Offset: 0x5632618 VA: 0x5632618 Slot: 6
	protected internal virtual void OnEnable() { }

	// RVA: 0x5632674 Offset: 0x5632674 VA: 0x5632674 Slot: 7
	protected internal virtual void OnDisable() { }

	//  Slot: 8
	internal abstract void SetValue(ParameterOverride parameter);

	// RVA: 0x56326D0 Offset: 0x56326D0 VA: 0x56326D0
	protected void .ctor() { }
}
