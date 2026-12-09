using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace PortfolioSchema;
[DbContext(typeof(PortfolioDbContext))]
public class PortfolioModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity("PortfolioSchema.Asset", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("UploaderId");
        });
        modelBuilder.Entity("PortfolioSchema.ConsentRecord", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("UserId");
        });
        modelBuilder.Entity("PortfolioSchema.FavoriteProject", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("UserId");
            b.HasOne("PortfolioSchema.Project").WithMany()
                .HasForeignKey("ProjectId");
        });
        modelBuilder.Entity("PortfolioSchema.OauthIdentity", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("UserId");
        });
        modelBuilder.Entity("PortfolioSchema.ProfileSection", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("OwnerId");
        });
        modelBuilder.Entity("PortfolioSchema.ProfileSectionProject", b =>
        {
            b.HasOne("PortfolioSchema.ProfileSection").WithMany()
                .HasForeignKey("SectionId");
            b.HasOne("PortfolioSchema.Project").WithMany()
                .HasForeignKey("ProjectId");
        });
        modelBuilder.Entity("PortfolioSchema.Project", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("OwnerId");
            b.HasOne("PortfolioSchema.University").WithMany()
                .HasForeignKey("UniversityId");
            b.HasOne("PortfolioSchema.Supervisor").WithMany()
                .HasForeignKey("SupervisorId");
            b.HasOne("PortfolioSchema.Category").WithMany()
                .HasForeignKey("CategoryId");
            b.HasOne("PortfolioSchema.Asset").WithMany()
                .HasForeignKey("CoverAssetId");
        });
        modelBuilder.Entity("PortfolioSchema.ProjectContentBlock", b =>
        {
            b.HasOne("PortfolioSchema.Project").WithMany()
                .HasForeignKey("ProjectId");
            b.HasOne("PortfolioSchema.Asset").WithMany()
                .HasForeignKey("AssetId");
        });
        modelBuilder.Entity("PortfolioSchema.ProjectParticipant", b =>
        {
            b.HasOne("PortfolioSchema.Project").WithMany()
                .HasForeignKey("ProjectId");
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("UserId");
        });
        modelBuilder.Entity("PortfolioSchema.ProjectTag", b =>
        {
            b.HasOne("PortfolioSchema.Project").WithMany()
                .HasForeignKey("ProjectId");
            b.HasOne("PortfolioSchema.Tag").WithMany()
                .HasForeignKey("TagId");
        });
        modelBuilder.Entity("PortfolioSchema.Supervisor", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("CreatedBy");
        });
        modelBuilder.Entity("PortfolioSchema.Tag", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("CreatedBy");
        });
        modelBuilder.Entity("PortfolioSchema.University", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("CreatedBy");
        });
        modelBuilder.Entity("PortfolioSchema.UserRole", b =>
        {
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("UserId");
            b.HasOne("PortfolioSchema.Users").WithMany()
                .HasForeignKey("GrantedBy");
        });
    }
}
