using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Dalamud.Plugin.Services;
using Dalamud.Utility;
using ExpandedHotbars.Configuration;
using ExpandedHotbars.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ExpandedHotbars.Classes;

public sealed class HotbarController : IAsyncDisposable {
    private readonly Dictionary<HotbarConfig, HotbarOverlayNode> hotbarNodes = [];

    public HotbarController() {
        ThreadSafety.AssertMainThread();

        foreach (var hotbarConfig in System.Config.Hotbars) {
            AddHotbar(hotbarConfig);

            foreach (var feature in hotbarConfig.ExtraFeatures) {
                feature.OnEnable();
            }
        }
    }

    public async ValueTask DisposeAsync() {
        await IFramework.Get().Run(() => {
            foreach (var (config, node) in hotbarNodes) {
                foreach (var feature in config.ExtraFeatures) {
                    feature.OnDisable();
                    INativeOverlayProvider.Get().RemoveNode(node, 4);
                }
            }
        });
    }

    public unsafe void AddHotbar(HotbarConfig hotbarConfig) {
        ThreadSafety.AssertMainThread();

        var position = hotbarConfig.Position;

        // If using default position, set to middle of the screen.
        // Sorry to that one person that wants their hotbar to be at the top left of their screen for whatever reason, you're weird.
        if (hotbarConfig.Position == Vector2.Zero) {
            position = (Vector2)AtkStage.Instance()->ScreenSize / 2.0f;
        }

        var newHotbarNode = new HotbarOverlayNode {
            NodeId = hotbarConfig.GetNameHash(),
            Position = position,
            Config = hotbarConfig,
        };

        INativeOverlayProvider.Get().AddNode(newHotbarNode, 4);
        hotbarNodes[hotbarConfig] = newHotbarNode;
    }

    public void RemoveHotbar(HotbarConfig hotbarConfig) {
        ThreadSafety.AssertMainThread();

        INativeOverlayProvider.Get().RemoveNode(hotbarNodes[hotbarConfig], 4);
        hotbarNodes.Remove(hotbarConfig);
    }
}
