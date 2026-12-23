using System;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

[Serializable]
public class SocialMediaGenerator : IWebsiteGenerator
{
    public int maxPosts = 15;
    public SocialMediaContent content;

    private Dictionary<int, string> textPosts;
    private Dictionary<int, string> comments;
    private Dictionary<int, ImagePostData> imagePosts;
    private Dictionary<int, SocialMediaUserData> users;

    public void Initialize(TextContentSO textPosts_, TextContentSO comments_, ImageContentSO imagePosts_, SocialMediaUserSO users)
    {
        this.textPosts = textPosts_.GetTextContentLibrary();
        this.comments = comments_.GetTextContentLibrary();
        this.imagePosts = imagePosts_.GetImageContentLibrary();
        this.users = users.GetUserLibrary();
    }


    public void GenerateWebsite()
    {
        content = new SocialMediaContent();
        content.posts = new List<SocialMediaPost>();

        List<int> availableTextPosts = new List<int>(textPosts.Keys);
        List<int> availableImagePosts = new List<int>(imagePosts.Keys);

        for (int i = 0; i < maxPosts; i++)
        {
            if (availableTextPosts.Count == 0 && availableImagePosts.Count == 0)
                break;

            int posterID = UnityEngine.Random.Range(0, users.Count);

            int commentCount = users.Count > 1 ? UnityEngine.Random.Range(0, 4) : 0;
            int[] commenters = new int[commentCount];
            int[] commentTexts = new int[commentCount];

            for (int j = 0; j < commentCount; j++)
            {
                do
                {
                    commenters[j] = GetRandomCommenter();
                }
                while (commenters[j] == posterID);

                commentTexts[j] = UnityEngine.Random.Range(0, comments.Count);
            }

            bool useTextPost = availableImagePosts.Count == 0 ||
                (availableTextPosts.Count > 0 && UnityEngine.Random.Range(0, 2) == 0);

            if (useTextPost)
            {
                int index = UnityEngine.Random.Range(0, availableTextPosts.Count);
                int textPostID = availableTextPosts[index];
                availableTextPosts.RemoveAt(index);

                content.posts.Add(GenerateTextPost(posterID, textPostID, commenters, commentTexts));
            }
            else
            {
                int index = UnityEngine.Random.Range(0, availableImagePosts.Count);
                int imagePostID = availableImagePosts[index];
                availableImagePosts.RemoveAt(index);

                content.posts.Add(GenerateImagePost(posterID, imagePostID, commenters, commentTexts));
            }
        }
    }

    private int GetRandomCommenter()
    {
        return UnityEngine.Random.Range(0, users.Count);
    }

    private SocialMediaImagePost GenerateImagePost(int userID, int imageID, int[] commenters, int[] comments)
    {
        SocialMediaImagePost imagePost = new SocialMediaImagePost();
        imagePost.posterID = userID;
        imagePost.postImageID = imageID;
        List<SocialMediaComment> commentsToAdd = new List<SocialMediaComment>();
        for (int i = 0; i < commenters.Length; i++)
        {
            SocialMediaComment comment = new SocialMediaComment();
            comment.profileID = commenters[i];
            comment.commentID = comments[i];
            commentsToAdd.Add(comment);
        }
        imagePost.comments = commentsToAdd;
        return imagePost;

    }

    private SocialMediaTextPost GenerateTextPost(int userID, int textPostID, int[] commenters, int[] comments)
    {
        SocialMediaTextPost textPost = new SocialMediaTextPost();
        textPost.posterID = userID;
        textPost.postID = textPostID;
        List<SocialMediaComment> commentsToAdd = new List<SocialMediaComment>();
        for (int i = 0; i < commenters.Length; i++)
        {
            SocialMediaComment comment = new SocialMediaComment();
            comment.profileID = commenters[i];
            comment.commentID = comments[i];
            commentsToAdd.Add(comment);
        }
        textPost.comments = commentsToAdd;
        return textPost;
    }
}


[Serializable]
public class SocialMediaContent
{
    public List<SocialMediaPost> posts;
}
