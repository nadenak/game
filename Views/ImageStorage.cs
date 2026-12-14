using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Game.Views
{
    public static class ImageStorage
    {
        public static readonly Image[] Wardrobes = { Load("wardrobe.png"), Load("wardrobe2.png"), Load("wardrobe3.png") };
        public static readonly Image[] Dolls = { Load("doll.png"), Load("doll2.png"), Load("doll3.png") };
        public static readonly Image Dress = Load("dress.png");
        public static readonly Image Heels = Load("heels.png");
        public static readonly Image Bag = Load("bag.png");
        public static readonly Image Sunglasses = Load("sunglasses.png");
        public static readonly Image Lipstick = Load("lipstick.png");
        public static readonly Image Perfume = Load("perfume.png");
        public static readonly Image BadShirt = Load("bad_shirt.png");
        public static readonly Image BadSock = Load("bad_sock.png");
        public static readonly Image Magnet = Load("magnet.png");
        public static readonly Image Shield = Load("shield.png");
        public static readonly Image Reverse = Load("reverse.png");
        public static readonly Image Heart = Load("heart.png");
        public static readonly Image AntiBonus = Load("antibonus.png");
        public static readonly Image ScoreMultiplier = Load("multiplier.png");

        private static Image Load(string name)
        {
            var path = Path.Combine(Application.StartupPath, "Images", name);
            if (File.Exists(path))
            {
                try { return Image.FromFile(path); }
                catch (System.ArgumentException) { }
                catch (System.IO.IOException) { }
                catch (System.OutOfMemoryException) { }
            }
            return CreatePlaceholder();
        }

        private static Image CreatePlaceholder()
        {
            var bitmap = new Bitmap(64, 64);
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.FromArgb(244, 143, 177), 4))
            using (var font = new Font("Segoe UI", 24, FontStyle.Bold))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.FromArgb(55, 55, 65));
                graphics.DrawRectangle(pen, 3, 3, 58, 58);
                graphics.DrawString("?", font, Brushes.White, 13, 9);
            }
            return bitmap;
        }
    }
}
