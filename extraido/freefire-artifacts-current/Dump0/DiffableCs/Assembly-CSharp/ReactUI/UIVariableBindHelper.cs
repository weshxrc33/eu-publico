// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
public class UIVariableBindHelper // TypeDefIndex: 2505
{

	// Fields
	private static Dictionary<Type, UIVariableBindHelper.AutoBindForClass> m_cacheBindProp; // 0x0
	private static string prefix_var; // 0x8
	private static string prefix_event; // 0x10
	private static string prefix_gameobject; // 0x18

	// Methods

	// RVA: 0x2320034 Offset: 0x2320034 VA: 0x2320034
	public static void AutoBind(object obj, GameObject view, Type baseClass) { }

	// RVA: 0x232072C Offset: 0x232072C VA: 0x232072C
	private static void AutoBindGameObject(object targetObject, GameObject rootObj, List<UIVariableBindHelper.GameObjectBindData> bind) { }

	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(PropertyInfo prop) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EA89C Offset: 0x79EA89C VA: 0x79EA89C
	|-UIVariableBindHelper.GetCustomAttribute<object>
	*/

	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(FieldInfo prop) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EA4DC Offset: 0x79EA4DC VA: 0x79EA4DC
	|-UIVariableBindHelper.GetCustomAttribute<object>
	*/

	// RVA: -1 Offset: -1
	public static T GetCustomAttribute<T>(MethodInfo prop) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EA6BC Offset: 0x79EA6BC VA: 0x79EA6BC
	|-UIVariableBindHelper.GetCustomAttribute<object>
	*/

	// RVA: 0x2320B84 Offset: 0x2320B84 VA: 0x2320B84
	private static void GenerateAutoBind(UIVariableBindHelper.AutoBindForClass autoBind, Type t) { }

	// RVA: 0x2320584 Offset: 0x2320584 VA: 0x2320584
	private static UIVariableBindHelper.AutoBindForClass GenerateAutoBind(Type t, Type baseClass) { }

	// RVA: 0x2321704 Offset: 0x2321704 VA: 0x2321704
	public void .ctor() { }

	// RVA: 0x232170C Offset: 0x232170C VA: 0x232170C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VarBindData // TypeDefIndex: 2501
{

	// Fields
	public string m_varName; // 0x10
	public PropertyInfo m_prop; // 0x18
	public FieldInfo m_field; // 0x20

	// Methods

	// RVA: 0x232160C Offset: 0x232160C VA: 0x232160C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventBindData // TypeDefIndex: 2502
{

	// Fields
	public string m_eventName; // 0x10
	public MethodInfo m_method; // 0x18

	// Methods

	// RVA: 0x232161C Offset: 0x232161C VA: 0x232161C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GameObjectBindData // TypeDefIndex: 2503
{

	// Fields
	public string m_varName; // 0x10
	public PropertyInfo m_prop; // 0x18
	public FieldInfo m_field; // 0x20

	// Methods

	// RVA: 0x2321614 Offset: 0x2321614 VA: 0x2321614
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AutoBindForClass // TypeDefIndex: 2504
{

	// Fields
	public List<UIVariableBindHelper.VarBindData> m_bindVar; // 0x10
	public List<UIVariableBindHelper.EventBindData> m_bindEvent; // 0x18
	public List<UIVariableBindHelper.GameObjectBindData> m_bindGameObject; // 0x20

	// Methods

	// RVA: 0x2321624 Offset: 0x2321624 VA: 0x2321624
	public void .ctor() { }
}
