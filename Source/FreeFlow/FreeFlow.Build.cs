// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class FreeFlow : ModuleRules
{
	public FreeFlow(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"FreeFlow",
			"FreeFlow/Variant_Platforming",
			"FreeFlow/Variant_Platforming/Animation",
			"FreeFlow/Variant_Combat",
			"FreeFlow/Variant_Combat/AI",
			"FreeFlow/Variant_Combat/Animation",
			"FreeFlow/Variant_Combat/Gameplay",
			"FreeFlow/Variant_Combat/Interfaces",
			"FreeFlow/Variant_Combat/UI",
			"FreeFlow/Variant_SideScrolling",
			"FreeFlow/Variant_SideScrolling/AI",
			"FreeFlow/Variant_SideScrolling/Gameplay",
			"FreeFlow/Variant_SideScrolling/Interfaces",
			"FreeFlow/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
