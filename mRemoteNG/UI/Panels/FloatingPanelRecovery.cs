using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
using mRemoteNG.App;
using mRemoteNG.Properties;
using mRemoteNG.UI.Window;
using WeifenLuo.WinFormsUI.Docking;
using Timer = System.Windows.Forms.Timer;

namespace mRemoteNG.UI.Panels
{
    /// <summary>
    /// Recovers floating panels (and connection tabs floated out of a panel) that
    /// have ended up off screen, e.g. after a monitor was disconnected.
    /// </summary>
    public static class FloatingPanelRecovery
    {
        /// <summary>
        /// How much of a window's title bar must be on a screen for it to count as reachable.
        /// </summary>
        private const int MinVisibleTitleBarWidth = 100;

        /// <summary>
        /// Windows raises several display change events in a burst and may still be
        /// rearranging windows when they arrive, so wait for things to settle.
        /// </summary>
        private const int DisplayChangeSettleMilliseconds = 1000;

        private static Timer _displayChangeTimer;

        /// <summary>
        /// Docks every floating panel back into the main window, and every floating
        /// connection tab back into its panel.
        /// </summary>
        public static void DockAllFloatingPanels(DockPanel mainDockPanel)
        {
            foreach (var dockPanel in GetDockPanels(mainDockPanel))
                DockFloatingContents(dockPanel);
        }

        public static bool HasFloatingPanels(DockPanel mainDockPanel)
        {
            return GetDockPanels(mainDockPanel).Any(dockPanel => GetFloatingContents(dockPanel).Any());
        }

        /// <summary>
        /// Moves every floating window whose title bar is not reachable back onto the nearest screen.
        /// </summary>
        public static void MoveOffscreenWindowsIntoView(DockPanel mainDockPanel)
        {
            foreach (var dockPanel in GetDockPanels(mainDockPanel))
            foreach (var floatWindow in dockPanel.FloatWindows.ToArray())
                MoveIntoViewIfNeeded(floatWindow);
        }

        /// <summary>
        /// Runs <see cref="MoveOffscreenWindowsIntoView"/> if the user opted in.
        /// </summary>
        public static void MoveOffscreenWindowsIntoViewIfEnabled(DockPanel mainDockPanel)
        {
            if (!Settings.Default.MoveOffscreenPanelsIntoView) return;

            try
            {
                MoveOffscreenWindowsIntoView(mainDockPanel);
            }
            catch (Exception ex)
            {
                Runtime.MessageCollector.AddExceptionMessage("Moving off-screen panels into view failed", ex);
            }
        }

        /// <summary>
        /// Moves the window hosting <paramref name="content"/> into view if it is floating
        /// off screen and the user opted in.
        /// </summary>
        public static void MoveIntoViewIfEnabled(IDockContent content)
        {
            if (!Settings.Default.MoveOffscreenPanelsIntoView) return;
            if (content?.DockHandler.DockState != DockState.Float) return;

            try
            {
                MoveIntoViewIfNeeded(content.DockHandler.FloatPane?.FloatWindow);
            }
            catch (Exception ex)
            {
                Runtime.MessageCollector.AddExceptionMessage("Moving off-screen panel into view failed", ex);
            }
        }

        /// <summary>
        /// Watches for display changes (monitors added/removed, resolution changes) and
        /// moves off-screen floating windows into view afterwards if the user opted in.
        /// Must be called from the UI thread.
        /// </summary>
        public static void WatchDisplayChanges(DockPanel mainDockPanel)
        {
            if (_displayChangeTimer != null) return;

            _displayChangeTimer = new Timer {Interval = DisplayChangeSettleMilliseconds};
            _displayChangeTimer.Tick += (sender, args) =>
            {
                _displayChangeTimer.Stop();
                MoveOffscreenWindowsIntoViewIfEnabled(mainDockPanel);
            };

            SystemEvents.DisplaySettingsChanged += (sender, args) =>
            {
                if (mainDockPanel.IsDisposed) return;
                if (mainDockPanel.InvokeRequired)
                    mainDockPanel.BeginInvoke((Action)RestartDisplayChangeTimer);
                else
                    RestartDisplayChangeTimer();
            };
        }

        private static void RestartDisplayChangeTimer()
        {
            _displayChangeTimer.Stop();
            _displayChangeTimer.Start();
        }

