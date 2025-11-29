using System;
using System.Collections.Generic;
using System.Text;
using SMBBackupService.ApplicationLayer.Logs.Entities.Enums;

namespace SMBBackupService.ApplicationLayer.Models.Logging;

public sealed class ClassLogger<TClass> where TClass : class
{
    public readonly Logger Logger;
    public readonly string CallClassName;

    public ClassLogger(Logger logger)
    {
        Logger = logger;
        CallClassName = typeof(TClass).Name;
    }

    public void WriteMessage(string callMethodName, LogLevel logLevel, string message) => Logger.WriteMessage(callClassName: CallClassName,
                                                                                                               callMethodName: callMethodName, 
                                                                                                               logLevel: logLevel, 
                                                                                                               message: message);
}
