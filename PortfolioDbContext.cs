using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PortfolioSchema;

public class PortfolioDbContext : DbContext
{
    public DbSet<Users> Userss { get; set; }
    public DbSet<OauthIdentity> OauthIdentitys { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<ConsentRecord> ConsentRecords { get; set; }
    public DbSet<Category> Categorys { get; set; }
    public DbSet<University> Universitys { get; set; }
    public DbSet<Supervisor> Supervisors { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectParticipant> ProjectParticipants { get; set; }
    public DbSet<Asset> Assets { get; set; }
    public DbSet<ProjectContentBlock> ProjectContentBlocks { get; set; }
    public DbSet<ProjectTag> ProjectTags { get; set; }
    public DbSet<FavoriteProject> FavoriteProjects { get; set; }
    public DbSet<ProfileSection> ProfileSections { get; set; }
    public DbSet<ProfileSectionProject> ProfileSectionProjects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>().HasKey(e => e.Id);
        modelBuilder.Entity<OauthIdentity>().HasKey(e => e.Id);
        modelBuilder.Entity<UserRole>().HasKey(e => new { e.UserId, e.Role });
        modelBuilder.Entity<ConsentRecord>().HasKey(e => e.Id);
        modelBuilder.Entity<Category>().HasKey(e => e.Id);
        modelBuilder.Entity<University>().HasKey(e => e.Id);
        modelBuilder.Entity<Supervisor>().HasKey(e => e.Id);
        modelBuilder.Entity<Tag>().HasKey(e => e.Id);
        modelBuilder.Entity<Project>().HasKey(e => e.Id);
        modelBuilder.Entity<ProjectParticipant>().HasKey(e => e.Id);
        modelBuilder.Entity<Asset>().HasKey(e => e.Id);
        modelBuilder.Entity<ProjectContentBlock>().HasKey(e => e.Id);
        modelBuilder.Entity<ProjectTag>().HasKey(e => new { e.ProjectId, e.TagId });
        modelBuilder.Entity<FavoriteProject>().HasKey(e => new { e.UserId, e.ProjectId });
        modelBuilder.Entity<ProfileSection>().HasKey(e => e.Id);
        modelBuilder.Entity<ProfileSectionProject>().HasKey(e => new { e.SectionId, e.ProjectId });
        modelBuilder.Entity<OauthIdentity>().HasOne(e => e.Users0).WithMany().HasForeignKey(e => e.UserId);
        modelBuilder.Entity<UserRole>().HasOne(e => e.Users1).WithMany().HasForeignKey(e => e.UserId);
        modelBuilder.Entity<UserRole>().HasOne(e => e.Users2).WithMany().HasForeignKey(e => e.GrantedBy);
        modelBuilder.Entity<ConsentRecord>().HasOne(e => e.Users3).WithMany().HasForeignKey(e => e.UserId);
        modelBuilder.Entity<Tag>().HasOne(e => e.Users4).WithMany().HasForeignKey(e => e.CreatedBy);
        modelBuilder.Entity<University>().HasOne(e => e.Users5).WithMany().HasForeignKey(e => e.CreatedBy);
        modelBuilder.Entity<Supervisor>().HasOne(e => e.Users6).WithMany().HasForeignKey(e => e.CreatedBy);
        modelBuilder.Entity<Project>().HasOne(e => e.Users7).WithMany().HasForeignKey(e => e.OwnerId);
        modelBuilder.Entity<Project>().HasOne(e => e.University8).WithMany().HasForeignKey(e => e.UniversityId);
        modelBuilder.Entity<Project>().HasOne(e => e.Supervisor9).WithMany().HasForeignKey(e => e.SupervisorId);
        modelBuilder.Entity<Project>().HasOne(e => e.Category10).WithMany().HasForeignKey(e => e.CategoryId);
        modelBuilder.Entity<Project>().HasOne(e => e.Asset11).WithMany().HasForeignKey(e => e.CoverAssetId);
        modelBuilder.Entity<ProjectParticipant>().HasOne(e => e.Project12).WithMany().HasForeignKey(e => e.ProjectId);
        modelBuilder.Entity<ProjectParticipant>().HasOne(e => e.Users13).WithMany().HasForeignKey(e => e.UserId);
        modelBuilder.Entity<Asset>().HasOne(e => e.Users14).WithMany().HasForeignKey(e => e.UploaderId);
        modelBuilder.Entity<ProjectContentBlock>().HasOne(e => e.Project15).WithMany().HasForeignKey(e => e.ProjectId);
        modelBuilder.Entity<ProjectContentBlock>().HasOne(e => e.Asset16).WithMany().HasForeignKey(e => e.AssetId);
        modelBuilder.Entity<ProjectTag>().HasOne(e => e.Project17).WithMany().HasForeignKey(e => e.ProjectId);
        modelBuilder.Entity<ProjectTag>().HasOne(e => e.Tag18).WithMany().HasForeignKey(e => e.TagId);
        modelBuilder.Entity<FavoriteProject>().HasOne(e => e.Users19).WithMany().HasForeignKey(e => e.UserId);
        modelBuilder.Entity<FavoriteProject>().HasOne(e => e.Project20).WithMany().HasForeignKey(e => e.ProjectId);
        modelBuilder.Entity<ProfileSection>().HasOne(e => e.Users21).WithMany().HasForeignKey(e => e.OwnerId);
        modelBuilder.Entity<ProfileSectionProject>().HasOne(e => e.ProfileSection22).WithMany().HasForeignKey(e => e.SectionId);
        modelBuilder.Entity<ProfileSectionProject>().HasOne(e => e.Project23).WithMany().HasForeignKey(e => e.ProjectId);
    }
}

[Table("users")]
public class Users
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("name", TypeName = "varchar(150)")]
    public string Name { get; set; } = "";
    [Column("avatar_url", TypeName = "text")]
    public string? AvatarUrl { get; set; }
    [Column("profile_fields", TypeName = "jsonb")]
    public string ProfileFields { get; set; } = "";
    [Column("status", TypeName = "varchar(20)")]
    public string Status { get; set; } = "";
    [Column("created_at", TypeName = "timestamptz")]
    public DateTimeOffset CreatedAt { get; set; }
    [Column("last_login_at", TypeName = "timestamptz")]
    public DateTimeOffset? LastLoginAt { get; set; }
}

