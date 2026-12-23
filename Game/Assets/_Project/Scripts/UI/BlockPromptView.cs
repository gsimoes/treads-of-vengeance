using ThreadsOfVengeance.Player;
using UnityEngine;
using UnityEngine.UI;

namespace ThreadsOfVengeance.UI
{
    // The key to press, above Ren. A frame closes in on it, and both light up while a press counts.
    public sealed class BlockPromptView : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private GameObject content;
        [SerializeField] private RectTransform frame;
        [SerializeField] private Image frameImage;
        [SerializeField] private Text key;
        [SerializeField] private Vector3 offset = new Vector3(0f, 1.95f, 0f);
        [SerializeField, Min(1)] private float frameStart = 2.4f;
        [SerializeField] private Color waiting = new Color(1f, 0.62f, 0.15f, 0.85f);
        [SerializeField] private Color open = new Color(0.17f, 0.93f, 1f, 1f);
        [SerializeField] private Color missed = new Color(0.6f, 0.2f, 0.2f, 0.8f);

        private void LateUpdate()
        {
            PlayerReactiveBlock block = player.Block;
            bool show = block.Current != PlayerReactiveBlock.State.None && !player.Dead;
            content.SetActive(show);
            if (!show) return;

            transform.position = player.transform.position + offset;
            key.text = block.Prompt.ToString();
            frame.localScale = Vector3.one * Mathf.Lerp(1f, frameStart, block.Remaining / block.Warning);
            frameImage.color = block.Current == PlayerReactiveBlock.State.Missed ? missed
                : block.InWindow || block.Current == PlayerReactiveBlock.State.Guarding ? open : waiting;
        }
    }
}
