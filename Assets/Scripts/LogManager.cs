using UnityEngine;

public class LogManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
#if PRODUCTION_BUILD
        Debug.unityLogger.logHandler = new SilentLogger();
#endif
    }

}

public class SilentLogger : ILogHandler
{
    public void LogFormat(LogType logType, Object context, string format, params object[] args) { }
    public void LogException(System.Exception exception, Object context) { }
}

