using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour {

    private const string UiClickSoundId = "ui_click";

    private Button button;

    private void Awake() {
        button = GetComponent<Button>();
    }

    private void OnEnable() {
        button.onClick.AddListener(PlayClickSound);
    }

    private void OnDisable() {
        button.onClick.RemoveListener(PlayClickSound);
    }

    private void PlayClickSound() {
        SoundEffectManager.Instance?.Play(UiClickSoundId);
    }

}
