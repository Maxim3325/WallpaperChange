using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    internal class DesktopIcons
    {
        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern int ShowWindow(IntPtr hWnd, int nCmdShow);

        const int SW_HIDE = 0;
        const int SW_SHOW = 5;

        public static void Hide()
        {
            IntPtr desktopHandle = FindWindow("Progman", null);
            if (desktopHandle != IntPtr.Zero)
            {
                ShowWindow(desktopHandle, SW_HIDE);
            }
        }

        public static void Show()
        {
            IntPtr desktopHandle = FindWindow("Progman", null);
            if (desktopHandle != IntPtr.Zero)
            {
                ShowWindow(desktopHandle, SW_SHOW);
            }
        }
    }
}