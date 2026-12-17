namespace SalesManGame;

public class GlutenFree : Card
{
    public override string GetCardPicture()
    {
        return "GlutenFree";
    }

    public override string GetDescription()
    {
        return "Lowers doubt by 7 and multiply the total points by 5";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Gluten Free";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPointMultiplyer *=  1.05f;
        results.netDoubt -=7;
    }
}