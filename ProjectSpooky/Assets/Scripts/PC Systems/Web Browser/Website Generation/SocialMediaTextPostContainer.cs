using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SocialMediaTextPostContainer : MonoBehaviour
{
    [SerializeField] private TMP_Text profileName;
    [SerializeField] private TMP_Text handle;
    [SerializeField] private Image profilePicture;
    [SerializeField] private TMP_Text post;
    [SerializeField] private SocialMediaCommentContainer commentContainer;
    [SerializeField] private Transform commentParent;
    [SerializeField] private GameObject placeHolderComment;


    public void InitializeTextPost(string profileName_, string handle_, Sprite profilePicture_, string post_, List<SocialMediaComment> comments)
    {
        profileName.text = profileName_;
        handle.text = handle_;
        profilePicture.sprite = profilePicture_;
        post.text = post_;
        if (comments.Count == 0)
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
