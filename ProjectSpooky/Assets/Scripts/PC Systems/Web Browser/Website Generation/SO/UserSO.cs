using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UserSO", menuName = "Hello, How Are You?/PC/Website Generation/UserSO")]
public class UserSO : ScriptableObject
{
    public List<string> users;
    public Dictionary<int, string> GetUserLibrary()
    {
        Dictionary<int, string> userData = new Dictionary<int, string>();

        for (int i = 0; i < users.Count; i++)
        {
            userData.Add(i, users[i]);
        }
        return userData;
    }
}