[Table("oauth_identity")]
public class OauthIdentity
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("user_id", TypeName = "bigint")]
    public long UserId { get; set; }
    [Column("provider", TypeName = "varchar(50)")]
    public string Provider { get; set; } = "";
    [Column("subject_id", TypeName = "varchar(255)")]
    public string SubjectId { get; set; } = "";
    [Column("created_at", TypeName = "timestamptz")]
    public DateTimeOffset CreatedAt { get; set; }
    public Users? Users0 { get; set; }
}

[Table("user_role")]
public class UserRole
{
    [Column("user_id", TypeName = "bigint")]
    public long UserId { get; set; }
    [Column("role", TypeName = "varchar(30)")]
    public string Role { get; set; } = "";
    [Column("granted_by", TypeName = "bigint")]
    public long? GrantedBy { get; set; }
    [Column("granted_at", TypeName = "timestamptz")]
    public DateTimeOffset GrantedAt { get; set; }
    public Users? Users1 { get; set; }
    public Users? Users2 { get; set; }
}

[Table("consent_record")]
public class ConsentRecord
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("user_id", TypeName = "bigint")]
    public long UserId { get; set; }
    [Column("type", TypeName = "varchar(50)")]
    public string Type { get; set; } = "";
    [Column("document_version", TypeName = "varchar(50)")]
    public string DocumentVersion { get; set; } = "";
    [Column("granted_at", TypeName = "timestamptz")]
    public DateTimeOffset GrantedAt { get; set; }
    [Column("revoked_at", TypeName = "timestamptz")]
    public DateTimeOffset? RevokedAt { get; set; }
    [Column("ip", TypeName = "inet")]
    public string? Ip { get; set; }
    [Column("user_agent", TypeName = "text")]
    public string? UserAgent { get; set; }
    public Users? Users3 { get; set; }
}

