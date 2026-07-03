using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Forms;
using StudentSiteBuilder.App.Models;
using StudentSiteBuilder.App.Services;

namespace StudentSiteBuilder.App.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private static readonly Dictionary<string, string> SocialLinkLabels = new()
    {
        ["github"] = "GitHub",
        ["linkedin"] = "LinkedIn",
        ["itch"] = "itch.io",
        ["artstation"] = "ArtStation",
        ["behance"] = "Behance",
        ["portfolio"] = "Portfolio",
        ["website"] = "Website",
        ["youtube"] = "YouTube",
        ["instagram"] = "Instagram"
    };

    private static readonly Dictionary<string, string> SocialLinkAliases = new()
    {
        ["github"] = "github",
        ["linkedin"] = "linkedin",
        ["itch"] = "itch",
        ["itchio"] = "itch",
        ["artstation"] = "artstation",
        ["behance"] = "behance",
        ["portfolio"] = "portfolio",
        ["artportfolio"] = "portfolio",
        ["website"] = "website",
        ["youtube"] = "youtube",
        ["instagram"] = "instagram"
    };

    private static readonly List<string> FontChoices =
    [
        "Inter",
        "Arial",
        "Segoe UI",
        "Georgia",
        "Verdana",
        "Trebuchet MS",
        "Courier New"
    ];

    private static readonly List<string> CardStyleChoices =
    [
        "soft",
        "sharp",
        "glass",
        "minimal"
    ];

    private readonly ValidationService _validationService = new();
    private readonly JsonDataService _jsonDataService = new();
    private readonly ProjectDataService _projectDataService = new();
    private readonly WebsiteGeneratorService _websiteGeneratorService = new();
    private readonly TemplateService _templateService = new();
    private readonly AssetManagerService _assetManagerService = new();
    private readonly ReadmeService _readmeService = new();
    private readonly SettingsDataService _settingsDataService = new();
    private readonly PreviewServerService _previewServerService = new();
    private readonly ThemePresetService _themePresetService = new();
    private readonly HashSet<ProjectItem> _newProjects = [];
    private Profile? _profile;
    private SiteSettings? _settings;
    private ProjectItem? _selectedProject;
    private TemplateInfo? _selectedTemplate;
    private string _selectedFolder = "";
    private string _newWebsiteFolder = "";
    private string _statusMessage = "Choose a website folder to begin.";
    private StatusSeverity _statusSeverity = StatusSeverity.Info;
    private bool _isWebsiteValid;
    private string _name = "";
    private string _role = "";
    private string _tagline = "";
    private string _bio = "";
    private string _email = "";
    private string _location = "";
    private string _skillsText = "";
    private string _profileImagePath = "";
    private string _cvPath = "";
    private string _githubUrl = "";
    private string _linkedinUrl = "";
    private string _itchUrl = "";
    private string _artstationUrl = "";
    private string _behanceUrl = "";
    private string _portfolioUrl = "";
    private string _websiteUrl = "";
    private string _youtubeUrl = "";
    private string _instagramUrl = "";
    private string _projectId = "";
    private string _projectTitle = "";
    private string _projectCategory = "";
    private string _projectShortDescription = "";
    private string _projectDescription = "";
    private string _projectTechnologiesText = "";
    private string _projectImagePath = "";
    private bool _projectFeatured;
    private string _settingsTheme = "";
    private bool _settingsShowFeaturedProjects;
    private string _selectedThemePreset = "Clean Resume";
    private string _themeName = "";
    private string _primaryColor = "";
    private string _secondaryColor = "";
    private string _accentColor = "";
    private string _backgroundColor = "";
    private string _surfaceColor = "";
    private string _textColor = "";
    private string _mutedTextColor = "";
    private string _headingFont = "";
    private string _bodyFont = "";
    private string _borderRadius = "";
    private string _cardStyle = "";
    private bool _isCopyingSettingsToFields;
    private bool _isPreviewServerRunning;
    private string _previewServerUrl = "";
    private int _selectedTabIndex;
    private AppTheme _currentAppTheme = AppTheme.Light;

    // Tab order in MainWindow.xaml. Used to switch tabs after a website is created.
    private const int ProfileTabIndex = 4;
    private string _quickStartName = "";
    private string _quickStartRole = "";
    private string _quickStartBio = "";
    private string _quickStartEmail = "";
    private string _quickStartProjectTitle = "";
    private string _quickStartProjectCategory = "";
    private string _quickStartProjectSummary = "";
    private string _quickStartProfileImagePath = "";
    private string _quickStartCvPath = "";
    private int _quickStartStep = 1;
    private bool _quickStartIsComplete;
    private string _quickStartCreatedFolder = "";
    private string _templateSearchText = "";

    private const int QuickStartLastStep = 5;
    private readonly ICollectionView _templateBrowserView;

    public MainViewModel()
    {
        ChooseFolderCommand = new RelayCommand(ChooseFolder);
        ChooseNewWebsiteFolderCommand = new RelayCommand(ChooseNewWebsiteFolder);
        CreateNewWebsiteCommand = new RelayCommand(async () => await CreateNewWebsiteAsync());
        LoadFolderCommand = new RelayCommand(async () => await LoadSelectedFolderAsync());
        SaveProfileCommand = new RelayCommand(async () => await SaveProfileAsync(), () => CanEditProfile);
        SaveSocialLinksCommand = new RelayCommand(async () => await SaveSocialLinksAsync(), () => CanEditSocialLinks);
        AddProjectCommand = new RelayCommand(AddProject, () => CanEditProjects);
        SaveProjectCommand = new RelayCommand(async () => await SaveProjectsAsync(), () => CanEditSelectedProject);
        RemoveProjectCommand = new RelayCommand(async () => await RemoveProjectAsync(), () => CanEditSelectedProject);
        ChooseProfileImageCommand = new RelayCommand(async () => await ChooseProfileImageAsync(), () => CanManageProfileAssets);
        ChooseCvDocumentCommand = new RelayCommand(async () => await ChooseCvDocumentAsync(), () => CanManageProfileAssets);
        ChooseProjectImageCommand = new RelayCommand(async () => await ChooseProjectImageAsync(), () => CanManageProjectAssets);
        AddProjectGalleryImagesCommand = new RelayCommand(async () => await AddProjectGalleryImagesAsync(), () => CanManageProjectAssets);
        RemoveProjectGalleryImageCommand = new RelayCommand(async () => await RemoveProjectGalleryImageAsync(), () => CanManageSelectedGalleryImage);
        MoveGalleryImageUpCommand = new RelayCommand(async () => await MoveGalleryImageAsync(-1), () => CanMoveGalleryImageUp);
        MoveGalleryImageDownCommand = new RelayCommand(async () => await MoveGalleryImageAsync(1), () => CanMoveGalleryImageDown);
        OpenWebsiteFolderCommand = new RelayCommand(OpenWebsiteFolder, () => CanUsePublishTools);
        OpenReadmeCommand = new RelayCommand(OpenReadme, () => CanOpenReadme);
        CreateOrUpdateReadmeCommand = new RelayCommand(async () => await CreateOrUpdateReadmeAsync(), () => CanUsePublishTools);
        SaveSettingsCommand = new RelayCommand(async () => await SaveSettingsAsync(), () => CanEditSettings);
        OpenWebsitePreviewCommand = new RelayCommand(async () => await OpenWebsitePreviewAsync(), () => CanUsePublishTools);
        ShowAboutCommand = new RelayCommand(ShowAbout);
        ApplyThemePresetCommand = new RelayCommand(async () => await ApplySelectedThemePresetAsync(), () => CanEditSettings);
        ResetThemeDefaultsCommand = new RelayCommand(ResetThemeDefaults, () => CanEditSettings);
        QuickStartChooseProfileImageCommand = new RelayCommand(QuickStartChooseProfileImage);
        QuickStartChooseCvCommand = new RelayCommand(QuickStartChooseCv);
        QuickStartNextCommand = new RelayCommand(async () => await QuickStartNextAsync(), () => QuickStartCanGoNext);
        QuickStartBackCommand = new RelayCommand(QuickStartBack, () => QuickStartStep > 1);
        QuickStartSkipProjectCommand = new RelayCommand(async () => await QuickStartSkipProjectAsync());
        QuickStartGetStartedCommand = new RelayCommand(QuickStartGetStarted);
        ResetQuickStartCommand = new RelayCommand(ResetQuickStart);
        OpenLogFolderCommand = new RelayCommand(OpenLogFolder);
        SwitchAppThemeCommand = new RelayCommand<string>(SwitchAppTheme);

        // Apply the saved app theme (defaults to Light). App.xaml merges Light at startup, so this
        // swaps to the user's saved choice if it differs.
        _currentAppTheme = AppSettingsService.LoadAppTheme();
        ThemeManager.Apply(_currentAppTheme);

        // Independent view over the templates so the Template Browser can be filtered without
        // affecting the Quick Start and Create / Open Website dropdowns, which bind to the full list.
        _templateBrowserView = new CollectionViewSource { Source = Templates }.View;
        _templateBrowserView.Filter = MatchesTemplateSearch;
        _templateBrowserView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(TemplateInfo.Category)));

        LoadTemplates();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Releases resources that outlive a single edit, such as the local preview server. Call this
    /// when the main window is closing so the preview port and background listener are freed.
    /// </summary>
    public void ShutDown()
    {
        _previewServerService.Stop();
        IsPreviewServerRunning = false;
    }

    public RelayCommand ChooseFolderCommand { get; }
    public RelayCommand ChooseNewWebsiteFolderCommand { get; }
    public RelayCommand CreateNewWebsiteCommand { get; }
    public RelayCommand LoadFolderCommand { get; }
    public RelayCommand SaveProfileCommand { get; }
    public RelayCommand SaveSocialLinksCommand { get; }
    public RelayCommand AddProjectCommand { get; }
    public RelayCommand SaveProjectCommand { get; }
    public RelayCommand RemoveProjectCommand { get; }
    public RelayCommand ChooseProfileImageCommand { get; }
    public RelayCommand ChooseCvDocumentCommand { get; }
    public RelayCommand ChooseProjectImageCommand { get; }
    public RelayCommand AddProjectGalleryImagesCommand { get; }
    public RelayCommand RemoveProjectGalleryImageCommand { get; }
    public RelayCommand MoveGalleryImageUpCommand { get; }
    public RelayCommand MoveGalleryImageDownCommand { get; }
    public RelayCommand OpenWebsiteFolderCommand { get; }
    public RelayCommand OpenReadmeCommand { get; }
    public RelayCommand CreateOrUpdateReadmeCommand { get; }
    public RelayCommand SaveSettingsCommand { get; }
    public RelayCommand OpenWebsitePreviewCommand { get; }
    public RelayCommand ShowAboutCommand { get; }
    public RelayCommand ApplyThemePresetCommand { get; }
    public RelayCommand ResetThemeDefaultsCommand { get; }
    public RelayCommand QuickStartChooseProfileImageCommand { get; }
    public RelayCommand QuickStartChooseCvCommand { get; }
    public RelayCommand QuickStartNextCommand { get; }
    public RelayCommand QuickStartBackCommand { get; }
    public RelayCommand QuickStartSkipProjectCommand { get; }
    public RelayCommand QuickStartGetStartedCommand { get; }
    public RelayCommand ResetQuickStartCommand { get; }
    public RelayCommand OpenLogFolderCommand { get; }
    public RelayCommand<string> SwitchAppThemeCommand { get; }
    public ObservableCollection<ProjectItem> Projects { get; } = [];
    public ObservableCollection<PublishChecklistItem> PublishChecklistItems { get; } = [];
    public ObservableCollection<string> ProjectGalleryImages { get; } = [];
    public ObservableCollection<TemplateInfo> Templates { get; } = [];

    /// <summary>Filtered, category-sorted view of templates for the Template Browser list.</summary>
    public ICollectionView TemplateBrowserView => _templateBrowserView;

    /// <summary>Free-text filter applied to the Template Browser (matches name and category).</summary>
    public string TemplateSearchText
    {
        get => _templateSearchText;
        set
        {
            if (SetField(ref _templateSearchText, value))
            {
                _templateBrowserView.Refresh();
            }
        }
    }

    private bool MatchesTemplateSearch(object item)
    {
        if (string.IsNullOrWhiteSpace(_templateSearchText))
        {
            return true;
        }

        if (item is not TemplateInfo template)
        {
            return false;
        }

        string query = _templateSearchText.Trim();
        return template.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || template.Category.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    public IReadOnlyList<string> ThemePresetNames => _themePresetService.PresetNames;
    public IReadOnlyList<string> FontOptions { get; } = FontChoices;
    public IReadOnlyList<string> CardStyleOptions { get; } = CardStyleChoices;

    public string SelectedFolder
    {
        get => _selectedFolder;
        set
        {
            if (SetField(ref _selectedFolder, value))
            {
                _previewServerService.Stop();
                IsPreviewServerRunning = false;
                OnPropertyChanged(nameof(SelectedFolderDisplay));
                OnPropertyChanged(nameof(ReusableTemplateDisplay));
                OnPropertyChanged(nameof(IsReusableTemplate));
                OnPropertyChanged(nameof(FolderValidityDisplay));
            }
        }
    }

    public string NewWebsiteFolder
    {
        get => _newWebsiteFolder;
        set
        {
            if (SetField(ref _newWebsiteFolder, value))
            {
                OnPropertyChanged(nameof(QuickStartCanGoNext));
                QuickStartNextCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            // A plain status assignment is informational. Errors, successes, and warnings are set
            // through SetStatus/ReportError, which update the severity.
            _statusSeverity = StatusSeverity.Info;
            SetField(ref _statusMessage, value);
            OnPropertyChanged(nameof(StatusSeverity));
            OnPropertyChanged(nameof(StatusBrush));
        }
    }

    public StatusSeverity StatusSeverity => _statusSeverity;

    /// <summary>Foreground colour for the status message, based on its severity.</summary>
    public string StatusBrush => _statusSeverity switch
    {
        StatusSeverity.Success => "#1F8A4C",
        StatusSeverity.Warning => "#A15C00",
        StatusSeverity.Error => "#C0392B",
        _ => "#3157D5"
    };

    /// <summary>Sets the status message and its severity together so the status bar can colour it.</summary>
    private void SetStatus(string message, StatusSeverity severity)
    {
        _statusSeverity = severity;
        if (!SetField(ref _statusMessage, message, nameof(StatusMessage)))
        {
            OnPropertyChanged(nameof(StatusMessage));
        }

        OnPropertyChanged(nameof(StatusSeverity));
        OnPropertyChanged(nameof(StatusBrush));
    }

    public bool IsWebsiteValid
    {
        get => _isWebsiteValid;
        set
        {
            if (SetField(ref _isWebsiteValid, value))
            {
                OnPropertyChanged(nameof(CanEditProfile));
                OnPropertyChanged(nameof(CanEditSocialLinks));
                OnPropertyChanged(nameof(ProfileValidationMessage));
                SaveProfileCommand.RaiseCanExecuteChanged();
                SaveSocialLinksCommand.RaiseCanExecuteChanged();
                UpdateAssetCommandStates();
                UpdateProjectCommandStates();
                UpdatePublishCommandStates();
                UpdateSettingsCommandStates();
                OnPropertyChanged(nameof(FolderValidityDisplay));
                OnPropertyChanged(nameof(SelectedFolderDisplay));
                OnPropertyChanged(nameof(ReusableTemplateDisplay));
                OnPropertyChanged(nameof(IsReusableTemplate));
            }
        }
    }

    public bool CanEditProfile => IsWebsiteValid && Directory.Exists(SelectedFolder) && _profile is not null;
    public bool CanEditSocialLinks => CanEditProfile;
    public bool CanEditProjects => IsWebsiteValid && Directory.Exists(SelectedFolder);
    public bool CanEditSelectedProject => CanEditProjects && SelectedProject is not null;
    public bool CanManageProfileAssets => CanEditProfile;
    public bool CanManageProjectAssets => CanEditSelectedProject;
    public bool CanUsePublishTools => IsWebsiteValid && Directory.Exists(SelectedFolder);
    public bool CanOpenReadme => CanUsePublishTools && File.Exists(_readmeService.GetReadmePath(SelectedFolder));
    public bool CanEditSettings => IsWebsiteValid && Directory.Exists(SelectedFolder) && _settings is not null;
    public bool IsReusableTemplate => IsReusableTemplateSelected();
    public string SelectedFolderDisplay => string.IsNullOrWhiteSpace(SelectedFolder) ? "No website selected yet." : SelectedFolder;
    public string FolderValidityDisplay => IsWebsiteValid ? "Valid StudentSiteBuilder website" : "No valid website loaded";
    public string ReusableTemplateDisplay => IsReusableTemplate ? "Reusable template: Yes" : "Reusable template: No";
    public string CurrentTemplateDisplay => SelectedTemplate is null
        ? "Template: none selected"
        : $"Template: {SelectedTemplate.Name}";
    public string SelectedTemplateDescription => SelectedTemplate is null
        ? "No template selected."
        : $"{SelectedTemplate.Description} Category: {SelectedTemplate.Category}. Version: {SelectedTemplate.Version}.";
    public string SelectedTemplateSupport => SelectedTemplate is null
        ? ""
        : SelectedTemplate.SupportSummary;
    public string SelectedTemplateFolderDisplay => SelectedTemplate is null
        ? "No template folder selected."
        : $"Folder: {SelectedTemplate.FolderName} | Template ID: {SelectedTemplate.Id}";
    public string SelectedTemplateValidationDisplay => SelectedTemplate is null
        ? "Choose a template to see whether it is ready."
        : $"{SelectedTemplate.ReadinessSummary}. {SelectedTemplate.ValidationMessage}";
    public bool SelectedTemplateHasPreview =>
        SelectedTemplate is not null && !string.IsNullOrWhiteSpace(SelectedTemplate.PreviewImagePath);
    public string SelectedTemplatePreviewDisplay => SelectedTemplate is null
        ? "No preview selected."
        : string.IsNullOrWhiteSpace(SelectedTemplate.PreviewImagePath)
            ? "No preview image is available, so the app is showing the template details instead."
            : $"Preview image: {SelectedTemplate.PreviewImagePath}";

    public TemplateInfo? SelectedTemplate
    {
        get => _selectedTemplate;
        set
        {
            if (SetField(ref _selectedTemplate, value))
            {
                OnPropertyChanged(nameof(CurrentTemplateDisplay));
                OnPropertyChanged(nameof(SelectedTemplateDescription));
                OnPropertyChanged(nameof(SelectedTemplateSupport));
                OnPropertyChanged(nameof(SelectedTemplateFolderDisplay));
                OnPropertyChanged(nameof(SelectedTemplateValidationDisplay));
                OnPropertyChanged(nameof(SelectedTemplateHasPreview));
                OnPropertyChanged(nameof(SelectedTemplatePreviewDisplay));
                OnPropertyChanged(nameof(QuickStartCanGoNext));
                QuickStartNextCommand.RaiseCanExecuteChanged();
                SyncThemePresetToTemplate(value);
            }
        }
    }

    public ProjectItem? SelectedProject
    {
        get => _selectedProject;
        set
        {
            if (SetField(ref _selectedProject, value))
            {
                CopyProjectToFields(value);
                OnPropertyChanged(nameof(CanEditSelectedProject));
                OnPropertyChanged(nameof(CanManageProjectAssets));
                OnPropertyChanged(nameof(HasSelectedProject));
                SaveProjectCommand.RaiseCanExecuteChanged();
                RemoveProjectCommand.RaiseCanExecuteChanged();
                ChooseProjectImageCommand.RaiseCanExecuteChanged();
                UpdateGalleryCommandStates();
            }
        }
    }

    public bool HasSelectedProject => SelectedProject is not null;

    /// <summary>Index of the currently selected tab, so the app can switch tabs from the view model.</summary>
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetField(ref _selectedTabIndex, value);
    }

    /// <summary>Non-blocking inline validation message for the Profile tab; empty when all is well.</summary>
    public string ProfileValidationMessage
    {
        get
        {
            if (!CanEditProfile)
            {
                return "";
            }

            List<string> issues = [];
            if (string.IsNullOrWhiteSpace(Name))
            {
                issues.Add("Name is empty.");
            }

            if (!string.IsNullOrWhiteSpace(Email) && !IsLikelyEmail(Email))
            {
                issues.Add("Email does not look like a valid address.");
            }

            return issues.Count == 0 ? "" : "Warning: " + string.Join(" ", issues);
        }
    }

    public bool IsPreviewServerRunning
    {
        get => _isPreviewServerRunning;
        set
        {
            if (SetField(ref _isPreviewServerRunning, value))
            {
                OnPropertyChanged(nameof(PreviewServerStatusDisplay));
                OnPropertyChanged(nameof(PreviewServerStatusBrush));
            }
        }
    }

    public string PreviewServerUrl
    {
        get => _previewServerUrl;
        set => SetField(ref _previewServerUrl, value);
    }

    public string PreviewServerStatusDisplay => IsPreviewServerRunning
        ? $"Preview: Running on {PreviewServerUrl}"
        : "Preview: Stopped";

    /// <summary>Green when the preview server is running, muted grey when stopped.</summary>
    public string PreviewServerStatusBrush => IsPreviewServerRunning ? "#4ADE80" : "#8894AB";

    private string? _selectedGalleryImage;

    public string? SelectedGalleryImage
    {
        get => _selectedGalleryImage;
        set
        {
            if (SetField(ref _selectedGalleryImage, value))
            {
                UpdateGalleryCommandStates();
            }
        }
    }

    public bool CanManageSelectedGalleryImage => CanManageProjectAssets && SelectedGalleryImage is not null;
    public bool CanMoveGalleryImageUp => CanManageSelectedGalleryImage && ProjectGalleryImages.IndexOf(SelectedGalleryImage!) > 0;
    public bool CanMoveGalleryImageDown
    {
        get
        {
            if (!CanManageSelectedGalleryImage)
            {
                return false;
            }

            int index = ProjectGalleryImages.IndexOf(SelectedGalleryImage!);
            return index >= 0 && index < ProjectGalleryImages.Count - 1;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (SetField(ref _name, value))
            {
                OnPropertyChanged(nameof(ProfileValidationMessage));
            }
        }
    }

    public string Role
    {
        get => _role;
        set => SetField(ref _role, value);
    }

    public string Tagline
    {
        get => _tagline;
        set => SetField(ref _tagline, value);
    }

    public string Bio
    {
        get => _bio;
        set => SetField(ref _bio, value);
    }

    public string Email
    {
        get => _email;
        set
        {
            if (SetField(ref _email, value))
            {
                OnPropertyChanged(nameof(ProfileValidationMessage));
            }
        }
    }

    public string Location
    {
        get => _location;
        set => SetField(ref _location, value);
    }

    public string SkillsText
    {
        get => _skillsText;
        set => SetField(ref _skillsText, value);
    }

    public string ProfileImagePath
    {
        get => _profileImagePath;
        set => SetField(ref _profileImagePath, value);
    }

    public string CvPath
    {
        get => _cvPath;
        set => SetField(ref _cvPath, value);
    }

    public string GitHubUrl
    {
        get => _githubUrl;
        set => SetField(ref _githubUrl, value);
    }

    public string LinkedInUrl
    {
        get => _linkedinUrl;
        set => SetField(ref _linkedinUrl, value);
    }

    public string ItchUrl
    {
        get => _itchUrl;
        set => SetField(ref _itchUrl, value);
    }

    public string ArtStationUrl
    {
        get => _artstationUrl;
        set => SetField(ref _artstationUrl, value);
    }

    public string BehanceUrl
    {
        get => _behanceUrl;
        set => SetField(ref _behanceUrl, value);
    }

    public string PortfolioUrl
    {
        get => _portfolioUrl;
        set => SetField(ref _portfolioUrl, value);
    }

    public string WebsiteUrl
    {
        get => _websiteUrl;
        set => SetField(ref _websiteUrl, value);
    }

    public string YouTubeUrl
    {
        get => _youtubeUrl;
        set => SetField(ref _youtubeUrl, value);
    }

    public string InstagramUrl
    {
        get => _instagramUrl;
        set => SetField(ref _instagramUrl, value);
    }

    public string ProjectId
    {
        get => _projectId;
        set => SetField(ref _projectId, value);
    }

    public string ProjectTitle
    {
        get => _projectTitle;
        set => SetField(ref _projectTitle, value);
    }

    public string ProjectCategory
    {
        get => _projectCategory;
        set => SetField(ref _projectCategory, value);
    }

    public string ProjectShortDescription
    {
        get => _projectShortDescription;
        set => SetField(ref _projectShortDescription, value);
    }

    public string ProjectDescription
    {
        get => _projectDescription;
        set => SetField(ref _projectDescription, value);
    }

    public string ProjectTechnologiesText
    {
        get => _projectTechnologiesText;
        set => SetField(ref _projectTechnologiesText, value);
    }

    public string ProjectImagePath
    {
        get => _projectImagePath;
        set => SetField(ref _projectImagePath, value);
    }

    public bool ProjectFeatured
    {
        get => _projectFeatured;
        set => SetField(ref _projectFeatured, value);
    }

    public string SettingsTheme
    {
        get => _settingsTheme;
        set => SetField(ref _settingsTheme, value);
    }

    public bool SettingsShowFeaturedProjects
    {
        get => _settingsShowFeaturedProjects;
        set => SetField(ref _settingsShowFeaturedProjects, value);
    }

    public string SelectedThemePreset
    {
        get => _selectedThemePreset;
        set
        {
            if (SetField(ref _selectedThemePreset, value)
                && !_isCopyingSettingsToFields
                && CanEditSettings
                && _themePresetService.TryGetPreset(value, out ThemePreset? preset)
                && preset is not null)
            {
                ApplyThemePreset(preset);
                StatusMessage = $"{preset.ThemeName} preset selected in the app. Click Apply Preset to save it now, or Save Settings to write manual edits to {_validationService.GetSettingsPath(SelectedFolder)}.";
            }
        }
    }

    public string ThemeName
    {
        get => _themeName;
        set => SetField(ref _themeName, value);
    }

    public string PrimaryColor
    {
        get => _primaryColor;
        set => SetField(ref _primaryColor, value);
    }

    public string SecondaryColor
    {
        get => _secondaryColor;
        set => SetField(ref _secondaryColor, value);
    }

    public string AccentColor
    {
        get => _accentColor;
        set => SetField(ref _accentColor, value);
    }

    public string BackgroundColor
    {
        get => _backgroundColor;
        set => SetField(ref _backgroundColor, value);
    }

    public string SurfaceColor
    {
        get => _surfaceColor;
        set => SetField(ref _surfaceColor, value);
    }

    public string TextColor
    {
        get => _textColor;
        set => SetField(ref _textColor, value);
    }

    public string MutedTextColor
    {
        get => _mutedTextColor;
        set => SetField(ref _mutedTextColor, value);
    }

    public string HeadingFont
    {
        get => _headingFont;
        set => SetField(ref _headingFont, value);
    }

    public string BodyFont
    {
        get => _bodyFont;
        set => SetField(ref _bodyFont, value);
    }

    public string BorderRadius
    {
        get => _borderRadius;
        set => SetField(ref _borderRadius, value);
    }

    public string CardStyle
    {
        get => _cardStyle;
        set => SetField(ref _cardStyle, value);
    }

    public string QuickStartName
    {
        get => _quickStartName;
        set
        {
            if (SetField(ref _quickStartName, value))
            {
                OnPropertyChanged(nameof(QuickStartCanGoNext));
                QuickStartNextCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string QuickStartRole
    {
        get => _quickStartRole;
        set => SetField(ref _quickStartRole, value);
    }

    public string QuickStartBio
    {
        get => _quickStartBio;
        set => SetField(ref _quickStartBio, value);
    }

    public string QuickStartEmail
    {
        get => _quickStartEmail;
        set => SetField(ref _quickStartEmail, value);
    }

    public string QuickStartProjectTitle
    {
        get => _quickStartProjectTitle;
        set => SetField(ref _quickStartProjectTitle, value);
    }

    public string QuickStartProjectCategory
    {
        get => _quickStartProjectCategory;
        set => SetField(ref _quickStartProjectCategory, value);
    }

    public string QuickStartProjectSummary
    {
        get => _quickStartProjectSummary;
        set => SetField(ref _quickStartProjectSummary, value);
    }

    public string QuickStartProfileImagePath
    {
        get => _quickStartProfileImagePath;
        set => SetField(ref _quickStartProfileImagePath, value);
    }

    public string QuickStartCvPath
    {
        get => _quickStartCvPath;
        set => SetField(ref _quickStartCvPath, value);
    }

    /// <summary>Current step of the Quick Start wizard (1 to 5).</summary>
    public int QuickStartStep
    {
        get => _quickStartStep;
        private set
        {
            if (SetField(ref _quickStartStep, value))
            {
                OnPropertyChanged(nameof(QuickStartStepTitle));
                OnPropertyChanged(nameof(QuickStartStepIndicator));
                OnPropertyChanged(nameof(QuickStartCanGoNext));
                OnPropertyChanged(nameof(QuickStartNextButtonText));
                OnPropertyChanged(nameof(QuickStartIsProjectStep));
                QuickStartNextCommand.RaiseCanExecuteChanged();
                QuickStartBackCommand.RaiseCanExecuteChanged();
            }
        }
    }

    /// <summary>True once the wizard has created the website (shows the completion panel).</summary>
    public bool QuickStartIsComplete
    {
        get => _quickStartIsComplete;
        private set
        {
            if (SetField(ref _quickStartIsComplete, value))
            {
                OnPropertyChanged(nameof(QuickStartWizardVisible));
            }
        }
    }

    /// <summary>Inverse of <see cref="QuickStartIsComplete"/>, for showing the wizard steps and nav.</summary>
    public bool QuickStartWizardVisible => !QuickStartIsComplete;

    /// <summary>Folder the wizard created, shown on the completion panel.</summary>
    public string QuickStartCreatedFolder
    {
        get => _quickStartCreatedFolder;
        private set => SetField(ref _quickStartCreatedFolder, value);
    }

    /// <summary>Title of the current wizard step.</summary>
    public string QuickStartStepTitle => QuickStartStep switch
    {
        1 => "Choose a Template",
        2 => "Choose a Destination",
        3 => "Your Profile",
        4 => "Theme and Style",
        5 => "First Project (Optional)",
        _ => ""
    };

    /// <summary>"Step X of 5" indicator text.</summary>
    public string QuickStartStepIndicator => $"Step {QuickStartStep} of {QuickStartLastStep}";

    /// <summary>Text on the Next button, which becomes "Create Site" on the final step.</summary>
    public string QuickStartNextButtonText => QuickStartStep >= QuickStartLastStep ? "Create Site" : "Next";

    /// <summary>True on the optional first-project step, where the Skip button is shown.</summary>
    public bool QuickStartIsProjectStep => QuickStartStep == QuickStartLastStep;

    /// <summary>Whether the wizard may advance from the current step.</summary>
    public bool QuickStartCanGoNext => QuickStartStep switch
    {
        1 => SelectedTemplate is not null,
        2 => !string.IsNullOrWhiteSpace(NewWebsiteFolder),
        3 => !string.IsNullOrWhiteSpace(QuickStartName),
        _ => true
    };

    private void ChooseFolder()
    {
        using FolderBrowserDialog dialog = new()
        {
            Description = "Choose a StudentSiteBuilder website folder",
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(SelectedFolder) ? SelectedFolder : ""
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            SelectedFolder = dialog.SelectedPath;
            _ = LoadSelectedFolderAsync();
        }
    }

    private void LoadTemplates()
    {
        Templates.Clear();
        foreach (TemplateInfo template in _templateService.GetTemplates())
        {
            Templates.Add(template);
        }

        SelectedTemplate = Templates.FirstOrDefault(template => template.Id.Equals("default-portfolio", StringComparison.OrdinalIgnoreCase))
            ?? Templates.FirstOrDefault();
    }

    /// <summary>
    /// Updates the displayed theme preset to the one the selected template recommends. Does not save;
    /// the user can still change the preset afterwards.
    /// </summary>
    private void SyncThemePresetToTemplate(TemplateInfo? template)
    {
        if (template is null || string.IsNullOrWhiteSpace(template.DefaultThemePreset))
        {
            return;
        }

        if (_themePresetService.TryGetPreset(template.DefaultThemePreset, out _)
            && !string.Equals(SelectedThemePreset, template.DefaultThemePreset, StringComparison.OrdinalIgnoreCase))
        {
            SelectedThemePreset = template.DefaultThemePreset;
        }
    }

    private void ChooseNewWebsiteFolder()
    {
        using FolderBrowserDialog dialog = new()
        {
            Description = "Choose where to create the new website",
            UseDescriptionForTitle = true,
            SelectedPath = Directory.Exists(NewWebsiteFolder) ? NewWebsiteFolder : ""
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            NewWebsiteFolder = dialog.SelectedPath;
        }
    }

    private async Task CreateNewWebsiteAsync()
    {
        bool shouldOverwrite = false;

        try
        {
            if (SelectedTemplate is null)
            {
                StatusMessage = "Choose a website template before creating a website.";
                return;
            }

            if (!SelectedTemplate.IsValid)
            {
                StatusMessage = $"The template '{SelectedTemplate.Name}' is missing required files and cannot be used yet. {SelectedTemplate.ValidationMessage}";
                return;
            }

            if (_websiteGeneratorService.DestinationHasFiles(NewWebsiteFolder))
            {
                System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
                    "The destination folder is not empty. Existing files may be overwritten. Do you want to continue?",
                    "Confirm Copy",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result != System.Windows.MessageBoxResult.Yes)
                {
                    SetStatus("Create New Website was cancelled.", StatusSeverity.Warning);
                    return;
                }

                shouldOverwrite = true;
            }

            WebsiteGenerationResult createResult = await _websiteGeneratorService.CreateWebsite(NewWebsiteFolder, SelectedTemplate.FolderPath, shouldOverwrite);
            if (!createResult.Success)
            {
                StatusMessage = createResult.Message;
                return;
            }

            SelectedFolder = createResult.DestinationFolder;
            await LoadSelectedFolderAsync();

            if (IsWebsiteValid)
            {
                SelectedTabIndex = ProfileTabIndex;
                SetStatus($"New {SelectedTemplate.Name} website created and loaded: {SelectedFolder}", StatusSeverity.Success);
            }
            else
            {
                SetStatus("Website files were copied, but the new folder did not pass validation.", StatusSeverity.Warning);
            }
        }
        catch (Exception ex)
        {
            Logger.Error("Could not create the website.", ex);
            StatusMessage = $"Could not create the website: {ex.Message}";
        }
    }

    private void QuickStartChooseProfileImage()
    {
        string? sourceFile = ChooseFile("Choose profile image", "Image files (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp");
        if (sourceFile is not null)
        {
            QuickStartProfileImagePath = sourceFile;
            StatusMessage = $"Quick Start profile image selected: {sourceFile}";
        }
    }

    private void QuickStartChooseCv()
    {
        string? sourceFile = ChooseFile("Choose CV or document", "Document files (*.pdf;*.txt)|*.pdf;*.txt");
        if (sourceFile is not null)
        {
            QuickStartCvPath = sourceFile;
            StatusMessage = $"Quick Start CV/document selected: {sourceFile}";
        }
    }

    private async Task QuickStartNextAsync()
    {
        if (!QuickStartCanGoNext)
        {
            return;
        }

        if (QuickStartStep < QuickStartLastStep)
        {
            QuickStartStep++;
            return;
        }

        await QuickStartCreateWebsiteAsync();
    }

    private void QuickStartBack()
    {
        if (QuickStartStep > 1)
        {
            QuickStartStep--;
        }
    }

    private async Task QuickStartSkipProjectAsync()
    {
        // Skipping the optional project step clears any project fields, then creates the site.
        QuickStartProjectTitle = "";
        QuickStartProjectCategory = "";
        QuickStartProjectSummary = "";
        await QuickStartCreateWebsiteAsync();
    }

    private void QuickStartGetStarted()
    {
        // Close the completion panel and take the user to the loaded website's Profile tab.
        QuickStartIsComplete = false;
        QuickStartStep = 1;
        if (IsWebsiteValid)
        {
            SelectedTabIndex = ProfileTabIndex;
        }
    }

    private void ResetQuickStart()
    {
        QuickStartName = "";
        QuickStartRole = "";
        QuickStartBio = "";
        QuickStartEmail = "";
        QuickStartProjectTitle = "";
        QuickStartProjectCategory = "";
        QuickStartProjectSummary = "";
        QuickStartProfileImagePath = "";
        QuickStartCvPath = "";
        NewWebsiteFolder = "";
        QuickStartCreatedFolder = "";
        QuickStartIsComplete = false;
        QuickStartStep = 1;
        StatusMessage = "Quick Start reset. Choose a template to begin again.";
    }

    private async Task QuickStartCreateWebsiteAsync()
    {
        if (SelectedTemplate is null)
        {
            StatusMessage = "Quick Start needs a template before it can create a website.";
            return;
        }

        if (!SelectedTemplate.IsValid)
        {
            StatusMessage = $"Quick Start cannot use '{SelectedTemplate.Name}' yet because the template is missing required files. {SelectedTemplate.ValidationMessage}";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewWebsiteFolder))
        {
            StatusMessage = "Quick Start needs a destination folder before it can create a website.";
            return;
        }

        if (string.IsNullOrWhiteSpace(QuickStartName))
        {
            StatusMessage = "Enter the student's name before creating the Quick Start website.";
            return;
        }

        bool shouldOverwrite = false;
        if (_websiteGeneratorService.DestinationHasFiles(NewWebsiteFolder))
        {
            System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
                "The Quick Start destination folder is not empty. Existing files may be overwritten. Do you want to continue?",
                "Confirm Quick Start Website",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result != System.Windows.MessageBoxResult.Yes)
            {
                SetStatus("Quick Start website creation was cancelled.", StatusSeverity.Warning);
                return;
            }

            shouldOverwrite = true;
        }

        WebsiteGenerationResult createResult = await _websiteGeneratorService.CreateWebsite(NewWebsiteFolder, SelectedTemplate.FolderPath, shouldOverwrite);
        if (!createResult.Success)
        {
            StatusMessage = createResult.Message;
            return;
        }

        string generatedFolder = createResult.DestinationFolder;
        try
        {
            string profilePath = _validationService.GetProfilePath(generatedFolder);
            Profile profile = await _jsonDataService.LoadProfileAsync(profilePath);
            profile.Name = QuickStartName.Trim();
            profile.Role = QuickStartRole.Trim();
            profile.Headline = string.IsNullOrWhiteSpace(QuickStartRole) ? profile.Headline : QuickStartRole.Trim();
            profile.ShortBio = QuickStartBio.Trim();
            profile.Bio = QuickStartBio.Trim();
            profile.Email = QuickStartEmail.Trim();

            string profileAssetMessage = "";
            if (!string.IsNullOrWhiteSpace(QuickStartProfileImagePath))
            {
                string relativePath = _assetManagerService.GetProfileImageRelativePath(QuickStartProfileImagePath);
                AssetCopyResult imageResult = await _assetManagerService.CopyImage(generatedFolder, QuickStartProfileImagePath, relativePath, overwrite: true);
                if (!imageResult.Success)
                {
                    StatusMessage = imageResult.Message;
                    return;
                }

                profile.Image = imageResult.RelativePath;
                profileAssetMessage = $" Profile image copied to {imageResult.DestinationPath}.";
            }

            string cvAssetMessage = "";
            if (!string.IsNullOrWhiteSpace(QuickStartCvPath))
            {
                string relativePath = _assetManagerService.GetCvRelativePath(QuickStartCvPath);
                AssetCopyResult cvResult = await _assetManagerService.CopyDocument(generatedFolder, QuickStartCvPath, relativePath, overwrite: true);
                if (!cvResult.Success)
                {
                    StatusMessage = cvResult.Message;
                    return;
                }

                profile.Cv = cvResult.RelativePath;
                cvAssetMessage = $" CV/document copied to {cvResult.DestinationPath}.";
            }

            await _jsonDataService.SaveProfileAsync(profilePath, profile);

            string settingsPath = _validationService.GetSettingsPath(generatedFolder);
            SiteSettings settings = await _settingsDataService.LoadSettingsAsync(settingsPath);
            ThemePreset preset = _themePresetService.TryGetPreset(SelectedThemePreset, out ThemePreset? selectedPreset) && selectedPreset is not null
                ? selectedPreset
                : _themePresetService.DefaultPreset;
            CopyPresetToSettings(settings, preset);
            await _settingsDataService.SaveSettingsAsync(settingsPath, settings);

            string projectMessage = "";
            if (!string.IsNullOrWhiteSpace(QuickStartProjectTitle))
            {
                string projectsPath = _validationService.GetProjectsPath(generatedFolder);
                List<ProjectItem> projects = await _projectDataService.LoadProjectsAsync(projectsPath);
                string projectId = CreateUniqueProjectIdForList(projects, GenerateSafeProjectId(QuickStartProjectTitle));
                ProjectItem project = new()
                {
                    Id = projectId,
                    Title = QuickStartProjectTitle.Trim(),
                    Category = string.IsNullOrWhiteSpace(QuickStartProjectCategory) ? "General" : QuickStartProjectCategory.Trim(),
                    ShortDescription = QuickStartProjectSummary.Trim(),
                    Summary = QuickStartProjectSummary.Trim(),
                    Description = QuickStartProjectSummary.Trim(),
                    Technologies = [],
                    Skills = [],
                    Featured = true,
                    AccentColor = preset.AccentColor,
                    Image = "",
                    Images = [],
                    Links = []
                };
                projects.Add(project);
                await _projectDataService.SaveProjectsAsync(projectsPath, projects);
                projectMessage = $" First project saved to {projectsPath}.";
            }

            SelectedFolder = generatedFolder;
            await LoadSelectedFolderAsync();
            QuickStartCreatedFolder = generatedFolder;
            QuickStartIsComplete = true;

            SetStatus($"Quick Start website created from {SelectedTemplate.Name}: {generatedFolder}. Profile saved to {profilePath}. Theme preset {preset.ThemeName} saved to {settingsPath}.{projectMessage}{profileAssetMessage}{cvAssetMessage}", StatusSeverity.Success);
        }
        catch (Exception ex)
        {
            ReportError($"Quick Start could not finish setting up the generated website at {generatedFolder}.", ex);
        }
    }

    private async Task LoadSelectedFolderAsync()
    {
        IsWebsiteValid = _validationService.IsValidWebsiteFolder(SelectedFolder);

        if (!IsWebsiteValid)
        {
            _profile = null;
            ClearProfileFields();
            ClearProjects();
            ClearSettingsFields();
            RefreshPublishChecklist();
            UpdatePublishCommandStates();
            StatusMessage = "Invalid website folder. Required files were not found.";
            return;
        }

        try
        {
            string profilePath = _validationService.GetProfilePath(SelectedFolder);
            _profile = await _jsonDataService.LoadProfileAsync(profilePath);
            CopyProfileToFields(_profile);
            await LoadProjectsAsync();
            bool settingsLoaded = await LoadSettingsAsync();
            RefreshPublishChecklist();
            if (settingsLoaded)
            {
                StatusMessage = IsReusableTemplateSelected()
                    ? "Reusable template loaded for testing. Create a new website copy before editing student content."
                    : "Valid StudentSiteBuilder website loaded.";

                if (!_validationService.SupportsCurrentThemeBuilder(SelectedFolder))
                {
                    StatusMessage += " This website may need to be regenerated or updated to support the latest theme builder.";
                }
            }
        }
        catch (Exception ex)
        {
            _profile = null;
            ClearProfileFields();
            ClearProjects();
            ClearSettingsFields();
            IsWebsiteValid = false;
            RefreshPublishChecklist();
            UpdatePublishCommandStates();
            ReportError("The website data could not be read. A required JSON file may be missing or incorrectly formatted.", ex);
        }
    }

    private async Task<bool> LoadSettingsAsync()
    {
        try
        {
            string settingsPath = _validationService.GetSettingsPath(SelectedFolder);
            if (!File.Exists(settingsPath))
            {
                ClearSettingsFields();
                StatusMessage = "settings.json was not found in assets/data/.";
                return false;
            }

            _settings = await _settingsDataService.LoadSettingsAsync(settingsPath);
            CopySettingsToFields(_settings);
            return true;
        }
        catch (Exception ex)
        {
            ClearSettingsFields();
            ReportError("Settings could not be read. The settings.json file may be missing or incorrectly formatted.", ex);
            return false;
        }
    }

    private async Task SaveSettingsAsync()
    {
        if (!CanEditSettings || _settings is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("save settings"))
        {
            return;
        }

        try
        {
            if (!ValidateThemeFields())
            {
                return;
            }

            CopyFieldsToSettings(_settings);
            string settingsPath = _validationService.GetSettingsPath(SelectedFolder);
            bool changed = await _settingsDataService.SaveSettingsAsync(settingsPath, _settings);
            _settings = await _settingsDataService.LoadSettingsAsync(settingsPath);
            CopySettingsToFields(_settings);
            StatusMessage = changed
                ? $"Settings saved to: {settingsPath}. Theme: {ThemeName}. A backup was created in assets/data/backups/."
                : $"Settings were already up to date at: {settingsPath}. Theme: {ThemeName}. No backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("Settings could not be saved. Check that the website folder still exists and try again.", ex);
        }
    }

    private async Task SaveProfileAsync()
    {
        if (!CanEditProfile || _profile is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("save profile changes"))
        {
            return;
        }

        try
        {
            CopyFieldsToProfile(_profile);
            string profilePath = _validationService.GetProfilePath(SelectedFolder);
            bool changed = await _jsonDataService.SaveProfileAsync(profilePath, _profile);
            StatusMessage = changed
                ? $"Saved profile to {profilePath}. A backup was created in assets/data/backups/."
                : $"Profile was already up to date at {profilePath}. No backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("Profile could not be saved. Check that the website folder still exists and try again.", ex);
        }
    }

    private async Task SaveSocialLinksAsync()
    {
        if (!CanEditSocialLinks || _profile is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("save social links"))
        {
            return;
        }

        try
        {
            _profile.Email = Email.Trim();
            CopySocialFieldsToProfile(_profile);
            string profilePath = _validationService.GetProfilePath(SelectedFolder);
            bool changed = await SaveAndReloadProfileAsync();
            StatusMessage = changed
                ? $"Saved social links and contact details to {profilePath}. A backup was created in assets/data/backups/."
                : $"Social links and contact details were already up to date at {profilePath}. No backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("Social links could not be saved. Check the website folder and profile data, then try again.", ex);
        }
    }

    private async Task ChooseProfileImageAsync()
    {
        try
        {
            if (!CanManageProfileAssets || _profile is null)
            {
                return;
            }

            if (!CanWriteSelectedWebsite("upload a profile image"))
            {
                return;
            }

            string? sourceFile = ChooseFile("Choose profile image", "Image files (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp");
            if (sourceFile is null)
            {
                return;
            }

            string relativePath = _assetManagerService.GetProfileImageRelativePath(sourceFile);
            bool overwrite;
            if (!string.IsNullOrWhiteSpace(_profile.Image))
            {
                // A profile image is already set; confirm the replacement explicitly.
                System.Windows.MessageBoxResult replace = System.Windows.MessageBox.Show(
                    $"Replace current profile image with {Path.GetFileName(sourceFile)}?",
                    "Replace Profile Image",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Question);

                if (replace != System.Windows.MessageBoxResult.Yes)
                {
                    SetStatus("Profile image upload was cancelled.", StatusSeverity.Warning);
                    return;
                }

                overwrite = true;
            }
            else
            {
                overwrite = ConfirmOverwriteIfNeeded(relativePath);
                if (!overwrite && _assetManagerService.DestinationExists(SelectedFolder, relativePath))
                {
                    SetStatus("Profile image upload was cancelled.", StatusSeverity.Warning);
                    return;
                }
            }

            AssetCopyResult result = await _assetManagerService.CopyImage(SelectedFolder, sourceFile, relativePath, overwrite);
            if (!result.Success)
            {
                StatusMessage = result.Message;
                return;
            }

            _profile.Image = result.RelativePath;
            string profilePath = _validationService.GetProfilePath(SelectedFolder);
            bool changed = await SaveAndReloadProfileAsync();
            StatusMessage = changed
                ? $"Copied profile image to {result.DestinationPath} and updated {profilePath}. A backup was created in assets/data/backups/."
                : $"Copied profile image to {result.DestinationPath}. {profilePath} already had the correct image path, so no backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("The profile image could not be uploaded. Make sure the file and website folder still exist.", ex);
        }
    }

    private async Task ChooseCvDocumentAsync()
    {
        try
        {
            if (!CanManageProfileAssets || _profile is null)
            {
                return;
            }

            if (!CanWriteSelectedWebsite("upload a CV or document"))
            {
                return;
            }

            string? sourceFile = ChooseFile("Choose CV or document", "Document files (*.pdf;*.txt)|*.pdf;*.txt");
            if (sourceFile is null)
            {
                return;
            }

            string relativePath = _assetManagerService.GetCvRelativePath(sourceFile);
            bool overwrite = ConfirmOverwriteIfNeeded(relativePath);
            if (!overwrite && _assetManagerService.DestinationExists(SelectedFolder, relativePath))
            {
                SetStatus("CV/document upload was cancelled.", StatusSeverity.Warning);
                return;
            }

            AssetCopyResult result = await _assetManagerService.CopyDocument(SelectedFolder, sourceFile, relativePath, overwrite);
            if (!result.Success)
            {
                StatusMessage = result.Message;
                return;
            }

            _profile.Cv = result.RelativePath;
            string profilePath = _validationService.GetProfilePath(SelectedFolder);
            bool changed = await SaveAndReloadProfileAsync();
            StatusMessage = changed
                ? $"Copied CV/document to {result.DestinationPath} and updated {profilePath}. A backup was created in assets/data/backups/."
                : $"Copied CV/document to {result.DestinationPath}. {profilePath} already had the correct CV path, so no backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("The CV or document could not be uploaded. Make sure the file and website folder still exist.", ex);
        }
    }

    private async Task ChooseProjectImageAsync()
    {
        try
        {
            if (!CanManageProjectAssets || SelectedProject is null)
            {
                return;
            }

            if (!CanWriteSelectedWebsite("upload a project image"))
            {
                return;
            }

            string projectId = GenerateSafeProjectId(SelectedProject.Id);
            if (string.IsNullOrWhiteSpace(projectId))
            {
                StatusMessage = "Save the project with a valid id before uploading a project image.";
                return;
            }

            string? sourceFile = ChooseFile("Choose project image", "Image files (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp");
            if (sourceFile is null)
            {
                return;
            }

            string relativePath = _assetManagerService.GetProjectImageRelativePath(projectId, sourceFile);
            bool overwrite = ConfirmOverwriteIfNeeded(relativePath);
            if (!overwrite && _assetManagerService.DestinationExists(SelectedFolder, relativePath))
            {
                SetStatus("Project image upload was cancelled.", StatusSeverity.Warning);
                return;
            }

            AssetCopyResult result = await _assetManagerService.CopyImage(SelectedFolder, sourceFile, relativePath, overwrite);
            if (!result.Success)
            {
                StatusMessage = result.Message;
                return;
            }

            string selectedProjectId = SelectedProject.Id;
            SelectedProject.Image = result.RelativePath;
            string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
            bool changed = await _projectDataService.SaveProjectsAsync(projectsPath, Projects);
            await LoadProjectsAsync();
            SelectedProject = Projects.FirstOrDefault(project => project.Id == selectedProjectId);
            StatusMessage = changed
                ? $"Copied project image to {result.DestinationPath} and updated {projectsPath}. A backup was created in assets/data/backups/."
                : $"Copied project image to {result.DestinationPath}. {projectsPath} already had the correct image path, so no backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("The project image could not be uploaded. Make sure the file and website folder still exist.", ex);
        }
    }

    private async Task AddProjectGalleryImagesAsync()
    {
        try
        {
            if (!CanManageProjectAssets || SelectedProject is null)
            {
                return;
            }

            if (!CanWriteSelectedWebsite("add project gallery images"))
            {
                return;
            }

            string projectId = GenerateSafeProjectId(SelectedProject.Id);
            if (string.IsNullOrWhiteSpace(projectId))
            {
                StatusMessage = "Save the project with a valid id before adding gallery images.";
                return;
            }

            List<string> sourceFiles = ChooseFiles("Choose gallery images", "Image files (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp");
            if (sourceFiles.Count == 0)
            {
                return;
            }

            SelectedProject.Images ??= [];
            List<string> addedPaths = [];
            int nextIndex = GetNextGalleryImageIndex(SelectedProject.Images);

            foreach (string sourceFile in sourceFiles)
            {
                string relativePath = GetProjectGalleryImageRelativePath(projectId, nextIndex, sourceFile);
                while (_assetManagerService.DestinationExists(SelectedFolder, relativePath) || SelectedProject.Images.Contains(relativePath))
                {
                    nextIndex++;
                    relativePath = GetProjectGalleryImageRelativePath(projectId, nextIndex, sourceFile);
                }

                AssetCopyResult copyResult = await _assetManagerService.CopyImage(SelectedFolder, sourceFile, relativePath, overwrite: false);
                if (!copyResult.Success)
                {
                    StatusMessage = copyResult.Message;
                    return;
                }

                SelectedProject.Images.Add(copyResult.RelativePath);
                addedPaths.Add(copyResult.RelativePath);
                nextIndex++;
            }

            bool changed = await SaveProjectsAndReloadSelectedAsync(SelectedProject.Id);
            SelectedGalleryImage = addedPaths.LastOrDefault();
            string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
            string copiedPaths = string.Join(", ", addedPaths.Select(path => Path.Combine(SelectedFolder, path.Replace('/', Path.DirectorySeparatorChar))));
            if (changed)
            {
                StatusMessage = addedPaths.Count == 1
                    ? $"Copied gallery image to {copiedPaths} and updated {projectsPath}. A backup was created in assets/data/backups/."
                    : $"Copied {addedPaths.Count} gallery images to {copiedPaths} and updated {projectsPath}. A backup was created in assets/data/backups/.";
            }
            else
            {
                StatusMessage = $"Gallery images were already up to date in {projectsPath}. No backup was needed.";
            }
        }
        catch (Exception ex)
        {
            ReportError("Gallery images could not be added. Make sure the files and website folder still exist.", ex);
        }
    }

    private async Task RemoveProjectGalleryImageAsync()
    {
        if (!CanManageSelectedGalleryImage || SelectedProject is null || SelectedGalleryImage is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("remove a project gallery image"))
        {
            return;
        }

        System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
            "Remove this gallery image from the project?\n\nThe image file will stay in the assets folder unless you delete it manually.",
            "Remove Gallery Image",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (result != System.Windows.MessageBoxResult.Yes)
        {
            SetStatus("Remove gallery image was cancelled.", StatusSeverity.Warning);
            return;
        }

        try
        {
            string removedPath = SelectedGalleryImage;
            SelectedProject.Images ??= [];
            int removedIndex = SelectedProject.Images.IndexOf(removedPath);
            SelectedProject.Images.Remove(removedPath);
            string? nextSelection = SelectedProject.Images.Count == 0
                ? null
                : SelectedProject.Images[Math.Min(Math.Max(removedIndex, 0), SelectedProject.Images.Count - 1)];

            bool changed = await SaveProjectsAndReloadSelectedAsync(SelectedProject.Id);
            SelectedGalleryImage = nextSelection;
            string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
            StatusMessage = changed
                ? $"Removed gallery image from {projectsPath} and created a backup. The image file was not deleted from disk."
                : $"Gallery image list was already up to date in {projectsPath}. No backup was needed. The image file was not deleted from disk.";
        }
        catch (Exception ex)
        {
            ReportError("Gallery image could not be removed. Check that the website folder still exists and try again.", ex);
        }
    }

    private async Task MoveGalleryImageAsync(int direction)
    {
        if (!CanManageSelectedGalleryImage || SelectedProject is null || SelectedGalleryImage is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("reorder project gallery images"))
        {
            return;
        }

        try
        {
            SelectedProject.Images ??= [];
            int currentIndex = SelectedProject.Images.IndexOf(SelectedGalleryImage);
            int newIndex = currentIndex + direction;
            if (currentIndex < 0 || newIndex < 0 || newIndex >= SelectedProject.Images.Count)
            {
                return;
            }

            string movedPath = SelectedProject.Images[currentIndex];
            SelectedProject.Images.RemoveAt(currentIndex);
            SelectedProject.Images.Insert(newIndex, movedPath);
            bool changed = await SaveProjectsAndReloadSelectedAsync(SelectedProject.Id);
            SelectedGalleryImage = movedPath;
            string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
            StatusMessage = changed
                ? $"Saved gallery image order to {projectsPath}. A backup was created in assets/data/backups/."
                : $"Gallery image order was already up to date in {projectsPath}. No backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("Gallery image order could not be saved. Check that the website folder still exists and try again.", ex);
        }
    }

    private async Task<bool> SaveAndReloadProfileAsync()
    {
        if (_profile is null)
        {
            return false;
        }

        string profilePath = _validationService.GetProfilePath(SelectedFolder);
        bool changed = await _jsonDataService.SaveProfileAsync(profilePath, _profile);
        _profile = await _jsonDataService.LoadProfileAsync(profilePath);
        CopyProfileToFields(_profile);
        return changed;
    }

    private void OpenWebsiteFolder()
    {
        try
        {
            if (!CanUsePublishTools)
            {
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = SelectedFolder,
                UseShellExecute = true
            });

            StatusMessage = $"Opened selected website folder in File Explorer: {SelectedFolder}";
        }
        catch (Exception ex)
        {
            Logger.Error("Could not open website folder.", ex);
            StatusMessage = $"Could not open website folder: {ex.Message}";
        }
    }

    private async Task OpenWebsitePreviewAsync()
    {
        try
        {
            if (!CanUsePublishTools)
            {
                StatusMessage = "Choose a valid website folder before opening a preview.";
                return;
            }

            string indexPath = Path.Combine(SelectedFolder, AppConstants.IndexHtml);
            if (!File.Exists(indexPath))
            {
                StatusMessage = "index.html was not found. Choose a valid website folder first.";
                return;
            }

            PreviewServerResult result = await _previewServerService.StartAsync(SelectedFolder);
            if (!result.Success)
            {
                IsPreviewServerRunning = false;
                StatusMessage = $"{result.Message} Selected folder: {SelectedFolder}";
                return;
            }

            PreviewServerUrl = $"http://localhost:{result.Port}/";
            IsPreviewServerRunning = true;

            Process.Start(new ProcessStartInfo
            {
                FileName = result.Url,
                UseShellExecute = true
            });

            StatusMessage = $"Preview using localhost. Selected folder: {SelectedFolder}. Preview URL: {result.Url}. Serving: {result.RootFolder}";
        }
        catch (Exception ex)
        {
            IsPreviewServerRunning = false;
            ReportError("The preview could not be opened. You can preview manually with: python -m http.server 8000.", ex);
        }
    }

    /// <summary>Absolute path to the log file, shown on the About tab.</summary>
    public string LogFilePathDisplay => $"Log file: {Logger.LogFilePath}";

    /// <summary>The currently applied app theme.</summary>
    public AppTheme CurrentAppTheme
    {
        get => _currentAppTheme;
        private set
        {
            if (SetField(ref _currentAppTheme, value))
            {
                OnPropertyChanged(nameof(CurrentAppThemeDisplay));
            }
        }
    }

    /// <summary>Human-readable label of the current app theme, shown on the About tab.</summary>
    public string CurrentAppThemeDisplay => $"Current app theme: {CurrentAppTheme}";

    private void SwitchAppTheme(string? themeName)
    {
        if (!Enum.TryParse(themeName, ignoreCase: true, out AppTheme theme))
        {
            return;
        }

        ThemeManager.Apply(theme);
        AppSettingsService.SaveAppTheme(theme);
        CurrentAppTheme = theme;
        StatusMessage = $"App theme changed to {theme}.";
    }

    private void OpenLogFolder()
    {
        try
        {
            Directory.CreateDirectory(Logger.LogFolder);
            Process.Start(new ProcessStartInfo
            {
                FileName = Logger.LogFolder,
                UseShellExecute = true
            });
            StatusMessage = $"Opened the log folder: {Logger.LogFolder}";
        }
        catch (Exception ex)
        {
            Logger.Error("Could not open the log folder.", ex);
            StatusMessage = $"Could not open the log folder. It is located at {Logger.LogFolder}. Details: {ex.Message}";
        }
    }

    /// <summary>Logs an exception and shows the user a friendly status message. Never rethrows.</summary>
    private void ReportError(string userMessage, Exception exception)
    {
        Logger.Error(userMessage, exception);
        SetStatus($"{userMessage} Details: {exception.Message}", StatusSeverity.Error);
    }

    private void ShowAbout()
    {
        System.Windows.MessageBox.Show(
            "StudentSiteBuilder creates and edits static student portfolio websites for GitHub Pages.\n\n"
            + "This app helps you create a website copy, edit profile data, projects, assets, settings, and publish guidance.\n\n"
            + "Use GitHub Desktop to commit and push the website files. The app does not publish directly to GitHub yet.",
            "About StudentSiteBuilder",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Information);
    }

    private void OpenReadme()
    {
        try
        {
            string readmePath = _readmeService.GetReadmePath(SelectedFolder);
            if (!CanOpenReadme)
            {
                StatusMessage = "README.md does not exist for the selected website.";
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = readmePath,
                UseShellExecute = true
            });

            StatusMessage = $"Opened README.md from selected website: {readmePath}";
        }
        catch (Exception ex)
        {
            Logger.Error("Could not open README.md.", ex);
            StatusMessage = $"Could not open README.md: {ex.Message}";
        }
    }

    private async Task CreateOrUpdateReadmeAsync()
    {
        try
        {
            if (!CanUsePublishTools)
            {
                return;
            }

            if (!CanWriteSelectedWebsite("create or update README.md"))
            {
                return;
            }

            await _readmeService.CreateOrUpdateReadmeAsync(SelectedFolder);
            RefreshPublishChecklist();
            StatusMessage = $"Created or updated README.md at {_readmeService.GetReadmePath(SelectedFolder)}.";
        }
        catch (Exception ex)
        {
            ReportError("README.md could not be created or updated. Check that the website folder still exists and try again.", ex);
        }
    }

    private void CopyProfileToFields(Profile profile)
    {
        Name = profile.Name;
        Role = profile.Role;
        Tagline = profile.Headline;
        Bio = profile.Bio;
        Email = profile.Email;
        Location = profile.Location;
        SkillsText = string.Join(Environment.NewLine, profile.Skills);
        ProfileImagePath = profile.Image;
        CvPath = profile.Cv;
        CopySocialLinksToFields(profile);
        OnPropertyChanged(nameof(CanEditProfile));
        OnPropertyChanged(nameof(CanEditSocialLinks));
        OnPropertyChanged(nameof(ProfileValidationMessage));
        SaveProfileCommand.RaiseCanExecuteChanged();
        SaveSocialLinksCommand.RaiseCanExecuteChanged();
        UpdateAssetCommandStates();
    }

    private void CopyFieldsToProfile(Profile profile)
    {
        profile.Name = Name.Trim();
        profile.Role = Role.Trim();
        profile.Headline = Tagline.Trim();
        profile.Bio = Bio.Trim();
        profile.Email = Email.Trim();
        profile.Location = Location.Trim();
        profile.Skills = SkillsText
            .Split([Environment.NewLine, ",", ";"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        CopySocialFieldsToProfile(profile);
    }

    private void ClearProfileFields()
    {
        Name = "";
        Role = "";
        Tagline = "";
        Bio = "";
        Email = "";
        Location = "";
        SkillsText = "";
        ProfileImagePath = "";
        CvPath = "";
        ClearSocialFields();
        OnPropertyChanged(nameof(CanEditProfile));
        OnPropertyChanged(nameof(CanEditSocialLinks));
        OnPropertyChanged(nameof(ProfileValidationMessage));
        SaveProfileCommand.RaiseCanExecuteChanged();
        SaveSocialLinksCommand.RaiseCanExecuteChanged();
        UpdateAssetCommandStates();
    }

    private void CopySocialLinksToFields(Profile profile)
    {
        Dictionary<string, string> linksByKey = [];
        foreach (SocialLinks link in profile.SocialLinks ?? [])
        {
            string? key = GetSupportedSocialKey(link.Label);
            if (key is not null && !linksByKey.ContainsKey(key))
            {
                linksByKey[key] = link.Url ?? "";
            }
        }

        GitHubUrl = GetSocialUrl(linksByKey, "github");
        LinkedInUrl = GetSocialUrl(linksByKey, "linkedin");
        ItchUrl = GetSocialUrl(linksByKey, "itch");
        ArtStationUrl = GetSocialUrl(linksByKey, "artstation");
        BehanceUrl = GetSocialUrl(linksByKey, "behance");
        PortfolioUrl = GetSocialUrl(linksByKey, "portfolio");
        WebsiteUrl = GetSocialUrl(linksByKey, "website");
        YouTubeUrl = GetSocialUrl(linksByKey, "youtube");
        InstagramUrl = GetSocialUrl(linksByKey, "instagram");
    }

    private void CopySocialFieldsToProfile(Profile profile)
    {
        profile.SocialLinks ??= [];
        Dictionary<string, string> editedLinks = new()
        {
            ["github"] = GitHubUrl.Trim(),
            ["linkedin"] = LinkedInUrl.Trim(),
            ["itch"] = ItchUrl.Trim(),
            ["artstation"] = ArtStationUrl.Trim(),
            ["behance"] = BehanceUrl.Trim(),
            ["portfolio"] = PortfolioUrl.Trim(),
            ["website"] = WebsiteUrl.Trim(),
            ["youtube"] = YouTubeUrl.Trim(),
            ["instagram"] = InstagramUrl.Trim()
        };

        List<SocialLinks> updatedLinks = [];
        HashSet<string> handledKeys = [];

        foreach (SocialLinks link in profile.SocialLinks)
        {
            string? key = GetSupportedSocialKey(link.Label);
            if (key is null)
            {
                updatedLinks.Add(link);
                continue;
            }

            if (handledKeys.Contains(key))
            {
                updatedLinks.Add(link);
                continue;
            }

            handledKeys.Add(key);
            if (!string.IsNullOrWhiteSpace(editedLinks[key]))
            {
                link.Label = SocialLinkLabels[key];
                link.Url = editedLinks[key];
                updatedLinks.Add(link);
            }
        }

        foreach ((string key, string url) in editedLinks)
        {
            if (handledKeys.Contains(key) || string.IsNullOrWhiteSpace(url))
            {
                continue;
            }

            updatedLinks.Add(new SocialLinks
            {
                Label = SocialLinkLabels[key],
                Url = url
            });
        }

        profile.SocialLinks = updatedLinks;
    }

    private void ClearSocialFields()
    {
        GitHubUrl = "";
        LinkedInUrl = "";
        ItchUrl = "";
        ArtStationUrl = "";
        BehanceUrl = "";
        PortfolioUrl = "";
        WebsiteUrl = "";
        YouTubeUrl = "";
        InstagramUrl = "";
    }

    private static string GetSocialUrl(Dictionary<string, string> linksByKey, string key)
    {
        return linksByKey.TryGetValue(key, out string? url) ? url : "";
    }

    private static string? GetSupportedSocialKey(string? label)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            return null;
        }

        string normalizedLabel = new(label
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());

        return SocialLinkAliases.TryGetValue(normalizedLabel, out string? key) ? key : null;
    }

    private void CopySettingsToFields(SiteSettings settings)
    {
        ThemePreset defaults = _themePresetService.DefaultPreset;

        _isCopyingSettingsToFields = true;
        try
        {
            ThemeName = UseSettingOrDefault(settings.ThemeName, defaults.ThemeName);
            SettingsTheme = UseSettingOrDefault(settings.Theme, defaults.Theme);
            PrimaryColor = UseSettingOrDefault(settings.PrimaryColor, defaults.PrimaryColor);
            SecondaryColor = UseSettingOrDefault(settings.SecondaryColor, defaults.SecondaryColor);
            AccentColor = UseSettingOrDefault(settings.AccentColor, defaults.AccentColor);
            BackgroundColor = UseSettingOrDefault(settings.BackgroundColor, defaults.BackgroundColor);
            SurfaceColor = UseSettingOrDefault(settings.SurfaceColor, defaults.SurfaceColor);
            TextColor = UseSettingOrDefault(settings.TextColor, defaults.TextColor);
            MutedTextColor = UseSettingOrDefault(settings.MutedTextColor, defaults.MutedTextColor);
            HeadingFont = UseSettingOrDefault(settings.HeadingFont, defaults.HeadingFont);
            BodyFont = UseSettingOrDefault(settings.BodyFont, defaults.BodyFont);
            BorderRadius = UseSettingOrDefault(settings.BorderRadius, defaults.BorderRadius);
            CardStyle = UseSettingOrDefault(settings.CardStyle, defaults.CardStyle);
            SettingsShowFeaturedProjects = settings.ShowFeaturedProjects;
            SelectedThemePreset = _themePresetService.GetMatchingPresetName(ThemeName, SettingsTheme);
        }
        finally
        {
            _isCopyingSettingsToFields = false;
        }

        UpdateSettingsCommandStates();
    }

    private void CopyFieldsToSettings(SiteSettings settings)
    {
        settings.ThemeName = ThemeName.Trim();
        settings.Theme = SettingsTheme.Trim();
        settings.PrimaryColor = PrimaryColor.Trim();
        settings.SecondaryColor = SecondaryColor.Trim();
        settings.AccentColor = AccentColor.Trim();
        settings.BackgroundColor = BackgroundColor.Trim();
        settings.SurfaceColor = SurfaceColor.Trim();
        settings.TextColor = TextColor.Trim();
        settings.MutedTextColor = MutedTextColor.Trim();
        settings.HeadingFont = HeadingFont.Trim();
        settings.BodyFont = BodyFont.Trim();
        settings.BorderRadius = BorderRadius.Trim();
        settings.CardStyle = CardStyle.Trim();
        settings.ShowFeaturedProjects = SettingsShowFeaturedProjects;

        ThemePreset? exactPreset = _themePresetService.FindExactMatch(settings);
        if (exactPreset is not null)
        {
            settings.ThemeName = exactPreset.ThemeName;
            settings.Theme = exactPreset.Theme;
            ThemeName = exactPreset.ThemeName;
            SettingsTheme = exactPreset.Theme;
            return;
        }

        if (_themePresetService.TryGetPreset(SelectedThemePreset, out ThemePreset? selectedPreset)
            && selectedPreset is not null
            && settings.ThemeName.Equals(selectedPreset.ThemeName, StringComparison.OrdinalIgnoreCase))
        {
            settings.ThemeName = $"{selectedPreset.ThemeName} Custom";
            ThemeName = settings.ThemeName;
        }

        settings.Theme = "custom";
        SettingsTheme = settings.Theme;
    }

    private void ClearSettingsFields()
    {
        _settings = null;
        ThemeName = "";
        SettingsTheme = "";
        PrimaryColor = "";
        SecondaryColor = "";
        AccentColor = "";
        BackgroundColor = "";
        SurfaceColor = "";
        TextColor = "";
        MutedTextColor = "";
        HeadingFont = "";
        BodyFont = "";
        BorderRadius = "";
        CardStyle = "";
        SettingsShowFeaturedProjects = false;
        UpdateSettingsCommandStates();
    }

    private async Task ApplySelectedThemePresetAsync()
    {
        if (!_themePresetService.TryGetPreset(SelectedThemePreset, out ThemePreset? preset) || preset is null)
        {
            StatusMessage = "Choose a theme preset before applying it.";
            return;
        }

        if (!CanEditSettings || _settings is null)
        {
            StatusMessage = "Choose a valid website folder before applying a theme preset.";
            return;
        }

        if (!CanWriteSelectedWebsite($"apply the {preset.ThemeName} theme preset"))
        {
            return;
        }

        try
        {
            ApplyThemePreset(preset);
            CopyPresetToSettings(_settings, preset);
            string settingsPath = _validationService.GetSettingsPath(SelectedFolder);
            bool changed = await _settingsDataService.SaveSettingsAsync(settingsPath, _settings);
            _settings = await _settingsDataService.LoadSettingsAsync(settingsPath);
            CopySettingsToFields(_settings);
            StatusMessage = changed
                ? $"Applied {preset.ThemeName} and saved to {settingsPath}. A backup was created in assets/data/backups/."
                : $"Applied {preset.ThemeName}; settings were already up to date at {settingsPath}. No backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError($"The {preset.ThemeName} preset could not be saved. Check that the selected website folder still exists and try again.", ex);
        }
    }

    private void ResetThemeDefaults()
    {
        SelectedThemePreset = "Clean Resume";
        ApplyThemePreset(_themePresetService.DefaultPreset);
        StatusMessage = $"Theme default fields restored in the app only. Click Save Settings to write them to {_validationService.GetSettingsPath(SelectedFolder)}.";
    }

    private void ApplyThemePreset(ThemePreset preset)
    {
        ThemeName = preset.ThemeName;
        SettingsTheme = preset.Theme;
        PrimaryColor = preset.PrimaryColor;
        SecondaryColor = preset.SecondaryColor;
        AccentColor = preset.AccentColor;
        BackgroundColor = preset.BackgroundColor;
        SurfaceColor = preset.SurfaceColor;
        TextColor = preset.TextColor;
        MutedTextColor = preset.MutedTextColor;
        HeadingFont = preset.HeadingFont;
        BodyFont = preset.BodyFont;
        BorderRadius = preset.BorderRadius;
        CardStyle = preset.CardStyle;
    }

    private static void CopyPresetToSettings(SiteSettings settings, ThemePreset preset)
    {
        settings.ThemeName = preset.ThemeName;
        settings.Theme = preset.Theme;
        settings.PrimaryColor = preset.PrimaryColor;
        settings.SecondaryColor = preset.SecondaryColor;
        settings.AccentColor = preset.AccentColor;
        settings.BackgroundColor = preset.BackgroundColor;
        settings.SurfaceColor = preset.SurfaceColor;
        settings.TextColor = preset.TextColor;
        settings.MutedTextColor = preset.MutedTextColor;
        settings.HeadingFont = preset.HeadingFont;
        settings.BodyFont = preset.BodyFont;
        settings.BorderRadius = preset.BorderRadius;
        settings.CardStyle = preset.CardStyle;
    }

    private bool ValidateThemeFields()
    {
        (string Label, string Value)[] colors =
        [
            ("Primary color", PrimaryColor),
            ("Secondary color", SecondaryColor),
            ("Accent color", AccentColor),
            ("Background color", BackgroundColor),
            ("Surface color", SurfaceColor),
            ("Text color", TextColor),
            ("Muted text color", MutedTextColor)
        ];

        foreach ((string label, string value) in colors)
        {
            if (!IsValidHexColor(value))
            {
                StatusMessage = $"{label} must be a hex color like #3157d5. Fix the value before saving.";
                return false;
            }
        }

        if (!FontChoices.Contains(HeadingFont))
        {
            StatusMessage = "Choose a heading font from the list before saving.";
            return false;
        }

        if (!FontChoices.Contains(BodyFont))
        {
            StatusMessage = "Choose a body font from the list before saving.";
            return false;
        }

        if (!CardStyleChoices.Contains(CardStyle))
        {
            StatusMessage = "Choose a card style from the list before saving.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(BorderRadius))
        {
            StatusMessage = "Border radius is required. Use a value like 8px or 1rem.";
            return false;
        }

        return true;
    }

    private async Task LoadProjectsAsync()
    {
        string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
        List<ProjectItem> loadedProjects = await _projectDataService.LoadProjectsAsync(projectsPath);

        Projects.Clear();
        foreach (ProjectItem project in loadedProjects)
        {
            Projects.Add(project);
        }

        SelectedProject = Projects.FirstOrDefault();
        UpdateProjectCommandStates();
    }

    private void AddProject()
    {
        string title = "New Project";
        ProjectItem project = new()
        {
            Id = CreateUniqueProjectId(GenerateSafeProjectId(title)),
            Title = title,
            Category = "General",
            ShortDescription = "Short project description",
            Summary = "Short project description",
            Description = "Describe the project here.",
            Technologies = [],
            Skills = [],
            Featured = false,
            AccentColor = "#3157d5",
            Image = "",
            Images = [],
            Links = []
        };

        Projects.Add(project);
        _newProjects.Add(project);
        SelectedProject = project;
        StatusMessage = "New project added in the app only. Click Save Project Changes to write it to assets/data/projects.json.";
    }

    private async Task SaveProjectsAsync()
    {
        if (SelectedProject is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("save project changes"))
        {
            return;
        }

        string cleanedId = GenerateSafeProjectId(ProjectId);
        if (_newProjects.Contains(SelectedProject) && IsDefaultNewProjectId(cleanedId))
        {
            cleanedId = GenerateSafeProjectId(ProjectTitle);
        }

        if (string.IsNullOrWhiteSpace(cleanedId))
        {
            cleanedId = GenerateSafeProjectId(ProjectTitle);
        }

        if (string.IsNullOrWhiteSpace(cleanedId))
        {
            StatusMessage = "Project id is required. Enter a title or id before saving.";
            return;
        }

        if (Projects.Any(project => project != SelectedProject && string.Equals(project.Id, cleanedId, StringComparison.OrdinalIgnoreCase)))
        {
            StatusMessage = $"A project with id '{cleanedId}' already exists.";
            return;
        }

        try
        {
            CopyFieldsToProject(SelectedProject, cleanedId);
            string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
            bool changed = await _projectDataService.SaveProjectsAsync(projectsPath, Projects);
            _newProjects.Remove(SelectedProject);
            RefreshProjectListItem(SelectedProject);
            StatusMessage = changed
                ? $"Saved project changes to {projectsPath}. A backup was created in assets/data/backups/."
                : $"Projects were already up to date at {projectsPath}. No backup was needed.";
        }
        catch (Exception ex)
        {
            ReportError("Projects could not be saved. Check that the website folder still exists and try again.", ex);
        }
    }

    private async Task RemoveProjectAsync()
    {
        if (SelectedProject is null)
        {
            return;
        }

        if (!CanWriteSelectedWebsite("remove a project"))
        {
            return;
        }

        System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
            $"Remove project '{SelectedProject.Title}'?",
            "Confirm Remove Project",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (result != System.Windows.MessageBoxResult.Yes)
        {
            SetStatus("Remove project was cancelled.", StatusSeverity.Warning);
            return;
        }

        ProjectItem projectToRemove = SelectedProject;
        bool wasNewProject = _newProjects.Contains(projectToRemove);
        Projects.Remove(projectToRemove);
        _newProjects.Remove(projectToRemove);
        SelectedProject = Projects.FirstOrDefault();

        try
        {
            string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
            bool changed = await _projectDataService.SaveProjectsAsync(projectsPath, Projects);
            StatusMessage = changed
                ? $"Removed project and saved {projectsPath}. A backup was created in assets/data/backups/."
                : $"Project list was already up to date at {projectsPath}. No backup was needed.";
        }
        catch (Exception ex)
        {
            Projects.Add(projectToRemove);
            if (wasNewProject)
            {
                _newProjects.Add(projectToRemove);
            }

            SelectedProject = projectToRemove;
            StatusMessage = $"The project could not be removed. Check that the website folder still exists and try again. Details: {ex.Message}";
        }
    }

    private void CopyProjectToFields(ProjectItem? project)
    {
        ProjectId = project?.Id ?? "";
        ProjectTitle = project?.Title ?? "";
        ProjectCategory = project?.Category ?? "";
        ProjectShortDescription = project?.ShortDescription ?? "";
        ProjectDescription = project?.Description ?? "";
        ProjectTechnologiesText = project is null ? "" : string.Join(Environment.NewLine, project.Technologies);
        ProjectImagePath = project?.Image ?? "";
        ProjectFeatured = project?.Featured ?? false;
        ProjectGalleryImages.Clear();
        foreach (string image in project?.Images ?? [])
        {
            ProjectGalleryImages.Add(image);
        }

        SelectedGalleryImage = ProjectGalleryImages.FirstOrDefault();
        UpdateGalleryCommandStates();
    }

    private void CopyFieldsToProject(ProjectItem project, string cleanedId)
    {
        project.Id = cleanedId;
        project.Title = ProjectTitle.Trim();
        project.Category = ProjectCategory.Trim();
        project.ShortDescription = ProjectShortDescription.Trim();
        project.Description = ProjectDescription.Trim();
        project.Technologies = ProjectTechnologiesText
            .Split([Environment.NewLine, ",", ";"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        project.Featured = ProjectFeatured;
        project.Images = [.. ProjectGalleryImages];
        project.SyncTemplateFields();
    }

    private void ClearProjects()
    {
        Projects.Clear();
        _newProjects.Clear();
        SelectedProject = null;
        ProjectGalleryImages.Clear();
        SelectedGalleryImage = null;
        UpdateProjectCommandStates();
    }

    private void UpdateProjectCommandStates()
    {
        OnPropertyChanged(nameof(CanEditProjects));
        OnPropertyChanged(nameof(CanEditSelectedProject));
        OnPropertyChanged(nameof(CanManageProjectAssets));
        AddProjectCommand.RaiseCanExecuteChanged();
        SaveProjectCommand.RaiseCanExecuteChanged();
        RemoveProjectCommand.RaiseCanExecuteChanged();
        ChooseProjectImageCommand.RaiseCanExecuteChanged();
        UpdateGalleryCommandStates();
    }

    private void UpdateAssetCommandStates()
    {
        OnPropertyChanged(nameof(CanManageProfileAssets));
        OnPropertyChanged(nameof(CanManageProjectAssets));
        ChooseProfileImageCommand.RaiseCanExecuteChanged();
        ChooseCvDocumentCommand.RaiseCanExecuteChanged();
        ChooseProjectImageCommand.RaiseCanExecuteChanged();
        UpdateGalleryCommandStates();
    }

    private void UpdateGalleryCommandStates()
    {
        OnPropertyChanged(nameof(CanManageSelectedGalleryImage));
        OnPropertyChanged(nameof(CanMoveGalleryImageUp));
        OnPropertyChanged(nameof(CanMoveGalleryImageDown));
        AddProjectGalleryImagesCommand.RaiseCanExecuteChanged();
        RemoveProjectGalleryImageCommand.RaiseCanExecuteChanged();
        MoveGalleryImageUpCommand.RaiseCanExecuteChanged();
        MoveGalleryImageDownCommand.RaiseCanExecuteChanged();
    }

    private void RefreshPublishChecklist()
    {
        PublishChecklistItems.Clear();
        foreach (PublishChecklistItem item in _validationService.GetPublishChecklist(SelectedFolder))
        {
            PublishChecklistItems.Add(item);
        }

        UpdatePublishCommandStates();
    }

    private void UpdatePublishCommandStates()
    {
        OnPropertyChanged(nameof(CanUsePublishTools));
        OnPropertyChanged(nameof(CanOpenReadme));
        OpenWebsiteFolderCommand.RaiseCanExecuteChanged();
        OpenReadmeCommand.RaiseCanExecuteChanged();
        CreateOrUpdateReadmeCommand.RaiseCanExecuteChanged();
        OpenWebsitePreviewCommand.RaiseCanExecuteChanged();
    }

    private void UpdateSettingsCommandStates()
    {
        OnPropertyChanged(nameof(CanEditSettings));
        SaveSettingsCommand.RaiseCanExecuteChanged();
        ApplyThemePresetCommand.RaiseCanExecuteChanged();
        ResetThemeDefaultsCommand.RaiseCanExecuteChanged();
    }

    private bool CanWriteSelectedWebsite(string actionName)
    {
        if (!_validationService.IsValidWebsiteFolder(SelectedFolder))
        {
            IsWebsiteValid = false;
            ClearProfileFields();
            ClearProjects();
            ClearSettingsFields();
            RefreshPublishChecklist();
            StatusMessage = "This website folder is no longer valid. Choose the folder again before making changes.";
            return false;
        }

        if (!IsReusableTemplateSelected())
        {
            return true;
        }

        System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
            $"You selected a reusable template folder:\n{SelectedFolder}\n\n"
            + $"You can {actionName} here for testing, but those changes affect the template used for new websites.\n\n"
            + "For normal student work, create a new website copy first. Continue anyway?",
            "Reusable Template Warning",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (result == System.Windows.MessageBoxResult.Yes)
        {
            return true;
        }

        StatusMessage = "Change cancelled. Create a new website copy before editing student content.";
        return false;
    }

    private bool IsReusableTemplateSelected()
    {
        if (string.IsNullOrWhiteSpace(SelectedFolder))
        {
            return false;
        }

        try
        {
            return _templateService.IsTemplateFolder(SelectedFolder);
        }
        catch
        {
            return false;
        }
    }

    private void RefreshProjectListItem(ProjectItem project)
    {
        int index = Projects.IndexOf(project);
        if (index >= 0)
        {
            Projects[index] = project;
            SelectedProject = project;
        }
    }

    private string CreateUniqueProjectId(string baseId)
    {
        string id = string.IsNullOrWhiteSpace(baseId) ? "new-project" : baseId;
        string candidate = id;
        int suffix = 2;

        while (Projects.Any(project => string.Equals(project.Id, candidate, StringComparison.OrdinalIgnoreCase)))
        {
            candidate = $"{id}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    private static string CreateUniqueProjectIdForList(IEnumerable<ProjectItem> projects, string baseId)
    {
        string id = string.IsNullOrWhiteSpace(baseId) ? "new-project" : baseId;
        string candidate = id;
        int suffix = 2;

        while (projects.Any(project => string.Equals(project.Id, candidate, StringComparison.OrdinalIgnoreCase)))
        {
            candidate = $"{id}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    private static bool IsDefaultNewProjectId(string projectId)
    {
        return projectId.Equals("new-project", StringComparison.OrdinalIgnoreCase)
            || projectId.StartsWith("new-project-", StringComparison.OrdinalIgnoreCase);
    }

    private string? ChooseFile(string title, string filter)
    {
        using OpenFileDialog dialog = new()
        {
            Title = title,
            Filter = filter,
            CheckFileExists = true,
            Multiselect = false
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    private List<string> ChooseFiles(string title, string filter)
    {
        using OpenFileDialog dialog = new()
        {
            Title = title,
            Filter = filter,
            CheckFileExists = true,
            Multiselect = true
        };

        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileNames.ToList() : [];
    }

    private async Task<bool> SaveProjectsAndReloadSelectedAsync(string selectedProjectId)
    {
        string projectsPath = _validationService.GetProjectsPath(SelectedFolder);
        bool changed = await _projectDataService.SaveProjectsAsync(projectsPath, Projects);
        await LoadProjectsAsync();
        SelectedProject = Projects.FirstOrDefault(project => project.Id == selectedProjectId);
        return changed;
    }

    private bool ConfirmOverwriteIfNeeded(string relativePath)
    {
        if (!_assetManagerService.DestinationExists(SelectedFolder, relativePath))
        {
            return true;
        }

        System.Windows.MessageBoxResult result = System.Windows.MessageBox.Show(
            $"The destination file already exists:\n{relativePath}\n\nDo you want to overwrite it?",
            "Confirm Overwrite",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        return result == System.Windows.MessageBoxResult.Yes;
    }

    private static string GenerateSafeProjectId(string value)
    {
        List<char> characters = [];
        bool previousWasDash = false;

        foreach (char character in value.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                characters.Add(character);
                previousWasDash = false;
            }
            else if (!previousWasDash && characters.Count > 0)
            {
                characters.Add('-');
                previousWasDash = true;
            }
        }

        return new string(characters.ToArray()).Trim('-');
    }

    private static string GetProjectGalleryImageRelativePath(string projectId, int index, string sourceFile)
    {
        string extension = Path.GetExtension(sourceFile).ToLowerInvariant();
        return Path.Combine(AppConstants.ProjectImagesFolder, $"{projectId}-gallery-{index:00}{extension}").Replace('\\', '/');
    }

    private static int GetNextGalleryImageIndex(IEnumerable<string> existingImages)
    {
        // Numbering must be based on the highest index already used, not the count. Basing it on
        // the count reuses indices after a middle gallery image is removed. Parse the trailing
        // "-gallery-NN" number from existing paths and continue past the largest one.
        int highestIndex = 0;
        foreach (string image in existingImages)
        {
            string fileName = Path.GetFileNameWithoutExtension(image);
            int markerIndex = fileName.LastIndexOf("-gallery-", StringComparison.OrdinalIgnoreCase);
            if (markerIndex < 0)
            {
                continue;
            }

            string suffix = fileName[(markerIndex + "-gallery-".Length)..];
            if (int.TryParse(suffix, out int parsedIndex) && parsedIndex > highestIndex)
            {
                highestIndex = parsedIndex;
            }
        }

        return highestIndex + 1;
    }

    private static bool IsLikelyEmail(string value)
    {
        string email = value.Trim();
        int atIndex = email.IndexOf('@');
        if (atIndex <= 0 || atIndex != email.LastIndexOf('@') || atIndex == email.Length - 1)
        {
            return false;
        }

        string domain = email[(atIndex + 1)..];
        return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.') && !email.Contains(' ');
    }

    private static bool IsValidHexColor(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string color = value.Trim();
        if (color.Length != 7 || color[0] != '#')
        {
            return false;
        }

        return color.Skip(1).All(Uri.IsHexDigit);
    }

    private static string UseSettingOrDefault(string value, string defaultValue)
    {
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
