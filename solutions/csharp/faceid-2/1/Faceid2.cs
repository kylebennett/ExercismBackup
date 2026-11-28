using System;
using System.Collections.Generic;

public class FacialFeatures
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }

    public override bool Equals(object other)
    {
        if (other == null) return false;
        return EyeColor == (other as FacialFeatures).EyeColor && PhiltrumWidth == (other as FacialFeatures).PhiltrumWidth;
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(EyeColor, PhiltrumWidth);
    }
}

public class Identity
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }

    public override bool Equals(object other)
    {
        if (other == null) return false;
        return Email == (other as Identity).Email && FacialFeatures.Equals((other as Identity).FacialFeatures);
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(Email, FacialFeatures);
    }

    public static bool operator ==(Identity left, Identity right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Identity left, Identity right)
    {
        return !Equals(left, right);
    }
}

public class Authenticator
{
    private readonly HashSet<Identity> _registered = [];
    
    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB) => faceA.Equals(faceB);

    public bool IsAdmin(Identity identity)
    {
        return identity.Email == "admin@exerc.ism" && identity.FacialFeatures.EyeColor == "green" &&
            identity.FacialFeatures.PhiltrumWidth == 0.9m;
    }

    public bool Register(Identity identity) => _registered.Add(identity);
    
    public bool IsRegistered(Identity identity) => _registered.Contains(identity);

    public static bool AreSameObject(Identity identityA, Identity identityB) => ReferenceEquals(identityA, identityB);
}
