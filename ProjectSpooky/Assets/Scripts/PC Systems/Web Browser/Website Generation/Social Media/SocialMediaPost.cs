using System;
using System.Collections.Generic;

[Serializable]
public abstract class SocialMediaPost
{
    public int posterID;
    public List<SocialMediaComment> comments;
}
