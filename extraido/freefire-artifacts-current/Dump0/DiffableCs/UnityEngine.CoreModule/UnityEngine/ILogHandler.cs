// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public interface ILogHandler // TypeDefIndex: 42362
{

	// Methods

	//  Slot: 0
	public abstract void LogFormat(LogType logType, Object context, string format, object[] args);

	//  Slot: 1
	public abstract void LogException(Exception exception, Object context);
}
