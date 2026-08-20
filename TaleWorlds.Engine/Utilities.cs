using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Xml;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000099 RID: 153
	public static class Utilities
	{
		// Token: 0x06000D3D RID: 3389 RVA: 0x0000F074 File Offset: 0x0000D274
		public static void ConstructMainThreadJob(Delegate function, params object[] parameters)
		{
			Utilities.MainThreadJob item = new Utilities.MainThreadJob(function, parameters);
			Utilities.jobs.Enqueue(item);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0000F094 File Offset: 0x0000D294
		public static void ConstructMainThreadJob(Semaphore semaphore, Delegate function, params object[] parameters)
		{
			Utilities.MainThreadJob item = new Utilities.MainThreadJob(semaphore, function, parameters);
			Utilities.jobs.Enqueue(item);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0000F0B8 File Offset: 0x0000D2B8
		public static void RunJobs()
		{
			Utilities.MainThreadJob mainThreadJob;
			while (Utilities.jobs.TryDequeue(out mainThreadJob))
			{
				mainThreadJob.Invoke();
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0000F0DB File Offset: 0x0000D2DB
		public static void WaitJobs()
		{
			while (!Utilities.jobs.IsEmpty)
			{
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0000F0E9 File Offset: 0x0000D2E9
		public static void OutputBenchmarkValuesToPerformanceReporter()
		{
			EngineApplicationInterface.IUtil.OutputBenchmarkValuesToPerformanceReporter();
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0000F0F5 File Offset: 0x0000D2F5
		public static void SetLoadingScreenPercentage(float value)
		{
			EngineApplicationInterface.IUtil.SetLoadingScreenPercentage(value);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0000F102 File Offset: 0x0000D302
		public static void SetFixedDt(bool enabled, float dt)
		{
			EngineApplicationInterface.IUtil.SetFixedDt(enabled, dt);
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0000F110 File Offset: 0x0000D310
		public static void SetBenchmarkStatus(int status, string def)
		{
			EngineApplicationInterface.IUtil.SetBenchmarkStatus(status, def);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0000F11E File Offset: 0x0000D31E
		public static int GetBenchmarkStatus()
		{
			return EngineApplicationInterface.IUtil.GetBenchmarkStatus();
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0000F12A File Offset: 0x0000D32A
		public static string GetApplicationMemoryStatistics()
		{
			return EngineApplicationInterface.IUtil.GetApplicationMemoryStatistics();
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0000F136 File Offset: 0x0000D336
		public static bool IsBenchmarkQuited()
		{
			return EngineApplicationInterface.IUtil.IsBenchmarkQuited();
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0000F142 File Offset: 0x0000D342
		public static string GetNativeMemoryStatistics()
		{
			return EngineApplicationInterface.IUtil.GetNativeMemoryStatistics();
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0000F14E File Offset: 0x0000D34E
		public static bool CommandLineArgumentExists(string str)
		{
			return EngineApplicationInterface.IUtil.CommandLineArgumentExists(str);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0000F15B File Offset: 0x0000D35B
		public static string GetConsoleHostMachine()
		{
			return EngineApplicationInterface.IUtil.GetConsoleHostMachine();
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0000F167 File Offset: 0x0000D367
		public static string ExportNavMeshFaceMarks(string file_name)
		{
			return EngineApplicationInterface.IUtil.ExportNavMeshFaceMarks(file_name);
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0000F174 File Offset: 0x0000D374
		public static string TakeSSFromTop(string file_name)
		{
			return EngineApplicationInterface.IUtil.TakeSSFromTop(file_name);
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0000F181 File Offset: 0x0000D381
		public static void CheckIfAssetsAndSourcesAreSame()
		{
			EngineApplicationInterface.IUtil.CheckIfAssetsAndSourcesAreSame();
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0000F18D File Offset: 0x0000D38D
		public static void DisableCoreGame()
		{
			EngineApplicationInterface.IUtil.DisableCoreGame();
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0000F199 File Offset: 0x0000D399
		public static float GetApplicationMemory()
		{
			return EngineApplicationInterface.IUtil.GetApplicationMemory();
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0000F1A5 File Offset: 0x0000D3A5
		public static void GatherCoreGameReferences(string scene_names)
		{
			EngineApplicationInterface.IUtil.GatherCoreGameReferences(scene_names);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0000F1B2 File Offset: 0x0000D3B2
		public static bool IsOnlyCoreContentEnabled()
		{
			return EngineApplicationInterface.IUtil.GetCoreGameState() != 0;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0000F1C1 File Offset: 0x0000D3C1
		public static void FindMeshesWithoutLods(string module_name)
		{
			EngineApplicationInterface.IUtil.FindMeshesWithoutLods(module_name);
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0000F1CE File Offset: 0x0000D3CE
		public static void SetDisableDumpGeneration(bool value)
		{
			EngineApplicationInterface.IUtil.SetDisableDumpGeneration(value);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0000F1DB File Offset: 0x0000D3DB
		public static void SetPrintCallstackAtCrahses(bool value)
		{
			EngineApplicationInterface.IUtil.SetPrintCallstackAtCrahses(value);
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0000F1E8 File Offset: 0x0000D3E8
		public static string[] GetModulesNames()
		{
			return EngineApplicationInterface.IUtil.GetModulesCode().Split(new char[]
			{
				'*'
			});
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0000F204 File Offset: 0x0000D404
		public static string GetFullFilePathOfScene(string sceneName)
		{
			string fullFilePathOfScene = EngineApplicationInterface.IUtil.GetFullFilePathOfScene(sceneName);
			if (fullFilePathOfScene == "SCENE_NOT_FOUND")
			{
				throw new Exception("Scene '" + sceneName + "' was not found!");
			}
			return fullFilePathOfScene.Replace("$BASE/", Utilities.GetBasePath());
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0000F244 File Offset: 0x0000D444
		public static bool TryGetFullFilePathOfScene(string sceneName, out string fullPath)
		{
			bool result;
			try
			{
				fullPath = Utilities.GetFullFilePathOfScene(sceneName);
				result = true;
			}
			catch (Exception)
			{
				fullPath = null;
				result = false;
			}
			return result;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0000F278 File Offset: 0x0000D478
		public static bool TryGetUniqueIdentifiersForScene(string sceneName, out UniqueSceneId identifiers)
		{
			identifiers = null;
			string xsceneFilePath;
			return Utilities.TryGetFullFilePathOfScene(sceneName, out xsceneFilePath) && Utilities.TryGetUniqueIdentifiersForSceneFile(xsceneFilePath, out identifiers);
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0000F29C File Offset: 0x0000D49C
		public static bool TryGetUniqueIdentifiersForSceneFile(string xsceneFilePath, out UniqueSceneId identifiers)
		{
			identifiers = null;
			using (XmlReader xmlReader = XmlReader.Create(new StreamReader(xsceneFilePath)))
			{
				string attribute;
				string attribute2;
				if (xmlReader.MoveToContent() == XmlNodeType.Element && xmlReader.Name == "scene" && (attribute = xmlReader.GetAttribute("unique_token")) != null && (attribute2 = xmlReader.GetAttribute("revision")) != null)
				{
					identifiers = new UniqueSceneId(attribute, attribute2);
				}
			}
			return identifiers != null;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0000F31C File Offset: 0x0000D51C
		public static void PairSceneNameToModuleName(string sceneName, string moduleName)
		{
			EngineApplicationInterface.IUtil.PairSceneNameToModuleName(sceneName, moduleName);
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0000F32A File Offset: 0x0000D52A
		public static string[] GetSingleModuleScenesOfModule(string moduleName)
		{
			return EngineApplicationInterface.IUtil.GetSingleModuleScenesOfModule(moduleName).Split(new char[]
			{
				'*'
			});
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0000F347 File Offset: 0x0000D547
		public static string GetFullCommandLineString()
		{
			return EngineApplicationInterface.IUtil.GetFullCommandLineString();
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0000F353 File Offset: 0x0000D553
		public static void SetScreenTextRenderingState(bool state)
		{
			EngineApplicationInterface.IUtil.SetScreenTextRenderingState(state);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0000F360 File Offset: 0x0000D560
		public static void SetMessageLineRenderingState(bool state)
		{
			EngineApplicationInterface.IUtil.SetMessageLineRenderingState(state);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0000F36D File Offset: 0x0000D56D
		public static bool CheckIfTerrainShaderHeaderGenerationFinished()
		{
			return EngineApplicationInterface.IUtil.CheckIfTerrainShaderHeaderGenerationFinished();
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0000F379 File Offset: 0x0000D579
		public static void GenerateTerrainShaderHeaders(string targetPlatform, string targetConfig, string output_path)
		{
			EngineApplicationInterface.IUtil.GenerateTerrainShaderHeaders(targetPlatform, targetConfig, output_path);
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0000F388 File Offset: 0x0000D588
		public static void CompileTerrainShadersDist(string targetPlatform, string targetConfig, string output_path)
		{
			EngineApplicationInterface.IUtil.CompileTerrainShadersDist(targetPlatform, targetConfig, output_path);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0000F397 File Offset: 0x0000D597
		public static void SetCrashOnAsserts(bool val)
		{
			EngineApplicationInterface.IUtil.SetCrashOnAsserts(val);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0000F3A4 File Offset: 0x0000D5A4
		public static void SetCrashOnWarnings(bool val)
		{
			EngineApplicationInterface.IUtil.SetCrashOnWarnings(val);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0000F3B1 File Offset: 0x0000D5B1
		public static void SetCreateDumpOnWarnings(bool val)
		{
			EngineApplicationInterface.IUtil.SetCreateDumpOnWarnings(val);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0000F3BE File Offset: 0x0000D5BE
		public static void ToggleRender()
		{
			EngineApplicationInterface.IUtil.ToggleRender();
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0000F3CA File Offset: 0x0000D5CA
		public static void SetRenderAgents(bool value)
		{
			EngineApplicationInterface.IUtil.SetRenderAgents(value);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0000F3D7 File Offset: 0x0000D5D7
		public static bool CheckShaderCompilation()
		{
			return EngineApplicationInterface.IUtil.CheckShaderCompilation();
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0000F3E3 File Offset: 0x0000D5E3
		public static void CompileAllShaders(string targetPlatform)
		{
			EngineApplicationInterface.IUtil.CompileAllShaders(targetPlatform);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		public static string GetExecutableWorkingDirectory()
		{
			return EngineApplicationInterface.IUtil.GetExecutableWorkingDirectory();
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0000F3FC File Offset: 0x0000D5FC
		public static void SetDumpFolderPath(string path)
		{
			EngineApplicationInterface.IUtil.SetDumpFolderPath(path);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0000F409 File Offset: 0x0000D609
		public static void CheckSceneForProblems(string sceneName)
		{
			EngineApplicationInterface.IUtil.CheckSceneForProblems(sceneName);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0000F416 File Offset: 0x0000D616
		public static void SetCoreGameState(int state)
		{
			EngineApplicationInterface.IUtil.SetCoreGameState(state);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0000F423 File Offset: 0x0000D623
		public static int GetCoreGameState()
		{
			return EngineApplicationInterface.IUtil.GetCoreGameState();
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0000F42F File Offset: 0x0000D62F
		public static string ExecuteCommandLineCommand(string command)
		{
			return EngineApplicationInterface.IUtil.ExecuteCommandLineCommand(command);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0000F43C File Offset: 0x0000D63C
		public static void QuitGame()
		{
			EngineApplicationInterface.IUtil.QuitGame();
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0000F448 File Offset: 0x0000D648
		public static void ExitProcess(int exitCode)
		{
			EngineApplicationInterface.IUtil.ExitProcess(exitCode);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0000F455 File Offset: 0x0000D655
		public static string GetBasePath()
		{
			return EngineApplicationInterface.IUtil.GetBaseDirectory();
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0000F461 File Offset: 0x0000D661
		public static string GetVisualTestsValidatePath()
		{
			return EngineApplicationInterface.IUtil.GetVisualTestsValidatePath();
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0000F46D File Offset: 0x0000D66D
		public static string GetVisualTestsTestFilesPath()
		{
			return EngineApplicationInterface.IUtil.GetVisualTestsTestFilesPath();
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0000F479 File Offset: 0x0000D679
		public static string GetAttachmentsPath()
		{
			return EngineApplicationInterface.IUtil.GetAttachmentsPath();
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0000F485 File Offset: 0x0000D685
		public static void StartScenePerformanceReport(string folderPath)
		{
			EngineApplicationInterface.IUtil.StartScenePerformanceReport(folderPath);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0000F492 File Offset: 0x0000D692
		public static bool IsSceneReportFinished()
		{
			return EngineApplicationInterface.IUtil.IsSceneReportFinished();
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0000F49E File Offset: 0x0000D69E
		public static float GetFps()
		{
			return EngineApplicationInterface.IUtil.GetFps();
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0000F4AA File Offset: 0x0000D6AA
		public static float GetMainFps()
		{
			return EngineApplicationInterface.IUtil.GetMainFps();
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0000F4B6 File Offset: 0x0000D6B6
		public static float GetRendererFps()
		{
			return EngineApplicationInterface.IUtil.GetRendererFps();
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0000F4C2 File Offset: 0x0000D6C2
		public static void EnableSingleGPUQueryPerFrame()
		{
			EngineApplicationInterface.IUtil.EnableSingleGPUQueryPerFrame();
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0000F4CE File Offset: 0x0000D6CE
		public static void ClearDecalAtlas(DecalAtlasGroup atlasGroup)
		{
			EngineApplicationInterface.IUtil.clear_decal_atlas(atlasGroup);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0000F4DB File Offset: 0x0000D6DB
		public static void FlushManagedObjectsMemory()
		{
			Common.MemoryCleanupGC(false);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0000F4E3 File Offset: 0x0000D6E3
		public static void OnLoadingWindowEnabled()
		{
			EngineApplicationInterface.IUtil.OnLoadingWindowEnabled();
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0000F4EF File Offset: 0x0000D6EF
		public static void DebugSetGlobalLoadingWindowState(bool newState)
		{
			EngineApplicationInterface.IUtil.DebugSetGlobalLoadingWindowState(newState);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0000F4FC File Offset: 0x0000D6FC
		public static void OnLoadingWindowDisabled()
		{
			EngineApplicationInterface.IUtil.OnLoadingWindowDisabled();
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0000F508 File Offset: 0x0000D708
		public static void DisableGlobalLoadingWindow()
		{
			EngineApplicationInterface.IUtil.DisableGlobalLoadingWindow();
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0000F514 File Offset: 0x0000D714
		public static void EnableGlobalLoadingWindow()
		{
			EngineApplicationInterface.IUtil.EnableGlobalLoadingWindow();
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0000F520 File Offset: 0x0000D720
		public static void EnableGlobalEditDataCacher()
		{
			EngineApplicationInterface.IUtil.EnableGlobalEditDataCacher();
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0000F52C File Offset: 0x0000D72C
		public static void DoFullBakeAllLevelsAutomated(string module, string scene)
		{
			EngineApplicationInterface.IUtil.DoFullBakeAllLevelsAutomated(module, scene);
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0000F53A File Offset: 0x0000D73A
		public static int GetReturnCode()
		{
			return EngineApplicationInterface.IUtil.GetReturnCode();
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0000F546 File Offset: 0x0000D746
		public static int GetUniqueAssertCount()
		{
			return EngineApplicationInterface.IUtil.GetUniqueAssertCount();
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0000F552 File Offset: 0x0000D752
		public static int GetUniqueWarningCount()
		{
			return EngineApplicationInterface.IUtil.GetUniqueWarningCount();
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0000F55E File Offset: 0x0000D75E
		public static void DisableGlobalEditDataCacher()
		{
			EngineApplicationInterface.IUtil.DisableGlobalEditDataCacher();
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0000F56A File Offset: 0x0000D76A
		public static void DoFullBakeSingleLevelAutomated(string module, string scene)
		{
			EngineApplicationInterface.IUtil.DoFullBakeSingleLevelAutomated(module, scene);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0000F578 File Offset: 0x0000D778
		public static void DoLightOnlyBakeSingleLevelAutomated(string module, string scene)
		{
			EngineApplicationInterface.IUtil.DoLightOnlyBakeSingleLevelAutomated(module, scene);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0000F586 File Offset: 0x0000D786
		public static void DoLightOnlyBakeAllLevelsAutomated(string module, string scene)
		{
			EngineApplicationInterface.IUtil.DoLightOnlyBakeAllLevelsAutomated(module, scene);
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0000F594 File Offset: 0x0000D794
		public static bool DidAutomatedGIBakeFinished()
		{
			return EngineApplicationInterface.IUtil.DidAutomatedGIBakeFinished();
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0000F5A0 File Offset: 0x0000D7A0
		public static void GetSelectedEntities(ref List<GameEntity> gameEntities)
		{
			int editorSelectedEntityCount = EngineApplicationInterface.IUtil.GetEditorSelectedEntityCount();
			UIntPtr[] array = new UIntPtr[editorSelectedEntityCount];
			EngineApplicationInterface.IUtil.GetEditorSelectedEntities(array);
			for (int i = 0; i < editorSelectedEntityCount; i++)
			{
				gameEntities.Add(new GameEntity(array[i]));
			}
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0000F5E8 File Offset: 0x0000D7E8
		public static void DeleteEntitiesInEditorScene(List<GameEntity> gameEntities)
		{
			int count = gameEntities.Count;
			UIntPtr[] array = new UIntPtr[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = gameEntities[i].Pointer;
			}
			EngineApplicationInterface.IUtil.DeleteEntitiesInEditorScene(array, count);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0000F62C File Offset: 0x0000D82C
		public static void CreateSelectionInEditor(List<GameEntity> gameEntities, string name)
		{
			int count = gameEntities.Count;
			UIntPtr[] array = new UIntPtr[gameEntities.Count];
			for (int i = 0; i < count; i++)
			{
				array[i] = gameEntities[i].Pointer;
			}
			EngineApplicationInterface.IUtil.CreateSelectionInEditor(array, count, name);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0000F674 File Offset: 0x0000D874
		public static void SelectEntities(List<GameEntity> gameEntities)
		{
			int count = gameEntities.Count;
			UIntPtr[] array = new UIntPtr[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = gameEntities[i].Pointer;
			}
			EngineApplicationInterface.IUtil.SelectEntities(array, count);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0000F6B8 File Offset: 0x0000D8B8
		public static void GetEntitiesOfSelectionSet(string selectionSetName, ref List<GameEntity> gameEntities)
		{
			int entityCountOfSelectionSet = EngineApplicationInterface.IUtil.GetEntityCountOfSelectionSet(selectionSetName);
			UIntPtr[] array = new UIntPtr[entityCountOfSelectionSet];
			EngineApplicationInterface.IUtil.GetEntitiesOfSelectionSet(selectionSetName, array);
			for (int i = 0; i < entityCountOfSelectionSet; i++)
			{
				gameEntities.Add(new GameEntity(array[i]));
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0000F6FF File Offset: 0x0000D8FF
		public static void AddCommandLineFunction(string concatName)
		{
			EngineApplicationInterface.IUtil.AddCommandLineFunction(concatName);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0000F70C File Offset: 0x0000D90C
		public static int GetNumberOfShaderCompilationsInProgress()
		{
			return EngineApplicationInterface.IUtil.GetNumberOfShaderCompilationsInProgress();
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0000F718 File Offset: 0x0000D918
		public static int IsDetailedSoundLogOn()
		{
			return EngineApplicationInterface.IUtil.IsDetailedSoundLogOn();
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0000F724 File Offset: 0x0000D924
		public static ulong GetCurrentCpuMemoryUsageMB()
		{
			return EngineApplicationInterface.IUtil.GetCurrentCpuMemoryUsage();
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0000F730 File Offset: 0x0000D930
		public static ulong GetGpuMemoryOfAllocationGroup(string name)
		{
			return EngineApplicationInterface.IUtil.GetGpuMemoryOfAllocationGroup(name);
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0000F73D File Offset: 0x0000D93D
		public static void GetGPUMemoryStats(ref float totalMemory, ref float renderTargetMemory, ref float depthTargetMemory, ref float srvMemory, ref float bufferMemory)
		{
			EngineApplicationInterface.IUtil.GetGPUMemoryStats(ref totalMemory, ref renderTargetMemory, ref depthTargetMemory, ref srvMemory, ref bufferMemory);
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0000F74F File Offset: 0x0000D94F
		public static void GetDetailedGPUMemoryData(ref int totalMemoryAllocated, ref int totalMemoryUsed, ref int emptyChunkTotalSize)
		{
			EngineApplicationInterface.IUtil.GetDetailedGPUBufferMemoryStats(ref totalMemoryAllocated, ref totalMemoryUsed, ref emptyChunkTotalSize);
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0000F75E File Offset: 0x0000D95E
		public static void SetRenderMode(Utilities.EngineRenderDisplayMode mode)
		{
			EngineApplicationInterface.IUtil.SetRenderMode((int)mode);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0000F76B File Offset: 0x0000D96B
		public static void SetForceDrawEntityID(bool value)
		{
			EngineApplicationInterface.IUtil.SetForceDrawEntityID(value);
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0000F778 File Offset: 0x0000D978
		public static void AddPerformanceReportToken(string performance_type, string name, float loading_time)
		{
			EngineApplicationInterface.IUtil.AddPerformanceReportToken(performance_type, name, loading_time);
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0000F787 File Offset: 0x0000D987
		public static void AddSceneObjectReport(string scene_name, string report_name, float report_value)
		{
			EngineApplicationInterface.IUtil.AddSceneObjectReport(scene_name, report_name, report_value);
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0000F796 File Offset: 0x0000D996
		public static void OutputPerformanceReports()
		{
			EngineApplicationInterface.IUtil.OutputPerformanceReports();
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x0000F7A2 File Offset: 0x0000D9A2
		public static int EngineFrameNo
		{
			get
			{
				return EngineApplicationInterface.IUtil.GetEngineFrameNo();
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0000F7AE File Offset: 0x0000D9AE
		public static bool EditModeEnabled
		{
			get
			{
				return EngineApplicationInterface.IUtil.IsEditModeEnabled();
			}
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x0000F7BA File Offset: 0x0000D9BA
		public static void TakeScreenshot(PlatformFilePath path)
		{
			EngineApplicationInterface.IUtil.TakeScreenshotFromPlatformPath(path);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0000F7C7 File Offset: 0x0000D9C7
		public static void TakeScreenshot(string path)
		{
			EngineApplicationInterface.IUtil.TakeScreenshotFromStringPath(path);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0000F7D4 File Offset: 0x0000D9D4
		public static void TakeScreenshotAsPng(string path)
		{
			EngineApplicationInterface.IUtil.TakeScreenshotAsPng(path);
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0000F7E1 File Offset: 0x0000D9E1
		public static void SetAllocationAlwaysValidScene(Scene scene)
		{
			EngineApplicationInterface.IUtil.SetAllocationAlwaysValidScene((scene != null) ? scene.Pointer : UIntPtr.Zero);
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0000F803 File Offset: 0x0000DA03
		public static void CheckResourceModifications()
		{
			EngineApplicationInterface.IUtil.CheckResourceModifications();
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0000F80F File Offset: 0x0000DA0F
		public static void SetGraphicsPreset(int preset)
		{
			EngineApplicationInterface.IUtil.SetGraphicsPreset(preset);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0000F81C File Offset: 0x0000DA1C
		public static string GetLocalOutputPath()
		{
			return EngineApplicationInterface.IUtil.GetLocalOutputPath();
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0000F828 File Offset: 0x0000DA28
		public static string GetPCInfo()
		{
			return EngineApplicationInterface.IUtil.GetPCInfo();
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0000F834 File Offset: 0x0000DA34
		public static int GetGPUMemoryMB()
		{
			return EngineApplicationInterface.IUtil.GetGPUMemoryMB();
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0000F840 File Offset: 0x0000DA40
		public static int GetCurrentEstimatedGPUMemoryCostMB()
		{
			return EngineApplicationInterface.IUtil.GetCurrentEstimatedGPUMemoryCostMB();
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0000F84C File Offset: 0x0000DA4C
		public static void DumpGPUMemoryStatistics(string filePath)
		{
			EngineApplicationInterface.IUtil.DumpGPUMemoryStatistics(filePath);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0000F859 File Offset: 0x0000DA59
		public static int SaveDataAsTexture(string path, int width, int height, float[] data)
		{
			return EngineApplicationInterface.IUtil.SaveDataAsTexture(path, width, height, data);
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0000F869 File Offset: 0x0000DA69
		public static void ClearOldResourcesAndObjects()
		{
			EngineApplicationInterface.IUtil.ClearOldResourcesAndObjects();
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0000F875 File Offset: 0x0000DA75
		public static void LoadVirtualTextureTileset(string name)
		{
			EngineApplicationInterface.IUtil.LoadVirtualTextureTileset(name);
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0000F882 File Offset: 0x0000DA82
		public static float GetDeltaTime(int timerId)
		{
			return EngineApplicationInterface.IUtil.GetDeltaTime(timerId);
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0000F88F File Offset: 0x0000DA8F
		public static void LoadSkyBoxes()
		{
			EngineApplicationInterface.IUtil.LoadSkyBoxes();
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0000F89B File Offset: 0x0000DA9B
		public static string GetApplicationName()
		{
			return EngineApplicationInterface.IUtil.GetApplicationName();
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0000F8A7 File Offset: 0x0000DAA7
		public static void OpenConsoleStorePage(string productId)
		{
			EngineApplicationInterface.IUtil.OpenConsoleStorePage(productId);
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0000F8B4 File Offset: 0x0000DAB4
		public static void SetWindowTitle(string title)
		{
			EngineApplicationInterface.IUtil.SetWindowTitle(title);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0000F8C1 File Offset: 0x0000DAC1
		public static string ProcessWindowTitle(string title)
		{
			return EngineApplicationInterface.IUtil.ProcessWindowTitle(title);
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0000F8CE File Offset: 0x0000DACE
		public static uint GetCurrentProcessID()
		{
			return EngineApplicationInterface.IUtil.GetCurrentProcessID();
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0000F8DA File Offset: 0x0000DADA
		public static void DoDelayedexit(int returnCode)
		{
			EngineApplicationInterface.IUtil.DoDelayedexit(returnCode);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0000F8E7 File Offset: 0x0000DAE7
		public static void SetAssertionsAndWarningsSetExitCode(bool value)
		{
			EngineApplicationInterface.IUtil.SetAssertionsAndWarningsSetExitCode(value);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
		public static void SetReportMode(bool reportMode)
		{
			EngineApplicationInterface.IUtil.SetReportMode(reportMode);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0000F901 File Offset: 0x0000DB01
		public static void SetAssertionAtShaderCompile(bool value)
		{
			EngineApplicationInterface.IUtil.SetAssertionAtShaderCompile(value);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0000F90E File Offset: 0x0000DB0E
		public static void SetCrashReportCustomString(string customString)
		{
			EngineApplicationInterface.IUtil.SetCrashReportCustomString(customString);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0000F91B File Offset: 0x0000DB1B
		public static void SetCrashReportCustomStack(string customStack)
		{
			EngineApplicationInterface.IUtil.SetCrashReportCustomStack(customStack);
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0000F928 File Offset: 0x0000DB28
		public static int GetSteamAppId()
		{
			return EngineApplicationInterface.IUtil.GetSteamAppId();
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0000F934 File Offset: 0x0000DB34
		public static void SetForceVsync(bool value)
		{
			Debug.Print("Force VSync State is now " + (value ? "ACTIVE" : "DEACTIVATED"), 0, Debug.DebugColor.DarkBlue, 17592186044416UL);
			EngineApplicationInterface.IUtil.SetForceVsync(value);
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0000F96A File Offset: 0x0000DB6A
		private static PlatformFilePath DefaultBannerlordConfigFullPath
		{
			get
			{
				return new PlatformFilePath(EngineFilePaths.ConfigsPath, "BannerlordConfig.txt");
			}
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0000F97C File Offset: 0x0000DB7C
		public static string LoadBannerlordConfigFile()
		{
			PlatformFilePath defaultBannerlordConfigFullPath = Utilities.DefaultBannerlordConfigFullPath;
			if (!FileHelper.FileExists(defaultBannerlordConfigFullPath))
			{
				return "";
			}
			return FileHelper.GetFileContentString(defaultBannerlordConfigFullPath);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
		public static SaveResult SaveConfigFile(string configProperties)
		{
			PlatformFilePath defaultBannerlordConfigFullPath = Utilities.DefaultBannerlordConfigFullPath;
			SaveResult result;
			try
			{
				string data = configProperties.Substring(0, configProperties.Length - 1);
				FileHelper.SaveFileString(defaultBannerlordConfigFullPath, data);
				result = SaveResult.Success;
			}
			catch
			{
				Debug.Print("Could not create Bannerlord Config file", 0, Debug.DebugColor.White, 17592186044416UL);
				result = SaveResult.ConfigFileFailure;
			}
			return result;
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0000FA00 File Offset: 0x0000DC00
		public static void OpenOnscreenKeyboard(string initialText, string descriptionText, int maxLength, int keyboardTypeEnum)
		{
			EngineApplicationInterface.IUtil.OpenOnscreenKeyboard(initialText, descriptionText, maxLength, keyboardTypeEnum);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0000FA10 File Offset: 0x0000DC10
		public static string GetSystemLanguage()
		{
			return EngineApplicationInterface.IUtil.GetSystemLanguage();
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0000FA1C File Offset: 0x0000DC1C
		public static int RegisterGPUAllocationGroup(string name)
		{
			return EngineApplicationInterface.IUtil.RegisterGPUAllocationGroup(name);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0000FA29 File Offset: 0x0000DC29
		public static int GetMemoryUsageOfCategory(int category)
		{
			return EngineApplicationInterface.IUtil.GetMemoryUsageOfCategory(category);
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0000FA36 File Offset: 0x0000DC36
		public static string GetDetailedXBOXMemoryInfo()
		{
			return EngineApplicationInterface.IUtil.GetDetailedXBOXMemoryInfo();
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0000FA42 File Offset: 0x0000DC42
		public static void SetFrameLimiterWithSleep(bool value)
		{
			EngineApplicationInterface.IUtil.SetFrameLimiterWithSleep(value);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0000FA4F File Offset: 0x0000DC4F
		public static bool GetFrameLimiterWithSleep()
		{
			return EngineApplicationInterface.IUtil.GetFrameLimiterWithSleep();
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0000FA5B File Offset: 0x0000DC5B
		public static string GetPossibleCommandLineStartingWith(string command, int index)
		{
			return EngineApplicationInterface.IUtil.GetPossibleCommandLineStartingWith(command, index);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0000FA69 File Offset: 0x0000DC69
		public static bool IsDevkit()
		{
			return EngineApplicationInterface.IUtil.IsDevkit();
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0000FA75 File Offset: 0x0000DC75
		public static bool IsLockhartPlatform()
		{
			return EngineApplicationInterface.IUtil.IsLockhartPlatform();
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0000FA81 File Offset: 0x0000DC81
		public static int GetVertexBufferChunkSystemMemoryUsage()
		{
			return EngineApplicationInterface.IUtil.GetVertexBufferChunkSystemMemoryUsage();
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0000FA8D File Offset: 0x0000DC8D
		public static int GetBuildNumber()
		{
			return EngineApplicationInterface.IUtil.GetBuildNumber();
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0000FA99 File Offset: 0x0000DC99
		public static ApplicationVersion GetApplicationVersionWithBuildNumber()
		{
			return ApplicationVersion.FromParametersFile(null);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0000FAA1 File Offset: 0x0000DCA1
		public static void ParallelFor(int startIndex, int endIndex, long curKey, int grainSize)
		{
			EngineApplicationInterface.IUtil.ManagedParallelFor(startIndex, endIndex, curKey, grainSize);
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0000FAB1 File Offset: 0x0000DCB1
		public static void ParallelForWithDt(int startIndex, int endIndex, long curKey, int grainSize)
		{
			EngineApplicationInterface.IUtil.ManagedParallelForWithDt(startIndex, endIndex, curKey, grainSize);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0000FAC1 File Offset: 0x0000DCC1
		public static void ParallelForWithoutRenderThread(int startIndex, int endIndex, long curKey, int grainSize)
		{
			EngineApplicationInterface.IUtil.ManagedParallelForWithoutRenderThread(startIndex, endIndex, curKey, grainSize);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0000FAD1 File Offset: 0x0000DCD1
		public static void ParallelForWithoutRenderThreadDt(int startIndex, int endIndex, long curKey, int grainSize)
		{
			EngineApplicationInterface.IUtil.ManagedParallelForWithoutRenderThreadDt(startIndex, endIndex, curKey, grainSize);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0000FAE1 File Offset: 0x0000DCE1
		public static void ClearShaderMemory()
		{
			EngineApplicationInterface.IUtil.ClearShaderMemory();
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0000FAED File Offset: 0x0000DCED
		public static void RegisterMeshForGPUMorph(string metaMeshName)
		{
			EngineApplicationInterface.IUtil.RegisterMeshForGPUMorph(metaMeshName);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0000FAFA File Offset: 0x0000DCFA
		public static ulong GetMainThreadId()
		{
			return EngineApplicationInterface.IUtil.GetMainThreadId();
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0000FB06 File Offset: 0x0000DD06
		public static ulong GetCurrentThreadId()
		{
			return EngineApplicationInterface.IUtil.GetCurrentThreadId();
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0000FB12 File Offset: 0x0000DD12
		public static void SetWatchdogValue(string fileName, string groupName, string key, string value)
		{
			EngineApplicationInterface.IUtil.SetWatchdogValue(fileName, groupName, key, value);
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0000FB22 File Offset: 0x0000DD22
		public static void SetWatchdogAutoreport(bool enabled)
		{
			EngineApplicationInterface.IUtil.SetWatchdogAutoreport(enabled);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0000FB2F File Offset: 0x0000DD2F
		public static void DetachWatchdog()
		{
			EngineApplicationInterface.IUtil.DetachWatchdog();
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0000FB3B File Offset: 0x0000DD3B
		public static string GetPlatformModulePaths()
		{
			return EngineApplicationInterface.IUtil.GetPlatformModulePaths();
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0000FB47 File Offset: 0x0000DD47
		public static bool IsAsyncPhysicsThread()
		{
			return EngineApplicationInterface.IUtil.IsAsyncPhysicsThread();
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0000FB53 File Offset: 0x0000DD53
		public static void StartLoadingStuckCheckState(float timeoutThresholdSeconds)
		{
			EngineApplicationInterface.IUtil.StartLoadingStuckCheckState(timeoutThresholdSeconds);
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0000FB60 File Offset: 0x0000DD60
		public static void EndLoadingStuckCheckState()
		{
			EngineApplicationInterface.IUtil.EndLoadingStuckCheckState();
		}

		// Token: 0x04000202 RID: 514
		private static ConcurrentQueue<Utilities.MainThreadJob> jobs = new ConcurrentQueue<Utilities.MainThreadJob>();

		// Token: 0x04000203 RID: 515
		public static bool renderingActive = true;

		// Token: 0x020000D3 RID: 211
		public enum EngineRenderDisplayMode
		{
			// Token: 0x0400044C RID: 1100
			ShowNone,
			// Token: 0x0400044D RID: 1101
			ShowAlbedo,
			// Token: 0x0400044E RID: 1102
			ShowNormals,
			// Token: 0x0400044F RID: 1103
			ShowVertexNormals,
			// Token: 0x04000450 RID: 1104
			ShowSpecular,
			// Token: 0x04000451 RID: 1105
			ShowGloss,
			// Token: 0x04000452 RID: 1106
			ShowOcclusion,
			// Token: 0x04000453 RID: 1107
			ShowGbufferShadowMask,
			// Token: 0x04000454 RID: 1108
			ShowTranslucency,
			// Token: 0x04000455 RID: 1109
			ShowMotionVector,
			// Token: 0x04000456 RID: 1110
			ShowVertexColor,
			// Token: 0x04000457 RID: 1111
			ShowDepth,
			// Token: 0x04000458 RID: 1112
			ShowTiledLightOverdraw,
			// Token: 0x04000459 RID: 1113
			ShowTiledDecalOverdraw,
			// Token: 0x0400045A RID: 1114
			ShowMeshId,
			// Token: 0x0400045B RID: 1115
			ShowDisableSunLighting,
			// Token: 0x0400045C RID: 1116
			ShowDebugTexture,
			// Token: 0x0400045D RID: 1117
			ShowTextureDensity,
			// Token: 0x0400045E RID: 1118
			ShowOverdraw,
			// Token: 0x0400045F RID: 1119
			ShowVsComplexity,
			// Token: 0x04000460 RID: 1120
			ShowPsComplexity,
			// Token: 0x04000461 RID: 1121
			ShowDisableAmbientLighting,
			// Token: 0x04000462 RID: 1122
			ShowEntityId,
			// Token: 0x04000463 RID: 1123
			ShowPrtDiffuseAmbient,
			// Token: 0x04000464 RID: 1124
			ShowLightDebugMode,
			// Token: 0x04000465 RID: 1125
			ShowParticleShadingAtlas,
			// Token: 0x04000466 RID: 1126
			ShowTerrainAngle,
			// Token: 0x04000467 RID: 1127
			ShowParallaxDebug,
			// Token: 0x04000468 RID: 1128
			ShowAlbedoValidation,
			// Token: 0x04000469 RID: 1129
			NumDebugModes
		}

		// Token: 0x020000D4 RID: 212
		private class MainThreadJob
		{
			// Token: 0x0600102B RID: 4139 RVA: 0x0001502F File Offset: 0x0001322F
			internal MainThreadJob(Delegate function, object[] parameters)
			{
				this._function = function;
				this._parameters = parameters;
				this.wait_handle = null;
			}

			// Token: 0x0600102C RID: 4140 RVA: 0x0001504C File Offset: 0x0001324C
			internal MainThreadJob(Semaphore sema, Delegate function, object[] parameters)
			{
				this._function = function;
				this._parameters = parameters;
				this.wait_handle = sema;
			}

			// Token: 0x0600102D RID: 4141 RVA: 0x00015069 File Offset: 0x00013269
			internal void Invoke()
			{
				this._function.DynamicInvoke(this._parameters);
				if (this.wait_handle != null)
				{
					this.wait_handle.Release();
				}
			}

			// Token: 0x0400046A RID: 1130
			private Delegate _function;

			// Token: 0x0400046B RID: 1131
			private object[] _parameters;

			// Token: 0x0400046C RID: 1132
			private Semaphore wait_handle;
		}

		// Token: 0x020000D5 RID: 213
		public class MainThreadPerformanceQuery : IDisposable
		{
			// Token: 0x0600102E RID: 4142 RVA: 0x00015091 File Offset: 0x00013291
			public MainThreadPerformanceQuery(string parent, string name)
			{
				this._name = name;
				this._parent = parent;
				this._stopWatch = new Stopwatch();
				this._stopWatch.Start();
			}

			// Token: 0x0600102F RID: 4143 RVA: 0x000150C0 File Offset: 0x000132C0
			public void Dispose()
			{
				this._stopWatch.Stop();
				float num = (float)this._stopWatch.Elapsed.TotalMilliseconds;
				num /= 1000f;
				EngineApplicationInterface.IUtil.AddMainThreadPerformanceQuery(this._parent, this._name, num);
			}

			// Token: 0x0400046D RID: 1133
			private string _name;

			// Token: 0x0400046E RID: 1134
			private string _parent;

			// Token: 0x0400046F RID: 1135
			private Stopwatch _stopWatch;
		}
	}
}
