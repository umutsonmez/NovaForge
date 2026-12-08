using System;
using System.Threading.Tasks;
using NovaForge.Core.Localization;
using NovaForge.Core.UI;
using NovaForge.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaForge.HueHaven.Unity
{
    public sealed class ConfirmArgs
    {
        public string Title, Message, Yes, No;
        public TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();
    }

    public sealed class TutorialArgs
    {
        public string TitleKey, TextKey, Icon;
    }
}
