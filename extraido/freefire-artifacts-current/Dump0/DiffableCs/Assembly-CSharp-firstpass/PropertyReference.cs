// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class PropertyReference // TypeDefIndex: 41632
{

	// Fields
	[SerializeField]
	private Component mTarget; // 0x10
	[SerializeField]
	private string mName; // 0x18
	private FieldInfo mField; // 0x20
	private PropertyInfo mProperty; // 0x28
	private static int s_Hash; // 0x0

	// Properties
	public Component target { get; set; }
	public string name { get; set; }
	public bool isValid { get; }
	public bool isEnabled { get; }

	// Methods

	// RVA: 0x14C4B74 Offset: 0x14C4B74 VA: 0x14C4B74
	public Component get_target() { }

	// RVA: 0x14C4B7C Offset: 0x14C4B7C VA: 0x14C4B7C
	public void set_target(Component value) { }

	// RVA: 0x14C4BBC Offset: 0x14C4BBC VA: 0x14C4BBC
	public string get_name() { }

	// RVA: 0x14C4BC4 Offset: 0x14C4BC4 VA: 0x14C4BC4
	public void set_name(string value) { }

	// RVA: 0x14C4298 Offset: 0x14C4298 VA: 0x14C4298
	public bool get_isValid() { }

	// RVA: 0x14C4C04 Offset: 0x14C4C04 VA: 0x14C4C04
	public bool get_isEnabled() { }

	// RVA: 0x14C4D64 Offset: 0x14C4D64 VA: 0x14C4D64
	public void .ctor() { }

	// RVA: 0x14C4D6C Offset: 0x14C4D6C VA: 0x14C4D6C
	public void .ctor(Component target, string fieldName) { }

	// RVA: 0x14C4988 Offset: 0x14C4988 VA: 0x14C4988
	public Type GetPropertyType() { }

	// RVA: 0x14C4F0C Offset: 0x14C4F0C VA: 0x14C4F0C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x14C50A8 Offset: 0x14C50A8 VA: 0x14C50A8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x14C5124 Offset: 0x14C5124 VA: 0x14C5124
	public void Set(Component target, string methodName) { }

	// RVA: 0x14C5158 Offset: 0x14C5158 VA: 0x14C5158
	public void Clear() { }

	// RVA: 0x14C4264 Offset: 0x14C4264 VA: 0x14C4264
	public void Reset() { }

	// RVA: 0x14C518C Offset: 0x14C518C VA: 0x14C518C Slot: 3
	public override string ToString() { }

	// RVA: 0x14C521C Offset: 0x14C521C VA: 0x14C521C
	public static string ToString(Component comp, string property) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14C4350 Offset: 0x14C4350 VA: 0x14C4350
	public object Get() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14C44F8 Offset: 0x14C44F8 VA: 0x14C44F8
	public bool Set(object value) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14C4DBC Offset: 0x14C4DBC VA: 0x14C4DBC
	private bool Cache() { }

	// RVA: 0x14C5390 Offset: 0x14C5390 VA: 0x14C5390
	private bool Convert(ref object value) { }

	// RVA: 0x14C581C Offset: 0x14C581C VA: 0x14C581C
	public static bool Convert(Type from, Type to) { }

	// RVA: 0x14C5898 Offset: 0x14C5898 VA: 0x14C5898
	public static bool Convert(object value, Type to) { }

	// RVA: 0x14C54B4 Offset: 0x14C54B4 VA: 0x14C54B4
	public static bool Convert(ref object value, Type from, Type to) { }

	// RVA: 0x14C5978 Offset: 0x14C5978 VA: 0x14C5978
	private static void .cctor() { }
}
