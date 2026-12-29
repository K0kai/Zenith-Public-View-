using System.ComponentModel;

namespace Scout.UI.Forms
{
    public class DynamicTabButton : Button
    {
        public string TabName { get; set; } = string.Empty;
        public string Pseudonym { get; set; } = string.Empty;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Control> AssociatedControls { get; set; } = new();

        public DynamicTabButton() : base() { }

    }
}
