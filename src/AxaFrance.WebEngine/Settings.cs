// Copyright (c) 2016-2022 AXA France IARD / AXA France VIE. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// Modified By: YUAN Huaxing, at: 2022-5-13 18:26
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

[assembly: InternalsVisibleTo("WebRunner")]
[assembly: InternalsVisibleTo("WebEngine.Test")]

namespace AxaFrance.WebEngine
{

    /// <summary>
    /// Settings of the WebEngine provides global testing parameters and behavior. settings can be loaded from external files, or provided via command line using WebRunner. 
    /// </summary>
    [Serializable]
    [XmlRoot(Namespace = GlobalConstants.XmlNamespace)]
    public class Settings
    {
        /// <summary>
        /// Determine the browser which the test will run.
        /// </summary>
        public BrowserType Browser { get; set; }

        /// <summary>
        /// Default synchronization timeout during the test. This timeout is used on Browser Synchronziation, Find Test Objects.
        /// </summary>
        public int SynchronzationTimeout { get; set; } = 20;

        /// <summary>
        /// The directory where the test framework will write the logs. WebEngine will generate a consolated report for the whole execution and may generate detailed report for teach test case.
        /// </summary>

        public string LogDir { get; set; }


        /// <summary>
        /// The filename of the generated WebEngine XML report. not available before the log has been generated.
        /// </summary>
        public string LogFileName { get; set; }

        /// <summary>
        /// Additional capabilities for the selenium grid (if running in distance)
        /// </summary>
        public Dictionary<string, object> Capabilities { get; set; }

        private Settings()
        {
            var assemblyLocation = typeof(Settings).Assembly.Location;
            string appconfig = !string.IsNullOrEmpty(assemblyLocation)
                ? Path.Combine(new FileInfo(assemblyLocation).DirectoryName, "appsettings.json")
                : Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            DebugLogger.WriteLine($"Search configuration file '{appconfig}'");
            if (File.Exists(appconfig))
            {
                DebugLogger.WriteLine("Load test parameters from configuration file `appsettings.json`");
                string content = File.ReadAllText(appconfig);
                var settings = Newtonsoft.Json.JsonConvert.DeserializeObject(content) as Newtonsoft.Json.Linq.JObject;

                // Define mapping between JSON keys and setter actions
                var stringMappings = new Dictionary<string, Action<string>>
                {
                    { "LogDir", value => this.LogDir = value },
                    { "CSVSeparator", value => this.Separator = value },
                    { "GridConnection", value => this.GridServerUrl = value },
                    { "Username", value => this.Username = value },
                    { "Password", value => this.Password = value },
                    { "PackageName", value => this.AppPackageName = value },
                    { "PackageUploadTargetUrl", value => this.PackageUploadUrl = value },
                    { "EncryptionKey", value => encryptionKey = value },
                    { "BrowserVersion", value => this.BrowserVersion = value },
                    { "OsVersion", value => this.OsVersion = value }
                };

                var boolMappings = new Dictionary<string, Action<bool>>
                {
                    { "AllowInsecureCertificate", value => this.AllowAnyCertificate = value },
                    { "GridForDesktop", value => this.GridForDesktop = value },
                    { "UseAppiumForWebMobile", value => this.UseAppiumForWebMobile = value }
                };

                var optionsMappings = new Dictionary<string, Action<IEnumerable<object>>>
                {
                    { "edgeOptions", value => EdgeOptions = value },
                    { "firefoxOptions", value => FirefoxOptions = value },
                    { "chromeOptions", value => ChromeOptions = value },
                    { "safariOptions", value => SafariOptions = value }
                };

                // Process string mappings
                foreach (var mapping in stringMappings)
                {
                    if (settings.ContainsKey(mapping.Key))
                    {
                        mapping.Value(settings.Value<string>(mapping.Key));
                    }
                }

                // Process boolean mappings
                foreach (var mapping in boolMappings)
                {
                    if (settings.ContainsKey(mapping.Key))
                    {
                        mapping.Value(settings.Value<bool>(mapping.Key));
                    }
                }

                // Process options mappings
                foreach (var mapping in optionsMappings)
                {
                    if (settings.ContainsKey(mapping.Key))
                    {
                        var options = settings.GetValue(mapping.Key);
                        mapping.Value(options.AsJEnumerable());
                    }
                }

                // Handle Capabilities separately due to special logic
                if (settings.ContainsKey("Capabilities"))
                {
                    Capabilities = new Dictionary<string, object>();
                    var kv = settings.GetValue("Capabilities");
                    if (kv != null && kv is Newtonsoft.Json.Linq.JObject caps)
                    {
                        foreach (var cap in caps.Properties())
                        {
                            Capabilities.Add(cap.Name, cap.Value);
                        }
                    }
                }
            }
            else
            {
                DebugLogger.WriteWarning("No configuration file `appsettings.json`, please make sure test parameters are provided via WebRunner.exe.");
            }

            if (string.IsNullOrEmpty(encryptionKey))
            {
                encryptionKey = "#{EncryptionKey}#";
            }
            if (this.LogDir == null)
            {
                LogDir = Path.GetTempPath();
            }

        }

