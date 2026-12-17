namespace SalesManGame;

public class Mechanic : Card
{
    public override string GetCardPicture()
    {
        return "MechSpecial";
    }

    public override string GetDescription()
    {
        return "Lower doubt by 5";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Mechanic's Special";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netDoubt -= 5;
    }
}