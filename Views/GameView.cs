using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Game.Models;

namespace Game.Views
{
    public class GameView : Control
    {
        private const int HudHeight = 64;
        private const int TimerSize = 40;
        private const int TimerGap = 6;
        private const int RuleRowHeight = 46;

        private static readonly Font hudFont = new Font("Segoe UI", 14, FontStyle.Bold);
        private static readonly Font scoreFont = new Font("Segoe UI", 18, FontStyle.Bold);
        private static readonly Font smallFont = new Font("Segoe UI", 10, FontStyle.Bold);
        private static readonly Font ruleFont = new Font("Segoe UI", 11, FontStyle.Bold);
        private static readonly Font popupFont = new Font("Segoe UI", 18, FontStyle.Bold);
        private static readonly Font subtitleFont = new Font("Segoe UI", 22, FontStyle.Bold);
        private static readonly Font titleFont = new Font("Segoe UI", 28, FontStyle.Bold);

        private static readonly Brush hudBackground = new SolidBrush(Color.FromArgb(170, 31, 31, 31));
        private static readonly Brush overlayBrush = new SolidBrush(Color.FromArgb(150, 31, 31, 31));
        private static readonly Brush screenBackground = new SolidBrush(Color.FromArgb(235, 31, 31, 31));
        private static readonly Brush accentBrush = new SolidBrush(Color.FromArgb(244, 143, 177));
        private static readonly Brush grayBrush = new SolidBrush(Color.FromArgb(190, 190, 190));
        private static readonly Brush magnetGlowBrush = new SolidBrush(Color.FromArgb(90, 244, 143, 177));
        private static readonly Brush shieldFillBrush = new SolidBrush(Color.FromArgb(70, 90, 160, 235));
        private static readonly Pen shieldPen = new Pen(Color.FromArgb(210, 130, 190, 250), 3);
        private static readonly Brush selectionFill = new SolidBrush(Color.FromArgb(70, 244, 143, 177));
        private static readonly Pen selectionPen = new Pen(Color.FromArgb(244, 143, 177), 3);
        private static readonly Brush timerBase = new SolidBrush(Color.FromArgb(200, 40, 40, 40));
        private static readonly Pen timerRing = new Pen(Color.FromArgb(200, 255, 255, 255), 2);

        private static readonly Color magnetColor = Color.FromArgb(255, 200, 220);
        private static readonly Color shieldColor = Color.FromArgb(170, 215, 255);
        private static readonly Color reverseColor = Color.FromArgb(215, 185, 250);
        private static readonly Color antiBonusColor = Color.FromArgb(225, 205, 185);
        private static readonly Color multiplierColor = Color.FromArgb(255, 225, 120);

        private static readonly StringFormat centered = new StringFormat { Alignment = StringAlignment.Center };
        private static readonly StringFormat leftMiddle = new StringFormat { LineAlignment = StringAlignment.Center };

        private static readonly Rectangle[] dollSlots = CreateSlots(GameModel.DollCount, 120, 125, 89, 110);
        private static readonly Rectangle[] wardrobeSlots = CreateSlots(GameModel.WardrobeCount, 150, 300, 120, 120);

        private static readonly (string Text, Image[] Icons)[] ruleRows = CreateRuleRows();

        private readonly GameModel model;

        public event System.Action<int> DollChosen;
        public event System.Action<int> WardrobeChosen;

        public Button PlayButton { get; }
        public Button ChooseButton { get; }
        public Button RulesButton { get; }
        public Button PlayAgainButton { get; }
        public Button ChangeButton { get; }
        public Button StartButton { get; }
        public Button BackButton { get; }
        public Button ResumeButton { get; }
        public Button ExitButton { get; }

