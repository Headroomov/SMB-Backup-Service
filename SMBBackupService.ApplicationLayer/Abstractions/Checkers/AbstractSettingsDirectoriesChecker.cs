using System;
using System.Collections.Generic;
using System.Text;

namespace SMBBackupService.ApplicationLayer.Abstractions.Checkers;

public abstract class AbstractSettingsDirectoriesChecker
{
    public abstract bool IsValid { get; protected set; }
}
