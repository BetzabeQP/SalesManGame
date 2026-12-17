namespace SalesManGame;

public class FreeRange : Card
{
    public override string GetCardPicture()
    {
        return "FreeRange";
    }

    public override string GetDescription()
    {
        return "Lower doubt by 1 and multiply the total points by 2";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Free Range";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netDoubt -= 1;
        results.netPointMultiplyer *= 1.02f;
    }
}