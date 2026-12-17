namespace SalesManGame;

public class Convencing : Card
{
    public override string GetCardPicture()
    {
        return "Conviencing";
    }

    public override string GetDescription()
    {
        return "Deal 15 points and lower doubt by 5";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Conviencing";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 15;
        results.netDoubt -=5;
    }
}