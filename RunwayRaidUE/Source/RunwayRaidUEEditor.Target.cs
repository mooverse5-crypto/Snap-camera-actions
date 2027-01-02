using UnrealBuildTool;
using System.Collections.Generic;

public class RunwayRaidUEEditorTarget : TargetRules
{
    public RunwayRaidUEEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.V5;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_5;
        ExtraModuleNames.Add("RunwayRaidUE");
    }
}
