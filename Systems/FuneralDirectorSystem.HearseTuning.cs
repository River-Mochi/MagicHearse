// <copyright file="FuneralDirectorSystem.HearseTuning.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/FuneralDirectorSystem.HearseTuning.cs
// Purpose: Hearse vehicle tuning on prefab entities (speed + accel/brake scaling).

namespace MagicHearse
{
    using Game.Prefabs;         // CarPrefab, HearseData
    using Game.Prefabs.Modes;   // Not used here; prevents vs 2026 Intellisense showing a gs error. 
    using Unity.Entities;       // Entity, RefRW, SystemAPI
    using Unity.Mathematics;    // math.*

    public sealed partial class FuneralDirectorSystem
    {
        private void ApplyHearseCarTuning(float speedScalar)
        {
            // Speed scales directly; accel/brake use sqrt to avoid extreme launch/stop behavior.
            float clampedSpeedScalar = math.max(0f, speedScalar);
            float accelBrakeScalar = math.sqrt(math.max(0.01f, clampedSpeedScalar));

            foreach ((RefRW<Game.Prefabs.CarData> car, Entity prefabEntity) in SystemAPI
                         .Query<RefRW<Game.Prefabs.CarData>>()
                         .WithAll<Game.Prefabs.PrefabData, Game.Prefabs.HearseData>()
                         .WithEntityAccess())
            {
                if (!TryGetCarBase(prefabEntity, out CarPrefab carPrefab))
                {
                    continue;
                }
                // Authoring is km/h; runtime CarData uses m/s.
                float baseMaxSpeedMs = carPrefab.m_MaxSpeed * (1f / 3.6f);
                CarData tuned = car.ValueRO;

                tuned.m_MaxSpeed = baseMaxSpeedMs <= 0f
                    ? 0f
                    : math.max(0.01f, baseMaxSpeedMs * clampedSpeedScalar);

                tuned.m_Acceleration = carPrefab.m_Acceleration <= 0f
                    ? 0f
                    : carPrefab.m_Acceleration * accelBrakeScalar;

                tuned.m_Braking = carPrefab.m_Braking <= 0f
                    ? 0f
                    : carPrefab.m_Braking * accelBrakeScalar;

                car.ValueRW = tuned;
            }
        }

        private bool TryGetCarBase(Entity prefabEntity, out CarPrefab carPrefab)
        {
            carPrefab = default!;

            if (!m_PrefabSystem.TryGetPrefab(prefabEntity, out PrefabBase prefabBase))
            {
                return false;
            }

            if (prefabBase is CarPrefab car)
            {
                carPrefab = car;
                return true;
            }

            return false;
        }

    }
}
