// Dll : Assembly-CSharp.dll
// Namespace: SimpleJSON
[DefaultMember("Item")]
public abstract class JSONNode // TypeDefIndex: 917
{

	// Fields
	public static bool forceASCII; // 0x0
	[ThreadStatic]
	private static StringBuilder m_EscapeBuilder; // 0x0

	// Properties
	public abstract JSONNodeType Tag { get; }
	public virtual JSONNode Item { get; set; }
	public virtual JSONNode Item { get; set; }
	public virtual string Value { get; set; }
	public virtual int Count { get; }
	public virtual bool IsNumber { get; }
	public virtual bool IsString { get; }
	public virtual bool IsBoolean { get; }
	public virtual bool IsNull { get; }
	public virtual bool IsArray { get; }
	public virtual bool IsObject { get; }
	public virtual bool Inline { get; set; }
	public virtual IEnumerable<JSONNode> Children { get; }
	public IEnumerable<JSONNode> DeepChildren { get; }
	public IEnumerable<KeyValuePair<string, JSONNode>> Linq { get; }
	public JSONNode.KeyEnumerator Keys { get; }
	public JSONNode.ValueEnumerator Values { get; }
	public virtual double AsDouble { get; set; }
	public virtual int AsInt { get; set; }
	public virtual float AsFloat { get; set; }
	public virtual bool AsBool { get; set; }
	public virtual JSONArray AsArray { get; }
	public virtual JSONObject AsObject { get; }
	internal static StringBuilder EscapeBuilder { get; }

	// Methods

	//  Slot: 4
	public abstract JSONNodeType get_Tag();

	// RVA: 0x1589EF4 Offset: 0x1589EF4 VA: 0x1589EF4 Slot: 5
	public virtual JSONNode get_Item(int aIndex) { }

	// RVA: 0x1589EFC Offset: 0x1589EFC VA: 0x1589EFC Slot: 6
	public virtual void set_Item(int aIndex, JSONNode value) { }

	// RVA: 0x1589F00 Offset: 0x1589F00 VA: 0x1589F00 Slot: 7
	public virtual JSONNode get_Item(string aKey) { }

	// RVA: 0x1589F08 Offset: 0x1589F08 VA: 0x1589F08 Slot: 8
	public virtual void set_Item(string aKey, JSONNode value) { }

	// RVA: 0x1589F0C Offset: 0x1589F0C VA: 0x1589F0C Slot: 9
	public virtual string get_Value() { }

	// RVA: 0x1589F50 Offset: 0x1589F50 VA: 0x1589F50 Slot: 10
	public virtual void set_Value(string value) { }

	// RVA: 0x1589F54 Offset: 0x1589F54 VA: 0x1589F54 Slot: 11
	public virtual int get_Count() { }

	// RVA: 0x1589F5C Offset: 0x1589F5C VA: 0x1589F5C Slot: 12
	public virtual bool get_IsNumber() { }

	// RVA: 0x1589F64 Offset: 0x1589F64 VA: 0x1589F64 Slot: 13
	public virtual bool get_IsString() { }

	// RVA: 0x1589F6C Offset: 0x1589F6C VA: 0x1589F6C Slot: 14
	public virtual bool get_IsBoolean() { }

	// RVA: 0x1589F74 Offset: 0x1589F74 VA: 0x1589F74 Slot: 15
	public virtual bool get_IsNull() { }

	// RVA: 0x1589F7C Offset: 0x1589F7C VA: 0x1589F7C Slot: 16
	public virtual bool get_IsArray() { }

	// RVA: 0x1589F84 Offset: 0x1589F84 VA: 0x1589F84 Slot: 17
	public virtual bool get_IsObject() { }

	// RVA: 0x1589F8C Offset: 0x1589F8C VA: 0x1589F8C Slot: 18
	public virtual bool get_Inline() { }

	// RVA: 0x1589F94 Offset: 0x1589F94 VA: 0x1589F94 Slot: 19
	public virtual void set_Inline(bool value) { }

	// RVA: 0x1589F98 Offset: 0x1589F98 VA: 0x1589F98 Slot: 20
	public virtual void Add(string aKey, JSONNode aItem) { }

	// RVA: 0x1589F9C Offset: 0x1589F9C VA: 0x1589F9C Slot: 21
	public virtual void Add(JSONNode aItem) { }

	// RVA: 0x158A010 Offset: 0x158A010 VA: 0x158A010 Slot: 22
	public virtual JSONNode Remove(string aKey) { }

