// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerParameter.bindings.h")]
[NativeAsStruct]
[NativeHeader("Modules/Animation/AnimatorControllerParameter.h")]
[UsedByNativeCode]
[NativeType]
public class AnimatorControllerParameter // TypeDefIndex: 43811
{

	// Fields
	internal string m_Name; // 0x10
	internal AnimatorControllerParameterType m_Type; // 0x18
	internal float m_DefaultFloat; // 0x1C
	internal int m_DefaultInt; // 0x20
	internal bool m_DefaultBool; // 0x24

	// Properties
	public string name { get; }
	public int nameHash { get; }
	public AnimatorControllerParameterType type { get; }
	public float defaultFloat { get; set; }
	public int defaultInt { get; set; }
	public bool defaultBool { get; set; }

	// Methods

	// RVA: 0x8D2417C Offset: 0x8D2417C VA: 0x8D2417C
	public string get_name() { }

	// RVA: 0x8D24184 Offset: 0x8D24184 VA: 0x8D24184
	public int get_nameHash() { }

	// RVA: 0x8D241D4 Offset: 0x8D241D4 VA: 0x8D241D4
	public AnimatorControllerParameterType get_type() { }

	// RVA: 0x8D241DC Offset: 0x8D241DC VA: 0x8D241DC
	public float get_defaultFloat() { }

	// RVA: 0x8D241E4 Offset: 0x8D241E4 VA: 0x8D241E4
	public void set_defaultFloat(float value) { }

	// RVA: 0x8D241EC Offset: 0x8D241EC VA: 0x8D241EC
	public int get_defaultInt() { }

	// RVA: 0x8D241F4 Offset: 0x8D241F4 VA: 0x8D241F4
	public void set_defaultInt(int value) { }

	// RVA: 0x8D241FC Offset: 0x8D241FC VA: 0x8D241FC
	public bool get_defaultBool() { }

	// RVA: 0x8D24204 Offset: 0x8D24204 VA: 0x8D24204
	public void set_defaultBool(bool value) { }

	// RVA: 0x8D2420C Offset: 0x8D2420C VA: 0x8D2420C Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8D24308 Offset: 0x8D24308 VA: 0x8D24308 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D24340 Offset: 0x8D24340 VA: 0x8D24340
	public void .ctor() { }
}
