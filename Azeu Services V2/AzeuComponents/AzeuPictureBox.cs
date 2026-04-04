using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AzeuComponents
{
    /// <summary>
    /// AzeuPictureBox — Fully Customizable Image Control
    /// Compatible with .NET 8 | Windows Forms
    /// Features: Color Fill, Rounded Corners, Effects, Animations
    /// </summary>
    [ToolboxItem(true)]
    [DefaultProperty("Image")]
    [DefaultEvent("ImageChanged")]
    [Description("A highly customizable PictureBox control with color fill, rounded corners, and various image effects.")]
    public class AzeuPictureBox : Control
    {
        // ══════════════════════════════════════════════
        //  ENUMS
        // ══════════════════════════════════════════════

        /// <summary>Defines how the image is sized within the control.</summary>
        public enum AzeuSizeMode
        {
            /// <summary>Image is placed in the upper-left corner, clipped if larger.</summary>
            Normal,
            /// <summary>Image is stretched to fill the control.</summary>
            Stretch,
            /// <summary>Control is resized to fit the image.</summary>
            AutoSize,
            /// <summary>Image is centered without resizing.</summary>
            Center,
            /// <summary>Image is scaled proportionally to fit, centered.</summary>
            Zoom
        }

        /// <summary>Defines color blend modes for ImageColorFill.</summary>
        public enum ColorBlendMode
        {
            /// <summary>Replaces image colors while preserving alpha.</summary>
            Replace,
            /// <summary>Multiplies image colors with fill color.</summary>
            Multiply,
            /// <summary>Overlays fill color on the image.</summary>
            Overlay,
            /// <summary>Tints the image with the fill color.</summary>
            Tint,
            /// <summary>Adds fill color to the image colors.</summary>
            Additive
        }

        /// <summary>Defines flip orientation for the image.</summary>
        public enum FlipOrientation
        {
            None,
            Horizontal,
            Vertical,
            Both
        }

        // ══════════════════════════════════════════════
        //  CONSTANTS
        // ══════════════════════════════════════════════
        private const int MIN_SIZE = 16;
        private const int ANIM_INTERVAL = 16;
        private const float ANIM_SPEED = 0.1f;
        private const int DEFAULT_CORNER_RADIUS = 15;
        private const int DEFAULT_STROKE_WIDTH = 2;

        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════

        // Image
        private Image? _image;
        private Image? _processedImage;
        private bool _imageNeedsProcessing = true;
        private AzeuSizeMode _sizeMode = AzeuSizeMode.Zoom;

        // Color Fill
        private bool _enableColorFill = false;
        private Color _imageColorFill = Color.White;
        private ColorBlendMode _colorBlendMode = ColorBlendMode.Replace;
        private float _colorFillIntensity = 1.0f;

        // Rounded Image
        private bool _roundedImage = false;
        private int _roundedCornerAmount = DEFAULT_CORNER_RADIUS;
        private bool _azeuStroke = true;
        private Color _azeuStrokeColor = Color.FromArgb(200, 200, 200);
        private int _azeuStrokeTolerance = DEFAULT_STROKE_WIDTH;
        private DashStyle _strokeDashStyle = DashStyle.Solid;

        // Image Effects
        private float _imageOpacity = 1.0f;
        private float _imageRotation = 0f;
        private FlipOrientation _flipOrientation = FlipOrientation.None;
        private bool _grayscaleMode = false;
        private bool _sepiaMode = false;
        private bool _invertColors = false;
        private float _brightness = 0f;
        private float _contrast = 1f;
        private float _saturation = 1f;
        private float _hueRotation = 0f;

        // Shadow
        private bool _enableShadow = false;
        private Color _shadowColor = Color.FromArgb(80, 0, 0, 0);
        private Point _shadowOffset = new Point(4, 4);
        private int _shadowBlur = 8;
        private float _shadowSpread = 0f;

        // Glow Effect
        private bool _enableGlow = false;
        private Color _glowColor = Color.FromArgb(100, 0, 120, 215);
        private int _glowSize = 10;

        // Background
        private Color _baseColor = Color.Transparent;
        private bool _enableGradientBackground = false;
        private Color _gradientColor1 = Color.White;
        private Color _gradientColor2 = Color.LightGray;
        private LinearGradientMode _gradientMode = LinearGradientMode.Vertical;

        // Hover Effects
        private bool _enableHoverEffect = false;
        private float _hoverScale = 1.05f;
        private float _hoverOpacity = 1.0f;
        private Color _hoverBorderColor = Color.FromArgb(0, 120, 215);
        private int _hoverBorderWidth = 3;
        private bool _hoverColorShift = false;
        private Color _hoverColorShiftTarget = Color.FromArgb(50, 0, 120, 215);

        // Click Effects
        private bool _enableClickEffect = false;
        private float _clickScale = 0.95f;

        // Animation State
        private bool _isHovering = false;
        private bool _isPressed = false;
        private float _currentScale = 1.0f;
        private float _currentHoverOpacity = 1.0f;
        private float _currentBorderOpacity = 0f;
        private readonly System.Windows.Forms.Timer _animTimer;

        // Resizing
        private bool _azeuResizable = true;

        // Cursor
        private bool _useHandCursor = true;

        // ══════════════════════════════════════════════
        //  EVENTS
        // ══════════════════════════════════════════════

        /// <summary>Fired when the Image property changes.</summary>
        [Category("Azeu Attributes")]
        [Description("Occurs when the Image property is changed.")]
        public event EventHandler? ImageChanged;

        /// <summary>Fired when the image is clicked.</summary>
        [Category("Azeu Attributes")]
        [Description("Occurs when the image is clicked.")]
        public event EventHandler? ImageClicked;

        /// <summary>Fired when the image is double-clicked.</summary>
        [Category("Azeu Attributes")]
        [Description("Occurs when the image is double-clicked.")]
        public event EventHandler? ImageDoubleClicked;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════

        public AzeuPictureBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.Selectable,
                true);

            Size = new Size(150, 150);
            MinimumSize = new Size(MIN_SIZE, MIN_SIZE);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;

            _animTimer = new System.Windows.Forms.Timer
            {
                Interval = ANIM_INTERVAL
            };
            _animTimer.Tick += AnimTimer_Tick;
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — IMAGE
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("The image displayed in the control.")]
        [DefaultValue(null)]
        public Image? Image
        {
            get => _image;
            set
            {
                if (_image != value)
                {
                    _image = value;
                    _imageNeedsProcessing = true;
                    InvalidateProcessedImage();

                    if (_sizeMode == AzeuSizeMode.AutoSize && _image != null)
                    {
                        Size = _image.Size;
                    }

                    ImageChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Determines how the image is sized and positioned within the control.")]
        [DefaultValue(AzeuSizeMode.Zoom)]
        public AzeuSizeMode ImageSizeMode
        {
            get => _sizeMode;
            set
            {
                if (_sizeMode != value)
                {
                    _sizeMode = value;
                    if (_sizeMode == AzeuSizeMode.AutoSize && _image != null)
                    {
                        Size = _image.Size;
                    }
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — COLOR FILL
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Enables color fill/tint effect on the image. Works best with PNG images.")]
        [DefaultValue(false)]
        public bool EnableColorFill
        {
            get => _enableColorFill;
            set
            {
                if (_enableColorFill != value)
                {
                    _enableColorFill = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("The color used to fill/tint the PNG image. Preserves alpha transparency.")]
        public Color ImageColorFill
        {
            get => _imageColorFill;
            set
            {
                if (_imageColorFill != value)
                {
                    _imageColorFill = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Determines how the fill color is blended with the image.")]
        [DefaultValue(ColorBlendMode.Replace)]
        public ColorBlendMode ImageColorBlendMode
        {
            get => _colorBlendMode;
            set
            {
                if (_colorBlendMode != value)
                {
                    _colorBlendMode = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Intensity of the color fill effect (0.0 to 1.0).")]
        [DefaultValue(1.0f)]
        public float ColorFillIntensity
        {
            get => _colorFillIntensity;
            set
            {
                float clamped = Math.Clamp(value, 0f, 1f);
                if (Math.Abs(_colorFillIntensity - clamped) > 0.001f)
                {
                    _colorFillIntensity = clamped;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — ROUNDED IMAGE
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Enables rounded corners on the image with optional stroke.")]
        [DefaultValue(false)]
        public bool RoundedImage
        {
            get => _roundedImage;
            set
            {
                if (_roundedImage != value)
                {
                    _roundedImage = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Corner radius when RoundedImage is enabled (1-500).")]
        [DefaultValue(15)]
        public int RoundedCornerAmount
        {
            get => _roundedCornerAmount;
            set
            {
                int clamped = Math.Clamp(value, 1, 500);
                if (_roundedCornerAmount != clamped)
                {
                    _roundedCornerAmount = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Enables a stroke/border around the image.")]
        [DefaultValue(true)]
        public bool AzeuStroke
        {
            get => _azeuStroke;
            set
            {
                if (_azeuStroke != value)
                {
                    _azeuStroke = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Color of the stroke/border around the image.")]
        public Color AzeuStrokeColor
        {
            get => _azeuStrokeColor;
            set
            {
                if (_azeuStrokeColor != value)
                {
                    _azeuStrokeColor = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Thickness of the stroke/border in pixels (1-20).")]
        [DefaultValue(2)]
        public int AzeuStrokeTolerance
        {
            get => _azeuStrokeTolerance;
            set
            {
                int clamped = Math.Clamp(value, 1, 20);
                if (_azeuStrokeTolerance != clamped)
                {
                    _azeuStrokeTolerance = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Dash style of the stroke/border.")]
        [DefaultValue(DashStyle.Solid)]
        public DashStyle StrokeDashStyle
        {
            get => _strokeDashStyle;
            set
            {
                if (_strokeDashStyle != value)
                {
                    _strokeDashStyle = value;
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — IMAGE EFFECTS
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Opacity/transparency of the image (0.0 = invisible, 1.0 = fully visible).")]
        [DefaultValue(1.0f)]
        public float ImageOpacity
        {
            get => _imageOpacity;
            set
            {
                float clamped = Math.Clamp(value, 0f, 1f);
                if (Math.Abs(_imageOpacity - clamped) > 0.001f)
                {
                    _imageOpacity = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Rotation angle of the image in degrees (0-360).")]
        [DefaultValue(0f)]
        public float ImageRotation
        {
            get => _imageRotation;
            set
            {
                float normalized = value % 360f;
                if (normalized < 0) normalized += 360f;
                if (Math.Abs(_imageRotation - normalized) > 0.001f)
                {
                    _imageRotation = normalized;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Flip orientation of the image.")]
        [DefaultValue(FlipOrientation.None)]
        public FlipOrientation ImageFlip
        {
            get => _flipOrientation;
            set
            {
                if (_flipOrientation != value)
                {
                    _flipOrientation = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Converts the image to grayscale.")]
        [DefaultValue(false)]
        public bool GrayscaleMode
        {
            get => _grayscaleMode;
            set
            {
                if (_grayscaleMode != value)
                {
                    _grayscaleMode = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Applies a sepia tone effect to the image.")]
        [DefaultValue(false)]
        public bool SepiaMode
        {
            get => _sepiaMode;
            set
            {
                if (_sepiaMode != value)
                {
                    _sepiaMode = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Inverts all colors in the image.")]
        [DefaultValue(false)]
        public bool InvertColors
        {
            get => _invertColors;
            set
            {
                if (_invertColors != value)
                {
                    _invertColors = value;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Adjusts image brightness (-1.0 = darkest, 0 = normal, 1.0 = brightest).")]
        [DefaultValue(0f)]
        public float Brightness
        {
            get => _brightness;
            set
            {
                float clamped = Math.Clamp(value, -1f, 1f);
                if (Math.Abs(_brightness - clamped) > 0.001f)
                {
                    _brightness = clamped;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Adjusts image contrast (0 = no contrast, 1.0 = normal, 2.0+ = high contrast).")]
        [DefaultValue(1f)]
        public float Contrast
        {
            get => _contrast;
            set
            {
                float clamped = Math.Clamp(value, 0f, 3f);
                if (Math.Abs(_contrast - clamped) > 0.001f)
                {
                    _contrast = clamped;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Adjusts image saturation (0 = desaturated, 1.0 = normal, 2.0+ = oversaturated).")]
        [DefaultValue(1f)]
        public float Saturation
        {
            get => _saturation;
            set
            {
                float clamped = Math.Clamp(value, 0f, 3f);
                if (Math.Abs(_saturation - clamped) > 0.001f)
                {
                    _saturation = clamped;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Rotates the hue of all colors in degrees (0-360).")]
        [DefaultValue(0f)]
        public float HueRotation
        {
            get => _hueRotation;
            set
            {
                float normalized = value % 360f;
                if (normalized < 0) normalized += 360f;
                if (Math.Abs(_hueRotation - normalized) > 0.001f)
                {
                    _hueRotation = normalized;
                    InvalidateProcessedImage();
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — SHADOW
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Enables a drop shadow effect behind the image.")]
        [DefaultValue(false)]
        public bool EnableShadow
        {
            get => _enableShadow;
            set
            {
                if (_enableShadow != value)
                {
                    _enableShadow = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Color of the drop shadow.")]
        public Color ShadowColor
        {
            get => _shadowColor;
            set
            {
                if (_shadowColor != value)
                {
                    _shadowColor = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("X and Y offset of the drop shadow.")]
        public Point ShadowOffset
        {
            get => _shadowOffset;
            set
            {
                if (_shadowOffset != value)
                {
                    _shadowOffset = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Blur radius of the drop shadow (0-50).")]
        [DefaultValue(8)]
        public int ShadowBlur
        {
            get => _shadowBlur;
            set
            {
                int clamped = Math.Clamp(value, 0, 50);
                if (_shadowBlur != clamped)
                {
                    _shadowBlur = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Spread of the shadow beyond the image bounds.")]
        [DefaultValue(0f)]
        public float ShadowSpread
        {
            get => _shadowSpread;
            set
            {
                float clamped = Math.Clamp(value, -20f, 50f);
                if (Math.Abs(_shadowSpread - clamped) > 0.001f)
                {
                    _shadowSpread = clamped;
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — GLOW
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Enables a glow effect around the image.")]
        [DefaultValue(false)]
        public bool EnableGlow
        {
            get => _enableGlow;
            set
            {
                if (_enableGlow != value)
                {
                    _enableGlow = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Color of the glow effect.")]
        public Color GlowColor
        {
            get => _glowColor;
            set
            {
                if (_glowColor != value)
                {
                    _glowColor = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Size/spread of the glow effect (1-30).")]
        [DefaultValue(10)]
        public int GlowSize
        {
            get => _glowSize;
            set
            {
                int clamped = Math.Clamp(value, 1, 30);
                if (_glowSize != clamped)
                {
                    _glowSize = clamped;
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — BACKGROUND
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Background color of the control. Supports transparency.")]
        public Color BaseColor
        {
            get => _baseColor;
            set
            {
                if (_baseColor != value)
                {
                    _baseColor = value;
                    BackColor = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Enables a gradient background.")]
        [DefaultValue(false)]
        public bool EnableGradientBackground
        {
            get => _enableGradientBackground;
            set
            {
                if (_enableGradientBackground != value)
                {
                    _enableGradientBackground = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("First color of the gradient background.")]
        public Color GradientColor1
        {
            get => _gradientColor1;
            set
            {
                if (_gradientColor1 != value)
                {
                    _gradientColor1 = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Second color of the gradient background.")]
        public Color GradientColor2
        {
            get => _gradientColor2;
            set
            {
                if (_gradientColor2 != value)
                {
                    _gradientColor2 = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Direction of the gradient background.")]
        [DefaultValue(LinearGradientMode.Vertical)]
        public LinearGradientMode GradientMode
        {
            get => _gradientMode;
            set
            {
                if (_gradientMode != value)
                {
                    _gradientMode = value;
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — HOVER EFFECTS
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Enables hover effects on the image.")]
        [DefaultValue(false)]
        public bool EnableHoverEffect
        {
            get => _enableHoverEffect;
            set
            {
                if (_enableHoverEffect != value)
                {
                    _enableHoverEffect = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Scale factor when hovering (1.0 = no scale, 1.1 = 10% larger).")]
        [DefaultValue(1.05f)]
        public float HoverScale
        {
            get => _hoverScale;
            set
            {
                float clamped = Math.Clamp(value, 0.5f, 2f);
                if (Math.Abs(_hoverScale - clamped) > 0.001f)
                {
                    _hoverScale = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Opacity when hovering.")]
        [DefaultValue(1.0f)]
        public float HoverOpacity
        {
            get => _hoverOpacity;
            set
            {
                float clamped = Math.Clamp(value, 0f, 1f);
                if (Math.Abs(_hoverOpacity - clamped) > 0.001f)
                {
                    _hoverOpacity = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Border color shown on hover.")]
        public Color HoverBorderColor
        {
            get => _hoverBorderColor;
            set
            {
                if (_hoverBorderColor != value)
                {
                    _hoverBorderColor = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Border width on hover (1-10).")]
        [DefaultValue(3)]
        public int HoverBorderWidth
        {
            get => _hoverBorderWidth;
            set
            {
                int clamped = Math.Clamp(value, 1, 10);
                if (_hoverBorderWidth != clamped)
                {
                    _hoverBorderWidth = clamped;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Enables color shift effect on hover.")]
        [DefaultValue(false)]
        public bool HoverColorShift
        {
            get => _hoverColorShift;
            set
            {
                if (_hoverColorShift != value)
                {
                    _hoverColorShift = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Target overlay color for hover color shift.")]
        public Color HoverColorShiftTarget
        {
            get => _hoverColorShiftTarget;
            set
            {
                if (_hoverColorShiftTarget != value)
                {
                    _hoverColorShiftTarget = value;
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — CLICK EFFECTS
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Enables click/press effects on the image.")]
        [DefaultValue(false)]
        public bool EnableClickEffect
        {
            get => _enableClickEffect;
            set
            {
                if (_enableClickEffect != value)
                {
                    _enableClickEffect = value;
                    Invalidate();
                }
            }
        }

        [Category("Azeu Attributes")]
        [Description("Scale factor when clicked (0.9 = 10% smaller).")]
        [DefaultValue(0.95f)]
        public float ClickScale
        {
            get => _clickScale;
            set
            {
                float clamped = Math.Clamp(value, 0.5f, 1.5f);
                if (Math.Abs(_clickScale - clamped) > 0.001f)
                {
                    _clickScale = clamped;
                    Invalidate();
                }
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — GENERAL
        // ══════════════════════════════════════════════

        [Category("Azeu Attributes")]
        [Description("Allows the control to be freely resized. When false, maintains aspect ratio.")]
        [DefaultValue(true)]
        public bool AzeuResizable
        {
            get => _azeuResizable;
            set
            {
                _azeuResizable = value;
                Invalidate();
            }
        }

        [Category("Azeu Attributes")]
        [Description("Shows a hand cursor when hovering over the image.")]
        [DefaultValue(true)]
        public bool UseHandCursor
        {
            get => _useHandCursor;
            set
            {
                _useHandCursor = value;
                Cursor = value ? Cursors.Hand : Cursors.Default;
            }
        }

        // ══════════════════════════════════════════════
        //  SIZE ENFORCEMENT
        // ══════════════════════════════════════════════

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            width = Math.Max(width, MIN_SIZE);
            height = Math.Max(height, MIN_SIZE);

            if (_sizeMode == AzeuSizeMode.AutoSize && _image != null)
            {
                width = _image.Width;
                height = _image.Height;
            }

            base.SetBoundsCore(x, y, width, height, specified);
        }

        // ══════════════════════════════════════════════
        //  IMAGE PROCESSING
        // ══════════════════════════════════════════════

        private void InvalidateProcessedImage()
        {
            _imageNeedsProcessing = true;
            _processedImage?.Dispose();
            _processedImage = null;
        }

        private Image? GetProcessedImage()
        {
            if (_image == null) return null;

            if (!_imageNeedsProcessing && _processedImage != null)
                return _processedImage;

            try
            {
                // Start with the original image
                Bitmap processed = new Bitmap(_image.Width, _image.Height, PixelFormat.Format32bppArgb);

                using (Graphics g = Graphics.FromImage(processed))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Build the color matrix for all effects
                    ColorMatrix matrix = BuildColorMatrix();

                    using (ImageAttributes attributes = new ImageAttributes())
                    {
                        attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                        // Apply flip if needed
                        Image sourceImg = _image;
                        if (_flipOrientation != FlipOrientation.None)
                        {
                            sourceImg = new Bitmap(_image);
                            ((Bitmap)sourceImg).RotateFlip(GetRotateFlipType(_flipOrientation));
                        }

                        g.DrawImage(
                            sourceImg,
                            new Rectangle(0, 0, processed.Width, processed.Height),
                            0, 0, sourceImg.Width, sourceImg.Height,
                            GraphicsUnit.Pixel,
                            attributes);

                        if (_flipOrientation != FlipOrientation.None && sourceImg != _image)
                        {
                            sourceImg.Dispose();
                        }
                    }
                }

                _processedImage?.Dispose();
                _processedImage = processed;
                _imageNeedsProcessing = false;

                return _processedImage;
            }
            catch
            {
                return _image;
            }
        }

        private ColorMatrix BuildColorMatrix()
        {
            // Start with identity matrix
            float[][] matrixElements = new float[][]
            {
                new float[] {1, 0, 0, 0, 0},
                new float[] {0, 1, 0, 0, 0},
                new float[] {0, 0, 1, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {0, 0, 0, 0, 1}
            };

            ColorMatrix result = new ColorMatrix(matrixElements);

            // Apply grayscale
            if (_grayscaleMode)
            {
                result = MultiplyColorMatrices(result, GetGrayscaleMatrix());
            }

            // Apply sepia
            if (_sepiaMode)
            {
                result = MultiplyColorMatrices(result, GetSepiaMatrix());
            }

            // Apply invert
            if (_invertColors)
            {
                result = MultiplyColorMatrices(result, GetInvertMatrix());
            }

            // Apply saturation
            if (Math.Abs(_saturation - 1f) > 0.001f)
            {
                result = MultiplyColorMatrices(result, GetSaturationMatrix(_saturation));
            }

            // Apply contrast
            if (Math.Abs(_contrast - 1f) > 0.001f)
            {
                result = MultiplyColorMatrices(result, GetContrastMatrix(_contrast));
            }

            // Apply brightness
            if (Math.Abs(_brightness) > 0.001f)
            {
                result = MultiplyColorMatrices(result, GetBrightnessMatrix(_brightness));
            }

            // Apply color fill
            if (_enableColorFill)
            {
                result = MultiplyColorMatrices(result, GetColorFillMatrix());
            }

            return result;
        }

        private ColorMatrix GetGrayscaleMatrix()
        {
            return new ColorMatrix(new float[][]
            {
                new float[] {0.299f, 0.299f, 0.299f, 0, 0},
                new float[] {0.587f, 0.587f, 0.587f, 0, 0},
                new float[] {0.114f, 0.114f, 0.114f, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {0, 0, 0, 0, 1}
            });
        }

        private ColorMatrix GetSepiaMatrix()
        {
            return new ColorMatrix(new float[][]
            {
                new float[] {0.393f, 0.349f, 0.272f, 0, 0},
                new float[] {0.769f, 0.686f, 0.534f, 0, 0},
                new float[] {0.189f, 0.168f, 0.131f, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {0, 0, 0, 0, 1}
            });
        }

        private ColorMatrix GetInvertMatrix()
        {
            return new ColorMatrix(new float[][]
            {
                new float[] {-1, 0, 0, 0, 0},
                new float[] {0, -1, 0, 0, 0},
                new float[] {0, 0, -1, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {1, 1, 1, 0, 1}
            });
        }

        private ColorMatrix GetSaturationMatrix(float saturation)
        {
            float s = saturation;
            float sr = (1 - s) * 0.299f;
            float sg = (1 - s) * 0.587f;
            float sb = (1 - s) * 0.114f;

            return new ColorMatrix(new float[][]
            {
                new float[] {sr + s, sr, sr, 0, 0},
                new float[] {sg, sg + s, sg, 0, 0},
                new float[] {sb, sb, sb + s, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {0, 0, 0, 0, 1}
            });
        }

        private ColorMatrix GetContrastMatrix(float contrast)
        {
            float t = (1f - contrast) / 2f;
            return new ColorMatrix(new float[][]
            {
                new float[] {contrast, 0, 0, 0, 0},
                new float[] {0, contrast, 0, 0, 0},
                new float[] {0, 0, contrast, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {t, t, t, 0, 1}
            });
        }

        private ColorMatrix GetBrightnessMatrix(float brightness)
        {
            return new ColorMatrix(new float[][]
            {
                new float[] {1, 0, 0, 0, 0},
                new float[] {0, 1, 0, 0, 0},
                new float[] {0, 0, 1, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {brightness, brightness, brightness, 0, 1}
            });
        }

        private ColorMatrix GetColorFillMatrix()
        {
            float r = _imageColorFill.R / 255f;
            float g = _imageColorFill.G / 255f;
            float b = _imageColorFill.B / 255f;
            float intensity = _colorFillIntensity;

            switch (_colorBlendMode)
            {
                case ColorBlendMode.Replace:
                    // Replace colors completely while keeping alpha
                    return new ColorMatrix(new float[][]
                    {
                        new float[] {0, 0, 0, 0, 0},
                        new float[] {0, 0, 0, 0, 0},
                        new float[] {0, 0, 0, 0, 0},
                        new float[] {0, 0, 0, 1, 0},
                        new float[] {r * intensity, g * intensity, b * intensity, 0, 1}
                    });

                case ColorBlendMode.Multiply:
                    float mr = 1f - (1f - r) * intensity;
                    float mg = 1f - (1f - g) * intensity;
                    float mb = 1f - (1f - b) * intensity;
                    return new ColorMatrix(new float[][]
                    {
                        new float[] {mr, 0, 0, 0, 0},
                        new float[] {0, mg, 0, 0, 0},
                        new float[] {0, 0, mb, 0, 0},
                        new float[] {0, 0, 0, 1, 0},
                        new float[] {0, 0, 0, 0, 1}
                    });

                case ColorBlendMode.Tint:
                    float ti = intensity * 0.5f;
                    return new ColorMatrix(new float[][]
                    {
                        new float[] {1 - ti, 0, 0, 0, 0},
                        new float[] {0, 1 - ti, 0, 0, 0},
                        new float[] {0, 0, 1 - ti, 0, 0},
                        new float[] {0, 0, 0, 1, 0},
                        new float[] {r * ti, g * ti, b * ti, 0, 1}
                    });

                case ColorBlendMode.Overlay:
                    return new ColorMatrix(new float[][]
                    {
                        new float[] {1, 0, 0, 0, 0},
                        new float[] {0, 1, 0, 0, 0},
                        new float[] {0, 0, 1, 0, 0},
                        new float[] {0, 0, 0, 1, 0},
                        new float[] {r * intensity * 0.3f, g * intensity * 0.3f, b * intensity * 0.3f, 0, 1}
                    });

                case ColorBlendMode.Additive:
                    return new ColorMatrix(new float[][]
                    {
                        new float[] {1, 0, 0, 0, 0},
                        new float[] {0, 1, 0, 0, 0},
                        new float[] {0, 0, 1, 0, 0},
                        new float[] {0, 0, 0, 1, 0},
                        new float[] {r * intensity, g * intensity, b * intensity, 0, 1}
                    });

                default:
                    return new ColorMatrix();
            }
        }

        private ColorMatrix MultiplyColorMatrices(ColorMatrix a, ColorMatrix b)
        {
            float[][] result = new float[5][];
            for (int i = 0; i < 5; i++)
            {
                result[i] = new float[5];
                for (int j = 0; j < 5; j++)
                {
                    result[i][j] = 0;
                    for (int k = 0; k < 5; k++)
                    {
                        result[i][j] += GetMatrixElement(a, i, k) * GetMatrixElement(b, k, j);
                    }
                }
            }
            return new ColorMatrix(result);
        }

        private float GetMatrixElement(ColorMatrix m, int row, int col)
        {
            return row switch
            {
                0 => col switch { 0 => m.Matrix00, 1 => m.Matrix01, 2 => m.Matrix02, 3 => m.Matrix03, 4 => m.Matrix04, _ => 0 },
                1 => col switch { 0 => m.Matrix10, 1 => m.Matrix11, 2 => m.Matrix12, 3 => m.Matrix13, 4 => m.Matrix14, _ => 0 },
                2 => col switch { 0 => m.Matrix20, 1 => m.Matrix21, 2 => m.Matrix22, 3 => m.Matrix23, 4 => m.Matrix24, _ => 0 },
                3 => col switch { 0 => m.Matrix30, 1 => m.Matrix31, 2 => m.Matrix32, 3 => m.Matrix33, 4 => m.Matrix34, _ => 0 },
                4 => col switch { 0 => m.Matrix40, 1 => m.Matrix41, 2 => m.Matrix42, 3 => m.Matrix43, 4 => m.Matrix44, _ => 0 },
                _ => 0
            };
        }

        private static RotateFlipType GetRotateFlipType(FlipOrientation flip)
        {
            return flip switch
            {
                FlipOrientation.Horizontal => RotateFlipType.RotateNoneFlipX,
                FlipOrientation.Vertical => RotateFlipType.RotateNoneFlipY,
                FlipOrientation.Both => RotateFlipType.RotateNoneFlipXY,
                _ => RotateFlipType.RotateNoneFlipNone
            };
        }

        // ══════════════════════════════════════════════
        //  ANIMATION
        // ══════════════════════════════════════════════

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            bool needsRedraw = false;

            // Calculate target scale
            float targetScale = 1.0f;
            if (_enableClickEffect && _isPressed)
            {
                targetScale = _clickScale;
            }
            else if (_enableHoverEffect && _isHovering)
            {
                targetScale = _hoverScale;
            }

            // Animate scale
            if (Math.Abs(_currentScale - targetScale) > 0.001f)
            {
                _currentScale += (targetScale - _currentScale) * ANIM_SPEED;
                needsRedraw = true;
            }
            else
            {
                _currentScale = targetScale;
            }

            // Animate hover opacity
            float targetOpacity = (_isHovering && _enableHoverEffect) ? _hoverOpacity : _imageOpacity;
            if (Math.Abs(_currentHoverOpacity - targetOpacity) > 0.001f)
            {
                _currentHoverOpacity += (targetOpacity - _currentHoverOpacity) * ANIM_SPEED;
                needsRedraw = true;
            }

            // Animate border opacity
            float targetBorderOpacity = (_isHovering && _enableHoverEffect) ? 1f : 0f;
            if (Math.Abs(_currentBorderOpacity - targetBorderOpacity) > 0.01f)
            {
                _currentBorderOpacity += (targetBorderOpacity - _currentBorderOpacity) * ANIM_SPEED;
                needsRedraw = true;
            }
            else
            {
                _currentBorderOpacity = targetBorderOpacity;
            }

            if (needsRedraw)
            {
                Invalidate();
            }
            else
            {
                _animTimer.Stop();
            }
        }

        private void StartAnimation()
        {
            if (!_animTimer.Enabled)
            {
                _animTimer.Start();
            }
        }

        // ══════════════════════════════════════════════
        //  MOUSE EVENTS
        // ══════════════════════════════════════════════

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovering = true;
            if (_enableHoverEffect || _enableClickEffect)
            {
                StartAnimation();
            }
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovering = false;
            _isPressed = false;
            if (_enableHoverEffect || _enableClickEffect)
            {
                StartAnimation();
            }
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                if (_enableClickEffect)
                {
                    StartAnimation();
                }
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = false;
                if (_enableClickEffect)
                {
                    StartAnimation();
                }
                Invalidate();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            ImageClicked?.Invoke(this, e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            ImageDoubleClicked?.Invoke(this, e);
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

            // ── 1. DRAW BACKGROUND ─────────────────────────────────────
            DrawBackground(g);

            // ── 2. GET IMAGE RECT ──────────────────────────────────────
            RectangleF imageRect = CalculateImageRect();

            // Apply scale animation
            if (Math.Abs(_currentScale - 1.0f) > 0.001f)
            {
                float scaleDiffX = imageRect.Width * (_currentScale - 1f);
                float scaleDiffY = imageRect.Height * (_currentScale - 1f);
                imageRect = new RectangleF(
                    imageRect.X - scaleDiffX / 2f,
                    imageRect.Y - scaleDiffY / 2f,
                    imageRect.Width + scaleDiffX,
                    imageRect.Height + scaleDiffY);
            }

            // ── 3. DRAW GLOW ───────────────────────────────────────────
            if (_enableGlow)
            {
                DrawGlow(g, imageRect);
            }

            // ── 4. DRAW SHADOW ─────────────────────────────────────────
            if (_enableShadow)
            {
                DrawShadow(g, imageRect);
            }

            // ── 5. DRAW IMAGE ──────────────────────────────────────────
            DrawImage(g, imageRect);

            // ── 6. DRAW HOVER BORDER ───────────────────────────────────
            if (_enableHoverEffect && _currentBorderOpacity > 0.01f)
            {
                DrawHoverBorder(g, imageRect);
            }

            // ── 7. DRAW HOVER COLOR SHIFT ──────────────────────────────
            if (_enableHoverEffect && _hoverColorShift && _isHovering)
            {
                DrawColorShiftOverlay(g, imageRect);
            }
        }

        private void DrawBackground(Graphics g)
        {
            if (_enableGradientBackground && Width > 0 && Height > 0)
            {
                using var brush = new LinearGradientBrush(
                    ClientRectangle,
                    _gradientColor1,
                    _gradientColor2,
                    _gradientMode);

                if (_roundedImage)
                {
                    using var path = CreateRoundedPath(new RectangleF(0, 0, Width, Height));
                    g.FillPath(brush, path);
                }
                else
                {
                    g.FillRectangle(brush, ClientRectangle);
                }
            }
            else if (_baseColor != Color.Transparent)
            {
                using var brush = new SolidBrush(_baseColor);
                if (_roundedImage)
                {
                    using var path = CreateRoundedPath(new RectangleF(0, 0, Width, Height));
                    g.FillPath(brush, path);
                }
                else
                {
                    g.FillRectangle(brush, ClientRectangle);
                }
            }
        }

        private RectangleF CalculateImageRect()
        {
            if (_image == null)
            {
                return new RectangleF(0, 0, Width, Height);
            }

            float strokeOffset = (_azeuStroke && _roundedImage) ? _azeuStrokeTolerance / 2f : 0f;
            RectangleF availableRect = new RectangleF(
                strokeOffset,
                strokeOffset,
                Width - strokeOffset * 2,
                Height - strokeOffset * 2);

            switch (_sizeMode)
            {
                case AzeuSizeMode.Normal:
                    return new RectangleF(
                        availableRect.X,
                        availableRect.Y,
                        Math.Min(_image.Width, availableRect.Width),
                        Math.Min(_image.Height, availableRect.Height));

                case AzeuSizeMode.Stretch:
                    return availableRect;

                case AzeuSizeMode.Center:
                    return new RectangleF(
                        availableRect.X + (availableRect.Width - _image.Width) / 2f,
                        availableRect.Y + (availableRect.Height - _image.Height) / 2f,
                        _image.Width,
                        _image.Height);

                case AzeuSizeMode.Zoom:
                    float ratioX = availableRect.Width / _image.Width;
                    float ratioY = availableRect.Height / _image.Height;
                    float ratio = Math.Min(ratioX, ratioY);
                    float newWidth = _image.Width * ratio;
                    float newHeight = _image.Height * ratio;
                    return new RectangleF(
                        availableRect.X + (availableRect.Width - newWidth) / 2f,
                        availableRect.Y + (availableRect.Height - newHeight) / 2f,
                        newWidth,
                        newHeight);

                case AzeuSizeMode.AutoSize:
                    return new RectangleF(0, 0, _image.Width, _image.Height);

                default:
                    return availableRect;
            }
        }

        private void DrawGlow(Graphics g, RectangleF imageRect)
        {
            int glowLayers = _glowSize;
            for (int i = glowLayers; i > 0; i--)
            {
                float alpha = (float)_glowColor.A * (1f - (float)i / glowLayers) * 0.3f;
                using var pen = new Pen(Color.FromArgb((int)alpha, _glowColor), i * 2);

                RectangleF glowRect = new RectangleF(
                    imageRect.X - i,
                    imageRect.Y - i,
                    imageRect.Width + i * 2,
                    imageRect.Height + i * 2);

                if (_roundedImage)
                {
                    using var path = CreateRoundedPath(glowRect);
                    g.DrawPath(pen, path);
                }
                else
                {
                    g.DrawRectangle(pen, glowRect.X, glowRect.Y, glowRect.Width, glowRect.Height);
                }
            }
        }

        private void DrawShadow(Graphics g, RectangleF imageRect)
        {
            RectangleF shadowRect = new RectangleF(
                imageRect.X + _shadowOffset.X + _shadowSpread / 2,
                imageRect.Y + _shadowOffset.Y + _shadowSpread / 2,
                imageRect.Width + _shadowSpread,
                imageRect.Height + _shadowSpread);

            // Draw multiple layers for blur effect
            int layers = Math.Max(1, _shadowBlur / 2);
            for (int i = layers; i > 0; i--)
            {
                float alpha = (float)_shadowColor.A / layers * 0.7f;
                using var brush = new SolidBrush(Color.FromArgb((int)alpha, _shadowColor));

                RectangleF layerRect = new RectangleF(
                    shadowRect.X - i,
                    shadowRect.Y - i,
                    shadowRect.Width + i * 2,
                    shadowRect.Height + i * 2);

                if (_roundedImage)
                {
                    using var path = CreateRoundedPath(layerRect);
                    g.FillPath(brush, path);
                }
                else
                {
                    g.FillRectangle(brush, layerRect);
                }
            }
        }

        private void DrawImage(Graphics g, RectangleF imageRect)
        {
            Image? imageToDraw = GetProcessedImage();
            if (imageToDraw == null)
            {
                // Draw placeholder
                DrawPlaceholder(g, imageRect);
                return;
            }

            // Save graphics state for rotation
            GraphicsState state = g.Save();

            try
            {
                // Apply rotation if needed
                if (Math.Abs(_imageRotation) > 0.01f)
                {
                    float centerX = imageRect.X + imageRect.Width / 2f;
                    float centerY = imageRect.Y + imageRect.Height / 2f;
                    g.TranslateTransform(centerX, centerY);
                    g.RotateTransform(_imageRotation);
                    g.TranslateTransform(-centerX, -centerY);
                }

                // Set up clipping for rounded corners
                if (_roundedImage)
                {
                    using var clipPath = CreateRoundedPath(imageRect);
                    g.SetClip(clipPath);
                }

                // Apply opacity
                float opacity = _enableHoverEffect ? _currentHoverOpacity : _imageOpacity;

                if (Math.Abs(opacity - 1f) < 0.001f)
                {
                    // Full opacity - draw directly
                    g.DrawImage(imageToDraw, imageRect);
                }
                else
                {
                    // Partial opacity - use color matrix
                    using var attributes = new ImageAttributes();
                    ColorMatrix opacityMatrix = new ColorMatrix
                    {
                        Matrix33 = opacity
                    };
                    attributes.SetColorMatrix(opacityMatrix);

                    g.DrawImage(
                        imageToDraw,
                        Rectangle.Round(imageRect),
                        0, 0, imageToDraw.Width, imageToDraw.Height,
                        GraphicsUnit.Pixel,
                        attributes);
                }

                g.ResetClip();

                // Draw stroke/border
                if (_azeuStroke && _roundedImage)
                {
                    using var pen = new Pen(_azeuStrokeColor, _azeuStrokeTolerance)
                    {
                        DashStyle = _strokeDashStyle
                    };
                    using var borderPath = CreateRoundedPath(imageRect);
                    g.DrawPath(pen, borderPath);
                }
                else if (_azeuStroke)
                {
                    using var pen = new Pen(_azeuStrokeColor, _azeuStrokeTolerance)
                    {
                        DashStyle = _strokeDashStyle
                    };
                    g.DrawRectangle(pen, imageRect.X, imageRect.Y, imageRect.Width, imageRect.Height);
                }
            }
            finally
            {
                g.Restore(state);
            }
        }

        private void DrawPlaceholder(Graphics g, RectangleF rect)
        {
            using var brush = new SolidBrush(Color.FromArgb(40, 128, 128, 128));
            using var pen = new Pen(Color.FromArgb(100, 128, 128, 128), 2) { DashStyle = DashStyle.Dash };

            if (_roundedImage)
            {
                using var path = CreateRoundedPath(rect);
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            else
            {
                g.FillRectangle(brush, rect);
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
            }

            // Draw image icon placeholder
            string text = "🖼";
            using var font = new Font("Segoe UI Emoji", Math.Min(rect.Width, rect.Height) / 4f);
            SizeF textSize = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Gray,
                rect.X + (rect.Width - textSize.Width) / 2,
                rect.Y + (rect.Height - textSize.Height) / 2);
        }

        private void DrawHoverBorder(Graphics g, RectangleF imageRect)
        {
            Color borderColor = Color.FromArgb(
                (int)(_hoverBorderColor.A * _currentBorderOpacity),
                _hoverBorderColor);

            using var pen = new Pen(borderColor, _hoverBorderWidth);

            if (_roundedImage)
            {
                using var path = CreateRoundedPath(imageRect);
                g.DrawPath(pen, path);
            }
            else
            {
                g.DrawRectangle(pen, imageRect.X, imageRect.Y, imageRect.Width, imageRect.Height);
            }
        }

        private void DrawColorShiftOverlay(Graphics g, RectangleF imageRect)
        {
            using var brush = new SolidBrush(_hoverColorShiftTarget);

            if (_roundedImage)
            {
                using var path = CreateRoundedPath(imageRect);
                g.FillPath(brush, path);
            }
            else
            {
                g.FillRectangle(brush, imageRect);
            }
        }

        private GraphicsPath CreateRoundedPath(RectangleF rect)
        {
            int diameter = Math.Min(
                _roundedCornerAmount * 2,
                (int)Math.Min(rect.Width, rect.Height));
            diameter = Math.Max(1, diameter);

            GraphicsPath path = new GraphicsPath();

            if (diameter >= rect.Width || diameter >= rect.Height)
            {
                // Full circle/ellipse
                path.AddEllipse(rect);
            }
            else
            {
                path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
                path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
                path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
            }

            return path;
        }

        // ══════════════════════════════════════════════
        //  PUBLIC METHODS
        // ══════════════════════════════════════════════

        /// <summary>
        /// Loads an image from a file path.
        /// </summary>
        public void LoadImage(string filePath)
        {
            try
            {
                using var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                Image = Image.FromStream(stream);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load image: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Loads an image from a byte array.
        /// </summary>
        public void LoadImageFromBytes(byte[] imageData)
        {
            try
            {
                using var ms = new System.IO.MemoryStream(imageData);
                Image = Image.FromStream(ms);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load image from bytes: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Clears the current image.
        /// </summary>
        public void ClearImage()
        {
            Image = null;
        }

        /// <summary>
        /// Resets all effects to their default values.
        /// </summary>
        public void ResetEffects()
        {
            _enableColorFill = false;
            _grayscaleMode = false;
            _sepiaMode = false;
            _invertColors = false;
            _brightness = 0f;
            _contrast = 1f;
            _saturation = 1f;
            _hueRotation = 0f;
            _imageOpacity = 1f;
            _imageRotation = 0f;
            _flipOrientation = FlipOrientation.None;
            InvalidateProcessedImage();
            Invalidate();
        }

        /// <summary>
        /// Gets a copy of the processed image with all effects applied.
        /// </summary>
        public Image? GetRenderedImage()
        {
            return (Image?)GetProcessedImage()?.Clone();
        }

        /// <summary>
        /// Saves the processed image to a file.
        /// </summary>
        public void SaveProcessedImage(string filePath, ImageFormat format)
        {
            var processed = GetProcessedImage();
            if (processed != null)
            {
                processed.Save(filePath, format);
            }
        }

        // ══════════════════════════════════════════════
        //  DISPOSE
        // ══════════════════════════════════════════════

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Dispose();
                _processedImage?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}