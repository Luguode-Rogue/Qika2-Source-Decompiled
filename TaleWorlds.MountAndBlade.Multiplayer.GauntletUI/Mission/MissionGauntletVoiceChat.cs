using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.Multiplayer.View.MissionViews;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TaleWorlds.MountAndBlade.Multiplayer.GauntletUI.Mission
{
	// Token: 0x0200001C RID: 28
	[OverrideView(typeof(MissionMultiplayerVoiceChatUIHandler))]
	public class MissionGauntletVoiceChat : MissionView
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00007CB6 File Offset: 0x00005EB6
		public MissionGauntletVoiceChat()
		{
			this.ViewOrderPriority = 60;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007CC8 File Offset: 0x00005EC8
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._dataSource = new MultiplayerVoiceChatVM(base.Mission);
			this._gauntletLayer = new GauntletLayer("MultiplayerVoiceChat", this.ViewOrderPriority, false);
			this._gauntletLayer.LoadMovie("MultiplayerVoiceChat", this._dataSource);
			base.MissionScreen.AddLayer(this._gauntletLayer);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007D2B File Offset: 0x00005F2B
		public override void OnMissionScreenFinalize()
		{
			base.MissionScreen.RemoveLayer(this._gauntletLayer);
			this._dataSource.OnFinalize();
			this._dataSource = null;
			this._gauntletLayer = null;
			base.OnMissionScreenFinalize();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007D5D File Offset: 0x00005F5D
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			this._dataSource.OnTick(dt);
		}

		// Token: 0x0400008A RID: 138
		private MultiplayerVoiceChatVM _dataSource;

		// Token: 0x0400008B RID: 139
		private GauntletLayer _gauntletLayer;
	}
}
