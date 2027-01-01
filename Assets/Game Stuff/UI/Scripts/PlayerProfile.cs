using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileMenu : MonoBehaviour
{
    [System.Serializable]
    public class Avatar
    {
        public string name;
        public Sprite sprite;
    }

    [SerializeField] private Avatar[] avatars;       
    [SerializeField] private Button[] avatarButtons; 
    [SerializeField] private Image selectedImage;
    [SerializeField] private TMP_Text selectedName;

    public Avatar Selected => avatars[PlayerPrefs.GetInt("Avatar", 1)];

    private void Start()
    {
        for (int i = 0; i < avatarButtons.Length; i++)
        {
            int index = i;
            avatarButtons[i].onClick.AddListener(() => Select(index));
        }

        Show();
    }

    private void Select(int index)
    {
        PlayerPrefs.SetInt("Avatar", index);
        PlayerPrefs.Save();
        Show();
        HudController.hud.UpdateAvatar();
    }

    private void Show()
    {
        selectedImage.sprite = Selected.sprite;
        selectedName.text = Selected.name;
    }

    public void Close() => UIManager.ui.CloseCurrentMenu();
}