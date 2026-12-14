using System;
using UnityEngine;
using FightingGame.Simulation;
using FightingGame.WebJoystick;

namespace FightingGame.View
{
    /// <summary>
    /// Comic-book arcade QR Joystick Modal & top-right status pill matching Hantam Letup's UI style.
    /// Displays scannable P1 & P2 QR codes, LAN IP switcher, copyable URLs, and live input testers.
    /// </summary>
    public static class WebJoystickOverlayUI
    {
        private static string _cachedP1Url;
        private static string _cachedP2Url;
        private static Texture2D _p1QrTex;
        private static Texture2D _p2QrTex;
        private static string _copyToastText;
        private static float _copyToastUntil;

        private static readonly (FightInputFlags flag, string label)[] InputBadges =
        {
            (FightInputFlags.Left, "◀"),
            (FightInputFlags.Up, "▲"),
            (FightInputFlags.Down, "▼"),
            (FightInputFlags.Right, "▶"),
            (FightInputFlags.Light, "J"),
            (FightInputFlags.Heavy, "K"),
            (FightInputFlags.Special, "L"),
            (FightInputFlags.Taunt, "T")
        };

        /// <summary>
        /// Draws a compact QR Joystick status button directly to the left of DrawTopRightUtilities (Sound & Fullscreen).
        /// Returns true when clicked.
        /// </summary>
        public static bool DrawTopRightQrPill(float w, float scale)
        {
            ArcadeStyleUI.EnsureInit();
            var server = WebJoystickServer.EnsureInstance();

            float sz = Mathf.Clamp(40f * scale, 28f, 48f);
            float gap = 7f * scale;
            float top = 14f * scale;
            float right = w - 16f * scale;

            // Positioned left of Fullscreen + Sound buttons
            float utilLeftX = right - sz * 2f - gap * 2f;
            float pillW = Mathf.Clamp(112f * scale, 84f, 138f);
            Rect r = new Rect(utilLeftX - pillW, top, pillW, sz);

            bool p1 = server != null && server.IsSlotConnected(0);
            bool p2 = server != null && server.IsSlotConnected(1);
            bool hov = r.Contains(Event.current.mousePosition);

            string label = (p1 && p2) ? "QR: P1+P2"
                         : p1 ? "QR: P1 ✓"
                         : p2 ? "QR: P2 ✓"
                         : "QR JOYSTICK";

            Color borderCol = (p1 && p2) ? ArcadeStyleUI.StaminaMint
                            : p1 ? ArcadeStyleUI.P1Cyan
                            : p2 ? ArcadeStyleUI.P2Orange
                            : (hov ? ArcadeStyleUI.AccentYellow : new Color(1f, 1f, 1f, 0.45f));

            Color bgCol = hov
                ? new Color(0.16f, 0.12f, 0.24f, 0.96f)
                : new Color(0.045f, 0.035f, 0.105f, 0.90f);

            ArcadeStyleUI.DrawRect(new Rect(r.x + 2f, r.y + 3f, r.width, r.height), new Color(0f, 0f, 0f, 0.55f));
            ArcadeStyleUI.DrawRect(r, bgCol);
            ArcadeStyleUI.DrawRect(new Rect(r.x, r.y, 4f * scale, r.height), borderCol);
            ArcadeStyleUI.DrawBorder(r, borderCol, hov ? 2f : 1.5f);

            Color textCol = (p1 || p2) ? borderCol : (hov ? ArcadeStyleUI.AccentYellow : Color.white);
            ArcadeStyleUI.DrawBodyText(r, label, Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 17), textCol, TextAnchor.MiddleCenter, italic: true);

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        /// <summary>
        /// Draws the full QR Joystick overlay panel. Returns true when user clicks Kembali / closes modal.
        /// </summary>
        public static bool DrawModal(float w, float h, float scale, bool useSpeechBubbleBack = false, bool drawDimBackdrop = true)
        {
            ArcadeStyleUI.EnsureInit();
            var server = WebJoystickServer.EnsureInstance();

            bool closeRequested = false;

            if (drawDimBackdrop)
            {
                ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.035f, 0.024f, 0.106f, 0.86f));
            }

