using UnityEngine;

namespace Unified.UniversalBlur.Runtime
{
    public static class GlobalBlurOutput
    {
        public static RenderTexture CurrentBlurTexture { get; internal set; }
    }
}
