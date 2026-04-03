using System;
using System.Collections.Generic;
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

    /// <summary>Defines the state of the side panel.</summary>
    public enum AzeuPanelState
    {
        Expanded,
        Collapsed
    }

    /// <summary>Defines the position of the icon relative to the text in menu items.</summary>
    public enum AzeuIconAlignment
    {
        Left,
        Right
    }

    /// <summary>Defines the dock position of the side panel.</summary>
    public enum AzeuPanelDock
    {
        Left,
        Right
    }

    /// <summary>Defines the shape of menu item backgrounds.</summary>
    public enum AzeuMenuItemShape
    {
        Rectangle,
        Rounded,
        Pill
    }

    /// <summary>Defines the separator visual style.</summary>
    public enum AzeuSeparatorStyle
    {
        Solid,
        Dashed,
        Dotted,
        LabeledDivider
    }

    /// <summary>Defines scrollbar visibility behavior.</summary>
    public enum AzeuScrollbarVisibility
    {
        Auto,
        Always,
        Never
    }

    /// <summary>Defines the position of the toggle button.</summary>
    public enum AzeuTogglePosition
    {
        InHeader,
        TopRight,
        BottomCenter
    }

    // ══════════════════════════════════════════════
    //  MENU ITEM CLASS
    // ══════════════════════════════════════════════

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AzeuMenuItem
    {
        public event EventHandler? Click;
        public event EventHandler? PropertyChanged;

        private string _text = "Menu Item";
        private string _tag = "";
        private Image? _icon = null;
        private bool _enabled = true;
        private bool _visible = true;
        private bool _isSelected = false;
        private bool _isSeparator = false;
        private string _separatorLabel = "";
        private object? _userData = null;

        // Badge
        private string _badge = "";
        private bool _showBadge = false;

        // Per-item overrides
        private string _toolTipText = "";
        private Font? _fontOverride = null;
        private Color _backColorOverride = Color.Empty;
        private Color _textColorOverride = Color.Empty;
        private Color _iconColorOverride = Color.Empty;

        // Sub-items
        private readonly List<AzeuMenuItem> _subItems = new();
        private bool _isExpanded = false;
        private int _indentLevel = 0;

        // Shortcut
        private Keys _shortcut = Keys.None;
        private string _shortcutDisplayText = "";

        // ── Properties ────────────────────────────

        [Category("Appearance")]
        [Description("The text displayed on the menu item.")]
        public string Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }

        [Category("Behavior")]
        [Description("A tag string for identifying this menu item.")]
        public string Tag
        {
            get => _tag;
            set { _tag = value; OnPropertyChanged(); }
        }

        [Category("Appearance")]
        [Description("The icon displayed on the menu item.")]
        public Image? Icon
        {
            get => _icon;
            set { _icon = value; OnPropertyChanged(); }
        }

        [Category("Behavior")]
        [Description("Whether the menu item is enabled.")]
        [DefaultValue(true)]
        public bool Enabled
        {
            get => _enabled;
            set { _enabled = value; OnPropertyChanged(); }
        }

        [Category("Behavior")]
        [Description("Whether the menu item is visible.")]
        [DefaultValue(true)]
        public bool Visible
        {
            get => _visible;
            set { _visible = value; OnPropertyChanged(); }
        }

        [Category("Behavior")]
        [Description("Whether this menu item is currently selected.")]
        [DefaultValue(false)]
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        [Category("Behavior")]
        [Description("If true, this item acts as a visual separator.")]
        [DefaultValue(false)]
        public bool IsSeparator
        {
            get => _isSeparator;
            set { _isSeparator = value; OnPropertyChanged(); }
        }

        [Category("Appearance")]
        [Description("Label text for labeled divider separators.")]
        [DefaultValue("")]
        public string SeparatorLabel
        {
            get => _separatorLabel;
            set { _separatorLabel = value; OnPropertyChanged(); }
        }

        [Browsable(false)]
        public object? UserData
        {
            get => _userData;
            set => _userData = value;
        }

        // ── Badge Properties ──────────────────────

        [Category("Badge")]
        [Description("The badge text to display (e.g., '5', 'New').")]
        [DefaultValue("")]
        public string Badge
        {
            get => _badge;
            set { _badge = value; OnPropertyChanged(); }
        }

        [Category("Badge")]
        [Description("Whether to show the badge on this item.")]
        [DefaultValue(false)]
        public bool ShowBadge
        {
            get => _showBadge;
            set { _showBadge = value; OnPropertyChanged(); }
        }

        // ── Override Properties ───────────────────

        [Category("Overrides")]
        [Description("Custom tooltip text. If empty, uses Text property.")]
        [DefaultValue("")]
        public string ToolTipText
        {
            get => _toolTipText;
            set { _toolTipText = value; OnPropertyChanged(); }
        }

        [Category("Overrides")]
        [Description("Per-item font override. Null uses panel default.")]
        [DefaultValue(null)]
        public Font? FontOverride
        {
            get => _fontOverride;
            set { _fontOverride = value; OnPropertyChanged(); }
        }

        [Category("Overrides")]
        [Description("Per-item background color override.")]
        public Color BackColorOverride
        {
            get => _backColorOverride;
            set { _backColorOverride = value; OnPropertyChanged(); }
        }

        [Category("Overrides")]
        [Description("Per-item text color override.")]
        public Color TextColorOverride
        {
            get => _textColorOverride;
            set { _textColorOverride = value; OnPropertyChanged(); }
        }

        [Category("Overrides")]
        [Description("Per-item icon color/tint override.")]
        public Color IconColorOverride
        {
            get => _iconColorOverride;
            set { _iconColorOverride = value; OnPropertyChanged(); }
        }

        // ── Sub-items Properties ──────────────────

        [Category("Sub Items")]
        [Description("Nested sub-menu items.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<AzeuMenuItem> SubItems => _subItems;

        [Category("Sub Items")]
        [Description("Whether sub-items are currently visible/expanded.")]
        [DefaultValue(false)]
        public bool IsExpanded
        {
            get => _isExpanded;
            set { _isExpanded = value; OnPropertyChanged(); }
        }

        [Category("Sub Items")]
        [Description("The nesting depth level.")]
        [DefaultValue(0)]
        public int IndentLevel
        {
            get => _indentLevel;
            set { _indentLevel = Math.Max(0, value); OnPropertyChanged(); }
        }

        // ── Shortcut Properties ───────────────────

        [Category("Shortcut")]
        [Description("Keyboard shortcut key for this item.")]
        [DefaultValue(Keys.None)]
        public Keys Shortcut
        {
            get => _shortcut;
            set { _shortcut = value; OnPropertyChanged(); }
        }

        [Category("Shortcut")]
        [Description("Display text for the shortcut (e.g., 'Ctrl+D').")]
        [DefaultValue("")]
        public string ShortcutDisplayText
        {
            get => _shortcutDisplayText;
            set { _shortcutDisplayText = value; OnPropertyChanged(); }
        }

        // ── Internal State ────────────────────────

        internal Rectangle Bounds { get; set; }
        internal bool IsHovered { get; set; }
        internal bool IsPressed { get; set; }
        internal float HoverProgress { get; set; }

        // ── Constructors ──────────────────────────

        public AzeuMenuItem() { }

        public AzeuMenuItem(string text, Image? icon = null, string tag = "")
        {
            _text = text;
            _icon = icon;
            _tag = tag;
        }

        // ── Methods ───────────────────────────────

        internal void RaiseClick()
        {
            if (_enabled && !_isSeparator)
                Click?.Invoke(this, EventArgs.Empty);
        }

        private void OnPropertyChanged()
        {
            PropertyChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Gets the effective tooltip text.</summary>
        internal string GetTooltip()
        {
            return !string.IsNullOrEmpty(_toolTipText) ? _toolTipText : _text;
        }

        public override string ToString()
        {
            return _isSeparator ? "[Separator]" : _text;
        }
    }

    // ══════════════════════════════════════════════
    //  MENU ITEM COLLECTION
    // ══════════════════════════════════════════════

    public class AzeuMenuItemCollection : List<AzeuMenuItem>
    {
        private readonly AzeuSidePanel _owner;

        internal AzeuMenuItemCollection(AzeuSidePanel owner)
        {
            _owner = owner;
        }

        public new void Add(AzeuMenuItem item)
        {
            item.PropertyChanged += (s, e) => _owner.Invalidate();
            base.Add(item);
            _owner.Invalidate();
        }

        public new void Remove(AzeuMenuItem item)
        {
            base.Remove(item);
            _owner.Invalidate();
        }

        public new void Clear()
        {
            base.Clear();
            _owner.Invalidate();
        }

        public new void Insert(int index, AzeuMenuItem item)
        {
            item.PropertyChanged += (s, e) => _owner.Invalidate();
            base.Insert(index, item);
            _owner.Invalidate();
        }

        public AzeuMenuItem AddItem(string text, Image? icon = null, string tag = "")
        {
            var item = new AzeuMenuItem(text, icon, tag);
            Add(item);
            return item;
        }

        public AzeuMenuItem AddSeparator(string label = "")
        {
            var item = new AzeuMenuItem { IsSeparator = true, SeparatorLabel = label };
            Add(item);
            return item;
        }

        public AzeuMenuItem AddSubItem(AzeuMenuItem parent, string text, Image? icon = null, string tag = "")
        {
            var item = new AzeuMenuItem(text, icon, tag)
            {
                IndentLevel = parent.IndentLevel + 1
            };
            parent.SubItems.Add(item);
            item.PropertyChanged += (s, e) => _owner.Invalidate();

            int parentIndex = IndexOf(parent);
            if (parentIndex >= 0)
            {
                int insertIndex = parentIndex + 1;
                while (insertIndex < Count && this[insertIndex].IndentLevel > parent.IndentLevel)
                    insertIndex++;
                base.Insert(insertIndex, item);
            }
            else
            {
                base.Add(item);
            }

            _owner.Invalidate();
            return item;
        }
    }

    // ══════════════════════════════════════════════
    //  EVENT ARGS
    // ══════════════════════════════════════════════

    public class AzeuMenuItemEventArgs : EventArgs
    {
        public AzeuMenuItem Item { get; }
        public int Index { get; }

        public AzeuMenuItemEventArgs(AzeuMenuItem item, int index)
        {
            Item = item;
            Index = index;
        }
    }

    public class AzeuPanelStateEventArgs : EventArgs
    {
        public AzeuPanelState OldState { get; }
        public AzeuPanelState NewState { get; }

        public AzeuPanelStateEventArgs(AzeuPanelState oldState, AzeuPanelState newState)
        {
            OldState = oldState;
            NewState = newState;
        }
    }

    // ══════════════════════════════════════════════
    //  MAIN SIDEPANEL CONTROL
    // ══════════════════════════════════════════════

    [ToolboxItem(true)]
    [DefaultEvent("ItemClick")]
    [DefaultProperty("Items")]
    public class AzeuSidePanel : Control
    {
        // ══════════════════════════════════════════════
        //  CONSTANTS
        // ══════════════════════════════════════════════
        private const int DEFAULT_EXPANDED_WIDTH = 250;
        private const int DEFAULT_COLLAPSED_WIDTH = 60;
        private const int DEFAULT_ITEM_HEIGHT = 45;
        private const int SEPARATOR_HEIGHT = 1;

        // ══════════════════════════════════════════════
        //  EVENTS
        // ══════════════════════════════════════════════

        [Category("Azeu Events")]
        [Description("Occurs when a menu item is clicked.")]
        public event EventHandler<AzeuMenuItemEventArgs>? ItemClick;

        [Category("Azeu Events")]
        [Description("Occurs when the selected item changes.")]
        public event EventHandler<AzeuMenuItemEventArgs>? SelectedItemChanged;

        [Category("Azeu Events")]
        [Description("Occurs when the panel state changes.")]
        public event EventHandler<AzeuPanelStateEventArgs>? PanelStateChanged;

        [Category("Azeu Events")]
        [Description("Occurs when a menu item is hovered.")]
        public event EventHandler<AzeuMenuItemEventArgs>? ItemHover;

        // ══════════════════════════════════════════════
        //  PRIVATE FIELDS
        // ══════════════════════════════════════════════

        // Collections
        private readonly AzeuMenuItemCollection _items;

        // State
        private AzeuPanelState _panelState = AzeuPanelState.Expanded;
        private AzeuMenuItem? _selectedItem = null;
        private AzeuMenuItem? _hoveredItem = null;
        private int _selectedIndex = -1;

        // Layout
        private AzeuPanelDock _dockPosition = AzeuPanelDock.Left;
        private AzeuIconAlignment _iconAlignment = AzeuIconAlignment.Left;
        private AzeuMenuItemShape _itemShape = AzeuMenuItemShape.Rounded;
        private int _expandedWidth = DEFAULT_EXPANDED_WIDTH;
        private int _collapsedWidth = DEFAULT_COLLAPSED_WIDTH;
        private int _itemHeight = DEFAULT_ITEM_HEIGHT;
        private int _itemSpacing = 4;
        private Padding _itemPadding = new Padding(12, 8, 12, 8);
        private Padding _contentPadding = new Padding(8, 8, 8, 8);
        private int _iconSize = 24;
        private int _iconTextSpacing = 12;
        private int _itemCornerRadius = 8;
        private int _panelMinHeight = 200;
        private StringAlignment _itemTextAlignment = StringAlignment.Near;

        // Selection behavior
        private bool _selectOnHover = false;
        private bool _allowDeselect = false;

        // Item font & style
        private Font? _itemFont = null;
        private FontStyle _selectedItemFontStyle = FontStyle.Bold;
        private float _itemDisabledOpacity = 0.4f;

        // Header
        private bool _showHeader = true;
        private string _headerText = "Menu";
        private Image? _headerIcon = null;
        private int _headerHeight = 60;
        private Font _headerFont;

        // Toggle Button
        private bool _showToggleButton = true;
        private int _toggleButtonSize = 30;
        private bool _isToggleHovered = false;
        private bool _isTogglePressed = false;
        private Rectangle _toggleButtonBounds;
        private AzeuTogglePosition _togglePosition = AzeuTogglePosition.InHeader;
        private Image? _toggleButtonIcon = null;

        // Footer
        private bool _footerEnabled = false;
        private int _footerHeight = 50;
        private Color _footerBackColor = Color.FromArgb(35, 35, 48);
        private Color _footerBorderColor = Color.FromArgb(50, 50, 65);
        private string _footerText = "";
        private Image? _footerIcon = null;

        // Colors - Panel
        private Color _panelBackColor = Color.FromArgb(30, 30, 40);
        private Color _panelBorderColor = Color.FromArgb(50, 50, 65);
        private int _panelBorderThickness = 0;

        // Gradient
        private bool _gradientBackground = false;
        private Color _gradientStartColor = Color.FromArgb(30, 30, 50);
        private Color _gradientEndColor = Color.FromArgb(20, 20, 35);
        private float _gradientAngle = 180f;

        // Shadow
        private bool _shadowEnabled = false;
        private Color _shadowColor = Color.FromArgb(60, 0, 0, 0);
        private int _shadowDepth = 5;

        // Colors - Header
        private Color _headerBackColor = Color.FromArgb(35, 35, 48);
        private Color _headerTextColor = Color.White;
        private Color _headerBorderColor = Color.FromArgb(50, 50, 65);

        // Colors - Items
        private Color _itemBackColor = Color.Transparent;
        private Color _itemHoverColor = Color.FromArgb(45, 45, 60);
        private Color _itemPressedColor = Color.FromArgb(55, 55, 75);
        private Color _itemSelectedColor = Color.FromArgb(70, 130, 220);
        private Color _itemTextColor = Color.FromArgb(200, 200, 210);
        private Color _itemTextHoverColor = Color.White;
        private Color _itemTextSelectedColor = Color.White;
        private Color _itemTextDisabledColor = Color.FromArgb(100, 100, 110);
        private Color _itemIconColor = Color.FromArgb(160, 160, 175);
        private Color _itemIconSelectedColor = Color.White;
        private Color _itemIconHoverColor = Color.White;

        // Separator
        private Color _separatorColor = Color.FromArgb(55, 55, 70);
        private AzeuSeparatorStyle _separatorStyle = AzeuSeparatorStyle.Solid;
        private int _separatorThickness = 1;
        private int _separatorMargin = 10;
        private Color _separatorLabelColor = Color.FromArgb(120, 120, 140);
        private Font? _separatorLabelFont = null;

        // Colors - Toggle Button
        private Color _toggleButtonColor = Color.FromArgb(50, 50, 65);
        private Color _toggleButtonHoverColor = Color.FromArgb(70, 130, 220);
        private Color _toggleButtonIconColor = Color.FromArgb(180, 180, 195);

        // Badge
        private bool _showBadges = true;
        private Font? _badgeFont = null;
        private Color _badgeBackColor = Color.FromArgb(239, 68, 68);
        private Color _badgeTextColor = Color.White;

        // Selection Indicator
        private bool _showSelectionIndicator = true;
        private int _selectionIndicatorWidth = 4;
        private Color _selectionIndicatorColor = Color.FromArgb(70, 130, 220);

        // Sub-menu
        private bool _subMenuEnabled = true;
        private int _subMenuIndent = 20;
        private Image? _subMenuExpandIcon = null;
        private bool _subMenuAnimated = true;

        // Hover expand
        private bool _hoverExpandEnabled = false;
        private int _hoverExpandDelay = 500;
        private int _hoverCollapseDelay = 800;

        // Animation
        private bool _animationEnabled = true;
        private int _animationDuration = 180;
        private float _animProgress = 1f;
        private float _animTarget = 1f;
        private int _currentWidth;
        private readonly System.Windows.Forms.Timer _animTimer;
        private int _animInterval = 12;

        // Hover animation per item
        private bool _itemHoverAnimation = true;
        private int _hoverTransitionSpeed = 8;
        private readonly System.Windows.Forms.Timer _hoverAnimTimer;

        // Scrollbar
        private AzeuScrollbarVisibility _scrollbarVisibility = AzeuScrollbarVisibility.Auto;
        private int _scrollbarWidth = 6;
        private Color _scrollbarColor = Color.FromArgb(80, 255, 255, 255);
        private Color _scrollbarHoverColor = Color.FromArgb(150, 255, 255, 255);
        private int _scrollOffset = 0;
        private int _maxScrollOffset = 0;
        private bool _showScrollbar = false;
        private Rectangle _scrollbarBounds;
        private Rectangle _scrollThumbBounds;
        private bool _isScrollbarHovered = false;
        private bool _isScrollbarDragging = false;
        private int _scrollDragStartY = 0;
        private int _scrollDragStartOffset = 0;

        // Tooltip
        private bool _showItemTooltips = true;
        private readonly ToolTip _tooltip;
        private AzeuMenuItem? _tooltipItem = null;

        // Icon tinting
        private bool _useIconColorTinting = true;
        private bool _disabledIconGrayscale = true;

        // Hover expand timers
        private readonly System.Windows.Forms.Timer _hoverExpandTimer;
        private readonly System.Windows.Forms.Timer _hoverCollapseTimer;

        // Resize
        private bool _resizableEnabled = false;
        private Color _resizeGripColor = Color.FromArgb(80, 255, 255, 255);
        private int _resizeMinWidth = 60;
        private int _resizeMaxWidth = 400;
        private bool _isResizing = false;
        private int _resizeStartX = 0;
        private int _resizeStartWidth = 0;
        private const int RESIZE_GRIP_WIDTH = 5;

        // Ripple effect
        private bool _rippleEffectEnabled = false;
        private Color _rippleColor = Color.FromArgb(60, 255, 255, 255);
        private Point _rippleCenter;
        private float _rippleRadius = 0;
        private float _rippleMaxRadius = 0;
        private bool _rippleActive = false;
        private readonly System.Windows.Forms.Timer _rippleTimer;

        // Category headers
        private Color _categoryTextColor = Color.FromArgb(120, 120, 140);
        private Font? _categoryFont = null;

        // ══════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════

        public AzeuSidePanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.Selectable,
                true);

            _items = new AzeuMenuItemCollection(this);

            Size = new Size(DEFAULT_EXPANDED_WIDTH, 400);
            MinimumSize = new Size(DEFAULT_COLLAPSED_WIDTH, _panelMinHeight);
            _currentWidth = DEFAULT_EXPANDED_WIDTH;
            Dock = DockStyle.Left;

            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            _headerFont = new Font("Segoe UI", 12f, FontStyle.Bold);

            // Main collapse/expand animation
            _animTimer = new System.Windows.Forms.Timer { Interval = _animInterval };
            _animTimer.Tick += AnimTimer_Tick;

            // Hover color animation for items
            _hoverAnimTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _hoverAnimTimer.Tick += HoverAnimTimer_Tick;

            // Hover expand/collapse timers
            _hoverExpandTimer = new System.Windows.Forms.Timer { Interval = _hoverExpandDelay };
            _hoverExpandTimer.Tick += (s, e) =>
            {
                _hoverExpandTimer.Stop();
                if (_panelState == AzeuPanelState.Collapsed)
                    PanelState = AzeuPanelState.Expanded;
            };

            _hoverCollapseTimer = new System.Windows.Forms.Timer { Interval = _hoverCollapseDelay };
            _hoverCollapseTimer.Tick += (s, e) =>
            {
                _hoverCollapseTimer.Stop();
                if (_panelState == AzeuPanelState.Expanded && _hoverExpandEnabled)
                    PanelState = AzeuPanelState.Collapsed;
            };

            // Ripple effect timer
            _rippleTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _rippleTimer.Tick += RippleTimer_Tick;

            _tooltip = new ToolTip
            {
                InitialDelay = 500,
                ReshowDelay = 200
            };
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Items
        // ══════════════════════════════════════════════

        [Category("Azeu Items")]
        [Description("The collection of menu items.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public AzeuMenuItemCollection Items => _items;

        [Category("Azeu Items")]
        [Browsable(false)]
        public AzeuMenuItem? SelectedItem
        {
            get => _selectedItem;
            set
            {
                if (_selectedItem == value)
                {
                    if (_allowDeselect && value != null)
                    {
                        _selectedItem.IsSelected = false;
                        _selectedItem = null;
                        _selectedIndex = -1;
                        SelectedItemChanged?.Invoke(this, new AzeuMenuItemEventArgs(null!, -1));
                        Invalidate();
                    }
                    return;
                }

                if (_selectedItem != null)
                    _selectedItem.IsSelected = false;

                _selectedItem = value;
                _selectedIndex = value != null ? _items.IndexOf(value) : -1;

                if (_selectedItem != null)
                    _selectedItem.IsSelected = true;

                SelectedItemChanged?.Invoke(this,
                    new AzeuMenuItemEventArgs(_selectedItem!, _selectedIndex));
                Invalidate();
            }
        }

        [Category("Azeu Items")]
        [Description("Index of the currently selected menu item.")]
        [DefaultValue(-1)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value >= -1 && value < _items.Count)
                    SelectedItem = value >= 0 ? _items[value] : null;
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Panel State & Layout
        // ══════════════════════════════════════════════

        [Category("Azeu Layout")]
        [Description("Current state: Expanded or Collapsed.")]
        [DefaultValue(AzeuPanelState.Expanded)]
        public AzeuPanelState PanelState
        {
            get => _panelState;
            set
            {
                if (_panelState != value)
                {
                    var old = _panelState;
                    _panelState = value;

                    if (_animationEnabled)
                    {
                        _animTarget = value == AzeuPanelState.Expanded ? 1f : 0f;
                        StartAnimation();
                    }
                    else
                    {
                        _animProgress = value == AzeuPanelState.Expanded ? 1f : 0f;
                        _currentWidth = value == AzeuPanelState.Expanded ? _expandedWidth : _collapsedWidth;
                        Width = _currentWidth;
                        Invalidate();
                    }

                    PanelStateChanged?.Invoke(this, new AzeuPanelStateEventArgs(old, value));
                }
            }
        }

        [Category("Azeu Layout")]
        [Description("Dock position: Left or Right.")]
        [DefaultValue(AzeuPanelDock.Left)]
        public AzeuPanelDock DockPosition
        {
            get => _dockPosition;
            set
            {
                _dockPosition = value;
                Dock = value == AzeuPanelDock.Left ? DockStyle.Left : DockStyle.Right;
                Invalidate();
            }
        }

        [Category("Azeu Layout")]
        [Description("Width when expanded.")]
        [DefaultValue(DEFAULT_EXPANDED_WIDTH)]
        public int ExpandedWidth
        {
            get => _expandedWidth;
            set
            {
                _expandedWidth = Math.Max(_collapsedWidth + 50, value);
                if (_panelState == AzeuPanelState.Expanded && !_animTimer.Enabled)
                {
                    Width = _expandedWidth;
                    _currentWidth = _expandedWidth;
                }
                Invalidate();
            }
        }

        [Category("Azeu Layout")]
        [Description("Width when collapsed (icons only).")]
        [DefaultValue(DEFAULT_COLLAPSED_WIDTH)]
        public int CollapsedWidth
        {
            get => _collapsedWidth;
            set
            {
                _collapsedWidth = Math.Max(40, Math.Min(value, _expandedWidth - 50));
                if (_panelState == AzeuPanelState.Collapsed && !_animTimer.Enabled)
                {
                    Width = _collapsedWidth;
                    _currentWidth = _collapsedWidth;
                }
                Invalidate();
            }
        }

        [Category("Azeu Layout")]
        [Description("Icon alignment: Left or Right.")]
        [DefaultValue(AzeuIconAlignment.Left)]
        public AzeuIconAlignment IconAlignment
        {
            get => _iconAlignment;
            set { _iconAlignment = value; Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Shape of menu item backgrounds.")]
        [DefaultValue(AzeuMenuItemShape.Rounded)]
        public AzeuMenuItemShape ItemShape
        {
            get => _itemShape;
            set { _itemShape = value; Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Text alignment inside menu items.")]
        [DefaultValue(StringAlignment.Near)]
        public StringAlignment ItemTextAlignment
        {
            get => _itemTextAlignment;
            set { _itemTextAlignment = value; Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Minimum panel height.")]
        [DefaultValue(200)]
        public int PanelMinHeight
        {
            get => _panelMinHeight;
            set
            {
                _panelMinHeight = Math.Max(100, value);
                MinimumSize = new Size(MinimumSize.Width, _panelMinHeight);
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Item Sizing & Spacing
        // ══════════════════════════════════════════════

        [Category("Azeu Layout")]
        [Description("Height of each menu item.")]
        [DefaultValue(DEFAULT_ITEM_HEIGHT)]
        public int ItemHeight
        {
            get => _itemHeight;
            set { _itemHeight = Math.Max(30, value); Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Spacing between menu items.")]
        [DefaultValue(4)]
        public int ItemSpacing
        {
            get => _itemSpacing;
            set { _itemSpacing = Math.Max(0, value); Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Padding inside each menu item.")]
        public Padding ItemPadding
        {
            get => _itemPadding;
            set { _itemPadding = value; Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Padding around the content area.")]
        public Padding ContentPadding
        {
            get => _contentPadding;
            set { _contentPadding = value; Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Size of menu item icons.")]
        [DefaultValue(24)]
        public int IconSize
        {
            get => _iconSize;
            set { _iconSize = Math.Clamp(value, 12, 64); Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Spacing between icon and text.")]
        [DefaultValue(12)]
        public int IconTextSpacing
        {
            get => _iconTextSpacing;
            set { _iconTextSpacing = Math.Max(0, value); Invalidate(); }
        }

        [Category("Azeu Layout")]
        [Description("Corner radius of menu items.")]
        [DefaultValue(8)]
        public int ItemCornerRadius
        {
            get => _itemCornerRadius;
            set { _itemCornerRadius = Math.Max(0, value); Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Item Font & Selection Behavior
        // ══════════════════════════════════════════════

        [Category("Azeu Items")]
        [Description("Font for menu items. Null uses control Font.")]
        public Font? ItemFont
        {
            get => _itemFont;
            set { _itemFont = value; Invalidate(); }
        }

        [Category("Azeu Items")]
        [Description("Font style for the selected item.")]
        [DefaultValue(FontStyle.Bold)]
        public FontStyle SelectedItemFontStyle
        {
            get => _selectedItemFontStyle;
            set { _selectedItemFontStyle = value; Invalidate(); }
        }

        [Category("Azeu Items")]
        [Description("Opacity for disabled items (0.0 to 1.0).")]
        [DefaultValue(0.4f)]
        public float ItemDisabledOpacity
        {
            get => _itemDisabledOpacity;
            set { _itemDisabledOpacity = Math.Clamp(value, 0f, 1f); Invalidate(); }
        }

        [Category("Azeu Behavior")]
        [Description("Auto-select item on hover.")]
        [DefaultValue(false)]
        public bool SelectOnHover
        {
            get => _selectOnHover;
            set { _selectOnHover = value; }
        }

        [Category("Azeu Behavior")]
        [Description("Allow deselecting by clicking the selected item again.")]
        [DefaultValue(false)]
        public bool AllowDeselect
        {
            get => _allowDeselect;
            set { _allowDeselect = value; }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Header
        // ══════════════════════════════════════════════

        [Category("Azeu Header")]
        [Description("Show the header section.")]
        [DefaultValue(true)]
        public bool ShowHeader
        {
            get => _showHeader;
            set { _showHeader = value; Invalidate(); }
        }

        [Category("Azeu Header")]
        [Description("Header title text.")]
        [DefaultValue("Menu")]
        public string HeaderText
        {
            get => _headerText;
            set { _headerText = value; Invalidate(); }
        }

        [Category("Azeu Header")]
        [Description("Header icon image.")]
        [DefaultValue(null)]
        public Image? HeaderIcon
        {
            get => _headerIcon;
            set { _headerIcon = value; Invalidate(); }
        }

        [Category("Azeu Header")]
        [Description("Header section height.")]
        [DefaultValue(60)]
        public int HeaderHeight
        {
            get => _headerHeight;
            set { _headerHeight = Math.Max(40, value); Invalidate(); }
        }

        [Category("Azeu Header")]
        [Description("Font for header text.")]
        public Font HeaderFont
        {
            get => _headerFont;
            set { _headerFont = value ?? Font; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Toggle Button
        // ══════════════════════════════════════════════

        [Category("Azeu Toggle")]
        [Description("Show the toggle collapse/expand button.")]
        [DefaultValue(true)]
        public bool ShowToggleButton
        {
            get => _showToggleButton;
            set { _showToggleButton = value; Invalidate(); }
        }

        [Category("Azeu Toggle")]
        [Description("Size of the toggle button.")]
        [DefaultValue(30)]
        public int ToggleButtonSize
        {
            get => _toggleButtonSize;
            set { _toggleButtonSize = Math.Clamp(value, 20, 50); Invalidate(); }
        }

        [Category("Azeu Toggle")]
        [Description("Position of the toggle button.")]
        [DefaultValue(AzeuTogglePosition.InHeader)]
        public AzeuTogglePosition TogglePosition
        {
            get => _togglePosition;
            set { _togglePosition = value; Invalidate(); }
        }

        [Category("Azeu Toggle")]
        [Description("Custom icon for the toggle button.")]
        [DefaultValue(null)]
        public Image? ToggleButtonCustomIcon
        {
            get => _toggleButtonIcon;
            set { _toggleButtonIcon = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Footer
        // ══════════════════════════════════════════════

        [Category("Azeu Footer")]
        [Description("Enable the footer section.")]
        [DefaultValue(false)]
        public bool FooterEnabled
        {
            get => _footerEnabled;
            set { _footerEnabled = value; Invalidate(); }
        }

        [Category("Azeu Footer")]
        [Description("Footer section height.")]
        [DefaultValue(50)]
        public int FooterHeight
        {
            get => _footerHeight;
            set { _footerHeight = Math.Max(30, value); Invalidate(); }
        }

        [Category("Azeu Footer")]
        [Description("Footer background color.")]
        public Color FooterBackColor
        {
            get => _footerBackColor;
            set { _footerBackColor = value; Invalidate(); }
        }

        [Category("Azeu Footer")]
        [Description("Footer top border color.")]
        public Color FooterBorderColor
        {
            get => _footerBorderColor;
            set { _footerBorderColor = value; Invalidate(); }
        }

        [Category("Azeu Footer")]
        [Description("Footer text.")]
        [DefaultValue("")]
        public string FooterText
        {
            get => _footerText;
            set { _footerText = value; Invalidate(); }
        }

        [Category("Azeu Footer")]
        [Description("Footer icon.")]
        [DefaultValue(null)]
        public Image? FooterIcon
        {
            get => _footerIcon;
            set { _footerIcon = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Panel Colors
        // ══════════════════════════════════════════════

        [Category("Azeu Colors - Panel")]
        [Description("Panel background color.")]
        public Color PanelBackColor
        {
            get => _panelBackColor;
            set { _panelBackColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Panel")]
        [Description("Panel border color.")]
        public Color PanelBorderColor
        {
            get => _panelBorderColor;
            set { _panelBorderColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Panel")]
        [Description("Panel border thickness.")]
        [DefaultValue(0)]
        public int PanelBorderThickness
        {
            get => _panelBorderThickness;
            set { _panelBorderThickness = Math.Max(0, value); Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Gradient
        // ══════════════════════════════════════════════

        [Category("Azeu Colors - Gradient")]
        [Description("Use gradient background.")]
        [DefaultValue(false)]
        public bool GradientBackground
        {
            get => _gradientBackground;
            set { _gradientBackground = value; Invalidate(); }
        }

        [Category("Azeu Colors - Gradient")]
        [Description("Gradient start color.")]
        public Color GradientStartColor
        {
            get => _gradientStartColor;
            set { _gradientStartColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Gradient")]
        [Description("Gradient end color.")]
        public Color GradientEndColor
        {
            get => _gradientEndColor;
            set { _gradientEndColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Gradient")]
        [Description("Gradient direction angle in degrees.")]
        [DefaultValue(180f)]
        public float GradientAngle
        {
            get => _gradientAngle;
            set { _gradientAngle = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Shadow
        // ══════════════════════════════════════════════

        [Category("Azeu Effects")]
        [Description("Enable drop shadow on panel edge.")]
        [DefaultValue(false)]
        public bool ShadowEnabled
        {
            get => _shadowEnabled;
            set { _shadowEnabled = value; Invalidate(); }
        }

        [Category("Azeu Effects")]
        [Description("Shadow color.")]
        public Color ShadowColor
        {
            get => _shadowColor;
            set { _shadowColor = value; Invalidate(); }
        }

        [Category("Azeu Effects")]
        [Description("Shadow depth in pixels.")]
        [DefaultValue(5)]
        public int ShadowDepth
        {
            get => _shadowDepth;
            set { _shadowDepth = Math.Clamp(value, 1, 20); Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Ripple Effect
        // ══════════════════════════════════════════════

        [Category("Azeu Effects")]
        [Description("Enable Material-style ripple effect on item click.")]
        [DefaultValue(false)]
        public bool RippleEffectEnabled
        {
            get => _rippleEffectEnabled;
            set { _rippleEffectEnabled = value; }
        }

        [Category("Azeu Effects")]
        [Description("Ripple effect color.")]
        public Color RippleColor
        {
            get => _rippleColor;
            set { _rippleColor = value; }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Header Colors
        // ══════════════════════════════════════════════

        [Category("Azeu Colors - Header")]
        [Description("Header background color.")]
        public Color HeaderBackColor
        {
            get => _headerBackColor;
            set { _headerBackColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Header")]
        [Description("Header text color.")]
        public Color HeaderTextColor
        {
            get => _headerTextColor;
            set { _headerTextColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Header")]
        [Description("Header bottom border color.")]
        public Color HeaderBorderColor
        {
            get => _headerBorderColor;
            set { _headerBorderColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Item Colors
        // ══════════════════════════════════════════════

        [Category("Azeu Colors - Items")]
        [Description("Default item background color.")]
        public Color ItemBackColor
        {
            get => _itemBackColor;
            set { _itemBackColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Item hover background color.")]
        public Color ItemHoverColor
        {
            get => _itemHoverColor;
            set { _itemHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Item pressed background color.")]
        public Color ItemPressedColor
        {
            get => _itemPressedColor;
            set { _itemPressedColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Selected item background color.")]
        public Color ItemSelectedColor
        {
            get => _itemSelectedColor;
            set { _itemSelectedColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Default item text color.")]
        public Color ItemTextColor
        {
            get => _itemTextColor;
            set { _itemTextColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Item text hover color.")]
        public Color ItemTextHoverColor
        {
            get => _itemTextHoverColor;
            set { _itemTextHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Selected item text color.")]
        public Color ItemTextSelectedColor
        {
            get => _itemTextSelectedColor;
            set { _itemTextSelectedColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Disabled item text color.")]
        public Color ItemTextDisabledColor
        {
            get => _itemTextDisabledColor;
            set { _itemTextDisabledColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Default icon tint color.")]
        public Color ItemIconColor
        {
            get => _itemIconColor;
            set { _itemIconColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Selected item icon color.")]
        public Color ItemIconSelectedColor
        {
            get => _itemIconSelectedColor;
            set { _itemIconSelectedColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Items")]
        [Description("Hovered item icon color.")]
        public Color ItemIconHoverColor
        {
            get => _itemIconHoverColor;
            set { _itemIconHoverColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Separator
        // ══════════════════════════════════════════════

        [Category("Azeu Separator")]
        [Description("Separator line color.")]
        public Color SeparatorColor
        {
            get => _separatorColor;
            set { _separatorColor = value; Invalidate(); }
        }

        [Category("Azeu Separator")]
        [Description("Separator visual style.")]
        [DefaultValue(AzeuSeparatorStyle.Solid)]
        public AzeuSeparatorStyle SeparatorStyle
        {
            get => _separatorStyle;
            set { _separatorStyle = value; Invalidate(); }
        }

        [Category("Azeu Separator")]
        [Description("Separator line thickness.")]
        [DefaultValue(1)]
        public int SeparatorThickness
        {
            get => _separatorThickness;
            set { _separatorThickness = Math.Clamp(value, 1, 5); Invalidate(); }
        }

        [Category("Azeu Separator")]
        [Description("Left/right margin for separators.")]
        [DefaultValue(10)]
        public int SeparatorMargin
        {
            get => _separatorMargin;
            set { _separatorMargin = Math.Max(0, value); Invalidate(); }
        }

        [Category("Azeu Separator")]
        [Description("Label text color for labeled dividers.")]
        public Color SeparatorLabelColor
        {
            get => _separatorLabelColor;
            set { _separatorLabelColor = value; Invalidate(); }
        }

        [Category("Azeu Separator")]
        [Description("Font for separator labels.")]
        public Font? SeparatorLabelFont
        {
            get => _separatorLabelFont;
            set { _separatorLabelFont = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Toggle Colors
        // ══════════════════════════════════════════════

        [Category("Azeu Colors - Toggle")]
        [Description("Toggle button background color.")]
        public Color ToggleButtonColor
        {
            get => _toggleButtonColor;
            set { _toggleButtonColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Toggle")]
        [Description("Toggle button hover color.")]
        public Color ToggleButtonHoverColor
        {
            get => _toggleButtonHoverColor;
            set { _toggleButtonHoverColor = value; Invalidate(); }
        }

        [Category("Azeu Colors - Toggle")]
        [Description("Toggle button icon color.")]
        public Color ToggleButtonIconColor
        {
            get => _toggleButtonIconColor;
            set { _toggleButtonIconColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Badge
        // ══════════════════════════════════════════════

        [Category("Azeu Badge")]
        [Description("Globally enable/disable badges.")]
        [DefaultValue(true)]
        public bool ShowBadges
        {
            get => _showBadges;
            set { _showBadges = value; Invalidate(); }
        }

        [Category("Azeu Badge")]
        [Description("Font for badge text.")]
        public Font? BadgeFont
        {
            get => _badgeFont;
            set { _badgeFont = value; Invalidate(); }
        }

        [Category("Azeu Badge")]
        [Description("Badge background color.")]
        public Color BadgeBackColor
        {
            get => _badgeBackColor;
            set { _badgeBackColor = value; Invalidate(); }
        }

        [Category("Azeu Badge")]
        [Description("Badge text color.")]
        public Color BadgeTextColor
        {
            get => _badgeTextColor;
            set { _badgeTextColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Selection Indicator
        // ══════════════════════════════════════════════

        [Category("Azeu Selection")]
        [Description("Show selection indicator bar.")]
        [DefaultValue(true)]
        public bool ShowSelectionIndicator
        {
            get => _showSelectionIndicator;
            set { _showSelectionIndicator = value; Invalidate(); }
        }

        [Category("Azeu Selection")]
        [Description("Selection indicator width.")]
        [DefaultValue(4)]
        public int SelectionIndicatorWidth
        {
            get => _selectionIndicatorWidth;
            set { _selectionIndicatorWidth = Math.Clamp(value, 1, 10); Invalidate(); }
        }

        [Category("Azeu Selection")]
        [Description("Selection indicator color.")]
        public Color SelectionIndicatorColor
        {
            get => _selectionIndicatorColor;
            set { _selectionIndicatorColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Sub-menu
        // ══════════════════════════════════════════════

        [Category("Azeu SubMenu")]
        [Description("Enable nested sub-menu items.")]
        [DefaultValue(true)]
        public bool SubMenuEnabled
        {
            get => _subMenuEnabled;
            set { _subMenuEnabled = value; Invalidate(); }
        }

        [Category("Azeu SubMenu")]
        [Description("Indent per nesting level in pixels.")]
        [DefaultValue(20)]
        public int SubMenuIndent
        {
            get => _subMenuIndent;
            set { _subMenuIndent = Math.Max(5, value); Invalidate(); }
        }

        [Category("Azeu SubMenu")]
        [Description("Custom expand/collapse icon for sub-menus.")]
        [DefaultValue(null)]
        public Image? SubMenuExpandIcon
        {
            get => _subMenuExpandIcon;
            set { _subMenuExpandIcon = value; Invalidate(); }
        }

        [Category("Azeu SubMenu")]
        [Description("Animate sub-menu expand/collapse.")]
        [DefaultValue(true)]
        public bool SubMenuAnimated
        {
            get => _subMenuAnimated;
            set { _subMenuAnimated = value; }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Hover Expand
        // ══════════════════════════════════════════════

        [Category("Azeu Behavior")]
        [Description("Auto-expand panel when hovering over collapsed panel.")]
        [DefaultValue(false)]
        public bool HoverExpandEnabled
        {
            get => _hoverExpandEnabled;
            set { _hoverExpandEnabled = value; }
        }

        [Category("Azeu Behavior")]
        [Description("Delay in ms before auto-expand on hover.")]
        [DefaultValue(500)]
        public int HoverExpandDelay
        {
            get => _hoverExpandDelay;
            set
            {
                _hoverExpandDelay = Math.Max(100, value);
                _hoverExpandTimer.Interval = _hoverExpandDelay;
            }
        }

        [Category("Azeu Behavior")]
        [Description("Delay in ms before auto-collapse on mouse leave.")]
        [DefaultValue(800)]
        public int HoverCollapseDelay
        {
            get => _hoverCollapseDelay;
            set
            {
                _hoverCollapseDelay = Math.Max(100, value);
                _hoverCollapseTimer.Interval = _hoverCollapseDelay;
            }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Animation
        // ══════════════════════════════════════════════

        [Category("Azeu Animation")]
        [Description("Enable/disable all animations.")]
        [DefaultValue(true)]
        public bool AnimationEnabled
        {
            get => _animationEnabled;
            set { _animationEnabled = value; }
        }

        [Category("Azeu Animation")]
        [Description("Total animation duration in ms.")]
        [DefaultValue(180)]
        public int AnimationDuration
        {
            get => _animationDuration;
            set
            {
                _animationDuration = Math.Max(50, value);
                RecalculateAnimInterval();
            }
        }

        [Category("Azeu Animation")]
        [Description("Enable hover color transition animation on items.")]
        [DefaultValue(true)]
        public bool ItemHoverAnimation
        {
            get => _itemHoverAnimation;
            set { _itemHoverAnimation = value; }
        }

        [Category("Azeu Animation")]
        [Description("Speed of hover color transition (1-20).")]
        [DefaultValue(8)]
        public int HoverTransitionSpeed
        {
            get => _hoverTransitionSpeed;
            set { _hoverTransitionSpeed = Math.Clamp(value, 1, 20); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Scrollbar
        // ══════════════════════════════════════════════

        [Category("Azeu Scrollbar")]
        [Description("Scrollbar visibility mode.")]
        [DefaultValue(AzeuScrollbarVisibility.Auto)]
        public AzeuScrollbarVisibility ScrollbarVisibility
        {
            get => _scrollbarVisibility;
            set { _scrollbarVisibility = value; Invalidate(); }
        }

        [Category("Azeu Scrollbar")]
        [Description("Scrollbar track width.")]
        [DefaultValue(6)]
        public int ScrollbarWidth
        {
            get => _scrollbarWidth;
            set { _scrollbarWidth = Math.Clamp(value, 3, 15); Invalidate(); }
        }

        [Category("Azeu Scrollbar")]
        [Description("Scrollbar thumb color.")]
        public Color ScrollbarColor
        {
            get => _scrollbarColor;
            set { _scrollbarColor = value; Invalidate(); }
        }

        [Category("Azeu Scrollbar")]
        [Description("Scrollbar thumb hover color.")]
        public Color ScrollbarHoverColor
        {
            get => _scrollbarHoverColor;
            set { _scrollbarHoverColor = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Tooltip
        // ══════════════════════════════════════════════

        [Category("Azeu Behavior")]
        [Description("Show tooltips when panel is collapsed.")]
        [DefaultValue(true)]
        public bool ShowItemTooltips
        {
            get => _showItemTooltips;
            set { _showItemTooltips = value; }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Icon Tinting
        // ══════════════════════════════════════════════

        [Category("Azeu Icons")]
        [Description("Globally enable/disable icon color tinting.")]
        [DefaultValue(true)]
        public bool UseIconColorTinting
        {
            get => _useIconColorTinting;
            set { _useIconColorTinting = value; Invalidate(); }
        }

        [Category("Azeu Icons")]
        [Description("Apply grayscale to disabled item icons.")]
        [DefaultValue(true)]
        public bool DisabledIconGrayscale
        {
            get => _disabledIconGrayscale;
            set { _disabledIconGrayscale = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Resize
        // ══════════════════════════════════════════════

        [Category("Azeu Behavior")]
        [Description("Allow user to drag-resize the panel width.")]
        [DefaultValue(false)]
        public bool ResizableEnabled
        {
            get => _resizableEnabled;
            set { _resizableEnabled = value; }
        }

        [Category("Azeu Behavior")]
        [Description("Resize grip color.")]
        public Color ResizeGripColor
        {
            get => _resizeGripColor;
            set { _resizeGripColor = value; Invalidate(); }
        }

        [Category("Azeu Behavior")]
        [Description("Minimum width when resizing.")]
        [DefaultValue(60)]
        public int ResizeMinWidth
        {
            get => _resizeMinWidth;
            set { _resizeMinWidth = Math.Max(40, value); }
        }

        [Category("Azeu Behavior")]
        [Description("Maximum width when resizing.")]
        [DefaultValue(400)]
        public int ResizeMaxWidth
        {
            get => _resizeMaxWidth;
            set { _resizeMaxWidth = Math.Max(_resizeMinWidth + 50, value); }
        }

        // ══════════════════════════════════════════════
        //  PROPERTIES — Category Headers
        // ══════════════════════════════════════════════

        [Category("Azeu Separator")]
        [Description("Category header text color.")]
        public Color CategoryTextColor
        {
            get => _categoryTextColor;
            set { _categoryTextColor = value; Invalidate(); }
        }

        [Category("Azeu Separator")]
        [Description("Font for category headers.")]
        public Font? CategoryFont
        {
            get => _categoryFont;
            set { _categoryFont = value; Invalidate(); }
        }

        // ══════════════════════════════════════════════
        //  METHODS — Public
        // ══════════════════════════════════════════════

        public void TogglePanel() =>
            PanelState = _panelState == AzeuPanelState.Expanded
                ? AzeuPanelState.Collapsed
                : AzeuPanelState.Expanded;

        public void Expand() => PanelState = AzeuPanelState.Expanded;

        public void Collapse() => PanelState = AzeuPanelState.Collapsed;

        public void EnsureVisible(AzeuMenuItem item)
        {
            int index = _items.IndexOf(item);
            if (index >= 0) EnsureVisible(index);
        }

        public void EnsureVisible(int index)
        {
            if (index < 0 || index >= _items.Count) return;

            int headerOffset = _showHeader ? _headerHeight : 0;
            int itemTop = headerOffset + _contentPadding.Top;

            for (int i = 0; i < index; i++)
            {
                if (!_items[i].Visible) continue;
                if (!IsSubItemVisible(_items[i])) continue;
                itemTop += GetItemTotalHeight(_items[i]);
            }

            int itemBottom = itemTop + _itemHeight;
            int footerOffset = _footerEnabled ? _footerHeight : 0;
            int visibleBottom = Height - _contentPadding.Bottom - footerOffset;

            if (itemTop < headerOffset + _contentPadding.Top + _scrollOffset)
            {
                _scrollOffset = itemTop - headerOffset - _contentPadding.Top;
            }
            else if (itemBottom > visibleBottom + _scrollOffset)
            {
                _scrollOffset = itemBottom - visibleBottom;
            }

            _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, _maxScrollOffset));
            Invalidate();
        }

        /// <summary>Expands all parent items to reveal a specific sub-item.</summary>
        public void ExpandToItem(AzeuMenuItem item)
        {
            foreach (var parentItem in _items)
            {
                if (parentItem.SubItems.Contains(item))
                {
                    parentItem.IsExpanded = true;
                    break;
                }
            }
            Invalidate();
        }

        /// <summary>Collapses all sub-menus.</summary>
        public void CollapseAllSubMenus()
        {
            foreach (var item in _items)
            {
                if (item.SubItems.Count > 0)
                    item.IsExpanded = false;
            }
            Invalidate();
        }

        // ══════════════════════════════════════════════
        //  INTERNAL HELPERS
        // ══════════════════════════════════════════════

        private void RecalculateAnimInterval()
        {
            int steps = 12;
            _animInterval = Math.Max(8, _animationDuration / steps);
            _animTimer.Interval = _animInterval;
        }

        private int GetItemTotalHeight(AzeuMenuItem item)
        {
            if (item.IsSeparator)
            {
                if (_separatorStyle == AzeuSeparatorStyle.LabeledDivider
                    && !string.IsNullOrEmpty(item.SeparatorLabel))
                    return 24 + _itemSpacing;
                return _separatorThickness + _itemSpacing;
            }
            return _itemHeight + _itemSpacing;
        }

        private bool IsSubItemVisible(AzeuMenuItem item)
        {
            if (item.IndentLevel == 0) return true;
            if (!_subMenuEnabled) return item.IndentLevel == 0;

            // Find the parent and check if expanded
            for (int i = _items.IndexOf(item) - 1; i >= 0; i--)
            {
                if (_items[i].IndentLevel < item.IndentLevel)
                {
                    if (!_items[i].IsExpanded) return false;
                    if (_items[i].IndentLevel == 0) return true;
                    return IsSubItemVisible(_items[i]);
                }
            }
            return true;
        }

        private Font GetEffectiveItemFont(AzeuMenuItem item)
        {
            if (item.FontOverride != null)
                return item.FontOverride;

            Font baseFont = _itemFont ?? Font;

            if (item.IsSelected && _selectedItemFontStyle != baseFont.Style)
            {
                try
                {
                    return new Font(baseFont, _selectedItemFontStyle);
                }
                catch
                {
                    return baseFont;
                }
            }

            return baseFont;
        }

        private bool IsInResizeGrip(Point location)
        {
            if (!_resizableEnabled) return false;

            if (_dockPosition == AzeuPanelDock.Left)
                return location.X >= Width - RESIZE_GRIP_WIDTH;
            else
                return location.X <= RESIZE_GRIP_WIDTH;
        }

        // ══════════════════════════════════════════════
        //  ANIMATION
        // ══════════════════════════════════════════════

        private void StartAnimation()
        {
            if (_animationEnabled && !_animTimer.Enabled)
                _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            int steps = Math.Max(1, _animationDuration / _animInterval);
            float step = 1f / steps;

            if (_animTarget > _animProgress)
                _animProgress = Math.Min(_animProgress + step, _animTarget);
            else
                _animProgress = Math.Max(_animProgress - step, _animTarget);

            // Ease-out curve
            float easedProgress = EaseOutCubic(_animProgress);
            _currentWidth = (int)(_collapsedWidth + (_expandedWidth - _collapsedWidth) * easedProgress);
            Width = _currentWidth;

            if (Math.Abs(_animProgress - _animTarget) < 0.001f)
            {
                _animProgress = _animTarget;
                _animTimer.Stop();
            }

            Invalidate();
        }

        private void HoverAnimTimer_Tick(object? sender, EventArgs e)
        {
            bool anyActive = false;
            float step = _hoverTransitionSpeed / 100f;

            foreach (var item in _items)
            {
                if (item.IsSeparator || !item.Visible) continue;

                float target = item.IsHovered ? 1f : 0f;

                if (Math.Abs(item.HoverProgress - target) > 0.01f)
                {
                    if (target > item.HoverProgress)
                        item.HoverProgress = Math.Min(item.HoverProgress + step, target);
                    else
                        item.HoverProgress = Math.Max(item.HoverProgress - step, target);

                    anyActive = true;
                }
                else
                {
                    item.HoverProgress = target;
                }
            }

            Invalidate();

            if (!anyActive)
                _hoverAnimTimer.Stop();
        }

        private void RippleTimer_Tick(object? sender, EventArgs e)
        {
            _rippleRadius += _rippleMaxRadius / 10f;

            if (_rippleRadius >= _rippleMaxRadius)
            {
                _rippleActive = false;
                _rippleTimer.Stop();
            }

            Invalidate();
        }

        private static float EaseOutCubic(float t)
        {
            return 1f - MathF.Pow(1f - t, 3f);
        }

        // ══════════════════════════════════════════════
        //  MOUSE EVENTS
        // ══════════════════════════════════════════════

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // Handle resize dragging
            if (_isResizing)
            {
                int delta = _dockPosition == AzeuPanelDock.Left
                    ? e.X - _resizeStartX
                    : _resizeStartX - e.X;

                int newWidth = Math.Clamp(_resizeStartWidth + delta, _resizeMinWidth, _resizeMaxWidth);
                Width = newWidth;
                _currentWidth = newWidth;
                _expandedWidth = newWidth;
                Invalidate();
                return;
            }

            // Handle scrollbar dragging
            if (_isScrollbarDragging)
            {
                int headerOffset = _showHeader ? _headerHeight : 0;
                int footerOffset = _footerEnabled ? _footerHeight : 0;
                int scrollableHeight = Height - headerOffset - footerOffset - _contentPadding.Vertical;
                int delta = e.Y - _scrollDragStartY;
                float ratio = (float)delta / scrollableHeight;
                _scrollOffset = _scrollDragStartOffset + (int)(ratio * _maxScrollOffset);
                _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, _maxScrollOffset));
                Invalidate();
                return;
            }

            // Check resize grip
            if (IsInResizeGrip(e.Location))
            {
                Cursor = _dockPosition == AzeuPanelDock.Left ? Cursors.SizeWE : Cursors.SizeWE;
                return;
            }

            // Check toggle button
            bool wasToggleHovered = _isToggleHovered;
            _isToggleHovered = _showToggleButton && _toggleButtonBounds.Contains(e.Location);

            // Check scrollbar
            bool wasScrollbarHovered = _isScrollbarHovered;
            _isScrollbarHovered = _showScrollbar && _scrollbarBounds.Contains(e.Location);

            // Check footer — no hover
            int footerTop = _footerEnabled ? Height - _footerHeight : Height;
            bool inFooter = _footerEnabled && e.Y >= footerTop;

            // Check menu items
            AzeuMenuItem? newHovered = null;
            if (!_isToggleHovered && !_isScrollbarHovered && !inFooter)
            {
                foreach (var item in _items)
                {
                    if (!item.Visible || item.IsSeparator) continue;
                    if (!IsSubItemVisible(item)) continue;

                    if (item.Bounds.Contains(e.Location))
                    {
                        newHovered = item;
                        break;
                    }
                }
            }

            // Update hover states
            if (_hoveredItem != newHovered)
            {
                if (_hoveredItem != null)
                    _hoveredItem.IsHovered = false;

                _hoveredItem = newHovered;

                if (_hoveredItem != null)
                {
                    _hoveredItem.IsHovered = true;

                    if (_itemHoverAnimation && !_hoverAnimTimer.Enabled)
                        _hoverAnimTimer.Start();

                    int index = _items.IndexOf(_hoveredItem);
                    ItemHover?.Invoke(this, new AzeuMenuItemEventArgs(_hoveredItem, index));

                    // Select on hover
                    if (_selectOnHover && _hoveredItem.Enabled)
                        SelectedItem = _hoveredItem;

                    // Tooltip
                    if (_showItemTooltips && _panelState == AzeuPanelState.Collapsed && _tooltipItem != _hoveredItem)
                    {
                        _tooltipItem = _hoveredItem;
                        _tooltip.SetToolTip(this, _hoveredItem.GetTooltip());
                    }
                }
                else
                {
                    if (_showItemTooltips)
                    {
                        _tooltipItem = null;
                        _tooltip.SetToolTip(this, string.Empty);
                    }
                }

                if (_itemHoverAnimation && !_hoverAnimTimer.Enabled)
                    _hoverAnimTimer.Start();
            }

            bool needsCursor = _isToggleHovered || _isScrollbarHovered || _hoveredItem != null;
            Cursor = needsCursor ? Cursors.Hand : Cursors.Default;

            if (wasToggleHovered != _isToggleHovered || wasScrollbarHovered != _isScrollbarHovered)
                Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            Focus();

            // Resize
            if (IsInResizeGrip(e.Location))
            {
                _isResizing = true;
                _resizeStartX = e.X;
                _resizeStartWidth = Width;
                return;
            }

            // Toggle button
            if (_isToggleHovered)
            {
                _isTogglePressed = true;
                Invalidate();
                return;
            }

            // Scrollbar
            if (_isScrollbarHovered)
            {
                _isScrollbarDragging = true;
                _scrollDragStartY = e.Y;
                _scrollDragStartOffset = _scrollOffset;
                return;
            }

            // Menu items
            if (_hoveredItem != null && _hoveredItem.Enabled)
            {
                _hoveredItem.IsPressed = true;

                // Ripple effect
                if (_rippleEffectEnabled)
                {
                    _rippleCenter = e.Location;
                    _rippleRadius = 0;
                    var r = _hoveredItem.Bounds;
                    _rippleMaxRadius = (float)Math.Sqrt(r.Width * r.Width + r.Height * r.Height);
                    _rippleActive = true;
                    _rippleTimer.Start();
                }

                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;

            // Resize
            if (_isResizing)
            {
                _isResizing = false;
                return;
            }

            // Toggle
            if (_isTogglePressed && _isToggleHovered)
                TogglePanel();
            _isTogglePressed = false;

            // Scrollbar
            _isScrollbarDragging = false;

            // Menu item click
            if (_hoveredItem != null && _hoveredItem.IsPressed && _hoveredItem.Enabled)
            {
                // Toggle sub-items
                if (_subMenuEnabled && _hoveredItem.SubItems.Count > 0)
                {
                    _hoveredItem.IsExpanded = !_hoveredItem.IsExpanded;
                }

                SelectedItem = _hoveredItem;
                int index = _items.IndexOf(_hoveredItem);
                _hoveredItem.RaiseClick();
                ItemClick?.Invoke(this, new AzeuMenuItemEventArgs(_hoveredItem, index));
            }

            foreach (var item in _items)
                item.IsPressed = false;

            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            _isToggleHovered = false;
            _isTogglePressed = false;
            _isScrollbarHovered = false;

            if (_hoveredItem != null)
            {
                _hoveredItem.IsHovered = false;
                _hoveredItem = null;

                if (_itemHoverAnimation && !_hoverAnimTimer.Enabled)
                    _hoverAnimTimer.Start();
            }

            if (_showItemTooltips)
            {
                _tooltipItem = null;
                _tooltip.SetToolTip(this, string.Empty);
            }

            Cursor = Cursors.Default;

            // Hover collapse
            if (_hoverExpandEnabled && _panelState == AzeuPanelState.Expanded)
            {
                _hoverCollapseTimer.Start();
            }

            _hoverExpandTimer.Stop();
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            _hoverCollapseTimer.Stop();

            // Hover expand
            if (_hoverExpandEnabled && _panelState == AzeuPanelState.Collapsed)
            {
                _hoverExpandTimer.Start();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            if (_maxScrollOffset > 0)
            {
                _scrollOffset -= e.Delta / 4;
                _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, _maxScrollOffset));
                Invalidate();
            }
        }

        // ══════════════════════════════════════════════
        //  KEYBOARD EVENTS
        // ══════════════════════════════════════════════

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            // Check item shortcuts
            foreach (var item in _items)
            {
                if (item.Shortcut != Keys.None && e.KeyData == item.Shortcut && item.Enabled && item.Visible)
                {
                    SelectedItem = item;
                    item.RaiseClick();
                    ItemClick?.Invoke(this, new AzeuMenuItemEventArgs(item, _items.IndexOf(item)));
                    e.Handled = true;
                    return;
                }
            }

            switch (e.KeyCode)
            {
                case Keys.Up:
                    SelectPreviousItem();
                    e.Handled = true;
                    break;
                case Keys.Down:
                    SelectNextItem();
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Space:
                    if (_selectedItem != null && _selectedItem.Enabled)
                    {
                        if (_subMenuEnabled && _selectedItem.SubItems.Count > 0)
                            _selectedItem.IsExpanded = !_selectedItem.IsExpanded;

                        _selectedItem.RaiseClick();
                        ItemClick?.Invoke(this, new AzeuMenuItemEventArgs(_selectedItem, _selectedIndex));
                        Invalidate();
                    }
                    e.Handled = true;
                    break;
                case Keys.Left:
                    if (_subMenuEnabled && _selectedItem != null && _selectedItem.IsExpanded)
                    {
                        _selectedItem.IsExpanded = false;
                        Invalidate();
                    }
                    e.Handled = true;
                    break;
                case Keys.Right:
                    if (_subMenuEnabled && _selectedItem != null && _selectedItem.SubItems.Count > 0 && !_selectedItem.IsExpanded)
                    {
                        _selectedItem.IsExpanded = true;
                        Invalidate();
                    }
                    e.Handled = true;
                    break;
                case Keys.Home:
                    SelectFirstItem();
                    e.Handled = true;
                    break;
                case Keys.End:
                    SelectLastItem();
                    e.Handled = true;
                    break;
            }
        }

        private void SelectNextItem()
        {
            int start = _selectedIndex + 1;
            for (int i = start; i < _items.Count; i++)
            {
                if (_items[i].Visible && _items[i].Enabled && !_items[i].IsSeparator && IsSubItemVisible(_items[i]))
                {
                    SelectedIndex = i;
                    EnsureVisible(i);
                    return;
                }
            }
        }

        private void SelectPreviousItem()
        {
            int start = _selectedIndex - 1;
            for (int i = start; i >= 0; i--)
            {
                if (_items[i].Visible && _items[i].Enabled && !_items[i].IsSeparator && IsSubItemVisible(_items[i]))
                {
                    SelectedIndex = i;
                    EnsureVisible(i);
                    return;
                }
            }
        }

        private void SelectFirstItem()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Visible && _items[i].Enabled && !_items[i].IsSeparator && IsSubItemVisible(_items[i]))
                {
                    SelectedIndex = i;
                    EnsureVisible(i);
                    return;
                }
            }
        }

        private void SelectLastItem()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i].Visible && _items[i].Enabled && !_items[i].IsSeparator && IsSubItemVisible(_items[i]))
                {
                    SelectedIndex = i;
                    EnsureVisible(i);
                    return;
                }
            }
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
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // 1. Background
            DrawPanelBackground(g);

            // 2. Shadow
            if (_shadowEnabled)
                DrawShadow(g);

            // 3. Header
            int contentTop = 0;
            if (_showHeader)
            {
                DrawHeader(g);
                contentTop = _headerHeight;
            }

            // 4. Footer
            int contentBottom = Height;
            if (_footerEnabled)
            {
                DrawFooter(g);
                contentBottom = Height - _footerHeight;
            }

            // 5. Calculate scrolling
            CalculateScrolling(contentTop, contentBottom);

            // 6. Clip and draw items
            var clipRect = new Rectangle(0, contentTop, Width, contentBottom - contentTop);
            g.SetClip(clipRect);
            DrawMenuItems(g, contentTop);

            // 7. Ripple overlay
            if (_rippleActive && _rippleEffectEnabled)
                DrawRipple(g);

            g.ResetClip();

            // 8. Scrollbar
            if (_showScrollbar)
                DrawScrollbar(g, contentTop, contentBottom);

            // 9. Toggle button (if not in header)
            if (_showToggleButton && _togglePosition != AzeuTogglePosition.InHeader)
                DrawToggleButtonOutsideHeader(g, contentBottom);

            // 10. Resize grip
            if (_resizableEnabled)
                DrawResizeGrip(g);

            // 11. Panel border
            DrawPanelBorder(g);
        }

        private void DrawPanelBackground(Graphics g)
        {
            if (_gradientBackground)
            {
                using var brush = new LinearGradientBrush(
                    ClientRectangle,
                    _gradientStartColor,
                    _gradientEndColor,
                    _gradientAngle);
                g.FillRectangle(brush, ClientRectangle);
            }
            else
            {
                using var brush = new SolidBrush(_panelBackColor);
                g.FillRectangle(brush, ClientRectangle);
            }
        }

        private void DrawShadow(Graphics g)
        {
            for (int i = 0; i < _shadowDepth; i++)
            {
                int alpha = (int)(_shadowColor.A * (1f - (float)i / _shadowDepth));
                using var pen = new Pen(Color.FromArgb(alpha, _shadowColor), 1);

                if (_dockPosition == AzeuPanelDock.Left)
                    g.DrawLine(pen, Width + i, 0, Width + i, Height);
                else
                    g.DrawLine(pen, -i, 0, -i, Height);
            }
        }

        private void DrawPanelBorder(Graphics g)
        {
            if (_panelBorderThickness <= 0) return;

            using var pen = new Pen(_panelBorderColor, _panelBorderThickness);

            if (_dockPosition == AzeuPanelDock.Left)
                g.DrawLine(pen, Width - 1, 0, Width - 1, Height);
            else
                g.DrawLine(pen, 0, 0, 0, Height);
        }

        private void DrawHeader(Graphics g)
        {
            var headerRect = new Rectangle(0, 0, Width, _headerHeight);

            using (var brush = new SolidBrush(_headerBackColor))
                g.FillRectangle(brush, headerRect);

            using (var pen = new Pen(_headerBorderColor))
                g.DrawLine(pen, 0, _headerHeight - 1, Width, _headerHeight - 1);

            float expandRatio = _animProgress;
            int iconAreaWidth = _collapsedWidth - _contentPadding.Horizontal;
            int iconX = _contentPadding.Left + (iconAreaWidth - _iconSize) / 2;
            int iconY = (_headerHeight - _iconSize) / 2;

            if (_headerIcon != null)
            {
                var iconRect = new Rectangle(iconX, iconY, _iconSize, _iconSize);
                g.DrawImage(_headerIcon, iconRect);
            }

            if (expandRatio > 0.3f && !string.IsNullOrEmpty(_headerText))
            {
                int textX = _headerIcon != null
                    ? iconX + _iconSize + _iconTextSpacing
                    : _contentPadding.Left;

                int alpha = (int)(255 * Math.Min(1f, (expandRatio - 0.3f) / 0.7f));
                using var brush = new SolidBrush(Color.FromArgb(alpha, _headerTextColor));

                var textRect = new RectangleF(textX, 0,
                    Width - textX - _contentPadding.Right - (_showToggleButton && _togglePosition == AzeuTogglePosition.InHeader ? _toggleButtonSize + 12 : 0),
                    _headerHeight);

                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter
                };

                g.DrawString(_headerText, _headerFont, brush, textRect, sf);
            }

            if (_showToggleButton && _togglePosition == AzeuTogglePosition.InHeader)
                DrawToggleButton(g, Width - _toggleButtonSize - 8, (_headerHeight - _toggleButtonSize) / 2);
        }

        private void DrawFooter(Graphics g)
        {
            int footerY = Height - _footerHeight;
            var footerRect = new Rectangle(0, footerY, Width, _footerHeight);

            using (var brush = new SolidBrush(_footerBackColor))
                g.FillRectangle(brush, footerRect);

            using (var pen = new Pen(_footerBorderColor))
                g.DrawLine(pen, 0, footerY, Width, footerY);

            float expandRatio = _animProgress;
            int iconAreaWidth = _collapsedWidth - _contentPadding.Horizontal;
            int iconX = _contentPadding.Left + (iconAreaWidth - _iconSize) / 2;
            int iconY = footerY + (_footerHeight - _iconSize) / 2;

            if (_footerIcon != null)
            {
                var iconRect = new Rectangle(iconX, iconY, _iconSize, _iconSize);
                g.DrawImage(_footerIcon, iconRect);
            }

            if (expandRatio > 0.3f && !string.IsNullOrEmpty(_footerText))
            {
                int textX = _footerIcon != null
                    ? iconX + _iconSize + _iconTextSpacing
                    : _contentPadding.Left;

                int alpha = (int)(255 * Math.Min(1f, (expandRatio - 0.3f) / 0.7f));
                using var brush = new SolidBrush(Color.FromArgb(alpha, _headerTextColor));

                var textRect = new RectangleF(textX, footerY,
                    Width - textX - _contentPadding.Right, _footerHeight);

                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter
                };

                g.DrawString(_footerText, _itemFont ?? Font, brush, textRect, sf);
            }
        }

        private void DrawToggleButton(Graphics g, int btnX, int btnY)
        {
            int btnSize = _toggleButtonSize;
            _toggleButtonBounds = new Rectangle(btnX, btnY, btnSize, btnSize);

            Color bgColor = _isTogglePressed ? _toggleButtonHoverColor :
                           _isToggleHovered ? _toggleButtonHoverColor : _toggleButtonColor;

            using (var path = CreateRoundedRect(_toggleButtonBounds, 6))
            using (var brush = new SolidBrush(bgColor))
                g.FillPath(brush, path);

            // Draw custom icon or default arrow
            if (_toggleButtonIcon != null)
            {
                int iconInset = (btnSize - _iconSize) / 2;
                var iconRect = new Rectangle(btnX + iconInset, btnY + iconInset, _iconSize, _iconSize);
                g.DrawImage(_toggleButtonIcon, iconRect);
            }
            else
            {
                DrawToggleArrow(g, btnX, btnY, btnSize);
            }
        }

        private void DrawToggleButtonOutsideHeader(Graphics g, int contentBottom)
        {
            int btnX, btnY;

            if (_togglePosition == AzeuTogglePosition.BottomCenter)
            {
                btnX = (Width - _toggleButtonSize) / 2;
                btnY = contentBottom - _toggleButtonSize - 8;
            }
            else // TopRight
            {
                btnX = Width - _toggleButtonSize - 8;
                btnY = (_showHeader ? _headerHeight : 0) + 8;
            }

            DrawToggleButton(g, btnX, btnY);
        }

        private void DrawToggleArrow(Graphics g, int btnX, int btnY, int btnSize)
        {
            using var pen = new Pen(_toggleButtonIconColor, 2f);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;

            int cx = btnX + btnSize / 2;
            int cy = btnY + btnSize / 2;
            int arrowSize = 6;

            bool pointLeft =
                (_dockPosition == AzeuPanelDock.Left && _panelState == AzeuPanelState.Expanded) ||
                (_dockPosition == AzeuPanelDock.Right && _panelState == AzeuPanelState.Collapsed);

            if (pointLeft)
            {
                g.DrawLine(pen, cx + arrowSize / 2, cy - arrowSize, cx - arrowSize / 2, cy);
                g.DrawLine(pen, cx - arrowSize / 2, cy, cx + arrowSize / 2, cy + arrowSize);
            }
            else
            {
                g.DrawLine(pen, cx - arrowSize / 2, cy - arrowSize, cx + arrowSize / 2, cy);
                g.DrawLine(pen, cx + arrowSize / 2, cy, cx - arrowSize / 2, cy + arrowSize);
            }
        }

        private void CalculateScrolling(int contentTop, int contentBottom)
        {
            int totalHeight = _contentPadding.Vertical;

            foreach (var item in _items)
            {
                if (!item.Visible) continue;
                if (!IsSubItemVisible(item)) continue;
                totalHeight += GetItemTotalHeight(item);
            }

            int availableHeight = contentBottom - contentTop;
            _maxScrollOffset = Math.Max(0, totalHeight - availableHeight);

            _showScrollbar = _scrollbarVisibility switch
            {
                AzeuScrollbarVisibility.Always => true,
                AzeuScrollbarVisibility.Never => false,
                _ => _maxScrollOffset > 0
            };

            _scrollOffset = Math.Max(0, Math.Min(_scrollOffset, _maxScrollOffset));
        }

        private void DrawMenuItems(Graphics g, int contentTop)
        {
            float expandRatio = _animProgress;
            int y = contentTop + _contentPadding.Top - _scrollOffset;

            int scrollbarSpace = _showScrollbar ? _scrollbarWidth + 8 : 0;
            int availableWidth = Width - _contentPadding.Horizontal - scrollbarSpace;

            foreach (var item in _items)
            {
                if (!item.Visible) continue;
                if (!IsSubItemVisible(item)) continue;

                // Calculate indent for sub-items
                int indent = _subMenuEnabled ? item.IndentLevel * _subMenuIndent : 0;
                int itemX = _contentPadding.Left + indent;
                int itemW = availableWidth - indent;

                if (item.IsSeparator)
                {
                    DrawSeparator(g, item, itemX, y, itemW);
                    y += GetItemTotalHeight(item);
                    continue;
                }

                var itemRect = new Rectangle(itemX, y, itemW, _itemHeight);
                item.Bounds = itemRect;

                if (y + _itemHeight >= contentTop && y <= Height)
                {
                    DrawMenuItem(g, item, itemRect, expandRatio);
                }

                y += _itemHeight + _itemSpacing;
            }
        }

        private void DrawSeparator(Graphics g, AzeuMenuItem item, int x, int y, int width)
        {
            bool isLabeled = _separatorStyle == AzeuSeparatorStyle.LabeledDivider
                          && !string.IsNullOrEmpty(item.SeparatorLabel);

            if (isLabeled)
            {
                // Labeled divider
                int labelY = y + _itemSpacing / 2;
                Font labelFont = _separatorLabelFont ?? _categoryFont ?? new Font(Font.FontFamily, 8f, FontStyle.Bold);
                float expandRatio = _animProgress;

                if (expandRatio > 0.3f)
                {
                    int alpha = (int)(255 * Math.Min(1f, (expandRatio - 0.3f) / 0.7f));
                    using var brush = new SolidBrush(Color.FromArgb(alpha, _separatorLabelColor));

                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Near,
                        LineAlignment = StringAlignment.Center,
                        Trimming = StringTrimming.EllipsisCharacter
                    };

                    var textRect = new RectangleF(x + _separatorMargin, labelY,
                        width - _separatorMargin * 2, 20);

                    g.DrawString(item.SeparatorLabel.ToUpperInvariant(), labelFont, brush, textRect, sf);
                }

                item.Bounds = new Rectangle(x, labelY, width, 24);
                return;
            }

            // Standard separator line
            int sepY = y + _itemSpacing / 2;
            item.Bounds = new Rectangle(x, sepY, width, _separatorThickness);

            if (sepY < 0 || sepY > Height) return;

            using var pen = new Pen(_separatorColor, _separatorThickness);

            pen.DashStyle = _separatorStyle switch
            {
                AzeuSeparatorStyle.Dashed => DashStyle.Dash,
                AzeuSeparatorStyle.Dotted => DashStyle.Dot,
                _ => DashStyle.Solid
            };

            g.DrawLine(pen,
                x + _separatorMargin, sepY,
                x + width - _separatorMargin, sepY);
        }

        private void DrawMenuItem(Graphics g, AzeuMenuItem item, Rectangle rect, float expandRatio)
        {
            // Determine colors
            Color bgColor, textColor, iconColor;
            float opacity = item.Enabled ? 1f : _itemDisabledOpacity;

            if (!item.Enabled)
            {
                bgColor = _itemBackColor;
                textColor = _itemTextDisabledColor;
                iconColor = _itemTextDisabledColor;
            }
            else if (item.IsSelected)
            {
                bgColor = item.BackColorOverride != Color.Empty ? item.BackColorOverride : _itemSelectedColor;
                textColor = item.TextColorOverride != Color.Empty ? item.TextColorOverride : _itemTextSelectedColor;
                iconColor = _itemIconSelectedColor;
            }
            else if (item.IsPressed)
            {
                bgColor = _itemPressedColor;
                textColor = _itemTextHoverColor;
                iconColor = _itemIconHoverColor;
            }
            else if (item.IsHovered || item.HoverProgress > 0)
            {
                // Interpolate hover
                float hp = _itemHoverAnimation ? item.HoverProgress : (item.IsHovered ? 1f : 0f);
                bgColor = InterpolateColor(_itemBackColor, _itemHoverColor, hp);
                textColor = InterpolateColor(_itemTextColor, _itemTextHoverColor, hp);
                iconColor = InterpolateColor(_itemIconColor, _itemIconHoverColor, hp);
            }
            else
            {
                bgColor = item.BackColorOverride != Color.Empty ? item.BackColorOverride : _itemBackColor;
                textColor = item.TextColorOverride != Color.Empty ? item.TextColorOverride : _itemTextColor;
                iconColor = item.IconColorOverride != Color.Empty ? item.IconColorOverride : _itemIconColor;
            }

            // Apply opacity
            if (opacity < 1f)
            {
                bgColor = Color.FromArgb((int)(bgColor.A * opacity), bgColor);
                textColor = Color.FromArgb((int)(textColor.A * opacity), textColor);
                iconColor = Color.FromArgb((int)(iconColor.A * opacity), iconColor);
            }

            // Draw background
            if (bgColor.A > 0)
            {
                int radius = _itemShape switch
                {
                    AzeuMenuItemShape.Rounded => _itemCornerRadius,
                    AzeuMenuItemShape.Pill => rect.Height / 2,
                    _ => 0
                };

                using var path = CreateRoundedRect(rect, radius);
                using var brush = new SolidBrush(bgColor);
                g.FillPath(brush, path);
            }

            // Selection indicator
            if (item.IsSelected && _showSelectionIndicator)
            {
                int indicatorX = _dockPosition == AzeuPanelDock.Left
                    ? rect.X
                    : rect.Right - _selectionIndicatorWidth;

                var indicatorRect = new Rectangle(indicatorX, rect.Y + 4,
                    _selectionIndicatorWidth, rect.Height - 8);

                int iRadius = _selectionIndicatorWidth / 2;
                using var path = CreateRoundedRect(indicatorRect, iRadius);
                using var brush = new SolidBrush(_selectionIndicatorColor);
                g.FillPath(brush, path);
            }

            // Calculate positions
            int iconAreaWidth = _collapsedWidth - _contentPadding.Horizontal;
            int iconX, textStartX;

            if (_iconAlignment == AzeuIconAlignment.Left)
            {
                iconX = rect.X + _itemPadding.Left + (iconAreaWidth - _iconSize) / 2;
                textStartX = rect.X + iconAreaWidth + _iconTextSpacing;
            }
            else
            {
                textStartX = rect.X + _itemPadding.Left;
                iconX = rect.Right - _itemPadding.Right - _iconSize;
            }

            int iconY = rect.Y + (rect.Height - _iconSize) / 2;

            // Draw icon
            if (item.Icon != null)
            {
                var iconRect = new Rectangle(iconX, iconY, _iconSize, _iconSize);
                DrawTintedImage(g, item.Icon, iconRect, iconColor, item.Enabled);
            }

            // Sub-menu expand icon
            if (_subMenuEnabled && item.SubItems.Count > 0 && expandRatio > 0.3f)
            {
                DrawSubMenuChevron(g, item, rect, expandRatio, textColor);
            }

            // Draw text
            if (expandRatio > 0.3f && !string.IsNullOrEmpty(item.Text))
            {
                int alpha = (int)(255 * Math.Min(1f, (expandRatio - 0.3f) / 0.7f));
                Color fadedTextColor = Color.FromArgb(alpha, textColor);
                using var brush = new SolidBrush(fadedTextColor);

                Font itemFont = GetEffectiveItemFont(item);

                int chevronSpace = _subMenuEnabled && item.SubItems.Count > 0 ? 24 : 0;
                int badgeSpace = _showBadges && item.ShowBadge && !string.IsNullOrEmpty(item.Badge) ? 40 : 0;

                int textWidth = _iconAlignment == AzeuIconAlignment.Left
                    ? rect.Right - textStartX - _itemPadding.Right - chevronSpace - badgeSpace
                    : iconX - textStartX - _iconTextSpacing - chevronSpace - badgeSpace;

                var textRect = new RectangleF(textStartX, rect.Y, Math.Max(0, textWidth), rect.Height);
                var sf = new StringFormat
                {
                    Alignment = _itemTextAlignment,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };

                g.DrawString(item.Text, itemFont, brush, textRect, sf);

                // Shortcut text
                if (!string.IsNullOrEmpty(item.ShortcutDisplayText))
                {
                    using var shortcutBrush = new SolidBrush(Color.FromArgb(alpha / 2, textColor));
                    Font shortcutFont = new Font(itemFont.FontFamily, itemFont.Size - 1f, FontStyle.Regular);

                    var shortcutRect = new RectangleF(textStartX, rect.Y,
                        rect.Right - textStartX - _itemPadding.Right - chevronSpace, rect.Height);

                    var shortcutSf = new StringFormat
                    {
                        Alignment = StringAlignment.Far,
                        LineAlignment = StringAlignment.Center,
                        Trimming = StringTrimming.None
                    };

                    g.DrawString(item.ShortcutDisplayText, shortcutFont, shortcutBrush, shortcutRect, shortcutSf);
                    shortcutFont.Dispose();
                }
            }

            // Badge
            if (_showBadges && item.ShowBadge && !string.IsNullOrEmpty(item.Badge))
            {
                DrawBadge(g, item, rect, expandRatio);
            }
        }

        private void DrawSubMenuChevron(Graphics g, AzeuMenuItem item, Rectangle rect, float expandRatio, Color color)
        {
            int chevronX = rect.Right - _itemPadding.Right - 16;
            int chevronY = rect.Y + rect.Height / 2;
            int chevronSize = 4;

            int alpha = (int)(255 * Math.Min(1f, (expandRatio - 0.3f) / 0.7f));
            using var pen = new Pen(Color.FromArgb(alpha, color), 1.5f);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;

            if (item.IsExpanded)
            {
                // Down chevron
                g.DrawLine(pen, chevronX - chevronSize, chevronY - chevronSize / 2,
                    chevronX, chevronY + chevronSize / 2);
                g.DrawLine(pen, chevronX, chevronY + chevronSize / 2,
                    chevronX + chevronSize, chevronY - chevronSize / 2);
            }
            else
            {
                // Right chevron
                g.DrawLine(pen, chevronX - chevronSize / 2, chevronY - chevronSize,
                    chevronX + chevronSize / 2, chevronY);
                g.DrawLine(pen, chevronX + chevronSize / 2, chevronY,
                    chevronX - chevronSize / 2, chevronY + chevronSize);
            }
        }

        private void DrawBadge(Graphics g, AzeuMenuItem item, Rectangle rect, float expandRatio)
        {
            Font bFont = _badgeFont ?? new Font(Font.FontFamily, 7.5f, FontStyle.Bold);
            SizeF badgeTextSize = g.MeasureString(item.Badge, bFont);

            int badgeH = Math.Max(18, (int)badgeTextSize.Height + 4);
            int badgeW = Math.Max(badgeH, (int)badgeTextSize.Width + 10);

            int badgeX, badgeY;

            if (expandRatio > 0.5f)
            {
                // Expanded: show on right side
                int chevronSpace = _subMenuEnabled && item.SubItems.Count > 0 ? 24 : 0;
                badgeX = rect.Right - _itemPadding.Right - badgeW - chevronSpace;
                badgeY = rect.Y + (rect.Height - badgeH) / 2;
            }
            else
            {
                // Collapsed: show on top-right of icon
                int iconAreaWidth = _collapsedWidth - _contentPadding.Horizontal;
                int iconCenterX = rect.X + _itemPadding.Left + iconAreaWidth / 2;
                badgeX = iconCenterX + _iconSize / 2 - 4;
                badgeY = rect.Y + (rect.Height - _iconSize) / 2 - 4;
                badgeW = Math.Max(16, (int)badgeTextSize.Width + 6);
                badgeH = 16;
            }

            var badgeRect = new Rectangle(badgeX, badgeY, badgeW, badgeH);
            using (var path = CreateRoundedRect(badgeRect, badgeH / 2))
            using (var brush = new SolidBrush(_badgeBackColor))
                g.FillPath(brush, path);

            using var textBrush = new SolidBrush(_badgeTextColor);
            var badgeSf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(item.Badge, bFont, textBrush, badgeRect, badgeSf);
        }

        private void DrawRipple(Graphics g)
        {
            if (!_rippleActive || _rippleRadius <= 0) return;

            float alphaFactor = 1f - (_rippleRadius / _rippleMaxRadius);
            int alpha = (int)(_rippleColor.A * alphaFactor);

            if (alpha <= 0) return;

            using var brush = new SolidBrush(Color.FromArgb(alpha, _rippleColor));
            g.FillEllipse(brush,
                _rippleCenter.X - _rippleRadius,
                _rippleCenter.Y - _rippleRadius,
                _rippleRadius * 2,
                _rippleRadius * 2);
        }

        private void DrawScrollbar(Graphics g, int contentTop, int contentBottom)
        {
            int scrollPadding = 4;
            int scrollHeight = contentBottom - contentTop - scrollPadding * 2;

            _scrollbarBounds = new Rectangle(
                Width - _scrollbarWidth - scrollPadding,
                contentTop + scrollPadding,
                _scrollbarWidth,
                scrollHeight);

            // Track
            using (var trackPath = CreateRoundedRect(_scrollbarBounds, _scrollbarWidth / 2))
            using (var trackBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                g.FillPath(trackBrush, trackPath);

            // Thumb
            if (_maxScrollOffset <= 0) return;

            float thumbRatio = (float)scrollHeight / (scrollHeight + _maxScrollOffset);
            int thumbHeight = Math.Max(30, (int)(scrollHeight * thumbRatio));
            int thumbY = _scrollbarBounds.Y + (int)((scrollHeight - thumbHeight) * ((float)_scrollOffset / _maxScrollOffset));

            _scrollThumbBounds = new Rectangle(_scrollbarBounds.X, thumbY, _scrollbarWidth, thumbHeight);

            Color thumbColor = _isScrollbarHovered || _isScrollbarDragging
                ? _scrollbarHoverColor
                : _scrollbarColor;

            using (var thumbPath = CreateRoundedRect(_scrollThumbBounds, _scrollbarWidth / 2))
            using (var thumbBrush = new SolidBrush(thumbColor))
                g.FillPath(thumbBrush, thumbPath);
        }

        private void DrawResizeGrip(Graphics g)
        {
            int gripX = _dockPosition == AzeuPanelDock.Left
                ? Width - RESIZE_GRIP_WIDTH
                : 0;

            using var pen = new Pen(_resizeGripColor, 1);

            int dotSpacing = 8;
            int startY = Height / 2 - 20;

            for (int i = 0; i < 5; i++)
            {
                int dy = startY + i * dotSpacing;
                g.FillEllipse(new SolidBrush(_resizeGripColor),
                    gripX + 1, dy, 2, 2);
            }
        }

        private void DrawTintedImage(Graphics g, Image image, Rectangle rect, Color tint, bool enabled)
        {
            if (!enabled && _disabledIconGrayscale)
            {
                var grayMatrix = new ColorMatrix(new float[][]
                {
                    new float[] { 0.3f, 0.3f, 0.3f, 0, 0 },
                    new float[] { 0.59f, 0.59f, 0.59f, 0, 0 },
                    new float[] { 0.11f, 0.11f, 0.11f, 0, 0 },
                    new float[] { 0, 0, 0, _itemDisabledOpacity, 0 },
                    new float[] { 0, 0, 0, 0, 1 }
                });

                using var attributes = new ImageAttributes();
                attributes.SetColorMatrix(grayMatrix);
                g.DrawImage(image, rect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
            else if (_useIconColorTinting && tint != Color.Empty && tint != Color.Transparent)
            {
                float r = tint.R / 255f;
                float gr = tint.G / 255f;
                float b = tint.B / 255f;
                float a = tint.A / 255f;

                var colorMatrix = new ColorMatrix(new float[][]
                {
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, a, 0 },
                    new float[] { r, gr, b, 0, 1 }
                });

                using var attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix);
                g.DrawImage(image, rect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
            else
            {
                g.DrawImage(image, rect);
            }
        }

        // ══════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════

        private static GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();

            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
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
                _animTimer.Dispose();
                _hoverAnimTimer.Dispose();
                _hoverExpandTimer.Dispose();
                _hoverCollapseTimer.Dispose();
                _rippleTimer.Dispose();
                _tooltip.Dispose();
                _headerFont?.Dispose();
                _badgeFont?.Dispose();
                _separatorLabelFont?.Dispose();
                _categoryFont?.Dispose();
                _itemFont?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}