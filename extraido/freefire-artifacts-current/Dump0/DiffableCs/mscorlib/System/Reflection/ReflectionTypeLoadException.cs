// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public sealed class ReflectionTypeLoadException : SystemException, ISerializable // TypeDefIndex: 41029
{

	// Fields
	[CompilerGenerated]
	private readonly Type[] <Types>k__BackingField; // 0x90
	[CompilerGenerated]
	private readonly Exception[] <LoaderExceptions>k__BackingField; // 0x98

	// Properties
	public Type[] Types { get; }
	public Exception[] LoaderExceptions { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x8A6F414 Offset: 0x8A6F414 VA: 0x8A6F414
	public void .ctor(Type[] classes, Exception[] exceptions) { }

	// RVA: 0x8A6F478 Offset: 0x8A6F478 VA: 0x8A6F478
	public void .ctor(Type[] classes, Exception[] exceptions, string message) { }

	// RVA: 0x8A6F4DC Offset: 0x8A6F4DC VA: 0x8A6F4DC
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A6F624 Offset: 0x8A6F624 VA: 0x8A6F624 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	// RVA: 0x8A6F758 Offset: 0x8A6F758 VA: 0x8A6F758
	public Type[] get_Types() { }

	[CompilerGenerated]
	// RVA: 0x8A6F760 Offset: 0x8A6F760 VA: 0x8A6F760
	public Exception[] get_LoaderExceptions() { }

	// RVA: 0x8A6F768 Offset: 0x8A6F768 VA: 0x8A6F768 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8A6F938 Offset: 0x8A6F938 VA: 0x8A6F938 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A6F770 Offset: 0x8A6F770 VA: 0x8A6F770
	private string CreateString(bool isMessage) { }
}
