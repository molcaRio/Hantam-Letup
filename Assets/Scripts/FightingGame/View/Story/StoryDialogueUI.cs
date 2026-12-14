using System.Collections.Generic;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.View
{
    /// <summary>
    /// Visual-Novel Comic Dialogue & Interactive Choice Renderer for Story Mode:
    /// - Displays full-bleed Story artwork backdrop with slow cinematic zoom & dramatic screen shake
    /// - Left & Right character portraits with active-speaker highlight and slide-in animation
    /// - Typewriter text effect with instant-complete on click / Enter / Space / J
    /// - Interactive branching dialogue choices that dynamically insert follow-up banter and grant morale/ULT bonuses!
    /// </summary>
    public class StoryDialogueUI
    {
        private const float CHARS_PER_SEC = 58f;

        private readonly List<DialogueLine> _lines = new List<DialogueLine>();
        private int _lineIndex;
        private float _revealChars;
        private float _lineElapsed;
        private int _selectedChoiceIndex;
        private int _currentArenaIndex;
        private int _heroId;
        private int _opponentId;
        private bool _active;

        private GUIStyle _dialogueTextStyle;

        public bool IsActive => _active;

        public void BeginSequence(List<DialogueLine> lines, int heroId, int opponentId, int arenaIndex)
        {
            _lines.Clear();
            if (lines != null) _lines.AddRange(lines);
            _lineIndex = 0;
            _revealChars = 0f;
            _lineElapsed = 0f;
            _selectedChoiceIndex = 0;
            _heroId = heroId;
            _opponentId = opponentId;
            _currentArenaIndex = arenaIndex;
            _active = _lines.Count > 0;
        }

        public void Stop()
        {
            _active = false;
            _lines.Clear();
        }

        /// <summary>
        /// Advances typewriter & handles keyboard/web-joystick input.
        /// Returns true when the entire dialogue sequence has finished.
        /// </summary>
        public bool UpdateInput(StoryRunState run)
        {
            if (!_active || _lineIndex >= _lines.Count)
            {
                _active = false;
                return true;
            }

            DialogueLine cur = _lines[_lineIndex];
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _lineElapsed += dt;
            int totalChars = cur.Text != null ? cur.Text.Length : 0;
            if (_revealChars < totalChars)
            {
                _revealChars = Mathf.Min(totalChars, _revealChars + CHARS_PER_SEC * dt);
            }

            bool fullyRevealed = _revealChars >= totalChars;
            bool hasChoices = cur.Choices != null && cur.Choices.Length > 0;

            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;

            // Fast skip entire dialogue with Tab / Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _active = false;
                return true;
            }

            if (fullyRevealed && hasChoices)
            {
                if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || web.Up)
                {
                    _selectedChoiceIndex = (_selectedChoiceIndex - 1 + cur.Choices.Length) % cur.Choices.Length;
                }
                else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) || web.Down)
                {
                    _selectedChoiceIndex = (_selectedChoiceIndex + 1) % cur.Choices.Length;
                }
                else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                         Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || web.Confirm)
                {
                    ApplyChoice(run, cur, _selectedChoiceIndex);
                }
                return false;
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || web.Confirm)
            {
                if (!fullyRevealed)
                {
                    _revealChars = totalChars;
                }
                else
                {
                    return AdvanceLine();
                }
            }

            return false;
        }

        private bool AdvanceLine()
        {
            _lineIndex++;
            _revealChars = 0f;
            _lineElapsed = 0f;
            _selectedChoiceIndex = 0;
            if (_lineIndex >= _lines.Count)
            {
                _active = false;
                return true;
            }
            return false;
        }

        private void ApplyChoice(StoryRunState run, DialogueLine currentLine, int choiceIdx)
        {
            if (currentLine.Choices == null || choiceIdx < 0 || choiceIdx >= currentLine.Choices.Length) return;
            DialogueChoice ch = currentLine.Choices[choiceIdx];

            if (run != null)
            {
                run.MoraleScore += ch.MoraleDelta;
                if (ch.IsBoldChoice) run.BoldChoices++;
                else run.CalmChoices++;
                if (ch.SuperMeterBonus > 0)
                {
                    run.PendingSuperMeterBonus = Mathf.Min(FightGameState.MAX_SUPER_METER, run.PendingSuperMeterBonus + ch.SuperMeterBonus);
                }
            }

            // Dynamically insert Hero follow-up & Opponent/Narrator reaction right after this line!
            int insertAt = _lineIndex + 1;
            ref readonly var hero = ref FighterRoster.Get(_heroId);

            if (!string.IsNullOrEmpty(ch.HeroFollowUp))
            {
                _lines.Insert(insertAt++, new DialogueLine
                {
                    SpeakerName = hero.Name,
                    SpeakerRole = hero.Archetype.ToUpperInvariant(),
                    SpeakerCharId = _heroId,
                    Side = SpeakerSide.Left,
                    Backdrop = currentLine.Backdrop,
                    Text = ch.HeroFollowUp
                });
            }

            if (!string.IsNullOrEmpty(ch.EnemyReaction))
            {
                bool hasOppSpeaker = _opponentId >= 0 && currentLine.Backdrop != DialogueBackdropKind.IntroSchoolGate;
                if (hasOppSpeaker)
                {
                    ref readonly var opp = ref FighterRoster.Get(_opponentId);
                    _lines.Insert(insertAt, new DialogueLine
                    {
                        SpeakerName = opp.Name,
                        SpeakerRole = _opponentId == StoryRunState.KEPALA_SEKOLAH_ID ? "FINAL BOSS · CRIMSON PRINCIPAL" : opp.Archetype.ToUpperInvariant(),
                        SpeakerCharId = _opponentId,
                        Side = SpeakerSide.Right,
                        Backdrop = currentLine.Backdrop,
                        ScreenShake = true,
                        Text = ch.EnemyReaction
                    });
                }
                else
                {
                    _lines.Insert(insertAt, new DialogueLine
                    {
                        SpeakerName = "NARATOR",
                        SpeakerRole = ch.Tag,
                        SpeakerCharId = -1,
                        Side = SpeakerSide.None,
                        Backdrop = currentLine.Backdrop,
                        Text = ch.EnemyReaction
                    });
                }
            }

            AdvanceLine();
        }

        /// <summary>
        /// Draws the comic dialogue overlay. Returns true when finished (e.g. Skip clicked or last line clicked).
        /// </summary>
        public bool Draw(StoryRunState run)
        {
            if (!_active || _lineIndex >= _lines.Count) return true;

            ArcadeStyleUI.EnsureInit();
            StoryAssetCache.EnsureLoaded();

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);
            DialogueLine cur = _lines[_lineIndex];

            // 1. Cinematic Artwork Backdrop with subtle zoom & optional impact shake
            float shakeX = 0f, shakeY = 0f;
            if (cur.ScreenShake && _lineElapsed < 0.35f)
            {
                float mag = (1f - _lineElapsed / 0.35f) * 10f * scale;
                shakeX = Mathf.Sin(Time.unscaledTime * 75f) * mag;
                shakeY = Mathf.Cos(Time.unscaledTime * 65f) * mag * 0.7f;
            }

            Texture2D bg = StoryAssetCache.GetBackdrop(cur.Backdrop, _currentArenaIndex);
            if (bg != null)
            {
                float pad = cur.ScreenShake ? 12f * scale : 0f;
                GUI.DrawTexture(new Rect(-pad + shakeX, -pad + shakeY, w + pad * 2f, h + pad * 2f), bg, ScaleMode.ScaleAndCrop);
            }
            else
            {
                ArcadeStyleUI.DrawBlueprintGrid(w, h);
            }

            // Atmospheric comic vignette so portraits & text pop cleanly
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.03f, 0.02f, 0.07f, 0.42f));
            ArcadeStyleUI.DrawRect(new Rect(0, h * 0.56f, w, h * 0.44f), new Color(0.02f, 0.02f, 0.05f, 0.62f));

            // 2. Top-Right Skip Button
            float skipW = Mathf.Clamp(142f * scale, 100f, 175f);
            float skipH = Mathf.Clamp(34f * scale, 26f, 42f);
            if (ArcadeStyleUI.DrawSkewedButton(new Rect(w - skipW - 18f * scale, 16f * scale, skipW, skipH), "LEWATI ⏭", false, scale,
                customFontSize: Mathf.Clamp(Mathf.RoundToInt(14f * scale), 10, 18)))
            {
                _active = false;
                return true;
            }

            // Top-Left Progress Pill
            ArcadeStyleUI.DrawModeRibbon(
                new Rect(18f * scale, 16f * scale, Mathf.Clamp(230f * scale, 160f, 280f), skipH),
                $"DIALOG STORY  ({_lineIndex + 1}/{_lines.Count})",
                scale,
                -2f,
                ArcadeStyleUI.HotYellow);

            // 3. Left & Right Character Portraits
            DrawSpeakerPortrait(w, h, scale, _heroId, isLeft: true, isSpeaking: cur.Side == SpeakerSide.Left, activeCharId: cur.SpeakerCharId);
            if (_opponentId >= 0)
            {
                int rightId = cur.Side == SpeakerSide.Right && cur.SpeakerCharId >= 0 ? cur.SpeakerCharId : _opponentId;
                DrawSpeakerPortrait(w, h, scale, rightId, isLeft: false, isSpeaking: cur.Side == SpeakerSide.Right, activeCharId: cur.SpeakerCharId);
            }
            else if (cur.Side == SpeakerSide.Right && cur.SpeakerCharId >= 0)
            {
                DrawSpeakerPortrait(w, h, scale, cur.SpeakerCharId, isLeft: false, isSpeaking: true, activeCharId: cur.SpeakerCharId);
            }

            // 4. Bottom Comic Dialogue Panel
            float boxW = Mathf.Min(w * 0.88f, 1060f * scale);
            float boxH = Mathf.Clamp(168f * scale, 124f, 200f);
            float boxX = (w - boxW) * 0.5f;
            float boxY = h - boxH - 22f * scale;
            Rect boxRect = new Rect(boxX, boxY, boxW, boxH);

            Color speakerAccent = GetSpeakerAccent(cur);
            ArcadeStyleUI.DrawAccentCard(boxRect, scale, speakerAccent);
            ArcadeStyleUI.DrawBorder(boxRect, new Color(speakerAccent.r, speakerAccent.g, speakerAccent.b, 0.72f), 2.5f);

            // Speaker Nameplate Tab sitting on top-left of dialogue box
            float tabW = Mathf.Clamp(320f * scale, 220f, 410f);
            float tabH = Mathf.Clamp(36f * scale, 26f, 44f);
            Rect nameTab = new Rect(boxRect.x + 14f * scale, boxRect.y - tabH + 4f * scale, tabW, tabH);
            ArcadeStyleUI.DrawRect(new Rect(nameTab.x + 3f, nameTab.y + 3f, nameTab.width, nameTab.height), ArcadeStyleUI.InkBlack);
            ArcadeStyleUI.DrawRect(nameTab, speakerAccent);
            ArcadeStyleUI.DrawBorder(nameTab, ArcadeStyleUI.InkBlack, 2.2f);
            ArcadeStyleUI.DrawBodyText(new Rect(nameTab.x + 12f * scale, nameTab.y, nameTab.width - 24f * scale, nameTab.height),
                cur.SpeakerName,
                Mathf.Clamp(Mathf.RoundToInt(19f * scale), 13, 24),
                ArcadeStyleUI.InkBlack,
                TextAnchor.MiddleLeft,
                italic: true);

            if (!string.IsNullOrEmpty(cur.SpeakerRole))
            {
                ArcadeStyleUI.DrawBodyText(
                    new Rect(nameTab.xMax + 14f * scale, boxRect.y - 26f * scale, boxRect.width - tabW - 36f * scale, 24f * scale),
                    cur.SpeakerRole,
                    Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17),
                    ArcadeStyleUI.HotYellow,
                    TextAnchor.MiddleLeft,
                    italic: true);
            }

            // Typewriter body text
            if (_dialogueTextStyle == null)
            {
                _dialogueTextStyle = new GUIStyle(GUI.skin.label)
                {
                    font = ArcadeStyleUI.BodyFont,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true,
                    alignment = TextAnchor.UpperLeft
                };
            }
            _dialogueTextStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(22f * scale), 14, 27);
            _dialogueTextStyle.normal.textColor = Color.white;

            string fullText = cur.Text ?? "";
            int showCount = Mathf.Clamp(Mathf.FloorToInt(_revealChars), 0, fullText.Length);
            string shownText = fullText.Substring(0, showCount);
            bool fullyRevealed = showCount >= fullText.Length;

            GUI.Label(new Rect(boxRect.x + 24f * scale, boxRect.y + 18f * scale, boxRect.width - 48f * scale, boxRect.height - 46f * scale),
                shownText, _dialogueTextStyle);

            // 5. Interactive Choices Overlay OR Next Prompt
            bool hasChoices = cur.Choices != null && cur.Choices.Length > 0;
            if (fullyRevealed && hasChoices)
            {
                DrawInteractiveChoices(w, boxRect.y, scale, run, cur);
            }
            else
            {
                float blink = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 6f);
                Color prevCol = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, blink);
                ArcadeStyleUI.DrawBodyText(
                    new Rect(boxRect.xMax - 280f * scale, boxRect.yMax - 30f * scale, 260f * scale, 24f * scale),
                    fullyRevealed ? "KLIK / ENTER / J  LANJUT ▼" : "KLIK / ENTER  PERCEPAT ►",
                    Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17),
                    ArcadeStyleUI.HotYellow,
                    TextAnchor.MiddleRight,
                    italic: true);
                GUI.color = prevCol;

                // Clicking anywhere on the dialogue box advances or completes text
                if (GUI.Button(boxRect, GUIContent.none, GUIStyle.none))
                {
                    if (!fullyRevealed)
                    {
                        _revealChars = fullText.Length;
                    }
                    else
                    {
                        return AdvanceLine();
                    }
                }
            }

            return false;
        }

        private void DrawSpeakerPortrait(float w, float h, float scale, int charId, bool isLeft, bool isSpeaking, int activeCharId)
        {
            if (charId < 0) return;
            Texture2D card = StoryAssetCache.GetFighterCard(charId);
            if (card == null) return;

            float pW = Mathf.Clamp(235f * scale, 150f, 290f);
            float pH = Mathf.Clamp(295f * scale, 190f, 360f);
            float slide = isSpeaking ? Mathf.Min(1f, _lineElapsed * 6.5f) : 1f;
            float offsetSlide = (1f - slide) * 28f * scale * (isLeft ? -1f : 1f);
            float pop = isSpeaking ? 1.05f : 0.94f;
            float drawW = pW * pop;
            float drawH = pH * pop;

            float x = isLeft
                ? 44f * scale + offsetSlide
                : w - 44f * scale - drawW + offsetSlide;
            float y = h - Mathf.Clamp(168f * scale, 124f, 200f) - drawH - 12f * scale;
            Rect r = new Rect(x, y, drawW, drawH);

            Color prev = GUI.color;
            GUI.color = isSpeaking ? Color.white : new Color(0.50f, 0.52f, 0.60f, 0.85f);

            // Comic panel frame behind portrait
            ArcadeStyleUI.DrawRect(new Rect(r.x - 4f, r.y - 4f, r.width + 8f, r.height + 8f), ArcadeStyleUI.InkBlack);
            if (!isLeft)
            {
                Matrix4x4 prevM = GUI.matrix;
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), r.center);
                GUI.DrawTexture(r, card, ScaleMode.ScaleAndCrop);
                GUI.matrix = prevM;
            }
            else
            {
                GUI.DrawTexture(r, card, ScaleMode.ScaleAndCrop);
            }

            Color borderCol = isSpeaking
                ? (isLeft ? ArcadeStyleUI.P1Cyan : ArcadeStyleUI.P2Orange)
                : new Color(0.35f, 0.38f, 0.46f, 0.7f);
            ArcadeStyleUI.DrawBorder(r, borderCol, isSpeaking ? 3.5f : 1.5f);
            GUI.color = prev;
        }

        private void DrawInteractiveChoices(float w, float dialogueTopY, float scale, StoryRunState run, DialogueLine cur)
        {
            float btnW = Mathf.Min(w * 0.66f, 760f * scale);
            float btnH = Mathf.Clamp(54f * scale, 40f, 64f);
            float gap = 12f * scale;
            int count = cur.Choices.Length;
            float totalH = count * btnH + (count - 1) * gap;
            float startY = dialogueTopY - totalH - 46f * scale;
            float startX = (w - btnW) * 0.5f;

            // Header prompt above choices
            ArcadeStyleUI.DrawModeRibbon(
                new Rect((w - 280f * scale) * 0.5f, startY - 34f * scale, 280f * scale, 26f * scale),
                "PILIH RESPONSMU (INTERAKSI)",
                scale,
                -1.5f,
                ArcadeStyleUI.StaminaMint);

            Vector2 mp = Event.current.mousePosition;
            for (int i = 0; i < count; i++)
            {
                DialogueChoice ch = cur.Choices[i];
                Rect row = new Rect(startX, startY + i * (btnH + gap), btnW, btnH);
                if (row.Contains(mp) && Event.current.type == EventType.Repaint)
                {
                    _selectedChoiceIndex = i;
                }

                bool sel = i == _selectedChoiceIndex;
                Color bg = sel ? new Color(0.14f, 0.08f, 0.03f, 0.96f) : new Color(0.05f, 0.06f, 0.12f, 0.94f);
                Color border = sel ? ArcadeStyleUI.HotYellow : new Color(0.55f, 0.60f, 0.72f, 0.7f);

                ArcadeStyleUI.DrawRect(new Rect(row.x + 4f, row.y + 4f, row.width, row.height), new Color(0f, 0f, 0f, 0.6f));
                ArcadeStyleUI.DrawRect(row, bg);
                ArcadeStyleUI.DrawRect(new Rect(row.x, row.y, 7f * scale, row.height), sel ? ArcadeStyleUI.HotOrange : ArcadeStyleUI.P1Cyan);
                ArcadeStyleUI.DrawBorder(row, border, sel ? 3f : 1.8f);

                // Choice text
                ArcadeStyleUI.DrawBodyText(
                    new Rect(row.x + 18f * scale, row.y + 4f * scale, row.width - 210f * scale, row.height - 8f * scale),
                    ch.Label,
                    Mathf.Clamp(Mathf.RoundToInt(16f * scale), 11, 20),
                    sel ? ArcadeStyleUI.HotYellow : Color.white,
                    TextAnchor.MiddleLeft);

                // Choice effect tag pill on right
                Rect tagRect = new Rect(row.xMax - 188f * scale, row.y + 10f * scale, 176f * scale, row.height - 20f * scale);
                ArcadeStyleUI.DrawRect(tagRect, ch.IsBoldChoice ? ArcadeStyleUI.HotOrange : ArcadeStyleUI.P1Cyan);
                ArcadeStyleUI.DrawBodyText(tagRect, ch.Tag, Mathf.Clamp(Mathf.RoundToInt(11f * scale), 8, 14),
                    ArcadeStyleUI.InkBlack, TextAnchor.MiddleCenter, italic: true);

                if (GUI.Button(row, GUIContent.none, GUIStyle.none))
                {
                    ApplyChoice(run, cur, i);
                    return;
                }
            }
        }

        private static Color GetSpeakerAccent(DialogueLine line)
        {
            if (line.SpeakerCharId < 0) return ArcadeStyleUI.HotYellow;
            if (line.SpeakerCharId == StoryRunState.KEPALA_SEKOLAH_ID) return ArcadeStyleUI.HpRed;
            return line.Side == SpeakerSide.Left ? ArcadeStyleUI.P1Cyan : ArcadeStyleUI.P2Orange;
        }
    }
}
