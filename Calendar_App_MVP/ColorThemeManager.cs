using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Calendar_App_MVP
{
    /// <summary>
    /// Represents the different color themes for the whole application.
    /// </summary>
    public static class ColorThemeManager
    {
        /// <summary>
        /// The background color for the window itself.
        /// </summary>
        public static Color backgroundColor = Colors.CornflowerBlue;

        /// <summary>
        /// The font color for all of the texts in a window.
        /// </summary>
        public static Brush textColor = Brushes.DarkBlue;

        /// <summary>
        /// The background color of buttons in a window.
        /// </summary>
        public static Brush btnColor = Brushes.CornflowerBlue;
    }
}
