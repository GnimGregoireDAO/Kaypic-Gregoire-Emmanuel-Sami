using KayPic.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KayPic.Data
{
    public class ApplicationDbContext : IdentityDbContext<Persona>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Entités de l'application
        public DbSet<Player> Players { get; set; } = default!;
        public DbSet<Parent> Parents { get; set; } = default!;
        public DbSet<TeamManager> TeamManagers { get; set; } = default!;
        public DbSet<TeamSeason> TeamSeasons { get; set; } = default!;
        public DbSet<News> News { get; set; } = default!;
        public DbSet<Location> Location { get; set; } = default!;
        public DbSet<MessagingChat> MessagingChats { get; set; } = default!;
        public DbSet<MessagingPersona> MessagingPersonas { get; set; } = default!;
        public DbSet<MessagingChatPersona> MessagingChatPersonas { get; set; } = default!;
        public DbSet<MessagingChatPersonaMessage> MessagingChatPersonaMessages { get; set; } = default!;
        public DbSet<MessagingMedia> MessagingMedias { get; set; } = default!;
        public DbSet<ChatMessage> ChatMessages { get; set; } = default!;
        public DbSet<Match> Matches { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Relations Persona =====
            modelBuilder.Entity<Player>()
                .HasOne(p => p.Persona)
                .WithMany()
                .HasForeignKey(p => p.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Parent>()
                .HasOne(p => p.Persona)
                .WithMany()
                .HasForeignKey(p => p.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeamManager>()
                .HasOne(tm => tm.Persona)
                .WithMany()
                .HasForeignKey(tm => tm.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations MessagingChat =====
            modelBuilder.Entity<MessagingChat>()
                .HasOne(mc => mc.mc_team_season)
                .WithMany()
                .HasForeignKey(mc => mc.mc_team_season_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MessagingChat>()
                .HasOne(mc => mc.created_by_mp)
                .WithMany()
                .HasForeignKey(mc => mc.created_by_mp_id)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations MessagingChatPersona =====
            modelBuilder.Entity<MessagingChatPersona>()
                .HasOne(mcp => mcp.mcp_ts)
                .WithMany()
                .HasForeignKey(mcp => mcp.mcp_ts_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MessagingChatPersona>()
                .HasOne(mcp => mcp.mcp_mc)
                .WithMany()
                .HasForeignKey(mcp => mcp.mcp_mc_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MessagingChatPersona>()
                .HasOne(mcp => mcp.mcp_mp)
                .WithMany()
                .HasForeignKey(mcp => mcp.mcp_mp_id)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations MessagingMedia =====
            modelBuilder.Entity<MessagingMedia>()
                .HasOne(mm => mm.mm_ts)
                .WithMany()
                .HasForeignKey(mm => mm.mm_ts_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MessagingMedia>()
                .HasOne(mm => mm.mm_mcp)
                .WithMany()
                .HasForeignKey(mm => mm.mm_mcp_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MessagingMedia>()
                .HasOne(mm => mm.created_by_mp)
                .WithMany()
                .HasForeignKey(mm => mm.created_by_mp_id)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations News =====
            modelBuilder.Entity<News>()
                .HasOne(n => n.news_ts)
                .WithMany()
                .HasForeignKey(n => n.news_ts_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<News>()
                .HasOne(n => n.author_mp)
                .WithMany()
                .HasForeignKey(n => n.author_mp_id)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations MessagingChatPersonaMessage =====
            modelBuilder.Entity<MessagingChatPersonaMessage>()
                .HasOne<MessagingChatPersona>()
                .WithMany()
                .HasForeignKey("mcpm_mcp_id")
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations ChatMessage =====
            modelBuilder.Entity<ChatMessage>()
                .HasOne(cm => cm.TeamSeason)
                .WithMany()
                .HasForeignKey(cm => cm.team_season_id)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Relations Match =====
            modelBuilder.Entity<Match>()
                .HasOne(m => m.HomeTeam)
                .WithMany()
                .HasForeignKey(m => m.home_team_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.AwayTeam)
                .WithMany()
                .HasForeignKey(m => m.away_team_id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}