namespace KayPic.Models
{
    /// <summary>
    /// Types d'organisations supportées par KayPic
    /// </summary>
    public enum OrganizationType
    {
        /// <summary>
        /// Club sportif (soccer, basketball, hockey, etc.)
        /// </summary>
        SportsClub = 0,
        
        /// <summary>
        /// Organisation communautaire (centre communautaire, association de quartier, etc.)
        /// </summary>
        CommunityOrganization = 1,
        
        /// <summary>
        /// Groupe de loisirs (club de lecture, groupe de randonnée, etc.)
        /// </summary>
        RecreationalGroup = 2,
        
        /// <summary>
        /// Académie ou école (académie de danse, école de musique, etc.)
        /// </summary>
        Academy = 3,
        
        /// <summary>
        /// Club social (club d'échecs, club de jeux de société, etc.)
        /// </summary>
        SocialClub = 4,
        
        /// <summary>
        /// Organisation caritative ou bénévole
        /// </summary>
        CharityOrganization = 5,
        
        /// <summary>
        /// Autre type d'organisation
        /// </summary>
        Other = 99
    }
}
