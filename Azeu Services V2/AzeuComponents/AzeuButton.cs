using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AzeuComponents
{
    // ══════════════════════════════════════════════
    //  ENUMERATIONS
    // ══════════════════════════════════════════════

    /// <summary>Defines the shape style of the AzeuButton.</summary>
    public enum AzeuButtonShape
    {
        /// <summary>Basic square with no rounded corners.</summary>
        None,
        /// <summary>Square with rounded corners (controlled by AzeuRoundedness).</summary>
        Square,
        /// <summary>Fully rounded/circular ends (pill shape).</summary>
        Round
    }

    /// <summary>Defines the position of the image relative to the text.</summary>
    public enum AzeuImageLocation
    {
        /// <summary>Image appears to the left of the text.</summary>
        Left,
        /// <summary>Image appears to the right of the text.</summary>
        Right
    }

    /// <summary>Predefined color palettes for AzeuButton.</summary>
    public enum AzeuColorPalette
    {
        /// <summary>Classic Bootstrap-inspired red.</summary>
        ClassicRed,
        /// <summary>Google Material Design red.</summary>
        MaterialRed,
        /// <summary>Modern Tailwind CSS red.</summary>
        VibrantRed,
        /// <summary>Deep crimson/wine red.</summary>
        CrimsonRed,
        /// <summary>Bright Ferrari-inspired red.</summary>
        FerrariRed,
        /// <summary>User-defined custom colors.</summary>
        Custom
    }

    /// <summary>Defines what content is displayed on the button.</summary>
    public enum AzeuContentDisplay
    {
        /// <summary>Display both image and text.</summary>
        ImageAndText,
        /// <summary>Display only the image (text is hidden).</summary>
        ImageOnly,
        /// <summary>Display only the text (image is hidden).</summary>
        TextOnly
    }

    /// <summary>
    /// AzeuButton — Fully Customizable Button Control
    /// Compatible with .NET 8 | Windows Forms
    /// Designed to work alongside RealTaiizorUI Library
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    [DefaultProperty("Text")]
    public class AzeuButton : Control
    {
        // ══════════════════════════════════════════════
        //  CONSTANTS
        // ══════════════════════════════════════════════
        private const int MIN_WIDTH = 40;
        private const int MIN_HEIGHT = 30;
        private const int ANIM_STEPS = 10;
        private const int ANIM_INTERVAL = 15;

        // ══════════════════════════════════════════════
        //  COLOR PALETTE DEFINITIONS
        // ══════════════════════════════════════════════

        /// <summary>
        /// Color palette structure for easy theme management.
        /// </summary>
        public struct ButtonColorSet
        {
            public Color BaseColor;
            public Color HoverColor;
            public Color PressedColor;
            public Color DisabledColor;
            public Color StrokeColor;
            public Color TextColor;
            public Color TextDisabledColor;

            public ButtonColorSet(
                Color baseColor, Color hoverColor, Color pressedColor,
                Color disabledColor, Color strokeColor,
                Color textColor, Color textDisabledColor)
            {
                BaseColor = baseColor;
                HoverColor = hoverColor;
                PressedColor = pressedColor;
                DisabledColor = disabledColor;
                StrokeColor = strokeColor;
                TextColor = textColor;
                TextDisabledColor = textDisabledColor;
            }
        }

        // ── PREDEFINED RED PALETTES ───────────────────────────────────

        /// <summary>Classic Bootstrap-inspired red palette.</summary>
        public static readonly ButtonColorSet PaletteClassicRed = new(
            baseColor: Color.FromArgb(220, 53, 69),
            hoverColor: Color.FromArgb(200, 35, 51),
            pressedColor: Color.FromArgb(165, 29, 42),
            disabledColor: Color.FromArgb(180, 130, 135),
            strokeColor: Color.FromArgb(185, 45, 58),
            textColor: Color.White,
            textDisabledColor: Color.FromArgb(210, 190, 192)
        );

        /// <summary>Google Material Design red palette.</summary>
        public static readonly ButtonColorSet PaletteMaterialRed = new(
            baseColor: Color.FromArgb(244, 67, 54),
            hoverColor: Color.FromArgb(229, 57, 53),
            pressedColor: Color.FromArgb(198, 40, 40),
            disabledColor: Color.FromArgb(239, 154, 154),
            strokeColor: Color.FromArgb(211, 47, 47),
            textColor: Color.White,
            textDisabledColor: Color.FromArgb(120, 80, 80)
        );

        /// <summary>Modern Tailwind CSS vibrant red palette.</summary>
        public static readonly ButtonColorSet PaletteVibrantRed = new(
            baseColor: Color.FromArgb(239, 68, 68),
            hoverColor: Color.FromArgb(248, 113, 113),
            pressedColor: Color.FromArgb(185, 28, 28),
            disabledColor: Color.FromArgb(254, 202, 202),
            strokeColor: Color.FromArgb(220, 38, 38),
            textColor: Color.White,
            textDisabledColor: Color.FromArgb(100, 70, 70)
        );

        /// <summary>Deep crimson/wine red palette.</summary>
        public static readonly ButtonColorSet PaletteCrimsonRed = new(
            baseColor: Color.FromArgb(190, 30, 45),
            hoverColor: Color.FromArgb(210, 45, 60),
            pressedColor: Color.FromArgb(140, 20, 35),
            disabledColor: Color.FromArgb(170, 140, 145),
            strokeColor: Color.FromArgb(160, 25, 40),
            textColor: Color.White,
            textDisabledColor: Color.FromArgb(200, 180, 182)
        );

        /// <summary>Bright Ferrari-inspired red palette.</summary>
        public static readonly ButtonColorSet PaletteFerrariRed = new(
            baseColor: Color.FromArgb(255, 40, 0),
            hoverColor: Color.FromArgb(255, 70, 30),
            pressedColor: Color.FromArgb(200, 30, 0),
            disabledColor: Color.FromArgb(255, 180, 170),
            strokeColor: Color.FromArgb(220, 35, 0),
            textColor: Color.White,
            textDisabledColor: Color.FromArgb(120, 80, 75)
        );

        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════

        // Palette
        private AzeuColorPalette _selectedPalette = AzeuColorPalette.ClassicRed;

        // Shape & Stroke
        private AzeuButtonShape _azeuShape = AzeuButtonShape.Square;
        private int _azeuRoundedness = 10;
        private bool _azeuStroke = true;
        private int _azeuStrokeThickness = 2;
        private Color _azeuStrokeColor;

        // Colors (initialized from palette)
        private Color _azeuBaseColor;
        private Color _azeuHoverColor;
        private Color _azeuPressedColor;
        private Color _azeuDisabledColor;
        private Color _azeuTextColor;
        private Color _azeuTextDisabledColor;

        // Image
        private Image? _imageSelected = null;
        private AzeuImageLocation _imageLocation = AzeuImageLocation.Left;
        private Size _imageSize = new Size(20, 20);
        private int _imagePadding = 8;
        private int _imageAndTextDistance = 8;          // NEW: Distance between image and text
        private Color _imageFillColor = Color.Empty;    // NEW: Color to fill the image
        private bool _useImageFill = false;             // NEW: Whether to apply image fill

        // Content Display
        private AzeuContentDisplay _contentDisplay = AzeuContentDisplay.ImageAndText;  // NEW

        // Text
        private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;

        // State
        private bool _isHovering = false;
        private bool _isPressed = false;

        // Animation
        private float _animProgress = 0f;
        private float _animTarget = 0f;
        private readonly System.Windows.Forms.Timer _animTimer;

        // Cached tinted image
        private Image? _cachedTintedImage = null;
        private Color _cachedTintColor = Color.Empty;
        private Image? _cachedSourceImage = null;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════
        public AzeuButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.Selectable,
                true);

            Size = new Size(120, 40);
            MinimumSize = new Size(MIN_WIDTH, MIN_HEIGHT);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            BackColor = Color.Transparent;

            // Apply default palette (Classic Red)
            ApplyPalette(PaletteClassicRed);

            _animProgress = 0f;
            _animTarget = 0f;

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = ANIM_INTERVAL;
            _animTimer.Tick += AnimTimer_Tick;
        }

        // ══════════════════════════════════════════════
        //  PALETTE METHODS
        // ══════════════════════════════════════════════

        /// <summary>Applies a predefined color palette to the button.</summary>
        public void ApplyPalette(ButtonColorSet palette)
        {
            _azeuBaseColor = palette.BaseColor;
            _azeuHoverColor = palette.HoverColor;
            _azeuPressedColor = palette.PressedColor;
            _azeuDisabledColor = palette.DisabledColor;
            _azeuStrokeColor = palette.StrokeColor;
            _azeuTextColor = palette.TextColor;
            _azeuTextDisabledColor = palette.TextDisabledColor;
            Invalidate();
        }

        /// <summary>Gets the color set for a specific palette.</summary>
        public static ButtonColorSet GetPaletteColors(AzeuColorPalette palette)
        {
            return palette switch
            {
                AzeuColorPalette.ClassicRed => PaletteClassicRed,
                AzeuColorPalette.MaterialRed => PaletteMaterialRed,
                AzeuColorPalette.VibrantRed => PaletteVibrantRed,
                AzeuColorPalette.CrimsonRed => PaletteCrimsonRed,
                AzeuColorPalette.FerrariRed => PaletteFerrariRed,
                _ => PaletteClassicRed
            };
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Palette Selection
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Select a predefined color palette. Set to Custom to use individual color properties.")]
        [DefaultValue(AzeuColorPalette.ClassicRed)]
        public AzeuColorPalette SelectedPalette
        {
            get => _selectedPalette;
            set
            {
                _selectedPalette = value;
                if (value != AzeuColorPalette.Custom)
                {
                    ApplyPalette(GetPaletteColors(value));
                }
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Shape & Stroke
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Shape of the button: None (square), Square (rounded), Round (pill/circular).")]
        [DefaultValue(AzeuButtonShape.Square)]
        public AzeuButtonShape AzeuShape
        {
            get => _azeuShape;
            set { _azeuShape = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Corner roundedness when AzeuShape is Square or Round (1–100).")]
        [DefaultValue(10)]
        public int AzeuRoundedness
        {
            get => _azeuRoundedness;
            set
            {
                _azeuRoundedness = Math.Clamp(value, 1, 100);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Enable or disable the stroke/border around the button.")]
        [DefaultValue(true)]
        public bool AzeuStroke
        {
            get => _azeuStroke;
            set { _azeuStroke = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Thickness of the stroke/border in pixels (1–10).")]
        [DefaultValue(2)]
        public int AzeuStrokeThickness
        {
            get => _azeuStrokeThickness;
            set
            {
                _azeuStrokeThickness = Math.Clamp(value, 1, 10);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Color of the stroke/border. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuStrokeColor
        {
            get => _azeuStrokeColor;
            set
            {
                _azeuStrokeColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Colors
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Base/normal background color. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuBaseColor
        {
            get => _azeuBaseColor;
            set
            {
                _azeuBaseColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Background color on hover. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuHoverColor
        {
            get => _azeuHoverColor;
            set
            {
                _azeuHoverColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Background color when pressed. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuPressedColor
        {
            get => _azeuPressedColor;
            set
            {
                _azeuPressedColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Background color when disabled. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuDisabledColor
        {
            get => _azeuDisabledColor;
            set
            {
                _azeuDisabledColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Text color. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuTextColor
        {
            get => _azeuTextColor;
            set
            {
                _azeuTextColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Text color when disabled. Modify this to use custom colors (sets palette to Custom).")]
        public Color AzeuTextDisabledColor
        {
            get => _azeuTextDisabledColor;
            set
            {
                _azeuTextDisabledColor = value;
                _selectedPalette = AzeuColorPalette.Custom;
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Content Display (NEW)
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Controls what content is displayed: ImageAndText, ImageOnly, or TextOnly.")]
        [DefaultValue(AzeuContentDisplay.ImageAndText)]
        public AzeuContentDisplay ContentDisplay
        {
            get => _contentDisplay;
            set
            {
                _contentDisplay = value;
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Image
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Image to display on the button.")]
        [DefaultValue(null)]
        public Image? ImageSelected
        {
            get => _imageSelected;
            set
            {
                _imageSelected = value;
                InvalidateTintedImageCache();
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Position of the image relative to the text (Left or Right).")]
        [DefaultValue(AzeuImageLocation.Left)]
        public AzeuImageLocation ImageLocation
        {
            get => _imageLocation;
            set { _imageLocation = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Size of the displayed image.")]
        public Size ImageSize
        {
            get => _imageSize;
            set { _imageSize = value; Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Padding around the image area.")]
        [DefaultValue(8)]
        public int ImagePadding
        {
            get => _imagePadding;
            set { _imagePadding = Math.Max(0, value); Invalidate(); }
        }

        [Category("Azeu Attributes")]
        [Description("Distance in pixels between the image and the text.")]
        [DefaultValue(8)]
        public int ImageAndTextDistance
        {
            get => _imageAndTextDistance;
            set
            {
                _imageAndTextDistance = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Color used to fill/tint the image. Set to Empty or Transparent to disable tinting.")]
        public Color ImageFillColor
        {
            get => _imageFillColor;
            set
            {
                if (_imageFillColor != value)
                {
                    _imageFillColor = value;
                    _useImageFill = !value.IsEmpty && value != Color.Transparent;
                    InvalidateTintedImageCache();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("When true, the image will be tinted with ImageFillColor.")]
        [DefaultValue(false)]
        public bool UseImageFill
        {
            get => _useImageFill;
            set
            {
                if (_useImageFill != value)
                {
                    _useImageFill = value;
                    InvalidateTintedImageCache();
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Text
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Alignment of the content (image + text) within the button.")]
        [DefaultValue(ContentAlignment.MiddleCenter)]
        public ContentAlignment TextAlign
        {
            get => _textAlign;
            set { _textAlign = value; Invalidate(); }
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Category("Azeu Attributes")]
        [Description("The text displayed on the button.")]
        public override string Text
        {
            get => base.Text;
            set { base.Text = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  IMAGE TINTING / FILL
        // ══════════════════════════════════════════════

        /// <summary>Invalidates the cached tinted image so it will be regenerated.</summary>
        private void InvalidateTintedImageCache()
        {
            _cachedTintedImage?.Dispose();
            _cachedTintedImage = null;
            _cachedTintColor = Color.Empty;
            _cachedSourceImage = null;
        }

        /// <summary>
        /// Creates a tinted version of the source image.
        /// Preserves alpha channel and applies the fill color to non-transparent pixels.
        /// </summary>
        private Image? GetTintedImage()
        {
            if (_imageSelected == null)
                return null;

            if (!_useImageFill || _imageFillColor.IsEmpty || _imageFillColor == Color.Transparent)
                return _imageSelected;

            // Return cached version if still valid
            if (_cachedTintedImage != null &&
                _cachedTintColor == _imageFillColor &&
                _cachedSourceImage == _imageSelected)
            {
                return _cachedTintedImage;
            }

            // Create new tinted image
            _cachedTintedImage?.Dispose();

            var original = new Bitmap(_imageSelected);
            var tinted = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb);

            // Normalize fill color components to 0-1 range
            float r = _imageFillColor.R / 255f;
            float g = _imageFillColor.G / 255f;
            float b = _imageFillColor.B / 255f;

            // Color matrix that replaces RGB with fill color while preserving alpha
            var colorMatrix = new ColorMatrix(new float[][]
            {
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { r, g, b, 0, 1 }
            });

            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                using (var graphics = Graphics.FromImage(tinted))
                {
                    graphics.CompositingMode = CompositingMode.SourceCopy;
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.HighQuality;

                    graphics.DrawImage(
                        original,
                        new Rectangle(0, 0, tinted.Width, tinted.Height),
                        0, 0, original.Width, original.Height,
                        GraphicsUnit.Pixel,
                        attributes);
                }
            }

            original.Dispose();

            _cachedTintedImage = tinted;
            _cachedTintColor = _imageFillColor;
            _cachedSourceImage = _imageSelected;

            return _cachedTintedImage;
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

            if (_animTarget > _animProgress)
                _animProgress = Math.Min(_animProgress + step, _animTarget);
            else
                _animProgress = Math.Max(_animProgress - step, _animTarget);

            Invalidate();

            if (Math.Abs(_animProgress - _animTarget) < 0.001f)
            {
                _animProgress = _animTarget;
                _animTimer.Stop();
            }
        }

        // ══════════════════════════════════════════════
        //  MOUSE EVENTS
        // ══════════════════════════════════════════════
        protected override void OnMouseEnter(EventArgs e)
        {
            if (!Enabled) return;
            _isHovering = true;
            _animTarget = 0.5f;
            StartAnimation();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovering = false;
            _isPressed = false;
            _animTarget = 0f;
            StartAnimation();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!Enabled) return;
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                _animTarget = 1f;
                StartAnimation();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (!Enabled) return;
            _isPressed = false;
            _animTarget = _isHovering ? 0.5f : 0f;
            StartAnimation();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  KEYBOARD EVENTS (Accessibility)
        // ══════════════════════════════════════════════
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!Enabled)
            {
                base.OnKeyDown(e);
                return;
            }

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                _isPressed = true;
                _animTarget = 1f;
                StartAnimation();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (!Enabled)
            {
                base.OnKeyUp(e);
                return;
            }

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                _isPressed = false;
                _animTarget = 0f;
                StartAnimation();
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyUp(e);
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

            // ── 1. CALCULATE BACKGROUND COLOR ─────────────────────────
            Color bgColor = GetCurrentBackgroundColor();

            // ── 2. BUTTON RECT (inset for stroke) ─────────────────────
            float strokeHalf = _azeuStroke ? _azeuStrokeThickness / 2f : 0f;
            var buttonRect = new RectangleF(
                strokeHalf,
                strokeHalf,
                w - strokeHalf * 2f - 1f,
                h - strokeHalf * 2f - 1f);

            // ── 3. CALCULATE CORNER RADIUS ────────────────────────────
            int radius = GetCornerRadius(buttonRect);

            // ── 4. DRAW BUTTON BACKGROUND ─────────────────────────────
            DrawButtonBackground(g, buttonRect, bgColor, radius);

            // ── 5. DRAW FOCUS RECTANGLE (if focused) ──────────────────
            if (Focused && ShowFocusCues)
            {
                DrawFocusIndicator(g, buttonRect, radius);
            }

            // ── 6. DRAW CONTENT (Image + Text) ────────────────────────
            DrawContent(g, buttonRect);
        }

        private Color GetCurrentBackgroundColor()
        {
            if (!Enabled)
                return _azeuDisabledColor;

            // Interpolate: Base → Hover (0 to 0.5), Hover → Pressed (0.5 to 1)
            if (_animProgress <= 0.5f)
            {
                float t = _animProgress * 2f;
                return InterpolateColor(_azeuBaseColor, _azeuHoverColor, t);
            }
            else
            {
                float t = (_animProgress - 0.5f) * 2f;
                return InterpolateColor(_azeuHoverColor, _azeuPressedColor, t);
            }
        }

        private int GetCornerRadius(RectangleF rect)
        {
            float maxRadius = Math.Min(rect.Width, rect.Height) / 2f;

            return _azeuShape switch
            {
                AzeuButtonShape.None => 0,
                AzeuButtonShape.Square => (int)Math.Min(_azeuRoundedness, maxRadius),
                AzeuButtonShape.Round => (int)maxRadius,
                _ => 0
            };
        }

        private void DrawButtonBackground(Graphics g, RectangleF rect, Color bgColor, int radius)
        {
            if (_azeuShape == AzeuButtonShape.None)
            {
                // Sharp rectangle
                using var brush = new SolidBrush(bgColor);
                g.FillRectangle(brush, rect);

                if (_azeuStroke)
                {
                    using var pen = new Pen(_azeuStrokeColor, _azeuStrokeThickness);
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                }
            }
            else
            {
                // Rounded rectangle
                using var path = RoundedRect(rect, radius);

                using (var brush = new SolidBrush(bgColor))
                    g.FillPath(brush, path);

                if (_azeuStroke)
                {
                    using var pen = new Pen(_azeuStrokeColor, _azeuStrokeThickness);
                    g.DrawPath(pen, path);
                }
            }
        }

        private void DrawFocusIndicator(Graphics g, RectangleF rect, int radius)
        {
            var focusRect = new RectangleF(
                rect.X + 3,
                rect.Y + 3,
                rect.Width - 6,
                rect.Height - 6);

            using var pen = new Pen(Color.FromArgb(180, _azeuTextColor), 1.5f);
            pen.DashStyle = DashStyle.Dot;

            if (_azeuShape == AzeuButtonShape.None)
            {
                g.DrawRectangle(pen, focusRect.X, focusRect.Y, focusRect.Width, focusRect.Height);
            }
            else
            {
                int focusRadius = Math.Max(0, radius - 3);
                using var path = RoundedRect(focusRect, focusRadius);
                g.DrawPath(pen, path);
            }
        }

        private void DrawContent(Graphics g, RectangleF buttonRect)
        {
            Color textColor = Enabled ? _azeuTextColor : _azeuTextDisabledColor;

            // Determine what to show based on ContentDisplay
            bool showImage = _contentDisplay != AzeuContentDisplay.TextOnly && _imageSelected != null;
            bool showText = _contentDisplay != AzeuContentDisplay.ImageOnly && !string.IsNullOrEmpty(Text);

            // Measure text
            SizeF textSize = showText
                ? g.MeasureString(Text, Font)
                : SizeF.Empty;

            // Calculate total content size
            float totalWidth = 0f;
            float totalHeight = 0f;

            if (showImage)
            {
                totalWidth += _imageSize.Width;
                totalHeight = _imageSize.Height;
            }

            if (showText)
            {
                if (showImage)
                {
                    totalWidth += _imageAndTextDistance;  // Use ImageAndTextDistance instead of ImagePadding
                }
                totalWidth += textSize.Width;
                totalHeight = Math.Max(totalHeight, textSize.Height);
            }

            // Calculate content position based on alignment
            PointF contentPos = CalculateContentPosition(buttonRect, totalWidth, totalHeight);

            // Draw image and text
            float currentX = contentPos.X;
            float centerY = contentPos.Y + totalHeight / 2f;

            if (showImage && _imageLocation == AzeuImageLocation.Left)
            {
                // Draw image on left
                DrawImage(g, currentX, centerY - _imageSize.Height / 2f);
                currentX += _imageSize.Width;
                if (showText)
                {
                    currentX += _imageAndTextDistance;
                }
            }

            // Draw text
            if (showText)
            {
                float textY = centerY - textSize.Height / 2f;
                using var textBrush = new SolidBrush(textColor);

                // Enable high-quality text rendering
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.DrawString(Text, Font, textBrush, currentX, textY);

                currentX += textSize.Width;
            }

            if (showImage && _imageLocation == AzeuImageLocation.Right)
            {
                // Draw image on right
                if (showText)
                {
                    currentX += _imageAndTextDistance;
                }
                DrawImage(g, currentX, centerY - _imageSize.Height / 2f);
            }
        }

        private void DrawImage(Graphics g, float x, float y)
        {
            if (_imageSelected == null) return;

            var destRect = new RectangleF(x, y, _imageSize.Width, _imageSize.Height);

            // Get the appropriate image (tinted or original)
            Image? imageToDraw = _useImageFill ? GetTintedImage() : _imageSelected;

            if (imageToDraw == null) return;

            if (!Enabled)
            {
                // Draw grayed-out image when disabled
                using var attributes = new ImageAttributes();
                var grayMatrix = new ColorMatrix(new float[][]
                {
                    new float[] { 0.3f, 0.3f, 0.3f, 0, 0 },
                    new float[] { 0.59f, 0.59f, 0.59f, 0, 0 },
                    new float[] { 0.11f, 0.11f, 0.11f, 0, 0 },
                    new float[] { 0, 0, 0, 0.5f, 0 },
                    new float[] { 0, 0, 0, 0, 1 }
                });
                attributes.SetColorMatrix(grayMatrix);

                g.DrawImage(imageToDraw,
                    Rectangle.Round(destRect),
                    0, 0, imageToDraw.Width, imageToDraw.Height,
                    GraphicsUnit.Pixel,
                    attributes);
            }
            else
            {
                g.DrawImage(imageToDraw, destRect);
            }
        }

        private PointF CalculateContentPosition(RectangleF rect, float contentWidth, float contentHeight)
        {
            float x, y;

            // Horizontal alignment
            switch (_textAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    x = rect.X + _imagePadding;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    x = rect.Right - contentWidth - _imagePadding;
                    break;
                default:
                    x = rect.X + (rect.Width - contentWidth) / 2f;
                    break;
            }

            // Vertical alignment
            switch (_textAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopCenter:
                case ContentAlignment.TopRight:
                    y = rect.Y + 5f;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    y = rect.Bottom - contentHeight - 5f;
                    break;
                default:
                    y = rect.Y + (rect.Height - contentHeight) / 2f;
                    break;
            }

            return new PointF(x, y);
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
            {
                _animTimer.Dispose();
                _cachedTintedImage?.Dispose();
                _cachedTintedImage = null;
            }
            base.Dispose(disposing);
        }
    }
}