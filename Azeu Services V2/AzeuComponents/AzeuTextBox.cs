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

    /// <summary>Defines the shape style of the AzeuTextBox.</summary>
    public enum AzeuTextBoxStyle
    {
        /// <summary>No rounded corners (sharp rectangle).</summary>
        None,
        /// <summary>Square with rounded corners (controlled by Roundedness).</summary>
        SquareRounded,
        /// <summary>Fully rounded ends (pill shape).</summary>
        Rounded
    }

    /// <summary>Defines the position of the icon relative to the text.</summary>
    public enum AzeuIconPosition
    {
        /// <summary>Icon appears on the left side.</summary>
        Left,
        /// <summary>Icon appears on the right side.</summary>
        Right,
        /// <summary>No icon displayed.</summary>
        None
    }

    /// <summary>Defines the underline style for the textbox.</summary>
    public enum AzeuUnderlineStyle
    {
        /// <summary>No underline.</summary>
        None,
        /// <summary>Underline only at the bottom.</summary>
        Bottom,
        /// <summary>Full border (default box style).</summary>
        Full
    }

    /// <summary>
    /// AzeuTextBox — Fully Customizable TextBox Control
    /// Compatible with .NET 8 | Windows Forms
    /// Designed to work alongside RealTaiizorUI Library
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("TextChanged")]
    [DefaultProperty("Text")]
    public class AzeuTextBox : UserControl
    {
        // ══════════════════════════════════════════════
        //  CONSTANTS
        // ══════════════════════════════════════════════
        private const int MIN_WIDTH = 100;
        private const int MIN_HEIGHT = 30;
        private const int ANIM_STEPS = 10;
        private const int ANIM_INTERVAL = 15;

        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════

        // Internal TextBox
        private readonly TextBox _innerTextBox;

        // Style
        private AzeuTextBoxStyle _textBoxStyle = AzeuTextBoxStyle.SquareRounded;
        private AzeuUnderlineStyle _underlineStyle = AzeuUnderlineStyle.Full;
        private int _roundedness = 8;

        // Stroke/Border
        private bool _textBoxStroke = true;
        private int _strokeAmount = 2;
        private Color _strokeColor = Color.FromArgb(180, 180, 180);
        private Color _strokeFocusColor = Color.FromArgb(220, 53, 69);
        private Color _strokeHoverColor = Color.FromArgb(200, 35, 51);
        private Color _strokeErrorColor = Color.FromArgb(220, 53, 69);

        // Background
        private Color _backgroundColor = Color.White;
        private Color _backgroundFocusColor = Color.White;
        private Color _backgroundDisabledColor = Color.FromArgb(245, 245, 245);

        // Text
        private Color _textColor = Color.FromArgb(33, 33, 33);
        private Color _textDisabledColor = Color.FromArgb(160, 160, 160);
        private Color _placeholderColor = Color.FromArgb(160, 160, 160);
        private string _placeholderText = "";
        private HorizontalAlignment _textAlign = HorizontalAlignment.Left;
        private bool _isPassword = false;
        private char _passwordChar = '●';
        private int _maxLength = 32767;
        private bool _multiline = false;
        private bool _wordWrap = true;
        private ScrollBars _scrollBars = ScrollBars.None;
        private bool _readOnly = false;

        // Icon
        private AzeuIconPosition _iconPosition = AzeuIconPosition.None;
        private Image? _icon = null;
        private Size _iconSize = new Size(18, 18);
        private int _iconPadding = 10;
        private Color _iconTintColor = Color.FromArgb(120, 120, 120);
        private bool _iconTintEnabled = false;

        // Clear Button
        private bool _showClearButton = false;
        private Color _clearButtonColor = Color.FromArgb(160, 160, 160);
        private Color _clearButtonHoverColor = Color.FromArgb(220, 53, 69);
        private int _clearButtonSize = 16;

        // Password Eye Button
        private bool _showPasswordToggle = true;
        private Color _passwordToggleColor = Color.FromArgb(120, 120, 120);
        private Color _passwordToggleHoverColor = Color.FromArgb(74, 144, 226);
        private int _passwordToggleSize = 20;
        private bool _passwordVisible = false;

        // Character Counter
        private bool _showCharacterCount = false;
        private Color _characterCountColor = Color.FromArgb(120, 120, 120);

        // Validation
        private bool _hasError = false;
        private string _errorMessage = "";

        // Focus Indicator
        private bool _showFocusIndicator = true;
        private int _focusIndicatorThickness = 2;

        // Padding
        private int _innerPaddingLeft = 12;
        private int _innerPaddingRight = 12;
        private int _innerPaddingTop = 8;
        private int _innerPaddingBottom = 8;

        // State
        private bool _isFocused = false;
        private bool _isHovering = false;
        private bool _isHoveringClearButton = false;
        private bool _isHoveringPasswordToggle = false;

        // Animation
        private float _animProgress = 0f;
        private float _animTarget = 0f;
        private readonly System.Windows.Forms.Timer _animTimer;

        // ══════════════════════════════════════════════
        //  EVENTS
        // ══════════════════════════════════════════════

        /// <summary>Fired when the text changes.</summary>
        [Category("Azeu Events")]
        [Description("Fired when the text changes.")]
        public new event EventHandler? TextChanged;

        /// <summary>Fired when Enter key is pressed.</summary>
        [Category("Azeu Events")]
        [Description("Fired when Enter key is pressed.")]
        public event EventHandler? EnterPressed;

        /// <summary>Fired when the clear button is clicked.</summary>
        [Category("Azeu Events")]
        [Description("Fired when the clear button is clicked.")]
        public event EventHandler? ClearClicked;

        /// <summary>Fired when the icon is clicked.</summary>
        [Category("Azeu Events")]
        [Description("Fired when the icon is clicked.")]
        public event EventHandler? IconClicked;

        /// <summary>Fired when the password visibility is toggled.</summary>
        [Category("Azeu Events")]
        [Description("Fired when the password visibility is toggled.")]
        public event EventHandler? PasswordToggled;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════

        public AzeuTextBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Size = new Size(250, 42);
            MinimumSize = new Size(MIN_WIDTH, MIN_HEIGHT);
            BackColor = Color.Transparent;
            Cursor = Cursors.IBeam;

            // Initialize inner TextBox
            _innerTextBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = _backgroundColor,
                ForeColor = _textColor,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom
            };

            _innerTextBox.TextChanged += InnerTextBox_TextChanged;
            _innerTextBox.GotFocus += InnerTextBox_GotFocus;
            _innerTextBox.LostFocus += InnerTextBox_LostFocus;
            _innerTextBox.KeyDown += InnerTextBox_KeyDown;
            _innerTextBox.MouseEnter += InnerTextBox_MouseEnter;
            _innerTextBox.MouseLeave += InnerTextBox_MouseLeave;

            Controls.Add(_innerTextBox);

            // Animation timer
            _animProgress = 0f;
            _animTarget = 0f;
            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = ANIM_INTERVAL;
            _animTimer.Tick += AnimTimer_Tick;

            UpdateTextBoxPosition();
            UpdateTextBoxAppearance();
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Style
        // ══════════════════════════════════════════════

        [Category("Azeu Style")]
        [Description("Shape style of the textbox: None (sharp), SquareRounded (rounded corners), Rounded (pill shape).")]
        [DefaultValue(AzeuTextBoxStyle.SquareRounded)]
        public AzeuTextBoxStyle TextBoxStyle
        {
            get => _textBoxStyle;
            set { _textBoxStyle = value; Invalidate(); }
        }

        [Category("Azeu Style")]
        [Description("Underline style: None, Bottom (underline only), Full (complete border).")]
        [DefaultValue(AzeuUnderlineStyle.Full)]
        public AzeuUnderlineStyle UnderlineStyle
        {
            get => _underlineStyle;
            set { _underlineStyle = value; Invalidate(); }
        }

        [Category("Azeu Style")]
        [Description("Corner roundedness when TextBoxStyle is SquareRounded (1–50).")]
        [DefaultValue(8)]
        public int Roundedness
        {
            get => _roundedness;
            set
            {
                _roundedness = Math.Clamp(value, 1, 50);
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Stroke/Border
        // ══════════════════════════════════════════════

        [Category("Azeu Stroke")]
        [Description("Enable or disable the stroke/border around the textbox.")]
        [DefaultValue(true)]
        public bool TextBoxStroke
        {
            get => _textBoxStroke;
            set { _textBoxStroke = value; Invalidate(); }
        }

        [Category("Azeu Stroke")]
        [Description("Thickness of the stroke/border in pixels (1–6).")]
        [DefaultValue(2)]
        public int StrokeAmount
        {
            get => _strokeAmount;
            set
            {
                _strokeAmount = Math.Clamp(value, 1, 6);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Stroke")]
        [Description("Color of the stroke/border in normal state.")]
        public Color StrokeColor
        {
            get => _strokeColor;
            set { _strokeColor = value; Invalidate(); }
        }

        [Category("Azeu Stroke")]
        [Description("Color of the stroke/border when focused.")]
        public Color StrokeFocusColor
        {
            get => _strokeFocusColor;
            set { _strokeFocusColor = value; Invalidate(); }
        }

        [Category("Azeu Stroke")]
        [Description("Color of the stroke/border when hovering.")]
        public Color StrokeHoverColor
        {
            get => _strokeHoverColor;
            set { _strokeHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Stroke")]
        [Description("Color of the stroke/border when there's an error.")]
        public Color StrokeErrorColor
        {
            get => _strokeErrorColor;
            set { _strokeErrorColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Background
        // ══════════════════════════════════════════════

        [Category("Azeu Background")]
        [Description("Background color of the textbox.")]
        public Color BackgroundColor
        {
            get => _backgroundColor;
            set
            {
                _backgroundColor = value;
                UpdateTextBoxAppearance();
                Invalidate();
            }
        }

        [Category("Azeu Background")]
        [Description("Background color when focused.")]
        public Color BackgroundFocusColor
        {
            get => _backgroundFocusColor;
            set { _backgroundFocusColor = value; Invalidate(); }
        }

        [Category("Azeu Background")]
        [Description("Background color when disabled.")]
        public Color BackgroundDisabledColor
        {
            get => _backgroundDisabledColor;
            set { _backgroundDisabledColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Text
        // ══════════════════════════════════════════════

        [Category("Azeu Text")]
        [Description("The text content of the textbox.")]
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        public override string Text
        {
            get => _innerTextBox.Text;
            set
            {
                _innerTextBox.Text = value;
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Color of the text.")]
        public Color TextColor
        {
            get => _textColor;
            set
            {
                _textColor = value;
                UpdateTextBoxAppearance();
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Color of the text when disabled.")]
        public Color TextDisabledColor
        {
            get => _textDisabledColor;
            set { _textDisabledColor = value; Invalidate(); }
        }

        [Category("Azeu Text")]
        [Description("Placeholder text displayed when the textbox is empty.")]
        [DefaultValue("")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set { _placeholderText = value ?? ""; Invalidate(); }
        }

        [Category("Azeu Text")]
        [Description("Color of the placeholder text.")]
        public Color PlaceholderColor
        {
            get => _placeholderColor;
            set { _placeholderColor = value; Invalidate(); }
        }

        [Category("Azeu Text")]
        [Description("Text alignment within the textbox.")]
        [DefaultValue(HorizontalAlignment.Left)]
        public HorizontalAlignment TextAlign
        {
            get => _textAlign;
            set
            {
                _textAlign = value;
                _innerTextBox.TextAlign = value;
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("The font used for the text.")]
        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                _innerTextBox.Font = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Enable password mode (masks input).")]
        [DefaultValue(false)]
        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;
                UpdatePasswordMode();
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Character used to mask password input.")]
        [DefaultValue('●')]
        public char PasswordChar
        {
            get => _passwordChar;
            set
            {
                _passwordChar = value;
                if (_isPassword && !_passwordVisible)
                    _innerTextBox.PasswordChar = value;
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Maximum number of characters allowed.")]
        [DefaultValue(32767)]
        public int MaxLength
        {
            get => _maxLength;
            set
            {
                _maxLength = Math.Max(1, value);
                _innerTextBox.MaxLength = _maxLength;
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Enable multiline text input.")]
        [DefaultValue(false)]
        public bool Multiline
        {
            get => _multiline;
            set
            {
                _multiline = value;
                _innerTextBox.Multiline = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Enable word wrapping in multiline mode.")]
        [DefaultValue(true)]
        public bool WordWrap
        {
            get => _wordWrap;
            set
            {
                _wordWrap = value;
                _innerTextBox.WordWrap = value;
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Scrollbars to display in multiline mode.")]
        [DefaultValue(ScrollBars.None)]
        public ScrollBars ScrollBars
        {
            get => _scrollBars;
            set
            {
                _scrollBars = value;
                _innerTextBox.ScrollBars = value;
                Invalidate();
            }
        }

        [Category("Azeu Text")]
        [Description("Make the textbox read-only.")]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get => _readOnly;
            set
            {
                _readOnly = value;
                _innerTextBox.ReadOnly = value;
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Icon
        // ══════════════════════════════════════════════

        [Category("Azeu Icon")]
        [Description("Position of the icon: Left, Right, or None.")]
        [DefaultValue(AzeuIconPosition.None)]
        public AzeuIconPosition IconPosition
        {
            get => _iconPosition;
            set
            {
                _iconPosition = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Icon")]
        [Description("Icon image to display.")]
        [DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                _icon = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Icon")]
        [Description("Size of the icon.")]
        public Size IconSize
        {
            get => _iconSize;
            set
            {
                _iconSize = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Icon")]
        [Description("Padding around the icon.")]
        [DefaultValue(10)]
        public int IconPadding
        {
            get => _iconPadding;
            set
            {
                _iconPadding = Math.Max(0, value);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Icon")]
        [Description("Tint color applied to the icon.")]
        public Color IconTintColor
        {
            get => _iconTintColor;
            set { _iconTintColor = value; Invalidate(); }
        }

        [Category("Azeu Icon")]
        [Description("Enable tinting of the icon.")]
        [DefaultValue(false)]
        public bool IconTintEnabled
        {
            get => _iconTintEnabled;
            set { _iconTintEnabled = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Clear Button
        // ══════════════════════════════════════════════

        [Category("Azeu Clear Button")]
        [Description("Show a clear button when text is present.")]
        [DefaultValue(false)]
        public bool ShowClearButton
        {
            get => _showClearButton;
            set
            {
                _showClearButton = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Clear Button")]
        [Description("Color of the clear button.")]
        public Color ClearButtonColor
        {
            get => _clearButtonColor;
            set { _clearButtonColor = value; Invalidate(); }
        }

        [Category("Azeu Clear Button")]
        [Description("Color of the clear button when hovering.")]
        public Color ClearButtonHoverColor
        {
            get => _clearButtonHoverColor;
            set { _clearButtonHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Clear Button")]
        [Description("Size of the clear button (8–24).")]
        [DefaultValue(16)]
        public int ClearButtonSize
        {
            get => _clearButtonSize;
            set
            {
                _clearButtonSize = Math.Clamp(value, 8, 24);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Password Toggle (Eye Button)
        // ══════════════════════════════════════════════

        [Category("Azeu Password Toggle")]
        [Description("Show password toggle (eye) button when IsPassword is true and text is not empty.")]
        [DefaultValue(true)]
        public bool ShowPasswordToggle
        {
            get => _showPasswordToggle;
            set
            {
                _showPasswordToggle = value;
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Password Toggle")]
        [Description("Color of the password toggle button.")]
        public Color PasswordToggleColor
        {
            get => _passwordToggleColor;
            set { _passwordToggleColor = value; Invalidate(); }
        }

        [Category("Azeu Password Toggle")]
        [Description("Color of the password toggle button when hovering.")]
        public Color PasswordToggleHoverColor
        {
            get => _passwordToggleHoverColor;
            set { _passwordToggleHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Password Toggle")]
        [Description("Size of the password toggle button (12–28).")]
        [DefaultValue(20)]
        public int PasswordToggleSize
        {
            get => _passwordToggleSize;
            set
            {
                _passwordToggleSize = Math.Clamp(value, 12, 28);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Password Toggle")]
        [Description("Gets whether the password is currently visible.")]
        [Browsable(false)]
        public bool PasswordVisible
        {
            get => _passwordVisible;
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Character Counter
        // ══════════════════════════════════════════════

        [Category("Azeu Character Counter")]
        [Description("Show character count (current/max).")]
        [DefaultValue(false)]
        public bool ShowCharacterCount
        {
            get => _showCharacterCount;
            set { _showCharacterCount = value; Invalidate(); }
        }

        [Category("Azeu Character Counter")]
        [Description("Color of the character count text.")]
        public Color CharacterCountColor
        {
            get => _characterCountColor;
            set { _characterCountColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Validation
        // ══════════════════════════════════════════════

        [Category("Azeu Validation")]
        [Description("Set to true to display error state.")]
        [DefaultValue(false)]
        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; Invalidate(); }
        }

        [Category("Azeu Validation")]
        [Description("Error message to display (if any).")]
        [DefaultValue("")]
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value ?? ""; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Focus Indicator
        // ══════════════════════════════════════════════

        [Category("Azeu Focus")]
        [Description("Show animated focus indicator.")]
        [DefaultValue(true)]
        public bool ShowFocusIndicator
        {
            get => _showFocusIndicator;
            set { _showFocusIndicator = value; Invalidate(); }
        }

        [Category("Azeu Focus")]
        [Description("Thickness of the focus indicator (1–4).")]
        [DefaultValue(2)]
        public int FocusIndicatorThickness
        {
            get => _focusIndicatorThickness;
            set
            {
                _focusIndicatorThickness = Math.Clamp(value, 1, 4);
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Padding
        // ══════════════════════════════════════════════

        [Category("Azeu Padding")]
        [Description("Inner left padding.")]
        [DefaultValue(12)]
        public int InnerPaddingLeft
        {
            get => _innerPaddingLeft;
            set
            {
                _innerPaddingLeft = Math.Max(0, value);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Padding")]
        [Description("Inner right padding.")]
        [DefaultValue(12)]
        public int InnerPaddingRight
        {
            get => _innerPaddingRight;
            set
            {
                _innerPaddingRight = Math.Max(0, value);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Padding")]
        [Description("Inner top padding.")]
        [DefaultValue(8)]
        public int InnerPaddingTop
        {
            get => _innerPaddingTop;
            set
            {
                _innerPaddingTop = Math.Max(0, value);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        [Category("Azeu Padding")]
        [Description("Inner bottom padding.")]
        [DefaultValue(8)]
        public int InnerPaddingBottom
        {
            get => _innerPaddingBottom;
            set
            {
                _innerPaddingBottom = Math.Max(0, value);
                UpdateTextBoxPosition();
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  COMPUTED PROPERTIES
        // ══════════════════════════════════════════════

        [Browsable(false)]
        public bool IsFocused => _isFocused;

        [Browsable(false)]
        public bool IsEmpty => string.IsNullOrEmpty(_innerTextBox.Text);

        [Browsable(false)]
        public int TextLength => _innerTextBox.Text.Length;

        // ══════════════════════════════════════════════
        //  INNER TEXTBOX EVENT HANDLERS
        // ══════════════════════════════════════════════

        private void InnerTextBox_TextChanged(object? sender, EventArgs e)
        {
            TextChanged?.Invoke(this, e);
            UpdateTextBoxPosition(); // Recalculate position when text changes (for password toggle visibility)
            Invalidate();
        }

        private void InnerTextBox_GotFocus(object? sender, EventArgs e)
        {
            _isFocused = true;
            _animTarget = 1f;
            StartAnimation();
            UpdateTextBoxAppearance();
            Invalidate();
        }

        private void InnerTextBox_LostFocus(object? sender, EventArgs e)
        {
            _isFocused = false;
            _animTarget = 0f;
            StartAnimation();
            UpdateTextBoxAppearance();
            Invalidate();
        }

        private void InnerTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !_multiline)
            {
                EnterPressed?.Invoke(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }

        private void InnerTextBox_MouseEnter(object? sender, EventArgs e)
        {
            _isHovering = true;
            Invalidate();
        }

        private void InnerTextBox_MouseLeave(object? sender, EventArgs e)
        {
            _isHovering = false;
            Invalidate();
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
        //  PASSWORD MODE MANAGEMENT
        // ══════════════════════════════════════════════

        private void UpdatePasswordMode()
        {
            _innerTextBox.UseSystemPasswordChar = false;

            if (_isPassword && !_passwordVisible)
            {
                _innerTextBox.PasswordChar = _passwordChar;
            }
            else
            {
                _innerTextBox.PasswordChar = '\0';
            }
        }

        /// <summary>Toggles password visibility.</summary>
        public void TogglePasswordVisibility()
        {
            if (!_isPassword) return;

            _passwordVisible = !_passwordVisible;
            UpdatePasswordMode();
            PasswordToggled?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        /// <summary>Shows the password text.</summary>
        public void ShowPassword()
        {
            if (!_isPassword || _passwordVisible) return;

            _passwordVisible = true;
            UpdatePasswordMode();
            PasswordToggled?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        /// <summary>Hides the password text.</summary>
        public void HidePassword()
        {
            if (!_isPassword || !_passwordVisible) return;

            _passwordVisible = false;
            UpdatePasswordMode();
            PasswordToggled?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  HELPER: Check if password toggle should be visible
        // ══════════════════════════════════════════════

        private bool ShouldShowPasswordToggle()
        {
            return _isPassword && _showPasswordToggle && !IsEmpty;
        }

        // ══════════════════════════════════════════════
        //  LAYOUT & POSITIONING
        // ══════════════════════════════════════════════

        private void UpdateTextBoxPosition()
        {
            if (_innerTextBox == null) return;

            int left = _innerPaddingLeft + _strokeAmount;
            int right = _innerPaddingRight + _strokeAmount;
            int top = _innerPaddingTop + _strokeAmount;
            int bottom = _innerPaddingBottom + _strokeAmount;

            // Account for icon on left
            if (_iconPosition == AzeuIconPosition.Left && _icon != null)
            {
                left += _iconSize.Width + _iconPadding;
            }

            // Account for icon on right
            if (_iconPosition == AzeuIconPosition.Right && _icon != null)
            {
                right += _iconSize.Width + _iconPadding;
            }

            // Account for password toggle button (eye) - ONLY if text is not empty
            if (ShouldShowPasswordToggle())
            {
                right += _passwordToggleSize + _iconPadding;
            }

            // Account for clear button
            if (_showClearButton)
            {
                right += _clearButtonSize + _iconPadding;
            }

            int textBoxWidth = Width - left - right;
            int textBoxHeight = Height - top - bottom;

            _innerTextBox.Location = new Point(left, top);
            _innerTextBox.Size = new Size(Math.Max(1, textBoxWidth), Math.Max(1, textBoxHeight));
        }

        private void UpdateTextBoxAppearance()
        {
            if (_innerTextBox == null) return;

            if (!Enabled)
            {
                _innerTextBox.BackColor = _backgroundDisabledColor;
                _innerTextBox.ForeColor = _textDisabledColor;
            }
            else if (_isFocused)
            {
                _innerTextBox.BackColor = _backgroundFocusColor;
                _innerTextBox.ForeColor = _textColor;
            }
            else
            {
                _innerTextBox.BackColor = _backgroundColor;
                _innerTextBox.ForeColor = _textColor;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateTextBoxPosition();
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _innerTextBox.Enabled = Enabled;
            UpdateTextBoxAppearance();
            Cursor = Enabled ? Cursors.IBeam : Cursors.Default;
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
            _isHoveringClearButton = false;
            _isHoveringPasswordToggle = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            bool wasHoveringClear = _isHoveringClearButton;
            bool wasHoveringPassword = _isHoveringPasswordToggle;

            _isHoveringClearButton = _showClearButton && !IsEmpty && GetClearButtonRect().Contains(e.Location);
            _isHoveringPasswordToggle = ShouldShowPasswordToggle() && GetPasswordToggleRect().Contains(e.Location);

            if (_isHoveringClearButton != wasHoveringClear || _isHoveringPasswordToggle != wasHoveringPassword)
            {
                Cursor = (_isHoveringClearButton || _isHoveringPasswordToggle) ? Cursors.Hand : Cursors.IBeam;
                Invalidate();
            }

            // Check if hovering icon
            if (_iconPosition != AzeuIconPosition.None && _icon != null)
            {
                bool overIcon = GetIconRect().Contains(e.Location);
                Cursor = overIcon ? Cursors.Hand : ((_isHoveringClearButton || _isHoveringPasswordToggle) ? Cursors.Hand : Cursors.IBeam);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left)
            {
                // Check password toggle click
                if (ShouldShowPasswordToggle() && GetPasswordToggleRect().Contains(e.Location))
                {
                    TogglePasswordVisibility();
                    return;
                }

                // Check clear button click
                if (_showClearButton && !IsEmpty && GetClearButtonRect().Contains(e.Location))
                {
                    ClearText();
                    ClearClicked?.Invoke(this, EventArgs.Empty);
                    return;
                }

                // Check icon click
                if (_iconPosition != AzeuIconPosition.None && _icon != null && GetIconRect().Contains(e.Location))
                {
                    IconClicked?.Invoke(this, EventArgs.Empty);
                    return;
                }

                // Focus the textbox
                _innerTextBox.Focus();
            }
        }

        // ══════════════════════════════════════════════
        //  GEOMETRY HELPERS
        // ══════════════════════════════════════════════

        private RectangleF GetBoxRect()
        {
            float strokeHalf = _textBoxStroke ? _strokeAmount / 2f : 0f;
            return new RectangleF(
                strokeHalf,
                strokeHalf,
                Width - strokeHalf * 2f - 1f,
                Height - strokeHalf * 2f - 1f);
        }

        private RectangleF GetIconRect()
        {
            float centerY = Height / 2f;
            float iconY = centerY - _iconSize.Height / 2f;

            if (_iconPosition == AzeuIconPosition.Left)
            {
                return new RectangleF(_innerPaddingLeft + _strokeAmount, iconY, _iconSize.Width, _iconSize.Height);
            }
            else if (_iconPosition == AzeuIconPosition.Right)
            {
                float iconX = Width - _innerPaddingRight - _strokeAmount - _iconSize.Width;

                // Adjust for password toggle and clear button
                if (ShouldShowPasswordToggle())
                    iconX -= _passwordToggleSize + _iconPadding;
                if (_showClearButton)
                    iconX -= _clearButtonSize + _iconPadding;

                return new RectangleF(iconX, iconY, _iconSize.Width, _iconSize.Height);
            }

            return RectangleF.Empty;
        }

        private RectangleF GetPasswordToggleRect()
        {
            if (!ShouldShowPasswordToggle())
                return RectangleF.Empty;

            float centerY = Height / 2f;
            float buttonY = centerY - _passwordToggleSize / 2f;
            float buttonX = Width - _innerPaddingRight - _strokeAmount - _passwordToggleSize;

            // Adjust for clear button if present
            if (_showClearButton)
                buttonX -= _clearButtonSize + _iconPadding;

            return new RectangleF(buttonX, buttonY, _passwordToggleSize, _passwordToggleSize);
        }

        private RectangleF GetClearButtonRect()
        {
            float centerY = Height / 2f;
            float buttonY = centerY - _clearButtonSize / 2f;
            float buttonX = Width - _innerPaddingRight - _strokeAmount - _clearButtonSize;

            return new RectangleF(buttonX, buttonY, _clearButtonSize, _clearButtonSize);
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

            var boxRect = GetBoxRect();

            // ── 1. DRAW BACKGROUND ────────────────────────────────────
            DrawBackground(g, boxRect);

            // ── 2. DRAW STROKE/BORDER ─────────────────────────────────
            if (_textBoxStroke)
            {
                DrawStroke(g, boxRect);
            }

            // ── 3. DRAW PLACEHOLDER ───────────────────────────────────
            // FIX: Show placeholder when empty AND not focused
            if (IsEmpty && !string.IsNullOrEmpty(_placeholderText))
            {
                DrawPlaceholder(g);
            }

            // ── 4. DRAW ICON ──────────────────────────────────────────
            if (_iconPosition != AzeuIconPosition.None && _icon != null)
            {
                DrawIcon(g);
            }

            // ── 5. DRAW PASSWORD TOGGLE (EYE BUTTON) ──────────────────
            // FIX: Only show when text is not empty
            if (ShouldShowPasswordToggle())
            {
                DrawPasswordToggle(g);
            }

            // ── 6. DRAW CLEAR BUTTON ──────────────────────────────────
            if (_showClearButton && !IsEmpty)
            {
                DrawClearButton(g);
            }

            // ── 7. DRAW CHARACTER COUNT ───────────────────────────────
            if (_showCharacterCount)
            {
                DrawCharacterCount(g);
            }

            // ── 8. DRAW ERROR MESSAGE ─────────────────────────────────
            if (_hasError && !string.IsNullOrEmpty(_errorMessage))
            {
                DrawErrorMessage(g);
            }
        }

        private void DrawBackground(Graphics g, RectangleF rect)
        {
            Color bgColor = !Enabled ? _backgroundDisabledColor
                          : _isFocused ? _backgroundFocusColor
                          : _backgroundColor;

            int radius = GetCornerRadius(rect);

            if (radius > 0)
            {
                using var path = RoundedRect(rect, radius);
                using var brush = new SolidBrush(bgColor);
                g.FillPath(brush, path);
            }
            else
            {
                using var brush = new SolidBrush(bgColor);
                g.FillRectangle(brush, rect);
            }
        }

        private void DrawStroke(Graphics g, RectangleF rect)
        {
            Color strokeColor = GetCurrentStrokeColor();
            int radius = GetCornerRadius(rect);

            if (_underlineStyle == AzeuUnderlineStyle.Bottom)
            {
                // Draw only bottom line
                float y = rect.Bottom;
                using var pen = new Pen(strokeColor, _strokeAmount);

                if (radius > 0)
                {
                    // Rounded bottom corners
                    using var path = new GraphicsPath();
                    int d = Math.Min(radius * 2, (int)rect.Width);
                    path.AddLine(rect.X, y, rect.X + d / 2, y);
                    path.AddArc(rect.X, y - d, d, d, 90, 90);
                    path.AddLine(rect.X, y - d / 2, rect.X, y);

                    // Simple bottom line for underline style
                    g.DrawLine(pen, rect.X, y, rect.Right, y);
                }
                else
                {
                    g.DrawLine(pen, rect.X, y, rect.Right, y);
                }
            }
            else if (_underlineStyle == AzeuUnderlineStyle.Full)
            {
                using var pen = new Pen(strokeColor, _strokeAmount);

                if (radius > 0)
                {
                    using var path = RoundedRect(rect, radius);
                    g.DrawPath(pen, path);
                }
                else
                {
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                }
            }

            // Draw focus indicator animation
            if (_showFocusIndicator && _animProgress > 0 && _underlineStyle == AzeuUnderlineStyle.Bottom)
            {
                float indicatorWidth = rect.Width * _animProgress;
                float startX = rect.X + (rect.Width - indicatorWidth) / 2f;

                using var focusPen = new Pen(_strokeFocusColor, _focusIndicatorThickness);
                g.DrawLine(focusPen, startX, rect.Bottom, startX + indicatorWidth, rect.Bottom);
            }
        }

        private Color GetCurrentStrokeColor()
        {
            if (_hasError) return _strokeErrorColor;
            if (_isFocused) return InterpolateColor(_strokeColor, _strokeFocusColor, _animProgress);
            if (_isHovering) return _strokeHoverColor;
            return _strokeColor;
        }

        private int GetCornerRadius(RectangleF rect)
        {
            float maxRadius = Math.Min(rect.Width, rect.Height) / 2f;

            return _textBoxStyle switch
            {
                AzeuTextBoxStyle.None => 0,
                AzeuTextBoxStyle.SquareRounded => (int)Math.Min(_roundedness, maxRadius),
                AzeuTextBoxStyle.Rounded => (int)maxRadius,
                _ => 0
            };
        }

        private void DrawPlaceholder(Graphics g)
        {
            var textRect = new RectangleF(
                _innerTextBox.Left,
                _innerTextBox.Top,
                _innerTextBox.Width,
                _innerTextBox.Height);

            using var brush = new SolidBrush(_placeholderColor);

            var format = new StringFormat
            {
                Alignment = _textAlign switch
                {
                    HorizontalAlignment.Left => StringAlignment.Near,
                    HorizontalAlignment.Center => StringAlignment.Center,
                    HorizontalAlignment.Right => StringAlignment.Far,
                    _ => StringAlignment.Near
                },
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.EllipsisCharacter
            };

            g.DrawString(_placeholderText, _innerTextBox.Font, brush, textRect, format);
        }

        private void DrawIcon(Graphics g)
        {
            if (_icon == null) return;

            var iconRect = GetIconRect();

            if (!Enabled || _iconTintEnabled)
            {
                // Draw with tint/grayscale
                using var attributes = new System.Drawing.Imaging.ImageAttributes();
                Color tint = !Enabled ? Color.Gray : _iconTintColor;

                var colorMatrix = new System.Drawing.Imaging.ColorMatrix(new float[][]
                {
                    new float[] { tint.R / 255f, 0, 0, 0, 0 },
                    new float[] { 0, tint.G / 255f, 0, 0, 0 },
                    new float[] { 0, 0, tint.B / 255f, 0, 0 },
                    new float[] { 0, 0, 0, Enabled ? 1f : 0.5f, 0 },
                    new float[] { 0, 0, 0, 0, 1 }
                });

                attributes.SetColorMatrix(colorMatrix);
                g.DrawImage(_icon,
                    Rectangle.Round(iconRect),
                    0, 0, _icon.Width, _icon.Height,
                    GraphicsUnit.Pixel,
                    attributes);
            }
            else
            {
                g.DrawImage(_icon, iconRect);
            }
        }

        private void DrawPasswordToggle(Graphics g)
        {
            var rect = GetPasswordToggleRect();
            Color color = _isHoveringPasswordToggle ? _passwordToggleHoverColor : _passwordToggleColor;

            float centerX = rect.X + rect.Width / 2f;
            float centerY = rect.Y + rect.Height / 2f;
            float eyeWidth = rect.Width * 0.65f;
            float eyeHeight = rect.Height * 0.4f;

            using var pen = new Pen(color, 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            if (_passwordVisible)
            {
                // Draw "eye open" icon
                // Eye outline (ellipse)
                using var path = new GraphicsPath();
                path.AddEllipse(centerX - eyeWidth / 2, centerY - eyeHeight / 2, eyeWidth, eyeHeight);
                g.DrawPath(pen, path);

                // Pupil (filled circle)
                float pupilSize = eyeHeight * 0.5f;
                using var pupilBrush = new SolidBrush(color);
                g.FillEllipse(pupilBrush, centerX - pupilSize / 2, centerY - pupilSize / 2, pupilSize, pupilSize);
            }
            else
            {
                // Draw "eye closed" icon with slash
                // Eye outline (curved line)
                using var path = new GraphicsPath();
                path.AddArc(centerX - eyeWidth / 2, centerY - eyeHeight / 2, eyeWidth, eyeHeight, 0, 180);
                g.DrawPath(pen, path);

                // Slash line through eye
                float slashOffset = rect.Width * 0.35f;
                g.DrawLine(pen,
                    centerX - slashOffset, centerY + slashOffset,
                    centerX + slashOffset, centerY - slashOffset);
            }

            // Draw subtle background circle when hovering
            if (_isHoveringPasswordToggle)
            {
                using var bgPen = new Pen(Color.FromArgb(30, color), 1.2f);
                g.DrawEllipse(bgPen, rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
            }
        }

        private void DrawClearButton(Graphics g)
        {
            var rect = GetClearButtonRect();
            Color color = _isHoveringClearButton ? _clearButtonHoverColor : _clearButtonColor;

            float centerX = rect.X + rect.Width / 2f;
            float centerY = rect.Y + rect.Height / 2f;
            float size = rect.Width * 0.35f;

            using var pen = new Pen(color, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            // Draw X
            g.DrawLine(pen, centerX - size, centerY - size, centerX + size, centerY + size);
            g.DrawLine(pen, centerX + size, centerY - size, centerX - size, centerY + size);

            // Draw circle around X if hovering
            if (_isHoveringClearButton)
            {
                using var circlePen = new Pen(Color.FromArgb(50, color), 1.5f);
                g.DrawEllipse(circlePen, rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
            }
        }

        private void DrawCharacterCount(Graphics g)
        {
            string countText = $"{TextLength}/{_maxLength}";
            using var font = new Font(Font.FontFamily, Font.Size * 0.8f);
            SizeF textSize = g.MeasureString(countText, font);

            float x = Width - textSize.Width - _innerPaddingRight - _strokeAmount;
            float y = Height - textSize.Height - 2;

            using var brush = new SolidBrush(_characterCountColor);
            g.DrawString(countText, font, brush, x, y);
        }

        private void DrawErrorMessage(Graphics g)
        {
            using var font = new Font(Font.FontFamily, Font.Size * 0.85f);
            SizeF textSize = g.MeasureString(_errorMessage, font);

            float x = _innerPaddingLeft + _strokeAmount;
            float y = Height + 2;

            // Note: Error message appears below the control
            // You may need to adjust parent layout or use a different approach
            using var brush = new SolidBrush(_strokeErrorColor);
            g.DrawString(_errorMessage, font, brush, x, Height - textSize.Height - 2);
        }

        // ══════════════════════════════════════════════
        //  PUBLIC METHODS
        // ══════════════════════════════════════════════

        /// <summary>Clears all text from the textbox.</summary>
        public void ClearText()
        {
            _innerTextBox.Clear();
            Invalidate();
        }

        /// <summary>Selects all text in the textbox.</summary>
        public void SelectAll()
        {
            _innerTextBox.SelectAll();
        }

        /// <summary>Sets focus to the textbox.</summary>
        public new void Focus()
        {
            _innerTextBox.Focus();
        }

        /// <summary>Copies selected text to clipboard.</summary>
        public void Copy()
        {
            _innerTextBox.Copy();
        }

        /// <summary>Cuts selected text to clipboard.</summary>
        public void Cut()
        {
            _innerTextBox.Cut();
        }

        /// <summary>Pastes text from clipboard.</summary>
        public void Paste()
        {
            _innerTextBox.Paste();
        }

        /// <summary>Undoes the last edit operation.</summary>
        public void Undo()
        {
            _innerTextBox.Undo();
        }

        /// <summary>Sets error state with message.</summary>
        public void SetError(string message)
        {
            _hasError = true;
            _errorMessage = message;
            Invalidate();
        }

        /// <summary>Clears error state.</summary>
        public void ClearError()
        {
            _hasError = false;
            _errorMessage = "";
            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════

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

        // ══════════════════════════════════════════════
        //  DISPOSE
        // ══════════════════════════════════════════════

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Dispose();
                _innerTextBox?.Dispose();
                _icon?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}