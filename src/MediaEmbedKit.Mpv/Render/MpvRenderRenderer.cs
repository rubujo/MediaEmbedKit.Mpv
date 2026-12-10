using System;

namespace MediaEmbedKit.Mpv.Render;

/// <summary>
/// 指定 libmpv render API 使用的視訊 renderer。
/// </summary>
public enum MpvRenderRenderer
{
    /// <summary>
    /// 交由 libmpv 依預設順序自動選擇（優先 <c>gpu-next</c>，不支援時退回 <c>gpu</c>）；不傳入此參數。
    /// </summary>
    Default = 0,

    /// <summary>
    /// 指定使用 <c>gpu-next</c> renderer；需要 libmpv C API 2.7 以上版本。
    /// </summary>
    GpuNext = 1,

    /// <summary>
    /// 指定使用 <c>gpu</c> renderer；需要 libmpv C API 2.7 以上版本。
    /// </summary>
    Gpu = 2
}

/// <summary>
/// 提供 <see cref="MpvRenderRenderer"/> 的內部轉換輔助方法。
/// </summary>
internal static class MpvRenderRendererExtensions
{
    /// <summary>
    /// 將 <see cref="MpvRenderRenderer"/> 轉換為對應的 libmpv 原生 renderer 名稱。
    /// </summary>
    /// <param name="renderer">
    /// 要轉換的 renderer 列舉值。
    /// </param>
    /// <returns>
    /// 對應的原生名稱；若為 <see cref="MpvRenderRenderer.Default"/> 則傳回 <see langword="null"/>。
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// 當 <paramref name="renderer"/> 不是已定義的 <see cref="MpvRenderRenderer"/> 成員時擲出。
    /// </exception>
    public static string? ToNativeName(this MpvRenderRenderer renderer)
    {
        return renderer switch
        {
            MpvRenderRenderer.Default => null,
            MpvRenderRenderer.GpuNext => "gpu-next",
            MpvRenderRenderer.Gpu => "gpu",
            _ => throw new ArgumentOutOfRangeException(nameof(renderer), renderer, "不支援的 MpvRenderRenderer 列舉值。")
        };
    }
}
