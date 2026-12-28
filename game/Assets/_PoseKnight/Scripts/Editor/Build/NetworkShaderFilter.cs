using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace PoseKnight.Editor.Build
{
    /// <summary>
    /// Unity's package for neural networks puts all of its shaders into the finished game. This leaves out two groups
    /// that the game never runs and that print warnings: the way for graphics cards without compute shaders, where the
    /// processor does the work instead, and combinations of which the package says itself that nobody may use them.
    /// </summary>
    internal sealed class NetworkShaderFilter : IPreprocessShaders, IPreprocessComputeShaders
    {
        private const string ForOldCards = "com.unity.ai.inference/Runtime/Core/Resources/Sentis/PixelShaders/";
        private const string Convolution = "ConvGeneric";
        private const string TransposedOutput = "OutTransposed";
        private const string InGroups = "GROUP_OC_PER_GROUP_LT_ANYVARIANTS";

        // The package looks this one up when it starts, whether a network needs it or not.
        private const string FourierTransform = "Hidden/Sentis/STFT";

        public int callbackOrder => 0;

        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
        {
            if (shader.name != FourierTransform && AssetDatabase.GetAssetPath(shader).Contains(ForOldCards))
            {
                variants.Clear();

                // Unity compiles one combination of every shader when it imports it. Its complaints about that one
                // would turn up in the build, although nothing of the shader is left in the game.
                ShaderUtil.ClearShaderMessages(shader);
            }
        }

        public void OnProcessComputeShader(ComputeShader shader, string kernelName, IList<ShaderCompilerData> variants)
        {
            if (shader.name != Convolution || !kernelName.Contains(TransposedOutput))
            {
                return;
            }

            var inGroups = new LocalKeyword(shader, InGroups);
            for (int i = variants.Count - 1; i >= 0; i--)
            {
                if (variants[i].shaderKeywordSet.IsEnabled(inGroups))
                {
                    variants.RemoveAt(i);
                }
            }
        }
    }
}
