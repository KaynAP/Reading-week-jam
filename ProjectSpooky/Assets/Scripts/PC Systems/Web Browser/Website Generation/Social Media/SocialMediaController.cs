using System.Collections.Generic;
using UnityEngine;

public class SocialMediaController : MonoBehaviour
{
    private SocialMediaGenerator generator;
    public List<SocialMediaPost> posts;

    [Header("Databases")]
    [SerializeField] private SocialMediaUserSO userData;
    [SerializeField] private TextContentSO textPosts;
    [SerializeField] private TextContentSO comments;
    [SerializeField] private ImageContentSO images;

    private Dictionary<int, SocialMediaUserData> userLibrary;
    private Dictionary<int, string> textPostLibrary;
    private Dictionary<int, string> commentsLibrary;
    private Dictionary<int, ImagePostData> imagePostLibrary;

    [Header("Setup")]
    [SerializeField] private SocialMediaTextPostContainer textPostContainer;
    [SerializeField] private SocialMediaImagePostContainer imagePostContainer;
    [SerializeField] private Transform contentParent;

    [Header("Event")]
    [SerializeField] private VoidEventChannelSO OnSiteLoaded;
    private void Awake()
    {
        InitLibraries();
        if(posts == null) StartGeneration();
        LoadPosts();
    }

    private void StartGeneration()
    {
        generator = new SocialMediaGenerator();
        generator.Initialize(textPosts, comments, images, userData);
        generator.GenerateWebsite();
        posts = generator.content.posts;
       
    }

    private void LoadPosts()
    {
        foreach (var post in posts)
        {
            if (post is SocialMediaTextPost textPost)
            {
                string userName = userLibrary[textPost.posterID].profileName;
                string handle = userLibrary[textPost.posterID].handle;
                Sprite profilePic = userLibrary[textPost.posterID].profilePicture;
                string postText = textPostLibrary[textPost.postID];
                List<SocialMediaComment> comments = textPost.comments;
                Instantiate(textPostContainer, contentParent).InitializeTextPost(userName, handle, profilePic, postText, comments);

            }
            else if (post is SocialMediaImagePost imagePost)
            {
                string userName = userLibrary[imagePost.posterID].profileName;
                string handle = userLibrary[imagePost.posterID].handle;
                Sprite profilePic = userLibrary[imagePost.posterID].profilePicture;
                Sprite imageContent = imagePostLibrary[imagePost.postImageID].image;
                string caption = imagePostLibrary[imagePost.postImageID].caption;
                List<SocialMediaComment> comments = imagePost.comments;
                Instantiate(imagePostContainer, contentParent).InitializeImagePost(userName, handle, profilePic, imageContent, caption, comments);
            }
        }
        OnSiteLoaded.RaiseEvent();
    }
    private void InitLibraries()
    {
        userLibrary = userData.GetUserLibrary();
        commentsLibrary = comments.GetTextContentLibrary();
        textPostLibrary = textPosts.GetTextContentLibrary();
        imagePostLibrary = images.GetImageContentLibrary();
    }


}
