using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FileExplorer_240075
{
    public partial class FormTextEditor : Form
    {
        string filePath;
        bool changed = false;
        public FormTextEditor(string path)
        {
            InitializeComponent();
            filePath = path;
            this.Text = Path.GetFileName(path) + " - Notepad";

            try
            {
                rtbText.Text = File.ReadAllText(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open");

                rtbText.ReadOnly = true;
                itemSave.Enabled = false;
            }

            changed = false;
        }

        private void rtbText_TextChanged(object sender, EventArgs e)
        {
            changed = true;
        }

        private void itemSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private bool SaveFile()
        {
            try
            {
                File.WriteAllText(filePath, rtbText.Text.Replace("\n", Environment.NewLine));
                changed = false;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save");
                return false;
            }
        }

        private void FormTextEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (changed == false)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Guardar as alterações?", "Notepad",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
            else if (answer == DialogResult.Yes && SaveFile() == false)
            {
                e.Cancel = true;
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }
        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }
        private void ToggleStyle(FontStyle style)
        {
            Font current = rtbText.SelectionFont ?? rtbText.Font;

            rtbText.SelectionFont = new Font(current, current.Style ^ style);
            rtbText.Focus();
        }
    }
}
