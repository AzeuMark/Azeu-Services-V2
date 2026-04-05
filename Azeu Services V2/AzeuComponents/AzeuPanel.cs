using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AzeuComponents
{
    // ══════════════════════════════════════════════
    //  GRADIENT DIRECTION ENUMERATION
    // ══════════════════════════════════════════════

    /// <summary>Defines the direction of the gradient fill.</summary>
    public enum AzeuGradientDirection
    {
        /// <summary>Left to right (0°).</summary>
        LeftToRight,
        /// <summary>Right to left (180°).</summary>
        RightToLeft,
        /// <summary>Top to bottom (90°).</summary>
        TopToBottom,
        /// <summary>Bottom to top (270°).</summary>
        BottomToTop,
        /// <summary>Top-left to bottom-right (135°).</summary>
        DiagonalDownRight,
        /// <summary>Top-right to bottom-left (225°).</summary>
        DiagonalDownLeft,
        /// <summary>Bottom-left to top-right (45°).</summary>
        DiagonalUpRight,
        /// <summary>Bottom-right to top-left (315°).</summary>
        DiagonalUpLeft
    }

    // ══════════════════════════════════════════════
    //  BORDER SIDES SUB-OBJECT
    // ══════════════════════════════════════════════

    /// <summary>
    /// Expandable sub-object that appears under the [+] button in the
    /// Properties window. Each boolean property controls one border side.
    /// </summary>
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AzeuBorderSides
    {
        private bool _top = false;
        private bool _bottom = false;
        private bool _left = false;
        private bool _right = false;

        public event EventHandler? Changed;

        // ── Properties ───────────────────────────────────────────────────

        [Category("Azeu Border Sides")]
        [Description("Draw the top border edge.")]
        [DefaultValue(false)]
        public bool StrokeTop
        {
            get => _top;
            set { _top = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Border Sides")]
        [Description("Draw the bottom border edge.")]
        [DefaultValue(false)]
        public bool StrokeBottom
        {
            get => _bottom;
            set { _bottom = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Border Sides")]
        [Description("Draw the left border edge.")]
        [DefaultValue(false)]
        public bool StrokeLeft
        {
            get => _left;
            set { _left = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Border Sides")]
        [Description("Draw the right border edge.")]
        [DefaultValue(false)]
        public bool StrokeRight
        {
            get => _right;
            set { _right = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        // ── Helpers ──────────────────────────────────────────────────────

        /// <summary>True when at least one side is enabled.</summary>
        internal bool AnyActive => _top || _bottom || _left || _right;

        /// <summary>True when all four sides are enabled.</summary>
        internal bool AllActive => _top && _bottom && _left && _right;

        public override string ToString()
        {
            if (!AnyActive) return "None";
            if (AllActive) return "All";

            var parts = new System.Collections.Generic.List<string>(4);
            if (_top) parts.Add("Top");
            if (_bottom) parts.Add("Bottom");
            if (_left) parts.Add("Left");
            if (_right) parts.Add("Right");
            return string.Join(", ", parts);
        }
    }

    // ══════════════════════════════════════════════
    //  BORDER ROUND CORNERS SUB-OBJECT
    // ══════════════════════════════════════════════

    /// <summary>
    /// Expandable sub-object that appears under the [+] button in the
    /// Properties window. Each boolean activates rounding on one corner.
    /// </summary>
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AzeuBorderCorners
    {
        private bool _topLeft = false;
        private bool _topRight = false;
        private bool _bottomLeft = false;
        private bool _bottomRight = false;

        public event EventHandler? Changed;

        // ── Properties ───────────────────────────────────────────────────

        [Category("Azeu Border Corners")]
        [Description("Round the top-left corner.")]
        [DefaultValue(false)]
        public bool RoundedTopLeft
        {
            get => _topLeft;
            set { _topLeft = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Border Corners")]
        [Description("Round the top-right corner.")]
        [DefaultValue(false)]
        public bool RoundedTopRight
        {
            get => _topRight;
            set { _topRight = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Border Corners")]
        [Description("Round the bottom-left corner.")]
        [DefaultValue(false)]
        public bool RoundedBottomLeft
        {
            get => _bottomLeft;
            set { _bottomLeft = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Border Corners")]
        [Description("Round the bottom-right corner.")]
        [DefaultValue(false)]
        public bool RoundedBottomRight
        {
            get => _bottomRight;
            set { _bottomRight = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        // ── Helpers ──────────────────────────────────────────────────────

        /// <summary>True when at least one corner is rounded.</summary>
        internal bool AnyActive =>
            _topLeft || _topRight || _bottomLeft || _bottomRight;

        public override string ToString()
        {
            if (!AnyActive) return "None";

            if (_topLeft && _topRight && _bottomLeft && _bottomRight)
                return "All";

            var parts = new System.Collections.Generic.List<string>(4);
            if (_topLeft) parts.Add("TL");
            if (_topRight) parts.Add("TR");
            if (_bottomLeft) parts.Add("BL");
            if (_bottomRight) parts.Add("BR");
            return string.Join(", ", parts);
        }
    }

    // ══════════════════════════════════════════════
    //  GRADIENT COLORS SUB-OBJECT
    // ══════════════════════════════════════════════

    /// <summary>
    /// Expandable sub-object for the two gradient stop colors.
    /// Appears under the [+] button next to GradientColor.
    /// </summary>
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AzeuGradientColor
    {
        private Color _color1 = Color.FromArgb(30, 30, 50);
        private Color _color2 = Color.FromArgb(20, 20, 35);

        public event EventHandler? Changed;

        [Category("Azeu Gradient")]
        [Description("The start color of the gradient (Color1).")]
        public Color Color1
        {
            get => _color1;
            set { _color1 = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Azeu Gradient")]
        [Description("The end color of the gradient (Color2).")]
        public Color Color2
        {
            get => _color2;
            set { _color2 = value; Changed?.Invoke(this, EventArgs.Empty); }
        }

        public override string ToString() =>
            $"{_color1.Name} → {_color2.Name}";
    }

    // ══════════════════════════════════════════════
    //  AZEUPANEL CONTROL
    // ══════════════════════════════════════════════

    /// <summary>
    /// A fully custom panel control with per-side border strokes,
    /// per-corner rounding, linear gradient background, panel opacity,
    /// and soft drop-shadow — all configurable from the Properties window.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultProperty("BackgroundColor")]
    [Description("Custom panel with per-side borders, per-corner rounding, " +
                 "gradient, opacity and shadow support.")]
    public class AzeuPanel : Panel
    {
        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════

        // ── Background ────────────────────────────────────────────────────
        private Color _backgroundColor = Color.FromArgb(30, 30, 40);

        // ── Gradient ──────────────────────────────────────────────────────
        private bool _gradientBackground = false;
        private AzeuGradientColor _gradientColor;
        private AzeuGradientDirection _gradientDirection = AzeuGradientDirection.TopToBottom;

        // ── Opacity ───────────────────────────────────────────────────────
        private int _panelOpacity = 100;   // 0 – 100

        // ── Border shared settings ────────────────────────────────────────
        private float _borderStrokeAmount = 1f;
        private Color _borderColor = Color.FromArgb(80, 80, 100);
        private bool _borderRounded = false;
        private int _borderRoundRadius = 12;

        // ── Border sub-objects ────────────────────────────────────────────
        private AzeuBorderSides _borderSides;
        private AzeuBorderCorners _borderCorners;

        // ── Shadow ────────────────────────────────────────────────────────
        private bool _shadowEnabled = false;
        private Color _shadowColor = Color.FromArgb(80, 0, 0, 0);
        private int _shadowDepth = 6;
        private int _shadowOffset = 3;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════

        public AzeuPanel()
        {
            // Full custom paint pipeline.
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);

            base.BorderStyle = System.Windows.Forms.BorderStyle.None;
            BackColor = Color.Transparent;
            Size = new Size(300, 200);

            // ── Wire up sub-objects ───────────────────────────────────────
            _gradientColor = new AzeuGradientColor();
            _gradientColor.Changed += (s, e) => Invalidate();

            _borderSides = new AzeuBorderSides();
            _borderSides.Changed += (s, e) => Invalidate();

            _borderCorners = new AzeuBorderCorners();
            _borderCorners.Changed += (s, e) => Invalidate();
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Background
        // ══════════════════════════════════════════════

        [Category("Azeu Background")]
        [Description("Solid background fill color used when GradientBackground is false.")]
        public Color BackgroundColor
        {
            get => _backgroundColor;
            set { _backgroundColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Gradient
        // ══════════════════════════════════════════════

        [Category("Azeu Gradient")]
        [Description("Enable a linear gradient background fill. " +
                     "When true the two colors defined in GradientColor are used.")]
        [DefaultValue(false)]
        public bool GradientBackground
        {
            get => _gradientBackground;
            set { _gradientBackground = value; Invalidate(); }
        }

        [Category("Azeu Gradient")]
        [Description("Expand [+] to set Color1 (start) and Color2 (end) " +
                     "of the gradient fill.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public AzeuGradientColor GradientColor => _gradientColor;

        [Category("Azeu Gradient")]
        [Description("Direction the gradient travels across the panel.\n" +
                     "  LeftToRight      – Color1 at left,  Color2 at right.\n" +
                     "  RightToLeft      – Color1 at right, Color2 at left.\n" +
                     "  TopToBottom      – Color1 at top,   Color2 at bottom.\n" +
                     "  BottomToTop      – Color1 at bottom,Color2 at top.\n" +
                     "  DiagonalDownRight– Color1 top-left, Color2 bottom-right.\n" +
                     "  DiagonalDownLeft – Color1 top-right,Color2 bottom-left.\n" +
                     "  DiagonalUpRight  – Color1 bot-left, Color2 top-right.\n" +
                     "  DiagonalUpLeft   – Color1 bot-right,Color2 top-left.")]
        [DefaultValue(AzeuGradientDirection.TopToBottom)]
        public AzeuGradientDirection GradientDirection
        {
            get => _gradientDirection;
            set { _gradientDirection = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Opacity
        // ══════════════════════════════════════════════

        [Category("Azeu Background")]
        [Description("Overall panel opacity from 0 (fully transparent) to 100 (fully opaque). " +
                     "Affects background, border and shadow together.")]
        [DefaultValue(100)]
        public int PanelOpacity
        {
            get => _panelOpacity;
            set { _panelOpacity = Math.Clamp(value, 0, 100); Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Border (shared settings)
        // ══════════════════════════════════════════════

        [Category("Azeu Border")]
        [Description("Expand [+] to toggle individual border sides " +
                     "(StrokeTop, StrokeBottom, StrokeLeft, StrokeRight).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public AzeuBorderSides BorderStroke => _borderSides;

        [Category("Azeu Border")]
        [Description("Thickness of every active border side in pixels. " +
                     "Fractional values are supported.")]
        [DefaultValue(1f)]
        public float BorderStrokeAmount
        {
            get => _borderStrokeAmount;
            set { _borderStrokeAmount = Math.Max(0.1f, value); Invalidate(); }
        }

        [Category("Azeu Border")]
        [Description("Color applied to all active border sides.")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Azeu Border")]
        [Description("Master switch — when true the corners selected in " +
                     "BorderRoundLocation are rounded using BorderRoundRadius.")]
        [DefaultValue(false)]
        public bool BorderRounded
        {
            get => _borderRounded;
            set { _borderRounded = value; Invalidate(); }
        }

        [Category("Azeu Border")]
        [Description("Arc radius in pixels used for rounded corners. " +
                     "Automatically clamped to half the shortest panel dimension.")]
        [DefaultValue(12)]
        public int BorderRoundRadius
        {
            get => _borderRoundRadius;
            set { _borderRoundRadius = Math.Max(1, value); Invalidate(); }
        }

        [Category("Azeu Border")]
        [Description("Expand [+] to toggle rounding per corner " +
                     "(RoundedTopLeft, RoundedTopRight, RoundedBottomLeft, RoundedBottomRight).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public AzeuBorderCorners BorderRoundLocation => _borderCorners;

        // ══════════════════════════════════════════════
        //  PROPERTIES — Shadow
        // ══════════════════════════════════════════════

        [Category("Azeu Shadow")]
        [Description("Enables a soft drop-shadow drawn behind the panel.")]
        [DefaultValue(false)]
        public bool ShadowEnabled
        {
            get => _shadowEnabled;
            set { _shadowEnabled = value; Invalidate(); }
        }

        [Category("Azeu Shadow")]
        [Description("Base color of the shadow. " +
                     "Adjust the alpha channel to control overall shadow intensity.")]
        public Color ShadowColor
        {
            get => _shadowColor;
            set { _shadowColor = value; Invalidate(); }
        }

        [Category("Azeu Shadow")]
        [Description("How many pixels the shadow spreads outward (1 – 30).")]
        [DefaultValue(6)]
        public int ShadowDepth
        {
            get => _shadowDepth;
            set { _shadowDepth = Math.Clamp(value, 1, 30); Invalidate(); }
        }

        [Category("Azeu Shadow")]
        [Description("Diagonal offset of the shadow in pixels, " +
                     "simulating a top-left directional light source (0 – 20).")]
        [DefaultValue(3)]
        public int ShadowOffset
        {
            get => _shadowOffset;
            set { _shadowOffset = Math.Clamp(value, 0, 20); Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  HIDE INCOMPATIBLE BASE PROPERTIES
        // ══════════════════════════════════════════════

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new System.Windows.Forms.BorderStyle BorderStyle
        {
            get => base.BorderStyle;
            set => base.BorderStyle = System.Windows.Forms.BorderStyle.None;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get => base.BackColor;
            set => base.BackColor = Color.Transparent;
        }

        // ══════════════════════════════════════════════
        //  PAINT
        // ══════════════════════════════════════════════

        protected override void OnPaint(PaintEventArgs e)
        {
            // Nothing to paint when completely transparent.
            if (_panelOpacity == 0)
            {
                base.OnPaint(e);
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Opacity factor applied to every color we paint.
            float opacity = _panelOpacity / 100f;

            // 1. Shadow
            if (_shadowEnabled)
                DrawShadow(g, opacity);

            // 2. Background
            DrawBackground(g, opacity);

            // 3. Border
            if (_borderSides.AnyActive)
                DrawBorder(g, opacity);

            // 4. Child controls
            base.OnPaint(e);
        }

        // ══════════════════════════════════════════════
        //  DRAW — Shadow
        // ══════════════════════════════════════════════

        /// <summary>
        /// Paints a multi-layer soft drop-shadow behind the panel rectangle.
        /// Each pass draws a slightly offset, progressively lighter fill that
        /// fans outward from the panel edge using a quadratic alpha falloff.
        /// </summary>
        private void DrawShadow(Graphics g, float opacity)
        {
            // The shadow is offset so it appears to come from a top-left light.
            var panelRect = new Rectangle(
                _shadowOffset,
                _shadowOffset,
                Width - _shadowOffset,
                Height - _shadowOffset);

            for (int i = _shadowDepth; i >= 1; i--)
            {
                float alphaNorm = 1f - (float)(i - 1) / _shadowDepth;
                int alpha = (int)(_shadowColor.A * alphaNorm * alphaNorm * opacity);
                if (alpha <= 0) continue;

                var shadowRect = new Rectangle(
                    panelRect.X + i,
                    panelRect.Y + i,
                    panelRect.Width - i * 2,
                    panelRect.Height - i * 2);

                if (shadowRect.Width <= 0 || shadowRect.Height <= 0) continue;

                using var brush = new SolidBrush(
                    Color.FromArgb(alpha, _shadowColor.R, _shadowColor.G, _shadowColor.B));

                // Match the shadow outline to the rounded shape when rounding is on.
                if (_borderRounded && _borderCorners.AnyActive)
                {
                    float r = Math.Min(
                        _borderRoundRadius,
                        Math.Min(shadowRect.Width, shadowRect.Height) / 2f);

                    using var path = BuildRoundedPath(
                        new RectangleF(shadowRect.X, shadowRect.Y,
                                       shadowRect.Width, shadowRect.Height),
                        r, _borderCorners);

                    g.FillPath(brush, path);
                }
                else
                {
                    g.FillRectangle(brush, shadowRect);
                }
            }
        }

        // ══════════════════════════════════════════════
        //  DRAW — Background
        // ══════════════════════════════════════════════

        /// <summary>
        /// Fills the panel with either a solid color or a linear gradient.
        /// When rounding is active the fill is clipped to the rounded shape
        /// so background color never leaks beyond the visible border edge.
        /// The <paramref name="opacity"/> factor modulates all alpha values.
        /// </summary>
        private void DrawBackground(Graphics g, float opacity)
        {
            if (Width <= 0 || Height <= 0) return;

            var rect = new RectangleF(0, 0, Width, Height);

            // Build clip path when any corner is rounded.
            GraphicsPath? clipPath = null;

            if (_borderRounded && _borderCorners.AnyActive)
            {
                float r = GetClampedRadius(rect);
                clipPath = BuildRoundedPath(rect, r, _borderCorners);
                g.SetClip(clipPath);
            }

            if (_gradientBackground)
            {
                float angle = DirectionToAngle(_gradientDirection);

                // LinearGradientBrush requires a non-empty rectangle.
                using var brush = new LinearGradientBrush(
                    new RectangleF(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
                    ApplyOpacity(_gradientColor.Color1, opacity),
                    ApplyOpacity(_gradientColor.Color2, opacity),
                    angle);

                g.FillRectangle(brush, rect);
            }
            else
            {
                using var brush = new SolidBrush(ApplyOpacity(_backgroundColor, opacity));
                g.FillRectangle(brush, rect);
            }

            g.ResetClip();
            clipPath?.Dispose();
        }

        // ══════════════════════════════════════════════
        //  DRAW — Border dispatcher
        // ══════════════════════════════════════════════

        /// <summary>
        /// Reads the <see cref="AzeuBorderSides"/> sub-object and draws each
        /// active side independently. When all four sides are active a single
        /// closed path is drawn for a clean mitre join at every corner.
        /// The stroke rectangle is inset by half the stroke width so the pen
        /// center lands exactly on the pixel boundary.
        /// </summary>
        private void DrawBorder(Graphics g, float opacity)
        {
            if (_borderStrokeAmount <= 0f) return;

            float half = _borderStrokeAmount / 2f;
            var rect = new RectangleF(
                half, half,
                Width - _borderStrokeAmount,
                Height - _borderStrokeAmount);

            using var pen = new Pen(ApplyOpacity(_borderColor, opacity), _borderStrokeAmount)
            {
                StartCap = LineCap.Square,
                EndCap = LineCap.Square,
                LineJoin = LineJoin.Miter
            };

            if (_borderSides.AllActive)
            {
                // ── Full perimeter — single closed path ───────────────────
                if (_borderRounded && _borderCorners.AnyActive)
                {
                    float r = GetClampedRadius(rect);
                    using var path = BuildRoundedPath(rect, r, _borderCorners);
                    g.DrawPath(pen, path);
                }
                else
                {
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                }
            }
            else
            {
                // ── Individual sides ──────────────────────────────────────
                float r = (_borderRounded && _borderCorners.AnyActive)
                    ? GetClampedRadius(rect)
                    : 0f;

                if (_borderSides.StrokeTop) DrawTopBorder(g, pen, rect, r);
                if (_borderSides.StrokeBottom) DrawBottomBorder(g, pen, rect, r);
                if (_borderSides.StrokeLeft) DrawLeftBorder(g, pen, rect, r);
                if (_borderSides.StrokeRight) DrawRightBorder(g, pen, rect, r);
            }
        }

        // ══════════════════════════════════════════════
        //  DRAW — Per-side border helpers
        // ══════════════════════════════════════════════

        /// <summary>
        /// Draws the top edge, optionally rounding the top-left and/or
        /// top-right corners. The stroke travels left → right.
        /// </summary>
        private void DrawTopBorder(Graphics g, Pen pen, RectangleF rect, float r)
        {
            bool roundTL = _borderRounded && _borderCorners.RoundedTopLeft;
            bool roundTR = _borderRounded && _borderCorners.RoundedTopRight;

            using var path = new GraphicsPath();

            float x0 = rect.Left + (roundTL ? r : 0f);
            float x1 = rect.Right - (roundTR ? r : 0f);

            // ── Top-left corner ───────────────────────────────────────────
            if (roundTL)
                // Arc: 180° → 270° (quarter circle, left side to top)
                path.AddArc(rect.Left, rect.Top, r * 2f, r * 2f, 180f, 90f);
            else
                path.AddLine(rect.Left, rect.Top, x0, rect.Top);

            // ── Top horizontal segment ────────────────────────────────────
            path.AddLine(x0, rect.Top, x1, rect.Top);

            // ── Top-right corner ──────────────────────────────────────────
            if (roundTR)
                // Arc: 270° → 360° (top to right side)
                path.AddArc(rect.Right - r * 2f, rect.Top, r * 2f, r * 2f, 270f, 90f);

            g.DrawPath(pen, path);
        }

        /// <summary>
        /// Draws the bottom edge, optionally rounding the bottom-left and/or
        /// bottom-right corners. The stroke travels left → right.
        /// </summary>
        private void DrawBottomBorder(Graphics g, Pen pen, RectangleF rect, float r)
        {
            bool roundBL = _borderRounded && _borderCorners.RoundedBottomLeft;
            bool roundBR = _borderRounded && _borderCorners.RoundedBottomRight;

            using var path = new GraphicsPath();

            float x0 = rect.Left + (roundBL ? r : 0f);
            float x1 = rect.Right - (roundBR ? r : 0f);

            // ── Bottom-left corner ────────────────────────────────────────
            if (roundBL)
                // Arc: 90° → 180° (bottom to left side) — drawn first so
                // the open path starts from the left and travels right.
                path.AddArc(rect.Left, rect.Bottom - r * 2f, r * 2f, r * 2f, 90f, 90f);
            else
                path.AddLine(rect.Left, rect.Bottom, x0, rect.Bottom);

            // ── Bottom horizontal segment ─────────────────────────────────
            path.AddLine(x0, rect.Bottom, x1, rect.Bottom);

            // ── Bottom-right corner ───────────────────────────────────────
            if (roundBR)
                // Arc: 0° → 90° (right side to bottom)
                path.AddArc(rect.Right - r * 2f, rect.Bottom - r * 2f, r * 2f, r * 2f, 0f, 90f);

            g.DrawPath(pen, path);
        }

        /// <summary>
        /// Draws the left edge, optionally rounding the top-left and/or
        /// bottom-left corners. The stroke travels top → bottom.
        /// </summary>
        private void DrawLeftBorder(Graphics g, Pen pen, RectangleF rect, float r)
        {
            bool roundTL = _borderRounded && _borderCorners.RoundedTopLeft;
            bool roundBL = _borderRounded && _borderCorners.RoundedBottomLeft;

            using var path = new GraphicsPath();

            float y0 = rect.Top + (roundTL ? r : 0f);
            float y1 = rect.Bottom - (roundBL ? r : 0f);

            // ── Top-left corner ───────────────────────────────────────────
            if (roundTL)
                // Arc: 180° → 270° — ends pointing downward along left edge.
                path.AddArc(rect.Left, rect.Top, r * 2f, r * 2f, 180f, 90f);
            else
                path.AddLine(rect.Left, rect.Top, rect.Left, y0);

            // ── Left vertical segment ─────────────────────────────────────
            path.AddLine(rect.Left, y0, rect.Left, y1);

            // ── Bottom-left corner ────────────────────────────────────────
            if (roundBL)
                // Arc: 90° → 180°
                path.AddArc(rect.Left, rect.Bottom - r * 2f, r * 2f, r * 2f, 90f, 90f);

            g.DrawPath(pen, path);
        }

        /// <summary>
        /// Draws the right edge, optionally rounding the top-right and/or
        /// bottom-right corners. The stroke travels top → bottom.
        /// </summary>
        private void DrawRightBorder(Graphics g, Pen pen, RectangleF rect, float r)
        {
            bool roundTR = _borderRounded && _borderCorners.RoundedTopRight;
            bool roundBR = _borderRounded && _borderCorners.RoundedBottomRight;

            using var path = new GraphicsPath();

            float y0 = rect.Top + (roundTR ? r : 0f);
            float y1 = rect.Bottom - (roundBR ? r : 0f);

            // ── Top-right corner ──────────────────────────────────────────
            if (roundTR)
                // Arc: 270° → 360° — ends pointing downward along right edge.
                path.AddArc(rect.Right - r * 2f, rect.Top, r * 2f, r * 2f, 270f, 90f);
            else
                path.AddLine(rect.Right, rect.Top, rect.Right, y0);

            // ── Right vertical segment ────────────────────────────────────
            path.AddLine(rect.Right, y0, rect.Right, y1);

            // ── Bottom-right corner ───────────────────────────────────────
            if (roundBR)
                // Arc: 0° → 90°
                path.AddArc(rect.Right - r * 2f, rect.Bottom - r * 2f, r * 2f, r * 2f, 0f, 90f);

            g.DrawPath(pen, path);
        }

        // ══════════════════════════════════════════════
        //  GEOMETRY HELPERS
        // ══════════════════════════════════════════════

        /// <summary>
        /// Builds a complete closed rounded-rectangle <see cref="GraphicsPath"/>.
        /// Only corners whose matching flag is true in <paramref name="corners"/>
        /// receive an arc; the others use sharp mitre joins via zero-sweep lines.
        /// </summary>
        private static GraphicsPath BuildRoundedPath(
            RectangleF rect,
            float r,
            AzeuBorderCorners corners)
        {
            bool tl = corners.RoundedTopLeft;
            bool tr = corners.RoundedTopRight;
            bool br = corners.RoundedBottomRight;
            bool bl = corners.RoundedBottomLeft;

            var path = new GraphicsPath();

            // ── Top-left ──────────────────────────────────────────────────
            if (tl)
                path.AddArc(rect.Left, rect.Top, r * 2f, r * 2f, 180f, 90f);
            else
                path.AddLine(rect.Left, rect.Top, rect.Left, rect.Top);

            // ── Top edge ──────────────────────────────────────────────────
            path.AddLine(
                rect.Left + (tl ? r : 0f), rect.Top,
                rect.Right - (tr ? r : 0f), rect.Top);

            // ── Top-right ─────────────────────────────────────────────────
            if (tr)
                path.AddArc(rect.Right - r * 2f, rect.Top, r * 2f, r * 2f, 270f, 90f);
            else
                path.AddLine(rect.Right, rect.Top, rect.Right, rect.Top);

            // ── Right edge ────────────────────────────────────────────────
            path.AddLine(
                rect.Right, rect.Top + (tr ? r : 0f),
                rect.Right, rect.Bottom - (br ? r : 0f));

            // ── Bottom-right ──────────────────────────────────────────────
            if (br)
                path.AddArc(rect.Right - r * 2f, rect.Bottom - r * 2f, r * 2f, r * 2f, 0f, 90f);
            else
                path.AddLine(rect.Right, rect.Bottom, rect.Right, rect.Bottom);

            // ── Bottom edge ───────────────────────────────────────────────
            path.AddLine(
                rect.Right - (br ? r : 0f), rect.Bottom,
                rect.Left + (bl ? r : 0f), rect.Bottom);

            // ── Bottom-left ───────────────────────────────────────────────
            if (bl)
                path.AddArc(rect.Left, rect.Bottom - r * 2f, r * 2f, r * 2f, 90f, 90f);
            else
                path.AddLine(rect.Left, rect.Bottom, rect.Left, rect.Bottom);

            // ── Left edge ─────────────────────────────────────────────────
            path.AddLine(
                rect.Left, rect.Bottom - (bl ? r : 0f),
                rect.Left, rect.Top + (tl ? r : 0f));

            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Clamps <see cref="BorderRoundRadius"/> so arcs never exceed half
        /// of the shortest dimension of <paramref name="rect"/>.
        /// </summary>
        private float GetClampedRadius(RectangleF rect) =>
            Math.Min(_borderRoundRadius,
                     Math.Min(rect.Width, rect.Height) / 2f);

        /// <summary>
        /// Converts a <see cref="AzeuGradientDirection"/> enum value into the
        /// degree angle expected by <see cref="LinearGradientBrush"/>.
        /// GDI+ measures angles clockwise from the positive X axis.
        /// </summary>
        private static float DirectionToAngle(AzeuGradientDirection direction) =>
            direction switch
            {
                AzeuGradientDirection.LeftToRight => 0f,
                AzeuGradientDirection.RightToLeft => 180f,
                AzeuGradientDirection.TopToBottom => 90f,
                AzeuGradientDirection.BottomToTop => 270f,
                AzeuGradientDirection.DiagonalDownRight => 135f,
                AzeuGradientDirection.DiagonalDownLeft => 225f,
                AzeuGradientDirection.DiagonalUpRight => 45f,
                AzeuGradientDirection.DiagonalUpLeft => 315f,
                _ => 90f
            };

        /// <summary>
        /// Returns a copy of <paramref name="color"/> with its alpha channel
        /// scaled by <paramref name="opacity"/> (0.0 – 1.0).
        /// </summary>
        private static Color ApplyOpacity(Color color, float opacity)
        {
            int alpha = (int)Math.Clamp(color.A * opacity, 0f, 255f);
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }

        // ══════════════════════════════════════════════
        //  RESIZE
        // ══════════════════════════════════════════════

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  DISPOSE
        // ══════════════════════════════════════════════

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}