using System;
using System;
using System.Windows.Media;

namespace Assignment.Tests.Helpers
{
    public static class PriorityColorMapper
    {
        public static Color GetColor(int priority)
        {
            switch (priority)
            {
                case 1:
                    return Colors.Red;

                case 2:
                    return Colors.Yellow;

                case 3:
                    return Colors.Green;

                default:
                    throw new ArgumentOutOfRangeException(nameof(priority));
            }
        }
    }
}
