namespace SalesManGame;

public class Leo : Card
{
    public override string GetCardPicture()
    {
        return "Leo";
    }

    public override string GetDescription()
    {
        return "Deal 5 points and multiply the total points by 8";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Such a Leo";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 5;
        results.netPointMultiplyer *= 1.08f;
    }
}