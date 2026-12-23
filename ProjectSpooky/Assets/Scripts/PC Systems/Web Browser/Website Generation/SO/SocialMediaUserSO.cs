using System.Collections.Generic;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SocialMediaUserSO", menuName = "Hello, How Are You?/PC/Website Generation/SocialMediaUserSO")]

public class SocialMediaUserSO:ScriptableObject
{
    public List<SocialMediaUserData> userNames;

    public Dictionary<int, SocialMediaUserData> GetUserLibrary()
    {
        Dictionary<int, SocialMediaUserData> userData = new Dictionary<int, SocialMediaUserData>();

        for(int i = 0; i < userNames.Count; i++)
        {
            userData.Add(i, userNames[i]);
        }
        return userData;
    }
}

[Serializable]
public class SocialMediaUserData
{
    public string profileName;
    public string handle;
    public Sprite profilePicture;
}