        public GameView(GameModel model)
        {
            this.model = model;
            this.model.StateChanged += OnModelStateChanged;
            DoubleBuffered = true;

            SetStyle(ControlStyles.Selectable, false);

            PlayButton = CreateButton("Играть", 130, 300, 340);
            ChooseButton = CreateButton("Выбрать куклу и гардеробную", 130, 360, 340);
            RulesButton = CreateButton("Правила", 130, 420, 340);
            PlayAgainButton = CreateButton("Играть снова", 130, 320, 340);
            ChangeButton = CreateButton("Сменить куклу и гардеробную", 130, 380, 340);
            StartButton = CreateButton("Начать игру", 130, 470, 160);
            BackButton = CreateButton("Назад", 220, 520, 160);
            ResumeButton = CreateButton("Продолжить", 210, 300, 180);
            ExitButton = CreateButton("Выйти из игры", 210, 355, 180);
            Controls.AddRange(new Control[]
            {
                PlayButton, ChooseButton, RulesButton, PlayAgainButton, ChangeButton,
                StartButton, BackButton, ResumeButton, ExitButton
            });
            UpdateButtons();
        }


        private static Rectangle ToRectangle(HitBox bounds)
        {
            return new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }

        private void OnModelStateChanged(object sender, System.EventArgs eventArgs)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke((System.Action)(() => { UpdateButtons(); Invalidate(); }));
                return;
            }
            UpdateButtons();
            Invalidate();
        }

        public void UpdateButtons()
        {
            var isIdle = !model.IsRunning;
            var isSubScreen = model.IsRulesScreenOpen || model.IsChoiceScreenOpen;
            var isMenuScreen = isIdle && !isSubScreen && !model.IsGameOver;
            var isGameOverScreen = isIdle && !isSubScreen && model.IsGameOver;

            PlayButton.Visible = isMenuScreen;
            ChooseButton.Visible = isMenuScreen;
            RulesButton.Visible = isMenuScreen;
            PlayAgainButton.Visible = isGameOverScreen;
            ChangeButton.Visible = isGameOverScreen;
            StartButton.Visible = isIdle && model.IsChoiceScreenOpen;
            BackButton.Visible = isIdle && isSubScreen;
            BackButton.Location = model.IsChoiceScreenOpen ? new Point(310, 470) : new Point(220, 520);
            ResumeButton.Visible = model.IsPaused;
            ExitButton.Visible = isMenuScreen || model.IsPaused;
            ExitButton.Location = model.IsPaused ? new Point(210, 355) : new Point(210, 475);
        }

        public int GetDollIndexAt(Point point)
        {
            return GetSlotIndexAt(dollSlots, 8, point);
        }

        public int GetWardrobeIndexAt(Point point)
        {
            return GetSlotIndexAt(wardrobeSlots, 6, point);
        }

        protected override void OnMouseDown(MouseEventArgs eventArgs)
        {
            base.OnMouseDown(eventArgs);
            if (!model.IsChoiceScreenOpen) return;
            var dollIndex = GetDollIndexAt(eventArgs.Location);
            if (dollIndex >= 0) DollChosen?.Invoke(dollIndex);
            var wardrobeIndex = GetWardrobeIndexAt(eventArgs.Location);
            if (wardrobeIndex >= 0) WardrobeChosen?.Invoke(wardrobeIndex);
        }

        protected override void OnPaint(PaintEventArgs eventArgs)
        {
            base.OnPaint(eventArgs);
            var graphics = eventArgs.Graphics;

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var background = ImageStorage.Wardrobes[System.Math.Max(0, System.Math.Min(ImageStorage.Wardrobes.Length - 1, model.SelectedWardrobe))];
            graphics.DrawImage(background, 0, 0, GameModel.FieldWidth, GameModel.FieldHeight);

            if (model.IsRulesScreenOpen)
            {
                DrawRules(graphics);
                return;
            }

            if (model.IsChoiceScreenOpen)
            {
                DrawChoice(graphics);
                return;
            }

            DrawPlayField(graphics);
            DrawHud(graphics);
            DrawStatusScreen(graphics);
        }

        private static Button CreateButton(string text, int x, int y, int width)
        {
            return new NoFocusButton
            {
                Text = text,
                Size = new Size(width, 44),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(244, 143, 177),
                ForeColor = Color.FromArgb(31, 31, 31),
                Font = hudFont,
                Cursor = Cursors.Hand,
                TabStop = false,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        private static Rectangle[] CreateSlots(int count, int step, int top, int width, int height)
        {
            var slots = new Rectangle[count];
            for (var i = 0; i < count; i++)
            {
                var x = GameModel.FieldWidth / 2 + (i - 1) * step - width / 2;
                slots[i] = new Rectangle(x, top, width, height);
            }

            return slots;
        }

        private static (string Text, Image[] Icons)[] CreateRuleRows()
        {
            return new[]
            {
                (
                    "Лови вещи: одежда +1, аксессуары +2, косметика +3. Пропущенная вещь отнимает жизнь.",
                    new[] { ImageStorage.Dress, ImageStorage.Bag, ImageStorage.Lipstick }
                ),
                (
                    "Не лови рваные и грязные вещи: поймаешь, потеряешь жизнь. Пропускать их можно.",
                    new[] { ImageStorage.BadShirt, ImageStorage.BadSock }
                ),
                ("Магнит, 6 секунд: притягивает вещи к кукле.", new[] { ImageStorage.Magnet }),
                ("Щит, 8 секунд: жизни не теряются.", new[] { ImageStorage.Shield }),
                ("Реверс, 6 секунд: управление наоборот.", new[] { ImageStorage.Reverse }),
                ("Антибонус, 6 секунд: падают только плохие вещи.", new[] { ImageStorage.AntiBonus }),
                ("Сердечко: добавляет одну жизнь, но не больше трёх.", new[] { ImageStorage.Heart }),
                ("Х5, 8 секунд: очки за вещи умножаются на 5.", new[] { ImageStorage.ScoreMultiplier })
            };
        }

        private static int GetSlotIndexAt(Rectangle[] slots, int margin, Point point)
        {
            for (var i = 0; i < slots.Length; i++)
            {
                if (Rectangle.Inflate(slots[i], margin, margin).Contains(point))
                {
                    return i;
                }
            }

            return -1;
        }

        private static Image GetItemImage(FallingItem item)
        {
            switch (item.Type)
            {
                case ItemType.Clothes:
                    return item.Variant == 0 ? ImageStorage.Dress : ImageStorage.Heels;
                case ItemType.Accessory:
                    return item.Variant == 0 ? ImageStorage.Bag : ImageStorage.Sunglasses;
                case ItemType.Cosmetics:
                    return item.Variant == 0 ? ImageStorage.Lipstick : ImageStorage.Perfume;
                case ItemType.Bad:
                    return item.Variant == 0 ? ImageStorage.BadShirt : ImageStorage.BadSock;
                case ItemType.Magnet:
                    return ImageStorage.Magnet;
                case ItemType.Shield:
                    return ImageStorage.Shield;
                case ItemType.Reverse:
                    return ImageStorage.Reverse;
                case ItemType.AntiBonus:
                    return ImageStorage.AntiBonus;
                case ItemType.ScoreMultiplier:
                    return ImageStorage.ScoreMultiplier;
                default:
                    return ImageStorage.Heart;
            }
        }

        private static void DrawItem(Graphics graphics, FallingItem item)
        {
            var state = graphics.Save();
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.TranslateTransform(item.X + item.Width / 2f, item.Y + item.Height / 2f);
            graphics.RotateTransform(item.Angle);
            graphics.DrawImage(GetItemImage(item), -item.Width / 2f, -item.Height / 2f, item.Width, item.Height);
            graphics.Restore(state);
        }

        private static void DrawIconFit(Graphics graphics, Image image, Rectangle box)
        {
            var scale = Math.Min((float)box.Width / image.Width, (float)box.Height / image.Height);
            var width = image.Width * scale;
            var height = image.Height * scale;
            var state = graphics.Save();

            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(image, box.X + (box.Width - width) / 2, box.Y + (box.Height - height) / 2, width, height);
            graphics.Restore(state);
        }

        private static void DrawBonusTimer(
            Graphics graphics, Image icon, BonusTimer timer, Color color, ref int x)
        {
            if (!timer.IsActive)
            {
                return;
            }

            var circle = new Rectangle(x, (HudHeight - TimerSize) / 2, TimerSize, TimerSize);
            graphics.FillEllipse(timerBase, circle);

            var sweep = (float)(360 * timer.Left);
            using var brush = new SolidBrush(color);
            graphics.FillPie(brush, circle, -90 + (360 - sweep), sweep);
            graphics.DrawEllipse(timerRing, circle);
            DrawIconFit(graphics, icon, Rectangle.Inflate(circle, -8, -8));
            x -= TimerSize + TimerGap;
        }

        private static void DrawOverlay(
            Graphics graphics, int top, string title, string firstLine, string secondLine)
        {
            graphics.FillRectangle(overlayBrush, 0, 0, GameModel.FieldWidth, GameModel.FieldHeight);
            graphics.DrawString(title, titleFont, accentBrush, new RectangleF(0, top, GameModel.FieldWidth, 60), centered);
            graphics.DrawString(firstLine, hudFont, Brushes.White, new RectangleF(0, top + 60, GameModel.FieldWidth, 30), centered);
            if (secondLine != null)
            {
                graphics.DrawString(secondLine, hudFont, Brushes.White, new RectangleF(0, top + 95, GameModel.FieldWidth, 30), centered);
            }
        }

        private static void DrawSelectionFrame(Graphics graphics, Rectangle slot, int margin)
        {
            var frame = Rectangle.Inflate(slot, margin, margin);
            graphics.FillRectangle(selectionFill, frame);
            graphics.DrawRectangle(selectionPen, frame);
        }

        private static void DrawChoiceRow(
            Graphics graphics, string caption, int captionTop,
            Rectangle[] slots, Image[] images, int selectedIndex, int frameMargin)
        {
            graphics.DrawString(caption, hudFont, Brushes.White, new RectangleF(0, captionTop, GameModel.FieldWidth, 30), centered);
            for (var i = 0; i < slots.Length; i++)
            {
                if (i == selectedIndex)
                {
                    DrawSelectionFrame(graphics, slots[i], frameMargin);
                }

                DrawIconFit(graphics, images[i], slots[i]);
            }
        }

        private static void DrawRule(Graphics graphics, int top, string text, Image[] icons)
        {
            var x = 40;
            foreach (var icon in icons)
            {
                DrawIconFit(graphics, icon, new Rectangle(x, top + 5, 40, 36));
                x += 46;
            }

            graphics.DrawString(text, ruleFont, Brushes.White, new RectangleF(190, top, 385, RuleRowHeight), leftMiddle);
        }

        private static void DrawRules(Graphics graphics)
        {
            graphics.FillRectangle(screenBackground, 0, 0, GameModel.FieldWidth, GameModel.FieldHeight);
            graphics.DrawString("Правила игры", titleFont, accentBrush, new RectangleF(0, 6, GameModel.FieldWidth, 50), centered);
            var top = 58;
            foreach (var (text, icons) in ruleRows)
            {
                DrawRule(graphics, top, text, icons);
                top += RuleRowHeight;
            }

            var controlsText = "Двигайся стрелками или A и D. Пауза: P или Esc. "
                + "Каждые 20 очков вещи падают быстрее и появляются чаще.";
            graphics.DrawString(controlsText, ruleFont, grayBrush, new RectangleF(40, top + 4, GameModel.FieldWidth - 80, 44), centered);
        }

        private void DrawChoice(Graphics graphics)
        {
            graphics.FillRectangle(screenBackground, 0, 0, GameModel.FieldWidth, GameModel.FieldHeight);
            graphics.DrawString(
                "Выбери куклу и гардеробную", subtitleFont, accentBrush,
                new RectangleF(0, 30, GameModel.FieldWidth, 40), centered);
            DrawChoiceRow(
                graphics, "Кукла: клик мышью или ← →", 85,
                dollSlots, ImageStorage.Dolls, model.SelectedDoll, 8);
            DrawChoiceRow(
                graphics, "Гардеробная: клик мышью или ↑ ↓", 265,
                wardrobeSlots, ImageStorage.Wardrobes, model.SelectedWardrobe, 6);
        }

        private void DrawPlayField(Graphics graphics)
        {
            foreach (var item in model.Items)
            {
                DrawItem(graphics, item);
            }

            if (model.MagnetTimer.IsActive)
            {
                graphics.FillEllipse(magnetGlowBrush, Rectangle.Inflate(ToRectangle(model.Doll.Bounds), 18, 14));
            }

            if (model.ShieldTimer.IsActive)
            {
                var bubble = Rectangle.Inflate(ToRectangle(model.Doll.Bounds), 26, 20);
                graphics.FillEllipse(shieldFillBrush, bubble);
                graphics.DrawEllipse(shieldPen, bubble);
            }

            graphics.DrawImage(ImageStorage.Dolls[System.Math.Max(0, System.Math.Min(ImageStorage.Dolls.Length - 1, model.SelectedDoll))], ToRectangle(model.Doll.Bounds));
            DrawPopups(graphics);
        }

        private void DrawPopups(Graphics graphics)
        {
            foreach (var popup in model.Popups)
            {
                var alpha = Math.Max(0, Math.Min(255, (int)(255 * popup.Opacity)));
                var area = new RectangleF(popup.X - 40, popup.Y, 80, 30);
                var shadowArea = new RectangleF(area.X + 2, area.Y + 2, area.Width, area.Height);
                var text = $"+{popup.Points}";
                using var shadowBrush = new SolidBrush(Color.FromArgb(alpha, 20, 20, 20));
                using var textBrush = new SolidBrush(Color.FromArgb(alpha, 255, 230, 120));
                graphics.DrawString(text, popupFont, shadowBrush, shadowArea, centered);
                graphics.DrawString(text, popupFont, textBrush, area, centered);
            }
        }

        private void DrawHud(Graphics graphics)
        {
            graphics.FillRectangle(hudBackground, 0, 0, GameModel.FieldWidth, HudHeight);
            graphics.DrawString($"Очки: {model.Score}", scoreFont, Brushes.White, 14, 8);
            graphics.DrawString($"Рекорд: {model.Record}", smallFont, grayBrush, 16, 38);

            for (var i = 0; i < model.Lives; i++)
            {
                var heartBox = new Rectangle(GameModel.FieldWidth / 2 + (i - 1) * 38 - 16, 16, 32, 32);
                DrawIconFit(graphics, ImageStorage.Heart, heartBox);
            }

            var x = GameModel.FieldWidth - 10 - TimerSize;
            DrawBonusTimer(graphics, ImageStorage.Magnet, model.MagnetTimer, magnetColor, ref x);
            DrawBonusTimer(graphics, ImageStorage.Shield, model.ShieldTimer, shieldColor, ref x);
            DrawBonusTimer(graphics, ImageStorage.Reverse, model.ReverseTimer, reverseColor, ref x);
            DrawBonusTimer(graphics, ImageStorage.AntiBonus, model.AntiBonusTimer, antiBonusColor, ref x);
            DrawBonusTimer(graphics, ImageStorage.ScoreMultiplier, model.MultiplierTimer, multiplierColor, ref x);
        }

        private void DrawStatusScreen(Graphics graphics)
        {
            if (model.IsPaused)
            {
                DrawOverlay(graphics, 190, "Пауза", "Продолжить: кнопка, P или Esc", null);
                return;
            }

            if (model.IsRunning)
            {
                return;
            }

            if (model.IsGameOver)
            {
                var recordLine = model.IsNewRecord ? "Новый рекорд!" : $"Рекорд: {model.Record}";
                DrawOverlay(graphics, 140, "Игра окончена", $"Ваши очки: {model.Score}", recordLine);
                return;
            }

            DrawOverlay(graphics, 170, "Кукла-модница", $"Рекорд: {model.Record}", null);
        }
    }
}