        /// <summary>
        /// Returns <paramref name="bounds"/> unchanged if at least part of its title bar is on one of the
        /// <paramref name="workingAreas"/>; otherwise returns bounds moved (and shrunk if needed) to fit
        /// entirely inside the nearest working area.
        /// </summary>
        public static Rectangle GetBoundsInView(Rectangle bounds, IReadOnlyCollection<Rectangle> workingAreas,
                                                int titleBarHeight)
        {
            if (workingAreas == null || workingAreas.Count == 0) return bounds;
            if (IsTitleBarReachable(bounds, workingAreas, titleBarHeight)) return bounds;

            var titleBarCenter = new Point(bounds.X + bounds.Width / 2, bounds.Y + titleBarHeight / 2);
            var target = workingAreas.OrderBy(area => DistanceSquared(area, titleBarCenter)).First();

            var width = Math.Min(bounds.Width, target.Width);
            var height = Math.Min(bounds.Height, target.Height);
            var x = Clamp(bounds.X, target.Left, target.Right - width);
            var y = Clamp(bounds.Y, target.Top, target.Bottom - height);
            return new Rectangle(x, y, width, height);
        }

        private static void MoveIntoViewIfNeeded(Form window)
        {
            if (window == null || window.IsDisposed || !window.Visible) return;
            if (window.WindowState != FormWindowState.Normal) return;

            var workingAreas = Screen.AllScreens.Select(screen => screen.WorkingArea).ToArray();
            var newBounds = GetBoundsInView(window.Bounds, workingAreas, SystemInformation.ToolWindowCaptionHeight);
            if (newBounds != window.Bounds)
                window.Bounds = newBounds;
        }

        private static bool IsTitleBarReachable(Rectangle bounds, IEnumerable<Rectangle> workingAreas,
                                                int titleBarHeight)
        {
            var titleBar = new Rectangle(bounds.X, bounds.Y, bounds.Width, Math.Max(1, titleBarHeight));
            var minVisibleWidth = Math.Min(MinVisibleTitleBarWidth, titleBar.Width);
            var minVisibleHeight = Math.Max(1, titleBar.Height / 2);

            return workingAreas.Any(area =>
            {
                var visible = Rectangle.Intersect(area, titleBar);
                return visible.Width >= minVisibleWidth && visible.Height >= minVisibleHeight;
            });
        }

        private static long DistanceSquared(Rectangle area, Point point)
        {
            long dx = Math.Max(0, Math.Max(area.Left - point.X, point.X - (area.Right - 1)));
            long dy = Math.Max(0, Math.Max(area.Top - point.Y, point.Y - (area.Bottom - 1)));
            return dx * dx + dy * dy;
        }

        private static int Clamp(int value, int min, int max)
        {
            return Math.Max(min, Math.Min(value, max));
        }

        private static void DockFloatingContents(DockPanel dockPanel)
        {
            var floatingContents = GetFloatingContents(dockPanel).ToArray();
            if (floatingContents.Length == 0) return;

            dockPanel.SuspendLayout(true);
            try
            {
                foreach (var content in floatingContents)
                    Dock(content.DockHandler);
            }
            finally
            {
                dockPanel.ResumeLayout(true, true);
            }
        }

        private static void Dock(DockContentHandler handler)
        {
            // Same as double clicking the floating window's title bar: return to the pane it was floated from
            if (handler.CheckDockState(false) != DockState.Unknown)
            {
                handler.IsFloat = false;
                return;
            }

            // It has no pane to return to (e.g. a panel that was created floating)
            foreach (var dockState in new[] {DockState.Document, DockState.DockLeft})
            {
                if (!handler.IsDockStateValid(dockState)) continue;
                handler.DockState = dockState;
                return;
            }
        }

        private static IEnumerable<IDockContent> GetFloatingContents(DockPanel dockPanel)
        {
            return dockPanel.Contents.Where(content => content.DockHandler.DockState == DockState.Float);
        }

        /// <summary>
        /// The main window's dock panel plus the dock panel inside each connection panel,
        /// which hosts the connection tabs and any tabs floated out of it.
        /// </summary>
        private static IEnumerable<DockPanel> GetDockPanels(DockPanel mainDockPanel)
        {
            if (mainDockPanel == null || mainDockPanel.IsDisposed) yield break;

            yield return mainDockPanel;

            foreach (var connectionWindow in mainDockPanel.Contents.OfType<ConnectionWindow>().ToArray())
            {
                if (!connectionWindow.IsDisposed)
                    yield return connectionWindow.connDock;
            }
        }
    }
}
