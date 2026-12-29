using static Scout.Extensions.MathExtension;

namespace Scout.Extensions
{
    public static class Extensions
    {

        public static void GetControlAspectRatio(this Control control, out uint widthAR, out uint heightAR)
        {
            var width = control.ClientSize.Width;
            var height = control.ClientSize.Height;

            var gcd = GCD((uint)width, (uint)height);

            widthAR = (uint)width / gcd;
            heightAR = (uint)height / gcd;
        }
    }
}
