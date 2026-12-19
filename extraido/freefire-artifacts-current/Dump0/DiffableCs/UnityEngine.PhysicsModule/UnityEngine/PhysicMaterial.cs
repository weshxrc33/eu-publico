// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Physics/PhysicMaterial.h")]
public class PhysicMaterial : Object // TypeDefIndex: 43960
{

	// Properties
	public float bounciness { get; set; }
	public float dynamicFriction { get; set; }
	public float staticFriction { get; set; }
	public PhysicMaterialCombine frictionCombine { get; set; }
	public PhysicMaterialCombine bounceCombine { get; set; }
	[Obsolete("Use PhysicMaterial.bounciness instead (UnityUpgradable) -> bounciness")]
	public float bouncyness { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , CheckPortal = , , IsGenericMethodParameter = )]
	public Vector3 frictionDirection2 { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , CheckPortal = , , IsGenericMethodParameter = )]
	public float dynamicFriction2 { get; set; }
	[Obsolete("Anisotropic friction is no longer supported since Unity 5.0.", true)]
	[EditorBrowsable]
	public float staticFriction2 { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , CheckPortal = , , IsGenericMethodParameter = )]
	public Vector3 frictionDirection { get; set; }

	// Methods

	// RVA: 0x8E1E7DC Offset: 0x8E1E7DC VA: 0x8E1E7DC
	public void .ctor() { }

	// RVA: 0x8E1E900 Offset: 0x8E1E900 VA: 0x8E1E900
	public void .ctor(string name) { }

	// RVA: 0x8E1E89C Offset: 0x8E1E89C VA: 0x8E1E89C
	private static void Internal_CreateDynamicsMaterial(PhysicMaterial mat, string name) { }

	// RVA: 0x8E1E9D0 Offset: 0x8E1E9D0 VA: 0x8E1E9D0
	public float get_bounciness() { }

	// RVA: 0x8E1EA20 Offset: 0x8E1EA20 VA: 0x8E1EA20
	public void set_bounciness(float value) { }

	// RVA: 0x8E1EA84 Offset: 0x8E1EA84 VA: 0x8E1EA84
	public float get_dynamicFriction() { }

	// RVA: 0x8E1EAD4 Offset: 0x8E1EAD4 VA: 0x8E1EAD4
	public void set_dynamicFriction(float value) { }

	// RVA: 0x8E1EB38 Offset: 0x8E1EB38 VA: 0x8E1EB38
	public float get_staticFriction() { }

	// RVA: 0x8E1EB88 Offset: 0x8E1EB88 VA: 0x8E1EB88
	public void set_staticFriction(float value) { }

	// RVA: 0x8E1EBEC Offset: 0x8E1EBEC VA: 0x8E1EBEC
	public PhysicMaterialCombine get_frictionCombine() { }

	// RVA: 0x8E1EC3C Offset: 0x8E1EC3C VA: 0x8E1EC3C
	public void set_frictionCombine(PhysicMaterialCombine value) { }

	// RVA: 0x8E1ECA0 Offset: 0x8E1ECA0 VA: 0x8E1ECA0
	public PhysicMaterialCombine get_bounceCombine() { }

	// RVA: 0x8E1ECF0 Offset: 0x8E1ECF0 VA: 0x8E1ECF0
	public void set_bounceCombine(PhysicMaterialCombine value) { }

	// RVA: 0x8E1ED54 Offset: 0x8E1ED54 VA: 0x8E1ED54
	public float get_bouncyness() { }

	// RVA: 0x8E1EDA4 Offset: 0x8E1EDA4 VA: 0x8E1EDA4
	public void set_bouncyness(float value) { }

	// RVA: 0x8E1EE08 Offset: 0x8E1EE08 VA: 0x8E1EE08
	public Vector3 get_frictionDirection2() { }

	// RVA: 0x8E1EE58 Offset: 0x8E1EE58 VA: 0x8E1EE58
	public void set_frictionDirection2(Vector3 value) { }

	// RVA: 0x8E1EE5C Offset: 0x8E1EE5C VA: 0x8E1EE5C
	public float get_dynamicFriction2() { }

	// RVA: 0x8E1EE64 Offset: 0x8E1EE64 VA: 0x8E1EE64
	public void set_dynamicFriction2(float value) { }

	// RVA: 0x8E1EE68 Offset: 0x8E1EE68 VA: 0x8E1EE68
	public float get_staticFriction2() { }

	// RVA: 0x8E1EE70 Offset: 0x8E1EE70 VA: 0x8E1EE70
	public void set_staticFriction2(float value) { }

	// RVA: 0x8E1EE74 Offset: 0x8E1EE74 VA: 0x8E1EE74
	public Vector3 get_frictionDirection() { }

	// RVA: 0x8E1EEC4 Offset: 0x8E1EEC4 VA: 0x8E1EEC4
	public void set_frictionDirection(Vector3 value) { }
}
