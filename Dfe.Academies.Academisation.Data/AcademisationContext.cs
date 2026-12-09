using System.Data;
using System.Text.Json;
using Dfe.Academies.Academisation.Domain.ApplicationAggregate;
using Dfe.Academies.Academisation.Domain.ApplicationAggregate.Schools;
using Dfe.Academies.Academisation.Domain.ApplicationAggregate.Trusts;
using Dfe.Academies.Academisation.Domain.CompleteTransmissionLog;
using Dfe.Academies.Academisation.Domain.ConversionAdvisoryBoardDecisionAggregate;
using Dfe.Academies.Academisation.Domain.Core.ConversionAdvisoryBoardDecisionAggregate;
using Dfe.Academies.Academisation.Domain.Core.ProjectAggregate;
using Dfe.Academies.Academisation.Domain.Core.ProjectAggregate.SchoolImprovemenPlans;
using Dfe.Academies.Academisation.Domain.FormAMatProjectAggregate;
using Dfe.Academies.Academisation.Domain.OpeningDateHistoryAggregate;
using Dfe.Academies.Academisation.Domain.ProjectAggregate;
using Dfe.Academies.Academisation.Domain.ProjectGroupsAggregate;
using Dfe.Academies.Academisation.Domain.SeedWork;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.Domain.TransferProjectAggregate;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.IdentityModel.Tokens;

namespace Dfe.Academies.Academisation.Data;

public class AcademisationContext(DbContextOptions<AcademisationContext> options, IMediator mediator) : DbContext(options), IUnitOfWork
{
	public const string DEFAULT_SCHEMA = "academisation";
	const string Assigned_User_Id = "AssignedUserId";
	const string Assigned_User_Email_Address = "AssignedUserEmailAddress";
	const string Assigned_User_Full_Name = "AssignedUserFullName";

	private IDbContextTransaction _currentTransaction;

	public IDbContextTransaction GetCurrentTransaction() => _currentTransaction;

	public bool HasActiveTransaction => _currentTransaction != null;

	public DbSet<OpeningDateHistory> OpeningDateHistories { get; set; }


	public DbSet<Application> Applications { get; set; } = null!;
	public DbSet<Contributor> Contributors { get; set; } = null!;
	public DbSet<School> Schools { get; set; } = null!;
	public DbSet<Loan> SchoolLoans { get; set; } = null!;
	public DbSet<Lease> SchoolLeases { get; set; } = null!;

	public DbSet<JoinTrust> JoinTrusts { get; set; } = null!;
	public DbSet<FormTrust> FormTrusts { get; set; } = null!;

	public DbSet<Project> Projects { get; set; } = null!;
	public DbSet<ProjectNote> ProjectNotes { get; set; } = null!;
	public DbSet<ConversionAdvisoryBoardDecision> ConversionAdvisoryBoardDecisions { get; set; } = null!;
	public DbSet<CompleteTransmissionLog> CompleteTransmissionLogs { get; set; } = null!;

	public DbSet<TransferProject> TransferProjects { get; set; } = null!;
	public DbSet<ProjectGroup> ProjectGroups { get; set; } = null!;

	public DbSet<SignificantChangeProject> SignificantChangeProjects { get; set; } = null!;
	public DbSet<SignificantChangeApplicationTransmissionLog> SignificantChangeApplicationTransmissionLogs { get; set; } = null!;

	public override int SaveChanges()
	{
		SetModifiedAndCreatedDates();
		return base.SaveChanges();
	}

	public IExecutionStrategy CreateExecutionStrategy()
	{
		return base.Database.CreateExecutionStrategy();
	}
	public async Task<IDbContextTransaction> BeginTransactionAsync()
	{
		if (_currentTransaction != null) return null!;

		_currentTransaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

		return _currentTransaction;
	}
	public async Task CommitTransactionAsync(IDbContextTransaction transaction)
	{
		if (transaction == null) throw new ArgumentNullException(nameof(transaction));
		if (transaction != _currentTransaction) throw new InvalidOperationException($"Transaction {transaction.TransactionId} is not current");

		try
		{
			await SaveChangesAsync();
			await transaction.CommitAsync();
		}
		catch
		{
			RollbackTransaction();
			throw;
		}
		finally
		{
			if (HasActiveTransaction)
			{
				_currentTransaction.Dispose();
				_currentTransaction = null;
			}
		}
	}
	public void RollbackTransaction()
	{
		try
		{
			_currentTransaction?.Rollback();
		}
		finally
		{
			if (HasActiveTransaction)
			{
				_currentTransaction.Dispose();
				_currentTransaction = null!;
			}
		}
	}

