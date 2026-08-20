using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000359 RID: 857
	public class SpawnerEntityEditorHelper
	{
		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06003162 RID: 12642 RVA: 0x000C88AA File Offset: 0x000C6AAA
		// (set) Token: 0x06003163 RID: 12643 RVA: 0x000C88B2 File Offset: 0x000C6AB2
		public bool IsValid { get; private set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06003164 RID: 12644 RVA: 0x000C88BB File Offset: 0x000C6ABB
		// (set) Token: 0x06003165 RID: 12645 RVA: 0x000C88C3 File Offset: 0x000C6AC3
		public GameEntity SpawnedGhostEntity { get; private set; }

		// Token: 0x06003166 RID: 12646 RVA: 0x000C88CC File Offset: 0x000C6ACC
		public SpawnerEntityEditorHelper(ScriptComponentBehavior spawner)
		{
			this.spawner_ = spawner;
			if (this.AddGhostEntity(this.spawner_.GameEntity, this.GetGhostName()) != null)
			{
				this.SyncMatrixFrames(true);
				this.IsValid = true;
				return;
			}
			Debug.FailedAssert("No prefab found. Spawner script will remove itself.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\SpawnerEntityEditorHelper.cs", ".ctor", 75);
			spawner.GameEntity.RemoveScriptComponent(this.spawner_.ScriptComponent.Pointer, 11);
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x000C8974 File Offset: 0x000C6B74
		public GameEntity GetGhostEntityOrChild(string name)
		{
			if (this.SpawnedGhostEntity.Name == name)
			{
				return this.SpawnedGhostEntity;
			}
			List<GameEntity> source = new List<GameEntity>();
			this.SpawnedGhostEntity.GetChildrenRecursive(ref source);
			GameEntity gameEntity = source.FirstOrDefault((GameEntity x) => x.Name == name);
			if (gameEntity != null)
			{
				return gameEntity;
			}
			return null;
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x000C89E0 File Offset: 0x000C6BE0
		public void Tick(float dt)
		{
			if (this.SpawnedGhostEntity.Parent != this.spawner_.GameEntity)
			{
				this.IsValid = false;
				this.spawner_.GameEntity.RemoveScriptComponent(this.spawner_.ScriptComponent.Pointer, 12);
			}
			if (this.IsValid)
			{
				if (this.LockGhostParent)
				{
					MatrixFrame frame = this.SpawnedGhostEntity.GetFrame();
					MatrixFrame identity = MatrixFrame.Identity;
					bool flag = frame != identity;
					MatrixFrame identity2 = MatrixFrame.Identity;
					this.SpawnedGhostEntity.SetFrame(ref identity2, true);
					if (flag)
					{
						this.SpawnedGhostEntity.UpdateTriadFrameForEditor();
					}
				}
				this.SyncMatrixFrames(false);
				if (this._ghostMovementMode)
				{
					this.UpdateGhostMovement(dt);
				}
			}
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x000C8A98 File Offset: 0x000C6C98
		public void GivePermission(string childName, SpawnerEntityEditorHelper.Permission permission, Action<float> onChangeFunction)
		{
			this._stableChildrenPermissions.Add(Tuple.Create<string, SpawnerEntityEditorHelper.Permission, Action<float>>(childName, permission, onChangeFunction));
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000C8AB0 File Offset: 0x000C6CB0
		private void ApplyPermissions()
		{
			using (List<Tuple<string, SpawnerEntityEditorHelper.Permission, Action<float>>>.Enumerator enumerator = this._stableChildrenPermissions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Tuple<string, SpawnerEntityEditorHelper.Permission, Action<float>> item = enumerator.Current;
					KeyValuePair<string, MatrixFrame> keyValuePair = this.stableChildrenFrames.Find((KeyValuePair<string, MatrixFrame> x) => x.Key == item.Item1);
					MatrixFrame frame = this.GetGhostEntityOrChild(item.Item1).GetFrame();
					if (!frame.NearlyEquals(keyValuePair.Value, 1E-05f))
					{
						SpawnerEntityEditorHelper.PermissionType typeOfPermission = item.Item2.TypeOfPermission;
						if (typeOfPermission != SpawnerEntityEditorHelper.PermissionType.scale)
						{
							if (typeOfPermission == SpawnerEntityEditorHelper.PermissionType.rotation)
							{
								switch (item.Item2.PermittedAxis)
								{
								case SpawnerEntityEditorHelper.Axis.x:
								{
									MatrixFrame value = keyValuePair.Value;
									if (!frame.rotation.f.NearlyEquals(value.rotation.f, 1E-05f))
									{
										MatrixFrame value2 = keyValuePair.Value;
										if (!frame.rotation.u.NearlyEquals(value2.rotation.u, 1E-05f))
										{
											MatrixFrame value3 = keyValuePair.Value;
											if (frame.rotation.s.NearlyEquals(value3.rotation.s, 1E-05f))
											{
												this.ChangeStableChildMatrixFrame(item.Item1, frame);
												item.Item3(frame.rotation.GetEulerAngles().x);
											}
										}
									}
									break;
								}
								case SpawnerEntityEditorHelper.Axis.y:
								{
									MatrixFrame value = keyValuePair.Value;
									if (!frame.rotation.s.NearlyEquals(value.rotation.s, 1E-05f))
									{
										MatrixFrame value2 = keyValuePair.Value;
										if (!frame.rotation.u.NearlyEquals(value2.rotation.u, 1E-05f))
										{
											MatrixFrame value3 = keyValuePair.Value;
											if (frame.rotation.f.NearlyEquals(value3.rotation.f, 1E-05f))
											{
												this.ChangeStableChildMatrixFrame(item.Item1, frame);
												item.Item3(frame.rotation.GetEulerAngles().y);
											}
										}
									}
									break;
								}
								case SpawnerEntityEditorHelper.Axis.z:
								{
									MatrixFrame value = keyValuePair.Value;
									if (!frame.rotation.f.NearlyEquals(value.rotation.f, 1E-05f))
									{
										MatrixFrame value2 = keyValuePair.Value;
										if (!frame.rotation.s.NearlyEquals(value2.rotation.s, 1E-05f))
										{
											MatrixFrame value3 = keyValuePair.Value;
											if (frame.rotation.u.NearlyEquals(value3.rotation.u, 1E-05f))
											{
												this.ChangeStableChildMatrixFrame(item.Item1, frame);
												item.Item3(frame.rotation.GetEulerAngles().z);
											}
										}
									}
									break;
								}
								}
							}
						}
						else
						{
							MatrixFrame value = keyValuePair.Value;
							if (frame.origin.NearlyEquals(value.origin, 0.0001f))
							{
								Vec3 vec = frame.rotation.f.NormalizedCopy();
								MatrixFrame value2 = keyValuePair.Value;
								Vec3 vec2 = value2.rotation.f.NormalizedCopy();
								if (vec.NearlyEquals(vec2, 0.0001f))
								{
									vec = frame.rotation.u.NormalizedCopy();
									value2 = keyValuePair.Value;
									Vec3 vec3 = value2.rotation.u.NormalizedCopy();
									if (vec.NearlyEquals(vec3, 0.0001f))
									{
										vec = frame.rotation.s.NormalizedCopy();
										value2 = keyValuePair.Value;
										Vec3 vec4 = value2.rotation.s.NormalizedCopy();
										if (vec.NearlyEquals(vec4, 0.0001f))
										{
											switch (item.Item2.PermittedAxis)
											{
											case SpawnerEntityEditorHelper.Axis.x:
												value = keyValuePair.Value;
												if (!frame.rotation.f.NearlyEquals(value.rotation.f, 1E-05f))
												{
													this.ChangeStableChildMatrixFrame(item.Item1, frame);
													item.Item3(frame.rotation.f.Length);
												}
												break;
											case SpawnerEntityEditorHelper.Axis.y:
												value = keyValuePair.Value;
												if (!frame.rotation.s.NearlyEquals(value.rotation.s, 1E-05f))
												{
													this.ChangeStableChildMatrixFrame(item.Item1, frame);
													item.Item3(frame.rotation.s.Length);
												}
												break;
											case SpawnerEntityEditorHelper.Axis.z:
												value = keyValuePair.Value;
												if (!frame.rotation.u.NearlyEquals(value.rotation.u, 1E-05f))
												{
													this.ChangeStableChildMatrixFrame(item.Item1, frame);
													item.Item3(frame.rotation.u.Length);
												}
												break;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x000C9048 File Offset: 0x000C7248
		private void ChangeStableChildMatrixFrame(string childName, MatrixFrame matrixFrame)
		{
			this.stableChildrenFrames.RemoveAll((KeyValuePair<string, MatrixFrame> x) => x.Key == childName);
			KeyValuePair<string, MatrixFrame> item = new KeyValuePair<string, MatrixFrame>(childName, matrixFrame);
			this.stableChildrenFrames.Add(item);
			if (SpawnerEntityEditorHelper.HasField(this.spawner_, childName, true))
			{
				SpawnerEntityEditorHelper.SetSpawnerMatrixFrame(this.spawner_, childName, matrixFrame);
			}
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000C90BB File Offset: 0x000C72BB
		public void ChangeStableChildMatrixFrameAndApply(string childName, MatrixFrame matrixFrame, bool updateTriad = true)
		{
			this.ChangeStableChildMatrixFrame(childName, matrixFrame);
			this.GetGhostEntityOrChild(childName).SetFrame(ref matrixFrame, true);
			if (updateTriad)
			{
				this.SpawnedGhostEntity.UpdateTriadFrameForEditorForAllChildren();
			}
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000C90E4 File Offset: 0x000C72E4
		private GameEntity AddGhostEntity(WeakGameEntity parent, List<string> possibleEntityNames)
		{
			this.spawner_.GameEntity.RemoveAllChildren();
			foreach (string text in possibleEntityNames)
			{
				if (GameEntity.PrefabExists(text))
				{
					this.SpawnedGhostEntity = GameEntity.Instantiate(parent.Scene, text, true, true, "");
					break;
				}
			}
			if (this.SpawnedGhostEntity == null)
			{
				return null;
			}
			this.SpawnedGhostEntity.SetMobility(GameEntity.Mobility.Dynamic);
			this.SpawnedGhostEntity.EntityFlags |= EntityFlags.DontSaveToScene;
			parent.AddChild(this.SpawnedGhostEntity.WeakEntity, false);
			MatrixFrame identity = MatrixFrame.Identity;
			this.SpawnedGhostEntity.SetFrame(ref identity, true);
			this.GetChildrenInitialFrames();
			this.SpawnedGhostEntity.UpdateTriadFrameForEditorForAllChildren();
			return this.SpawnedGhostEntity;
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000C91D4 File Offset: 0x000C73D4
		private void SyncMatrixFrames(bool first)
		{
			this.ApplyPermissions();
			List<GameEntity> list = new List<GameEntity>();
			this.SpawnedGhostEntity.GetChildrenRecursive(ref list);
			using (List<GameEntity>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameEntity item = enumerator.Current;
					if (SpawnerEntityEditorHelper.HasField(this.spawner_, item.Name, false))
					{
						if (first)
						{
							MatrixFrame matrixFrame = (MatrixFrame)SpawnerEntityEditorHelper.GetFieldValue(this.spawner_, item.Name);
							if (!matrixFrame.IsZero)
							{
								item.SetFrame(ref matrixFrame, true);
							}
						}
						else
						{
							SpawnerEntityEditorHelper.SetSpawnerMatrixFrame(this.spawner_, item.Name, item.GetFrame());
						}
					}
					else
					{
						MatrixFrame value = this.stableChildrenFrames.Find((KeyValuePair<string, MatrixFrame> x) => x.Key == item.Name).Value;
						if (!value.NearlyEquals(item.GetFrame(), 1E-05f))
						{
							item.SetFrame(ref value, true);
							this.SpawnedGhostEntity.UpdateTriadFrameForEditorForAllChildren();
						}
					}
				}
			}
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000C9314 File Offset: 0x000C7514
		private void GetChildrenInitialFrames()
		{
			List<GameEntity> list = new List<GameEntity>();
			this.SpawnedGhostEntity.GetChildrenRecursive(ref list);
			foreach (GameEntity gameEntity in list)
			{
				if (!SpawnerEntityEditorHelper.HasField(this.spawner_, gameEntity.Name, false))
				{
					this.stableChildrenFrames.Add(new KeyValuePair<string, MatrixFrame>(gameEntity.Name, gameEntity.GetFrame()));
				}
			}
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000C93A0 File Offset: 0x000C75A0
		private List<string> GetGhostName()
		{
			string text = this.GetPrefabName();
			List<string> list = new List<string>();
			list.Add(text + "_ghost");
			text = text.Remove(text.Length - text.Split(new char[]
			{
				'_'
			}).Last<string>().Length - 1);
			list.Add(text + "_ghost");
			return list;
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x000C9408 File Offset: 0x000C7608
		public string GetPrefabName()
		{
			return this.spawner_.GameEntity.Name.Remove(this.spawner_.GameEntity.Name.Length - this.spawner_.GameEntity.Name.Split(new char[]
			{
				'_'
			}).Last<string>().Length - 1);
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x000C9478 File Offset: 0x000C7678
		public void SetupGhostMovement(string pathName)
		{
			this._ghostMovementMode = true;
			this._pathName = pathName;
			Path pathWithName = this.SpawnedGhostEntity.Scene.GetPathWithName(pathName);
			Vec3 scaleVector = this.SpawnedGhostEntity.GetFrame().rotation.GetScaleVector();
			this._tracker = new PathTracker(pathWithName, scaleVector);
			this._ghostObjectPosition = ((pathWithName != null) ? pathWithName.GetTotalLength() : 0f);
			this.SpawnedGhostEntity.UpdateTriadFrameForEditor();
			List<GameEntity> source = new List<GameEntity>();
			this.SpawnedGhostEntity.GetChildrenRecursive(ref source);
			this._wheels.Clear();
			this._wheels.AddRange(from x in source
			where x.HasTag("wheel")
			select x);
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x000C9540 File Offset: 0x000C7740
		public void SetEnableAutoGhostMovement(bool enableAutoGhostMovement)
		{
			this._enableAutoGhostMovement = enableAutoGhostMovement;
			if (!this._enableAutoGhostMovement && this._tracker.IsValid)
			{
				this._ghostObjectPosition = this._tracker.GetPathLength();
			}
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000C9570 File Offset: 0x000C7770
		private void UpdateGhostMovement(float dt)
		{
			if (this._tracker.HasChanged)
			{
				this.SetupGhostMovement(this._pathName);
				this._tracker.Advance(this._tracker.GetPathLength());
			}
			if (this.spawner_.GameEntity.IsSelectedOnEditor() || this.SpawnedGhostEntity.IsSelectedOnEditor())
			{
				if (this._tracker.IsValid)
				{
					float num = 10f;
					if (Input.DebugInput.IsShiftDown())
					{
						num = 1f;
					}
					if (Input.DebugInput.IsKeyDown(InputKey.MouseScrollUp))
					{
						this._ghostObjectPosition += dt * num;
					}
					else if (Input.DebugInput.IsKeyDown(InputKey.MouseScrollDown))
					{
						this._ghostObjectPosition -= dt * num;
					}
					if (this._enableAutoGhostMovement)
					{
						this._ghostObjectPosition += dt * num;
						if (this._ghostObjectPosition >= this._tracker.GetPathLength())
						{
							this._ghostObjectPosition = 0f;
						}
					}
					this._ghostObjectPosition = MBMath.ClampFloat(this._ghostObjectPosition, 0f, this._tracker.GetPathLength());
				}
				else
				{
					this._ghostObjectPosition = 0f;
				}
			}
			if (this._tracker.IsValid)
			{
				MatrixFrame globalFrame = this.spawner_.GameEntity.GetGlobalFrame();
				this._tracker.Advance(0f);
				MatrixFrame matrixFrame;
				Vec3 vec;
				this._tracker.CurrentFrameAndColor(out matrixFrame, out vec);
				if (globalFrame != matrixFrame)
				{
					this.spawner_.GameEntity.SetGlobalFrame(matrixFrame, true);
					this.spawner_.GameEntity.UpdateTriadFrameForEditor();
				}
				this._tracker.Advance(this._ghostObjectPosition);
				this._tracker.CurrentFrameAndColor(out matrixFrame, out vec);
				if (this._wheels.Count == 2)
				{
					matrixFrame = this.LinearInterpolatedIK(ref this._tracker);
				}
				if (globalFrame != matrixFrame)
				{
					this.SpawnedGhostEntity.SetGlobalFrame(matrixFrame, true);
					this.SpawnedGhostEntity.UpdateTriadFrameForEditor();
				}
				this._tracker.Reset();
				return;
			}
			MatrixFrame globalFrame2 = this.SpawnedGhostEntity.GetGlobalFrame();
			MatrixFrame globalFrame3 = this.spawner_.GameEntity.GetGlobalFrame();
			if (globalFrame2 != globalFrame3)
			{
				GameEntity spawnedGhostEntity = this.SpawnedGhostEntity;
				globalFrame2 = this.spawner_.GameEntity.GetGlobalFrame();
				spawnedGhostEntity.SetGlobalFrame(globalFrame2, true);
				this.SpawnedGhostEntity.UpdateTriadFrameForEditor();
			}
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000C97E0 File Offset: 0x000C79E0
		private MatrixFrame LinearInterpolatedIK(ref PathTracker pathTracker)
		{
			MatrixFrame matrixFrame;
			Vec3 vec;
			pathTracker.CurrentFrameAndColor(out matrixFrame, out vec);
			MatrixFrame matrixFrame2 = SiegeWeaponMovementComponent.FindGroundFrameForWheelsStatic(ref matrixFrame, 2.45f, 1.3f, this.SpawnedGhostEntity.WeakEntity, this._wheels, this.SpawnedGhostEntity.Scene);
			return MatrixFrame.Lerp(matrixFrame, matrixFrame2, vec.x);
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x000C9835 File Offset: 0x000C7A35
		private static object GetFieldValue(object src, string propName)
		{
			return src.GetType().GetField(propName).GetValue(src);
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x000C9849 File Offset: 0x000C7A49
		private static bool HasField(object obj, string propertyName, bool findRestricted)
		{
			return obj.GetType().GetField(propertyName) != null && (findRestricted || obj.GetType().GetField(propertyName).GetCustomAttribute<RestrictedAccess>() == null);
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x000C987C File Offset: 0x000C7A7C
		private static bool SetSpawnerMatrixFrame(object target, string propertyName, MatrixFrame value)
		{
			value.Fill();
			FieldInfo field = target.GetType().GetField(propertyName);
			if (field != null)
			{
				field.SetValue(target, value);
				return true;
			}
			return false;
		}

		// Token: 0x040014B4 RID: 5300
		private List<Tuple<string, SpawnerEntityEditorHelper.Permission, Action<float>>> _stableChildrenPermissions = new List<Tuple<string, SpawnerEntityEditorHelper.Permission, Action<float>>>();

		// Token: 0x040014B5 RID: 5301
		private ScriptComponentBehavior spawner_;

		// Token: 0x040014B6 RID: 5302
		private List<KeyValuePair<string, MatrixFrame>> stableChildrenFrames = new List<KeyValuePair<string, MatrixFrame>>();

		// Token: 0x040014B9 RID: 5305
		public bool LockGhostParent = true;

		// Token: 0x040014BA RID: 5306
		private bool _ghostMovementMode;

		// Token: 0x040014BB RID: 5307
		private PathTracker _tracker;

		// Token: 0x040014BC RID: 5308
		private float _ghostObjectPosition;

		// Token: 0x040014BD RID: 5309
		private string _pathName;

		// Token: 0x040014BE RID: 5310
		private bool _enableAutoGhostMovement;

		// Token: 0x040014BF RID: 5311
		private readonly List<GameEntity> _wheels = new List<GameEntity>();

		// Token: 0x02000639 RID: 1593
		public enum Axis
		{
			// Token: 0x0400211D RID: 8477
			x,
			// Token: 0x0400211E RID: 8478
			y,
			// Token: 0x0400211F RID: 8479
			z
		}

		// Token: 0x0200063A RID: 1594
		public enum PermissionType
		{
			// Token: 0x04002121 RID: 8481
			scale,
			// Token: 0x04002122 RID: 8482
			rotation
		}

		// Token: 0x0200063B RID: 1595
		public struct Permission
		{
			// Token: 0x0600409C RID: 16540 RVA: 0x000FACF7 File Offset: 0x000F8EF7
			public Permission(SpawnerEntityEditorHelper.PermissionType permission, SpawnerEntityEditorHelper.Axis axis)
			{
				this.TypeOfPermission = permission;
				this.PermittedAxis = axis;
			}

			// Token: 0x04002123 RID: 8483
			public SpawnerEntityEditorHelper.PermissionType TypeOfPermission;

			// Token: 0x04002124 RID: 8484
			public SpawnerEntityEditorHelper.Axis PermittedAxis;
		}
	}
}
