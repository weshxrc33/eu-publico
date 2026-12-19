// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
public class CultureNotFoundException : ArgumentException // TypeDefIndex: 41214
{

	// Fields
	private string _invalidCultureName; // 0x98
	private Nullable<int> _invalidCultureId; // 0xA0

	// Properties
	public virtual Nullable<int> InvalidCultureId { get; }
	public virtual string InvalidCultureName { get; }
	private static string DefaultMessage { get; }
	private string FormatedInvalidCultureId { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x8AEF830 Offset: 0x8AEF830 VA: 0x8AEF830
	public void .ctor() { }

	// RVA: 0x8AEF8D0 Offset: 0x8AEF8D0 VA: 0x8AEF8D0
	public void .ctor(string paramName, string message) { }

	// RVA: 0x8AEF8E4 Offset: 0x8AEF8E4 VA: 0x8AEF8E4
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AEFAE4 Offset: 0x8AEFAE4 VA: 0x8AEFAE4 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AEFC50 Offset: 0x8AEFC50 VA: 0x8AEFC50 Slot: 15
	public virtual Nullable<int> get_InvalidCultureId() { }

	// RVA: 0x8AEFC58 Offset: 0x8AEFC58 VA: 0x8AEFC58 Slot: 16
	public virtual string get_InvalidCultureName() { }

	// RVA: 0x8AEF88C Offset: 0x8AEF88C VA: 0x8AEF88C
	private static string get_DefaultMessage() { }

	// RVA: 0x8AEFC60 Offset: 0x8AEFC60 VA: 0x8AEFC60
	private string get_FormatedInvalidCultureId() { }

	// RVA: 0x8AEFDC0 Offset: 0x8AEFDC0 VA: 0x8AEFDC0 Slot: 5
	public override string get_Message() { }
}
