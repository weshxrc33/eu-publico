// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public interface ILogger : ILogHandler // TypeDefIndex: 42361
{

	// Properties
	public abstract ILogHandler logHandler { get; }
	public abstract bool logEnabled { get; set; }
	public abstract LogType filterLogType { get; set; }

	// Methods

	//  Slot: 0
	public abstract ILogHandler get_logHandler();

	//  Slot: 1
	public abstract bool get_logEnabled();

	//  Slot: 2
	public abstract void set_logEnabled(bool value);

	//  Slot: 3
	public abstract LogType get_filterLogType();

	//  Slot: 4
	public abstract void set_filterLogType(LogType value);

	//  Slot: 5
	public abstract void Log(LogType logType, object message);

	//  Slot: 6
	public abstract void Log(LogType logType, object message, Object context);

	//  Slot: 7
	public abstract void LogError(string tag, object message);

	//  Slot: 8
	public abstract void LogFormat(LogType logType, string format, object[] args);
}
