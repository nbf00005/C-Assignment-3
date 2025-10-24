using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Assignment_3
{
    public partial class Assignment3Main : Form
    {
        private const int HAND_SIZE = 5;
        private const string FILE_EXTENSION = ".txt";

        private List<int> deckList = new List<int>();
        private int[] handArray = new int[HAND_SIZE];
        private Random rng = new Random();

        private PictureBox[] pictureBoxes;
        private CheckBox[] keepCheckBoxes;

        public Assignment3Main()
        {
            InitializeComponent();
            InitializeImageList();
            DealHand(); // Initial hand
        }

        private void InitializeImageList()
        {
            imlCard = new ImageList();
            imlCard.ImageSize = new System.Drawing.Size(100, 145);
            imlCard.ColorDepth = ColorDepth.Depth32Bit;

            // Load all card images
            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            for (int i = 0; i < 51; i++)
            {
                string path = Path.Combine(imagesFolder, $"p{i + 1}.png");
                if (File.Exists(path))
                    imlCard.Images.Add(System.Drawing.Image.FromFile(path));
                else
                    MessageBox.Show($"Missing image: {path}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Map PictureBoxes and CheckBoxes
            pictureBoxes = new PictureBox[] { pic1, pic2, pic3, pic4, pic5 };
            keepCheckBoxes = new CheckBox[] { chkKeep1, chkKeep2, chkKeep3, chkKeep4, chkKeep5 };

            // Clicking a PictureBox toggles the corresponding checkbox
            for (int i = 0; i < HAND_SIZE; i++)
            {
                int idx = i;
                pictureBoxes[i].Click += (s, e) => keepCheckBoxes[idx].Checked = !keepCheckBoxes[idx].Checked;
            }
        }

        private void DealHand()
        {
            // Rebuild and shuffle deck if empty
            if (deckList.Count == 0)
            {
                deckList.Clear();
                for (int i = 0; i < imlCard.Images.Count; i++)
                {
                    if (!Array.Exists(handArray, x => x == i))
                        deckList.Add(i);
                }
                Shuffle(deckList);
            }

            // Deal new cards for unchecked positions
            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (!keepCheckBoxes[i].Checked)
                {
                    if (deckList.Count > 0)
                    {
                        handArray[i] = deckList[0];
                        deckList.RemoveAt(0);
                    }
                    else
                    {
                        handArray[i] = -1; // No card left
                    }
                }
            }

            UpdateHandImages();
        }

        private void Shuffle(List<int> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
        }

        private void UpdateHandImages()
        {
            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (handArray[i] >= 0 && handArray[i] < imlCard.Images.Count)
                    pictureBoxes[i].Image = imlCard.Images[handArray[i]];
                else
                    pictureBoxes[i].Image = null;
            }
        }

        private void SaveHand()
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                dlg.DefaultExt = FILE_EXTENSION;
                dlg.Filter = "Text Files|*.txt|All Files|*.*";
                dlg.Title = "Save Poker Hand";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(dlg.FileName))
                    {
                        foreach (int card in handArray)
                            writer.WriteLine(card);
                    }
                }
            }
        }

        private void LoadHand()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                dlg.DefaultExt = FILE_EXTENSION;
                dlg.Filter = "Text Files|*.txt|All Files|*.*";
                dlg.Title = "Load Poker Hand";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = File.ReadAllLines(dlg.FileName);

                    // Reset hand
                    for (int i = 0; i < HAND_SIZE; i++)
                        handArray[i] = -1;

                    for (int i = 0; i < HAND_SIZE && i < lines.Length; i++)
                    {
                        if (int.TryParse(lines[i], out int cardIndex) &&
                            cardIndex >= 0 && cardIndex < imlCard.Images.Count)
                        {
                            handArray[i] = cardIndex;
                        }
                    }

                    // Reset checkboxes
                    for (int i = 0; i < HAND_SIZE; i++)
                        keepCheckBoxes[i].Checked = false;

                    // Rebuild deck excluding loaded hand
                    deckList.Clear();
                    for (int i = 0; i < imlCard.Images.Count; i++)
                        if (!Array.Exists(handArray, x => x == i))
                            deckList.Add(i);
                    Shuffle(deckList);

                    UpdateHandImages();
                }
            }
        }

        private void btnDeal_Click(object sender, EventArgs e) => DealHand();
        private void btnSave_Click(object sender, EventArgs e) => SaveHand();
        private void btnLoad_Click(object sender, EventArgs e) => LoadHand();
    }
}

