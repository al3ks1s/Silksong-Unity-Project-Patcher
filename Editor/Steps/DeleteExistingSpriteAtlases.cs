using Cysharp.Threading.Tasks;
using Nomnom.UnityProjectPatcher.Editor.Steps;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Silksong.ProjectPatcher.Editor.Steps
{
    public readonly struct DeleteExistingSpriteAtlases : IPatcherStep
    {

        // runs when its this step's turn
        // add async to await operations when needed
        public UniTask<StepResult> Run()
        {

            var atlases = AssetDatabase.FindAssets("t:SpriteAtlas", new string[] { "Assets/HollowKnightSilksong/Game" });
            var atlasesPaths = new List<string>();

            foreach (var atlas in atlases)
            {
                var atlasPath = AssetDatabase.GUIDToAssetPath(atlas);
                if (AssetDatabase.AssetPathExists(atlasPath))
                {
                    atlasesPaths.Add(atlasPath);
                }
            }

            var _ = new List<string>();
            AssetDatabase.DeleteAssets(atlasesPaths.ToArray(), _);

            Debug.Log($"{atlases.Length}");

            return UniTask.FromResult(StepResult.Success);
        }

        // runs when the executor succeeds or fails
        public void OnComplete(bool failed) { }
    }
}