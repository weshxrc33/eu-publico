// Dll : System.dll
// Namespace: System.Diagnostics
public class Stopwatch // TypeDefIndex: 43225
{

	// Fields
	public static readonly long Frequency; // 0x0
	public static readonly bool IsHighResolution; // 0x8
	private long elapsed; // 0x10
	private long started; // 0x18
	private bool is_running; // 0x20

	// Properties
	public TimeSpan Elapsed { get; }
	public long ElapsedMilliseconds { get; }
	public long ElapsedTicks { get; }

	// Methods

	// RVA: 0x8CB0B2C Offset: 0x8CB0B2C VA: 0x8CB0B2C
	public static long GetTimestamp() { }

	// RVA: 0x8CB0B30 Offset: 0x8CB0B30 VA: 0x8CB0B30
	public static Stopwatch StartNew() { }

	// RVA: 0x8CB0BFC Offset: 0x8CB0BFC VA: 0x8CB0BFC
	public void .ctor() { }

	// RVA: 0x8CB0C84 Offset: 0x8CB0C84 VA: 0x8CB0C84
	public TimeSpan get_Elapsed() { }

	// RVA: 0x8CB0EC8 Offset: 0x8CB0EC8 VA: 0x8CB0EC8
	public long get_ElapsedMilliseconds() { }

	// RVA: 0x8CB0E4C Offset: 0x8CB0E4C VA: 0x8CB0E4C
	public long get_ElapsedTicks() { }

	// RVA: 0x8CB1078 Offset: 0x8CB1078 VA: 0x8CB1078
	public void Reset() { }

	// RVA: 0x8CB0C04 Offset: 0x8CB0C04 VA: 0x8CB0C04
	public void Start() { }

	// RVA: 0x8CB1084 Offset: 0x8CB1084 VA: 0x8CB1084
	public void Stop() { }

	// RVA: 0x8CB111C Offset: 0x8CB111C VA: 0x8CB111C
	public void Restart() { }

	// RVA: 0x8CB1188 Offset: 0x8CB1188 VA: 0x8CB1188
	private static void .cctor() { }
}
