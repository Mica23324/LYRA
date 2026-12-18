// Copyright Epic Games, Inc. All Rights Reserved.
// Use of this file is governed by the Unreal Engine End User License Agreement in LICENSE.txt (https://www.unrealengine.com/eula), unless a custom license from Epic governs your use.

using UnrealBuildTool;

// Lyra's web game: the plugins it never uses on the web stay out of the build. They are editor tools, tests, platform SDKs
// and services a browser can't use, and content features Lyra doesn't use. Every name was checked against the /Script/
// references in Lyra's assets, which is why ControlRig, IKRig, GameplayCameras, Synthesis, SmartObjects, StateTree,
// ContextualAnimation, MotionWarping, DatasmithContent, Cascade and the online plugins stay. Measured on the web
// (measured): LyraGame.wasm 258.6 -> 195.3 MB, peak renderer memory -533 MiB on the mobile tier and
// -371 MiB on desktop, ready 1.6-1.9 s sooner. Packaging skips the content of plugins the editor loads but this target
// doesn't build (WasmPlatform.Automation.cs)
public class LyraGameTarget_Wasm : LyraGameTarget
{
	public LyraGameTarget_Wasm(TargetInfo Target) : base(Target)
	{
		// UBT allows a target to disable plugins only in a unique build environment, so an installed engine (shared
		// environment) builds Lyra's web game with every plugin, as LyraGameTarget does there
		if (BuildEnvironment == TargetBuildEnvironment.Unique)
		{
			// The web build runs no automation tests: the engine test suites runtime modules pull in (MassEntityTestSuite,
			// AITestSuite) stay out
			bExcludeEngineTestModules = true;

			// Without this, about a third of these come back as other plugins' .uplugin dependencies
			// (e.g. Bridge -> MetaHumanSDK -> HairStrands, Metasound -> AudioWidgets)
			bDisabledPluginsOverrideDependencies = true;

			DisablePlugins.AddRange(new string[]
			{
				"ActorLayerUtilities", "ActorSequence", "AIAssistant", "AISupport", "AndroidPermission", "AnimationSharing",
				"AppleImageUtils", "ArchVisCharacter", "AssetTags", "AsyncMessageSystem", "AsyncMessageSystemTests", "AudioCapture",
				"AudioGameplay", "AudioGameplayVolume", "AudioInsightsRuntime", "AudioSynesthesia", "AudioWidgets",
				"AutomatedPerfTesting", "AutomationUtils", "Buoyancy", "CableComponent", "ChaosCaching", "ChaosCloth",
				"ChaosNiagara", "ChaosUserDataPT", "ChaosVD", "CharacterAI", "ChunkDownloader", "CommonConversation",
				"CompositeCore", "ComputeFramework", "ConsoleVariables", "ControlRigPhysics", "CQTest", "CQTestEnhancedInput",
				"CustomMeshComponent", "Dataflow", "DebugDraw", "DeformerGraph", "DumpGPUServices", "ExampleDeviceProfileSelector",
				"FacialAnimation", "Fracture", "GameplayBehaviors", "GameplayBehaviorSmartObjects", "GameplayInsights",
				"GameplayInteractions", "GeometryCache", "GeometryCollectionPlugin", "GeometryDataflow", "GeometryProcessing",
				"GeometryScripting", "GlobalConfigurationData", "HairStrands", "ImgMedia", "InputDebugging", "InterchangeAssets",
				"InterchangeAxfAssets", "Landmass", "LocalizableMessage", "LocationServicesBPLibrary", "MediaCompositing",
				"MediaPlate", "MeshModelingToolset", "MetaHumanSDK", "MobilePatchingUtils", "ModelContextProtocol",
				"ModelViewViewModel", "MP4Utilities", "Mutable", "MutableAssetUserData", "NamingTokens", "NavCorridor",
				"NiagaraSimCaching", "OodleNetwork", "Paper2D", "PCG", "PhysicsControl", "PlanarCut", "ProceduralMeshComponent",
				"RigLogic", "RuntimeTelemetry", "RuntimeTests",
				"Scribble", "SequencerScripting", "ShooterTests", "SkeletalMerging", "SlateIM", "SoundFields", "SoundUtilities",
				"SQLiteCore", "Takes", "TmvMedia", "ToolsetRegistry", "TraceUtilities", "TweeningUtils", "UdpMessaging",
				"UObjectPlugin", "Water", "WorldMetrics",
			});
		}
	}
}
