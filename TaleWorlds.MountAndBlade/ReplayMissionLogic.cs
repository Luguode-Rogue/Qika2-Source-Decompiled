using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000298 RID: 664
	public class ReplayMissionLogic : MissionLogic
	{
		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x00086D47 File Offset: 0x00084F47
		// (set) Token: 0x06002507 RID: 9479 RVA: 0x00086D4F File Offset: 0x00084F4F
		public string FileName { get; private set; }

		// Token: 0x06002508 RID: 9480 RVA: 0x00086D58 File Offset: 0x00084F58
		public ReplayMissionLogic(bool isMultiplayer, string fileName = "")
		{
			if (!string.IsNullOrEmpty(fileName))
			{
				this.FileName = fileName;
			}
			this._isMultiplayer = isMultiplayer;
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x00086D76 File Offset: 0x00084F76
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			if (this._isMultiplayer)
			{
				GameNetwork.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
			}
			MBCommon.CurrentGameType = MBCommon.GameType.SingleReplay;
			GameNetwork.InitializeClientSide(null, 0, -1, -1);
			base.Mission.Recorder.RestoreRecordFromFile(this.FileName);
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x00086DB1 File Offset: 0x00084FB1
		public override void OnRemoveBehavior()
		{
			if (this._isMultiplayer)
			{
				GameNetwork.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
				GameNetwork.EndReplay();
			}
			GameNetwork.TerminateClientSide();
			base.Mission.Recorder.ClearRecordBuffers();
			base.OnRemoveBehavior();
		}

		// Token: 0x04000E4C RID: 3660
		private bool _isMultiplayer;
	}
}
