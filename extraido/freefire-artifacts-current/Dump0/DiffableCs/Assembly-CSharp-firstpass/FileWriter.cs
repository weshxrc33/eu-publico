// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class FileWriter : MonoBehaviour // TypeDefIndex: 41486
{

	// Fields
	private static FileWriter m_Instance; // 0x0
	private Dictionary<string, StreamWriter> cache; // 0x20

	// Properties
	public static FileWriter instance { get; }

	// Methods

	// RVA: 0x13B3EB8 Offset: 0x13B3EB8 VA: 0x13B3EB8
	public static FileWriter get_instance() { }

	// RVA: 0x13B4244 Offset: 0x13B4244 VA: 0x13B4244
	private void Awake() { }

	// RVA: 0x13B4320 Offset: 0x13B4320 VA: 0x13B4320
	private StreamWriter GetStreamWriter(string path) { }

	// RVA: 0x13B4468 Offset: 0x13B4468 VA: 0x13B4468
	public void Write(string path, string content, bool withCallStack = false) { }

	// RVA: 0x13B45FC Offset: 0x13B45FC VA: 0x13B45FC
	public static string GetLogWithCallstack(string message) { }

	// RVA: 0x13B495C Offset: 0x13B495C VA: 0x13B495C
	private void OnDestroy() { }

	// RVA: 0x13B4B38 Offset: 0x13B4B38 VA: 0x13B4B38
	private void OnApplicationQuit() { }

	// RVA: 0x13B4B88 Offset: 0x13B4B88 VA: 0x13B4B88
	public void .ctor() { }
}
