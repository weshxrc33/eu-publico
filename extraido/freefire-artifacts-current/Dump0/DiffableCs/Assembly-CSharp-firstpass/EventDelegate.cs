// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class EventDelegate // TypeDefIndex: 41614
{

	// Fields
	[SerializeField]
	private MonoBehaviour mTarget; // 0x10
	[SerializeField]
	private string mMethodName; // 0x18
	[SerializeField]
	private EventDelegate.Parameter[] mParameters; // 0x20
	public bool oneShot; // 0x28
	private EventDelegate.Callback mCachedCallback; // 0x30
	private bool mRawDelegate; // 0x38
	private bool mCached; // 0x39
	private MethodInfo mMethod; // 0x40
	private ParameterInfo[] mParameterInfos; // 0x48
	private object[] mArgs; // 0x50
	private static int s_Hash; // 0x0

	// Properties
	public MonoBehaviour target { get; set; }
	public string methodName { get; set; }
	public EventDelegate.Parameter[] parameters { get; }
	public bool isValid { get; }
	public bool isEnabled { get; }

	// Methods

	// RVA: 0x14B259C Offset: 0x14B259C VA: 0x14B259C
	public MonoBehaviour get_target() { }

	// RVA: 0x14B25A4 Offset: 0x14B25A4 VA: 0x14B25A4
	public void set_target(MonoBehaviour value) { }

	// RVA: 0x14B2608 Offset: 0x14B2608 VA: 0x14B2608
	public string get_methodName() { }

	// RVA: 0x14B2610 Offset: 0x14B2610 VA: 0x14B2610
	public void set_methodName(string value) { }

	// RVA: 0x14B2674 Offset: 0x14B2674 VA: 0x14B2674
	public EventDelegate.Parameter[] get_parameters() { }

	// RVA: 0x14B2EF8 Offset: 0x14B2EF8 VA: 0x14B2EF8
	public bool get_isValid() { }

	// RVA: 0x14B2FD8 Offset: 0x14B2FD8 VA: 0x14B2FD8
	public bool get_isEnabled() { }

	// RVA: 0x14B3110 Offset: 0x14B3110 VA: 0x14B3110
	public void .ctor() { }

	// RVA: 0x14B3118 Offset: 0x14B3118 VA: 0x14B3118
	public void .ctor(EventDelegate.Callback call) { }

	// RVA: 0x14B33DC Offset: 0x14B33DC VA: 0x14B33DC
	public void .ctor(MonoBehaviour target, string methodName) { }

	// RVA: 0x14B3584 Offset: 0x14B3584 VA: 0x14B3584
	private static string GetMethodName(EventDelegate.Callback callback) { }

	// RVA: 0x14B35D0 Offset: 0x14B35D0 VA: 0x14B35D0
	private static bool IsValid(EventDelegate.Callback callback) { }

	// RVA: 0x14B35F8 Offset: 0x14B35F8 VA: 0x14B35F8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x14B3920 Offset: 0x14B3920 VA: 0x14B3920 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x14B3148 Offset: 0x14B3148 VA: 0x14B3148
	private void Set(EventDelegate.Callback call) { }

	// RVA: 0x14B34B4 Offset: 0x14B34B4 VA: 0x14B34B4
	public void Set(MonoBehaviour target, string methodName) { }

	// RVA: 0x14B26A4 Offset: 0x14B26A4 VA: 0x14B26A4
	private void Cache() { }

	// RVA: 0x14B3AC0 Offset: 0x14B3AC0 VA: 0x14B3AC0
	public bool Execute() { }

	// RVA: 0x14B399C Offset: 0x14B399C VA: 0x14B399C
	public void Clear() { }

	// RVA: 0x14B45A8 Offset: 0x14B45A8 VA: 0x14B45A8 Slot: 3
	public override string ToString() { }

	// RVA: 0x14AC4E4 Offset: 0x14AC4E4 VA: 0x14AC4E4
	public static void Execute(List<EventDelegate> list) { }

	// RVA: 0x14AC140 Offset: 0x14AC140 VA: 0x14AC140
	public static bool IsValid(List<EventDelegate> list) { }

	// RVA: 0x14B4740 Offset: 0x14B4740 VA: 0x14B4740
	public static EventDelegate Set(List<EventDelegate> list, EventDelegate.Callback callback) { }

	// RVA: 0x14B48A8 Offset: 0x14B48A8 VA: 0x14B48A8
	public static void Set(List<EventDelegate> list, EventDelegate del) { }

	// RVA: 0x14ADB6C Offset: 0x14ADB6C VA: 0x14ADB6C
	public static EventDelegate Add(List<EventDelegate> list, EventDelegate.Callback callback) { }

	// RVA: 0x14B49C4 Offset: 0x14B49C4 VA: 0x14B49C4
	public static EventDelegate Add(List<EventDelegate> list, EventDelegate.Callback callback, bool oneShot) { }

	// RVA: 0x14B4BA4 Offset: 0x14B4BA4 VA: 0x14B4BA4
	public static void Add(List<EventDelegate> list, EventDelegate ev) { }

	// RVA: 0x14B4C1C Offset: 0x14B4C1C VA: 0x14B4C1C
	public static void Add(List<EventDelegate> list, EventDelegate ev, bool oneShot) { }

	// RVA: 0x14B4F8C Offset: 0x14B4F8C VA: 0x14B4F8C
	public static bool Remove(List<EventDelegate> list, EventDelegate.Callback callback) { }

	// RVA: 0x14B5090 Offset: 0x14B5090 VA: 0x14B5090
	public static bool Remove(List<EventDelegate> list, EventDelegate ev) { }

	// RVA: 0x14B5194 Offset: 0x14B5194 VA: 0x14B5194
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Parameter // TypeDefIndex: 41612
{

	// Fields
	public Object obj; // 0x10
	public string field; // 0x18
	private object mValue; // 0x20
	public Type expectedType; // 0x28
	public bool cached; // 0x30
	public PropertyInfo propInfo; // 0x38
	public FieldInfo fieldInfo; // 0x40

	// Properties
	public object value { get; set; }
	public Type type { get; }

	// Methods

	// RVA: 0x14B3A28 Offset: 0x14B3A28 VA: 0x14B3A28
	public void .ctor() { }

	// RVA: 0x14B5218 Offset: 0x14B5218 VA: 0x14B5218
	public void .ctor(Object obj, string field) { }

	// RVA: 0x14B52E0 Offset: 0x14B52E0 VA: 0x14B52E0
	public void .ctor(object val) { }

	// RVA: 0x14B41D4 Offset: 0x14B41D4 VA: 0x14B41D4
	public object get_value() { }

	// RVA: 0x14B5394 Offset: 0x14B5394 VA: 0x14B5394
	public void set_value(object value) { }

	// RVA: 0x14B44AC Offset: 0x14B44AC VA: 0x14B44AC
	public Type get_type() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class Callback : MulticastDelegate // TypeDefIndex: 41613
{

	// Methods

	// RVA: 0x14ADACC Offset: 0x14ADACC VA: 0x14ADACC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14B53F4 Offset: 0x14B53F4 VA: 0x14B53F4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x14B5408 Offset: 0x14B5408 VA: 0x14B5408 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14B5460 Offset: 0x14B5460 VA: 0x14B5460 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