[Table("category")]
public class Category
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("name", TypeName = "varchar(100)")]
    public string Name { get; set; } = "";
}

[Table("university")]
public class University
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("name", TypeName = "varchar(100)")]
    public string Name { get; set; } = "";
    [Column("created_by", TypeName = "bigint")]
    public long? CreatedBy { get; set; }
    public Users? Users5 { get; set; }
}

[Table("supervisor")]
public class Supervisor
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("name", TypeName = "varchar(100)")]
    public string Name { get; set; } = "";
    [Column("created_by", TypeName = "bigint")]
    public long? CreatedBy { get; set; }
    public Users? Users6 { get; set; }
}

[Table("tag")]
public class Tag
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("name", TypeName = "varchar(100)")]
    public string Name { get; set; } = "";
    [Column("created_by", TypeName = "bigint")]
    public long? CreatedBy { get; set; }
    public Users? Users4 { get; set; }
}

[Table("project")]
public class Project
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("owner_id", TypeName = "bigint")]
    public long OwnerId { get; set; }
    [Column("title", TypeName = "varchar(200)")]
    public string Title { get; set; } = "";
    [Column("cover_asset_id", TypeName = "bigint")]
    public long? CoverAssetId { get; set; }
    [Column("category_id", TypeName = "bigint")]
    public long CategoryId { get; set; }
    [Column("description", TypeName = "text")]
    public string? Description { get; set; }
    [Column("problem_description", TypeName = "text")]
    public string? ProblemDescription { get; set; }
    [Column("solution_description", TypeName = "text")]
    public string? SolutionDescription { get; set; }
    [Column("university_id", TypeName = "bigint")]
    public long? UniversityId { get; set; }
    [Column("supervisor_id", TypeName = "bigint")]
    public long? SupervisorId { get; set; }
    [Column("academic_year", TypeName = "smallint")]
    public short? AcademicYear { get; set; }
    [Column("status", TypeName = "varchar(20)")]
    public string Status { get; set; } = "";
    [Column("published_at", TypeName = "timestamptz")]
    public DateTimeOffset? PublishedAt { get; set; }
    [Column("archived_at", TypeName = "timestamptz")]
    public DateTimeOffset? ArchivedAt { get; set; }
    [Column("hidden_at", TypeName = "timestamptz")]
    public DateTimeOffset? HiddenAt { get; set; }
    [Column("updated_at", TypeName = "timestamptz")]
    public DateTimeOffset UpdatedAt { get; set; }
    public Users? Users7 { get; set; }
    public University? University8 { get; set; }
    public Supervisor? Supervisor9 { get; set; }
    public Category? Category10 { get; set; }
    public Asset? Asset11 { get; set; }
}

[Table("project_participant")]
public class ProjectParticipant
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("project_id", TypeName = "bigint")]
    public long ProjectId { get; set; }
    [Column("user_id", TypeName = "bigint")]
    public long UserId { get; set; }
    [Column("role_title", TypeName = "varchar(150)")]
    public string RoleTitle { get; set; } = "";
    [Column("contribution_text", TypeName = "text")]
    public string? ContributionText { get; set; }
    [Column("invite_status", TypeName = "varchar(20)")]
    public string InviteStatus { get; set; } = "";
    [Column("invited_at", TypeName = "timestamptz")]
    public DateTimeOffset InvitedAt { get; set; }
    [Column("accepted_at", TypeName = "timestamptz")]
    public DateTimeOffset? AcceptedAt { get; set; }
    public Project? Project12 { get; set; }
    public Users? Users13 { get; set; }
}

