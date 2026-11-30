using System;
using System.Collections.Generic;
using Murim.Core.World;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Steps per-canopy opacity in response to figure obstruction without per-frame allocations.
    /// </summary>
    public sealed class CanopyFader
    {
        private readonly OccluderDef[] _fadeOccluders;
        private readonly SpriteRenderer[] _renderers;
        private readonly float[] _alphas;
        private readonly OcclusionTunables _tunables;

        public int FadeCount => _fadeOccluders.Length;

        public CanopyFader(BuiltWorld builtWorld, OcclusionTunables tunables)
        {
            if (builtWorld == null)
            {
                throw new ArgumentNullException(nameof(builtWorld));
            }

            _tunables = tunables;

            OccluderDef[] allOccluders = builtWorld.SortedOccluders;
            SpriteRenderer[] allRenderers = builtWorld.CanopyRenderers;
            int count = Math.Min(allOccluders.Length, allRenderers.Length);

            var fadeList = new List<OccluderDef>();
            var rendererList = new List<SpriteRenderer>();

            for (int i = 0; i < count; i++)
            {
                OccluderDef occ = allOccluders[i];
                SpriteRenderer renderer = allRenderers[i];
                if (occ.Mode == OcclusionMode.Fade && occ.HasCanopy && renderer != null)
                {
                    fadeList.Add(occ);
                    rendererList.Add(renderer);
                }
            }

            _fadeOccluders = fadeList.ToArray();
            _renderers = rendererList.ToArray();
            _alphas = new float[_fadeOccluders.Length];
            for (int i = 0; i < _alphas.Length; i++)
            {
                _alphas[i] = 1f;
            }
        }

        /// <summary>
        /// Updates every fadeable canopy against a figure at (<paramref name="fx"/>, <paramref name="fy"/>)
        /// and writes <see cref="SpriteRenderer.color"/> only when alpha changes.
        /// </summary>
        public void Tick(float fx, float fy, float dt)
        {
            for (int i = 0; i < _fadeOccluders.Length; i++)
            {
                bool obstructs = CanopyFadeRules.Obstructs(in _fadeOccluders[i], fx, fy);
                StepCanopy(i, obstructs, dt);
            }
        }

        /// <summary>
        /// Steps all canopies toward full opacity and returns <c>true</c> once every canopy is at exact alpha <c>1.0</c>.
        /// </summary>
        public bool TickClear(float dt)
        {
            bool allClear = true;
            for (int i = 0; i < _fadeOccluders.Length; i++)
            {
                if (StepCanopy(i, false, dt) != 1f)
                {
                    allClear = false;
                }
            }

            return allClear;
        }

        private float StepCanopy(int index, bool obstructs, float dt)
        {
            float prev = _alphas[index];
            float next = CanopyFadeRules.Step(prev, obstructs, dt, in _tunables);
            if (next != prev)
            {
                _alphas[index] = next;
                SpriteRenderer renderer = _renderers[index];
                if (renderer != null)
                {
                    renderer.color = new Color(1f, 1f, 1f, next);
                }
            }

            return next;
        }
    }
}
