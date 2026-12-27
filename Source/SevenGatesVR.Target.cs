using UnrealBuildTool;
using System.Collections.Generic;

public class SevenGatesVRTarget : TargetRules
{
	public SevenGatesVRTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Game;
		DefaultBuildSettings = BuildSettingsVersion.V5;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		ExtraModuleNames.Add("SevenGatesVR");
	}
}
