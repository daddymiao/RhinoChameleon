using Eto.Drawing;
using Eto.Forms;
using Rhino.DocObjects;

namespace Chameleon
{
    /// <summary>
    /// The settings window shown after selecting objects, like Rhino's own Make2D dialog.
    /// Edits a <see cref="ChameleonOptions"/> in place when the user clicks OK.
    /// </summary>
    internal sealed class OptionsDialog : Dialog<bool>
    {
        /// <param name="options">Options to show; updated only when OK is clicked.</param>
        /// <param name="title">Window title.</param>
        /// <param name="viewName">Name of the view being drawn, shown for reference.</param>
        /// <param name="lineOptions">Show the line work section (ChameleonMake2D) or not (ChameleonFill).</param>
        /// <param name="fixedRootLayer">
        /// When not null, the top-level layer is taken from an existing drawing and can't be edited.
        /// </param>
        public OptionsDialog(ChameleonOptions options, string title, string viewName, bool lineOptions, string fixedRootLayer)
        {
            Title = title;
            Padding = new Padding(12);
            Resizable = false;
            Result = false;

            // ---- line work
            var hidden = new CheckBox { Text = "Show hidden lines", Checked = options.HiddenLines };
            var tangents = new CheckBox { Text = "Show tangent edges", Checked = options.TangentEdges };
            var join = new CheckBox { Text = "Join curves of the same object", Checked = options.JoinCurves };

            // ---- fills
            var fills = new CheckBox { Text = "Create fills", Checked = options.Fills };
            var orient = new CheckBox { Text = "Split by orientation (Up, Down, Vertical-N/E/S/W, Sloped)", Checked = options.SplitByOrientation };
            var merge = new CheckBox { Text = "Merge touching pieces of the same surface", Checked = options.MergeFragments };
            var bands = new NumericStepper { MinValue = 0, MaxValue = 20, DecimalPlaces = 0, Increment = 1, Value = options.DepthBands, Width = 70 };
            var angle = new NumericStepper { MinValue = 0, MaxValue = 45, DecimalPlaces = 1, Increment = 1, Value = options.OrientationAngle, Width = 70 };

            // ---- layers
            var root = new TextBox { Text = fixedRootLayer ?? options.RootLayer, Enabled = fixedRootLayer == null, Width = 160 };
            var preview = new Label { TextColor = Colors.Gray };
            var error = new Label { TextColor = Colors.Red, Visible = false };

            void Refresh()
            {
                bool fillsOn = !lineOptions || fills.Checked == true;
                orient.Enabled = merge.Enabled = bands.Enabled = fillsOn;
                angle.Enabled = fillsOn && orient.Checked == true;

                string r = string.IsNullOrWhiteSpace(root.Text) ? "Make2D" : root.Text.Trim();
                string sub = (orient.Checked == true ? "::<orientation>" : "") + (bands.Value > 0 ? "::Depth 01…" : "");
                preview.Text = $"{r}::Visible::Fills::<your layers>{sub}";
            }
            fills.CheckedChanged += (s, e) => Refresh();
            orient.CheckedChanged += (s, e) => Refresh();
            bands.ValueChanged += (s, e) => Refresh();
            root.TextChanged += (s, e) => Refresh();
            Refresh();

            // ---- buttons
            DefaultButton = new Button { Text = "OK" };
            AbortButton = new Button { Text = "Cancel" };
            DefaultButton.Click += (s, e) =>
            {
                string r = (root.Text ?? "").Trim();
                if (fixedRootLayer == null && (r.Length == 0 || !ModelComponent.IsValidComponentName(r)))
                {
                    error.Text = "Enter a valid layer name (no ::, brackets or leading spaces).";
                    error.Visible = true;
                    return;
                }
                if (lineOptions)
                {
                    options.HiddenLines = hidden.Checked == true;
                    options.TangentEdges = tangents.Checked == true;
                    options.JoinCurves = join.Checked == true;
                    options.Fills = fills.Checked == true;
                }
                options.SplitByOrientation = orient.Checked == true;
                options.MergeFragments = merge.Checked == true;
                options.DepthBands = (int)bands.Value;
                options.OrientationAngle = angle.Value;
                if (fixedRootLayer == null) options.RootLayer = r;
                Close(true);
            };
            AbortButton.Click += (s, e) => Close(false);

            // ---- layout
            var layout = new StackLayout
            {
                Spacing = 10,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
            };
            layout.Items.Add(new Label { Text = $"Drawing the \"{viewName}\" view." });

            if (lineOptions)
            {
                layout.Items.Add(new GroupBox
                {
                    Text = "Lines",
                    Padding = new Padding(8),
                    Content = new StackLayout { Spacing = 6, Items = { hidden, tangents, join } },
                });
            }

            var fillItems = new StackLayout { Spacing = 6 };
            if (lineOptions) fillItems.Items.Add(fills);
            fillItems.Items.Add(orient);
            fillItems.Items.Add(new TableLayout
            {
                Spacing = new Size(8, 6),
                Rows =
                {
                    new TableRow(new Label { Text = "    Horizontal / vertical tolerance (°)", VerticalAlignment = VerticalAlignment.Center }, angle, null),
                    new TableRow(new Label { Text = "Depth bands (0 = off)", VerticalAlignment = VerticalAlignment.Center }, bands, null),
                },
            });
            fillItems.Items.Add(merge);
            layout.Items.Add(new GroupBox { Text = "Fills", Padding = new Padding(8), Content = fillItems });

            var layerItems = new StackLayout { Spacing = 6 };
            layerItems.Items.Add(new TableLayout
            {
                Spacing = new Size(8, 6),
                Rows = { new TableRow(new Label { Text = "Top-level layer", VerticalAlignment = VerticalAlignment.Center }, root, null) },
            });
            if (fixedRootLayer != null)
                layerItems.Items.Add(new Label { Text = "Taken from the selected Make2D drawing.", TextColor = Colors.Gray });
            layerItems.Items.Add(preview);
            layout.Items.Add(new GroupBox { Text = "Layers", Padding = new Padding(8), Content = layerItems });

            layout.Items.Add(error);
            layout.Items.Add(new StackLayoutItem(
                new StackLayout
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    Items = { new StackLayoutItem(null, true), AbortButton, DefaultButton },
                },
                HorizontalAlignment.Stretch));

            Content = layout;
        }
    }
}
