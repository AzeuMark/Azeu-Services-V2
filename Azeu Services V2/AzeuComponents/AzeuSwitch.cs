using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AzeuComponents
{
    /// <summary>
    /// AzeuToggleSwitch — Fully Customizable Toggle Switch Control
    /// Compatible with .NET 8 | Windows Forms
    /// Designed to work alongside RealTaiizorUI Library
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("CheckedState")]
    public class AzeuToggleSwitch : Control
    {
        // ══════════════════════════════════════════════
        //  CONSTANTS
        // ══════════════════════════════════════════════
        private const int MIN_WIDTH = 20;
        private const int MIN_HEIGHT = 20;
        private const int ANIM_STEPS = 10;
        private const int ANIM_INTERVAL = 15;

        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════
        private bool _checkedState = false;
        private bool _azeuResizable = true;
        private bool _azeuRoundedCorner = true;
        private bool _azeuStroke = true;
        private int _azeuRoundCornerAmt = 20;
        private int _azeuStrokeTolerance = 2;
        private int _azeuKnobRoundness = 100;   // 0 = square, 100 = perfect circle
        private Color _azeuStrokeColor = Color.FromArgb(200, 200, 200);
        private Color _azeuMainColor = Color.WhiteSmoke;
        private Color _azeuSecondColor = Color.WhiteSmoke;
        private Color _azeuColorON = Color.FromArgb(35, 209, 93);
        private Color _azeuColorOFF = Color.FromArgb(43, 51, 59);
        private Color _baseColor = Color.Transparent;

        // Animation
        private float _knobPosition;
        private float _animationTarget;
        private readonly System.Windows.Forms.Timer _animTimer;

        // ══════════════════════════════════════════════
        //  EVENTS
        // ══════════════════════════════════════════════

        /// <summary>Fired whenever the toggle switches between ON and OFF.</summary>
        [Category("Azeu Attributes")]
        [Description("Fired when the toggle state changes.")]
        public event EventHandler? CheckedChanged;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════
        public AzeuToggleSwitch()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Size = new Size(60, 30);
            MinimumSize = new Size(MIN_WIDTH, MIN_HEIGHT);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;

            _knobPosition = 0f;
            _animationTarget = 0f;

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = ANIM_INTERVAL;
            _animTimer.Tick += AnimTimer_Tick;
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES  ——  All categorized: "Azeu Attributes"
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Gets or sets the ON/OFF state of the toggle switch.")]
        [DefaultValue(false)]
        public bool CheckedState
        {
            get => _checkedState;
            set
            {
                if (_checkedState == value) return;
                _checkedState = value;
                _animationTarget = value ? 1f : 0f;
                StartAnimation();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Azeu Attributes")]
        [Description("Allow the control to be resized freely at design time. When false, locks to 60×30.")]
        [DefaultValue(true)]
        public bool AzeuResizable
        {
            get => _azeuResizable;
            set
            {
                _azeuResizable = value;
                if (!value) Size = new Size(60, 30);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Enable or disable rounded corners on the track.")]
        [DefaultValue(true)]
        public bool AzeuRoundedCorner
        {
            get => _azeuRoundedCorner;
            set { _azeuRoundedCorner = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Draw a border/stroke around the track.")]
        [DefaultValue(true)]
        public bool AzeuStroke
        {
            get => _azeuStroke;
            set { _azeuStroke = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Corner radius of the track when AzeuRoundedCorner is enabled (1–50).")]
        [DefaultValue(20)]
        public int AzeuRoundCornerAmount
        {
            get => _azeuRoundCornerAmt;
            set
            {
                _azeuRoundCornerAmt = Math.Clamp(value, 1, 50);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Thickness in pixels of the stroke/border drawn around the track (1–10).")]
        [DefaultValue(2)]
        public int AzeuStrokeTolerance
        {
            get => _azeuStrokeTolerance;
            set
            {
                _azeuStrokeTolerance = Math.Clamp(value, 1, 10);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Roundness of the knob/ball. 0 = fully square, 100 = perfect circle.")]
        [DefaultValue(100)]
        public int AzeuKnobRoundness
        {
            get => _azeuKnobRoundness;
            set
            {
                _azeuKnobRoundness = Math.Clamp(value, 0, 100);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Color of the stroke/border drawn around the track.")]
        public Color AzeuStrokeColor
        {
            get => _azeuStrokeColor;
            set { _azeuStrokeColor = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Track fill color when the switch is ON.  Default: WhiteSmoke")]
        public Color AzeuMainColor
        {
            get => _azeuMainColor;
            set { _azeuMainColor = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Track fill color when the switch is OFF.  Default: WhiteSmoke")]
        public Color AzeuSecondColor
        {
            get => _azeuSecondColor;
            set { _azeuSecondColor = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Knob color when the switch is ON.  Default: RGB(35, 209, 93)")]
        public Color AzeuColorON
        {
            get => _azeuColorON;
            set { _azeuColorON = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Knob color when the switch is OFF.  Default: RGB(43, 51, 59)")]
        public Color AzeuColorOFF
        {
            get => _azeuColorOFF;
            set { _azeuColorOFF = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Background color of the control canvas. Supports Transparent.  Default: Transparent")]
        public Color BaseCOLOR
        {
            get => _baseColor;
            set { _baseColor = value; BackColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  SIZE ENFORCEMENT
        // ══════════════════════════════════════════════
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            height = Math.Max(height, MIN_HEIGHT);
            width = Math.Max(width, (int)(height * 1.5f));

            if (!_azeuResizable)
            {
                width = 60;
                height = 30;
            }

            base.SetBoundsCore(x, y, width, height, specified);
        }

        // ══════════════════════════════════════════════
        //  ANIMATION
        // ══════════════════════════════════════════════
        private void StartAnimation()
        {
            if (!_animTimer.Enabled)
                _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            float step = 1f / ANIM_STEPS;

            if (_animationTarget > _knobPosition)
                _knobPosition = Math.Min(_knobPosition + step, _animationTarget);
            else
                _knobPosition = Math.Max(_knobPosition - step, _animationTarget);

            Invalidate();

            if (Math.Abs(_knobPosition - _animationTarget) < 0.001f)
            {
                _knobPosition = _animationTarget;
                _animTimer.Stop();
            }
        }

        // ══════════════════════════════════════════════
        //  MOUSE CLICK
        // ══════════════════════════════════════════════
        protected override void OnClick(EventArgs e)
        {
            CheckedState = !_checkedState;
            base.OnClick(e);
        }

        // ══════════════════════════════════════════════
        //  PAINT
        // ══════════════════════════════════════════════
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighQuality;

            int w = Width;
            int h = Height;

            // ── 1. BACKGROUND ──────────────────────────────────────────
            if (_baseColor != Color.Transparent)
            {
                using var bgBrush = new SolidBrush(_baseColor);
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            // ── 2. TRACK RECT  (inset by half-stroke so border is never clipped) ──
            float strokeHalf = _azeuStroke ? _azeuStrokeTolerance / 2f : 0f;
            var trackRect = new RectangleF(
                strokeHalf,
                strokeHalf,
                w - strokeHalf * 2f - 1f,
                h - strokeHalf * 2f - 1f);

            // ── 3. INTERPOLATE TRACK COLOR (OFF → ON) ─────────────────
            Color trackColor = InterpolateColor(_azeuSecondColor, _azeuMainColor, _knobPosition);

            // ── 4. DRAW TRACK ──────────────────────────────────────────
            if (_azeuRoundedCorner)
            {
                int radius = Math.Min(
                    _azeuRoundCornerAmt * 2,
                    (int)Math.Min(trackRect.Width, trackRect.Height));

                using var trackPath = RoundedRect(trackRect, radius);
                using (var trackBrush = new SolidBrush(trackColor))
                    g.FillPath(trackBrush, trackPath);

                if (_azeuStroke)
                {
                    using var pen = new Pen(_azeuStrokeColor, _azeuStrokeTolerance);
                    g.DrawPath(pen, trackPath);
                }
            }
            else
            {
                using (var trackBrush = new SolidBrush(trackColor))
                    g.FillRectangle(trackBrush, trackRect);

                if (_azeuStroke)
                {
                    using var pen = new Pen(_azeuStrokeColor, _azeuStrokeTolerance);
                    g.DrawRectangle(pen, trackRect.X, trackRect.Y, trackRect.Width, trackRect.Height);
                }
            }

            // ── 5. KNOB GEOMETRY  (mathematically centred) ────────────
            float vPadding = Math.Max(2f, trackRect.Height * 0.15f);
            float knobDiam = trackRect.Height - vPadding * 2f;
            float knobY = trackRect.Y + (trackRect.Height - knobDiam) / 2f;  // true centre

            float hPadding = vPadding;
            float knobMinX = trackRect.X + hPadding;
            float knobMaxX = trackRect.Right - knobDiam - hPadding;
            float knobX = knobMinX + (knobMaxX - knobMinX) * _knobPosition;

            var knobRect = new RectangleF(knobX, knobY, knobDiam, knobDiam);

            // ── 6. INTERPOLATE KNOB COLOR ──────────────────────────────
            Color knobColor = InterpolateColor(_azeuColorOFF, _azeuColorON, _knobPosition);

            // ── 7. KNOB SHADOW ─────────────────────────────────────────
            var shadowRect = new RectangleF(
                knobRect.X + 1f,
                knobRect.Y + 1.5f,
                knobRect.Width,
                knobRect.Height);

            // Knob radius derived from AzeuKnobRoundness (0–100 mapped to 0–knobDiam/2)
            int knobRadius = (int)(knobDiam / 2f * (_azeuKnobRoundness / 100f));

            using (var shadowBrush = new SolidBrush(Color.FromArgb(45, 0, 0, 0)))
            using (var shadowPath = RoundedRect(shadowRect, knobRadius))
                g.FillPath(shadowBrush, shadowPath);

            // ── 8. DRAW KNOB  (clean flat, roundness controlled by AzeuKnobRoundness) ──
            using var knobPath = RoundedRect(knobRect, knobRadius);

            using (var knobBrush = new SolidBrush(knobColor))
                g.FillPath(knobBrush, knobPath);
        }

        // ══════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════

        /// <summary>Returns a GraphicsPath representing a rectangle with uniformly rounded corners.</summary>
        private static GraphicsPath RoundedRect(RectangleF b, int radius)
        {
            int d = (int)Math.Min(radius * 2, Math.Min(b.Width, b.Height));
            d = Math.Max(d, 1);

            var path = new GraphicsPath();
            path.AddArc(b.X, b.Y, d, d, 180, 90);
            path.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            path.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            path.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Linearly interpolates between two colors by t ∈ [0, 1].</summary>
        private static Color InterpolateColor(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        // ══════════════════════════════════════════════
        //  DISPOSE
        // ══════════════════════════════════════════════
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}