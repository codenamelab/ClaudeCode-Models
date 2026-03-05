using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ClaudeCode.Models;

namespace ClaudeCode.Data;

public class ClaudeDbContext : DbContext
{
    public DbSet<AgentEvent> AgentEvents { get; set; }

    public ClaudeDbContext(DbContextOptions<ClaudeDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AgentEvent>(entity =>
        {
            entity.ToTable("AgentEvents");
            entity.HasKey(e => e.Uuid);

            // Configure the self-referencing relationship (Parent -> Child events)
            entity.HasOne(e => e.ParentEvent)
                  .WithMany()
                  .HasForeignKey(e => e.ParentUuid)
                  .OnDelete(DeleteBehavior.Restrict);

            // Make ProgressData an owned type (embedded in the AgentEvents table)
            entity.OwnsOne(e => e.Data, data =>
            {
                data.Property(d => d.Type).HasColumnName("DataType");
                data.Property(d => d.HookEvent).HasColumnName("DataHookEvent");
                data.Property(d => d.HookName).HasColumnName("DataHookName");
                data.Property(d => d.Command).HasColumnName("DataCommand");
            });

            // Make AgentMessage an owned type
            entity.OwnsOne(e => e.Message, msg =>
            {
                msg.Property(m => m.Id).HasColumnName("MessageId");
                msg.Property(m => m.Role).HasColumnName("MessageRole");
                msg.Property(m => m.Type).HasColumnName("MessageType");
                msg.Property(m => m.Model).HasColumnName("MessageModel");
                msg.Property(m => m.StopReason).HasColumnName("MessageStopReason");

                // Convert the complex List<ContentBlock> to a JSON string for the database
                var jsonOptions = new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };
                
                msg.Property(m => m.Content)
                   .HasColumnName("MessageContent")
                   .HasConversion(
                       v => JsonSerializer.Serialize(v, jsonOptions),
                       v => JsonSerializer.Deserialize<List<ContentBlock>>(v, jsonOptions) ?? new List<ContentBlock>()
                   );

                // Nested owned type for Usage metrics
                msg.OwnsOne(m => m.Usage, usage =>
                {
                    usage.Property(u => u.InputTokens).HasColumnName("UsageInputTokens");
                    usage.Property(u => u.OutputTokens).HasColumnName("UsageOutputTokens");
                    usage.Property(u => u.CacheCreationInputTokens).HasColumnName("UsageCacheCreation");
                    usage.Property(u => u.CacheReadInputTokens).HasColumnName("UsageCacheRead");
                });
            });
        });
    }
}