using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SocialMediaCommentContainer : MonoBehaviour
{
    [SerializeField] private Image profilePicture;
    [SerializeField] private TMP_Text comment;
    [SerializeField] private TextContentSO comments;
    [SerializeField] private SocialMediaUserSO users;

    public void InitComment(SocialMediaComment commentData)
    {
        comment.text = comments.GetTextContentLibrary()[commentData.commentID];
        profilePicture.sprite = users.GetUserLibrary()[commentData.profileID].profilePicture;
    }
}
