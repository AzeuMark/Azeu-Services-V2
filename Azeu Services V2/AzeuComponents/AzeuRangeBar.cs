using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AzeuComponents
{
    // ══════════════════════════════════════════════
    //  ENUMERATIONS
    // ══════════════════════════════════════════════

    /// <summary>Defines the shape of the range bar ball/knob.</summary>
    public enum AzeuBallType
    {
        /// <summary>Circular ball/knob.</summary>
        Round,
        /// <summary>Square ball/knob with optional rounded corners.</summary>
        Square
    }

    /// <summary>Defines where the value label is displayed.</summary>
    public enum AzeuValueLocation
    {
        /// <summary>Value displayed to the left of the bar.</summary>
        Left,
        /// <summary>Value displayed to the right of the bar.</summary>
        Right,
        /// <summary>Value displayed above the ball.</summary>
        AboveBall,
        /// <summary>Value displayed inside/on the ball.</summary>
        OnBall,
        /// <summary>Value not displayed (use ShowValue = false instead).</summary>
        None
    }

    /// <summary>
    /// AzeuRangeBar — Fully Customizable Range/Slider Control
    /// Compatible with .NET 8 | Windows Forms
    /// Designed to work alongside RealTaiizorUI Library
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    public class AzeuRangeBar : Control
    {
        // ══════════════════════════════════════════════
        //  CONSTANTS
        // ══════════════════════════════════════════════
        private const int MIN_WIDTH = 100;
        private const int MIN_HEIGHT = 30;
        private const int ANIM_INTERVAL = 15;

        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════

        // Value
        private float _value = 0f;
        private float _minValue = 0f;
        private float _maxValue = 100f;
        private float _valueStep = 1f;
        private bool _snapToStep = true;
        private int _decimalPlaces = 0;

        // Ball/Knob Appearance
        private AzeuBallType _ballType = AzeuBallType.Round;
        private Color _ballColor = Color.FromArgb(220, 53, 69);
        private Color _ballHoverColor = Color.FromArgb(200, 35, 51);
        private Color _ballDragColor = Color.FromArgb(165, 29, 42);
        private bool _ballStroke = true;
        private Color _ballStrokeColor = Color.FromArgb(185, 45, 58);
        private int _ballStrokeThickness = 2;
        private int _ballSize = 22;
        private int _ballRoundedness = 4;
        private bool _ballShadow = true;
        private Color _ballShadowColor = Color.FromArgb(60, 0, 0, 0);

        // Track/Bar Appearance
        private Color _trackColor = Color.FromArgb(60, 60, 60);
        private Color _trackStrokeColor = Color.FromArgb(80, 80, 80);
        private bool _trackStroke = false;
        private int _trackStrokeThickness = 1;
        private int _trackHeight = 8;
        private int _trackRoundedness = 4;

        // Step Markers
        private bool _showStepMarkers = false;
        private Color _stepMarkerColor = Color.FromArgb(100, 100, 100);
        private int _stepMarkerHeight = 6;

        // Fill Bar
        private Color _fillBarColor = Color.FromArgb(220, 53, 69);
        private Color _fillBarFullColor = Color.FromArgb(165, 29, 42);
        private bool _fillBarGradient = true;

        // Value Display
        private bool _showValue = true;
        private AzeuValueLocation _valueLocation = AzeuValueLocation.Right;
        private Color _valueTextColor = Color.FromArgb(220, 53, 69);
        private Color _valueBgColor = Color.Transparent;
        private Font _valueFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        private string _valuePrefix = "";
        private string _valueSuffix = "";
        private int _valueSpacing = 10;

        // Focus Indicator
        private bool _showFocusIndicator = true;
        private Color _focusIndicatorColor = Color.FromArgb(100, 220, 53, 69);

        // Interaction State
        private bool _isDragging = false;
        private bool _isHovering = false;
        private bool _isHoveringBall = false;
        private bool _focusedByMouse = false;
        private float _displayValue;  // Value used for rendering (for smooth animation when not snapping)

        // Animation (only used when SnapToStep = false and SmoothDrag = true)
        private readonly System.Windows.Forms.Timer _animTimer;
        private bool _smoothDrag = true;
        private float _animSpeed = 0.15f;

        // ══════════════════════════════════════════════
        //  EVENTS
        // ══════════════════════════════════════════════

        /// <summary>Fired when the value changes.</summary>
        [Category("Azeu Attributes")]
        [Description("Fired when the range bar value changes.")]
        public event EventHandler? ValueChanged;

        /// <summary>Fired when dragging starts.</summary>
        [Category("Azeu Attributes")]
        [Description("Fired when the user starts dragging the ball.")]
        public event EventHandler? DragStarted;

        /// <summary>Fired when dragging ends.</summary>
        [Category("Azeu Attributes")]
        [Description("Fired when the user stops dragging the ball.")]
        public event EventHandler? DragEnded;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════
        public AzeuRangeBar()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.Selectable,
                true);

            Size = new Size(250, 40);
            MinimumSize = new Size(MIN_WIDTH, MIN_HEIGHT);
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
            DoubleBuffered = true;

            _displayValue = _value;

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = ANIM_INTERVAL;
            _animTimer.Tick += AnimTimer_Tick;
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Value
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Current value of the range bar.")]
        [DefaultValue(0f)]
        public float Value
        {
            get => _value;
            set
            {
                float newValue = _snapToStep ? SnapValueToStep(value) : value;
                float clamped = Math.Clamp(newValue, _minValue, _maxValue);

                if (Math.Abs(_value - clamped) < 0.0001f) return;

                _value = clamped;
                _displayValue = clamped;
                ValueChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Minimum value of the range bar.")]
        [DefaultValue(0f)]
        public float MinValue
        {
            get => _minValue;
            set
            {
                _minValue = value;
                ValidateValueStep();
                if (_value < _minValue) Value = _minValue;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Maximum value of the range bar.")]
        [DefaultValue(100f)]
        public float MaxValue
        {
            get => _maxValue;
            set
            {
                _maxValue = value;
                ValidateValueStep();
                if (_value > _maxValue) Value = _maxValue;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Step/jump value per drag. Value will snap to multiples of this step. Cannot exceed (MaxValue - MinValue).")]
        [DefaultValue(1f)]
        public float ValueStep
        {
            get => _valueStep;
            set
            {
                float range = _maxValue - _minValue;

                if (value <= 0)
                    value = 1f;

                if (value > range)
                    value = range;

                _valueStep = value;

                if (_snapToStep)
                {
                    Value = SnapValueToStep(_value);
                }

                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("When true, value snaps to step increments. When false, free dragging is allowed.")]
        [DefaultValue(true)]
        public bool SnapToStep
        {
            get => _snapToStep;
            set
            {
                _snapToStep = value;
                if (_snapToStep)
                {
                    Value = SnapValueToStep(_value);
                }
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Number of decimal places to display for the value.")]
        [DefaultValue(0)]
        public int DecimalPlaces
        {
            get => _decimalPlaces;
            set
            {
                _decimalPlaces = Math.Clamp(value, 0, 5);
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Ball/Knob Appearance
        // ══════════════════════════════════════════════

        [Category("Azeu Ball")]
        [Description("Shape of the ball/knob: Round or Square.")]
        [DefaultValue(AzeuBallType.Round)]
        public AzeuBallType BallType
        {
            get => _ballType;
            set { _ballType = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Base color of the ball/knob.")]
        public Color BallColor
        {
            get => _ballColor;
            set { _ballColor = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Color of the ball/knob when hovering.")]
        public Color BallHoverColor
        {
            get => _ballHoverColor;
            set { _ballHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Color of the ball/knob when dragging.")]
        public Color BallDragColor
        {
            get => _ballDragColor;
            set { _ballDragColor = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Enable or disable stroke/border around the ball.")]
        [DefaultValue(true)]
        public bool BallStroke
        {
            get => _ballStroke;
            set { _ballStroke = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Color of the ball stroke/border.")]
        public Color BallStrokeColor
        {
            get => _ballStrokeColor;
            set { _ballStrokeColor = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Thickness of the ball stroke/border (1-6).")]
        [DefaultValue(2)]
        public int BallStrokeThickness
        {
            get => _ballStrokeThickness;
            set
            {
                _ballStrokeThickness = Math.Clamp(value, 1, 6);
                Invalidate();
            }
        }

        [Category("Azeu Ball")]
        [Description("Size (diameter) of the ball/knob in pixels (12-50).")]
        [DefaultValue(22)]
        public int BallSize
        {
            get => _ballSize;
            set
            {
                _ballSize = Math.Clamp(value, 12, 50);
                Invalidate();
            }
        }

        [Category("Azeu Ball")]
        [Description("Corner roundedness for square ball type (1-20).")]
        [DefaultValue(4)]
        public int BallRoundedness
        {
            get => _ballRoundedness;
            set
            {
                _ballRoundedness = Math.Clamp(value, 1, 20);
                Invalidate();
            }
        }

        [Category("Azeu Ball")]
        [Description("Enable shadow under the ball.")]
        [DefaultValue(true)]
        public bool BallShadow
        {
            get => _ballShadow;
            set { _ballShadow = value; Invalidate(); }
        }

        [Category("Azeu Ball")]
        [Description("Color of the ball shadow.")]
        public Color BallShadowColor
        {
            get => _ballShadowColor;
            set { _ballShadowColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Track/Bar Appearance
        // ══════════════════════════════════════════════

        [Category("Azeu Track")]
        [Description("Background color of the track/bar.")]
        public Color TrackColor
        {
            get => _trackColor;
            set { _trackColor = value; Invalidate(); }
        }

        [Category("Azeu Track")]
        [Description("Enable stroke/border around the track.")]
        [DefaultValue(false)]
        public bool TrackStroke
        {
            get => _trackStroke;
            set { _trackStroke = value; Invalidate(); }
        }

        [Category("Azeu Track")]
        [Description("Color of the track stroke/border.")]
        public Color TrackStrokeColor
        {
            get => _trackStrokeColor;
            set { _trackStrokeColor = value; Invalidate(); }
        }

        [Category("Azeu Track")]
        [Description("Thickness of the track stroke/border (1-4).")]
        [DefaultValue(1)]
        public int TrackStrokeThickness
        {
            get => _trackStrokeThickness;
            set
            {
                _trackStrokeThickness = Math.Clamp(value, 1, 4);
                Invalidate();
            }
        }

        [Category("Azeu Track")]
        [Description("Height of the track/bar in pixels (4-30).")]
        [DefaultValue(8)]
        public int TrackHeight
        {
            get => _trackHeight;
            set
            {
                _trackHeight = Math.Clamp(value, 4, 30);
                Invalidate();
            }
        }

        [Category("Azeu Track")]
        [Description("Corner roundedness of the track (0-20).")]
        [DefaultValue(4)]
        public int TrackRoundedness
        {
            get => _trackRoundedness;
            set
            {
                _trackRoundedness = Math.Clamp(value, 0, 20);
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Step Markers
        // ══════════════════════════════════════════════

        [Category("Azeu Step")]
        [Description("Show tick/step markers along the track.")]
        [DefaultValue(false)]
        public bool ShowStepMarkers
        {
            get => _showStepMarkers;
            set { _showStepMarkers = value; Invalidate(); }
        }

        [Category("Azeu Step")]
        [Description("Color of the step markers.")]
        public Color StepMarkerColor
        {
            get => _stepMarkerColor;
            set { _stepMarkerColor = value; Invalidate(); }
        }

        [Category("Azeu Step")]
        [Description("Height of step markers in pixels (2-15).")]
        [DefaultValue(6)]
        public int StepMarkerHeight
        {
            get => _stepMarkerHeight;
            set
            {
                _stepMarkerHeight = Math.Clamp(value, 2, 15);
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Fill Bar
        // ══════════════════════════════════════════════

        [Category("Azeu Fill")]
        [Description("Color of the filled portion of the track.")]
        public Color FillBarColor
        {
            get => _fillBarColor;
            set { _fillBarColor = value; Invalidate(); }
        }

        [Category("Azeu Fill")]
        [Description("Color of the fill bar when value is at maximum.")]
        public Color FillBarFullColor
        {
            get => _fillBarFullColor;
            set { _fillBarFullColor = value; Invalidate(); }
        }

        [Category("Azeu Fill")]
        [Description("Enable gradient transition from FillBarColor to FillBarFullColor.")]
        [DefaultValue(true)]
        public bool FillBarGradient
        {
            get => _fillBarGradient;
            set { _fillBarGradient = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Value Display
        // ══════════════════════════════════════════════

        [Category("Azeu Value")]
        [Description("Show or hide the value label.")]
        [DefaultValue(true)]
        public bool ShowValue
        {
            get => _showValue;
            set { _showValue = value; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Location of the value label relative to the bar.")]
        [DefaultValue(AzeuValueLocation.Right)]
        public AzeuValueLocation ValueLocation
        {
            get => _valueLocation;
            set { _valueLocation = value; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Color of the value text.")]
        public Color ValueTextColor
        {
            get => _valueTextColor;
            set { _valueTextColor = value; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Background color behind the value text.")]
        public Color ValueBgColor
        {
            get => _valueBgColor;
            set { _valueBgColor = value; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Font used for the value text.")]
        public Font ValueFont
        {
            get => _valueFont;
            set { _valueFont = value; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Text to display before the value (e.g., '$').")]
        [DefaultValue("")]
        public string ValuePrefix
        {
            get => _valuePrefix;
            set { _valuePrefix = value ?? ""; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Text to display after the value (e.g., '%').")]
        [DefaultValue("")]
        public string ValueSuffix
        {
            get => _valueSuffix;
            set { _valueSuffix = value ?? ""; Invalidate(); }
        }

        [Category("Azeu Value")]
        [Description("Spacing between value label and the bar.")]
        [DefaultValue(10)]
        public int ValueSpacing
        {
            get => _valueSpacing;
            set { _valueSpacing = Math.Max(0, value); Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Focus Indicator
        // ══════════════════════════════════════════════

        [Category("Azeu Focus")]
        [Description("Show focus indicator when control is focused via keyboard.")]
        [DefaultValue(true)]
        public bool ShowFocusIndicator
        {
            get => _showFocusIndicator;
            set { _showFocusIndicator = value; Invalidate(); }
        }

        [Category("Azeu Focus")]
        [Description("Color of the focus indicator.")]
        public Color FocusIndicatorColor
        {
            get => _focusIndicatorColor;
            set { _focusIndicatorColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Interaction
        // ══════════════════════════════════════════════

        [Category("Azeu Interaction")]
        [Description("Enable smooth animation when dragging (only applies when SnapToStep is false).")]
        [DefaultValue(true)]
        public bool SmoothDrag
        {
            get => _smoothDrag;
            set { _smoothDrag = value; }
        }

        [Category("Azeu Interaction")]
        [Description("Animation speed for smooth drag (0.05-0.5). Only applies when SnapToStep is false.")]
        [DefaultValue(0.15f)]
        public float AnimationSpeed
        {
            get => _animSpeed;
            set { _animSpeed = Math.Clamp(value, 0.05f, 0.5f); }
        }

        [Browsable(false)]
        public bool IsDragging => _isDragging;

        // ══════════════════════════════════════════════
        //  COMPUTED PROPERTIES
        // ══════════════════════════════════════════════

        /// <summary>Gets the normalized value (0 to 1) for display.</summary>
        [Browsable(false)]
        public float NormalizedValue
        {
            get
            {
                if (Math.Abs(_maxValue - _minValue) < 0.0001f) return 0f;
                return (_displayValue - _minValue) / (_maxValue - _minValue);
            }
        }

        /// <summary>Gets whether the value is at maximum.</summary>
        [Browsable(false)]
        public bool IsAtMaximum => Math.Abs(_value - _maxValue) < 0.0001f;

        /// <summary>Gets the number of steps between min and max.</summary>
        [Browsable(false)]
        public int StepCount
        {
            get
            {
                if (_valueStep <= 0) return 0;
                return (int)Math.Floor((_maxValue - _minValue) / _valueStep);
            }
        }

        // ══════════════════════════════════════════════
        //  VALUE STEP HELPERS
        // ══════════════════════════════════════════════

        /// <summary>Snaps a value to the nearest step increment.</summary>
        private float SnapValueToStep(float value)
        {
            if (_valueStep <= 0)
                return value;

            float stepsFromMin = (value - _minValue) / _valueStep;
            float nearestStep = (float)Math.Round(stepsFromMin);
            float snappedValue = _minValue + (nearestStep * _valueStep);

            return Math.Clamp(snappedValue, _minValue, _maxValue);
        }

        /// <summary>Validates and adjusts ValueStep if necessary.</summary>
        private void ValidateValueStep()
        {
            float range = _maxValue - _minValue;

            if (range <= 0)
            {
                _valueStep = 1f;
                return;
            }

            if (_valueStep > range)
            {
                _valueStep = range;
            }

            if (_valueStep <= 0)
            {
                _valueStep = 1f;
            }
        }

        /// <summary>Gets all step values between min and max.</summary>
        public float[] GetStepValues()
        {
            if (_valueStep <= 0) return Array.Empty<float>();

            int count = StepCount + 1;
            float[] values = new float[count];

            for (int i = 0; i < count; i++)
            {
                values[i] = Math.Min(_minValue + (i * _valueStep), _maxValue);
            }

            return values;
        }

        // ══════════════════════════════════════════════
        //  ANIMATION (only for non-snapping mode)
        // ══════════════════════════════════════════════

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            // Animation only applies when NOT snapping
            if (_snapToStep || !_smoothDrag || !_isDragging)
            {
                _animTimer.Stop();
                _displayValue = _value;
                Invalidate();
                return;
            }

            float diff = _value - _displayValue;
            if (Math.Abs(diff) < 0.01f)
            {
                _displayValue = _value;
                _animTimer.Stop();
            }
            else
            {
                _displayValue += diff * _animSpeed;
            }

            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  GEOMETRY HELPERS
        // ══════════════════════════════════════════════

        private RectangleF GetTrackRect()
        {
            float valueWidth = 0;
            if (_showValue && (_valueLocation == AzeuValueLocation.Left || _valueLocation == AzeuValueLocation.Right))
            {
                using var g = CreateGraphics();
                string valueText = FormatValue(_maxValue);
                valueWidth = g.MeasureString(valueText, _valueFont).Width + _valueSpacing;
            }

            float ballRadius = _ballSize / 2f;
            float leftPadding = ballRadius;
            float rightPadding = ballRadius;

            if (_valueLocation == AzeuValueLocation.Left)
                leftPadding += valueWidth;
            else if (_valueLocation == AzeuValueLocation.Right)
                rightPadding += valueWidth;

            float trackY = (Height - _trackHeight) / 2f;
            float trackWidth = Width - leftPadding - rightPadding;

            return new RectangleF(leftPadding, trackY, trackWidth, _trackHeight);
        }

        private float GetBallCenterX()
        {
            var trackRect = GetTrackRect();
            return trackRect.X + trackRect.Width * NormalizedValue;
        }

        private RectangleF GetBallRect()
        {
            float centerX = GetBallCenterX();
            float centerY = Height / 2f;
            float radius = _ballSize / 2f;

            return new RectangleF(
                centerX - radius,
                centerY - radius,
                _ballSize,
                _ballSize);
        }

        private bool IsPointOverBall(Point pt)
        {
            var ballRect = GetBallRect();
            ballRect.Inflate(4, 4);
            return ballRect.Contains(pt);
        }

        // ══════════════════════════════════════════════
        //  FOCUS EVENTS
        // ══════════════════════════════════════════════

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            _focusedByMouse = false;
            base.OnLostFocus(e);
            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  MOUSE EVENTS
        // ══════════════════════════════════════════════

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovering = false;
            _isHoveringBall = false;
            if (!_isDragging) Cursor = Cursors.Hand;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool wasHoveringBall = _isHoveringBall;
            _isHoveringBall = IsPointOverBall(e.Location);

            if (_isHoveringBall != wasHoveringBall)
                Invalidate();

            if (_isDragging)
            {
                UpdateValueFromMouse(e.X);
            }

            base.OnMouseMove(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _focusedByMouse = true;
                Focus();
                _isDragging = true;
                Cursor = Cursors.SizeWE;
                DragStarted?.Invoke(this, EventArgs.Empty);

                // Only start animation timer for non-snapping smooth drag
                if (_smoothDrag && !_snapToStep)
                {
                    _animTimer.Start();
                }

                UpdateValueFromMouse(e.X);
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                Cursor = Cursors.Hand;
                _animTimer.Stop();

                // Ensure display value matches actual value
                _displayValue = _value;

                DragEnded?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
            base.OnMouseUp(e);
        }

        private void UpdateValueFromMouse(int mouseX)
        {
            var trackRect = GetTrackRect();

            float relativeX = mouseX - trackRect.X;
            float normalized = Math.Clamp(relativeX / trackRect.Width, 0f, 1f);
            float rawValue = _minValue + (_maxValue - _minValue) * normalized;

            float newValue;

            if (_snapToStep)
            {
                // SNAP MODE: Immediately snap to nearest step
                newValue = SnapValueToStep(rawValue);
                newValue = Math.Clamp(newValue, _minValue, _maxValue);

                if (Math.Abs(_value - newValue) > 0.0001f)
                {
                    _value = newValue;
                    _displayValue = newValue;  // Immediately update display value
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            else
            {
                // FREE MODE: Allow any value, optionally with smooth animation
                newValue = Math.Clamp(rawValue, _minValue, _maxValue);

                if (Math.Abs(_value - newValue) > 0.0001f)
                {
                    _value = newValue;

                    if (!_smoothDrag)
                    {
                        _displayValue = newValue;
                    }
                    // If smooth drag is enabled, display value is updated by animation timer

                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }

            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  KEYBOARD SUPPORT
        // ══════════════════════════════════════════════

        protected override void OnKeyDown(KeyEventArgs e)
        {
            _focusedByMouse = false;

            float step = _valueStep;
            float bigStep = _valueStep * 10;

            float range = _maxValue - _minValue;
            if (bigStep > range) bigStep = range;

            float newValue = _value;

            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.Down:
                    newValue = _value - (e.Shift ? bigStep : step);
                    e.Handled = true;
                    break;
                case Keys.Right:
                case Keys.Up:
                    newValue = _value + (e.Shift ? bigStep : step);
                    e.Handled = true;
                    break;
                case Keys.Home:
                    newValue = _minValue;
                    e.Handled = true;
                    break;
                case Keys.End:
                    newValue = _maxValue;
                    e.Handled = true;
                    break;
            }

            if (e.Handled)
            {
                // Apply snapping and clamping
                if (_snapToStep)
                {
                    newValue = SnapValueToStep(newValue);
                }
                newValue = Math.Clamp(newValue, _minValue, _maxValue);

                if (Math.Abs(_value - newValue) > 0.0001f)
                {
                    _value = newValue;
                    _displayValue = newValue;
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }

            base.OnKeyDown(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                    return true;
            }
            return base.IsInputKey(keyData);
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
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // ── 1. DRAW STEP MARKERS (behind track) ───────────────────
            if (_showStepMarkers && _valueStep > 0)
            {
                DrawStepMarkers(g);
            }

            // ── 2. DRAW TRACK ─────────────────────────────────────────
            DrawTrack(g);

            // ── 3. DRAW FILL ──────────────────────────────────────────
            DrawFill(g);

            // ── 4. DRAW BALL ──────────────────────────────────────────
            DrawBall(g);

            // ── 5. DRAW VALUE ─────────────────────────────────────────
            if (_showValue)
            {
                DrawValue(g);
            }

            // ── 6. DRAW FOCUS INDICATOR (only for keyboard focus) ─────
            if (_showFocusIndicator && Focused && !_focusedByMouse)
            {
                DrawFocusIndicator(g);
            }
        }

        private void DrawStepMarkers(Graphics g)
        {
            var trackRect = GetTrackRect();
            float centerY = Height / 2f;

            int stepCount = StepCount;
            if (stepCount <= 0 || stepCount > 100) return;

            using var pen = new Pen(_stepMarkerColor, 1);

            for (int i = 0; i <= stepCount; i++)
            {
                float normalized = (float)i / stepCount;
                float x = trackRect.X + trackRect.Width * normalized;

                float markerTop = centerY - (_trackHeight / 2f) - _stepMarkerHeight;
                float markerBottom = centerY + (_trackHeight / 2f) + _stepMarkerHeight;

                g.DrawLine(pen, x, markerTop, x, centerY - (_trackHeight / 2f) - 1);
                g.DrawLine(pen, x, centerY + (_trackHeight / 2f) + 1, x, markerBottom);
            }
        }

        private void DrawTrack(Graphics g)
        {
            var trackRect = GetTrackRect();

            if (_trackRoundedness > 0)
            {
                int radius = Math.Min(_trackRoundedness, (int)(trackRect.Height / 2));
                using var path = RoundedRect(trackRect, radius);

                using (var brush = new SolidBrush(_trackColor))
                    g.FillPath(brush, path);

                if (_trackStroke)
                {
                    using var pen = new Pen(_trackStrokeColor, _trackStrokeThickness);
                    g.DrawPath(pen, path);
                }
            }
            else
            {
                using (var brush = new SolidBrush(_trackColor))
                    g.FillRectangle(brush, trackRect);

                if (_trackStroke)
                {
                    using var pen = new Pen(_trackStrokeColor, _trackStrokeThickness);
                    g.DrawRectangle(pen, trackRect.X, trackRect.Y, trackRect.Width, trackRect.Height);
                }
            }
        }

        private void DrawFill(Graphics g)
        {
            var trackRect = GetTrackRect();
            float fillWidth = trackRect.Width * NormalizedValue;

            if (fillWidth < 1) return;

            var fillRect = new RectangleF(trackRect.X, trackRect.Y, fillWidth, trackRect.Height);

            // Use display value for gradient calculation
            float displayNormalized = NormalizedValue;

            Color fillColor;
            if (_fillBarGradient)
            {
                fillColor = InterpolateColor(_fillBarColor, _fillBarFullColor, displayNormalized);
            }
            else
            {
                fillColor = IsAtMaximum ? _fillBarFullColor : _fillBarColor;
            }

            if (_trackRoundedness > 0)
            {
                int radius = Math.Min(_trackRoundedness, (int)(trackRect.Height / 2));

                using var trackPath = RoundedRect(trackRect, radius);
                g.SetClip(trackPath);

                using (var brush = new SolidBrush(fillColor))
                    g.FillRectangle(brush, fillRect);

                g.ResetClip();
            }
            else
            {
                using (var brush = new SolidBrush(fillColor))
                    g.FillRectangle(brush, fillRect);
            }
        }

        private void DrawBall(Graphics g)
        {
            var ballRect = GetBallRect();

            Color currentBallColor;
            if (_isDragging)
                currentBallColor = _ballDragColor;
            else if (_isHoveringBall)
                currentBallColor = _ballHoverColor;
            else
                currentBallColor = _ballColor;

            // Draw shadow
            if (_ballShadow)
            {
                var shadowRect = new RectangleF(
                    ballRect.X + 1.5f,
                    ballRect.Y + 2f,
                    ballRect.Width,
                    ballRect.Height);

                if (_ballType == AzeuBallType.Round)
                {
                    using var shadowBrush = new SolidBrush(_ballShadowColor);
                    g.FillEllipse(shadowBrush, shadowRect);
                }
                else
                {
                    int radius = Math.Min(_ballRoundedness, (int)(ballRect.Height / 2));
                    using var shadowPath = RoundedRect(shadowRect, radius);
                    using var shadowBrush = new SolidBrush(_ballShadowColor);
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            // Draw ball
            if (_ballType == AzeuBallType.Round)
            {
                using (var brush = new SolidBrush(currentBallColor))
                    g.FillEllipse(brush, ballRect);

                if (_ballStroke)
                {
                    using var pen = new Pen(_ballStrokeColor, _ballStrokeThickness);
                    var strokeRect = new RectangleF(
                        ballRect.X + _ballStrokeThickness / 2f,
                        ballRect.Y + _ballStrokeThickness / 2f,
                        ballRect.Width - _ballStrokeThickness,
                        ballRect.Height - _ballStrokeThickness);
                    g.DrawEllipse(pen, strokeRect);
                }
            }
            else
            {
                int radius = Math.Min(_ballRoundedness, (int)(ballRect.Height / 2));
                using var ballPath = RoundedRect(ballRect, radius);

                using (var brush = new SolidBrush(currentBallColor))
                    g.FillPath(brush, ballPath);

                if (_ballStroke)
                {
                    var strokeRect = new RectangleF(
                        ballRect.X + _ballStrokeThickness / 2f,
                        ballRect.Y + _ballStrokeThickness / 2f,
                        ballRect.Width - _ballStrokeThickness,
                        ballRect.Height - _ballStrokeThickness);
                    using var strokePath = RoundedRect(strokeRect, radius);
                    using var pen = new Pen(_ballStrokeColor, _ballStrokeThickness);
                    g.DrawPath(pen, strokePath);
                }
            }
        }

        private void DrawValue(Graphics g)
        {
            // Always show the actual snapped value, not the display value
            string valueText = FormatValue(_value);
            SizeF textSize = g.MeasureString(valueText, _valueFont);
            PointF textPos;

            var trackRect = GetTrackRect();
            var ballRect = GetBallRect();

            switch (_valueLocation)
            {
                case AzeuValueLocation.Left:
                    textPos = new PointF(
                        trackRect.X - textSize.Width - _valueSpacing,
                        (Height - textSize.Height) / 2f);
                    break;

                case AzeuValueLocation.Right:
                    textPos = new PointF(
                        trackRect.Right + _valueSpacing,
                        (Height - textSize.Height) / 2f);
                    break;

                case AzeuValueLocation.AboveBall:
                    textPos = new PointF(
                        ballRect.X + (ballRect.Width - textSize.Width) / 2f,
                        ballRect.Y - textSize.Height - 4);
                    break;

                case AzeuValueLocation.OnBall:
                    textPos = new PointF(
                        ballRect.X + (ballRect.Width - textSize.Width) / 2f,
                        ballRect.Y + (ballRect.Height - textSize.Height) / 2f);
                    break;

                default:
                    return;
            }

            if (_valueBgColor != Color.Transparent)
            {
                var bgRect = new RectangleF(
                    textPos.X - 3,
                    textPos.Y - 1,
                    textSize.Width + 6,
                    textSize.Height + 2);
                using var bgBrush = new SolidBrush(_valueBgColor);
                g.FillRectangle(bgBrush, bgRect);
            }

            Color textColor = _valueLocation == AzeuValueLocation.OnBall
                ? GetContrastColor(GetCurrentBallColor())
                : _valueTextColor;

            using var textBrush = new SolidBrush(textColor);
            g.DrawString(valueText, _valueFont, textBrush, textPos);
        }

        private Color GetCurrentBallColor()
        {
            if (_isDragging)
                return _ballDragColor;
            else if (_isHoveringBall)
                return _ballHoverColor;
            else
                return _ballColor;
        }

        private void DrawFocusIndicator(Graphics g)
        {
            var ballRect = GetBallRect();
            ballRect.Inflate(3, 3);

            using var pen = new Pen(_focusIndicatorColor, 2);
            pen.DashStyle = DashStyle.Dot;

            if (_ballType == AzeuBallType.Round)
            {
                g.DrawEllipse(pen, ballRect);
            }
            else
            {
                int radius = Math.Min(_ballRoundedness + 2, (int)(ballRect.Height / 2));
                using var path = RoundedRect(ballRect, radius);
                g.DrawPath(pen, path);
            }
        }

        // ══════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════

        private string FormatValue(float value)
        {
            string format = _decimalPlaces > 0 ? $"F{_decimalPlaces}" : "F0";
            return $"{_valuePrefix}{value.ToString(format)}{_valueSuffix}";
        }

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

        private static Color InterpolateColor(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private static Color GetContrastColor(Color bg)
        {
            double luminance = (0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B) / 255;
            return luminance > 0.5 ? Color.Black : Color.White;
        }

        // ══════════════════════════════════════════════
        //  DISPOSE
        // ══════════════════════════════════════════════

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer.Dispose();
                _valueFont?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}