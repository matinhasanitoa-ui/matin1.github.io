using System;
using System.Drawing;
using System.Windows.Forms;

namespace MatinDesktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using Form window = new Form();
        window.Text = "MATIN CODE STUDIO";
        window.Width = 760;
        window.Height = 460;
        window.StartPosition = FormStartPosition.CenterScreen;
        window.BackColor = Color.FromArgb(12, 20, 38);

        Label title = new Label();
        title.Text = "MATIN CODE STUDIO";
        title.ForeColor = Color.FromArgb(84, 226, 239);
        title.Font = new Font("Segoe UI", 25, FontStyle.Bold);
        title.Dock = DockStyle.Top;
        title.Height = 100;
        title.TextAlign = ContentAlignment.MiddleCenter;

        Label message = new Label();
        message.Text = "اولین برنامه ویندوزی تو با موفقیت اجرا شد!";
        message.ForeColor = Color.White;
        message.Font = new Font("Segoe UI", 15);
        message.Dock = DockStyle.Fill;
        message.TextAlign = ContentAlignment.MiddleCenter;

        window.Controls.Add(message);
        window.Controls.Add(title);
        Application.Run(window);
    }
}
