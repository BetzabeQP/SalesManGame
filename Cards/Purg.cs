namespace SalesManGame;

public class Purg : Card
{
    public override string GetCardPicture()
    {
        return "BodyPurging";
    }

    public override string GetDescription()
    {
        return "Lowers doubt by 2";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Body is purging";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netDoubt -=2;
    }
}