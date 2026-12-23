using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SocialMediaImagePostContainer : MonoBehaviour
{
    [SerializeField] private TMP_Text profileName;
    [SerializeField] private TMP_Text handle;
    [SerializeField] private Image profilePicture;
    [SerializeField] private Image post;
    [SerializeField] private TMP_Text caption;
    [SerializeField] private SocialMediaCommentContainer commentContainer;
    [SerializeField] private Transform commentParent;
    [SerializeField] private GameObject placeHolderComment;

    public void InitializeImagePost(string profileName_, string handle_, Sprite profilePicture_, Sprite post_, string caption_, List<SocialMediaComment> comments)
    {
        profileName.text = profileName_;
        handle.text = handle_;
        profilePicture.sprite = profilePicture_;
        post.sprite = post_;

        float aspect = post_.rect.height / post_.rect.width;
        float width = post.rectTransform.rect.width;
        post.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, width * aspect); caption.text = caption_;
        if(comments.Count == 0)
        {
            Instantiate(placeHolderComment, commentParent);
            return;
        }
        foreach (var comment in comments)
        {
            Instantiate(commentContainer, commentParent).InitComment(comment);
        }
    }
}
