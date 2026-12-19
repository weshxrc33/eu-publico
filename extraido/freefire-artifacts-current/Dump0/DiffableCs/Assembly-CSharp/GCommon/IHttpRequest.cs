// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IHttpRequest // TypeDefIndex: 39046
{

	// Properties
	public abstract HttpManager.Priority Priority { get; set; }
	public abstract string Cmd { get; set; }
	public abstract string LastHttpErrorMessage { get; }
	public abstract string LastHttpTransportErrorMessage { get; }
	public abstract HttpErrorCode LastHttpErrorCode { get; }
	public abstract bool IsDone { get; set; }

	// Methods

	//  Slot: 0
	public abstract HttpManager.Priority get_Priority();

	//  Slot: 1
	public abstract void set_Priority(HttpManager.Priority value);

	//  Slot: 2
	public abstract string get_Cmd();

	//  Slot: 3
	public abstract void set_Cmd(string value);

	//  Slot: 4
	public abstract string get_LastHttpErrorMessage();

	//  Slot: 5
	public abstract string get_LastHttpTransportErrorMessage();

	//  Slot: 6
	public abstract HttpErrorCode get_LastHttpErrorCode();

	//  Slot: 7
	public abstract bool get_IsDone();

	//  Slot: 8
	public abstract void set_IsDone(bool value);

	//  Slot: 9
	public abstract bool Start();

	//  Slot: 10
	public abstract bool Start(string token, string releaseVersion);

	//  Slot: 11
	public abstract bool IsStarted();

	//  Slot: 12
	public abstract bool IsExpired();

	//  Slot: 13
	public abstract bool IsFinished();

	//  Slot: 14
	public abstract bool IsUnauthorized();

	//  Slot: 15
	public abstract void OnUnauthorized();

	//  Slot: 16
	public abstract bool NeedNotify();

	//  Slot: 17
	public abstract bool RecordIfHasError();

	//  Slot: 18
	public abstract void Dispose();
}