	public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
	{
		await DispatchDomainEventsAsync();
		SetModifiedAndCreatedDates();
		return await base.SaveChangesAsync(cancellationToken);
	}
	public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		await base.SaveChangesAsync(cancellationToken);
		return true;
	}
	private async Task DispatchDomainEventsAsync()
	{
		var domainEntities = ChangeTracker
			.Entries<Entity>()
			.Where(x => x.Entity.DomainEvents != null && x.Entity.DomainEvents.Any())
			.ToArray();

		var domainEvents = domainEntities
			.SelectMany(x => x.Entity.DomainEvents)
			.ToList();

		domainEntities.ToList()
			.ForEach(entity => entity.Entity.ClearDomainEvents());

		var tasks = domainEvents
			.Select(async (domainEvent) =>
			{
				await mediator.Publish(domainEvent);
			});

		await Task.WhenAll(tasks);
	}
	private void SetModifiedAndCreatedDates()
	{
		var timestamp = DateTime.UtcNow;

		// ToDo: tech debt - these need changing to implement 'entity' so they are not a special case in this scenario
		var advisoryBoardDeferredReasonDetailsEntities = ChangeTracker.Entries<AdvisoryBoardDeferredReasonDetails>().ToList();
		var advisoryBoardDeclinedReasonDetailsEntities = ChangeTracker.Entries<AdvisoryBoardDeclinedReasonDetails>().ToList();
		var AdvisoryBoardWithdrawnReasonDetailsEntities = ChangeTracker.Entries<AdvisoryBoardWithdrawnReasonDetails>().ToList();
		var AdvisoryBoardDAORevokedDetailsEntities = ChangeTracker.Entries<AdvisoryBoardDAORevokedReasonDetails>().ToList();
		var advisoryBoardDAONotIssuedReasonDetailsEntities = ChangeTracker.Entries<AdvisoryBoardDAONotIssuedReasonDetails>().ToList();

		foreach (var entity in advisoryBoardDeferredReasonDetailsEntities.Where(e => e.State == EntityState.Added))
		{
			entity.Entity.CreatedOn = timestamp;
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in advisoryBoardDeferredReasonDetailsEntities.Where(e => e.State == EntityState.Modified))
		{
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in advisoryBoardDeclinedReasonDetailsEntities.Where(e => e.State == EntityState.Added))
		{
			entity.Entity.CreatedOn = timestamp;
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in advisoryBoardDeclinedReasonDetailsEntities.Where(e => e.State == EntityState.Modified))
		{
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in AdvisoryBoardWithdrawnReasonDetailsEntities.Where(e => e.State == EntityState.Added))
		{
			entity.Entity.CreatedOn = timestamp;
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in AdvisoryBoardWithdrawnReasonDetailsEntities.Where(e => e.State == EntityState.Modified))
		{
			entity.Entity.LastModifiedOn = timestamp;
		}
		foreach (var entity in AdvisoryBoardDAORevokedDetailsEntities.Where(e => e.State == EntityState.Added))
		{
			entity.Entity.CreatedOn = timestamp;
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in AdvisoryBoardDAORevokedDetailsEntities.Where(e => e.State == EntityState.Modified))
		{
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in advisoryBoardDAONotIssuedReasonDetailsEntities.Where(e => e.State == EntityState.Added))
		{
			entity.Entity.CreatedOn = timestamp;
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in advisoryBoardDAONotIssuedReasonDetailsEntities.Where(e => e.State == EntityState.Modified))
		{
			entity.Entity.LastModifiedOn = timestamp;
		}
		// for new domain object mapped directly to the database
		var domainEntities = ChangeTracker.Entries<Entity>().ToList();

		foreach (var entity in domainEntities.Where(e => e.State == EntityState.Added))
		{
			entity.Entity.CreatedOn = timestamp;
			entity.Entity.LastModifiedOn = timestamp;
		}

		foreach (var entity in domainEntities.Where(e => e.State == EntityState.Modified))
		{
			entity.Entity.LastModifiedOn = timestamp;
		}
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Application>(ConfigureApplication);
		modelBuilder.Entity<School>(ConfigureSchool);
		modelBuilder.Entity<Contributor>(ConfigureContributor);
		modelBuilder.Entity<FormTrust>(ConfigureFormTrust);
		modelBuilder.Entity<JoinTrust>(ConfigureJoinTrust);
		modelBuilder.Entity<Loan>(ConfigureLoan);
		modelBuilder.Entity<Lease>(ConfigureLease);
		modelBuilder.Entity<TrustKeyPerson>(ConfigureTrustKeyPerson);
		modelBuilder.Entity<TrustKeyPersonRole>(ConfigureTrustKeyPersonRole);

		modelBuilder.Entity<Project>(ConfigureProject);
		modelBuilder.Entity<ProjectNote>(ConfigureProjectNotes);
		modelBuilder.Entity<SchoolImprovementPlan>(ConfigureSchoolImprovementPlans);

		modelBuilder.Entity<ConversionAdvisoryBoardDecision>(ConfigureConversionAdvisoryBoardDecision);
		modelBuilder.Entity<AdvisoryBoardDeferredReasonDetails>(ConfigureConversionAdvisoryBoardDecisionDeferredReason);
		modelBuilder.Entity<AdvisoryBoardDeclinedReasonDetails>(ConfigureConversionAdvisoryBoardDecisionDeclinedReason);
		modelBuilder.Entity<AdvisoryBoardWithdrawnReasonDetails>(ConfigureAdvisoryBoardDecisionWithdrawnReason);
		modelBuilder.Entity<AdvisoryBoardDAORevokedReasonDetails>(ConfigureAdvisoryBoardDecisionDAORevokedReason);
		modelBuilder.Entity<AdvisoryBoardDAONotIssuedReasonDetails>(ConfigureAdvisoryBoardDecisionDAONotIssuedReason);

		modelBuilder.Entity<FormAMatProject>(ConfigureFormAMatProject);
		modelBuilder.Entity<ProjectGroup>(ConfigureProjectGroup);
		modelBuilder.Entity<OpeningDateHistory>(ConfigureOpeningDateHistory);

		// Replicatiing functionality to generate urn, this will have to be ofset as part of the migration when we go live
		modelBuilder.Entity<TransferProject>(ConfigureTransferProject);
		modelBuilder.Entity<IntendedTransferBenefit>(ConfigureTransferProjectIntendedTransferBenefit);
		modelBuilder.Entity<TransferringAcademy>(ConfigureTransferringAcademy);

		modelBuilder.Entity<CompleteTransmissionLog>(ConfigureCompleteTransmissionLog);

		if (this.Database.ProviderName != "Microsoft.EntityFrameworkCore.Sqlite")
		{
			// Trust refernce number sequence
			modelBuilder.HasSequence<int>("TrustReferenceNumberSeq", schema: DEFAULT_SCHEMA)
				.StartsAt(1)
				.IncrementsBy(1);
		}

		modelBuilder.Entity<SignificantChangeProject>(ConfigureSignificantChangeProject);
		modelBuilder.Entity<SignificantChangeApplicationTransmissionLog>(ConfigureSignificantChangeApplicationTransmissionLog);

		base.OnModelCreating(modelBuilder);
	}


	private static void ConfigureCompleteTransmissionLog(EntityTypeBuilder<CompleteTransmissionLog> completeTransmissionLogConfiguration)
	{
		completeTransmissionLogConfiguration.ToTable("CompleteTransmissionLog", DEFAULT_SCHEMA);
		completeTransmissionLogConfiguration.HasKey(x => x.Id);
	}

	private static void ConfigureSignificantChangeApplicationTransmissionLog(
		EntityTypeBuilder<SignificantChangeApplicationTransmissionLog> significantChangeApplicationTransmissionLogConfiguration)
	{
		significantChangeApplicationTransmissionLogConfiguration.ToTable("SignificantChangeApplicationTransmissionLog", DEFAULT_SCHEMA);
		significantChangeApplicationTransmissionLogConfiguration.HasKey(x => x.Id);
		significantChangeApplicationTransmissionLogConfiguration.Property(x => x.ApplicationId).HasMaxLength(200).IsRequired();
		significantChangeApplicationTransmissionLogConfiguration.Property(x => x.ApplicationReference).HasMaxLength(200).IsRequired();
		significantChangeApplicationTransmissionLogConfiguration.Property(x => x.ServiceBusMessageId).HasMaxLength(200);
		significantChangeApplicationTransmissionLogConfiguration.Property(x => x.MessageSchemaVersion).HasMaxLength(50);
		significantChangeApplicationTransmissionLogConfiguration.Property(x => x.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
		significantChangeApplicationTransmissionLogConfiguration.HasIndex(x => x.ApplicationId);
		significantChangeApplicationTransmissionLogConfiguration.HasIndex(x => x.SignificantChangeProjectId);
	}

	private void ConfigureProjectGroup(EntityTypeBuilder<ProjectGroup> builder)
	{
		builder.ToTable("ProjectGroups", DEFAULT_SCHEMA);
		builder.HasKey(e => e.Id);

		builder.OwnsOne(a => a.AssignedUser, a =>
		{
			a.Property(p => p.Id).HasColumnName(Assigned_User_Id);
			a.Property(p => p.EmailAddress).HasColumnName(Assigned_User_Email_Address);
			a.Property(p => p.FullName).HasColumnName(Assigned_User_Full_Name);
		});
	}

	private void ConfigureOpeningDateHistory(EntityTypeBuilder<OpeningDateHistory> builder)
	{
		builder.ToTable("OpeningDateHistories", DEFAULT_SCHEMA);
		builder.HasKey(e => e.Id);

		builder.Property(e => e.EntityType).IsRequired();
		builder.Property(e => e.ChangedAt).IsRequired();

		// Configure ReasonsChanged as a complex type
		builder.Property(e => e.ReasonsChanged)
			.HasConversion(
				v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
				v => JsonSerializer.Deserialize<List<ReasonChange>>(v, (JsonSerializerOptions)null!),
				new ValueComparer<List<ReasonChange>>(
					(c1, c2) => c1.SequenceEqual(c2),
					c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
					c => c.ToList()));
	}

	private void ConfigureSchoolImprovementPlans(EntityTypeBuilder<SchoolImprovementPlan> SchoolImprovementPlanConfiguration)
	{
		var converter = new EnumListJsonValueConverter<SchoolImprovementPlanArranger>();
		var comparer = new ListValueComparer<SchoolImprovementPlanArranger>();

		SchoolImprovementPlanConfiguration.ToTable("SchoolImprovementPlans", DEFAULT_SCHEMA);
		SchoolImprovementPlanConfiguration.HasKey(a => a.Id);

		SchoolImprovementPlanConfiguration.Property(x => x.ArrangedBy).HasConversion(converter).Metadata.SetValueComparer(comparer);

		SchoolImprovementPlanConfiguration.Property(x => x.ExpectedEndDate).HasConversion<string>();
		SchoolImprovementPlanConfiguration.Property(x => x.ConfidenceLevel).HasConversion<string>();
	}

	private static void ConfigureFormAMatProject(EntityTypeBuilder<FormAMatProject> formAMatProjectConfiguration)
	{
		formAMatProjectConfiguration.ToTable("FormAMatProject", DEFAULT_SCHEMA);
		formAMatProjectConfiguration.HasKey(x => x.Id);

		formAMatProjectConfiguration.OwnsOne(a => a.AssignedUser, a =>
		{
			a.Property(p => p.Id).HasColumnName(Assigned_User_Id);
			a.Property(p => p.EmailAddress).HasColumnName(Assigned_User_Email_Address);
			a.Property(p => p.FullName).HasColumnName(Assigned_User_Full_Name);
		});
	}

	private void ConfigureTransferringAcademy(EntityTypeBuilder<TransferringAcademy> transferringAcademy)
	{
		transferringAcademy.ToTable("TransferringAcademy", DEFAULT_SCHEMA);
		transferringAcademy.HasKey(x => x.Id);
	}

	private void ConfigureTransferProjectIntendedTransferBenefit(EntityTypeBuilder<IntendedTransferBenefit> transferProjectIntendedTransferBenefit)
	{
		transferProjectIntendedTransferBenefit.ToTable("IntendedTransferBenefit", DEFAULT_SCHEMA);
		transferProjectIntendedTransferBenefit.HasKey(x => x.Id);
	}

	void ConfigureTransferProject(EntityTypeBuilder<TransferProject> transferProject)
	{
		transferProject.ToTable("TransferProject", DEFAULT_SCHEMA);
		transferProject.HasKey(x => x.Id);
		transferProject.Property(p => p.Id).UseIdentityColumn(10003000, 1);

		// Public sector equality duty
		transferProject.Property(d => d.PublicEqualityDutyImpact).HasColumnName("PublicEqualityDutyImpact");
		transferProject.Property(d => d.PublicEqualityDutyReduceImpactReason).HasColumnName("PublicEqualityDutyReduceImpactReason");
		transferProject.Property(d => d.PublicEqualityDutySectionComplete).HasColumnName("PublicEqualityDutySectionComplete");

		// SFSO commissioning
		transferProject.Property(d => d.SfsoCommissioningRequestedDate).HasColumnName("SfsoCommissioningRequestedDate");
		transferProject.Property(d => d.SfsoCommissioningOverview).HasColumnName("SfsoCommissioningOverview").HasMaxLength(250);
		
		transferProject.HasQueryFilter(d => !d.DeletedAt.HasValue);

		transferProject
		.HasMany(a => a.IntendedTransferBenefits)
		.WithOne()
		.HasForeignKey(x => x.TransferProjectId)
		.IsRequired();

		transferProject
		.HasMany(a => a.TransferringAcademies)
		.WithOne()
		.HasForeignKey(x => x.TransferProjectId)
		.IsRequired();

		var intendedTransferBenefitsNavigation = transferProject.Metadata.FindNavigation(nameof(TransferProject.IntendedTransferBenefits));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the TransferProjectIntendedTransferBenefits collection property through its field
		intendedTransferBenefitsNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);

		var transferringAcademiesNavigation = transferProject.Metadata.FindNavigation(nameof(TransferProject.TransferringAcademies));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the TransferProjectIntendedTransferBenefits collection property through its field
		transferringAcademiesNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);

		transferProject.Property(x => x.SpecificReasonsForTransfer).Metadata
			.SetPropertyAccessMode(PropertyAccessMode.Field);

		transferProject.Property(x => x.SpecificReasonsForTransfer).HasConversion(
		v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
		v => v.IsNullOrEmpty() ? new List<string>() : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!),
		new ValueComparer<IReadOnlyCollection<string>>(
			(c1, c2) => c1.SequenceEqual(c2),
			c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
			c => c.ToList()));
	}

	private static void ConfigureProject(EntityTypeBuilder<Project> projectConfiguration)
	{
		projectConfiguration.ToTable("Project", DEFAULT_SCHEMA);
		projectConfiguration.HasKey(x => x.Id);
		projectConfiguration.Property(d => d.CreatedOn).HasColumnName("CreatedOn");
		projectConfiguration.Property(d => d.FormAMatProjectId).HasColumnName("FormAMatProjectId");
		projectConfiguration.OwnsOne(x => x.Details, pd =>
		{
			pd.Property(d => d.ViabilityIssues).HasColumnName("ViabilityIssues");
			pd.Property(d => d.PreviousHeadTeacherBoardDateQuestion).HasColumnName("PreviousHeadTeacherBoardDateQuestion");
			pd.Property(d => d.PartOfPfiScheme).HasColumnName("PartOfPfiScheme");
			pd.Property(d => d.LocalAuthorityInformationTemplateSectionComplete).HasColumnName("LocalAuthorityInformationTemplateSectionComplete");

			pd.Property(d => d.AgeRange).HasColumnName("AgeRange");
			pd.Property(d => d.RisksAndIssuesSectionComplete).HasColumnName("RisksAndIssuesSectionComplete");
			pd.Property(d => d.RisksAndIssues).HasColumnName("RisksAndIssues");
			pd.Property(d => d.RationaleSectionComplete).HasColumnName("RationaleSectionComplete");
			pd.Property(d => d.RationaleForTrust).HasColumnName("RationaleForTrust");
			pd.Property(d => d.RationaleForProject).HasColumnName("RationaleForProject");
			pd.Property(d => d.SchoolPerformanceAdditionalInformation).HasColumnName("SchoolPerformanceAdditionalInformation");
			pd.Property(d => d.SchoolOverviewSectionComplete).HasColumnName("SchoolOverviewSectionComplete");

			// Public sector equality duty
			pd.Property(d => d.PublicEqualityDutyImpact).HasColumnName("PublicEqualityDutyImpact");
			pd.Property(d => d.PublicEqualityDutyReduceImpactReason).HasColumnName("PublicEqualityDutyReduceImpactReason");
			pd.Property(d => d.PublicEqualityDutySectionComplete).HasColumnName("PublicEqualityDutySectionComplete");

			// SFSO commissioning
			pd.Property(d => d.SfsoCommissioningRequestedDate).HasColumnName("SfsoCommissioningRequestedDate");
			pd.Property(d => d.SfsoCommissioningOverview).HasColumnName("SfsoCommissioningOverview").HasMaxLength(250);

			pd.Property(d => d.MemberOfParliamentNameAndParty).HasColumnName("MemberOfParliamentNameAndParty");
			pd.Property(d => d.DistanceFromSchoolToTrustHeadquartersAdditionalInformation).HasColumnName("DistanceFromSchoolToTrustHeadquartersAdditionalInformation");
			pd.Property(d => d.DistanceFromSchoolToTrustHeadquarters).HasColumnName("DistanceFromSchoolToTrustHeadquarters");
			pd.Property(d => d.PercentageOfGoodOrOutstandingSchoolsInTheDiocesanTrust).HasColumnName("PercentageOfGoodOrOutstandingSchoolsInTheDiocesanTrust");
			pd.Property(d => d.DiocesanTrust).HasColumnName("DiocesanTrust");
			pd.Property(d => d.FinancialDeficit).HasColumnName("FinancialDeficit");
			pd.Property(d => d.PfiSchemeDetails).HasColumnName("PfiSchemeDetails");
			pd.Property(d => d.PercentageFreeSchoolMeals).HasColumnName("PercentageFreeSchoolMeals");
			pd.Property(d => d.PublishedAdmissionNumber).HasColumnName("PublishedAdmissionNumber");
			pd.Property(d => d.Capacity).HasColumnName("Capacity");
			pd.Property(d => d.GoverningBodyResolution).HasColumnName("GoverningBodyResolution").HasConversion<string>(); ;
			pd.Property(d => d.Consultation).HasColumnName("Consultation").HasConversion<string>();
			pd.Property(d => d.DiocesanConsent).HasColumnName("DiocesanConsent").HasConversion<string>(); ;
			pd.Property(d => d.FoundationConsent).HasColumnName("FoundationConsent").HasConversion<string>(); ;
			pd.OwnsOne(a => a.AssignedUser, a =>
			{
				a.Property(p => p.Id).HasColumnName(Assigned_User_Id);
				a.Property(p => p.EmailAddress).HasColumnName(Assigned_User_Email_Address);
				a.Property(p => p.FullName).HasColumnName(Assigned_User_Full_Name);
			});
			pd.Property(d => d.KeyStage5PerformanceAdditionalInformation).HasColumnName("KeyStage5PerformanceAdditionalInformation");
			pd.Property(d => d.KeyStage4PerformanceAdditionalInformation).HasColumnName("KeyStage4PerformanceAdditionalInformation");
			pd.Property(d => d.KeyStage2PerformanceAdditionalInformation).HasColumnName("KeyStage2PerformanceAdditionalInformation");
			pd.Property(d => d.SchoolPupilForecastsAdditionalInformation).HasColumnName("SchoolPupilForecastsAdditionalInformation");
			pd.Property(d => d.YearThreeProjectedPupilNumbers).HasColumnName("YearThreeProjectedPupilNumbers");
			pd.Property(d => d.YearThreeProjectedCapacity).HasColumnName("YearThreeProjectedCapacity");
			pd.Property(d => d.YearTwoProjectedPupilNumbers).HasColumnName("YearTwoProjectedPupilNumbers");
			pd.Property(d => d.YearTwoProjectedCapacity).HasColumnName("YearTwoProjectedCapacity");
			pd.Property(d => d.ActualPupilNumbers).HasColumnName("ActualPupilNumbers");
			pd.Property(d => d.YearOneProjectedPupilNumbers).HasColumnName("YearOneProjectedPupilNumbers");
			pd.Property(d => d.SchoolBudgetInformationSectionComplete).HasColumnName("SchoolBudgetInformationSectionComplete");
			pd.Property(d => d.SchoolBudgetInformationAdditionalInformation).HasColumnName("SchoolBudgetInformationAdditionalInformation");
			pd.Property(d => d.CapitalCarryForwardAtEndMarchNextYear).HasColumnName("CapitalCarryForwardAtEndMarchNextYear");
			pd.Property(d => d.CapitalCarryForwardAtEndMarchCurrentYear).HasColumnName("CapitalCarryForwardAtEndMarchCurrentYear");
			pd.Property(d => d.ProjectedRevenueBalanceAtEndMarchNextYear).HasColumnName("ProjectedRevenueBalanceAtEndMarchNextYear");
			pd.Property(d => d.RevenueCarryForwardAtEndMarchCurrentYear).HasColumnName("RevenueCarryForwardAtEndMarchCurrentYear");
			pd.Property(d => d.EndOfNextFinancialYear).HasColumnName("EndOfNextFinancialYear");
			pd.Property(d => d.EndOfCurrentFinancialYear).HasColumnName("EndOfCurrentFinancialYear");
			pd.Property(d => d.LegalRequirementsSectionComplete).HasColumnName("LegalRequirementsSectionComplete");
			pd.Property(d => d.YearOneProjectedCapacity).HasColumnName("YearOneProjectedCapacity");
			pd.Property(d => d.SchoolType).HasColumnName("SchoolType");
			pd.Property(d => d.SchoolPhase).HasColumnName("SchoolPhase");
			pd.Property(d => d.RecommendationForProject).HasColumnName("RecommendationForProject");
			pd.Property(d => d.LocalAuthorityInformationTemplateLink).HasColumnName("LocalAuthorityInformationTemplateLink");
			pd.Property(d => d.LocalAuthorityInformationTemplateComments).HasColumnName("LocalAuthorityInformationTemplateComments");
			pd.Property(d => d.Form7Received).HasColumnName("Form7Received");
			pd.Property(d => d.Form7ReceivedDate).HasColumnName("Form7ReceivedDate");
			pd.Property(d => d.LocalAuthorityInformationTemplateReturnedDate).HasColumnName("LocalAuthorityInformationTemplateReturnedDate");
			pd.Property(d => d.LocalAuthorityInformationTemplateSentDate).HasColumnName("LocalAuthorityInformationTemplateSentDate");
			pd.Property(d => d.Author).HasColumnName("Author");
			pd.Property(d => d.BaselineDate).HasColumnName("BaselineDate");
			pd.Property(d => d.AssignedDate).HasColumnName("AssignedDate");
			pd.Property(d => d.ApplicationReceivedDate).HasColumnName("ApplicationReceivedDate");
			pd.Property(d => d.ProjectStatus).HasColumnName("ProjectStatus");
			pd.Property(d => d.ApplicationReferenceNumber).HasColumnName("ApplicationReferenceNumber");
			pd.Property(d => d.LocalAuthority).HasColumnName("LocalAuthority");
			pd.Property(d => d.SchoolName).HasColumnName("SchoolName");
			pd.Property(d => d.IfdPipelineId).HasColumnName("IfdPipelineId");
			pd.Property(d => d.Urn).HasColumnName("Urn");
			pd.Property(d => d.HeadTeacherBoardDate).HasColumnName("HeadTeacherBoardDate");
			pd.Property(d => d.Version).HasColumnName("Version");
			pd.Property(d => d.Region).HasColumnName("Region");
			pd.Property(d => d.ConversionSupportGrantAmountChanged).HasColumnName("ConversionSupportGrantAmountChanged");
			pd.Property(d => d.ConversionSupportGrantEnvironmentalImprovementGrant).HasColumnName("ConversionSupportGrantEnvironmentalImprovementGrant");
			pd.Property(d => d.ConversionSupportGrantType).HasColumnName("ConversionSupportGrantType");
			pd.Property(d => d.ConversionSupportGrantChangeReason).HasColumnName("ConversionSupportGrantChangeReason");
			pd.Property(d => d.ConversionSupportGrantAmount).HasColumnName("ConversionSupportGrantAmount");
			pd.Property(d => d.SchoolAndTrustInformationSectionComplete).HasColumnName("SchoolAndTrustInformationSectionComplete");
			pd.Property(d => d.ClearedBy).HasColumnName("ClearedBy");
			pd.Property(d => d.AcademyTypeAndRoute).HasColumnName("AcademyTypeAndRoute");
			pd.Property(d => d.SponsorReferenceNumber).HasColumnName("SponsorReferenceNumber");
			pd.Property(d => d.NameOfTrust).HasColumnName("NameOfTrust");
			pd.Property(d => d.TrustReferenceNumber).HasColumnName("TrustReferenceNumber");
			pd.Property(d => d.PreviousHeadTeacherBoardLink).HasColumnName("PreviousHeadTeacherBoardLink");
			pd.Property(d => d.PreviousHeadTeacherBoardDate).HasColumnName("PreviousHeadTeacherBoardDate");
			pd.Property(d => d.AnnexBFormUrl).HasColumnName("AnnexBFormUrl");
			pd.Property(d => d.AnnexBFormReceived).HasColumnName("AnnexBFormReceived");
			pd.Property(d => d.DaoPackSentDate).HasColumnName("DaoPackSentDate");
			pd.Property(d => d.SponsorName).HasColumnName("SponsorName");

			pd.Property(d => d.ExternalApplicationFormSaved).HasColumnName("ExternalApplicationFormSaved");
			pd.Property(d => d.ExternalApplicationFormUrl).HasColumnName("ExternalApplicationFormUrl");
			pd.Property(d => d.IsFormAMat).HasColumnName("IsFormAMat");
			pd.Property(d => d.ProposedConversionDate).HasColumnName("ProposedAcademyOpeningDate");
			pd.Property(d => d.ProjectDatesSectionComplete).HasColumnName("ProjectDatesSectionComplete");
		});

		projectConfiguration.HasQueryFilter(d => !d.DeletedAt.HasValue);

		projectConfiguration
			.HasMany(a => a.Notes)
			.WithOne()
			.HasForeignKey("ProjectId")
			.IsRequired();

		var notesNavigation = projectConfiguration.Metadata.FindNavigation(nameof(Project.Notes));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		notesNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);

		projectConfiguration
			.HasMany(a => a.SchoolImprovementPlans)
			.WithOne()
			.HasForeignKey("ProjectId")
			.IsRequired();

		var schoolImprovementPlansNavigation = projectConfiguration.Metadata.FindNavigation(nameof(Project.SchoolImprovementPlans));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		schoolImprovementPlansNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);


	}

	private static void ConfigureProjectNotes(EntityTypeBuilder<ProjectNote> projectNoteConfiguration)
	{
		projectNoteConfiguration.ToTable("ProjectNotes", DEFAULT_SCHEMA);
		projectNoteConfiguration.HasKey(a => a.Id);
		//projectNoteConfiguration.Property<int?>("ProjectId").IsRequired(false);
	}

	private static void ConfigureConversionAdvisoryBoardDecision(EntityTypeBuilder<ConversionAdvisoryBoardDecision> ConversionAdvisoryBoardDecisionConfiguration)
	{
		ConversionAdvisoryBoardDecisionConfiguration.ToTable("ConversionAdvisoryBoardDecision", DEFAULT_SCHEMA);
		ConversionAdvisoryBoardDecisionConfiguration.HasKey(x => x.Id);

		ConversionAdvisoryBoardDecisionConfiguration
			.OwnsOne(e => e.AdvisoryBoardDecisionDetails, abd =>
			{
				abd.Property(d => d.ConversionProjectId).HasColumnName("ConversionProjectId");
				abd.Property(d => d.TransferProjectId).HasColumnName("TransferProjectId");
				abd.Property(d => d.SignificantChangeProjectId).HasColumnName("SignificantChangeProjectId");
				abd.Property(d => d.Decision).HasColumnName("Decision").HasConversion<string>();
				abd.Property(d => d.ApprovedConditionsSet).HasColumnName("ApprovedConditionsSet");
				abd.Property(d => d.ApprovedConditionsDetails).HasColumnName("ApprovedConditionsDetails");
				abd.Property(d => d.AdvisoryBoardDecisionDate).HasColumnName("AdvisoryBoardDecisionDate");
				abd.Property(d => d.DecisionMadeBy).HasColumnName("DecisionMadeBy").HasConversion<string>();
				abd.Property(d => d.AcademyOrderDate).HasColumnName("AcademyOrderDate");
				abd.Property(d => d.DecisionMakerName).HasColumnName("DecisionMakerName");
			});

		ConversionAdvisoryBoardDecisionConfiguration
			.HasMany(a => a.WithdrawnReasons)
			.WithOne()
			.HasForeignKey(x => x.AdvisoryBoardDecisionId)
			.IsRequired();

		var withdrawnNav = ConversionAdvisoryBoardDecisionConfiguration.Metadata.FindNavigation(nameof(ConversionAdvisoryBoardDecision.WithdrawnReasons));
		withdrawnNav!.SetPropertyAccessMode(PropertyAccessMode.Field);

		ConversionAdvisoryBoardDecisionConfiguration
			.HasMany(a => a.DeferredReasons)
			.WithOne()
			.HasForeignKey(x => x.AdvisoryBoardDecisionId)
			.IsRequired();

		var deferredNav = ConversionAdvisoryBoardDecisionConfiguration.Metadata.FindNavigation(nameof(ConversionAdvisoryBoardDecision.DeferredReasons));
		deferredNav!.SetPropertyAccessMode(PropertyAccessMode.Field);

		ConversionAdvisoryBoardDecisionConfiguration
			.HasMany(a => a.DeclinedReasons)
			.WithOne()
			.HasForeignKey(x => x.AdvisoryBoardDecisionId)
			.IsRequired();

		var declineNav = ConversionAdvisoryBoardDecisionConfiguration.Metadata.FindNavigation(nameof(ConversionAdvisoryBoardDecision.DeclinedReasons));
		declineNav!.SetPropertyAccessMode(PropertyAccessMode.Field);

		ConversionAdvisoryBoardDecisionConfiguration
	.HasMany(a => a.DaoRevokedReasons)
	.WithOne()
	.HasForeignKey(x => x.AdvisoryBoardDecisionId)
	.IsRequired();

		var daoRevokedNav = ConversionAdvisoryBoardDecisionConfiguration.Metadata.FindNavigation(nameof(ConversionAdvisoryBoardDecision.DaoRevokedReasons));
		daoRevokedNav!.SetPropertyAccessMode(PropertyAccessMode.Field);

		ConversionAdvisoryBoardDecisionConfiguration
			.HasMany(a => a.DaoNotIssuedReasons)
			.WithOne()
			.HasForeignKey(x => x.AdvisoryBoardDecisionId)
			.IsRequired();

		var daoNotIssueNav = ConversionAdvisoryBoardDecisionConfiguration.Metadata.FindNavigation(nameof(ConversionAdvisoryBoardDecision.DaoNotIssuedReasons));
		daoNotIssueNav!.SetPropertyAccessMode(PropertyAccessMode.Field);
	}

	private static void ConfigureConversionAdvisoryBoardDecisionDeferredReason(EntityTypeBuilder<AdvisoryBoardDeferredReasonDetails> ConversionAdvisoryBoardDecisionDeferredReasonConfiguration)
	{
		ConversionAdvisoryBoardDecisionDeferredReasonConfiguration.ToTable("ConversionAdvisoryBoardDecisionDeferredReason", DEFAULT_SCHEMA);
		ConversionAdvisoryBoardDecisionDeferredReasonConfiguration.HasKey(x => x.Id);
		ConversionAdvisoryBoardDecisionDeferredReasonConfiguration
			.Property(e => e.Reason)
			.HasConversion<string>();
	}

	private static void ConfigureConversionAdvisoryBoardDecisionDeclinedReason(EntityTypeBuilder<AdvisoryBoardDeclinedReasonDetails> ConversionAdvisoryBoardDecisionDeclinedReasonConfiguration)
	{
		ConversionAdvisoryBoardDecisionDeclinedReasonConfiguration.ToTable("ConversionAdvisoryBoardDecisionDeclinedReason", DEFAULT_SCHEMA);
		ConversionAdvisoryBoardDecisionDeclinedReasonConfiguration
			.Property(e => e.Reason)
			.HasConversion<string>();
	}

	private static void ConfigureAdvisoryBoardDecisionWithdrawnReason(EntityTypeBuilder<AdvisoryBoardWithdrawnReasonDetails> AdvisoryBoardDecisionWithdrawnReasonConfiguration)
	{
		AdvisoryBoardDecisionWithdrawnReasonConfiguration.ToTable("AdvisoryBoardDecisionWithdrawnReason", DEFAULT_SCHEMA);
		AdvisoryBoardDecisionWithdrawnReasonConfiguration
			.Property(e => e.Reason)
			.HasConversion<string>();
	}
	private static void ConfigureAdvisoryBoardDecisionDAORevokedReason(EntityTypeBuilder<AdvisoryBoardDAORevokedReasonDetails> AdvisoryBoardDecisionDAORevokedReasonConfiguration)
	{
		AdvisoryBoardDecisionDAORevokedReasonConfiguration.ToTable("AdvisoryBoardDecisionDAORevokedReason", DEFAULT_SCHEMA);
		AdvisoryBoardDecisionDAORevokedReasonConfiguration
			.Property(e => e.Reason)
			.HasConversion<string>();
	}

	private static void ConfigureAdvisoryBoardDecisionDAONotIssuedReason(EntityTypeBuilder<AdvisoryBoardDAONotIssuedReasonDetails> advisoryBoardDecisionDAONotIssuedReasonConfiguration)
	{
		advisoryBoardDecisionDAONotIssuedReasonConfiguration.ToTable("AdvisoryBoardDecisionDaoNotIssuedReason", DEFAULT_SCHEMA);
		advisoryBoardDecisionDAONotIssuedReasonConfiguration
			.Property(e => e.Reason)
			.HasConversion<string>();
	}
	/// <summary>
	/// New mapping for refactoring
	/// </summary>
	/// <param name="applicationConfiguration"></param>

	void ConfigureApplication(EntityTypeBuilder<Application> applicationConfiguration)
	{
		applicationConfiguration.ToTable("ConversionApplication", DEFAULT_SCHEMA);
		applicationConfiguration
		.Property(e => e.ApplicationType)
			.HasConversion<string>();

		applicationConfiguration
		.Property(e => e.ApplicationStatus)
			.HasConversion<string>();

		applicationConfiguration
			.Property(p => p.ApplicationReference)
			.HasComputedColumnSql("'A2B_' + CAST([Id] AS NVARCHAR(255))", stored: true);
		applicationConfiguration.Ignore(x => x.ApplicationId);


		applicationConfiguration.HasKey(a => a.Id);

		applicationConfiguration.Property<int?>("JoinTrustId")
			.IsRequired(false);
		applicationConfiguration
			.HasOne(x => x.JoinTrust)
			.WithOne()
			.HasForeignKey<Application>("JoinTrustId")
			.IsRequired(false);

		applicationConfiguration.Property<int?>("FormTrustId")
			.IsRequired(false);
		applicationConfiguration
			.HasOne(x => x.FormTrust)
			.WithOne()
			.HasForeignKey<Application>("FormTrustId")
			.IsRequired(false);

		applicationConfiguration
			.HasMany(a => a.Schools)
			.WithOne()
			.HasForeignKey("ConversionApplicationId")
			.IsRequired();

		applicationConfiguration
			.HasQueryFilter(p => p.DeletedAt == null);



		var schoolNavigation = applicationConfiguration.Metadata.FindNavigation(nameof(Application.Schools));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		schoolNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);

		applicationConfiguration
			.HasMany(a => a.Contributors)
			.WithOne()
			.HasForeignKey("ConversionApplicationId")
			.IsRequired();

		var contributorNavigation = applicationConfiguration.Metadata.FindNavigation(nameof(Application.Contributors));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		contributorNavigation!.SetPropertyAccessMode(PropertyAccessMode.Field);
	}

	void ConfigureSchool(EntityTypeBuilder<School> schoolConfiguration)
	{
		schoolConfiguration.ToTable("ApplicationSchool", DEFAULT_SCHEMA);
		schoolConfiguration.HasKey(a => a.Id);
		schoolConfiguration.Property<int?>("ConversionApplicationId")
			.IsRequired(false);

		schoolConfiguration.OwnsOne(x => x.Details, sd =>
		{
			sd.Property(d => d.ApproverContactEmail).HasColumnName("ApproverContactEmail");
			sd.Property(d => d.ApproverContactName).HasColumnName("ApproverContactName");
			sd.Property(d => d.CapacityAssumptions).HasColumnName("CapacityAssumptions");
			sd.Property(d => d.CapacityPublishedAdmissionsNumber).HasColumnName("CapacityPublishedAdmissionsNumber");
			sd.Property(d => d.ConfirmPaySupportGrantToSchool).HasColumnName("ConfirmPaySupportGrantToSchool");
			sd.Property(d => d.ContactChairEmail).HasColumnName("ContactChairEmail");
			sd.Property(d => d.ContactChairName).HasColumnName("ContactChairName");
			sd.Property(d => d.ContactHeadEmail).HasColumnName("ContactHeadEmail");
			sd.Property(d => d.ContactHeadName).HasColumnName("ContactHeadName");
			sd.Property(d => d.ContactRole).HasColumnName("ContactRole");
			sd.Property(d => d.ConversionChangeNamePlanned).HasColumnName("ConversionChangeNamePlanned");
			sd.Property(d => d.ConversionTargetDate).HasColumnName("ConversionTargetDate");
			sd.Property(d => d.ConversionTargetDateExplained).HasColumnName("ConversionTargetDateExplained");
			sd.Property(d => d.ConversionTargetDateSpecified).HasColumnName("ConversionTargetDateSpecified");
			sd.Property(d => d.DeclarationBodyAgree).HasColumnName("DeclarationBodyAgree");
			sd.Property(d => d.DeclarationIAmTheChairOrHeadteacher).HasColumnName("DeclarationIAmTheChairOrHeadteacher");
			sd.Property(d => d.DeclarationSignedByName).HasColumnName("DeclarationSignedByName");
			sd.Property(d => d.ApplicationJoinTrustReason).HasColumnName("JoinTrustReason");
			sd.Property(d => d.Urn).HasColumnName("Urn");
			sd.Property(d => d.SchoolName).HasColumnName("SchoolName");
			sd.Property(d => d.SchoolSupportGrantFundsPaidTo).HasColumnName("SupportGrantFundsPaidTo");
			sd.Property(d => d.SchoolPlanToConsultStakeholders).HasColumnName("SchoolPlanToConsultStakeholders");

			sd.Property(d => d.FinanceOngoingInvestigations).HasColumnName("FinanceOngoingInvestigations");
			sd.Property(d => d.FinancialInvestigationsExplain).HasColumnName("FinancialInvestigationsExplain");
			sd.Property(d => d.FinancialInvestigationsTrustAware).HasColumnName("FinancialInvestigationsTrustAware");

			sd.Property(d => d.MainContactOtherEmail).HasColumnName("MainContactOtherEmail");
			sd.Property(d => d.MainContactOtherName).HasColumnName("MainContactOtherName");
			sd.Property(d => d.MainContactOtherRole).HasColumnName("MainContactOtherRole");

			sd.Property(d => d.ProjectedPupilNumbersYear1).HasColumnName("ProjectedPupilNumbersYear1");
			sd.Property(d => d.ProjectedPupilNumbersYear2).HasColumnName("ProjectedPupilNumbersYear2");
			sd.Property(d => d.ProjectedPupilNumbersYear3).HasColumnName("ProjectedPupilNumbersYear3");

			sd.Property(d => d.ProposedNewSchoolName).HasColumnName("ProposedNewSchoolName");
			sd.Property(d => d.SchoolConversionReasonsForJoining).HasColumnName("SchoolConversionReasonsForJoining");
			sd.Property(d => d.SchoolHasConsultedStakeholders).HasColumnName("SchoolHasConsultedStakeholders");

			sd.OwnsOne(d => d.PreviousFinancialYear, pfy =>
			{
				pfy.Property(pfyd => pfyd.CapitalCarryForward)
					.HasColumnName("PreviousFinancialYearCapitalCarryForward");
				pfy.Property(pfyd => pfyd.CapitalCarryForwardExplained)
					.HasColumnName("PreviousFinancialYearCapitalCarryForwardExplained");
				pfy.Property(pfyd => pfyd.CapitalCarryForwardFileLink)
					.HasColumnName("PreviousFinancialYearCapitalCarryForwardFileLink");
				pfy.Property(pfyd => pfyd.CapitalCarryForwardStatus)
					.HasColumnName("PreviousFinancialYearCapitalCarryForwardStatus");
				pfy.Property(pfyd => pfyd.FinancialYearEndDate)
					.HasColumnName("PreviousFinancialYearEndDate");
				pfy.Property(pfyd => pfyd.Revenue)
					.HasColumnName("PreviousFinancialYearRevenue");
				pfy.Property(pfyd => pfyd.RevenueStatus)
					.HasColumnName("PreviousFinancialYearRevenueStatus");
				pfy.Property(pfyd => pfyd.RevenueStatusExplained)
					.HasColumnName("PreviousFinancialYearRevenueStatusExplained");
				pfy.Property(pfyd => pfyd.RevenueStatusFileLink)
					.HasColumnName("PreviousFinancialYearRevenueStatusFileLink");
			});
			sd.OwnsOne(d => d.CurrentFinancialYear, cfy =>
			{
				cfy.Property(cfyd => cfyd.CapitalCarryForward)
					.HasColumnName("CurrentFinancialYearCapitalCarryForward");
				cfy.Property(cfyd => cfyd.CapitalCarryForwardExplained)
					.HasColumnName("CurrentFinancialYearCapitalCarryForwardExplained");
				cfy.Property(cfyd => cfyd.CapitalCarryForwardFileLink)
					.HasColumnName("CurrentFinancialYearCapitalCarryForwardFileLink");
				cfy.Property(cfyd => cfyd.CapitalCarryForwardStatus)
					.HasColumnName("CurrentFinancialYearCapitalCarryForwardStatus");
				cfy.Property(cfyd => cfyd.FinancialYearEndDate)
					.HasColumnName("CurrentFinancialYearEndDate");
				cfy.Property(cfyd => cfyd.Revenue)
					.HasColumnName("CurrentFinancialYearRevenue");
				cfy.Property(cfyd => cfyd.RevenueStatus)
					.HasColumnName("CurrentFinancialYearRevenueStatus");
				cfy.Property(cfyd => cfyd.RevenueStatusExplained)
					.HasColumnName("CurrentFinancialYearRevenueStatusExplained");
				cfy.Property(cfyd => cfyd.RevenueStatusFileLink)
					.HasColumnName("CurrentFinancialYearRevenueStatusFileLink");
			});
			sd.OwnsOne(d => d.NextFinancialYear, nfy =>
			{
				nfy.Property(nfyd => nfyd.CapitalCarryForward)
					.HasColumnName("NextFinancialYearCapitalCarryForward");
				nfy.Property(nfyd => nfyd.CapitalCarryForwardExplained)
					.HasColumnName("NextFinancialYearCapitalCarryForwardExplained");
				nfy.Property(nfyd => nfyd.CapitalCarryForwardFileLink)
					.HasColumnName("NextFinancialYearCapitalCarryForwardFileLink");
				nfy.Property(nfyd => nfyd.CapitalCarryForwardStatus)
					.HasColumnName("NextFinancialYearCapitalCarryForwardStatus");
				nfy.Property(nfyd => nfyd.FinancialYearEndDate)
					.HasColumnName("NextFinancialYearEndDate");
				nfy.Property(nfyd => nfyd.Revenue)
					.HasColumnName("NextFinancialYearRevenue");
				nfy.Property(nfyd => nfyd.RevenueStatus)
					.HasColumnName("NextFinancialYearRevenueStatus");
				nfy.Property(nfyd => nfyd.RevenueStatusExplained)
					.HasColumnName("NextFinancialYearRevenueStatusExplained");
				nfy.Property(nfyd => nfyd.RevenueStatusFileLink)
					.HasColumnName("NextFinancialYearRevenueStatusFileLink");
			});
			sd.OwnsOne(d => d.LandAndBuildings, lb =>
			{
				lb.Property(lbd => lbd.FacilitiesShared).HasColumnName("FacilitiesShared");
				lb.Property(lbd => lbd.FacilitiesSharedExplained).HasColumnName("FacilitiesSharedExplained");
				lb.Property(lbd => lbd.Grants).HasColumnName("Grants");
				lb.Property(lbd => lbd.GrantsAwardingBodies).HasColumnName("GrantsAwardingBodies");
				lb.Property(lbd => lbd.OwnerExplained).HasColumnName("OwnerExplained");
				lb.Property(lbd => lbd.PartOfBuildingSchoolsForFutureProgramme).HasColumnName("PartOfBuildingSchoolsForFutureProgramme");
				lb.Property(lbd => lbd.PartOfPfiScheme).HasColumnName("PartOfPfiScheme");
				lb.Property(lbd => lbd.PartOfPfiSchemeType).HasColumnName("PartOfPfiSchemeType");
				lb.Property(lbd => lbd.PartOfPrioritySchoolsBuildingProgramme).HasColumnName("PartOfPrioritySchoolsBuildingProgramme");
				lb.Property(lbd => lbd.WorksPlanned).HasColumnName("WorksPlanned");
				lb.Property(lbd => lbd.WorksPlannedDate).HasColumnName("WorksPlannedDate");
				lb.Property(lbd => lbd.WorksPlannedExplained).HasColumnName("WorksPlannedExplained");
				lb.Property(lbd => lbd.WorksPlannedExplained).HasColumnName("WorksPlannedExplained");
			});
		});
		schoolConfiguration
			.HasMany(a => a.Loans)
			.WithOne()
			.HasForeignKey("ApplicationSchoolId")
			.IsRequired();

		var loanNavigation = schoolConfiguration.Metadata.FindNavigation(nameof(School.Loans));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		loanNavigation.SetPropertyAccessMode(PropertyAccessMode.Field);

		schoolConfiguration
			.HasMany(a => a.Leases)
			.WithOne()
			.HasForeignKey("ApplicationSchoolId")
			.IsRequired();

		var leaseNavigation = schoolConfiguration.Metadata.FindNavigation(nameof(School.Leases));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		leaseNavigation!.SetPropertyAccessMode(PropertyAccessMode.Field);
	}

	void ConfigureContributor(EntityTypeBuilder<Contributor> contributorConfiguration)
	{
		contributorConfiguration.ToTable("ConversionApplicationContributor", DEFAULT_SCHEMA);
		contributorConfiguration.HasKey(a => a.Id);
		contributorConfiguration.Property<int?>("ConversionApplicationId")
			.IsRequired(false);

		contributorConfiguration.OwnsOne(x => x.Details, c =>
		{
			c.Property(cd => cd.FirstName).HasColumnName("FirstName");
			c.Property(cd => cd.LastName).HasColumnName("LastName");
			c.Property(cd => cd.EmailAddress).HasColumnName("EmailAddress");
			c.Property(cd => cd.Role).HasColumnName("Role");
			c.Property(cd => cd.OtherRoleName).HasColumnName("OtherRoleName");
		});

	}

	void ConfigureFormTrust(EntityTypeBuilder<FormTrust> formTrustConfiguration)
	{
		formTrustConfiguration.ToTable("ApplicationFormTrust", DEFAULT_SCHEMA);
		formTrustConfiguration.HasKey(a => a.Id);

		formTrustConfiguration.OwnsOne(x => x.TrustDetails, t =>
		{
			t.Property(td => td.FormTrustGrowthPlansYesNo).HasColumnName("FormTrustGrowthPlansYesNo");
			t.Property(td => td.FormTrustImprovementApprovedSponsor).HasColumnName("FormTrustImprovementApprovedSponsor");
			t.Property(td => td.FormTrustImprovementStrategy).HasColumnName("FormTrustImprovementStrategy");
			t.Property(td => td.FormTrustImprovementSupport).HasColumnName("FormTrustImprovementSupport");
			t.Property(td => td.FormTrustOpeningDate).HasColumnName("FormTrustOpeningDate");
			t.Property(td => td.FormTrustPlanForGrowth).HasColumnName("FormTrustPlanForGrowth");
			t.Property(td => td.FormTrustPlansForNoGrowth).HasColumnName("FormTrustPlansForNoGrowth");
			t.Property(td => td.FormTrustProposedNameOfTrust).HasColumnName("FormTrustProposedNameOfTrust");
			t.Property(td => td.FormTrustReasonApprovaltoConvertasSAT).HasColumnName("FormTrustReasonApprovaltoConvertasSAT");
			t.Property(td => td.FormTrustReasonApprovedPerson).HasColumnName("FormTrustReasonApprovedPerson");
			t.Property(td => td.FormTrustReasonForming).HasColumnName("FormTrustReasonForming");
			t.Property(td => td.FormTrustReasonFreedom).HasColumnName("FormTrustReasonFreedom");
			t.Property(td => td.FormTrustReasonGeoAreas).HasColumnName("FormTrustReasonGeoAreas");
			t.Property(td => td.FormTrustReasonImproveTeaching).HasColumnName("FormTrustReasonImproveTeaching");
			t.Property(td => td.FormTrustReasonVision).HasColumnName("FormTrustReasonVision");
			t.Property(td => td.TrustApproverEmail).HasColumnName("TrustApproverEmail");
			t.Property(td => td.TrustApproverName).HasColumnName("TrustApproverName");
		});

		formTrustConfiguration
			.HasMany(a => a.KeyPeople)
			.WithOne()
			.HasForeignKey("ApplicationFormTrustId")
			.IsRequired();

		var navigation = formTrustConfiguration.Metadata.FindNavigation(nameof(FormTrust.KeyPeople));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		navigation!.SetPropertyAccessMode(PropertyAccessMode.Field);
	}

	void ConfigureJoinTrust(EntityTypeBuilder<JoinTrust> joinTrustConfiguration)
	{
		joinTrustConfiguration.ToTable("ApplicationJoinTrust", DEFAULT_SCHEMA);
		joinTrustConfiguration.HasKey(a => a.Id);
	}

	void ConfigureLoan(EntityTypeBuilder<Loan> loanConfiguration)
	{
		loanConfiguration.ToTable("ApplicationSchoolLoan", DEFAULT_SCHEMA);
		loanConfiguration.HasKey(a => a.Id);
		loanConfiguration.Property<int?>("ApplicationSchoolId").IsRequired(false);
	}

	void ConfigureLease(EntityTypeBuilder<Lease> leaseConfiguration)
	{
		leaseConfiguration.ToTable("ApplicationSchoolLease", DEFAULT_SCHEMA);
		leaseConfiguration.HasKey(a => a.Id);
		leaseConfiguration.Property<int?>("ApplicationSchoolId").IsRequired(false);
	}

	void ConfigureTrustKeyPerson(EntityTypeBuilder<TrustKeyPerson> trustKeyPersonConfiguration)
	{
		trustKeyPersonConfiguration.ToTable("ApplicationFormTrustKeyPerson", DEFAULT_SCHEMA);
		trustKeyPersonConfiguration.HasKey(a => a.Id);
		trustKeyPersonConfiguration.Property<int?>("ApplicationFormTrustId").IsRequired(false);

		trustKeyPersonConfiguration
			.HasMany(a => a.Roles)
			.WithOne()
			.HasForeignKey("ApplicationFormTrustKeyPersonRoleId")
			.IsRequired();

		var navigation = trustKeyPersonConfiguration.Metadata.FindNavigation(nameof(TrustKeyPerson.Roles));
		// DDD Patterns comment:
		//Set as Field (New since EF 1.1) to access the OrderItem collection property through its field
		navigation!.SetPropertyAccessMode(PropertyAccessMode.Field);
	}

	void ConfigureTrustKeyPersonRole(EntityTypeBuilder<TrustKeyPersonRole> trustKeyPersonRoleConfiguration)
	{
		trustKeyPersonRoleConfiguration.ToTable("ApplicationFormTrustKeyPersonRole", DEFAULT_SCHEMA);
		trustKeyPersonRoleConfiguration.HasKey(a => a.Id);
		trustKeyPersonRoleConfiguration.Property<int?>("ApplicationFormTrustKeyPersonRoleId").IsRequired(false);
	}

	private static void ConfigureSignificantChangeProject(
		EntityTypeBuilder<SignificantChangeProject> significantChangeConfiguration)
	{
		significantChangeConfiguration.ToTable("SignificantChangeProject", DEFAULT_SCHEMA);
		significantChangeConfiguration.HasKey(a => a.Id);

		significantChangeConfiguration.Property(e => e.Status).HasConversion<string>().HasColumnName("Status").IsRequired();
		significantChangeConfiguration.Property(e => e.Urn).HasColumnName("Urn").IsRequired();
		significantChangeConfiguration.Property(p => p.AssignedUserId).HasColumnName("AssignedUserId");
		significantChangeConfiguration.Property(p => p.AssignedUserEmailAddress).HasColumnName("AssignedUserEmailAddress");
		significantChangeConfiguration.Property(p => p.AssignedUserFullName).HasColumnName("AssignedUserFullName");
		significantChangeConfiguration.Property(p => p.Tier).HasColumnName("Tier").IsRequired();
		significantChangeConfiguration.Property(p => p.TypeOfSignificantChange).HasColumnName("TypeOfSignificantChange").IsRequired();
		significantChangeConfiguration.Property(p => p.TrustUkprn).HasColumnName("TrustUkprn").IsRequired();
		significantChangeConfiguration.Property(p => p.TrustName).HasColumnName("TrustName").IsRequired();
		significantChangeConfiguration.Property(p => p.LocalAuthorityName).HasColumnName("LocalAuthorityName");
		significantChangeConfiguration.Property(p => p.CompaniesHouseNumber).HasColumnName("CompaniesHouseNumber");
		significantChangeConfiguration.Property(p => p.RegionName).HasColumnName("RegionName");
		significantChangeConfiguration.Property(p => p.ApplicationImportStatus).HasColumnName("ApplicationImportStatus").HasConversion<string>().HasMaxLength(50).IsRequired();

		significantChangeConfiguration.OwnsOne(p => p.Details, details =>
		{
			details.Property(d => d.TrustConsultedStakeholders).HasColumnName("TrustConsultedStakeholders");
			details.Property(d => d.TrustConsultedStakeholdersNotConsultedReason).HasColumnName("TrustConsultedStakeholdersNotConsultedReason");
			details.Property(d => d.ConsultationLastedMinimumThreeWeeks).HasConversion<string>().HasColumnName("ConsultationLastedMinimumThreeWeeks");
			details.Property(d => d.ConsultationDurationNotMetReason).HasColumnName("ConsultationDurationNotMetReason");
			details.Property(d => d.FundingAnswer).HasConversion<string>().HasColumnName("FundingAnswer");
			details.Property(d => d.FundingAdditionalInformation).HasColumnName("FundingAdditionalInformation");
			details.Property(d => d.FundingSupportingEvidence).HasColumnName("FundingSupportingEvidence");
			details.Property(d => d.Recommendation).HasColumnName("Recommendation").HasConversion<string>();
			details.Property(d => d.RecommendationMoreInformation).HasColumnName("RecommendationMoreInformation");
			details.Property(d => d.HqtfConsiderationAnswer).HasConversion<string>().HasColumnName("HqtfConsiderationAnswer");
			details.Property(d => d.HqtfConsiderationAdditionalInformation).HasColumnName("HqtfConsiderationAdditionalInformation");
			details.Property(d => d.HqtfConsiderationSupportingEvidence).HasColumnName("HqtfConsiderationSupportingEvidence");
			details.Property(d => d.FhaRisksOrIssuesRaised).HasColumnName("FhaRisksOrIssuesRaised");
			details.Property(d => d.FhaRisksOrIssuesRaisedAdditionalInformation).HasColumnName("FhaRisksOrIssuesRaisedAdditionalInformation");
			details.Property(d => d.FhaRisksOrIssuesRaisedSupportingEvidence).HasColumnName("FhaRisksOrIssuesRaisedSupportingEvidence");
			details.Property(d => d.EqualitiesImpactAssessmentCompleted).HasColumnName("EqualitiesImpactAssessmentCompleted");
			details.Property(d => d.EqualitiesImpactIdentified).HasColumnName("EqualitiesImpactIdentified").HasConversion<string>();
			details.Property(d => d.EqualitiesLikelyDetails).HasColumnName("EqualitiesLikelyDetails");
			details.Property(d => d.EqualitiesSomeImpactDetails).HasColumnName("EqualitiesSomeImpactDetails");
			details.Property(d => d.EqualitiesImpactSupportingEvidence).HasColumnName("EqualitiesImpactSupportingEvidence");
			details.Property(d => d.TrustConsultedReligiousBodyNotConsultedReason).HasColumnName("TrustConsultedReligiousBodyNotConsultedReason");
			details.Property(d => d.TrustConsultedReligiousBodyAnswer).HasConversion<string>().HasColumnName("TrustConsultedReligiousBodyAnswer");
			details.Property(d => d.LocalAuthorityRaisedObjections).HasColumnName("LocalAuthorityRaisedObjections");
			details.Property(d => d.LocalAuthorityObjectionsFurtherInformation).HasColumnName("LocalAuthorityObjectionsFurtherInformation");
			details.Property(d => d.LocalAuthoritySupportingEvidenceLink).HasColumnName("LocalAuthoritySupportingEvidenceLink");
			details.Property(d => d.RegionsGroupClearance).HasColumnName("RegionsGroupClearance");
			details.Property(d => d.TrustRegulationClearance).HasColumnName("TrustRegulationClearance");
			details.Property(d => d.ReligiousBodyRaisedObjection).HasConversion<string>().HasColumnName("ReligiousBodyRaisedObjection");
			details.Property(d => d.ReligiousBodyRaisedObjectionReason).HasColumnName("ReligiousBodyRaisedObjectionReason");
			details.Property(d => d.ReligiousBodyConsentGranted).HasConversion<string>().HasColumnName("ReligiousBodyConsentGranted");
			details.Property(d => d.ReligiousBodyConsentNotGrantedReason).HasColumnName("ReligiousBodyConsentNotGrantedReason");
			details.Property(d => d.ReligiousBodySupportingEvidence).HasColumnName("ReligiousBodySupportingEvidence");
			details.Property(d => d.WereThereAnyObjectionsRaised).HasColumnName("WereThereAnyObjectionsRaised");
			details.Property(d => d.StakeholderObjectionsDetails).HasColumnName("StakeholderObjectionsDetails");
			details.Property(d => d.RelevantStakeholdersNotifiedOfAdmissionsChanges).HasConversion<string>().HasColumnName("RelevantStakeholdersNotifiedOfAdmissionsChanges");
			details.Property(d => d.RelevantStakeholdersNotifiedOfAdmissionsChangesReason).HasColumnName("RelevantStakeholdersNotifiedOfAdmissionsChangesReason");
			details.Property(d => d.OtherStakeholderEngagementSupportingEvidence).HasColumnName("OtherStakeholderEngagementSupportingEvidence");
			details.Property(d => d.ProposedChangeDate).HasColumnName("ProposedChangeDate");
			details.Property(d => d.ProposedDecisionDate).HasColumnName("ProposedDecisionDate");
			details.Property(d => d.LandTransactionApplication).HasColumnName("LandTransactionApplication").HasConversion<string>();
			details.Property(d => d.LandTransactionApplicationAdditionalInfo).HasColumnName("LandTransactionApplicationAdditionalInfo");
			details.Property(d => d.LandTransactionConsent).HasColumnName("LandTransactionConsent").HasConversion<string>();
			details.Property(d => d.LandTransactionConsentAdditionalInfo).HasColumnName("LandTransactionConsentAdditionalInfo");
			details.Property(d => d.LandTransactionSupportingEvidence).HasColumnName("LandTransactionSupportingEvidence");
			details.Property(d => d.PlanningPermission).HasConversion<string>().HasColumnName("PlanningPermission");
			details.Property(d => d.PlanningPermissionAdditionalInformation).HasColumnName("PlanningPermissionAdditionalInformation");
			details.Property(d => d.PlanningPermissionSupportingEvidence).HasColumnName("PlanningPermissionSupportingEvidence");
            details.Property(d => d.EqualitiesImpactAssessmentNoReason).HasColumnName("EqualitiesImpactAssessmentNoReason");
            details.Property(d => d.OfstedInspectionDate).HasColumnName("OfstedInspectionDate");
            details.Property(d => d.MeetsOfstedStandards).HasColumnName("MeetsOfstedStandards");
            details.Property(d => d.OfstedAdditionalInformation).HasColumnName("OfstedAdditionalInformation");
            details.Property(d => d.OfstedSupportingEvidence).HasColumnName("OfstedSupportingEvidence");
            details.Property(d => d.AdmissionsVariationRequired).HasColumnName("AdmissionsVariationRequired");
            details.Property(d => d.AdmissionsVariationSupportingEvidence).HasColumnName("AdmissionsVariationSupportingEvidence");
            details.Property(d => d.AdmissionsVariationAdmissionsTeamSupportive).HasColumnName("AdmissionsVariationAdmissionsTeamSupportive");
            details.Property(d => d.AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation).HasColumnName("AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation");
            details.Property(d => d.AdmissionsVariationLocalAuthoritySupportive).HasColumnName("AdmissionsVariationLocalAuthoritySupportive");
            details.Property(d => d.AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation).HasColumnName("AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation");
            details.Property(d => d.AdmissionsVariationPupilPlacePlanningSupportive).HasColumnName("AdmissionsVariationPupilPlacePlanningSupportive");
            details.Property(d => d.AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation).HasColumnName("AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation");
			details.Property(d => d.AdmissionsVariationRecommendation).HasConversion<string>().HasColumnName("AdmissionsVariationRecommendation");
			details.Property(d => d.SpecialSchoolSatelliteConsiderationsMeetRequirements).HasConversion<string>().HasColumnName("SpecialSchoolSatelliteConsiderationsMeetRequirements");
			details.Property(d => d.SpecialSchoolSatelliteConsiderationsAdditionalInformation).HasColumnName("SpecialSchoolSatelliteConsiderationsAdditionalInformation");
			details.Property(d => d.SpecialSchoolSatelliteConsiderationsSupportingEvidence).HasColumnName("SpecialSchoolSatelliteConsiderationsSupportingEvidence");
			details.Property(d => d.SatelliteSiteArrangementAnswer).HasConversion<string>().HasColumnName("SatelliteSiteArrangementAnswer");
			details.Property(d => d.SatelliteSiteArrangementAdditionalInformation).HasColumnName("SatelliteSiteArrangementAdditionalInformation");
			details.Property(d => d.SatelliteSiteArrangementSupportingEvidence).HasColumnName("SatelliteSiteArrangementSupportingEvidence");
			details.Property(d => d.MainstreamSchoolSatelliteConsiderationsMeetRequirements).HasConversion<string>().HasColumnName("MainstreamSchoolSatelliteConsiderationsMeetRequirements");
			details.Property(d => d.MainstreamSchoolSatelliteConsiderationsAdditionalInformation).HasColumnName("MainstreamSchoolSatelliteConsiderationsAdditionalInformation");
			details.Property(d => d.MainstreamSchoolSatelliteConsiderationsSupportingEvidence).HasColumnName("MainstreamSchoolSatelliteConsiderationsSupportingEvidence");
			details.Property(d => d.SpecialistBaseConsiderationsMeetRequirements).HasConversion<string>().HasColumnName("SpecialistBaseConsiderationsMeetRequirements");
			details.Property(d => d.SpecialistBaseConsiderationsAdditionalInformation).HasColumnName("SpecialistBaseConsiderationsAdditionalInformation");
			details.Property(d => d.SpecialistBaseConsiderationsSupportingEvidence).HasColumnName("SpecialistBaseConsiderationsSupportingEvidence");
			details.Property(d => d.TrustExperienceAndGovernanceAnswer).HasConversion<string>().HasColumnName("TrustExperienceAndGovernanceAnswer");
			details.Property(d => d.TrustExperienceAndGovernanceAdditionalInformation).HasColumnName("TrustExperienceAndGovernanceAdditionalInformation");
			details.Property(d => d.TrustExperienceAndGovernanceSupportingEvidence).HasColumnName("TrustExperienceAndGovernanceSupportingEvidence");
			details.Property(d => d.LocalSenPlansConflict).HasConversion<string>().HasColumnName("LocalSenPlansConflict");
			details.Property(d => d.LocalSenPlansAdditionalInformation).HasColumnName("LocalSenPlansAdditionalInformation");
			details.Property(d => d.LocalSenPlansSupportingEvidence).HasColumnName("LocalSenPlansSupportingEvidence");
			details.Property(d => d.ImpactOnSenProvisionImprovesProvision).HasConversion<string>().HasColumnName("ImpactOnSenProvisionImprovesProvision");
			details.Property(d => d.ImpactOnSenProvisionAdditionalInformation).HasColumnName("ImpactOnSenProvisionAdditionalInformation");
			details.Property(d => d.ImpactOnSenProvisionSupportingEvidence).HasColumnName("ImpactOnSenProvisionSupportingEvidence");
			details.Property(d => d.AcademyPerformanceConcernsAnswer).HasConversion<string>().HasColumnName("AcademyPerformanceConcernsAnswer");
			details.Property(d => d.AcademyPerformanceConcernsAdditionalInformation).HasColumnName("AcademyPerformanceConcernsAdditionalInformation");
			details.Property(d => d.AcademyPerformanceConcernsSupportingEvidence).HasColumnName("AcademyPerformanceConcernsSupportingEvidence");
		});

		significantChangeConfiguration.OwnsOne(p => p.TrustApplication, trustApplication =>
		{
			trustApplication.Property(t => t.ApplicationId).HasColumnName("ApplicationId");
			trustApplication.Property(t => t.ApplicationReference).HasColumnName("ApplicationReference");
			trustApplication.Property(t => t.SubmittedByUserId).HasColumnName("SubmittedByUserId");
			trustApplication.Property(t => t.SubmittedByEmail).HasColumnName("SubmittedByEmail");
			trustApplication.Property(t => t.SubmittedByFullName).HasColumnName("SubmittedByFullName");
			trustApplication.Property(t => t.SubmittedOn).HasColumnName("SubmittedOn").HasColumnType("datetimeoffset");
			trustApplication.Property(t => t.SignificantChangeDate).HasColumnName("SignificantChangeDate").HasColumnType("date");
			trustApplication.Property(t => t.SignificantChangeAlreadyMade).HasColumnName("SignificantChangeAlreadyMade");
			trustApplication.Property(t => t.RequestAdmissionsVariation).HasColumnName("RequestAdmissionsVariation");
			trustApplication.Property(t => t.ProposedAdmissionsChanges).HasColumnName("ProposedAdmissionsChanges").HasMaxLength(5000);
			trustApplication.Property(t => t.DraftAdmissionsArrangementsFileIds).HasColumnName("DraftAdmissionsArrangementsFileIds").HasConversion(new JsonStringListValueConverter(), new NullableStringListValueComparer());
			trustApplication.Property(t => t.NewSixthFormWithoutExternalPan).HasColumnName("NewSixthFormWithoutExternalPan");
			trustApplication.Property(t => t.ThreeWeekConsultationCompleted).HasColumnName("ThreeWeekConsultationCompleted");
			trustApplication.Property(t => t.ConsultationStartDate).HasColumnName("ConsultationStartDate").HasColumnType("date");
			trustApplication.Property(t => t.ConsultationEndDate).HasColumnName("ConsultationEndDate").HasColumnType("date");
			trustApplication.Property(t => t.ConsultationOutcomesSummary).HasColumnName("ConsultationOutcomesSummary").HasMaxLength(5000);
			trustApplication.Property(t => t.ConsultationEvidenceFileIds).HasColumnName("ConsultationEvidenceFileIds").HasConversion(new JsonStringListValueConverter(), new NullableStringListValueComparer());
			trustApplication.Property(t => t.LocalAuthorityRaisedAnyObjections).HasColumnName("LocalAuthorityRaisedAnyObjections");
			trustApplication.Property(t => t.LocalAuthorityObjections).HasColumnName("LocalAuthorityObjections").HasMaxLength(5000);
			trustApplication.Property(t => t.NoLocalAuthorityObjectionsEvidenceFileIds).HasColumnName("NoLocalAuthorityObjectionsEvidenceFileIds").HasConversion(new JsonStringListValueConverter(), new NullableStringListValueComparer());
			trustApplication.Property(t => t.ReligiousBodyConsentRequired).HasColumnName("ReligiousBodyConsentRequired");
			trustApplication.Property(t => t.ReligiousBodyConsentSecured).HasColumnName("ReligiousBodyConsentSecured");
			trustApplication.Property(t => t.ReligiousBodyConsentSecuredEvidenceFileIds).HasColumnName("ReligiousBodyConsentSecuredEvidenceFileIds").HasConversion(new JsonStringListValueConverter(), new NullableStringListValueComparer());
			trustApplication.Property(t => t.ReligiousBodyConsentNotSecuredReason).HasColumnName("ReligiousBodyConsentNotSecuredReason").HasMaxLength(5000);
			trustApplication.Property(t => t.RemovingSixthForm).HasColumnName("RemovingSixthForm").HasMaxLength(5000);
			trustApplication.Property(t => t.SpecialistBaseParentalEngagement).HasColumnName("SpecialistBaseParentalEngagement").HasMaxLength(5000);
			trustApplication.Property(t => t.InspectionInLastTwoMonths).HasColumnName("InspectionInLastTwoMonths");
			trustApplication.Property(t => t.OfstedOutcomeIfKnown).HasColumnName("OfstedOutcomeIfKnown").HasMaxLength(5000);
			trustApplication.Property(t => t.ChangeImpactSenProvision).HasColumnName("ChangeImpactSenProvision");
			trustApplication.Property(t => t.SenProvision).HasColumnName("SenProvision").HasMaxLength(5000);
			trustApplication.Property(t => t.SignificantChangeDescriptionAndRationale).HasColumnName("SignificantChangeDescriptionAndRationale").HasMaxLength(5000);
			trustApplication.Property(t => t.SpecialistBaseCurriculumOffer).HasColumnName("SpecialistBaseCurriculumOffer").HasMaxLength(5000);
			trustApplication.Property(t => t.SpecialistBasePupilOutcomesAndProgress).HasColumnName("SpecialistBasePupilOutcomesAndProgress").HasMaxLength(5000);
			trustApplication.Property(t => t.LocalAreaSendPlanIntegration).HasColumnName("LocalAreaSendPlanIntegration").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteChangeType).HasColumnName("SatelliteSiteChangeType").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteUse).HasColumnName("SatelliteSiteUse").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteAdmissionChangesReason).HasColumnName("SatelliteSiteAdmissionChangesReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSitePupilMovementReason).HasColumnName("SatelliteSitePupilMovementReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteFacilitiesUse).HasColumnName("SatelliteSiteFacilitiesUse").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteAccessibilityReason).HasColumnName("SatelliteSiteAccessibilityReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteCapacityReason).HasColumnName("SatelliteSiteCapacityReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteCurriculumSuitabilityReason).HasColumnName("SatelliteSiteCurriculumSuitabilityReason").HasMaxLength(5000);
			trustApplication.Property(t => t.GovernanceAndLeadership).HasColumnName("GovernanceAndLeadership").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteUsedForSpecialSchoolProvision).HasColumnName("SatelliteSiteUsedForSpecialSchoolProvision");
			trustApplication.Property(t => t.SatelliteSiteProvisionManagement).HasColumnName("SatelliteSiteProvisionManagement").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteSafeguardingResponsibility).HasColumnName("SatelliteSiteSafeguardingResponsibility").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteMainstreamSupportReason).HasColumnName("SatelliteSiteMainstreamSupportReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteAccommodationAgreementReason).HasColumnName("SatelliteSiteAccommodationAgreementReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SatelliteSiteParentAndPupilViews).HasColumnName("SatelliteSiteParentAndPupilViews").HasMaxLength(5000);
			trustApplication.Property(t => t.SpecialistBaseChangeType).HasColumnName("SpecialistBaseChangeType").HasMaxLength(5000);
			trustApplication.Property(t => t.LocalAuthorityPlacements).HasColumnName("LocalAuthorityPlacements").HasMaxLength(5000);
			trustApplication.Property(t => t.IntegrationWithSchoolCommunity).HasColumnName("IntegrationWithSchoolCommunity").HasMaxLength(5000);
			trustApplication.Property(t => t.LargeSpecialistBaseJustification).HasColumnName("LargeSpecialistBaseJustification").HasMaxLength(5000);
			trustApplication.Property(t => t.EligibleForInterventionMeasures).HasColumnName("EligibleForInterventionMeasures");
			trustApplication.Property(t => t.EligibleForInterventionMeasuresReason).HasColumnName("EligibleForInterventionMeasuresReason").HasMaxLength(5000);
			trustApplication.Property(t => t.ContinueMeetIndependentSchoolStandards).HasColumnName("ContinueMeetIndependentSchoolStandards");
			trustApplication.Property(t => t.NotMeetIndependentSchoolStandardsReason).HasColumnName("NotMeetIndependentSchoolStandardsReason").HasMaxLength(5000);
			trustApplication.Property(t => t.ContinueComplyWithFireSafetyOrder).HasColumnName("ContinueComplyWithFireSafetyOrder");
			trustApplication.Property(t => t.NotComplyWithFireSafetyOrderReason).HasColumnName("NotComplyWithFireSafetyOrderReason").HasMaxLength(5000);
			trustApplication.Property(t => t.SenMainstreamPupilPlaceChangeType).HasColumnName("SenMainstreamPupilPlaceChangeType").HasMaxLength(5000);
			trustApplication.Property(t => t.PublicSectorEqualityDutyStatement).HasColumnName("PublicSectorEqualityDutyStatement").HasMaxLength(5000);
			trustApplication.Property(t => t.PsedImpactMitigation).HasColumnName("PsedImpactMitigation").HasMaxLength(5000);
			trustApplication.Property(t => t.PupilEquityConsiderations).HasColumnName("PupilEquityConsiderations").HasMaxLength(5000);
			trustApplication.Property(t => t.LandTransactionProposalRequired).HasColumnName("LandTransactionProposalRequired");
			trustApplication.Property(t => t.LandTransactionProposalSubmitted).HasColumnName("LandTransactionProposalSubmitted");
			trustApplication.Property(t => t.LandTransactionProposalNotSubmittedReason).HasColumnName("LandTransactionProposalNotSubmittedReason").HasMaxLength(5000);
			trustApplication.Property(t => t.PlanningPermissionRequired).HasColumnName("PlanningPermissionRequired");
			trustApplication.Property(t => t.PlanningPermissionObtained).HasColumnName("PlanningPermissionObtained");
			trustApplication.Property(t => t.PlanningPermissionNotObtainedReason).HasColumnName("PlanningPermissionNotObtainedReason").HasMaxLength(5000);
			trustApplication.Property(t => t.FundingRequired).HasColumnName("FundingRequired");
			trustApplication.Property(t => t.FundingSecured).HasColumnName("FundingSecured");
			trustApplication.Property(t => t.FundingDetails).HasColumnName("FundingDetails").HasMaxLength(5000);
			trustApplication.HasIndex(t => t.ApplicationId).IsUnique().HasFilter("[ApplicationId] IS NOT NULL");
		});
	}
}

public class JsonStringListValueConverter() : ValueConverter<List<string>?, string?>(
	v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
	v => v == null ? null : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!));

public class NullableStringListValueComparer : ValueComparer<List<string>?>
{
	public NullableStringListValueComparer() : base(
		(c1, c2) => c1 == null ? c2 == null : c2 != null && c1.SequenceEqual(c2),
		c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
		c => c == null ? null : c.ToList())
	{
	}
}

public class EnumListJsonValueConverter<T> : ValueConverter<List<T>, string> where T : Enum
{
	public EnumListJsonValueConverter() : base(

	  v => JsonSerializer
		.Serialize(v.Select(e => e.ToString()).ToList(), (JsonSerializerOptions)null!),

	  v => v.IsNullOrEmpty() ? new List<T>() : JsonSerializer
		.Deserialize<List<string>>(v, (JsonSerializerOptions)null!)
		.Select(e => (T)Enum.Parse(typeof(T), e)).ToList())
	{
	}
}

public class ListValueComparer<T> : ValueComparer<ICollection<T>>
{
	public ListValueComparer() : base((c1, c2) => c1!.SequenceEqual(c2!),
	   c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v!.GetHashCode())), c => c.ToList())
	{
	}
}
