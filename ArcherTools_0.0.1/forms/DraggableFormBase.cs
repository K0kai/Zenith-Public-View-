using System.ComponentModel;

namespace ArcherTools_0._0._1.forms
{
    [TypeDescriptionProvider(typeof(AbstractControlDescriptionProvider<DraggableFormBase, Form>))]
    public abstract class DraggableFormBase : Form
    {
        private Point mouseDownLocation;
        private bool isHoldingLeftButton;

        public class AbstractControlDescriptionProvider<TAbstract, TBase> : TypeDescriptionProvider
        {
            public AbstractControlDescriptionProvider()
                : base(TypeDescriptor.GetProvider(typeof(TAbstract)))
            {
            }

            public override Type GetReflectionType(Type objectType, object? instance)
            {
                if (objectType == typeof(TAbstract))
                    return typeof(TBase);

                return base.GetReflectionType(objectType, instance);
            }

            public override object? CreateInstance(IServiceProvider? provider, Type objectType, Type[]? argTypes, object[]? args)
            {
                if (objectType == typeof(TAbstract))
                    objectType = typeof(TBase);

                return base.CreateInstance(provider, objectType, argTypes, args);
            }
        }

        public DraggableFormBase()
        {
            this.MouseDown += DragMouseDown!;
            this.MouseUp += DragMouseUp!;
            this.MouseMove += DragMouseMove!;
        }

        protected virtual void DragMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownLocation = e.Location;
                isHoldingLeftButton = true;
            }
        }


        protected virtual void DragMouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isHoldingLeftButton = false;
            }
        }

        protected virtual void DragMouseMove(object? sender, MouseEventArgs e)
        {
            if (isHoldingLeftButton)
            {
                var deltaX = e.X - mouseDownLocation.X;
                var deltaY = e.Y - mouseDownLocation.Y;

                this.Location = new Point(
                    this.Location.X + deltaX,
                    this.Location.Y + deltaY
                );
            }
        }

        protected void AttachDragHandlers(Control control)
        {
            // Skip controls that should not trigger dragging
            if (control is Button || control is TextBoxBase || control is PictureBox || control is NumericUpDown)
                return;

            // Attach handlers to Label controls as well
            control.MouseDown += DragMouseDown!;
            control.MouseUp += DragMouseUp!;
            control.MouseMove += DragMouseMove!;

            foreach (Control child in control.Controls)
            {
                AttachDragHandlers(child);
            }
        }
    }
}
