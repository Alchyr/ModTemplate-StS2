using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using ContentMod.ContentModCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace ContentMod.ContentModCode.Cards;

/// <summary>
/// This is the base class for your mod's cards, which is set up to load the card's images from your mod's resources.
/// When creating a card, right-click the Cards folder and create a new file with the Custom Card template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// You will need to mark the cards you create with a <see cref="PoolAttribute"/>.
/// </summary>
public abstract class ContentModCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    //This image will be used in the card inspection screen. If not provided, PortraitPath is used as the fallback.
    //If you wish to only provide high resolution images, adjust the PortraitPath method to also call BigCardImagePath.
    protected override string PortraitPngPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
    
    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190
    //Note that images will be re-scaled to fit; matching the aspect ratio is most important.
    
    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
}