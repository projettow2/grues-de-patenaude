using UnityEngine;
using UnityEngine.UI;

public class ScrollLinkedHeaders : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RectTransform headerTop;
    public RectTransform headerLeft;

    void LateUpdate()
    {
        if (scrollRect == null || scrollRect.content == null)
            return;

        var content = scrollRect.content;

        // HeaderTop suit le scroll horizontal
        headerTop.anchoredPosition = new Vector2(
            content.anchoredPosition.x,
            headerTop.anchoredPosition.y
        );

        // HeaderLeft suit le scroll vertical
        headerLeft.anchoredPosition = new Vector2(
            headerLeft.anchoredPosition.x,
            content.anchoredPosition.y
        );
    }

}