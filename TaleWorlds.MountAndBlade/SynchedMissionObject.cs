using System;
using System.Collections.Generic;
using NetworkMessages.FromServer;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000366 RID: 870
	public class SynchedMissionObject : MissionObject
	{
		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x0600320A RID: 12810 RVA: 0x000CCA94 File Offset: 0x000CAC94
		// (set) Token: 0x0600320B RID: 12811 RVA: 0x000CCA9C File Offset: 0x000CAC9C
		public uint Color { get; private set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x000CCAA5 File Offset: 0x000CACA5
		// (set) Token: 0x0600320D RID: 12813 RVA: 0x000CCAAD File Offset: 0x000CACAD
		public uint Color2 { get; private set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600320E RID: 12814 RVA: 0x000CCAB6 File Offset: 0x000CACB6
		public bool SynchronizeCompleted
		{
			get
			{
				return this._synchState == SynchedMissionObject.SynchState.SynchronizeCompleted;
			}
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x000CCAC1 File Offset: 0x000CACC1
		protected internal override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x000CCAD5 File Offset: 0x000CACD5
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (!this.SynchronizeCompleted)
			{
				return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x000CCAF0 File Offset: 0x000CACF0
		protected internal override void OnTick(float dt)
		{
			if (!this.SynchronizeCompleted)
			{
				MatrixFrame frame = base.GameEntity.GetFrame();
				if ((this._synchState == SynchedMissionObject.SynchState.SynchronizePosition && this._lastSynchedFrame.origin.NearlyEquals(frame.origin, 1E-05f)) || this._lastSynchedFrame.NearlyEquals(frame, 1E-05f))
				{
					this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeCompleted);
					return;
				}
				MatrixFrame matrixFrame;
				matrixFrame.origin = ((this._synchState == SynchedMissionObject.SynchState.SynchronizeFrameOverTime) ? MBMath.Lerp(this._firstFrame.origin, this._lastSynchedFrame.origin, this._timer / this._duration, 0.2f * dt) : MBMath.Lerp(frame.origin, this._lastSynchedFrame.origin, 8f * dt, 0.2f * dt));
				if (this._synchState == SynchedMissionObject.SynchState.SynchronizeFrame || this._synchState == SynchedMissionObject.SynchState.SynchronizeFrameOverTime)
				{
					matrixFrame.rotation.s = MBMath.Lerp(frame.rotation.s, this._lastSynchedFrame.rotation.s, 8f * dt, 0.2f * dt);
					matrixFrame.rotation.f = MBMath.Lerp(frame.rotation.f, this._lastSynchedFrame.rotation.f, 8f * dt, 0.2f * dt);
					matrixFrame.rotation.u = MBMath.Lerp(frame.rotation.u, this._lastSynchedFrame.rotation.u, 8f * dt, 0.2f * dt);
					if (matrixFrame.origin != this._lastSynchedFrame.origin || matrixFrame.rotation.s != this._lastSynchedFrame.rotation.s || matrixFrame.rotation.f != this._lastSynchedFrame.rotation.f || matrixFrame.rotation.u != this._lastSynchedFrame.rotation.u)
					{
						matrixFrame.rotation.Orthonormalize();
						if (this._lastSynchedFrame.rotation.HasScale())
						{
							Vec3 scaleVector = this._lastSynchedFrame.rotation.GetScaleVector();
							matrixFrame.rotation.ApplyScaleLocal(scaleVector);
						}
					}
					base.GameEntity.SetFrame(ref matrixFrame, true);
				}
				else
				{
					base.GameEntity.SetLocalPosition(matrixFrame.origin);
				}
				this._timer = MathF.Min(this._timer + dt, this._duration);
			}
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x000CCD7C File Offset: 0x000CAF7C
		private void SetSynchState(SynchedMissionObject.SynchState newState)
		{
			if (newState != this._synchState)
			{
				this._synchState = newState;
				base.SetScriptComponentToTick(this.GetTickRequirement());
			}
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x000CCD9A File Offset: 0x000CAF9A
		public void SetLocalPositionSmoothStep(ref Vec3 targetPosition)
		{
			this._lastSynchedFrame.origin = targetPosition;
			this.SetSynchState(SynchedMissionObject.SynchState.SynchronizePosition);
		}

		// Token: 0x06003214 RID: 12820 RVA: 0x000CCDB4 File Offset: 0x000CAFB4
		public virtual void SetVisibleSynched(bool value, bool forceChildrenVisible = false)
		{
			bool flag = base.GameEntity.IsVisibleIncludeParents() != value;
			List<WeakGameEntity> list = null;
			if (!flag && forceChildrenVisible)
			{
				list = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref list);
				using (List<WeakGameEntity>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.GetPhysicsState() != value)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (base.GameEntity.IsValid && flag)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectVisibility(base.Id, value));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.SetVisibilityExcludeParents(value);
				if (forceChildrenVisible)
				{
					if (list == null)
					{
						list = new List<WeakGameEntity>();
						base.GameEntity.GetChildrenRecursive(ref list);
					}
					foreach (WeakGameEntity weakGameEntity in list)
					{
						weakGameEntity.SetVisibilityExcludeParents(value);
					}
				}
			}
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x000CCEE0 File Offset: 0x000CB0E0
		public virtual void SetPhysicsStateSynched(bool value, bool setChildren = true)
		{
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x000CCEE2 File Offset: 0x000CB0E2
		public virtual void SetDisabledSynched()
		{
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SetMissionObjectDisabled(base.Id));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
			base.SetDisabledAndMakeInvisible(false, false);
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x000CCF10 File Offset: 0x000CB110
		public void SetFrameSynched(ref MatrixFrame frame, bool isClient = false)
		{
			MatrixFrame frame2 = base.GameEntity.GetFrame();
			if (frame2 != frame || this._synchState != SynchedMissionObject.SynchState.SynchronizeCompleted)
			{
				this._duration = 0f;
				this._timer = 0f;
				if (GameNetwork.IsClientOrReplay)
				{
					this._lastSynchedFrame = frame;
					this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeFrame);
					return;
				}
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectFrame(base.Id, ref frame));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeCompleted);
				base.GameEntity.SetFrame(ref frame, true);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchTransform;
			}
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x000CCFBC File Offset: 0x000CB1BC
		public void SetGlobalFrameSynched(ref MatrixFrame frame, bool isClient = false)
		{
			this._duration = 0f;
			this._timer = 0f;
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			if (globalFrame != frame)
			{
				if (GameNetwork.IsClientOrReplay)
				{
					MatrixFrame lastSynchedFrame;
					if (!base.GameEntity.Parent.IsValid)
					{
						lastSynchedFrame = frame;
					}
					else
					{
						globalFrame = base.GameEntity.Parent.GetGlobalFrame();
						lastSynchedFrame = globalFrame.TransformToLocalNonOrthogonal(frame);
					}
					this._lastSynchedFrame = lastSynchedFrame;
					this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeFrame);
					return;
				}
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectGlobalFrame(base.Id, ref frame));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeCompleted);
				base.GameEntity.SetGlobalFrame(frame, true);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchTransform;
			}
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x000CD09C File Offset: 0x000CB29C
		public void SetFrameSynchedOverTime(ref MatrixFrame frame, float duration, bool isClient = false)
		{
			MatrixFrame frame2 = base.GameEntity.GetFrame();
			if (frame2 != frame || duration.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				this._firstFrame = base.GameEntity.GetFrame();
				this._lastSynchedFrame = frame;
				this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeFrameOverTime);
				this._duration = (duration.ApproximatelyEqualsTo(0f, 1E-05f) ? 0.1f : duration);
				this._timer = 0f;
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectFrameOverTime(base.Id, ref frame, duration));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchTransform;
			}
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x000CD160 File Offset: 0x000CB360
		public void SetGlobalFrameSynchedOverTime(ref MatrixFrame frame, float duration, bool isClient = false)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			if (globalFrame != frame || duration.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				this._firstFrame = base.GameEntity.GetFrame();
				MatrixFrame lastSynchedFrame;
				if (!base.GameEntity.Parent.IsValid)
				{
					lastSynchedFrame = frame;
				}
				else
				{
					globalFrame = base.GameEntity.Parent.GetGlobalFrame();
					lastSynchedFrame = globalFrame.TransformToLocalNonOrthogonal(frame);
				}
				this._lastSynchedFrame = lastSynchedFrame;
				this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeFrameOverTime);
				this._duration = (duration.ApproximatelyEqualsTo(0f, 1E-05f) ? 0.1f : duration);
				this._timer = 0f;
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectGlobalFrameOverTime(base.Id, ref frame, duration));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchTransform;
			}
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x000CD25A File Offset: 0x000CB45A
		public void SetAnimationAtChannelSynched(string animationName, int channelNo, float animationSpeed = 1f)
		{
			this.SetAnimationAtChannelSynched(MBAnimation.GetAnimationIndexWithName(animationName), channelNo, animationSpeed);
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000CD26C File Offset: 0x000CB46C
		public void SetAnimationAtChannelSynched(int animationIndex, int channelNo, float animationSpeed = 1f)
		{
			if (GameNetwork.IsServerOrRecorder)
			{
				int animationIndexAtChannel = base.GameEntity.Skeleton.GetAnimationIndexAtChannel(channelNo);
				bool flag = true;
				if (animationIndexAtChannel == animationIndex && base.GameEntity.Skeleton.GetAnimationSpeedAtChannel(channelNo).ApproximatelyEqualsTo(animationSpeed, 1E-05f) && base.GameEntity.Skeleton.GetAnimationParameterAtChannel(channelNo) < 0.02f)
				{
					flag = false;
				}
				if (flag)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectAnimationAtChannel(base.Id, channelNo, animationIndex, animationSpeed));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchAnimation;
				}
			}
			base.GameEntity.Skeleton.SetAnimationAtChannel(animationIndex, channelNo, animationSpeed, -1f, 0f);
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x000CD32C File Offset: 0x000CB52C
		public void SetAnimationChannelParameterSynched(int channelNo, float parameter)
		{
			if (!base.GameEntity.Skeleton.GetAnimationParameterAtChannel(channelNo).ApproximatelyEqualsTo(parameter, 1E-05f))
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectAnimationChannelParameter(base.Id, channelNo, parameter));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.Skeleton.SetAnimationParameterAtChannel(channelNo, parameter);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchAnimation;
			}
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x000CD3A4 File Offset: 0x000CB5A4
		public void SetAnimationChannelSpeedSynched(int channelNo, float speed)
		{
			if (!base.GameEntity.Skeleton.GetAnimationSpeedAtChannel(channelNo).ApproximatelyEqualsTo(speed, 1E-05f))
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectAnimationChannelSpeed(base.Id, channelNo, speed));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.Skeleton.SetAnimationSpeedAtChannel(channelNo, speed);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchAnimation;
			}
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x000CD41C File Offset: 0x000CB61C
		public void PauseSkeletonAnimationSynched()
		{
			if (!base.GameEntity.IsSkeletonAnimationPaused())
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectAnimationPaused(base.Id, true));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.PauseSkeletonAnimation();
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchAnimation;
			}
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x000CD47C File Offset: 0x000CB67C
		public void ResumeSkeletonAnimationSynched()
		{
			if (base.GameEntity.IsSkeletonAnimationPaused())
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectAnimationPaused(base.Id, false));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.ResumeSkeletonAnimation();
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchAnimation;
			}
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000CD4DC File Offset: 0x000CB6DC
		public void BurstParticlesSynched(bool doChildren = true)
		{
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new BurstMissionObjectParticles(base.Id, false));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
			base.GameEntity.BurstEntityParticle(doChildren);
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x000CD520 File Offset: 0x000CB720
		public void ApplyImpulseSynched(Vec3 localPosition, Vec3 impulse)
		{
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SetMissionObjectImpulse(base.Id, localPosition, impulse));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
			base.GameEntity.ApplyLocalImpulseToDynamicBody(localPosition, impulse);
			this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchTransform;
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x000CD570 File Offset: 0x000CB770
		public void AddBodyFlagsSynched(BodyFlags flags, bool applyToChildren = true)
		{
			if ((base.GameEntity.BodyFlag & flags) != flags)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new AddMissionObjectBodyFlags(base.Id, flags, applyToChildren));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.AddBodyFlags(flags, applyToChildren);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchBodyFlags;
			}
		}

		// Token: 0x06003224 RID: 12836 RVA: 0x000CD5D4 File Offset: 0x000CB7D4
		public void RemoveBodyFlagsSynched(BodyFlags flags, bool applyToChildren = true)
		{
			if ((base.GameEntity.BodyFlag & flags) != BodyFlags.None)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new RemoveMissionObjectBodyFlags(base.Id, flags, applyToChildren));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				base.GameEntity.RemoveBodyFlags(flags, applyToChildren);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SynchBodyFlags;
			}
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x000CD638 File Offset: 0x000CB838
		public void SetTeamColors(uint color, uint color2)
		{
			this.Color = color;
			this.Color2 = color2;
			base.GameEntity.SetColor(color, color2, "use_team_color");
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x000CD668 File Offset: 0x000CB868
		public virtual void SetTeamColorsSynched(uint color, uint color2)
		{
			if (base.GameEntity.IsValid)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectColors(base.Id, color, color2));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				this.SetTeamColors(color, color2);
				this._initialSynchFlags |= SynchedMissionObject.SynchFlags.SyncColors;
			}
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x000CD6C4 File Offset: 0x000CB8C4
		public virtual void WriteToNetwork()
		{
			GameNetworkMessage.WriteBoolToPacket(base.GameEntity.GetVisibilityExcludeParents());
			GameNetworkMessage.WriteBoolToPacket(this._initialSynchFlags.HasAnyFlag(SynchedMissionObject.SynchFlags.SynchTransform));
			if (this._initialSynchFlags.HasAnyFlag(SynchedMissionObject.SynchFlags.SynchTransform))
			{
				GameNetworkMessage.WriteMatrixFrameToPacket(base.GameEntity.GetFrame());
				GameNetworkMessage.WriteBoolToPacket(this._synchState == SynchedMissionObject.SynchState.SynchronizeFrameOverTime);
				if (this._synchState == SynchedMissionObject.SynchState.SynchronizeFrameOverTime)
				{
					GameNetworkMessage.WriteMatrixFrameToPacket(this._lastSynchedFrame);
					GameNetworkMessage.WriteFloatToPacket(this._duration - this._timer, CompressionMission.FlagCapturePointDurationCompressionInfo);
				}
			}
			Skeleton skeleton = base.GameEntity.Skeleton;
			GameNetworkMessage.WriteBoolToPacket(skeleton != null);
			if (skeleton != null)
			{
				int animationIndexAtChannel = skeleton.GetAnimationIndexAtChannel(0);
				bool flag = animationIndexAtChannel >= 0;
				GameNetworkMessage.WriteBoolToPacket(flag && this._initialSynchFlags.HasAnyFlag(SynchedMissionObject.SynchFlags.SynchAnimation));
				if (flag && this._initialSynchFlags.HasAnyFlag(SynchedMissionObject.SynchFlags.SynchAnimation))
				{
					float animationSpeedAtChannel = skeleton.GetAnimationSpeedAtChannel(0);
					float animationParameterAtChannel = skeleton.GetAnimationParameterAtChannel(0);
					GameNetworkMessage.WriteIntToPacket(animationIndexAtChannel, CompressionBasic.AnimationIndexCompressionInfo);
					GameNetworkMessage.WriteFloatToPacket(animationSpeedAtChannel, CompressionBasic.AnimationSpeedCompressionInfo);
					GameNetworkMessage.WriteFloatToPacket(animationParameterAtChannel, CompressionBasic.AnimationProgressCompressionInfo);
					GameNetworkMessage.WriteBoolToPacket(base.GameEntity.IsSkeletonAnimationPaused());
				}
			}
			GameNetworkMessage.WriteBoolToPacket(this._initialSynchFlags.HasAnyFlag(SynchedMissionObject.SynchFlags.SyncColors));
			if (this._initialSynchFlags.HasAnyFlag(SynchedMissionObject.SynchFlags.SyncColors))
			{
				GameNetworkMessage.WriteUintToPacket(this.Color, CompressionBasic.ColorCompressionInfo);
				GameNetworkMessage.WriteUintToPacket(this.Color2, CompressionBasic.ColorCompressionInfo);
			}
			GameNetworkMessage.WriteBoolToPacket(base.IsDisabled);
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x000CD838 File Offset: 0x000CBA38
		public virtual void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			BaseSynchedMissionObjectReadableRecord item = synchedMissionObjectReadableRecord.Item1;
			if (item.SynchTransform)
			{
				MatrixFrame gameObjectFrame = item.GameObjectFrame;
				base.GameEntity.SetFrame(ref gameObjectFrame, true);
				if (item.SynchronizeFrameOverTime)
				{
					this._firstFrame = item.GameObjectFrame;
					this._lastSynchedFrame = item.LastSynchedFrame;
					this.SetSynchState(SynchedMissionObject.SynchState.SynchronizeFrameOverTime);
					this._duration = item.Duration;
					this._timer = 0f;
					if (this._duration.ApproximatelyEqualsTo(0f, 1E-05f))
					{
						this._duration = 0.1f;
					}
				}
			}
			if (item.HasSkeleton && item.SynchAnimation)
			{
				base.GameEntity.Skeleton.SetAnimationAtChannel(item.AnimationIndex, 0, item.AnimationSpeed, 0f, 0f);
				base.GameEntity.Skeleton.SetAnimationParameterAtChannel(0, item.AnimationParameter);
				if (item.IsSkeletonAnimationPaused)
				{
					base.GameEntity.Skeleton.TickAnimationsAndForceUpdate(0.001f, base.GameEntity.GetGlobalFrame(), true);
					base.GameEntity.PauseSkeletonAnimation();
				}
				else
				{
					base.GameEntity.ResumeSkeletonAnimation();
				}
			}
			if (item.SynchColors)
			{
				this.SetTeamColors(item.Color, item.Color2);
			}
			if (item.IsDisabled)
			{
				base.SetDisabledAndMakeInvisible(false, false);
			}
			if (allowVisibilityUpdate)
			{
				base.GameEntity.SetVisibilityExcludeParents(item.SetVisibilityExcludeParents);
			}
		}

		// Token: 0x04001529 RID: 5417
		private SynchedMissionObject.SynchFlags _initialSynchFlags;

		// Token: 0x0400152A RID: 5418
		private SynchedMissionObject.SynchState _synchState;

		// Token: 0x0400152B RID: 5419
		private MatrixFrame _lastSynchedFrame;

		// Token: 0x0400152C RID: 5420
		private MatrixFrame _firstFrame;

		// Token: 0x0400152D RID: 5421
		private float _timer;

		// Token: 0x0400152E RID: 5422
		private float _duration;

		// Token: 0x02000647 RID: 1607
		private enum SynchState
		{
			// Token: 0x04002150 RID: 8528
			SynchronizeCompleted,
			// Token: 0x04002151 RID: 8529
			SynchronizePosition,
			// Token: 0x04002152 RID: 8530
			SynchronizeFrame,
			// Token: 0x04002153 RID: 8531
			SynchronizeFrameOverTime
		}

		// Token: 0x02000648 RID: 1608
		[Flags]
		public enum SynchFlags : uint
		{
			// Token: 0x04002155 RID: 8533
			SynchNone = 0U,
			// Token: 0x04002156 RID: 8534
			SynchTransform = 1U,
			// Token: 0x04002157 RID: 8535
			SynchAnimation = 2U,
			// Token: 0x04002158 RID: 8536
			SynchBodyFlags = 4U,
			// Token: 0x04002159 RID: 8537
			SyncColors = 8U,
			// Token: 0x0400215A RID: 8538
			SynchAll = 4294967295U
		}
	}
}
