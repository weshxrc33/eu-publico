// Dll : Firebase.App.dll
// Namespace: Firebase
internal sealed class LogUtil : IDisposable // TypeDefIndex: 44184
{

	// Fields
	private static LogUtil _instance; // 0x0
	private static object InitializeLoggingLock; // 0x8
	private bool _disposed; // 0x10

	// Methods

	// RVA: 0x781F840 Offset: 0x781F840 VA: 0x781F840
	private static void .cctor() { }

	// RVA: 0x781FA60 Offset: 0x781FA60 VA: 0x781FA60
	public static void InitializeLogging() { }

	// RVA: 0x781FCD8 Offset: 0x781FCD8 VA: 0x781FCD8
	internal static PlatformLogLevel ConvertLogLevel(LogLevel logLevel) { }

	// RVA: 0x781FCE4 Offset: 0x781FCE4 VA: 0x781FCE4
	internal static void LogMessage(LogLevel logLevel, string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781F768 Offset: 0x781F768 VA: 0x781F768
	internal static void LogMessageFromCallback(LogLevel logLevel, string message) { }

	// RVA: 0x781F8F8 Offset: 0x781F8F8 VA: 0x781F8F8
	public void .ctor() { }

	// RVA: 0x781FFB4 Offset: 0x781FFB4 VA: 0x781FFB4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7820094 Offset: 0x7820094 VA: 0x7820094 Slot: 4
	public void Dispose() { }

	// RVA: 0x782005C Offset: 0x782005C VA: 0x782005C
	protected void Dispose(bool disposing) { }

	[CompilerGenerated]
	// RVA: 0x7820138 Offset: 0x7820138 VA: 0x7820138
	private void <.ctor>b__9_0(object sender, EventArgs e) { }
}

// Dll : Firebase.App.dll
// Namespace: 
internal sealed class LogMessageDelegate : MulticastDelegate // TypeDefIndex: 44183
{

	// Methods

	// RVA: 0x781FD9C Offset: 0x781FD9C VA: 0x781FD9C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7820224 Offset: 0x7820224 VA: 0x7820224 Slot: 13
	public virtual void Invoke(LogLevel log_level, string message);
}