        /// <summary>
        /// Overrides the encryption key used by <see cref="Encrypter"/>. Useful for tools
        /// that need to consume values encrypted with a key supplied at runtime rather
        /// than the key embedded in appsettings.json or by CI token replacement.
        /// </summary>
        public void SetEncryptionKey(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("The encryption key is required.", nameof(key));

            encryptionKey = key;
        }


        /// <summary>
        /// Get a list of browser options according to current selected browser <see cref="Browser"/> loaded from appsettings.json
        /// </summary>
        public IEnumerable<string> BrowserOptions
        {
            get
            {
                List<string> options = new List<string>();
                IEnumerable<object> source = null;
                switch (Browser)
                {
                    case BrowserType.Safari:
                        source = SafariOptions;
                        break;
                    case BrowserType.Chrome:
                        source = ChromeOptions;
                        break;
                    case BrowserType.ChromiumEdge:
                        source = EdgeOptions;
                        break;
                    case BrowserType.Firefox:
                        source = FirefoxOptions;
                        break;
                }
                if (source != null)
                {
                    foreach (var option in source)
                    {
                        options.Add(option.ToString());
                    }
                }
                return options;
            }
        }

        internal string encryptionKey = null;

        private static Settings _settings = null;
        /// <summary>
        /// Get the active instance of Settings. Settings will be initialized by WebEngine Runner, if you are using another test framework settings should be initialized during Test Setup.
        /// </summary>
        public static Settings Instance
        {
            get
            {
                if (_settings == null)
                {
                    _settings = new Settings();
                }
                return _settings;
            }
        }

        /// <summary>
        /// Additional options/arguments for Edge Browser, default values are loaded from appsettings.json/edgeOptions array
        /// </summary>
        internal IEnumerable<object> EdgeOptions { get; set; }

        /// <summary>
        /// Additional options/arguments for Firefox Browser, default values are loaded from appsettings.json/firefoxOptions array
        /// </summary>

        internal IEnumerable<object> FirefoxOptions { get; set; }

        /// <summary>
        /// Additional options/arguments for Chrome Browser, default values are loaded from appsettings.json/chromeOptions array
        /// </summary>
        internal IEnumerable<object> ChromeOptions { get; set; }

        /// <summary>
        /// Additional options/arguments for Safari Browser, default values are loaded from appsettings.json/chromeOptions array
        /// </summary>
        internal IEnumerable<object> SafariOptions { get; set; }

        /// <summary>
        /// [MobileApp Only] The applicationId to be used (System under test)
        /// It can be: 
        /// 1. A Package Name, application already installed and will be started.
        /// 2. A local package fullpath, application will be on the device.
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// [MobileApp Only] Optional. The application package name used to test Mobile Applications, for example: fr.AxaFrance.customermgmt
        /// </summary>
        public string AppPackageName { get; set; }

