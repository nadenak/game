using System;
using System.Windows.Forms;
using Game.Models;
using Timer = System.Windows.Forms.Timer;

namespace Game.Controllers
{
    public class GameController
    {
        private readonly GameModel model;
        private readonly Form form;
        private readonly Timer timer = new Timer { Interval = 20 };
        private bool isLeftPressed;
        private bool isRightPressed;
        private bool isUpPressed;
        private bool isDownPressed;

        public GameController(GameModel model, Form form)
        {
            this.model = model;
            this.form = form;

            form.KeyPreview = true;
            form.KeyDown += OnKeyDown;
            form.KeyUp += OnKeyUp;
            timer.Tick += OnTick;

        }

        public void Start()
        {
            model.Start();
            isLeftPressed = false;
            isRightPressed = false;
            isUpPressed = false;
            isDownPressed = false;

            form.Focus();
            timer.Start();
        }

        private static bool IsLeftKey(Keys key)
        {
            return key == Keys.Left || key == Keys.A;
        }

        private static bool IsRightKey(Keys key)
        {
            return key == Keys.Right || key == Keys.D;
        }

        private static bool IsUpKey(Keys key)
        {
            return key == Keys.Up || key == Keys.W;
        }

        private static bool IsDownKey(Keys key)
        {
            return key == Keys.Down || key == Keys.S;
        }

        private static bool IsPauseKey(Keys key)
        {
            return key == Keys.P || key == Keys.Escape;
        }

        private static int GetCyclicIndex(int current, int count, int step)
        {
            return (current + step + count) % count;
        }

        public void OpenChoice()
        {
            model.OpenChoice();
        }

        public void OpenRules()
        {
            model.OpenRules();
        }

        public void GoBack()
        {
            model.GoBack();
        }

        public void TogglePause()
        {
            if (!model.IsRunning)
            {
                return;
            }

            model.TogglePause();
            timer.Enabled = !model.IsPaused;
        }

        private void OnTick(object sender, EventArgs eventArgs)
        {
            if (isLeftPressed)
                model.MoveDollLeft();

            if (isRightPressed)
                model.MoveDollRight();

            model.Update();
            if (model.IsGameOver)
            {
                timer.Stop();
            }

        }

        public void SelectDoll(int index) => model.SelectDoll(index);
        public void SelectWardrobe(int index) => model.SelectWardrobe(index);

        private void OnKeyDown(object sender, KeyEventArgs keyArgs)
        {
            var key = keyArgs.KeyCode;

            if (model.IsRulesScreenOpen)
            {
                if (key == Keys.Escape)
                {
                    GoBack();
                }

                return;
            }

            if (model.IsChoiceScreenOpen)
            {
                HandleChoiceKey(key);
                return;
            }

            if (!model.IsRunning)
            {
                return;
            }

            if (IsPauseKey(key))
            {
                TogglePause();
                return;
            }

            RememberPressedKey(key);
        }

        private void HandleChoiceKey(Keys key)
        {
            if (key == Keys.Escape)
            {
                GoBack();
                return;
            }

            if (IsLeftKey(key) && !isLeftPressed)
                model.SelectDoll(GetCyclicIndex(model.SelectedDoll, GameModel.DollCount, -1));
            else if (IsRightKey(key) && !isRightPressed)
                model.SelectDoll(GetCyclicIndex(model.SelectedDoll, GameModel.DollCount, 1));
            else if (IsUpKey(key) && !isUpPressed)
                model.SelectWardrobe(GetCyclicIndex(model.SelectedWardrobe, GameModel.WardrobeCount, -1));
            else if (IsDownKey(key) && !isDownPressed)
                model.SelectWardrobe(GetCyclicIndex(model.SelectedWardrobe, GameModel.WardrobeCount, 1));

            RememberPressedKey(key);
        }

        private void RememberPressedKey(Keys key)
        {
            isLeftPressed = isLeftPressed || IsLeftKey(key);
            isRightPressed = isRightPressed || IsRightKey(key);
            isUpPressed = isUpPressed || IsUpKey(key);
            isDownPressed = isDownPressed || IsDownKey(key);
        }

        private void OnKeyUp(object sender, KeyEventArgs keyArgs)
        {
            var key = keyArgs.KeyCode;
            if (IsLeftKey(key))
                isLeftPressed = false;

            if (IsRightKey(key))
                isRightPressed = false;

            if (IsUpKey(key))
                isUpPressed = false;

            if (IsDownKey(key))
                isDownPressed = false;
        }
    }
}