	// RVA: 0x158A018 Offset: 0x158A018 VA: 0x158A018 Slot: 23
	public virtual JSONNode Remove(int aIndex) { }

	// RVA: 0x158A020 Offset: 0x158A020 VA: 0x158A020 Slot: 24
	public virtual JSONNode Remove(JSONNode aNode) { }

	[IteratorStateMachine]
	// RVA: 0x158A028 Offset: 0x158A028 VA: 0x158A028 Slot: 25
	public virtual IEnumerable<JSONNode> get_Children() { }

	[IteratorStateMachine]
	// RVA: 0x158A0CC Offset: 0x158A0CC VA: 0x158A0CC
	public IEnumerable<JSONNode> get_DeepChildren() { }

	// RVA: 0x158A18C Offset: 0x158A18C VA: 0x158A18C Slot: 3
	public override string ToString() { }

	// RVA: 0x158A234 Offset: 0x158A234 VA: 0x158A234 Slot: 26
	public virtual string ToString(int aIndent) { }

	//  Slot: 27
	internal abstract void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode);

	//  Slot: 28
	public abstract JSONNode.Enumerator GetEnumerator();

	// RVA: 0x158A2E0 Offset: 0x158A2E0 VA: 0x158A2E0
	public IEnumerable<KeyValuePair<string, JSONNode>> get_Linq() { }

	// RVA: 0x158A400 Offset: 0x158A400 VA: 0x158A400
	public JSONNode.KeyEnumerator get_Keys() { }

	// RVA: 0x158A474 Offset: 0x158A474 VA: 0x158A474
	public JSONNode.ValueEnumerator get_Values() { }

	// RVA: 0x158A4E8 Offset: 0x158A4E8 VA: 0x158A4E8 Slot: 29
	public virtual double get_AsDouble() { }

	// RVA: 0x158A544 Offset: 0x158A544 VA: 0x158A544 Slot: 30
	public virtual void set_AsDouble(double value) { }

	// RVA: 0x158A598 Offset: 0x158A598 VA: 0x158A598 Slot: 31
	public virtual int get_AsInt() { }

	// RVA: 0x158A5E8 Offset: 0x158A5E8 VA: 0x158A5E8 Slot: 32
	public virtual void set_AsInt(int value) { }

	// RVA: 0x158A62C Offset: 0x158A62C VA: 0x158A62C Slot: 33
	public virtual float get_AsFloat() { }

	// RVA: 0x158A668 Offset: 0x158A668 VA: 0x158A668 Slot: 34
	public virtual void set_AsFloat(float value) { }

	// RVA: 0x158A6AC Offset: 0x158A6AC VA: 0x158A6AC Slot: 35
	public virtual bool get_AsBool() { }

	// RVA: 0x158A79C Offset: 0x158A79C VA: 0x158A79C Slot: 36
	public virtual void set_AsBool(bool value) { }

	// RVA: 0x158A82C Offset: 0x158A82C VA: 0x158A82C Slot: 37
	public virtual JSONArray get_AsArray() { }

	// RVA: 0x158A8B0 Offset: 0x158A8B0 VA: 0x158A8B0 Slot: 38
	public virtual JSONObject get_AsObject() { }

	// RVA: 0x158A934 Offset: 0x158A934 VA: 0x158A934
	public static JSONNode op_Implicit(string s) { }

	// RVA: 0x158A9DC Offset: 0x158A9DC VA: 0x158A9DC
	public static string op_Implicit(JSONNode d) { }

	// RVA: 0x158ABC4 Offset: 0x158ABC4 VA: 0x158ABC4
	public static JSONNode op_Implicit(double n) { }

	// RVA: 0x158AC60 Offset: 0x158AC60 VA: 0x158AC60
	public static double op_Implicit(JSONNode d) { }

	// RVA: 0x158ACB8 Offset: 0x158ACB8 VA: 0x158ACB8
	public static JSONNode op_Implicit(float n) { }

	// RVA: 0x158AD24 Offset: 0x158AD24 VA: 0x158AD24
	public static float op_Implicit(JSONNode d) { }

	// RVA: 0x158AD7C Offset: 0x158AD7C VA: 0x158AD7C
	public static JSONNode op_Implicit(int n) { }

	// RVA: 0x158ADF0 Offset: 0x158ADF0 VA: 0x158ADF0
	public static int op_Implicit(JSONNode d) { }

	// RVA: 0x158AE48 Offset: 0x158AE48 VA: 0x158AE48
	public static JSONNode op_Implicit(bool b) { }

	// RVA: 0x158AEDC Offset: 0x158AEDC VA: 0x158AEDC
	public static bool op_Implicit(JSONNode d) { }

	// RVA: 0x158AF34 Offset: 0x158AF34 VA: 0x158AF34
	public static JSONNode op_Implicit(KeyValuePair<string, JSONNode> aKeyValue) { }

	// RVA: 0x158AA30 Offset: 0x158AA30 VA: 0x158AA30
	public static bool op_Equality(JSONNode a, object b) { }

	// RVA: 0x158AF74 Offset: 0x158AF74 VA: 0x158AF74
	public static bool op_Inequality(JSONNode a, object b) { }

	// RVA: 0x158AF8C Offset: 0x158AF8C VA: 0x158AF8C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x158AF98 Offset: 0x158AF98 VA: 0x158AF98 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x158AFA0 Offset: 0x158AFA0 VA: 0x158AFA0
	internal static StringBuilder get_EscapeBuilder() { }

	// RVA: 0x158B068 Offset: 0x158B068 VA: 0x158B068
	internal static string Escape(string aText) { }

	// RVA: 0x158B350 Offset: 0x158B350 VA: 0x158B350
	private static void ParseElement(JSONNode ctx, string token, string tokenName, bool quoted) { }

	// RVA: 0x158B64C Offset: 0x158B64C VA: 0x158B64C
	public static JSONNode Parse(string aJSON) { }

	// RVA: 0x158BE7C Offset: 0x158BE7C VA: 0x158BE7C
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct Enumerator // TypeDefIndex: 911
{

	// Fields
	private JSONNode.Enumerator.Type type; // 0x0
	private Dictionary.Enumerator<string, JSONNode> m_Object; // 0x8
	private List.Enumerator<JSONNode> m_Array; // 0x30

	// Properties
	public bool IsValid { get; }
	public KeyValuePair<string, JSONNode> Current { get; }

	// Methods

	// RVA: 0x158BEC0 Offset: 0x158BEC0 VA: 0x158BEC0
	public bool get_IsValid() { }

	// RVA: 0x158BEE0 Offset: 0x158BEE0 VA: 0x158BEE0
	public void .ctor(List.Enumerator<JSONNode> aArrayEnum) { }

	// RVA: 0x158BF50 Offset: 0x158BF50 VA: 0x158BF50
	public void .ctor(Dictionary.Enumerator<string, JSONNode> aDictEnum) { }

	// RVA: 0x158BFF8 Offset: 0x158BFF8 VA: 0x158BFF8
	public KeyValuePair<string, JSONNode> get_Current() { }

	// RVA: 0x158C110 Offset: 0x158C110 VA: 0x158C110
	public bool MoveNext() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Type // TypeDefIndex: 910
{

	// Fields
	public int value__; // 0x0
	public const JSONNode.Enumerator.Type None = 0;
	public const JSONNode.Enumerator.Type Array = 1;
	public const JSONNode.Enumerator.Type Object = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ValueEnumerator // TypeDefIndex: 912
{

	// Fields
	private JSONNode.Enumerator m_Enumerator; // 0x0

	// Properties
	public JSONNode Current { get; }

	// Methods

	// RVA: 0x158C27C Offset: 0x158C27C VA: 0x158C27C
	public void .ctor(List.Enumerator<JSONNode> aArrayEnum) { }

	// RVA: 0x158C388 Offset: 0x158C388 VA: 0x158C388
	public void .ctor(Dictionary.Enumerator<string, JSONNode> aDictEnum) { }

	// RVA: 0x158C498 Offset: 0x158C498 VA: 0x158C498
	public void .ctor(JSONNode.Enumerator aEnumerator) { }

	// RVA: 0x158C4F4 Offset: 0x158C4F4 VA: 0x158C4F4
	public JSONNode get_Current() { }

	// RVA: 0x158C588 Offset: 0x158C588 VA: 0x158C588
	public bool MoveNext() { }

	// RVA: 0x158C6B8 Offset: 0x158C6B8 VA: 0x158C6B8
	public JSONNode.ValueEnumerator GetEnumerator() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct KeyEnumerator // TypeDefIndex: 913
{

	// Fields
	private JSONNode.Enumerator m_Enumerator; // 0x0

	// Properties
	public JSONNode Current { get; }

	// Methods

	// RVA: 0x158C72C Offset: 0x158C72C VA: 0x158C72C
	public void .ctor(List.Enumerator<JSONNode> aArrayEnum) { }

	// RVA: 0x158C838 Offset: 0x158C838 VA: 0x158C838
	public void .ctor(Dictionary.Enumerator<string, JSONNode> aDictEnum) { }

	// RVA: 0x158C948 Offset: 0x158C948 VA: 0x158C948
	public void .ctor(JSONNode.Enumerator aEnumerator) { }

	// RVA: 0x158C9A4 Offset: 0x158C9A4 VA: 0x158C9A4
	public JSONNode get_Current() { }

	// RVA: 0x158CAE8 Offset: 0x158CAE8 VA: 0x158CAE8
	public bool MoveNext() { }

	// RVA: 0x158CC18 Offset: 0x158CC18 VA: 0x158CC18
	public JSONNode.KeyEnumerator GetEnumerator() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LinqEnumerator : IEnumerator<KeyValuePair<string, JSONNode>>, IEnumerator, IDisposable, IEnumerable<KeyValuePair<string, JSONNode>>, IEnumerable // TypeDefIndex: 914
{

	// Fields
	private JSONNode m_Node; // 0x10
	private JSONNode.Enumerator m_Enumerator; // 0x18

	// Properties
	public KeyValuePair<string, JSONNode> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x158A344 Offset: 0x158A344 VA: 0x158A344
	internal void .ctor(JSONNode aNode) { }

	// RVA: 0x158CC50 Offset: 0x158CC50 VA: 0x158CC50 Slot: 4
	public KeyValuePair<string, JSONNode> get_Current() { }

	// RVA: 0x158CC58 Offset: 0x158CC58 VA: 0x158CC58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x158CCC4 Offset: 0x158CCC4 VA: 0x158CCC4 Slot: 6
	public bool MoveNext() { }

	// RVA: 0x158CD5C Offset: 0x158CD5C VA: 0x158CD5C Slot: 5
	public void Dispose() { }

	// RVA: 0x158CDA0 Offset: 0x158CDA0 VA: 0x158CDA0 Slot: 9
	public IEnumerator<KeyValuePair<string, JSONNode>> GetEnumerator() { }

	// RVA: 0x158CE08 Offset: 0x158CE08 VA: 0x158CE08 Slot: 8
	public void Reset() { }

	// RVA: 0x158CE9C Offset: 0x158CE9C VA: 0x158CE9C Slot: 10
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_Children>d__39 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable // TypeDefIndex: 915
{

	// Fields
	private int <>1__state; // 0x10
	private JSONNode <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20

	// Properties
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x158A094 Offset: 0x158A094 VA: 0x158A094
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x158CF04 Offset: 0x158CF04 VA: 0x158CF04 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x158CF08 Offset: 0x158CF08 VA: 0x158CF08 Slot: 8
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x158CF28 Offset: 0x158CF28 VA: 0x158CF28 Slot: 6
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x158CF30 Offset: 0x158CF30 VA: 0x158CF30 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x158CF70 Offset: 0x158CF70 VA: 0x158CF70 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x158CF78 Offset: 0x158CF78 VA: 0x158CF78 Slot: 4
	private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x158D018 Offset: 0x158D018 VA: 0x158D018 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <get_DeepChildren>d__41 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable // TypeDefIndex: 916
{

	// Fields
	private int <>1__state; // 0x10
	private JSONNode <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public JSONNode <>4__this; // 0x28
	private IEnumerator<JSONNode> <>7__wrap1; // 0x30
	private IEnumerator<JSONNode> <>7__wrap2; // 0x38

	// Properties
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x158A154 Offset: 0x158A154 VA: 0x158A154
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x158D0B8 Offset: 0x158D0B8 VA: 0x158D0B8 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x158D394 Offset: 0x158D394 VA: 0x158D394 Slot: 8
	private bool MoveNext() { }

	// RVA: 0x158DAB8 Offset: 0x158DAB8 VA: 0x158DAB8
	private void <>m__Finally1() { }

	// RVA: 0x158D9D8 Offset: 0x158D9D8 VA: 0x158D9D8
	private void <>m__Finally2() { }

	[DebuggerHidden]
	// RVA: 0x158DBCC Offset: 0x158DBCC VA: 0x158DBCC Slot: 6
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x158DBD4 Offset: 0x158DBD4 VA: 0x158DBD4 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x158DC14 Offset: 0x158DC14 VA: 0x158DC14 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x158DC1C Offset: 0x158DC1C VA: 0x158DC1C Slot: 4
	private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x158DCD0 Offset: 0x158DCD0 VA: 0x158DCD0 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
