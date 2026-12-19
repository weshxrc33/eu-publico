// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[ComVisible(true)]
public sealed class SerializationInfo // TypeDefIndex: 40763
{

	// Fields
	private const int defaultSize = 4;
	private const string s_mscorlibAssemblySimpleName = "mscorlib";
	private const string s_mscorlibFileName = "mscorlib.dll";
	internal string[] m_members; // 0x10
	internal object[] m_data; // 0x18
	internal Type[] m_types; // 0x20
	private Dictionary<string, int> m_nameToIndex; // 0x28
	internal int m_currMember; // 0x30
	internal IFormatterConverter m_converter; // 0x38
	private string m_fullTypeName; // 0x40
	private string m_assemName; // 0x48
	private Type objectType; // 0x50
	private bool isFullTypeNameSetExplicit; // 0x58
	private bool isAssemblyNameSetExplicit; // 0x59
	private bool requireSameTokenInPartialTrust; // 0x5A

	// Properties
	public string FullTypeName { get; }
	public string AssemblyName { get; }
	public int MemberCount { get; }
	public Type ObjectType { get; }
	public bool IsFullTypeNameSetExplicit { get; }
	public bool IsAssemblyNameSetExplicit { get; }

	// Methods

	[CLSCompliant(false)]
	// RVA: 0x8A397EC Offset: 0x8A397EC VA: 0x8A397EC
	public void .ctor(Type type, IFormatterConverter converter) { }

	[CLSCompliant(false)]
	// RVA: 0x8A397F4 Offset: 0x8A397F4 VA: 0x8A397F4
	public void .ctor(Type type, IFormatterConverter converter, bool requireSameTokenInPartialTrust) { }

	// RVA: 0x8A39A74 Offset: 0x8A39A74 VA: 0x8A39A74
	public string get_FullTypeName() { }

	// RVA: 0x8A39A7C Offset: 0x8A39A7C VA: 0x8A39A7C
	public string get_AssemblyName() { }

	// RVA: 0x8A38980 Offset: 0x8A38980 VA: 0x8A38980
	public void SetType(Type type) { }

	// RVA: 0x8A39A88 Offset: 0x8A39A88 VA: 0x8A39A88
	private static bool Compare(byte[] a, byte[] b) { }

	// RVA: 0x8A39A84 Offset: 0x8A39A84 VA: 0x8A39A84
	internal static void DemandForUnsafeAssemblyNameAssignments(string originalAssemblyName, string newAssemblyName) { }

	// RVA: 0x8A39AF4 Offset: 0x8A39AF4 VA: 0x8A39AF4
	internal static bool IsAssemblyNameAssignmentSafe(string originalAssemblyName, string newAssemblyName) { }

	// RVA: 0x8A39C98 Offset: 0x8A39C98 VA: 0x8A39C98
	public int get_MemberCount() { }

	// RVA: 0x8A39CA0 Offset: 0x8A39CA0 VA: 0x8A39CA0
	public Type get_ObjectType() { }

	// RVA: 0x8A39CA8 Offset: 0x8A39CA8 VA: 0x8A39CA8
	public bool get_IsFullTypeNameSetExplicit() { }

	// RVA: 0x8A39CB0 Offset: 0x8A39CB0 VA: 0x8A39CB0
	public bool get_IsAssemblyNameSetExplicit() { }

	// RVA: 0x8A39CB8 Offset: 0x8A39CB8 VA: 0x8A39CB8
	public SerializationInfoEnumerator GetEnumerator() { }

	// RVA: 0x8A39D40 Offset: 0x8A39D40 VA: 0x8A39D40
	private void ExpandArrays() { }

	// RVA: 0x8A388F8 Offset: 0x8A388F8 VA: 0x8A388F8
	public void AddValue(string name, object value, Type type) { }

	// RVA: 0x8A3A064 Offset: 0x8A3A064 VA: 0x8A3A064
	public void AddValue(string name, object value) { }

	// RVA: 0x8A3A12C Offset: 0x8A3A12C VA: 0x8A3A12C
	public void AddValue(string name, bool value) { }

	// RVA: 0x8A3A208 Offset: 0x8A3A208 VA: 0x8A3A208
	public void AddValue(string name, byte value) { }

	// RVA: 0x8A3A2E4 Offset: 0x8A3A2E4 VA: 0x8A3A2E4
	public void AddValue(string name, short value) { }

	// RVA: 0x8A3A3C0 Offset: 0x8A3A3C0 VA: 0x8A3A3C0
	public void AddValue(string name, int value) { }

	// RVA: 0x8A3A49C Offset: 0x8A3A49C VA: 0x8A3A49C
	public void AddValue(string name, long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8A3A578 Offset: 0x8A3A578 VA: 0x8A3A578
	public void AddValue(string name, ulong value) { }

	// RVA: 0x8A3A654 Offset: 0x8A3A654 VA: 0x8A3A654
	public void AddValue(string name, float value) { }

	// RVA: 0x8A3A730 Offset: 0x8A3A730 VA: 0x8A3A730
	public void AddValue(string name, DateTime value) { }

	// RVA: 0x8A39E88 Offset: 0x8A39E88 VA: 0x8A39E88
	internal void AddValueInternal(string name, object value, Type type) { }

	// RVA: 0x8A351B8 Offset: 0x8A351B8 VA: 0x8A351B8
	internal void UpdateValue(string name, object value, Type type) { }

	// RVA: 0x8A3A80C Offset: 0x8A3A80C VA: 0x8A3A80C
	private int FindElement(string name) { }

	// RVA: 0x8A3A8DC Offset: 0x8A3A8DC VA: 0x8A3A8DC
	private object GetElement(string name, out Type foundType) { }

	[ComVisible(true)]
	// RVA: 0x8A3A9F4 Offset: 0x8A3A9F4 VA: 0x8A3A9F4
	private object GetElementNoThrow(string name, out Type foundType) { }

	// RVA: 0x8A3850C Offset: 0x8A3850C VA: 0x8A3850C
	public object GetValue(string name, Type type) { }

	[ComVisible(true)]
	// RVA: 0x8A383C4 Offset: 0x8A383C4 VA: 0x8A383C4
	internal object GetValueNoThrow(string name, Type type) { }

	// RVA: 0x8A3AAA0 Offset: 0x8A3AAA0 VA: 0x8A3AAA0
	public bool GetBoolean(string name) { }

	// RVA: 0x8A3AC40 Offset: 0x8A3AC40 VA: 0x8A3AC40
	public int GetInt32(string name) { }

	// RVA: 0x8A3ADF0 Offset: 0x8A3ADF0 VA: 0x8A3ADF0
	public long GetInt64(string name) { }

	// RVA: 0x8A3AFA0 Offset: 0x8A3AFA0 VA: 0x8A3AFA0
	public float GetSingle(string name) { }

	// RVA: 0x8A3B150 Offset: 0x8A3B150 VA: 0x8A3B150
	public string GetString(string name) { }
}
