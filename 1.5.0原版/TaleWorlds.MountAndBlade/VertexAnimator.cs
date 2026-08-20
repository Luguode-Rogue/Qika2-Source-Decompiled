using System;
using System.Collections.Generic;
using NetworkMessages.FromServer;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000382 RID: 898
	public class VertexAnimator : SynchedMissionObject
	{
		// Token: 0x06003401 RID: 13313 RVA: 0x000D6074 File Offset: 0x000D4274
		public VertexAnimator()
		{
			this.Speed = 20f;
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x000D6092 File Offset: 0x000D4292
		private void SetIsPlaying(bool value)
		{
			if (this._isPlaying != value)
			{
				this._isPlaying = value;
				base.SetScriptComponentToTick(this.GetTickRequirement());
			}
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x000D60B0 File Offset: 0x000D42B0
		protected internal override void OnInit()
		{
			base.OnInit();
			this.RefreshEditDataUsers();
			this.SetIsPlaying(true);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x000D60D1 File Offset: 0x000D42D1
		protected internal override void OnEditorInit()
		{
			this.OnInit();
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x000D60D9 File Offset: 0x000D42D9
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (this._isPlaying)
			{
				return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x000D60F4 File Offset: 0x000D42F4
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._isPlaying)
			{
				if (this._curAnimTime < (float)this.BeginKey)
				{
					this._curAnimTime = (float)this.BeginKey;
				}
				base.GameEntity.SetMorphFrameOfComponents(this._curAnimTime);
				this._curAnimTime += dt * this.Speed;
				if (this._curAnimTime > (float)this.EndKey)
				{
					if (this._curAnimTime > (float)this.EndKey && this._playOnce)
					{
						this.SetIsPlaying(false);
						this._curAnimTime = (float)this.EndKey;
						base.GameEntity.SetMorphFrameOfComponents(this._curAnimTime);
						return;
					}
					int num = 0;
					while (this._curAnimTime > (float)this.EndKey && ++num < 100)
					{
						this._curAnimTime = (float)this.BeginKey + (this._curAnimTime - (float)this.EndKey);
					}
				}
			}
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x000D61DF File Offset: 0x000D43DF
		public void PlayOnce()
		{
			this.Play();
			this._playOnce = true;
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x000D61EE File Offset: 0x000D43EE
		public void Pause()
		{
			this.SetIsPlaying(false);
		}

		// Token: 0x06003409 RID: 13321 RVA: 0x000D61F7 File Offset: 0x000D43F7
		public void Play()
		{
			this.Stop();
			this.Resume();
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x000D6205 File Offset: 0x000D4405
		public void Resume()
		{
			this.SetIsPlaying(true);
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x000D6210 File Offset: 0x000D4410
		public void Stop()
		{
			this.SetIsPlaying(false);
			this._curAnimTime = (float)this.BeginKey;
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			if (firstMesh != null)
			{
				firstMesh.MorphTime = this._curAnimTime;
			}
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x000D6258 File Offset: 0x000D4458
		public void StopAndGoToEnd()
		{
			this.SetIsPlaying(false);
			this._curAnimTime = (float)this.EndKey;
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			if (firstMesh != null)
			{
				firstMesh.MorphTime = this._curAnimTime;
			}
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x000D629D File Offset: 0x000D449D
		public void SetAnimation(int beginKey, int endKey, float speed)
		{
			this.BeginKey = beginKey;
			this.EndKey = endKey;
			this.Speed = speed;
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x000D62B4 File Offset: 0x000D44B4
		public void SetAnimationSynched(int beginKey, int endKey, float speed)
		{
			if (beginKey != this.BeginKey || endKey != this.EndKey || speed != this.Speed)
			{
				this.BeginKey = beginKey;
				this.EndKey = endKey;
				this.Speed = speed;
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectVertexAnimation(base.Id, beginKey, endKey, speed));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
			}
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x000D6318 File Offset: 0x000D4518
		public void SetProgressSynched(float value)
		{
			if (MathF.Abs(this.Progress - value) > 0.0001f)
			{
				if (GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SetMissionObjectVertexAnimationProgress(base.Id, value));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				this.Progress = value;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x000D6365 File Offset: 0x000D4565
		// (set) Token: 0x06003411 RID: 13329 RVA: 0x000D6384 File Offset: 0x000D4584
		private float Progress
		{
			get
			{
				return (this._curAnimTime - (float)this.BeginKey) / (float)(this.EndKey - this.BeginKey);
			}
			set
			{
				this._curAnimTime = (float)this.BeginKey + value * (float)(this.EndKey - this.BeginKey);
				Mesh firstMesh = base.GameEntity.GetFirstMesh();
				if (firstMesh != null)
				{
					firstMesh.MorphTime = this._curAnimTime;
				}
			}
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x000D63D4 File Offset: 0x000D45D4
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			int count = this._animatedMeshes.Count;
			for (int i = 0; i < count; i++)
			{
				this._animatedMeshes[i].ReleaseEditDataUser();
			}
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x000D6414 File Offset: 0x000D4614
		protected internal override void OnEditorTick(float dt)
		{
			int componentCount = base.GameEntity.GetComponentCount(TaleWorlds.Engine.GameEntity.ComponentType.MetaMesh);
			bool flag = false;
			for (int i = 0; i < componentCount; i++)
			{
				MetaMesh metaMesh = base.GameEntity.GetComponentAtIndex(i, TaleWorlds.Engine.GameEntity.ComponentType.MetaMesh) as MetaMesh;
				for (int j = 0; j < metaMesh.MeshCount; j++)
				{
					int count = this._animatedMeshes.Count;
					bool flag2 = false;
					for (int k = 0; k < count; k++)
					{
						if (metaMesh.GetMeshAtIndex(j) == this._animatedMeshes[k])
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				this.RefreshEditDataUsers();
			}
			this.OnTick(dt);
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x000D64C8 File Offset: 0x000D46C8
		private void RefreshEditDataUsers()
		{
			foreach (Mesh mesh in this._animatedMeshes)
			{
				mesh.ReleaseEditDataUser();
			}
			this._animatedMeshes.Clear();
			int componentCount = base.GameEntity.GetComponentCount(TaleWorlds.Engine.GameEntity.ComponentType.MetaMesh);
			for (int i = 0; i < componentCount; i++)
			{
				MetaMesh metaMesh = base.GameEntity.GetComponentAtIndex(i, TaleWorlds.Engine.GameEntity.ComponentType.MetaMesh) as MetaMesh;
				for (int j = 0; j < metaMesh.MeshCount; j++)
				{
					Mesh meshAtIndex = metaMesh.GetMeshAtIndex(j);
					meshAtIndex.AddEditDataUser();
					meshAtIndex.HintVerticesDynamic();
					meshAtIndex.HintIndicesDynamic();
					this._animatedMeshes.Add(meshAtIndex);
					Mesh baseMesh = meshAtIndex.GetBaseMesh();
					if (baseMesh != null)
					{
						baseMesh.AddEditDataUser();
						this._animatedMeshes.Add(baseMesh);
					}
				}
			}
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000D65C8 File Offset: 0x000D47C8
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteIntToPacket(this.BeginKey, CompressionBasic.AnimationKeyCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.EndKey, CompressionBasic.AnimationKeyCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.Speed, CompressionBasic.VertexAnimationSpeedCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.Progress, CompressionBasic.AnimationProgressCompressionInfo);
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x000D661C File Offset: 0x000D481C
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			VertexAnimator.VertexAnimatorRecord vertexAnimatorRecord = (VertexAnimator.VertexAnimatorRecord)synchedMissionObjectReadableRecord.Item2;
			this.BeginKey = vertexAnimatorRecord.BeginKey;
			this.EndKey = vertexAnimatorRecord.EndKey;
			this.Speed = vertexAnimatorRecord.Speed;
			this.Progress = vertexAnimatorRecord.Progress;
		}

		// Token: 0x040015E3 RID: 5603
		public float Speed;

		// Token: 0x040015E4 RID: 5604
		public int BeginKey;

		// Token: 0x040015E5 RID: 5605
		public int EndKey;

		// Token: 0x040015E6 RID: 5606
		private bool _playOnce;

		// Token: 0x040015E7 RID: 5607
		private float _curAnimTime;

		// Token: 0x040015E8 RID: 5608
		private bool _isPlaying;

		// Token: 0x040015E9 RID: 5609
		private readonly List<Mesh> _animatedMeshes = new List<Mesh>();

		// Token: 0x0200065F RID: 1631
		[DefineSynchedMissionObjectType(typeof(VertexAnimator))]
		public struct VertexAnimatorRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000ADC RID: 2780
			// (get) Token: 0x060040E6 RID: 16614 RVA: 0x000FB30D File Offset: 0x000F950D
			// (set) Token: 0x060040E7 RID: 16615 RVA: 0x000FB315 File Offset: 0x000F9515
			public int BeginKey { get; private set; }

			// Token: 0x17000ADD RID: 2781
			// (get) Token: 0x060040E8 RID: 16616 RVA: 0x000FB31E File Offset: 0x000F951E
			// (set) Token: 0x060040E9 RID: 16617 RVA: 0x000FB326 File Offset: 0x000F9526
			public int EndKey { get; private set; }

			// Token: 0x17000ADE RID: 2782
			// (get) Token: 0x060040EA RID: 16618 RVA: 0x000FB32F File Offset: 0x000F952F
			// (set) Token: 0x060040EB RID: 16619 RVA: 0x000FB337 File Offset: 0x000F9537
			public float Speed { get; private set; }

			// Token: 0x17000ADF RID: 2783
			// (get) Token: 0x060040EC RID: 16620 RVA: 0x000FB340 File Offset: 0x000F9540
			// (set) Token: 0x060040ED RID: 16621 RVA: 0x000FB348 File Offset: 0x000F9548
			public float Progress { get; private set; }

			// Token: 0x060040EE RID: 16622 RVA: 0x000FB354 File Offset: 0x000F9554
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.BeginKey = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.AnimationKeyCompressionInfo, ref bufferReadValid);
				this.EndKey = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.AnimationKeyCompressionInfo, ref bufferReadValid);
				this.Speed = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.VertexAnimationSpeedCompressionInfo, ref bufferReadValid);
				this.Progress = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AnimationProgressCompressionInfo, ref bufferReadValid);
				return bufferReadValid;
			}
		}
	}
}
