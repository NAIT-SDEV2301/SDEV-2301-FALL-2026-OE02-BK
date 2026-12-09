using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{
    using global::MauiBlazorIntro.Models.MauiBlazorIntro.Models;
    using MauiBlazorIntro.Models;
    using Microsoft.Maui.Devices;
    using Microsoft.Maui.Networking;

    namespace MauiBlazorIntro.Services;

    public class DeviceService
    {
        public DeviceStatus GetStatus()
        {
            var status = new DeviceStatus
            {
                Manufacturer =
                    DeviceInfo.Current.Manufacturer,

                Model =
                    DeviceInfo.Current.Model,

                Platform =
                    DeviceInfo.Current.Platform.ToString(),

                OsVersion =
                    DeviceInfo.Current.VersionString,

                DeviceType =
                    DeviceInfo.Current.DeviceType.ToString(),

                Idiom =
                    DeviceInfo.Current.Idiom.ToString()
            };

            LoadBattery(status);
            LoadConnectivity(status);

            return status;
        }

        private static void LoadBattery(
            DeviceStatus status)
        {
            try
            {
                double level =
                    Battery.Default.ChargeLevel;

                status.BatteryPercent =
                    level >= 0
                        ? (int)Math.Round(level * 100)
                        : null;

                status.BatteryState =
                    Battery.Default.State.ToString();

                status.PowerSource =
                    Battery.Default.PowerSource.ToString();
            }
            catch (FeatureNotSupportedException)
            {
                status.BatteryPercent = null;
                status.BatteryState = "Not supported";
                status.PowerSource = "Not supported";
            }
            catch (Exception)
            {
                status.BatteryPercent = null;
                status.BatteryState = "Unavailable";
                status.PowerSource = "Unavailable";
            }
        }

        private static void LoadConnectivity(
            DeviceStatus status)
        {
            try
            {
                status.NetworkAccess =
                    Connectivity.Current
                        .NetworkAccess
                        .ToString();

                status.ConnectionProfiles =
                    string.Join(
                        ", ",
                        Connectivity.Current
                            .ConnectionProfiles);
            }
            catch (Exception)
            {
                status.NetworkAccess =
                    "Unavailable";

                status.ConnectionProfiles =
                    "Unavailable";
            }
        }
    }
}
