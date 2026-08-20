using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000365 RID: 869
	public class SoundPlayer : ScriptComponentBehavior
	{
		// Token: 0x060031FF RID: 12799 RVA: 0x000CC888 File Offset: 0x000CAA88
		private void ValidateSoundEvent()
		{
			if ((this.SoundEvent == null || !this.SoundEvent.IsValid) && this.SoundName.Length > 0)
			{
				if (this.SoundCode == -1)
				{
					this.SoundCode = SoundManager.GetEventGlobalIndex(this.SoundName);
				}
				this.SoundEvent = SoundEvent.CreateEvent(this.SoundCode, base.GameEntity.Scene);
			}
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000CC8F1 File Offset: 0x000CAAF1
		public void UpdatePlaying()
		{
			this.Playing = (this.SoundEvent != null && this.SoundEvent.IsValid && this.SoundEvent.IsPlaying());
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000CC91C File Offset: 0x000CAB1C
		public void PlaySound()
		{
			if (this.Playing)
			{
				return;
			}
			if (this.SoundEvent != null && this.SoundEvent.IsValid)
			{
				this.SoundEvent.SetPosition(base.GameEntity.GlobalPosition);
				this.SoundEvent.Play();
				this.Playing = true;
			}
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000CC973 File Offset: 0x000CAB73
		public void ResumeSound()
		{
			if (this.Playing)
			{
				return;
			}
			if (this.SoundEvent != null && this.SoundEvent.IsValid && this.SoundEvent.IsPaused())
			{
				this.SoundEvent.Resume();
				this.Playing = true;
			}
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000CC9B2 File Offset: 0x000CABB2
		public void PauseSound()
		{
			if (!this.Playing)
			{
				return;
			}
			if (this.SoundEvent != null && this.SoundEvent.IsValid)
			{
				this.SoundEvent.Pause();
				this.Playing = false;
			}
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x000CC9E4 File Offset: 0x000CABE4
		public void StopSound()
		{
			if (!this.Playing)
			{
				return;
			}
			if (this.SoundEvent != null && this.SoundEvent.IsValid)
			{
				this.SoundEvent.Stop();
				this.Playing = false;
			}
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x000CCA16 File Offset: 0x000CAC16
		protected internal override void OnInit()
		{
			base.OnInit();
			MBDebug.Print("SoundPlayer : OnInit called.", 0, Debug.DebugColor.Yellow, 17592186044416UL);
			this.ValidateSoundEvent();
			if (this.AutoStart)
			{
				this.PlaySound();
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x000CCA54 File Offset: 0x000CAC54
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000CCA5E File Offset: 0x000CAC5E
		protected internal override void OnTick(float dt)
		{
			this.UpdatePlaying();
			if (!this.Playing && this.AutoLoop)
			{
				this.ValidateSoundEvent();
				this.PlaySound();
			}
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x000CCA82 File Offset: 0x000CAC82
		protected internal override bool MovesEntity()
		{
			return false;
		}

		// Token: 0x04001523 RID: 5411
		private bool Playing;

		// Token: 0x04001524 RID: 5412
		private int SoundCode = -1;

		// Token: 0x04001525 RID: 5413
		private SoundEvent SoundEvent;

		// Token: 0x04001526 RID: 5414
		public bool AutoLoop;

		// Token: 0x04001527 RID: 5415
		public bool AutoStart;

		// Token: 0x04001528 RID: 5416
		public string SoundName;
	}
}
