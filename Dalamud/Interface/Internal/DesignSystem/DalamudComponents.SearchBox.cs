using System.Numerics;

using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace Dalamud.Interface.Internal.DesignSystem;

/// <summary>
/// Private ImGui widgets for use inside Dalamud.
/// </summary>
internal static partial class DalamudComponents
{
    /// <summary>
    /// Draw a search input with an icon and clear button.
    /// </summary>
    /// <param name="id">The ID of the search box.</param>
    /// <param name="hint">Hint shown while the input is empty.</param>
    /// <param name="text">String holding the search input.</param>
    /// <param name="width">Total width, including icon and clear button.</param>
    /// <returns>True if the text was edited or cleared.</returns>
    internal static bool DrawSearchBox(string id, string hint, ref string text, float width)
    {
        using var idScope = ImRaii.PushId(id);

        var showClear = !string.IsNullOrEmpty(text);
        var height = ImGui.GetFrameHeight();
        var position = ImGui.GetCursorScreenPos();
        var iconPadding = ImGui.GetStyle().FramePadding.X;
        var iconWidth = height + iconPadding;

        ImGuiP.RenderFrame(
            position,
            position + new Vector2(width, height),
            ImGui.GetColorU32(ImGuiCol.FrameBg),
            true,
            ImGui.GetStyle().FrameRounding);

        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            var icon = FontAwesomeIcon.Search.ToIconString();
            var iconOffset = ((new Vector2(height) - ImGui.CalcTextSize(icon)) / 2) + new Vector2(iconPadding, 0);
            ImGui.GetWindowDrawList().AddText(position + iconOffset, ImGui.GetColorU32(ImGuiCol.TextDisabled), icon);
        }

        using var borderSize = ImRaii.PushStyle(ImGuiStyleVar.FrameBorderSize, 0f);

        bool changed;
        using (ImRaii.PushColor(ImGuiCol.FrameBg, Vector4.Zero))
        {
            var inputWidth = width - iconWidth;
            if (showClear)
                inputWidth -= height;

            ImGui.SetCursorScreenPos(position + new Vector2(iconWidth, 0));
            ImGui.SetNextItemWidth(inputWidth);
            changed = ImGui.InputTextWithHint("###input"u8, hint, ref text, 100, ImGuiInputTextFlags.AutoSelectAll);
        }

        if (!showClear)
            return changed;

        ImGui.SameLine();
        ImGui.SetCursorScreenPos(position + new Vector2(width - height, 0));

        using var buttonColor = ImRaii.PushColor(ImGuiCol.Button, Vector4.Zero);
        using var iconFont = ImRaii.PushFont(UiBuilder.IconFont);

        if (!ImGui.Button($"{FontAwesomeIcon.Times.ToIconString()}###clear", new Vector2(height)))
            return changed;

        text = string.Empty;
        return true;
    }
}
