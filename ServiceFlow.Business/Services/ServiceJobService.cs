using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.Services
{
    public class ServiceJobService : IServiceJobService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServiceJobService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ============================================================
        // GET ALL
        // ============================================================

        public async Task<List<ServiceJobDto>>
            GetAllAsync()
        {
            List<ServiceJob> jobs =
                await _unitOfWork.ServiceJobs
                    .GetAllWithDetailsAsync();

            return jobs
                .Select(MapToDto)
                .ToList();
        }

        // ============================================================
        // GET BY ID
        // ============================================================

        public async Task<ServiceJobDto?>
            GetByIdAsync(
                int id)
        {
            ServiceJob? job =
                await _unitOfWork.ServiceJobs
                    .GetByIdWithDetailsAsync(id);

            return job is null
                ? null
                : MapToDto(job);
        }

        // ============================================================
        // SEARCH
        // ============================================================

        public async Task<List<ServiceJobDto>>
            SearchAsync(
                string? keyword,
                JobStatus? status,
                JobPriority? priority,
                string? technicianId)
        {
            List<ServiceJob> jobs =
                await _unitOfWork.ServiceJobs
                    .SearchWithDetailsAsync(
                        keyword,
                        status,
                        priority,
                        technicianId);

            return jobs
                .Select(MapToDto)
                .ToList();
        }

        // ============================================================
        // TECHNICIAN JOBS
        // ============================================================

        public async Task<List<ServiceJobDto>>
            GetTechnicianJobsAsync(
                string technicianId)
        {
            List<ServiceJob> jobs =
                await _unitOfWork.ServiceJobs
                    .GetByTechnicianAsync(
                        technicianId);

            return jobs
                .Select(MapToDto)
                .ToList();
        }

        // ============================================================
        // PAGING + SORTING
        // ============================================================

        public async Task<PagedResult<ServiceJobDto>>
            GetPagedAsync(
                string? keyword,
                JobStatus? status,
                JobPriority? priority,
                string? technicianId,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize)
        {
            pageNumber =
                Math.Max(
                    pageNumber,
                    1);

            pageSize =
                pageSize switch
                {
                    < 5 => 5,
                    > 100 => 100,
                    _ => pageSize
                };

            var result =
                await _unitOfWork.ServiceJobs
                    .GetPagedWithDetailsAsync(
                        keyword,
                        status,
                        priority,
                        technicianId,
                        sortBy,
                        descending,
                        pageNumber,
                        pageSize);

            List<ServiceJobDto> items =
                result.Items
                    .Select(MapToDto)
                    .ToList();

            return new PagedResult<ServiceJobDto>
            {
                Items =
                    items,

                CurrentPage =
                    pageNumber,

                PageSize =
                    pageSize,

                TotalItems =
                    result.TotalCount
            };
        }

        // ============================================================
        // CREATE
        // ============================================================

        public async Task CreateAsync(
            ServiceJobDto dto)
        {
            await _unitOfWork
                .BeginTransactionAsync();

            try
            {
                await ValidateCommonBusinessRulesAsync(
                    dto);

                List<(Product Product, int Quantity)>
                    selectedProducts =
                        new();

                foreach (JobItemDto itemDto
                         in dto.Items)
                {
                    Product? product =
                        await _unitOfWork.Products
                            .GetByIdAsync(
                                itemDto.ProductId);

                    if (product is null)
                    {
                        throw new BusinessException(
                            $"Product with ID {itemDto.ProductId} was not found.");
                    }

                    if (product.StockQuantity <
                        itemDto.Quantity)
                    {
                        throw new BusinessException(
                            $"Insufficient stock for {product.Name}. " +
                            $"Available: {product.StockQuantity}, " +
                            $"Required: {itemDto.Quantity}.");
                    }

                    selectedProducts.Add(
                        (
                            product,
                            itemDto.Quantity
                        ));
                }

                ServiceJob job = new()
                {
                    Title =
                        dto.Title.Trim(),

                    ProblemDescription =
                        dto.ProblemDescription.Trim(),

                    TechnicianNotes =
                        string.IsNullOrWhiteSpace(
                            dto.TechnicianNotes)
                            ? null
                            : dto.TechnicianNotes.Trim(),

                    ScheduledDate =
                        dto.ScheduledDate,

                    WarrantyExpirationDate =
                        dto.WarrantyExpirationDate,

                    Status =
                        JobStatus.Pending,

                    Priority =
                        dto.Priority,

                    CustomerId =
                        dto.CustomerId,

                    TechnicianId =
                        dto.TechnicianId,

                    NetPrice =
                        dto.NetPrice,

                    StockDeducted =
                        false
                };

                await _unitOfWork.ServiceJobs
                    .AddAsync(job);

                await _unitOfWork
                    .SaveChangesAsync();

                foreach (JobItemDto itemDto
                         in dto.Items)
                {
                    JobItem item = new()
                    {
                        ServiceJobId =
                            job.Id,

                        ProductId =
                            itemDto.ProductId,

                        Quantity =
                            itemDto.Quantity
                    };

                    await _unitOfWork.JobItems
                        .AddAsync(item);
                }

                foreach (var selected
                         in selectedProducts)
                {
                    selected.Product.StockQuantity -=
                        selected.Quantity;

                    selected.Product.UpdatedAt =
                        DateTime.UtcNow;

                    _unitOfWork.Products
                        .Update(
                            selected.Product);
                }

                job.StockDeducted =
                    true;

                job.UpdatedAt =
                    DateTime.UtcNow;

                _unitOfWork.ServiceJobs
                    .Update(job);

                JobStatusHistory history =
                    new()
                    {
                        ServiceJobId =
                            job.Id,

                        OldStatus =
                            JobStatus.Pending,

                        NewStatus =
                            JobStatus.Pending,

                        ChangedAt =
                            DateTime.UtcNow,

                        Notes =
                            "Service job created and inventory assigned."
                    };

                await _unitOfWork
                    .JobStatusHistories
                    .AddAsync(history);

                await _unitOfWork
                    .SaveChangesAsync();

                await _unitOfWork
                    .CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork
                    .RollbackTransactionAsync();

                throw;
            }
        }

        // ============================================================
        // UPDATE
        // ============================================================

        public async Task<bool> UpdateAsync(ServiceJobDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                ServiceJob? job =
                    await _unitOfWork.ServiceJobs
                        .GetByIdTrackedWithDetailsAsync(dto.Id);

                if (job is null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return false;
                }

                await ValidateCommonBusinessRulesAsync(dto);

                Dictionary<int, int> oldItems =
                    job.Items
                        .GroupBy(item => item.ProductId)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Sum(item => item.Quantity));

                Dictionary<int, int> newItems =
                    dto.Items
                        .GroupBy(item => item.ProductId)
                        .ToDictionary(
                            group => group.Key,
                            group => group.Sum(item => item.Quantity));

                HashSet<int> allProductIds =
                    oldItems.Keys
                        .Union(newItems.Keys)
                        .ToHashSet();

                var products =
                    new Dictionary<int, Product>();

                foreach (int productId in allProductIds)
                {
                    Product? product =
                        await _unitOfWork.Products
                            .GetByIdAsync(productId);

                    if (product is null)
                    {
                        throw new BusinessException(
                            $"Product with ID {productId} was not found.");
                    }

                    products[productId] = product;
                }

                // ---------------------------------------------------------
                // STOCK VALIDATION
                // ---------------------------------------------------------

                if (job.StockDeducted)
                {
                    foreach (int productId in allProductIds)
                    {
                        int oldQuantity =
                            oldItems.GetValueOrDefault(productId);

                        int newQuantity =
                            newItems.GetValueOrDefault(productId);

                        int difference =
                            newQuantity - oldQuantity;

                        if (difference > 0)
                        {
                            Product product =
                                products[productId];

                            if (product.StockQuantity < difference)
                            {
                                throw new BusinessException(
                                    $"Insufficient stock for {product.Name}. " +
                                    $"Available: {product.StockQuantity}, " +
                                    $"Additional required: {difference}.");
                            }
                        }
                    }

                    // -----------------------------------------------------
                    // APPLY STOCK DIFFERENCES
                    // -----------------------------------------------------

                    foreach (int productId in allProductIds)
                    {
                        int oldQuantity =
                            oldItems.GetValueOrDefault(productId);

                        int newQuantity =
                            newItems.GetValueOrDefault(productId);

                        int difference =
                            newQuantity - oldQuantity;

                        if (difference == 0)
                        {
                            continue;
                        }

                        Product product =
                            products[productId];

                        if (difference > 0)
                        {
                            product.StockQuantity -= difference;
                        }
                        else
                        {
                            product.StockQuantity +=
                                Math.Abs(difference);
                        }

                        product.UpdatedAt =
                            DateTime.UtcNow;

                        // Product is already tracked.
                        // Do NOT call Update(product).
                    }
                }

                // ---------------------------------------------------------
                // REMOVE OLD JOB ITEMS
                // ---------------------------------------------------------

                foreach (JobItem oldItem in job.Items.ToList())
                {
                    _unitOfWork.JobItems.Delete(oldItem);
                }

                /*
                 * Important:
                 * clear the navigation collection after marking the
                 * existing items for deletion.
                 */
                job.Items.Clear();

                // ---------------------------------------------------------
                // ADD NEW JOB ITEMS
                // ---------------------------------------------------------

                foreach (JobItemDto itemDto in dto.Items)
                {
                    JobItem newItem = new()
                    {
                        ServiceJobId = job.Id,
                        ProductId = itemDto.ProductId,
                        Quantity = itemDto.Quantity
                    };

                    await _unitOfWork.JobItems
                        .AddAsync(newItem);
                }

                // ---------------------------------------------------------
                // UPDATE SERVICE JOB
                // ---------------------------------------------------------

                job.Title =
                    dto.Title.Trim();

                job.ProblemDescription =
                    dto.ProblemDescription.Trim();

                job.TechnicianNotes =
                    string.IsNullOrWhiteSpace(dto.TechnicianNotes)
                        ? null
                        : dto.TechnicianNotes.Trim();

                job.ScheduledDate =
                    dto.ScheduledDate;

                job.WarrantyExpirationDate =
                    dto.WarrantyExpirationDate;

                job.Priority =
                    dto.Priority;

                job.CustomerId =
                    dto.CustomerId;

                job.TechnicianId =
                    dto.TechnicianId;

                job.NetPrice =
                    dto.NetPrice;

                job.UpdatedAt =
                    DateTime.UtcNow;

                /*
                 * DO NOT call:
                 *
                 * _unitOfWork.ServiceJobs.Update(job);
                 *
                 * The ServiceJob was loaded as a tracked entity,
                 * therefore EF Core already detects these changes.
                 */

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        // ============================================================
        // UPDATE STATUS
        // ============================================================

        public async Task<bool> UpdateStatusAsync(
            int id,
            JobStatus newStatus,
            string changedByUserId,
            string? notes)
        {
            if (!Enum.IsDefined(
                typeof(JobStatus),
                newStatus))
            {
                throw new BusinessException(
                    "Invalid service job status.");
            }

            if (string.IsNullOrWhiteSpace(
                changedByUserId))
            {
                throw new BusinessException(
                    "The user changing the job status could not be identified.");
            }

            if (notes?.Length > 1000)
            {
                throw new BusinessException(
                    "Status notes cannot exceed 1000 characters.");
            }

            await _unitOfWork
                .BeginTransactionAsync();

            try
            {
                ServiceJob? job =
                    await _unitOfWork.ServiceJobs
                        .GetByIdTrackedWithDetailsAsync(id);

                if (job is null)
                {
                    await _unitOfWork
                        .RollbackTransactionAsync();

                    return false;
                }

                JobStatus oldStatus =
                    job.Status;

                /*
                 * Cancel:
                 * return reserved inventory.
                 */
                if (newStatus ==
                        JobStatus.Cancelled &&
                    job.StockDeducted)
                {
                    foreach (JobItem item
                             in job.Items)
                    {
                        Product product =
                            item.Product;

                        product.StockQuantity +=
                            item.Quantity;

                        product.UpdatedAt =
                            DateTime.UtcNow;
                    }

                    job.StockDeducted =
                        false;
                }

                /*
                 * Reactivating a cancelled job:
                 * inventory needs to be available again.
                 */
                if (oldStatus ==
                        JobStatus.Cancelled &&
                    newStatus !=
                        JobStatus.Cancelled &&
                    !job.StockDeducted)
                {
                    foreach (JobItem item
                             in job.Items)
                    {
                        Product product =
                            item.Product;

                        if (product.StockQuantity <
                            item.Quantity)
                        {
                            throw new BusinessException(
                                $"Cannot reactivate this job. " +
                                $"Insufficient stock for {product.Name}. " +
                                $"Available: {product.StockQuantity}, " +
                                $"Required: {item.Quantity}.");
                        }
                    }

                    foreach (JobItem item
                             in job.Items)
                    {
                        Product product =
                            item.Product;

                        product.StockQuantity -=
                            item.Quantity;

                        product.UpdatedAt =
                            DateTime.UtcNow;
                    }

                    job.StockDeducted =
                        true;
                }

                job.Status =
                    newStatus;

                job.UpdatedAt =
                    DateTime.UtcNow;

                job.CompletedAt =
                    newStatus ==
                    JobStatus.Completed
                        ? DateTime.UtcNow
                        : null;

                JobStatusHistory history =
                    new()
                    {
                        ServiceJobId =
                            job.Id,

                        OldStatus =
                            oldStatus,

                        NewStatus =
                            newStatus,

                        ChangedByUserId =
                            changedByUserId,

                        ChangedAt =
                            DateTime.UtcNow,

                        Notes =
                            string.IsNullOrWhiteSpace(
                                notes)
                                ? null
                                : notes.Trim()
                    };

                await _unitOfWork
                    .JobStatusHistories
                    .AddAsync(history);

                await _unitOfWork
                    .SaveChangesAsync();

                await _unitOfWork
                    .CommitTransactionAsync();

                return true;
            }
            catch
            {
                await _unitOfWork
                    .RollbackTransactionAsync();

                throw;
            }
        }

        // ============================================================
        // DELETE
        // ============================================================

        public async Task<bool> DeleteAsync(
            int id)
        {
            await _unitOfWork
                .BeginTransactionAsync();

            try
            {
                ServiceJob? job =
                    await _unitOfWork.ServiceJobs
                        .GetByIdTrackedWithDetailsAsync(id);

                if (job is null)
                {
                    await _unitOfWork
                        .RollbackTransactionAsync();

                    return false;
                }

                if (job.StockDeducted)
                {
                    foreach (JobItem item
                             in job.Items)
                    {
                        Product product =
                            item.Product;

                        product.StockQuantity +=
                            item.Quantity;

                        product.UpdatedAt =
                            DateTime.UtcNow;
                    }

                    job.StockDeducted =
                        false;
                }

                _unitOfWork.ServiceJobs
                    .Delete(job);

                await _unitOfWork
                    .SaveChangesAsync();

                await _unitOfWork
                    .CommitTransactionAsync();

                return true;
            }
            catch
            {
                await _unitOfWork
                    .RollbackTransactionAsync();

                throw;
            }
        }

        // ============================================================
        // COMMON BUSINESS VALIDATION
        // ============================================================

        private async Task ValidateCommonBusinessRulesAsync(
            ServiceJobDto dto)
        {
            if (string.IsNullOrWhiteSpace(
                dto.Title))
            {
                throw new BusinessException(
                    "Job title is required.");
            }

            if (dto.Title.Trim().Length > 150)
            {
                throw new BusinessException(
                    "Job title cannot exceed 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(
                dto.ProblemDescription))
            {
                throw new BusinessException(
                    "Problem description is required.");
            }

            if (dto.ProblemDescription.Trim().Length >
                1000)
            {
                throw new BusinessException(
                    "Problem description cannot exceed 1000 characters.");
            }

            if (dto.TechnicianNotes?.Trim().Length >
                1000)
            {
                throw new BusinessException(
                    "Technician notes cannot exceed 1000 characters.");
            }

            if (dto.CustomerId <= 0)
            {
                throw new BusinessException(
                    "Please select a valid customer.");
            }

            Customer? customer =
                await _unitOfWork.Customers
                    .GetByIdAsync(
                        dto.CustomerId);

            if (customer is null)
            {
                throw new BusinessException(
                    "The selected customer does not exist.");
            }

            if (dto.ScheduledDate <
                DateTime.Now.AddMinutes(-1))
            {
                throw new BusinessException(
                    "Scheduled date cannot be in the past.");
            }

            if (dto.WarrantyExpirationDate.HasValue &&
                dto.WarrantyExpirationDate.Value.Date <
                DateTime.Today)
            {
                throw new BusinessException(
                    "Warranty expiration date cannot be in the past.");
            }

            if (dto.NetPrice < 0)
            {
                throw new BusinessException(
                    "Net job price cannot be negative.");
            }

            if (!Enum.IsDefined(
                typeof(JobPriority),
                dto.Priority))
            {
                throw new BusinessException(
                    "Invalid job priority.");
            }

            if (dto.Items is null ||
                !dto.Items.Any())
            {
                throw new BusinessException(
                    "A service job must contain at least one product.");
            }

            bool duplicates =
                dto.Items
                    .GroupBy(
                        item =>
                            item.ProductId)
                    .Any(
                        group =>
                            group.Count() > 1);

            if (duplicates)
            {
                throw new BusinessException(
                    "The same product cannot be added more than once.");
            }

            foreach (JobItemDto item
                     in dto.Items)
            {
                if (item.ProductId <= 0)
                {
                    throw new BusinessException(
                        "Please select a valid product.");
                }

                if (item.Quantity <= 0)
                {
                    throw new BusinessException(
                        "Product quantity must be at least 1.");
                }
            }
        }

        // ============================================================
        // MAPPING
        // ============================================================

        private static ServiceJobDto MapToDto(
            ServiceJob job)
        {
            return new ServiceJobDto
            {
                Id =
                    job.Id,

                Title =
                    job.Title,

                ProblemDescription =
                    job.ProblemDescription,

                TechnicianNotes =
                    job.TechnicianNotes,

                ScheduledDate =
                    job.ScheduledDate,

                WarrantyExpirationDate =
                    job.WarrantyExpirationDate,

                CompletedAt =
                    job.CompletedAt,

                Status =
                    job.Status,

                Priority =
                    job.Priority,

                CustomerId =
                    job.CustomerId,

                CustomerName =
                    job.Customer?.Name
                    ?? string.Empty,

                TechnicianId =
                    job.TechnicianId,

                NetPrice =
                    job.NetPrice,

                StockDeducted =
                    job.StockDeducted,

                Items =
                    job.Items
                        .Select(item =>
                            new JobItemDto
                            {
                                Id =
                                    item.Id,

                                ProductId =
                                    item.ProductId,

                                ProductName =
                                    item.Product?.Name
                                    ?? string.Empty,

                                Quantity =
                                    item.Quantity
                            })
                        .ToList()
            };
        }
    }
}