            // Title Heading
            float titleY = h * 0.045f;
            float titleH = Mathf.Clamp(62f * scale, 40f, 76f);
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, titleY, w, titleH),
                "JOYSTICK HP VIA QR",
                Mathf.Clamp(Mathf.RoundToInt(52f * scale), 28, 66),
                -2.8f,
                ArcadeStyleUI.ComicOrange,
                strokePx: 4f * scale,
                hotDropShadow: true);

            // Main dark comic card
            float cardW = Mathf.Min(940f * scale, w - 36f * scale);
            float cardH = Mathf.Min(500f * scale, h - titleY - titleH - 86f * scale);
            Rect card = new Rect((w - cardW) * 0.5f, titleY + titleH + 8f * scale, cardW, cardH);
            ArcadeStyleUI.DrawAccentCard(card, scale);

            float pad = 22f * scale;
            float innerX = card.x + pad;
            float innerW = card.width - pad * 2f;
            float curY = card.y + 14f * scale;

            int subFs = Mathf.Clamp(Mathf.RoundToInt(15.5f * scale), 10, 19);
            int smallFs = Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 16);

            // Instruction & Server Network Bar
            ArcadeStyleUI.DrawBodyText(
                new Rect(innerX, curY, innerW, 22f * scale),
                "Hubungkan HP & PC ke Wi-Fi / Hotspot yang sama, lalu scan QR pakai kamera HP",
                subFs, Color.white, TextAnchor.MiddleCenter);
            curY += 26f * scale;

            // Server status + IP Switcher strip
            float netBarH = Mathf.Clamp(32f * scale, 24f, 38f);
            Rect netBar = new Rect(innerX, curY, innerW, netBarH);
            ArcadeStyleUI.DrawRect(netBar, new Color(0.08f, 0.08f, 0.13f, 0.92f));
            ArcadeStyleUI.DrawBorder(netBar, new Color(1f, 1f, 1f, 0.14f), 1f);

            string statusMsg = server.IsRunning
                ? $"SERVER AKTIF  ·  {server.CurrentIp}:{server.Port}"
                : $"SERVER ERROR: {server.LastError}";
            Color statusCol = server.IsRunning ? ArcadeStyleUI.StaminaMint : ArcadeStyleUI.HpRed;
            ArcadeStyleUI.DrawBodyText(
                new Rect(netBar.x + 12f * scale, netBar.y, netBar.width * 0.56f, netBar.height),
                statusMsg, smallFs, statusCol, TextAnchor.MiddleLeft);

            float btnH = netBarH - 6f * scale;
            float refreshW = Mathf.Clamp(114f * scale, 84f, 134f);
            Rect refreshRect = new Rect(netBar.xMax - refreshW - 6f * scale, netBar.y + 3f * scale, refreshW, btnH);
            if (ArcadeStyleUI.DrawSkewedButton(refreshRect, "REFRESH IP", false, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 9, 14)))
            {
                server.RefreshNetworkIps();
                InvalidateQrCache();
            }

            if (server.AvailableIps.Count > 1)
            {
                float cycleW = Mathf.Clamp(156f * scale, 112f, 184f);
                Rect cycleRect = new Rect(refreshRect.x - cycleW - 8f * scale, netBar.y + 3f * scale, cycleW, btnH);
                string cycleLbl = $"GANTI IP ({server.SelectedIpIndex + 1}/{server.AvailableIps.Count})";
                if (ArcadeStyleUI.DrawSkewedButton(cycleRect, cycleLbl, false, scale, orangeVariant: true, customFontSize: Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 9, 14)))
                {
                    server.CycleIp();
                    InvalidateQrCache();
                }
            }

            curY += netBarH + 12f * scale;

            // Generate / fetch cached QR textures
            string p1Url = server.GetControllerUrl(1);
            string p2Url = server.GetControllerUrl(2);
            EnsureQrTextures(p1Url, p2Url);

            // Two side-by-side QR columns (P1 Cyan | P2 Orange)
            float colGap = 16f * scale;
            float colW = (innerW - colGap) * 0.5f;
            float colH = card.yMax - curY - 14f * scale;

            Rect p1Rect = new Rect(innerX, curY, colW, colH);
            Rect p2Rect = new Rect(innerX + colW + colGap, curY, colW, colH);

            DrawPlayerQrColumn(p1Rect, 0, "PLAYER 1", ArcadeStyleUI.P1Cyan, p1Url, _p1QrTex, server, scale);
            DrawPlayerQrColumn(p2Rect, 1, "PLAYER 2 (DUEL LOKAL)", ArcadeStyleUI.P2Orange, p2Url, _p2QrTex, server, scale);

            // Copy confirmation toast
            if (!string.IsNullOrEmpty(_copyToastText) && Time.unscaledTime < _copyToastUntil)
            {
                float tw = 260f * scale;
                float th = 28f * scale;
                Rect tr = new Rect((w - tw) * 0.5f, card.yMax - th - 6f * scale, tw, th);
                ArcadeStyleUI.DrawRect(tr, ArcadeStyleUI.InkBlack);
                ArcadeStyleUI.DrawBorder(tr, ArcadeStyleUI.AccentYellow, 1.5f);
                ArcadeStyleUI.DrawBodyText(tr, _copyToastText, smallFs, ArcadeStyleUI.AccentYellow, TextAnchor.MiddleCenter);
            }

            // Bottom KEMBALI button
            float backW = Mathf.Clamp(260f * scale, 180f, 320f);
            float backH = Mathf.Clamp(52f * scale, 36f, 60f);
            Rect backRect = new Rect((w - backW) * 0.5f, card.yMax + 14f * scale, backW, backH);
            bool backClicked = useSpeechBubbleBack
                ? ArcadeStyleUI.DrawSpeechBubbleButton(backRect, "KEMBALI (ESC)", true, scale)
                : ArcadeStyleUI.DrawSkewedButton(backRect, "KEMBALI (ESC)", true, scale);

            if (backClicked)
            {
                closeRequested = true;
            }

            return closeRequested;
        }

        private static void DrawPlayerQrColumn(
            Rect r,
            int slotIndex,
            string title,
            Color accent,
            string url,
            Texture2D qrTex,
            WebJoystickServer server,
            float scale)
        {
            bool connected = server.IsSlotConnected(slotIndex);
            string device = server.GetSlotDeviceName(slotIndex);
            long liveMask = server.GetSlotInputMask(slotIndex);

            // Column card background
            ArcadeStyleUI.DrawRect(r, new Color(0.06f, 0.06f, 0.105f, 0.94f));
            ArcadeStyleUI.DrawRect(new Rect(r.x, r.y, r.width, 4f * scale), accent);
            ArcadeStyleUI.DrawBorder(r, connected ? accent : new Color(1f, 1f, 1f, 0.16f), connected ? 2f : 1f);

            float pad = 12f * scale;
            float y = r.y + 10f * scale;
            int hdrFs = Mathf.Clamp(Mathf.RoundToInt(17f * scale), 11, 22);
            int smallFs = Mathf.Clamp(Mathf.RoundToInt(12.5f * scale), 9, 16);

            // Header row: Player label + connection status pill
            ArcadeStyleUI.DrawBodyText(new Rect(r.x + pad, y, r.width * 0.55f, 22f * scale), title, hdrFs, accent, TextAnchor.MiddleLeft, italic: true);

            string statusLabel = connected
                ? (string.IsNullOrEmpty(device) ? "TERHUBUNG" : $"AKTIF · {device}")
                : "MENUNGGU SCAN";
            Color badgeBg = connected ? new Color(0.08f, 0.34f, 0.22f, 0.95f) : new Color(0.14f, 0.13f, 0.20f, 0.95f);
            Color badgeTxt = connected ? ArcadeStyleUI.StaminaMint : new Color(0.75f, 0.75f, 0.84f, 0.9f);
            float badgeW = Mathf.Min(r.width * 0.44f, 168f * scale);
            Rect badgeRect = new Rect(r.xMax - pad - badgeW, y, badgeW, 22f * scale);
            ArcadeStyleUI.DrawRect(badgeRect, badgeBg);
            ArcadeStyleUI.DrawBorder(badgeRect, connected ? ArcadeStyleUI.StaminaMint : new Color(1f, 1f, 1f, 0.18f), 1f);
            ArcadeStyleUI.DrawBodyText(badgeRect, statusLabel, Mathf.Clamp(Mathf.RoundToInt(11f * scale), 8, 14), badgeTxt, TextAnchor.MiddleCenter);

            y += 28f * scale;

            // Reserve space at bottom for URL + buttons + live input strip
            float bottomReserve = 82f * scale;
            float qrAvailH = Mathf.Max(90f * scale, r.yMax - y - bottomReserve);
            float qrSz = Mathf.Min(qrAvailH, r.width - pad * 2f, 212f * scale);
            Rect qrFrame = new Rect(r.center.x - qrSz * 0.5f, y + (qrAvailH - qrSz) * 0.5f, qrSz, qrSz);

            // Crisp white backing card for fast mobile camera focus
            ArcadeStyleUI.DrawRect(new Rect(qrFrame.x - 4f, qrFrame.y - 4f, qrFrame.width + 8f, qrFrame.height + 8f), Color.white);
            ArcadeStyleUI.DrawBorder(new Rect(qrFrame.x - 5f, qrFrame.y - 5f, qrFrame.width + 10f, qrFrame.height + 10f), ArcadeStyleUI.InkBlack, 2f);
            if (qrTex != null)
            {
                GUI.DrawTexture(qrFrame, qrTex, ScaleMode.ScaleToFit);
            }

            // URL + Copy/Disconnect buttons
            float urlY = r.yMax - bottomReserve + 6f * scale;
            float actBtnW = connected ? 64f * scale : 0f;
            float copyBtnW = 68f * scale;
            float urlW = r.width - pad * 2f - copyBtnW - (connected ? actBtnW + 10f * scale : 6f * scale);

            Rect urlBox = new Rect(r.x + pad, urlY, urlW, 26f * scale);
            ArcadeStyleUI.DrawRect(urlBox, new Color(0.03f, 0.03f, 0.05f, 0.95f));
            ArcadeStyleUI.DrawBorder(urlBox, new Color(1f, 1f, 1f, 0.15f), 1f);
            ArcadeStyleUI.DrawBodyText(new Rect(urlBox.x + 6f * scale, urlBox.y, urlBox.width - 10f * scale, urlBox.height),
                url, Mathf.Clamp(Mathf.RoundToInt(11.5f * scale), 9, 14), Color.white, TextAnchor.MiddleLeft);

            Rect copyRect = new Rect(urlBox.xMax + 6f * scale, urlY, copyBtnW, 26f * scale);
            if (ArcadeStyleUI.DrawSkewedButton(copyRect, "SALIN", false, scale, customFontSize: Mathf.Clamp(Mathf.RoundToInt(11f * scale), 8, 13)))
            {
                GUIUtility.systemCopyBuffer = url;
                _copyToastText = $"URL P{slotIndex + 1} disalin ke clipboard!";
                _copyToastUntil = Time.unscaledTime + 2.2f;
            }

            if (connected)
            {
                Rect discRect = new Rect(copyRect.xMax + 4f * scale, urlY, actBtnW, 26f * scale);
                if (ArcadeStyleUI.DrawSkewedButton(discRect, "PUTUS", false, scale, orangeVariant: true, customFontSize: Mathf.Clamp(Mathf.RoundToInt(11f * scale), 8, 13)))
                {
                    server.DisconnectSlot(slotIndex);
                }
            }

            // Live Input Test Strip (lights up immediately when player touches phone joystick!)
            float stripY = urlY + 34f * scale;
            float stripH = 28f * scale;
            float stripW = r.width - pad * 2f;
            float cellGap = 4f * scale;
            float cellW = (stripW - cellGap * (InputBadges.Length - 1)) / InputBadges.Length;

            for (int i = 0; i < InputBadges.Length; i++)
            {
                bool active = FightInputReader.Has(liveMask, InputBadges[i].flag);
                Rect cell = new Rect(r.x + pad + i * (cellW + cellGap), stripY, cellW, stripH);
                ArcadeStyleUI.DrawRect(cell, active ? accent : new Color(0.11f, 0.11f, 0.17f, 0.92f));
                ArcadeStyleUI.DrawBorder(cell, active ? ArcadeStyleUI.InkBlack : new Color(1f, 1f, 1f, 0.15f), 1.2f);
                ArcadeStyleUI.DrawBodyText(cell, InputBadges[i].label, smallFs, active ? ArcadeStyleUI.InkBlack : new Color(0.68f, 0.70f, 0.78f, 0.85f), TextAnchor.MiddleCenter);
            }
        }

        private static void EnsureQrTextures(string p1Url, string p2Url)
        {
            if (_p1QrTex == null || _cachedP1Url != p1Url)
            {
                if (_p1QrTex != null) UnityEngine.Object.Destroy(_p1QrTex);
                _p1QrTex = BuildSafeQrTexture(p1Url);
                _cachedP1Url = p1Url;
            }

            if (_p2QrTex == null || _cachedP2Url != p2Url)
            {
                if (_p2QrTex != null) UnityEngine.Object.Destroy(_p2QrTex);
                _p2QrTex = BuildSafeQrTexture(p2Url);
                _cachedP2Url = p2Url;
            }
        }

        private static Texture2D BuildSafeQrTexture(string url)
        {
            try
            {
                return QrCodeGenerator.GenerateTexture(url, pixelsPerModule: 8, quietZone: 2);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[WebJoystickOverlayUI] QR generation failed for '{url}': {ex.Message}");
                return ArcadeStyleUI.WhiteTex;
            }
        }

        private static void InvalidateQrCache()
        {
            _cachedP1Url = null;
            _cachedP2Url = null;
        }
    }
}
