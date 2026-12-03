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
			"FreeFlow/ThirdPersonTemplate",
			"FreeFlow/ThirdPersonTemplate/Variant_Platforming",
			"FreeFlow/ThirdPersonTemplate/Variant_Platforming/Animation",
			"FreeFlow/ThirdPersonTemplate/Variant_Combat",
			"FreeFlow/ThirdPersonTemplate/Variant_Combat/AI",
			"FreeFlow/ThirdPersonTemplate/Variant_Combat/Animation",
			"FreeFlow/ThirdPersonTemplate/Variant_Combat/Gameplay",
			"FreeFlow/ThirdPersonTemplate/Variant_Combat/Interfaces",
			"FreeFlow/ThirdPersonTemplate/Variant_Combat/UI",
			"FreeFlow/ThirdPersonTemplate/Variant_SideScrolling",
			"FreeFlow/ThirdPersonTemplate/Variant_SideScrolling/AI",
			"FreeFlow/ThirdPersonTemplate/Variant_SideScrolling/Gameplay",
			"FreeFlow/ThirdPersonTemplate/Variant_SideScrolling/Interfaces",
			"FreeFlow/ThirdPersonTemplate/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