        /// <summary>
        /// When testing Mobile Application, This url is used to upload app packages such as APK or IPA. The upload method is implemented according to cloud provider based on this url.
        /// </summary>
        public string PackageUploadUrl { get; set; }

        /// <summary>
        /// [Mobile Only] Device name, Mandatary when running tests on Mobile Devices. This parameter will be passed as appium:device for device selection
        /// </summary>
        public string Device { get; set; }

        /// <summary>
        /// [Grid Only] Version of the OS, Optional when running tests on Mobile Devices. It refers to iOS or Android version during the device selection.
        /// </summary>
        public string OsVersion { get; set; }

        /// <summary>
        /// [Grid Only] [Mobile Only] The platform for mobile testing. Mandatary for Mobile testing: Possible values Android / iOS
        /// </summary>
        public Platform Platform { get; set; }

        /// <summary>
        /// [Grid Only] Username used to connect to remote Selenium Grid testing platforms (local Selenium Grid or cloud provider such as BrowserStack)
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// [Grid Only] Password or AccessKey used to connect to remote Selenium Grid or compatible cloud based mobile testing platforms
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// [Mobile Only] [Grid Only] Remote Selenium Grid Hub to connect.
        /// If platform is Android and IOS, this value is mandatory (default value = http://localhost:4723) for running tests on a local Appium 2/3 Server.
        /// Appium 1.x users must set the legacy /wd/hub base path explicitly.
        /// </summary>
        public string GridServerUrl { get; set; } = "http://localhost:4723";

        /// <summary>
        /// [Grid Only] Run Desktop based Selenium test in the Grid (default value is false, that is always run desktop tests locally)
        /// When value is true, the framework will create Selenium Grid connection provided by <see cref="GridServerUrl"/> 
        /// </summary>
        public bool GridForDesktop { get; set; } = false;

        /// <summary>
        /// Settings about report generating, including additional formats and locations.
        /// </summary>
        public ReportSettings ReportSettings { get; set; } = new ReportSettings();

        /// <summary>
        /// TestSuite to be executed. The test suite object is loaded by WebRunner.
        /// </summary>
        internal TestSuite TestSuite { get; set; }

        /// <summary>
        /// Indicates whether the test execution should done via manuel mode.
        /// When manuel mode is active, the execution will be paused before Test Case cleanup. User can do some manual manipuilation on system under test.
        /// </summary>
        public bool ManualMode { get; set; }

        /// <summary>
        /// The filename of the data source.
        /// </summary>
        public string DataSourceName { get; set; }

        /// <summary>
        /// If webrunner should try to show test report after test execution.
        /// </summary>
        public bool ShowReportAfterTest { get; set; }

        /// <summary>
        /// The CSV Seperator used during the data process. default value is semicolon (;)
        /// </summary>
        public string Separator { get; set; } = ";";

        /// <summary>
        /// Allow any HTTPS Certificate when creating Selenium Grid connection.
        /// </summary>
        public bool AllowAnyCertificate { get; set; }

        /// <summary>
        /// Active JavaScript Click. Mainly used for SafariDriver and Mobile Chrome based driver because native click may not work.
        /// </summary>
        public bool UseJavaScriptClick { get; internal set; }

        /// <summary>
        /// BrowserVersion to be used for Web Tests,
        /// </summary>
        public string BrowserVersion { get; internal set; }

        /// <summary>
        /// Use Appium driver for Web Mobile Testing.
        /// This parameter can be set to true if you are running Web Mobile testing on local Appium Instance or a Selenium Grid based on Appium instances.
        /// True: Use Appium Driver (AndroidDriver or IOsDriver), False : Use RemoteWebDriver.
        /// </summary>
        public bool UseAppiumForWebMobile { get; internal set; }
    }
}
