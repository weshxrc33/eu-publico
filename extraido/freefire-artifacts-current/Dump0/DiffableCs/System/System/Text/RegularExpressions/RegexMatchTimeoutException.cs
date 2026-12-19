// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[Serializable]
public class RegexMatchTimeoutException : TimeoutException, ISerializable // TypeDefIndex: 43214
{

	// Fields
	[CompilerGenerated]
	private readonly string <Input>k__BackingField; // 0x90
	[CompilerGenerated]
	private readonly string <Pattern>k__BackingField; // 0x98
	[CompilerGenerated]
	private readonly TimeSpan <MatchTimeout>k__BackingField; // 0xA0

	// Properties
	public string Input { get; }
	public string Pattern { get; }
	public TimeSpan MatchTimeout { get; }

	// Methods

	// RVA: 0x8CA4E5C Offset: 0x8CA4E5C VA: 0x8CA4E5C
	public void .ctor(string regexInput, string regexPattern, TimeSpan matchTimeout) { }

	// RVA: 0x8CA4F78 Offset: 0x8CA4F78 VA: 0x8CA4F78
	public void .ctor() { }

	// RVA: 0x8CA5030 Offset: 0x8CA5030 VA: 0x8CA5030
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8CA51B4 Offset: 0x8CA51B4 VA: 0x8CA51B4 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	// RVA: 0x8CA52BC Offset: 0x8CA52BC VA: 0x8CA52BC
	public string get_Input() { }

	[CompilerGenerated]
	// RVA: 0x8CA52C4 Offset: 0x8CA52C4 VA: 0x8CA52C4
	public string get_Pattern() { }

	[CompilerGenerated]
	// RVA: 0x8CA52CC Offset: 0x8CA52CC VA: 0x8CA52CC
	public TimeSpan get_MatchTimeout() { }
}
