using System.Drawing;
using System.Windows.Forms;
using Game.Controllers;
using Game.Models;
using Game.Views;

namespace Game
{
    public class Form1 : Form
    {
        public Form1()
        {
            Text = "Кукла-модница";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(GameModel.FieldWidth, GameModel.FieldHeight);

            var model = new GameModel();
            var view = new GameView(model) { Dock = DockStyle.Fill };
            Controls.Add(view);

            var controller = new GameController(model, this);

            view.PlayButton.Click += (_, _) => controller.Start();
            view.ChooseButton.Click += (_, _) => controller.OpenChoice();
            view.ChangeButton.Click += (_, _) => controller.OpenChoice();
            view.RulesButton.Click += (_, _) => controller.OpenRules();
            view.BackButton.Click += (_, _) => controller.GoBack();
            view.StartButton.Click += (_, _) => controller.Start();
            view.PlayAgainButton.Click += (_, _) => controller.Start();
            view.ResumeButton.Click += (_, _) => controller.TogglePause();
            view.ExitButton.Click += (_, _) => Close();
            view.DollChosen += controller.SelectDoll;
            view.WardrobeChosen += controller.SelectWardrobe;
        }
    }
}