[Table("asset")]
public class Asset
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("uploader_id", TypeName = "bigint")]
    public long UploaderId { get; set; }
    [Column("type", TypeName = "varchar(20)")]
    public string Type { get; set; } = "";
    [Column("mime_type", TypeName = "varchar(150)")]
    public string MimeType { get; set; } = "";
    [Column("size_bytes", TypeName = "bigint")]
    public long SizeBytes { get; set; }
    [Column("storage_key", TypeName = "text")]
    public string StorageKey { get; set; } = "";
    [Column("checksum", TypeName = "varchar(128)")]
    public string Checksum { get; set; } = "";
    [Column("status", TypeName = "varchar(20)")]
    public string Status { get; set; } = "";
    [Column("created_at", TypeName = "timestamptz")]
    public DateTimeOffset CreatedAt { get; set; }
    public Users? Users14 { get; set; }
}

[Table("project_content_block")]
public class ProjectContentBlock
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("project_id", TypeName = "bigint")]
    public long ProjectId { get; set; }
    [Column("block_type", TypeName = "varchar(20)")]
    public string BlockType { get; set; } = "";
    [Column("sort_order", TypeName = "integer")]
    public int SortOrder { get; set; }
    [Column("text_content", TypeName = "jsonb")]
    public string? TextContent { get; set; }
    [Column("asset_id", TypeName = "bigint")]
    public long? AssetId { get; set; }
    [Column("external_url", TypeName = "text")]
    public string? ExternalUrl { get; set; }
    [Column("settings", TypeName = "jsonb")]
    public string Settings { get; set; } = "";
    [Column("created_at", TypeName = "timestamptz")]
    public DateTimeOffset CreatedAt { get; set; }
    [Column("updated_at", TypeName = "timestamptz")]
    public DateTimeOffset UpdatedAt { get; set; }
    public Project? Project15 { get; set; }
    public Asset? Asset16 { get; set; }
}

[Table("project_tag")]
public class ProjectTag
{
    [Column("project_id", TypeName = "bigint")]
    public long ProjectId { get; set; }
    [Column("tag_id", TypeName = "bigint")]
    public long TagId { get; set; }
    public Project? Project17 { get; set; }
    public Tag? Tag18 { get; set; }
}

[Table("favorite_project")]
public class FavoriteProject
{
    [Column("user_id", TypeName = "bigint")]
    public long UserId { get; set; }
    [Column("project_id", TypeName = "bigint")]
    public long ProjectId { get; set; }
    [Column("created_at", TypeName = "timestamptz")]
    public DateTimeOffset CreatedAt { get; set; }
    public Users? Users19 { get; set; }
    public Project? Project20 { get; set; }
}

[Table("profile_section")]
public class ProfileSection
{
    [Column("id", TypeName = "bigserial")]
    [Key]
    public long Id { get; set; }
    [Column("owner_id", TypeName = "bigint")]
    public long OwnerId { get; set; }
    [Column("name", TypeName = "varchar(150)")]
    public string Name { get; set; } = "";
    [Column("description", TypeName = "varchar(500)")]
    public string? Description { get; set; }
    [Column("sort_order", TypeName = "integer")]
    public int SortOrder { get; set; }
    [Column("created_at", TypeName = "timestamptz")]
    public DateTimeOffset CreatedAt { get; set; }
    [Column("updated_at", TypeName = "timestamptz")]
    public DateTimeOffset UpdatedAt { get; set; }
    public Users? Users21 { get; set; }
}

[Table("profile_section_project")]
public class ProfileSectionProject
{
    [Column("section_id", TypeName = "bigint")]
    public long SectionId { get; set; }
    [Column("project_id", TypeName = "bigint")]
    public long ProjectId { get; set; }
    [Column("sort_order", TypeName = "integer")]
    public int SortOrder { get; set; }
    [Column("added_at", TypeName = "timestamptz")]
    public DateTimeOffset AddedAt { get; set; }
    public ProfileSection? ProfileSection22 { get; set; }
    public Project? Project23 { get; set; }
}
