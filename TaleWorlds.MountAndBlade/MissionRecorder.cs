using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A1 RID: 673
	public class MissionRecorder
	{
		// Token: 0x06002569 RID: 9577 RVA: 0x00088A98 File Offset: 0x00086C98
		public MissionRecorder(Mission mission)
		{
			this._mission = mission;
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x00088AA7 File Offset: 0x00086CA7
		public void RestartRecord()
		{
			MBAPI.IMBMission.RestartRecord(this._mission.Pointer);
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x00088ABE File Offset: 0x00086CBE
		public void ProcessRecordUntilTime(float time)
		{
			MBAPI.IMBMission.ProcessRecordUntilTime(this._mission.Pointer, time);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x00088AD6 File Offset: 0x00086CD6
		public bool IsEndOfRecord()
		{
			return MBAPI.IMBMission.EndOfRecord(this._mission.Pointer);
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x00088AED File Offset: 0x00086CED
		public void StartRecording()
		{
			MBAPI.IMBMission.StartRecording();
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x00088AF9 File Offset: 0x00086CF9
		public void RecordCurrentState()
		{
			MBAPI.IMBMission.RecordCurrentState(this._mission.Pointer);
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x00088B10 File Offset: 0x00086D10
		public void BackupRecordToFile(string fileName, string gameType, string sceneLevels)
		{
			MBAPI.IMBMission.BackupRecordToFile(this._mission.Pointer, fileName, gameType, sceneLevels);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x00088B2A File Offset: 0x00086D2A
		public void RestoreRecordFromFile(string fileName)
		{
			MBAPI.IMBMission.RestoreRecordFromFile(this._mission.Pointer, fileName);
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x00088B42 File Offset: 0x00086D42
		public void ClearRecordBuffers()
		{
			MBAPI.IMBMission.ClearRecordBuffers(this._mission.Pointer);
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x00088B59 File Offset: 0x00086D59
		public static string GetSceneNameForReplay(PlatformFilePath fileName)
		{
			return MBAPI.IMBMission.GetSceneNameForReplay(fileName);
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x00088B66 File Offset: 0x00086D66
		public static string GetGameTypeForReplay(PlatformFilePath fileName)
		{
			return MBAPI.IMBMission.GetGameTypeForReplay(fileName);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x00088B73 File Offset: 0x00086D73
		public static string GetSceneLevelsForReplay(PlatformFilePath fileName)
		{
			return MBAPI.IMBMission.GetSceneLevelsForReplay(fileName);
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x00088B80 File Offset: 0x00086D80
		public static string GetAtmosphereNameForReplay(PlatformFilePath fileName)
		{
			return MBAPI.IMBMission.GetAtmosphereNameForReplay(fileName);
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x00088B8D File Offset: 0x00086D8D
		public static int GetAtmosphereSeasonForReplay(PlatformFilePath fileName)
		{
			return MBAPI.IMBMission.GetAtmosphereSeasonForReplay(fileName);
		}

		// Token: 0x04000E7D RID: 3709
		private readonly Mission _mission;
	}
}
