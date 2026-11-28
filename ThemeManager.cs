using System;
using System.Windows;
using System.Windows.Media;

namespace Wavemaster
{
    public static class ThemeManager
    {
        /// <summary>
        /// アプリケーション全体に明るいモダンなテーマカラーを適用する
        /// </summary>
        public static void ApplyLightModernTheme(ResourceDictionary resources)
        {
            // 明るいモダンなパレット定義 (Tailwind CSS Slate / Blue ベース)
            resources["PrimaryColor"] = Color.FromRgb(37, 99, 235);      // #2563EB (鮮やかな青)
            resources["PrimaryHoverColor"] = Color.FromRgb(29, 78, 216);  // #1D4ED8
            resources["BackgroundColor"] = Color.FromRgb(248, 250, 252);  // #F8FAFC (明るい背景)
            resources["SurfaceColor"] = Color.FromRgb(255, 255, 255);     // #FFFFFF (カード・パネル背景)
            resources["BorderColor"] = Color.FromRgb(226, 232, 240);      // #E2E8F0 (枠線)
            resources["TextPrimaryColor"] = Color.FromRgb(30, 41, 59);    // #1E293B (主要文字)
            resources["TextSecondaryColor"] = Color.FromRgb(100, 116, 139); // #64748B (サブ文字)

            // アプリケーションのリソース辞書へ反映
            foreach (var key in resources.Keys)
            {
                if (resources[key] is Color color && resources.Contains(key.ToString() + "Brush"))
                {
                    if (resources[key.ToString() + "Brush"] is SolidColorBrush brush)
                    {
                        brush.Color = color;
                    }
                }
            }
        }
    }
}
