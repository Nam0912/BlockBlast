using UnityEngine;

namespace Game
{
    public class Cell : MonoBehaviour
    {
        [SerializeField] private Sprite normal;
        [SerializeField] private Sprite highlight;
        private SpriteRenderer spriteRenderer;
        private void Awake()
        {
            spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        }
        public void Normal()
        {
            gameObject.SetActive(true);
            spriteRenderer.sprite = normal;
            spriteRenderer.color = Color.white;
        }
        public void Highlight()
        {
            gameObject.SetActive(true);
            spriteRenderer.sprite = highlight;
            spriteRenderer.color = Color.white;
        }
        public void Hover()
        {
            gameObject.SetActive(true);
            spriteRenderer.sprite = normal;
            spriteRenderer.color = new(1.0f, 1.0f, 1.0f, 0.5f);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }

}