using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000083 RID: 131
	public class ReplayMissionView : MissionView
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x000254EF File Offset: 0x000236EF
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._resetTime = 0f;
			this._replayMissionLogic = base.Mission.GetMissionBehavior<ReplayMissionLogic>();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00025514 File Offset: 0x00023714
		public override void OnPreMissionTick(float dt)
		{
			base.OnPreMissionTick(dt);
			base.Mission.Recorder.ProcessRecordUntilTime(base.Mission.CurrentTime - this._resetTime);
			bool isInputOverridden = this._isInputOverridden;
			if (base.Mission.CurrentState == Mission.State.Continuing && base.Mission.Recorder.IsEndOfRecord())
			{
				if (MBEditor._isEditorMissionOn)
				{
					MBEditor.LeaveEditMissionMode();
					return;
				}
				base.Mission.EndMission();
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00025589 File Offset: 0x00023789
		public void OverrideInput(bool isOverridden)
		{
			this._isInputOverridden = isOverridden;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00025594 File Offset: 0x00023794
		public void ResetReplay()
		{
			this._resetTime = base.Mission.CurrentTime;
			base.Mission.ResetMission();
			base.Mission.Teams.Clear();
			base.Mission.Recorder.RestartRecord();
			MBCommon.UnPauseGameEngine();
			base.Mission.Scene.TimeSpeed = 1f;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000255F8 File Offset: 0x000237F8
		public void Rewind(float time)
		{
			this._resetTime = MathF.Min(this._resetTime + time, base.Mission.CurrentTime);
			base.Mission.ResetMission();
			base.Mission.Teams.Clear();
			base.Mission.Recorder.RestartRecord();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0002564E File Offset: 0x0002384E
		public void FastForward(float time)
		{
			this._resetTime -= time;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0002565E File Offset: 0x0002385E
		public void Pause()
		{
			if (!MBCommon.IsPaused && base.Mission.Scene.TimeSpeed.ApproximatelyEqualsTo(1f, 1E-05f))
			{
				MBCommon.PauseGameEngine();
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00025690 File Offset: 0x00023890
		public void Resume()
		{
			if (MBCommon.IsPaused || !base.Mission.Scene.TimeSpeed.ApproximatelyEqualsTo(1f, 1E-05f))
			{
				MBCommon.UnPauseGameEngine();
				base.Mission.Scene.TimeSpeed = 1f;
			}
		}

		// Token: 0x040002D5 RID: 725
		private float _resetTime;

		// Token: 0x040002D6 RID: 726
		private bool _isInputOverridden;

		// Token: 0x040002D7 RID: 727
		private ReplayMissionLogic _replayMissionLogic;
	}
}
