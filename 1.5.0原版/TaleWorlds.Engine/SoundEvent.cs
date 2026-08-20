using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200008D RID: 141
	public class SoundEvent
	{
		// Token: 0x06000CAD RID: 3245 RVA: 0x0000E416 File Offset: 0x0000C616
		public int GetSoundId()
		{
			return this._soundId;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0000E41E File Offset: 0x0000C61E
		private SoundEvent(int soundId)
		{
			this._soundId = soundId;
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0000E430 File Offset: 0x0000C630
		public static SoundEvent CreateEventFromString(string eventId, Scene scene)
		{
			UIntPtr scene2 = (scene == null) ? UIntPtr.Zero : scene.Pointer;
			return new SoundEvent(EngineApplicationInterface.ISoundEvent.CreateEventFromString(eventId, scene2));
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0000E465 File Offset: 0x0000C665
		public void SetEventMinMaxDistance(Vec3 newRadius)
		{
			EngineApplicationInterface.ISoundEvent.SetEventMinMaxDistance(this._soundId, newRadius);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0000E478 File Offset: 0x0000C678
		public static int GetEventIdFromString(string name)
		{
			return EngineApplicationInterface.ISoundEvent.GetEventIdFromString(name);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0000E485 File Offset: 0x0000C685
		public static bool PlaySound2D(int soundCodeId)
		{
			return EngineApplicationInterface.ISoundEvent.PlaySound2D(soundCodeId);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0000E492 File Offset: 0x0000C692
		public static bool PlaySound2D(string soundName)
		{
			return SoundEvent.PlaySound2D(SoundEvent.GetEventIdFromString(soundName));
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0000E49F File Offset: 0x0000C69F
		public static int GetTotalEventCount()
		{
			return EngineApplicationInterface.ISoundEvent.GetTotalEventCount();
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0000E4AB File Offset: 0x0000C6AB
		public static SoundEvent CreateEvent(int soundCodeId, Scene scene)
		{
			return new SoundEvent(EngineApplicationInterface.ISoundEvent.CreateEvent(soundCodeId, scene.Pointer));
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0000E4C3 File Offset: 0x0000C6C3
		public bool IsNullSoundEvent()
		{
			return this == SoundEvent.NullSoundEvent;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0000E4CD File Offset: 0x0000C6CD
		public bool IsValid
		{
			get
			{
				return this._soundId != -1 && EngineApplicationInterface.ISoundEvent.IsValid(this._soundId);
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0000E4EA File Offset: 0x0000C6EA
		public bool Play()
		{
			return EngineApplicationInterface.ISoundEvent.StartEvent(this._soundId);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0000E4FC File Offset: 0x0000C6FC
		public void Pause()
		{
			EngineApplicationInterface.ISoundEvent.PauseEvent(this._soundId);
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0000E50E File Offset: 0x0000C70E
		public void Resume()
		{
			EngineApplicationInterface.ISoundEvent.ResumeEvent(this._soundId);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0000E520 File Offset: 0x0000C720
		public void PlayExtraEvent(string eventName)
		{
			EngineApplicationInterface.ISoundEvent.PlayExtraEvent(this._soundId, eventName);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0000E533 File Offset: 0x0000C733
		public void SetSwitch(string switchGroupName, string newSwitchStateName)
		{
			EngineApplicationInterface.ISoundEvent.SetSwitch(this._soundId, switchGroupName, newSwitchStateName);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0000E547 File Offset: 0x0000C747
		public void TriggerCue()
		{
			EngineApplicationInterface.ISoundEvent.TriggerCue(this._soundId);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0000E559 File Offset: 0x0000C759
		public bool PlayInPosition(Vec3 position)
		{
			return EngineApplicationInterface.ISoundEvent.StartEventInPosition(this._soundId, ref position);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0000E56D File Offset: 0x0000C76D
		public void Stop()
		{
			if (!this.IsValid)
			{
				return;
			}
			EngineApplicationInterface.ISoundEvent.StopEvent(this._soundId);
			this._soundId = -1;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0000E58F File Offset: 0x0000C78F
		public void SetParameter(string parameterName, float value)
		{
			EngineApplicationInterface.ISoundEvent.SetEventParameterFromString(this._soundId, parameterName, value);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0000E5A3 File Offset: 0x0000C7A3
		public void SetParameter(int parameterIndex, float value)
		{
			EngineApplicationInterface.ISoundEvent.SetEventParameterAtIndex(this._soundId, parameterIndex, value);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0000E5B7 File Offset: 0x0000C7B7
		public Vec3 GetEventMinMaxDistance()
		{
			return EngineApplicationInterface.ISoundEvent.GetEventMinMaxDistance(this._soundId);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0000E5C9 File Offset: 0x0000C7C9
		public void SetPosition(Vec3 vec)
		{
			if (!this.IsValid)
			{
				return;
			}
			EngineApplicationInterface.ISoundEvent.SetEventPosition(this._soundId, ref vec);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0000E5E6 File Offset: 0x0000C7E6
		public void SetVelocity(Vec3 vec)
		{
			if (!this.IsValid)
			{
				return;
			}
			EngineApplicationInterface.ISoundEvent.SetEventVelocity(this._soundId, ref vec);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0000E604 File Offset: 0x0000C804
		public void Release()
		{
			MBDebug.Print("Release Sound Event " + this._soundId, 0, Debug.DebugColor.Red, 17592186044416UL);
			if (this.IsValid)
			{
				if (this.IsPlaying())
				{
					this.Stop();
				}
				EngineApplicationInterface.ISoundEvent.ReleaseEvent(this._soundId);
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0000E65C File Offset: 0x0000C85C
		public bool IsPlaying()
		{
			return EngineApplicationInterface.ISoundEvent.IsPlaying(this._soundId);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0000E66E File Offset: 0x0000C86E
		public bool IsPaused()
		{
			return EngineApplicationInterface.ISoundEvent.IsPaused(this._soundId);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0000E680 File Offset: 0x0000C880
		public bool IsStopped()
		{
			return EngineApplicationInterface.ISoundEvent.IsStopped(this._soundId);
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0000E692 File Offset: 0x0000C892
		public static SoundEvent CreateEventFromSoundBuffer(string eventId, byte[] soundData, Scene scene, bool is3d, bool isBlocking)
		{
			return new SoundEvent(EngineApplicationInterface.ISoundEvent.CreateEventFromSoundBuffer(eventId, soundData, (scene != null) ? scene.Pointer : UIntPtr.Zero, is3d, isBlocking));
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0000E6BE File Offset: 0x0000C8BE
		public static SoundEvent CreateEventFromExternalFile(string programmerEventName, string soundFilePath, Scene scene, bool is3d, bool isBlocking)
		{
			return new SoundEvent(EngineApplicationInterface.ISoundEvent.CreateEventFromExternalFile(programmerEventName, soundFilePath, (scene != null) ? scene.Pointer : UIntPtr.Zero, is3d, isBlocking));
		}

		// Token: 0x040001C6 RID: 454
		private const int NullSoundId = -1;

		// Token: 0x040001C7 RID: 455
		private static readonly SoundEvent NullSoundEvent = new SoundEvent(-1);

		// Token: 0x040001C8 RID: 456
		private int _soundId;
	}
}
