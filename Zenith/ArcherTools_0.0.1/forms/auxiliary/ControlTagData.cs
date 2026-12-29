namespace ArcherTools_0._0._1.forms.auxiliary
{
    public static class ControlTagData
    {

        public class GeneralControlTagData
        {
            public bool IsColorable { get; set; } = true;
            public bool IsBelowExpandableControl { get; set; } = false;
            public Control? ExpandableControl { get; set; }

            public GeneralControlTagData() { }
        }

        public class LabelTagData
        {
            public bool IsColorable { get; set; } = false;

            public LabelTagData() { }

            public LabelTagData(bool isColorable) { IsColorable = isColorable; }

        }

        public class ColorCustomTagData
        {
            public bool IsColorable { get; private set; } = false;
            public ColorDialog? AssociatedColorDialog { get; private set; }
            public ColorCustomTagData() { }
            public ColorCustomTagData(bool isColorable, ColorDialog colorDialog)
            {
                IsColorable = isColorable;
                AssociatedColorDialog = colorDialog;
            }
        }

    }
}
