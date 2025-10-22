using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QuanLyDuAn.API.Models;

public partial class QuanLyDuAnDbContext : DbContext
{
    public QuanLyDuAnDbContext(DbContextOptions<QuanLyDuAnDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Cost> Costs { get; set; }

    public virtual DbSet<CostCategory> CostCategories { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Milestone> Milestones { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectCodeRule> ProjectCodeRules { get; set; }

    public virtual DbSet<ProjectMember> ProjectMembers { get; set; }

    public virtual DbSet<ProjectMemberHistory> ProjectMemberHistories { get; set; }

    public virtual DbSet<ProjectRole> ProjectRoles { get; set; }

    public virtual DbSet<ProjectType> ProjectTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<TaskDb> TaskDbs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Audit_Lo__3213E83F59500FD3");

            entity.ToTable("Audit_Logs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActionType)
                .HasMaxLength(255)
                .HasColumnName("action_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Details).HasColumnName("details");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .HasColumnName("ip_address");
            entity.Property(e => e.TargetId)
                .HasMaxLength(255)
                .HasColumnName("target_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Audit_Log__user___4D5F7D71");
        });

        modelBuilder.Entity<Cost>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Costs__3213E83F763BA4E8");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.CostCategoryId).HasColumnName("cost_category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IncurredDate).HasColumnName("incurred_date");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");

            entity.HasOne(d => d.CostCategory).WithMany(p => p.Costs)
                .HasForeignKey(d => d.CostCategoryId)
                .HasConstraintName("FK__Costs__cost_cate__45BE5BA9");

            entity.HasOne(d => d.Project).WithMany(p => p.Costs)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Costs__project_i__44CA3770");
        });

        modelBuilder.Entity<CostCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cost_Cat__3213E83FD665EED2");

            entity.ToTable("Cost_Categories");

            entity.HasIndex(e => e.Name, "UQ__Cost_Cat__72E12F1B9481F57E").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3213E83F09E9E09C");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CustomerType)
                .HasMaxLength(50)
                .HasColumnName("customer_type");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3213E83FD39546A3");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Milestone>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Mileston__3213E83F0D5571B5");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.ProgressPercentage)
                .HasDefaultValue(0)
                .HasColumnName("progress_percentage");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");

            entity.HasOne(d => d.Project).WithMany(p => p.Milestones)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Milestone__proje__32AB8735");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Projects__3213E83F38D75C1F");

            entity.ToTable(tb => tb.HasTrigger("trg_Projects_Update"));

            entity.HasIndex(e => e.ProjectCode, "UQ__Projects__891B3A6FBFDA9CCC").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActualEndDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("actual_end_date");
            entity.Property(e => e.Budget)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("budget");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.ProgressPercentage)
                .HasDefaultValue(0)
                .HasColumnName("progress_percentage");
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(100)
                .HasColumnName("project_code");
            entity.Property(e => e.ProjectTypeId).HasColumnName("project_type_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Customer).WithMany(p => p.Projects)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Projects__custom__1DB06A4F");

            entity.HasOne(d => d.ProjectType).WithMany(p => p.Projects)
                .HasForeignKey(d => d.ProjectTypeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Projects__projec__1EA48E88");
        });

        modelBuilder.Entity<ProjectCodeRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Project___3213E83F780D11BC");

            entity.ToTable("Project_Code_Rules");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ElementKey)
                .HasMaxLength(100)
                .HasColumnName("element_key");
            entity.Property(e => e.ElementType)
                .HasMaxLength(50)
                .HasColumnName("element_type");
            entity.Property(e => e.ElementValue)
                .HasMaxLength(50)
                .HasColumnName("element_value");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Project___3213E83F0AF0099A");

            entity.ToTable("Project_Members");

            entity.HasIndex(e => new { e.ProjectId, e.UserId }, "UK_Project_User").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.JoinDate).HasColumnName("join_date");
            entity.Property(e => e.LeaveDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("leave_date");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.ProjectRoleId).HasColumnName("project_role_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Project_M__proje__2739D489");

            entity.HasOne(d => d.ProjectRole).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.ProjectRoleId)
                .HasConstraintName("FK__Project_M__proje__29221CFB");

            entity.HasOne(d => d.User).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Project_M__user___282DF8C2");
        });

        modelBuilder.Entity<ProjectMemberHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Project___3213E83F0A88FE8E");

            entity.ToTable("Project_Member_History");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .HasColumnName("action");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedByUserId).HasColumnName("changed_by_user_id");
            entity.Property(e => e.Details).HasColumnName("details");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.ProjectMemberHistoryChangedByUsers)
                .HasForeignKey(d => d.ChangedByUserId)
                .HasConstraintName("FK__Project_M__chang__2EDAF651");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectMemberHistories)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Project_M__proje__2CF2ADDF");

            entity.HasOne(d => d.User).WithMany(p => p.ProjectMemberHistoryUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Project_M__user___2DE6D218");
        });

        modelBuilder.Entity<ProjectRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Project___3213E83F89F3EDAD");

            entity.ToTable("Project_Roles");

            entity.HasIndex(e => e.Name, "UQ__Project___72E12F1BDF8CFEA9").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<ProjectType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Project___3213E83F845DC793");

            entity.ToTable("Project_Types");

            entity.HasIndex(e => e.Name, "UQ__Project___72E12F1B0B11C12C").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3213E83F763CEFF6");

            entity.HasIndex(e => e.RoleName, "UQ__Roles__783254B1CC72C7EB").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("PK__System_S__DFD83CAE33AFAF10");

            entity.ToTable("System_Settings");

            entity.Property(e => e.Key)
                .HasMaxLength(100)
                .HasColumnName("key");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<TaskDb>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TaskDb__3213E83F0F4E442C");

            entity.ToTable("TaskDb", tb => tb.HasTrigger("trg_TaskDb_Update"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AssigneeId).HasColumnName("assignee_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DueDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("due_date");
            entity.Property(e => e.MilestoneId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("milestone_id");
            entity.Property(e => e.ParentTaskId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("parent_task_id");
            entity.Property(e => e.Priority)
                .HasDefaultValue(2)
                .HasColumnName("priority");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Assignee).WithMany(p => p.TaskDbs)
                .HasForeignKey(d => d.AssigneeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__TaskDb__assignee__3D2915A8");

            entity.HasOne(d => d.Milestone).WithMany(p => p.TaskDbs)
                .HasForeignKey(d => d.MilestoneId)
                .HasConstraintName("FK__TaskDb__mileston__3C34F16F");

            entity.HasOne(d => d.ParentTask).WithMany(p => p.InverseParentTask)
                .HasForeignKey(d => d.ParentTaskId)
                .HasConstraintName("FK__TaskDb__parent_t__3E1D39E1");

            entity.HasOne(d => d.Project).WithMany(p => p.TaskDbs)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__TaskDb__project___3B40CD36");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83F14EFC680");

            entity.ToTable(tb => tb.HasTrigger("trg_Users_Update"));

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E616487EE8B65").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC5724BB6369C").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AvatarUrl)
                .HasMaxLength(255)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("avatar_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");

            entity.HasOne(d => d.Department).WithMany(p => p.Users)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Users__departmen__0F624AF8");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Users__role_id__10566F31");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
